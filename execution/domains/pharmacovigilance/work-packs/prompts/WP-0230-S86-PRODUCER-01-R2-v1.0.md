@[.antigravity/agents/testing-agent.md]
WP: WP-0230-S86-PRODUCER-01-R2 · Prompt PVG-WP-0230-S86-PRODUCER-01-R2-P v1.0
Repository: C:/Users/epenc/Documents/Codex/2026-09-29/https-github-com-bestepullukcu-alt-erp/work/ERP-vNext-git · Branch: feature/pvg/mod-0230-s86-producer-r2 · Expected HEAD: 75c43758063e6e3f3bed927006e93bdfe42d4844 · Worktree: C:/Users/epenc/.codex/worktrees/pvg-s86-producer/ERP-vNext-git
Risk: HIGH · §9.1 sinyalleri: denetim, uyum, yetki, kiracı, gateway
Görev sınıfı: yönetişim · Kapsam kaydı: docs/records/decisions/2026-11/pvg-mod0230-s86-producer-r2-method-scope-01.md
İzinli yollar: docs/records/audits/2026-11/pvg-s86-rev22-verification-01/scripts/measure-native.ps1
Korunan yollar: .antigravity/**, AGENTS.md, services/**, frontend/**, gateway/**, scripts/**, tests/**, execution/**, .github/**, docs/guides/**, docs/roadmap/**, docs/records/decisions/**, docs/records/audits/2026-11/pvg-s86-dispatch-01/**, docs/records/audits/2026-11/pvg-s86-producer-r1-dispatch-01/**, docs/records/audits/2026-11/pvg-s86-producer-r2-dispatch-01/**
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

Sözleşme yüzeyleri:
- API: N/A — Bu WP endpoint/payload/route yazmaz; ölçülecek mevcut API sözleşmesi v3 planında ve kaynak AC8/9/10/16/34'te korunur.
- İzin: N/A — Ürün JWT/RBAC/kiracı/adapter/grant değişmez; bu yazar süreç veya HTTP başlatmaz.
- Test: «Her yeni gerçek TRX için» (docs/roadmap/plans/pvg-mod0230-rev22-acceptance-revalidation-01/PLAN.md:42)
- Sabotaj: «Eksik dosya, parse, SDK, build, bağlantı veya başlatma arızası bu tabanı karşılamaz.» (docs/roadmap/plans/pvg-mod0230-rev22-acceptance-revalidation-01/PLAN.md:31)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-11/pvg-s86-producer-r2-dispatch-01/discovery-report.txt@fd6c3ab21f872a10cdf1416ea361bbd65b0e1b53 · sha256 a193fdd00e648c09720e8e8687c8b22f130518a92bc4cb0f545e7eefee71753d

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
Keşif kararı 38: child — WP-0230-S86-PRODUCER-01-R2 erken bağımsız yöntem kararıyla aynı v3/tek dosyada beş bağı düzeltmek için ayrı READY hazırlığıdır. Asıl ve R1 kimliklerine bağımlıdır; yeni normal kapı ve CT GO öncesi kod izni yok.

Hedef ajan giriş alanları: testing-agent; Profile B / DEV, lane PVG-S86-PRODUCER-R2. İstenen GPT-6.2-astra/high; fiilî model ve çaba bağımsız görünmüyorsa unknown kaydet, isteneni gerçekleşmiş sayma. Test edilecek akış mevcut MOD-0230 AC8/9/10/16/34; ürün ve test projesi yalnız okunur: services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj. Davranış v3 planıyla sabittir. Soft-delete N/A: hiçbir veri yazma/silme ölçümü yok; TenantId/JWT Options için aynı kontrollü ret, sentetik kimlik ve hiçbir gerçek tenant verisi. Kalıcılık N/A, read-only Options; geniş E4 kabulü yok. Kapsanan dilim yalnız mevcut audit üreticisinin yedi kusur düzeltmesi; altı eski ürün işi ve bütün paket verilmez. Ortam Windows/PowerShell; yazarın portu yok, build/test/app/süreç/HTTP koşusu yok; mevcut yerel araçlar dışında kurulum indirme yok.

NE: Donmuş R1 P′ b0d409fa7cc26e9606a326c3075ef05c7b03c015 üreticisinin beş dar edinim/saklama/offline karar bağını mevcut v3 ve erken CT yöntem kararıyla aynı tek dosyada düzelt. Başlangıç raw SHA-256 63378f0650f4e83eceda7e7ec9e65bdee213be4c149ce00a29117a40fa512acd ve Git blob a97cac950b17a6f70b083dc13f838b3142bd71a2 eşit olmalı. Kaynakta kapalı1/5/7, bütün özgün yedi ölçüt ve v3 regresyona karşı korunur. Bu teslim yalnız üreticidir; runtime veya bağımsız RED/GREEN değildir.

NEDEN: Altı tarihsel kabul eski rev15/M-öncesi kaynağa bağlı ve güncel rev22 için fresh S-86 kanıtı gerekli. Mevcut Bash helper'lar Windows PID/port ve ortam ölçümüne taşınamıyor. Doğrudan kullanıcı v3 onayı ve ayrı yazar talimatı kapsam kaydındadır. CT yönetir, uygulama ayrı yazardadır; guard/ledger/ürün kapsamı genişlemez.

NASIL: Başlangıçta kesin branch/HEAD ve temiz git status --porcelain kontrol et. İşçinin 75c43758 kaynak kopyasında R2 READY, asıl WP ve R1 REWORK anlık görüntüsüdür; aktif dağıtım kaynağı aynı PVG CT’nin C:/Users/epenc/.codex/worktrees/pvg-ct-handoff/ERP-vNext-git/execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv çalışma kopyasıdır. İşçi bunu yalnız okur; aynı exact kimlikte READY, DISPATCHED veya IN_PROGRESS durumunu ve CT’nin verdiği gerçek normal dağıtım makbuzunu doğrular. Durum tek başına yetki değildir. Kendi dondurulmuş kuyruğunu değiştirmez veya yeniden require çalıştırmaz. Üretim require ve normal prompt kapısı aktif CT checkout kökündeki scripts/ct_queue.py ve scripts/prompt_gate.py üzerinden aynı donmuş current_bytes kaynağını okur. Kapı anındaki READY kuyruk SHA256 b5e10cc6ec81ff37fe72172135161de9a49ad4055b175b61019588b9186fe970; gerçek PQG makbuzunda bu hash ve değişmeyen girdi/ref tanıkları aranır. Asıl WP ve R1 require/PQG ölçümleri tarihseldir; yeni R2 normal kapısı gerçek registered require_decision kararını kendisi verir. Eski kimliğin geçişi R1 izni değildir. Olağan READY→DISPATCHED→IN_PROGRESS geçişleri CT journal'ında gerçek saatlerle tutulur. Makbuz/kimlik/durum uyuşmazsa STOP. Yalnız bu worktree'de yaz; LF UTF-8 BOM'suz kullan. V3 PLAN.md ve SOURCES.json'un tüm ölçütlerini oku; üç eski Bash helper ve gerçek M kaynaklarıyla açık her senaryoyu karşılaştır. Tek betik temiz M kaynağı ile audit-only P üreticisini ayırsın. Gerçek run_record.py sözleşmesini aynen kullan: CT dış çağırıcı M başlangıcında git status --porcelain --untracked-files=all boşluğunu, M/tree/runner-P bloblarını ve temiz build kaynaklarını ölçer; run_record.py run --out docs/records/audits/2026-11/pvg-s86-rev22-verification-01/run-<yeni> -- <mutlak P üreticisi> Collect ... çağrısı yeni out dizinini ve stdout.txt/stderr.txt dosyalarını çocuk başlamadan açar. Çocuk Collect bu aşamada sıfır-untracked veya henüz oluşmamış run-record-v1.json istemez. Yalnız atanmış yeni out altındaki runner dosyaları ve kendi bu koşuda yazdığı dosyalar çalışma ağacında olabilir; diğer izlenen kaynak/HEAD değişimi STOP. Son kayıt çocuk bittikten sonra runner tarafından yazılır, üretici bu kaydı yazmaz veya yeniden etiketlemez. Arındırılmış gerekli gerçek TRX, gözlem ve karar/kanıt indeksi aynı --out altında yazılır; dış özel alanda tutulması gereken ham dosyaların normalize mutlak yolu, bytes ve SHA256 bağı bu indekse girer. İndeks sadece dışa yazılmaz: runner artifacts listesinde hash/size ile yer almalıdır. JWT/secret ham değerleri indekse alınmaz, özel geçici kimlik malzemesi temizlenir; gerekli hassas ham dosyalar özel alanda erişim sınırlı saklanır. CT/bağımsız ölçücü sonra gerçek run_record.py verify <tamamlanan kayıt>, kayıt içindeki gerçek child exit ve tüm gereken AC/manifests bağlarını kontrol eder; runner exit0 tek başına başarı değildir. Offline Evaluate tamamlanmış kayıtları okur, Collect'in ortasında bitmiş kayıt aranmaz. Offline değerlendirme ve canlı toplama kipleri aynı fiilî iddiaları kullansın. İki eski başarılı E3/E4 run-record'u M/rev22 diye sunulduğunda SOURCE/FRESHNESS uyuşmazlığını eksik dosya/parse/başlatma hatasıyla karıştırmadan tanımlı ret koduyla reddetmeli. Aynı doğrulayıcı eksik kritik gözlem, PID/başlama eşleşmezliği, iki eşit HTTP500 ve bozuk Options üyeleri/değer/sıralaması için hedefe özgü ret üretmeli. Yapay gözlem hiçbir kipte gerçek canlı kanıt diye kabul edilmemeli. Parametre ve güvenli exit kodlarını dosyanın yardım bloğunda belgele; kabul iddiası taşıyan boolean/outcome'u girdi diye güvenme. Üreticinin P blob/rawSHA/pin doğrulaması, temiz M ürün kaynağı, run_record.py bağı ve tüm bağımlı hashler doğrulanmalı. Eski ham kayıtları yeniden etiketleme veya değiştirme.

Betik v3'ün tek port sahibi, gerçek process handle/CIM/OwningProcess/creation UTC, loopback IPv4/IPv6, güvenli yaşam süresi/cleanup ve gerçek build DLL kimliği koşullarını uygulamalı. Eksik/boş/boşluk environment değerleri ayrı alt süreç ortamında korunmalı. Üç sınıfın mevcut seçili testleri ile DL3B özel adının gerçek keşif/outcome bağını, her TRX için gerçek known_failures.py check --suite pvg-api 0 ve ayrıca test IDs/teori/skip kontrolünü uygula. DL8 iki401+byte-eşitlik, 4exactroute ve yasakroute0; DL4D read-only Options, sentetik JWT, iki tenant için sabit cevap/ret ve reserve PUT404. Mevcut deny-all ve operationalRuntime kapalı sınırı aşılmamalı. Gerçek tenant/store/audit/grant/seed yok. İlk başarısız denemeleri koru; source mismatch, süreç hatası, zaman aşımı, test eksikliği, sızıntı veya cleanup hatası kabul değil STOP. Cevapta JWT/secret/connection string veya ham hassas değer basılmamalı. Sorun çıkarsa kuralı veya ölçütü gevşetme; kaynakla raporla.

Korunan özgün yedi ölçüt (R2 beş dar bağı bunların üstüne tamamlar; özgün v3 ve eski helper davranışı korunur):
1. Tarihsel iki gerçek kaydın byte/hash/başarılı exit pini ortak kaynak kararından ayrıdır. İkisi de güncel kayıtla aynı gözlenen commit/tree ile beklenen M/tree karşılaştırmasına ulaşır; tanınan eski commit'e doğrudan ret yok. Makbuz beklenen/gözlenen iki kimliği ve gerçek ret assertion'ını bağlar. Ortak kaynak karşılaştırması olmasa bu iki RED geçerli sayılmamalı.
2. Her elde edilebilir zorunlu gözlem sonraki istek/şeritten önce aynı ortak iddialarla denetlenir; ilk hata STOP ve güvenli sahipli cleanup. DL3 hostlar ve filtreli TRX/iki ledger kapanmadan DL8 yok; route kontrolü ilk Gateway çağrısından önce; ilk anonim Gateway 401 ikinci doğrudan istekten önce; ikinci 401+byte eşitliği Options/JWT'den önce. Options'ın her tekil cevabı ve o anda mümkün karşılaştırması sonraki eylemden önce doğrulanır. 1d beklenmedik JSON üyesi, 2b/6b tam beş güvenli koda ek ad/tip, refusal logunda Now listening on veya bind arızası reddedilir (özgün dl3_host_smoke.sh:191–193,281–306,321–328). İlk ham başarısızlık ve cleanup sonucu ayrı korunur.
3. Her Gateway HTTP öncesi/sonrası hem 5000 hem 5011 gerçek handle/CIM PID/parent/start/image/DLL ve listener owner bağları doğrulanır. Her iki sahipli PID'nin TÜM TCP Listen satırları atanmış loopback/port sınırında olmalı; atanmış iki portun yabancı owner'ı ayrıca aranır. Ön ölçüm geçmezse HTTP yok, son ölçüm geçmezse devam yok. Yabancı süreç durdurulmaz veya ona istek gönderilmez. Örnekler arası kesintisiz süreklilik kanıtlanmış sayılmaz.
4. Offline tamamlanmış kayıt bağımsız bilinen tam kanonik Collect argv'siyle karşılaştırılır: mutlak gerçek pwsh, NoProfile/NonInteractive, tekil doğru kip/parametre dizisi, M/P, source/script SHA, private/reference/cache/receipt ve out/temp yolları; ek/eksik/yinelenen arg reddedilir. Gerçek DLL ve özel dosyalar diskten path/bytes/SHA ile; filtered test ve iki ledger'ın tam araç/argv/suite/TRX/exit/stdout/stderr'leri ile iki ham/arındırılmış TRX ayrı ayrı yeniden bağlanır. Güncel run/collector/direct child saatleri doğru iç içe aralıkta, collector→child gerçek CIM/tutamaç ebeveyni ile saklanır. Runner completed record'unda PID yok; uydurma PID alanı aranmaz, dış runner'ın saniye çözünürlüğü dikkate alınır. Altı özgün Faz0 makbuz ve girdisi hash/size/P/M/ret bağıyla tekrar okunur ve aynı kararla salt okunur replay doğrulanır. Bu kriptografik süreç attestation sistemi değildir; runner'ın belgelenmiş sınırını değiştirme.
5. Dış private/reference/cache/receipt/negatif girdi ve türetilen çıktı yolları ilk okuma/yazmadan önce role göre normalize, Windows case-insensitive equality+descendant, reparse/UNC/network/ADS koşullarıyla denetlenir. İki checkout köküne eşit yol da reddedilir; oluşturulacak dosyanın üst dizinleri kontrol edilir. Yanlış dizinde receipt yazılmaz. M runner'ın atanmış gerçek out completed record/stream/yayımlanabilir dosyaları dar istisnadır; source/producer özel veri alanı olamaz.
6. Eski DL3 helper:59,165–172 genel bağlantı/parola/anahtar/JWT örüntüleri AC health ve çıkarılmış hızlı-ret yüzeylerinde korunur; dört gerçek sentinel kontrolü sürer. Geliştirme genel host logunda eski helper'ın muafiyetini koru; tüm SDK/test loglarına kör secret-sözcük filtresi yayma. Hassas değeri rapora basma.
7. PID negatifi geçerli dayanak ve yalnız hedef PID/başlama veya OwningProcess farkını taşıyan eşini bağlar; diğer image/DLL/argv/parent/port/adres/zaman alanları geçerli ve eşit olmalı. Dayanak aynı ortak kararın bütün koşullarını sağlamalı, tek fark özel hedef assertion'a varmalı. Yanlış image/port, genel kod12, parse/source/setup hatası PID RED makbuzu sayılmaz. Yerel dayanak geçişi canlı GREEN üretmez.

Yazar hem R1 PRODUCER-AUTHOR-RESPONSE.md hem bağımsız METHOD-REASSESSMENT.md matrisini kullanır. Aynı isimli kabul boolean'ı veya önceden hazırlanmış başarılı gözlem yeterli değildir. Erken yöntem kararı yeni insan onayı değildir; yeni normal kapıyı atlamaz. İki başarısız teslimi iki ayrı rework turu diye sayma; R3 gerektiğinde SOP§28.2/Y3 bağı ayrıca çözülür. Yazar hiçbir RED/Collect/Evaluate çağrısı yapmaz; yeni P'den sonra CT ve ayrı VER ölçer.

R2 beş somut kapanış (bu beş edinim→saklama→offline bağı ayrı ayrı kaynak satırına bağlanır):
1. Normal stop öncesinde yaşayan API/Gateway hostunun aynı sahipli handle PID/start ve taze CIM kimliğiyle atanmış port ve owned PID'nin TÜM TCP listener örneğini al/sakla. Tag, UTC, son HTTP, stop çağrısı ve exit aralığı bağlansın; offline aynı kimlik/loopback/owner/port/zaman kararı tekrar çalışsın. Son HTTP örneğini stop örneği diye yeniden kullanma. Eksik/yanlış örnek STOP; erken metadata kurulum arızasında gerçek sahipli handle temizliği korunur. Zaten çıkmış hızlı-ret çocuğuna canlı örnek uydurma, yabancı PID açma/öldürme.
2. İlk assertion/kod/aşama bir kez sabitlensin. Finish-Child içindeki içerik/sentinel kararı SENSITIVE_OUTPUT olarak kalmalı; OWN_CHILD_OR_CAPTURE altında kaybolmamalı. Gerçek stop/stream/port arızası ayrı cleanup sonucu olsun. Önceden ilk hata varsa cleanup onu ezmesin; ilk hata yokken içerik hatası ilk neden olarak saklansın. İlk ham deneme/attempt indeksi korunsun, gizli değeri rapora taşıma, sonraki şeride geçme.
3. Her api_* hostun gerçek verilen cwd'si SourceRoot, her gw_* hostun cwd'si SourceRoot/gateway/Diten.ApiGateway beklenen rol/yoluyla canlı ve offline aynı kararda karşılaştırılsın. Göreli ocelot bu doğrulanan dizinden M kaynağı ve dört route kararına bağlansın. Yanlış host cwd'si başka yerdeki doğru ocelot okunarak kabul edilemez. API cwd davranışını değiştirme. Checkout CRLF ham hash'i ile canonical Git-LF kaynak kimliğini karıştırma.
4. Her gerçek hızlı-ret TCP sorgusunda child/tag/handle PID-start, atanmış5000/5011 ve owner kapsamı, sorgu zaman/sırası/başarısı ve gerçek satır dizisini sakla. Boş liste başarıyla boş gözlemdir; sorgu hatası ayrı STOP. Sayaç saklanan örneklerden türesin ve offline örnek zaman/kapsam/kimlik/boş satırlar denetlensin. İlk dolu/hatalı gözlem başarısız denemede korunmalı. Polling araları için kesintisiz yokluk iddiası, sonsuz izleme veya yeni OS aracı yok.
5. Gerçek 4c BadRef'in yalnız uzunluk+SHA tanığı 4c child/case ve iki TAM özgün logun hash/boy bağıyla saklansın. Offline aynı gerçek özel değerin iki tam logda sızmadığı, parça/dosya sınırlarında da kaçırılmadan aynı kararla ölçülebilsin. Eksik/yanlış tanık/stream veya sızıntı STOP; raw referans yayımlanmasın. Dört auth sentineli ve AC genel regex korunur. Senaryolar4a–4c'dir.

CT dosya yönetimi ölçüm M checkout'unda yapılmaz. Bu işçinin tek yazma yeri yukarıdaki writer Worktree'dir; varsayılan cwd farklı olabilir, her komutta hedefi açıkça seç. Sandbox hedef ağacın Git durumunu okuyamazsa dar yetkili araçla gerçek okuma yap; ölçülemeyeni temiz sayma. İşçi Root CT kayıtlarını veya M'yi değiştirmez. Kapanış raporunda beş satıra ayrı canlı edinim, saklanan alan/artefakt ve ortak offline karar konumu ver; yalnız genel yedi maddelik harita yeterli değildir.

YAPMA: App, servis, Gateway, dotnet build/test, HTTP çağrısı, konteyner, SDK/package kurulumu, port bind, fixture RED/GREEN yürütmesi yok. Yazar yalnız PowerShell Parser.ParseFile ile sözdizimini okuyabilir; betiği dot-source etme veya Evaluate/Collect kipini çalıştırma. Ürün/test/guard/helper/queue/ledger/pack/domain/CI/ocelot/kural ve eski kayıtları değiştirme. Betiği başka WP'nin kimliğiyle dağıtma, fake PASS/fake queue/product=false kullanma. Kendi üretimini bağımsız kabul etme. Başka ağaç/main/CT dalına dokunma. Push/PR/main merge/force/reset/clean/amend/hook atlama yok. Yeni yardımcı kaynak dosyası veya test paketi ekleme; tek dosya yeterli değilse dur ve CT'ye kapsam ihtiyacını bildir.

DOĞRULA:
1. Başlangıç dal/HEAD/temizstatus; yalnız mevcut tek izinli yol. Git diff --check, BOM/CR yok ve dosya SHA256; tüm korunan dosyalar başlangıç bloblarıyla aynı.
2. PowerShell System.Management.Automation.Language.Parser.ParseFile ile yalnız parse; parser error sıfır. Betiği çalıştırma. Kullanılan Parser/PowerShell sürümünü ve gerçek hataları dış evidence alanına kaydet. Bu parse kontrolü test/runtime veya Faz0 RED/GREEN değildir.
3. V3 her şerit/ölçüt ve özellikle beş dar bağın edinim/saklama/offline kararı için dosya:satır uyum haritasını yanıtında ver; açık eksik varsa raporla, PASS deme. Özellikle eski iki run'ın kaynak-reddi ile kritik yanlış gözlem retlerinin ayrı assertion/code olduğunu göster. Offline çıktı canlı kabul üretmemeli.
4. Tek açık dosya yoluyla stage, git diff --cached --name-only ve staged tam içerik denetimi. Yalnız parse ve kapsam kontrolleri başarılıysa kendi dalında tek normal yerel commit oluştur: test(pvg): close five S-86 observation replay gaps. SonSHA ve cleanstatus ölçüp DUR. Commit, runtime veya kabul izni değildir; push/PR yok. CT bağımsız inceleme/ölçümden sonra birleştirmeyi yönetir.

Durma koşulları: Kaynak/HEAD/hash/kirlilik uyuşmazlığı, dar dosya alanının yetersizliği, v3 ölçütünün güvenle uygulanamaması, gerçek ölçüm yerine fixture kabulü, tanımsız süreç/kaynak sahipliği, gerçek tenant/operating path ihtiyacı veya korunmuş kaynağı değiştirme gereği varsa DUR; ham nedeni CT'ye bildir. İlk başarısızlığı silme veya başka testle örterek PASS verme.

Rapor formatı: WP/model-effort istenen ve gözlenen; ilk/son HEAD/dal/worktree/status; tam değişen yol; parse argv/exit/hata; üreticiSHA ve v3 dosya:satır haritası; bilinen eksik/risk; dış evidence yolları ve yerel commit. Açıkça: henüz bağımsız Faz0 RED, runtime GREEN veya altı kabulün güncel geçerliği ölçülmedi. Son karar CT'nindir.
