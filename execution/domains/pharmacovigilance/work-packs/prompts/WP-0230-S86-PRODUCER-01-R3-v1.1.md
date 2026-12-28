@[.antigravity/agents/testing-agent.md]
WP: WP-0230-S86-PRODUCER-01-R3 · Prompt PVG-WP-0230-S86-PRODUCER-01-R3-P v1.1
Repository: C:/Users/epenc/Documents/Codex/2026-09-29/https-github-com-bestepullukcu-alt-erp/work/ERP-vNext-git · Branch: feature/pvg/mod-0230-s86-producer-r3 · Expected HEAD: 6778706acc04b05ed1f9d71128f27309cb8e12d3 · Worktree: C:/Users/epenc/.codex/worktrees/pvg-s86-producer/ERP-vNext-git
Risk: HIGH · §9.1 sinyalleri: denetim, uyum, yetki, kiracı, gateway
Görev sınıfı: yönetişim · Kapsam kaydı: docs/records/decisions/2026-11/pvg-mod0230-s86-producer-r3-method-scope-01.md
İzinli yollar: docs/records/audits/2026-11/pvg-s86-rev22-verification-01/scripts/measure-native.ps1
Korunan yollar: .antigravity/**, AGENTS.md, services/**, frontend/**, gateway/**, scripts/**, tests/**, execution/**, .github/**, docs/guides/**, docs/roadmap/**, docs/records/decisions/**, docs/records/audits/2026-11/pvg-s86-dispatch-01/**, docs/records/audits/2026-11/pvg-s86-producer-r1-dispatch-01/**, docs/records/audits/2026-11/pvg-s86-producer-r2-dispatch-01/**, docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/**
Önce oku:
1. AGENTS.md
2. .antigravity/agents/testing-agent.md
3. .antigravity/rules/git-safety.md
4. .antigravity/rules/multi-tenancy.md
5. .antigravity/rules/security-jwt.md
6. .antigravity/rules/code-style.md
7. .antigravity/rules/docs-organization.md
8. .antigravity/rules/cross-module-change-consent.md
9. .antigravity/rules/status-reporting-and-evidence.md
10. .antigravity/rules/dev-runbook.md
11. .antigravity/rules/configuration-safety.md
12. .antigravity/rules/logging-observability.md
13. docs/records/decisions/2026-11/pvg-mod0230-s86-verification-approval-01.md
14. docs/roadmap/plans/pvg-mod0230-rev22-acceptance-revalidation-01/PLAN.md
15. docs/roadmap/plans/pvg-mod0230-rev22-acceptance-revalidation-01/SOURCES.json
16. docs/records/audits/2026-11/pvg-s86-dispatch-01/DOR.md
17. docs/guides/operations/control-tower-operating-card.md
18. docs/guides/operations/control-tower-sop.md
19. execution/domains/pharmacovigilance/domain-config.md
20. execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md
21. execution/domains/pharmacovigilance/work-packs/scripts/dl3_host_smoke.sh
22. execution/domains/pharmacovigilance/work-packs/scripts/dl8_gateway_smoke.sh
23. execution/domains/pharmacovigilance/work-packs/scripts/dl4d_options_smoke.sh
24. scripts/run_record.py
25. scripts/known_failures.py
26. services/Diten.PvgService/src/Diten.PvgService.Api/PvgServiceApiHost.cs
27. services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs
28. services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceHostEnvironmentTests.cs
29. services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceRuntimeApprovalTests.cs
30. services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgCaseIntakeOptionsTests.cs
31. services/Diten.PvgService/src/Diten.PvgService.Api/PvgCaseIntakeTriageEndpoints.cs
32. services/Diten.PvgService/src/Diten.PvgService.Domain/RegPvBase/PvgIntakeOptionSets.cs
33. gateway/Diten.ApiGateway/Program.cs
34. gateway/Diten.ApiGateway/ocelot.json
35. docs/records/audits/2026-11/pvg-s86-dispatch-01/DOR-UPDATE-02.md
36. docs/records/audits/2026-11/pvg-s86-dispatch-01/DISCOVERY-METHOD-REVIEW.md
37. docs/records/decisions/2026-11/pvg-mod0230-s86-producer-r1-scope-01.md
38. docs/records/audits/2026-11/pvg-s86-producer-r1-dispatch-01/DOR.md
39. docs/records/audits/2026-11/pvg-s86-producer-r1-dispatch-01/DOR-UPDATE-01.md
40. docs/records/audits/2026-11/pvg-s86-dispatch-01/PRODUCER-STATIC-REVIEW.md
41. docs/records/audits/2026-11/pvg-s86-dispatch-01/PRODUCER-CT-DISPOSITION.md
42. docs/records/audits/2026-11/pvg-s86-dispatch-01/PRODUCER-AUTHOR-RESPONSE.md
43. docs/records/audits/2026-11/pvg-s86-rev22-verification-01/scripts/measure-native.ps1
44. docs/records/decisions/2026-11/pvg-mod0230-s86-producer-r2-method-scope-01.md
45. docs/records/audits/2026-11/pvg-s86-producer-r2-dispatch-01/DOR.md
46. docs/records/audits/2026-11/pvg-s86-producer-r2-dispatch-01/METHOD-REASSESSMENT.md
47. docs/records/audits/2026-11/pvg-s86-producer-r2-dispatch-01/DOR-UPDATE-01.md
48. docs/records/audits/2026-11/pvg-s86-producer-r2-dispatch-01/DISCOVERY-RESUME-PROOF.json
49. docs/records/audits/2026-11/pvg-s86-producer-r1-dispatch-01/PRODUCER-STATIC-REVIEW.md
50. docs/records/audits/2026-11/pvg-s86-producer-r1-dispatch-01/PRODUCER-CT-DISPOSITION.md
51. docs/records/audits/2026-11/pvg-s86-producer-r1-dispatch-01/PRODUCER-AUTHOR-RESPONSE.md
52. docs/records/audits/2026-11/pvg-s86-producer-r1-dispatch-01/PRODUCER-WRITER-REPORT.md
53. docs/records/audits/2026-11/pvg-s86-producer-r1-dispatch-01/PRODUCER-P-HANDOFF-VERIFIED.json
54. docs/records/decisions/2026-11/pvg-mod0230-s86-producer-r3-method-scope-01.md
55. docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/DOR.md
56. docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/DOR-UPDATE-01.md
57. docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/METHOD-REASSESSMENT.md
58. docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/METHOD-REASSESSMENT.proof.json
59. docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/METHOD-ADOPTION-REVIEW.md
60. docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/M2-RUNNER-CANONICAL-BYTES.json
61. docs/records/audits/2026-11/pvg-s86-producer-r2-dispatch-01/PRODUCER-RUNTIME-CT-DISPOSITION.md
62. docs/records/audits/2026-11/pvg-s86-producer-r2-dispatch-01/AUTHOR-RUNTIME-01-DIAGNOSIS.md
63. docs/records/audits/2026-11/pvg-s86-producer-r2-dispatch-01/AUTHOR-SDK8-KNOWN-FOLDER-PROOF.md
64. docs/records/audits/2026-11/pvg-s86-producer-r2-dispatch-01/PRODUCER-STATIC-REVIEW.md
65. docs/records/audits/2026-11/pvg-s86-producer-r2-dispatch-01/PRODUCER-STATIC-PROOF.json
66. docs/records/audits/2026-11/pvg-s86-producer-r2-dispatch-01/PRODUCER-P-HANDOFF-VERIFIED.json
67. docs/records/audits/2026-11/pvg-s86-producer-r2-dispatch-01/R3-PYTHON-KNOWNFOLDER-PROBE-02.json

Sözleşme yüzeyleri:
- API: N/A — Endpoint/payload/route değişmez; mevcut v3 AC8/9/10/16/34 ölçüm sözleşmesi korunur.
- İzin: N/A — Ürün JWT/RBAC/kiracı/adapter/grant değişmez; yazar süreç/SDK/native probe/HTTP çalıştırmaz.
- Test: «Her yeni gerçek TRX için» (docs/roadmap/plans/pvg-mod0230-rev22-acceptance-revalidation-01/PLAN.md:42)
- Sabotaj: «Eksik dosya, parse, SDK, build, bağlantı veya başlatma arızası bu tabanı karşılamaz.» (docs/roadmap/plans/pvg-mod0230-rev22-acceptance-revalidation-01/PLAN.md:31)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/discovery-report.txt@b23d5b11ab106bc40be9af926ac3c71fccfc81b1 · sha256 a7ba485feaa704d54da93a49d6e9e8e15d89b9dd0c098e3a90f669d891b55e3d

Keşif kararı 1: parent — Blueprint/registry aynı MOD-0230 Case Intake & Triage kimliğini doğrular. Yeni MOD/FU veya mükerrer modül yok.
Keşif kararı 2: parent — Blueprint/registry aynı MOD-0230 Case Intake & Triage kimliğini doğrular. Yeni MOD/FU veya mükerrer modül yok.
Keşif kararı 3: parent — Mevcut onaylı rev22 paket kaynak AC otoritesidir. Eski ref kopyaları ve TBD künyeleri yeni iş veya onay değildir.
Keşif kararı 4: yeni — Bu ayrı HCM ad benzerliğidir; PVG kapsamında yeni modül oluşturulmaz ve HCM kaynağına dokunulmaz.
Keşif kararı 5: parent — PVG5011 mevcut route ailesidir; bu yönetişim WP route veya Gateway değiştirmez.
Keşif kararı 6: parent — Mevcut MOD-0230 keşif/inceleme/işletim kaydı korunur. Yeni üretici bu kaydı yeniden dağıtmaz veya açık işletim onayını üstlenmez.
Keşif kararı 7: parent — Mevcut MOD-0230 keşif/inceleme/işletim kaydı korunur. Yeni üretici bu kaydı yeniden dağıtmaz veya açık işletim onayını üstlenmez.
Keşif kararı 8: parent — Mevcut MOD-0230 keşif/inceleme/işletim kaydı korunur. Yeni üretici bu kaydı yeniden dağıtmaz veya açık işletim onayını üstlenmez.
Keşif kararı 9: child — WP-0230-DL2A mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 10: child — WP-0230-DL2B mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 11: child — WP-0230-DL3 mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 12: child — WP-0230-DL8 mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 13: child — WP-0230-DL3A mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 14: child — WP-0230-DL3B mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 15: child — WP-0230-DL4A mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 16: child — WP-0230-DL3C mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 17: child — WP-0230-DL6 mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 18: child — WP-0230-DL3D mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 19: child — WP-0230-DL4B mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 20: child — WP-0230-DL7A mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 21: child — WP-0230-DL4D mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 22: child — WP-0230-DL7B mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 23: child — WP-0230-DL7B-R1 mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 24: child — WP-0230-DL7C mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 25: child — WP-0230-DL10 mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 26: child — WP-0230-DL10-R1 mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 27: child — WP-0230-DL11 mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 28: child — WP-0230-DL4E mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 29: child — WP-0230-DL12 mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 30: child — WP-0230-DL12-PREP-WIN mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 31: child — WP-0230-DL12-PREP-WEB mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 32: child — WP-0230-DL12-BE mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 33: child — WP-0230-DL12-L10N mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 34: child — WP-0230-DL12-FE mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 35: child — WP-0230-DL7-CI-VIEWS-01 mevcut tarihsel iştir; durumu/raporu korunur, bu WP o işin ürün kapsamını üstlenmez. Altı eski ACCEPTED için S-86 hatası henüz çözülmedi; parent DL12 IN_PROGRESS kalır.
Keşif kararı 36: child — Asıl WP-0230-S86-PRODUCER-01 ilk P tesliminde yedi statik kusurla REWORK oldu; eski P/ref ve ham rapor korunur. Bu satır yeniden dağıtılmaz; R1 aynı dosya için ayrı execution ve asıl kimliğe bağımlıdır.
Keşif kararı 37: child — WP-0230-S86-PRODUCER-01-R1 kesin P′ tesliminde beş dar bağ eksikliğiyle REWORK kaldı. Bu kimlik ve P′/ham rapor korunur, tekrar dağıtılmaz.
Keşif kararı 38: child — WP-0230-S86-PRODUCER-01-R2 kaynakta/altı gerçek RED’de uygun bulundu fakat ilk gerçek SDK restore ortam kusurunda başarısız, terminal REWORK. P2/ilkfailedM ve raporlar korunur; bu kimlik tekrar dağıtılmaz.
Keşif kararı 39: child — WP-0230-S86-PRODUCER-01-R3 aynı onaylı v3/tek PS1 için resolved exact yöntem kaydına bağlı yeni READY hazırlığıdır. Dört OS dizini ve native private known-folder edinim/saklama/offline bağıyla sınırlıdır; gerçek normal HIGH kapı0+CT GO öncesi kod yoktur.

Hedef ajan giriş alanları: testing-agent; Profile B / DEV, lane PVG-S86-PRODUCER-R3. İstenen inherited/high; fiilî model/effort ölçülemiyorsa unknown, iddia uydurma.

NE: Donmuş P2 c77ddc0b14eacbdc6e97379d0bcea039aa7743a0 üreticisinin yalnız Windows SDK child environment sözleşmesini aynı tek PS1 içinde düzelt. Başlangıç script rawSHA83ad4614ee4f99fb9d825aa833441fae4a33a9310f83622e862a0a936b226345/blobff5be167b4ea94c8e0d73538082d5de92cab598e değişmemiş olmalı. Dört açık OS dizini, canonical aligned özel Local/Roaming, SDK öncesi aynı gerçek child ortamında pinned Python/native WinAPI precondition ve acquisition→persist→offline bağı bu tek teslimin kapsamıdır. Yeni ürün AC’si veya ayrı helper yoktur.

NEDEN: İlk gerçek Collect09:30UTC’de SDK restore16/TOOL_EXIT_restore_api ile durdu; runner2/outside-out NuGet migration nedeniyle completed record yok. Host/test/HTTP/Session-Settings başlamadı. ProgramFiles ikilisinin yokluğu exact SDK NuGet null path1 zinciridir; ProgramData/AllUsersProfile diğer OS dizin dallarıdır. Migration SDK8 native known-folder çağrısını kullanır; .NET10 managed fallback veya yalnız kısa dizin çözüm kanıtı değildir. R2 statik ve altı gerçek RED kendi eski P’siyle korunur, yeni P için geçmez. Aynı kök nedenin iki rework turunda sürdüğü gösterilmedi; ancak R3 mekanik kuralının gerektirdiği exact çözümlenmiş reassessment kaydı vardır. Bu karar aynı mevcut insan onayının dar düzeltmesidir, yeni insan onayı veya kapı atlama değildir.

NASIL: Yukarıdaki kesin branch/ExpectedHEAD/temiz durum/sourcepack ve script Git/raw pinlerini doğrula. Kendi inherited READY kuyruğunu değiştirme veya onunla kendi kendine yetki çıkarma. Aktif CT checkout C:/Users/epenc/.codex/worktrees/pvg-ct-handoff/ERP-vNext-git içindeki gerçek registered require/PQG makbuzu, frozen input/ref tanıkları, bağımsız HIGH exact prompt incelemesi ve ayrı CT GO gelmeden yazma. Gate READY kuyruk SHAe6e46f0385b51b9573b400ddf4e1aa5fe8f8d42edf27cf7c1bf56910c9ccf834/48satırdır. Olağan READY→DISPATCHED→IN_PROGRESS gerçek CT journal geçişleri işçiye bildirilir; eski R2 kapısı/GO’su R3 yetkisi değildir. Gerekirse yalnız okuma PREFLIGHT yap, BAŞLADI gerçek UTC’yi GO sonrasında gönder. Sandbox başka checkout’u okuyamazsa dar yetkili araç kullan; ölçülmeyeni temiz sayma. Root/ölçüm M checkout’una metadata veya kod yazma.

R3 dört ayrı kapanış (her birine edinim/saklama/offline kaynak satırı ver):
1. Environment.Clear yaklaşımını koru. Yalnız PROGRAMFILES(X86),PROGRAMFILES,PROGRAMDATA,ALLUSERSPROFILE gerçek parent OS değerlerini nonempty/canonical/local-absolute/existing-directory kararıyla dar allowlist’e al ve seçilmiş güvenli değerleri bağla. Genel environment, credential/GIT_CONFIG/proxy passthrough yoktur. Gerçek OS kaynağı yerine uydurma platform dizini kullanma.
2. Canonical private profile altında gerçek AppData/Local ve AppData/Roaming oluştur; LOCALAPPDATA/APPDATA aynı dizinler olsun. USERPROFILE/HOME/CLI/TEMP özel run sınırında kalır. Gerçek kullanıcı profiline, göreli veya farklı dizine fallback yoktur. Operatör sonraki koşuda V kökünde kısa yeni PrivateParent atar; dosya/API gerçek gözleminin yerine bunu kabul etme. Başarısız eski private/run yeniden kullanılmaz.
3. İlk SDK çocuğundan ÖNCE aynı Start-Child env builder/Windows architecture/token/yetkili bağlamı kullanan mevcut pinned Python -I -B -c stdlib ctypes native çağrısı çalışır. Local GUID F1B32785-6FBA-4FCF-9D55-7B8E7F157091 ve Roaming GUID3EB685DB-65F9-4CF6-A03A-E3EF65729F3D; SHGetKnownFolderPath(flags0,token0), gerçek iki HRESULT0, tam expected canonical var-olan private yollar gerekir. Native belleği güvenle serbest bırak. Boş/eksik/yanlış/göreli/real-user yolu STOP; SDK/NuGet daha önce başlatılmaz. Parent/.NET10 GetFolderPath veya önceden hazırlanmış boolean bu karar değildir. Root prototipleri yalnız yapılabilirliktir; yeni P kendi gerçek probe’unu edinir.
4. Gerçek native child PID/parent/start/finish/exit/exe/cwd/tam argv, iki raw stream path/boy/SHA ve gerçek JSON GUID/flags/token/bits/HRESULT/path ile seçili OS env bağını mevcut indekste sakla. Aynı ortak offline karar tümünü tekrar okur; tam expected-process setinde yalnız bir probe tag, tam canonical argv ve declared cwd bağlanır; probe completion < ilk SDK start gerekir. Missing/wrong probe sayaçla kapatılamaz. İlk hatada ham deneme ve ayrı cleanup korunur. SDK/API/Gateway cwd ve mevcut restore/build/test argv değişmez; ek SDK nuget locals adımı, helper dosyası veya yeni test projesi ekleme.

V3’nin tamamı uygulanır: P ve temiz ürün M22d30cc75b75215c6efc3094cebe0ef9c0c470b6/tree4065b3e81dc01e8db8c4be608ad0c9fd5888aeb5 ayrıdır; rev22 packd208... değişmez. Gerçek M runner yeni out/stdout/stderr’i Collect’ten önce açar, completed record çocuk bittikten sonra gelir. Producer kendi runner kaydını yazmaz/yeniden etiketlemez. Yalnız atanmış yeni out değişebilir; dış özel ham dosyalar normalize path/bytes/SHA indekse ve runner artifacts bağına girer. Offline Evaluate tamamlanmış gerçek kayıtları kontrol eder, canlı GREEN üretmez. İlk source/setup/build/native/ret/HTTP/TRX/cleanup hatası STOP; sonraki şerit yoktur. Sentetik gözlem hiçbir kipte canlı kabul değildir. Dış yol equality/descendant/reparse/network/ADS ve rol/tür denetimleri ilk erişimden önce kalır.

Collect sırası DL3 host/ret/env-probe → üç mevcut sınıf gerçek filtreli TRX/iki gerçek known_failures pvg-api0 → exact dört route → DL8 iki401+byte-eşitliği → yalnız Options E4’tür.209 test kimliği/teori/outcome/Passed/skip ve Options6ad/11örnek kaynağı doğru bağlanır; eski CI yeni başarı değildir. Gerçek owned handle/CIM/PID/start/OwningProcess ve tüm ownedTCP listener’ları, Gateway’de iki hostun HTTP ön/son bağları, normal stop taze proof’u ve cleanup/gizlilik korunur. Api cwd SourceRoot, Gateway cwd SourceRoot/gateway/Diten.ApiGateway kalır. Auth/sentetik değer loga/indekse basılmaz; gerekli hassas ham kayıt özel ACL’de korunur. Geniş E4/E5, gerçek hasta/tenant/store, seed/grant/adapter/operasyon/yayın kapalıdır.

Korunan özgün yedi ölçüt (R3 dar ortam sözleşmesi bunların ve R2 bağlarının üstüne tamamlanır; özgün v3 ve eski helper davranışı korunur):
1. Tarihsel iki gerçek kaydın byte/hash/başarılı exit pini ortak kaynak kararından ayrıdır. İkisi de güncel kayıtla aynı gözlenen commit/tree ile beklenen M/tree karşılaştırmasına ulaşır; tanınan eski commit'e doğrudan ret yok. Makbuz beklenen/gözlenen iki kimliği ve gerçek ret assertion'ını bağlar. Ortak kaynak karşılaştırması olmasa bu iki RED geçerli sayılmamalı.
2. Her elde edilebilir zorunlu gözlem sonraki istek/şeritten önce aynı ortak iddialarla denetlenir; ilk hata STOP ve güvenli sahipli cleanup. DL3 hostlar ve filtreli TRX/iki ledger kapanmadan DL8 yok; route kontrolü ilk Gateway çağrısından önce; ilk anonim Gateway 401 ikinci doğrudan istekten önce; ikinci 401+byte eşitliği Options/JWT'den önce. Options'ın her tekil cevabı ve o anda mümkün karşılaştırması sonraki eylemden önce doğrulanır. 1d beklenmedik JSON üyesi, 2b/6b tam beş güvenli koda ek ad/tip, refusal logunda Now listening on veya bind arızası reddedilir (özgün dl3_host_smoke.sh:191–193,281–306,321–328). İlk ham başarısızlık ve cleanup sonucu ayrı korunur.
3. Her Gateway HTTP öncesi/sonrası hem 5000 hem 5011 gerçek handle/CIM PID/parent/start/image/DLL ve listener owner bağları doğrulanır. Her iki sahipli PID'nin TÜM TCP Listen satırları atanmış loopback/port sınırında olmalı; atanmış iki portun yabancı owner'ı ayrıca aranır. Ön ölçüm geçmezse HTTP yok, son ölçüm geçmezse devam yok. Yabancı süreç durdurulmaz veya ona istek gönderilmez. Örnekler arası kesintisiz süreklilik kanıtlanmış sayılmaz.
4. Offline tamamlanmış kayıt bağımsız bilinen tam kanonik Collect argv'siyle karşılaştırılır: mutlak gerçek pwsh, NoProfile/NonInteractive, tekil doğru kip/parametre dizisi, M/P, source/script SHA, private/reference/cache/receipt ve out/temp yolları; ek/eksik/yinelenen arg reddedilir. Gerçek DLL ve özel dosyalar diskten path/bytes/SHA ile; filtered test ve iki ledger'ın tam araç/argv/suite/TRX/exit/stdout/stderr'leri ile iki ham/arındırılmış TRX ayrı ayrı yeniden bağlanır. Güncel run/collector/direct child saatleri doğru iç içe aralıkta, collector→child gerçek CIM/tutamaç ebeveyni ile saklanır. Runner completed record'unda PID yok; uydurma PID alanı aranmaz, dış runner'ın saniye çözünürlüğü dikkate alınır. Altı özgün Faz0 makbuz ve girdisi hash/size/P/M/ret bağıyla tekrar okunur ve aynı kararla salt okunur replay doğrulanır. Bu kriptografik süreç attestation sistemi değildir; runner'ın belgelenmiş sınırını değiştirme.
5. Dış private/reference/cache/receipt/negatif girdi ve türetilen çıktı yolları ilk okuma/yazmadan önce role göre normalize, Windows case-insensitive equality+descendant, reparse/UNC/network/ADS koşullarıyla denetlenir. İki checkout köküne eşit yol da reddedilir; oluşturulacak dosyanın üst dizinleri kontrol edilir. Yanlış dizinde receipt yazılmaz. M runner'ın atanmış gerçek out completed record/stream/yayımlanabilir dosyaları dar istisnadır; source/producer özel veri alanı olamaz.
6. Eski DL3 helper:59,165–172 genel bağlantı/parola/anahtar/JWT örüntüleri AC health ve çıkarılmış hızlı-ret yüzeylerinde korunur; dört gerçek sentinel kontrolü sürer. Geliştirme genel host logunda eski helper'ın muafiyetini koru; tüm SDK/test loglarına kör secret-sözcük filtresi yayma. Hassas değeri rapora basma.
7. PID negatifi geçerli dayanak ve yalnız hedef PID/başlama veya OwningProcess farkını taşıyan eşini bağlar; diğer image/DLL/argv/parent/port/adres/zaman alanları geçerli ve eşit olmalı. Dayanak aynı ortak kararın bütün koşullarını sağlamalı, tek fark özel hedef assertion'a varmalı. Yanlış image/port, genel kod12, parse/source/setup hatası PID RED makbuzu sayılmaz. Yerel dayanak geçişi canlı GREEN üretmez.

Korunan R2 beş bağı (bu beş edinim→saklama→offline bağı ayrı ayrı kaynak satırına bağlanır):
1. Normal stop öncesinde yaşayan API/Gateway hostunun aynı sahipli handle PID/start ve taze CIM kimliğiyle atanmış port ve owned PID'nin TÜM TCP listener örneğini al/sakla. Tag, UTC, son HTTP, stop çağrısı ve exit aralığı bağlansın; offline aynı kimlik/loopback/owner/port/zaman kararı tekrar çalışsın. Son HTTP örneğini stop örneği diye yeniden kullanma. Eksik/yanlış örnek STOP; erken metadata kurulum arızasında gerçek sahipli handle temizliği korunur. Zaten çıkmış hızlı-ret çocuğuna canlı örnek uydurma, yabancı PID açma/öldürme.
2. İlk assertion/kod/aşama bir kez sabitlensin. Finish-Child içindeki içerik/sentinel kararı SENSITIVE_OUTPUT olarak kalmalı; OWN_CHILD_OR_CAPTURE altında kaybolmamalı. Gerçek stop/stream/port arızası ayrı cleanup sonucu olsun. Önceden ilk hata varsa cleanup onu ezmesin; ilk hata yokken içerik hatası ilk neden olarak saklansın. İlk ham deneme/attempt indeksi korunsun, gizli değeri rapora taşıma, sonraki şeride geçme.
3. Her api_* hostun gerçek verilen cwd'si SourceRoot, her gw_* hostun cwd'si SourceRoot/gateway/Diten.ApiGateway beklenen rol/yoluyla canlı ve offline aynı kararda karşılaştırılsın. Göreli ocelot bu doğrulanan dizinden M kaynağı ve dört route kararına bağlansın. Yanlış host cwd'si başka yerdeki doğru ocelot okunarak kabul edilemez. API cwd davranışını değiştirme. Checkout CRLF ham hash'i ile canonical Git-LF kaynak kimliğini karıştırma.
4. Her gerçek hızlı-ret TCP sorgusunda child/tag/handle PID-start, atanmış5000/5011 ve owner kapsamı, sorgu zaman/sırası/başarısı ve gerçek satır dizisini sakla. Boş liste başarıyla boş gözlemdir; sorgu hatası ayrı STOP. Sayaç saklanan örneklerden türesin ve offline örnek zaman/kapsam/kimlik/boş satırlar denetlensin. İlk dolu/hatalı gözlem başarısız denemede korunmalı. Polling araları için kesintisiz yokluk iddiası, sonsuz izleme veya yeni OS aracı yok.
5. Gerçek 4c BadRef'in yalnız uzunluk+SHA tanığı 4c child/case ve iki TAM özgün logun hash/boy bağıyla saklansın. Offline aynı gerçek özel değerin iki tam logda sızmadığı, parça/dosya sınırlarında da kaçırılmadan aynı kararla ölçülebilsin. Eksik/yanlış tanık/stream veya sızıntı STOP; raw referans yayımlanmasın. Dört auth sentineli ve AC genel regex korunur. Senaryolar4a–4c'dir.

W1/W2 regresyonu: ilk gerçek normalStop proof/ilk stopCalled retry’de ezilmesin; exit capture stream başarısından ayrı kalsın. İlk gerçek assertion/kod/stage ve native güvenli hata kimliği korunur, cleanup ayrı kalır; içerik SENSITIVE_OUTPUT genel cleanup ile değişmez. SDK önkoşulu ve son completion doğrulama failure’ı da ham attempt indeksinde korunur. Korunan tüm7+5+W1/W2 ve yeni4 bağ kesin P’nin tamamında bağımsız incelenecektir.

YAPMA: Producer/native probe/SDK/dotnet restore-build-test/RED/Evaluate/Collect/host/HTTP/port/konteyner/kurulum-indirme çalıştırma. Yazar yalnız Parser.ParseFile ile PS1 sözdizimini okur; dot-source veya embedded native query yürütmez. Ürün/test/helper/guard/queue/ledger/pack/domain/CI/ocelot/kural/eskikanıt/failedM değişikliği yok. Root sahiplendiği CT metadata’yı ayrı yönetir; sen yalnız kendi Worktree ve tek izinli PS1’e yaz. Sahte WP/PASS/queue/product=false, sonraki izne gizli kapsam ekleme, kendi üretimini bağımsız kabul, push/PR/mainmerge/force/reset/clean/amend/hook atlama yoktur.

DOĞRULA:
1. Başlangıç branch/ExpectedHEAD/status ve script/blob/rawSHA. LF UTF-8 BOM’suz; diff--check0; izinli tek path ve korunan kaynaklar değişmemiş.
2. Mevcut gerçek PowerShell Parser.ParseFile hata0; argv/hostVersion/UTC/scriptSHA/error listesi dış yazar evidence’ında. Bu davranış, RED veya SDK testi değildir.
3. Dört R3 bağın her birine canlı edinim, saklanan gerçek alan/artefakt ve ortak offline karar kaynak satırlarını ayrı ver; özgün7+R2beş+W1/W2+v3 kaynak haritası da ver. Eksik varsa açıkça bildir, PASS deme.
4. Tek açık PS1 yoluyla stage; staged isim kümesi ve tam staged içerik incelemesi. Yalnız parser/kapsam kontrolleri başarılıysa kendi dalında bir normal yerel commit: test(pvg): fix S-86 Windows tool environment prerequisites. SonP/hash/blob/parent/cleanstatus ölçüp DUR. Root ayrı tam statik, yeniP’de altı gerçek RED ve yeni runtime talimatı/ölçümü sonrasında entegrasyonu yönetir. Yazar kod commit’i, hazırlık metadata merge’lerinden ayrıdır; eski ref’ler korunur.

Durma koşulları: Source/HEAD/hash/kirlilik farkı, tek dosyanın yetmemesi, özel native known-folder bağının güvenle uygulanamaması, gerçek kullanıcı/işletim/registry/OS değişikliği ihtiyacı, eski kanıt veya korunan dosya değişikliği gerekirse somut nedenle CT’ye dön. Ölçüt gevşetme/başarısız ilk denemeyi silme/operatör kısa yoluyla source bug’ını örtme yoktur.

Rapor formatı: WP/model-effort istenen ve gözlenen; ilk/son HEAD/branch/worktree/status; tek değişen yol; Parser gerçek argv/exit/hata; P/blob/rawSHA/boy/LF/BOM; dört yeni ve tüm korunan bağların dosya:satır haritası; bilinen eksik; dış evidence ve normal yerel commit. Açıkça yeniP’de RED0/SDK0/runtimeGREEN0/altı güncel kabul henüz ölçülmedi. M2 fiziksel SourceRoot/PID fixture rebinding, yeni receipt/private/out ve bağımsız ölçüm root/VER görevleridir; yazar bunları üretmez.
