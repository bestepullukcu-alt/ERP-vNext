@[.antigravity/agents/testing-agent.md]
WP: WP-0230-DL12-ACL-NEG-01-R4 · Prompt WP-0230-DL12-ACL-NEG-01-R4 v1.0
Repository: C:/Users/epenc/Documents/Codex/2026-09-29/https-github-com-bestepullukcu-alt-erp/work/ERP-vNext-git · Branch: feature/pvg/mod-0230-acl-neg-r4-g4-01 · Expected HEAD: b50d3822bd747ba4e05deb93fd0aac71328e9547 · Worktree: C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01/ERP-vNext-git
Risk: HIGH · §9.1 sinyalleri: sözleşme, uyum, denetim
Görev sınıfı: ürün · Paket: execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md
İzinli yollar: services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs, services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgMongoTestHarness.cs
İzinli yol kullanım sınırı: yalnız sonraki ayrı MEASUREMENT_GO altında sekiz özgün CASE-SPEC kusuru ve exact RAW restore. Şu taslak hiçbir yazımı yetkilendirmez.
Korunan yollar: .antigravity/**, AGENTS.md, execution/**, docs/**, gateway/**, frontend/**, tests/**, .github/**, services/Diten.PvgService/src/**, services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgPersistenceBoundaryScanTests.cs
Kapsanan dilim: DL-12
Task Source Row (exact text): WP-0230-DL12-ACL-NEG-01-R4	neden: kod — MOD-0230 AC45 dış normal listener hatasız targetCIM0 için aynıpoll tam kimlik ve kesintisiz retained providerPID korelasyonu; aynı sekiz RED/exact restore GREEN	MOD-0230	READY	PVG CT	WP-0230-DL12-ACL-NEG-01,WP-0230-DL12-ACL-NEG-01-R1,WP-0230-DL12-ACL-NEG-01-R2,WP-0230-DL12-ACL-NEG-01-R3,WP-0230-DL12-PREP-WIN	-	2026-12-01	docs/records/audits/2026-12/pvg-acl-neg-r4-01/DOR-01.md	docs/records/decisions/2026-12/pvg-mod0230-acl-neg-r4-method-reassessment-01.md@75257ae503a60b39b3a19e2c8134a0fac192045f
Agent Lane ID: PVG-ACL-NEG-R4-01
Agent Lane Type: DEV
Target Agent / Entry Point: testing-agent
Model · Effort (istenen): inherited
Model · Effort (kullanılan): unknown unless actual setting is measurable
Profile: B · Build Lane: LOCAL Windows; sekiz sıralı scratch case; tek native/test writer
Depends On: WP-0230-DL12-ACL-NEG-01, WP-0230-DL12-ACL-NEG-01-R1, WP-0230-DL12-ACL-NEG-01-R2, WP-0230-DL12-ACL-NEG-01-R3, WP-0230-DL12-PREP-WIN
Parallel-Safe With: salt okunur lane'ler; bağımsız inceleyen dahil en çok iki worker lane.
Integration Order: tarihsel author F normal GREEN → sekiz yeni geçerli RED/exact restore GREEN → ayrı salt okunur E2 → Root entegrasyon kararı. Erken F/G3/G4 ürün merge yok.
Base Stack: ordinary portable SDK8/offline cache/genuine Windows profiles; SCE MacT3/MILESTONE veya S86 Collect/private-profile protokolü yok.
Testing-agent §17.4: yalnız mevcut AC-45 üç harness/ACL akışı A/B/C; project services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj. Yeni test, handler, veri kuralı, persistence davranışı veya copied comparator yazılmaz. Mevcut tenant/soft-delete/real Mongo regresyonu common F full456/exact35 tarihsel bağıyla korunur. A/B/C'nin tam adlı mevcut testleri ve sekiz kusur/assertion eşlemesi aşağıdadır.

CANDIDATE02 — bu dosya yalnız normal WP paketleme adayıdır; formal HIGH, source preparation veya runtime GO değildir. Root teknik READY kaydı docs/records/audits/2026-12/pvg-acl-neg-r4-01/DOR-01.md@9b1cddc2d38cf913ec5add9a50344d40a23a0313 ile bağlıdır. Root yalnız bu gerçek commit'i yerleştirdikten ve güncel exact READY satırını doğruladıktan sonra normal prompt paketlemesine geçer. READY queue/DoR tek başına hazırlama veya ölçüm izni değildir.

R3 terminal REWORK0/8 ve tüketilmiş GO korunur. R4 sekiz yeni gerçek managed case, G4 kaynak ölçümü, tam sekiz-case CT girdisi, bağımsız input incelemesi ve Root benimsemesi tamamlanmış tarihli hazırlık olgularıdır; test çifti0/8'dir. Asıl CT utility02 child19360/launcher8764, UTC14:24:46.737655→14:34:28.093541, actual0/outererrornull/retryfalse. Manifest48330155/5f52f0edfc5623f708bbc0380eb00f7f03f759723b196f1347bb3ab2f3b9efea ve proof8486/5e516b948f97ae4a11fa7e70f398502fbe1412a8990b108b8e9db7b0921caf73; bağımsız5445/3e1675a87babda2d314a6e4199258fc9c40502bba6b8af2b456ab3bb7c9a476d, proof41917/25f399138ceb0abcae28656025664a58e3393fbaf28705394bc86f4e883a97ee. Bu veriler source veya runtime sonucu değildir.

File-only environment1687783/fb1a701d1f29270a4c95efa9ae9d829d9c6b8568a01d54b5212a8f685d8d93a3, üç gerçek tool file pinini, cache7578/1325445325/c53a8769… özetini, genuine profiles/Git adlarını ve runtimeconfig10.0.14 beyanını bildirir. SDK --version, process query veya yüklü CLR/runtime compatibility ölçülmedi. Gelecek her fazda gerekli gerçek preflight tekrarlanır.

Root a6d171e7598c6cb238840f8a51397b98b753cc54 input/env korunma commit'i, önceki9a37e6d7… discovery/queue snapshot'ından ayrıdır. G4-SCRATCH-INPUTS-RAW-01.zip5275813/e5dea1889f4159da6ba6e99c2ead89772436888d52c3b17ac82c0301c66553cb/19 üye dört CT çıktı, ortam, inceleme ve Root kontrollerini korur. Bunlar Root'un tarihli dispatch/fiziksel kontrol kaynaklarıdır; static HIGH'ın ekstra annex listesi değildir. Static HIGH yalnız exact prompt ve ordinary tek-G4 normal ZIP ile normalden lossless türeyen mandatory roller üzerinde hüküm verir. Root ve worker gerekli özgün kontrol kayıtlarını kendi fazlarında tekrar okur; yokluk o aşamada STOP'tur.

Pack authority deferred check a6d171… üzerinde UTC14:48:32.942438 actual0'dır: stdout1250/2ad474cc7cdaaa61f1bf812dbfe47d5d1474ccbe1a236b6640cafe3a636d9528 ve capture1933/dd5902749cba0648eea99db85dd61a4ebfc9d73d91d642df50f514e39d1d0f87. Mevcut pack HIGH/onaylı; S-115 insan adımı son modül PR'ı başka kişi tarafından merge edildiğinde ölçülmek üzere bekler. Bu actual0, normal registered/PQG veya yeni formal HIGH sonucu değildir.

O4=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4 yalnız intended özel çıktı köküdür. Literal matrisin üretimindeki file-only yokluk gözlemi tarihlidir; dizin oluşturulmadı. Proper PREPARATION_GO verilmeden O4/source çıktısı; sonraki bağımsız source closure ve MEASUREMENT_GO verilmeden scratch mutation/SDK/test/observer/native çalışma yoktur.

Gelecek kayıt sözleşmesi: actual normal üretici ordered path/mode/type/blob listesi, N ve digest ile assembled ZIP/stdout kimliği Root tarafından dış kayıtta ölçülür; declared67 N değildir. Exact final prompt+tek-G4 normal paket için geçmişsiz full HIGH raporu/proof/Root adoption ve normal registered require_decision/PQG actual0 ayrı gerçek kayıtlardır. Daha sonra ayrı PREPARATION_GO; ardından üç program/üç veri full freeze/diff/AST/import/readers/independent source review/Root adoption; ancak sonra ayrı MEASUREMENT_GO gerçek dış kimliklerle bağlanır. Henüz oluşmayan hash veya karar burada doldurulmaz. Final prompt SHA gerçek dondurulmuş baytlardan dış kararlara verilir; kendi gövdesine self-hash, sonraki HIGH kimliği veya gelecek GO/freeze hash'i yazılmaz. Literal matris kendi tarihli PLANNED durumunda kalır; yeni READY DoR ve sonraki faz kararları bunu geriye dönük yeniden yazmaz.

Önce oku (sırayla, aynı gerçek G4 normal kaynakları):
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
67. docs/records/audits/2026-11/pvg-acl-neg-01/ACL-NEG-R4-REVIEW-CONTEXT-01.zip

Bu liste mevcut66 doğrudan yol ile yalnız yeni inert G4 carrier'dır. Beyan edilen67, üreticinin actual N veya ordered seçim sonucu değildir. Gerçek normal üretici N/digest'i ölçmeden declared67 runner sabiti yapılmaz. Bütün normal gövdeler tek G4 Expected HEAD'den gelir; ikinci Root ref'i, yeni G5 veya17.5MB helper annex eklenmez.

Sözleşme yüzeyleri:
- API: N/A — no application endpoint/DTO/host/store/config changes; only the external test observer protocol changes.
- İzin: N/A — no JWT/RBAC/tenant/seed/grant changes; ACL only private currentSID fixture.
- Test: «public void Configuration_scan_fails_closed_on_inaccessible_directory()» (services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs:1850)
- Sabotaj: «"PVG_ACL_CONTROL_FLAGS_DIRECTION");» (services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs:2013)

NE: Ayrı preparation yetkisi verilirse yalnız mevcut R3 frozen SOURCE02 dış normal-listener observer'ına aşağıdaki yedi koşullu R4 Count0 yöntemini uygula; iki reader ve üç-program/üç-veri bağlarının mekanik G4/R4 uyumunu kapat. Ayrı full source closure ve MEASUREMENT_GO verilirse aynı sekiz named RED/exact RAW restore GREEN çiftini yeni gerçek G4 case'lerinde ölç.
NEDEN: Asıl NEG SUPERSEDED0/8, R1 initial acquisition REWORK0/8, R2 present-null ExecutablePath REWORK1/8, R3 hatasız target-CIM Count0 REWORK0/8 ayrı kayıtlardır. R3 NEG01 RED ve original restore testi geçse de observer/outer98, ilk STOP ve eksik restore classifier nedeniyle tam çift yoktur. Hedef exit zamanı/provider nedeni bilinmiyor. Daha sonraki cleanup veya mutable tuple ilk immutable error'ı kapatmaz. Ortak runtime kök nedeni veya geçmiş başarı çıkarılmaz. Producer R3 REWORK ve Producer R4 BLOCKED, NEG R4'ten ayrı tarihsel kimliklerdir; topluca yeniden adlandırılmaz.

Owner ve yetki. Doğrudan kararda kabul edilen belgenin aynısını karşılaştır: docs/roadmap/plans/pvg-mod0230-acl-restore-source-transition-2026-11-26/ altındaki README.md SHA256 92d3083bf11d46b17f396ac4f2979927c3e2c2a213bf2aca0102fe1b2377efd3; PROPOSAL.md SHA256 8efaf7ef5d0d1b5ff26e83abec181a3aef46398127e1c50abb4f1c1134eb608b; ADDENDUM-01.md SHA256 02cab0f2c366e513b23c44507c208e4c9a13a1f3acedc97a3d98ffd3027d4868 birlikte benimsenmiştir. İki açıklıkta ekin kesin ifadesi esas alınır. Bağımsız inceleme 1a82bada8051bee7f59b218ed5534bcf2c2f88d562e3f39316131362293c9eee yalnız sunuma UYGUN; Root'un beş bağlantı ve dört kopya sadakat denetimi 8d49a78d673a0e45b3d0135c7d26f118f885e2fa38b65b3656585b40d9e53862. Hazırlık belgelerinin “onay bekliyor” ifadeleri kendi yazıldıkları zamanı gösterir; dosyalar geriye dönük değiştirilmez, bu doğrudan sonraki karar ile bağlanır. Rev23'ün her iki formal incelemesini, reviews/approvals satırlarını ve dayanak ready-for-dev/approved pack gövdesini eşleştir. Sunum incelemesi ve ZIP'teki sadakat 8d49a78d673a0e45b3d0135c7d26f118f885e2fa38b65b3656585b40d9e53862 yalnız tarihsel sunumun kanıtlarıdır. Kuyruk/approval strict okuyucuları, acceptance_record.py, pack_approval.py ile listelenen run_record/status_report/status_report_v2 ve kimlik denetimi kaynaklarını salt okunur incele. Eski altı ACCEPTED satırının sürüm bağlama kusuru korunur. Bu WP mevcut owner dar kapsamına ve approved rev23'e bağlıdır. Yeni modül/ürün milestone, formal ModulePack revizyonu, S-94 inceleme arşivi veya SOP muafiyeti açılmaz.
Normal otorite bayt bağları. execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md SHA256 0fe3f57a827ea2977a170b6b98865536b70ea221e9975f760bb669a891c09bb9 · docs/records/decisions/2026-11/pvg-mod0230-acl-source-transition-owner-approval-01.md SHA256 3af4cf4d6ddde6d24c731aaaae19d31d2e5d1f191609f000c4f7b34fa328fb27 · docs/records/reviews/MOD-0230/2026-11-27-rev23-formal-codex-02.md SHA256 9d219f4c54a8f963415544ccb1bdd87980f37803398ef2472212af34d763aa03 · docs/records/reviews/MOD-0230/2026-11-27-rev23-formal-blind-codex-01.md SHA256 84bb39d7cf667b3d67199787854f5ea3d30ef04fb58db9701564a94a6aa149ee.

Güncel tek yöntem kararı docs/records/decisions/2026-12/pvg-mod0230-acl-neg-r4-method-reassessment-01.md@75257ae503a60b39b3a19e2c8134a0fac192045f,11850B/SHA256d32926720941548df6d03d70be5ed454a55cd1fa32ba189443fed2fa620524a7. Tam öneri03 24878/4b40e398a7a85cadc266439dad547a2631d69c18310ef714e5472a13975a9da7, bağımsız inceleme9968/68d54c1890ebf86e31d919544444ef5f8d0c7c367c8eb238c25782e19d1b5196 ve proof51716/8c790a96069f42646e9fffa5e43eea1f631b3b878e13d70349a56f80957d4f5e carrier'da tam okunur. Yöntem UYGUN0/0/0 ve Root benimsemesi source veya runtime başarısı değildir. Aynı onaylı kapsamın teknik yöntemidir; yeni insan onayı iddia edilmez.

Normal HIGH, SOP §20.2: geçmişsiz inceleyen exact final prompt'un tam baytları ve tek G4 normal seçimiyle çalışır. Arşiv programlarını çalıştırmadan oku. SOURCE02 ve mevcut mandatory roller, normal G4 ile gelecekteki literal matristen lossless türetilebilen helper546 projeksiyonu/bridge/ata/reader verisi tam okunmalıdır. Tarihli17.5MB helper ve yeni sekiz gerçek case makine kontrolleri Root dispatch/fiziksel kaynak gözlemidir; static HIGH bu makine durumunu veya güncel Root kontrol kayıtlarını bizzat ölçmez. Zorunlu statik rol yalnız path/hash kalır veya normal baytlardan lossless türetilemezse HIGH durur. Root ve worker kendi aşamalarında gerçek kontrol kayıtlarını/fiziksel girdileri ayrıca doğrular; eksikse orada STOP.

## G4 carrier ve güncel SOURCE02

G4 b50d3822bd747ba4e05deb93fd0aac71328e9547, parent G3c194df82d92bc55113375a0f444f2ecd7097898d, treee9c06a07ee36d1b7509afcc3d392fb90a4bbda09. Tek ek docs/records/audits/2026-11/pvg-acl-neg-01/ACL-NEG-R4-REVIEW-CONTEXT-01.zip mode100644/blob775793832ae4d7f07115e5c17725d9843b790e89;8239276B/SHA2562e424135afec2ba6b638dac076b62df1779d1d0cb9832448c084a2cffd947718.32 ZIP üyesi,84 seçilmiş güncel rol, değişmeyen G3 carrier'a devredilen569 rol ve33 tarihli SOURCE02 phase input rolü vardır. Rol sayıları örtüşen atıflar içerebilir; bütün tarihsel hamların semantik denetimi iddiası değildir.

MANIFEST.json'da origin commit/path/mode/type/blob/canonical-LF ile storage normal_source/member_chain uzunluk/SHA/CRC bağlarını izle.569 rol yeni carrier'a tekrar kopyalanmaz. R1 first-STOP gövdesi, tarihsel normal ZIP binary SHA rolü ve ayrı stdout6511/39d1c03a… rolü, tüm33 phase input ve güncel SOURCE02 kayıpsız çözülür. historical-R3-normal-delivery/bridge/ancestors tarifleri yalnız tarihsel gerçek baytlardır; otomatik yeni R4 reader eşitliği değildir. Eski normal ZIP veya tam85-preparation arşivini tekrar ekleme. Zorunlu gövde/recipe çözülemiyorsa engel bildir; manifestte yalnız tarihsel ref olarak sınırlanmış rolü blanket yeni audit kapsamına çevirme.

Tek current baseline zinciri: G4 carrier objects/f00ea1d91bdf7b0e08b0623a1cce1873aac04184619d3f71a34e406a311a036a → R3 first-STOP RAW1764684/SHA aynıf00… → O3/FROZEN-R3-PREPARATION-SOURCE-02.zip115131/SHA25669b7550ebd8bd10d2027b9a2943706374d7c6c43dd88db6308f0b35b7df77b68/CRCfe145f72 → PREPARED-SOURCE-MANIFEST-R3-02.json19936/SHA256d405684346f2a6a9fb29c1448d1d2132f319b16b9a5f5f164cf679c363dc8f71/CRC5ddc13fc.12 üye içindeki declared dosyalar yalnız şu3 program+3veridir. Tam SOURCE01→02 diff/candidate01→02diff/AST/import/handoff da aynı arşivdedir. SOURCE01/SOURCE04 eski tarihsel kaynak; yeni uygulama baseline'ı SOURCE02'dir.

| SOURCE02 dosyası | Bayt | SHA-256 |
|---|---:|---|
| run_matrix.py | 49388 | 719bdf4f33c4186ee625f2d9e75f5bd74f8032d191f7f0cdfd5de5a6b7f53ae8 |
| observe-case.ps1 | 62366 | 36c1c4f93f52d9fcb3609005a78465829b2bb9e25e613ef08f541ad5323f647b |
| portable_metadata.py | 13339 | f08ac450cd5986f44d67fe269b80e61104739d2a7cd7408767353dff8aa35634 |
| INPUT-READ-MANIFEST-01.json | 73350 | c7698113f9d17e7f4b0ee607d9d484e9fd2b01365032c419df2103c540aed7e1 |
| LINKED-EVIDENCE-READ-01.json | 188068 | 85dcfdb0059ec9ec48ac6df461e7a9508e6088585aa4ab6ea381a809f04a3079 |
| R3-PREPARATION-INPUTS-01.json | 41582 | 2150171aedc14ebdfabf0d565666c3693a15a9596cd4e515ff0ceff60a66dcd3 |

G4 gerçek commit gövdesi RFC4648 Base64;263 bayt/SHA2564e86c4a3e136cb6ab17cfdb1a388773600743dabd735ad6310485dbde3f7b336:

```text
dHJlZSBlOWMwNmEwN2VlMzZkMWI3NTA5YWZjYzNkMzkyZmI5MGE0YmJkYTA5CnBhcmVudCBjMTk0ZGY4MmQ5MmJjNTUxMTMzNzVhMGY0NDRmMmVjZDcwOTc4OThkCmF1dGhvciBFbGlrUGVuY28gPGUucGVuY2l5ZXZAZ3JhbmRtZWRpY2FsLmV1PiAxNzk2MTI4MzE5ICswNDAwCmNvbW1pdHRlciBFbGlrUGVuY28gPGUucGVuY2l5ZXZAZ3JhbmRtZWRpY2FsLmV1PiAxNzk2MTI4MzE5ICswNDAwCgpkb2NzKHB2Zyk6IGFkZCBpbmVydCBSNCByZXZpZXcgY29udGV4dAo=
```

Git commit object header ile gerçek G4 OID'yi ve eski G3 tree'ye yalnız bu yeni carrier mode/blob ekleyerek G4 tree'yi yeniden hesapla. Yeni kimlik tahmin etme.

Tarihli helper17503830/e2b268040e29abccc6dd997d416691a7cbf01dacfd133db836805844ad0a9daa ve proof7871/66715ea27bfef7f8778390e40089e698d2ee0cdac85e8c4b12bc084698df9dc3; tracked27163/physical27164(.git dahil)/directories4681/complement27149/effective546/declared67/selector59-59-302-5-10-8-6/karar321-302MD/proje8-16edge-0Import/subtree149/ata21 bildirir. Bunlar tek helper'ın tarihli ölçümüdür; sekiz actual case sonucu değildir. Canlı H gerektirme. Root bağımsız helper raporunu dispatch'te okur. Carrier'daki d0be6e97… G3 helper546 path/mode/blob/canonical/F-RAW/currentRAW projeksiyonu G4 helper546 ile eş; tam iki helper gövdesi byte-eş değildir. İnert ZIP546 kapsamını değiştirmez. Common GREEN yalnız tarihsel F koşusudur.

4. Carrier içindeki asıl F author handoff, manifest, index, Source02, normal GREEN inceleme/proof, target/full TRX, seçilmiş capture/cleanup ve DLL/PDB’yi manifestteki kökenle karşılaştır. Önceki kayıtların dış yolları tarihsel tanımlayıcıdır. Author manifest4f5e461996e9916f17a83c5c0a71501f396c35b74478aff35c1307f6f18ca1f0, index31e28157f3b26485d1d864ecbce678d0a5f198ff96c97429c345c78441964e44; normalGREEN review060965f29c40b01872698865e425485f0fd64892e73af6bd880c529aa9792818/proof02f90e85e9a3d1e7bbc1a5895e82a0d44726eb3f5b226fbcde9983b4f85d8edd is UYGUN ONLY normalF. Target03TRX2afea5033708bc59380f6360e3e7b0c5799057bcdb1eb8cadcf058d2494543f6=1Passed/test0known0. CommonfullFTRX6360adbfcdc42a86839575e741a7e5c27663319e7f70e8026b03b6990ce8d19b=456uniquePassed/exact35subset/0fail0skip/test0known0. DLL2ee23ec1680963caa97237b23d893c92fcbf4f40f1bc6401cc7621070f7ce89c/PDB5bcb1ca6e6b95aff251b70d7078d9ca5ad250a7069042642bbef8423d55964c4 are preserved reference binaries, not reused for fresh scratch tests. Some35 rows are InMemory; no35mongodstart claim. Reference archive439bac5d4e6dae4ca1758ae6da8521c59e2724663dcb567d68a1792c36e93ee5/source-pins entrybf959e19588431f95eb0f35ae08fcabd4d6a1383124812338d0d288164b24c1d holds exact456/35 arrays. SHA sortedUTF8LF+trailingLF=dc1e908416fd449020a9abcae0ff0f02671ba54e8bf36a9e065051ad912e4adb. CommonGREEN remainsF, supported by actual inputequality, not relabeled G-run; no full456×8/separate35suite.

## Yöntem sınırı ve yedi kaynak kapanışı

Taze TCP provider PID, yalnız aynı Poll'un ilk genel CIM sorgusunda tam doğrulanmış ve doğru gerçek Process/SafeHandle'ı kesintisiz tutulan aynı süreç nesnesiyle tarihsel provider-PID korelasyonudur. Count0 currentIdentity unavailable/gerçek boş ham aday listesi kalır; eski path/parent/name/tick güncel alana doldurulmaz. Currentfullidentity/canlılık/exit/reappearance/continuoussocket/exclusive descriptor veya cleanup yetkisi çıkarılmaz. Shared socket eski full-CIM'in de ölçmediği çıkarım sınırıdır; somut foreign resource, görev dışı paylaşılan port/veri, eksik child/kimlik/gap/cleanup ilk STOP'tur. Hipotetik descriptor ihtimali tek başına yeni owner onayı/STOP kapısı yapılmaz.

Aşağıdaki yedi madde Root kararının birebir metnidir; SOURCE02 baseline satır atıfları adayın bütün doğrudan/dolaylı consumer yaşam döngüsünde yeniden kapatılır:

1. Yalnız normal test-observation listener yolu. Aynı Poll'un mevcut ilk tek genel CIM sorgusu556–558, hedef için tek tam beş-property/full-CIM-tick kimliğini sağlar. Mevcut owned571–577 başarılı refresh; yeni child589/604/607 aynı ilk snapshot satırından,332–346 eski tam native canlı bracket/parent/registry kabulüyle gelir. again587–612 aynı diziyi yeniden dolaşır, sorgu değildir. Primary eski ayrı koşullarındadır. Önceki poll, lastCompleteCimUtc tek başına, eski acquisition, eksik/çoğul başlangıç satırı veya son disposal bu şartın yerine geçmez.
2. Bu ilk genel sorgunun kimlik/sequence/start/end, özgün tam tuple ve başarılı refresh/yeni edinim sonucu aynı key'e bağlı skaler makbuzla TCP öncesinde korunur. Tek Owned/NativeRegistry, aynı row/entry/Process/SafeHandle/receipt referansları, association/key, doğru launcher-borrow/registryowner ve kesintisiz gerçek pin gerekir. Rejected/gap/gone/nativeExited/reuse/önceki hata, kapanma, değişmiş receiver/owner/association, disposal attempt/error varsa STOP. CIM/CIM tamtick; native/CIM mevcut altı kesir karşılaştırması değişmez. Süreklilik kaynak yaşam döngüsü ve gerçek acquisition ile gösterilir; sadece ReferenceEquals veya son flag yeterli değildir.
3. Her ulaşılan özgün TCP satırının PID tipi/değeri, tek owned adayı, ordinal127.0.0.1/::1 ve güvenli integralport koşulu kimlik/dedup öncesindedir. Bozuk PID cast edilmez; foreignPID'ye sahiplik atanmaz; çoğul/çelişkili owned/registry STOP.27017/5000/5001/5011 retleri ve ilk bağlamda iki endpoint ihlali korunur. Önceki safe endpoint sonraki satırı yetkilendirmez.
4. Tek mevcut target-CIM sorgusu ve özgün satır toplama161–189 yolu korunur. Yalnız tam success/errornull/gerçek ham Count0 yeni örneğe adaydır. Partial enumeration/error/multiple STOP. Count1'in null/bozuk property, boş veya yanlış path, yanlış PID/parent/name/image/tick sonucu Count0'a filtrelenemez veya normalize edilemez; eski full-Identity ve dar present-null kuralları aynen uygulanır. Identity hatasını catch edip yeni kola kaçış yoktur.
5. Her kabul edilen sıfır-row örnekte boş ham adaylar/currentIdentity unavailable, ayrı priorIdentity, genelCIM→pin→TCP→targetCIM sıra/zamanı, association, özgün endpoint/karar/tip ve örnek sınıfı değişmez skaler kayda girer. Dedup öncesi her örnek yazılır, aynı endpointin sonraki örneği de ayrı kalır. Missingwriter/serialization/writeerror terminalSTOP. Mutable tuple veya sonradan doldurulan alan olay anının kanıtı olamaz. Mevcut tek-satır null örnek kaydı da korunur.
6. Örnek hiçbir yaşam-döngüsü/yokluk flag'ini veya consumer yetkisini değiştirmez. Acquisition/liveparent/ownedrefresh/primary/snapshot-again/STOP/finalCIM-TCP, deepest-first doğrulanmış retained nesneyle termination, tek launcher/registry disposal ve unresolved/FSW/fixture kuralları eski koşullarda kalır. Cleanup Poll739/751/755 ve finalTCP760/CIM766 yeni kola erişemez. Kayıp child/identity coverage yeni örnekle onarılamaz. Tüm doğrudan/dolaylı çağrılar yeni full source/diff'te denetlenir.
7. Ek nativegetter/API, SafeHandle yenidenedinimi/Refresh/reopen/duplicate/AddRef/Release/IsClosed probe, query/retry/thread/wait/subscription/erişim yoktur.300s/420s,30+10s,5000msgap,3000mstermination,5minnormal,10scleanup,10000msstream sınırları korunur. Ürün/test/fixture/argv/using/harness/scanner/DACL/classifier/CI/ledger, sekiz tek-kusur hedef ve dört AI vektörü, RAWrestore/freshbuild/PE-PDB/TRX/ilkSTOP ve finalcleanup başarı ölçütü değişmez.


S1–S4 korunur: S1 her raw TCP PID/owned endpoint kimlik/dedup öncesinde doğrulanır. S2 eski Count1 full identity ve dar present-null path ret/kabulleri değişmez; yalnız yedi şartla error-null/gerçekCount0 eklenir. BozukCount1 filtrelenip Count0 yapılamaz, identity exception catch edilip kaçış yoktur. S3 her kısmi/sıfır örnek immutable skaler kanıtla dedup öncesi yazılır; writer/serialization/writeerror terminalSTOP. S4 yalnız normal listener; acquisition/refresh/again/primary/STOP/cleanup/finalabsence ve yaşam/yokluk flag'leri yeni yetki kazanmaz. Kayıp kısa ömürlü child/kimlik coverage istisnayla onarılamaz.

## Keşif ve46 bulgu-karar bağı

Keşif: inceleme gerekli · rapor docs/records/audits/2026-12/pvg-acl-neg-r4-01/discovery-report.txt@9a37e6d71c2e008752ef7cdc419339b53f7ac95c · sha256 310872152f51ced1d333041c2b509bb564a4ab8c2c8edf76e1c7c2ed4233b691

Tam dosya73079 bayt/SHA25634707639df2db420266cb6dc668305ddab153dec9228e9561c4c1b9e7f15a038. Üst Keşif satırındaki özet resmi footer bağını, bu paragraf tam dosyanın SHA-256 bağını verir; birbirine karıştırılmaz.

Keşif Root389050… üzerinde actual3; integrityactual0.9a37… sonraki kayıt commit kökenidir; normal pakete ikinci ref yapmaz. Rapor589 taranan ref'in tüm iş kapsamını veya uzak freshness'i denetlemiş değildir. Aşağıdaki report yalnız bir kez tam73079 UTF8/LF bayt olarak gömülüdür. Özgün48 ve73 satır sonlarında birer boşluk korunur; trim/Markdown yeniden biçimleme/serialize yapma.46 karar ve4EKSİK sınırı tam aktarılır.

| Bulgu sırası | Özgün rapor satırı | Bulgu kimliği | Karar bağı |
|---:|---:|---|---|
| 1 | 29 | blueprint: MOD-0230 'Case Intake & Triage' (6) Regulated Life-Sciences Extensions / Safety Case Operations) | DISCOVERY-DECISIONS-01.md → Keşif kararı 1 |
| 2 | 30 | registry: MOD-0230 'Case Intake & Triage' (ready-for-dev) | DISCOVERY-DECISIONS-01.md → Keşif kararı 2 |
| 3 | 31 | paket: execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md | DISCOVERY-DECISIONS-01.md → Keşif kararı 3 |
| 4 | 32 | gateway: 'hr-case-management' → servis port(lar)ı 5063 | DISCOVERY-DECISIONS-01.md → Keşif kararı 4 |
| 5 | 33 | gateway: 'pv-case-intake-triage' → servis port(lar)ı 5011 | DISCOVERY-DECISIONS-01.md → Keşif kararı 5 |
| 6 | 34 | PVG-M1-01 | DISCOVERY-DECISIONS-01.md → Keşif kararı 6 |
| 7 | 35 | PVG-M1-02 | DISCOVERY-DECISIONS-01.md → Keşif kararı 7 |
| 8 | 36 | PVG-M1-03 | DISCOVERY-DECISIONS-01.md → Keşif kararı 8 |
| 9 | 37 | WP-0230-DL2A | DISCOVERY-DECISIONS-01.md → Keşif kararı 9 |
| 10 | 38 | WP-0230-DL2B | DISCOVERY-DECISIONS-01.md → Keşif kararı 10 |
| 11 | 39 | WP-0230-DL3 | DISCOVERY-DECISIONS-01.md → Keşif kararı 11 |
| 12 | 40 | WP-0230-DL8 | DISCOVERY-DECISIONS-01.md → Keşif kararı 12 |
| 13 | 41 | WP-0230-DL3A | DISCOVERY-DECISIONS-01.md → Keşif kararı 13 |
| 14 | 42 | WP-0230-DL3B | DISCOVERY-DECISIONS-01.md → Keşif kararı 14 |
| 15 | 43 | WP-0230-DL4A | DISCOVERY-DECISIONS-01.md → Keşif kararı 15 |
| 16 | 44 | WP-0230-DL3C | DISCOVERY-DECISIONS-01.md → Keşif kararı 16 |
| 17 | 45 | WP-0230-DL6 | DISCOVERY-DECISIONS-01.md → Keşif kararı 17 |
| 18 | 46 | WP-0230-DL3D | DISCOVERY-DECISIONS-01.md → Keşif kararı 18 |
| 19 | 47 | WP-0230-DL4B | DISCOVERY-DECISIONS-01.md → Keşif kararı 19 |
| 20 | 48 | WP-0230-DL7A | DISCOVERY-DECISIONS-01.md → Keşif kararı 20 |
| 21 | 49 | WP-0230-DL4D | DISCOVERY-DECISIONS-01.md → Keşif kararı 21 |
| 22 | 50 | WP-0230-DL7B | DISCOVERY-DECISIONS-01.md → Keşif kararı 22 |
| 23 | 51 | WP-0230-DL7B-R1 | DISCOVERY-DECISIONS-01.md → Keşif kararı 23 |
| 24 | 52 | WP-0230-DL7C | DISCOVERY-DECISIONS-01.md → Keşif kararı 24 |
| 25 | 53 | WP-0230-DL10 | DISCOVERY-DECISIONS-01.md → Keşif kararı 25 |
| 26 | 54 | WP-0230-DL10-R1 | DISCOVERY-DECISIONS-01.md → Keşif kararı 26 |
| 27 | 55 | WP-0230-DL11 | DISCOVERY-DECISIONS-01.md → Keşif kararı 27 |
| 28 | 56 | WP-0230-DL4E | DISCOVERY-DECISIONS-01.md → Keşif kararı 28 |
| 29 | 57 | WP-0230-DL12 | DISCOVERY-DECISIONS-01.md → Keşif kararı 29 |
| 30 | 58 | WP-0230-DL12-PREP-WIN | DISCOVERY-DECISIONS-01.md → Keşif kararı 30 |
| 31 | 59 | WP-0230-DL12-PREP-WEB | DISCOVERY-DECISIONS-01.md → Keşif kararı 31 |
| 32 | 60 | WP-0230-DL12-BE | DISCOVERY-DECISIONS-01.md → Keşif kararı 32 |
| 33 | 61 | WP-0230-DL12-L10N | DISCOVERY-DECISIONS-01.md → Keşif kararı 33 |
| 34 | 62 | WP-0230-DL12-FE | DISCOVERY-DECISIONS-01.md → Keşif kararı 34 |
| 35 | 63 | WP-0230-DL7-CI-VIEWS-01 | DISCOVERY-DECISIONS-01.md → Keşif kararı 35 |
| 36 | 64 | WP-0230-S86-PRODUCER-01 | DISCOVERY-DECISIONS-01.md → Keşif kararı 36 |
| 37 | 65 | WP-0230-S86-PRODUCER-01-R1 | DISCOVERY-DECISIONS-01.md → Keşif kararı 37 |
| 38 | 66 | WP-0230-S86-PRODUCER-01-R2 | DISCOVERY-DECISIONS-01.md → Keşif kararı 38 |
| 39 | 67 | WP-0230-S86-PRODUCER-01-R3 | DISCOVERY-DECISIONS-01.md → Keşif kararı 39 |
| 40 | 68 | WP-0230-S86-PRODUCER-01-R4 | DISCOVERY-DECISIONS-01.md → Keşif kararı 40 |
| 41 | 69 | WP-0230-DL12-PREP-WIN-R1 | DISCOVERY-DECISIONS-01.md → Keşif kararı 41 |
| 42 | 70 | WP-0230-DL12-ACL-NEG-01 | DISCOVERY-DECISIONS-01.md → Keşif kararı 42 |
| 43 | 71 | WP-0230-DL12-ACL-NEG-01-R1 | DISCOVERY-DECISIONS-01.md → Keşif kararı 43 |
| 44 | 72 | WP-0230-DL12-ACL-NEG-01-R2 | DISCOVERY-DECISIONS-01.md → Keşif kararı 44 |
| 45 | 73 | WP-0230-DL12-ACL-NEG-01-R3 | DISCOVERY-DECISIONS-01.md → Keşif kararı 45 |
| 46 | 74 | WP-0230-DL12-ACL-NEG-01-R4 | DISCOVERY-DECISIONS-01.md → Keşif kararı 46 |

Tam özgün rapor; fence satırları hariç:

```text
KEŞİF RAPORU v2
ÖZET bulgular: blueprint 1 · sor 0 · registry 1 · paket 1 · gateway 2 · görev 41 · BİLGİ 0 (eski takma ad; çakışma sayılmaz)
ÖZET açık kararlar (bilgi; onay değil): sahibi belirsiz: MOD-0230-case-intake-triage.md (owner 'TBD')
ÖZET blueprint adayları: MOD-0230 'Case Intake & Triage'
ÖZET domain-config (eşleşen paketlerin klasörü; varlık yalnız HEAD ağacında ölçüldü, paketin kendi ref'indeki durum belirsiz; bu keşif komutu içeriğini incelemedi): execution/domains/pharmacovigilance/domain-config.md (HEAD'de var)
ÖZET paket künyesi: execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md — belirsiz — 4 farklı künye: status ready-for-dev · approval_status - · owner PVG paket sahibi (blob ab75ac456: refs/heads/docs/sce/mvp4-developer-handoff-01, refs/heads/feature/sce/mod-0188-demand-v2-hardening, +147; blob 887a9b7de: refs/heads/feature/sce/mod-0189-correlation-forwarding, refs/remotes/orig…
ÖZET sınır: tam rapor 672 satır; bu özet bilgidir, onay ya da karar değildir; rapor bir arayüzde kesilirse kesilen kısım okunmamıştır ve inceleme kısmidir
sorgu: Case Intake & Triage | kaynak: - | sor: -
araç: .antigravity/scripts/verify_module_id.py sha256 72d27f77dcf4aa6c40cf6bd6c44808fe79b15c9911f4cae835da637e0763368f · depo HEAD 3890500254bff333961b27331e20f1bde148c55a
origin/main: 85e3b1eeca0e04c8089604cb04f85c1227b2c7a8 · son fetch: 2026-11-20T11:31 · uzak durum doğrulanmadı
kaynak blueprint: docs/reference/blueprint/System Capability & Implementation Blueprint - master 8.8.xlsx sha256 edbcb725848f7fe5ee3f143eee3285fd798d9204b4a013c27f704d69fc1a5939 · blob 5623c00b845db64f097d33f49d8f0e289cf1d7e0 · Blueprint_Data 1005 satır · SoR_Map 327 satır
kaynak registry: execution/registries/module-id-registry.md sha256 441ab0da567d71d7991478d63e69f72ebdbe7bde32f29052b0fb51dcae0fcf32 · blob f948be688082b9c1b2a4013ae405bed2dc8547d3 · 287 satır
kaynak paketler: 589 ref (0 ref'te execution/domains yok) · 266 farklı execution/domains ağacı · 391 paket yolu · ref-listesi-sha256 d856d8d6c4a0bf339d6e39f077a92fc6a9958387cf0a38e1630154061c15b71b (ref adı ve commit SHA'sı satırları; liste raporun sonunda)
kaynak paket-künyeleri: 852 farklı paket blob'unun künye id'si ortak okuyucuyla okundu (yalnız tekrar ya da gizlenme için; iş kapsamı okunmadı); künyesiz paket dosya adından eşleşir
kaynak gateway: origin/main 85e3b1eec:gateway/Diten.ApiGateway/ocelot.json sha256 0ca0bc5f02d507b5ca928aee955510063243978e5a0cfef30cd4a0446bb0f674 · blob 2661f2c4f5757bae9f973780bdd4c421d887bf21 · 136 kaynak
kaynak görev-kaynak-kaydı: execution/delivery/ct-queue-registry.tsv sha256 2c640d1c173eb8062eb4740e07c478d5443d39688e4bad908ffd5fbdfa6df7ff · blob 8e8304f883d53fdd10d39ab383ffc4fc281a6f85
kaynak görev-kaynağı: docs/roadmap/plans/mvp6-process-pilot-01/CT-QUEUE.tsv sha256 b4e5774ca0c5a13ef6de7fe100a391b41515d12255befa7427337e9fed49bd8d · blob 6457aca1d280063681a9c3c9ba632fe668e90cdf
kaynak görev-kaynağı: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv sha256 139fa34017fd16b173a49abde7a2412998e10a834db42746eb6157fe63d41550 · blob 8823e064e472adf9a273fa092accedce10863c4d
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
BULGU paket: execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md — 529 ref'te (refs/heads/chore/ct/pvg-acl-neg-01, refs/heads/chore/ct/pvg-acl-neg-g2-01, refs/heads/chore/ct/pvg-ct-01, … +526)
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
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL12-ACL-NEG-01-R3 [REWORK] neden: kod — MOD-0230 AC45 dış observer taze TCP satırında kesintisiz 
BULGU görev: execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv WP-0230-DL12-ACL-NEG-01-R4 [PLANNED] neden: kod — MOD-0230 AC45 dış normal listener hatasız targetCIM0 için
olası açıklamalar: üretici-tüketici ilişkisi · eski takma ad · onaylı devir · eski dal
EKSİK: bu makinede bulunmayan ya da son fetch'ten sonra itilen dallar görülmedi
EKSİK: commit edilmemiş ya da başka makinedeki işler görülmedi
EKSİK: kayıtlı olmayan görev kaynakları (sohbetler, notlar) görülmedi
EKSİK: paket iş kapsamı okunmadı — paketler dosya adından (kimlik ve ad) eşleştirildi; künyeden yalnız id, tekrar ya da gizlenme için okundu
İNCELENEN REF'LER: 589
ref: c7d550e0d70c790dec042a941f66d596200f302c refs/heads/chore/ct/pvg-acl-neg-01
ref: b50d3822bd747ba4e05deb93fd0aac71328e9547 refs/heads/chore/ct/pvg-acl-neg-g2-01
ref: 3890500254bff333961b27331e20f1bde148c55a refs/heads/chore/ct/pvg-ct-01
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
ref: b50d3822bd747ba4e05deb93fd0aac71328e9547 refs/heads/feature/pvg/mod-0230-acl-neg-r4-g4-01
ref: b50d3822bd747ba4e05deb93fd0aac71328e9547 refs/heads/feature/pvg/mod-0230-acl-neg-r4-g4-02
ref: b50d3822bd747ba4e05deb93fd0aac71328e9547 refs/heads/feature/pvg/mod-0230-acl-neg-r4-g4-03
ref: b50d3822bd747ba4e05deb93fd0aac71328e9547 refs/heads/feature/pvg/mod-0230-acl-neg-r4-g4-04
ref: b50d3822bd747ba4e05deb93fd0aac71328e9547 refs/heads/feature/pvg/mod-0230-acl-neg-r4-g4-05
ref: b50d3822bd747ba4e05deb93fd0aac71328e9547 refs/heads/feature/pvg/mod-0230-acl-neg-r4-g4-06
ref: b50d3822bd747ba4e05deb93fd0aac71328e9547 refs/heads/feature/pvg/mod-0230-acl-neg-r4-g4-07
ref: b50d3822bd747ba4e05deb93fd0aac71328e9547 refs/heads/feature/pvg/mod-0230-acl-neg-r4-g4-08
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
rapor-sha256: 310872152f51ced1d333041c2b509bb564a4ab8c2c8edf76e1c7c2ed4233b691
```

Tam Root karar kaydı;46 numara özgün BULGU sırasına birebir bağlıdır:

```text
# R4 güncel keşif ve her bulgu için CT kararı

1 Aralık 2026 Asia/Baku; Root 3890500254bff333961b27331e20f1bde148c55a. Resmî araç Git-LF72d27f77… ve kardeş ct_queue ac0e3d68… dış kopyaları gerçek Root Git baytlarıyla eş doğrulandı. Araç veya depo kuralı değiştirilmedi. Yalnız önceki onaylı control-only pinned ZIP PYTHONPATH ve child-only Git temizliği kullanıldı; global ayar veya SDK ortamı değişmedi.

Tek keşif PID15960, UTC14:10:10.719532–14:10:31.754759, actual3; bütünlük PID12768 actual0. Tam UTF8/LF rapor73079/SHA25634707639df2db420266cb6dc668305ddab153dec9228e9561c4c1b9e7f15a038, footer310872152f51ced1d333041c2b509bb564a4ab8c2c8edf76e1c7c2ed4233b691. Ham stdout73751 bayttan yalnız CRLF→LF dönüşümü yapılmıştır; özgün iki sondaki boşluk korunur. Root bütün46 BULGU ve dört EKSİK, kaynak özetleri/preflight/iki actual capture alanlarını okudu.625 yerel ref listesi ve iki hedef durumu başta/sonda byte-eş;589 incelenen kaynak ref'in bütün iş kapsamı incelenmiş sayılmaz.

Mevcut MOD-0230/Case Intake & Triage kimliği kullanılır. Rev23 pack ready-for-dev/approved0fe3 ve owner3af ayrıca okunmuştur. Keşfin dört tarihsel künye/ownerTBD özeti yeni sahip atamaz ve güncel dar onayı geri almaz. Uzak durum doğrulanmadı; origin/main85e3b1e… ve rapordaki son fetch2026-11-20T11:31 tarihli yerel görünüm kullanıldı. Bu yüzden sınırlı keşiftir; görünmeyen/commit edilmemiş/kayıtsız işlerin olmadığı ileri sürülmez. Kaynak veya dağıtım GO değildir.

Numaralar özgün BULGU sırasına bağlıdır. parent/child/yeni keşif sınıflamasıdır; yeni MOD/FU kimliği değildir.1–44 yönlendirmeleri mevcut kayıt/kod kapsamıyla yeniden değerlendirilmiş; 3'te529 pack ref'i ve G4 bağı,45'te R3 terminal sonucu,46'da bu R4 hazırlığı günceldir.

Keşif kararı 1: parent — Blueprint mevcut canonical MOD-0230 Case Intake & Triage / Safety Cases kimliğini doğrular. Yeni MOD/FU/alias veya Master değişikliği gerekmez.

Keşif kararı 2: parent — Registry aynı MOD-0230 ready-for-dev kimliğini taşır. Onaylı rev23 kapsamı ve formal kayıtlar ayrıca okunmuştur; registry tek başına bütün modül için runtime yetkisi değildir.

Keşif kararı 3: parent — 529 yerel ref aynı pack yolunu içeriyor; dört farklı tarihsel künye ayrı sürümlerdir. Bu 529 pack içeriğinin tümü veya canlı iş kapsamı okunmuş sayılmaz. Gerçek F/G4 pack0fe3 ready-for-dev/approved ve owner3af bağı bu işin kaynağıdır. Tarihsel ownerTBD yeni sahip ataması doğurmaz.

Keşif kararı 4: yeni — kapsam dışı. HR case-management5063 yalnız ad benzerliğidir. PVG parent/FU ilişkisi gösterilmedi; HR modülü/ID/scope veya sahibi önerilmiyor. XMC dışında hiçbir dosyaya dokunulmaz.

Keşif kararı 5: parent — Mevcut PVG5011 route ailesi MOD-0230 bağlamıdır. R4 Gateway/ocelot veya gerçek servis portuna dinleme yazımı açmaz.

Keşif kararı 6: parent — İlk PVG keşif işi mevcut üst bağlamdır; yeni inceleme veya modül kimliğiyle mükerrer iş yaratılmaz.

Keşif kararı 7: parent — Var olan uygulama/eksik incelemesi aynı canonical modüldedir. Tarihsel INSPECTED kaydı yeni source/çalışma yetkisi değildir.

Keşif kararı 8: parent — Operasyonel runtime için ayrı sahip kararı bekleyen iş korunur; R4 dış test gözlemcisi yöntemidir, operasyon açmaz.

Keşif kararı 9: child — Sürüm/eşzamanlılık INTEGRATED alt teslimi korunur. Store veya version davranışı bu observer işinin dışındadır.

Keşif kararı 10: child — Alım alanlarının INTEGRATED teslimi korunur; yeni DTO/alan/ürün davranışı yoktur.

Keşif kararı 11: child — Eski host/configuration işi SUPERSEDED kalır; mevcut ardılları varken eski WP yeniden dağıtılmaz.

Keşif kararı 12: child — Gateway ACCEPTED kaydı korunur; altı tarihsel ACCEPTED sürüm-bağı engeli açık kalır. Bu R4 yeni Gateway kabulü değildir.

Keşif kararı 13: child — Host startup/readiness ACCEPTED kaydı korunur; host veya dependency ret davranışı değişmez ve eski kanıt yeni kaynak sonucu sayılmaz.

Keşif kararı 14: child — Configuration scan ACCEPTED kaydı korunur. Scanner değişmez; frozen F Windows test gövdesinin yalnız onaylı sekiz scratch kusuru ileride ayrı ölçülür.

Keşif kararı 15: child — Yetkisiz API ret teslimi INTEGRATED; endpoint/auth yüzeyi ve yetki guardları değişmez.

Keşif kararı 16: child — Boş ASPNETCORE_ENVIRONMENT host davranışı ACCEPTED korunur; yeni startup veya runtime sonucu çıkarılmaz.

Keşif kararı 17: child — İzin anahtarı INTEGRATED baseline; permission/seed/grant yazımı bu R4 kapsamına girmez.

Keşif kararı 18: child — Operational approval-reference ACCEPTED kaydı korunur; eski onay/ref bu ölçümün veya ürünün operasyon GOsu değildir.

Keşif kararı 19: child — JWT/kiracı sınırı INTEGRATED alt iştir. Tenant/auth üretim kaynağı ve regresyon yükümlülükleri korunur.

Keşif kararı 20: child — Ekran temeli INTEGRATED alt iştir; view/layout/menu/frontend uygulaması açılmaz.

Keşif kararı 21: child — Options ACCEPTED işi korunur; Options/E4 ve S86 ardıl kanıtı ayrıdır. R4 teknik E2 parent kabulü değildir.

Keşif kararı 22: child — Eski alan-girdi işi REWORK kalır; mevcut INTEGRATED R1 varken eski kimlik yeniden açılmaz.

Keşif kararı 23: child — DTO/köprü düzeltmesinin INTEGRATED ardılı korunur; ACL observer yöntemi bu işi tekrarlamaz.

Keşif kararı 24: child — Form doğrulama INTEGRATED alt işi korunur; kaynak kapsamı forma yayılmaz.

Keşif kararı 25: child — Eski kalıcı depo işi REWORK kalır; onun INTEGRATED R1 ardılı baseline olarak korunur.

Keşif kararı 26: child — Kalıcı depo INTEGRATED ardılı korunur. Tarihsel F full-suite35Mongo yükümlülüğü store ürünü edit izni değildir.

Keşif kararı 27: child — Kapalı katalog INTEGRATED işi korunur; katalog/manifest/menu veya operational açılış değişmez.

Keşif kararı 28: child — Triyaj bağlama INTEGRATED teslimi korunur; endpoint/field-policy bu işte yazılmaz.

Keşif kararı 29: parent — DL-12 IN_PROGRESS ve requiredE4 korunur. R4 yalnız AC45 teknik gözlem hazırlığıdır; parent ACCEPTED/Done veya canlı kullanım kararı değildir.

Keşif kararı 30: parent — Asıl PREP-WIN INTEGRATED normal depends_on kaynak bağıdır; mevcut Windows R1 authorF ve normal GREEN ayrı IN_PROGRESS ardılıdır. Eski iş yeniden dağıtılmaz.

Keşif kararı 31: child — Web hazırlığı INTEGRATED ayrı alt iştir; alias/Node/CI işi R4e taşınmaz.

Keşif kararı 32: child — Backend/API INTEGRATED teslimi korunur; handler/store/field-policy kodu değişmez.

Keşif kararı 33: child — Yedi dil resource teslimi INTEGRATED; resx/SharedResource veya yeni metin kapsamı yoktur.

Keşif kararı 34: child — Lossless Edit INTEGRATED teslimi korunur; frontend yeniden uygulaması yapılmaz.

Keşif kararı 35: child — Rev22 PageCode/view INTEGRATED işi ayrıdır; yeni view/CI/workflow/yardım metni değişikliği yoktur.

Keşif kararı 36: child — İlk producer işi REWORK tarihçedir. R4 NEG observer işi bu producer WPyi yeniden dağıtmaz.

Keşif kararı 37: child — Producer R1 REWORK korunur; PREP-WIN-R1 ile karıştırılmaz, PS1 uygulaması bu işte yoktur.

Keşif kararı 38: child — Producer R2 REWORK ve bütün eski kaynak/RED/runtime kayıtları korunur. Eski alt ölçümler yeni Mprime/Pprime sonucu değildir.

Keşif kararı 39: child — Producer R3 REWORK tarihçedir; private-profile Collect reçetesi ordinary test profiline kopyalanmaz.

Keşif kararı 40: child — Producer R4 BLOCKED korunur; dış test düzeltmesi otomatik R5 veya ACCEPTED yaratmaz. Sonraki üç literal işi ayrı normal göreve bağlıdır.

Keşif kararı 41: child — PREP-WIN-R1 IN_PROGRESS; frozen authorF için target1/full456/exact35 GREEN vardır. Independent sekiz negatif kapanışı ve normal entegrasyon beklenir; yeni author ürün kodu açılmaz.

Keşif kararı 42: child — Asıl NEG SUPERSEDED, ilk STOP0/8 korunur. Eski failed scratch/out/mutant ve tüketilmiş GO yeniden kullanılmaz; R4ün asıl depends_on bağıdır.

Keşif kararı 43: child — NEG R1 REWORK0/8; SOURCE04 statik hükmünden sonraki ilk GetProcessById edinim hatası ve bütün hamlar korunur. Aynı kök neden R2 ile teşhis edilmiş sayılmaz.

Keşif kararı 44: child — NEG R2 REWORK1/8; SOURCE01 ve tek koşudaki NEG02 listener present-null-path STOP değişmez. Eski v1.0 HIGH ve v1.1 ölçüm kendi sürümlerindedir; bu iş tekrar açılmaz.

Keşif kararı 45: child — Önceki NEG R3 terminal REWORK ve 0/8 geçerli çifttir. İlk NEG01 restore test Passed olsa da observer/runner98, hatasız target-CIM Count0 ve eksik restore classifier sonucu korunur. Tüketilmiş GO veya eski test alanı yeniden kullanılmaz; yeni R4 yöntemi eski koşuya geriye dönük uygulanmaz.

Keşif kararı 46: parent — Mevcut NEG R4 PLANNED, aynı MOD-0230 DL-12 AC45 dar doğrulama ardılıdır. Yalnız normal listener hatasız gerçek Count0 için aynı-poll tam kimlik ve kesintisiz retained provider-PID tarihsel korelasyonu, immutable örnek kanıtı ve mekanik R4 bağları seçilmiştir. Yöntem75257 ve carrierG4 gerçektir. Helper uygunluğu tarihli ölçümdür; sekiz yeni alanın tam envanteri, DoR, exact prompt, normal N/digest, geçmişsiz HIGH, registered0 ve ayrı preparation/measurement GO henüz açık. Yeni ürün, dokuzuncu mutant veya yayın yetkisi yoktur.

Açık dört keşif sınırı:

- EKSİK: bu makinede bulunmayan ya da son fetch'ten sonra itilen dallar görülmedi
- EKSİK: commit edilmemiş ya da başka makinedeki işler görülmedi
- EKSİK: kayıtlı olmayan görev kaynakları (sohbetler, notlar) görülmedi
- EKSİK: paket iş kapsamı okunmadı — paketler dosya adından (kimlik ve ad) eşleştirildi; künyeden yalnız id, tekrar ya da gizlenme için okundu

DISCOVERY-RAW-01.zip 110045 bayt/SHA2568b48a91b2deee50d0b236e6318433867097e6ae7746ab0119910d8c0de91f5bd, 14 üye; bütün üye baytları ve CRC doğrulandı.
```

## Gerçek managed case bağları ve tam literal matris02

| Case | Gerçek root | Gerçek branch | Yalnız planlanan çıktı |
|---|---|---|---|
| NEG01 | C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01/ERP-vNext-git | feature/pvg/mod-0230-acl-neg-r4-g4-01 | C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg01 — PLANNED |
| NEG02 | C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-02/ERP-vNext-git | feature/pvg/mod-0230-acl-neg-r4-g4-02 | C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg02 — PLANNED |
| NEG03 | C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-03/ERP-vNext-git | feature/pvg/mod-0230-acl-neg-r4-g4-03 | C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg03 — PLANNED |
| NEG04 | C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-04/ERP-vNext-git | feature/pvg/mod-0230-acl-neg-r4-g4-04 | C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg04 — PLANNED |
| NEG05 | C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-05/ERP-vNext-git | feature/pvg/mod-0230-acl-neg-r4-g4-05 | C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg05 — PLANNED |
| NEG06 | C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-06/ERP-vNext-git | feature/pvg/mod-0230-acl-neg-r4-g4-06 | C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg06 — PLANNED |
| NEG07 | C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-07/ERP-vNext-git | feature/pvg/mod-0230-acl-neg-r4-g4-07 | C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg07 — PLANNED |
| NEG08 | C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-08/ERP-vNext-git | feature/pvg/mod-0230-acl-neg-r4-g4-08 | C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg08 — PLANNED |

Root/branch/G4 sekiz setup makbuzundan gelir. Tam sekiz-case CT input manifest/proof ve dated file-only output/ortam bağları aşağıdaki literal matristedir. Her case27163 tracked,27164 fiziksel(.git dahil),4681 dizin,546 etkin,67 declared direct ve21 ata olarak ölçülmüştür. Ayrı faz preflight'ları bundan sonra tekrar gereklidir. NEG02/04 attachment recovery, açıklanmayan managed process exit null ve gerçek Git switch0 ayrıdır. NEG02 attachment01a2319e-c221-7e61-87a6-9261035176b5/tool4008cf; create02 operationID bilinmiyor. NEG04 attachment01a231a3-eead-7c00-a017-7fd8f824bd58/toolfb952b, bilinen pending2e6ea614-4a8d-47c8-8c4d-dcc3a2a5f66d sonradan unavailable; completed operation sayılmaz. Özgün yanlış tool4008cf metni tarihsel içerikte kalır; doğru resolvedprovenance correction6889/48c094dd54dd6c103948834551423646b51036dd51a4a7fa4873cb313bdc57c3 ile ayrı bağlanır. Correction'daki eski07/08 presence false güncel hazırbulunuşluk değildir.

Tam literal ACL-NEG-R4-G4-EXECUTION-MATRIX-DRAFT-02.json;145182 bayt/SHA256a0c8a2b0041d2b7921a5ee4a4d10f2e100386f505f07c3b294d931f330f5f81d. Fence hariç son LF dahil exact byte karşılaştırması yapılır; reserialize edilmez.

```json
{
  "schema": "R4 G4 literal matrix metadata candidate02; incomplete controls; not dispatchable",
  "utc": "2026-12-01T14:41:44.190945+00:00",
  "requested_model_effort": "inherited",
  "actual_model_effort": "unknown",
  "state": "PLANNED",
  "work_package": "WP-0230-DL12-ACL-NEG-01-R4",
  "rework_of": "WP-0230-DL12-ACL-NEG-01-R3",
  "product_F": "c97efc9b3683f90dfa09650f9be875deb9b26cfc",
  "execution_G": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
  "G_tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
  "metadata_source_R": {
    "origin_commit": "9a37e6d71c2e008752ef7cdc419339b53f7ac95c",
    "scope": "Dated Root control snapshot; not a second normal source ref"
  },
  "queue_snapshot": {
    "path": "execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv",
    "bytes": 22259,
    "sha256": "139fa34017fd16b173a49abde7a2412998e10a834db42746eb6157fe63d41550",
    "task_count": 55,
    "row": "WP-0230-DL12-ACL-NEG-01-R4\tneden: kod — MOD-0230 AC45 dış normal listener hatasız targetCIM0 için aynıpoll tam kimlik ve kesintisiz retained providerPID korelasyonu; aynı sekiz RED/exact restore GREEN\tMOD-0230\tPLANNED\tPVG CT\tWP-0230-DL12-ACL-NEG-01,WP-0230-DL12-ACL-NEG-01-R1,WP-0230-DL12-ACL-NEG-01-R2,WP-0230-DL12-ACL-NEG-01-R3,WP-0230-DL12-PREP-WIN\t-\t2026-12-01\tdocs/records/audits/2026-12/pvg-acl-neg-r4-01/G4-PREPARATION-PLANNED-01.md\tdocs/records/decisions/2026-12/pvg-mod0230-acl-neg-r4-method-reassessment-01.md@75257ae503a60b39b3a19e2c8134a0fac192045f"
  },
  "case_count": 8,
  "case_order": "sequential one native writer",
  "cases": [
    {
      "case": "NEG01",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-01",
      "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
      "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
      "recorded_input_scope_utc": {
        "started": "2026-12-01T14:24:47.089383+00:00",
        "finished": "2026-12-01T14:26:05.571863+00:00"
      },
      "recorded_clean_git": {
        "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
        "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
        "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-01",
        "status": "",
        "ignored": "",
        "untracked": "",
        "unstaged": "",
        "staged": "",
        "index": {
          "entries": 27163,
          "stages_raw": {
            "bytes": 3881852,
            "sha256": "642295ca577ae8f8ac914db6260e2e67bd390345e578856aeac8112523996327"
          },
          "flags_raw": {
            "bytes": 2578028,
            "sha256": "8fcc6faac77c1e9dbe45704376b1586136992ee692a173be61a94040fbedb8b8"
          },
          "bypass_flags": []
        }
      },
      "setup_receipt": {
        "path": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\verification-raw\\pvg-pr460-main-merge-01\\GOVERNANCE-REVALIDATION-EXECUTION-01\\ACL-NEG-R4-G4-SCRATCH-01-SETUP.json",
        "bytes": 784,
        "sha256": "a8e731031d4f467a3d91c648dc204aa3643d8b1f077a42f82da1637be4272877",
        "original_historical_setup_content": {
          "utc": "2026-12-01T12:39:41.904039+00:00",
          "case": "NEG01",
          "managed_operation_id": "60a00103-9124-4096-86ed-6001e550b280",
          "managed_stage_from_tool": "completed",
          "managed_process_exit_exposed": false,
          "actual_tool_root": "C:\\Users\\epenc\\.codex\\worktrees\\pvg-acl-neg-r4-g4-01\\ERP-vNext-git",
          "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-01",
          "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
          "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
          "git_switch_actual_exit": 0,
          "git_stdout": "",
          "git_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r4-g4-01'\n",
          "clean_including_ignored": true,
          "status": "",
          "source_or_runtime_started": false,
          "old_failed_areas_touched": false,
          "commit_push_PR": false
        },
        "resolved_provenance": {
          "kind": "completed_operation",
          "managed_stage_from_tool": "completed",
          "managed_operation_id": "60a00103-9124-4096-86ed-6001e550b280",
          "correction_receipt": null,
          "managed_process_exit": null,
          "managed_process_exit_exposed": false,
          "git_switch_actual_exit": 0
        }
      },
      "tracked_files": 27163,
      "physical_files": 27164,
      "physical_directories": 4681,
      "recorded_full_RAW_map_equal_helper_except_git": true,
      "effective_input_count": 546,
      "declared_direct_count": 67,
      "reader_project_roots": [
        "services/Diten.Building.Blocks/Diten.BuildingBlocks.Security.Secrets/",
        "services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ModuleRegistration.Abstractions/",
        "services/Diten.PvgService/src/Diten.PvgService.Api/",
        "services/Diten.PvgService/src/Diten.PvgService.Application/",
        "services/Diten.PvgService/src/Diten.PvgService.Domain/",
        "services/Diten.PvgService/src/Diten.PvgService.Infrastructure/",
        "services/Diten.PvgService/src/Diten.PvgService.Persistence/",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/"
      ],
      "reader_ancestor_snapshot": [
        {
          "ordinal": 1,
          "directory": "C:/",
          "attributes": 22,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 2,
          "directory": "C:/Users",
          "attributes": 17,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 3,
          "directory": "C:/Users/epenc",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 4,
          "directory": "C:/Users/epenc/.codex",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 5,
          "directory": "C:/Users/epenc/.codex/worktrees",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 6,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 7,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01/ERP-vNext-git",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 8,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01/ERP-vNext-git/services",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 9,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01/ERP-vNext-git/services/Diten.Building.Blocks",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 10,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01/ERP-vNext-git/services/Diten.Building.Blocks/Diten.BuildingBlocks.Security.Secrets",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 11,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01/ERP-vNext-git/services/Diten.Building.Blocks/src",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 12,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01/ERP-vNext-git/services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ModuleRegistration.Abstractions",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 13,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01/ERP-vNext-git/services/Diten.PvgService",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 14,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01/ERP-vNext-git/services/Diten.PvgService/src",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 15,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Api",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 16,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Application",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 17,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Domain",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 18,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Infrastructure",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 19,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Persistence",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 20,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01/ERP-vNext-git/services/Diten.PvgService/tests",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 21,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-01/ERP-vNext-git/services/Diten.PvgService/tests/Diten.PvgService.Api.Tests",
          "attributes": 16,
          "present_named_build_metadata": []
        }
      ],
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg01",
      "private_output_observation": {
        "exists": false,
        "scope": "file-only planned path"
      },
      "argv_and_environment_status": "Planned contract from unchanged R3 arguments; fresh tool/cache/profile evidence pending",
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
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg01/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg01/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg01/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg01/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg01/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg01/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg01/empty-feed",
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg01/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg01/results/red/acl-neg01-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg01/results/red/acl-neg01-red.trx"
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg01/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg01/results/restore-green/acl-neg01-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg01/results/restore-green/acl-neg01-restore-green.trx"
        }
      },
      "fixture_count_expectation": "0",
      "Mongo_count_expectation": 0,
      "expected_named_target": "Diten.PvgService.Api.Tests.Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_launch_arguments_follow_the_host_platform_without_weakening_isolation",
      "expected_assertion": {
        "source_path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgPersistenceBoundaryScanTests.cs",
        "exact_LF": "        Assert.DoesNotContain(\"--nounixsocket\", windowsArguments);",
        "line_F": 207,
        "identity": "Windows flag absence assertion",
        "runtime_mutant_PDB_source_span": "REQUIRED: external actual execution/case binding measured before GO; runtime fields measured from each fresh build"
      }
    },
    {
      "case": "NEG02",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-02/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-02",
      "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
      "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
      "recorded_input_scope_utc": {
        "started": "2026-12-01T14:26:05.772292+00:00",
        "finished": "2026-12-01T14:26:46.920811+00:00"
      },
      "recorded_clean_git": {
        "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
        "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
        "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-02",
        "status": "",
        "ignored": "",
        "untracked": "",
        "unstaged": "",
        "staged": "",
        "index": {
          "entries": 27163,
          "stages_raw": {
            "bytes": 3881852,
            "sha256": "642295ca577ae8f8ac914db6260e2e67bd390345e578856aeac8112523996327"
          },
          "flags_raw": {
            "bytes": 2578028,
            "sha256": "8fcc6faac77c1e9dbe45704376b1586136992ee692a173be61a94040fbedb8b8"
          },
          "bypass_flags": []
        }
      },
      "setup_receipt": {
        "path": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\verification-raw\\pvg-pr460-main-merge-01\\GOVERNANCE-REVALIDATION-EXECUTION-01\\ACL-NEG-R4-G4-SCRATCH-02-SETUP.json",
        "bytes": 1005,
        "sha256": "4c10a24bfb5b9aeb959256923460ec469699f2c92ccba310f2dc6634ff35949d",
        "original_historical_setup_content": {
          "utc": "2026-12-01T12:45:08.818326+00:00",
          "case": "NEG02",
          "managed_operation_id": null,
          "managed_stage_from_tool": "registered attachment recovered; original operation result unavailable",
          "managed_attachment_id": "01a2319e-c221-7e61-87a6-9261035176b5",
          "managed_completion_evidence": "list_attachments tool 4008cf surrounding call; active attachment and exact root observed",
          "managed_process_exit_exposed": false,
          "actual_tool_root": "C:\\Users\\epenc\\.codex\\worktrees\\pvg-acl-neg-r4-g4-02\\ERP-vNext-git",
          "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-02",
          "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
          "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
          "git_switch_actual_exit": 0,
          "git_stdout": "",
          "git_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r4-g4-02'\n",
          "clean_including_ignored": true,
          "status": "",
          "source_or_runtime_started": false,
          "old_failed_areas_touched": false,
          "commit_push_PR": false
        },
        "resolved_provenance": {
          "kind": "attachment_recovery",
          "managed_stage_from_tool": "registered attachment recovered; original operation result unavailable",
          "managed_operation_id_in_original_setup": null,
          "managed_attachment_id": "01a2319e-c221-7e61-87a6-9261035176b5",
          "attachment_observation_tool": "4008cf",
          "known_pending_operation_id": null,
          "original_operation_status": "Original create02 operation ID unavailable",
          "original_reference_is_correct": true,
          "resolved_evidence": "Active attachment observed in tool4008cf. Original create02 operation ID unavailable. No duplicate creation.",
          "correction_receipt": {
            "path": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\verification-raw\\pvg-pr460-main-merge-01\\GOVERNANCE-REVALIDATION-EXECUTION-01\\ACL-NEG-R4-CURRENT-WORKTREE-PRESENCE-01.json",
            "bytes": 6889,
            "sha256": "48c094dd54dd6c103948834551423646b51036dd51a4a7fa4873cb313bdc57c3",
            "scope": "Historical NEG02/NEG04 recovery provenance only; not current root readiness",
            "receipt_recovery_correction": {
              "NEG02": "Active attachment observed in tool4008cf. Original create02 operation ID unavailable. No duplicate creation.",
              "NEG04": "Pending operation2e6ea614-4a8d-47c8-8c4d-dcc3a2a5f66d later status expired/unavailable; active attachment01a231a3-eead-7c00-a017-7fd8f824bd58 observed in toolfb952b, not4008cf. Setup02 generic provenance wording is corrected here; original preserved."
            }
          },
          "managed_process_exit": null,
          "managed_process_exit_exposed": false,
          "git_switch_actual_exit": 0
        }
      },
      "tracked_files": 27163,
      "physical_files": 27164,
      "physical_directories": 4681,
      "recorded_full_RAW_map_equal_helper_except_git": true,
      "effective_input_count": 546,
      "declared_direct_count": 67,
      "reader_project_roots": [
        "services/Diten.Building.Blocks/Diten.BuildingBlocks.Security.Secrets/",
        "services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ModuleRegistration.Abstractions/",
        "services/Diten.PvgService/src/Diten.PvgService.Api/",
        "services/Diten.PvgService/src/Diten.PvgService.Application/",
        "services/Diten.PvgService/src/Diten.PvgService.Domain/",
        "services/Diten.PvgService/src/Diten.PvgService.Infrastructure/",
        "services/Diten.PvgService/src/Diten.PvgService.Persistence/",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/"
      ],
      "reader_ancestor_snapshot": [
        {
          "ordinal": 1,
          "directory": "C:/",
          "attributes": 22,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 2,
          "directory": "C:/Users",
          "attributes": 17,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 3,
          "directory": "C:/Users/epenc",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 4,
          "directory": "C:/Users/epenc/.codex",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 5,
          "directory": "C:/Users/epenc/.codex/worktrees",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 6,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-02",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 7,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-02/ERP-vNext-git",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 8,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-02/ERP-vNext-git/services",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 9,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-02/ERP-vNext-git/services/Diten.Building.Blocks",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 10,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-02/ERP-vNext-git/services/Diten.Building.Blocks/Diten.BuildingBlocks.Security.Secrets",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 11,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-02/ERP-vNext-git/services/Diten.Building.Blocks/src",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 12,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-02/ERP-vNext-git/services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ModuleRegistration.Abstractions",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 13,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-02/ERP-vNext-git/services/Diten.PvgService",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 14,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-02/ERP-vNext-git/services/Diten.PvgService/src",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 15,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-02/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Api",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 16,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-02/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Application",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 17,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-02/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Domain",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 18,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-02/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Infrastructure",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 19,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-02/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Persistence",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 20,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-02/ERP-vNext-git/services/Diten.PvgService/tests",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 21,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-02/ERP-vNext-git/services/Diten.PvgService/tests/Diten.PvgService.Api.Tests",
          "attributes": 16,
          "present_named_build_metadata": []
        }
      ],
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg02",
      "private_output_observation": {
        "exists": false,
        "scope": "file-only planned path"
      },
      "argv_and_environment_status": "Planned contract from unchanged R3 arguments; fresh tool/cache/profile evidence pending",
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
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg02/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg02/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg02/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg02/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg02/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg02/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg02/empty-feed",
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg02/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg02/results/red/acl-neg02-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg02/results/red/acl-neg02-red.trx"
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg02/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg02/results/restore-green/acl-neg02-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg02/results/restore-green/acl-neg02-restore-green.trx"
        }
      },
      "fixture_count_expectation": "0",
      "Mongo_count_expectation": 0,
      "expected_named_target": "Diten.PvgService.Api.Tests.Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_launch_arguments_follow_the_host_platform_without_weakening_isolation",
      "expected_assertion": {
        "source_path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgPersistenceBoundaryScanTests.cs",
        "exact_LF": "        Assert.Contains(\"--nounixsocket\", unixArguments);",
        "line_F": 208,
        "identity": "Unix flag presence assertion on Windows argument constructor",
        "runtime_mutant_PDB_source_span": "REQUIRED: external actual execution/case binding measured before GO; runtime fields measured from each fresh build"
      }
    },
    {
      "case": "NEG03",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-03/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-03",
      "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
      "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
      "recorded_input_scope_utc": {
        "started": "2026-12-01T14:26:47.166212+00:00",
        "finished": "2026-12-01T14:27:28.335197+00:00"
      },
      "recorded_clean_git": {
        "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
        "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
        "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-03",
        "status": "",
        "ignored": "",
        "untracked": "",
        "unstaged": "",
        "staged": "",
        "index": {
          "entries": 27163,
          "stages_raw": {
            "bytes": 3881852,
            "sha256": "642295ca577ae8f8ac914db6260e2e67bd390345e578856aeac8112523996327"
          },
          "flags_raw": {
            "bytes": 2578028,
            "sha256": "8fcc6faac77c1e9dbe45704376b1586136992ee692a173be61a94040fbedb8b8"
          },
          "bypass_flags": []
        }
      },
      "setup_receipt": {
        "path": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\verification-raw\\pvg-pr460-main-merge-01\\GOVERNANCE-REVALIDATION-EXECUTION-01\\ACL-NEG-R4-G4-SCRATCH-03-SETUP.json",
        "bytes": 784,
        "sha256": "c60e882f811e3a5b91665c81af21beed1f2b3fc538518ac1262d53beb676ff3c",
        "original_historical_setup_content": {
          "utc": "2026-12-01T12:45:24.266358+00:00",
          "case": "NEG03",
          "managed_operation_id": "8effe2d0-c410-4653-bc2a-e5398b4e9939",
          "managed_stage_from_tool": "completed",
          "managed_process_exit_exposed": false,
          "actual_tool_root": "C:\\Users\\epenc\\.codex\\worktrees\\pvg-acl-neg-r4-g4-03\\ERP-vNext-git",
          "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-03",
          "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
          "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
          "git_switch_actual_exit": 0,
          "git_stdout": "",
          "git_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r4-g4-03'\n",
          "clean_including_ignored": true,
          "status": "",
          "source_or_runtime_started": false,
          "old_failed_areas_touched": false,
          "commit_push_PR": false
        },
        "resolved_provenance": {
          "kind": "completed_operation",
          "managed_stage_from_tool": "completed",
          "managed_operation_id": "8effe2d0-c410-4653-bc2a-e5398b4e9939",
          "correction_receipt": null,
          "managed_process_exit": null,
          "managed_process_exit_exposed": false,
          "git_switch_actual_exit": 0
        }
      },
      "tracked_files": 27163,
      "physical_files": 27164,
      "physical_directories": 4681,
      "recorded_full_RAW_map_equal_helper_except_git": true,
      "effective_input_count": 546,
      "declared_direct_count": 67,
      "reader_project_roots": [
        "services/Diten.Building.Blocks/Diten.BuildingBlocks.Security.Secrets/",
        "services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ModuleRegistration.Abstractions/",
        "services/Diten.PvgService/src/Diten.PvgService.Api/",
        "services/Diten.PvgService/src/Diten.PvgService.Application/",
        "services/Diten.PvgService/src/Diten.PvgService.Domain/",
        "services/Diten.PvgService/src/Diten.PvgService.Infrastructure/",
        "services/Diten.PvgService/src/Diten.PvgService.Persistence/",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/"
      ],
      "reader_ancestor_snapshot": [
        {
          "ordinal": 1,
          "directory": "C:/",
          "attributes": 22,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 2,
          "directory": "C:/Users",
          "attributes": 17,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 3,
          "directory": "C:/Users/epenc",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 4,
          "directory": "C:/Users/epenc/.codex",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 5,
          "directory": "C:/Users/epenc/.codex/worktrees",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 6,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-03",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 7,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-03/ERP-vNext-git",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 8,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-03/ERP-vNext-git/services",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 9,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-03/ERP-vNext-git/services/Diten.Building.Blocks",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 10,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-03/ERP-vNext-git/services/Diten.Building.Blocks/Diten.BuildingBlocks.Security.Secrets",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 11,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-03/ERP-vNext-git/services/Diten.Building.Blocks/src",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 12,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-03/ERP-vNext-git/services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ModuleRegistration.Abstractions",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 13,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-03/ERP-vNext-git/services/Diten.PvgService",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 14,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-03/ERP-vNext-git/services/Diten.PvgService/src",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 15,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-03/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Api",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 16,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-03/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Application",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 17,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-03/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Domain",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 18,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-03/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Infrastructure",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 19,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-03/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Persistence",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 20,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-03/ERP-vNext-git/services/Diten.PvgService/tests",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 21,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-03/ERP-vNext-git/services/Diten.PvgService/tests/Diten.PvgService.Api.Tests",
          "attributes": 16,
          "present_named_build_metadata": []
        }
      ],
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg03",
      "private_output_observation": {
        "exists": false,
        "scope": "file-only planned path"
      },
      "argv_and_environment_status": "Planned contract from unchanged R3 arguments; fresh tool/cache/profile evidence pending",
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
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg03/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg03/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg03/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg03/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg03/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg03/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg03/empty-feed",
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg03/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg03/results/red/acl-neg03-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg03/results/red/acl-neg03-red.trx"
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg03/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg03/results/restore-green/acl-neg03-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg03/results/restore-green/acl-neg03-restore-green.trx"
        }
      },
      "fixture_count_expectation": "0",
      "Mongo_count_expectation": 0,
      "expected_named_target": "Diten.PvgService.Api.Tests.Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_test_harness_refuses_port_27017_and_fails_without_mongod",
      "expected_assertion": {
        "source_path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgPersistenceBoundaryScanTests.cs",
        "exact_LF": "        Assert.Throws<InvalidOperationException>(() => PvgMongoTestHarness.ResolveBinary(\"mongod\", _ => true));",
        "line_F": 243,
        "identity": "first relative-path Throws refusal assertion",
        "runtime_mutant_PDB_source_span": "REQUIRED: external actual execution/case binding measured before GO; runtime fields measured from each fresh build"
      }
    },
    {
      "case": "NEG04",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-04/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-04",
      "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
      "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
      "recorded_input_scope_utc": {
        "started": "2026-12-01T14:27:28.580387+00:00",
        "finished": "2026-12-01T14:28:30.340714+00:00"
      },
      "recorded_clean_git": {
        "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
        "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
        "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-04",
        "status": "",
        "ignored": "",
        "untracked": "",
        "unstaged": "",
        "staged": "",
        "index": {
          "entries": 27163,
          "stages_raw": {
            "bytes": 3881852,
            "sha256": "642295ca577ae8f8ac914db6260e2e67bd390345e578856aeac8112523996327"
          },
          "flags_raw": {
            "bytes": 2578028,
            "sha256": "8fcc6faac77c1e9dbe45704376b1586136992ee692a173be61a94040fbedb8b8"
          },
          "bypass_flags": []
        }
      },
      "setup_receipt": {
        "path": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\verification-raw\\pvg-pr460-main-merge-01\\GOVERNANCE-REVALIDATION-EXECUTION-01\\ACL-NEG-R4-G4-SCRATCH-04-SETUP.json",
        "bytes": 1005,
        "sha256": "478a874d1d062e48afbedb4808099dc1a58d632dabd28c24f8ee2026c8f49108",
        "original_historical_setup_content": {
          "utc": "2026-12-01T14:04:31.217518+00:00",
          "case": "NEG04",
          "managed_operation_id": null,
          "managed_stage_from_tool": "registered attachment recovered; original operation result unavailable",
          "managed_attachment_id": "01a231a3-eead-7c00-a017-7fd8f824bd58",
          "managed_completion_evidence": "list_attachments tool 4008cf surrounding call; active attachment and exact root observed",
          "managed_process_exit_exposed": false,
          "actual_tool_root": "C:\\Users\\epenc\\.codex\\worktrees\\pvg-acl-neg-r4-g4-04\\ERP-vNext-git",
          "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-04",
          "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
          "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
          "git_switch_actual_exit": 0,
          "git_stdout": "",
          "git_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r4-g4-04'\n",
          "clean_including_ignored": true,
          "status": "",
          "source_or_runtime_started": false,
          "old_failed_areas_touched": false,
          "commit_push_PR": false
        },
        "resolved_provenance": {
          "kind": "attachment_recovery",
          "managed_stage_from_tool": "registered attachment recovered; original operation result unavailable",
          "managed_operation_id_in_original_setup": null,
          "managed_attachment_id": "01a231a3-eead-7c00-a017-7fd8f824bd58",
          "attachment_observation_tool": "fb952b",
          "known_pending_operation_id": "2e6ea614-4a8d-47c8-8c4d-dcc3a2a5f66d",
          "original_operation_status": "Known pending operation later status expired/unavailable",
          "original_reference_is_correct": false,
          "resolved_evidence": "Pending operation2e6ea614-4a8d-47c8-8c4d-dcc3a2a5f66d later status expired/unavailable; active attachment01a231a3-eead-7c00-a017-7fd8f824bd58 observed in toolfb952b, not4008cf. Setup02 generic provenance wording is corrected here; original preserved.",
          "correction_receipt": {
            "path": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\verification-raw\\pvg-pr460-main-merge-01\\GOVERNANCE-REVALIDATION-EXECUTION-01\\ACL-NEG-R4-CURRENT-WORKTREE-PRESENCE-01.json",
            "bytes": 6889,
            "sha256": "48c094dd54dd6c103948834551423646b51036dd51a4a7fa4873cb313bdc57c3",
            "scope": "Historical NEG02/NEG04 recovery provenance only; not current root readiness",
            "receipt_recovery_correction": {
              "NEG02": "Active attachment observed in tool4008cf. Original create02 operation ID unavailable. No duplicate creation.",
              "NEG04": "Pending operation2e6ea614-4a8d-47c8-8c4d-dcc3a2a5f66d later status expired/unavailable; active attachment01a231a3-eead-7c00-a017-7fd8f824bd58 observed in toolfb952b, not4008cf. Setup02 generic provenance wording is corrected here; original preserved."
            }
          },
          "managed_process_exit": null,
          "managed_process_exit_exposed": false,
          "git_switch_actual_exit": 0
        }
      },
      "tracked_files": 27163,
      "physical_files": 27164,
      "physical_directories": 4681,
      "recorded_full_RAW_map_equal_helper_except_git": true,
      "effective_input_count": 546,
      "declared_direct_count": 67,
      "reader_project_roots": [
        "services/Diten.Building.Blocks/Diten.BuildingBlocks.Security.Secrets/",
        "services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ModuleRegistration.Abstractions/",
        "services/Diten.PvgService/src/Diten.PvgService.Api/",
        "services/Diten.PvgService/src/Diten.PvgService.Application/",
        "services/Diten.PvgService/src/Diten.PvgService.Domain/",
        "services/Diten.PvgService/src/Diten.PvgService.Infrastructure/",
        "services/Diten.PvgService/src/Diten.PvgService.Persistence/",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/"
      ],
      "reader_ancestor_snapshot": [
        {
          "ordinal": 1,
          "directory": "C:/",
          "attributes": 22,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 2,
          "directory": "C:/Users",
          "attributes": 17,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 3,
          "directory": "C:/Users/epenc",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 4,
          "directory": "C:/Users/epenc/.codex",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 5,
          "directory": "C:/Users/epenc/.codex/worktrees",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 6,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-04",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 7,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-04/ERP-vNext-git",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 8,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-04/ERP-vNext-git/services",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 9,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-04/ERP-vNext-git/services/Diten.Building.Blocks",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 10,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-04/ERP-vNext-git/services/Diten.Building.Blocks/Diten.BuildingBlocks.Security.Secrets",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 11,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-04/ERP-vNext-git/services/Diten.Building.Blocks/src",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 12,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-04/ERP-vNext-git/services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ModuleRegistration.Abstractions",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 13,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-04/ERP-vNext-git/services/Diten.PvgService",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 14,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-04/ERP-vNext-git/services/Diten.PvgService/src",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 15,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-04/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Api",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 16,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-04/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Application",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 17,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-04/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Domain",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 18,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-04/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Infrastructure",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 19,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-04/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Persistence",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 20,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-04/ERP-vNext-git/services/Diten.PvgService/tests",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 21,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-04/ERP-vNext-git/services/Diten.PvgService/tests/Diten.PvgService.Api.Tests",
          "attributes": 16,
          "present_named_build_metadata": []
        }
      ],
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg04",
      "private_output_observation": {
        "exists": false,
        "scope": "file-only planned path"
      },
      "argv_and_environment_status": "Planned contract from unchanged R3 arguments; fresh tool/cache/profile evidence pending",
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
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg04/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg04/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg04/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg04/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg04/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg04/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg04/empty-feed",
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg04/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg04/results/red/acl-neg04-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg04/results/red/acl-neg04-red.trx"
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg04/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg04/results/restore-green/acl-neg04-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg04/results/restore-green/acl-neg04-restore-green.trx"
        }
      },
      "fixture_count_expectation": "0",
      "Mongo_count_expectation": 0,
      "expected_named_target": "Diten.PvgService.Api.Tests.Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_test_harness_refuses_port_27017_and_fails_without_mongod",
      "expected_assertion": {
        "source_path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgPersistenceBoundaryScanTests.cs",
        "exact_LF": "        Assert.Throws<InvalidOperationException>(() => PvgMongoTestHarness.ResolveAddressPort(\"mongodb://127.0.0.1:27017\"));",
        "line_F": 233,
        "identity": "first explicit27017 Throws refusal assertion",
        "runtime_mutant_PDB_source_span": "REQUIRED: external actual execution/case binding measured before GO; runtime fields measured from each fresh build"
      }
    },
    {
      "case": "NEG05",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-05/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-05",
      "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
      "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
      "recorded_input_scope_utc": {
        "started": "2026-12-01T14:28:30.784194+00:00",
        "finished": "2026-12-01T14:30:04.582091+00:00"
      },
      "recorded_clean_git": {
        "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
        "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
        "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-05",
        "status": "",
        "ignored": "",
        "untracked": "",
        "unstaged": "",
        "staged": "",
        "index": {
          "entries": 27163,
          "stages_raw": {
            "bytes": 3881852,
            "sha256": "642295ca577ae8f8ac914db6260e2e67bd390345e578856aeac8112523996327"
          },
          "flags_raw": {
            "bytes": 2578028,
            "sha256": "8fcc6faac77c1e9dbe45704376b1586136992ee692a173be61a94040fbedb8b8"
          },
          "bypass_flags": []
        }
      },
      "setup_receipt": {
        "path": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\verification-raw\\pvg-pr460-main-merge-01\\GOVERNANCE-REVALIDATION-EXECUTION-01\\ACL-NEG-R4-G4-SCRATCH-05-SETUP.json",
        "bytes": 784,
        "sha256": "ca58b557321d51a0dee6cfdb19c3c71cb8786115c18d1bbb834fe5042260d02a",
        "original_historical_setup_content": {
          "utc": "2026-12-01T14:05:48.310704+00:00",
          "case": "NEG05",
          "managed_operation_id": "06058866-ff7f-4480-9541-e6f481e897ea",
          "managed_stage_from_tool": "completed",
          "managed_process_exit_exposed": false,
          "actual_tool_root": "C:\\Users\\epenc\\.codex\\worktrees\\pvg-acl-neg-r4-g4-05\\ERP-vNext-git",
          "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-05",
          "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
          "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
          "git_switch_actual_exit": 0,
          "git_stdout": "",
          "git_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r4-g4-05'\n",
          "clean_including_ignored": true,
          "status": "",
          "source_or_runtime_started": false,
          "old_failed_areas_touched": false,
          "commit_push_PR": false
        },
        "resolved_provenance": {
          "kind": "completed_operation",
          "managed_stage_from_tool": "completed",
          "managed_operation_id": "06058866-ff7f-4480-9541-e6f481e897ea",
          "correction_receipt": null,
          "managed_process_exit": null,
          "managed_process_exit_exposed": false,
          "git_switch_actual_exit": 0
        }
      },
      "tracked_files": 27163,
      "physical_files": 27164,
      "physical_directories": 4681,
      "recorded_full_RAW_map_equal_helper_except_git": true,
      "effective_input_count": 546,
      "declared_direct_count": 67,
      "reader_project_roots": [
        "services/Diten.Building.Blocks/Diten.BuildingBlocks.Security.Secrets/",
        "services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ModuleRegistration.Abstractions/",
        "services/Diten.PvgService/src/Diten.PvgService.Api/",
        "services/Diten.PvgService/src/Diten.PvgService.Application/",
        "services/Diten.PvgService/src/Diten.PvgService.Domain/",
        "services/Diten.PvgService/src/Diten.PvgService.Infrastructure/",
        "services/Diten.PvgService/src/Diten.PvgService.Persistence/",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/"
      ],
      "reader_ancestor_snapshot": [
        {
          "ordinal": 1,
          "directory": "C:/",
          "attributes": 22,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 2,
          "directory": "C:/Users",
          "attributes": 17,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 3,
          "directory": "C:/Users/epenc",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 4,
          "directory": "C:/Users/epenc/.codex",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 5,
          "directory": "C:/Users/epenc/.codex/worktrees",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 6,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-05",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 7,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-05/ERP-vNext-git",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 8,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-05/ERP-vNext-git/services",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 9,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-05/ERP-vNext-git/services/Diten.Building.Blocks",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 10,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-05/ERP-vNext-git/services/Diten.Building.Blocks/Diten.BuildingBlocks.Security.Secrets",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 11,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-05/ERP-vNext-git/services/Diten.Building.Blocks/src",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 12,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-05/ERP-vNext-git/services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ModuleRegistration.Abstractions",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 13,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-05/ERP-vNext-git/services/Diten.PvgService",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 14,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-05/ERP-vNext-git/services/Diten.PvgService/src",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 15,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-05/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Api",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 16,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-05/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Application",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 17,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-05/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Domain",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 18,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-05/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Infrastructure",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 19,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-05/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Persistence",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 20,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-05/ERP-vNext-git/services/Diten.PvgService/tests",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 21,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-05/ERP-vNext-git/services/Diten.PvgService/tests/Diten.PvgService.Api.Tests",
          "attributes": 16,
          "present_named_build_metadata": []
        }
      ],
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg05",
      "private_output_observation": {
        "exists": false,
        "scope": "file-only planned path"
      },
      "argv_and_environment_status": "Planned contract from unchanged R3 arguments; fresh tool/cache/profile evidence pending",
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
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg05/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg05/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg05/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg05/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg05/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg05/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg05/empty-feed",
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg05/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg05/results/red/acl-neg05-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg05/results/red/acl-neg05-red.trx"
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg05/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg05/results/restore-green/acl-neg05-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg05/results/restore-green/acl-neg05-restore-green.trx"
        }
      },
      "fixture_count_expectation": "actual own fixture positive create/delete/finalAbsent",
      "Mongo_count_expectation": 0,
      "expected_named_target": "Diten.PvgService.Api.Tests.PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory",
      "expected_assertion": {
        "source_path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs",
        "exact_LF": "                    Assert.Throws<UnauthorizedAccessException>(() => Directory.EnumerateFileSystemEntries(locked).ToArray());",
        "line_F": 1900,
        "identity": "real directory denial prerequisite fails because deny not applied",
        "runtime_mutant_PDB_source_span": "REQUIRED: external actual execution/case binding measured before GO; runtime fields measured from each fresh build"
      }
    },
    {
      "case": "NEG06",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-06/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-06",
      "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
      "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
      "recorded_input_scope_utc": {
        "started": "2026-12-01T14:30:05.023340+00:00",
        "finished": "2026-12-01T14:31:20.137047+00:00"
      },
      "recorded_clean_git": {
        "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
        "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
        "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-06",
        "status": "",
        "ignored": "",
        "untracked": "",
        "unstaged": "",
        "staged": "",
        "index": {
          "entries": 27163,
          "stages_raw": {
            "bytes": 3881852,
            "sha256": "642295ca577ae8f8ac914db6260e2e67bd390345e578856aeac8112523996327"
          },
          "flags_raw": {
            "bytes": 2578028,
            "sha256": "8fcc6faac77c1e9dbe45704376b1586136992ee692a173be61a94040fbedb8b8"
          },
          "bypass_flags": []
        }
      },
      "setup_receipt": {
        "path": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\verification-raw\\pvg-pr460-main-merge-01\\GOVERNANCE-REVALIDATION-EXECUTION-01\\ACL-NEG-R4-G4-SCRATCH-06-SETUP.json",
        "bytes": 784,
        "sha256": "2fb6b3a10197c9651ecbb593acecea313a0f5532abe343aef58f4c0faadb11c9",
        "original_historical_setup_content": {
          "utc": "2026-12-01T14:06:53.697460+00:00",
          "case": "NEG06",
          "managed_operation_id": "2acbcef5-d680-436c-be89-456d29bee47b",
          "managed_stage_from_tool": "completed",
          "managed_process_exit_exposed": false,
          "actual_tool_root": "C:\\Users\\epenc\\.codex\\worktrees\\pvg-acl-neg-r4-g4-06\\ERP-vNext-git",
          "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-06",
          "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
          "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
          "git_switch_actual_exit": 0,
          "git_stdout": "",
          "git_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r4-g4-06'\n",
          "clean_including_ignored": true,
          "status": "",
          "source_or_runtime_started": false,
          "old_failed_areas_touched": false,
          "commit_push_PR": false
        },
        "resolved_provenance": {
          "kind": "completed_operation",
          "managed_stage_from_tool": "completed",
          "managed_operation_id": "2acbcef5-d680-436c-be89-456d29bee47b",
          "correction_receipt": null,
          "managed_process_exit": null,
          "managed_process_exit_exposed": false,
          "git_switch_actual_exit": 0
        }
      },
      "tracked_files": 27163,
      "physical_files": 27164,
      "physical_directories": 4681,
      "recorded_full_RAW_map_equal_helper_except_git": true,
      "effective_input_count": 546,
      "declared_direct_count": 67,
      "reader_project_roots": [
        "services/Diten.Building.Blocks/Diten.BuildingBlocks.Security.Secrets/",
        "services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ModuleRegistration.Abstractions/",
        "services/Diten.PvgService/src/Diten.PvgService.Api/",
        "services/Diten.PvgService/src/Diten.PvgService.Application/",
        "services/Diten.PvgService/src/Diten.PvgService.Domain/",
        "services/Diten.PvgService/src/Diten.PvgService.Infrastructure/",
        "services/Diten.PvgService/src/Diten.PvgService.Persistence/",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/"
      ],
      "reader_ancestor_snapshot": [
        {
          "ordinal": 1,
          "directory": "C:/",
          "attributes": 22,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 2,
          "directory": "C:/Users",
          "attributes": 17,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 3,
          "directory": "C:/Users/epenc",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 4,
          "directory": "C:/Users/epenc/.codex",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 5,
          "directory": "C:/Users/epenc/.codex/worktrees",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 6,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-06",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 7,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-06/ERP-vNext-git",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 8,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-06/ERP-vNext-git/services",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 9,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-06/ERP-vNext-git/services/Diten.Building.Blocks",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 10,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-06/ERP-vNext-git/services/Diten.Building.Blocks/Diten.BuildingBlocks.Security.Secrets",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 11,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-06/ERP-vNext-git/services/Diten.Building.Blocks/src",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 12,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-06/ERP-vNext-git/services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ModuleRegistration.Abstractions",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 13,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-06/ERP-vNext-git/services/Diten.PvgService",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 14,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-06/ERP-vNext-git/services/Diten.PvgService/src",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 15,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-06/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Api",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 16,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-06/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Application",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 17,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-06/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Domain",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 18,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-06/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Infrastructure",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 19,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-06/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Persistence",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 20,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-06/ERP-vNext-git/services/Diten.PvgService/tests",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 21,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-06/ERP-vNext-git/services/Diten.PvgService/tests/Diten.PvgService.Api.Tests",
          "attributes": 16,
          "present_named_build_metadata": []
        }
      ],
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg06",
      "private_output_observation": {
        "exists": false,
        "scope": "file-only planned path"
      },
      "argv_and_environment_status": "Planned contract from unchanged R3 arguments; fresh tool/cache/profile evidence pending",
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
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg06/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg06/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg06/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg06/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg06/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg06/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg06/empty-feed",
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg06/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg06/results/red/acl-neg06-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg06/results/red/acl-neg06-red.trx"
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg06/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg06/results/restore-green/acl-neg06-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg06/results/restore-green/acl-neg06-restore-green.trx"
        }
      },
      "fixture_count_expectation": "actual own fixture positive create/delete/finalAbsent",
      "Mongo_count_expectation": 0,
      "expected_named_target": "Diten.PvgService.Api.Tests.PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory",
      "expected_assertion": {
        "source_path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs",
        "exact_LF": "                    var denied = Assert.Throws<UnauthorizedAccessException>(() => PvgConfigurationScanner.Scan(fixture.Root));",
        "line_F": 1901,
        "identity": "exact scanner denial assertion after genuine directory denial",
        "runtime_mutant_PDB_source_span": "REQUIRED: external actual execution/case binding measured before GO; runtime fields measured from each fresh build"
      }
    },
    {
      "case": "NEG07",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-07/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-07",
      "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
      "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
      "recorded_input_scope_utc": {
        "started": "2026-12-01T14:31:20.593506+00:00",
        "finished": "2026-12-01T14:32:27.763174+00:00"
      },
      "recorded_clean_git": {
        "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
        "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
        "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-07",
        "status": "",
        "ignored": "",
        "untracked": "",
        "unstaged": "",
        "staged": "",
        "index": {
          "entries": 27163,
          "stages_raw": {
            "bytes": 3881852,
            "sha256": "642295ca577ae8f8ac914db6260e2e67bd390345e578856aeac8112523996327"
          },
          "flags_raw": {
            "bytes": 2578028,
            "sha256": "8fcc6faac77c1e9dbe45704376b1586136992ee692a173be61a94040fbedb8b8"
          },
          "bypass_flags": []
        }
      },
      "setup_receipt": {
        "path": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\verification-raw\\pvg-pr460-main-merge-01\\GOVERNANCE-REVALIDATION-EXECUTION-01\\ACL-NEG-R4-G4-SCRATCH-07-SETUP.json",
        "bytes": 784,
        "sha256": "10bcaa9150115c7fbcc6f977c7e98f340415d35ab5c9a917e0e71760154ddddc",
        "original_historical_setup_content": {
          "utc": "2026-12-01T14:08:11.299034+00:00",
          "case": "NEG07",
          "managed_operation_id": "5c0afed4-0fb9-48f2-aea3-2f6f1515b330",
          "managed_stage_from_tool": "completed",
          "managed_process_exit_exposed": false,
          "actual_tool_root": "C:\\Users\\epenc\\.codex\\worktrees\\pvg-acl-neg-r4-g4-07\\ERP-vNext-git",
          "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-07",
          "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
          "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
          "git_switch_actual_exit": 0,
          "git_stdout": "",
          "git_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r4-g4-07'\n",
          "clean_including_ignored": true,
          "status": "",
          "source_or_runtime_started": false,
          "old_failed_areas_touched": false,
          "commit_push_PR": false
        },
        "resolved_provenance": {
          "kind": "completed_operation",
          "managed_stage_from_tool": "completed",
          "managed_operation_id": "5c0afed4-0fb9-48f2-aea3-2f6f1515b330",
          "correction_receipt": null,
          "managed_process_exit": null,
          "managed_process_exit_exposed": false,
          "git_switch_actual_exit": 0
        }
      },
      "tracked_files": 27163,
      "physical_files": 27164,
      "physical_directories": 4681,
      "recorded_full_RAW_map_equal_helper_except_git": true,
      "effective_input_count": 546,
      "declared_direct_count": 67,
      "reader_project_roots": [
        "services/Diten.Building.Blocks/Diten.BuildingBlocks.Security.Secrets/",
        "services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ModuleRegistration.Abstractions/",
        "services/Diten.PvgService/src/Diten.PvgService.Api/",
        "services/Diten.PvgService/src/Diten.PvgService.Application/",
        "services/Diten.PvgService/src/Diten.PvgService.Domain/",
        "services/Diten.PvgService/src/Diten.PvgService.Infrastructure/",
        "services/Diten.PvgService/src/Diten.PvgService.Persistence/",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/"
      ],
      "reader_ancestor_snapshot": [
        {
          "ordinal": 1,
          "directory": "C:/",
          "attributes": 22,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 2,
          "directory": "C:/Users",
          "attributes": 17,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 3,
          "directory": "C:/Users/epenc",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 4,
          "directory": "C:/Users/epenc/.codex",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 5,
          "directory": "C:/Users/epenc/.codex/worktrees",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 6,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-07",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 7,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-07/ERP-vNext-git",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 8,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-07/ERP-vNext-git/services",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 9,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-07/ERP-vNext-git/services/Diten.Building.Blocks",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 10,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-07/ERP-vNext-git/services/Diten.Building.Blocks/Diten.BuildingBlocks.Security.Secrets",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 11,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-07/ERP-vNext-git/services/Diten.Building.Blocks/src",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 12,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-07/ERP-vNext-git/services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ModuleRegistration.Abstractions",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 13,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-07/ERP-vNext-git/services/Diten.PvgService",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 14,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-07/ERP-vNext-git/services/Diten.PvgService/src",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 15,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-07/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Api",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 16,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-07/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Application",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 17,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-07/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Domain",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 18,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-07/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Infrastructure",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 19,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-07/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Persistence",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 20,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-07/ERP-vNext-git/services/Diten.PvgService/tests",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 21,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-07/ERP-vNext-git/services/Diten.PvgService/tests/Diten.PvgService.Api.Tests",
          "attributes": 16,
          "present_named_build_metadata": []
        }
      ],
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg07",
      "private_output_observation": {
        "exists": false,
        "scope": "file-only planned path"
      },
      "argv_and_environment_status": "Planned contract from unchanged R3 arguments; fresh tool/cache/profile evidence pending",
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
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg07/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg07/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg07/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg07/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg07/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg07/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg07/empty-feed",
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg07/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg07/results/red/acl-neg07-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg07/results/red/acl-neg07-red.trx"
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg07/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg07/results/restore-green/acl-neg07-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg07/results/restore-green/acl-neg07-restore-green.trx"
        }
      },
      "fixture_count_expectation": "actual own fixture positive create/delete/finalAbsent",
      "Mongo_count_expectation": 0,
      "expected_named_target": "Diten.PvgService.Api.Tests.PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory",
      "expected_assertion": {
        "source_path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs",
        "exact_LF": "                                Assert.Equal(beforeAcl, afterAcl);",
        "line_F": 2007,
        "identity": "same physical full ordered RawAcl byte equality on actual pair",
        "runtime_mutant_PDB_source_span": "REQUIRED: external actual execution/case binding measured before GO; runtime fields measured from each fresh build"
      }
    },
    {
      "case": "NEG08",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-08/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-08",
      "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
      "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
      "recorded_input_scope_utc": {
        "started": "2026-12-01T14:32:27.983848+00:00",
        "finished": "2026-12-01T14:33:08.533822+00:00"
      },
      "recorded_clean_git": {
        "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
        "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
        "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-08",
        "status": "",
        "ignored": "",
        "untracked": "",
        "unstaged": "",
        "staged": "",
        "index": {
          "entries": 27163,
          "stages_raw": {
            "bytes": 3881852,
            "sha256": "642295ca577ae8f8ac914db6260e2e67bd390345e578856aeac8112523996327"
          },
          "flags_raw": {
            "bytes": 2578028,
            "sha256": "8fcc6faac77c1e9dbe45704376b1586136992ee692a173be61a94040fbedb8b8"
          },
          "bypass_flags": []
        }
      },
      "setup_receipt": {
        "path": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\verification-raw\\pvg-pr460-main-merge-01\\GOVERNANCE-REVALIDATION-EXECUTION-01\\ACL-NEG-R4-G4-SCRATCH-08-SETUP.json",
        "bytes": 784,
        "sha256": "7fb2e3f3a31072f3f67a6bf5b9f51f5748877e2fa67d9dbf7300713c110c743f",
        "original_historical_setup_content": {
          "utc": "2026-12-01T14:10:03.278903+00:00",
          "case": "NEG08",
          "managed_operation_id": "6ac05a28-a571-4541-ad10-d45451f5b5de",
          "managed_stage_from_tool": "completed",
          "managed_process_exit_exposed": false,
          "actual_tool_root": "C:\\Users\\epenc\\.codex\\worktrees\\pvg-acl-neg-r4-g4-08\\ERP-vNext-git",
          "branch": "feature/pvg/mod-0230-acl-neg-r4-g4-08",
          "HEAD": "b50d3822bd747ba4e05deb93fd0aac71328e9547",
          "tree": "e9c06a07ee36d1b7509afcc3d392fb90a4bbda09",
          "git_switch_actual_exit": 0,
          "git_stdout": "",
          "git_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r4-g4-08'\n",
          "clean_including_ignored": true,
          "status": "",
          "source_or_runtime_started": false,
          "old_failed_areas_touched": false,
          "commit_push_PR": false
        },
        "resolved_provenance": {
          "kind": "completed_operation",
          "managed_stage_from_tool": "completed",
          "managed_operation_id": "6ac05a28-a571-4541-ad10-d45451f5b5de",
          "correction_receipt": null,
          "managed_process_exit": null,
          "managed_process_exit_exposed": false,
          "git_switch_actual_exit": 0
        }
      },
      "tracked_files": 27163,
      "physical_files": 27164,
      "physical_directories": 4681,
      "recorded_full_RAW_map_equal_helper_except_git": true,
      "effective_input_count": 546,
      "declared_direct_count": 67,
      "reader_project_roots": [
        "services/Diten.Building.Blocks/Diten.BuildingBlocks.Security.Secrets/",
        "services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ModuleRegistration.Abstractions/",
        "services/Diten.PvgService/src/Diten.PvgService.Api/",
        "services/Diten.PvgService/src/Diten.PvgService.Application/",
        "services/Diten.PvgService/src/Diten.PvgService.Domain/",
        "services/Diten.PvgService/src/Diten.PvgService.Infrastructure/",
        "services/Diten.PvgService/src/Diten.PvgService.Persistence/",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/"
      ],
      "reader_ancestor_snapshot": [
        {
          "ordinal": 1,
          "directory": "C:/",
          "attributes": 22,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 2,
          "directory": "C:/Users",
          "attributes": 17,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 3,
          "directory": "C:/Users/epenc",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 4,
          "directory": "C:/Users/epenc/.codex",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 5,
          "directory": "C:/Users/epenc/.codex/worktrees",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 6,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-08",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 7,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-08/ERP-vNext-git",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 8,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-08/ERP-vNext-git/services",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 9,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-08/ERP-vNext-git/services/Diten.Building.Blocks",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 10,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-08/ERP-vNext-git/services/Diten.Building.Blocks/Diten.BuildingBlocks.Security.Secrets",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 11,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-08/ERP-vNext-git/services/Diten.Building.Blocks/src",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 12,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-08/ERP-vNext-git/services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ModuleRegistration.Abstractions",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 13,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-08/ERP-vNext-git/services/Diten.PvgService",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 14,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-08/ERP-vNext-git/services/Diten.PvgService/src",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 15,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-08/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Api",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 16,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-08/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Application",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 17,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-08/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Domain",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 18,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-08/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Infrastructure",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 19,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-08/ERP-vNext-git/services/Diten.PvgService/src/Diten.PvgService.Persistence",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 20,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-08/ERP-vNext-git/services/Diten.PvgService/tests",
          "attributes": 16,
          "present_named_build_metadata": []
        },
        {
          "ordinal": 21,
          "directory": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r4-g4-08/ERP-vNext-git/services/Diten.PvgService/tests/Diten.PvgService.Api.Tests",
          "attributes": 16,
          "present_named_build_metadata": []
        }
      ],
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg08",
      "private_output_observation": {
        "exists": false,
        "scope": "file-only planned path"
      },
      "argv_and_environment_status": "Planned contract from unchanged R3 arguments; fresh tool/cache/profile evidence pending",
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
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg08/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg08/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg08/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg08/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg08/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg08/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg08/empty-feed",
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg08/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg08/results/red/acl-neg08-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg08/results/red/acl-neg08-red.trx"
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
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg08/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg08/results/restore-green/acl-neg08-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4/neg08/results/restore-green/acl-neg08-restore-green.trx"
        }
      },
      "fixture_count_expectation": "actual own fixture positive create/delete/finalAbsent",
      "Mongo_count_expectation": 0,
      "expected_named_target": "Diten.PvgService.Api.Tests.PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory",
      "expected_assertion": {
        "source_path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs",
        "exact_LF": "                            Assert.True(\n                                (before.ControlFlags & ~autoInherited) == (after.ControlFlags & ~autoInherited) &&\n                                (!before.ControlFlags.HasFlag(autoInherited) || after.ControlFlags.HasFlag(autoInherited)),\n                                \"PVG_ACL_CONTROL_FLAGS_DIRECTION\");",
        "line_F": 2010,
        "identity": "same physical ControlFlags TrueException/marker on real pair",
        "runtime_mutant_PDB_source_span": "REQUIRED: external actual execution/case binding measured before GO; runtime fields measured from each fresh build"
      }
    }
  ],
  "input_measurement": {
    "manifest": {
      "bytes": 48330155,
      "sha256": "5f52f0edfc5623f708bbc0380eb00f7f03f759723b196f1347bb3ab2f3b9efea"
    },
    "proof": {
      "bytes": 8486,
      "sha256": "5e516b948f97ae4a11fa7e70f398502fbe1412a8990b108b8e9db7b0921caf73"
    },
    "outer_result": {
      "bytes": 7286,
      "sha256": "9a02fcea82d54b13e83662d28b3b0d906f220d24126541a9caf3ed3214999d5d"
    },
    "independent_result_review": {
      "report": {
        "bytes": 5445,
        "sha256": "3e1675a87babda2d314a6e4199258fc9c40502bba6b8af2b456ab3bb7c9a476d"
      },
      "proof": {
        "bytes": 41917,
        "sha256": "25f399138ceb0abcae28656025664a58e3393fbaf28705394bc86f4e883a97ee"
      },
      "Root_adoption": "Root explicitly reported full UYGUN0/0/0 adoption; no independent verdict is issued by this builder"
    }
  },
  "root_control_only_dated_helper_manifest": {
    "bytes": 17503830,
    "sha256": "e2b268040e29abccc6dd997d416691a7cbf01dacfd133db836805844ad0a9daa"
  },
  "reader_reconstruction_inputs": {
    "normal_source": "docs/records/audits/2026-11/pvg-acl-neg-01/ACL-NEG-R4-REVIEW-CONTEXT-01.zip",
    "member": "objects/d0be6e970dabac9f65077b0992a1bd6de36336fbb00d8adad2afa74f6c57687a",
    "member_pin": {
      "bytes": 17455819,
      "sha256": "d0be6e970dabac9f65077b0992a1bd6de36336fbb00d8adad2afa74f6c57687a"
    },
    "helper_manifest_literal_pin": {
      "bytes": 17503830,
      "sha256": "e2b268040e29abccc6dd997d416691a7cbf01dacfd133db836805844ad0a9daa"
    },
    "scope": "normal d0be546 projection plus literal actual case/ancestor values; no 17.5MB helper annex"
  },
  "reader_expected_bytes": {
    "bridge": {
      "bytes": 2362290,
      "sha256": "75d6428b87df06c1665352159e5b536f1f8c459ded5de4545f46f1582ace9c10"
    },
    "ancestors": {
      "bytes": 41267,
      "sha256": "5da5d57b378b183a3b2fda257f0684df13f3c32ed13c2673ecbef5230a051684"
    }
  },
  "historical_R3_literal_matrix": {
    "normal_source": "docs/records/audits/2026-11/pvg-acl-neg-01/ACL-NEG-R4-REVIEW-CONTEXT-01.zip",
    "member": "objects/fcf0b5077ea00dcfc0fc573060b42c69660cb78e9907b55ee28d977cb016cfd4",
    "bytes": 86791,
    "sha256": "fcf0b5077ea00dcfc0fc573060b42c69660cb78e9907b55ee28d977cb016cfd4",
    "scope": "Full original bytes and every nested historical field remain unchanged in carrier"
  },
  "case_spec": {
    "normal_source": "docs/records/audits/2026-11/pvg-acl-neg-01/CASE-SPEC.json",
    "blob": "2b3f97493f72e4dae8f2f3a1ecc41c4182445a6d",
    "canonical": {
      "bytes": 25474,
      "sha256": "60f2102cec04189fad1bcd12de40e7148714c7dc19ca2fc100964eb1829e16aa"
    }
  },
  "tool_pins": {
    "portable_dotnet8": {
      "path": "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\dotnet.exe",
      "bytes": 157480,
      "sha256": "d20cc5cd62faf6a593a19149cb7b6ecd7d3ce7b06c19e6682767eb09e83ff6a2"
    },
    "native_pwsh": {
      "path": "C:\\Program Files\\WindowsApps\\OpenAI.CodexPrimaryRuntime.v26-1123-915-0_26.1123.915.0_x64__3k8sg7r9htsxt\\dependencies\\native\\powershell\\pwsh.exe",
      "bytes": 301360,
      "sha256": "2a6769a3330dc1084d0154bfde7d164ab750ca7f700f313f9d417c1be78b2233"
    },
    "DITEN_TEST_MONGOD": {
      "path": "C:\\Users\\epenc\\Documents\\Codex\\2026-09-29\\https-github-com-bestepullukcu-alt-erp\\work\\ERP-vNext-main\\.tools\\mongodb\\mongodb-win32-x86_64-windows-7.0.43\\bin\\mongod.exe",
      "bytes": 65378304,
      "sha256": "4c77acf7b6dadc4222a00239bda820ad74e8ff7382e1069fd1e150a522ad5003"
    }
  },
  "dated_file_only_environment": {
    "receipt": {
      "bytes": 1687783,
      "sha256": "fb1a701d1f29270a4c95efa9ae9d829d9c6b8568a01d54b5212a8f685d8d93a3"
    },
    "started_utc": "2026-12-01T14:37:56.062519+00:00",
    "finished_utc": "2026-12-01T14:38:08.844752+00:00",
    "cache": {
      "path": "C:\\Users\\epenc\\.nuget\\packages",
      "files": 7578,
      "bytes": 1325445325,
      "directories": 5014,
      "manifest_SHA256": "c53a8769a8212c1b97fcc1d36380a8e81e5577b36cb193be709a3fb1873a3ad8",
      "matches_pinned_count_bytes_digest": true,
      "stable_listing_size_mtime": true
    },
    "genuine_profiles": {
      "USERPROFILE": "C:\\Users\\epenc",
      "LOCALAPPDATA": "C:\\Users\\epenc\\AppData\\Local",
      "APPDATA": "C:\\Users\\epenc\\AppData\\Roaming",
      "SystemRoot": "C:\\WINDOWS",
      "HOME": null
    },
    "Git_names_checked_without_logging_VALUEs": [
      "GIT_CONFIG_COUNT",
      "GIT_CONFIG_KEY_0",
      "GIT_CONFIG_KEY_1",
      "GIT_CONFIG_KEY_2",
      "GIT_CONFIG_KEY_3",
      "GIT_CONFIG_KEY_4",
      "GIT_CONFIG_KEY_5",
      "GIT_CONFIG_KEY_6",
      "GIT_CONFIG_KEY_7",
      "GIT_CONFIG_KEY_8",
      "GIT_CONFIG_KEY_9",
      "GIT_CONFIG_VALUE_0",
      "GIT_CONFIG_VALUE_1",
      "GIT_CONFIG_VALUE_2",
      "GIT_CONFIG_VALUE_3",
      "GIT_CONFIG_VALUE_4",
      "GIT_CONFIG_VALUE_5",
      "GIT_CONFIG_VALUE_6",
      "GIT_CONFIG_VALUE_7",
      "GIT_CONFIG_VALUE_8",
      "GIT_CONFIG_VALUE_9",
      "GIT_PAGER"
    ],
    "runtimeconfig": {
      "path": "C:\\Program Files\\WindowsApps\\OpenAI.CodexPrimaryRuntime.v26-1123-915-0_26.1123.915.0_x64__3k8sg7r9htsxt\\dependencies\\native\\powershell\\pwsh.runtimeconfig.json",
      "bytes": 790,
      "sha256": "e19382339515417833c15ce346a6f5f3b4ec97257cb25f01769b466b8f61f556",
      "matches_prior_declaration": true,
      "runtimeOptions": {
        "tfm": "net10.0",
        "includedFrameworks": [
          {
            "name": "Microsoft.NETCore.App",
            "version": "10.0.14"
          },
          {
            "name": "Microsoft.WindowsDesktop.App",
            "version": "10.0.14"
          }
        ],
        "rollForwardOnNoCandidateFx": 1,
        "configProperties": {
          "System.Reflection.Metadata.MetadataUpdater.IsSupported": false,
          "System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization": false,
          "System.Runtime.TieredCompilation": true,
          "System.Runtime.TieredCompilation.QuickJit": true,
          "System.Runtime.TieredCompilation.QuickJitForLoops": true,
          "System.Runtime.Loader.UseRidGraph": true,
          "CSWINRT_USE_WINDOWS_UI_XAML_PROJECTIONS": false
        }
      },
      "loaded_runtime_measured": false
    },
    "scope": "File-only dated snapshot. Old R3 matrix supplies unchanged tool pins only, never current case or runtime authority.",
    "loaded_CLR_or_runtime_compatibility_measured": false
  },
  "future_phase_environment": "Repeat required phase checks; file-only snapshot is not future runtime compatibility or GO",
  "version_argv_once_only": [
    "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
    "--version"
  ],
  "offline_NuGet_Config_UTF8": "<configuration><packageSources><clear/></packageSources><fallbackPackageFolders><clear/></fallbackPackageFolders></configuration>",
  "root_private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4",
  "root_private_output_file_observation": {
    "utc": "2026-12-01T14:41:44.171003+00:00",
    "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r4-g4",
    "exists": false,
    "scope": "file-only Path.exists; no creation or fresh environment claim"
  },
  "normal_source_count": null,
  "normal_source_digest": null,
  "normal_source_ordered_list": null,
  "DoR_READY_commit": null,
  "fresh_full_HIGH": null,
  "registered_gate": null,
  "source_preparation_GO": false,
  "prepared_source_closure": null,
  "Root_measurement_GO": false,
  "SDK_test_source_mutation_performed_by_builder": false,
  "limits": [
    "Candidate metadata, not READY, source GO, runtime, or independent actual8 acceptance.",
    "Actual CT input and file-only environment evidence are dated; loaded CLR/runtime compatibility and every future phase preflight remain separate.",
    "The two reader outputs have no matrix_SHA256 field. Mechanical SOURCE02 reader closure must use exact pinned bodies and matrix binding without inventing this field.",
    "Normal N/digest differs from declared67. SOURCE02 read_order_66, both loops and physical27163 require explicit mechanical alignment."
  ],
  "Git_child_sanitizer_reference": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/R2-CHILD-ENV-PREFLIGHT.json",
  "Git_child_sanitizer_receipt_binding": {
    "bytes": 3433,
    "sha256": "3ec2f524fd5e8d293d5751ad56f78d5b9041dfa794e3d18932e72f4e5fcf4d58",
    "authority": "The single canonical Git_child_sanitizer_reference resolves this exact original receipt. Python375 and PowerShell702 Binding.env_receipt_sha256 must use this same digest. Dated file-only Git names are not a replacement.",
    "normal_storage": {
      "normal_source": "docs/records/audits/2026-11/pvg-acl-neg-01/ACL-NEG-R2-G2-REVIEW-CONTEXT-01.zip",
      "normal_source_pin": {
        "bytes": 2889858,
        "sha256": "acc1449d347ed58787a55331b2a1cf28fa49cc35c2b3857939ff1e913c7b415b"
      },
      "member": "objects/sha256/3ec2f524fd5e8d293d5751ad56f78d5b9041dfa794e3d18932e72f4e5fcf4d58",
      "member_CRC32": "f8902902"
    }
  },
  "future_external_binding_contract": {
    "status": "pending external records; immutable matrix remains a dated PLANNED snapshot",
    "normal_source_ordered_list": "Root records the actual normal producer ordered path/mode/type/blob list, N and digest externally against exact final prompt and this matrix. Declared67 is not N. Sorted digest and actual ordered selection are separate bindings.",
    "DoR_READY_commit": "A later real Root READY DoR/queue record binds this immutable matrix and final prompt externally. No READY commit must be inserted into this matrix, and this snapshot does not become READY retroactively.",
    "fresh_full_HIGH": "A later fresh-context full HIGH reviews the exact final prompt plus one actual G4 normal pack. Its original report/proof and Root adoption are external records; no future review hash is embedded here or self-referenced.",
    "registered_gate": "Root records actual registered require_decision/PQG exit0 externally for the completed prompt/normal package after the required review. No gate result is granted here.",
    "prepared_source_closure": "After a separately bound PREPARATION_GO, the actual three-program/three-data freeze, full SOURCE02 diff/AST/import/readers and independent source review/Root adoption are external phase records. Their later identities are not literal pre-GO placeholders or matrix self-hashes.",
    "phase_decisions": "Separate actual preparation-only PREPARATION_GO and later measurement-only MEASUREMENT_GO use strict decided R4 frontmatter and external exact prompt/matrix/prepared-manifest identities. Current false GO fields state this snapshot's lack of permission, not an instruction to rewrite the frozen matrix.",
    "normal_N_digest": "Remain null and pending until the real normal producer. Mechanical readers must bind both actual order and path/blob digest, with the measured N in both loops.",
    "authority_limit": "This candidate is metadata only. No source compatibility, subject runtime, READY, formal HIGH or dispatch approval is issued."
  }
}
```

Bu literal matris gerçek sekiz-case CT hazırlık metadatasını ve16 intended stage sözleşmesini taşır; PLANNED tarihli snapshot bir test/READY/GO sonucu değildir. Eski R3 matrix86791/fcf0b507… carrier'da tam tarihsel gövde olarak korunur. Eski case/output_absent/physicalcount/rawcomparisons/consumedGO alanları topluca R4'e çevrilmemiştir. Her case RED+restoreGREEN için tam literal filter/build/test/classifier argv ve16 TRX yolu vardır. Tek SDK --version canonical version_argv_once_only alanında aynı iki argv ve özgün once-only konumuyla korunur. Beklenen assertion'ın CASE-SPEC kaynaklı runtime_mutant_PDB_source_span metni gelecekteki gerçek PE/PDB/runtime kanıt yükümlülüğüdür; hazırlanmış veya gözlenmiş frame iddiası değildir.

## Reader veri gövdeleri ve mekanik source closure

İki reader gövdesi normal G4 d0be546 projeksiyonu ve yukarıdaki exact literal matristen lossless türetilmiş, tam byte eşliğiyle bağımsız metadata review01/02'de ve Root benimsemesinde doğrulanmıştır: bridge2362290/SHA25675d6428b87df06c1665352159e5b536f1f8c459ded5de4545f46f1582ace9c10; ata41267/SHA2565da5d57b378b183a3b2fda257f0684df13f3c32ed13c2673ecbef5230a051684.8×546 satır,8×21 gerçek ata; sıralama, canonical/RAW alan adları, project_roots, attributes ve named metadata alanları korunur. Bu metadata byte eşliği SOURCE02 program compatibility veya runtime sonucu değildir.

Exact reader root/case/row anahtar sırası ve serialization aşağıdaki tam recipe'dedir. Normal G4+literal matristen ayrı üretim iki gerçek gövdenin tamamını byte/length/SHA ile doğrular.17.5 MB current helper annex'i, yeni G5 veya ikinci Root ref'i gerekmez. Static HIGH bu tarifi ve bütün mandatory normal rollerini programları çalıştırmadan okur; herhangi gövde normalden lossless türetilemiyorsa engel bildirir. Tam helper JSON eşliği veya taze machine observation çıkarılmaz.

Tam literal ACL-NEG-R4-G4-READER-RECIPES-CANDIDATE-02.json;3716 bayt/SHA256ef071ee7461cccdf4a3cd5ecea24da51d77c4fc35a99566907a87aeebd81c333; fence hariç son LF dahil exact byte karşılaştırması:

```json
{
  "schema": "R4 G4 two actual reader bodies lossless reconstruction candidate02",
  "status": "candidate; not independent acceptance or dispatch",
  "matrix": {
    "bytes": 145182,
    "sha256": "a0c8a2b0041d2b7921a5ee4a4d10f2e100386f505f07c3b294d931f330f5f81d"
  },
  "normal_base": {
    "normal_source": "docs/records/audits/2026-11/pvg-acl-neg-01/ACL-NEG-R4-REVIEW-CONTEXT-01.zip",
    "member": "objects/d0be6e970dabac9f65077b0992a1bd6de36336fbb00d8adad2afa74f6c57687a",
    "member_pin": {
      "bytes": 17455819,
      "sha256": "d0be6e970dabac9f65077b0992a1bd6de36336fbb00d8adad2afa74f6c57687a"
    },
    "helper_manifest_literal_pin": {
      "bytes": 17503830,
      "sha256": "e2b268040e29abccc6dd997d416691a7cbf01dacfd133db836805844ad0a9daa"
    },
    "scope": "normal d0be546 projection plus literal actual case/ancestor values; no 17.5MB helper annex"
  },
  "serialization": {
    "encoding": "UTF-8",
    "BOM": false,
    "ensure_ascii": false,
    "indent": 2,
    "sort_keys": false,
    "separators": "Python json.dumps defaults with indent=2",
    "trailing_LF_count": 1,
    "newline_translation": false
  },
  "steps": [
    "Read exact normal G4 carrier MANIFEST/storage then objects/d0be... and verify its pin. Read exact literal matrix bytes and verify the separate supplied matrix pin.",
    "Take all546 d0be all_effective_repository_raw_canonical_bridge rows in sorted unique path order. Verify G3 RAW equals F RAW and canonical/blob flags.",
    "Construct each new row in exact insertion order: path,mode,blob,raw_bytes=G3_raw_bytes,raw_sha256=G3_raw_SHA256,canonical_bytes,canonical_sha256=canonical_SHA256,F_RAW_equal=true,recorded_helper_RAW_equal=true. The last fact is the dated actual CT claim bound in the literal matrix, not a fresh observation by HIGH.",
    "For each literal matrix case NEG01..08 construct bridge case keys case,worktree,rows,ordered_rows_sha256. Compute rows digest with json.dumps ensure_ascii=False,sort_keys=True,separators comma/colon compact,UTF8,no trailing LF.",
    "Derive sorted project_roots from normal d0be project_closure dirname plus slash. Require equality to literal actual reader_project_roots. PureWindowsPath(caseworktree)/eachroot plus all parents gives exactly21 sorted POSIX directory paths.",
    "For each ordinal require the literal reader_ancestor_snapshot directory to equal the derived path. Copy actual non-reparse integer attributes and empty present_named_build_metadata. Construct each ancestor case keys case,worktree,project_roots,named_ancestor_checks; each check keys directory,attributes,present_named_build_metadata.",
    "Construct both root objects in exact insertion order schema,execution_G,G_tree,helper_manifest,cases. Schema strings are exactly actual eight G4 RAW/canonical bridges and actual eight G4 build ancestor records. G4/tree and helper_manifest literal pin come from the matrix. No matrix_SHA256 is inserted.",
    "Serialize with declared settings plus one LF. Verify complete reader bytes, lengths and hashes against reader_expected_bytes; stop on any mismatch."
  ],
  "actual_bridge": {
    "bytes": 2362290,
    "sha256": "75d6428b87df06c1665352159e5b536f1f8c459ded5de4545f46f1582ace9c10"
  },
  "actual_ancestors": {
    "bytes": 41267,
    "sha256": "5da5d57b378b183a3b2fda257f0684df13f3c32ed13c2673ecbef5230a051684"
  },
  "derived_bridge": {
    "bytes": 2362290,
    "sha256": "75d6428b87df06c1665352159e5b536f1f8c459ded5de4545f46f1582ace9c10"
  },
  "derived_ancestors": {
    "bytes": 41267,
    "sha256": "5da5d57b378b183a3b2fda257f0684df13f3c32ed13c2673ecbef5230a051684"
  },
  "whole_bytes_equal": true,
  "live_H_or_current_helper_body_required_for_static_derivation": false
}
```

SOURCE02 runner23–39/345–385/425–443 reader bağları, ayrı yetkili hazırlıkta current gerçek pinlere mekanik uyarlanır. R3-PREPARATION-INPUTS-01.json/execution_G3/read_order_66/count66 ve357–359/438–439 iki okuma loop'u tarihselR3 bağlarıdır. Gerçek normal ordered list/N/digest geldikten sonra yeni üçüncü veri ve HER İKİ loop aynı actual N/list/digest'i kullanır; sorted digest actual teslim sırasını tek başına kanıtlamaz. Declared67 N değildir.441'deki eski27163 physical sabiti gerçek G4 sayısına karşılık27163 tracked+own.git=27164 physical, kök dahil4681 dizine mekanik bağlanır.27149 complement ve bütün546 canonical/RAW satırı korunur. Git_child_sanitizer_reference tek canonical path ve3433/3ec2f524fd5e8d293d5751ad56f78d5b9041dfa794e3d18932e72f4e5fcf4d58 pinidir; mevcut normal G2 carrier objects/sha256 üyesinde tam gövdesi vardır. Python375 ve PS702 Binding.env_receipt_sha256 aynı makbuz değerini kullanır; file-only Gitnames ikame değildir.

input_manifest/d0be ile bridge/supplement reader'larında actual full machine observation ve normalden türetilen statik projeksiyon rolü ayrılır. Kullanılan BÜTÜN alanlar current source diff ve üç veri gövdesinde kapatılır. Eski INPUT-READ-MANIFEST/LINKED-EVIDENCE immutable tarihsel içerik kalır;110 external scope bütün tarihsel tree audit'i sayılmaz. Yeni veri WP/lane/G4/tree/exactprompt/normalZIP-stdout/HIGH/PQG/matrix/helper/scratch/bridge/ata/phase pinleri ile asıl/R1/R2/R3 STOP kökenlerini bağlar. Yeni üç program+üç veri freeze tam SOURCE02→candidate diff/AST/import/changed-unchanged davranış/fullfilebinding ile sunulur. portable_metadata.py byte-eş kalır. Bu prompt reader veya subject kaynak uygulaması değildir.

## İki bağımsız phase reader ve tam kaynak kapanış tablosu

Metadata review02 4434/618847206f81fac9469faae8a6a425b6628d30154560d4198a78e50440486c65 ve proof28964/687c29bc29d1c8996c7ff455115d31cb6b3bdf96a8f78d355cb75994084a0f13 yalnız metadata/reader byte eşliği için UYGUN0/0/0; Root tam incelemeyi benimsemiştir. SOURCE02 programları henüz bu metadata ile uyumlu aday olarak dondurulmuş veya test edilmiş değildir.

Aşağıdaki tam yedi tüketici satırı01 bağımsız metadata incelemesinin tarihli tablosudur. 'Anahtar taslakta yok' ve 'proposal alanında' ifadeleri Candidate01'i anlatır: Candidate02'de canonical Git_child_sanitizer_reference ve version_argv_once_only vardır. Bu metadata adlarının kapanması, program seviyesindeki diğer yükümlülükleri veya iki bağımsız phase reader'ı geçersiz kılmaz.

| SOURCE02 tüketicisi | R4 bağının kapanış şartı |
|---|---|
| run_matrix.py 23–36, 317–352 ve observe-case.ps1 17–50 | İki ayrı okuyucunun sabit O/audit yolu, WP/lane, G4/tree, son prompt/matris, gerçek hazırlama ve ölçüm kararları, dışarıdan verilen prepared manifest ve baştaki tam yedi karar alanı birbiriyle uyuşmalı. Python altı gerçek dosyanın ad ve özetini denetler. PowerShell ayrıca manifesti ve matrisi kendisi açar. R3 yetkileri yalnız tarihsel kayıt olarak kalır. |
| Python 353–375 ve 438–439 | Üçüncü hazırlık-verisi, WP/lane, execution_G3 isimli eski alan, tree, kaynak paketi, eski sabit 66, read_order_66 ve phase_inputs/history/prompt/GO bağları R4’ün gerçek girdilerine karşılık gelmeli. 357–360’taki tekillik/sayım/sıralanmış path–blob digest ile 438–439’daki her vaka için gerçek RAW okuması birlikte kapsanmalı. Sıralanmış digest tek başına teslim sırasını kanıtlamaz. Son üreticinin gerçek sırası ve N bekleniyor. İki tarihsel veri dosyasındaki harici okuma bağlarının anlamı korunmalı. |
| Python 373–375 ve PowerShell 702–707 | İkisi Git_child_sanitizer_reference tüketiyor. Anahtar taslakta yok. Özgün R2-CHILD-ENV-PREFLIGHT.json makbuzu 3ec2f524… ile iki tüketicide aynı olmalı. PowerShell bunu ayrıca Binding.env_receipt_sha256 ile açar. Güncel file-only ortam raporundaki Git adları, gerçek makbuzdaki 21 silme ve KEY doğrulamasının tamamını taşımaz. |
| Python 376–385 | Tarihli G3 helper/kanıt ve iki eski reader yolu/özeti R4 fiilî helper/kanıt ve iki gerçek gövdeyle eşleştirilmeli. F/G4 için tam 27.149 yol eşliği geçerlidir. 383’teki eski matrix_SHA256 koşulunun birebir karşılığı yeni gövdelerde yoktur. Ayrı kilitli literal matris + gövde boyut/SHA + G4/tree/helper ve sıralı sekiz case/worktree bağının tümü doğrulanmalıdır. Reader gövdelerine alan eklemek gerçek bayt eşliğini bozar. |
| Python 241–261, 432–444, 498–503, 552–554 | Doğrudan köprü tüketimi rows/path/raw_sha256 ve 546 sayısını kullanır. Her aşamadaki kaynak/restore kontrolü bu alanlarla uyumludur. Ata tüketimi worktree, named_ancestor_checks, directory, present_named_build_metadata ve 21 sayısını kullanır. Yeni project_roots, attributes ve sıralama tarifte/mühürlü baytlarda bağlanır. Tam dosya sayımı 441’de önceki 27.163 fiziksel dosyayı bekler. R4 için 27.163 izlenen + .git = 27.164 fiziksel, kök dahil 4.681 dizin. |
| Python 412–449, 480, 500–519 ve 543–551 | tool_pins değerlerinin path/bytes/sha256’sı, offline_NuGet_Config_UTF8, case/worktree/private_output/tree/branch, child_env_delta ve NUGET_PACKAGES, restore_argv ile stages’in build/test/classifier/TRX anahtarları korunmuş. 448’de bir kez okunan version_argv_once_only yerine taslakta aynı tam argv, version_argv_once_only_proposal alanında. Karşılığı kesin bağlanmalı. Çalışma dizini her vakanın worktree’sidir. |
| PowerShell 46–55, 606, 701–708, 717 ve 825 | Tekil case ve stage.test_argv, child_env_delta/TEMP, worktree, private_output, portable_dotnet8.path ve Git makbuzu tüketilir. Kaynak/build binding kontrolleri korunur. Yeni ölçüm çağrısı veya ilave süreç sorgusu bu metadata geçişinin gereği değildir. |

Her iki phase reader kendi strict karar/frontmatter, frozen manifest ve exact hash kontrolünü bağımsız korur. İki actual reader body'de matrix_SHA256 alanı YOKTUR; alan eklemek exact byte eşliğini bozar. Eski Python383 koşulunun karşılığı ayrı kilitli literal matris+her gövdenin boyut/SHA+G4/tree/helperpin+ordered8case/worktree bağının TAMAMIDIR; yalnız eksik alanı yok saymak değildir. Bütün alan tüketimleri, stage/restore/raw kaynak/ata/PE-PDB ve yedi yöntem şartı full diff/üç veri gövdesinde kapatılır. Portable metadata parser byte-eş kalır. Yeni API/getter/query/retry veya SDK ölçümü bu mekanik geçişin gereği değildir. Ayrı source reviewer altı tam dosyayı, bütün diff/AST/import/recipe ve affected/unchanged consumers kapsamını okur; Root tam sonucu benimsemeden ölçüm yoktur.

## NASIL ve aşama sınırları
NASIL: Aşağıdaki altı fazı, ayrı hazırlama ve ölçüm kararlarıyla sırasıyla uygula.

1. Root gerçek READY DoR/exactqueue/ownerpack/method bağını doğrular. Gerçek normal üretici N/digest ve ordered seçimi ölçer; sonra exact final prompt+normal tekG4 için geçmişsiz full HIGH ve normal registered require_decision/PQG actual0 dış kayıtları tamamlanır. Bunlar olmadan dispatch ve ayrı PREPARATION_GO yoktur. Bu promptun hazırlanması bu sonuçların gerçekleştiği anlamına gelmez.
2. Ayrı PREPARATION_GO: status=decided/work_packages=WP-0230-DL12-ACL-NEG-01-R4/phase=preparation-only/decision=PREPARATION_GO ve dış prompt_sha256/matrix_sha256, gerçekcommit/path/hash. Yalnız yeni O4 haricî3program+3veri hazırlığı. Scratchmutation/SDK/test/classifier/observer/native/CIM/TCP/FSW/ACL yok. R3GO tüketilmiş kalır.
3. Root/worker phasepreflight'ında gerçek kaynak/permissions/policy/tool/cache/binary/profile/path/freshcase/outputyokluğu tekrar ölçülür. Gitreadonly, genuine.git/CallerFilePathroot. FakeRoot/GIT_DIR/WORK_TREE/INDEX_FILE/alternates/PathMap/#line/manualPDB/symlink/read-tree/update-ref/reset/clean/force yok. Global/parentenv değişmez. Childcopy privateTEMP/TMP/CLIhome/HTTPcache/scratch, özgünSDK/envflags; USERPROFILE/HOME/LOCALAPPDATA/APPDATA/SystemRoot/DITEN_TEST_MONGOD korunur. Exact21GITCONFIGname/count10/KEY önce doğrulanır, yalnızchildcopy'dan çıkarılır; VALUEloglanmaz, GIT_PAGER kalır. Environment.Clear/privateprofile/S86preSDK/install/download/cert/feed/PATH/globalconfig/cachemutasyonu yok.
4. Tam offlinecache algoritması önce/sonra/STOP: ordinalPOSIX fileSHA+iki boşluk+decimalbytes+iki boşluk+relativePath+LF UTF8SHA256; countonly kabul edilmez. Tarihli7578/c53a8769a8212c1b97fcc1d36380a8e81e5577b36cb193be709a3fb1873a3ad8 taze ölçüm değildir. Normalbin/obj genuinecase içinde; relocation yok.
5. Ayrı bağımsız source reviewer3program+3veri tam gövdeleri/currentSOURCE02/fulldiff/AST/import/readerrecipe/S1–S4+yedikoşul karşı örnekleri/bütün consumer çağrılarını okur. Root tam sonucu benimser/itiraz eder. Eksik source/probe/kanıt measurement öncesi STOP. SourceUYGUN runtime çifti değildir.
6. Daha sonra ayrı MEASUREMENT_GO: strictUTF8 leadingfrontmatter uniquefields status=decided/work_packages=R4/phase=measurement-only/decision=MEASUREMENT_GO/prompt_sha256/matrix_sha256/prepared_manifest_sha256; runner ve observer tam path/lowercase64hexCLIhash ve approvedbytes tekread'i runtime/scratch/SDK çıktısından önce bağımsız doğrular. Missing/duplicate/malformed/bodyonly ret. Freeze gelecektekiGOslotunu kendi hash'ine selfref etmeden taşır. PromptSHA/normal path+space+Gitblob LF digest/ZIP SHA ayrıdır.

Bütçe değişmez: ordinarycapture300s; observer420s; exceptional30+10s; gap5000ms; termination3000ms; normal5min; cleanup10s; stream10000ms. Probe/endpoint ek zaman sağlamaz. SDK --version bir kez özgün yerde; shell=false/argv sınırları/aynıcasecwd korunur. Ek API/getter/SafeHandlereacquire/Refresh/reopen/duplicate/AddRef/Release/IsClosedprobe/query/retry/thread/wait/subscription/erişim yoktur.

Runner ilk hata/CORE/secondary-final davranışı korunur. Aşağıdaki tarihli baseline açıklaması SOURCE02 koduyla yeniden eşlenir; yeni fallback veya blanketdurability uygulanmaz:

- Runner'ın ortak main try'ındaki (397–555) ilk beklenmedik hata için 555–566 ilk traceback'i alır, current_source_is_mutant=null yapar; last_verified_source tarihsel kalır. Önce create-new CORE, flush/fsync girişimi; başarılıysa sonraki gerçek kaynak/RAW stat ve ayrı hata kayıtları. CORE yazımı gerçekleşemezse 592–608 ilk hatayı koruyan başka dosyaya flush/fsync dener ve gerekirse stderr'e son bir yazım girişimi yapar. Depolama/stderr arızasında teslim kanıtı kurulamaz. Pre-try yetki/önkontrol ve 392 authority yazımı ortak handler dışındadır; burada ortak CORE veya sabit 98 garanti edilmez. Final cache 609–613 ve index 619–625 hataları kendi tam traceback'ini ayrı olağan JSON alanlarına/kayıtlarına yazar; bu yazımlar fsync garantisi taşımaz. Gerçek secondary/final hata ve sekiz tamamlanmış çift birlikte olsa bile bütün koşum çıkışı 0 olmaz. Dış başlatıcının mevcutsa gerçek stderr ve exit kaydını koru; gözlenemediyse hangi kanıtın eksik olduğunu belirt. Yeni fallback, ek probe, blanket durability veya başka runner davranışı ekleme.

## Sekiz tek-kusur hedefi ve assertion/PE-PDB kapsamı

CASE-SPEC normalG4 Git-LF SHA25660f2102cec04189fad1bcd12de40e7148714c7dc19ca2fc100964eb1829e16aa; tarihli RAWacdbc8c17697d660a5c3ca628e9324d2acd967d1135c0be6087dee5f9d0278c5. Gerçekcase formu ayrıca doğrulanır. Tam original_LF/replacement_candidate_LF/occurrence1/sourceRAW+LF/expectedassertion okunur; mutation öncesi exactoriginalRAW korunur. Boundaryfile ve assertions salt okunur; yalnız iki izinlihost/harness namedspan değişebilir.

A=Diten.PvgService.Api.Tests.Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_launch_arguments_follow_the_host_platform_without_weakening_isolation
B=Diten.PvgService.Api.Tests.Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_test_harness_refuses_port_27017_and_fails_without_mongod
C=Diten.PvgService.Api.Tests.PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory

Aşağıdaki frozenF span/intendedassertion eşlemesi korunur; source satırı freshbinary için otomatik runtimeframe değildir:

NEG01 harness216 conditionalWindowsflag removed→A207 WindowsDoesNotContain. Unix/allotherisolationargs retained.
NEG02 harness218 onlyUnixflagAdd dropped→A208 UnixContains; Windowsabsencepasses. PureWindowsparameterbranch, notUnixruntime.
NEG03 harness51 ONLYsecondfullyqualified/existenceguard removed→B243 relative"mongod" Throws. Null/whitespacefirstguard/ports unchanged; missing246 is laterunreached, notsecondRED.
NEG04 harness62 ONLY27017guard removed→B233 firstexplicit27017addressThrows. Puremethod; no connection/listener/mongod27017. Range/parser unchanged.
NEG05 host1899 ONLYphysicaldeny SetAccessControl(acl)→_=acl→C1900 realdirectoryThrows fails becauseaccessible; scannerassert not reached, finallymustnotmask.
NEG06 host2296 ONLYscannerIgnoreInaccessiblefalse→true→C1901 scannerThrows fails whilephysicaldeny anddirectoryexactUnauthorizedAccessException stayreal. Before/afterpositives/restore unchanged.
NEG07 host1911 ONLYnewin-memoryCommonAce in actualAfter fromgenuinereread1909→sameRawAclEqual2007 onrealpair. Original/controlbits/syntheticvectors unchanged; noOSACLwrite. NullDACL/setup/otherassertion STOP, nofallbackmutation.
NEG08 host1911 ONLYgenuinerereadProtectedbitXOR beforeactualAfter→sameControlFlagsTrue2010–13 onrealpair. DACL/AI/otherbits/original/vectors unchanged; noOSACLwrite. pairIndex0mustpropagate, notsyntheticexpectedrejection.

G4'ta da aynı guard/PDB yükümlülüğü korunur; aşağıdaki tarihselF/G/G2/G3 isimleri geçmiş kapsamıdır:

Review actual F/G/G2/G3 source invariant: realpairFIRST and fourindependentbinaryseedAIvectors use ONEphysicalDACL/ControlFlagsblock1996–2013. ExactfullDACL/presence/null-empty; nonAIflagsequal, onlyAI0→1exception; vectors0→0/0→1/1→1accept and1→0reject SAMETrueException/marker/currentmethodIL→associatedPE/PDB→uniquepositivesourcepoint→actualRAWchecksum; missingretfailsPVG_ACL_AI_REJECTION_MISSING. No alias/copiedcomparator/newtest/helper/vectorOSwrite/ninthmutant. Never weaken this compiledsourceguard. Every fresh mutant AND restored build binds its own actual source RAW checksum, loaded/compiled PE identity, associated portable PDB identity and PDB Document checksum, current static sequence-point/source-span map, and actual test DLL storage. These build/source bindings do not claim that a frame was observed during a successful test. ONLY the intended failing RED requires its actual ErrorInfo/exception stack and the current compiled assertion source/IL mapping; source line shifts are real and fixed F line/IL/DLL reuse is forbidden. Restore-GREEN instead requires exact original RAW source/all input equality, freshcompile0, its fresh PE/PDB/source association, same named target1Passed/0Failed/0Skipped, correct actual TRX test storage and test0/productionknown0 with cleanup. A successful TRX need not contain a StackTrace; do not invent one, infer a dynamic frame from static PDB metadata, add instrumentation/tests, or throw an artificial exception to manufacture it. The existing ACL body's internal expected AI1→0 rejection witness remains unchanged and must pass in C; it is not an exported successful-run stack for A/B/C. FinallyRED7/8 alone does not establish earliertryPASS; commonF normalGREEN separately proves mandatorytry/restore/reaccess/cleanup.

## Runtime — yalnız ayrı MEASUREMENT_GO sonrası

- NEG01→NEG08 sıralı; her biri tek gerçek case ve tek native writer kullanır. Gerçek G4, branch, temiz index stage/flags, ignored/untracked durumu, RAW haritası, çıktı, araç ve ortam doğrulanır. Tek CASE-SPEC kusuru uygulanır; assertion değişmez. Tam dirty diff, kaynak RAW/LF/hash ve değişmeyen girdiler saklanır. Mutasyon commit edilmez.
- Matrisin gerektirdiği yerde gerçek restore ve RED öncesinde fresh compile exit0 gerekir. Argv, cwd, env, raw stdout/stderr, exit, UTC, source, DLL/PDB/MVID/checksum kaydedilir. Stale DLL, manual PDB veya build ile test arasında kaynak değişimi yoktur. Yalnız API Tests ve doğal ProjectReference kapanışı kullanılır.
- Her gerçek test child başlamadan observer ready olmalıdır. Passive CIM snapshot, TCP poll ve kendi TEMP üst dizini FSW yöntemleri korunur. Persistent WMI, Register-CimIndicationEvent, privilege workaround veya ek native probe yoktur. NEG01–04 fixture0/Mongo0; NEG05–08 gerçek pvg-dl3b create/delete/final absence ve Mongo0 ister. PID/start/image/parent/listener/lifecycle/raw error/own root/owned tuple/end absence/watcher disposal kaydedilir. Foreign PID kill, by-name veya shared port müdahalesi yoktur. Polling miss, kısa ömürlü child identity, log veya event gap STOP'tur; boş final kanıt bunu kapatmaz. Count0 yalnız yedi koşullu normal yoldadır. Asıl/R1/R2/R3 STOP veya çiftleri R4 sayacını ilerletmez.
- Her RED tam1 named Failed,0Skipped ve gerçek test exit1 ister. Intended mevcut assertion, tam ErrorInfo/stack ve current compiled source/IL map eşleşir. Aynı gerçek TRX üzerinde değişmeyen production known_failures --suite pvg-api actual1 gerekir. Setup/build/binary/start/timeout, yanlış assertion, skip, başka failure veya known2/3 RED değildir. RED ledger waiver veya acceptance değildir.
- Yalnız intended RED ve cleanup geçerliyse exact original G4 RAW restore, bütün input eşliği, fresh compile0, aynı target1Passed/0Failed/0Skipped/test0, aynı TRX known0 ve fresh observer gerekir. Her restored source/DLL/PDB/TRX kendi RED'i ve common F ile gerçek G4/F input bağına eşlenir. Yol kaynaklı farklı binary hash gerçek output'tur; source spoof yoktur. Full456 her case'te tekrarlanmaz. Yalnız tam geçerli çift sonraki case'i açar. İlk beklenmedik STOP immutable ilk error/mutant/diff ve ayrı cleanup gerçeklerini korur. Gizli retry/fix veya yeni mutant yoktur.

YAPMA: author/delivery/helper/eski failed alanlarında metadata veya Git yazısı; ölçüm sırasında veya STOP sonrasında source fix; stage/commit/push/PR/main merge/erken integration; yeni test/helper/using/package/producer/schema/ledger/items/classifier/CI/assertion değişikliği; frozen/private/raw overwrite; fake Git/source/PDB; owner/group/SACL/parent/shared/global ACL;27017/5000/5001/5011/devDB/seed/grant/patient/operational kullanım; worktree cleanup/archive. Root yalnız ayrı raw preservation ve verified integration sonrasında managed archive yönetir. Haricî source yalnız uygun phase altında approved own output'tadır; repo helper/result substitute yoktur.

DOĞRULA: sekiz ayrı compiling intended RED test1/known1 ile sekiz exact RAW restore/fresh compile/named GREEN test0/known0/zeroSkip; source/argv/exit/TRX/DLL/PDB/assertion/cleanup/child identity coverage; common F456/exact35 gerçek G4/F input eşliği. Ayrı readonly E2/CT tüm kanıtı inceler. Parent DL12 E4/live acceptance, Unix CI, actual M-prime/P-prime, pins, six producer RED/runtime ve eski altı ACCEPTED version bağı ayrı açıktır.

Durma koşulları: F/G4/input/HEAD/branch/source/row/gate/GO mismatch; bilinmeyen Git KEY/name/profile/cache drift; eksik offline SDK/cache/binary veya install/download/global config gereği; source/comparator/actual pair/4AI/PE-PDB-source checksum kaybı; ilk beklenmedik SDK/build/setup/start/runtime/timeout; yanlış assertion/outcome/count/skip/identity/exit/TRX/storage; known2/3; cleanup/FSW/CIM/TCP/kısa ömürlü child identity/log gap; beklenmedik Mongo veya gerçek foreign resource. İlk raw error/mutant/diff ve ayrı cleanup korunur; sonraki case başlamaz. Automatic retry/fix/guard waiver/intentional RED yeniden yorumu yoktur. Somut izolasyon/erişim/mimari/bütçe/kabul kaybı Root'a bildirilir. Eksik gerçek DoR/normal seçim/HIGH/registeredgate veya ilgili ayrı faz kararı dispatch öncesi engeldir.

Rapor formatı: actual WP/lane/session/requested+actual model/effort; F/G/G2/G3/G4/tree/branch/normal pack/prompt/HIGH/PQG/preparation GO/source freeze-full review/measurement GO; sekiz one-fault/original/diff/source hash/fresh build/RED known/assertion/PE-PDB/exception stack/exact restore/fresh build/GREEN known/cleanup satırı; literal16 stage argv/env/cwd/exits/log/TRX/DLL/PDB hash; common F456/35 ve G4/F input proof; owned PID/start/image/parent/listener/fixture/absence/gap ve ilk error ayrı. Ürün commit veya kendi VERIFIED/ACCEPTED/INTEGRATED/Done hükmü yoktur. R4 kendi sekiz yeni çiftini raporlar. Eski dispositions, R2 HIGH other1, Producer R3/R4, parent E4/Unix/six old links ayrı kalır.
