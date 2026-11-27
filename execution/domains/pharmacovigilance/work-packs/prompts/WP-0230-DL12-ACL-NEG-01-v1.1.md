@[.antigravity/agents/testing-agent.md]
WP: WP-0230-DL12-ACL-NEG-01 · Prompt WP-0230-DL12-ACL-NEG-01 v1.1
Repository: C:/Users/epenc/Documents/Codex/2026-09-29/https-github-com-bestepullukcu-alt-erp/work/ERP-vNext-git · Branch: feature/pvg/mod-0230-acl-neg-01 · Expected HEAD: c7d550e0d70c790dec042a941f66d596200f302c · Worktree: C:/Users/epenc/.codex/worktrees/pvg-acl-neg-01/ERP-vNext-git
Risk: HIGH · §9.1 sinyalleri: sözleşme, uyum
Görev sınıfı: ürün · Paket: execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md
İzinli yollar: services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs, services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgMongoTestHarness.cs
Korunan yollar: .antigravity/**, AGENTS.md, execution/**, docs/**, gateway/**, frontend/**, tests/**, .github/**, services/Diten.PvgService/src/**, services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgPersistenceBoundaryScanTests.cs
Kapsanan dilim: DL-12
Task Source Row (exact text): WP-0230-DL12-ACL-NEG-01	MOD-0230 DL-12 AC-45 — donmuş author F için sekiz bağımsız scratch negatif ve exact kaynak restore GREEN; yeni ürün düzeltmesi değil	MOD-0230	READY	PVG CT	WP-0230-DL12-PREP-WIN	-	2026-11-27	docs/records/audits/2026-11/pvg-acl-neg-01/DOR.md	-
Agent Lane ID: PVG-ACL-NEG-01
Agent Lane Type: DEV
Target Agent / Entry Point: testing-agent
Model · Effort (istenen): inherited · high
Model · Effort (kullanılan): unknown unless actual setting is measurable
Profile: B · Build Lane: LOCAL Windows, eight sequential scratch cases, single native/test writer
Depends On: WP-0230-DL12-PREP-WIN
Operational condition: frozen authorF/commonGREEN is SATISFIED; actual G/F effective-input manifest and exact HIGH/PQG/Root phase GO bindings required below.
Parallel-Safe With: read-only lanes only; no simultaneous source/output/PID/native writer
Integration Order: authorF normalGREEN → independent8RED/restoreGREEN → separate readonly E2 appraisal → Root delivery integration. No early F product merge into deliveryR.
Base Stack: ordinary portableSDK8/offline cache/genuine Windows profiles; no SCE MacT3/MILESTONE or S86 Collect protocol
Testing-agent §17.4: existing AC-45 three named harness/ACL flows; project services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj. No handler/data-rule/persistence/testcase writing. Existing tenant/soft-delete/real Mongo regression bound to commonF full456/exact35.

CANDIDATE02: all source/path bindings below are actual; this is not PQG0 or GO. Root reviews/commits exact prompt, obtains independent HIGH/normal registered PQG0 and explicitly grants the relevant phase GO. Preparation-only GO never permits runtime.

Önce oku (sırayla):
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

Sözleşme yüzeyleri:
- API: N/A — no endpoint/DTO/host/store/config/runtime changes.
- İzin: N/A — no JWT/RBAC/tenant/seed/grant changes; ACL only private currentSID fixture.
- Test: «public void Configuration_scan_fails_closed_on_inaccessible_directory()» (services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs:1850)
- Sabotaj: «"PVG_ACL_CONTROL_FLAGS_DIRECTION");» (services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs:2013)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-11/pvg-acl-neg-01/discovery-report.txt@c7d550e0d70c790dec042a941f66d596200f302c · sha256 cc8341c575a6a644bb177ed55d12e4693b7bf158d2398d3a5e3e8c66b18cfb5f
Actual reportLF SHA3c7dd2f7a1ebb0e73fb741c4927bb6071615e8188aad6cd1e8bfd230451995bd;41BULGU/4EKSİK/554refs, actualdiscovery3/check-report0. No rerun/fetch or remote freshness claim. Decisions copied from actual G record:

Keşif kararı 1: parent — Blueprint_Data mevcut canonical MOD-0230 Case Intake & Triage / Safety Cases kimliğini doğrular; yeni MOD/FU kimliği gerekmez.
Keşif kararı 2: parent — Registry aynı MOD-0230 ready-for-dev kimliğidir; yeni alias/mükerrer kayıt önerilmez.
Keşif kararı 3: parent — 494 yerel ref aynı canonical MOD-0230 paket yolunu taşır; dört tarihsel künye yeni kimlik, onay veya insan sahip ataması değildir. F gerçek pack0fe3/status ready-for-dev/approval_status approved/owner PVG paket sahibi ayrıca okunur; insan rol adıyla uydurulmaz.
Keşif kararı 4: yeni — Yalnız konu dışı HR route/ad benzerliği5063; bu PVG düzeltmesine parent/FU/child bağı kanıtlanmadı. Buradaki yeni sınıfı ayrı konu demektir; yeni HR/PVG modülü,ID,scope veya sahiplik önerilmez.
Keşif kararı 5: parent — Mevcut PVG5011 route ailesi MOD-0230 bağlamıdır; R1 Gateway/route edit kapsamı açmaz.
Keşif kararı 6: parent — Mevcut MOD-0230 ilk keşif kaydıdır; yeni talep aynı kimlikte sınırlı düzeltmedir, eski inspection işi yeniden yaratılmaz.
Keşif kararı 7: parent — Mevcut uygulama/eksik durum incelemesi aynı MOD-0230 bağlamıdır; geçmiş inspected kaydı yeni kod veya runtime yetkisi değildir.
Keşif kararı 8: parent — Operasyonel runtime için açık sahip kararı ayrı kalır; R1 yalnız Windows test gövdesidir ve bu operasyon kararını kapatmaz.
Keşif kararı 9: child — Kayıt sürümü/eşzamanlılık INTEGRATED alt teslimidir; store/sürüm davranışı R1 dışında korunur.
Keşif kararı 10: child — Alım alanlarının INTEGRATED alt teslimi korunur; yeni alan/DTO veya ürün davranışı eklenmez.
Keşif kararı 11: child — Eski host/configuration işi SUPERSEDED kalır; mevcut ardılları varken eski kimlik yeniden dağıtılmaz.
Keşif kararı 12: child — Gateway ACCEPTED işi terminal kalır; R1 Gateway/ocelot değiştirmez, yeni kaynak için eski kabul kanıtı üretmiş sayılmaz.
Keşif kararı 13: child — Host startup/readiness ACCEPTED kaydı korunur; R1 host veya bağımlılık ret davranışını değiştirmez.
Keşif kararı 14: child — Configuration scan ACCEPTED kaydı korunur; yalnız güncel onaylı Windows restore gövdesi düzeltilebilir, scanner ürünü değişmez.
Keşif kararı 15: child — Yetkisiz API ret alt teslimi INTEGRATED; endpoint/yetki doğrulaması R1 dışında kalır.
Keşif kararı 16: child — Boş ASPNETCORE_ENVIRONMENT host davranışı ACCEPTED korunur; R1 hostu değiştirmez veya eski sonucu yeniden etiketlemez.
Keşif kararı 17: child — İzin anahtarı INTEGRATED baseline; izin/seed/grant yazımı Windows düzeltmesine dahil değildir.
Keşif kararı 18: child — Operational approval-reference ACCEPTED terminal kalır; eski onay/ref sonucu yeni runtime GO değildir.
Keşif kararı 19: child — JWT/kiracı servis sınırı INTEGRATED alt iştir; full API regresyonu korunur, tenant/auth kaynağına yazılmaz.
Keşif kararı 20: child — Ekran temeli INTEGRATED alt iştir; view/layout/menu/frontend R1 dışındadır.
Keşif kararı 21: child — Options ACCEPTED korunur; options/tenant/E4 ve S86 ardıl kanıtı ayrı, bu test düzeltmesi kabul yerine geçmez.
Keşif kararı 22: child — Eski alan-girdi teslimi REWORK kalır; mevcut R1 ardılı bulunduğundan eski kimlik yeniden dağıtılmaz.
Keşif kararı 23: child — Alan/DTO-köprü düzeltmesinin INTEGRATED ardılı korunur; ACL R1 aynı iş değildir.
Keşif kararı 24: child — Form doğrulama INTEGRATED alt işi korunur; Windows ACL düzeltmesi form kapsamına yayılmaz.
Keşif kararı 25: child — Eski kalıcı depo işi REWORK kalır; mevcut INTEGRATED R1 ardılı varken eski kimlik yeniden açılmaz.
Keşif kararı 26: child — Kalıcı depo INTEGRATED ardılı baseline;35Mongo regresyonu store ürünü edit yetkisi değildir.
Keşif kararı 27: child — Kapalı katalog INTEGRATED işi korunur; R1 catalog/manifest/menu/operasyonel açılışı değiştirmez.
Keşif kararı 28: child — Triyaj bağlama INTEGRATED alt iştir; endpoint/field-policy davranışı R1 dışında korunur.
Keşif kararı 29: parent — DL-12 parent IN_PROGRESS ve requiredE4 korunur. Yeni NEG yalnız AC45 teknik hazırlık ölçümüdür; parent ACCEPTED/Done veya live kullanım izni değildir.
Keşif kararı 30: parent — Asıl WP-0230-DL12-PREP-WIN INTEGRATED kaynak bağıdır ve yeni NEG normal depends_on lineage kaynağı seçilmiştir. Ayrı operational input authorR1 frozenF/normalGREEN teslimidir; asıl iş yeniden dağıtılmaz.
Keşif kararı 31: child — Web hazırlığı INTEGRATED ayrı alt iştir; alias/Node/CI işi Windows düzeltmesine taşınmaz.
Keşif kararı 32: child — Backend/API feature INTEGRATED alt işi korunur; R1 handler/store/field-policy yazımı değildir.
Keşif kararı 33: child — Yedi dil resource alt işi INTEGRATED; R1 resx/SharedResource veya metin kapsamı açmaz.
Keşif kararı 34: child — Lossless Edit feature INTEGRATED korunur; Windows test düzeltmesi frontend yeniden uygulaması değildir.
Keşif kararı 35: child — Rev22 PageCode/view INTEGRATED işi ayrı kalır; R1 view/CI/yardım metni veya yeni workflow değiştirmez.
Keşif kararı 36: child — İlk producer işi REWORK tarihçedir; R1 ürün test düzeltmesi bu eski producer kimliğinin yeniden dağıtımı değildir.
Keşif kararı 37: child — Eski producer R1 REWORK kaydı yeni PREP-WIN-R1 ile karıştırılmaz; PS1 uygulaması bu görevde yoktur.
Keşif kararı 38: child — Producer R2 REWORK ve eski source/RED/runtime hamları korunur; eski alt ölçümler yeni M′/P′ sonucu değildir.
Keşif kararı 39: child — Producer R3 REWORK/SDK-env başarısızlıkları tarihsel kalır; ordinary test ortamına private-profile Collect reçetesi kopyalanmaz.
Keşif kararı 40: child — Producer R4 BLOCKED korunur; dış test düzeltmesi otomatik R5/producer ACCEPTED üretmez; sonraki üç literal işi ayrı normal görevdir.
Keşif kararı 41: child — F ağacındaki R1 READY satırı eski dispatch snapshotıdır; Root5961 kuyruk R1 IN_PROGRESS, author F=c97efc9b3683f90dfa09650f9be875deb9b26cfc normal hedef/fullGREEN ve tekdosya commit teslimidir. Sekiz bağımsız ölçüm henüz yoktur; yeni WP-0230-DL12-ACL-NEG-01 aynı AC45 sekizlisini author-independent ölçer, yeni kaynak düzeltmesi veya R1 redispatch değildir.

NE: Independently measure exactly8 compiling single-defect external-scratch cases and each exactRAW restore/freshcompile/namedGREEN. Preserve named intendedassertion/test1+known1 vs restoretest0+known0, actual source/DLL/PDB/TRX/argv/exits/cleanup. Report technical evidence; a different readonly worker/CT gives E2 verdict. No productfix/commit/testadd/helper/ledger/producer scope.

NEDEN: Existing approved AC-45 requires these eight negatives. Author normal F GREEN is independently UYGUN, but author ran no mutants and remains verificationpending. No author terminal state/M-prime is needed as an input and no early integration is permitted.

NASIL:
1. Phase separation. After normal registered PQG0 (includes require_decision and in-force; separate require is optional) and explicit Root PREPARATION CODE GO for this exact prompt/hash, you may prepare ONLY own external observer/capture orchestration and read/hash sources/evidence under C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01. No scratch source mutation, SDK/version/restore/build/test/classifier/native test child or observer acquisition yet. Preserve original author evidence. Root reads the complete actual prepared observer/capture source and hash and its case-specific coverage contract. Only subsequent separate Root MEASUREMENT GO permits the matrix runtime and mutations. A preparationGO is not that runtimeGO; do not invent extra probe/process gates or request routine owner approval.
2. ProductF=c97efc9b3683f90dfa09650f9be875deb9b26cfc, parentB=a08c2bd49a822c931379eea43a0de62b6e5d1371, tree88fb49d2a5b1d43ff39d2f9eeb7c36b8b8a91791/testblob e3e9f4b08dd6f6e7397ce55e14a454ef5121a93d. Host raw8d6fd5e657e13e82a22199bb876f22b7fb9d6e1ad556148a65d8ce7a9328f528/LFc0c390562b18cf759ac3141e6fa873743f2db20abeeac373f4801f31fe366c65. ExecutionG=c7d550e0d70c790dec042a941f66d596200f302c/treee360f5650a86307890f7473f3cc092ff4c684409, metadataT=9f45063943afb4b5c963948614d0ae3eb65343b4. G!=F; exactly11metadata paths differ, product/compile/runtime/test-selected/classifier/TSV/items/authority inputs must be F-equal. No whole-tree-equality or actualfullG claim. Read the bound independent input manifest and Root ACL-NEG-ROOT-F-G-GIT-01.json actual27149complement/321decisionstree equality; these are read receipts, not test runs. First source/scaninput difference STOP.
Actual F/G and scratch read-only manifests are UYGUN/gaps0 for input equivalence only, not formal HIGH/runtime/acceptance. Read/hash the COMPLETE JSON lists and concise notes below, not only summaries; recheck their actual-path/source limits before runtime. Main manifest binds27149 complement/321decisions(302MD),59mainconfig/59otherconfig/149projectsourcefiles/546rawcanonical files. Root eight-scratch bridge and independent ancestor supplement confirm all8×546 files F/G-equal, each ordered row digest895c38b280f0c5b8a4c3953c2342a1c3cf8d53471b97a3d2b31e71872e2b6850; each scratch27161physicalfiles/4681dirs/reparse0/no ignored/untracked/enumeration gaps, named real project/worktree ancestor settings absent. No SDK/cache/assembly execution is claimed by these source manifests. Their exact payloads:
- C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-ACTUAL-F-G-INPUT-MANIFEST-01.json · SHA256 7d30e5f8f4bcfb084ed8dae3592b98b819f689706bc3d3c6294af61f2c6eaaf5 · 23727595 bytes
- C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-ACTUAL-F-G-INPUT-MANIFEST-01.md · SHA256 6343cb02fb4844541d838b5bdf29367207c5418144745382d6a9309ce8560d7f · 2260 bytes
- C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-ROOT-F-G-GIT-01.json · SHA256 d20f88e8459947a694a64153aa2f7c25bc53e7e2623a7038a4a335dbf515a295 · 5952 bytes
- C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-ROOT-SCRATCH-INPUTS-01.json · SHA256 271f0d3a4892f65fcfba33106bba242e5457201b47ad877ad8f11869b0f4f3f2 · 1381897 bytes
- C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-SCRATCH-ANCESTOR-INPUT-CHECK-01.json · SHA256 02258df36c4891e21d96e9aa4c30632f3ce43cca5a24c69cd11839954ed9d7a9 · 4876654 bytes
- C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-SCRATCH-ANCESTOR-INPUT-CHECK-01.md · SHA256 626700b9d4c3e8ab4170936249b25ff5c47073d596514464e02c7b044e051018 · 1182 bytes


Input count reconciliation and CT disposition (mandatory accompanying reads):
The immutable scratch JSON's selector walk reaches27156 files and4680 descendant directories. Exactly five existing regular CRM/TestResults TRX files are excluded by the real selector walk. Root's unpruned inventory reaches27161 files and4681 directories INCLUDING the worktree root;4680 descendants. No excluded child directory/reparse/input discrepancy exists. The earlier concise supplement MD used the unpruned totals as its walk totals; its prose-only mistake is explicitly corrected by the create-new note below. JSON/hash/results remain unchanged. Read and preserve the original and correction together, without weakening the zero-gap condition.
- C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-SCRATCH-ANCESTOR-INPUT-CHECK-01-CORRECTION.md · SHA256 53b58335031568a6e56f3666f6c33f116ebb7471ba8ace0c085085203208b8a8
- C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-ROOT-INPUT-DISPOSITION-01.md · SHA256 8c0b1c18f1b25674ee258744212f404aabf4c6d50fd1190214d39a181a8fb695

3. External raw inputs are mandatory. From G's AUTHOR-INPUT-PINS.json read/hash EVERY external_original_artifacts entry and preserved_final_binaries exactly, including author handoff/121123B manifest/81-file index, source02+proof, normalGREEN review+proof, target/fullTRX and Root remeasurement. Read manifest/index-linked raw argv/env/exits/build/observer/TRX/cleanup receipts; pin summaries are not substitutes. Author manifest4f5e461996e9916f17a83c5c0a71501f396c35b74478aff35c1307f6f18ca1f0, index31e28157f3b26485d1d864ecbce678d0a5f198ff96c97429c345c78441964e44; normalGREEN review060965f29c40b01872698865e425485f0fd64892e73af6bd880c529aa9792818/proof02f90e85e9a3d1e7bbc1a5895e82a0d44726eb3f5b226fbcde9983b4f85d8edd is UYGUN ONLY normalF. Target03TRX2afea5033708bc59380f6360e3e7b0c5799057bcdb1eb8cadcf058d2494543f6=1Passed/test0known0. CommonfullFTRX6360adbfcdc42a86839575e741a7e5c27663319e7f70e8026b03b6990ce8d19b=456uniquePassed/exact35subset/0fail0skip/test0known0. DLL2ee23ec1680963caa97237b23d893c92fcbf4f40f1bc6401cc7621070f7ce89c/PDB5bcb1ca6e6b95aff251b70d7078d9ca5ad250a7069042642bbef8423d55964c4 are preserved reference binaries, not reused for fresh scratch tests. Some35 rows are InMemory; no35mongodstart claim. Reference archive439bac5d4e6dae4ca1758ae6da8521c59e2724663dcb567d68a1792c36e93ee5/source-pins entrybf959e19588431f95eb0f35ae08fcabd4d6a1383124812338d0d288164b24c1d holds exact456/35 arrays. SHA sortedUTF8LF+trailingLF=dc1e908416fd449020a9abcae0ff0f02671ba54e8bf36a9e065051ad912e4adb. CommonGREEN remainsF, supported by actual inputequality, not relabeled G-run; no full456×8/separate35suite.

Tam literal yürütme sözleşmesi:
Read the COMPLETE external JSON C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-EXECUTION-MATRIX-01.json, actualSHA4d781503699cf5a1c67e33dc44bcaa353d6253da9fa711ebf2332571e061229e/72539B, before preparation and rehash before runtime. Its eight complete records—not abbreviated command templates—are the literal argv/env/path contract. Read all version_argv_once_only/tool_pins/Git_child_sanitizer_reference/offline_NuGet_Config_UTF8 and EVERY case.child_env_delta/restore_argv/stages.red/stages.restore-green build_argv/test_argv/classifier_argv/actual_TRX_path. Pass each stored array directly with shell=false/ArgumentList and actual case cwd, without aliases/substitution/join/eval; loggersemicolon stays ONE argument. No hidden arguments or extra routine SDK/API/Gateway/full-suite calls. Version exact once, only after MEASUREMENTGO, must return8.0.428:
["C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe", "--version"]
Every matrix path/branch is already Root-created, not an instruction to create a worktree. Actual cleanG/7rawFinput comparisons/reparse0/no untrackedignoredshadow are recorded; recheck before mutation. Table:

|Case|Actual worktree|Actual branch|Actual private output|Fixture/Mongo expectation|
|---|---|---|---|---|
|NEG01|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-01/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-01|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01/neg01|0/0|
|NEG02|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-02/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-02|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01/neg02|0/0|
|NEG03|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-03/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-03|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01/neg03|0/0|
|NEG04|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-04/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-04|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01/neg04|0/0|
|NEG05|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-05/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-05|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01/neg05|actual own fixture positive create/delete/finalAbsent/0|
|NEG06|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-06/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-06|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01/neg06|actual own fixture positive create/delete/finalAbsent/0|
|NEG07|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-07/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-07|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01/neg07|actual own fixture positive create/delete/finalAbsent/0|
|NEG08|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-08/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-08|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01/neg08|actual own fixture positive create/delete/finalAbsent/0|

No Git writes/refs/index/worktree creation/removal. Genuine .git/CallerFilePath root; no GIT_DIR/WORK_TREE/INDEX_FILE/fakeRoot/alternates/read-tree/update-ref/force/reset/clean/PathMap/#line/manualPDB/symlink source spoof. Readonly sandbox/quoting corrections are not runtime retries or mutant RED.
Matrix child_env_delta preserves genuine USERPROFILE/HOME/LOCALAPPDATA/APPDATA/SystemRoot, portableSDK/envflags and existing DITEN_TEST_MONGOD; changes only case private TEMP/TMP/CLIhome/HTTPcache/scratch. Before childcopy sanitization assert exact21GIT_CONFIGnames/count10/KEYvalues from pinned R2-CHILD-ENV-PREFLIGHT.json; remove21 only from childcopy, never log VALUEs, retain GIT_PAGER. No Environment.Clear/privateprofile/S86nativepreSDK/PATH/globalenv/config/cert/feed/cache mutation/install/download. Existingreadonlycache7578/c53a8769a8212c1b97fcc1d36380a8e81e5577b36cb193be709a3fb1873a3ad8: use actual offline_cache algorithm in ACL-PREP-WIN-R1-READONLY-ENV-01.json (sorted ordinalPOSIX fileSHA+twoSpaces+decimalbytes+twoSpaces+relativePath+LF, UTF8 SHA256). Verify before and after completion/STOP, not count-only. Output roots were absent atmatrix creation; create-new only after properphaseGO, no failedpath reuse. Compile normalbin/obj in truecaseworktree, no relocation.

Eight cases and expected assertions:
Use G CASE-SPEC.json Git-LF SHA25660f2102cec04189fad1bcd12de40e7148714c7dc19ca2fc100964eb1829e16aa; actual scratch CRLF RAW SHA256acdbc8c17697d660a5c3ca628e9324d2acd967d1135c0be6087dee5f9d0278c5. Preserve the respective actual encoding and verify both forms; read full original_LF/replacement_candidate_LF/occurrence1/sourceRAW+LF/expectedassertion data, preserve original exactRAW bytes before any mutation. Boundary file/expectedassertions are read-only. Only harness/host named spans may change. A=Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_launch_arguments_follow_the_host_platform_without_weakening_isolation; B=Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_test_harness_refuses_port_27017_and_fails_without_mongod; C=PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory (all fullnames begin Diten.PvgService.Api.Tests.; matrix contains full literal filters).
NEG01 harness216 conditionalWindowsflag removed→A207 WindowsDoesNotContain. Unix/allotherisolationargs retained.
NEG02 harness218 onlyUnixflagAdd dropped→A208 UnixContains; Windowsabsencepasses. PureWindowsparameterbranch, notUnixruntime.
NEG03 harness51 ONLYsecondfullyqualified/existenceguard removed→B243 relative"mongod" Throws. Null/whitespacefirstguard/ports unchanged; missing246 is laterunreached, notsecondRED.
NEG04 harness62 ONLY27017guard removed→B233 firstexplicit27017addressThrows. Puremethod; no connection/listener/mongod27017. Range/parser unchanged.
NEG05 host1899 ONLYphysicaldeny SetAccessControl(acl)→_=acl→C1900 realdirectoryThrows fails becauseaccessible; scannerassert not reached, finallymustnotmask.
NEG06 host2296 ONLYscannerIgnoreInaccessiblefalse→true→C1901 scannerThrows fails whilephysicaldeny anddirectoryexactUnauthorizedAccessException stayreal. Before/afterpositives/restore unchanged.
NEG07 host1911 ONLYnewin-memoryCommonAce in actualAfter fromgenuinereread1909→sameRawAclEqual2007 onrealpair. Original/controlbits/syntheticvectors unchanged; noOSACLwrite. NullDACL/setup/otherassertion STOP, nofallbackmutation.
NEG08 host1911 ONLYgenuinerereadProtectedbitXOR beforeactualAfter→sameControlFlagsTrue2010–13 onrealpair. DACL/AI/otherbits/original/vectors unchanged; noOSACLwrite. pairIndex0mustpropagate, notsyntheticexpectedrejection.

Review actualF/G source invariant: realpairFIRST and fourindependentbinaryseedAIvectors use ONEphysicalDACL/ControlFlagsblock1996–2013. ExactfullDACL/presence/null-empty; nonAIflagsequal, onlyAI0→1exception; vectors0→0/0→1/1→1accept and1→0reject SAMETrueException/marker/currentmethodIL→associatedPE/PDB→uniquepositivesourcepoint→actualRAWchecksum; missingretfailsPVG_ACL_AI_REJECTION_MISSING. No alias/copiedcomparator/newtest/helper/vectorOSwrite/ninthmutant. Never weaken this compiledsourceguard. Every fresh mutant AND restored build binds its own actual source RAW checksum, loaded/compiled PE identity, associated portable PDB identity and PDB Document checksum, current static sequence-point/source-span map, and actual test DLL storage. These build/source bindings do not claim that a frame was observed during a successful test. ONLY the intended failing RED requires its actual ErrorInfo/exception stack and the current compiled assertion source/IL mapping; source line shifts are real and fixed F line/IL/DLL reuse is forbidden. Restore-GREEN instead requires exact original RAW source/all input equality, freshcompile0, its fresh PE/PDB/source association, same named target1Passed/0Failed/0Skipped, correct actual TRX test storage and test0/productionknown0 with cleanup. A successful TRX need not contain a StackTrace; do not invent one, infer a dynamic frame from static PDB metadata, add instrumentation/tests, or throw an artificial exception to manufacture it. The existing ACL body's internal expected AI1→0 rejection witness remains unchanged and must pass in C; it is not an exported successful-run stack for A/B/C. FinallyRED7/8 alone does not establish earliertryPASS; commonF normalGREEN separately proves mandatorytry/restore/reaccess/cleanup.

Runtime protocol ONLY AFTER separateRootMEASUREMENTGO:
- SequentialNEG01→08, onegenuinecaseworktree each. CheckG/branch/clean/rawsource/inputmap/output/tool/environment; oneuniqueexactCASE-SPECdefect, no expectedassertionchange. Preserve full dirtydiff/sourceRAW+LF/hash and allunchangedinputs. Mutations never committed.
- Actual matrixrestore whenneeded, freshcompile0 beforeRED; record argv/cwd/env/rawstdoutstderr/exit/time/source/DLL/PDB/MVID/checksums. No staleDLL/manualPDB/sourcechange betweencompile/test. Only API Tests and naturalProjectReferences.
- Observer ready BEFORE each actualtestchild. Phase1prepared/audited externalorchestration uses authorobserve-test-03 passiveCIMsnapshot/TCPpolling/ownTEMPparentFSW methods, no Register-CimIndicationEvent/persistentWMI/privilege workaround/extra nativeprobes. #1–4 expect fixture0/Mongo0 (do not copyoldunconditionalfixture>0);#5–8 requireactualpvg-dl3bcreate/delete/finalabsence/Mongo0. Captureactualdotnet/testhostPID/start/image/parent, listeners/lifecycle/rawerror/ownroot events; allownedtuples/endabsence and watcherdisposal, noforeignPIDkill/byname/sharedports. Pollingmiss/shortlivedidentity/log/eventgap STOP, notemptyfinalproof. Oldobserver98/nochild remainsfailedhistory.
- EachRED exactly1namedFailed/0Skipped/actualtest1 atEXACTintendedexistingassertion; completeErrorInfo/stack/currentcompiledsource. SameactualTRX unchangedproductionknown_failures --suitepvg-api actual1/rawstdoutstderr. Setup/build/binary/start/timeout/wrongassert/skip/otherfailure/known2-3 are notRED. IntentionalRED neverGREEN/ledgerwaiver/acceptance.
- Preserve REDsource/diff/argv/exits/TRX/DLL/PDB and independentcleanup. Only ifintendedRED+cleanupvalid, restore exactoriginalGRAWbytes, verifyentiresource/treeinputequality, actualfreshcompile0, SAMEtarget1Passed/0Failed/0Skipped/test0/sameTRXknown0 withfreshobserver. Pairrestoredsource/DLL/PDB/TRX toRED andcommonFfullviaG/Finputmap. Differentrealpathbinaryhashes allowed as actualoutputs, never source spoof. No fullsuiteeachcase. Only completevalidpair advances nextcase; firstunexpected STOP preservesrawfirsterror/cleanup separately, nohiddenretry/fix/newmutation.

YAPMA: authorW/deliveryR/auxGmetadata writes; sourcefix/stage/commit/push/PR/mainmerge/earlyintegration; newtest/helper/using/package/producer/schema/ledger/items/classifier/CI; frozenout/private/raw overwrite; fakeGit/source/PDB; owner/group/SACL/parent/shared/globalACL;27017/5000/5001/5011/devDB/seed/grant/patient/operationaluse; worktreecleanup/archive. Root alone handles eventual managedarchive afterrawpreservation+verifiedintegration. Externalobserver/capture source/logs only in approvedownoutput, no repositoryhelper/resultsubstitute.

DOĞRULA: exactly8separatecompilingintendedREDtest1known1 and8exactRAWrestore/freshcompile/namedGREENtest0known0/zeroSkip; actualsource/argv/exit/TRX/DLL/PDB/assertion/cleanupcoverage; commonF456/35 identitythroughactualG/Finputequality. Separate readonlyE2 worker/CT appraises completeevidence, nottestwriter. ParentDL12E4/liveacceptance, finalUnixCI/actualM-prime/P-prime/pins/sixproducerRED/runtime remainseparatepending; oldstates unchanged.

Durma koşulları: missingindependentF/Gbinding, source/HEAD/branch/row/gate/phaseGO mismatch; unknownGitvariable/KEY/profile/globalcache drift; missingofflineSDK/cache/binary; install/download/globalconfigneed; source-scope/alias/comparator/actualpair/vectors/PE-PDB-sourcechecksum mismatch; firstunexpectedSDK/build/setup/start/runtime/timeout; wrongnamedassertion/outcome/count/skip/identity/exit/TRX/storage; classifier2/3; cleanup/FSW/CIM/TCPcoveragegap or missedshortlivedidentity/log; unexpectedMongo/foreignresource. Preserve firstrawfailure/mutantsource/diff andseparatecleanupfacts, STOP before nextcase, informRoot. No automaticretry/fix/guardwaiver or reinterpretationasintentionalRED. PreparatoryCODEGO neverpermitsMEASUREMENTruntime; absentMEASUREMENTGO means no source mutation/SDK/tests.

Rapor formatı: WP/lane/session/requested+actualmodel-effort; actualF/G/tree/branch/sourcepack/HIGH/PQG/preparationGO/observerhashreview/MEASUREMENTGO; case8rows onefault/uniqueoriginal/diff/sourcehash/freshbuild0/REDtest1known1/REDactualexpectedassertion/currentPDBchecksum+exceptionstack+IL/exactRAWrestore/freshbuild0/GREENtest0known0/cleanup; exactmatrixargv/env/cwd/exits/log/TRX/DLL/PDBhashes; commonF456/35/G-Finputproof; ownedPID/start/image/parents/listeners/fixtureevents/absence/gaps/firsterrorseparate. No productcommit or selfVERIFIED/ACCEPTED/INTEGRATED/Done. ReadonlyE2/parentE4/Unix/producerclosure pending, historicalstates preserved. Senin PASS'in kapanış değildir.
