@[.antigravity/agents/testing-agent.md]
WP: WP-0230-S86-PRODUCER-01-R4 · Prompt PVG-WP-0230-S86-PRODUCER-01-R4-P v1.0
Repository: C:/Users/epenc/Documents/Codex/2026-09-29/https-github-com-bestepullukcu-alt-erp/work/ERP-vNext-git · Branch: feature/pvg/mod-0230-s86-producer-r4 · Expected HEAD: 3e6926ce869d45e6ab35422f9ff62d114becb963 · Worktree: C:/Users/epenc/.codex/worktrees/pvg-s86-producer/ERP-vNext-git
Risk: HIGH · §9.1 sinyalleri: denetim, uyum, yetki, kiracı, gateway
Görev sınıfı: yönetişim · Kapsam kaydı: docs/records/decisions/2026-11/pvg-mod0230-s86-producer-r4-method-scope-01.md
İzinli yollar: docs/records/audits/2026-11/pvg-s86-rev22-verification-01/scripts/measure-native.ps1
Korunan yollar: .antigravity/**, AGENTS.md, services/**, frontend/**, gateway/**, scripts/**, tests/**, execution/**, .github/**, docs/guides/**, docs/roadmap/**, docs/records/decisions/**, docs/records/audits/2026-11/pvg-s86-dispatch-01/**, docs/records/audits/2026-11/pvg-s86-producer-r1-dispatch-01/**, docs/records/audits/2026-11/pvg-s86-producer-r2-dispatch-01/**, docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/**, docs/records/audits/2026-11/pvg-s86-producer-r4-dispatch-01/**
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
68. docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/PRODUCER-RUNTIME-CT-DISPOSITION.md
69. docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/RUNTIME-01-FAILURE-REVIEW.md
70. docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/RUNTIME-01-FAILURE-REVIEW.proof.json
71. docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/RUNTIME-01-FAILURE-ADDENDUM.md
72. docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/RUNTIME-01-FAILURE-ADDENDUM.proof.json
73. docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/RUNTIME-01-FAILURE-PROOF-FIELD-CLARIFICATION.md
74. docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/AUTHOR-RUNTIME-01-DIAGNOSIS.md
75. docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/AUTHOR-RUNTIME-01-NAME-SCAN.md
76. docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/AUTHOR-RUNTIME-NAME-SCAN.json
77. docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/PRODUCER-P-HANDOFF-VERIFIED.json
78. docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/PRODUCER-STATIC-REVIEW.md
79. docs/records/decisions/2026-11/pvg-mod0230-s86-producer-r4-method-scope-01.md
80. docs/records/audits/2026-11/pvg-s86-producer-r4-dispatch-01/DOR.md
81. docs/records/audits/2026-11/pvg-s86-producer-r4-dispatch-01/DOR-UPDATE-01.md
82. docs/records/audits/2026-11/pvg-s86-producer-r4-dispatch-01/METHOD-REASSESSMENT.md
83. docs/records/audits/2026-11/pvg-s86-producer-r4-dispatch-01/METHOD-REASSESSMENT.proof.json
84. docs/records/audits/2026-11/pvg-s86-producer-r4-dispatch-01/METHOD-ADOPTION-POST-APPLY-REVIEW.md
85. docs/records/audits/2026-11/pvg-s86-producer-r4-dispatch-01/M3-RUNNER-CANONICAL-BYTES.json

Sözleşme yüzeyleri:
- API: N/A — Endpoint/payload/route değişmez; mevcut v3 AC8/9/10/16/34 ölçüm sözleşmesi korunur.
- İzin: N/A — Ürün JWT/RBAC/kiracı/adapter/grant değişmez; yazar SDK/native/HTTP çalıştırmaz.
- Test: «Her yeni gerçek TRX için» (docs/roadmap/plans/pvg-mod0230-rev22-acceptance-revalidation-01/PLAN.md:42)
- Sabotaj: «Eksik dosya, parse, SDK, build, bağlantı veya başlatma arızası bu tabanı karşılamaz.» (docs/roadmap/plans/pvg-mod0230-rev22-acceptance-revalidation-01/PLAN.md:31)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-11/pvg-s86-producer-r4-dispatch-01/discovery-report.txt@d5fe6a0d782e756dd7e5584b4e28f3644c5f04de · sha256 2df7f24bc933ad343bd1dfaeb2b1894823d88ccc6cd9b1d8c2c1e737f536fef9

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
Keşif kararı 39: child — WP-0230-S86-PRODUCER-01-R3 terminal REWORK: P3/native+7SDK0 ve altıRED kendi scopeunda, actual2b dependency-code casecollision15 ile başarısız. İlk P3/ref/M2/out/private/raporlar korunur; eski bu kimlik yeniden dağıtılmaz.
Keşif kararı 40: child — WP-0230-S86-PRODUCER-01-R4 aynı onaylıv3/tekPS1 için exact decided yöntemle yeni READY hazırlığıdır; yalnız Check-Refusal iki satır observed/expected bağı. Yeni normal HIGH kapı0+CTGO öncesi kod yoktur; eskiRED veyaR3GO kullanılmaz.

Hedef ajan giriş alanları: testing-agent; Profile B / DEV, lane PVG-S86-PRODUCER-R4. İstenen inherited/high; fiilî model/effort ölçülemiyorsa unknown.

NE: Donmuş P3 f3e5422b1e7741bc0d61329c6eed108b7ba2a737/rawSHA9c4b54bace0d0f1ac18c73d53ed24ebbbe0519560bf52378ee265536ce421965/blob3d936bcdcdba2d77734c34345201a8387eec6f01 üreticisinde yalnız Check-Refusal ortak2b/6b dalının963–964 iki satırındaki yanlış observed/expected bağı düzelt. Parsed observed liste için Codes ve diğer script/shared adlarla casefold eşleşmeyen farklı açık ad kullan; expected argümanı mevcut canonical Codes beşlisini açık script kapsamında okusun. Yalnız büyük/küçük harf değişimi yetmez. Global73 değerleri, Check-Health1032 ve diğer bütün fonksiyonlar byte-eş kalır. Yenihelper/refactor/toplu rename yoktur.

NEDEN: Gerçek R3 koşusu doğru beş güvenli kodu host kayıt sırasında döndürdü, fakat case-insensitive localcodes scriptCodes'u gölgeledi; sortedactual ile rawactual karşılaştırılıp child15/DEPENDENCY_CODE_SET/refusal2b durdu. Outer0 ve recordverify0 GREEN değildir. Yanlış sorted üyeliğin kendisiyle karşılaştırma riski kaynak çıkarımıdır, çalıştırılmış sabotage değildir. Native+7SDK0 önceki ortam nedeninden farklıdır; aynı-kök-iki-ardışık-tur eşiği kanıtlanmadı. R4 için exact decided reassessment yine gerekir ve mevcut kayıtta çözümlenmiştir. Aynı onaylı v3/tekPS1 yeterlidir; yeni insan kapsam onayı gerekmez.

NASIL: Yukarıdaki branch/ExpectedHEAD/temiz status/sourcepack ve PS1 pinlerini doğrula. Kendi inherited READY kuyruğunu değiştirme veya kendine yetki çıkarma. AktifCT C:/Users/epenc/.codex/worktrees/pvg-ct-handoff/ERP-vNext-git içinde exact bağımsız HIGH prompt incelemesi, gerçek registered normal require/PQG0/frozeninput-ref tanıkları ve ayrı CTGO gelmeden yazma. Gate READY kuyruğu SHA51f00117073a1624207c9f51feff683d3a3016c7efa17a1de1fbbf132c604c33/49satırdır. Gerçek CT journal READY→DISPATCHED→IN_PROGRESS geçişleri ayrı bildirilecek; eskiR3 kapı/GO/RED yeniR4 yetkisi değildir. GO sonrası gerçek BAŞLADI UTC gönder. Önce saltokunur PREFLIGHT_OK verebilirsin.

R4 tek kapanış: samefunction sortedobserved bağımsız mevcut script-scope fixedfive ile tam count ve case-sensitive öğe eşliğinde karşılaştırılsın. Eksik/fazla/duplicate/yanlış kod reddedilir; hostlogorder'ı sorted olmak zorunda değildir. Exact prefix/reason/type-name/sızıntı kontrolü ve Same-Strings gövdesi değişmez. Live ve offline shared2b/6b aynı düzeltilmiş kararı kullanır. Ham logu/ürün sırasını değiştirme, yalnız count kontrolü, assertion atlama veya expected'i gözlenenden üretme yoktur.

V3 bütünü korunur: P ile temiz ürün M22d30cc75b75215c6efc3094cebe0ef9c0c470b6/tree4065b3e81dc01e8db8c4be608ad0c9fd5888aeb5 ayrıdır; rev22d208 değişmez. Gerçek M runner out/stdout/stderr'i Collect'ten önce açar, completedrecord çocuk bittikten sonra gelir; üretici runnerkaydını yazmaz. Dış özel hamlar path/bytes/SHA indeksine bağlanır. OfflineEvaluate gerçek tamamlanmış kaydı denetler, sentetik gözlem canlı kabul değildir. İlk source/setup/native/SDK/ret/HTTP/TRX/cleanup arızasında STOP ve ham ilkdeneme korunur. Dış path/type/reparse/network/ADS kontrolleri ilk erişimden önce kalır.

Collect mevcut sıra: DL3 host/ret/envprobe → üç sınıf gerçek filtreli TRX/iki gerçek pvg-api known_failures0 → exactdörtroute → DL8iki401+byteeşliği → yalnızread-onlyOptionsE4.209gerçekkimlik/teori/outcome/Passed/noskip veOptions6ad11örnek kaynağı bağlanır; eskiCI başarı sayılmaz. Ownedhandle/CIM/PID/start/parent/image/DLL/tümTCP ve iki host HTTPön/son bağı; normalstopilkproof/temizlik/gizlilik korunur. Api cwd SourceRoot, Gateway cwd SourceRoot/gateway/Diten.ApiGateway. Auth/sentetik değeri loga/indekse yazma. Gerçekhasta/tenant/store/seed/grant/adapter/operasyon/yayın veya genişE4/E5 açılmaz.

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

Korunan R3 dört bağ (kaynakta değiştirme; tam bağımsız regresyon incelemesinde bağları göster):
1. Environment.Clear yaklaşımını koru. Yalnız PROGRAMFILES(X86),PROGRAMFILES,PROGRAMDATA,ALLUSERSPROFILE gerçek parent OS değerlerini nonempty/canonical/local-absolute/existing-directory kararıyla dar allowlist’e al ve seçilmiş güvenli değerleri bağla. Genel environment, credential/GIT_CONFIG/proxy passthrough yoktur. Gerçek OS kaynağı yerine uydurma platform dizini kullanma.
2. Canonical private profile altında gerçek AppData/Local ve AppData/Roaming oluştur; LOCALAPPDATA/APPDATA aynı dizinler olsun. USERPROFILE/HOME/CLI/TEMP özel run sınırında kalır. Gerçek kullanıcı profiline, göreli veya farklı dizine fallback yoktur. Operatör sonraki koşuda V kökünde kısa yeni PrivateParent atar; dosya/API gerçek gözleminin yerine bunu kabul etme. Başarısız eski private/run yeniden kullanılmaz.
3. İlk SDK çocuğundan ÖNCE aynı Start-Child env builder/Windows architecture/token/yetkili bağlamı kullanan mevcut pinned Python -I -B -c stdlib ctypes native çağrısı çalışır. Local GUID F1B32785-6FBA-4FCF-9D55-7B8E7F157091 ve Roaming GUID3EB685DB-65F9-4CF6-A03A-E3EF65729F3D; SHGetKnownFolderPath(flags0,token0), gerçek iki HRESULT0, tam expected canonical var-olan private yollar gerekir. Native belleği güvenle serbest bırak. Boş/eksik/yanlış/göreli/real-user yolu STOP; SDK/NuGet daha önce başlatılmaz. Parent/.NET10 GetFolderPath veya önceden hazırlanmış boolean bu karar değildir. Root prototipleri yalnız yapılabilirliktir; yeni P kendi gerçek probe’unu edinir.
4. Gerçek native child PID/parent/start/finish/exit/exe/cwd/tam argv, iki raw stream path/boy/SHA ve gerçek JSON GUID/flags/token/bits/HRESULT/path ile seçili OS env bağını mevcut indekste sakla. Aynı ortak offline karar tümünü tekrar okur; tam expected-process setinde yalnız bir probe tag, tam canonical argv ve declared cwd bağlanır; probe completion < ilk SDK start gerekir. Missing/wrong probe sayaçla kapatılamaz. İlk hatada ham deneme ve ayrı cleanup korunur. SDK/API/Gateway cwd ve mevcut restore/build/test argv değişmez; ek SDK nuget locals adımı, helper dosyası veya yeni test projesi ekleme.


W1/W2 regresyonu: İlk normalStop proof ve ilk stopCalled retry'de ezilmez; exitcapture streambaşarısından ayrı. İlk gerçek assertion/kod/native-safe-stage ve ayrıcleanup korunur; içerik SENSITIVE_OUTPUT genelcleanup ile değişmez. R3 SDKöncesiprobe ve bütünSDKtime bağları, sourcepath önkoşulları aynen kalır. Bu korunacak sözleşmeler R4'te yeniden uygulama/refactor izni değildir; yalnız iki satır değişir.

YAPMA: Producer/native/SDK/dotnetrestore-build-test/RED/Evaluate/Collect/HTTP/host/port/kurulum-indirme çalıştırma. Yalnız gerçek Parser.ParseFile sözdizimi okuması; dot-source/embeddedquery yok. Ürün/test/helper/guard/queue/ledger/pack/domain/CI/ocelot/kural/eskiout/private/kanıt değişikliği yok. RootCTmetadata ayrı, sen kendiworktree/tekPS1. Push/PR/mainmerge/force/reset/clean/amend/hookatlama ve kendiüretimini bağımsızkabul yok.

DOĞRULA:
1. Başlangıçbranch/ExpectedHEAD/status/scriptblobraw; LFUTF8/noBOM/CR0; yalnız iki mevcut satırdiff, diğerfunc/top73/CheckHealth1032 byteeşliği ve diff--check0. Sourceyetmezse dur, genişletme.
2. Parser.ParseFile gerçekargv/UTC/hostversion/exit/hatalistesi ve PS1SHA dışevidence'da; davranış/RED/SDK ölçümü diye sunma.
3. ImmutableWIP ve bütünkaynak/criterionmap'i dışevidence'a ver; Root ayrı bağımsızreviewer'a tamkaynak okutacak. SomutWIPbulgular kapanmadan soncommit'i beklet. Exact5/ayrıexpected/shared2b6b ve korunan7+5+4/W1W2/v3 kaynak satırlarını ver.
4. CT WIPkapanışından sonra tek açıkPS1yoluyla stage; stagedisim ve tamstagediçerik denetle, bir normalyerelkodcommit'i: test(pvg): fix S-86 dependency code set binding. SonP/parent/tree/blob/rawSHA/boy/LF/BOM ve cleanstatus ölçüp DUR. EskiR3ref f3e5422b korunur. Root ayrı finaltamstatik/newPaltıactualRED/runtimeinstruction/freshM3preflight/tekboundedCollect yönetir; yazar çalıştırmaz.

Durma koşulları: Source/HEAD/hash/kirlilikfarkı, iki satırın/tekdosyanın yetmemesi, expectedcontract veya ürünorder değişimi gerekirse somutnedenle CT'ye dön. İlkhamkanıtı silme, assertiongevşetme veya operatör workaround yok. Gösterilmeyen ölçümü geçti sayma.

Rapor formatı: WP/istenen-gözlenenmodel-effort; ilk/sonHEAD/branch/worktree/status; tekpath/iki satırdiff; Parserargv/exit/error; immutableWIP/fullsource-map; P/parent/tree/blob/rawSHA/boy/LF/BOM; R4fixedbinding ve korunan7+5+4/W1W2/v3 satırharitası; bilineneksik; dışevidence/normalcommit. Açıkça yeniPRED/SDK/runtimeGREEN/altıardılkabul henüzölçülmedi. YeniM3physicalPIDfixture/input/receipt/out/private ve bağımsızölçümRootgörevidir, yazarteslimi değildir.
