# MOD-0290-FU04 — Platform dilimi FU04 içinde (sahip kararı, aktarılan söz; XMC-001)

tarih: 2026-12-01
karar veren: sahip, CT · Destek ve koordinasyon sohbetinde; söz o oturum tarafından aktarıldı: "Evet, FU04 içinde"
kayıt eden: CT · Ürün ana verisi (mdm-ct-02)
soru: "Platform değişikliği FU04 paketinin içinde ayrı bir bölüm olarak yazılsın mı?"
kapsam: tasarım ve paket kapsamı; MOD-0023 (Platform iş akışı) dosyalarına dokunma için XMC-001 sözü (MOD-0023 onayları sahibin GMG-ERP hesabından verilir). Paket onayı, push, PR ya da dağıtım izni değildir; FU04'ün ilk onay satırı ayrıca gelir. Kod yazımı başlamadan kule bu sözü sahibe kendi sohbetinde bir kez daha teyit ettirir.

## Dayanak

FU04 revizyonu tur 1 incelemesi F-1 (docs/records/reviews/MOD-0290-FU04/2026-12-01-56eda2b4-son-bakis.md): Platform ayrıştırıcısı boş/eksik candidatePrincipalIds'i reddediyor (TrustedWorkflowConsumerRequestParser.cs TryStringArray, items.Count == 0 → false).

## Karar — yalnız iki dosya

1. services/Diten.Platform/src/Diten.Platform.API/Models/Workflow/TrustedWorkflowConsumerRequestParser.cs (:68 ve :267-305): güvenilir başlatmada candidatePrincipalIds eksik ya da [] ise boş liste döner.
2. services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/Services/WorkflowInstanceStartCoordinator.cs: yalnız güvenilir yolda, şablonda da istekte de aday yoksa yeni bir 400 kodu (ör. WORKFLOW_TEMPLATE_CANDIDATES_MISSING). Boş koltuk 503 WORKFLOW_ASSIGNMENT_CANDIDATES_REQUIRED olarak kalır; MDM 400'ü yeniden denemez.
3. Normal başlatma (StartWorkflowInstanceHandler) değişmez.
4. Testler: eksik ve boş dizi kabul; şablon pozisyonundan atama; iki taraf boşsa yeni 400; boş koltuk yine 503; GLOBAL-PRODUCT-IDENTITY, GSKU ve LSKU akışları değişmez.
5. Platform dilimini MOD-0023 kulesi inceler (Destek haber veriyor).
