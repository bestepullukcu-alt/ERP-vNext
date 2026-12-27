@[.antigravity/agents/testing-agent.md]
WP: WP-0230-DL12-ACL-NEG-01-R3 · Prompt WP-0230-DL12-ACL-NEG-01-R3 v1.0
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

Technical READY is recorded at docs/records/audits/2026-12/pvg-acl-neg-r3-01/DOR-01.md@0d9f82856bfa0a5d58cd875a4fd0fd8f9a1775de. The R3 literal matrix records the earlier PLANNED snapshot at c6876a15743a4886c35c81e878ab335f7b261fa7. For dispatch use the current registered Root CT row, approval and gate. Neither the READY row nor this prompt grants source preparation or measurement authority. Record the independently observed requested and actual model/effort. Open historical R2 HIGH other1 concerned the risk label; preserve its original disposition and apply all HIGH controls here.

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

Normal HIGH, SOP §20.2. The reviewer receives the complete bytes of this exact prompt and the ordinary producer-selected Git blobs from its single Expected HEAD. Read the binary archives without executing their contents. The direct selection is prospective until the real normal pack reports its ordered paths, Git blobs and digest. The raw ZIP digest of the assembled delivery, its canonical source-set digest and the prompt SHA are different bindings.
docs/records/audits/2026-11/pvg-acl-neg-01/ACL-NEG-R2-G2-REVIEW-CONTEXT-01.zip 2889858 B / SHA256 acc1449d347ed58787a55331b2a1cf28fa49cc35c2b3857939ff1e913c7b415b, Git blob 68a432c2b509901c12a890057853addcb4ab2507. İç MANIFEST.json alanları 61 doğrudan kaynak, 80 özgün öncül rol, 607 içerik nesnesi, 546 fiziksel RAW/kanonik eşleme, 11 farkın kökenleri ve yedi tarihsel alanın yeniden kurulma tarifini verir. Her rol için manifestin storage alanını izle: teslim edilen özgün arşiv üyesinin veya aynı normal paketteki doğrudan Git blobunun baytlarından uzunluğu ve hash’i doğrula; manifestte belgelenen dönüşümü uygula ve yol/ref/üye kökenini eşleştir. Tarihsel disk yolları ve commit referansları köken etiketleridir.  G2 ZIP'in imgesi dahil hiçbir programı çalıştırma. Önceki PREPARATION-RAW.zip ikili SHA256 439bac5d4e6dae4ca1758ae6da8521c59e2724663dcb567d68a1792c36e93ee5.
P1 plan/inceleme/proof/Root 171-bağ denetimi ve karar kaydını, P2 ilk observer hatasının 5776 B özgününü (48f24d143e64f86188eb01bf7f92b1743124c9873bf436674799e24e9b919c50), P3 v1.0 HIGH ile CT kararının tam metinlerini (b40362e925264295a87a565c7a0deb5b3de160a6332361b911173ada37a38104 / 86bc4d56fe4368d7d6f92f36b64e7e31762029a2c4c1938763eb5fc24e3e9a94) manifestten oku. Zorunlu öncül yalnız konum veya hash olarak bulunuyorsa engel bildir. Tarihsel author manifesti ve 81 dosyalı indeksin bağımsız paketlenmemiş yan referansları yeni HIGH’ın zorunlu ek listesi değildir. İndeks tüm tarihsel hamların burada yeniden denetlendiği anlamına gelmez. Tarihli Root DoR, queue ve ortam beyanlarının kaynağı belirtildiği andır.
The retained G2 ZIP carries superseded SOURCE04 plus its six file bodies and source review. Review its bounded historical roles as declared. The new G3 carrier provides Y3 and its independent method review, the packaging appraisals, exact R2 v1.1 review and adoption, registered check/integrity, recorded phase decisions, actual first STOP, independent E2, Root disposition and current frozen SOURCE01. Validate all required entries under normal_source and member_chain against mode/type/blob, length, CRC and SHA. Its 569 roles include overlapping attributions. For the prior delivery use the manifest's historical_normal_delivery byte-identical reconstruction with the 62 actual G2 source blobs and exact R2 prompt. Historical R1 first-STOP and SOURCE04 outer archive digests are scoped historical references; the current method does not require those entire outer ZIPs. The 110 transitive historical references have no blanket raw-audit claim.
New carrier docs/records/audits/2026-11/pvg-acl-neg-01/ACL-NEG-R3-REVIEW-CONTEXT-01.zip, 6570318 B / SHA256 148aca459031890b58f9683a5aff8f5d4a299117adb8a7bc52f4bc265999648d, Git blob bdb68d11de6c1ebc6940bbfb1d72ce5c0de92cce; its 50 ZIP members include MANIFEST.json. The 65 existing direct paths and this additional path must come from the same actual G3 tree. The sole current source archive is R2 first STOP RAW 2396552 B / 25a36e0c68927d47c64eb2f2084288be2da22816a5da0dbb288aa872a93ee0c5, 215 members, including FROZEN-R2-PREPARATION-SOURCE-01.zip 120377 B / 03d3ea353af508a35ef1a22913ed2388fee078cafcaf1c2069d08645ed6fd721 (ten members). PREPARED-SOURCE-MANIFEST-R2-01.json is 17183 B / bcf2a7c78fd0e43a543b40ddc1f3493d2726344da15f15b514d4159dbf45f32e. The inner archive also supplies full diff, AST and handoff.
Method authority in that carrier is docs/records/decisions/2026-11/pvg-mod0230-acl-neg-r3-method-reassessment-01.md@ed30c235b963041734d4d9ee075a7ca00fa9475a, SHA256 3d9562cdffbf8ba3d4aed6bcd0bd57e60527732198fb2969d7105516d5c90bd0. Read all four named S1–S4 source-closure conditions and the underlying independent method review. Its UYGUN 0/0/0 applies to the method choice. The Root decision authorizes technical preparation management. Source preparation and runtime have later, separate decisions. If any mandatory original cannot be resolved from these normal bytes, stop and report the missing role.
Owner ve yetki. Doğrudan kararda kabul edilen belgenin aynısını karşılaştır: docs/roadmap/plans/pvg-mod0230-acl-restore-source-transition-2026-11-26/ altındaki README.md SHA256 92d3083bf11d46b17f396ac4f2979927c3e2c2a213bf2aca0102fe1b2377efd3; PROPOSAL.md SHA256 8efaf7ef5d0d1b5ff26e83abec181a3aef46398127e1c50abb4f1c1134eb608b; ADDENDUM-01.md SHA256 02cab0f2c366e513b23c44507c208e4c9a13a1f3acedc97a3d98ffd3027d4868 birlikte benimsenmiştir. İki açıklıkta ekin kesin ifadesi esas alınır. Bağımsız inceleme 1a82bada8051bee7f59b218ed5534bcf2c2f88d562e3f39316131362293c9eee yalnız sunuma UYGUN; Root'un beş bağlantı ve dört kopya sadakat denetimi 8d49a78d673a0e45b3d0135c7d26f118f885e2fa38b65b3656585b40d9e53862. Hazırlık belgelerinin “onay bekliyor” ifadeleri kendi yazıldıkları zamanı gösterir; dosyalar geriye dönük değiştirilmez, bu doğrudan sonraki karar ile bağlanır. Rev23'ün her iki formal incelemesini, reviews/approvals satırlarını ve dayanak ready-for-dev/approved pack gövdesini eşleştir. Sunum incelemesi ve ZIP'teki sadakat 8d49a78d673a0e45b3d0135c7d26f118f885e2fa38b65b3656585b40d9e53862 yalnız tarihsel sunumun kanıtlarıdır. Kuyruk/approval strict okuyucuları, acceptance_record.py, pack_approval.py ile listelenen run_record/status_report/status_report_v2 ve kimlik denetimi kaynaklarını salt okunur incele. Eski altı ACCEPTED satırının sürüm bağlama kusuru korunur. Bu WP mevcut owner dar kapsamına ve approved rev23'e bağlıdır. Yeni modül/ürün milestone, formal ModulePack revizyonu, S-94 inceleme arşivi veya SOP muafiyeti açılmaz.
Normal otorite bayt bağları. execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md SHA256 0fe3f57a827ea2977a170b6b98865536b70ea221e9975f760bb669a891c09bb9 · docs/records/decisions/2026-11/pvg-mod0230-acl-source-transition-owner-approval-01.md SHA256 3af4cf4d6ddde6d24c731aaaae19d31d2e5d1f191609f000c4f7b34fa328fb27 · docs/records/reviews/MOD-0230/2026-11-27-rev23-formal-codex-02.md SHA256 9d219f4c54a8f963415544ccb1bdd87980f37803398ef2472212af34d763aa03 · docs/records/reviews/MOD-0230/2026-11-27-rev23-formal-blind-codex-01.md SHA256 84bb39d7cf667b3d67199787854f5ea3d30ef04fb58db9701564a94a6aa149ee.

Sözleşme yüzeyleri:
- API: N/A — no application endpoint/DTO/host/store/config changes; only the external test observer protocol changes.
- İzin: N/A — no JWT/RBAC/tenant/seed/grant changes; ACL only private currentSID fixture.
- Test: «public void Configuration_scan_fails_closed_on_inaccessible_directory()» (services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs:1850)
- Sabotaj: «"PVG_ACL_CONTROL_FLAGS_DIRECTION");» (services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs:2013)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-12/pvg-acl-neg-r3-01/G3-DISCOVERY-REPORT-01.txt@0d9f82856bfa0a5d58cd875a4fd0fd8f9a1775de · sha256 0d42e79d2b715be462849544d2d1b91729719dbdf720c2cebc265b7bcbf457b7
Discovery used Root c6876a15743a4886c35c81e878ab335f7b261fa7 while R3 was PLANNED, with G3 case01 current. One official discovery exit 3, check-report actual 0. 581 scoped refs, 597 locally observed refs, identical pre/post ref bytes, 45 findings and four limitations. E original report 72132 B / SHA256 6c04fe9d453ed1c37cb8e8fb99cfe6431a80fe6a2336568ec475a6b03d7411aa; committed report 72132 B / SHA256 6c04fe9d453ed1c37cb8e8fb99cfe6431a80fe6a2336568ec475a6b03d7411aa; footer 0d42e79d2b715be462849544d2d1b91729719dbdf720c2cebc265b7bcbf457b7. Current authority and task verification use Root READY 0d9f82856bfa0a5d58cd875a4fd0fd8f9a1775de. Immutable originals and historical input receipts in docs/records/audits/2026-12/pvg-acl-neg-r3-01/G3-PREPARATION-RAW-01.zip@0d9f82856bfa0a5d58cd875a4fd0fd8f9a1775de (3988207 B / SHA256 4e56c3c5f9901c4f07e945a19ed39c16ba6a8251bed88b36217b6c99c916b27d) are dispatch/physical provenance. They are not an extra HIGH annex. Verify normal discovery through the committed report path. The tool did not inspect remote freshness, uncommitted/other-machine work, unregistered task sources or the content of all 521 pack matches.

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

NE: Apply only the decided Y3 correction to the frozen SOURCE01 external listener observation during the separately authorized preparation phase. After independent source closure and a separate measurement decision, collect the same eight named RED and exact-RAW restore-GREEN pairs on G3.
NEDEN: R1 stopped on initial acquisition; R2 NEG01 provided one valid pair and NEG02 stopped on its first listener identity error (PID28664, fresh TCP #8 followed by CIM #9 with only ExecutablePath present-null). R2 test PID25100 was a different process. The target exit time and the cause of the null field remain unknown. Do not count the historical observation under the new method or infer a shared root cause.
Konumlar. V=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d, E=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01, deliveryR=C:/Users/epenc/.codex/worktrees/pvg-ct-handoff/ERP-vNext-git, authorW=C:/Users/epenc/.codex/worktrees/pvg-acl-win-r1/ERP-vNext-git, auxG=C:/Users/epenc/.codex/worktrees/pvg-acl-neg-base/ERP-vNext-git, Oold=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01, O1=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r1, auxG2=C:/Users/epenc/.codex/worktrees/pvg-acl-neg-g2-base-01/ERP-vNext-git, O2=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2, failed-original=C:/Users/epenc/.codex/worktrees/pvg-acl-neg-01/ERP-vNext-git, failed-R1=C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r1-01/ERP-vNext-git. Helper G3 now uses the same physical auxG2 checkout. O3=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r3-g3. Oold/O1/O2 and all prior scratch trees, including the preserved NEG02 mutant, are historical and read-only. Use only the eight literal new G3 worktrees, in sequence.

NASIL:
1. Root verifies current in-force authority, exact READY row and DoR, independent fresh-context full HIGH for the exact final prompt and normal source pack, normal registered require_decision/PQG actual 0 and dispatch. Only a separate PREPARATION_GO bound to actual WP, prompt SHA and matrix SHA permits new external preparation under O3. During preparation do not mutate the scratch sources or run SDK, tests, classifier, observer, native acquisition, traffic or event capture. PREPARATION_GO must carry status=decided, work_packages=WP-0230-DL12-ACL-NEG-01-R3, phase=preparation-only, decision=PREPARATION_GO, prompt_sha256 and matrix_sha256. The actual commit/path and digest belong to that future decision.
2. Root and the worker repeat the real source, actual permissions, policy, tool/cache, path, genuine profile and case freshness checks at the proper phase. Static HIGH assesses the method and inspectable sources; it cannot witness later machine state. Preserve previous STOP evidence and consumed R2 authority.
3. Product F=c97efc9b3683f90dfa09650f9be875deb9b26cfc, parent B=a08c2bd49a822c931379eea43a0de62b6e5d1371, tree 88fb49d2a5b1d43ff39d2f9eeb7c36b8b8a91791; tarihsel G=c7d550e0d70c790dec042a941f66d596200f302c, tree e360f5650a86307890f7473f3cc092ff4c684409. G2=02ea69de4fe487b500f5054a3091ddfeff497abf, parent G, tree 50ed764a87b26d0780215040babde1196be3d9a6. Host RAW 8d6fd5e657e13e82a22199bb876f22b7fb9d6e1ad556148a65d8ce7a9328f528 / LF c0c390562b18cf759ac3141e6fa873743f2db20abeeac373f4801f31fe366c65 / Git e3e9f4b08dd6f6e7397ce55e14a454ef5121a93d. Tarihsel F→G 11 fark aynı kalır; G→G2 yalnız mevcut audit dizinine ordinary 100644 carrier ekler. Manifestteki Git G NUL vektörü ve 11 fark ön-imgelerinden F ve G ağaçlarını hesapla. Gerçek ZIP blobunu sıraya ve moduna göre ekle, alt ağaçları Git tree kurallarıyla yeniden hashle. Verify the historical G2 tree against its committed object. Add exactly the new G3 100644 blob to the existing audits directory. Rebuild tree fe451b738c06d0666cd772f56f2ba865cf7e01cf and actual commit c194df82d92bc55113375a0f444f2ecd7097898d with parent 02ea69de4fe487b500f5054a3091ddfeff497abf. F→G3 has 13 changed paths and 27149 equal complement entries. Both carriers are inert for the seven selectors, the complete 321 decision paths (302 MD, 19 other) and the project closure. Compare 59/59/302/5/10/8/6, eight projects, 16 edges, zero explicit Imports, 149 project-subtree paths and eight fixed files; verify the resulting 546 RAW/canonical bindings. Common GREEN is historical F only.
Actual G3 Git commit body lossless RFC4648 Base64 (283 B / SHA256 e85ccf7a9d96b3f5822602bab0ceb4f69b082be9f8200ea67c75575533cafa29):
dHJlZSBmZTQ1MWI3MzhjMDZkMDY2NmNkNzcyZjU2ZjJiYTg2NWNmN2UwMWNmCnBhcmVudCAwMmVhNjlkZTRmZTQ4N2I1MDBmNTA1NGEzMDkxZGRmZWZmNDk3YWJmCmF1dGhvciBFbGlrUGVuY28gPGUucGVuY2l5ZXZAZ3JhbmRtZWRpY2FsLmV1PiAxNzk2MTA4NjQ0ICswNDAwCmNvbW1pdHRlciBFbGlrUGVuY28gPGUucGVuY2l5ZXZAZ3JhbmRtZWRpY2FsLmV1PiAxNzk2MTA4NjQ0ICswNDAwCgpkb2NzKHB2Zyk6IGFkZCBib3VuZGVkIFIzIG9ic2VydmVyIHJldmlldyBjb250ZXh0IHNuYXBzaG90Cg==
G3 helper source projection: product_F=c97efc9b3683f90dfa09650f9be875deb9b26cfc, execution_G=c194df82d92bc55113375a0f444f2ecd7097898d, blocking_gaps=[], full_tree_complement.equal_path_mode_type_oid=true, compared_unchanged_entries=27149. Source inventory ACL-NEG-R3-G3-ACTUAL-SOURCE-INPUT-MANIFEST-02.json (17455819 B / SHA256 d0be6e970dabac9f65077b0992a1bd6de36336fbb00d8adad2afa74f6c57687a) and its proof are dated single-helper evidence. The current independent review accepted that static scope. Across eight actual worktrees the recorded dual inventories returned 27163 files including Git pointer, 4681 directories, clean tracked/index/no bypass/untracked/ignored/reparse, 546 effective and 66 prospective direct inputs and 21 real ancestor directories each. Use the normal production N and actual fresh per-case bytes at execution.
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
SOURCE01 reader bindings. Follow runner 23–39, 316–373, 392–396, 411–431, 489, 497–530, 539 and 615–617 and observer 1–53. Update WP/lane, G3/tree, audit path docs/records/audits/2026-12/pvg-acl-neg-r3-01, exact final prompt identity measured from the reviewed prompt bytes, this literal matrix, actual normal pack digest, phase decision paths and hashes, O3 and all eight actual cwd/output bindings. The exact final prompt is WP-0230-DL12-ACL-NEG-01-R3-v1.0.md in the registered Root prompts directory. No hardcoded earlier R2 receipt or GO can authorize R3. Bind the actual new results and sidecar names/pins, dates and limits. Keep the producer, parser, protected product/test inputs and all unrelated runner semantics unchanged.
Time and resource limits are inherited from the frozen SOURCE01 program, including the 300-second ordinary capture default, 420-second observer budget, existing 30+10-second exceptional waits, 5-second gap, 3000 ms, five-minute, 10-second and 10000 ms bounds at the named observer sites. Probe acquisition and endpoint selection do not buy additional time. The once-only SDK --version stays at its original position; keep shell=false, argument boundaries and the same working directory for each stage. Compare the G3 independent setup/input review with Root READY as-of 0d9f82856bfa0a5d58cd875a4fd0fd8f9a1775de.
Use ACL-NEG-R3-G3-ACTUAL-SOURCE-INPUT-MANIFEST-02.json / d0be6e970dabac9f65077b0992a1bd6de36336fbb00d8adad2afa74f6c57687a and its .proof.json / db6d53ef8433d3e553150ed151fa3fdd374352ce3f7089691a7959f415137448, ACL-NEG-R3-G3-SCRATCH-INPUTS-01.json / b746560e7c5ac80e1d9beff1a924976ed62219aba5c02594084e83bd0efe6e4c, ACL-NEG-R3-G3-SCRATCH-INPUTS-01.bridge.json (1353148 B / SHA256 dc18a3180bcdc1c0474f18c6433f8cbcb773b5e0e253a50367f91d6f044ebed4) and ACL-NEG-R3-G3-SCRATCH-INPUTS-01.ancestors.json (44104 B / SHA256 fe37cd1a5bd60795bf179274ddd0d84fd90e13e47f08a46a01e2917baff76691). The authored bridge has ordered NEG01..08 with the exact same POSIX worktree as the matrix at each index and 546 rows with path/raw_sha256. The supplement has named_ancestor_checks for 21 actual directories per case with present_named_build_metadata. The committed technical READY disposition includes the independent 8-scratch/matrix appraisal. During both future phases repeat the required per-case checks at actual G3. Fields carrying 44/61/62, old G2 root, old 27161/27162 totals and prior 16 phase-input pins in earlier source describe R2. The new normal N and full ordered normal list are measured later, then used consistently by both read-order loops including SOURCE01 424–425, source data/manifest/proofs and count checks. Every case verifies 27162 tracked, 27163 physical files including .git, 4681 directories and actual N. Preserve the unchanged complete 27149 complement and all 546 canonical and physical input rows.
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
