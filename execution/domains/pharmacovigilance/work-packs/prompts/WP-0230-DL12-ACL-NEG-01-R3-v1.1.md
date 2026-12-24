@[.antigravity/agents/testing-agent.md]
WP: WP-0230-DL12-ACL-NEG-01-R3 · Prompt WP-0230-DL12-ACL-NEG-01-R3 v1.1
Repository: C:/Users/epenc/Documents/Codex/2026-09-29/https-github-com-bestepullukcu-alt-erp/work/ERP-vNext-git · Branch: feature/pvg/mod-0230-acl-neg-r3-g3-01 · Expected HEAD: c194df82d92bc55113375a0f444f2ecd7097898d · Worktree: C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r3-g3-01/ERP-vNext-git
Risk: HIGH · §9.1 sinyalleri: sözleşme, uyum, denetim
Görev sınıfı: ürün · Paket: execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md
İzinli yollar: services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs, services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgMongoTestHarness.cs
Korunan yollar: .antigravity/**, AGENTS.md, execution/**, docs/**, gateway/**, frontend/**, tests/**, .github/**, services/Diten.PvgService/src/**, services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgPersistenceBoundaryScanTests.cs
Kapsanan dilim: DL-12
Task Source Row (exact text): WP-0230-DL12-ACL-NEG-01-R3	neden: kod — MOD-0230 AC45 dış observer taze TCP satırında kesintisiz retained sahiplik atfı; her aday endpoint öncelemesi ve çoğul/bozuk aday STOP, aynı sekiz RED/exact restore GREEN	MOD-0230	READY	PVG CT	WP-0230-DL12-ACL-NEG-01,WP-0230-DL12-ACL-NEG-01-R1,WP-0230-DL12-ACL-NEG-01-R2,WP-0230-DL12-PREP-WIN	-	2026-12-01	docs/records/audits/2026-12/pvg-acl-neg-r3-01/DOR-01.md	docs/records/decisions/2026-11/pvg-mod0230-acl-neg-r3-method-reassessment-01.md@ed30c235b963041734d4d9ee075a7ca00fa9475a
Agent Lane ID: PVG-ACL-NEG-R3-01
Agent Lane Type: DEV
Target Agent / Entry Point: testing-agent
Model · Effort (istenen): gpt-6.2-astra · high
Model · Effort (kullanılan): unknown unless actual setting is measurable
Profile: B · Build Lane: LOCAL Windows, eight sequential scratch cases, single native/test writer
Depends On: WP-0230-DL12-ACL-NEG-01, WP-0230-DL12-ACL-NEG-01-R1, WP-0230-DL12-ACL-NEG-01-R2, WP-0230-DL12-PREP-WIN
Operational condition: author F common GREEN is the historical baseline. Original 0/8 SUPERSEDED, R1 0/8 REWORK, R2 1/8 REWORK. R3 starts at 0/8 and needs eight new independent pairs.
Parallel-Safe With: read-only lanes only. One source/runtime writer. Maximum two concurrent worker lanes including the independent reviewer.
Integration Order: authorF normalGREEN → independent8RED/restoreGREEN → separate readonly E2 appraisal → Root delivery integration. No early F product merge into deliveryR.
Base Stack: ordinary portableSDK8/offline cache/genuine Windows profiles; no SCE MacT3/MILESTONE or S86 Collect protocol
Testing-agent §17.4: existing AC-45 three named harness/ACL flows; project services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj. No handler/data-rule/persistence/testcase writing. Existing tenant/soft-delete/real Mongo regression bound to commonF full456/exact35.

Root recorded technical READY at docs/records/audits/2026-12/pvg-acl-neg-r3-01/DOR-01.md@0d9f82856bfa0a5d58cd875a4fd0fd8f9a1775de. The R3 literal matrix records the earlier PLANNED snapshot at c6876a15743a4886c35c81e878ab335f7b261fa7. For dispatch use the current registered Root CT row, approval and gate. Neither the READY row nor this prompt grants source preparation or measurement authority. Record the independently observed requested and actual model/effort. Open historical R2 HIGH other1 concerned the risk label; preserve its original disposition and apply all HIGH controls here.

Önce oku (sırayla, G3):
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
63. .antigravity/agents/module-pack-author.md
64. .antigravity/rules/module-pack-standard.md
65. .antigravity/rules/status-reporting-and-evidence.md
66. docs/records/audits/2026-11/pvg-acl-neg-01/ACL-NEG-R3-REVIEW-CONTEXT-01.zip

Normal HIGH, SOP §20.2. The reviewer receives the complete bytes of this exact prompt and the ordinary producer-selected Git blobs from its single Expected HEAD. Read the binary archives without executing their contents. From the normal bytes, assess the Y3 method and frozen SOURCE01, derive the current bridge and ancestor data using the recipe below, and examine the eight cases, literal matrix and discovery evidence. Root records the dated control and physical observations cited here. Root checks the original control records at dispatch and the worker checks the physical inputs again in each authorized phase. Static HIGH has no independent observation of those records or machine state. The direct selection is prospective until the real normal pack reports its ordered paths, Git blobs and digest. The raw ZIP digest of the assembled delivery, its canonical source-set digest and the prompt SHA are different bindings.
docs/records/audits/2026-11/pvg-acl-neg-01/ACL-NEG-R2-G2-REVIEW-CONTEXT-01.zip 2889858 B / SHA256 acc1449d347ed58787a55331b2a1cf28fa49cc35c2b3857939ff1e913c7b415b, Git blob 68a432c2b509901c12a890057853addcb4ab2507. İç MANIFEST.json alanları 61 doğrudan kaynak, 80 özgün öncül rol, 607 içerik nesnesi, 546 fiziksel RAW/kanonik eşleme, 11 farkın kökenleri ve yedi tarihsel alanın yeniden kurulma tarifini verir. Her rol için manifestin storage alanını izle: teslim edilen özgün arşiv üyesinin veya aynı normal paketteki doğrudan Git blobunun baytlarından uzunluğu ve hash’i doğrula; manifestte belgelenen dönüşümü uygula ve yol/ref/üye kökenini eşleştir. Tarihsel disk yolları ve commit referansları köken etiketleridir.  G2 ZIP'in imgesi dahil hiçbir programı çalıştırma. Önceki PREPARATION-RAW.zip ikili SHA256 439bac5d4e6dae4ca1758ae6da8521c59e2724663dcb567d68a1792c36e93ee5.
P1 plan/inceleme/proof/Root 171-bağ denetimi ve karar kaydını, P2 ilk observer hatasının 5776 B özgününü (48f24d143e64f86188eb01bf7f92b1743124c9873bf436674799e24e9b919c50), P3 v1.0 HIGH ile CT kararının tam metinlerini (b40362e925264295a87a565c7a0deb5b3de160a6332361b911173ada37a38104 / 86bc4d56fe4368d7d6f92f36b64e7e31762029a2c4c1938763eb5fc24e3e9a94) manifestten oku. Zorunlu öncül yalnız konum veya hash olarak bulunuyorsa engel bildir. Tarihsel author manifesti ve 81 dosyalı indeksin bağımsız paketlenmemiş yan referansları yeni HIGH’ın zorunlu ek listesi değildir. İndeks tüm tarihsel hamların burada yeniden denetlendiği anlamına gelmez. Tarihli Root DoR, queue ve ortam beyanlarının kaynağı belirtildiği andır.
The retained G2 ZIP carries superseded SOURCE04 plus its six file bodies and source review. Review its bounded historical roles as declared. The new G3 carrier provides Y3 and its independent method review, the packaging appraisals, exact R2 v1.1 review and adoption, registered check/integrity, recorded phase decisions, actual first STOP, independent E2, Root disposition and current frozen SOURCE01. Validate all required entries under normal_source and member_chain against mode/type/blob, length, CRC and SHA. Its 569 roles include overlapping attributions. For the prior delivery use the manifest's historical_normal_delivery byte-identical reconstruction with the 62 actual G2 source blobs and exact R2 prompt. Historical R1 first-STOP and SOURCE04 outer archive digests are scoped historical references; the current method does not require those entire outer ZIPs. The 110 transitive historical references have no blanket raw-audit claim.
New carrier docs/records/audits/2026-11/pvg-acl-neg-01/ACL-NEG-R3-REVIEW-CONTEXT-01.zip, 6570318 B / SHA256 148aca459031890b58f9683a5aff8f5d4a299117adb8a7bc52f4bc265999648d, Git blob bdb68d11de6c1ebc6940bbfb1d72ce5c0de92cce; its 50 ZIP members include MANIFEST.json. The 65 existing direct paths and this additional path must come from the same actual G3 tree. The sole current source archive is R2 first STOP RAW 2396552 B / 25a36e0c68927d47c64eb2f2084288be2da22816a5da0dbb288aa872a93ee0c5, 215 members, including FROZEN-R2-PREPARATION-SOURCE-01.zip 120377 B / 03d3ea353af508a35ef1a22913ed2388fee078cafcaf1c2069d08645ed6fd721 (ten members). PREPARED-SOURCE-MANIFEST-R2-01.json is 17183 B / bcf2a7c78fd0e43a543b40ddc1f3493d2726344da15f15b514d4159dbf45f32e. The inner archive also supplies full diff, AST and handoff.
Method authority in that carrier is docs/records/decisions/2026-11/pvg-mod0230-acl-neg-r3-method-reassessment-01.md@ed30c235b963041734d4d9ee075a7ca00fa9475a, SHA256 3d9562cdffbf8ba3d4aed6bcd0bd57e60527732198fb2969d7105516d5c90bd0. Read all four named S1–S4 source-closure conditions and the underlying independent method review. Its UYGUN 0/0/0 applies to the method choice. The Root decision authorizes technical preparation management. Source preparation and runtime have later, separate decisions. For static HIGH, stop and identify any mandatory normal evidence, including method authority, baseline, case, reader-data and discovery evidence, that cannot be read or losslessly derived from the normal bytes. Root and the worker must also stop at their respective checks if a required original control record or physical input is unavailable.
Owner ve yetki. Doğrudan kararda kabul edilen belgenin aynısını karşılaştır: docs/roadmap/plans/pvg-mod0230-acl-restore-source-transition-2026-11-26/ altındaki README.md SHA256 92d3083bf11d46b17f396ac4f2979927c3e2c2a213bf2aca0102fe1b2377efd3; PROPOSAL.md SHA256 8efaf7ef5d0d1b5ff26e83abec181a3aef46398127e1c50abb4f1c1134eb608b; ADDENDUM-01.md SHA256 02cab0f2c366e513b23c44507c208e4c9a13a1f3acedc97a3d98ffd3027d4868 birlikte benimsenmiştir. İki açıklıkta ekin kesin ifadesi esas alınır. Bağımsız inceleme 1a82bada8051bee7f59b218ed5534bcf2c2f88d562e3f39316131362293c9eee yalnız sunuma UYGUN; Root'un beş bağlantı ve dört kopya sadakat denetimi 8d49a78d673a0e45b3d0135c7d26f118f885e2fa38b65b3656585b40d9e53862. Hazırlık belgelerinin “onay bekliyor” ifadeleri kendi yazıldıkları zamanı gösterir; dosyalar geriye dönük değiştirilmez, bu doğrudan sonraki karar ile bağlanır. Rev23'ün her iki formal incelemesini, reviews/approvals satırlarını ve dayanak ready-for-dev/approved pack gövdesini eşleştir. Sunum incelemesi ve ZIP'teki sadakat 8d49a78d673a0e45b3d0135c7d26f118f885e2fa38b65b3656585b40d9e53862 yalnız tarihsel sunumun kanıtlarıdır. Kuyruk/approval strict okuyucuları, acceptance_record.py, pack_approval.py ile listelenen run_record/status_report/status_report_v2 ve kimlik denetimi kaynaklarını salt okunur incele. Eski altı ACCEPTED satırının sürüm bağlama kusuru korunur. Bu WP mevcut owner dar kapsamına ve approved rev23'e bağlıdır. Yeni modül/ürün milestone, formal ModulePack revizyonu, S-94 inceleme arşivi veya SOP muafiyeti açılmaz.
Normal otorite bayt bağları. execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md SHA256 0fe3f57a827ea2977a170b6b98865536b70ea221e9975f760bb669a891c09bb9 · docs/records/decisions/2026-11/pvg-mod0230-acl-source-transition-owner-approval-01.md SHA256 3af4cf4d6ddde6d24c731aaaae19d31d2e5d1f191609f000c4f7b34fa328fb27 · docs/records/reviews/MOD-0230/2026-11-27-rev23-formal-codex-02.md SHA256 9d219f4c54a8f963415544ccb1bdd87980f37803398ef2472212af34d763aa03 · docs/records/reviews/MOD-0230/2026-11-27-rev23-formal-blind-codex-01.md SHA256 84bb39d7cf667b3d67199787854f5ea3d30ef04fb58db9701564a94a6aa149ee.

Sözleşme yüzeyleri:
- API: N/A — no application endpoint/DTO/host/store/config changes; only the external test observer protocol changes.
- İzin: N/A — no JWT/RBAC/tenant/seed/grant changes; ACL only private currentSID fixture.
- Test: «public void Configuration_scan_fails_closed_on_inaccessible_directory()» (services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs:1850)
- Sabotaj: «"PVG_ACL_CONTROL_FLAGS_DIRECTION");» (services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs:2013)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-12/pvg-acl-neg-r3-01/G3-DISCOVERY-REPORT-01.txt@0d9f82856bfa0a5d58cd875a4fd0fd8f9a1775de · sha256 0d42e79d2b715be462849544d2d1b91729719dbdf720c2cebc265b7bcbf457b7
Discovery used Root c6876a15743a4886c35c81e878ab335f7b261fa7 while R3 was PLANNED, with G3 case01 current. One official discovery exit 3, check-report actual 0. 581 scoped refs, 597 locally observed refs, identical pre/post ref bytes, 45 findings and four limitations. E original report 72132 B / SHA256 6c04fe9d453ed1c37cb8e8fb99cfe6431a80fe6a2336568ec475a6b03d7411aa; committed report 72132 B / SHA256 6c04fe9d453ed1c37cb8e8fb99cfe6431a80fe6a2336568ec475a6b03d7411aa; footer 0d42e79d2b715be462849544d2d1b91729719dbdf720c2cebc265b7bcbf457b7. At dispatch Root verifies current authority and the task against its dated READY record at 0d9f82856bfa0a5d58cd875a4fd0fd8f9a1775de. Immutable originals and historical input receipts in docs/records/audits/2026-12/pvg-acl-neg-r3-01/G3-PREPARATION-RAW-01.zip@0d9f82856bfa0a5d58cd875a4fd0fd8f9a1775de (3988207 B / SHA256 4e56c3c5f9901c4f07e945a19ed39c16ba6a8251bed88b36217b6c99c916b27d) are dispatch/physical provenance. They are not an extra HIGH annex. Static HIGH compares the original report reproduced below with all 45 numbered decisions, including the stated limits on discovery. For the registered discovery gate Root uses the committed report path in the Keşif line. The tool did not inspect remote freshness, uncommitted/other-machine work, unregistered task sources or the content of all 521 pack matches.

Keşif kararı 1: parent — Blueprint mevcut canonical MOD-0230 Case Intake & Triage / Safety Cases kimliğini doğrular. Yeni MOD/FU/alias veya Master değişikliği gerekmez.
Keşif kararı 2: parent — Registry aynı MOD-0230 ready-for-dev kimliğini taşır. Onaylı rev23 kapsamı ve formal kayıtlar ayrıca okunmuştur; registry tek başına bütün modül için runtime yetkisi değildir.
Keşif kararı 3: parent — 521 yerel ref aynı pack yolunu içeriyor; dört farklı tarihsel künye ayrı sürümlerdir. Bu521pack içeriğinin tümü veya canlı iş kapsamı okunmuş sayılmaz. Gerçek F/G3 pack0fe3 ready-for-dev/approved ve owner3af bağı bu işin kaynağıdır. Tarihsel ownerTBD yeni sahip ataması doğurmaz.
Keşif kararı 4: yeni — kapsam dışı. HR case-management5063 yalnız ad benzerliğidir. PVG parent/FU ilişkisi gösterilmedi; HR modülü/ID/scope veya sahibi önerilmiyor. XMC dışında hiçbir dosyaya dokunulmaz.
Keşif kararı 5: parent — Mevcut PVG5011 route ailesi MOD-0230 bağlamıdır. R3 Gateway/ocelot veya gerçek servis portuna dinleme yazımı açmaz.
Keşif kararı 6: parent — İlk PVG keşif işi mevcut üst bağlamdır; yeni inceleme veya modül kimliğiyle mükerrer iş yaratılmaz.
Keşif kararı 7: parent — Var olan uygulama/eksik incelemesi aynı canonical modüldedir. Tarihsel INSPECTED kaydı yeni source/çalışma yetkisi değildir.
Keşif kararı 8: parent — Operasyonel runtime için ayrı sahip kararı bekleyen iş korunur; R3 dış test gözlemcisi yöntemidir, operasyon açmaz.
Keşif kararı 9: child — Sürüm/eşzamanlılık INTEGRATED alt teslimi korunur. Store veya version davranışı bu observer işinin dışındadır.
Keşif kararı 10: child — Alım alanlarının INTEGRATED teslimi korunur; yeni DTO/alan/ürün davranışı yoktur.
Keşif kararı 11: child — Eski host/configuration işi SUPERSEDED kalır; mevcut ardılları varken eski WP yeniden dağıtılmaz.
Keşif kararı 12: child — Gateway ACCEPTED kaydı korunur; altı tarihsel ACCEPTED sürüm-bağı engeli açık kalır. Bu R3 yeni Gateway kabulü değildir.
Keşif kararı 13: child — Host startup/readiness ACCEPTED kaydı korunur; host veya dependency ret davranışı değişmez ve eski kanıt yeni kaynak sonucu sayılmaz.
Keşif kararı 14: child — Configuration scan ACCEPTED kaydı korunur. Scanner değişmez; frozen F Windows test gövdesinin yalnız onaylı sekiz scratch kusuru ileride ayrı ölçülür.
Keşif kararı 15: child — Yetkisiz API ret teslimi INTEGRATED; endpoint/auth yüzeyi ve yetki guardları değişmez.
Keşif kararı 16: child — Boş ASPNETCORE_ENVIRONMENT host davranışı ACCEPTED korunur; yeni startup veya runtime sonucu çıkarılmaz.
Keşif kararı 17: child — İzin anahtarı INTEGRATED baseline; permission/seed/grant yazımı bu R3 kapsamına girmez.
Keşif kararı 18: child — Operational approval-reference ACCEPTED kaydı korunur; eski onay/ref bu ölçümün veya ürünün operasyon GOsu değildir.
Keşif kararı 19: child — JWT/kiracı sınırı INTEGRATED alt iştir. Tenant/auth üretim kaynağı ve regresyon yükümlülükleri korunur.
Keşif kararı 20: child — Ekran temeli INTEGRATED alt iştir; view/layout/menu/frontend uygulaması açılmaz.
Keşif kararı 21: child — Options ACCEPTED işi korunur; Options/E4 ve S86 ardıl kanıtı ayrıdır. R3 teknik E2 parent kabulü değildir.
Keşif kararı 22: child — Eski alan-girdi işi REWORK kalır; mevcut INTEGRATED R1 varken eski kimlik yeniden açılmaz.
Keşif kararı 23: child — DTO/köprü düzeltmesinin INTEGRATED ardılı korunur; ACL observer yöntemi bu işi tekrarlamaz.
Keşif kararı 24: child — Form doğrulama INTEGRATED alt işi korunur; kaynak kapsamı forma yayılmaz.
Keşif kararı 25: child — Eski kalıcı depo işi REWORK kalır; onun INTEGRATED R1 ardılı baseline olarak korunur.
Keşif kararı 26: child — Kalıcı depo INTEGRATED ardılı korunur. Tarihsel F full-suite35Mongo yükümlülüğü store ürünü edit izni değildir.
Keşif kararı 27: child — Kapalı katalog INTEGRATED işi korunur; katalog/manifest/menu veya operational açılış değişmez.
Keşif kararı 28: child — Triyaj bağlama INTEGRATED teslimi korunur; endpoint/field-policy bu işte yazılmaz.
Keşif kararı 29: parent — DL-12 IN_PROGRESS ve requiredE4 korunur. R3 yalnız AC45 teknik gözlem hazırlığıdır; parent ACCEPTED/Done veya canlı kullanım kararı değildir.
Keşif kararı 30: parent — Asıl PREP-WIN INTEGRATED normal depends_on kaynak bağıdır; mevcut Windows R1 authorF ve normal GREEN ayrı IN_PROGRESS ardılıdır. Eski iş yeniden dağıtılmaz.
Keşif kararı 31: child — Web hazırlığı INTEGRATED ayrı alt iştir; alias/Node/CI işi R3e taşınmaz.
Keşif kararı 32: child — Backend/API INTEGRATED teslimi korunur; handler/store/field-policy kodu değişmez.
Keşif kararı 33: child — Yedi dil resource teslimi INTEGRATED; resx/SharedResource veya yeni metin kapsamı yoktur.
Keşif kararı 34: child — Lossless Edit INTEGRATED teslimi korunur; frontend yeniden uygulaması yapılmaz.
Keşif kararı 35: child — Rev22 PageCode/view INTEGRATED işi ayrıdır; yeni view/CI/workflow/yardım metni değişikliği yoktur.
Keşif kararı 36: child — İlk producer işi REWORK tarihçedir. R3 NEG observer işi bu producer WPyi yeniden dağıtmaz.
Keşif kararı 37: child — Producer R1 REWORK korunur; PREP-WIN-R1 ile karıştırılmaz, PS1 uygulaması bu işte yoktur.
Keşif kararı 38: child — Producer R2 REWORK ve bütün eski kaynak/RED/runtime kayıtları korunur. Eski alt ölçümler yeni Mprime/Pprime sonucu değildir.
Keşif kararı 39: child — Producer R3 REWORK tarihçedir; private-profile Collect reçetesi ordinary test profiline kopyalanmaz.
Keşif kararı 40: child — Producer R4 BLOCKED korunur; dış test düzeltmesi otomatik R5 veya ACCEPTED yaratmaz. Sonraki üç literal işi ayrı normal göreve bağlıdır.
Keşif kararı 41: child — PREP-WIN-R1 IN_PROGRESS; frozen authorF için target1/full456/exact35 GREEN vardır. Independent sekiz negatif kapanışı ve normal entegrasyon beklenir; yeni author ürün kodu açılmaz.
Keşif kararı 42: child — Asıl NEG SUPERSEDED, ilk STOP0/8 korunur. Eski failed scratch/out/mutant ve tüketilmiş GO yeniden kullanılmaz; R3ün asıl depends_on bağıdır.
Keşif kararı 43: child — NEG R1 REWORK0/8; SOURCE04 statik hükmünden sonraki ilk GetProcessById edinim hatası ve bütün hamlar korunur. Aynı kök neden R2 ile teşhis edilmiş sayılmaz.
Keşif kararı 44: child — NEG R2 REWORK1/8; SOURCE01 ve tek koşudaki NEG02 listener present-null-path STOP değişmez. Eski v1.0 HIGH ve v1.1 ölçüm kendi sürümlerindedir; bu iş tekrar açılmaz.
Keşif kararı 45: parent — Mevcut R3 PLANNED aynı MOD-0230 DL12 AC45 ardılıdır. Y3@ed30 yöntemi çözer: yalnız örnek bazlı retained-owned TCP atfı, endpoint öncelemesi, çoğul/bozuk aday STOP ve skaler kanıt. G3 ile sekiz yeni girdi/matris bağımsız UYGUN; normal exact prompt/HIGH/registered0 ve ayrı hazırlık/ölçüm GOları bekler. Yeni ürün, dokuzuncu hedef veya yayın yetkisi değildir.

Original discovery report in UTF-8 with LF. The bytes between the fence lines include the LF after the footer. The Keşif line uses the report footer digest. The separate full-file digest includes that footer line.
```text
KEŞİF RAPORU v2
ÖZET bulgular: blueprint 1 · sor 0 · registry 1 · paket 1 · gateway 2 · görev 40 · BİLGİ 0 (eski takma ad; çakışma sayılmaz)
ÖZET açık kararlar (bilgi; onay değil): sahibi belirsiz: MOD-0230-case-intake-triage.md (owner 'TBD')
ÖZET blueprint adayları: MOD-0230 'Case Intake & Triage'
ÖZET domain-config (eşleşen paketlerin klasörü; varlık yalnız HEAD ağacında ölçüldü, paketin kendi ref'indeki durum belirsiz; bu keşif komutu içeriğini incelemedi): execution/domains/pharmacovigilance/domain-config.md (HEAD'de var)
ÖZET paket künyesi: execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md — belirsiz — 4 farklı künye: status ready-for-dev · approval_status - · owner PVG paket sahibi (blob ab75ac456: refs/heads/docs/sce/mvp4-developer-handoff-01, refs/heads/feature/sce/mod-0188-demand-v2-hardening, +147; blob 887a9b7de: refs/heads/feature/sce/mod-0189-correlation-forwarding, refs/remotes/orig…
ÖZET sınır: tam rapor 663 satır; bu özet bilgidir, onay ya da karar değildir; rapor bir arayüzde kesilirse kesilen kısım okunmamıştır ve inceleme kısmidir
sorgu: Case Intake & Triage | kaynak: - | sor: -
araç: .antigravity/scripts/verify_module_id.py sha256 72d27f77dcf4aa6c40cf6bd6c44808fe79b15c9911f4cae835da637e0763368f · depo HEAD c6876a15743a4886c35c81e878ab335f7b261fa7
origin/main: 85e3b1eeca0e04c8089604cb04f85c1227b2c7a8 · son fetch: 2026-11-20T11:31 · uzak durum doğrulanmadı
kaynak blueprint: docs/reference/blueprint/System Capability & Implementation Blueprint - master 8.8.xlsx sha256 edbcb725848f7fe5ee3f143eee3285fd798d9204b4a013c27f704d69fc1a5939 · blob 5623c00b845db64f097d33f49d8f0e289cf1d7e0 · Blueprint_Data 1005 satır · SoR_Map 327 satır
kaynak registry: execution/registries/module-id-registry.md sha256 441ab0da567d71d7991478d63e69f72ebdbe7bde32f29052b0fb51dcae0fcf32 · blob f948be688082b9c1b2a4013ae405bed2dc8547d3 · 287 satır
kaynak paketler: 581 ref (0 ref'te execution/domains yok) · 266 farklı execution/domains ağacı · 391 paket yolu · ref-listesi-sha256 682252717be56e562dbbef8ad47eec6cc0d38f18a058aa6999bf769a9e69d9a9 (ref adı ve commit SHA'sı satırları; liste raporun sonunda)
kaynak paket-künyeleri: 852 farklı paket blob'unun künye id'si ortak okuyucuyla okundu (yalnız tekrar ya da gizlenme için; iş kapsamı okunmadı); künyesiz paket dosya adından eşleşir
kaynak gateway: origin/main 85e3b1eec:gateway/Diten.ApiGateway/ocelot.json sha256 0ca0bc5f02d507b5ca928aee955510063243978e5a0cfef30cd4a0446bb0f674 · blob 2661f2c4f5757bae9f973780bdd4c421d887bf21 · 136 kaynak
kaynak görev-kaynak-kaydı: execution/delivery/ct-queue-registry.tsv sha256 2c640d1c173eb8062eb4740e07c478d5443d39688e4bad908ffd5fbdfa6df7ff · blob 8e8304f883d53fdd10d39ab383ffc4fc281a6f85
kaynak görev-kaynağı: docs/roadmap/plans/mvp6-process-pilot-01/CT-QUEUE.tsv sha256 b4e5774ca0c5a13ef6de7fe100a391b41515d12255befa7427337e9fed49bd8d · blob 6457aca1d280063681a9c3c9ba632fe668e90cdf
kaynak görev-kaynağı: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv sha256 0d332a16348f970ee751ba7c33d6622b904bd84091081db106a8641a1b6b25a5 · blob 4cf5bd337952bafff035b7b56c7c7e2a9c50ea1d
kaynak görev-kaynağı: execution/domains/platform-shared-services/work-packs/CT-QUEUE.tsv sha256 959a03f272619846252a0b2692dec775063035ebb4cad6fd69498e4cee331973 · blob 04ab7eb79e55d60033eb1e89d2797bfdc7ad4bdc
kaynak görev-kaynağı: docs/roadmap/plans/erp-finance-legal-module-intake-01/CT-QUEUE.tsv sha256 49bdbb5634febabdf83418053bb60f3b36160409277f85a37c634668de335865 · blob 6314fb20625d16a95ba0b01e8d136faf3bc127b5
kaynak görev-kaynağı: execution/domains/supply-chain-execution/work-packs/mvp5-wms/CT-QUEUE.tsv sha256 74162e84371a51a49442a7c885b907ed7ce9f3a76e672012347c59ef81a12d4e · blob 78e765ffd027d3b09121dec682f3ae1baeb1b922
kaynak görev-kaynağı: execution/domains/platform-shared-services/work-packs/workflow/CT-QUEUE.tsv sha256 c25fd085cafe6b130c30e9e3f7f601700d0e2f1557c0eeb5eadb77824cbf3837 · blob 38c1903728ce35c36105bf72a3dfb780d8892c51
kaynak görev-kaynağı: execution/domains/human-capital-management/work-packs/hcm-employee/CT-QUEUE.tsv sha256 a5f727f8d991cff46510563d193344e93c24089c91fb79eb5414e1d1b5e64f77 · blob 0cae70409fd3a9863d7accf0c590aec74cc0588c
kaynak görev-kaynağı: execution/domains/human-capital-management/work-packs/hcm-leave/CT-QUEUE.tsv sha256 3cd07e81eb4240ef74b4d19f35a5803f3046dcd9b023546cb9128007411add63 · blob 7e6f03bf95acc53e300c6a33a58c48fbc71864a5
kaynak görev-kaynağı: execution/domains/management-governance/work-packs/meetings/CT-QUEUE.tsv sha256 f0e06af852a25db20a07c73f675f00330678e0dd144c3203ee8f0fe9d36865a7 · blob 92a50843da161e560280fc991e73abb0ff7ba9ff
kaynak görev-kaynağı: execution/domains/master-data-management/work-packs/CT-QUEUE.tsv sha256 3c1e365052591f9147425c7fcc34e1bb651e2a5b65bdf1eaa6ea2119209feb66 · blob 401fed37302a64fe3126711e16fada78772096ee
kaynak görev-kaynağı: execution/domains/platform-shared-services/work-packs/auth/CT-QUEUE.tsv sha256 39ed446ef1f51666262f9c69063a311f70b29c84282bfb73996fa81be375afb2 · blob cca556683071bcd6b8278ba5750eac47193b9643
kaynak görev-kaynakları: execution/delivery/ct-queue-registry.tsv · 11 kayıtlı kaynak okundu
BULGU blueprint: MOD-0230 'Case Intake & Triage' (6) Regulated Life-Sciences Extensions / Safety Case Operations) — ad benzer; veri nesneleri: Safety Cases
BULGU registry: MOD-0230 'Case Intake & Triage' (ready-for-dev)
BULGU paket: execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md — 521 ref'te (refs/heads/chore/ct/pvg-acl-neg-01, refs/heads/chore/ct/pvg-acl-neg-g2-01, refs/heads/chore/ct/pvg-ct-01, … +518)
BULGU gateway: 'hr-case-management' → servis port(lar)ı 5063
BULGU gateway: 'pv-case-intake-triage' → servis port(lar)ı 5011
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv PVG-M1-01 [INSPECTION_REQUIRED] Keşif kararları: MOD-0230 Case Intake & Triage, MOD-0231 Case Processi
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv PVG-M1-02 [INSPECTED] MOD-0230 Case Intake & Triage — yapılmış ama bitmemiş (API, bellek içi
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv PVG-M1-03 [INSPECTION_REQUIRED] MOD-0230 Case Intake & Triage — operasyonel runtime için açık sahip on
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL2A [INTEGRATED] MOD-0230 DL-2 (kısım A) — kayıt sürümü ve eşzamanlılık: IPvgIntakeDraf
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL2B [INTEGRATED] MOD-0230 DL-2 (kısım B) — alım alanlarının ölçülebilir kısmı (AL-1…AL-
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL3 [SUPERSEDED] MOD-0230 DL-3 — host açılışı ve yapılandırma: Program.cs, PvgServiceAp
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL8 [ACCEPTED] MOD-0230 DL-8 — Gateway: ocelot.json içindeki dört MOD-0230 route gird
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL3A [ACCEPTED] MOD-0230 DL-3 (kısım A) — host açılışı: üretim benzeri açılışta beş zo
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL3B [ACCEPTED] MOD-0230 DL-3 (kısım B) — yapılandırma taraması: commit edilmiş yapıla
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL4A [INTEGRATED] MOD-0230 DL-4 (kısım A) — API: AC-7 yetkisiz çağıran doğrulama kodu al
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL3C [ACCEPTED] MOD-0230 DL-3 (kısım C) — host: boş ASPNETCORE_ENVIRONMENT = Productio
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL6 [INTEGRATED] MOD-0230 DL-6 — izin anahtarı ailesi: PvgIntakeDraftApplicationService
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL3D [ACCEPTED] MOD-0230 DL-3 (kısım D) — host: Pvg:Runtime:OperationalRuntimeAuthoriz
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL4B [INTEGRATED] MOD-0230 DL-4 (kısım B) — API: servis JWT doğrular, kiracı X-Tenant-Id
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL7A [INTEGRATED] MOD-0230 DL-7 (kısım A) — ekran temeli: AC-1 _LayoutTenantShell, AC-2 
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL4D [ACCEPTED] MOD-0230 DL-4 (kısım D) — API: salt okunur GET /api/v1/pv-case-intake-
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL7B [REWORK] MOD-0230 DL-7 (kısım B) — AC-32 alan girdileri: ürün listesi (elle), f
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL7B-R1 [INTEGRATED] MOD-0230 DL-7 (kısım B, düzeltme 1) — kök neden: köprü camelCase üreti
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL7C [INTEGRATED] MOD-0230 DL-7 — form ekranı doğrulamasının açık kalan bulguları: sayfa
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL10 [REWORK] MOD-0230 DL-10 — yapı/test kalıcı deposu (AC-13, AC-35): ayrı Persiste
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL10-R1 [INTEGRATED] MOD-0230 DL-10 (düzeltme 1) — reddedilen kalıcı depo tesliminin dar dü
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL11 [INTEGRATED] MOD-0230 DL-11 — kapalı katalog kaydı (AC-36, AC-37): PvgService açılı
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL4E [INTEGRATED] MOD-0230 DL-4 (kısım E) — AC-39 (G-24): triyaj sonucu formun gönderdiğ
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL12 [IN_PROGRESS] MOD-0230 DL-12 - rev21 approved scope; both PREPs and registry indepen
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL12-PREP-WIN [INTEGRATED] MOD-0230 DL-12 — Windows test hazırlığı: donmuş iki harness/guard test
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL12-PREP-WEB [INTEGRATED] MOD-0230 DL-12 — sınırlı Web alias/Node-jsdom gerçek MVC-PVG-store tes
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL12-BE [INTEGRATED] MOD-0230 DL-12 - backend/API: update snapshot/editability/policy order
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL12-L10N [INTEGRATED] MOD-0230 DL-12 - seven page RESX resources, only DraftNotEditable key;
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL12-FE [INTEGRATED] MOD-0230 DL-12 - lossless Edit prefill and full replacement through ac
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL7-CI-VIEWS-01 [INTEGRATED] MOD-0230 DL-7 — rev22 four existing PVG views only their PageCode assi
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-S86-PRODUCER-01 [REWORK] MOD-0230 S-86 — yeni Windows kanıt üreticisi: yalnız audit measure-nat
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-S86-PRODUCER-01-R1 [REWORK] neden: kod — S-86 tek measure-native.ps1 dosyasında kabul edilen 4 HIG
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-S86-PRODUCER-01-R2 [REWORK] neden: kod — aynı v3 tek measure-native.ps1 içinde normal stop kimlik/
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-S86-PRODUCER-01-R3 [REWORK] neden: kod — Windows SDK child env dört nonsecret OS dizini, hizalı öz
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-S86-PRODUCER-01-R4 [BLOCKED] neden: kod — Check-Refusal ortak2b/6b gözlenen codes adını ayır ve mev
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL12-PREP-WIN-R1 [IN_PROGRESS] MOD-0230 DL-12 — neden: kod — R4 sabit kaynağında Windows SDDL restore
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL12-ACL-NEG-01 [SUPERSEDED] MOD-0230 DL-12 AC-45 — donmuş author F için sekiz bağımsız scratch neg
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL12-ACL-NEG-01-R1 [REWORK] neden: kod — MOD-0230 AC45 dış observer kimlik edinim/tanı R1; aynı se
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL12-ACL-NEG-01-R2 [REWORK] neden: kod — MOD-0230 DL-12 AC45 dış observer yalnız iki Owned PID ara
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL12-ACL-NEG-01-R3 [PLANNED] neden: kod — MOD-0230 AC45 dış observer taze TCP satırında kesintisiz 
olası açıklamalar: üretici-tüketici ilişkisi · eski takma ad · onaylı devir · eski dal
EKSİK: bu makinede bulunmayan ya da son fetch'ten sonra itilen dallar görülmedi
EKSİK: commit edilmemiş ya da başka makinedeki işler görülmedi
EKSİK: kayıtlı olmayan görev kaynakları (sohbetler, notlar) görülmedi
EKSİK: paket iş kapsamı okunmadı — paketler dosya adından (kimlik ve ad) eşleştirildi; künyeden yalnız id, tekrar ya da gizlenme için okundu
İNCELENEN REF'LER: 581
ref: c7d550e0d70c790dec042a941f66d596200f302c refs/heads/chore/ct/pvg-acl-neg-01
ref: c194df82d92bc55113375a0f444f2ecd7097898d refs/heads/chore/ct/pvg-acl-neg-g2-01
ref: c6876a15743a4886c35c81e878ab335f7b261fa7 refs/heads/chore/ct/pvg-ct-01
ref: 0c73037f7ca9fe9e9f11f3e3b3ac2a8cd1474abf refs/heads/docs/sce/mvp4-developer-handoff-01
ref: 730a7fa1f27e88b5af6a23e8885414b4ffc7828b refs/heads/feature/mvp3-bom-routings
ref: c7d550e0d70c790dec042a941f66d596200f302c refs/heads/feature/pvg/mod-0230-acl-neg-01
ref: c7d550e0d70c790dec042a941f66d596200f302c refs/heads/feature/pvg/mod-0230-acl-neg-02
ref: c7d550e0d70c790dec042a941f66d596200f302c refs/heads/feature/pvg/mod-0230-acl-neg-03
ref: c7d550e0d70c790dec042a941f66d596200f302c refs/heads/feature/pvg/mod-0230-acl-neg-04
ref: c7d550e0d70c790dec042a941f66d596200f302c refs/heads/feature/pvg/mod-0230-acl-neg-05
ref: c7d550e0d70c790dec042a941f66d596200f302c refs/heads/feature/pvg/mod-0230-acl-neg-06
ref: c7d550e0d70c790dec042a941f66d596200f302c refs/heads/feature/pvg/mod-0230-acl-neg-07
ref: c7d550e0d70c790dec042a941f66d596200f302c refs/heads/feature/pvg/mod-0230-acl-neg-08
ref: c7d550e0d70c790dec042a941f66d596200f302c refs/heads/feature/pvg/mod-0230-acl-neg-r1-01
ref: c7d550e0d70c790dec042a941f66d596200f302c refs/heads/feature/pvg/mod-0230-acl-neg-r2-01
ref: 02ea69de4fe487b500f5054a3091ddfeff497abf refs/heads/feature/pvg/mod-0230-acl-neg-r2-g2-01
ref: 02ea69de4fe487b500f5054a3091ddfeff497abf refs/heads/feature/pvg/mod-0230-acl-neg-r2-g2-02
ref: 02ea69de4fe487b500f5054a3091ddfeff497abf refs/heads/feature/pvg/mod-0230-acl-neg-r2-g2-03
ref: 02ea69de4fe487b500f5054a3091ddfeff497abf refs/heads/feature/pvg/mod-0230-acl-neg-r2-g2-04
ref: 02ea69de4fe487b500f5054a3091ddfeff497abf refs/heads/feature/pvg/mod-0230-acl-neg-r2-g2-05
ref: 02ea69de4fe487b500f5054a3091ddfeff497abf refs/heads/feature/pvg/mod-0230-acl-neg-r2-g2-06
ref: 02ea69de4fe487b500f5054a3091ddfeff497abf refs/heads/feature/pvg/mod-0230-acl-neg-r2-g2-07
ref: 02ea69de4fe487b500f5054a3091ddfeff497abf refs/heads/feature/pvg/mod-0230-acl-neg-r2-g2-08
ref: c194df82d92bc55113375a0f444f2ecd7097898d refs/heads/feature/pvg/mod-0230-acl-neg-r3-g3-01
ref: c194df82d92bc55113375a0f444f2ecd7097898d refs/heads/feature/pvg/mod-0230-acl-neg-r3-g3-02
ref: c194df82d92bc55113375a0f444f2ecd7097898d refs/heads/feature/pvg/mod-0230-acl-neg-r3-g3-03
ref: c194df82d92bc55113375a0f444f2ecd7097898d refs/heads/feature/pvg/mod-0230-acl-neg-r3-g3-04
ref: c194df82d92bc55113375a0f444f2ecd7097898d refs/heads/feature/pvg/mod-0230-acl-neg-r3-g3-05
ref: c194df82d92bc55113375a0f444f2ecd7097898d refs/heads/feature/pvg/mod-0230-acl-neg-r3-g3-06
ref: c194df82d92bc55113375a0f444f2ecd7097898d refs/heads/feature/pvg/mod-0230-acl-neg-r3-g3-07
ref: c194df82d92bc55113375a0f444f2ecd7097898d refs/heads/feature/pvg/mod-0230-acl-neg-r3-g3-08
ref: c97efc9b3683f90dfa09650f9be875deb9b26cfc refs/heads/feature/pvg/mod-0230-acl-restore-r1
ref: 67005d85137f61ffe8c24eabb46bcd2cf15b9d87 refs/heads/feature/pvg/mod-0230-dl12-be
ref: fbcb33533daacb9ae5b3b215736ad14d2b466c11 refs/heads/feature/pvg/mod-0230-dl12-fe
ref: 43f856f22f0549be1d61fab09d40086b755661ba refs/heads/feature/pvg/mod-0230-dl12-l10n
ref: 15791333afa89e447210b8d877dc5407693e9b5b refs/heads/feature/pvg/mod-0230-dl12-prep-web
ref: 58920519a17e8f4c085738642b33e36689bc8fee refs/heads/feature/pvg/mod-0230-dl12-prep-win
ref: fee7d0132e3862ded7025465e311f263e068f7aa refs/heads/feature/pvg/mod-0230-dl12-prep-win-r2
ref: 7dbdfd4f47f8361319c1c3f533036ad43a867f71 refs/heads/feature/pvg/mod-0230-dl12-registry
ref: 3af28aa145ee175d82ec8f0b188f2eee46b6d4ff refs/heads/feature/pvg/mod-0230-r22-page-help
ref: ba132012ef03c1b9c55c754c2b3e2406727106c0 refs/heads/feature/pvg/mod-0230-r22-shared-ci
ref: f916846ffc897187b02e995588ba699e0dde62a3 refs/heads/feature/pvg/mod-0230-s86-producer
ref: b0d409fa7cc26e9606a326c3075ef05c7b03c015 refs/heads/feature/pvg/mod-0230-s86-producer-r1
ref: c77ddc0b14eacbdc6e97379d0bcea039aa7743a0 refs/heads/feature/pvg/mod-0230-s86-producer-r2
ref: f3e5422b1e7741bc0d61329c6eed108b7ba2a737 refs/heads/feature/pvg/mod-0230-s86-producer-r3
ref: edb7fc2cb3e9338e5f5e4d708249e9a3c4368a66 refs/heads/feature/pvg/mod-0230-s86-producer-r4
ref: 22d30cc75b75215c6efc3094cebe0ef9c0c470b6 refs/heads/feature/pvg/mod-0230-s86-verification
ref: 22d30cc75b75215c6efc3094cebe0ef9c0c470b6 refs/heads/feature/pvg/mod-0230-s86-verification-r3
ref: 22d30cc75b75215c6efc3094cebe0ef9c0c470b6 refs/heads/feature/pvg/mod-0230-s86-verification-r4
ref: 9bd834404de99417a1b8d0387c7e7a20d9e90369 refs/heads/feature/sce/mod-0188-demand-planning
ref: 04e7b0e19deae6dfa68467441c6ddb6681f400bf refs/heads/feature/sce/mod-0188-demand-v2-hardening
ref: 2744d521697b52a2c56d739af79973ab03232e95 refs/heads/feature/sce/mod-0188-demand-v2-intent
ref: 4c2b1aba4d96e53aa7d74e475c6f60581c34ad1f refs/heads/feature/sce/mod-0188-evidence
ref: 72d00448f4f6caf4e901e2ca31693970b8506ade refs/heads/feature/sce/mod-0188-outbox-hardening
ref: df76d148bd6ebac08c018d7cdbb405d254995f3d refs/heads/feature/sce/mod-0188-outbox-index-followup
ref: d722bed97bd7e2babdc94f439def57bf6fb551cd refs/heads/feature/sce/mod-0188-product-master-uom
ref: d0a7016fb58b365653c4cd4de5a3400ae90811b5 refs/heads/feature/sce/mod-0188-uom-pack-revision
ref: c0e025d46ac394acc07a0be9f8108ad8702b115a refs/heads/feature/sce/mod-0189-0191-nav-phase1-fix
ref: 80edbfb812e1efdd7fde2f528e888eef6d89a513 refs/heads/feature/sce/mod-0189-bound-run-contract
ref: 71700e32a7ee0b394152bcff4bb6b1d9e54c80d2 refs/heads/feature/sce/mod-0189-correlation-forwarding
ref: 802c1f19fb8ece687d12c1006fef2154bf8d6f2a refs/heads/feature/sce/mod-0189-current-week-fix
ref: f7b1dd965a04adb8615313f377127a723a0beb3b refs/heads/feature/sce/mod-0189-mrp-core
ref: 9c7ee5de58024d21eec0ca9a27271f026e8bf375 refs/heads/feature/sce/mod-0189-mrp-replenishment
ref: 836e3d6cb2dfe945829bb72495a2aae4d65426e8 refs/heads/feature/sce/mod-0189-safety-stock-consumer
ref: f38bc3784e25bd8c2a805916b4ef40a872f212e8 refs/heads/feature/sce/mod-0191-activation-override-ui-scope
ref: 189128a6722ae35c4818773e30d869d1d52d90dd refs/heads/feature/sce/mod-0191-effective-quantity
ref: 1eb196a94d5423ac2b438046e5d1ad0be44358c7 refs/heads/feature/sce/mod-0191-safety-stock-optimization
ref: ff3ca9b3c33301b8fc706ac26eacc3a96bd51ac9 refs/heads/feature/sce/mvp4-date-stable-tests
ref: 1afd378435a2c839f39a249f0dcd74c028935817 refs/heads/feature/sce/mvp4-integration-wave2
ref: 039877ee3bd73b46cf61581974e5b60aa9eaa3b4 refs/heads/main
ref: eb5195be04f19a799e23812db67affb45ba494b9 refs/remotes/origin/archive/pc2/backup/20260829-1253_fu23_pre_rebase
ref: 2f2cf7cd0ce243abe11b36ee3e38892cc2604414 refs/remotes/origin/archive/pc2/codex/fg-writer-dependency-review-20260913
ref: 10a268a2e1c42e48753cd1081c2ad8f15a469ba9 refs/remotes/origin/archive/pc2/codex/p5-entitlement-command-20260929
ref: 2e9ad4d1e75a7e114d464f1a5435ac8588c5e52f refs/remotes/origin/archive/pc2/codex/p5-selected-audit-20260929
ref: bdc39c86f4f9622ba713551a524ad97b17e8720e refs/remotes/origin/archive/pc2/codex/product-five-release-readiness-20260913
ref: e7189ba4d6a86f7073ece62a58e5eeab1c5c2114 refs/remotes/origin/archive/pc2/codex/product-pv-delivery-integration-20260907
ref: 33792201e86a6208e0c09e10e1a320c2b52ac6ba refs/remotes/origin/archive/pc2/feature/mdm/dcp-006-product-regulatory-pv-readiness
ref: e97f647cc15bb46acfffe790050e116315a2096b refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-audit-consumer-delivery
ref: f68e5c6d120629ea2958b77cfc140ee52c04e0eb refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-dcp-backlog
ref: 9f3254390cae3b9b76b435776b4ae9061fa17aef refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-delegated-maker-gateway-compatibility
ref: d2d655fd70b82ba9395e32b5b5c1a201ce74e189 refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-first-gsku-lifecycle
ref: 7dd8b91bc34851ffb8258308f1cfbfc7508f6459 refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-fu01-abb-workcenter
ref: f68e5c6d120629ea2958b77cfc140ee52c04e0eb refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-fu01-product-abbreviation-register
ref: b64b3dc8d5e83f6d8cc5e9a39fab7e8a91cfe0ac refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-fu03-delivery
ref: d296b43516e917f315368fdf5e950f088a36f218 refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-fu03-integration
ref: c8e2b6b79b56c79b68e67cf4815a5a994888d3ce refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-global-product-lifecycle
ref: 615cb9d89854a901e399390026ff60450adceb28 refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-global-product-lifecycle-api
ref: 1daf65d18621be300473c68c27fa51b4fb73aff6 refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-global-product-workflow-consumer
ref: a9d8cd8fbc34b1254c7035cfed55a9811025c387 refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-gsku-child-admission-retirement
ref: 8affaa00a4071f2d3ad67102426694890eff5979 refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-gsku-lifecycle-api
ref: 69896a5f22df68a74a8c417f0f32168be09ae002 refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-lsku-lifecycle
ref: 9783b53c9b8f03d7c5a4048bedd6ebe6375321a9 refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-lsku-replica-ping-remediation
ref: bb9ce94d0ca3d4520f3d1555d284cbe3f8219f25 refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-product-identity-final-integration
ref: ace6d1937c938bea720195a3a011b7c672ce6bef refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-product-identity-lifecycle-workcenter-plan
ref: 23c0f21839ed8b6df77625e6c4f40fc11b1cb194 refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-product-item-sku-master
ref: 8f669de1fcf99c050e0ee92e8166485cec427790 refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-product-lifecycle-ui
ref: 9f6b999b45b9c45fa307ba7bddecca11f4df1b61 refs/remotes/origin/archive/pc2/feature/mdm/mod-0290-product-scope-integration
ref: af0432c62c8c695b9f0b2e2b641a8559136c74aa refs/remotes/origin/archive/pc2/feature/mdm/product-identity-lifecycle-integration
ref: 8cc92a4101525054fdec528c9cf4c7ab177726bf refs/remotes/origin/archive/pc2/feature/pss/mod-0018-fu16-brand-product-registration-mapping
ref: 417ec2560c3b21a837815fabcced19d7d104f1e7 refs/remotes/origin/archive/pc2/feature/pss/mod-0018-fu21-trusted-legal-entity-scope
ref: de3187437927dfc50857e10d0b07c8abe298d163 refs/remotes/origin/archive/pc2/feature/pss/mod-0018-fu23-product-identity-lifecycle-permissions
ref: 14730a06b3dd6ae6bfd8d45dcc8a88384cf2898e refs/remotes/origin/archive/pc2/feature/pss/mod-0018-fu24-fu26-governance-reconciliation
ref: 096034ae4a9156c9463881370214c228598b7316 refs/remotes/origin/archive/pc2/feature/pss/mod-0021-fu01-r1-integration
ref: dc77a468d26907fc7257f3b69c6c155fb866631a refs/remotes/origin/archive/pc2/feature/pss/mod-0021-fu01-trusted-durable-source-audit-intent-ingestion
ref: 635ef04f27ec0b5c93390271d6cebd2884fb7ce3 refs/remotes/origin/archive/pc2/feature/pss/mod-0021-fu02-audit-outbox-temporal-storage-hardening
ref: a3d822b93b0a8d5eb6b46b49972c94975506a66f refs/remotes/origin/archive/pc2/feature/pss/mod-0021-fu02-audit-temporal-inventory-drift
ref: 28047a49ed6580c4fe9bf2aeb3501cbd0e54c6c5 refs/remotes/origin/archive/pc2/feature/pss/mod-0023-fu02-start-authorization
ref: 1af053ae8984cde78bd886180616612f923be36b refs/remotes/origin/archive/pc2/feature/pss/mod-0023-fu02-terminal-evidence-hardening
ref: 782b19f75b80cd54990a12589a0978cd871ade11 refs/remotes/origin/archive/pc2/feature/pss/mod-0023-fu03-closure-projection-reconciliation
ref: 0bf54703cc13a49d0551a991ebdfe405071e9c9d refs/remotes/origin/archive/pc2/feature/pss/mod-0023-fu04-port
ref: 8998103bf3cda83a8742f433021c167bc3179cbf refs/remotes/origin/archive/pc2/feature/pss/mod-0033-fu02-service-identity-token-issuance-foundation
ref: 87dd852fbe05280b664aea0ea53f64dbb80ce936 refs/remotes/origin/archive/pc2/feature/pss/mod-0033-fu02-workflow-audience
ref: f68e5c6d120629ea2958b77cfc140ee52c04e0eb refs/remotes/origin/archive/pc2/feature/pss/mod-0048-fu01-reference-data-provider
ref: 6e81da661d8c9489a2bf4b3c513e372489aae796 refs/remotes/origin/archive/pc2/feature/pss/pss-012-brd-mongo-profile
ref: f68e5c6d120629ea2958b77cfc140ee52c04e0eb refs/remotes/origin/archive/pc2/feature/pv/kurulum-dogrulama
ref: 6232d0b612d93c971d3269d40f2652df11aa8a2e refs/remotes/origin/backup/crm-content-visit-e2e-presync-20261006
ref: a707c3ce55fa2ced3ee92155daf846fbc6432816 refs/remotes/origin/backup/test-crm-e2e-presync-20261016
ref: 72379b03f764128a61bef385bd767e1eb5bfbc50 refs/remotes/origin/backup/test-crm-e2e-presync-20261019
ref: 63127ed1e3c65d1fd944de9a29791b1cc108a01f refs/remotes/origin/chore/agents/agents-size-01
ref: b163b718491a481c421c17e9f94592db888edd05 refs/remotes/origin/chore/agents/agents-size-02
ref: f978b4d54d2fb21190aa6d24cd58ab89dcbff9f3 refs/remotes/origin/chore/agents/approval-exception-01
ref: f65718ece11c6e9043700104167e864e5b941d65 refs/remotes/origin/chore/agents/backlog-istek-01
ref: 8880f3b1599885663fd857e38a4c80596a41ad87 refs/remotes/origin/chore/agents/codeowners-k3-01
ref: 16f7123b81a059796ec20e00c2be03c080205cfb refs/remotes/origin/chore/agents/ct-apr-03
ref: 7b2652ece7308e2d67ea59eff3c8cf2b6a27e452 refs/remotes/origin/chore/agents/ct-apr-04
ref: 4ef08d10a109a475f1ce338a3cfdc1798a9d3fe4 refs/remotes/origin/chore/agents/ct-apr-05
ref: a01f2dee4f641919a28667ce4825633ee81b7a97 refs/remotes/origin/chore/agents/ct-apr-06
ref: 0ce64cb176c4829a393e46f57f1b0bba851ec79c refs/remotes/origin/chore/agents/ct-close-01
ref: ff08a1954d495a071e0c901265bb236de5eaf082 refs/remotes/origin/chore/agents/ct-name-01
ref: d09b2371cef707f3212e325fa3b1624e785e2841 refs/remotes/origin/chore/agents/ct-prm-01
ref: 240646539d38cd1f0ce4f3278fd270cde8a39673 refs/remotes/origin/chore/agents/ct-rep-01
ref: 57f8234c35bd43aa6f308f7616df696faf5dbbd6 refs/remotes/origin/chore/agents/ct-route-01
ref: fc8b138e10e9d6178116d19ab44e78706af71369 refs/remotes/origin/chore/agents/ct-start-03
ref: 004d25117db22113c29ffc7cd1dd10a1a505060a refs/remotes/origin/chore/agents/ct-start-04
ref: 3a61fe823eb3b04e9fb4c45f0c2bfb59e32189d6 refs/remotes/origin/chore/agents/ct-start-05
ref: 2e284aae26b23c6341ddc0813afdb1514b60a57e refs/remotes/origin/chore/agents/ct-start-06
ref: ee41035a920f7a92580cc1f320121a60edfc02b4 refs/remotes/origin/chore/agents/ct-start-07
ref: 5561751471edd0b471569eaaa0620d56c8fbf626 refs/remotes/origin/chore/agents/ct-start-08
ref: c370baf5b921f9b59d0142b0577f15025af6b57a refs/remotes/origin/chore/agents/ct-start-09
ref: d00aac7fb6d5a451500672691f4a12d7dd04b2d3 refs/remotes/origin/chore/agents/ct-start-10
ref: f8fc3964890d608a0d392333f667997421283e0a refs/remotes/origin/chore/agents/ct-start-11
ref: 621d2c197fb5c4404623043ae16b58be0d922d52 refs/remotes/origin/chore/agents/ct-start-12
ref: d440b469f10a29ad75f6a9924964561d29f7698e refs/remotes/origin/chore/agents/ct-start-13
ref: daeff9e4b60bb13deea717bea7df7fa1a06bc43e refs/remotes/origin/chore/agents/ct-start-14
ref: bc63816849e6141c61f9f87b6b50e65c14e365d4 refs/remotes/origin/chore/agents/ct-start-15
ref: 00462f3b5f74cbf81a0bd5d55e2c10608a9ac7d0 refs/remotes/origin/chore/agents/ct-trk-02
ref: 7ad6c78676464f24337fa03c2b8eb1a2ed7e6d1c refs/remotes/origin/chore/agents/docs-path-01
ref: 7c7b08eecb35ede156fb3d56bd275eea120c85f9 refs/remotes/origin/chore/agents/i1a1-instruction-fixes
ref: e66404988c8108c93209f16597b677cc3acbfc34 refs/remotes/origin/chore/agents/i5a-agent-loading-pilot
ref: d44a5b7113224bb955046b0d9a467f7b0bb89833 refs/remotes/origin/chore/agents/i5b-release-01
ref: 0059528963fc1c556406ecc2814a56c23ac53787 refs/remotes/origin/chore/agents/pr-load-01
ref: 598b7fdf4ee4a913d40c979cf85c6b1777a5ac45 refs/remotes/origin/chore/agents/pr-lookup-fallback-01
ref: 3bf4e6d61b122d1af481477ce8ff426e2a0a88ed refs/remotes/origin/chore/agents/pr-only-when-required-01
ref: e4135958660cfa9edda03329f92f4b0b6d114bcf refs/remotes/origin/chore/agents/report-template-01
ref: fa5e230b2d004f7a71aac6edddd3440d88c932e5 refs/remotes/origin/chore/agents/review-loop-01
ref: ca65a276a2761840a662e8543b62de38178e415b refs/remotes/origin/chore/agents/rule-window-02
ref: 0af7d6c6d12b3a4e335fd28c22a12a11de98e00f refs/remotes/origin/chore/agents/setup-wave-02
ref: cc931a4a94cf748db5300b020720bb38f7fa5bb9 refs/remotes/origin/chore/agents/slice-deferred-01
ref: e6e870bbe680a85bd54badef7330fdc719509ff6 refs/remotes/origin/chore/agents/speed-01
ref: c65228275e0f5185d6e5e51bac4bcd38672eb2ea refs/remotes/origin/chore/agents/ui-kural-celiski-01
ref: d00eb07a977558cb0c664454f039c01a5f98da60 refs/remotes/origin/chore/agents/ui-kural-tek-adim2-01
ref: af971f27afa1af1e54c47cfc0934de4842027d12 refs/remotes/origin/chore/agents/xmc-writer-01
ref: 1922c0498b9bcbd71ee40ff3c5d9bbe04da6c45e refs/remotes/origin/chore/backlog-bl311-measured
ref: bc5548944639e2f3d850bc18ed058d2fb983c9d5 refs/remotes/origin/chore/backlog-eventing-transport
ref: c527ff35f129521009626a03562765a190ed0033 refs/remotes/origin/chore/backlog-verified-against-code
ref: 912bef6dee2f4a3f9b2dc36cc3458741c668fa89 refs/remotes/origin/chore/blueprint-v7-reconciliation
ref: af7bda6e56bde0e981eaa16d0e56db56a03cf8e2 refs/remotes/origin/chore/ci/service-tests-05
ref: b7ba78de717d6076eda112b6fed26e7321a2f6d0 refs/remotes/origin/chore/ct-round-2
ref: be3e07db8b52a14c8d291e0b67e264981cfde0f0 refs/remotes/origin/chore/ct-small-items
ref: 1b955bea58edb71ae63afa0f94e6499aab3325f9 refs/remotes/origin/chore/ct/approval-mod0181-r8-01
ref: 568e8905877b867dd70b3011fde32f1d8d153dee refs/remotes/origin/chore/ct/approval-mod0262-fu01-r8-01
ref: d13d54d9cb90bd592b3a27485cd8c9813eae9775 refs/remotes/origin/chore/ct/approval-row-mod0220-fu01-01
ref: d2c36f708946ec832a67929bbc7590c021cc06f8 refs/remotes/origin/chore/ct/approval-row-mod0220-s22-01
ref: da1eeb526656c602847f192ed7b16f6da3cdbde4 refs/remotes/origin/chore/ct/approval-row-mod0262-fu01-r8-01
ref: f90283865627fa114359175d976d5f0e4a9740e0 refs/remotes/origin/chore/ct/approvals-mod0023-s17-01
ref: 963c8b0747a70c02f4ef547c393dac6e72add329 refs/remotes/origin/chore/ct/audit-followup-01
ref: 9d774e1759a484d230cc1af5e0a42829c929bad3 refs/remotes/origin/chore/ct/auth-queue-register
ref: bba4f27f872143afdce53f726b6b202e1ffcc8a1 refs/remotes/origin/chore/ct/codeowners-01
ref: ff34f8b63d5b8cc243c6ef3308a1c11465e987d7 refs/remotes/origin/chore/ct/hcm-employee-ct-01
ref: 2cd2d8633688edea8a6919b5a9ca06b97789e921 refs/remotes/origin/chore/ct/hcm-leave-ct-01
ref: b5bd9f5ca60d7846c31bb02029dd0b520aec94e6 refs/remotes/origin/chore/ct/hcm-leave-ct-02
ref: b745d13b77543f646da0086586eda670c105fc40 refs/remotes/origin/chore/ct/mdm-approvals-2026-11-11
ref: 42abc44142671890edd97d5565d4cc2d52156ec2 refs/remotes/origin/chore/ct/mdm-approvals-2026-11-11-b
ref: c5370351ad99f798b61981b16327a4eba1e3b91a refs/remotes/origin/chore/ct/mdm-ct-02
ref: d53e32dce25725ce14ef3b2077e53cc5703dbe97 refs/remotes/origin/chore/ct/mg-ct-01
ref: 868fbb6cb0e90f3dcb8f0eb0b65e86a60c30d8b5 refs/remotes/origin/chore/ct/mod0178-approval-rerow-01
ref: 1936c9ba34fb19dae15cb9be292778a19710ff3c refs/remotes/origin/chore/ct/mod0178-dl1-accept-01
ref: eade02e421569faab88516e70d40401174a08ecc refs/remotes/origin/chore/ct/mvp1-approval-rerow-01
ref: eca661c76b32c0753df2876e4726c9a1010b4f71 refs/remotes/origin/chore/ct/pqg-01
ref: d9311db5aa57e181e8c6620a1c1d72b48d01be13 refs/remotes/origin/chore/ct/pss-ui-ct-01
ref: 158ff460333e9e44c7c8ccd10a7374c4cd70f1f9 refs/remotes/origin/chore/ct/pss-wf-ct-01
ref: b5639b2569ce44ecb836a3a941e4bb56803ad11e refs/remotes/origin/chore/ct/pvg-ct-01
ref: 3859c5b9906a0057abd33ee1b6a1486ab0004866 refs/remotes/origin/chore/ct/sop-speed-note-01
ref: 08e76bffa184903c9f3b1b5936a7cd43fe1adb1c refs/remotes/origin/chore/ct/treasury-bundle-2026-11-16-01
ref: 3fd338d1af167412ee83278ed87fd846f08e4c6b refs/remotes/origin/chore/ct/treasury-dcp011-approval-01
ref: 84c93eb9eae344532c61080bc4941f86d13c6212 refs/remotes/origin/chore/ct/treasury-intake-ct-01
ref: 51535fb443401b3479681d593588de9ed89f0813 refs/remotes/origin/chore/ct/treasury-intake-ct-02
ref: c9a73afec85f1f0f566389dc1f7b09eab0f41e54 refs/remotes/origin/chore/ct/treasury-intake-ct-03
ref: fb5f0233995ea50ecd67bc9b5153b7b31d7d9e53 refs/remotes/origin/chore/ct/treasury-intake-ct-04
ref: 19f395b75879c22b00ddecd7a8d81a1ce254edb8 refs/remotes/origin/chore/ct/treasury-intake-ct-05
ref: e5a0f8e77506c7a3baed92cfd4b3b6684daacf24 refs/remotes/origin/chore/ct/treasury-intake-ct-06
ref: 289c3f898790cd7436c5df27d8c2dd55625b59fa refs/remotes/origin/chore/ct/treasury-intake-ct-07
ref: 1432cc7d338a5ae8de297b23b37826598487a2e9 refs/remotes/origin/chore/ct/treasury-mod0048-r2-02
ref: a815e66494c104a6325e2514c588b91095d99ead refs/remotes/origin/chore/ct/treasury-mod0048-r2-03
ref: fbbdcdff07adb1231778cd906f8cdf1a4fd00b3e refs/remotes/origin/chore/ct/treasury-rcs-agr-01
ref: c93509b64c141cb034fe6c0fddd5083d3907d610 refs/remotes/origin/chore/ct/treasury-rcs-agr-02
ref: de91b2e4aa3da3f58f6c329812ea74b399cc4035 refs/remotes/origin/chore/ct/treasury-wp0289-dl1-ready-01
ref: 70882765cd184cd940546368ef11a1b19017bc0d refs/remotes/origin/chore/ct/wms-ct-01
ref: 31945cb004f557cb930a69cd271e62911bef193d refs/remotes/origin/chore/ct/workcenter-identity-approvals-01
ref: 148a527a7fa20e7486525f1ef9cd00cc1593ba81 refs/remotes/origin/chore/ees/command-brake-repo-01
ref: 1014441b5ae4c418c5d5ee50a9fe4b49ee406c56 refs/remotes/origin/chore/ees/s2-ci-golge-01
ref: 1ceb9267f0b733b77ec17b8997d6d542480fbe81 refs/remotes/origin/chore/ees/s2-guvenlik-01
ref: b8ed3473160f0393b1ebd58c06524eb07c4bb0ac refs/remotes/origin/chore/mongo-schema-profiles
ref: 624d333847032092bc7839835e556181beae80c5 refs/remotes/origin/chore/mongo-test-rule
ref: d27889816b89f0562141dfafae6a08d494d778a1 refs/remotes/origin/chore/platform-docs-module-pack-reconciliation
ref: e5c21837ff1d468410be0b0e7dbd3996210eaba6 refs/remotes/origin/chore/pss/mod0286-rev15-kor-nokta-01
ref: c27686ff31d88e09f8aefa08796a9921e903bd22 refs/remotes/origin/chore/pvg/ct-queue-01
ref: 7005e5d7c9afebfbe07b93f38af96b193497bcfe refs/remotes/origin/chore/sce/approval-row-mod0147-f1c951bc-01
ref: b617f55e2da09880ea0b70895364ae484f7eeb61 refs/remotes/origin/chore/sce/approval-row-mod0183-r7-01
ref: 09f848a286841dad8b18bc2bb5ead4c4fbfda2b9 refs/remotes/origin/chore/sce/approval-rows-wp-p1-supplier-01
ref: 60cbc8ba87b3499d643c704e90e6b45310f48c38 refs/remotes/origin/chore/sce/queue-q501-q502-01
ref: 9a5f7e46889391004b1813e822801fab7826a920 refs/remotes/origin/chore/sce/queue-q503-01
ref: f85796858ba3992e74d43957b0fc546a2a3c8bc6 refs/remotes/origin/chore/sce/queue-q504-q505-01
ref: 6d215ba404c51b589f51d93732a9ae5165358438 refs/remotes/origin/chore/sce/queue-wp-p1-dl1-01
ref: 0f0c7962cdbc23c02846d55a82e3dc06ac2a173b refs/remotes/origin/chore/setup/ci-light-01
ref: 2ff7a5d7e9b9de3e071e290a372fbdd37139e5b6 refs/remotes/origin/chore/setup/docs-guard-simplify-01
ref: 343fd8f3b0a8605dbd4e5f461575bb64b43a3dd5 refs/remotes/origin/chore/setup/es-security-ci-01
ref: cbb71e3cbfda23f5c89750dff4993f005776638b refs/remotes/origin/chore/setup/main-green-01
ref: 2a2a851268ba54184e8ec7b697a26c78f592ae01 refs/remotes/origin/chore/setup/ui-required-01
ref: c5c4a5dbd69e21fa8c4c8b24af8cf17168c3bbc6 refs/remotes/origin/chore/status-reporting-standard
ref: fd705e171d9ab616465977ca8ab863d84b77d0d3 refs/remotes/origin/chore/test-infra-debt
ref: c91cd909ec8fddf630b0d3e1f89f3b9d9df43794 refs/remotes/origin/chore/worktree-secret-note
ref: 4804fae68b8617bbcfd9a4809deb1a92b8e50afd refs/remotes/origin/ci/ees/merge-queue-01
ref: 99297284512ffce92be931dfff4a2f8eac0c0bf7 refs/remotes/origin/ci/setup/web-js-tests-01
ref: ba010bd16309704f8fad33daceec82ee86305853 refs/remotes/origin/claude/bold-bell-52tgsz
ref: 8081b66ad60ab0cf33cf8caa4c64ef61d028fe4c refs/remotes/origin/claude/determined-lovelace-tujt69
ref: a7004a963cf846a69a3c13b49ba1a3ea1de84b98 refs/remotes/origin/claude/ees-arsiv-a-755130
ref: 47cc0ba50cf787b3ab78777b28d8b11ca925df8f refs/remotes/origin/claude/ees-arsiv-b-755130
ref: 7d2189d0f41b779855bdc96ca7e0c1f0cd377c2e refs/remotes/origin/claude/ees-ci-israf-01-0d559b
ref: 43f66027efeeb1a75752260d3373c419887f4b53 refs/remotes/origin/claude/ees-dusen-testler-01-f05416
ref: 81631cb711a638683f29a77a8ee3b939b2554764 refs/remotes/origin/claude/ees-eklenen-satir-taramasi-01
ref: 4fc02b60a8ad01812405e94a7088f564f4c2912c refs/remotes/origin/claude/ees-hat-kartlari-01-6b22c4
ref: 0ec86226d7d3c4bf0b2e368fd1a15eae2d5885f7 refs/remotes/origin/claude/ees-kart-duzeltmeleri-01
ref: 3a59fa24cddae24b918b8233ea29913b30fb24e1 refs/remotes/origin/claude/ees-olcum-ve-rapor-01
ref: e68c691da000ac2144f4527b122735de1dea6571 refs/remotes/origin/claude/ees-onay-dugmesi-01
ref: f884aa88969d5721ca5d26a5d4e4d3c222d1ea9f refs/remotes/origin/claude/ees-org-yarisi-01-ff1d8a
ref: e50d62dabee5f8177ed7b0077f4c92e009ae9fbc refs/remotes/origin/claude/ees-uyari-esikleri-01
ref: c05ed87e267f2543c163822f4ca72396fa43db70 refs/remotes/origin/codex/es-test-regressions
ref: 0965b90ba58e54ec95281cdfcd59bda4bf93aadf refs/remotes/origin/codex/main-continuation-20260831
ref: f20b7169540716e7067eb185a2fb7b5059265d89 refs/remotes/origin/codex/ppm-es-recovery-closure
ref: a3c5eb67838c01d3672ca8f8aba4f8b6362f4f86 refs/remotes/origin/codex/ppm-portfolio-first-delivery
ref: d25896c22a9dccb282406b2fdd9ac3a27d835f99 refs/remotes/origin/codex/pss/mod-0023-transition-gate-sort-fix
ref: c8badff96ae60f546665e68350d0a0a274dfe281 refs/remotes/origin/contracts/mvp6-consumed-seams
ref: 4b4722eceff539e8c86dcd36e93734b0846f4558 refs/remotes/origin/contracts/shipment-bundle-3.3-demand-history
ref: 512deb6f78e219ae4c82d399134d4d112eea34e2 refs/remotes/origin/docs/auth/fu29-decisions-02-07
ref: c1288400aaa5b03fa4b19d66ef2746b5d6471bff refs/remotes/origin/docs/auth/fu29-owner-decisions
ref: e2d417bcafeb1b3065709dc88f6ece30cc813765 refs/remotes/origin/docs/auth/fu31-decisions-registry
ref: 67f5dbd65ff783669f1c1283dc3d7873789e76d8 refs/remotes/origin/docs/backlog-idpill-stash
ref: 49ad6067d40abf905deb6ddb9e27aadc3932379b refs/remotes/origin/docs/contracts-location-exception
ref: 348c5acb52ee6fe0c70b9333cea4340d757863cd refs/remotes/origin/docs/crm/crm-account-lookup-freeze-01
ref: f359493a5d15736015f9e317569f4002e87dcf5a refs/remotes/origin/docs/crm/crm-account-lookup-v1.1-ship-to
ref: c2c9a4a9f5c661f576cfd76fec8a2985340abb47 refs/remotes/origin/docs/crm/mod0149-ar-lookup-01
ref: 70b91361fdcef65f6a228bd0438ce210e90135f6 refs/remotes/origin/docs/crm/mod0149-dl4-pack-01
ref: 849ea75b49a660d9e0323bad3dff21aea282d9a1 refs/remotes/origin/docs/crm/mod0149-perm-row-01
ref: 1ec2d138551cd76a72a5a9f40cf0061f06d27f2d refs/remotes/origin/docs/crm/mod0149-review-01
ref: 5f7e760ca08fd2232e69c7ba58828777c6320391 refs/remotes/origin/docs/crm/mod0149-ship-to-pack-01
ref: 95d157bddf33395d6a9b9cce6d1b464d4b73257e refs/remotes/origin/docs/crm/mod0156-export-pack-01
ref: 25d1acb6eaa2993e95e0cfb17c29f2615580af45 refs/remotes/origin/docs/ct/mod0188-unit-decisions-01
ref: 81452bcbe3683d4cfe1cc76113265a2ffde82888 refs/remotes/origin/docs/ct/mvp6-treasury-handover-01
ref: 1bbb10a3a1b5d2f2eb58102bcbf279c52af24f48 refs/remotes/origin/docs/ct/records-2026-11-24-01
ref: d47010b0eb18df2bc9160067e93c1f27bf7f2bb1 refs/remotes/origin/docs/ct/treasury-currency-align-01
ref: 4275aa4a9ac948f7b1fb5e231294c240ee8832cf refs/remotes/origin/docs/ct/treasury-d147-p13-01
ref: 5581e0069d322f0195844ae28c4e30477aa4c7c3 refs/remotes/origin/docs/ct/treasury-dcp011-code-scope-02
ref: 0e3a7e11c4a93f239c167ebd575f33dc4d486337 refs/remotes/origin/docs/ct/treasury-dcp011-d150-01
ref: 3154dfcff43b25de36d7310c2e4e72e906e4f52f refs/remotes/origin/docs/ct/treasury-dcp011-mod0217-01
ref: 7a8a185d3011c4a18ed6a918a9a524ec7d1b7d94 refs/remotes/origin/docs/ct/treasury-dcp011-r-fix-02
ref: dca3e89cc92512b78beef69405ee57959a101344 refs/remotes/origin/docs/ct/treasury-decisions-04
ref: 6ef835aa066579b52a5112da9c93da99e77ceed5 refs/remotes/origin/docs/ct/treasury-envelope-d132-01
ref: 7f9178194493fb8c7d16632a0277248236dbb28d refs/remotes/origin/docs/ct/treasury-mod0023-s17-rev2
ref: 0e3549642f6c936b5e93466480b10ed77bf9bd97 refs/remotes/origin/docs/ct/treasury-mod0057-owner-01
ref: 6efe19ce074ee07ffb40a83dd0b2e77472295d0f refs/remotes/origin/docs/ct/treasury-mod0126-dl1-prep
ref: 8e3fd92ab70324e17308003ac46decd2490c36f2 refs/remotes/origin/docs/ct/treasury-mod0289-rfd-01
ref: abf2a103a7942d631e2a5a2a6ddef4f87fcffde5 refs/remotes/origin/docs/ct/treasury-owner-proposals-01
ref: fc851ba097e4f023c49390dc00345a24199502c2 refs/remotes/origin/docs/ct/treasury-packs-rev-02
ref: 8b960d6d1c4fedd905dfdf06d8ef48039e3c80df refs/remotes/origin/docs/ct/treasury-rcs-key-01
ref: 4933e61b4c6d6db36d45a949dd187190ea3ce300 refs/remotes/origin/docs/ct/treasury-wp0126-dl1-p-01
ref: 6311583ca0852d276cf244208636b9bd9cd3b57b refs/remotes/origin/docs/mod0140/rev6-pre-dl3
ref: 859781f39cae612676bcacc0c653f1e947729ffd refs/remotes/origin/docs/mod0140/rev8-1-records
ref: 9b3209de607e547f4d937ed019325b662e5a870f refs/remotes/origin/docs/mod0140/rev9
ref: 434f07208f56c3e1af3e3d4ccd34f6b57edf55fd refs/remotes/origin/docs/mod0140/rev9-3
ref: 483b26c919ce0ab2729919b540fea5841385ab5b refs/remotes/origin/docs/mvp2-mvp3/handoff-2026-11-17
ref: fada8ecc8d24df30a46a0ae1253b13b455a124c2 refs/remotes/origin/docs/pss/record-code-allocate-freeze-01
ref: e028020803ee028eb6643fd9820bcbc391db11c3 refs/remotes/origin/docs/records/test-hiz-01-report
ref: af2e5312079b6b5a8d9b03fe3d5b1b804abe26e2 refs/remotes/origin/docs/sce/dc02-supplier-eligibility-draft-01
ref: eaa7bdd06e53ad466f038acd91e9cea5da41df94 refs/remotes/origin/docs/sce/dc03-supplier-actor-binding-draft-01
ref: 9b20286f78172c2bb17524c5b448f06aa3c212c8 refs/remotes/origin/docs/sce/mod-0148-dc03-consumer-rules-01
ref: bf6e57e2d85def4fc58166abd3c34e3ce9e57b6b refs/remotes/origin/docs/sce/mod0140-r8-records-01
ref: cf66c9109df5c1d7f701244382c5047cb014fe03 refs/remotes/origin/docs/sce/mod0140-r81-review-file-01
ref: b87092d30f7f4348151c06e1b995de827e84bc68 refs/remotes/origin/docs/sce/mod0140-r9-review-01
ref: a6bf7677aa3349dd6f487ebaaeb834af8cbd6d2c refs/remotes/origin/docs/sce/mod0140-r93-review-01
ref: ca1b20427bff504bc065c157233345fa14076b3b refs/remotes/origin/docs/sce/mod0147-0148-v1-approval-01
ref: 05e3ab452a4f391df221d95fb55f64e65e97fc7e refs/remotes/origin/docs/sce/mod0147-r-receipt-01
ref: a72894837c81e57fcefd8b0cfa2791d3527df32d refs/remotes/origin/docs/sce/mod0176-0177-nav-keys-01
ref: 180ebe003e60fe8d39075b19f719db28b5f8ab45 refs/remotes/origin/docs/sce/mod0183-r10-01
ref: bb6a1ffcc5b27fde1ec1f8aa71fd48a23ea94c9e refs/remotes/origin/docs/sce/mod0183-r11-01
ref: a71dd6252aad32e10da4619aafeba80a6193ff93 refs/remotes/origin/docs/sce/mod0183-r11-02
ref: b10395278dfdd3a0487237aa93c70e9a41ea7fe1 refs/remotes/origin/docs/sce/mod0183-r7-01
ref: 0c73037f7ca9fe9e9f11f3e3b3ac2a8cd1474abf refs/remotes/origin/docs/sce/mvp4-developer-handoff-01
ref: 52a770336315238a4a7bcc280205b1981fb4be75 refs/remotes/origin/docs/sce/mvp4-r8-exception-01
ref: 823a793814b33cda1524997a65891c1434758865 refs/remotes/origin/docs/sce/mvp6-acceptance-01
ref: 968e21199da3b8c8f5bdfe97a6576400afc5834d refs/remotes/origin/docs/sce/mvp6-ct-handoff-record-01
ref: 1c626e696751b70ba41f3f2d4b30bd3161c56a80 refs/remotes/origin/docs/sce/mvp6-decisions-2026-10-26
ref: bc5bd71eae804c886a9517bdf313c4954d5b7d71 refs/remotes/origin/docs/sce/mvp6-dilim-b-packs-01
ref: 707868c7f3ce437bf32d9ae8bff4de4530d08380 refs/remotes/origin/docs/sce/mvp6-plan-v10-01
ref: e27a1e2185b0ed59a36cd0bacfa9981cebc13494 refs/remotes/origin/docs/sce/mvp6-plan-v10-02
ref: 26b78318ef28f5a2a21cfe7a4eed8ea3311febd5 refs/remotes/origin/docs/sce/mvp6-plan-v10-03-01
ref: a13adae4e8fda3480718d18927f84f689c402efa refs/remotes/origin/docs/sce/mvp6-q502-q505-accept-01
ref: 3d6f51d25db8a0f50608cecc84e16e45445fbf31 refs/remotes/origin/docs/sce/wp-p1-dl1-contract-01
ref: c0587c7280ef92bda47a712f7ad50b510dbf7e5d refs/remotes/origin/docs/sce/wp-p1-inventory-writes-01
ref: 0b66db6e56b8aef3eaa12301bf59fe411f23b7a0 refs/remotes/origin/docs/treasury/finance-legal-intake-01
ref: 0566ec363b77a90bc2ab48d2fc393c199c559db8 refs/remotes/origin/feat/ct/audit-category-finance-01
ref: 1843e4dddbb7285e40ec72f387f427157e2ceff9 refs/remotes/origin/feat/ct/treasury-audit-category-finance-01
ref: ae6e75694109ea7cdb41d777f064922985193b26 refs/remotes/origin/feat/ees/added-lines-scan-01
ref: 862994501b8a85b507c6ddd3581bb4f71a995ca6 refs/remotes/origin/feat/ees/pack-readiness-01
ref: ed222a3ab4b0db73877c2848123573c4348c050c refs/remotes/origin/feat/golden-reference-form-icons
ref: d5b883a7cc0e92a045f2501c98aaaf84e0b0c4da refs/remotes/origin/feat/hcm/mod0280-fu01-t4a-pack-01
ref: 05f7123ec9e58a6365841c845c89b8e103625672 refs/remotes/origin/feat/hr-hcm-recovery
ref: ea68a8231eace798c011264bc12edc478c1fe7df refs/remotes/origin/feat/hr-hcm-webui
ref: 85ff246a1c697c933edacc3ec332b10c7aeb9c7d refs/remotes/origin/feat/hr-tep-recovery
ref: 23adf92df1e6321dd9c00dd56241bde32d6c3b41 refs/remotes/origin/feat/hr-tep-webui
ref: 48538b0c9fe0ec66dfb32feb9186a910e94f6f3a refs/remotes/origin/feat/setup/ac-coverage-01
ref: ba09d3336e7afdca85acaae8302c3071a46d5f3d refs/remotes/origin/feat/setup/flow-metrics-01
ref: f68e5c6d120629ea2958b77cfc140ee52c04e0eb refs/remotes/origin/feature/PV
ref: 208c206a8eeddd4b01f2c486c2a3c0d4f3c5d8f7 refs/remotes/origin/feature/access-governance-v2
ref: 140018f22abea0f726553e4e76617317b8f91676 refs/remotes/origin/feature/auth/soft-delete-deleted-at-01
ref: 43b48f12ab3a3250201cb3578e0c8cb242bfd732 refs/remotes/origin/feature/crm-chain-template
ref: 8ec7740726e3efe203eca05abd639d6421982993 refs/remotes/origin/feature/crm-integration
ref: bf5543042937af71988331b1f4cc07f1b7fbc58d refs/remotes/origin/feature/crm-integration-v2
ref: 460afb7a232ee3728a532829a014da73591fb8da refs/remotes/origin/feature/crm-scmm-studio
ref: bb12c30a54762ec90498ddc5171b7162cc130832 refs/remotes/origin/feature/crm/mod-0155-visit-central-audit-v2
ref: d14bbf507ed48366ed5571330bc518eae4c432ba refs/remotes/origin/feature/crm/wp-0149-ar-dl1
ref: 17c3237ff09129c78a31119bf5a52a82a6eb30da refs/remotes/origin/feature/crm/wp-0149-ar-dl1-fu01-02
ref: c8cc4f34e3b15609222e541b1510926ffdab4f74 refs/remotes/origin/feature/crm/wp-0149-shipto-dl3
ref: 32300561c23cdf859a9920d3bb0ce005210e3583 refs/remotes/origin/feature/dev-enablement
ref: df383537c40600ebfab3b7a073a94433fb09ca8f refs/remotes/origin/feature/dm-document-master-register
ref: d5c8dea1ce67c0c9d9fa507dea3ca8dbc2563b76 refs/remotes/origin/feature/dm/dcp-005-register-import-ui
ref: cf5b866a4df9c6bbef833e53c92d93457529fa86 refs/remotes/origin/feature/dm/dcp-005-retire-csv-list
ref: 1e07712b1480ee24d6c0cff4a64910ee14f17e79 refs/remotes/origin/feature/dm/dcp-005-step0-register-seed
ref: dda197378cd7a606b1963b77adf79f066bf1e57e refs/remotes/origin/feature/document-lifecycle-template-sharing
ref: f47d787d7cad013dab0485e338361e715d7f4027 refs/remotes/origin/feature/document-management-integration
ref: bbc7f6d5b3712475b5f5f4031342306e70ef144f refs/remotes/origin/feature/email-service
ref: ac1256ede71a5a6ce99121036c0e173838942c1a refs/remotes/origin/feature/erp-project-integration
ref: ea31b77c8c8a76fa5b65d3992a15116997d54e59 refs/remotes/origin/feature/es/enterprise-strategy
ref: d243c3fb4bfa62b5fb5191f0a90584c0575f6f4d refs/remotes/origin/feature/event-bus
ref: 8d79f7dc09e9944f658ba17c1e989a047da4c8f9 refs/remotes/origin/feature/fin/treasury-intake-prep
ref: 0acac6f332b90595fba1722937efd83bbf1e8496 refs/remotes/origin/feature/governance/access-governance-completion-plan
ref: adfa140442ce3e69f6b830ec51c3fa109713dc5f refs/remotes/origin/feature/governance/access-governance-completion-plan-refresh
ref: e1949aec6b3c61a6ed1840775baa1ba0f0024acf refs/remotes/origin/feature/governance/access-governance-execution
ref: fb34bcbc5059b6abc5f6896d68221b33bc77c808 refs/remotes/origin/feature/governance/access-governance-foundation-planning
ref: 66dc9d0951479256c7cd860ac0ff65598469dcb6 refs/remotes/origin/feature/governance/ag-infra-completion
ref: ff3d35a2e920c7924e4eef68a7c9dcf522999ca2 refs/remotes/origin/feature/governance/antigravity-capability-hardening
ref: 37fb052eebbc99ef5550d8a5afbd4444ebd743f9 refs/remotes/origin/feature/governance/blueprint-module-id-reconciliation
ref: ee1d7dc5766a67012df2af35d3eed1aa779da27d refs/remotes/origin/feature/governance/blueprint-v81-canonical-promotion
ref: 5fc1c321d777f343b329754d2063e5d1ba84492b refs/remotes/origin/feature/governance/dcp-001-access-governance
ref: ac6b283d4d39d1466af4f0841d7630676294b655 refs/remotes/origin/feature/governance/mod-0288-drift-reconciliation
ref: 9ce74c97fe734e1d95d0cd98a786750702a34323 refs/remotes/origin/feature/hr/platform-backbone-hr-source-readiness-recovered
ref: 9c4d68b90cde9ba698bafd8dde25868d8d99a1dc refs/remotes/origin/feature/infra/auth-account-kind
ref: 4427043f323ca4b8133064c263733c56d2233620 refs/remotes/origin/feature/infra/auth-display-label
ref: dd89e46aca783cd4a072732935f9d5bc01472684 refs/remotes/origin/feature/inventory
ref: 70855f1c2fc420616487e46795a45fa38c92860f refs/remotes/origin/feature/legal-org-audit
ref: 9020e844fa8eb610d157dbd664674c7309986bc3 refs/remotes/origin/feature/mdm/abb-accept
ref: b117a8b66f75aa0d9562b50cfa677642327a4df9 refs/remotes/origin/feature/mdm/mod-0220-legal-entity-foundation
ref: 8e497c6f585bf32fe53bd474916795bfb616d2dd refs/remotes/origin/feature/mdm/mod-0290-product-item-sku-master
ref: 250351b43aeaad9caa6ce53bcf0701e62a41b7d5 refs/remotes/origin/feature/mdm/wp-0289-dl1
ref: 0030502136b0669cb581af875f8e551f816b24cf refs/remotes/origin/feature/mg/mod-0354-current-main-reconcile
ref: 1bef7a8b9198baf083ce62a1f501b46a01882e3b refs/remotes/origin/feature/mg/mod-0355-catalog-foundation
ref: 8948cb0d2c78e69cab183d2344a56b80591037d5 refs/remotes/origin/feature/mg/mod-0355-closure-governance
ref: a9f035ffded401bf7c6d059a523d5aa0b5515926 refs/remotes/origin/feature/mg/mod-0355-closure-implementation
ref: 4ec19799f33af4655262f316ad9a30250d09028a refs/remotes/origin/feature/mg/mod-0355-core-current-main
ref: 456d58d39cad8c0ef97d7a0e28acf2946483fcce refs/remotes/origin/feature/mg/mod-0355-current-main-governance
ref: 380c1730624f35fc8b83fe717f542537180f40fc refs/remotes/origin/feature/mg/mod-0357-management-review-cadence
ref: 38a82d67e71dc6a9e1643e3ca860c82d985b1a77 refs/remotes/origin/feature/mobile-crm-integration
ref: 286d019e4152f70aa08370195f15b21363a9507b refs/remotes/origin/feature/mod-0285-navigation
ref: 5a22872bb6bc148018e1a664ef8e2b3a1a2b4b11 refs/remotes/origin/feature/module-catalog
ref: 19f3cce3ffe843e8d421872d8b2c1d734d3bdc5c refs/remotes/origin/feature/mvp2/mod0143-net-amount
ref: cfd917df3471db518ab62789eea583e646245146 refs/remotes/origin/feature/mvp2/supplier-dl1-contract-130
ref: 34d4aebe12b35c8d58d6a4f16781322e188b3147 refs/remotes/origin/feature/mvp2/supplier-dl2-model-migration
ref: 5a5d161c7efa99d3f60bb7ab4ed578df84b1b0e5 refs/remotes/origin/feature/mvp2/supplier-dl3-commands
ref: 3e0126e522e8dbae641915251ae59f35f0dbe53a refs/remotes/origin/feature/mvp2/supplier-tenant-01
ref: 8a16f7bad15deaab6c5f33a0193bc4cd864b3959 refs/remotes/origin/feature/mvp2/supplier-tenant-02
ref: f0829f37b9796eba10fc5f9412d3454dce6e4255 refs/remotes/origin/feature/mvp3-bom-routings
ref: 624f1037a17e13811175ab0b9fc5d08f3dfc5ea7 refs/remotes/origin/feature/mvp3-bom-version-event
ref: 7275ac4761b9011e828f22975fa3dedca931c44d refs/remotes/origin/feature/mvp6-logistics
ref: 3e8dd104e1cc7e0f4e94ef1ce30ab64d3b36a724 refs/remotes/origin/feature/nav-menu-dedup-perm-sync-fixes
ref: 7b21f74944b12eb8adb5cb380c3034445597e7df refs/remotes/origin/feature/notification
ref: a47fd9d27d200c94a59847206bb13257c447e380 refs/remotes/origin/feature/password-message-l10n
ref: 6787da3ccc8205ee3d46c3c163ff413f7260142b refs/remotes/origin/feature/phase-b-workcenter
ref: a84d25375abeb9675e8c31f924c7ef340c4e9fea refs/remotes/origin/feature/platform-authorization-entitlement-carryover
ref: 8ad644a7ad85235a8ae75816cc6abe4a587649b7 refs/remotes/origin/feature/ppm-integration
ref: 3f3118a6fb880e584243f35677c2740e59397aa3 refs/remotes/origin/feature/ppm/mod-0117-audit-contract-extraction
ref: bc390bd2f10ec15424fda0002167db858a134401 refs/remotes/origin/feature/ppm/mod-0117-full-closure-guard-reconcile
ref: b84c93d977aad05cf3e6a16697be0ef36d54575b refs/remotes/origin/feature/ppm/mod-0117-initiative-frontend-governance
ref: 4c1a4a3f3fc6f91b34dea674b5fc640e7af4a679 refs/remotes/origin/feature/ppm/mod-0117-initiative-frontend-v2
ref: e00175e50faa1ab9628d7a8913fdfa6d9474e197 refs/remotes/origin/feature/ppm/mod-0117-initiative-surface-governance
ref: fd945215ac312c5e85e0be3051248dfc42833a66 refs/remotes/origin/feature/ppm/mod-0117-lifecycle-contract-authority-governance
ref: 8d4df5c2b2c69cd270fa8428ac58d455bde49ed1 refs/remotes/origin/feature/ppm/mod-0117-lifecycle-contracts-v2
ref: 780f8368a13640902cb50191f57f7362ff3acf6c refs/remotes/origin/feature/procurement-mvp-2
ref: 1e6db396c2c04f1cf5c10ccde7547cdb7168d813 refs/remotes/origin/feature/pss/candcap0006-wc1-work-item-projection
ref: 917994c55cfdba1052579299bb2c2d87d07ce0b6 refs/remotes/origin/feature/pss/dcp-005-citation-repoint
ref: 1f5c69a63faf3e973153bf5efc6d873d59acbd43 refs/remotes/origin/feature/pss/entitlement-attestation-platform
ref: bb3b8e0688495fc9e5bddc99a3af8a0ca68e6ea1 refs/remotes/origin/feature/pss/entitlement-transactions-reconcile
ref: b49cc57fea2b53b5f0e5fbd3a5165091ac402a38 refs/remotes/origin/feature/pss/mod-0018-canonical-name-reconcile
ref: 16290c468a4eabb0abec9233af5465cc610dd494 refs/remotes/origin/feature/pss/mod-0018-fu13-cache-invalidation-status
ref: ee9ab0a286bb018b2d1081f79b76db3ced247e42 refs/remotes/origin/feature/pss/mod-0021-ppm-audit-acceptance
ref: ead606edb610d512982e11639d9d9d99f581166c refs/remotes/origin/feature/pss/mod-0021-ppm-audit-consumer-v1
ref: 95ff7c01bb211730354cf4b0189e82b4f2ca8ed8 refs/remotes/origin/feature/pss/mod-0023-fu01-global-object-transition-gate-support
ref: 7889268a3a2a40de6fc74f3c17fb3e642dfa0ab6 refs/remotes/origin/feature/pss/mod-0024-att1-task-attachments
ref: 5ad3fa1f86cc9c9dd5f2f7175183ead75ce931aa refs/remotes/origin/feature/pss/mod-0024-closure-outcome-editor
ref: 1f6fc6f84fd8da0d3f27d33ff2b4da8db6d18840 refs/remotes/origin/feature/pss/mod-0024-fu01-quick-create-lock-dl1
ref: 891164b70d01287319a72c7489b3d0595e00d46e refs/remotes/origin/feature/pss/mod-0024-returned-signal
ref: 5cc788564e40cfcd41f6a7f2b0a5859dd9c98e35 refs/remotes/origin/feature/pss/mod-0024-review-meeting-policy
ref: 14263546f8737d645d993f00bf5107c7735a7b1a refs/remotes/origin/feature/pss/mod-0024-task-closure-reporting
ref: a79d30c03e97c590adad059cfe8036a57d8ccf25 refs/remotes/origin/feature/pss/mod-0024-work-report-screen
ref: fcd8f8090b2bab68f8635646e3db5aa744342617 refs/remotes/origin/feature/pss/mod-0027-fu04c-tenant-producer-eventcode-status
ref: 8ab6fb894bad350b3b0804c7c3b98a04f9e0c326 refs/remotes/origin/feature/pss/mod-0033-consumer-quota-model
ref: 61aabc93ba77addf88ae622c26fc5325fb70890b refs/remotes/origin/feature/pss/mod-0033-fu01-tenant-quota-governance-ui
ref: e0f83af9b08b0a7fdee7ad85287c011b8f4a1c62 refs/remotes/origin/feature/pss/mod-0040-tenant-organization-foundation
ref: 7783d55a6375fc680099ef04ea5effefdc25d6a8 refs/remotes/origin/feature/pss/mod-0047-tenant-user-foundation
ref: eb659d6e3aaf5b08dbccd4d642e34e0e5e82885b refs/remotes/origin/feature/pss/mod-0263-external-messaging-provider-status
ref: d816db635dd8c9d20b8cfd89d89a38425afee738 refs/remotes/origin/feature/pss/mod-0288-fu01-position-assignment-user-reference-validation
ref: 8a6a3693ea1399ba55fd2b8b820804ea611b0e01 refs/remotes/origin/feature/pss/mod0048-fu01-treasury-seeds
ref: 62aa62918c9aac8ba66e7c812cdc7f55f563af27 refs/remotes/origin/feature/pss/pss-007-subscription-feature-management
ref: 6e81da661d8c9489a2bf4b3c513e372489aae796 refs/remotes/origin/feature/pss/pss-012-brd-mongo-profile
ref: d30e93c36395ec4e7435e4482cbd82deb66100c0 refs/remotes/origin/feature/pss/wf-s17-dl1-r1
ref: 27c49be82c58e58ad347d4af4468a113c927d994 refs/remotes/origin/feature/pvg/all-four-build-test-governance
ref: 349428c1354699a7e9c5b7e1101c75e16ac84b53 refs/remotes/origin/feature/pvg/all-four-nonoperational-integration
ref: 648f71fc5cac8df46e4d7b3bcfbb0214f53c6dfe refs/remotes/origin/feature/pvg/all-four-nonoperational-scaffold
ref: 31a387307d301247a983d129bc00dcfee5c9e8ec refs/remotes/origin/feature/pvg/all-four-nonoperational-scaffold-final
ref: 97a81427775395a2de44f58472b562240c367a31 refs/remotes/origin/feature/pvg/dcp-004-mod-0230-readiness-checklist
ref: 4004269a9144932aa071f75997ba83e33427626d refs/remotes/origin/feature/pvg/dcp-004-urgent-w3-governance
ref: cf439912461a5825afc626ec6e92bad0118b291d refs/remotes/origin/feature/pvg/mod-0230-build-test-governance
ref: b9e0817244977ff5eb6a73d3634aaf7a0a2338ef refs/remotes/origin/feature/pvg/mod-0230-nonoperational-scaffold
ref: 3ab755cdda20c4464493afc64fd803c2b9966e74 refs/remotes/origin/feature/pvg/mod-0230-runtime-authorization-packet
ref: 95a0bb23ebde37ffc1a1ee1c72c54e79d2471c6e refs/remotes/origin/feature/pvg/wp-0230-dl2
ref: 06fe2cc4cb52af2a6762be86030565d4c71e32f3 refs/remotes/origin/feature/pvg/wp-0230-dl2b-r1
ref: 3388bde39d9909526c2fa57ec0aeb229aefe9a2f refs/remotes/origin/feature/pvg/wp-0230-dl3
ref: b317e822a084ffcb87529693c753723db9e8ee76 refs/remotes/origin/feature/pvg/wp-0230-dl3b-r1
ref: fd8c3540f7e9aaff201550a77b644e4b4eb3d68c refs/remotes/origin/feature/pvg/wp-0230-dl4a-r1
ref: 58f0d2c34040485eec9a2ab02a36f9720768897e refs/remotes/origin/feature/sce/central-audit-01
ref: 3e86c47600c9e12adb701b618fc0f54902cc1661 refs/remotes/origin/feature/sce/contract-example-walker
ref: 78e419769501564277ff1438f75c9aeecbd9537d refs/remotes/origin/feature/sce/ct-queue-confirmation-01
ref: d93251109b1c1d39851b6b58b84e5466f3502f71 refs/remotes/origin/feature/sce/mod-0147-0148-approval-rows-01
ref: db72fd76b54fe3174ac3e5a1db51352e593198d0 refs/remotes/origin/feature/sce/mod-0147-0148-dc02-eligibility-seam-01
ref: 6acc3fe4c5c6dbb9d896feb0d2248fcfa59357bc refs/remotes/origin/feature/sce/mod-0147-0148-pack-readiness-01
ref: 67a30c7f02898234c129e9f04faeeacf3f1066ff refs/remotes/origin/feature/sce/mod-0148-dc03-decision-prep-01
ref: 9023830373451a10c1b1f40e695766eba77e1cab refs/remotes/origin/feature/sce/mod-0173-inventory-ledger-valuation
ref: 40f76a646f7ae055ee01f3dd513e7280c3d59937 refs/remotes/origin/feature/sce/mod-0183-docs-path-repin-320
ref: 51dbfebc4576a1fc2ed4f92dbb57f5d980713936 refs/remotes/origin/feature/sce/mod-0183-q358-grant-cleanup
ref: de1f015d6155d689210bf7325aeeb9ae081295f7 refs/remotes/origin/feature/sce/mod-0183-q358-grant-removal
ref: 9bd834404de99417a1b8d0387c7e7a20d9e90369 refs/remotes/origin/feature/sce/mod-0188-demand-planning
ref: 04e7b0e19deae6dfa68467441c6ddb6681f400bf refs/remotes/origin/feature/sce/mod-0188-demand-v2-hardening
ref: 2744d521697b52a2c56d739af79973ab03232e95 refs/remotes/origin/feature/sce/mod-0188-demand-v2-intent
ref: 72d00448f4f6caf4e901e2ca31693970b8506ade refs/remotes/origin/feature/sce/mod-0188-outbox-hardening
ref: df76d148bd6ebac08c018d7cdbb405d254995f3d refs/remotes/origin/feature/sce/mod-0188-outbox-index-followup
ref: d722bed97bd7e2babdc94f439def57bf6fb551cd refs/remotes/origin/feature/sce/mod-0188-product-master-uom
ref: d0a7016fb58b365653c4cd4de5a3400ae90811b5 refs/remotes/origin/feature/sce/mod-0188-uom-pack-revision
ref: c0e025d46ac394acc07a0be9f8108ad8702b115a refs/remotes/origin/feature/sce/mod-0189-0191-nav-phase1-fix
ref: c3c41cbcbfebc2a02309fec0db57ddf448ed1ec4 refs/remotes/origin/feature/sce/mod-0189-bound-run-contract
ref: 71700e32a7ee0b394152bcff4bb6b1d9e54c80d2 refs/remotes/origin/feature/sce/mod-0189-correlation-forwarding
ref: 802c1f19fb8ece687d12c1006fef2154bf8d6f2a refs/remotes/origin/feature/sce/mod-0189-current-week-fix
ref: f7b1dd965a04adb8615313f377127a723a0beb3b refs/remotes/origin/feature/sce/mod-0189-mrp-core
ref: 0ef64997a3701cf80efc55c9bf3498e86efbf82a refs/remotes/origin/feature/sce/mod-0189-mrp-replenishment
ref: 836e3d6cb2dfe945829bb72495a2aae4d65426e8 refs/remotes/origin/feature/sce/mod-0189-safety-stock-consumer
ref: 15f9cb9b6c4dd532f647fc2a19c9827e04e39623 refs/remotes/origin/feature/sce/mod-0190-0192-bounded-slice
ref: 093aa5da4b212ca28582fe1e9d827ce76c23b209 refs/remotes/origin/feature/sce/mod-0190-0192-g7-grant-removal
ref: f38bc3784e25bd8c2a805916b4ef40a872f212e8 refs/remotes/origin/feature/sce/mod-0191-activation-override-ui-scope
ref: 189128a6722ae35c4818773e30d869d1d52d90dd refs/remotes/origin/feature/sce/mod-0191-effective-quantity
ref: 1eb196a94d5423ac2b438046e5d1ad0be44358c7 refs/remotes/origin/feature/sce/mod-0191-safety-stock-optimization
ref: 4472a1daa74eab1a4cc2497c9eaa853424c14b2f refs/remotes/origin/feature/sce/mod0147-dl1-01
ref: 1fb454cdb72bb9e260271c8f6416403471d88bde refs/remotes/origin/feature/sce/mod0147-dl2-01
ref: 80df006f19800f40fbbc363bfbbd2473a9004b97 refs/remotes/origin/feature/sce/mod0183-create-stock-fields-01
ref: f61ec53120865f5fd1f064682f3298fbcbc02f00 refs/remotes/origin/feature/sce/mod0183-dl1-01
ref: bd5073836c6849e0f9c3111334982a9379e482c4 refs/remotes/origin/feature/sce/mod0183-dl2-01
ref: b3edcec7c9bcc3fd53489df9b1d225476c38c78d refs/remotes/origin/feature/sce/mod0183-dl3-01
ref: f734f37d7af4c47bf172714dfa244a23d6660f40 refs/remotes/origin/feature/sce/mod0186-dl1-01
ref: fc5b6e4603d758f511cf08b3eb8b6c6c91c7da94 refs/remotes/origin/feature/sce/mod0186-dl2-01
ref: e35e39a75719bf1c21c3176d64fd56ac8f15900a refs/remotes/origin/feature/sce/mod0186-receipt-exit-01
ref: 8edb2e5465b3f559d3932192df1cfafba5ae5ae4 refs/remotes/origin/feature/sce/mod0186-received-location-01
ref: ff3ca9b3c33301b8fc706ac26eacc3a96bd51ac9 refs/remotes/origin/feature/sce/mvp4-date-stable-tests
ref: 16e657977c0f441ea141d83aebdc7f3f06ba87cf refs/remotes/origin/feature/sce/mvp6-g5-logistics-golden-flow
ref: 563d98d23affe062548e74471ebab2b20588d050 refs/remotes/origin/feature/sce/mvp6-open-findings-01
ref: 52bdfd20d3af1dc53700cdb67ed2614d2f604a79 refs/remotes/origin/feature/sce/mvp6-ops-runbook-dcp009-01
ref: 1ca0e36ccf8ef323955abfdbcba32406b5a6034e refs/remotes/origin/feature/sce/mvp6-screen-fixes-a-01
ref: d8d03f7ab07ce5fab93e0a7330902109af4b81b7 refs/remotes/origin/feature/sce/real-identity-tests-01
ref: 340254488a9fe330636ddb475c11030198f4f9d9 refs/remotes/origin/feature/scmm-content-studio
ref: d2507684741e61f2c41d741f884ece7257fc92b3 refs/remotes/origin/feature/slug-login-catalog-pages-api-proxy
ref: ff03c718f88f296b872e054caba02b330556346a refs/remotes/origin/feature/structured-content-messaging
ref: 581876dacf867e552b54f1e2c1161b42816b1bd0 refs/remotes/origin/feature/task-templates-chain
ref: 88a6b49385404d11206d38fa8300a45272e020e2 refs/remotes/origin/feature/tenant-auth-token-flow
ref: 1deb2947edd30ca11655fbd36b4844447cc2240d refs/remotes/origin/feature/tenant-lifecycle-c3
ref: 4adc67443f466b2f9e55037bf88212fe4287a842 refs/remotes/origin/feature/tenant-management-v2
ref: c8fa99e31134beb6fd4e9a4c8b031f33ccb90971 refs/remotes/origin/feature/tenant-organization-mdm
ref: 6db64e7f57e276d6409c2236863ef7a5012adbe8 refs/remotes/origin/feature/tenat-management
ref: aee7fa7146b6c2b104e84aaf7ae5241c5677b91e refs/remotes/origin/feature/workcenter
ref: 94638e0c9afc9f22914ae2779bc4cfb5c39a16d0 refs/remotes/origin/feature/workcenter-frontend
ref: 8ccb21a666a5050ba5cc3e54f65920689718c52a refs/remotes/origin/feature/workcenter-kanban-board
ref: f68e5c6d120629ea2958b77cfc140ee52c04e0eb refs/remotes/origin/feature/workcenter-ux
ref: 93d8ff0f9c6ceb7beadea52824f75391d2091e3b refs/remotes/origin/features/referencedata
ref: 61986db346419023483d3b19961c8eb909f7197c refs/remotes/origin/fix/active-switch-binding
ref: 353090ca5461af4f1f4f499c7425f5fe339e12f2 refs/remotes/origin/fix/auth/esign-log-capture-01
ref: 05380a0fbb17fa606e3283c5e51359ac2f4d31b5 refs/remotes/origin/fix/bl-470-procurement-gateway-port
ref: 5cf18476876e7b04e6852cdc9ed96e9a0c5001ce refs/remotes/origin/fix/brd-tenant-crm-sets
ref: 8273197c0bf1234b027b2d2e13cd4708fd3c7996 refs/remotes/origin/fix/central/bl501-outbox-race
ref: bce7d8b4e9a58b1428c2b3f6cab55010cc2bdcdf refs/remotes/origin/fix/chunked-cookie-and-nav-retry
ref: d02620a5d6915cf92aa0fbdaf449e0faa1db0629 refs/remotes/origin/fix/ci/inventory-sweeper-collections-01
ref: e01d27f526563185907d3519e6b8f460a938aec2 refs/remotes/origin/fix/ci/phase1-cross-db-test-boundary
ref: 24d436326e2601f690b148263ad266341a394464 refs/remotes/origin/fix/ci/test-hiz-01-green
ref: f0892cf38f7d4be83ae72ec18ec2320948077eb9 refs/remotes/origin/fix/crm-iis-hosting
ref: 73c0e790f2203a10942dd127268f6330cdf89d16 refs/remotes/origin/fix/crm/apptests-green-01
ref: 9d20cea9c867fd171896191db0c315540cdf9deb refs/remotes/origin/fix/crm/audit-central-knowledge-01
ref: fcd8d1bd304327db302ea0018ca1d35d472977af refs/remotes/origin/fix/crm/web-js-legacy-tests
ref: f8bb301bd387bea464c2baa4b3a587fb83a3e9e0 refs/remotes/origin/fix/css-brace-and-platform-boot
ref: 949d5f61fe7ce6f4f8d4bd47df6d18449fcc16aa refs/remotes/origin/fix/dm-test-drift
ref: df9a1a5d16b4dd878597eac19fd12785ede285ec refs/remotes/origin/fix/ees/append-only-every-pr-01
ref: 14a48c1c66cbbd9c9a61626ff2d4275b1d0b6eeb refs/remotes/origin/fix/ees/s2-onay-baslangic-01
ref: 53b3d2ca6fb10c1bb8bbd3f1d13b8369c73fb806 refs/remotes/origin/fix/ees/s2-onay-onarim-01
ref: ed37eb56d59d9fcd4856e2c299b7ad3e5ca2f9e2 refs/remotes/origin/fix/global-applicability-event-name
ref: cc071adcc66a98ec3d953a7fb6b82620c7b6f416 refs/remotes/origin/fix/hcm/test-own-mongod-01
ref: c89eb9a80a20fe1878f925d06162fd85e240afb9 refs/remotes/origin/fix/hr-integration-gaps
ref: 59e20af2934e71763e5614b76f9aa5d2829b3f6e refs/remotes/origin/fix/jwt-validation-refresh-logout
ref: 32e34dc6947193688246fc71e7712921b7262725 refs/remotes/origin/fix/mdm/gsku-neap-flaky-01
ref: 73a0c6ec6f718ab44dfbce06baf37840222c1daa refs/remotes/origin/fix/mg/test-ci-ready-01
ref: 0796a3160f7f0b3bc97ff0e0246fa17e55188c84 refs/remotes/origin/fix/mod-0143-invoice-error-l10n
ref: f8288816f614291b85ddf26e252bfc14a9b9d7a2 refs/remotes/origin/fix/module-domain-normalization
ref: bc258528fb715856a51d452a0ef781eb6490aba5 refs/remotes/origin/fix/mvp1-sec-esign1
ref: 36f39a881e5b07b4d81ae592e4e23a6fdca0ab79 refs/remotes/origin/fix/platform-correlation-context-di
ref: 63c7c42da0d2cdb13b1216482950bb3e1bb0c86b refs/remotes/origin/fix/platform-mdm-403-unavailable
ref: 65af10384585cd5d088d5eb5db5f1a11c89188b9 refs/remotes/origin/fix/platform/bounded-display-names-flaky-01
ref: 3e6b7f599b7d9844c3a8b53cb8bf5411b1a170ef refs/remotes/origin/fix/platform/subscription-test-date-01
ref: 9a131f819a2ce982616ada8277ce1f777943bad3 refs/remotes/origin/fix/platform/timesheet-notification-flaky-01
ref: 3bc729ac0b0bcd1bcfa108185eb9052cfbdc60d3 refs/remotes/origin/fix/pss/mod0022-audit-trail-01
ref: a3a4f33ddb8356326947344bcc098fdffe59fb9e refs/remotes/origin/fix/rbac-permission-module-attribution
ref: 116eede511087a57692a4fbfde24d6085784aac8 refs/remotes/origin/fix/sce/mvp6-s23-12-guard-01
ref: a5cc07953e9f8bedccd34b923e0e8a00534a6258 refs/remotes/origin/fix/sce/mvp6-sku-level-l10n-01
ref: 890f7cb9e0fbf18e5ca2c223eea21d8de7d186f3 refs/remotes/origin/fix/sce/mvp6-web-js-reds-01
ref: d32272b2777f2f251bb5d8c1ed185a0c1880cfb4 refs/remotes/origin/fix/setup/ac-coverage-windows-01
ref: 70461544af6590e57ebb0e85718da9f2705bbe11 refs/remotes/origin/fix/setup/approval-shared-memory-01
ref: cfaa86d4d8933250276689544f010666280fbcf4 refs/remotes/origin/fix/setup/gate-fetch-no-shallow-01
ref: 643df5a99fd74acb7b7b6103c79ab242c2bc204c refs/remotes/origin/fix/task-center-live-defects
ref: db96a91114962019932c7ff0b0db520921884aad refs/remotes/origin/fix/tasks-menu-naming-and-l10n
ref: a1f4083d1c8de42a520a10c95c07bc3d7c1f09a3 refs/remotes/origin/fix/tenant-module-entitlement-platform-context
ref: 6c55e27c5d8ff39958f356fffa66783bf1e72d34 refs/remotes/origin/fix/test-hiz-01-platform-suspend-race
ref: 075de7dcea9cea47fa635f90166caaf7be9e377e refs/remotes/origin/fix/token-refresh-same-request
ref: a6a04fabd9e004085f1dcd292e21e6e52e4a1eb0 refs/remotes/origin/fix/treasury/currency-lookup-set-01
ref: 326664218b2ffdfd39f23768a1c284f156af8c76 refs/remotes/origin/fix/wc-outbox-assignee
ref: 2984e4e04e3d423840a635cf9de98c906d740d2a refs/remotes/origin/fix/wcn-source-navigation
ref: a4762d3702ca9d9f6f7fa214590a1cec68e805d4 refs/remotes/origin/fix/wcn-stale-pool-comment
ref: 005db9cc4724a8dbaf9e9127897a1832b5e8a883 refs/remotes/origin/fix/workcenter-role-testing
ref: cf7e468aad72501072d9f4f70cfd2dd45c0910a6 refs/remotes/origin/fix/workcenter/js-guard-lists-01
ref: 99b6b10bbc673a16d44c59374a59370d7790e44e refs/remotes/origin/future/platformUI
ref: d2ad629d89f70e7fad31997382cb0cc6128dd479 refs/remotes/origin/hr-future
ref: 93279a1e2b31073df1dd78b7ffc886a7b450b245 refs/remotes/origin/ia/governance-structure
ref: d30ac068f917dc892ef1e58b3519771609e1977b refs/remotes/origin/integration/2026-08-27
ref: a357acf54559db3652c693a62cb33a59fef97950 refs/remotes/origin/integration/2026-08-28
ref: df0562ad1fd3a95162252358e8e1b90e48625c6e refs/remotes/origin/integration/2026-08-29
ref: 405c17187db613dc6b308245bd2bd22fa29552f0 refs/remotes/origin/integration/2026-08-29b
ref: 961cae860e4fb5472888f60e15e81742265c7a11 refs/remotes/origin/integration/2026-09-21-test
ref: bfa6286eca18c7dbef13b14ca03908d93006f645 refs/remotes/origin/integration/ct-legacy-post-closure-01
ref: 85e3b1eeca0e04c8089604cb04f85c1227b2c7a8 refs/remotes/origin/main
ref: 7a4180358d4348f2da0499686f74028798d1a248 refs/remotes/origin/mod-0262-documentrepository-d5-wip
ref: 673f48a13d2b361574846833c80c2993f7ca6893 refs/remotes/origin/test/crm-content-visit-e2e
ref: 024fd620b27ec95b25c0cd3043606b545b46c44e refs/remotes/origin/test/sce/gateway-tour-probe-01
ref: 37347e4db2432fb1fe24d7622b9924d74bf24602 refs/remotes/origin/test/test-hiz-01-auth-app
ref: 678a5a308f3bbf254e6dbbeb0ecf6aacfce8bdd6 refs/remotes/origin/test/test-hiz-01-guard-tests
ref: a95b484aa6ed87d70b2562feaa28ff63ea172053 refs/remotes/origin/test/test-hiz-01-platform-fast
ref: 1e8abbca6f210de01dcc6f58220a07a93978ee8d refs/remotes/origin/test/test-hiz-01-redirect-port
ref: f8ea0ad203fae28172fe3904887f8e219f27da61 refs/remotes/origin/test/test-hiz-01-shared-mongo-batch-1
ref: b1785eb6c2836ff4d762d405964963519eee399b refs/remotes/origin/test/test-hiz-01-shared-mongo-batch-2
ref: d43e51c373bab4272267616fc5f533c714e03526 refs/remotes/origin/test/test-hiz-01-shared-mongo-pilot
ref: d29889e0882b89c3bf00ce4d521633a1a52c3a3d refs/remotes/origin/wip/bl030-datetimeoffset-sort
ref: 7cb7a895c2734faa698085b31cbc159b4fd39db7 refs/remotes/origin/wip/idpill-experiment
sonuç: inceleme gerekli — her bulgu için karar ve gerekçe iş paketi kaydına yazılmalı
çıkış: 3
rapor-sha256: 0d42e79d2b715be462849544d2d1b91729719dbdf720c2cebc265b7bcbf457b7
```

NE: Apply only the decided Y3 correction to the frozen SOURCE01 external listener observation during the separately authorized preparation phase. After independent source closure and a separate measurement decision, collect the same eight named RED and exact-RAW restore-GREEN pairs on G3.
NEDEN: R1 stopped on initial acquisition; R2 NEG01 provided one valid pair and NEG02 stopped on its first listener identity error (PID28664, fresh TCP #8 followed by CIM #9 with only ExecutablePath present-null). R2 test PID25100 was a different process. The target exit time and the cause of the null field remain unknown. Do not count the historical observation under the new method or infer a shared root cause.
Konumlar. V=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d, E=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01, deliveryR=C:/Users/epenc/.codex/worktrees/pvg-ct-handoff/ERP-vNext-git, authorW=C:/Users/epenc/.codex/worktrees/pvg-acl-win-r1/ERP-vNext-git, auxG=C:/Users/epenc/.codex/worktrees/pvg-acl-neg-base/ERP-vNext-git, Oold=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01, O1=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r1, auxG2=C:/Users/epenc/.codex/worktrees/pvg-acl-neg-g2-base-01/ERP-vNext-git, O2=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2, failed-original=C:/Users/epenc/.codex/worktrees/pvg-acl-neg-01/ERP-vNext-git, failed-R1=C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r1-01/ERP-vNext-git. Helper G3 now uses the same physical auxG2 checkout. O3=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3. Oold/O1/O2 and all prior scratch trees, including the preserved NEG02 mutant, are historical and read-only. Use only the eight literal new G3 worktrees, in sequence.

NASIL:
1. Root verifies current in-force authority, exact READY row and DoR, independent fresh-context full HIGH for the exact final prompt and normal source pack, normal registered require_decision/PQG actual 0 and dispatch. Only a separate PREPARATION_GO bound to actual WP, prompt SHA and matrix SHA permits new external preparation under O3. During preparation do not mutate the scratch sources or run SDK, tests, classifier, observer, native acquisition, traffic or event capture. PREPARATION_GO must carry status=decided, work_packages=WP-0230-DL12-ACL-NEG-01-R3, phase=preparation-only, decision=PREPARATION_GO, prompt_sha256 and matrix_sha256. The actual commit/path and digest belong to that future decision.
2. Root and the worker repeat the real source, actual permissions, policy, tool/cache, path, genuine profile and case freshness checks at the proper phase. Static HIGH assesses the method, case and reader protocol against the normal bytes. Root verifies the dated independent appraisals and control records before dispatch. At the phase preflights Root and the worker compare the actual pinned inputs and fresh per-case physical state. Preserve previous STOP evidence and consumed R2 authority.
3. Product F=c97efc9b3683f90dfa09650f9be875deb9b26cfc, parent B=a08c2bd49a822c931379eea43a0de62b6e5d1371, tree 88fb49d2a5b1d43ff39d2f9eeb7c36b8b8a91791; tarihsel G=c7d550e0d70c790dec042a941f66d596200f302c, tree e360f5650a86307890f7473f3cc092ff4c684409. G2=02ea69de4fe487b500f5054a3091ddfeff497abf, parent G, tree 50ed764a87b26d0780215040babde1196be3d9a6. Host RAW 8d6fd5e657e13e82a22199bb876f22b7fb9d6e1ad556148a65d8ce7a9328f528 / LF c0c390562b18cf759ac3141e6fa873743f2db20abeeac373f4801f31fe366c65 / Git e3e9f4b08dd6f6e7397ce55e14a454ef5121a93d. Tarihsel F→G 11 fark aynı kalır; G→G2 yalnız mevcut audit dizinine ordinary 100644 carrier ekler. Manifestteki Git G NUL vektörü ve 11 fark ön-imgelerinden F ve G ağaçlarını hesapla. Gerçek ZIP blobunu sıraya ve moduna göre ekle, alt ağaçları Git tree kurallarıyla yeniden hashle. Verify the historical G2 tree against its committed object. Add exactly the new G3 100644 blob to the existing audits directory. Rebuild tree fe451b738c06d0666cd772f56f2ba865cf7e01cf and actual commit c194df82d92bc55113375a0f444f2ecd7097898d with parent 02ea69de4fe487b500f5054a3091ddfeff497abf. F→G3 has 13 changed paths and 27149 equal complement entries. Both carriers are inert for the seven selectors, the complete 321 decision paths (302 MD, 19 other) and the project closure. Compare 59/59/302/5/10/8/6, eight projects, 16 edges, zero explicit Imports, 149 project-subtree paths and eight fixed files; verify the resulting 546 RAW/canonical bindings. Common GREEN is historical F only.
Actual G3 Git commit body lossless RFC4648 Base64 (283 B / SHA256 e85ccf7a9d96b3f5822602bab0ceb4f69b082be9f8200ea67c75575533cafa29):
dHJlZSBmZTQ1MWI3MzhjMDZkMDY2NmNkNzcyZjU2ZjJiYTg2NWNmN2UwMWNmCnBhcmVudCAwMmVhNjlkZTRmZTQ4N2I1MDBmNTA1NGEzMDkxZGRmZWZmNDk3YWJmCmF1dGhvciBFbGlrUGVuY28gPGUucGVuY2l5ZXZAZ3JhbmRtZWRpY2FsLmV1PiAxNzk2MTA4NjQ0ICswNDAwCmNvbW1pdHRlciBFbGlrUGVuY28gPGUucGVuY2l5ZXZAZ3JhbmRtZWRpY2FsLmV1PiAxNzk2MTA4NjQ0ICswNDAwCgpkb2NzKHB2Zyk6IGFkZCBib3VuZGVkIFIzIG9ic2VydmVyIHJldmlldyBjb250ZXh0IHNuYXBzaG90Cg==
Root’s dated G3 helper source projection: product_F=c97efc9b3683f90dfa09650f9be875deb9b26cfc, execution_G=c194df82d92bc55113375a0f444f2ecd7097898d, blocking_gaps=[], full_tree_complement.equal_path_mode_type_oid=true, compared_unchanged_entries=27149. Source inventory ACL-NEG-R3-G3-ACTUAL-SOURCE-INPUT-MANIFEST-02.json (17455819 B / SHA256 d0be6e970dabac9f65077b0992a1bd6de36336fbb00d8adad2afa74f6c57687a) and its proof are dated single-helper evidence. Root records independent acceptance of this helper observation. The full appraisal and proof are original inputs to Root’s dispatch check. Root reports that across eight actual worktrees the recorded dual inventories returned 27163 files including Git pointer, 4681 directories, clean tracked/index/no bypass/untracked/ignored/reparse, 546 effective and 66 prospective direct inputs and 21 real ancestor directories each. Use the normal production N and actual fresh per-case bytes at execution.
4. Carrier içindeki asıl F author handoff, manifest, index, Source02, normal GREEN inceleme/proof, target/full TRX, seçilmiş capture/cleanup ve DLL/PDB’yi manifestteki kökenle karşılaştır. Önceki kayıtların dış yolları tarihsel tanımlayıcıdır. Author manifest4f5e461996e9916f17a83c5c0a71501f396c35b74478aff35c1307f6f18ca1f0, index31e28157f3b26485d1d864ecbce678d0a5f198ff96c97429c345c78441964e44; normalGREEN review060965f29c40b01872698865e425485f0fd64892e73af6bd880c529aa9792818/proof02f90e85e9a3d1e7bbc1a5895e82a0d44726eb3f5b226fbcde9983b4f85d8edd is UYGUN ONLY normalF. Target03TRX2afea5033708bc59380f6360e3e7b0c5799057bcdb1eb8cadcf058d2494543f6=1Passed/test0known0. CommonfullFTRX6360adbfcdc42a86839575e741a7e5c27663319e7f70e8026b03b6990ce8d19b=456uniquePassed/exact35subset/0fail0skip/test0known0. DLL2ee23ec1680963caa97237b23d893c92fcbf4f40f1bc6401cc7621070f7ce89c/PDB5bcb1ca6e6b95aff251b70d7078d9ca5ad250a7069042642bbef8423d55964c4 are preserved reference binaries, not reused for fresh scratch tests. Some35 rows are InMemory; no35mongodstart claim. Reference archive439bac5d4e6dae4ca1758ae6da8521c59e2724663dcb567d68a1792c36e93ee5/source-pins entrybf959e19588431f95eb0f35ae08fcabd4d6a1383124812338d0d288164b24c1d holds exact456/35 arrays. SHA sortedUTF8LF+trailingLF=dc1e908416fd449020a9abcae0ff0f02671ba54e8bf36a9e065051ad912e4adb. CommonGREEN remainsF, supported by actual inputequality, not relabeled G-run; no full456×8/separate35suite.

Tam literal yürütme matrisi. The exact UTF-8 bytes between the fences including final LF equal ACL-NEG-R3-G3-EXECUTION-MATRIX-01.json, 86791 B / SHA256 fcf0b5077ea00dcfc0fc573060b42c69660cb78e9907b55ee28d977cb016cfd4. Do not reserialize for this comparison. All 16 sets of argv, outputs, classifier TRX and all eight actual cwd/branch/HEAD/tree bindings come from the embedded data. Each actual branch creation returned 0; the managed operation process-exit field is null. Stage commands are reserved for the separate MEASUREMENT_GO. The matrix historical_provenance and PLANNED state are dated.

```json
{
  "utc": "2026-12-01T07:23:42.686938+00:00",
  "product_F": "c97efc9b3683f90dfa09650f9be875deb9b26cfc",
  "execution_G": "c194df82d92bc55113375a0f444f2ecd7097898d",
  "G_tree": "fe451b738c06d0666cd772f56f2ba865cf7e01cf",
  "metadata_source_R": "c6876a15743a4886c35c81e878ab335f7b261fa7",
  "case_count": 8,
  "case_order": "sequential one native writer",
  "cases": [
    {
      "case": "NEG01",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r3-g3-01/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r3-g3-01",
      "HEAD": "c194df82d92bc55113375a0f444f2ecd7097898d",
      "tree": "fe451b738c06d0666cd772f56f2ba865cf7e01cf",
      "branch_creation_actual_exit": 0,
      "branch_creation_stdout": "",
      "branch_creation_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r3-g3-01'\n",
      "status": "",
      "tracked_files": 27162,
      "physical_files": 27163,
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
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg01",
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
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg01/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg01/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg01/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg01/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg01/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg01/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg01/empty-feed",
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg01/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg01/results/red/acl-neg01-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg01/results/red/acl-neg01-red.trx"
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg01/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg01/results/restore-green/acl-neg01-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg01/results/restore-green/acl-neg01-restore-green.trx"
        }
      },
      "fixture_count_expectation": "0",
      "Mongo_count_expectation": 0,
      "source_tree_clean_ignored_empty_and_unstarted": true,
      "managed_setup": {
        "utc": "2026-12-01T07:10:30.047494+00:00",
        "managed_operation_id": "6a056893-694f-4359-bf5c-13f4908aefd1",
        "managed_revision": 100,
        "managed_stage": "completed",
        "managed_process_exit": null,
        "branch_setup_receipt": {
          "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R3-G3-SCRATCH-01-SETUP-01.json",
          "bytes": 725,
          "sha256": "9738ced432b5df812168c1106a53efc540d44807854e36895a1d2d2c975b5112"
        }
      },
      "effective_input_count": 546,
      "prospective_direct_source_count": 66,
      "named_project_ancestor_count": 21,
      "ignored": ""
    },
    {
      "case": "NEG02",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r3-g3-02/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r3-g3-02",
      "HEAD": "c194df82d92bc55113375a0f444f2ecd7097898d",
      "tree": "fe451b738c06d0666cd772f56f2ba865cf7e01cf",
      "branch_creation_actual_exit": 0,
      "branch_creation_stdout": "",
      "branch_creation_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r3-g3-02'\n",
      "status": "",
      "tracked_files": 27162,
      "physical_files": 27163,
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
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg02",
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
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg02/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg02/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg02/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg02/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg02/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg02/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg02/empty-feed",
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg02/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg02/results/red/acl-neg02-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg02/results/red/acl-neg02-red.trx"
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg02/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg02/results/restore-green/acl-neg02-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg02/results/restore-green/acl-neg02-restore-green.trx"
        }
      },
      "fixture_count_expectation": "0",
      "Mongo_count_expectation": 0,
      "source_tree_clean_ignored_empty_and_unstarted": true,
      "managed_setup": {
        "utc": "2026-12-01T07:10:31.705526+00:00",
        "managed_operation_id": "cc913cf3-e81a-4b63-a9a9-e9e386ec408e",
        "managed_revision": 101,
        "managed_stage": "completed",
        "managed_process_exit": null,
        "branch_setup_receipt": {
          "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R3-G3-SCRATCH-02-SETUP-01.json",
          "bytes": 725,
          "sha256": "c950606f5a85bc808065aeb7cab2dabd6cf06dc6061fbf9d96b42a2181e469d0"
        }
      },
      "effective_input_count": 546,
      "prospective_direct_source_count": 66,
      "named_project_ancestor_count": 21,
      "ignored": ""
    },
    {
      "case": "NEG03",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r3-g3-03/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r3-g3-03",
      "HEAD": "c194df82d92bc55113375a0f444f2ecd7097898d",
      "tree": "fe451b738c06d0666cd772f56f2ba865cf7e01cf",
      "branch_creation_actual_exit": 0,
      "branch_creation_stdout": "",
      "branch_creation_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r3-g3-03'\n",
      "status": "",
      "tracked_files": 27162,
      "physical_files": 27163,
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
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg03",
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
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg03/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg03/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg03/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg03/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg03/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg03/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg03/empty-feed",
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg03/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg03/results/red/acl-neg03-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg03/results/red/acl-neg03-red.trx"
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg03/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg03/results/restore-green/acl-neg03-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg03/results/restore-green/acl-neg03-restore-green.trx"
        }
      },
      "fixture_count_expectation": "0",
      "Mongo_count_expectation": 0,
      "source_tree_clean_ignored_empty_and_unstarted": true,
      "managed_setup": {
        "utc": "2026-12-01T07:12:44.172230+00:00",
        "managed_operation_id": "7eec87b6-c87f-4eb9-9b75-6ddaffc7541f",
        "managed_revision": 101,
        "managed_stage": "completed",
        "managed_process_exit": null,
        "branch_setup_receipt": {
          "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R3-G3-SCRATCH-03-SETUP-01.json",
          "bytes": 725,
          "sha256": "e840d901f6da5256a184cecf1ab41aa98362fc948efb46deefbf7a3acf778713"
        }
      },
      "effective_input_count": 546,
      "prospective_direct_source_count": 66,
      "named_project_ancestor_count": 21,
      "ignored": ""
    },
    {
      "case": "NEG04",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r3-g3-04/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r3-g3-04",
      "HEAD": "c194df82d92bc55113375a0f444f2ecd7097898d",
      "tree": "fe451b738c06d0666cd772f56f2ba865cf7e01cf",
      "branch_creation_actual_exit": 0,
      "branch_creation_stdout": "",
      "branch_creation_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r3-g3-04'\n",
      "status": "",
      "tracked_files": 27162,
      "physical_files": 27163,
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
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg04",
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
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg04/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg04/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg04/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg04/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg04/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg04/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg04/empty-feed",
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg04/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg04/results/red/acl-neg04-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg04/results/red/acl-neg04-red.trx"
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg04/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg04/results/restore-green/acl-neg04-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg04/results/restore-green/acl-neg04-restore-green.trx"
        }
      },
      "fixture_count_expectation": "0",
      "Mongo_count_expectation": 0,
      "source_tree_clean_ignored_empty_and_unstarted": true,
      "managed_setup": {
        "utc": "2026-12-01T07:12:45.937993+00:00",
        "managed_operation_id": "70dc7181-3c91-4302-a5cd-c52685e30411",
        "managed_revision": 101,
        "managed_stage": "completed",
        "managed_process_exit": null,
        "branch_setup_receipt": {
          "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R3-G3-SCRATCH-04-SETUP-01.json",
          "bytes": 725,
          "sha256": "e133cd19d9e5e268f5b2bf78fd87ffda77d9518f27a0cd28b3046af3fc83de40"
        }
      },
      "effective_input_count": 546,
      "prospective_direct_source_count": 66,
      "named_project_ancestor_count": 21,
      "ignored": ""
    },
    {
      "case": "NEG05",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r3-g3-05/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r3-g3-05",
      "HEAD": "c194df82d92bc55113375a0f444f2ecd7097898d",
      "tree": "fe451b738c06d0666cd772f56f2ba865cf7e01cf",
      "branch_creation_actual_exit": 0,
      "branch_creation_stdout": "",
      "branch_creation_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r3-g3-05'\n",
      "status": "",
      "tracked_files": 27162,
      "physical_files": 27163,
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
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg05",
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
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg05/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg05/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg05/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg05/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg05/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg05/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg05/empty-feed",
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg05/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg05/results/red/acl-neg05-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg05/results/red/acl-neg05-red.trx"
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg05/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg05/results/restore-green/acl-neg05-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg05/results/restore-green/acl-neg05-restore-green.trx"
        }
      },
      "fixture_count_expectation": "actual own fixture positive create/delete/finalAbsent",
      "Mongo_count_expectation": 0,
      "source_tree_clean_ignored_empty_and_unstarted": true,
      "managed_setup": {
        "utc": "2026-12-01T07:14:52.345406+00:00",
        "managed_operation_id": "dc3fc0d1-77ae-47bb-af9e-c802be562e13",
        "managed_revision": 100,
        "managed_stage": "completed",
        "managed_process_exit": null,
        "branch_setup_receipt": {
          "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R3-G3-SCRATCH-05-SETUP-01.json",
          "bytes": 725,
          "sha256": "5585ead8aaca112b41e996d4fdb0159686f7f1e509f3bd711530567088bbd940"
        }
      },
      "effective_input_count": 546,
      "prospective_direct_source_count": 66,
      "named_project_ancestor_count": 21,
      "ignored": ""
    },
    {
      "case": "NEG06",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r3-g3-06/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r3-g3-06",
      "HEAD": "c194df82d92bc55113375a0f444f2ecd7097898d",
      "tree": "fe451b738c06d0666cd772f56f2ba865cf7e01cf",
      "branch_creation_actual_exit": 0,
      "branch_creation_stdout": "",
      "branch_creation_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r3-g3-06'\n",
      "status": "",
      "tracked_files": 27162,
      "physical_files": 27163,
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
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg06",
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
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg06/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg06/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg06/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg06/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg06/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg06/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg06/empty-feed",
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg06/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg06/results/red/acl-neg06-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg06/results/red/acl-neg06-red.trx"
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg06/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg06/results/restore-green/acl-neg06-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg06/results/restore-green/acl-neg06-restore-green.trx"
        }
      },
      "fixture_count_expectation": "actual own fixture positive create/delete/finalAbsent",
      "Mongo_count_expectation": 0,
      "source_tree_clean_ignored_empty_and_unstarted": true,
      "managed_setup": {
        "utc": "2026-12-01T07:14:54.358638+00:00",
        "managed_operation_id": "1e8e513e-ed55-4f0e-a44c-0faa77d4db2b",
        "managed_revision": 100,
        "managed_stage": "completed",
        "managed_process_exit": null,
        "branch_setup_receipt": {
          "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R3-G3-SCRATCH-06-SETUP-01.json",
          "bytes": 725,
          "sha256": "1df03f928ba6e99889fc07cf355ebe65831315a5d3c3ef60ebda9f657f89a961"
        }
      },
      "effective_input_count": 546,
      "prospective_direct_source_count": 66,
      "named_project_ancestor_count": 21,
      "ignored": ""
    },
    {
      "case": "NEG07",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r3-g3-07/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r3-g3-07",
      "HEAD": "c194df82d92bc55113375a0f444f2ecd7097898d",
      "tree": "fe451b738c06d0666cd772f56f2ba865cf7e01cf",
      "branch_creation_actual_exit": 0,
      "branch_creation_stdout": "",
      "branch_creation_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r3-g3-07'\n",
      "status": "",
      "tracked_files": 27162,
      "physical_files": 27163,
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
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg07",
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
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg07/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg07/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg07/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg07/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg07/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg07/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg07/empty-feed",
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg07/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg07/results/red/acl-neg07-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg07/results/red/acl-neg07-red.trx"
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg07/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg07/results/restore-green/acl-neg07-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg07/results/restore-green/acl-neg07-restore-green.trx"
        }
      },
      "fixture_count_expectation": "actual own fixture positive create/delete/finalAbsent",
      "Mongo_count_expectation": 0,
      "source_tree_clean_ignored_empty_and_unstarted": true,
      "managed_setup": {
        "utc": "2026-12-01T07:17:23.667682+00:00",
        "managed_operation_id": "7e9d39be-2442-4c6c-a030-b41fd5090dcb",
        "managed_revision": 100,
        "managed_stage": "completed",
        "managed_process_exit": null,
        "branch_setup_receipt": {
          "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R3-G3-SCRATCH-07-SETUP-01.json",
          "bytes": 725,
          "sha256": "455dd3cf9cf62d6a8cc28c648945ad16fa50bf6a6261aef2337ece95406bbbe8"
        }
      },
      "effective_input_count": 546,
      "prospective_direct_source_count": 66,
      "named_project_ancestor_count": 21,
      "ignored": ""
    },
    {
      "case": "NEG08",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r3-g3-08/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r3-g3-08",
      "HEAD": "c194df82d92bc55113375a0f444f2ecd7097898d",
      "tree": "fe451b738c06d0666cd772f56f2ba865cf7e01cf",
      "branch_creation_actual_exit": 0,
      "branch_creation_stdout": "",
      "branch_creation_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r3-g3-08'\n",
      "status": "",
      "tracked_files": 27162,
      "physical_files": 27163,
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
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg08",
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
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg08/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg08/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg08/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg08/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg08/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg08/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg08/empty-feed",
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg08/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg08/results/red/acl-neg08-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg08/results/red/acl-neg08-red.trx"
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg08/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg08/results/restore-green/acl-neg08-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg08/results/restore-green/acl-neg08-restore-green.trx"
        }
      },
      "fixture_count_expectation": "actual own fixture positive create/delete/finalAbsent",
      "Mongo_count_expectation": 0,
      "source_tree_clean_ignored_empty_and_unstarted": true,
      "managed_setup": {
        "utc": "2026-12-01T07:17:25.420243+00:00",
        "managed_operation_id": "46a657bc-b55d-4210-89d4-9831e156debc",
        "managed_revision": 101,
        "managed_stage": "completed",
        "managed_process_exit": null,
        "branch_setup_receipt": {
          "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R3-G3-SCRATCH-08-SETUP-01.json",
          "bytes": 725,
          "sha256": "21d92618caa5743aad090b7a37e88747a83337a0f653d5c96b4ce9316cbb4dca"
        }
      },
      "effective_input_count": 546,
      "prospective_direct_source_count": 66,
      "named_project_ancestor_count": 21,
      "ignored": ""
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
  "work_package": "WP-0230-DL12-ACL-NEG-01-R3",
  "rework_of": "WP-0230-DL12-ACL-NEG-01-R2",
  "current_dispatch_queue_source": "Root CT queue at c6876a15743a4886c35c81e878ab335f7b261fa7 records R3 PLANNED. The G3 snapshot queue is historical. Fresh dispatch decisions are separate.",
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
    "scope": "Prior matrix metadata and R1 outcome are historical. Current physical inputs are measured separately per case.",
    "R2_predecessor_matrix": {
      "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R2-G2-EXECUTION-MATRIX-01.json",
      "bytes": 79670,
      "sha256": "ff549d1dab16e696ce69624a21c50d82b57c20ac0743bf2736e9a6d67aedd4bf"
    },
    "R2_execution_G2": "02ea69de4fe487b500f5054a3091ddfeff497abf",
    "R2_tree": "50ed764a87b26d0780215040babde1196be3d9a6",
    "R2_work_package": "WP-0230-DL12-ACL-NEG-01-R2",
    "R2_valid_pairs": 1,
    "R2_state": "REWORK",
    "R2_first_STOP": "NEG02 RED / observer 98 after NEG01 completed",
    "R2_preparation_GO": "consumed",
    "R2_measurement_GO": "consumed",
    "R2_snapshot_commit_receipt": {
      "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R2-G2-SNAPSHOT-01-COMMIT.json",
      "bytes": 2382,
      "sha256": "352c7f425a5ad2ef7ea2da65726f1cc928854c946a09d8fec79ffddba94174eb"
    },
    "R2_setup_map": {
      "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R2-G2-SCRATCH-SETUP-MAP-01.json",
      "bytes": 10414,
      "sha256": "de31f2e21443ec443dad8621ecc1ab65c485f1431e03d81082f1bfa7b78cb462"
    }
  },
  "g3_snapshot_commit_receipt": {
    "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R3-G3-SNAPSHOT-01-COMMIT.json",
    "bytes": 1357,
    "sha256": "17ccb6cd18e93e2f52fcb939fb14b18e3be152726f0dc74b7f93040f0aec97ef"
  },
  "g3_setup_map": {
    "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R3-G3-SCRATCH-SETUP-MAP-01.json",
    "bytes": 27356,
    "sha256": "224561bbc0dcf6e60a371f3bd4947f5536ead17d747f4bafdf8b35b69a822ee4"
  },
  "g3_scratch_inputs": {
    "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R3-G3-SCRATCH-INPUTS-01.json",
    "bytes": 364832,
    "sha256": "b746560e7c5ac80e1d9beff1a924976ed62219aba5c02594084e83bd0efe6e4c"
  },
  "helper_source_input_manifest": {
    "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R3-G3-ACTUAL-SOURCE-INPUT-MANIFEST-02.json",
    "bytes": 17455819,
    "sha256": "d0be6e970dabac9f65077b0992a1bd6de36336fbb00d8adad2afa74f6c57687a"
  },
  "helper_source_input_proof": {
    "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R3-G3-ACTUAL-SOURCE-INPUT-MANIFEST-02.proof.json",
    "bytes": 7265,
    "sha256": "db6d53ef8433d3e553150ed151fa3fdd374352ce3f7089691a7959f415137448"
  },
  "helper_independent_review": {
    "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R3-G3-SOURCE-INPUT-REVIEW-01.md",
    "bytes": 7060,
    "sha256": "c6bb88477c0a9c166c8429c07c1c9c960456b496fc521a7724e1553855327ebd"
  },
  "helper_independent_review_proof": {
    "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R3-G3-SOURCE-INPUT-REVIEW-01.proof.json",
    "bytes": 30128,
    "sha256": "01d546432be54d11ec7e3faca3185dbb5b480d39ecff2609359fed669cb1fac7"
  },
  "state": "PLANNED",
  "new_valid_pairs": 0,
  "source_preparation_GO": false,
  "root_private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3",
  "prospective_direct_count": 66,
  "normal_source_count": null,
  "compiled_case_evidence_scope": "F anchors and the historic common GREEN remain on F. Each later case requires its own fresh compilation, binary/source association and named result.",
  "current_queue_snapshot": {
    "commit": "c6876a15743a4886c35c81e878ab335f7b261fa7",
    "path": "execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv",
    "blob": "4cf5bd337952bafff035b7b56c7c7e2a9c50ea1d",
    "bytes": 21679,
    "sha256": "0d332a16348f970ee751ba7c33d6622b904bd84091081db106a8641a1b6b25a5",
    "row": "WP-0230-DL12-ACL-NEG-01-R3\tneden: kod — MOD-0230 AC45 dış observer taze TCP satırında kesintisiz retained sahiplik atfı; her aday endpoint öncelemesi ve çoğul/bozuk aday STOP, aynı sekiz RED/exact restore GREEN\tMOD-0230\tPLANNED\tPVG CT\tWP-0230-DL12-ACL-NEG-01,WP-0230-DL12-ACL-NEG-01-R1,WP-0230-DL12-ACL-NEG-01-R2,WP-0230-DL12-PREP-WIN\t-\t2026-11-30\tdocs/records/audits/2026-11/pvg-acl-neg-r3-01/PREPARATION-PLAN-01.md\tdocs/records/decisions/2026-11/pvg-mod0230-acl-neg-r3-method-reassessment-01.md@ed30c235b963041734d4d9ee075a7ca00fa9475a"
  },
  "Y3_method_decision": {
    "commit": "ed30c235b963041734d4d9ee075a7ca00fa9475a",
    "path": "docs/records/decisions/2026-11/pvg-mod0230-acl-neg-r3-method-reassessment-01.md",
    "blob": "9b3fa516df25c40a9ad1a6d6d189ca27f57c31d7",
    "bytes": 10444,
    "sha256": "3d9562cdffbf8ba3d4aed6bcd0bd57e60527732198fb2969d7105516d5c90bd0"
  },
  "case_spec_binding": {
    "path": "docs/records/audits/2026-11/pvg-acl-neg-01/CASE-SPEC.json",
    "execution_G3_blob": "2b3f97493f72e4dae8f2f3a1ecc41c4182445a6d",
    "canonical": {
      "bytes": 25474,
      "sha256": "60f2102cec04189fad1bcd12de40e7148714c7dc19ca2fc100964eb1829e16aa"
    },
    "raw_in_each_worktree": {
      "bytes": 25781,
      "sha256": "acdbc8c17697d660a5c3ca628e9324d2acd967d1135c0be6087dee5f9d0278c5"
    },
    "case_order": [
      "NEG01",
      "NEG02",
      "NEG03",
      "NEG04",
      "NEG05",
      "NEG06",
      "NEG07",
      "NEG08"
    ],
    "product_F": "c97efc9b3683f90dfa09650f9be875deb9b26cfc"
  },
  "receipts_scope": "The stage work directory is the literal worktree in each case. Root private-output paths were absent at observation. Tool pins, cache settings and runtime protocol describe required future conditions; this inventory made no fresh tool/cache measurements."
}
```

|Case|Actual worktree|Actual branch|Actual private output|Fixture/Mongo expectation|
|---|---|---|---|---|
|NEG01|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r3-g3-01/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-r3-g3-01|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg01|0/0|
|NEG02|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r3-g3-02/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-r3-g3-02|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg02|0/0|
|NEG03|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r3-g3-03/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-r3-g3-03|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg03|0/0|
|NEG04|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r3-g3-04/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-r3-g3-04|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg04|0/0|
|NEG05|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r3-g3-05/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-r3-g3-05|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg05|actual own fixture positive create/delete/finalAbsent/0|
|NEG06|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r3-g3-06/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-r3-g3-06|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg06|actual own fixture positive create/delete/finalAbsent/0|
|NEG07|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r3-g3-07/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-r3-g3-07|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg07|actual own fixture positive create/delete/finalAbsent/0|
|NEG08|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r3-g3-08/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-r3-g3-08|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3/neg08|actual own fixture positive create/delete/finalAbsent/0|

No Git writes/refs/index/worktree creation/removal. Genuine .git/CallerFilePath root; no GIT_DIR/WORK_TREE/INDEX_FILE/fakeRoot/alternates/read-tree/update-ref/force/reset/clean/PathMap/#line/manualPDB/symlink source spoof. Readonly sandbox/quoting corrections are not runtime retries or mutant RED.
Matrix child_env_delta preserves genuine USERPROFILE/HOME/LOCALAPPDATA/APPDATA/SystemRoot, portableSDK/envflags and existing DITEN_TEST_MONGOD; changes only case private TEMP/TMP/CLIhome/HTTPcache/scratch. Before childcopy sanitization assert exact21GIT_CONFIGnames/count10/KEYvalues from pinned R2-CHILD-ENV-PREFLIGHT.json; remove21 only from childcopy, never log VALUEs, retain GIT_PAGER. No Environment.Clear/privateprofile/S86nativepreSDK/PATH/globalenv/config/cert/feed/cache mutation/install/download. Existingreadonlycache7578/c53a8769a8212c1b97fcc1d36380a8e81e5577b36cb193be709a3fb1873a3ad8: use actual offline_cache algorithm in ACL-PREP-WIN-R1-READONLY-ENV-01.json (sorted ordinalPOSIX fileSHA+twoSpaces+decimalbytes+twoSpaces+relativePath+LF, UTF8 SHA256). Verify before and after completion/STOP, not count-only. Output roots were absent atmatrix creation; create-new only after properphaseGO, no failedpath reuse. Compile normalbin/obj in truecaseworktree, no relocation.

Frozen preparation baseline. Use the current SOURCE01 original program and data bytes, diff, AST, manifest and handoff inside the supplied G3 carrier. Recheck the six declared files: run_matrix.py 47988 B / 6069cfee900680f4e1709187de5a83eb74a0743b7b21cf7810b0899b0ef19157; observe-case.ps1 51486 B / c3e54204d7cf1ee43985725286f5ce1fd8e689d35e7b151961d4d5bc7e2c1509; portable_metadata.py 13339 B / f08ac450cd5986f44d67fe269b80e61104739d2a7cd7408767353dff8aa35634; INPUT-READ-MANIFEST-01.json 73350 B / c7698113f9d17e7f4b0ee607d9d484e9fd2b01365032c419df2103c540aed7e1; LINKED-EVIDENCE-READ-01.json 188068 B / 85dcfdb0059ec9ec48ac6df461e7a9508e6088585aa4ab6ea381a809f04a3079; R2-PREPARATION-INPUTS-01.json 32078 B / ef39daa2288d6003a62c6242fce92cd2b0e63fa40ac8e59c2e87a29b15feec2b. R2 SOURCE01 is the only implementation base. Historical SOURCE04 is available to audit the earlier two multivalue PID-index changes. Both index changes have already landed. Preserve Poll-local snapshots, ordinal membership, copies of membership arrays with the same referenced tuple objects and all absent/single/multiple candidate behavior, including the explicitly changed listener-candidate cardinality rule below. Keep the builds at SOURCE01 433 and 458, after the existing refresh/acquisition/error-gap order, and do not interpose work into registry/Owned/accepted or alter Emit order. Keep the independent parser file byte-identical.
During authorized PREPARATION, change only the SOURCE01 external observer's selected listener attribution and its required evidence, plus the mechanical R3 bindings in both readers and in the three-program/three-data freeze. The method is narrowly defined by Y3. Preserve the limits of the API ownership handle proof; the fact that old runtime data might satisfy a later predicate never turns the R2 STOP into a success. No incremental benchmark or new process-lifetime diagnosis.
S1. For each actual fresh TCP Listen row reached, examine the raw original owner PID without converting missing/null/malformed values into zero. A valid foreign PID with zero Owned matches is outside the test scope; a genuine provider UInt32 zero may have zero matches. More than one Owned match is fatal, with raw row and all candidate keys, before any added CIM. For each owned candidate check its actual address and port before identity evaluation and before endpoint dedup. Only 127.0.0.1 or ::1 and valid allowed port pass. Reject missing/blank/malformed/out-of-range port and the four protected ports 27017, 5000, 5001, 5011. Capture both violations from the first offending endpoint where applicable. A preceding safe duplicate cannot authorize a later row. Do not claim coverage of rows or queries never reached after first STOP.
S2. Use only the fresh TCP row followed by its single existing target CIM query. Require all five CIM properties present, exactly one current row, only ExecutablePath exactly null. PID, parent, process name and full CIM UTC tick equal the previously verified identity. Before the TCP query the same uniquely associated owned object had a full live bracket; the exact Process/SafeHandle reference and ownership/borrowed association remain pinned without interruption through both queries. Require unchanged association, no prior gap/error/rejection/observedGone/nativeExited/pidReused. Missing property, empty/whitespace/wrong non-null path, mismatched tick/other field, multiple CIM rows or lost pin must STOP. A non-null path uses the existing full identity path with its own criteria. This special attribution neither fills the null with the historical path nor asserts process liveness or an uninterrupted socket lifetime. No extra HasExited/ExitTime or other getter, SafeHandle reacquisition, refresh, reopen, duplication, new API, extra query, thread or wait.
S3. Create a separate immutable scalar record for each permitted partial attribution. Bind original TCP fields, port and address checks, current null CIM fields, exact sequence/times, prior full association key and pin continuity. Retain a per-observation record even when the endpoint deduplicates. No full-Identity event, new live/exit inference or flag change follows from it. Failure to write this proof is STOP. Do not catch and discard an Identity exception to reach the partial branch.
S4. Only the normal test-observation listener at SOURCE01 Poll 566 may use this route. Primary acquisition, live parent, owned-refresh, snapshot/again, STOP termination, cleanup Poll 582/594/598 and final independent CIM/TCP absence keep their existing predicates and query order. The narrow pre-existing owned-refresh exit condition remains separate. Listener attribution cannot change nativeExited, observedGone, CIMConfirmed, pidReused, liveIdentityCaptured, last full-CIM/last live/absence flags. Keep deepest-first cleanup using the already verified retained object, single disposal for launcher/registry, unresolved checks, FSW/fixture/testhost and all existing gaps/deadlines. Preserve original and secondary cleanup errors separately. The selected attribution provides no further cleanup or termination authority.
- Runner'ın ortak main try'ındaki (397–555) ilk beklenmedik hata için 555–566 ilk traceback'i alır, current_source_is_mutant=null yapar; last_verified_source tarihsel kalır. Önce create-new CORE, flush/fsync girişimi; başarılıysa sonraki gerçek kaynak/RAW stat ve ayrı hata kayıtları. CORE yazımı gerçekleşemezse 592–608 ilk hatayı koruyan başka dosyaya flush/fsync dener ve gerekirse stderr'e son bir yazım girişimi yapar. Depolama/stderr arızasında teslim kanıtı kurulamaz. Pre-try yetki/önkontrol ve 392 authority yazımı ortak handler dışındadır; burada ortak CORE veya sabit 98 garanti edilmez. Final cache 609–613 ve index 619–625 hataları kendi tam traceback'ini ayrı olağan JSON alanlarına/kayıtlarına yazar; bu yazımlar fsync garantisi taşımaz. Gerçek secondary/final hata ve sekiz tamamlanmış çift birlikte olsa bile bütün koşum çıkışı 0 olmaz. Dış başlatıcının mevcutsa gerçek stderr ve exit kaydını koru; gözlenemediyse hangi kanıtın eksik olduğunu belirt. Yeni fallback, ek probe, blanket durability veya başka runner davranışı ekleme.
SOURCE01 reader bindings. Follow runner 23–39, 316–373, 392–396, 411–431, 489, 497–530, 539 and 615–617 and observer 1–53. Update WP/lane, G3/tree, audit path docs/records/audits/2026-12/pvg-acl-neg-r3-01, exact final prompt identity measured from the reviewed prompt bytes, this literal matrix, actual normal pack digest, phase decision paths and hashes, O3 and all eight actual cwd/output bindings. The exact final prompt is WP-0230-DL12-ACL-NEG-01-R3-v1.1.md in the registered Root prompts directory. No hardcoded earlier R2 receipt or GO can authorize R3. Bind the actual new results and sidecar names/pins, dates and limits. Keep the producer, parser, protected product/test inputs and all unrelated runner semantics unchanged.
Time and resource limits are inherited from the frozen SOURCE01 program, including the 300-second ordinary capture default, 420-second observer budget, existing 30+10-second exceptional waits, 5-second gap, 3000 ms, five-minute, 10-second and 10000 ms bounds at the named observer sites. Probe acquisition and endpoint selection do not buy additional time. The once-only SDK --version stays at its original position; keep shell=false, argument boundaries and the same working directory for each stage. Before dispatch, Root reads the actual G3 independent helper-source and eight-scratch/matrix reviews and proofs, compares them with the technical READY disposition at 0d9f82856bfa0a5d58cd875a4fd0fd8f9a1775de, and verifies the current queue row and DoR. A missing or inconsistent record stops dispatch.
At the physical input checks for preparation and measurement, the worker reads the original files, verifies their pins, and compares fresh per-case evidence with ACL-NEG-R3-G3-ACTUAL-SOURCE-INPUT-MANIFEST-02.json / d0be6e970dabac9f65077b0992a1bd6de36336fbb00d8adad2afa74f6c57687a and its .proof.json / db6d53ef8433d3e553150ed151fa3fdd374352ce3f7089691a7959f415137448, ACL-NEG-R3-G3-SCRATCH-INPUTS-01.json / b746560e7c5ac80e1d9beff1a924976ed62219aba5c02594084e83bd0efe6e4c, ACL-NEG-R3-G3-SCRATCH-INPUTS-01.bridge.json (1353148 B / SHA256 dc18a3180bcdc1c0474f18c6433f8cbcb773b5e0e253a50367f91d6f044ebed4) and ACL-NEG-R3-G3-SCRATCH-INPUTS-01.ancestors.json (44104 B / SHA256 fe37cd1a5bd60795bf179274ddd0d84fd90e13e47f08a46a01e2917baff76691). The authored bridge has ordered NEG01..08 with the exact same POSIX worktree as the matrix at each index and 546 rows with path/raw_sha256. The supplement has named_ancestor_checks for 21 actual directories per case with present_named_build_metadata. Root’s dated technical READY disposition cites the independent eight-scratch/matrix appraisal. During both future phases repeat the required per-case checks at actual G3. Fields carrying 44/61/62, old G2 root, old 27161/27162 totals and prior 16 phase-input pins in earlier source describe R2. The new normal N and full ordered normal list are measured later, then used consistently by both read-order loops including SOURCE01 424–425, source data/manifest/proofs and count checks. Every case verifies 27162 tracked, 27163 physical files including .git, 4681 directories and actual N. Preserve the unchanged complete 27149 complement and all 546 canonical and physical input rows.
Reconstruct the two current reader inputs during static HIGH. Use the ordinary G3 source at docs/records/audits/2026-11/pvg-acl-neg-01/ACL-NEG-R3-REVIEW-CONTEXT-01.zip (inside the normal ZIP under sources/). Its SHA256 is 148aca459031890b58f9683a5aff8f5d4a299117adb8a7bc52f4bc265999648d. Read the literal R3 matrix JSON bytes in this prompt, from the opening brace through the LF following the final closing brace, excluding both fence lines. Check 86791 B and SHA256 fcf0b5077ea00dcfc0fc573060b42c69660cb78e9907b55ee28d977cb016cfd4. Call the parsed matrix M.

1. For the bridge read phase-inputs/ACL-NEG-R2-G2-INDEPENDENT-INPUT-REVIEW-01.bridge.json from that carrier (1353118 B, SHA256 4d8ced81fdbf06e67e935fa3e380f0971b79ab200eaeaca0bcb8a8e849e50967). For the ancestor supplement read phase-inputs/ACL-NEG-R2-G2-INDEPENDENT-INPUT-REVIEW-01.ancestors.json (44073 B, SHA256 8055873b229ddeba56d29935d02c89f44d9bc247d928b24112ca48fdc1cd26bc). Decode each member as UTF-8 JSON. Preserve object insertion order and array order throughout.
2. Replace the values of four existing root keys in place. Set schema to the exact string “R3 author measured effective path bridge; independent review pending” for the bridge and “R3 author measured ancestor evidence; independent review pending” for the supplement, excluding quotation marks. These are the authored schema strings at observation time. Set execution_G to M["execution_G"], G_tree to M["G_tree"], and matrix_SHA256 to the lowercase SHA256 of the literal R3 matrix bytes.
3. For each document pair its eight cases with M["cases"] by index. Require both case labels at each index to match NEG01 through NEG08 in order. Save the penultimate slash-separated component of the historical worktree and the penultimate component of the corresponding matrix worktree. Replace the case worktree with the exact POSIX worktree from that matrix case. Preserve all 546 bridge rows per case, in order, with every key and value.
4. For the supplement only, split each named_ancestor_checks entry’s directory string at every literal "/". Replace each whole component equal to the saved historical component with the saved matrix component for that case. Join with "/" preserving all other components, separators and drive spelling. Keep the 21 checks per case in their original order and preserve every other key and value, including windows_attributes, present_named_build_metadata and enumeration_success.
5. Preserve all remaining values and positions. Serialize each complete document using Python json.dumps(document, ensure_ascii=False, indent=2, sort_keys=False) with default separators, append exactly one LF, then encode UTF-8 without BOM or newline translation. The complete bridge is 1353148 B, SHA256 dc18a3180bcdc1c0474f18c6433f8cbcb773b5e0e253a50367f91d6f044ebed4. The complete supplement is 44104 B, SHA256 fe37cd1a5bd60795bf179274ddd0d84fd90e13e47f08a46a01e2917baff76691. Check both results and inspect their case, worktree and row bindings against the matrix and SOURCE01 reader. At the physical preflights the worker must still read the actual pinned files and repeat the per-case comparisons, including all 546 inputs and all 21 named directory checks.

Carry forward the historical INPUT-READ-MANIFEST-01.json and LINKED-EVIDENCE-READ-01.json as dated immutable evidence. The third R3 preparation input file must provide real G3/WP/lane, new source read order/digests, actual case list and phase inputs, exact R3 prompt, current normal ZIP/stdout, independent full HIGH report/proof and registered gate evidence, new matrix/helper records/proofs, bridge and ancestors, current preparation decision, three historical STOPs and the actual SOURCE01 baseline. The new manifest binds exactly three program and three data files. Preserve the historical 110-external-read scope without claiming the entire historic tree was audited in this packet. In its proper phase re-read the actual pinned bytes. If an authoritative required original or physical comparison is unavailable, STOP. Use only the exact critical inputs declared for each phase. Do not import a superseded GO or fabricate a future identity.
Freeze the new three program/three data files with their original bytes, full SOURCE01-to-candidate diff, AST/imports, changed and unchanged behavior, all new file identities and the exact phase handoff. A separate independent source reviewer must read all six full files and the full diff, original current source, S1–S4 counterexamples, reader bindings & data order, affected paths and unchanged authority. Root must read and adopt or dispute the result. A source finding or missing probe evidence stops before measurement. A reviewable method or statically accepted source is not a completed runtime pair.
Runner and observer independently enforce the exact measurement decision path, lowercase 64-hex CLI decision and prepared-manifest digests, one read of the approved bytes, strict UTF-8 and unique fields in the leading frontmatter. Validate exactly status=decided, work_packages=WP-0230-DL12-ACL-NEG-01-R3, phase=measurement-only, decision=MEASUREMENT_GO, prompt_sha256, matrix_sha256 and prepared_manifest_sha256 against actual bound identities. Reject missing/duplicate/malformed/body-only tokens; enforce before any runtime/scratch/SDK output. The prepared artifact must allow the later MEASUREMENT GO slot without self-referencing its own frozen digest. Normal source pack digest is derived from sorted path+space+Git-blob entries joined by LF. Exact prompt SHA, normal pack digest, and ZIP SHA are separately checked.

Eight cases and expected assertions:
Use G3 CASE-SPEC.json Git-LF SHA25660f2102cec04189fad1bcd12de40e7148714c7dc19ca2fc100964eb1829e16aa; actual scratch CRLF RAW SHA256acdbc8c17697d660a5c3ca628e9324d2acd967d1135c0be6087dee5f9d0278c5. Preserve the respective actual encoding and verify both forms; read full original_LF/replacement_candidate_LF/occurrence1/sourceRAW+LF/expectedassertion data, preserve original exactRAW bytes before any mutation. Boundary file/expectedassertions are read-only. Only harness/host named spans may change. A=Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_launch_arguments_follow_the_host_platform_without_weakening_isolation; B=Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_test_harness_refuses_port_27017_and_fails_without_mongod; C=PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory (all fullnames begin Diten.PvgService.Api.Tests.; matrix contains full literal filters).
NEG01 harness216 conditionalWindowsflag removed→A207 WindowsDoesNotContain. Unix/allotherisolationargs retained.
NEG02 harness218 onlyUnixflagAdd dropped→A208 UnixContains; Windowsabsencepasses. PureWindowsparameterbranch, notUnixruntime.
NEG03 harness51 ONLYsecondfullyqualified/existenceguard removed→B243 relative"mongod" Throws. Null/whitespacefirstguard/ports unchanged; missing246 is laterunreached, notsecondRED.
NEG04 harness62 ONLY27017guard removed→B233 firstexplicit27017addressThrows. Puremethod; no connection/listener/mongod27017. Range/parser unchanged.
NEG05 host1899 ONLYphysicaldeny SetAccessControl(acl)→_=acl→C1900 realdirectoryThrows fails becauseaccessible; scannerassert not reached, finallymustnotmask.
NEG06 host2296 ONLYscannerIgnoreInaccessiblefalse→true→C1901 scannerThrows fails whilephysicaldeny anddirectoryexactUnauthorizedAccessException stayreal. Before/afterpositives/restore unchanged.
NEG07 host1911 ONLYnewin-memoryCommonAce in actualAfter fromgenuinereread1909→sameRawAclEqual2007 onrealpair. Original/controlbits/syntheticvectors unchanged; noOSACLwrite. NullDACL/setup/otherassertion STOP, nofallbackmutation.
NEG08 host1911 ONLYgenuinerereadProtectedbitXOR beforeactualAfter→sameControlFlagsTrue2010–13 onrealpair. DACL/AI/otherbits/original/vectors unchanged; noOSACLwrite. pairIndex0mustpropagate, notsyntheticexpectedrejection.

Review actual F/G/G2/G3 source invariant: realpairFIRST and fourindependentbinaryseedAIvectors use ONEphysicalDACL/ControlFlagsblock1996–2013. ExactfullDACL/presence/null-empty; nonAIflagsequal, onlyAI0→1exception; vectors0→0/0→1/1→1accept and1→0reject SAMETrueException/marker/currentmethodIL→associatedPE/PDB→uniquepositivesourcepoint→actualRAWchecksum; missingretfailsPVG_ACL_AI_REJECTION_MISSING. No alias/copiedcomparator/newtest/helper/vectorOSwrite/ninthmutant. Never weaken this compiledsourceguard. Every fresh mutant AND restored build binds its own actual source RAW checksum, loaded/compiled PE identity, associated portable PDB identity and PDB Document checksum, current static sequence-point/source-span map, and actual test DLL storage. These build/source bindings do not claim that a frame was observed during a successful test. ONLY the intended failing RED requires its actual ErrorInfo/exception stack and the current compiled assertion source/IL mapping; source line shifts are real and fixed F line/IL/DLL reuse is forbidden. Restore-GREEN instead requires exact original RAW source/all input equality, freshcompile0, its fresh PE/PDB/source association, same named target1Passed/0Failed/0Skipped, correct actual TRX test storage and test0/productionknown0 with cleanup. A successful TRX need not contain a StackTrace; do not invent one, infer a dynamic frame from static PDB metadata, add instrumentation/tests, or throw an artificial exception to manufacture it. The existing ACL body's internal expected AI1→0 rejection witness remains unchanged and must pass in C; it is not an exported successful-run stack for A/B/C. FinallyRED7/8 alone does not establish earliertryPASS; commonF normalGREEN separately proves mandatorytry/restore/reaccess/cleanup.

Runtime protocol ONLY AFTER separate Root MEASUREMENT GO:
- SequentialNEG01→08, onegenuinecaseworktree each. CheckG3/branch/clean/rawsource/inputmap/output/tool/environment; oneuniqueexactCASE-SPECdefect, no expectedassertionchange. Preserve full dirtydiff/sourceRAW+LF/hash and allunchangedinputs. Mutations never committed.
- Actual matrixrestore whenneeded, freshcompile0 beforeRED; record argv/cwd/env/rawstdoutstderr/exit/time/source/DLL/PDB/MVID/checksums. No staleDLL/manualPDB/sourcechange betweencompile/test. Only API Tests and naturalProjectReferences.
- Observer ready BEFORE each actualtestchild. Phase1prepared/audited externalorchestration uses authorobserve-test-03 passiveCIMsnapshot/TCPpolling/ownTEMPparentFSW methods, no Register-CimIndicationEvent/persistentWMI/privilege workaround/extra nativeprobes. #1–4 expect fixture0/Mongo0 (do not copyoldunconditionalfixture>0);#5–8 requireactualpvg-dl3bcreate/delete/finalabsence/Mongo0. Captureactualdotnet/testhostPID/start/image/parent, listeners/lifecycle/rawerror/ownroot events; allownedtuples/endabsence and watcherdisposal, noforeignPIDkill/byname/sharedports. Pollingmiss/shortlivedidentity/log/eventgap STOP, notemptyfinalproof. Apply only the Y3 S1–S4 listener exception during normal observations. Preserve the three prior STOPs, including the R2 NEG02 listener error; historical NEG01 1/8 cannot advance R3.
- EachRED exactly1namedFailed/0Skipped/actualtest1 atEXACTintendedexistingassertion; completeErrorInfo/stack/currentcompiledsource. SameactualTRX unchangedproductionknown_failures --suitepvg-api actual1/rawstdoutstderr. Setup/build/binary/start/timeout/wrongassert/skip/otherfailure/known2-3 are notRED. IntentionalRED neverGREEN/ledgerwaiver/acceptance.
- Preserve REDsource/diff/argv/exits/TRX/DLL/PDB and independentcleanup. Only ifintendedRED+cleanupvalid, restore exactoriginalG3RAWbytes, verifyentiresource/treeinputequality, actualfreshcompile0, SAMEtarget1Passed/0Failed/0Skipped/test0/sameTRXknown0 withfreshobserver. Pairrestoredsource/DLL/PDB/TRX toRED andcommonFfullviaG3/Finputmap. Differentrealpathbinaryhashes allowed as actualoutputs, never source spoof. No fullsuiteeachcase. Only completevalidpair advances nextcase; firstunexpected STOP preservesrawfirsterror/cleanup separately, nohiddenretry/fix/newmutation.

YAPMA: authorW/deliveryR/auxG/currentG3helper metadata writes; kapsam dışı kaynak düzeltmeleri ve ölçüm sırasında veya STOP sonrasında kaynak düzeltme girişimleri; stage/commit/push/PR/mainmerge/earlyintegration; newtest/helper/using/package/producer/schema/ledger/items/classifier/CI; frozenout/private/raw overwrite; fakeGit/source/PDB; owner/group/SACL/parent/shared/globalACL;27017/5000/5001/5011/devDB/seed/grant/patient/operationaluse; worktreecleanup/archive. Root alone handles eventual managedarchive afterrawpreservation+verifiedintegration. Externalobserver/capture source/logs only in approvedownoutput, no repositoryhelper/resultsubstitute.

DOĞRULA: exactly8separatecompilingintendedREDtest1known1 and8exactRAWrestore/freshcompile/namedGREENtest0known0/zeroSkip; actualsource/argv/exit/TRX/DLL/PDB/assertion/cleanupcoverage; commonF456/35 identitythroughactualG3/Finputequality. Separate readonlyE2 worker/CT appraises completeevidence, nottestwriter. ParentDL12E4/liveacceptance, finalUnixCI/actualM-prime/P-prime/pins/sixproducerRED/runtime remainseparatepending; oldstates unchanged.

Durma koşulları: missingindependentF/G3binding, source/HEAD/branch/row/gate/phaseGO mismatch; unknownGitvariable/KEY/profile/globalcache drift; missingofflineSDK/cache/binary; install/download/globalconfigneed; source-scope/alias/comparator/actualpair/vectors/PE-PDB-sourcechecksum mismatch; firstunexpectedSDK/build/setup/start/runtime/timeout; wrongnamedassertion/outcome/count/skip/identity/exit/TRX/storage; classifier2/3; cleanup/FSW/CIM/TCPcoveragegap or missedshortlivedidentity/log; unexpectedMongo/foreignresource. Preserve firstrawfailure/mutantsource/diff andseparatecleanupfacts, STOP before nextcase, informRoot. No automaticretry/fix/guardwaiver or reinterpretationasintentionalRED. Separate PREPARATION GO authorizes only the O3 external source preparation specified above, including the Y3 listener change and necessary R3 bindings. Scratch mutation, SDK and test require the later independent source closure and separate MEASUREMENT GO. Record and escalate any material loss of isolation/access, architecture, budget or acceptance coverage to Root.

Rapor formatı: WP/lane/session/requested+actualmodel-effort; actualF/G/G2/G3/tree/branch/sourcepack/HIGH/PQG/preparationGO/observerhashreview/MEASUREMENTGO; case8rows onefault/uniqueoriginal/diff/sourcehash/freshbuild0/REDtest1known1/REDactualexpectedassertion/currentPDBchecksum+exceptionstack+IL/exactRAWrestore/freshbuild0/GREENtest0known0/cleanup; exactmatrixargv/env/cwd/exits/log/TRX/DLL/PDBhashes; commonF456/35/G3-Finputproof; ownedPID/start/image/parents/listeners/fixtureevents/absence/gaps/firsterrorseparate. No productcommit or selfVERIFIED/ACCEPTED/INTEGRATED/Done. ReadonlyE2/parentE4/Unix/producerclosure pending, historicalstates preserved. Senin PASS'in kapanış değildir. Report R3 as its own eight new pairs. Prior original, R1 and R2 dispositions remain historical. Keep parent/E4, Unix, producer, six old ACCEPTED version links and R2 HIGH other1 separately visible.
