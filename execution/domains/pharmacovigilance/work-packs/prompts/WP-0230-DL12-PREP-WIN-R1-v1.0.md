@[.antigravity/agents/testing-agent.md]
WP: WP-0230-DL12-PREP-WIN-R1 · Prompt PVG-WP-0230-DL12-PREP-WIN-R1-P v1.0
Repository: C:/Users/epenc/.codex/worktrees/pvg-acl-win-r1/ERP-vNext-git · Branch: feature/pvg/mod-0230-acl-restore-r1 · Expected HEAD: a08c2bd49a822c931379eea43a0de62b6e5d1371 · Worktree: C:/Users/epenc/.codex/worktrees/pvg-acl-win-r1/ERP-vNext-git
Risk: HIGH · §9.1 sinyalleri: sözleşme, uyum
Görev sınıfı: ürün · Paket: execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md
İzinli yollar: services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs
Korunan yollar: .antigravity/**, AGENTS.md, execution/**, docs/**, gateway/**, frontend/**, tests/**, .github/**, services/Diten.PvgService/src/**, services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/**
Kapsanan dilim: DL-12
Model · Effort (istenen): inherited · high
Model · Effort (kullanılan): unknown; gerçek oturum ayarı teslimde ölçülür.
Task Source Row (exact text): WP-0230-DL12-PREP-WIN-R1	MOD-0230 DL-12 — neden: kod — R4 sabit kaynağında Windows SDDL restore postcondition farkı; yalnız isimli ACL testinin Windows snapshot/restore/doğrulama gövdesi; hedef1/tam456/35Mongo ve sekiz negatif, asıl INTEGRATED korunur	MOD-0230	READY	PVG CT	WP-0230-DL12-PREP-WIN	-	2026-11-27	docs/records/audits/2026-11/pvg-acl-prep-win-r1-dispatch-01/DOR.md	-
Agent Lane ID: PVG-AL-DEV-ACL-R1-01
Agent Lane Type: DEV
Target Agent / Entry Point: testing-agent
Worker session: /root/pvg_acl_win_r1_implementation; planlanan, henüz açılmadı.
Build Lane: gerçek LOCAL Windows, single-writer author. Ayrı verifier final aynı SHA'da sekiz dış mutantın sahibidir.
Depends On: WP-0230-DL12-PREP-WIN
Parallel-Safe With: aynı ürün dosyası/output/PID/port/data alanında eşzamanlı yazıcı yok; verifier author freeze sonrası ayrı scratch'ta. CT diğer alanların bağımsızlığını kendi kaydıyla ölçer.
Integration Order: author normal hedef/full GREEN + tekdosya localcommit → ayrı verifier8RED/restoreGREEN/cleanup → bağımsızE2/CTentegrasyonu → gerçekM′ → ayrı3literalP′/6producerRED/runtime.
Base Stack: N/A — Windows işi, Mac-only T2/Darwin değil; tool/cache/OS/private tuple DoR'da.
Testing-agent §17.4: akış Configuration_scan_fails_closed_on_inaccessible_directory; beklenti güncel AC45/singlephysicalassertion/fourAIvectors. Testprojesi services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj. Yeni handler/veri/delete/tenant iş kuralı yok; mevcut full API soft-delete/tenant/35Mongo regresyonu korunur.
Prompt profile: sınırlı ürün/xUnit contract-test. Yeni persistence N/A; gerçekMongo mevcut harness/süittedir.

Önce oku (sırayla):
1. execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md
2. execution/domains/pharmacovigilance/domain-config.md
3. AGENTS.md
4. .antigravity/agents/testing-agent.md
5. docs/records/decisions/2026-11/pvg-mod0230-acl-source-transition-owner-approval-01.md
6. docs/records/decisions/2026-11/pvg-mod0230-rev23-codex-review-selection-01.md
7. docs/roadmap/plans/pvg-mod0230-rev22-acceptance-revalidation-01/PLAN.md
8. docs/roadmap/plans/pvg-mod0230-rev22-acceptance-revalidation-01/SOURCES.json
9. docs/records/audits/2026-11/pvg-acl-prep-win-r1-dispatch-01/DOR.md
10. docs/records/audits/2026-11/pvg-acl-prep-win-r1-dispatch-01/discovery-report.txt
11. execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv
12. execution/approvals/approvals.tsv
13. execution/approvals/reviews.tsv
14. docs/records/audits/2026-11/pvg-acl-source-transition-01/PREPARATION-RAW.zip
15. docs/records/audits/2026-11/pvg-acl-source-transition-01/PREPARATION-SOURCE-MANIFEST.json
16. docs/records/audits/2026-11/pvg-acl-source-transition-01/ACL-WINDOWS-TEST-METHOD-PLAN-01.md
17. docs/records/audits/2026-11/pvg-acl-source-transition-01/ACL-SOURCE-TRANSITION-DISPATCH-ROUTE-REVIEW.md
18. docs/records/audits/2026-11/pvg-acl-source-transition-01/P4-PRODUCER-SOURCE.txt
19. docs/records/audits/2026-11/pvg-acl-source-transition-01/P4-SOURCE-PROVENANCE.json
20. .antigravity/rules/multi-tenancy.md
21. .antigravity/rules/security-jwt.md
22. .antigravity/rules/git-safety.md
23. .antigravity/rules/code-style.md
24. .antigravity/rules/docs-organization.md
25. .antigravity/rules/cross-module-change-consent.md
26. .antigravity/rules/configuration-safety.md
27. .antigravity/rules/logging-observability.md
28. services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs
29. services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgMongoTestHarness.cs
30. services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgPersistenceBoundaryScanTests.cs
31. services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj
32. scripts/known_failures.py
33. tests/known-failures.tsv
34. tests/known-failures-items.json
35. .github/workflows/service-tests.yml

Sözleşme yüzeyleri:
- API: N/A — endpoint/DTO/host/store/config/route değişmez.
- İzin: N/A — JWT/RBAC/permission/tenant/seed/grant değişmez; ACL yalnız privatefixture.
- Test: «public void Configuration_scan_fails_closed_on_inaccessible_directory()» (services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs:1850)
- Sabotaj: «PVG_ACL_CONTROL_FLAGS_DIRECTION» (execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md:67)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-11/pvg-acl-prep-win-r1-dispatch-01/discovery-report.txt@6a334303c787406b6a4357f6e4f18cbeea7b769a · sha256 9227163dfe748e294908b9a9ed53008a3820ad634d370549f0b403a8a63c3a17
Keşif kararı 1: parent — Blueprint_Data mevcut canonical MOD-0230 Case Intake & Triage / Safety Cases kimliğini doğrular; yeni MOD/FU kimliği gerekmez.
Keşif kararı 2: parent — Registry aynı MOD-0230 ready-for-dev kimliğidir; yeni alias/mükerrer kayıt önerilmez.
Keşif kararı 3: parent — 493ref aynı canonical paket yolunun sürümleridir; eski/TBD künyeler yeni pack/sahip ataması değildir. Güncel1d4 packSHA0fe3f57a.../owner PVG paket sahibi ayrı okunmuştur; rol adı doğrulanmış insan kimliği değildir.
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
Keşif kararı 29: parent — Mevcut DL-12 parent IN_PROGRESS ve E4 alt sınırı korunur; R1 E2 hazırlığı parent ACCEPTED/Done sağlamaz.
Keşif kararı 30: parent — Asıl Windows hazırlığı INTEGRATED ve yeni WP-0230-DL12-PREP-WIN-R1 için exact depends_on kaynağıdır; asıl durum geri alınmaz, yeni MOD/FU/kimlik icat edilmez.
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

NE: Yalnız isimli metodun Windows snapshot/restore/doğrulama gövdesini uygula. Kaynak/scope/preflight kanıtı, normal hedef1/full456/35Mongo ve classifier0 üret; izinli tekdosya normal localcommit'i Root'a teslim et. Author sekiz mutantı yürütmez; independentverification pending der, Done/Accepted demez.

NEDEN: R4 SDDL restore postcondition farkıyla BLOCKED kaldı; finally önceki try assertion'ını maskelemiş olabilir. Owner3af4/provider9a2 ve sonpack0fe3/domainb365/PLAN73e7/SOURCES7449 geçerli; iki CodexUYGUN ve actual1d4 pack check--deferred0 vardır, insanmerge adımı PR'da bekler. Bu packagecheck0 R1dispatch değildir; exact B/row/sourcepack/independentHIGHprompt/normalregistered0/RootGO şarttır. Eski kırmızı yalnız tekrar üretmek için koşulmaz.

NASIL:
- Final branch/HEAD/clean/TaskSourceRow/sources/DoR ile gerçek gate/GO bağlarını karşılaştır; beklenen finalHEAD tokenı kalırsa veya actualrow yok/farklıysa DUR. Gerçek managed W'nin kendi.git dosyasını kullan; GIT_DIR/GIT_WORK_TREE/GIT_INDEX_FILE/fakeindex/fake.git/alternates/read-tree/update-ref/overridehelper yok. Eski WIP/patch/395/6grup7subrun/producerwrapper uygulanmaz.
- İzinli tek dosyanın yalnız Windows gövdesi. İmza/attribute/using/helper/ScanFixture/scanner/Unix/outercleanup ve dosyanın kalanı byte eş kalır. Referans1d4'te metot1850–1939/Windows1858–1912; final sınır gerçek source'dan ölçülür. Yeni helper/metot/test/theory/using/paket/framework/PInvoke/genelACL aracı yok; gerekirse mevcut.NET8 türleri gövdede tam adlarıyla.
- Deny öncesi bağımsız binary Access snapshot, finally yalnız Access restore. DACL present/null/empty/tümorderedRawAcl binary: revision/ACEcount/type/order/SID/mask/inheritance/propagation/object/opaque eşit. ControlFlags exact veya yalnız AI0→1;AI1→0/protected/AR/present/defaulted/diğerbit farkı ret. Set-sort/effective-rights-only/blanketAI-AR-Pmaskesi yok. Owner/group/SACL/parent/shared/globalACL/restorehakları değişmez.
- Gerçek snapshot/re-read önce tek fiziksel tamDACL+ControlFlags assertion bloğundan geçer; gerçek hatası özgünassertion/stack'le dışarı çıkar, sentetikret diye yakalanmaz. Aynı gövde döngüsü AYNI bloğu dört zorunlu binary descriptor çiftinde kullanır:AI0→0,0→1,1→1kabul;1→0ret. Her çift/dizi/RawAcl gerçekpair ve diğerlerinden bağımsız, aynıAccessseed'den;AI dışı tüm bit/DACL aynı, yalnız tanımlıAI farkı blok öncesi kanıtlanır. Vektörler OSACL'ine yazılmaz, gerçekpair değiştirilmez. Kopya karşılaştırma/ayrıvalidator/gerçekpair'eözelbaşkadal yok.
- TekControlFlags Assert.True tanığı PVG_ACL_CONTROL_FLAGS_DIRECTION; kabul bağıntısı AI dışı bitler eşit ve(özgündeAI0 veya geriokumadaAI1).1→0'da yalnız bu AYNI assertion'ın Xunit.Sdk.TrueException sonucu+tanık+actualcompiledassertion source/stack bağı beklenenrettir. RawAcl assertion/başkaexception/setup ret değildir;retgelmezse PVG_ACL_AI_REJECTION_MISSING namedtesti düşürür. Gerçekpair/diğerüçvektörde herexception failure;finally/reaccess/cleanup yutulmaz. Dörtvektör yeni testkimliği/teorisatırı/dokuzuncuderlenenmutant değildir. İkiyönAImaskesi1→0retiniüretmezve namedGREEN olamaz.
- Private nonreparse ScanFixture/locked/currentSID ListDirectory-only nonpropagating deny gerçekkalır. AynıJSON denyönce/restore sonrası gerçeklisting/scanner'da görülür; enumeration ve aynılockedscanner exact UnauthorizedAccessException. Windows ThrowsAny/skip/return/mockdenial/IgnoreInaccessible yok. Restore/re-read/reaccess/fixtureDispose sonrası ownrootremoval ve ilkerror/cleanup ayrı ölçülür; vektörler bunları ikame etmez.
- Committed docs/records/audits/2026-11/pvg-acl-source-transition-01/PREPARATION-RAW.zip SHA439bac5d4e6dae4ca1758ae6da8521c59e2724663dcb567d68a1792c36e93ee5 / entry ACL-WINDOWS-TEST-METHOD-PLAN-01.source-pins.json SHA bf959e19588431f95eb0f35ae08fcabd4d6a1383124812338d0d288164b24c1d gerçekgirdidir;archive+entryhash doğrulanıp456unique displayname/35Mongo listesi bellekte okunur. Root actualreferenceTRXeb7947809ffda8d77a19305bc59d0f4fbc2e9c2e06bf8e660e51933eea964d6c ile exacteşlik ölçtü. Yeni reporeferenceJSON/helper yok; eski reference yeni adayın sonucu değildir.
- Privateoutput C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-win-r1-01; Root TestPathFalse ölçtü. tmp/dotnet-home/nuget-http-cache/nuget-scratch/empty-feed/results/target/results/full/logs/evidence burada create-new;failedalan tekrar kullanılmaz. Derleme W normalbin/obj altında, relocation/reporootfake yok. Bu taslak privatealanı oluşturmadı.
- Ordinary child normalgenuineOS ortamından; USERPROFILE/HOME/Local/Roaming/SystemRoot elle taşınmaz/değişmez. Environment.Clear/privateprofile/nativeS86preSDK yok. Childdelta aşağıdadır;globalenv/PATH/cert/config/feed/cache içeriği değişmez.21credential GIT_CONFIG enjeksiyonu varsa yalnız R2exactölçütlüchildkopyadan çıkarılır,VALUEyazılmaz. Cache/HTTP/scratch özelde, NUGET_PACKAGES mevcut readonlycache'dir.
Child environment delta:
{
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
  "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-win-r1-01/tmp",
  "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-win-r1-01/tmp",
  "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-win-r1-01/dotnet-home",
  "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-win-r1-01/nuget-http-cache",
  "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-win-r1-01/nuget-scratch"
}
NuGet.Config private yeniUTF8 tam içerik: <configuration><packageSources><clear/></packageSources><fallbackPackageFolders><clear/></fallbackPackageFolders></configuration>
- Portable8 C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe SHAd20cc5cd62faf6a593a19149cb7b6ecd7d3ce7b06c19e6682767eb09e83ff6a2; nativepwshC:/Program Files/WindowsApps/OpenAI.CodexPrimaryRuntime.v26-1123-915-0_26.1123.915.0_x64__3k8sg7r9htsxt/dependencies/native/powershell/pwsh.exe SHA2a6769a3330dc1084d0154bfde7d164ab750ca7f700f313f9d417c1be78b2233; DITEN_TEST_MONGOD=C:/Users/epenc/Documents/Codex/2026-09-29/https-github-com-bestepullukcu-alt-erp/work/ERP-vNext-main/.tools/mongodb/mongodb-win32-x86_64-windows-7.0.43/bin/mongod.exe,65378304B/SHA4c77acf7b6dadc4222a00239bda820ad74e8ff7382e1069fd1e150a522ad5003. Ambientdotnet değil absoluteportable8.0.428. Receipt64bit/genuineprofiles/cache7578files/28directpackage/listener0 anlıkbytekanıtı; runtime/restore/transitive başarı değildir, author başlangıçta yenidenpin/ownisolation kontrol eder. SDKdotnet.dll'de first-runflagliteralpresence runtimebaşarı değildir.
- Aşağıdaki gerçek literalarrays shell=false/ArgumentList ile,cwdW;semicolonlogger TEKelemandır. Shellstring/join/eval veya yeni guard/producer/override wrapper yazma. Normal süreci değiştirmeden literal argv/env/exit ölçen orchestration yalnız dış private çıktı alanında olabilir; assertion, kaynak, araç veya sonuç yerine geçmez. P4MakeBuilds839–844tarifi yalnızAPI Testscsproj için;API/Gateway ayrı rutinrestore/build/suite yok,normalProjectReferences dışında kapsamgenişlemez. Emptyfeed/config/privateoutput yalnız buözelkök;workload/install/download/first-rundevcert/globaltool/globalcachewrite ihtiyacı STOP.
Literal argv arrays; only actual registered gate0 plus Root GO after:
version: ["C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe", "--version"]
restore: ["C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe", "restore", "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj", "--configfile", "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-win-r1-01/NuGet.Config", "--source", "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-win-r1-01/empty-feed", "-p:RestoreAdditionalProjectSources=", "-p:RestoreFallbackFolders=", "--packages", "C:/Users/epenc/.nuget/packages", "--disable-parallel", "-p:NuGetAudit=false"]
build: ["C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe", "build", "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj", "--no-restore", "--disable-build-servers", "-c", "Debug", "-p:UseSharedCompilation=false", "--nologo"]
target: ["C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe", "test", "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj", "-c", "Debug", "--no-build", "--no-restore", "--disable-build-servers", "--filter", "FullyQualifiedName=Diten.PvgService.Api.Tests.PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory", "--logger", "trx;LogFileName=acl-target.trx", "--results-directory", "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-win-r1-01/results/target"]
full: ["C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe", "test", "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj", "-c", "Debug", "--no-build", "--no-restore", "--disable-build-servers", "--logger", "trx;LogFileName=api-full.trx", "--results-directory", "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-win-r1-01/results/full"]
target_classifier: ["C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe", "-B", "scripts/known_failures.py", "check", "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-win-r1-01/results/target/acl-target.trx", "--suite", "pvg-api"]
full_classifier: ["C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe", "-B", "scripts/known_failures.py", "check", "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-win-r1-01/results/full/api-full.trx", "--suite", "pvg-api"]

YAPMA: Windowsgövde dışı kaynak/using/helper/fixture/scanner/Unix;src/host/store/DTO/config/auth/Gateway/Web/CI/ledger/items/queue/pack/domain/approval/PS1yazımı yok. Shared27017/atanmış5000/5001/5011/developmentDB/yabancıPID yok; ownrandomloopbackMongoPID-start-image-port-private-data/log/replicaset/transaction/testDB/tenant/cleanup korunur. Geneldevrunbook start/kill/seed/sabittenant kapsam dışı. FrozenP4/M/M1M2M3/out/private/TRX/DLL/log korunur. No newdomainhashguard/schema/seed/grant/gerçekhasta/operasyon/yıkıcıGit/push/PR/mainmerge/worktreecleanup.

DOĞRULA:
1. Gerçek finalB/TaskSourceRow/clean/sourcepack/HIGHprompt/normalregisteredgate0/RootGO sonrası authorpreflight. Packageapproval0/READY veya buDRAFT dispatch değildir. Portable--version8.0.428;tekprojectoffline restore0/freshbuild0;DLLhash/zaman/source/rawLF/dirtydiff bağları. Eski bilinenfail yenidenbaselinekoşulmaz.
2. Düzeltilmişfinaladay hedefbirkez:exact1Passed/0Failed/0Skipped/test0/aynıTRX classifierpvg-api0. Aynıdeğişmeyenkaynak/DLL fullbirkez filteryok;456uniqueexacttest-teoridisplayname,456Passed/0Failed/0Skipped ve35Mongo tektekPassed. ActualfullTRX classifier0 yanında count/identity/skip/abort/storage/source/DLL bağları ayrıölçülür. Known0 kendi başına testPassed demek değildir;classifier/TSV/items sourcepack'tedir ve değişmez.
3. Normalkanıt/scope/cleanupuygunsa tekizinlidosyaexplicitstage;stagedliste+TAMdiff/diffcheck0/onlyWindowsbody/sameUnixhelperusing doğrula;normaltek localcommit vecommit/tree/testblob/rawLF/DLL/TRX/argv-exithash/clean manifestiRoot'ateslimet. Authorverificationpending der,Done/Accepted/VERIFIED/INTEGRATED demez. Sonuçözetinde8mutant henüzölçülmedi açık kalır.
4. AYRI VERIFIER teslimönkoşulu,author çalıştırmaz:Root frozenaynıfinalSHA'yıverir. Sekizayrırealscratch/tekmutasyon/freshcompile0 veortakfinalfullGREENhash bağı:1Windowsnounixsocketkoşulsuz→Pvg_mongo_launch_arguments_follow_the_host_platform_without_weakening_isolation Windowsassertion;2Unixflagdrop→aynıtest Unixargassertion(Unixruntime değil);3ResolveBinarymissing/relativekorumadrop→Pvg_mongo_test_harness_refuses_port_27017_and_fails_without_mongod binaryrefusal;427017/defaultguarddrop→aynıMongosafetyportassertion,devMongobağlantısıyok;5denyremove→ACLnamedtest gerçekdirectoryUAönkoşulu;6denykorunmuş/scannerfailopen→sameACL exactscannerexception;7gerçekre-read foreignACE/accessmask→aynıortakblok fullorderedRawAclassertion;8gerçekre-read wrongprotectedbit→aynıortakblok nonAIControlFlagsassertion. DörtMongo/arg veortak5/6düşmez;toplam8,vektörler9'uncumutant değildir. Source'daki missing/relative/existence/fullyqualifiedretler korunur,combined/maskedRED/eski7subrunikamesiyok.
5. Verifier hercaseactualnamedintendedassertionFAIL/test1+aynıTRXknown1hamstdout/stderr/exit alır;exactfinalsource'arestore/freshcompile0/samenamedtargetGREENtest0+known0/0skip ölçer. Fullsuite hercase tekrarlanmaz;ortakfullGREEN+herrestoreGREEN/RED/sourcehashçifti bağlanır. Actualcompiledsource/PDB/stack veexpectedassertionbağı;fake-source/fixedlinekanıtı yok,mutantlinekaymasıbaşkaassertion'ıintendeddiye maskelemez. AI1→0 onlysameTrueException/marker/actualsource-stack;setup/compile/binary/start/timeout/ilgisizfail/yanlışassertion/skip/missingexit/known2-3 REDdeğilSTOP;ilkuygunsuzsonrasıotomatikdevamyok. IntentionalRED ürünGREEN/ledgerwaiver değildir.
6. Author/verifier ownMongoPID-start-image/port/data/log veACLfixture-root gerçekcleanup,ilkerror/cleanup ayrımınıkorur,yabancıPIDöldürmez. Bağımsız8case tamamlanmadan teslim/kapanışuygun denmez;authorlocalcommit araverificationpendingteslimidir. E2teknikentegrasyon DL12E4/liveACCEPTED değil;old6ACCEPTED/DL12IN_PROGRESS/R4BLOCKED/producerACCEPTEDtemsilboşluğu korunur.
7. FinalUnix existingservice-tests pvg-api/ubuntu22.04target+unfilteredfullsamejob/runattemptTRX/checkoutlog/finalH/baseB/actualC;syntheticM'deHdirectparent/treeM==treeH;normalPRsourceeşliğikanıtlanamazsa ancakmevcutyetkiliunfiltereddispatchC==H. PendingUnix finalmerge/DONE'uengeller,buWindowsişinin kendidispatchönkoşulu değildir. Bu prompt yeniCI/push/PR/dispatch izni vermez. M′/tree/test/pack/domain gerçekçıktı;ayrılaterbinding/3literalP′/6producerRED/exactruntime buauthor/verifier işi değildir.

Durma koşulları: FinalHEADtokenıkalması;actualrow/branch/HEAD/clean/sourcehash/DoR/gate0/RootGO uyuşmazlığı;Windowsbodydışıyazım;vectoralias/ikinciblock/yanlışexception/source-stack bağı;AIistisnadışıACE/bit;offlineSDK/cache/Mongo/OSprofile/ownisolationeksikliği;sharedcert/config/cachewrite/kurulumihtiyacı;unexpectedfailure/skip/count/identity/TRX/DLL/exit/cleanup/sızıntı. İlkkanıtlaDUR veRoot'araporla;scope/guard/threshold/ledger/kimliküretipilerleme.

Rapor formatı: WP/lane/session/actualmodel-effort;baş/sonHEADbranchWTclean;Windowsbodydiff/korunmuşUnixusinghelperscanner;singlephysicalassertion/fourindependentvectors/marker-source-stack;archiveentry-referenceidentity;portabletools/childenv/privatepaths/actualargv-exit-log-TRX-DLLsourcehash;target1/full456/Mongo35/known0;ownACLdenyrestore-reaccess/fixtureMongoPIDportdatacleanup;tekdosyalocalcommit;pendingindependent8REDrestoreGREEN/Unix/laterproducer-runtime. SeninPASS'inkapanışdeğildir(K13);CTbağımsızE2/kabulayrıdır.
