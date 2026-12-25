---
id: MOD-0023-FU05
name: "Workflow routing: role approver, requester's manager, conditional branch, parallel and quorum"
scope_title: "İş akışı motoru yönlendirme — rol onaycısı, talep edenin yöneticisi, koşullu dal / tutar eşiği, paralel ve n'de m"
parent: MOD-0023
parent_name: Workflow Designer (Approvals/SLAs/Escalations)
domain: platform-shared-services
service: Diten.Platform
port: 5057
shell: none
golden_reference: none
entity_base: TenantScopedEntity
form_field_count: 0
status: ready-for-dev
revision: "r6d (2026-12-03) — yalnız künye: status draft → ready-for-dev; approval_status alanı kaldırıldı; status_note eklendi (S-49: onay satırı künyesi ready-for-dev olan sürüme yazılır; r6c 7037098d metni, inceleme UYGUN docs/records/reviews/MOD-0023/2026-12-02-7037098d.md, onay satırı execution/approvals/approvals.tsv:149 GMG-ERP, PR #479 — draft sürüme yazıldığı için kodu yetkilendirmez; MOD-0180 r11, MOD-0147 S-49, MOD-0289 D127/2, MOD-0217 D134/2 emsali). Metin, kapsam, AC, dilim, sabotaj ve açık kararlar değişmedi; r6d için CT-APR-02 ve CT-APR-01 yok. r6c (2026-12-02) — yalnız dilim tablosu biçimi (onay aracı okuyabilsin); içerik değişmedi. r6b (2026-12-02) — bağımsız inceleme docs/records/reviews/MOD-0023/2026-12-02-8064291e.md (r6, UYGUN, tek DÜŞÜK F-1) ve sahip kararları docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-07.md DD-3 ve DD-8 işlendi: DD-3 CRM ve Inventory şablonlarında yalnız decision yasak, role: serbest (AC-53 (k), S-53j); DD-8 T-21 kapandı, paralel adımda eskale kardeşi genel yoldan kapatma girişimi 409 WORKFLOW_TASK_INVALID_STATE (AC-30 eki, S-30c…S-30e); kapanış 'Revizyon 6b' bölümünde; açık karar: T-4…T-12; r6b için CT-APR-02 ve CT-APR-01 yok. r6 (2026-12-02) — bağımsız inceleme docs/records/reviews/MOD-0023/2026-12-02-23ce610a.md (r5, F-1…F-3, KOŞULLU) CT kararlarıyla işlendi: F-1 koordinatör arayüzü değişmez, politika koordinatöre sona isteğe bağlı kurucu parametresiyle gelir (null = fail-closed), başlatma denetimi şablon düzeyine indi ve IsMultiTaskEvidenceReady düştü; F-2 CRM ve Inventory genel başlatma tüketicileri ölçüldü ve tek görev şablon kümesine girdi (Ali'ye ve CRM / Inventory sahiplerine bilgi); F-3 rol dizininde yalnız 2xx + geçerli gövde 'ulaşıldı' sayılır; CT kararları 'CT kararı (r6)' diye işaretli; kapanış tablosu 'Revizyon 6' bölümünde; açık: T-21 (sahip, Beste); r6 için CT-APR-02 ve CT-APR-01 yok. r5 (2026-12-02) — bağımsız inceleme docs/records/reviews/MOD-0023/2026-12-02-41210a6e.md (F-1…F-3, KOŞULLU) ve Ali'nin cevapları docs/records/decisions/2026-12/ali-answers-workflow-fu05-2026-12-02.md X-1…X-3 işlendi; T-2, T-3, T-18, T-19 kapandı; DL-2 `:n > 1` ve DL-3 kapıları açıldı; AC-53 koşulsuz, AC-54 yeni; CT kararları 'CT kararı (r5)' diye işaretli; kapanış tablosu 'Revizyon 5' bölümünde; açık: T-21 (sahip, Beste); r5 için CT-APR-02 ve CT-APR-01 yok. r4 (2026-12-02) — bağımsız inceleme docs/records/reviews/MOD-0023/2026-12-02-0b19c432.md (F-1…F-4, KOŞULLU) ve sahip kararları docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-06.md CC-1…CC-3 işlendi; MDM ve TimeEntry / Tasks tüketici bağları ölçüldü (origin/main e4b57133f); yeni açık kararlar T-18, T-19 (Ali, XMC-001), T-21; T-20 (CC-3) kapandı; CT kararları 'CT kararı (r4)' diye işaretli; kapanış tablosu 'Revizyon 4' bölümünde; r4 için CT-APR-02 ve CT-APR-01 yok. r3 (2026-12-02) — bağımsız inceleme docs/records/reviews/MOD-0023/2026-12-02-3eb075f7.md (F-1…F-12, KOŞULLU) ve sahip kararları docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-05.md BB-1…BB-3 işlendi (T-14, T-16, T-17 kapandı); CT kararları 'CT kararı (r3)' diye işaretli; kapanış tablosu 'Revizyon 3' bölümünde; r3 için CT-APR-02 ve CT-APR-01 yok. r2 (2026-12-02) — bağımsız inceleme docs/records/reviews/MOD-0023/2026-12-02-2a305583.md (F-1…F-16, UYGUN DEĞİL) ve sahip kararları docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-04.md AA-14…AA-16 işlendi; kapanış tablosu 'Revizyon 2' bölümünde; r2 için CT-APR-02 ve CT-APR-01 yok. r1 (2026-12-02) — ilk taslak. Girdi: sahip kararları 2026-12-02 (3) U-1…U-6 (docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-03.md), düzeltme planı D-27 (docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md:87), ana paket MOD-0023 (§17 ve Teslim dilimleri), iş kuyruğu work-packs/workflow/CT-QUEUE.tsv, motor kodu origin/main 7eb4c8354. r1 bağımsız incelemesi (CT-APR-02, 2026-12-02): UYGUN DEĞİL."
status_note: "ready-for-dev r6d — yalnız künye değişti (status draft → ready-for-dev, approval_status kaldırıldı; S-49). İçerik r6c 7037098d ile aynı: inceleme UYGUN (2026-12-02-7037098d), onay satırı approvals.tsv:149 (yazan bestepullukcu-alt, onaylayan GMG-ERP, HIGH, PR #479) draft sürüme yazıldı ve kodu yetkilendirmez. Kod izni yok — r6d kısa bağımsız kontrol (CT-APR-02) + yeni onay satırı (CT-APR-01, HIGH, yazan ≠ onaylayan, onaylayan Ali / GMG-ERP) bekler. Hâlâ bağlayan kapılar: DL-1 için WF-S17-DL2 kuyrukta DONE (bugün VERIFYING; T-10 — kodun main'de olması yetmez) ve T-4, T-5, T-6, T-9; XMC-001 maddeleri dilim kapısı olarak: CC-2 / X-2 (DL-3 ve DL-5: TimeEntry / Tasks şablonlarında role: ve decision yasağı aynı değişiklikte, o dosyalara dokunulmaz), AA-16 / X-3 (DL-2, DL-3: Auth'a yeni uç yok; ILineManagerResolver ve IApprovalRoleDirectory yalnız varsayılan arayüz yöntemi, mevcut sahteler değişmeden derlenir), CC-1 / X-1 (DL-5: çok görevli v2 tanım MDM'nin hiçbir şablonuna bağlanamaz, AC-52); açık kararlar T-4…T-12 (§25) kendi dilim kapısında kapanır; her dilim ayrı WP, kodu MOD-0023 sahibi yazar, başka kişi merge eder."
risk: HIGH
risk_reason: "Onay yetkisi (kim karar verebilir: rol üyeliği Auth'tan canlı, yönetici zinciri), durum geçişi (paralel sayım, imkânsızlık reddi, kardeş iptali, koşulla atlama), kalıcı şema eki (örnek bağlamı, sürüm şema işareti, adım karar alanları), dış servis çağrısı (Auth iç uçları), güvenilir tüketici sözleşmesine eklemeli alan (Treasury / MDM başlatmaları) ve tek görev varsayan tüketiciler (MDM kanıt bağı; Platform içi genel başlatan TimeEntry / Tasks — r4 ölçümü; r5: MDM'nin genel başlatmalı şablonu ve Tasks incelemesi; r6: CRM ve Inventory genel başlatmaları), başka modüllerin üç arayüzüne varsayılan yöntem eki (X-3, F-2; r6: politika arayüzünde tek yöntem). CONTRACT §3.2 tetikleyicileri: yetki, şema değişikliği, entegrasyon; ayrıca ilk onay. Belirsizlikte HIGH."
owner: "platform-shared-services — MOD-0023 sahibi (CT · İş akışı); kodu sahip yazar, başka kişi merge eder (ana paket D32/1 emsali)"
approver: TBD
branch: TBD
started: 2026-12-02
target: TBD
evidence_level: E4
mockup: "DL-1…DL-5 ekran değiştirmez (shell: none). DL-6 isteğe bağlı ve ayrı onaylıdır; brief + mockup DL-6 açılırken."
dependencies: [MOD-0023 (ebeveyn; §17 DL-1 ve DL-2 — kuyrukta VERIFYING), MOD-0288 (pozisyon, ReportsToPositionId, ILineManagerResolver — r5: varsayılan arayüz yöntemi eki, X-3), MOD-0018 / Diten.AuthService (rol çözümü ve üyelik iç uçları — tüketilir, değişmez; AA-16 ve X-3: yeni uç yok; r5: yalnız Platform istemcisi IApprovalRoleDirectory varsayılan yöntem eki), MOD-0021 (merkezi denetim), Görev Merkezi (WorkAggregation, WorkflowApprovalWorkItemProvider)]
---

# MOD-0023-FU05 — İş akışı motoru yönlendirme: rol onaycısı, talep edenin yöneticisi, koşullu dal / tutar eşiği, paralel ve n'de m

> **ready-for-dev (r6d, 2026-12-03; r1…r6c 2026-12-02).** `status: ready-for-dev`. Bu sürüm kod izni vermez. Kod ancak (1) künye `approved` / `ready-for-dev`, (2) bağımsız
> inceleme kaydı (CT-APR-02), (3) onay satırı (CT-APR-01; HIGH: yazan ≠ onaylayan, `approvers.tsv` `high: evet`) ve (4) §24 dilim
> kapıları kapandıktan sonra yazılır. Ana paketin onayı yalnız §17'yi kapsar (`execution/approvals/approvals.tsv:31`, "yalnız §17");
> bu FU o onaya dayanmaz (U-1). Açık PR #49 (MOD-0023-FU01) olduğu gibi kalır; FU05 onun üstüne kurulmaz (U-6).
>
> **r6d revizyon notu (2026-12-03, yalnız künye).** `status: draft` → `ready-for-dev`; `status_note` eklendi. `approval_status: none` alanı kaldırıldı: paket standardında tanımlı değil, onayın kaynağı `approvals.tsv`'dir ve `scripts/ct_queue.py` `pack_approval_limit` bu alanın `approved` dışındaki her değerinde (`none`, `pending` dahil) dağıtımı her kipte durdurur (ölçüldü 2026-12-03) — MOD-0289 D127/2, MOD-0217 D134/2 deseni. Gerekçe (S-49): r6c (`7037098d…`) bağımsız incelemesi UYGUN (`docs/records/reviews/MOD-0023/2026-12-02-7037098d.md`) ve onay satırı `execution/approvals/approvals.tsv:149` (yazan `bestepullukcu-alt`, onaylayan Ali / `GMG-ERP`, HIGH; PR #479) var, ama satır künyesi `draft` olan sürüme yazıldı ve kodu yetkilendirmez (`scripts/pack_approval.py` `DRAFT_WARNING`); onay satırı künyesi `ready-for-dev` olan sürüme yazılır (MOD-0180 r11, MOD-0147 S-49 emsali). Metin, kapsam, AC, dilim, sabotaj ve §25 açık kararları değişmedi; §18 ve §24'teki "r6 için CT-APR-02 + CT-APR-01" bu sürümün (r6d) LF sha256'sı için okunur.
>
> **Hâlâ bağlayan kapılar.** (1) r6d için kısa bağımsız kontrol (CT-APR-02) ve yeni onay satırı (CT-APR-01; HIGH, yazan ≠ onaylayan, onaylayan Ali / `GMG-ERP`). (2) DL-1: WF-S17-DL2 kuyrukta (`execution/domains/platform-shared-services/work-packs/workflow/CT-QUEUE.tsv`) `DONE` olmalı — bugün `VERIFYING`; kod `1e5615697` + `07caa63c1` main'de, ama T-10 gereği yetmez; DL-1'in öteki kapıları T-4, T-5, T-6, T-9 (§24). (3) XMC-001 maddeleri (cevapları §25'te; dilim kapısı olarak bağlar): CC-2 / X-2 — TimeEntry / Tasks şablonlarında `role:` (DL-3) ve `decision` (DL-5) yasağı aynı değişiklikte, o dosyalara dokunulmaz; AA-16 / X-3 — Auth'a yeni uç yok, `ILineManagerResolver` (DL-2) ve `IApprovalRoleDirectory` (DL-3) yalnız varsayılan arayüz yöntemiyle, mevcut sahteler değişmeden derlenir; CC-1 / X-1 — DL-5'te çok görevli v2 tanım MDM'nin hiçbir iş akışı şablonuna bağlanamaz (AC-52). (4) Her dilim ayrı WP; kodu MOD-0023 sahibi yazar, başka kişi merge eder.
>
> **İşaretler.** "**CT önerisi**" yazan her seçim sahip kararı değildir; §25'teki açık kararlarla birlikte onaya gider. "**ölçülmedi**"
> yazan her şey bu oturumda ölçülmemiştir ve iddia değildir.

## Revizyon 6b (2026-12-02) — küçük düzeltme

- **Girdiler.** Bağımsız inceleme `docs/records/reviews/MOD-0023/2026-12-02-8064291e.md` (r6, sha `8064291e…`; UYGUN; tek DÜŞÜK F-1) ve
  sahip kararları `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-07.md` DD-3 ve DD-8 (Beste).
- **DD-3 (sahip kararı).** CRM ve Inventory şablonlarında **yalnız `decision`** (paralel / n'de m) yasaktır; `role:` adımı **serbesttir**.
  TimeEntry / Tasks / MDM satırları değişmez (X-1, X-2).
- **Gerekçe (ölçüm, origin/main `e4b57133f`).** `role:` yalnız `decision` yazılmamış adımda kullanılabilir (BB-1; `decision`'lı adımda
  yayında 400, §8.4). Böyle bir adım tek görev açar; ilk yanıtlayan rol üyesi karar verir. r6'da ölçülen tek görev varsayımları bu adımda
  bozulmaz: geri çekme tek açık görevi seçip tek iptal gönderir (CRM `WorkflowApprovalCore.cs:221-230`, Inventory `WorkflowHandlers.cs:122-136`);
  CRM kararı ilk açık görevle verir (`WorkflowApprovalCore.cs:299-313`); onaylayan son `ActionedBy`'dır (`:651-655`) ve tek görevde tek
  kişidir. Yasak, U-2'nin rol onaycısı özelliğini bu tüketiciler için sahipleri sorulmadan kapatıyordu (inceleme F-1).
- **DD-8 → T-21 kapandı (sahip kararı).** Paralel adımda eskale kardeşi genel yoldan kapatma girişimi 409 `WORKFLOW_TASK_INVALID_STATE`;
  görev, kardeş, örnek ve geçiş günlüğü yazılmaz. Ölçüm (`WorkflowTaskTransitionSupport.cs:629-697`; origin/main `e4b57133f`, dosya `170cc09a2`'ye kadar
  değişmedi): genel iptal bugün yalnız **verilen** görevi sınar; görev `WasEscalated` (`Status = Escalated` ya da `EscalationLevel > 0`,
  `:1031-1032`) ve `allowEscalated = false` ise `InvalidState` (`:679-682`) → 409 `WORKFLOW_TASK_INVALID_STATE` (`:1034-1039`). Genel uç
  `AllowEscalated`'ı istek gövdesinden hiç bağlamaz (`CancelWorkflowTaskCommand.cs:8`; B3 yorumu `:670-673`); yalnız sahip modülün süreç
  içi geri çekmesi `true` verir (ör. `TimesheetApprovalService.cs:265`, `TaskApprovalService.cs:383`). FU05 aynı sınamayı aynı
  `StepRunId`'nin açık kardeşlerine genişletir (§8.6.5). AC-30 eki; S-30c…S-30e.
- **Değişen yerler.** DD-3: Revizyon 6 notu (F-2 "Yasak" maddesi; "Onaylayanın dikkatine" 3. madde), §8.6.5 tablosunun CRM ve Inventory
  satırları ve "Yasak neden" maddesi, AC-53 (g), (h); yeni AC-53 (k) ve S-53j; S-53f, S-53g daraldı; r6 kapanış tablosunun F-2 satırı,
  §7, §12, §13, §19.3, §23 DL-3 satırı, §24 DL-3 satırı (AC-53 (k), S-53j; (g)…(i) ve S-53f…S-53h DL-5'te kaldı) ve §24 DL-5 satırı ((k)
  yinelenir, S-53j), künye `revision`. DD-8: §8.6.5 "Eskale kardeş" ve "Tek iptal gönderen tüketiciler" maddeleri, §13, AC-30 eki
  (S-30c…S-30e), §18 açık kararlar satırı, §20, §24 DL-5 satırı, §25 T-21.
- **Tarihsel metin.** Eski revizyon notlarında (r3…r6 bölümleri) CRM / Inventory `role:` yasağını ya da "T-21 açık"ı anlatan cümleler o
  revizyonun kaydıdır; geçerli durum bu not, §8.6.5, AC-53 ve §25'tir.
- **Bu revizyon kod izni vermez.** Durum `draft`, onay `none`; r6b için CT-APR-02 ve CT-APR-01 yok.

## Revizyon 6 (2026-12-02) — karar notu

- **Girdiler.** Bağımsız inceleme `docs/records/reviews/MOD-0023/2026-12-02-23ce610a.md` (r5, sha `23ce610a…`; F-1…F-3; sonuç
  KOŞULLU; engel yok) ve CT'nin bu üç bulgu için verdiği kararlar (CT oturumu, 2026-12-02). Önceki kararlar U-1…U-6, AA-14…AA-16,
  BB-1…BB-3, CC-1…CC-3 ve X-1…X-3 değişmedi.
- **F-1 → koordinatör arayüzü değişmez (CT kararı r6).**
  - `IWorkflowInstanceStartCoordinator` (`IWorkflowInstanceStartCoordinator.cs:5-12`) ve `StartTrustedWorkflowInstanceHandler`
    değişmez. `WorkflowInstanceStartCoordinator` politikayı kurucusunun **sonuna eklenen isteğe bağlı parametreyle** alır
    (`ITrustedWorkflowStartAuthorizationPolicy? trustedStartPolicy = null`; ad CT önerisi). Desen yayın işleyicisininkiyle aynıdır:
    kurucu bugün de isteğe bağlı parametrelerle biter (`WorkflowInstanceStartCoordinator.cs:35-45`); kayıt (`DependencyInjection.cs:387-388`)
    değişmez; koordinatörü doğrudan kuran iki test (`TrustedWorkflowCancellationMongoTests.cs:251`,
    `TrustedWorkflowTerminalDecisionEvidenceMongoTests.cs:306`; ikisi de yedi konumsal argüman) değişmeden derlenir.
  - `null` = fail-closed: politika verilmeden kurulan koordinatörde çok görevli v2 sürümle güvenilir başlatma 409
    `WORKFLOW_DEFINITION_CONSUMER_BINDING_CONFLICT` alır, rezervasyondan önce, hiçbir şey yazılmaz. v1 ve çok görevli olmayan v2
    başlatmaları etkilenmez (iki doğrudan kuran test v1 başlatır).
  - **Ölçümün sonucu (CT kararı r6).** Koordinatör `StartAsync`'te istemci kimliğini, nesne türünü ve şablon seçicisini alır; `ServiceName`
    ve `Audience`'ı almaz (`IWorkflowInstanceStartCoordinator.cs:7-12`; işleyici bu ikisini yalnız `IsAuthorized`'a verir,
    `StartTrustedWorkflowInstanceHandler.cs:27-33`). r5'in `IsMultiTaskEvidenceReady(TrustedWorkflowStartAuthorizationRequest)` yöntemi
    `IsAuthorized` ile aynı tam eşleşmeyi istediği için koordinatörden çağrılamaz. Bu yüzden başlatma denetimi **şablon düzeyine** iner:
    koordinatör çözdüğü şablonla (`WorkflowInstanceStartCoordinator.cs:85`) `HasUnreadyMultiTaskBinding(template.Id, template.TemplateCode)`
    sorar. `IsMultiTaskEvidenceReady` düşer; politika arayüzüne **tek** varsayılan yöntem eklenir (§8.6.5).
    - Sonuç yayındaki kuralla aynıdır: bir şablona bağlı **bütün** girişler hazır olmadıkça o şablon çok görevli v2 sürümle güvenilir
      başlatılamaz.
    - Fark: aynı şablona iki giriş bağlıysa ve biri hazır, biri değilse, hazır girişin istemcisi de 409 alır. Bu daha dardır ve
      fail-closed'dır; FU05'te hiçbir giriş hazır değildir (X-1), bugün etkisi yoktur.
  - Şart (inceleme F-1, X-3): `ItemActivationTrustedStartAuthorizationTests.cs:114` (`RecordingCoordinator`) ve
    `TrustedWorkflowStartAuthorizationTests.cs:22-37` (Strict Moq; `StartAsync` kurulumu ifade ağacıdır, `:38-40`) değişmeden derlenir ve
    yeşil kalır. Sabotaj S-54d: `StartAsync`'e sona isteğe bağlı parametre eklenirse derleme `:114`'te CS0535, `:38-39`'da CS0854 ile
    kırmızı. AC-52 (i), (j); AC-54.
- **F-2 → CRM ve Inventory tek görev şablon kümesine girdi (CT kararı r6; Ali'ye ve CRM / Inventory sahiplerine bilgi).**
  - Ölçüldü (tam gövde; ayrıntı §19.2 r6): iki servis de Gateway üzerinden, kullanıcının belirteciyle genel başlatır
    (`GatewayClaimWorkflowClient.cs:80`, Inventory `GatewayWorkflowClient.cs:76`). CRM'de altı başlatma çağrısı, sekiz şablon kodu (üçü
    ülke biçimli aile) ve on nesne türü var; Inventory'de bir (karantina kararı onayı). Tablo §8.6.5.
  - **Aynı tek görev varsayımı (ölçüm).**
    - Geri çekme örneğin tek açık görevini seçip tek iptal gönderir: CRM `WorkflowApprovalCore.cs:221-230` (aynısı
      `ClaimReviewHandlers.cs:336-346`, `KnowledgePathReviewHandlers.cs:259-267`, `RegulatoryTextLifecycle.cs:277-285`); Inventory
      `WorkflowHandlers.cs:122-136`.
    - CRM kararı ilk açık görevle verir (`WorkflowApprovalCore.cs:299-313`) ve tur başına tek karar kaydı tutar (`:344-356`).
    - Onaylayan tek kişi diye okunur: CRM uzlaştırması son `ActionedBy`'ı alır (`WorkflowApprovalCore.cs:651-655`,
      `PricingApproval.cs:323-324`, `PreOrderApprovalService.cs:345-347`) ve CRM'in kendi görevler ayrılığı denetimini (yazar, son
      düzenleyen, gönderen; `WorkflowApprovalCore.cs:79-82`, `:467-472`, `:486-492`) yalnız o kişiye uygular. Inventory onaylayanı ve imza
      kimliğini son karar satırından okur (`QuarantineWorkflow.cs:256-271`, dört göz V17) ve başlatma yorumu açıkça "MOD-0023 assigns ONE
      candidate" der (`:42-44`). Çıkarım: aday başına görevli adımda öteki onaylayanlar bu denetimlerden geçmez.
  - **Yasak** (r6b, DD-3 sahip kararı): v2 sürümde en az bir `decision` adımı → yayında 400, genel başlatmada 409, kod
    `WORKFLOW_DEFINITION_CONSUMER_BINDING_CONFLICT`. `role:` adımı bu şablonlarda **serbesttir**: `decision` yazılmamış rol adımı tek görev
    açar ve yukarıdaki üç varsayımı (tek iptal, ilk açık görevle karar, tek onaylayan) bozmaz (`WorkflowApprovalCore.cs:221-230`,
    `:299-313`, `:651-655`; Inventory `WorkflowHandlers.cs:122-136`). AC-53 (k), S-53j.
  - **Küme kaynakları (CT kararı r6).** Platform CRM ve Inventory yapılandırmasını okuyamaz; MDM satırının deseni kullanılır: kod
    sabitleri (CRM ve Inventory varsayılanları), CRM'in ülke biçimli kodları için ordinal önekler (`CLAIM-LOCAL-MLR-`, `KP-MLR-`,
    `KP-REG-`) ve Platform yapılandırmasıyla **yalnız eklenebilen** listeler (`Workflow:SingleTaskConsumers:CrmTemplateCodes`,
    `Workflow:SingleTaskConsumers:InventoryTemplateCodes`; adlar CT önerisi). Genel başlatmada nesne türü denetimi: CRM `crm.` ve
    `commercial.` önekleri, Inventory `quarantine.decision` (tam eşitlik).
  - **Tüketicinin 409'u nasıl işlediği (ölçüm).** CRM bu 409'u `Rejected` sayar (`GatewayClaimWorkflowClient.cs:94-103`); onay akışları
    kullanıcıya 400 `workflow_request_rejected` döner ve kayıt değişmez (`WorkflowApprovalCore.cs:90-91`, `:171-174`). Ön sipariş
    `Rejected`'ı ayırmaz, 503 "ulaşılamadı" der (`PreOrderApprovalService.cs:84-93`): yanıltıcı ama fail-closed (bilgi notunda).
    Inventory `Rejected` → 400 `WorkflowRejected`, karar `StartFailed`, hiçbir şey taşınmaz (`GatewayWorkflowClient.cs:88-97`,
    `QuarantineWorkflow.cs:68-79`).
  - Bugünkü kullanım etkilenmez: Inventory kendi şablonunu v1 yayımlar (`workflow_schema_v1`, `QuarantineWorkflowPort.cs:86`;
    `WorkflowHandlers.cs:238-239`); CRM şablonlarını W3-CFG / W6-CFG kurar (`WorkflowApprovalCore.cs:18-19`, `PricingApproval.cs:15`; hangi
    şema metniyle yayımlandıkları **ölçülmedi**, §19.3). v1 sürümler kapıdan geçer.
  - §8.6.1 ve §19.3'teki "ölçülen tüketiciler" cümleleri düzeltildi. AC-52 (h)'nin kontrol nesne türü `crm.x` artık CRM önekine düştüğü
    için `other.x` oldu.
- **F-3 → rol dizininde "ulaşıldı" yalnız 2xx + geçerli gövde (CT kararı r6).** `AuthServiceApprovalRoleDirectory.TryResolveAsync`'in
  geçersiz kılmasında aşağıdakilerin hepsi `DirectoryReachable = false` verir; yayında 503 `WORKFLOW_ROLE_DIRECTORY_UNAVAILABLE`, sürüm
  yazılmaz:
  - boş kiracı ya da boş `InternalApiKey` erken dönüşü (`AuthServiceApprovalRoleDirectory.cs:33-38`);
  - 401, 403 ve öteki 2xx dışı yanıtlar (`:49-52`);
  - taşıma hatası ve zaman aşımı (`:65-68`);
  - 2xx bozuk gövde: JSON hatası, `null` gövde (`:54-59`) ve aynı ada iki satır (bugün `ToDictionary` `ArgumentException` fırlatır ve
    yakalanmaz, `:55-58`).
  - Adım açılışı bugünkü `ResolveAsync` ile kalır: aynı durumlar boş sözlük verir → 409 `WORKFLOW_NO_ELIGIBLE_APPROVER` (aynı ada iki
    satır hariç: `ResolveAsync` bu istisnayı bugün de yakalamaz; ölçülmedi, §8.4, §19.3). Karar anı değişmez (403).
  - "Öteki 2xx dışı yanıtlar" kısmı CT kararının genellemesidir: Auth "rolde değil"i 2xx yanıtla bildirir (X-3); 2xx dışı hiçbir yanıt
    "rol yok" kanıtı değildir. AC-17 satırları ve S-17c…S-17e.
- **CT kararları (bu revizyon).** "**CT kararı (r6)**" diye işaretli: koordinatöre sona isteğe bağlı politika parametresi; başlatma
  denetiminin şablon düzeyine inmesi ve `IsMultiTaskEvidenceReady`'nin düşmesi; CRM ve Inventory'nin kümeye girmesi, kod önekleri,
  yapılandırma listeleri ve nesne türü önekleri; rol dizininde "ulaşıldı" tanımı. Sahip kararı değildir; paketle birlikte onaya gider.
- **Kod ölçümü.** Atıflar origin/main `e4b57133f` üzerinde `git show origin/main:<yol>` ile okundu (bu oturumda fetch yapılmadı; uç r5
  ile aynı). Build ve test koşulmadı.
- **Onaylayanın dikkatine: r5'ten r6'ya anlam değişiklikleri.**
  1. Güvenilir başlatmada çok görevli v2 denetimi şablon düzeyidir: eşleşen giriş hazır olsa da şablona bağlı hazır olmayan başka giriş
     varsa 409.
  2. `ITrustedWorkflowStartAuthorizationPolicy`'ye iki değil **tek** varsayılan yöntem eklenir (`HasUnreadyMultiTaskBinding`).
  3. CRM'in on nesne türlü onay akışları (itiraz yanıtı, ziyaret kanıtı istisnası, fiyat listesi / fiyat kuralı, ön sipariş, claim çekirdek / yerel /
     ülke sürümü, bilgi yolu revizyonu, güvenlilik metni / ülke yasal profili) ve Inventory karantina kararı onayı `decision` içeren v2
     sürüme kapalıdır (yayında 400; r6b, DD-3: `role:` serbest); `crm.`, `commercial.` önekli ya da `quarantine.decision` nesne türüyle genel başlatma,
     etkin sürüm yasağı çiğniyorsa 409.
  4. Rol dizini: 401 / 403, boş anahtar / kiracı, bozuk gövde ve öteki 2xx dışı yanıtlar yayında artık 503'tür (r5'te 400
     `WORKFLOW_DEFINITION_ROLE_UNKNOWN` idi).
- **Bu revizyon kod izni vermez.** Durum `draft`, onay `none`. r6 için yeni bir bağımsız inceleme (CT-APR-02) gerekir.

### Bulgu → kapanış tablosu (r6)

| Bulgu | Önem | Kapanış (r6) | Yer | Durum |
|---|---|---|---|---|
| F-1 | ORTA | CT kararı (r6): `IWorkflowInstanceStartCoordinator` ve `StartTrustedWorkflowInstanceHandler` değişmez; koordinatör politikayı sona eklenen isteğe bağlı kurucu parametresiyle alır (`null` = fail-closed, çok görevli v2 reddi). Ölçüm: koordinatör `ServiceName` / `Audience` almaz → başlatma denetimi şablon düzeyi (`HasUnreadyMultiTaskBinding(template.Id, template.TemplateCode)`), `IsMultiTaskEvidenceReady` düştü. `ItemActivationTrustedStartAuthorizationTests.cs:114` ve `TrustedWorkflowStartAuthorizationTests.cs:22-37` değişmeden derlenir; S-54d (CS0535 / CS0854), S-54e (`null` politika), S-52j (şablon düzeyi). | Revizyon 6, §3, §5, §8.6.5, §19.2 r6, AC-52 (i), (j), AC-54, §17, §24 | kapandı |
| F-2 | ORTA | CT kararı (r6): CRM (altı başlatma çağrısı, sekiz şablon kodu, on nesne türü) ve Inventory (karantina) ölçüldü; aynı tek görev varsayımı (tek iptal, ilk açık görevle karar, onaylayan = son `ActionedBy` / son karar satırı) → tek görev şablon kümesine girdi; yasak yalnız `decision` (400 / 409; r6b, DD-3: `role:` serbest). Kodlar ve nesne türleri §8.6.5 tablosunda. AC-53 (g)…(k); S-53f…S-53j. AC-52 (h) kontrol türü `other.x`. Ali'ye ve CRM / Inventory sahiplerine bilgi. | Revizyon 6, §1, §2.2, §3, §5, §6, §8.6.1, §8.6.5, §12, §13, §19.2 r6, §19.3, §20, §21, §24, AC-52 (h), AC-53 | kapandı (pakette); bilgi notu gider |
| F-3 | DÜŞÜK | CT kararı (r6): `TryResolveAsync`'te yalnız 2xx + geçerli gövde "ulaşıldı"; boş anahtar / kiracı, 401 / 403, öteki 2xx dışı, taşıma / zaman aşımı, bozuk gövde → `DirectoryReachable = false` (yayında 503, adım açılışında 409). AC-17 satırları; S-17c…S-17e. | §8.4, §12, §13, AC-17, §17, §24 | kapandı |

## Revizyon 5 (2026-12-02) — karar notu

- **Girdiler.** Bağımsız inceleme `docs/records/reviews/MOD-0023/2026-12-02-41210a6e.md` (r4, sha `41210a6e…`; F-1…F-3; sonuç
  KOŞULLU; engel yok). Ali'nin cevapları `docs/records/decisions/2026-12/ali-answers-workflow-fu05-2026-12-02.md` X-1, X-2, X-3 (Ali'nin
  Beste'ye mesajı, Beste sohbete aktardı; "main'den ölçüldü"). Önceki kararlar U-1…U-6, AA-14…AA-16, BB-1…BB-3, CC-1…CC-3 değişmedi.
- **Ali'nin cevaplarının pakete etkisi.**
  - **X-1 → T-18 kapandı.** DL-5 tüketici bağı kapısı **MDM'nin bütün iş akışı şablonlarını** kapsar: FU05'te çok görevli v2 tanım hiçbir
    MDM şablonuna bağlanamaz. Gevşetme ileride MDM'de ayrı iştir. Ölçüm (§19.2 r5) MDM'nin iki başlatma yolunu gösterdi:
    - **Güvenilir uç:** GP kimlik, GP düzeltme, GP emeklilik talebi, GSKU kimlik / düzeltme / emeklilik talebi, LSKU kimlik / emeklilik
      talebi ve kalem etkinleştirme (`PlatformProductIdentityWorkflowClient.cs:16-20`; şablon kodları MDM yapılandırmasında,
      `Diten.MdmService.Api/appsettings.Development.json:21-57`). Platform'un bağ doğrulayıcısı yalnız `ServiceName = Diten.MDM` kabul eder
      (`ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs:79`): bugün **her güvenilir bağ bir MDM bağıdır**.
    - **Gateway üzerinden genel başlatma:** rakip ürün önerisi onayı, şablon `MDM-COMP-PROPOSAL` (`WorkflowApprovalCore.cs:30`, nesne
      türü `mdm.competitor-proposal` `:41-42`; başlatma `GatewayWorkflowClient.cs:80`). Ali'nin metni bu yolu adıyla anmıyor;
      "MDM'nin bütün iş akışı şablonları" gereği kapsama alındı — **CT kararı (r5; X-1'in ölçümle kapsamı; Ali'ye bilgi)**.
    - `MultiTaskEvidenceReady` bağ girişinde kalır (ileride MDM'deki ayrı işin kancası); FU05'te hiçbir giriş `true` yazılmaz.
  - **X-2 → T-19 kapandı ("evet").** TimeEntry / Tasks şablonlarında `decision` ve `role:` yayını **reddedilir**; AC-53 koşulsuz ve
    sabotajlı. Kapsam: `timesheet-approval`, Tasks onay şablonu (varsayılan `task-approval`) ve inceleme F-1'in ölçtüğü Tasks inceleme
    şablonu (varsayılan `task-review`). `task-review` aynı riski taşır (ölçüm §19.2 r5): görev başına iptal döngüsü
    (`TaskReviewService.cs:424-445`; ilk başarısız komutta `false`, `:438-443`), aynı genel başlatma (`:289-322`) ve yetim taraması bu türü
    de tarar (`SweepWorkflowOrphansHandler.cs:52-53`). Bu genişletme **CT kararıdır (r5; X-2'nin kapsam genişletmesi; Ali'ye bilgi)**.
    Yukarı yönlü iş talebi şablonu (`task-upward-request`, `TaskUpwardRequestService.cs:102-125`) ölçüldü ve **dahil edilmedi** (CT
    kararı r5): iptal döngüsü yok, tek görev okuması yok, yetim taramasında yok (§19.2 r5). Ali isterse kümeye tek satırla girer (Ali'ye
    bilgi). Kalıcı çözüm (örnek zaten iptalse geri çekmeyi başarı saymak) Ali'nin sonraki işidir (§20).
  - **X-3 → T-2 ve T-3 kapandı.** `IApprovalRoleDirectory`'deki "ulaşılamadı ≠ rol yok" ayrımı ve `ILineManagerResolver`'da koltuktan
    başlayan yöntem **varsayılan arayüz yöntemi** olarak eklenir (imzalar §8.3, §8.4). Auth'a yeni uç yok. Mevcut test sahteleri
    (`DocumentApprovalRouteTests.cs:596`, `:627`; `W5Fix2InternalDispatchMongoTests.cs:368`) değişmeden derlenir: AC-54. DL-2'nin
    `:n > 1` kısmı ve DL-3 kapısı açıldı (§24).
- **İnceleme bulguları.** F-1 X-2 ile kapandı (yukarıda). F-2: `ITrustedWorkflowStartAuthorizationPolicy` eki de iki varsayılan arayüz
  yöntemidir; imza yayında şablon düzeyi, başlatmada eşleşen giriş (§8.6.5); AC-52 cümlesi buna göre. F-3: S-52d, S-52e, S-52f.
- **CT kararları (bu revizyon).** "**CT kararı (r5)**" diye işaretli: MDM genel başlatma yolunun kapsama alınması; `task-review`'ın
  yasağa girmesi ve `task-upward-request`'in dışarıda kalması; varsayılan yöntemlerin fail-closed gövdeleri; tek görev şablon kümesinin
  kaynakları (§8.6.5); başlatmadaki ikinci denetim (nesne türü). Sahip kararı değildir; paketle birlikte onaya gider.
- **Kod ölçümü.** Atıflar origin/main `e4b57133f` üzerinde `git show origin/main:<yol>` ile okundu (bu oturumda `git fetch` sonrası
  origin/main değişmedi; r4 atıfları geçerli). Build ve test koşulmadı.
- **Onaylayanın dikkatine: r4'ten r5'e anlam değişiklikleri.**
  1. TimeEntry onay, Tasks onay ve Tasks inceleme şablonlarına `role:` (DL-3'ten) ya da `decision` (DL-5'ten) içeren v2 sürüm
     yayımlanamaz (400); bu şablonlarla genel başlatmada etkin sürüm böyleyse 409, hiçbir şey yazılmaz.
  2. MDM'nin genel başlatmalı şablonu ve `mdm.` önekli nesne türüyle genel başlatma da çok görevli v2'ye kapalıdır (400 / 409).
  3. `manager:requester:{n}` DL-2'de n ∈ 1…3 ile gelir (T-3'ün önerisi X-3 ile onaylandı).
  4. Yayında Auth'a ulaşılamazsa 503 `WORKFLOW_ROLE_DIRECTORY_UNAVAILABLE`; karar anında davranış değişmez (403).
  5. Üç arayüze varsayılan yöntem eklenir; varsayılan gövdeler fail-closed'dır (sahte uygulamada "kimse yok" / "bağ hazır değil").
- **Bu revizyon kod izni vermez.** Durum `draft`, onay `none`. r5 için yeni bir bağımsız inceleme (CT-APR-02) gerekir.

### Bulgu → kapanış tablosu (r5)

| Bulgu / karar | Önem | Kapanış (r5) | Yer | Durum |
|---|---|---|---|---|
| F-1 | ORTA | X-2 (Ali, "evet") + CT kararı (r5): `TaskReviewService` ölçüldü (`:142` şablon kodu, `:289-322` genel başlatma, `:424-445` görev başına iptal, `:436` `AllowEscalated`, `:530-534` v1 yayını); aynı risk → yasağa girdi. `TaskUpwardRequestService` ölçüldü (`:50`, `:102-125`, `:207`; iptal yok; bağ yalnız `CreateTaskItemHandler.cs:500`'de yazılır; yetim taraması dışında `SweepWorkflowOrphansHandler.cs:52-53`) → dışarıda, Ali'ye bilgi. AC-53 koşulsuz; S-53a…S-53e. | Revizyon 5, §6, §8.6.1, §8.6.5, §19.2 r5, §20, §24, §25 T-19, AC-53 | kapandı |
| F-2 | DÜŞÜK | `ITrustedWorkflowStartAuthorizationPolicy`'ye iki varsayılan arayüz yöntemi: `HasUnreadyMultiTaskBinding(Guid templateId, string templateCode)` (yayın, şablon düzeyi; varsayılan `true`) ve `IsMultiTaskEvidenceReady(TrustedWorkflowStartAuthorizationRequest request)` (başlatma, `IsAuthorized` ile aynı tam eşleşmeli giriş; varsayılan `false`). Yayın işleyicisine sona isteğe bağlı kurucu parametresi; `null` = fail-closed. Sahteler `TrustedWorkflowStartAuthorizationTests.cs:107`, `:112` değişmeden derlenir (AC-52, AC-54). | §3, §5, §8.6.5, AC-52, AC-54 | kapandı |
| F-3 | DÜŞÜK | S-52d (işaret yok sayılır → (e) kırmızı), S-52e (iki koşu: yalnız `TemplateId` / yalnız `TemplateCode` eşleşmesi → (a) ya da (f) kırmızı), S-52f (muafiyet kaldırılır → (c) kırmızı). | AC-52, §17, §24 | kapandı |
| X-1 (T-18) | — | MDM'nin bütün şablonları: güvenilir bağlar (hepsi MDM, `:79`) + genel başlatmalı MDM şablonu (CT kararı r5). AC-52 (g), (h); S-52g, S-52h. | Revizyon 5, §2.2, §8.6.5, §12, §13, §25 T-18, AC-52 | kapandı (X-1) |
| X-2 (T-19) | — | Yasak uygulanır; kapsam `timesheet-approval`, Tasks onay, Tasks inceleme (CT kararı r5). | Revizyon 5, §8.6.5, §12, §13, §24, §25 T-19, AC-53 | kapandı (X-2) |
| X-3 (T-2, T-3) | — | Varsayılan arayüz yöntemleri (imza §8.3, §8.4); Auth'a uç yok; AC-14 ve AC-17 koşulsuz; AC-54; S-54a…S-54c. | §5, §6, §7, §8.1.2, §8.3, §8.4, §24, §25 T-2, T-3, AC-14, AC-17, AC-54 | kapandı (X-3) |

## Revizyon 4 (2026-12-02) — karar notu

- **Girdiler.** Bağımsız inceleme `docs/records/reviews/MOD-0023/2026-12-02-0b19c432.md` (r3, sha `0b19c432…`; F-1…F-4; sonuç
  KOŞULLU; engel yok). Sahip kararları `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-06.md` CC-1, CC-2, CC-3 (Beste,
  sohbette: MDM bağı "tamam"; TimeEntry / Tasks "Ali'nin sayfası, ona bilgi gönderelim"; bağlam daraltması "tamam"). Önceki kararlar
  U-1…U-6, AA-14…AA-16 ve BB-1…BB-3 değişmedi; BB-3 CC-1 ile aynen yeniden teyit edildi.
- **Sahip kararlarının pakete etkisi.**
  - **CC-1 → DL-5 kapısı (F-1).** Çok görevli v2 tanım, ilgili tüketici paketi `ApprovalTaskId` / `TaskStatus` bağını gevşetmeden o
    tüketicinin güvenilir şablonuna bağlanamaz. MDM bağı ölçüldü (§8.6.5, §19.2); "ölçülmedi" satırı kalktı (§19.3). Zorlama yolu
    CT önerisidir: yayında ve güvenilir başlatmada güvenilir tüketici şablon bağlarına karşı denetim (§8.6.5 "Tüketici bağı kapısı",
    AC-52, S-52a…S-52c). MDM tarafının gevşetilmesi Ali'ye XMC-001 sorusudur: **T-18 açık**. BB-3 aynen kalır; iptal ve terminal
    kanıtında görev kimliğinin tüketicinin bildiği görevden farklı olabileceği açıkça yazıldı (§8.6.5, §8.6.6).
  - **CC-2 → T-19 açık (F-2).** TimeEntry / Tasks tüketicileri ölçüldü (§19.2). İkisi de güvenilir uç değil, motorun genel başlatma
    komutunu süreç içinden çağırır. Risk ve öneri (bu şablonlarda `decision` ve `role:` yayını şimdilik reddedilir) T-19'da; uygulanması
    Ali'nin cevabına bağlıdır, **varsayılan uygulanmaz**. AC-53 koşullu taslaktır.
  - **CC-3 → T-20 kapandı (F-4).** Genel (elle) başlatmada bağlam hiç kabul edilmez (400). **U-4'ün genel yoldaki saklama ve parmak izi
    yarısı bu sahip kararıyla daraltıldı**: U-4'ün "bağlam başlatma isteğinde verilir, değişmez saklanır, idempotency parmak izine
    girer" cümlesi yalnız güvenilir tüketici başlatması için geçerlidir. r3'te "CT kararı (F-8)" olan kural artık sahip kararıdır;
    davranış değişmedi.
- **CT kararları (bu revizyon).** F-3 ve CC-1'in zorlama biçimi için seçimler "**CT kararı (r4)**" diye işaretlidir; sahip kararı
  değildir, paketle birlikte onaya gider. Yeni hata kodu adı (`WORKFLOW_DEFINITION_CONSUMER_BINDING_CONFLICT`) ve yapılandırma alanı
  adı CT önerisidir.
- **Kod ölçümü.** Atıflar origin/main `e4b57133f` üzerinde `git show origin/main:<yol>` ile okundu. `6bf6e1d38..e4b57133f` arasında
  `Features/Workflow/**`, `Features/TimeEntry/**`, `Features/Tasks/**`, `Diten.Platform.API/**` ve `Views/Platform/Workflow/**` altında
  fark yok (`git diff --stat` boş); r3 atıfları geçerli. MDM kodu `services/Diten.MdmService/**` altındadır (görev metnindeki
  `Diten.MasterDataService` adıyla bir dizin origin/main'de yok). Build ve test koşulmadı.
- **Onaylayanın dikkatine: r3'ten r4'e anlam değişiklikleri.**
  1. DL-5'te yeni ret: güvenilir tüketici şablon bağı (`TrustedWorkflowStartAuthorization`) olan bir şablona çok görevli v2 sürüm
     yayımlanamaz (400) ve böyle bir sürümle güvenilir başlatma rezervasyondan önce 409 alır; tüketicinin bağ girişi "çok göreve
     hazır" işaretini taşımadıkça (CT önerisi, §8.6.5). Bugünkü yedi MDM bağı bu işareti taşımaz.
  2. Kardeş kapanış satırının `FromState` alanı `Escalated` da olabilir; K-4 bu alanı denetler (F-3, CT kararı r4).
  3. Genel iptalde eskale bir kardeşin durumu açık karar oldu (T-21); r3 metni bu durumu ayırmıyordu.
  4. Paket metninde TimeEntry ve Tasks artık "güvenilir tüketici" diye anılmaz; ikisi genel başlatma tüketicisidir (ölçüm).
- **Bu revizyon kod izni vermez.** Durum `draft`, onay `none`. r4 için yeni bir bağımsız inceleme (CT-APR-02) gerekir.

### Bulgu → kapanış tablosu (r4)

| Bulgu | Önem | Kapanış (r4) | Yer | Durum |
|---|---|---|---|---|
| F-1 | ORTA | CC-1 (sahip). MDM bağı ölçüldü: istemci preflight `:352-363` (görev kimliği eşitliği `:356`, yalnız `WaitingApproval` / `WaitingEvidence` `:363`), iptal kanıtı `:364-386` (görev kimliği eşitliği `:368`, `TaskStatus == "Cancelled"` `:382`); işlemci terminal kanıtı `:747` → karantina `ITEM_ACTIVATION_WORKFLOW_EVIDENCE_CONFLICT` (`:759`), geri çekme kanıtı `:1109`; aynı desen öteki MDM ürün kimliği işlemcilerinde. DL-5 kapısı yazıldı; zorlama CT önerisi: yayında ve güvenilir başlatmada şablon bağı denetimi (AC-52, S-52a…S-52c). BB-3 metnine "değerin anlamı değişti" eklendi. MDM'nin gevşetilmesi T-18 (Ali, XMC-001). | §8.6.5, §8.6.6, §19.2, §19.3, §20, §24, §25 T-18, AC-52 | kapandı (pakette); T-18 açık |
| F-2 | ORTA | CC-2 (sahip). TimeEntry / Tasks ölçüldü: genel başlatma (`TimesheetApprovalService.cs:164-179`, `TaskApprovalService.cs:231-252`); tek görev okuması (`TimesheetApprovalService.cs:200-203`, `ApprovalWeekFacts.cs:64-66`); görev başına iptal döngüsü (`TimesheetApprovalService.cs:248-271`, `TaskApprovalService.cs:360-391`, `:419`, `SweepWorkflowOrphansHandler.cs:76-101`). Risk ve öneri T-19'da; varsayılan uygulanmaz; AC-53 koşullu taslak. | §1, §6, §8.6.1, §19.2, §20, §24, §25 T-19, AC-53 | kapandı (pakette); T-19 açık |
| F-3 | DÜŞÜK | CT kararı (r4): kardeşin önceki görev durumu `WaitingApproval`, `WaitingEvidence` ya da `Escalated` (`WorkflowTaskTransitionSupport.cs:894-895`); K-4 `FromState`'i bu kümeye karşı denetler. AC-48 (h), AC-41 eskale kardeş satırı testi; S-41b, S-48h. §24'te S-40 ve S-41 DL-5'te (S-41 ayrıca DL-4'te) yinelenir. | §8.6.7 madde 1, K-4, AC-40, AC-41, AC-48, §17, §24 | kapandı (pakette) |
| F-4 | DÜŞÜK | CC-3 (sahip): genel başlatmada bağlam hiç kabul edilmez; U-4'ün genel yoldaki saklama / parmak izi yarısı daraltıldı. Revizyon notunda, §2.1, §8.2, §12, AC-4, AC-5 ve §25 T-20'de yazılı. | Revizyon 4 notu, Revizyon 3 notu madde 1, §2.1, §8.2, §25 T-20 | kapandı (CC-3) |

## Revizyon 3 (2026-12-02) — karar notu

- **Girdiler.** Bağımsız inceleme `docs/records/reviews/MOD-0023/2026-12-02-3eb075f7.md` (r2, sha `3eb075f7…`; F-1…F-12; sonuç
  KOŞULLU; engel yok). Sahip kararları `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-05.md` BB-1, BB-2, BB-3 (Beste,
  sohbette: "hepsi önerin gibi"). Önceki kararlar U-1…U-6 ve AA-14…AA-16 değişmedi.
- **Sahip kararlarının pakete etkisi.**
  - **BB-1 → T-16 kapandı.** `decision` yazılmamış adım bugünkü tek ortak görevdir (ilk onay ya da ilk ret sonucu belirler). Açık
    `decision.mode: any` aday başına görev açar; biri onaylarsa adım geçer, bütün adaylar reddedince ret. Rol onaycısı yalnız
    `decision` yazılmamış adımda kullanılır. r2'deki CT okuması aynen karar oldu; davranış metni değişmedi, "T-16" atıfları "BB-1" oldu.
  - **BB-2 → T-14 kapandı.** Paralel adımda bir görevin süresi dolunca örnek `TimedOut` olur; açık kardeş görevler aynı işlemde kapanır
    (§8.6.4, AC-44). Alternatif (görev kapanır, imkânsızlık kuralı uygulanır) düştü.
  - **BB-3 → T-17 kapandı (F-3).** Güvenilir iptal v2 örnekte örnek düzeyinde çözülür: tüketicinin bildiği görev karara bağlanmış olsa
    da örnek ve bütün açık görevler kapanır. İstek ve yanıt biçimi değişmez. Preflight ve iptal koşulları §8.6.5'te yeniden yazıldı;
    AC-8b yeniden yazıldı. v1 örnekte bugünkü kural kalır (CT kararı, §2.3 kural 1).
- **CT kararları (bu revizyon).** F-1, F-2, F-4…F-12 için seçimler aşağıdaki tabloda ve ilgili bölümde "**CT kararı (r3)**" diye
  işaretlidir. CT kararı sahip kararı değildir; paketle birlikte onaya gider. Yeni hata kodu adları CT önerisidir.
- **Kod ölçümü.** Atıflar origin/main `6bf6e1d38` üzerinde `git show origin/main:<yol>` ile okundu. `7eb4c8354..6bf6e1d38` arasında
  `Features/Workflow/**`, `Diten.Platform.API/**` ve `Views/Platform/Workflow/**` altında fark yok (`git diff --stat` boş); r2 atıfları
  geçerli. Build ve test koşulmadı.
- **Onaylayanın dikkatine: r2'den r3'e anlam değişiklikleri.**
  1. Genel (kişi) başlatma artık `context` kabul etmez: dolu `context` 400 `WORKFLOW_CONTEXT_REQUIRES_TRUSTED_START` alır (F-8, AA-14'ün
     sıkı okuması). Genel başlatmanın parmak izi hiçbir durumda değişmez; bağlam yalnız güvenilir başlatmada saklanır. (r4: bu,
     U-4'ün genel yoldaki saklama ve parmak izi yarısını daraltır; daraltma sahip kararı CC-3 ile kapandı, §25 T-20.)
  2. Güvenilir başlatma ilk adımı değil **bütün** adımların `when` alanlarını bağlama karşı denetler; ara adımda değerlendirme hatası
     fail-closed 409 verir (F-2).
  3. v2 doğrulayıcısı yalnız ana dala teslim edilmiş dilimlerin alanlarını kabul eder; DL-1 `decision`, `when`, `role:` ve `manager:`'ı
     400 ile reddeder (F-4).
  4. Kanıt kuralına kota sayımı girdi: Completed koşuda A = q, Rejected koşuda A + C = q − 1 (F-1).
  5. Aday başına görevli adımda en fazla 32 aday (F-6).
  6. v1 yayınında tek bir yeni ret var: tanım JSON'unun kökü `schemaVersion: "workflow_schema_v2"` diyorsa ve istek v2 değilse 400
     (F-10). v2 sanılan tanım v1 olarak yayımlanıp `when` / `decision` alanları sessizce yok sayılmasın diye.
  7. v2 örnekte güvenilir iptal kanıtının `ApprovalTaskId` alanı, bilinen görev karara bağlanmışsa kapanış görevidir (BB-3, §8.6.5).
- **Bu revizyon kod izni vermez.** Durum `draft`, onay `none`. r3 için yeni bir bağımsız inceleme (CT-APR-02) gerekir.

### Bulgu → kapanış tablosu (r3)

| Bulgu | Önem | Kapanış (r3) | Yer | Durum |
|---|---|---|---|---|
| F-1 | ORTA | CT kararı: K-3'e kota sayımı. Terminal satırın görevi `StepRunId` taşıyorsa koşunun bütün görevleri aynı `StepDecisionMode` / `StepQuorum`'u taşır; A + R + C = m; Completed'da A = q, Rejected'da A + C = q − 1; örneğin önceki her aday başına görevli koşusunda A = q. K-6'ya kapanış koşusu için A < q ve A + C′ ≥ q. Negatif AC-48 (a)…(g); sabotajlar S-37g, S-37h. | §8.6.6 K-3, K-6; AC-48 | kapandı (pakette) |
| F-2 | ORTA | CT kararı: güvenilir başlatma bütün adımların `when` alanlarını bağlama karşı statik denetler (alan var mı, para birimi, tür) ve 400'ü rezervasyondan önce verir. Ara adımda değerlendirme hatası fail-closed: 409 `WORKFLOW_CONDITION_EVALUATION_FAILED` (ad CT önerisi); onay alınmaz, hiçbir şey yazılmaz. AC-26 yeniden yazıldı; AC-49; S-49a/b/c. | §8.5, §8.5.1, §12, §13, AC-26, AC-49 | kapandı (pakette) |
| F-3 | ORTA | BB-3 (sahip): v2 örnekte güvenilir iptal örnek düzeyinde; bilinen görev karara bağlanmış olsa da örnek ve açık görevler kapanır. CT kararı (uygulama): kapanış satırı ordinal sıradaki ilk açık görevde ve son satır; tekrar araması örnek düzeyinde; v1 örnekte davranış aynen. "Sınırlama" paragrafı kaldırıldı. AC-8b yeniden yazıldı; S-8c/d/e. | §8.6.5, §13, §20, §25 T-17, AC-8b | kapandı (BB-3) |
| F-4 | ORTA | CT kararı: v2 izinli alan kümesi dilim başına büyür (§8.1.2); her dilim kendi alanını çalışma zamanıyla aynı değişiklikte açar; teslim edilmemiş alan 400. Her dilim kabulünde "önceki dilimde reddedilen alan artık kabul" ve "teslim edilmemiş alan hâlâ 400" testi. AC-47, S-47. | §8.1.2, §23, §24, AC-47 | kapandı (pakette) |
| F-5 | ORTA | CT kararı: `TrustedWorkflowConsumerRequestParser.cs` Repo Scope'ta (DL-1). İzinli anahtar kümesine `context`; iç içe kapalı biçim ve tür denetimi; ham `context` ≤ 8 KB; biçim ihlali bugünkü 400 `WORKFLOW_TRUSTED_START_INVALID`. Eski istek baytları aynı taşıma isteğine bağlanır (sözleşme testi). AC-50, S-50a/b/c. | §5, §8.2, §12, AC-8, AC-50 | kapandı (pakette) |
| F-6 | ORTA | CT kararı: aday başına görevli modlarda m ≤ 32. Başlatmada rezervasyondan önce 400 `WORKFLOW_STEP_TOO_MANY_CANDIDATES` (ad CT önerisi); ara adımda 409 aynı kod, onay alınmaz; yalnız `user:` belirteçli adımda yayında 400. m eşzamanlı kararın beklenen sonucu §8.6.3 ve AC-29 (e). AC-51, S-51. | §8.6.1, §8.6.3, §12, §13, AC-29, AC-51 | kapandı (pakette) |
| F-7 | DÜŞÜK | AC-6 iki yola ayrıldı: genel yol `WORKFLOW_INSTANCE_START_CONFLICT` (`StartWorkflowInstanceHandler.cs:760`), güvenilir yol `WORKFLOW_START_IDEMPOTENCY_CONFLICT` (`WorkflowInstanceStartCoordinator.cs:251-254`, `WorkflowModels.cs:42`). §3 ve §13 düzeltildi. | AC-6, §3, §13 | kapandı |
| F-8 | DÜŞÜK | CT kararı (AA-14'ün sıkı okuması): genel başlatmada dolu `context` 400 `WORKFLOW_CONTEXT_REQUIRES_TRUSTED_START` (ad CT önerisi); doğrulayıcı aşamasında, hiçbir okuma ve yazmadan önce. `RoutingContext` yalnız güvenilir başlatmada yazılır; kaynak alanına gerek kalmadı. AC-4, AC-5, AC-43; S-4b. | §2.1, §3, §4.2, §8.2, §12, §21, AC-4, AC-43 | kapandı (pakette) |
| F-9 | DÜŞÜK | CT kararı: K-2 (a) `Escalated`, K-6 `Rejected` genişlemesi, K-4, K-3 ve K-6 kota sayımı için sabotajlar S-37d…S-37h; gerçekten tutarsız paralel örnekte "inconsistent" negatif testleri AC-48. | AC-37, AC-48, §17 | kapandı (pakette) |
| F-10 | DÜŞÜK | CT kararı: DL-6'da v2 seçiliyken tür listesinde yalnız `approval`; `VisualDesigner.cshtml` ve `visual-designer-page.js` Repo Scope'a girdi (DL-6; yalnız tür kısıtı, yeni v2 alanı yok). v2 doğrulayıcısı JSON kökündeki `schemaVersion` ile istekteki `SchemaVersion`'ın ordinal eşitliğini ister; v1 istekte kök `workflow_schema_v2` ise 400. AC-2 (S-2b), AC-38. | §5, §8.1, §12, AC-2, AC-38 | kapandı (pakette) |
| F-11 | DÜŞÜK | §19.3 satırı kapandı (ölçüldü). §8.6.4'e iki gerçek yazıldı: kurallar yayında `sla` alanından üretilir ve her yayında şablonun bütün kuralları pasifleştirilip yeniden yazılır (sürümsüz; yeni yayın açık eski örneklerin SLA'sını da değiştirir); bağımsız kural ucu v2 denetiminden geçmez ve bu FU'da değişmez. Etkisi AC-34 (d)/(e) ve AC-44 (e). | §2.2, §8.6.4, §19.3, AC-34, AC-44 | kapandı (pakette) |
| F-12 | DÜŞÜK | CT kararı: kardeş `Cancel` satırının bütün alanları yazıldı (`FromState` = kardeşin önceki görev durumu, `ToState` = `Cancelled`, `FromStatus` = `ToStatus` = örneğin işlem başındaki durumu, aktör, anahtar, `Comment`); K-4 bunları denetler. Geçmiş sırası: tek sıra her işlemde (kardeş → atlama → karar → sonraki), ara adımda da; motor satırlarında geçmiş `Comment` döndürmez. | §8.6.7, K-4, AC-41, AC-48 (g) | kapandı (pakette) |

## Revizyon 2 (2026-12-02) — karar notu

- **Girdiler.** Bağımsız inceleme `docs/records/reviews/MOD-0023/2026-12-02-2a305583.md` (r1, sha `2a305583…`; F-1…F-16; sonuç
  UYGUN DEĞİL; iki ENGEL: F-1, F-2). Sahip kararları `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-04.md` AA-14, AA-15,
  AA-16 (Beste, sohbette: "İş akışı motoru (MOD-0023-FU05) da dediklerin gibi"). Önceki kararlar U-1…U-6
  (`ct-owner-decisions-2026-12-02-03.md:9-14`) değişmedi; U-5 AA-15 ile netleşti.
- **Sahip kararlarının pakete etkisi.**
  - **AA-14 → T-15 kapandı (F-2).** `when` koşulunun okuduğu bağlam alanları yalnız güvenilir tüketici başlatmasından kabul edilir.
    Genel (kişi) başlatmada `when` içeren v2 tanım 400 `WORKFLOW_CONDITION_REQUIRES_TRUSTED_START` alır, hiçbir şey yazılmaz (§8.5,
    AC-43, S-43).
  - **AA-15 → T-13 kapandı (F-9).** Çoğunluk okuması geçerli: ret, kalan adaylarla kotaya ulaşmak imkânsızlaşınca adımı reddeder.
    `all` modunda tek ret yeter; `any` modunda bütün adaylar reddedince ret. Veto yok. Tek kural: `onay + açık < kota` → ret
    (§8.6.2). AC-30 / AC-31 buna göre yeniden yazıldı.
  - **AA-16 → T-1 kapandı.** Auth'a yeni uç eklenmez. T-2 (rol dizininde "ulaşılamadı ≠ üye değil" ayrımı) ve T-3 (`:n` için koltuktan
    başlayan yöntem) Ali'ye XMC-001 sorusu olarak **açık** kalır. T-2 DL-3'ün kapısıdır; T-3 yalnız DL-2'nin `:n > 1` kısmının kapısıdır.
- **Kod ölçümü.** Bütün atıflar origin/main `7eb4c8354` üzerinde `git show origin/main:<yol>` ile yeniden okundu (§19.1). Build ve
  test koşulmadı.
- **Onaylayanın dikkatine: r1'den r2'ye anlam değişiklikleri.**
  1. `decision` yazılmamış adım artık **tek görev** adını taşıyor (bugünkü davranış). Açık `decision.mode: any` ise aday başına görev
     açar. AA-15'in `any` kuralı ("bütün adaylar reddedince ret") tek ortak görevde uygulanamaz, çünkü görev ilk retle kapanır. Bu bir CT
     okumasıdır; teyidi T-16'dır.
  2. Rol adımı yalnız `decision` yazılmamış adımda kullanılabilir (T-16).
  3. Bağlam değerleri hiçbir API yanıtında dönmez (F-16; T-5 daraltıldı).
  4. Paralel adımda ret tek "imkânsızlık" kuralıyla çözülür. Zaman aşımı, T-14 önerisine göre örneği `TimedOut` yapar ve kardeş
     görevleri kapatır.
  5. Aynı işlemde yazılan günlük satırlarının sırası sabittir (§8.6.7).
- **Bu revizyon kod izni vermez.** Durum `draft`, onay `none`. r2 için yeni bir bağımsız inceleme (CT-APR-02) gerekir.

### Bulgu → kapanış tablosu (r2)

| Bulgu | Önem | Kapanış (r2) | Yer | Durum |
|---|---|---|---|---|
| F-1 | ENGEL | Güvenilir terminal kanıtı kuralları paralel adım için K-1…K-6 olarak açıkça yeniden yazıldı (`GetTrustedWorkflowTerminalDecisionEvidenceHandler.cs:133-140`, `:271-284`, `:311-347`, `:350-364`). Aynı işlemdeki satır sırası sabitlendi: kardeş kapanış → atlama → karar → sonraki görev. Örneği bitiren işlemde karar satırı son satırdır; böylece `:135` "terminal satır son" kuralı değişmeden tutar. `StepRunId` taşımayan (v1) yol aynen kalır. AC-37: Completed / Rejected / Cancelled (genel ve güvenilir) / TimedOut × paralel adım ve açık paralel örnek; sabotajlar S-37a/b/c. | §8.6.6, §8.6.7, AC-37 | kapandı (pakette) |
| F-2 | ENGEL | AA-14: genel başlatmada `when` içeren tanım 400 alır, yazma olmaz; güvenilir başlatmada kabul edilir. Denetim aday çözümünden önce yapılır. | §8.5, §12, §13, AC-43, S-43 | kapandı (AA-14) |
| F-3 | ORTA | Zaman aşımında kardeş kapanışı tanımlandı: örnek `TimedOut` olur, açık kardeşler aynı işlemde `Cancelled` / `WORKFLOW_STEP_CLOSED` olur, `Timeout` satırı son yazılır. İmkânsızlık kuralını yalnız ret tetikler. Uygunluk yitirmeyi algılayan bir mekanizma yok; bu kapsam dışı yazıldı (§2.2). AC-31 somut sayılarla yazıldı; AC-44 eklendi. T-14'ün anlamı açık kalır, varsayılan öneri yazılı. | §8.6.2, §8.6.4, §2.2, AC-31, AC-44 | kapandı (T-14 açık; DL-5 kapısı) |
| F-4 | ORTA | Yeniden deneme döngüsü `WorkflowTaskTransitionSupport` karar yolunda, yazıcının dışında çalışır ve yalnız `StepRunId` taşıyan görevde devreye girer. Her denemede görev, örnek, kardeş görevler ve sıra numarası yeniden okunur; sıra numarası işlem içinde, oturumlu `GetLatestSequenceNoAsync` ile okunur. Paralel görevde `AfterUnavailableAsync` örnek sürümüne de bakar. Sıra benzersiz indeksindeki çakışma yeni deneme sayılır. AC-29 ekleri: 503 yok, 500 yok, üç denemeden sonra 409. | §8.6.3, AC-29 | kapandı |
| F-5 | ORTA | Önek yorumu yalnız v2 tanım adaylarına uygulanır; çözücüye dil parametresi eklenir. İstek adayları v2'de hiç kullanılmaz (yayın, adayı boş adımı reddeder); v1'de bugünkü gibi kalır. Eskalasyon adayları her zaman v1 diliyle okunur; v2 yayınında `sla.escalationPrincipalIds` yalnız `user:` / `position:` kabul eder. AC-1 ekleri ve S-1b. | §8.1, §8.1.1, AC-1, AC-2 | kapandı |
| F-6 | ORTA | İlk görev, kanonik sıradaki ilk adayın görevidir (`InitialApprovalTaskId`); yanıt biçimi değişmez. Güvenilir iptal ve preflight paralel adım için tanımlandı; komut / sorgu listesine eklendi. Sınırlama açıkça yazıldı. AC-8b. | §3, §8.6.5, AC-8b | kapandı (sınırlama yazılı) |
| F-7 | ORTA | Yalnız rolden oluşan adımın anlık görüntü / görev alanları ve aday sayısı korumalarının bu adımdaki davranışı yazıldı. Listeleme senkron kalır ve aktörün rol kimlikleriyle yapılır; görev başına Auth çağrısı yasak. Ölçüm: `WorkItemActor` rol kimliği taşımıyor → T-12 DL-3 kapısı. AC-22, AC-46. | §4.3, §8.4, AC-22, AC-46 | kapandı (T-12 DL-3 kapısı) |
| F-8 | ORTA | Eskalasyon adayı, aynı `StepRunId` içinde başka bir görevin adayı ya da karar vereni olamaz; kimse kalmazsa bugünkü "park" yolu işler. Paralel görevlerle `Escalated` örnek durumu tanımlandı. AC-45, S-45. | §8.6.4, AC-45 | kapandı |
| F-9 | ORTA | AA-15 ile kapandı; AC-30 / AC-31 yeniden yazıldı, veto okuması kaldırıldı. | §8.6.2, AC-30, AC-31 | kapandı (AA-15) |
| F-10 | ORTA | Başlatma sırası yazıldı: koşul değerlendirmesi ve 409 `WORKFLOW_NO_APPLICABLE_STEP` rezervasyondan ve her yazmadan önce yapılır. `Start` satırı sıra 1'dir; atlama satırları 2'den başlar; kardeş `Start` satırları onlardan sonra gelir. Bu satırlar genel başlatmada claim işlemine, güvenilir başlatmada `StartLogPersisted` adımına sabit kimlikle girer. Kurtarma yolları yazıldı. AC-27 ve AC-12 ekleri. | §8.5.1, AC-12, AC-27 | kapandı |
| F-11 | ORTA | Her zorunlu AC'ye bir sabotaj ya da açık ölçüm satırı eklendi; §17 listesi ve §18 iddiası düzeltildi. AC-19 / AC-20 için sabotaj eklendi: S-19 ve S-20 (Auth hatasında `false` → `true`). | §16, §17, §18 | kapandı |
| F-12 | DÜŞÜK | `GetWorkflowInstanceHistoryHandler.cs` Repo Scope'a eklendi; `StepSkipped` → `"step-skipped"` eşlemesi yazıldı. | §5, AC-41 | kapandı |
| F-13 | DÜŞÜK | AC-13 "ilk 32 üst koltuk boş, 33. dolu → 409" biçimine getirildi (sınır: 32. dolu → aday). AC-14 T-3'e bağlandı. | AC-13, AC-14 | kapandı |
| F-14 | DÜŞÜK | Guid olmayan aktör ve silinip aynı adla yeniden oluşturulan rol §8.4 ve §13'e eklendi; davranışları yazıldı. | §8.4, §13, AC-46 | kapandı |
| F-15 | DÜŞÜK | Yayında statik denetim eklendi: yalnız `user:` belirteçli adımda n, aday sayısından büyükse 400. Öteki durumlar açıkça kabul edildi: çalışma zamanında 409 döner ve bu güvenilir tüketicide kalıcıdır. | §8.6.1, §12, §13 | kapandı (açık kabul) |
| F-16 | DÜŞÜK | Bağlam değerleri hiçbir API yanıtında dönmez; `GET instances/{id}` yalnız özeti ve anahtar adlarını döner. T-5 daraltıldı. | §4.2, §8.2, T-5 | kapandı |

## 0. Kimlik ön kontrolü ve keşif

- Ön kontrol bu oturumda yeniden koşuldu (DCP-002, fail-closed):
  `python .antigravity/scripts/verify_module_id.py . --check-id MOD-0023-FU05 --parent MOD-0023 --name "Workflow routing: role approver, requester's manager, conditional branch, parallel and quorum"`
  → `OK  MOD-0023-FU05: proven against Blueprint/registry.` (çıkış 0). Sahip kararı kaydı da aynı sonucu yazar
  (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-03.md:4`).
- Parent / FU kararı: yeni modül değil, MOD-0023'ün takip işi (U-1). FU01…FU04 başka dallarda kullanıldı (U-1); bu dosya FU05'tir.
- Registry: `execution/registries/module-id-registry.md:108` MOD-0023'ü `review / planned` gösterir; FU satırını CT yazar (bu paket
  registry'ye dokunmaz).
- Keşif sınırı (kısmi inceleme): Blueprint dosyası (xlsx) bu oturumda açılmadı; kimlik kanıtı yalnız ön kontrol betiğinin çıktısıdır.
  Plan satırı verilmedi (plan dosyası depoda değil) → §23'te "plan satırı yok".

## 1. Module Summary

MOD-0023 iş akışı motoru bugün **doğrusal ve tek görevli** çalışır: tanımın `stages[].steps[]` listesi sırayla yürür, her adımda tek
bir `ApprovalTask` açılır, adımın aday listesinden herhangi biri karar verir, tek ret örneği bitirir, başlatan onaylayamaz. Adım
`type` alanı okunur ama hiçbir yerde kullanılmaz; aday listesi yalnız `user:`, `position:` ve çıplak kimlik tanır; başlatma isteğinde
tutar ya da iş bağlamı yoktur; yayın, tanınmayan alanları sessizce yok sayar (ölçüm: §19.2).

D-27 (sahip, 2026-12-01: "workflow kısmını bunları da destekleyecek şekilde düzeltmemiz gerek") dört yönlendirme yeteneği ister:
(a) rol bazlı onaycı, (b) talep edenin yöneticisi, (c) tutar eşiği / koşullu dal ("5.000 € üstüyse Finans"), (d) paralel onay ve
n'de m. Bu FU bunları **sürümlü bir tanım şeması (v2)** ile ekler; v1 tanımlar bugünkü gibi çalışır.

Hedef kullanıcı: iş akışı tanımı yayımlayan kiracı yöneticisi (`platform.workflow.definitions.publish`), iş akışı başlatan modüller
(güvenilir tüketiciler: Treasury, MDM; genel başlatmayı süreç içinden çağıran Platform modülleri: TimeEntry, Tasks — r4 ölçümü,
`TimesheetApprovalService.cs:164-179`, `TaskApprovalService.cs:231-252`; r5: Tasks inceleme ve iş talebi de genel başlatır,
`TaskReviewService.cs:321-322`, `TaskUpwardRequestService.cs:124-125`; MDM rakip ürün önerisi Gateway üzerinden genel başlatır,
`GatewayWorkflowClient.cs:80`; r6: CRM ve Inventory de Gateway üzerinden genel başlatır, `GatewayClaimWorkflowClient.cs:80`, Inventory
`GatewayWorkflowClient.cs:76`), Görev Merkezi'nde karar veren onaycılar. Ölçüm notu (r5): güvenilir bağ doğrulayıcısı bugün yalnız
`ServiceName = Diten.MDM` kabul eder (`ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs:79`); Treasury'nin güvenilir başlatması bugünkü
yapılandırmayla bağlanamaz (Treasury kodu okunmadı, §19.3).

## 2. Ownership and Boundaries

### 2.1 Kapsam

- Tanım şeması v2: katı yayın doğrulaması (tanınmayan tür / alan / önek → 400), v1 aynen (DL-1).
- Başlatma bağlamı (`context`): yalnız güvenilir başlatmada; değişmez saklanır; idempotency parmak izine girer (DL-1, U-4). Genel
  başlatmada dolu `context` 400 alır (sahip kararı CC-3; r3'te CT kararı, F-8). U-4'ün saklama ve parmak izi kuralı genel yol için
  bu kararla daraltıldı.
- Aday belirteçleri: `manager:requester[:n]` (DL-2, U-3) ve `role:{kod}` (DL-3, U-2).
- Adım koşulu `when` (sınırlı karşılaştırma; yalnız güvenilir başlatmada, AA-14) ve atlama kaydı `step_skipped:condition` (DL-4, U-4).
- Adım karar biçimi (`decision` yazılmamış = tek görev; `all | any | quorum(n)` = aday başına görev), sürümlü sayım ve yeniden deneme,
  imkânsızlık reddi (AA-15), kardeş iptali,
  Görev Merkezi projeksiyonu, görev başına SLA (DL-5, U-5).
- İsteğe bağlı, ayrı onaylı: tasarım ekranında yeni alanlar ve etiketler (DL-6).

### 2.2 Kapsam dışı

- İfade motoru, OR / iç içe koşul, döviz çevirisi (U-4); BPMN / görsel akış motoru (ana paket §1).
- Auth'ta rol üyelerini listeleyen yeni uç (AA-16: yok; T-1 kapandı). Rol üyelerine bildirim: kapsam dışı (üye listelenemez).
- Kaynak modüllerin (Treasury, MDM, Procurement, TimeEntry…) kendi tanımlarını v2'ye taşıması — her biri kendi paketiyle.
- PR #49'un nesne geçiş kapısı (MOD-0023-FU01) — dokunulmaz (U-6).
- `ApprovalTask` / `WorkflowInstance` silme ya da saklama politikası — ana paket §17 sahibidir.
- Delegasyonun genel yeniden tasarımı (yalnız paralel adımdaki "bir kişi bir oy" kuralı eklenir, §8.6).
- Görev açıkken adayın uygunluğunu yitirmesinin algılanması (koltuktan ayrılma, kullanıcı pasifleşmesi): algılayan mekanizma yok;
  görev SLA / zaman aşımıyla çözülür (§8.6.2, F-3).
- Genel (kişi) başlatmada koşullu yönlendirme: `when` yalnız güvenilir tüketici başlatmasında değerlendirilir (AA-14, §8.5).
- Genel (kişi) başlatmada bağlam: kabul edilmez (CC-3; §8.2).
- Tüketicilerin (MDM, Treasury, TimeEntry, Tasks; r6: CRM, Inventory) tek görev varsayan kodunun değiştirilmesi: her biri kendi
  paketiyle. MDM'nin gevşetilmesi ileride MDM'de ayrı iştir (X-1, T-18 kapandı); TimeEntry / Tasks'ın kalıcı çözümü Ali'nin sonraki
  işidir (X-2, T-19 kapandı); CRM ve Inventory'nin gevşetilmesi kendi sahiplerinin işidir (r6, CT kararı; bilgi notu). FU05 yalnız
  Platform tarafındaki kapıları yazar (§8.6.5, CC-1, X-1, X-2, r6) ve bu tüketicilerin dosyalarına dokunmaz.
- Bağımsız SLA kural ucu (`CreateSlaEscalationRuleHandler`) ve SLA kurallarının sürüme bağlanması: değişmez (r3, F-11; gerçekler §8.6.4).

### 2.3 Sınır kuralları

1. **v1 dokunulmazlığı.** Şema işareti taşımayan her yayımlanmış sürüm v1'dir ve bugünkü okuyucuyla (`WorkflowDefinitionRuntimePlan`)
   aynen yürür. v2 davranışı yalnız v2 doğrulayıcısından geçmiş sürüme uygulanır. `role:` / `manager:` önek yorumu da yalnız v2 tanım
   adaylarına uygulanır; istek ve eskalasyon adayları bugünkü dille okunur (§8.1.1, F-5). İki dar istisna (r3): v1 yayın isteğinde
   tanım JSON'unun kökü `schemaVersion: "workflow_schema_v2"` diyorsa 400 (F-10, §8.1); güvenilir iptalin örnek düzeyi çözümü (BB-3)
   yalnız v2 örnekte uygulanır, v1 örnekte bugünkü kural kalır (§8.6.5).
2. **Karar anı canlı, atama anı anlık.** Rol üyeliği karar anında Auth'a sorulur (U-2). Yönetici ve pozisyon adayları adım açılırken
   çözülür ve anlık görüntüye yazılır (bugünkü pozisyon kuralı, `WorkflowCandidateResolver.cs:66-81`).
3. **Başlatan hiçbir zaman onaycı değildir.** Yönetici zinciri başlatanı atlar; rol adımında başlatan rol üyesi olsa da onaylayamaz
   (bugünkü SoD, `WorkflowTaskTransitionSupport.cs:150-157`).
4. **Bağlam değişmez.** Başlatmada verilir, örnekle birlikte bir kez yazılır, hiçbir uç güncellemez (U-4).
5. **Ortak dosyalar.** FU05, §17 DL-2'nin değiştirdiği dosyaları (`StartWorkflowInstanceHandler.cs`, `WorkflowTaskTransitionSupport.cs`,
   `WorkflowTerminalTransitionWriter.cs`, `WorkflowModels.cs`) değiştirir; kod WF-S17-DL2 kabulünden sonra başlar (U-1; kapı §24).

## 3. Owned Objects

FU05 yeni koleksiyon eklemez; ebeveynin dört varlığına eklemeli alan ve tanım şemasına yeni sözleşme ekler.

| Nesne | Değişiklik | Dilim |
|---|---|---|
| `WorkflowTemplateVersion` | eklemeli `DefinitionSchemaLevel` (yalnız v2 doğrulayıcısı `2` yazar) | DL-1 |
| `WorkflowInstance` | eklemeli `RoutingContext` (değişmez bağlam; yalnız güvenilir başlatma, r3 F-8) + `RoutingContextHash` | DL-1 |
| `RuntimeAssignmentSnapshot` | eklemeli `RoleTokens` (rol kodu + çözülen rol kimliği), `ManagerResolution` (seviye, çözüm türü, koltuk), `StepRunCandidatePrincipalIds` (paralel koşunun ilk görevinde; kurtarma girdisi) | DL-2, DL-3, DL-5 |
| `ApprovalTask` | eklemeli `StepDecisionMode`, `StepQuorum`, `StepRunId` (aynı adım koşusunun kardeş görevlerini bağlar) | DL-5 |
| `WorkflowTransitionLog` | yeni eylem değeri `StepSkipped` (CT önerisi; karar T-7) ve kardeş iptali gerekçe kodu; aynı işlemde satır sırası §8.6.7 | DL-4, DL-5 |
| Tanım şeması v2 | `when`, `decision`, yeni aday önekleri, katı alan kümesi | DL-1…DL-5 |
| Başlatma sözleşmesi | `TrustedWorkflowStartRequest`, `TrustedWorkflowStartTransportRequest` sona isteğe bağlı `Context` (güvenilir ayrıştırıcı iç içe okur, §8.2); `StartWorkflowInstanceRequest` sona isteğe bağlı `Context` **yalnız reddetmek için**: dolu gelirse 400 (r3, F-8; CC-3) | DL-1 |
| Güvenilir tüketici bağ girişi (`TrustedWorkflowStartAuthorizationEntry`) | eklemeli `MultiTaskEvidenceReady` (bool, varsayılan `false`; ad CT önerisi; FU05'te hiçbir giriş `true` yazılmaz, X-1) ve `ITrustedWorkflowStartAuthorizationPolicy`'ye **tek varsayılan arayüz yöntemi** `HasUnreadyMultiTaskBinding` (r5, F-2; r6, F-1: `IsMultiTaskEvidenceReady` düştü; imza §8.6.5); `WorkflowInstanceStartCoordinator` kurucusuna sona isteğe bağlı politika parametresi (r6, F-1) — tüketici bağı kapısı (CC-1, X-1) | DL-5 |
| Tek görev şablon kümesi (r5, CT kararı; r6 genişledi) | yeni Workflow servisi: TimeEntry / Tasks şablon kodları ve nesne türleri (X-2) + MDM'nin genel başlatmalı şablon kodları ve `mdm.` nesne türü öneki (X-1) + r6 (CT kararı, F-2): CRM şablon kodları, ülke biçimli kod önekleri ve `crm.` / `commercial.` nesne türü önekleri; Inventory `INV-QUARANTINE-RELEASE` ve `quarantine.decision`; kaynaklar §8.6.5 | DL-3 (`role:` yasağı), DL-5 |
| `IApprovalRoleDirectory`, `ILineManagerResolver` | birer **varsayılan arayüz yöntemi** (X-3; imza §8.4, §8.3); mevcut üyeler ve davranış aynen | DL-3, DL-2 |

- **Komutlar** (yeni yok; davranışı değişenler): `PublishWorkflowDefinitionCommand` (DL-1), `StartWorkflowInstanceCommand` ve
  `StartTrustedWorkflowInstanceCommand` (DL-1…DL-5), `ApproveWorkflowTaskCommand`, `RejectWorkflowTaskCommand`,
  `DelegateWorkflowTaskCommand`, `RequestInfoWorkflowTaskCommand`, `CancelWorkflowTaskCommand` (DL-3, DL-5),
  `RunWorkflowEscalationsCommand` (DL-5), `CancelTrustedWorkflowInstanceCommand` (DL-5; v2 örnekte örnek
  düzeyi çözüm ve bütün açık görevlerin kapanışı, §8.6.5 — BB-3).
- **Sorgular** (davranışı değişenler): `GetMyWorkflowTasksQuery` (rol ve paralel görevler), `GetWorkflowInstanceByIdQuery` (bağlam
  yalnız özet ve anahtar adı — T-5, F-16), `GetWorkflowInstanceHistoryQuery` (`step-skipped`, F-12), Görev Merkezi
  `WorkflowApprovalWorkItemProvider`, güvenilir terminal karar kanıtı (`GetTrustedWorkflowTerminalDecisionEvidenceHandler`, kurallar
  §8.6.6), `GetTrustedWorkflowCancellationPreflightQuery` (v2 örnekte örnek düzeyi koşullar, §8.6.5 — BB-3). Ölçülen ve değişmeyen:
  `GetTrustedWorkflowStartResultQuery` (`InitialApprovalTaskId` ile okur, `GetTrustedWorkflowStartResultHandler.cs:67-91`).
- **API uçları:** yeni uç yok. Değişen gövdeler: `POST api/v1/workflow/definitions/{id}/publish`, `POST api/v1/workflow/instances`,
  güvenilir başlatma (`api/internal/v1/workflow/trusted-consumer`, `InternalTrustedWorkflowConsumerController.cs:16`). Davranışı
  değişen: `POST api/v1/workflow/tasks/{taskId}/{approve|reject|delegate|request-info|cancel}`, `GET api/v1/workflow/tasks/mine`,
  `GET api/v1/workflow/instances/{id}`, `GET api/v1/workflow/instances/{id}/history`.
- **İzinler:** yeni izin anahtarı yok (§14).
- **Hata kodları** (yeni; adlar CT önerisi): `WORKFLOW_DEFINITION_SCHEMA_INVALID` (400), `WORKFLOW_DEFINITION_ROLE_UNKNOWN` (400),
  `WORKFLOW_ROLE_DIRECTORY_UNAVAILABLE` (503, yalnız yayında; r6: Auth'tan 2xx + geçerli gövde gelmeyen her durumda, §8.4), `WORKFLOW_CONTEXT_INVALID` (400),
  `WORKFLOW_CONTEXT_CURRENCY_MISMATCH` (400), `WORKFLOW_NO_APPLICABLE_STEP` (409), `WORKFLOW_STEP_CLOSED` (kardeş görev iptal
  gerekçesi), `WORKFLOW_CONDITION_REQUIRES_TRUSTED_START` (400, AA-14), `WORKFLOW_STEP_DUPLICATE_APPROVER` (409, paralel delege);
  r3 ekleri: `WORKFLOW_CONTEXT_REQUIRES_TRUSTED_START` (400, genel başlatmada `context`, F-8), `WORKFLOW_CONDITION_EVALUATION_FAILED`
  (409, ara adımda koşul değerlendirilemedi, F-2), `WORKFLOW_STEP_TOO_MANY_CANDIDATES` (başlatmada 400, ara adımda 409, F-6);
  r4 eki: `WORKFLOW_DEFINITION_CONSUMER_BINDING_CONFLICT` (yayında 400, güvenilir başlatmada 409; CC-1 tüketici bağı kapısı; r5: aynı
  kod X-1'in genel başlatmalı MDM şablonu ve X-2'nin TimeEntry / Tasks yasağı için de kullanılır, genel başlatmada 409; r6: CRM ve
  Inventory satırları için de).
  Mevcut ve kullanılan: `WORKFLOW_NO_ELIGIBLE_APPROVER` (`WorkflowModels.cs:94`; U-3'te 409), `WORKFLOW_ACTOR_DENIED`
  (403), `SOD_VIOLATION` (409), `WORKFLOW_TRANSITION_CONFLICT` (409), `WORKFLOW_INSTANCE_START_CONFLICT` (409, genel yol),
  `WORKFLOW_START_IDEMPOTENCY_CONFLICT` (409, güvenilir yol; `WorkflowModels.cs:42`, F-7), `WORKFLOW_TRUSTED_START_INVALID` (400,
  güvenilir ayrıştırıcı; `TrustedWorkflowConsumerRequestExecutor.cs:307-309`, F-5), `WORKFLOW_TASK_INVALID_STATE` (409,
  `WorkflowModels.cs:77`).

## 4. Entity Fields

Tüm alanlar eklemelidir; eski belgelerde alan yoktur (`null`) ve okuyucu bunu "v1" / "bağlamsız" / "tek görev" diye yorumlar. Veri
göçü yok. Teknik `Version` alanı yalnız eşzamanlılık içindir; iş sürümü adı olarak kullanılmaz (`entity-base-template.md`).

### 4.1 `WorkflowTemplateVersion`

| Alan | Tip | Zorunluluk | Kural |
|---|---|---|---|
| `DefinitionSchemaLevel` | int? | v2'de dolu | Yalnız v2 doğrulayıcısını geçen yayında `2`; `null` = v1. Çalışma zamanı v1 / v2 kararını **yalnız bu alandan** verir, `SchemaVersion` metninden vermez (gerekçe §8.1). Sürüm değişmez (`IsImmutable`). |

### 4.2 `WorkflowInstance`

| Alan | Tip | Zorunluluk | Kural |
|---|---|---|---|
| `RoutingContext` | kanonik JSON metni (CT önerisi; BSON belge seçeneği karar T-4) | isteğe bağlı | Yalnız güvenilir başlatmada bir kez yazılır (genel başlatma bağlam kabul etmez, r3 F-8); hiçbir yazma yolu değiştirmez. Biçim ve sınırlar §8.2. Değeri hiçbir API yanıtında dönmez (F-16). |
| `RoutingContextHash` | string (sha256, küçük harf hex) | bağlam varsa | Kanonik bağlamın özeti; parmak izi ve denetim kaydı özeti taşır, değeri taşımaz. |

### 4.3 `RuntimeAssignmentSnapshot`

| Alan | Tip | Kural |
|---|---|---|
| `RoleTokens` | liste `{ Code, RoleId }` | `role:{kod}` adayları; `RoleId` adım açılırken `IApprovalRoleDirectory.ResolveAsync` ile çözülür. Karar anında üyelik `UserHasRoleAsync(user, RoleId)` ile canlı sorulur. |
| `ManagerResolution` | `{ Level, Resolution, PositionId }` | `manager:requester[:n]` çözümünün izi (LineManager / ManagerChain, hangi koltuk). Açıklama içindir; karar `CandidatePrincipalIds` üzerinden verilir. |
| `StepRunCandidatePrincipalIds` | liste string | Yalnız aday başına görevli adım koşusunun **ilk** görevinin anlık görüntüsünde: koşunun bütün kanonik aday listesi. Başlatma kurtarmasının girdisidir (§8.5.1); karar yetkisi vermez (`DecidingPrincipals` bu alanı okumaz). |

Rol adımında `CandidatePrincipalIds`, `ResolvedPrincipalId` ve `AssigneeRef` değerleri §8.4'te yazılıdır (F-7).

### 4.4 `ApprovalTask`

| Alan | Tip | Kural |
|---|---|---|
| `StepDecisionMode` | enum? `All`, `Any`, `Quorum` | `null` = tek görev (v1 ya da `decision` yazılmamış v2 adımı; bugünkü davranış). `Any` = aday başına görev, kota 1 (BB-1). |
| `StepQuorum` | int? | `Quorum` için n; `All` için adım açılırken çözülen uygun aday sayısı; `Any` için 1. |
| `StepRunId` | Guid? | Aynı adım koşusunun kardeş görevlerini bağlar; sayım yalnız bu kimlikle yapılır. |

### 4.5 İndeksler

- CT önerisi: `approval_tasks` için `{TenantId, WorkflowInstanceId, StepRunId, Status}`. Mevcut `ix_approval_tasks_tenant_instance_status`
  yeterli mi — **ölçülmedi**; DL-5 işçisi sorgu planıyla ölçer, yeterliyse indeks eklenmez.
- Yeni benzersiz indeks yok. Örnek düzeyindeki sıra benzersizliği (`ux_workflow_transition_logs_tenant_instance_sequence_active`,
  `PlatformSchemaManifest.WorkflowWorkCenter.cs:207-208`) eşzamanlı paralel kararlarda ikinci bir sıraya sokma katmanıdır; asıl
  koruma örnek sürüm kontrolüdür (§8.5).

## 5. Repo Scope

Tümü `services/Diten.Platform/**` (bizim alanımız). Dosya, ilk dokunan dilimle yazılır.

| Yol | Dilim | Değişiklik |
|---|---|---|
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/WorkflowDefinitionRuntimePlan.cs` | DL-1…DL-5 | v1 okuyucu aynen; v2 okuyucu ayrı giriş (aynı dosya ya da kardeş `WorkflowDefinitionRuntimePlanV2.cs`, CT önerisi: kardeş dosya) |
| `src/Diten.Platform.Application/Features/Workflow/Services/WorkflowDefinitionSchemaV2.cs` (yeni) | DL-1 (her dilim kendi alanını ekler) | katı doğrulayıcı: dilim başına izinli alan kümesi (§8.1.2, r3 F-4), tür, önek, `decision`, `when`, kök `schemaVersion` eşitliği (F-10), yalnız `user:` belirteçli aday başına görevli adımda ≤ 32 kullanıcı (F-6) |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/PublishWorkflowDefinitionHandler.cs`, `Commands/PublishWorkflowDefinitionCommand.cs`, `Validators/PublishWorkflowDefinitionValidator.cs` | DL-1 (DL-3 rol çözümü; DL-3 / DL-5 tüketici kapıları, r5) | v2 yolu, `DefinitionSchemaLevel`, denetim işareti (§21); r5: tek görev şablon kümesi ve güvenilir bağ denetimi (§8.6.5; AC-52, AC-53); politika sona isteğe bağlı kurucu parametresi, `null` = fail-closed |
| `src/Diten.Platform.Application/Features/Workflow/WorkflowModels.cs` | DL-1…DL-5 | istek sonuna isteğe bağlı `Context`; yeni hata kodu sabitleri |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/StartWorkflowInstanceHandler.cs`, `Validators/StartWorkflowInstanceValidator.cs` | DL-1…DL-5 | dolu `context` reddi (doğrulayıcıda, r3 F-8); ilk adım seçimi (mod); AA-14 reddi; m ≤ 32 (F-6); paralel ilk adım claim işleminde; v2 tekrarında `InitialApprovalTaskId` (§8.5.1, §8.6.5); r5: tek görev şablon kümesi başlatma denetimi (409, claim'den önce; AC-52 (h), AC-53) |
| `src/Diten.Platform.Application/Features/Workflow/Services/WorkflowInstanceStartCoordinator.cs`, `Handlers/CommandHandlers/StartTrustedWorkflowInstanceHandler.cs` | DL-1…DL-5 | güvenilir başlatmada bağlam doğrulama ve saklama; parmak izi; bütün adımların `when` statik denetimi ve koşul değerlendirmesi rezervasyondan önce (r3 F-2); m ≤ 32 (F-6); `StartLogPersisted` adımında sabit kimlikli kardeş / atlama satırları; geri çekme bütün görevler (§8.5.1). **r6 (F-1, CT kararı):** `IWorkflowInstanceStartCoordinator` imzası ve `StartTrustedWorkflowInstanceHandler` (`:14-47`) değişmez; koordinatör kurucusunun sonuna isteğe bağlı `ITrustedWorkflowStartAuthorizationPolicy? trustedStartPolicy = null`; çözülen şablonla (`:85`) `HasUnreadyMultiTaskBinding(template.Id, template.TemplateCode)`; `null` politika = çok görevli v2'de 409 (fail-closed); DL-5 |
| `src/Diten.Platform.API/Models/Workflow/TrustedWorkflowConsumerRequestModels.cs`, `src/Diten.Platform.API/Controllers/Internal/InternalTrustedWorkflowConsumerController.cs` | DL-1 | taşıma isteğine sona isteğe bağlı `Context`, eşleme |
| `src/Diten.Platform.API/Models/Workflow/TrustedWorkflowConsumerRequestParser.cs` | DL-1 | r3, F-5: `StartProperties` kümesine `context`; iç içe kapalı biçim ve tür denetimi, ham `context` ≤ 8 KB (§8.2); ihlal bugünkü 400 `WORKFLOW_TRUSTED_START_INVALID` (`TrustedWorkflowConsumerRequestExecutor.cs:307-309`, değişmez); öteki `TryParse*` yöntemleri değişmez |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/WorkflowCandidateResolver.cs` | DL-1…DL-3 | eklemeli dil parametresi (v1 / v2 tanım, §8.1.1); `manager:` ve `role:` önekleri yalnız v2 tanım dilinde |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/WorkflowTaskTransitionSupport.cs` | DL-3, DL-4, DL-5 | canlı rol kontrolü, sonraki adım seçimi (koşul; değerlendirme hatası fail-closed 409, r3 F-2), sonraki adımda m ≤ 32 (F-6), paralel karar ve yeniden deneme döngüsü (§8.6.3), imkânsızlık reddi (§8.6.2), kardeş iptali, delege kısıtı |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/WorkflowTerminalTransitionWriter.cs` | DL-4, DL-5 | atlama satırı, "onayla ama ilerleme", "ilerle + kardeşleri kapat" yazımları (tek Platform işlemi); satır sırası ve kardeş satır alanları §8.6.7 (r3, F-12); `AfterUnavailableAsync` paralel görevde örnek sürümünü de okur (§8.6.3) |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/RunWorkflowEscalationsHandler.cs` | DL-5 | görev başına SLA; kapalı kardeş taranmaz; eskalasyon adayı kısıtı (F-8); zaman aşımında kardeş kapanışı (F-3) |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/QueryHandlers/GetMyWorkflowTasksHandler.cs` | DL-3, DL-5 | rol ve paralel görev listesi; senkron rol eşleşmesi, görev başına Auth çağrısı yok (§8.4) |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/QueryHandlers/GetTrustedWorkflowTerminalDecisionEvidenceHandler.cs` | DL-5 | kanıt kuralları K-1…K-6 (§8.6.6); K-3 / K-6 kota sayımı ve K-4 kardeş satır alanları (r3, F-1, F-12); `StepRunId`'siz yol aynen |
| `src/Diten.Platform.Application/Features/Workflow/Services/TrustedWorkflowCancellationCoordinator.cs` | DL-5 | v2 örnekte örnek düzeyi preflight / iptal (BB-3): bilinen görevin durumu koşul değildir; kapanış görevi seçimi; bütün açık görevlerin kapanışı; örnek düzeyi tekrar araması (§8.6.5). v1 yolu aynen |
| `src/Diten.Platform.Application/Features/Workflow/Services/ITrustedWorkflowStartAuthorizationPolicy.cs`, `src/Diten.Platform.API/Configuration/TrustedWorkflowStartAuthorizationOptions.cs`, `src/Diten.Platform.API/Security/ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs` | DL-5 | r4, CC-1; r5, F-2 / X-1: bağ girişine eklemeli `MultiTaskEvidenceReady` (varsayılan `false`); arayüze **tek varsayılan arayüz yöntemi** `HasUnreadyMultiTaskBinding` (soyut üye değil; imza ve fail-closed gövde §8.6.5; r6, F-1: `IsMultiTaskEvidenceReady` düştü); `ConfiguredTrustedWorkflowStartAuthorizationPolicy` onu geçersiz kılar. Mevcut `IsAuthorized`, doğrulayıcı (`:52-99`) ve kayıt (`Program.cs:233`) aynen. Yöntemi yayın işleyicisi (`PublishWorkflowDefinitionHandler`) ve güvenilir başlatma koordinatörü (`WorkflowInstanceStartCoordinator`) çağırır; ikisi de politikayı sona eklenen isteğe bağlı kurucu parametresiyle alır (r6, F-1; §8.6.5). `StartTrustedWorkflowInstanceHandler` değişmez |
| `src/Diten.Platform.Application/Features/Workflow/Services/WorkflowSingleTaskConsumerTemplates.cs` (yeni; ad CT önerisi) | DL-3, DL-5 | r5, CT kararı (X-1, X-2): tek görev şablon kümesi. Kaynaklar: `TimeEntryModels.ApprovalTemplateCode` / `ApprovalObjectType` (`TimeEntryModels.cs:144`, `:147`), `IOptions<TaskApprovalOptions>.TemplateCode` + `TaskApprovalService.ApprovalObjectType` (`TaskApprovalService.cs:135`, `:143`), `IOptions<TaskReviewOptions>.TemplateCode` + `TaskReviewService.ReviewObjectType` (`TaskReviewService.cs:142`, `:178`); MDM genel başlatma kodları: kod sabiti `MDM-COMP-PROPOSAL` + Platform yapılandırmasıyla **yalnız eklenebilen** liste (bölüm adı CT önerisi `Workflow:SingleTaskConsumers:MdmTemplateCodes`) ve nesne türü öneki `mdm.`. Tasks / TimeEntry dosyaları değişmez; yalnız sabit ve seçenek türleri okunur (§6). **r6 (F-2, CT kararı):** CRM kod sabitleri (`CRM-OBJ-RESP`, `CRM-VISIT-EVIDENCE-EXC`, `COM-PRICING-PUBLISH`, `COM-PREORDER-APPROVAL`, `CLAIM-CORE-MLR`) ve ordinal kod önekleri (`CLAIM-LOCAL-MLR-`, `KP-MLR-`, `KP-REG-`) + yalnız eklenebilen `Workflow:SingleTaskConsumers:CrmTemplateCodes`; nesne türü önekleri `crm.`, `commercial.`. Inventory kod sabiti `INV-QUARANTINE-RELEASE` + yalnız eklenebilen `Workflow:SingleTaskConsumers:InventoryTemplateCodes`; nesne türü `quarantine.decision`. Değerler Platform dosyasında **sabit olarak yazılır** (Platform CRM / Inventory derlemelerine başvuramaz); kaynak satırları §8.6.5 tablosunda. CRM ve Inventory dosyaları değişmez |
| `src/Diten.Platform.Application/Contracts/ILineManagerResolver.cs`, `src/Diten.Platform.Application/Features/OrganizationSeats/LineManagerResolver.cs` | DL-2 | r5, X-3 (Ali onayı; XMC-001 karşılandı): koltuktan başlayan **varsayılan arayüz yöntemi** (imza §8.3; varsayılan gövde `LineManagers.Nobody`); `LineManagerResolver` geçersiz kılar; mevcut `ResolveAsync` ve kuralları aynen |
| `src/Diten.Platform.Application/Features/DocumentManagementApproval/Services/IApprovalRoleDirectory.cs`, `src/Diten.Platform.Infrastructure/Services/Auth/AuthServiceApprovalRoleDirectory.cs` | DL-3 | r5, X-3 (Ali onayı; XMC-001 karşılandı): "ulaşılamadı ≠ rol yok" ayrımını taşıyan **varsayılan arayüz yöntemi** (imza §8.4); `AuthServiceApprovalRoleDirectory` geçersiz kılar (r6, F-3: yalnız 2xx + geçerli gövde `DirectoryReachable = true`); mevcut `ResolveAsync` / `UserHasRoleAsync` ve doküman onayı davranışı aynen; Auth'a yeni uç yok |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/QueryHandlers/GetWorkflowInstanceHistoryHandler.cs` | DL-4, DL-5 | `ActionName`: `StepSkipped → "step-skipped"`; bugün varsayılan dal `stepskipped` döner (`:129-141`; F-12). Motor satırlarında (`StepSkipped`, `WORKFLOW_STEP_CLOSED` gerekçeli `Cancel`) `Comment` döndürülmez, `Start` satırı gibi (`:114`; r3, F-12) |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/QueryHandlers/GetWorkflowInstanceByIdHandler.cs` | DL-1 | bağlam yalnız özet + anahtar adı (F-16) |
| `src/Diten.Platform.Application/Features/WorkAggregation/Providers/WorkflowApprovalWorkItemProvider.cs` | DL-3, DL-5 | Görev Merkezi projeksiyonu |
| `src/Diten.Platform.Application/Features/WorkAggregation/WorkAggregationModels.cs` | DL-3 | yalnız T-12 kararıyla: `WorkItemActor` eklemeli `RoleIds` (varsayılan boş) |
| `src/Diten.Platform.Domain/Entities/Workflow/{WorkflowTemplateVersion,WorkflowInstance,RuntimeAssignmentSnapshot,ApprovalTask}.cs` | DL-1…DL-5 | §4 eklemeli alanlar |
| `src/Diten.Platform.Domain/Enums/Workflow/WorkflowTransitionAction.cs` (+ yeni `StepDecisionMode.cs`) | DL-4, DL-5 | sona yeni değer (mevcut sayısal değerler değişmez) |
| `src/Diten.Platform.Infrastructure/Persistence/Schema/PlatformSchemaManifest.WorkflowWorkCenter.cs` | DL-5 | yalnız §4.5 ölçümü indeks gerektirirse |
| `tests/Diten.Platform.Application.Tests/Workflow/**` | DL-1…DL-5 | birim + gerçek Mongo replika kümesi testleri |
| `tests/architecture/audit-ledger/Diten.Platform.md` | DL-1 | `PublishWorkflowDefinitionCommand` "Bilinen borç" satırının çıkarılması (karar T-9 evetse) |

DL-6 (isteğe bağlı, ayrı onay): `frontend/Diten.Web/Views/Platform/Workflow/Designer.cshtml`,
`frontend/Diten.Web/wwwroot/assets/js/Platform/Workflow/designer-page.js`,
`frontend/Diten.Web/Resources/Views/Platform/Workflow/WorkflowIndex.{en,tr}.resx` (dil kapsamı karar T-11).
r3 (F-10, CT kararı): `frontend/Diten.Web/Views/Platform/Workflow/VisualDesigner.cshtml` ve
`frontend/Diten.Web/wwwroot/assets/js/Platform/Workflow/visual-designer-page.js` de DL-6 kapsamındadır, **yalnız tür kısıtı için** (v2
metni seçiliyken tür listesinde yalnız `approval`; yeni v2 alanı bu ekrana eklenmez). Ölçüm: iki ekran da `review` ve `task` sunuyor ve
seçenek etiketleri hardcoded (`Designer.cshtml:143-147`, `VisualDesigner.cshtml:114-118`); dokunulan satırlar resx'e taşınır (AC-39).

**r5 (X-3):** r4'te "tüketilir, değiştirilmez" olan `ILineManagerResolver.cs`, `LineManagerResolver.cs`, `IApprovalRoleDirectory.cs` ve
`AuthServiceApprovalRoleDirectory.cs` yukarıdaki tabloya geçti; izinli değişiklik yalnız birer varsayılan arayüz yöntemi ve onun somut
uygulamasıdır. Şart (Ali, X-3): yöntem soyut üye olarak eklenmez; mevcut sahteler `DocumentApprovalRouteTests.cs:596`
(`FakeApprovalRoleDirectory`), `:627` (`MissingApprovalRoleDirectory`) ve `W5Fix2InternalDispatchMongoTests.cs:368` (`NoLineManagers`)
değişmeden derlenir (AC-54). Ölçüm: origin/main'de bu iki arayüzün başka uygulaması yok (`git grep`, §19.2 r5).

**r6 (F-1, CT kararı):** `IWorkflowInstanceStartCoordinator.cs` ve `StartTrustedWorkflowInstanceHandler.cs`'e dokunulmaz. Şart:
`ItemActivationTrustedStartAuthorizationTests.cs:114` (`RecordingCoordinator`) ve `TrustedWorkflowStartAuthorizationTests.cs:22-37` (Strict
Moq) değişmeden derlenir ve yeşil kalır; koordinatörü doğrudan kuran `TrustedWorkflowCancellationMongoTests.cs:251` ve
`TrustedWorkflowTerminalDecisionEvidenceMongoTests.cs:306` de değişmez (AC-54).

## 6. Protected Paths

- `.antigravity/**` (kullanıcı onayı).
- `gateway/Diten.ApiGateway/**/ocelot.json` (yalnız integration-agent; bu FU rota eklemez, §15).
- `services/Diten.AuthService/**` (Auth sahibi Ali; yeni uç yok — AA-16).
- `services/Diten.Platform.Common/**` (tüketilir: `TenantScopedEntity`, `ITenantContext`, `ITenantAuthorizationContext`).
- `services/Diten.Platform/src/Diten.Platform.Application/Contracts/IWorkflowTransitionGate.cs`,
  `.../Features/Workflow/Handlers/QueryHandlers/EvaluateWorkflowTransitionGateHandler.cs`,
  `.../Features/Workflow/Validators/EvaluateWorkflowTransitionGateValidator.cs`, `.../Services/WorkflowTransitionGate.cs` ve
  `.../Features/ModuleCatalog/**` — PR #49'un dosyaları (U-6). Kapı paralel adımda da "Active → blocked" verir (§8.6), dokunma gerekmez.
- `services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/**`, `.../Features/Tasks/**`,
  `.../Features/DocumentManagementApproval/**` — başka modüllerin kodu (yalnız tüketilir). TimeEntry ve Tasks Platform'dadır ama
  Ali'nin işidir (CC-2): tek görev varsayımlarının (§19.2 r4, r5) kalıcı çözümü Ali'nin sonraki işidir (X-2); FU05 bu dosyalara dokunmaz,
  yalnız sabitlerini ve seçenek türlerini okur (§5, tek görev şablon kümesi). Tek istisna (r5, X-3):
  `DocumentManagementApproval/Services/IApprovalRoleDirectory.cs`'e yalnız varsayılan arayüz yöntemi eklenir (§5).
- `frontend/Diten.Web/Views/Shared/_Layout.cshtml`, `Controllers/Archive/**`, `Views/Archive/**` (donuk).
- Başka domain servisleri (`services/Diten.MdmService/**`, `services/Diten.FinanceTreasuryService/**`, r6: `services/Diten.CrmService/**`,
  `services/Diten.InventoryService/**` vb.). r6 (F-2): CRM ve Inventory'nin şablon kodları ve nesne türleri Platform'da sabit olarak
  yazılır; o servislerin dosyalarına dokunulmaz (§5).
- `execution/approvals/**` (onay satırını bu paket yazmaz).

## 7. Dependencies

| Bağımlılık | Durum (ölçüm) | Kullanım |
|---|---|---|
| WF-S17-DL1 / WF-S17-DL2 (ana paket §17) | Kuyrukta ikisi de `VERIFYING` (`work-packs/workflow/CT-QUEUE.tsv`). DL-2 kod commit'i `1e5615697` **origin/main'in atası** (`git merge-base --is-ancestor` evet; CT dalı `3ddf6d8eb` üzerinden girdi). Kabul kaydı kapanmadı. | Aynı dosyalar; FU05 kodu DL-2 kabulünden sonra (karar T-10) |
| `ILineManagerResolver` / `LineManagerResolver` | origin/main'de var; en fazla 32 koltuk (`LineManagerResolver.cs:21`), döngüde durur (`:68-71`), kişi kendini bulmaz (`:73-76`), boş koltukta yukarı çıkar (`:85-86`), başka kiracıda kimse dönmez (`:42-49`). Arayüzün tek üyesi kullanıcıdan başlar (`ILineManagerResolver.cs:41`); başka uygulama yalnız test sahtesi (`W5Fix2InternalDispatchMongoTests.cs:368`). | DL-2 `manager:requester`; r5 (X-3): `:n > 1` için varsayılan arayüz yöntemi (§8.3) |
| TimeEntry `ApproverResolver` | aynı çözücüyü çağırır (`ApproverResolver.cs:65`) ve üstüne kendi havuzunu ekler (`:77-85`). FU05 havuzu **almaz**. | DL-2 emsal |
| `IApprovalRoleDirectory` + `AuthServiceApprovalRoleDirectory` | `ResolveAsync` → Auth `internal/roles/resolve` (`AuthServiceApprovalRoleDirectory.cs:40`), `UserHasRoleAsync` → `internal/roles/authorize` (`:81`); her hata `false` / boş (`:89-105`). Emsal: doküman onayı 403 (`DocumentApprovalService.cs:239-247`). Arayüz iki üyelidir (`IApprovalRoleDirectory.cs:5-12`); başka uygulamalar yalnız test sahteleri (`DocumentApprovalRouteTests.cs:596`, `:627`). | DL-3; r5 (X-3): yayında 503 ayrımı için varsayılan arayüz yöntemi (§8.4) |
| CRM ve Inventory genel başlatma tüketicileri (r6) | Gateway üzerinden kullanıcının belirteciyle genel başlatır (`GatewayClaimWorkflowClient.cs:80`, Inventory `GatewayWorkflowClient.cs:76`); tek görev varsayar (Revizyon 6, §19.2 r6). Kodları değişmez. | DL-5 tek görev şablon kümesi satırları, yasak yalnız `decision` (§8.6.5, AC-53 (g)…(j)); r6b, DD-3: `role:` serbest, DL-3'te ölçülür (AC-53 (k)); sahiplerine bilgi |
| Auth rol üyesi listeleme ucu | **Yok** (ölçüm: Platform'da yalnız resolve / authorize çağrısı var). | Gerekmez (AA-16; T-1 kapandı) |
| `ITenantAuthorizationContext.RoleIds` / `RoleNames` | arayüzde var (`ITenantAuthorizationContext.cs:17-19`); Görev Merkezi aktörüne taşınıp taşınmadığı **ölçülmedi**. | DL-3 projeksiyon (yalnız gösterim) |
| Merkezi denetim | `tests/architecture/audit-ledger/Diten.Platform.md` izler: `platform-merkezi` (a), `is-akisi-gecis-gunlugu` (c) kabul edilmiş. | §21 |
| Gerçek Mongo replika kümesi | Platform testlerinde var (`WorkflowCandidateDecisionMongoTests*`, ana paket §17.2). | DL-5 yarış testleri |

## 8. Runtime Constraints

### 8.1 Şema sürümü (DL-1)

- v1 / v2 ayrımı yayın isteğindeki `SchemaVersion` ile istenir, çalışma zamanında `DefinitionSchemaLevel` ile okunur. Gerekçe (ölçüm):
  `SchemaVersion` serbest metindir (`PublishWorkflowDefinitionValidator.cs:17-19`, en fazla 32) ve olduğu gibi saklanır
  (`PublishWorkflowDefinitionHandler.cs:150`); kullanılan değerler `"1.0"` (tohum `product-identity-templates.json:9`; Platform içi Tasks / TimeEntry başlatmaları, ör. `TaskApprovalService.cs:536`, `TimesheetApprovalService.cs:366`
  ) ve tasarım ekranında `workflow_schema_v1` (`designer-page.js:268`). Üretim verisinde hangi metinlerin olduğu **ölçülmedi**;
  metne göre karar vermek eski bir satırı v2 yapabilir.
- CT önerisi (T-6): v2 isteği `SchemaVersion = "workflow_schema_v2"` (tasarım ekranının adlandırması). Başka her değer bugünkü gibi v1.
- v2 izinli alan kümesi (her düzeyde kapalı; başka alan → 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID`, yanıtta JSON yolu):
  - kök: `schemaVersion`, `expressionVersion`, `description`, `requestedObjectType`, `options` (`rejectCommentRequired`), `stages`;
  - aşama: `code`, `name`, `steps`;
  - adım: `code`, `name`, `type`, `assignment` (`mode`, `candidatePrincipalIds`), `requirements` (`commentRequired`, `evidenceRequired`,
    `signatureRequired`, `signatureMeaning`), `sla` (`dueInMinutes`, `escalateAfterMinutes`, `timeoutAfterMinutes`,
    `escalationPrincipalIds`), `decision` (`mode`, `quorum`), `when`.
  - `type`: yalnız `approval` (bugünkü varsayılan, `WorkflowDefinitionRuntimePlan.cs:63`). Başka tür → 400.
  - `assignment.mode`: yalnız `candidate_principals` (tasarım ekranının yazdığı değer, `designer-page.js:242`). Paralel biçim bu alana
    **konmaz**; ayrı `decision.mode` alanıdır (ad çakışmasını önler).
  - Aday öneki: `user:`, `position:`, `role:`, `manager:requester`, `manager:requester:{n}`. v2'de çıplak kimlik ve bilinmeyen önek → 400
    (CT önerisi; v1 çıplak kimliği kabul etmeye devam eder, `WorkflowCandidateResolver.cs:63`).
  - Her adımda en az bir aday belirteci (r2, F-5): adayı boş adım → 400; v2'de istek adayı geri düşüşü oluşmaz (§8.1.1).
  - `sla.escalationPrincipalIds`: yalnız `user:` ve `position:` (r2, F-5); `role:`, `manager:` ve çıplak kimlik → 400.
  - `decision` ile `role:` aynı adımda → 400 (BB-1); `quorum` için statik üst sınır denetimi §8.6.1 (F-15); yalnız `user:` belirteçli
    aday başına görevli adımda tekil kullanıcı sayısı > 32 → 400 (r3, F-6).
  - Kod tekilliği: aşama içinde adım kodu, tanımda aşama kodu tekil (v1'de denetlenmiyor; v2'de 400).
- **Kök `schemaVersion` eşitliği (CT kararı r3, F-10).** v2 yayınında tanım JSON'unun kökündeki `schemaVersion` zorunludur ve istekteki
  `SchemaVersion` ile ordinal eşittir (ikisi de `workflow_schema_v2`); değilse 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID` (yol
  `$.schemaVersion`). Ters durum: istek v2 değil ama kök `workflow_schema_v2` → 400. Kökte başka her değer ya da kök alanının yokluğu
  v1'de bugünkü gibi serbesttir. Ölçüm: tasarım ekranı iki metni iki ayrı alandan okur ve eşitliği bugün denetlenmiyor
  (`designer-page.js:268`, `:338-344`).
- Kabul edilen alanlar dilim başına büyür (§8.1.2, F-4). Yukarıdaki liste bütün dilimler teslim edildikten sonraki kümedir.
- v1 okuyucu değişmez: geçersiz JSON boş plan, tanınmayan alan yok sayılır (`WorkflowDefinitionRuntimePlan.cs:93-96`, `:154-170`).

#### 8.1.1 Aday dili (F-5)

- `WorkflowCandidateResolver.ResolveAsync` eklemeli bir dil parametresi alır (CT önerisi: `V1` varsayılan, `V2Definition`). `role:` ve
  `manager:` önekleri **yalnız** `V2Definition` ile yorumlanır.
- `V2Definition` yalnız `DefinitionSchemaLevel = 2` olan sürümün **adım adayları** için verilir: başlatmada
  (`StartWorkflowInstanceHandler.cs:139`, `WorkflowInstanceStartCoordinator.cs:145`) ve sonraki adımda
  (`WorkflowTaskTransitionSupport.cs:202`).
- Şu adaylar her zaman `V1` diliyle çözülür:
  - istekle gelen adaylar (adımda aday yokken geri düşüş, `StartWorkflowInstanceHandler.cs:136-138`);
  - eskalasyon adayları (`RunWorkflowEscalationsHandler.cs:305`);
  - eski parmak izi hesabı (`WorkflowInstanceStartCoordinator.cs:749`).
  `V1`'de `role:x` / `manager:requester` bugünkü gibi çıplak kimliktir (`WorkflowCandidateResolver.cs:63`); anlamı değişmez.
- v2 tanımda istek adayları görev adaylarını hiçbir zaman belirlemez. v2 yayını adayı boş adımı reddettiği için geri düşüş yolu oluşmaz.
  İstekteki `candidatePrincipalIds` bugünkü kuralla yok sayılır; parmak izi kuralı değişmez.
- Eskalasyon kurallarının (`SlaEscalationRule`) kaynağı r3'te ölçüldü (F-11): yayın tanımın `sla` alanından üretir, bağımsız kural ucu
  da yazabilir (§8.6.4). Kaynak ne olursa olsun eskalasyon adayları `V1` diliyle çözülür.

#### 8.1.2 Dilim başına izinli küme (CT kararı r3, F-4; fail-closed)

v2 doğrulayıcısı yalnız ana dala **teslim edilmiş** dilimlerin alanlarını kabul eder. Henüz teslim edilmemiş dilimin alanı, öneki ya da
biçimi 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID` alır (yanıtta JSON yolu). Böylece hiçbir sürüm, çalışma zamanının henüz uygulamadığı bir
kuralla yayımlanamaz; sonradan gelen dilim, önceden yayımlanmış bir sürümün anlamını değiştirmez (o sürüm yeni alanı içeremez).

| Dilim | Kümeye eklenen |
|---|---|
| DL-1 | kök, aşama ve adım alanları (`decision` ve `when` hariç); `type: approval`; `assignment`; `requirements`; `sla`; kök `schemaVersion` eşitliği; önekler `user:`, `position:` |
| DL-2 | `manager:requester`; `manager:requester:{n}`, n ∈ 1…3 (r5: T-3 X-3 ile kapandı) |
| DL-3 | `role:{kod}`; aynı değişiklikte tek görev şablon kümesinde `role:` yasağı (r5, X-2; AC-53) |
| DL-4 | `when` |
| DL-5 | `decision` (`mode`, `quorum`), `quorum` statik denetimi (F-15) ve m ≤ 32 statik denetimi (F-6); aynı değişiklikte tüketici bağı kapısı (CC-1, X-1; AC-52) ve tek görev şablon kümesinde `decision` yasağı (X-2; AC-53) |

- Küme bir kod sabitidir; ayar ya da özellik bayrağı yoktur. Dilim, kümeyi kendi çalışma zamanı koduyla **aynı değişiklikte**
  genişletir; çalışma zamanı olmadan alan açılmaz.
- `decision` ile `role:` aynı adımda 400 kuralı (BB-1), ikisinin de teslim edildiği dilimde (DL-3 ile DL-5'ten sonra gelen) ölçülür;
  ondan önce alanlardan biri zaten 400 alır.
- Kanıt: AC-47 (her dilim kabulünde iki test: "bu dilimin alanı artık kabul" ve "teslim edilmemiş alan hâlâ 400"), S-47.

### 8.2 Başlatma bağlamı (DL-1)

- İstek alanı `context` (CT önerisi ad; mevcut `displayContext` ile karışmasın diye `routingContext` seçeneği karar T-5). Yalnız
  güvenilir başlatmada kabul edilir (r3, F-8). Biçim:
  `{ "amount": { "value": "5000.00", "currency": "EUR" }, "attributes": { "<anahtar>": <metin | sayı-metni | bool> } }`.
- Sınırlar (CT önerisi): tutar ondalık metin (`decimal`, değişmez kültür, en fazla 18 basamak / 4 ondalık; kayan nokta yok); para birimi
  ISO 4217 üç büyük harf; en fazla 32 öznitelik; anahtar `^[a-z][a-zA-Z0-9_]{0,63}$`; metin en fazla 256; tüm bağlam en fazla 8 KB.
  İhlal → 400 `WORKFLOW_CONTEXT_INVALID`, hiçbir şey yazılmaz.
- **Genel başlatma (sahip kararı CC-3, 2026-12-02; r3'te CT kararı, F-8; AA-14'ün sıkı okuması).** `POST api/v1/workflow/instances`
  bağlam kabul etmez. U-4'ün "bağlam başlatma isteğinde verilir, değişmez saklanır, idempotency parmak izine girer" kuralı yalnız
  güvenilir başlatmaya uygulanır; genel yoldaki saklama ve parmak izi yarısı CC-3 ile daraltıldı (§25 T-20). Dolu `context`
  (boş nesne dahil; yalnız alanın yokluğu ya da `null` kabul) 400 `WORKFLOW_CONTEXT_REQUIRES_TRUSTED_START` alır (ad CT önerisi).
  - Denetim doğrulayıcıdadır (`StartWorkflowInstanceValidator`): şablon okunmadan, anahtar tekrarı aranmadan ve hiçbir yazmadan önce.
  - Gerekçe: genel başlatmada bağlam talep edenin kendi beyanıdır; saklanırsa kaynağını taşımadan ileride güvenilir veri sanılabilir.
  - `StartWorkflowInstanceRequest`'e alan yalnız bu reddi yapabilmek için eklenir; bugün bilinmeyen gövde alanı sessizce yok sayılır.
- **Güvenilir ayrıştırıcı (CT kararı r3, F-5).** Güvenilir başlatma gövdesi `TrustedWorkflowConsumerRequestParser` ile okunur. Bugün
  10 anahtarlık kapalı kümenin dışındaki her anahtar ve tekrarlanan anahtar 400 `WORKFLOW_TRUSTED_START_INVALID` alır
  (`TrustedWorkflowConsumerRequestParser.cs:7-19`, `:206-212`; `TrustedWorkflowConsumerRequestExecutor.cs:307-309`). Değişiklik:
  - `StartProperties` kümesine `context` eklenir. Alan yoksa ya da `null` ise `Context = null` olur; eski istek aynen bağlanır.
  - `context` bir nesnedir ve yalnız `amount` ve `attributes` anahtarlarını taşır. `amount` nesnesi tam olarak `value` (JSON metni) ve
    `currency` (JSON metni) taşır. `attributes` değerleri yalnız JSON metni ya da `true` / `false`'tur; JSON sayısı, `null`, dizi ve iç
    nesne yoktur (sayı metin olarak gelir; kayan nokta yolu kapanır). Tekrarlanan anahtar her düzeyde reddedilir.
  - Ham `context` öğesinin UTF-8 uzunluğu en fazla 8 KB'dir (8192 bayt). Gövde sınırı 32 KB
    (`TrustedWorkflowConsumerRequestExecutor.cs:15`) ve `MaxDepth = 8` (ayrıştırıcı `:198`) değişmez; `context` en fazla 3 düzey ekler.
  - Biçim ve tür ihlali ayrıştırıcıda bugünkü 400 `WORKFLOW_TRUSTED_START_INVALID`'i alır. İçerik kuralları (basamak, ISO 4217, anahtar
    deseni, sayılar, kanonik 8 KB) uygulama katmanında 400 `WORKFLOW_CONTEXT_INVALID` alır. İkisi de yönlendirmeden ve her yazmadan
    önce.
  - Öteki `TryParse*` yöntemleri ve kümeleri değişmez.
- Kanonik biçim: anahtarlar sıralı, tutar normalize (sondaki sıfırlar atılmış), UTF-8. `RoutingContextHash` = sha256(kanonik).
- Değişmezlik: örneği güncelleyen hiçbir yol `RoutingContext`'i yazmaz (mimari testi, AC-7).
- Parmak izi (U-4): genel başlatmanın parmak izi (`StartWorkflowInstanceHandler.cs:767-789`, "generic-start-v1") hiçbir durumda
  değişmez, çünkü genel başlatma bağlam kabul etmez (CC-3). Güvenilir başlatmada bağlam **verilmezse** parmak izi bugünkü baytlarla
  aynı kalır (`WorkflowInstanceStartCoordinator.cs:697-715`, "fingerprint:v2:declared"); bağlam verilirse olgu listesine
  `RoutingContextHash` eklenir ve yeni etiket yazılır (CT önerisi: `fingerprint:v3:context`). Böylece §17 DL-2'nin tekrar sözleşmesi ve
  eski anahtarların tekrarı değişmez.
- Kişisel veri: bağlam iş verisidir; denetim kaydına ve geçiş günlüğüne **değer yazılmaz**, yalnız özet ve anahtar adları (§21).
- Okuma (F-16, T-5): bağlam değerleri hiçbir API yanıtında dönmez; `GET instances/{id}` yalnız `routingContextHash` ve anahtar adlarını
  döner. Değerler yalnız koşul değerlendirmesi için saklanır; `instances.view` sahibi iş verisini (tutar, öznitelik) bu yoldan okuyamaz.

### 8.3 Talep edenin yöneticisi `manager:requester[:n]` (DL-2, U-3)

- "Talep eden" = başlatan: genel başlatmada `StartedByUserId` (JWT `sub`), güvenilir başlatmada `DelegatedMakerUserId`
  (`WorkflowInstanceStartCoordinator.cs:202-210`).
- `n` yoksa 1. Çözüm `ILineManagerResolver.ResolveAsync(tenant, requester)`: birincil koltuğun `ReportsToPositionId` sahipleri; boşsa
  yukarı; en fazla 32 koltuk; döngüde durur; kişi atlanır.
- `n > 1` (n ∈ 1…3; yayında aralık dışı, `:0` ya da sayı olmayan → 400): bir önceki seviyede bulunan **koltuktan** yukarı aynı kuralla
  yürünür. Bugünkü arayüz kullanıcıdan başlar, koltuktan değil (`ILineManagerResolver.cs:41`). **r5, X-3 (T-3 kapandı; Ali onayı):**
  `ILineManagerResolver`'a varsayılan arayüz yöntemi eklenir; Auth ve org şemasına yeni uç yok, süreç içinde koltuk verisiyle çalışır.
  - İmza (ad CT önerisi):
    `Task<LineManagers> ResolveFromPositionAsync(Guid tenantId, Guid positionId, Guid excludedUserId, CancellationToken ct = default) => Task.FromResult(LineManagers.Nobody);`
  - Anlam: `positionId` koltuğunun `ReportsToPositionId`'sinden başlar; `ResolveAsync` ile aynı kurallar (en fazla 32 koltuk bu çağrı
    içinde, döngüde durur, `excludedUserId` atlanır, boş koltukta yukarı çıkar, başka kiracıda `Nobody`). `LineManagerResolver` bu yöntemi
    geçersiz kılar ve iç yürüyüşü `ResolveAsync` ile paylaşır; `ResolveAsync`'in davranışı değişmez.
  - Varsayılan gövde fail-closed'dır: geçersiz kılmayan uygulama (ör. test sahtesi) için `:n > 1` hiçbir zaman aday bulmaz → 409.
  - Seviye k (k > 1) = `ResolveFromPositionAsync(tenant, seviye(k−1).PositionId, talepEden)`. Herhangi bir seviye `None` dönerse 409
    `WORKFLOW_NO_ELIGIBLE_APPROVER`. Aday listesi yalnız n. seviyenin `UserIds`'idir (seviyeler birleştirilmez).
  - **CT kararı (r5):** n. seviyenin koltuğu daha önceki bir seviyenin koltuğuna eşitse (çok seviyeli döngü) 409; aynı yöneticiler iki
    seviyeye birden sayılmaz. `ManagerResolution` = `{ Level = n, Resolution = son çağrının sonucu, PositionId = n. seviye koltuğu }`.
- Kökte kimse yoksa (ya da birincil koltuk yoksa): başlatmada 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`, hiçbir şey yazılmaz, güvenilir başlatmada rezervasyondan önce (U-3, §8.5.1); sonraki adım
  açılırken aynı kod, onay alınmaz ve adım ilerlemez (bugünkü D2 davranışı, `WorkflowTaskTransitionSupport.cs:216-227`).
- Not (ölçüm): bugün "bütün adaylar başlatan" başlatmada **400** döner (`StartWorkflowInstanceHandler.cs:171-179`), boş koltuk **503**
  (`:154-164`; güvenilir başlatmada da 503, `WorkflowInstanceStartCoordinator.cs:145-160` — MDM 400'ü karantinaya alır). U-3 yönetici
  zinciri için 409 ister; bu FU yalnız `manager:` adımında 409 verir, mevcut kodları değiştirmez. Güvenilir tüketiciler 409'u nasıl
  işler (MDM 409'u da karantinaya alır, koordinatör yorumu `:739-741`) — karar T-8.

### 8.4 Rol onaycısı `role:{kod}` (DL-3, U-2)

- `kod` = Auth rol adı (`ResolveAsync` adla çözer). Yayında: rol çözülmezse 400 `WORKFLOW_DEFINITION_ROLE_UNKNOWN`; Auth'a
  ulaşılamazsa 503 `WORKFLOW_ROLE_DIRECTORY_UNAVAILABLE` (bugünkü istemci ikisini de boş sözlük döndürür, `:49-52`, `:65-68`).
  **r5, X-3 (T-2 kapandı; Ali onayı):** Auth "rolde değil" ile hatayı zaten ayırır; yalnız Platform istemcisi değişir, Auth'a yeni uç yok.
  - İmza (adlar CT önerisi): `IApprovalRoleDirectory`'ye varsayılan arayüz yöntemi
    `async Task<ApprovalRoleResolution> TryResolveAsync(IReadOnlyCollection<string> roleNames, CancellationToken ct = default) => new(await ResolveAsync(roleNames, ct), DirectoryReachable: true);`
    ve yeni kayıt `ApprovalRoleResolution(IReadOnlyDictionary<string, ApprovalDirectoryRole> Roles, bool DirectoryReachable)`.
  - `AuthServiceApprovalRoleDirectory` yöntemi geçersiz kılar. **r6 (F-3, CT kararı):** yalnız 2xx ve geçerli gövde "ulaşıldı" sayılır
    (`DirectoryReachable = true`, çözülen roller; Auth'un bilmediği ad sözlükte yoktur → yayın 400 `WORKFLOW_DEFINITION_ROLE_UNKNOWN`).
    Öteki her sonuç `DirectoryReachable = false` verir (yayın 503):
    - boş kiracı ya da boş `InternalApiKey` (bugünkü erken dönüş, `AuthServiceApprovalRoleDirectory.cs:33-38`);
    - 401, 403 ve öteki 2xx dışı yanıtlar (bugün hepsi boş sözlük, `:49-52`);
    - taşıma hatası ve zaman aşımı (`:65-68`; çağıranın iptali bugünkü gibi yeniden fırlatılır, `:61-64`);
    - 2xx bozuk gövde: JSON hatası, `null` gövde (`:54-59`) ve aynı ada birden çok satır (bugün `ToDictionary` `ArgumentException`
      fırlatır ve yakalanmaz, `:55-58`).
    - Rol adı listesi boşsa Auth'a gidilmez: `true` + boş sözlük (yayın bu yöntemi yalnız en az bir `role:` varken çağırır).
    - r5'teki "taşıma hatası, zaman aşımı ve 5xx `false`; öteki durumlar boş sözlük (`true`)" kuralı bununla değişti: r5 kuralında boş
      anahtar, 401 / 403 ve bozuk gövde yanıltıcı 400 `WORKFLOW_DEFINITION_ROLE_UNKNOWN` üretiyordu (inceleme F-3). Fail-closed yönü
      aynı (sürüm yok), kod doğru.
    - Mevcut `ResolveAsync` ve `UserHasRoleAsync` aynen kalır.
  - Varsayılan gövde fail-closed'dır: geçersiz kılmayan uygulamada ulaşılamama "rol bilinmiyor" olur → yayın 400 (yine ret; sürüm yok).
  - Karar anında yeni yöntem kullanılmaz: Auth hatası bugünkü gibi 403 (U-2; T-2 önerisi "kararda gerek yok").
  - Yeni yöntemi yalnız yayın kullanır (CT kararı r5). Adım açılırken çözüm bugünkü `ResolveAsync` ile kalır; ulaşılamama da boş sonuç
    verir ve aşağıdaki 409 `WORKFLOW_NO_ELIGIBLE_APPROVER` kuralı işler (fail-closed; onay alınmaz, hiçbir şey yazılmaz). r6: yukarıdaki
    durumlar (boş anahtar / kiracı, 401 / 403, öteki 2xx dışı, JSON hatası, `null` gövde) adım açılışında bu 409'u verir; ölçüm AC-17.
    İstisna: aynı ada birden çok satır. Bugünkü `ResolveAsync` bu `ArgumentException`'ı yakalamaz (`:55-58`, `:65`) ve FU05
    `ResolveAsync`'i değiştirmez; Auth'un aynı ada iki satır döndürüp döndüremediği **ölçülmedi** (§19.3).
- Adım açılırken: rol yeniden çözülür, `RoleTokens`'a `{Code, RoleId}` yazılır; çözülmezse 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`.
- Karar anında (onay, ret, delege, bilgi iste, iptal — bugün `IsCandidate` ile korunan her eylem): aktör kullanıcı listesinde değilse
  `UserHasRoleAsync(actor, RoleId)` canlı sorulur. `false` ya da Auth hatası → 403 `WORKFLOW_ACTOR_DENIED`, hiçbir şey yazılmaz (U-2;
  emsal `DocumentApprovalService.cs:239-247`). Başlatan rol üyesiyse 409 `SOD_VIOLATION` (bugünkü sıra korunur: 403 → 409).
- Rol üyeleri listelenemez (AA-16: Auth'a yeni uç yok). Bu kabul edilmiş bir sınırdır: boş rolde başlatma reddedilmez, görev SLA /
  eskalasyona kadar bekler; rol adımında "en az bir uygun onaycı var mı" başlatmada denetlenemez. `role:` belirteci yalnız `decision`
  yazılmamış (tek görevli) adımda kullanılabilir. `decision` yazılmış (aday başına görevli) adımda `role:` yayında 400 alır, çünkü üyeler
  sayılamaz (BB-1; T-16 kapandı). Rol adımı "rolündeki herkes, ilk yanıtlayan" anlamındadır (D-27 a): ilk onay da ilk ret de adımı belirler
  (bugünkü tek görev davranışı).
- **Rol adımının alanları (F-7).**
  - Anlık görüntü: `CandidatePrincipalIds` adımın kullanıcı adaylarıdır (`user:`, `position:`, `manager:` çözümü); yalnız rolden oluşan
    adımda boş listedir. `RoleTokens` = `{Code, RoleId}`.
  - `ResolvedPrincipalId` ve görevin `AssigneeRef` alanı ilk kullanıcı adaydır; kullanıcı aday yoksa `role:{RoleId}` olur. Bu değer
    yalnız gösterim içindir.
  - `DecidingPrincipals` (`WorkflowTaskTransitionSupport.cs:908-909`), `RoleTokens` doluyken `ResolvedPrincipalId`'ye geri düşmez.
    Böylece `role:` metni hiçbir aktörle eşleşmez.
  - Karar kuralı: aktör kullanıcı listesindeyse bugünkü gibi karar verir. Listede değilse ve `RoleTokens` doluysa canlı rol sorgusu
    yapılır.
- **Korumalar (F-7).** Başlatmada ve sonraki adımda "aday yok" korumaları (`StartWorkflowInstanceHandler.cs:144-179`,
  `WorkflowTaskTransitionSupport.cs:207-227`) kullanıcı adayı sayısına rol belirteci sayısını da ekler. Bu yüzden yalnız rolden oluşan
  adım reddedilmez.
  - `WithoutStarter` yalnız kullanıcı listesine uygulanır. Başlatan rol üyesiyse karar anında 409 `SOD_VIOLATION` alır.
  - Kullanıcı adayı ve rol belirteci birlikte sıfırsa bugünkü kodlar döner (boş koltuk 503, yalnız başlatan 400).
  - Rol adım açılırken çözülmezse (`ResolveAsync` boş döner) 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`.
- **Aktör biçimi (F-14).** `UserHasRoleAsync` Guid ister (`AuthServiceApprovalRoleDirectory.cs:71-77`). Aktör kimliği Guid değilse
  (opak metin, `WorkflowTaskTransitionSupport.cs:925-951`) rol sorgusu yapılmaz ve 403 `WORKFLOW_ACTOR_DENIED` döner.
- **Silinip yeniden oluşturulan rol (F-14).** Rol silinip aynı adla yeniden oluşturulursa anlık görüntüdeki `RoleId` eskir. Canlı sorgu
  eski kimlikle `false` döner ve herkes 403 alır. Görev SLA / zaman aşımıyla ya da iptal + yeniden başlatmayla çözülür; bu açıkça kabul
  edildi. Karar anında rolü adla yeniden çözmek yetkiyi bir ada bağlar; bu seçenek kabul edilmedi.
- **Listeleme (F-7).** `tasks/mine` (`GetMyWorkflowTasksHandler.cs:43-48`) ve Görev Merkezi senkron eşleşmeyle listeler: aktörün rol
  kimlikleri `RoleTokens.RoleId` ile kesişiyorsa rol görevi listelenir.
  - Listelemede görev başına Auth çağrısı **yasaktır** (N+1).
  - Ölçüm (bu oturum): `ICurrentUserContext` ve `WorkItemActor` (`WorkAggregationModels.cs:1448-1451`) rol kimliği taşımıyor;
    `ITenantAuthorizationContext.RoleIds` var (`ITenantAuthorizationContext.cs:17-19`).
  - Rol kimliklerinin aktöre nasıl taşınacağı T-12'dir ve DL-3'ün kapısıdır. Gösterim belirteçteki rollerle yapılır (belirteç
    eskiyebilir); karar her zaman canlıdır.

### 8.5 Koşul `when` (DL-4, U-4, AA-14)

- Biçim: `{ "field": "amount" | "attributes.<anahtar>", "op": "gt|gte|lt|lte|eq|in", "value": <metin | sayı-metni | dizi>, "currency": "EUR" }`.
  Birden çok koşul `{ "all": [ ... ] }` ile yazılır (yalnız VE; CT önerisi, karar T-6). VEYA, iç içe koşul, işlev ve ifade yok.
- **Güven sınırı (AA-14, F-2).** `when` yalnız güvenilir tüketici başlatmasında değerlendirilir.
  - Genel başlatmada (`POST api/v1/workflow/instances`) etkin sürüm v2 ise ve herhangi bir adımında `when` varsa istek 400
    `WORKFLOW_CONDITION_REQUIRES_TRUSTED_START` alır (ad CT önerisi). Bağlam verilmiş olsun ya da olmasın, hiçbir şey yazılmaz.
  - Denetimin yeri: şablon ve sürüm okunduktan hemen sonra (`StartWorkflowInstanceHandler.cs:120-128`), aday çözümünden (`:139`) ve
    her yazmadan önce.
  - Gerekçe: genel başlatmada bağlam, talep edenin kendi isteğidir. Düşük tutar yazarak eşik adımını atlatabilir; SoD bunu kapatmaz.
    Güvenilir başlatmada bağlamı tüketici servis kendi kaydından üretir.
  - Yayında `when` serbesttir. Tanım yalnız güvenilir tüketiciyle kullanılabilir hale gelir.
- `amount` karşılaştırması `decimal` ile yapılır; koşulda `currency` zorunludur. Çeviri yapılmaz (U-4).
- **Başlatmada statik denetim (CT kararı r3, F-2).** Güvenilir başlatma, etkin v2 sürümünün **bütün** adımlarındaki `when` alanlarını
  bağlama karşı denetler; yalnız ilk adımı değil. Denetim koşulun sonucunu değil, değerlendirilebilirliğini ölçer:
  - okunan alan bağlamda var mı (`amount` ya da `attributes.<anahtar>`); yoksa 400 `WORKFLOW_CONTEXT_INVALID` (sessiz atlama yok);
  - `amount` koşulunda bağlamın para birimi koşulunkiyle aynı mı; değilse 400 `WORKFLOW_CONTEXT_CURRENCY_MISMATCH`;
  - tür uyuyor mu: `gt`, `gte`, `lt`, `lte` yalnız `amount`'u ya da değişmez kültürde `decimal`'e çevrilebilen öznitelik metnini okur;
    `eq` ve `in` aynı türde karşılaştırır (metin ile metin, bool ile bool); uymazsa 400 `WORKFLOW_CONTEXT_INVALID`;
  - tanımda `when` varken bağlam hiç verilmemişse 400 `WORKFLOW_CONTEXT_INVALID`.
  - Denetim §8.5.1 sırasında rezervasyondan önce yapılır; hiçbir belge yazılmaz; aynı anahtarın tekrarı aynı 400'ü alır.
- **Ara adımda değerlendirme hatası (CT kararı r3, F-2; fail-closed).** Bağlam ve sürüm değişmediği için statik denetimden geçmiş bir
  örnekte ara adım değerlendirmesi hata vermemelidir. Yine de verirse (bozuk belge, kod hatası):
  - adımı tamamlayan onay 409 `WORKFLOW_CONDITION_EVALUATION_FAILED` alır (ad CT önerisi); karar alınmaz, hiçbir şey yazılmaz;
  - görev açık kalır; sonraki adım ne atlanır ne açılır;
  - bu, bugünkü D2 "onay alınmaz, adım ilerlemez" yolunun (`WorkflowTaskTransitionSupport.cs:216-227`) eşidir; örnek SLA / zaman aşımı
    ya da iptalle kapanır.
  - Ret ve adımı bitirmeyen onay sonraki adımı değerlendirmez; etkilenmez.
- Değerlendirme adım açılırken yapılır. Bağlam değişmediği için sonuç deterministiktir. Tutmayan adım açılmaz; yerine `StepSkipped`
  satırı yazılır (Comment `step_skipped:condition:{stage}/{step}`) ve sıradaki adıma geçilir. Hepsi aynı Platform işleminde olur; satır
  sırası §8.6.7'dedir.
- Hiçbir adım tutmazsa başlatma 409 `WORKFLOW_NO_APPLICABLE_STEP` alır (CT önerisi: otomatik onay yok; TimeEntry "never automatic"
  emsali). Ara adımdan sonra kalan adımların hepsi atlanırsa örnek bugünkü son onay gibi `Completed` olur; karar satırı son satırdır
  (K-1).

#### 8.5.1 Başlatmada değerlendirme sırası ve satırlar (F-10)

Güvenilir başlatma (`WorkflowInstanceStartCoordinator`) şu sırayla çalışır:

1. Şablon ve etkin sürüm okunur (bugünkü `:100-109`).
2. Bağlam doğrulanır (§8.2). Ardından bütün adımların `when` alanları bağlama karşı statik denetlenir (§8.5, r3 F-2). İhlal 400
   alır, yazma olmaz.
3. Koşullar değerlendirilir ve ilk uygulanabilir adım bulunur. Bulunamazsa 409 `WORKFLOW_NO_APPLICABLE_STEP` döner.
   - Bu değerlendirme **rezervasyondan önce** yapılır; hiçbir belge yazılmaz.
   - Bağlam ve sürüm değişmediği için aynı anahtarın her tekrarı aynı 409'u alır.
   - MDM'nin 409'u karantinaya alması (koordinatör yorumu `:739-741`) bu durumda doğru sonuçtur: istek bu tanımla hiçbir zaman yürümez.
4. İlk uygulanabilir adımın adayları çözülür (bugünkü `:111-165`; ilk adımın yerine bu adım). Yönetici kökü boşsa 409 burada döner
   (AC-12). Aday başına görevli adımda m > 32 ise 400 `WORKFLOW_STEP_TOO_MANY_CANDIDATES` de burada döner (r3, F-6).
5. Rezervasyon yapılır (`:216`). `CurrentStage` / `CurrentStep` ilk uygulanabilir adımdır (`:196-197`).

**Satırlar.**

- `Start` satırı sıra 1'dir ve ilk görevi taşır. Kanıtın `HasCoherentTrustedStartProof` kuralı
  (`GetTrustedWorkflowTerminalDecisionEvidenceHandler.cs:242-263`) ve sonuç sorgusunun "sıra 1" kuralı
  (`GetTrustedWorkflowStartResultHandler.cs:90-91`) değişmez.
- Atlanan adımların `StepSkipped` satırları tanım sırasıyla sıra 2…k+1'i alır.
- Paralel ilk adımın öteki görevlerinin `Start` satırları (`Comment` = `parallel_task:{stage}/{step}`) sıra k+2'den başlar, görev
  sırasıyla.

**Güvenilir başlatmada yazım ve kurtarma.**

- Kardeş görevler, anlık görüntüleri ve yukarıdaki satırlar `StartLogPersisted` adımında (`:414-430`), `Completed`'dan önce, **sabit
  kimlikle** yazılır. Kimlik `InitialApprovalTaskId` + amaç + aday / adım üzerinden deterministik türetilir (CT önerisi). Her tekrar aynı
  kimliklerle "ensure" eder; çift satır oluşmaz.
- Örnek `Completed` olana kadar `Pending` kalır ve görevler karar almaz (`StartIsIncomplete`, `WorkflowTaskTransitionSupport.cs:145`).
- Tekrarda kardeş listesi yeniden çözülmez. İlk görevin anlık görüntüsüne yazılan `StepRunCandidatePrincipalIds`'ten okunur (§4.3; D2
  "tekrar saklanana güvenir" kuralı, `WorkflowInstanceStartCoordinator.cs:126-142`).
- Terk edilmiş ya da kapatılmış başlatmayı geri çeken yol (`WithdrawStrayStartTaskAsync`, `:272`, `:841`, `:857`) ilk görevle birlikte
  aynı örneğin bütün açık görevlerini geri çeker.

**Genel başlatma.** AA-14 gereği genel başlatmada atlama satırı oluşmaz.

- Paralel ilk adımda bütün görevler, anlık görüntüler ve `Start` satırları claim işlemine girer (FIX3 K8,
  `StartWorkflowInstanceHandler.cs:312`). Başlatma ya bütündür ya hiç yoktur.
- Kurtarma (`CompleteStartAsync`) v2 örneğinde ilk görevi `InitialApprovalTaskId` ile okur (§8.6.5) ve eksik satırların hepsini aynı
  sabit kimliklerle yeniden kurar. v1 yolu aynen kalır.

**Ara adımdan sonra atlama.** Satır sırası §8.6.7'dedir. Onay, atlama satırları ve sonraki görev tek işlemde yazılır.

### 8.6 Paralel ve n'de m (DL-5, U-5, AA-15)

#### 8.6.1 Karar biçimleri ve görev açma

- **Varsayılan: `decision` yazılmamış adım (tek görev).** Bugünkü davranıştır.
  - Adım için tek `ApprovalTask` açılır; anlık görüntüde bütün adaylar bulunur. İlk karar (onay ya da ret) adımı belirler
    (`WorkflowTaskTransitionSupport.cs:230-233`, `:903-909`).
  - `StepRunId`, `StepDecisionMode` ve `StepQuorum` boş kalır. Yol v1 ile aynıdır (AC-32).
- **Aday başına görevli biçimler.**
  - `decision.mode: any`: kota 1.
  - `decision.mode: all`: kota, adım açılırken çözülen uygun aday sayısı m'dir (`StepQuorum = m`).
  - `decision.mode: quorum` + `decision.quorum: n` (2 ≤ n ≤ 32): kota n.
  - BB-1 (sahip kararı, 2026-12-02; T-16 kapandı): açık `any` aday başına görev açar; biri onaylarsa geçer, bütün adaylar reddedince
    ret. `decision` yazılmamış adım bugünkü tek görevdir. Gerekçe: AA-15'in `any` kuralı tek ortak görevde ölçülemez, çünkü görev ilk
    retle kapanır.
- **Aday başına görev nasıl açılır.** Her uygun aday için bir `ApprovalTask` ve tek adaylı bir `RuntimeAssignmentSnapshot` açılır;
  hepsi aynı yeni `StepRunId`'yi taşır.
  - Tekilleştirme bugünkü `CanonicalPrincipal` + `Distinct` kuralıyla yapılır (`WorkflowCandidateResolver.cs:85-90`); başlatan
    çıkarılır (`WithoutStarter`).
  - Görevler kanonik (ordinal) aday sırasıyla oluşturulur. Adım koşusunun ilk görevinin anlık görüntüsüne bütün liste
    `StepRunCandidatePrincipalIds` olarak yazılır (kurtarma girdisidir, karar yetkisi vermez; §4.3).
- **`role:` belirteci** aday başına görevli adımda kullanılamaz, çünkü üyeler sayılamaz (AA-16). Yayında 400 alır (§8.4).
- **Uygun aday kotadan azsa** (`any` için 0, `quorum` için n'den az): 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`, hiçbir şey yazılmaz.
  Başlatmada bu yanıt rezervasyondan önce verilir. Ara adımda onay alınmaz (bugünkü D2 yolu, `:216-227`).
- **Aday üst sınırı (CT kararı r3, F-6).** Aday başına görevli adımda (`all`, `any`, `quorum`) tekilleştirilmiş ve başlatanı çıkarılmış
  uygun aday sayısı m en fazla 32'dir. Gerekçe: tek işlem m görev + m anlık görüntü + m günlük satırı yazar ve m eşzamanlı karar aynı
  örnek sürümünde sıraya girer (§8.6.3).
  - Başlatmada m > 32 → 400 `WORKFLOW_STEP_TOO_MANY_CANDIDATES` (ad CT önerisi), rezervasyondan önce, hiçbir şey yazılmaz.
  - Ara adımda m > 32 → onay 409 aynı kod; onay alınmaz, adım ilerlemez (D2 yolu).
  - Yayında yalnız `user:` belirteçli adımda tekil kullanıcı sayısı > 32 → 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID`.
  - `decision` yazılmamış (tek görevli) adım bu sınırdan etkilenmez; bugünkü kurallar kalır.
- **Yayında statik denetim (F-15).** Adımın bütün belirteçleri `user:` ise ve tekil kullanıcı sayısı n'den azsa (`quorum`) yayın 400
  `WORKFLOW_DEFINITION_SCHEMA_INVALID` alır.
  - `position:` / `manager:` belirteçli adımda kişi sayısı yayında bilinemez. Bu **açıkça kabul edildi**: çalışma zamanında 409 döner.
  - Güvenilir tüketicide bu kalıcı bir red demektir (MDM 409'u karantinaya alır, `WorkflowInstanceStartCoordinator.cs:739-741`).
    Çare yeni tanım sürümüdür.
  - Yayın yanıtı uyarı taşımaz; yanıt sözleşmesi değişmez.
- **Tek görev varsayan tüketiciler (r4, F-2 / F-1).** Aday başına görevli adım bir örnekte birden çok açık görev doğurur. Bunu
  varsaymayan tüketiciler ölçüldü (§19.2 r4, r5, r6): MDM (güvenilir kanıt bağı ve genel başlatmalı rakip ürün önerisi; kapı §8.6.5,
  CC-1, X-1), Platform içi TimeEntry / Tasks onay / Tasks inceleme (genel başlatma; yasak §8.6.5, X-2, AC-53) ve **r6** (inceleme F-2;
  CT kararı) CRM'in onay akışları ile Inventory karantina onayı (Gateway üzerinden genel başlatma; yasak §8.6.5, AC-53 (g)…(j)). FU05
  bu tüketicilerin kodunu değiştirmez; kapıları Platform tarafında yazar.
  - Genel başlatmayı çağıran servisler (r6 ölçümü): `services/*/src` altında `api/v1/workflow` geçen dosyalar yalnız CRM
    (`GatewayClaimWorkflowClient.cs`), Inventory (`GatewayWorkflowClient.cs`, `QuarantineWorkflowPort.cs`) ve MDM (`GatewayWorkflowClient.cs`);
    Platform içi çağıranlar §19.2 r4 / r5'te. Bunların dışında genel başlatan bir tüketici bu aramada bulunmadı; arama yalnız C#
    kaynağını kapsar (§19.3).

#### 8.6.2 Sayım ve sonuç kuralı (AA-15)

- **Tanımlar.** Aşağıdaki değerler aynı `StepRunId` içinde ve işlem içinde okunur.
  - q = `StepQuorum` (`any` için 1).
  - A = `Approved` görev sayısı.
  - O = açık görev sayısı (`IsDecidable`, `WorkflowTaskTransitionSupport.cs:894`).
- **Her karardan sonra.**
  - A ≥ q ise adım **tamamlanır**. Kalan açık kardeşler `Cancelled` / `WORKFLOW_STEP_CLOSED` olur. Sonraki adım seçilir (koşul
    §8.5); sonraki adım yoksa örnek `Completed` olur.
  - A + O < q ise adım **reddedilir** (imkânsızlık). Kalan açık kardeşler `Cancelled` / `WORKFLOW_STEP_CLOSED` olur; örnek
    `Rejected` olur. Adım reddi örneği bitirir; bugünkü tek ret davranışıyla aynıdır.
  - Öteki durumlarda adım açık kalır. Karar satırı yazılır; örnek durumu yalnız §8.6.4'teki `Escalated` kuralına göre değişir.
- **Sonuçlar.**
  - `all`: ilk ret imkânsızlık doğurur (A + O ≤ m − 1 < m).
  - `any`: adım ancak son açık görev de reddedilince reddedilir (A = 0, O = 0).
  - `quorum(n)`: kalan açık görevlerle n'e ulaşılamadığı anda adım reddedilir.
  - Veto yoktur (AA-15; U-5 bu okumayla netleşir).
- **Adımı bitirmeyen ret.** Görev `Rejected` olur; `CompletedAt`, `ActionedBy` ve `ActionReasonCode` yazılır. Günlüğe `Reject` satırı
  yazılır; `ToStatus` örneğin değişmeyen durumudur. Tüketici kanıtı bunu "adımı bitirmeyen ret" olarak tanır (§8.6.6 K-2 b).
- **İmkânsızlığı yalnız ret tetikler.**
  - Zaman aşımı ayrı bir kuraldır (§8.6.4); iptal örneği bitirir (§8.6.5); delege görevi kapatmaz.
  - Görev açıkken adayın uygunluğunu yitirmesi (koltuktan çıkma, kullanıcının pasifleşmesi) algılanmaz; bu **kapsam dışıdır** (§2.2).
    Görev açık kalır. Aday karar denerse bugünkü kurallarla 403 alır. Adım SLA / zaman aşımıyla çözülür.

#### 8.6.3 Eşzamanlılık ve yeniden deneme (F-4)

- **Tek işlem.** Her paralel karar (onay ya da ret; adımı bitirsin ya da bitirmesin) görevi, **örneği**, günlüğü ve varsa kardeş /
  sonraki görev yazımlarını tek Platform işleminde yazar. İşlem görev sürümünü **ve** örnek sürümünü denetler.
  - Adımı bitirmeyen karar da örneğin `LastTransitionAt` alanını yazar; böylece örnek sürümü ilerler.
  - Aynı örnekteki iki eşzamanlı karar bu sayede sıraya girer. Bugünkü ara onay da aynı biçimde çalışır
    (`WorkflowTerminalTransitionWriter.cs:241-247`, `CommitStepAsync`).
- **Yeniden deneme döngüsünün yeri.** Döngü `WorkflowTaskTransitionSupport` karar yolundadır (onay / ret), yazıcının **dışında**. Yalnız
  `StepRunId` taşıyan görevde çalışır ve en fazla 3 deneme yapar (CT önerisi). Her deneme baştan şu adımları izler:
  1. İdempotency tekrarı aranır (`GetByTaskActionIdempotencyKeyAsync`). Kendi satırım varsa tekrar yanıtı döner.
  2. Görev, örnek ve `StepRunId` kardeşleri yeniden okunur. Görev artık açık değilse 409 `WORKFLOW_TASK_INVALID_STATE` döner;
     yeniden deneme yapılmaz.
  3. A, O ve q yeniden hesaplanır.
  4. Sıra numarası **işlem içinde**, oturumlu `GetLatestSequenceNoAsync(session, …)` ile okunur (`IWorkflowRepositories.cs:410`; emsal
     `TrustedWorkflowCancellationCoordinator.cs:147`). Bugünkü işlem dışı okuma (`WorkflowTaskTransitionSupport.cs:285`, `:300`)
     paralel yolda kullanılmaz.
- **Denemeyi tekrarlatan sonuçlar.**
  - Sürüm çakışması (`Conflict`).
  - `ux_workflow_transition_logs_tenant_instance_sequence_active` çift anahtar hatası. Bu 500 döndürmez.
  - "İşlem kullanılamıyor" sonrasında yapılan okumada örnek sürümünün benim satırım olmadan ilerlemiş olması.
- **`AfterUnavailableAsync`.** Bu yardımcı (`WorkflowTerminalTransitionWriter.cs:366-399`) bugün yalnız görev sürümüne bakar (`:379-380`).
  Kaybeden taraf farklı bir görevi yazdığı için görev sürümü hiç ilerlemez ve altı okuma sonunda 503 döner
  (`LostRaceReadAttempts = 6`, `:489`). Paralel görevde yardımcı örnek sürümünü de okur: örnek ilerlemişse ve benim satırım yoksa
  `Conflict` döner, yeni deneme başlar. Gerçekten okunamıyorsa 503 kalır.
- **Üç deneme sonunda** hâlâ çakışma varsa 409 `WORKFLOW_TRANSITION_CONFLICT` döner; hiçbir şey yazılmamıştır. Sessiz üzerine yazma
  yoktur.
- **m eşzamanlı karar (r3, F-6).** Aynı koşuda m (≤ 32) karar aynı anda gelirse kararlar örnek sürümünde sıraya girer; her istek en
  fazla 3 deneme yapar. Beklenen sonuç:
  - her yanıt 200, 409 `WORKFLOW_TRANSITION_CONFLICT` (hiçbir şey yazılmadan) ya da adım o arada kapandıysa 409
    `WORKFLOW_TASK_INVALID_STATE`'tir; 500 ve 503 yoktur;
  - kayıtlı karar sayısı 200 sayısına eşittir; adım tam bir kez tamamlanır ya da reddedilir (K-3 kota sayımı tutar);
  - 409 `WORKFLOW_TRANSITION_CONFLICT` alan istemci aynı anahtarla yeniden gönderir (AC-29 e).
- **`StepRunId`'siz görev** (v1 ve tek görevli adım): bugünkü yol aynen kalır (kaybeden 409 alır, yeniden deneme yok).

#### 8.6.4 SLA, eskalasyon ve zaman aşımı (F-3, F-8)

- **SLA.** Her görevin kendi `DueAt` alanı vardır; adım açılırken hepsine aynı değer yazılır. Kural adım başınadır
  (`RunWorkflowEscalationsHandler.cs`, `FindForStepAsync`). Eskalasyon taraması kapalı kardeşi taramaz (bugünkü durum filtresi).
- **SLA kurallarının kaynağı ve ömrü (r3, F-11; ölçüm; FU05 değiştirmez).**
  - Kurallar yayında tanımın `sla` alanından üretilir. Her yayında şablonun **bütün** kuralları pasifleştirilir ve yeni sürümün
    adımlarından yeniden yazılır (`PublishWorkflowDefinitionHandler.cs:177-203`, `DeactivateRulesForTemplateAsync`). Kural sürüm
    kimliği taşımaz; anahtarı şablon + aşama kodu + adım kodudur. Tarama kuralı görev başına o anda okur
    (`RunWorkflowEscalationsHandler.cs:229-242`); eşikler görevin adım açılırken yazılan `DueAt`'ine göre hesaplanır.
  - Sonuç 1: yeni bir yayın, eski sürümle açılmış ve hâlâ açık örneklerin SLA'sını da değiştirir. Adım kodu yeni sürümde yoksa ya da
    `sla` kaldırıldıysa eski örneğin görevleri eskale olmaz ve zaman aşımına uğramaz. `WorkflowSlaLookReset` görevleri yeniden
    taramaya açar (`PublishWorkflowDefinitionHandler.cs:201-203`). Bu bugünkü davranıştır; AC-34 (d)/(e) ve AC-44 (e) bunu sabitler.
  - Sonuç 2: bağımsız kural ucu (`CreateSlaEscalationRuleHandler.cs:56-81`) v2 denetiminden geçmez; `role:`, `manager:` ya da çıplak
    kimlikli eskalasyon adayı yazabilir. Eskalasyon adayları her zaman `V1` diliyle çözülür (§8.1.1): `role:x` çıplak metin kalır ve
    gerçek bir kullanıcı kimliğiyle eşleşmez (fail-closed: karar veren olmaz, görev zaman aşımıyla kapanır). Bu uçla yazılan kural bir
    sonraki yayında pasifleşir.
  - FU05 bu iki gerçeği değiştirmez (§2.2). Sürüme bağlı SLA kuralı gerekirse ayrı takip işidir (§20).
- **Eskalasyon adayı kısıtı (F-8, "bir kişi bir oy").** Paralel görevin eskalasyon adayları başlatan çıkarıldıktan sonra (`:320`) bir
  kez daha süzülür: aynı `StepRunId`'deki **başka** bir görevin anlık görüntüsünde aday olan ya da o görevi karara bağlamış
  (`ActionedBy`) kişiler çıkarılır.
  - Kimse kalmazsa bugünkü "park" yolu işler: eskalasyon yazılmaz, görev yerinde kalır ve `WORKFLOW_NO_ELIGIBLE_APPROVER` ile
    işaretlenir (`:320-341`).
  - Aynı kural delegede de geçerlidir (§8.6.5).
- **`Escalated` durumu.** Bir kardeş eskale olunca örnek `Escalated` olur (bugünkü `:378`).
  - Adımı bitirmeyen bir karardan sonra açık kardeşlerden biri `Escalated` ise örnek `Escalated` kalır; değilse `Active` olur. Karar
    satırının `ToStatus` alanı bu değerdir.
  - Adım bitince sonraki adım için örnek `Active` olur (bugünkü davranış).
- **Zaman aşımı (BB-2, sahip kararı; T-14 kapandı; fail-closed).** Bu, bugünkü anlamın paralel karşılığıdır.
  - Bir paralel görev zaman aşımına uğrayınca görev `TimedOut`, örnek `TimedOut` olur (bugünkü `:288-293`).
  - Açık kardeşler aynı işlemde `Cancelled` / `WORKFLOW_STEP_CLOSED` olur. Satır sırası §8.6.7'dedir: kardeş satırları önce,
    `Timeout` satırı en son.
  - Aynı `DueAt`'i taşıyan kardeşler aynı taramaya düşer. İlki örneği kapatır; sonrakiler kapalı örnek nedeniyle atlanır (bugünkü
    "stray" yolu).
  - Alternatif (görev kapanır ve imkânsızlık kuralı uygulanır) BB-2 ile düştü.

#### 8.6.5 İptal, delege ve güvenilir tüketici sözleşmesi (F-6)

- **Genel iptal** (`CancelWorkflowTaskCommand`, `CancelAsync`, `WorkflowTaskTransitionSupport.cs:629-697`): paralel adımda örnek
  `Cancelled` olur, verilen görev `Cancelled` olur, öteki açık kardeşler aynı işlemde `Cancelled` / `WORKFLOW_STEP_CLOSED` olur. Satır
  sırası §8.6.7'dedir.
  - **Eskale kardeş (r4; r6b: T-21 kapandı, DD-8 sahip kararı).** Ölçüm: genel uç eskale görevi iptal etmez; yalnız sahip modülün süreç
    içi geri çekmesi (`allowEscalated = true`) eder (`WorkflowTaskTransitionSupport.cs:670-682`). Paralel adımda verilen görev eskale
    değilken bir kardeşi eskale olmuşsa, kardeş kapanışı bu kuralı örnek düzeyinde aşardı. **Kural (DD-8):** `allowEscalated = false`
    iken aynı `StepRunId`'nin açık kardeşlerinden biri `WasEscalated` ise (`Status = Escalated` ya da `EscalationLevel > 0`, `:1031-1032`)
    iptal 409 `WORKFLOW_TASK_INVALID_STATE`; görev, kardeşler, örnek ve geçiş günlüğü yazılmaz (merkezi denetim bugünkü gibi `Failed`
    sonuçlu satır yazar, `AuditBehavior.cs:69-71`). Sınama verilen görevin
    `:679-682` sınamasından sonra, ilk yazımdan önce, kardeşleri yazacak aynı işlemin okumasıyla yapılır. `allowEscalated = true` bütün
    kardeşleri kapatır. Kardeşi eskale olmayan paralel adımda ve `decision` yazılmamış adımda davranış değişmez. AC-30 eki; DL-5.
  - **Görev başına iptal eden tüketiciler (r4 ölçümü, F-2).** TimeEntry, Tasks ve yetim taraması açık görevleri listeleyip her birine
    ayrı `CancelWorkflowTaskCommand` gönderir (§19.2 r4). Bu kuralla ilk komut örneği ve kardeşleri kapatır; sonraki komut kapalı görevi
    bulur ve 409 `WORKFLOW_TASK_INVALID_STATE` alır (`:674-677`; kardeş satırının anahtarı `{anahtar}:closed:{görevId}`, tüketicinin
    anahtarıyla eşleşmez). Tüketici geri çekmeyi başarısız sayar, oysa örnek kapanmıştır (çıkarım). **r5:** aynı döngü Tasks incelemesinde
    de vardır (`TaskReviewService.cs:424-445`, inceleme F-1). Bu şablonlarda paralel ve rol adımı yasaklandığı için (X-2; aşağıda "Tek
    görev şablon kümesi", AC-53) bu yol FU05'le birlikte oluşmaz; kalıcı çözüm Ali'nin sonraki işidir (§20).
  - **Tek iptal gönderen tüketiciler (r6 ölçümü, F-2).** CRM ve Inventory açık görevlerden yalnız birini seçip tek iptal gönderir
    (`WorkflowApprovalCore.cs:221-230`, Inventory `WorkflowHandlers.cs:122-136`). Bu kuralla tek iptal örneği ve kardeşleri kapatır;
    eskale kardeşte sonuç 409'dur (r6b, DD-8; bu şablonlarda `decision` yasak olduğundan kardeş oluşmaz). Asıl kırılma iptal değil, onaylayanın tek kişi diye okunmasıdır (Revizyon 6); bu şablonlar
    da yasağa girdi (aşağıda tablo, AC-53).
- **Delege.** Paralel görev, aynı `StepRunId`'de görevi olan kişiye (aday ya da karar veren) devredilemez. Yanıt 409
  `WORKFLOW_STEP_DUPLICATE_APPROVER` (ad CT önerisi); hiçbir şey yazılmaz.
- **Başlatma yanıtı ve ilk görev.** Paralel ilk adımda `InitialApprovalTaskId` kanonik sıradaki ilk adayın görevidir;
  `InitialAssignmentSnapshotId` onun anlık görüntüsüdür; `StartTransitionLogId` sıra 1'deki `Start` satırıdır.
  - Genel başlatma yanıtı (`ToStartResponse`, `StartWorkflowInstanceHandler.cs:791-810`), güvenilir başlatma yanıtı ve sonuç sorgusu
    (`GetTrustedWorkflowStartResultHandler.cs:67-91`) biçim değiştirmez; bu görevi döner.
  - Tekrar ve kurtarma, v2 örneğinde ilk görevi `GetFirstByInstanceIdAsync` ile değil `InitialApprovalTaskId` ile okur
    (`StartWorkflowInstanceHandler.cs:386`, `:572`, `:739`); "ilk" sırası paralel adımda belirsizdir. v1 yolu aynen kalır.
- **Güvenilir iptal ve preflight** (`TrustedWorkflowCancellationCoordinator.cs:31-360`, `GetTrustedWorkflowCancellationPreflightHandler`).
  İstek bugünkü gibi tek `ApprovalTaskId`, `ExpectedApprovalTaskVersion` ve `ExpectedWorkflowInstanceVersion` taşır; istek ve yanıt
  biçimi değişmez.
  - **v1 örnek** (sürümün `DefinitionSchemaLevel` değeri boş): bugünkü kurallar aynen kalır (`:41-59`, `:115-121`). Bilinen görev
    karara bağlanmışsa preflight 404, iptal 409 (CT kararı r3: §2.3 kural 1; v1 örnek paralel adım taşımaz).
  - **v2 örnek: örnek düzeyinde çözüm (BB-3, sahip kararı; T-17 kapandı).** İptal, tüketicinin bildiği görevden bağımsız olarak örneği
    ve bütün açık görevleri kapatır. Koordinatör örneğin sürümünü (`TemplateVersionId`) okuyarak v1 / v2 ayrımını yapar. Kabul
    koşulları (preflight ve iptal aynı):
    - grafik tam eşleşir (`IsExactGraph`, `:319-332`): bilinen görev bu örneğe aittir. Bilinen görevin durumu **koşul değildir**; açık,
      `Approved` ya da adımı bitirmeyen retle `Rejected` olabilir;
    - örnek `Active`'tir (bugünkü kural; `Escalated`, `Pending` ve terminal örnek reddedilir);
    - örneğin en az bir açık görevi vardır ve açık görevlerin hiçbiri eskale olmamıştır. Bugünkü "eskale olmuş görev iptal edilmez"
      kuralı (`:52-54`) örneğin açık görevlerine taşınır;
    - iptalde ayrıca `ExpectedWorkflowInstanceVersion` örnek sürümüne, `ExpectedApprovalTaskVersion` bilinen görevin sürümüne eşittir.
      Bu bugünkü iyimser kilittir; karara bağlanmış görevin sürümü sabit kalır ve tüketici değeri preflight'tan alır.
    - Koşul karşılanmazsa bugünkü yanıtlar döner: preflight 404, iptal 409.
  - **Preflight yanıtı.** Alanlar bugünkü gibi bilinen görevin değerlerini taşır; görev durumu alanı karara bağlanmış görevde
    `Approved` ya da `Rejected` olabilir (BB-3; **değerin anlamı değişti**: bugün bu yanıtta görev her zaman açıktır).
    - MDM ölçümü (r4, origin/main `e4b57133f`): istemci preflight yanıtında görev kimliğinin istekteki kimliğe eşit olmasını
      (`PlatformProductIdentityWorkflowClient.cs:356`), örneğin `Active` olmasını (`:362`) ve görev durumunun yalnız `WaitingApproval` /
      `WaitingEvidence` olmasını (`:363`) ister. Tutmayan 200 yanıtı sözleşme ihlali sayılır (`:252-253`, `:412-413`). İşlemci bunu
      yeniden denenmez bir ret olarak okur ve geri çekmeyi "motor reddetti, onay kalır" diye kapatır
      (`ItemActivationWorkflowProcessor.cs:272-279`, `:931-940`, `:1060-1061`). Sonuç (çıkarım): BB-3'ün açtığı "karara bağlanmış görevle
      iptal" MDM'de kullanılamaz; örnek açık kalır. Bugünkü 404 ile aynı son, farklı hata kodu.
  - **Kapanış görevi (CT kararı r3).** Bilinen görev açıksa kapanış görevi odur (bugünkü yol). Değilse örneğin açık görevlerinden görev
    kimliğinin ordinal sırasında ilkidir. Tek işlemde:
    - öteki açık görevler `Cancelled` / `WORKFLOW_STEP_CLOSED` olur; satırları önce yazılır (§8.6.7);
    - kapanış görevi istek sahibinin aktörü ve gerekçesiyle `Cancelled` olur; örnek `Cancelled` olur;
    - istek sahibinin `Cancel` satırı (anahtar, `Comment`, parmak izi `EvidenceRef`) kapanış görevine yazılır ve **son** satırdır.
    - Böylece K-6'nın "kapatan satırın görevi `Cancelled`" kuralı (kanıt `:341-347`) ve iptal kanıtının "görev `Cancelled`, satır bu
      görevde" kuralı (`:279-291`) değişmeden tutar.
  - **Tekrar (CT kararı r3).** v2 örnekte tekrar araması görev kimliğiyle değil örnek düzeyinde yapılır: örneğin günlüğünde
    `Action = Cancel` ve `IdempotencyKey` = istek anahtarı olan satır. Kardeş satırlarının anahtarı `{anahtar}:closed:{görevId}`
    biçimindedir; çakışmaz. Okuma, kanıt handler'ının kullandığı `ListByInstanceIdAsync`'tir; yeni depo yöntemi ve indeks yok. Parmak
    izi karşılaştırması (`:288`) değişmez. Bugünkü `FindByIdempotencyAsync(request.ApprovalTaskId, …)` (`:105-109`, `:217-221`,
    `:237-241`) v1 yolunda kalır.
  - **İptal kanıtı (BB-3; CC-1 ile aynen teyit).** `TrustedWorkflowCancellationEvidence.ApprovalTaskId` ve görev sürümü kapanış
    görevininkidir. Bilinen görev açıksa bugünkü gibi aynıdır; karara bağlanmışsa farklıdır. Biçim değişmez, **değerin anlamı değişir**:
    v2 örnekte iptal kanıtındaki görev kimliği, tüketicinin bildiği (istekte gönderdiği) görevden farklı olabilir; görev sürümü de o
    başka görevin sürümüdür. Tüketicinin bu farkı işlemesi kendi paketidir (§20; MDM için ileride MDM'de ayrı iş, X-1).
    - MDM ölçümü (r4): istemci iptal kanıtında görev kimliği eşitliğini (`PlatformProductIdentityWorkflowClient.cs:368`), görev durumunun
      `Cancelled` olmasını (`:382`) ve görev sürümünün istekteki beklenen sürümden büyük olmasını (`:385`) ister. İşlemci, kayıtlı geri
      çekme kanıtını görev kimliğini kendi kaydından alarak yeniden kurar (`ItemActivationWorkflowProcessor.cs:1098`) ve
      `TaskStatus == "Cancelled"` arar (`:1109`); tutmazsa karantina `ITEM_ACTIVATION_WITHDRAWAL_EVIDENCE_INVALID` (`:333-335`). Depo da
      aynı eşitliği arar (`ItemWorkflowOperationRepository.cs:444`). Farklı kapanış görevli bir kanıt MDM'de sözleşme ihlalidir ve
      işlemci onu "reddedilmiş geri çekme" yoluna sokar (`:311-318`), oysa Platform'da örnek kapanmıştır. Bugünkü MDM akışında bu yola
      ulaşılması beklenmez: MDM yalnız preflight'ta açık gördüğü görevle iptal gönderir; görev arada karara bağlanırsa görev sürümü
      değiştiği için iptal 409 alır (çıkarım; yarış ölçülmedi).
- **Tüketici bağı kapısı (CC-1, sahip kararı; X-1, Ali; DL-5).** Çok görevli v2 tanım, ilgili tüketici paketi `ApprovalTaskId` /
  `TaskStatus` bağını gevşetmeden o tüketicinin şablonuna bağlanamaz. **r5 (X-1, T-18 kapandı):** FU05'te çok görevli v2 tanım **MDM'nin
  hiçbir iş akışı şablonuna** bağlanamaz; gevşetme ileride MDM'de ayrı iştir.
  - **Çok görevli v2 tanım** (CT kararı r4): bir örnekte birden çok `ApprovalTask` açabilen v2 sürüm, yani en az bir adımında `decision`
    yazılı ya da birden çok adımı olan sürüm. Gerekçe: iki durumda da terminal kanıtın görevi başlatmanın döndürdüğü görevden farklı
    olabilir (§8.6.6) ve BB-3 iptali başka bir görevle kapanabilir.
  - **MDM'nin şablonları (ölçüm r5, §19.2 r5).** MDM iki yolla başlatır:
    - **Güvenilir uç** (`PlatformProductIdentityWorkflowClient.cs:16-20`): GP kimlik, GP düzeltme, GP emeklilik talebi, GSKU kimlik /
      düzeltme / emeklilik talebi, LSKU kimlik / emeklilik talebi, kalem etkinleştirme. Şablon kodları MDM yapılandırmasındadır
      (`Diten.MdmService.Api/appsettings.Development.json:21-57`; seçenek sınıfları §19.2 r5). Platform'da her biri bir güvenilir bağ
      girişiyle başlatılabilir: `TrustedWorkflowStartAuthorization.Entries`; giriş `ClientId`, `ServiceName`, `Audience`, `ObjectType` ve
      `TemplateId` **ya da** `TemplateCode` taşır (ikisinden tam olarak biri, `ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs:82`;
      `TrustedWorkflowStartAuthorizationOptions.cs:11-19`); güvenilir başlatma tam eşleşme ister (`:32-41`); doğrulayıcı yalnız
      `ServiceName = Diten.MDM` kabul eder (`:79`). Sonuç: bugün **her güvenilir bağ bir MDM bağıdır**; bağ listesi MDM'nin güvenilir
      şablonlarının Platform'daki tam listesidir. Geliştirme yapılandırmasında yedi giriş var (Platform `appsettings.Development.json:228-277`);
      `appsettings.json`'da bölüm yok; ortam yapılandırmaları ölçülmedi.
    - **Gateway üzerinden genel başlatma** (CT kararı r5; X-1'in ölçümle kapsamı; Ali'ye bilgi): rakip ürün önerisi onayı, şablon kodu
      MDM yapılandırmasından, varsayılan `MDM-COMP-PROPOSAL` (`WorkflowApprovalCore.cs:30`, `ConfigurationMdmApprovalSettings.cs:12-15`);
      nesne türü `mdm.competitor-proposal` (`WorkflowApprovalCore.cs:41-42`); başlatma `POST api/v1/workflow/instances`
      (`GatewayWorkflowClient.cs:80`). Bu yol güvenilir bağ taşımaz; kapı onu tek görev şablon kümesiyle yakalar (aşağıda).
  - **Güvenilir bağ zorlaması (r4 CT önerisi; r5'te X-1 ve F-2 ile kesinleşti).** Bağ girişine eklemeli `MultiTaskEvidenceReady`
    (varsayılan `false`). FU05'te hiçbir giriş `true` yazılmaz (X-1). Girişi `true` yapmak, MDM'deki ayrı işin bağı gevşettiğinin beyanıdır
    ve o işle birlikte yapılır.
    - **Arayüz (F-2; CT kararı r5: varsayılan arayüz yöntemi; ayrı arayüz seçilmedi, çünkü yeni kayıt gerekirdi ve kaydı kopyalayan
      testler — `PlatformContainerValidationTests.cs:132-133`, `:784-785`, `DependencyInjectionSmokeTests.cs:40-41` — değişirdi).**
      `ITrustedWorkflowStartAuthorizationPolicy`'ye **tek** gövdeli üye eklenir (ad CT önerisi; r6, F-1: r5'teki ikinci üye
      `IsMultiTaskEvidenceReady` düştü, gerekçe aşağıda "Güvenilir başlatmada"):
      - `bool HasUnreadyMultiTaskBinding(Guid templateId, string templateCode) => true;` — **şablon düzeyi; yayında ve güvenilir
        başlatmada.** `true` = en az bir giriş bu şablona bağlı (`entry.TemplateId == templateId` ya da `entry.TemplateCode` ordinal
        `== templateCode`) ve o girişte `MultiTaskEvidenceReady == false`. `ClientId`, `ServiceName`, `Audience` ve `ObjectType` bakılmaz:
        hangi istemci bağlı olursa olsun şablon bağlıdır.
      - Varsayılan gövde fail-closed'dır: yöntemi geçersiz kılmayan uygulamada her şablon "hazır olmayan bağa sahip" sayılır.
        `ConfiguredTrustedWorkflowStartAuthorizationPolicy` onu geçersiz kılar. Mevcut sahteler (`TrustedWorkflowStartAuthorizationTests.cs:107`
        `FixedPolicy`, `:112` `CapturingPolicy`) değişmeden derlenir (AC-52, AC-54).
    - **Yayında:** v2 sürüm çok görevliyse ve `HasUnreadyMultiTaskBinding(şablon.Id, şablon.TemplateCode)` `true` ise 400
      `WORKFLOW_DEFINITION_CONSUMER_BINDING_CONFLICT` (ad CT önerisi); yanıtta kaynak `trusted-binding`; sürüm satırı yazılmaz. Yayın
      işleyicisi politikayı sona eklenen isteğe bağlı kurucu parametresiyle alır (`PublishWorkflowDefinitionHandler.cs:31-43` bugün
      isteğe bağlı parametrelerle biter; doğrudan kuran üç test — `WorkflowSlaEscalationTests.D2Fix4.cs`, `.D2Fix5.cs`,
      `WorkflowStartRecoveryMongoTests.cs` — değişmeden derlenir). Parametre `null` ise çok görevli v2 yayını aynı 400'ü alır
      (fail-closed; CT kararı r5).
    - **Güvenilir başlatmada (r6, F-1; CT kararı r6).** `IWorkflowInstanceStartCoordinator` (`IWorkflowInstanceStartCoordinator.cs:5-12`)
      ve `StartTrustedWorkflowInstanceHandler` (`StartTrustedWorkflowInstanceHandler.cs:14-47`) değişmez.
      - `WorkflowInstanceStartCoordinator` politikayı kurucusunun sonuna eklenen isteğe bağlı parametreyle alır
        (`ITrustedWorkflowStartAuthorizationPolicy? trustedStartPolicy = null`; ad CT önerisi). Kurucu bugün de isteğe bağlı parametrelerle
        biter (`WorkflowInstanceStartCoordinator.cs:35-45`); kayıt `DependencyInjection.cs:387-388` değişmez; API sunucusunda kapsayıcı
        politikayı verir (`Program.cs:233`; öteki sunucular ölçülmedi, politika yoksa `null` = fail-closed); doğrudan kuran testler (`TrustedWorkflowCancellationMongoTests.cs:251`,
        `TrustedWorkflowTerminalDecisionEvidenceMongoTests.cs:306`) değişmeden derlenir. Desen yayın işleyicisininkiyle aynıdır.
      - Koordinatör, çözdüğü şablon ve etkin sürümle (`:85`, `:100`) şunu sorar: etkin sürüm v2 ve çok görevliyse ve (politika `null`
        **ya da** `HasUnreadyMultiTaskBinding(template.Id, template.TemplateCode)` `true`) ise 409 aynı kod; §8.5.1 adım 1'den hemen
        sonra, rezervasyondan önce; hiçbir şey yazılmaz; aynı anahtarın tekrarı aynı 409. Gerekçe: bağ girişi yayından sonra eklenmiş
        olabilir; yayın denetimi tek başına yetmez.
      - Neden şablon düzeyi (ölçüm): koordinatör `ServiceName` ve `Audience`'ı almaz (`IWorkflowInstanceStartCoordinator.cs:7-12`); işleyici
        bunları yalnız `IsAuthorized`'a verir (`StartTrustedWorkflowInstanceHandler.cs:27-33`). `IsAuthorized` ile aynı tam eşleşmeyi isteyen
        r5 yöntemi (`IsMultiTaskEvidenceReady`) koordinatörden çağrılamaz; arayüzü değiştirmek de inceleme F-1'in kırdığı sahteleri
        bozar. Bu yüzden yöntem düştü.
      - Sonuç: bir şablona bağlı bütün girişler hazır olmadıkça o şablon çok görevli v2 sürümle güvenilir başlatılamaz (yayınla aynı
        kural). Aynı şablona bağlı iki girişten biri hazır, biri değilse hazır girişin istemcisi de 409 alır (daha dar, fail-closed; FU05'te
        hiçbir giriş hazır değil). AC-52 (j).
  - **Tek görev şablon kümesi (r5, CT kararı; X-1 genel yolu ve X-2; r6, CT kararı: CRM ve Inventory).** Genel başlatmayla çalışan tüketicilerin şablonları güvenilir bağ
    taşımaz; kapı bunları Platform'daki tek bir kümeyle tanır (yeni `WorkflowSingleTaskConsumerTemplates`, §5). Küme iki kural taşır:

    | Tüketici | Şablon kodu (yayında ve başlatmada) | Nesne türü (yalnız başlatmada) | Yasak (v2 sürümde) | Karar |
    |---|---|---|---|---|
    | TimeEntry onayı | `TimeEntryModels.ApprovalTemplateCode` = `timesheet-approval` (`TimeEntryModels.cs:147`) | `timesheet-week` (`:144`) | en az bir `decision` adımı ya da en az bir `role:` belirteci | X-2 |
    | Tasks onayı | `TaskApprovalOptions.TemplateCode` canlı okunur, varsayılan `task-approval` (`TaskApprovalService.cs:135`) | `task` (`:143`) | aynı | X-2 |
    | Tasks incelemesi | `TaskReviewOptions.TemplateCode` canlı okunur, varsayılan `task-review` (`TaskReviewService.cs:142`) | `task-review` (`:178`) | aynı | X-2'nin kapsam genişletmesi (CT kararı r5; Ali'ye bilgi) |
    | MDM genel başlatma | kod sabiti `MDM-COMP-PROPOSAL` + Platform yapılandırması `Workflow:SingleTaskConsumers:MdmTemplateCodes` (ad CT önerisi; yalnız ekler, sabiti çıkaramaz) | `mdm.` öneki (ordinal) | çok görevli v2 (yukarıdaki tanım) | X-1 (genel yol: CT kararı r5; Ali'ye bilgi) |
    | CRM onay akışları (r6) | kod sabitleri `CRM-OBJ-RESP`, `CRM-VISIT-EVIDENCE-EXC`, `COM-PRICING-PUBLISH`, `COM-PREORDER-APPROVAL`, `CLAIM-CORE-MLR`; ordinal kod önekleri `CLAIM-LOCAL-MLR-`, `KP-MLR-`, `KP-REG-` (ülke biçimli kodlar); + Platform yapılandırması `Workflow:SingleTaskConsumers:CrmTemplateCodes` (ad CT önerisi; yalnız ekler) — kaynaklar aşağıdaki CRM alt tablosu | `crm.` ve `commercial.` önekleri (ordinal) | yalnız en az bir `decision` adımı; `role:` serbest (r6b) | CT kararı (r6); yasak kapsamı DD-3 (r6b, sahip); Ali'ye ve CRM sahibine bilgi |
    | Inventory karantina onayı (r6) | kod sabiti `INV-QUARANTINE-RELEASE` (`QuarantineContract.cs:17`, `QuarantineWorkflowPort.cs:83`) + Platform yapılandırması `Workflow:SingleTaskConsumers:InventoryTemplateCodes` (ad CT önerisi; yalnız ekler) | `quarantine.decision` (`QuarantineWorkflowPort.cs:88`; tam eşitlik) | yalnız en az bir `decision` adımı; `role:` serbest (r6b) | CT kararı (r6); yasak kapsamı DD-3 (r6b, sahip); Ali'ye ve Inventory sahibine bilgi |

    - **CRM alt tablosu (r6 ölçümü, origin/main `e4b57133f`).** Hepsi `GatewayClaimWorkflowClient.StartAsync` → `POST /api/v1/workflow/instances`
      (`GatewayClaimWorkflowClient.cs:52-80`, kullanıcının belirteci; `templateId` hep `null`, kodla başlatır `:56-57`).

      | Akış | Şablon kodu (varsayılan; CRM yapılandırma anahtarı) | Nesne türü | Başlatma |
      |---|---|---|---|
      | İtiraz yanıtı | `CRM-OBJ-RESP` (`WorkflowApprovalCore.cs:31`; `Crm:ObjectionResponses:Workflow:TemplateCode`) | `crm.objection-response` (`:39-40`) | `WorkflowApprovalCore.cs:168-170` (`ObjectionResponseHandlers.cs:577`) |
      | Ziyaret kanıtı istisnası | `CRM-VISIT-EVIDENCE-EXC` (`:32`; `Crm:VisitEvidenceExceptions:Workflow:TemplateCode`) | `crm.visit-evidence-exception` (`:42-44`) | aynı (`VisitEvidenceExceptions.cs:447`) |
      | Fiyat listesi yayını | `COM-PRICING-PUBLISH` (`PricingApproval.cs:28`; `Commercial:Pricing:Workflow:TemplateCode`, `PriceListFileParser.cs:177`) | `commercial.price-list` (`PricingApproval.cs:34-35`) | aynı (`PriceListCommandHandlers.cs:383`) |
      | Fiyat kuralı | `COM-PRICING-PUBLISH` (aynı) | `commercial.pricing-rule` (`:37-38`) | aynı (`PricingRuleHandlers.cs:350`) |
      | Ön sipariş onayı | `COM-PREORDER-APPROVAL` (`PreOrderPorts.cs:94`; `Commercial:PreOrders:Workflow:TemplateCode`) | `commercial.pre-order` (`:96`) | `PreOrderApprovalService.cs:77-83` (çalışma zamanı adayları: temsilcinin yöneticileri) |
      | Claim (çekirdek) | `CLAIM-CORE-MLR` (`ClaimReviewCore.cs:70`; `Crm:Claims:Workflow:CoreTemplateCode`) | `crm.claim` (`:17`) | `ClaimReviewHandlers.cs:130-141` |
      | Claim (yerel) | `CLAIM-LOCAL-MLR-{ülke}` (`ClaimReviewCore.cs:71`; `Crm:Claims:Workflow:LocalTemplateCodeFormat`) | `crm.claim` | aynı |
      | Claim ülke sürümü | `CLAIM-LOCAL-MLR-{ülke}` (aynı) | `crm.claim-country-version` (`ClaimReviewCore.cs:18`) | `ClaimReviewHandlers.cs:271-279` |
      | Bilgi yolu revizyonu | `KP-MLR-{ülke}` (`KnowledgePathReviewCore.cs:57`; `Crm:KnowledgePaths:Workflow:TemplateCodeFormat`) | `crm.knowledge-path-revision` (`:19`) | `KnowledgePathReviewHandlers.cs:138-142` |
      | Güvenlilik metni / ülke yasal profili | `KP-REG-{ülke}` (`RegulatoryTextCore.cs:46`; `Crm:RegulatoryTexts:Workflow:TemplateCodeFormat`) | `crm.safety-text`, `crm.country-legal-profile` (`:59-65`) | `RegulatoryTextLifecycle.cs:196-214` |

    - **CRM ve Inventory'nin tek görev varsayımı (r6 ölçümü; inceleme F-2).** Revizyon 6 notunda satırlarıyla: tek açık görevi seçip tek
      iptal; ilk açık görevle karar ve tur başına tek karar kaydı (CRM); onaylayanın son `ActionedBy` / son karar satırından okunması ve
      CRM'in görevler ayrılığı, Inventory'nin dört göz ve imza okumasının yalnız o kişiye uygulanması. Aynı varsayım → kümeye girdi (CT
      kararı r6). Kalıcı çözüm (çok görevli örneğe tolerans) tüketici sahiplerinin işidir (§20).
    - **Kod önekleri ve yapılandırma (CT kararı r6).** CRM'in üç kodu ülke biçimlidir (`{0}` = ülke kodu); Platform bunları biçimin `{0}`'dan
      önceki kısmıyla ordinal önek olarak tanır. Önek, aynı önekle başlayan başka bir şablonu da yakalar (fail-closed, kabul edildi).
      CRM / Inventory kodu ya da biçimi kendi yapılandırmasında değiştirirse yayın denetimi yeni kodu ancak Platform listesine eklenince
      yakalar; genel başlatma denetimi nesne türüyle yine yakalar (409).
    - **Yasak neden yalnız `decision` (r6b, DD-3 sahip kararı; r6'daki `role:` yasağı kalktı, inceleme `8064291e` F-1).** `decision`
      adımı aday başına görev açar ve yukarıdaki varsayımları doğrudan bozar. `role:` belirteci yalnız `decision` yazılmamış adımda
      kullanılabilir (BB-1, §8.4); böyle bir adım tek görev açar ve ilk yanıtlayan rol üyesi karar verir. Ölçülen varsayımlar bu adımda
      tutar: tek açık görev seçilip tek iptal gönderilir (CRM `WorkflowApprovalCore.cs:221-230`, Inventory `WorkflowHandlers.cs:122-136`),
      karar ilk açık görevle verilir (`WorkflowApprovalCore.cs:299-313`), onaylayan son `ActionedBy`'dır ve tek görevde tek kişidir
      (`:651-655`). Yasak U-2'nin rol onaycısını bu tüketiciler için sahipleri sorulmadan kapatıyordu; X-2 yalnız TimeEntry / Tasks
      içindi. TimeEntry / Tasks satırlarında `role:` yasağı sürer (X-2); MDM satırı değişmez (X-1). AC-53 (k), S-53j.
      Tek görevli çok adımlı v2 sürüm (yasak dışı) bugünkü çok adımlı v1 tanımla aynı risktir: CRM'in görevler ayrılığı yalnız son
      onaylayanı denetler (çıkarım; FU05 değiştirmez, §19.4).

    - **Tasks iş talebi dışarıda (CT kararı r5; Ali'ye bilgi).** `task-upward-request` (nesne türü `task-request`) ölçüldü: geri çekme ya da
      iptal yolu yok (`TaskUpwardRequestService.cs:90-144` yalnız başlatır; bağ yalnız `CreateTaskItemHandler.cs:500`'de yazılır, okuyan
      yalnız eşleyici `TaskItemMapper.cs:130`); yetim taraması bu türü taramaz (`SweepWorkflowOrphansHandler.cs:52-53`); tek görev okuması
      yok. X-2'nin iki riski burada oluşmaz; Ali isterse kümeye bir satırla girer.
    - **Seçenekler canlı okunur:** Tasks şablon kodu yapılandırmayla değişirse küme yeni kodu kullanır; eski kod kümeden düşer. Tasks ve
      TimeEntry dosyaları değişmez; Workflow servisi yalnız sabitleri ve seçenek türlerini okur (§6).
    - **Yayında:** şablonun `TemplateCode`'u kümedeyse ve v2 sürüm o satırın yasağını çiğniyorsa 400
      `WORKFLOW_DEFINITION_CONSUMER_BINDING_CONFLICT`; yanıtta kaynak `single-task-consumer`; sürüm satırı yazılmaz. v1 sürümler ve yasağı
      çiğnemeyen v2 sürümler 200 (bugünkü kullanım etkilenmez: bu modüller kendi şablonlarını `SchemaVersion: "1.0"` ile yayımlar,
      `TimesheetApprovalService.cs:366`, `TaskApprovalService.cs:536`, `TaskReviewService.cs:534`; r6: Inventory kendi şablonunu
      `workflow_schema_v1` ile yayımlar, `QuarantineWorkflowPort.cs:86`, `WorkflowHandlers.cs:238-239`; CRM şablonlarının hangi şema
      metniyle kurulduğu ölçülmedi, §19.3).
    - **Genel başlatmada:** şablon kodu kümedeyse **ya da** istek nesne türü bir satırın nesne türüne uyuyorsa ve etkin sürüm o satırın
      yasağını çiğniyorsa 409 aynı kod; doğrulayıcıdan sonra, anahtar tekrarı ve claim işleminden önce; hiçbir şey yazılmaz. Gerekçe:
      tüketicinin kod yapılandırması yayından sonra başka bir şablona çevrilebilir; nesne türü denetimi bu kaymayı da yakalar.
    - **Dilimler:** `role:` yasağı DL-3'te (role: o dilimde kabul edilmeye başlar, §8.1.2), `decision` ve çok görevli yasağı DL-5'te gelir;
      öncesinde bu alanlar zaten 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID` alır.
  - **Denetlenmeyenler.** v1 sürümler ve tek adımlı, `decision` yazılmamış v2 sürümler MDM kapısında denetlenmez (bugünkü davranış). v1 çok
    adımlı tanımın MDM'de karantinaya düşmesi bugünkü bir risktir (`ItemActivationWorkflowProcessor.cs:747`); FU05 onu değiştirmez (§2.3
    kural 1).
  - **Dilim penceresi (CT kararı r5).** DL-1…DL-4 sırasında çok adımlı v2 tanım bir MDM şablonuna yayımlanabilir. X-1 bununla çelişmez:
    FU05'in getirdiği yeni çok görevlilik (`decision`, aynı anda birden çok açık görev) DL-5'te gelir ve kapı onunla aynı değişiklikte
    gelir; çok adımlı v2 tanımın riski bugünkü çok adımlı v1 tanımla aynıdır (yukarıda). Onaylayan bunu DL-1'e çekmek isterse kapının
    yalnız "çok adımlı" kısmı DL-1'e taşınır.
  - Kanıt: AC-52 (sabotajlar S-52a…S-52j) ve AC-53 (S-53a…S-53i); arayüz şartı AC-54 (S-54a…S-54e).

#### 8.6.6 Güvenilir terminal kanıtı: kurallar (F-1)

`GetTrustedWorkflowTerminalDecisionEvidenceHandler` bugün tek görevli bir zincir varsayar. Dosyanın kendi yorumu (`:108-116`), bazı
tüketicilerin "inconsistent" yanıtında kaydı serbest bıraktığını söyler. Paralel bir örneğe haksız yere "inconsistent" denirse onaylanmamış
bir iş serbest kalabilir. Paralel yazımlar bu yüzden aşağıdaki kurallarla okunur.

**Kanıttaki görev kimliği (r4, CC-1).** Terminal kanıtın `ApprovalTaskId`'si terminal satırın görevidir: aday başına görevli adımda
kotayı dolduran onayın ya da imkânsızlığı doğuran retin görevi, çok adımlı tanımda son adımın görevi. Bu görev başlatmanın döndürdüğü
`InitialApprovalTaskId`'den farklı olabilir; biçim değişmez, değerin anlamı tüketicinin bildiği görevden kopar. Ölçüm: MDM terminal
kanıtta görev kimliğinin başlatma görevine eşit olmasını ister; değilse kaydı karantinaya alır
(`ItemActivationWorkflowProcessor.cs:747`, `:759` `ITEM_ACTIVATION_WORKFLOW_EVIDENCE_CONFLICT`; aynı desen §19.2 r4'teki öteki MDM
işlemcilerinde). Bu yüzden çok görevli v2 tanım MDM şablonuna bağlanamaz (§8.6.5 tüketici bağı kapısı).

**`StepRunId` taşımayan görevler için bütün kurallar bugünkü haliyle kalır** (v1 ve tek görevli adım; mevcut kanıt testleri değişmeden
yeşil kalır).

- **K-1 — terminal satır son (`:133-135`): değişmez.** Yazıcı bunu garanti eder: örneği bitiren her işlemde karar satırı günlüğün son
  satırıdır (§8.6.7).
- **K-2 — önceki karar satırları (`:136-137`).** Bugünkü kural: terminal satırdan önceki her karar satırı `Approve`'dur ve
  `IsCoherentPriorApproval` koşulunu sağlar. Yeni kural: önceki karar satırı şu ikisinden biridir.
  - (a) **Tutarlı önceki onay.** `IsCoherentPriorApproval` (`:350-364`) koşulunu sağlar. `ToStatus` bugün yalnız `Active` olabilir
    (`:364`); `StepRunId`'li görevde `Active` ya da `Escalated` olabilir. Eskale bir kardeş açıkken adımı bitirmeyen onay `Escalated`
    yazar (§8.6.4).
  - (b) **Adımı bitirmeyen ret.** Bu bir `Reject` satırıdır ve şunları sağlar: görevi `StepRunId` taşır; görev `Rejected`'dir;
    `CompletedAt` doludur; `ActionedBy` = `ActorId`; `ActionReasonCode` = `ReasonCode`; `ToState` = `Rejected`; `ToStatus` `Active` ya
    da `Escalated`'dir.
- **K-3 — terminal görev ve örnek (`:142-161`).** Bugünkü alan denetimleri değişmez: Approve için kotayı dolduran onayın görevi
  `Approved`'dir; Reject için imkânsızlığı doğuran retin görevi `Rejected`'dir.
  - **Kota sayımı (CT kararı r3, F-1).** Terminal satırın görevi `StepRunId` taşıyorsa o koşunun (aynı `StepRunId`) bütün görevleri
    okunur ve şunlar sağlanır; biri tutmazsa "inconsistent":
    - koşunun her görevi aynı `StepDecisionMode` ve aynı `StepQuorum`'u taşır; `Any` için q = 1; `All` için q = m (koşunun görev
      sayısı); `Quorum` için 2 ≤ q ≤ m;
    - A = `Approved`, R = `Rejected`, C = `Cancelled` ve `ActionReasonCode = WORKFLOW_STEP_CLOSED` olan görev sayısıdır;
      A + R + C = m (koşuda başka durumda görev yoktur);
    - **Completed:** A = q. Kota dolduğu anda adım kapandığı için A q'yu aşamaz; A > q, kota dolduktan sonra yazılmış bir onaydır.
    - **Rejected:** A + C = q − 1. İmkânsızlık, A + O < q olduğu ilk anda doğar: son retten önce A + C + 1 ≥ q, sonra A + C < q'dur.
  - Örneğin önceki her aday başına görevli koşusu (adımı ilerlemiş koşu) için de aynı mod / q tutarlılığı, A + R + C = m ve A = q aranır.
  - Örnekler: `quorum: 2`, 3 aday, onay–ret–onay → A = 2, R = 1, C = 0 (Completed); `all`, 3 aday, tek ret → A = 0, C = 2, q − 1 = 2
    (Rejected); açık `any`, 3 ret → A = 0, C = 0, q − 1 = 0 (Rejected).
  - `StepRunId` taşımayan terminal görevde bugünkü kural aynen kalır (sayım yok).
- **K-4 — yeni kural.** Terminal örnekte, terminal satırın görevi `StepRunId` taşıyorsa uygulanır:
  - Açık görev yoktur.
  - Terminal adım koşusunun her görevi `Approved`, `Rejected` ya da `Cancelled`'dır (`ActionReasonCode` = `WORKFLOW_STEP_CLOSED`).
  - Her `Cancelled` kardeşin `Cancel` satırı vardır ve terminal satırdan önce gelir.
  - Kardeş satırı §8.6.7'deki alanları taşır (CT kararı r3, F-12): `ReasonCode = WORKFLOW_STEP_CLOSED`; `ToState = Cancelled`;
    `FromStatus` ile `ToStatus` eşit ve terminal olmayan örnek durumu; `ActorId` ile `ActorRef` eşit ve görevin `ActionedBy` değerine
    eşit; görevin `ActionReasonCode = WORKFLOW_STEP_CLOSED` ve `CompletedAt` dolu.
  - (CT kararı r4, F-3) Kardeş satırının `FromState`'i karar verilebilir bir görev durumudur: `WaitingApproval`, `WaitingEvidence` ya
    da `Escalated` (`IsDecidable`, `WorkflowTaskTransitionSupport.cs:894-895`). Başka değer (`Approved`, `Rejected`, `Cancelled`,
    `TimedOut`) "inconsistent" verir.
  - Bu kuralın ihlali "inconsistent" yanıtını verir.
- **K-5 — açık örnek (`:271-284`).**
  - `StepRunId`'siz görevde bugünkü kural geçerlidir: `tasks.Count(IsOpenTask) == 1`.
  - `StepRunId`'li görevde: en az bir açık görev vardır; bütün açık görevler aynı `StepRunId`'yi taşır; bu koşunun görevleri örneğin
    `CurrentStage` / `CurrentStep` değeriyle aynı adımdadır.
  - `decisionLogs` K-2'deki (a) ya da (b) türündendir. Bugünkü "yalnız `Approve`" kuralı (`:271-272`) (b) türüyle genişler.
  - Bir kez yeniden okuma kuralı (`:117-122`) değişmez.
- **K-6 — `Cancelled` / `TimedOut` örnek (`:311-347`).**
  - Kapatan satır kuralı (`:341-347`) **değişmez**: `MaxBy(SequenceNo)` satırı `Cancel` / `Timeout`'tur, görevi `Cancelled` /
    `TimedOut`'tur, `ToStatus` örnek durumudur. Kardeş satırları önce yazıldığı için bu kural tutar.
  - Görev durum kümesi (`:335-337`) `StepRunId`'li görevlerde `Rejected` durumunu da kabul eder (adımı bitirmeyen ret, K-2 b).
  - `Approved` sayısı Approve satırı sayısına eşittir (bugünkü `:334`). `StepRunId`'li `Rejected` sayısı K-2 (b) satırı sayısına
    eşittir.
  - `decisionLogs` K-2'deki (a) ya da (b) türündendir. Açık görev yoktur (bugünkü kural).
  - **Kota sayımı (CT kararı r3, F-1).** Kapatan satırın görevi `StepRunId` taşıyorsa o koşuda K-3'teki mod / q tutarlılığı aranır ve
    C′ = kapatan işlemde kapanan görevler (kapatan görev, `Cancelled` ya da `TimedOut`, ve `WORKFLOW_STEP_CLOSED` gerekçeli kardeşler)
    olmak üzere: A + R + C′ = m, A < q (kota dolsaydı adım ilerlerdi) ve A + C′ ≥ q (imkânsızlık doğsaydı adım reddedilirdi). Önceki
    koşular için A = q. Kardeş satırları K-4'teki alanları taşır.

#### 8.6.7 Aynı işlemde satır sırası (F-1, F-10)

Bir Platform işleminde birden çok günlük satırı yazılıyorsa sıra numaraları ardışıktır ve satırlar şu sırayla yazılır:

1. **Kardeş kapanış satırları.** Görev başına bir satır yazılır; sıra, görev kimliğinin ordinal sırasıdır. Alanlar (CT kararı r3,
   F-12; genel kural "State = görev, Status = örnek", `WorkflowTaskTransitionSupport.cs:834-837`):
   - `Action = Cancel`; `ApprovalTaskId` = kapanan kardeş görev; `ReasonCode = WORKFLOW_STEP_CLOSED`.
   - `FromState` = kardeşin önceki görev durumu: `WaitingApproval`, `WaitingEvidence` ya da `Escalated` (r4, F-3: eskale görev de
     açıktır, `IsDecidable`, `WorkflowTaskTransitionSupport.cs:894-895`; AC-45 böyle bir kardeş üretir); `ToState = Cancelled`.
   - `FromStatus` = `ToStatus` = örneğin işlem başındaki durumu (`Active` ya da `Escalated`). Örnek durumunu yalnız karar satırı
     değiştirir; böylece kardeş satırı hiçbir zaman terminal örnek durumu taşımaz ve K-6'nın `MaxBy` kapatan satırı sanılmaz.
   - `ActorId` = `ActorRef` = kararı veren kişi (zaman aşımında `SystemActor`, güvenilir iptalde istek sahibi). Kapanan görevde
     `ActionedBy` aynı değer, `ActionReasonCode = WORKFLOW_STEP_CLOSED`, `CompletedAt` = işlem zamanı.
   - `IdempotencyKey` = `{anahtar}:closed:{görevId}`; `{anahtar}` karar satırının anahtarıdır (zaman aşımında tarama anahtarı,
     `RunWorkflowEscalationsHandler.cs:578-584`). `Comment` = `step_closed:{tetikleyenGörevId}`; `EvidenceRef` boş; `CorrelationId` ve
     `CreatedAt` karar satırıyla aynı.
   - Ölçüm: bugünkü güvenilir iptal satırı alanları ters kullanır (`FromState` / `ToState` örnek, `FromStatus` / `ToStatus` görev;
     `TrustedWorkflowCancellationCoordinator.cs:173-176`). O satır değişmez; iki `To` değeri de `Cancelled` olduğu için K-6 tutar.
     Güvenilir iptalin yazdığı kardeş satırları yukarıdaki genel kuralı izler.
2. **Atlama satırları.** Eylem `StepSkipped`, tanım sırasıyla. `ApprovalTaskId` kararı tetikleyen görevdir. `IdempotencyKey` =
   `{anahtar}:skip:{aşama}/{adım}`. Bu biçim `ux_workflow_transition_logs_task_action_idempotency_active` ile çakışmaz.
3. **Karar satırı.** `Approve`, `Reject`, `Cancel` ya da `Timeout`.
4. **Sonraki adımın görev satırları.** Bugünkü `Start` + `next_step:` satırıdır (`WorkflowTaskTransitionSupport.cs:305-321`). Sonraki
   adım paralelse görev başına bir satır, görev sırasıyla yazılır.

Örneği bitiren işlemde 4. grup yoktur ve karar satırı son satırdır (K-1). Başlatmadaki sıra §8.5.1'dedir. Sıra numarası işlem içinde
okunur (§8.6.3). Bugünkü tek görevli yolda 1. ve 2. grup boştur; yol aynı satırları aynı sırayla yazmaya devam eder.

**Geçmiş sırası (CT kararı r3, F-12).** Sıra her işlemde aynıdır; ara adımda da değişmez (kardeş → atlama → karar → sonraki). Gerekçe:
tek yazıcı yolu olur ve terminal işlemde K-1 için ayrı dal gerekmez. Sonuç: geçmişte (`GET instances/{id}/history`, `SequenceNo` sırası,
`GetWorkflowInstanceHistoryHandler.cs:63`) kardeş kapanış ve atlama satırları tetikleyen karardan önce görünür. Aynı işlemin satırları
aynı `CreatedAt` değerini taşır (`:116`). Motor satırlarında (`StepSkipped` ve `WORKFLOW_STEP_CLOSED` gerekçeli `Cancel`) geçmiş
`Comment` döndürmez; `Start` satırıyla aynı kural (`:114`).

#### 8.6.8 Görev Merkezi ve geçiş kapısı

- **Görev Merkezi.** Her aday yalnız kendi görevini görür. Kapanan kardeş listeden düşer. Sayaç ve liste aynı kuraldan beslenir; D-29
  benzeri bir tutarsızlık olmamalıdır.
- **Geçiş kapısı.** Kapı (`EvaluateWorkflowTransitionGateHandler.cs:40-42`) PR #49'un dosyasıdır ve dokunulmaz. Örnek `Active` /
  `Escalated` olduğu sürece sonuç "blocked"dur; gerekçe kodu ilk açık görevden gelir.

### 8.7 Kiracı, port, rota

- Her okuma / yazma `TenantScopedEntity` depoları üzerinden `ITenantContext` ile sınırlıdır; başka kiracının görev / örnek kimliği 404
  (`NotFoundNonLeakage`), kiracı istekten alınmaz. `LineManagerResolver` başka kiracıda kimse döndürmez (`:42-49`); Auth çağrıları
  ortam kiracısıyla yapılır (`AuthServiceApprovalRoleDirectory.cs:33`, `:73`).
- Platform 5057; Web Gateway 5000 üzerinden. Soft delete: bu FU silme yolu eklemez.

## 9. Layout & Shell Contract

- `shell: none` — DL-1…DL-5 arka uçtur; Razor dosyası yoktur.
- DL-6 (isteğe bağlı, ayrı onay): mevcut tasarım ekranı `frontend/Diten.Web/Views/Platform/Workflow/Designer.cshtml`; ölçüm:
  `Layout = "_LayoutTenantShell"` (`Designer.cshtml:7`; `VisualDesigner.cshtml:7`, `Index.cshtml:8` de aynı). DL-6'da dokunulan her
  `Views/Platform/Workflow/*.cshtml` dosyasında `Layout = "_LayoutTenantShell"` AÇIKÇA yazılı kalır (AC-38). `_ViewStart.cshtml`
  değişmez.

## 10. Backend File Convention

Ebeveyn §6 aynen (Golden Reference eylem tabanlı biçim; `Handlers/CommandHandlers/` ve `Handlers/QueryHandlers/` ayrı; handler ve
validator adlarında `Command` / `Query` eki yok; tek dosyada tek public tür; `Response<T>`). Yeni komut / sorgu / handler yok. Yeni
yardımcılar `Features/Workflow/Services/` altında, `internal sealed`. Yeni enum `Domain/Enums/Workflow/` altında tek dosya.

## 11. Frontend File Contract

DL-1…DL-5: frontend dosyası yok. DL-6 (isteğe bağlı): yalnız mevcut dosyalar (`Designer.cshtml`, `designer-page.js`, `WorkflowIndex`
resx); yeni sayfa, DataTable ya da partial yok → `golden_reference: none`, `data_mode` uygulanmaz.

## 12. Validation Rules

| Alan | Zorunlu | Kural | Hata |
|---|---|---|---|
| `SchemaVersion` (yayın) | Evet | bugünkü kural (boş değil, ≤ 32); v2 için tam metin (§8.1) | 400 |
| Tanım v2 alanları | — | §8.1 kapalı küme; tür `approval`; `assignment.mode` `candidate_principals`; önekler | 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID` + JSON yolu |
| `manager:requester:{n}` | — | n tam sayı, 1…3 (T-3 önerisi; X-3 ile onaylandı) | 400 |
| `role:{kod}` | — | boş değil, Auth'ta çözülür; `decision` ile aynı adımda değil (BB-1); Auth'a ulaşılamazsa 503 (X-3, `TryResolveAsync`; r6: Auth'tan 2xx + geçerli gövde gelmeyen her durum, §8.4) | 400 / 503 `WORKFLOW_ROLE_DIRECTORY_UNAVAILABLE` |
| `decision.mode` / `decision.quorum` | — | `all`, `any` ya da `quorum`; `quorum` için 2 ≤ n ≤ 32 (CT önerisi üst sınır) | 400 |
| `when` | — | §8.5 biçimi; `op` listesi; `in` için 1…32 değer; `amount` için `currency` zorunlu | 400 |
| `context.amount.value` | koşul okuyorsa | ondalık metin, ≤ 18 basamak / 4 ondalık | 400 `WORKFLOW_CONTEXT_INVALID` |
| `context.amount.currency` | tutar varsa | ISO 4217, 3 büyük harf; koşulla aynı | 400 `WORKFLOW_CONTEXT_CURRENCY_MISMATCH` |
| `context.attributes` | Hayır | ≤ 32 anahtar, anahtar deseni, metin ≤ 256 | 400 |
| `context` (tamamı) | Hayır | ≤ 8 KB kanonik | 400 |
| v2 adım aday listesi | Evet (v2) | en az bir belirteç; `decision` ile `role:` birlikte değil (BB-1) | 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID` |
| `sla.escalationPrincipalIds` (v2) | — | yalnız `user:` / `position:` (F-5) | 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID` |
| `decision.quorum` (statik) | — | adımın bütün belirteçleri `user:` ise n ≤ tekil kullanıcı sayısı (F-15); öteki belirteçlerde çalışma zamanında 409 | 400 / 409 |
| `when` + genel başlatma | — | etkin v2 sürümünde `when` varsa genel başlatma reddedilir (AA-14) | 400 `WORKFLOW_CONDITION_REQUIRES_TRUSTED_START` |
| `context` (genel başlatma) | — | dolu gelirse reddedilir; yokluk ya da `null` kabul (CC-3; r3, F-8) | 400 `WORKFLOW_CONTEXT_REQUIRES_TRUSTED_START` |
| çok görevli v2 sürüm × güvenilir şablon bağı | — | şablon `MultiTaskEvidenceReady = false` olan bir bağ girişine bağlıysa çok görevli v2 sürüm (en az bir `decision` adımı ya da birden çok adım) yayımlanamaz ve güvenilir başlatmada kullanılamaz (r4, CC-1; r5, X-1: FU05'te hiçbir giriş hazır değil; r6, F-1: başlatmada da şablon düzeyi, koordinatörde politika yoksa ret; §8.6.5) | yayında 400 / güvenilir başlatmada 409 `WORKFLOW_DEFINITION_CONSUMER_BINDING_CONFLICT` |
| v2 sürüm × tek görev şablon kümesi (r5; r6) | — | TimeEntry onay, Tasks onay, Tasks inceleme şablonunda `decision` adımı ya da `role:` belirteci yok (X-2); r6: CRM onay akışlarının ve Inventory karantina onayının şablonlarında `decision` adımı yok (CT kararı r6; r6b, DD-3: `role:` serbest, AC-53 (k)); MDM genel başlatmalı şablonda çok görevli v2 yok (X-1); şablon kodu ya da (başlatmada) nesne türü kümedeyse (§8.6.5) | yayında 400 / genel başlatmada 409 `WORKFLOW_DEFINITION_CONSUMER_BINDING_CONFLICT` |
| `context` biçimi (güvenilir ayrıştırıcı) | — | kapalı iç içe biçim, değer türü, ham ≤ 8 KB (r3, F-5) | 400 `WORKFLOW_TRUSTED_START_INVALID` |
| `when` × bağlam (güvenilir başlatma) | — | bütün adımlarda: alan var, para birimi aynı, tür uyar; `when` varken bağlam var (r3, F-2) | 400 `WORKFLOW_CONTEXT_INVALID` / `WORKFLOW_CONTEXT_CURRENCY_MISMATCH` |
| aday başına görevli adımda m | — | ≤ 32 (r3, F-6) | başlatmada 400 / ara adımda 409 `WORKFLOW_STEP_TOO_MANY_CANDIDATES`; yalnız `user:` adımda yayında 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID` |
| kök `schemaVersion` (yayın) | v2'de evet | istekteki `SchemaVersion` ile ordinal eşit; v1 istekte kök `workflow_schema_v2` değil (r3, F-10) | 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID` |
| teslim edilmemiş dilimin alanı (v2) | — | §8.1.2 dilim kümesi (r3, F-4) | 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID` |

İlişkili kontroller: koşulun okuduğu her alan güvenilir başlatmada bağlamda olmalı ve türü uymalı (AA-14; r3 F-2: bütün adımlar
başlatmada denetlenir). Güvenilir başlatmada v1 tanımla gelen `context` kabul edilir, saklanır ve parmak izine girer ama yönlendirmeyi
etkilemez (CT önerisi; reddetme seçeneği T-6). Genel başlatmada `context` hiçbir tanımla kabul edilmez (CC-3).

## 13. Failure Path to Verify

- **Tanınmayan alan / tür / önek (v2 yayını):** 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID`, yanıtta JSON yolu; sürüm satırı yok.
- **v1 yayını tanınmayan alanla:** 200, bugünkü gibi (geri uyum).
- **Yöneticisi olmayan başlatan (kök boş):** 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`; örnek, görev, günlük yok.
- **Org şemasında döngü:** döngüde ya da ilk 32 üst koltuk boşsa durur, 409; sonsuz döngü yok.
- **Rolden çıkarılan onaycı:** 403 `WORKFLOW_ACTOR_DENIED`; görev açık kalır.
- **Auth erişilemez (karar anı):** 403, hiçbir şey yazılmaz. (Yayında: 503, sürüm yok — X-3, `TryResolveAsync`; adım açılırken: 409.)
- **Başlatan rol üyesi onaylıyor:** 409 `SOD_VIOLATION`.
- **Para birimi uyuşmazlığı:** 400 `WORKFLOW_CONTEXT_CURRENCY_MISMATCH`; hiçbir şey yazılmaz.
- **Hiçbir adım uygulanmıyor:** 409 `WORKFLOW_NO_APPLICABLE_STEP`.
- **Aynı anahtar, farklı bağlam (güvenilir başlatma):** 409 `WORKFLOW_START_IDEMPOTENCY_CONFLICT`; ikinci örnek yok (r3, F-7). Genel
  başlatmada anahtar tekrarı bugünkü gibi 409 `WORKFLOW_INSTANCE_START_CONFLICT`.
- **Eşzamanlılık (quorum):** iki eşzamanlı onay → ikisi sayılır, adım bir kez ilerler; yeniden deneme bitince 409
  `WORKFLOW_TRANSITION_CONFLICT`, sessiz üzerine yazma yok.
- **Kapanmış kardeş görevde karar:** 409 `WORKFLOW_TASK_INVALID_STATE` (bugünkü kapalı görev kuralı).
- **Başka kiracının görev / örnek kimliği:** 404, üst veri sızmaz.
- **Yetkisiz aktör (izin yok):** 403 (`[HasPermission]`, değişmez).
- **Genel başlatma + `when` içeren tanım (AA-14):** 400 `WORKFLOW_CONDITION_REQUIRES_TRUSTED_START`; örnek, görev, günlük yok.
- **Hiçbir adım uygulanmıyor (güvenilir başlatma):** 409 rezervasyondan önce; tekrar aynı 409 (§8.5.1).
- **Paralel yarışı kaybeden:** yeniden deneme; 503 ya da 500 yok; 3 denemeden sonra 409 `WORKFLOW_TRANSITION_CONFLICT` (§8.6.3).
- **Guid olmayan aktör rol adımında (F-14):** Auth'a sorulmadan 403.
- **Rol silinip aynı adla yeniden oluşturuldu (F-14):** anlık görüntüdeki `RoleId` eskir, herkes 403 alır; SLA / zaman aşımı ya da
  iptal + yeniden başlatma (açık kabul).
- **Quorum için yeterli kişi yok (F-15):** yalnız `user:` belirteçli adımda yayında 400; öteki adımlarda her başlatmada 409, güvenilir
  tüketicide kalıcı (açık kabul; çare yeni sürüm).
- **Paralel adımda zaman aşımı:** örnek `TimedOut` olur, açık kardeşler kapanır (BB-2, §8.6.4).
- **Eskalasyon adayı kardeş görevin sahibi (F-8):** o kişi çıkarılır; kimse kalmazsa görev park edilir, eskalasyon yazılmaz.
- **Paralel görev aynı adımdaki görev sahibine delege ediliyor:** 409 `WORKFLOW_STEP_DUPLICATE_APPROVER`.
- **Güvenilir iptal, bilinen görev karara bağlanmış:** v2 örnekte preflight 200, iptal 200; örnek ve bütün açık görevler kapanır (BB-3,
  §8.6.5). v1 örnekte bugünkü gibi preflight 404, iptal 409.
- **Güvenilir iptal, açık görevlerden biri eskale olmuş:** preflight 404, iptal 409.
- **Genel başlatmada `context` (F-8):** 400 `WORKFLOW_CONTEXT_REQUIRES_TRUSTED_START`; okuma ve yazma yok.
- **Güvenilir başlatmada bozuk `context` biçimi (F-5):** 400 `WORKFLOW_TRUSTED_START_INVALID` (ayrıştırıcı); içerik ihlali 400
  `WORKFLOW_CONTEXT_INVALID`; ikisinde de hiçbir şey yazılmaz.
- **Sonraki bir adımın `when`'i bağlamda olmayan alanı okuyor (F-2):** başlatma 400 `WORKFLOW_CONTEXT_INVALID`, rezervasyondan önce.
- **Ara adımda koşul değerlendirilemiyor (F-2):** onay 409 `WORKFLOW_CONDITION_EVALUATION_FAILED`; hiçbir şey yazılmaz; görev açık.
- **Aday başına görevli adımda 32'den fazla aday (F-6):** başlatmada 400, ara adımda onay 409 `WORKFLOW_STEP_TOO_MANY_CANDIDATES`.
- **Henüz teslim edilmemiş dilimin alanıyla v2 yayını (F-4):** 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID`; sürüm yok.
- **Kök `schemaVersion` ile istek `SchemaVersion` farklı (F-10):** 400; sürüm yok.
- **Tutarsız paralel kanıt (F-1, F-9):** kota dolmadan Completed, açık görevli Completed, kota hâlâ mümkünken Rejected, kota dolmuşken
  kararsız kapanış → 409 `WORKFLOW_TERMINAL_EVIDENCE_INCONSISTENT`.
- **Çok görevli v2 sürüm MDM şablonuna yayımlanıyor (r4, CC-1):** 400 `WORKFLOW_DEFINITION_CONSUMER_BINDING_CONFLICT`; sürüm yok. Bağ
  girişi yayından sonra eklendiyse güvenilir başlatma 409 aynı kod, rezervasyondan önce; örnek yok.
- **Kardeş satırının `FromState`'i karar verilebilir durum değil (r4, F-3):** kanıt 409 `WORKFLOW_TERMINAL_EVIDENCE_INCONSISTENT`.
- **Genel iptal, eskale kardeş (r4; r6b, DD-8 — T-21 kapandı):** `allowEscalated = false` iken aynı `StepRunId`'de açık bir kardeş
  `WasEscalated` ise 409 `WORKFLOW_TASK_INVALID_STATE`; görev, kardeş, örnek ve geçiş günlüğü yazılmaz. `allowEscalated = true` (sahip
  modülün geri çekmesi) bütün kardeşleri kapatır. AC-30 eki.
- **Çok görevli v2 sürüm MDM'nin genel başlatmalı şablonuna (r5, X-1):** yayın 400 `WORKFLOW_DEFINITION_CONSUMER_BINDING_CONFLICT`;
  `mdm.` önekli nesne türüyle genel başlatma, etkin sürüm çok görevliyse 409 aynı kod, claim'den önce; örnek yok.
- **TimeEntry / Tasks onay / Tasks inceleme şablonuna `decision` ya da `role:` içeren v2 sürüm (r5, X-2):** yayın 400 aynı kod; bu
  şablonla ya da bu nesne türüyle genel başlatma, etkin sürüm yasağı çiğniyorsa 409, hiçbir şey yazılmaz; modülün geri çekme döngüsüne
  hiç ulaşılmaz.
- **Tasks şablon kodu yapılandırmayla başka şablona çevrildi (r5):** küme yeni kodu canlı okur; nesne türü denetimi eski yayınları da
  yakalar (409).
- **`manager:requester:2`, çözücü yöntemi geçersiz kılmamış (r5, X-3):** varsayılan gövde `Nobody` → 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`
  (fail-closed).
- **Çok seviyeli döngü (`:n`, r5):** n. seviye koltuğu önceki bir seviyenin koltuğuna eşit → 409.
- **Koordinatör politikasız kuruldu (r6, F-1):** çok görevli v2 sürümle güvenilir başlatma 409
  `WORKFLOW_DEFINITION_CONSUMER_BINDING_CONFLICT`, rezervasyondan önce; v1 başlatma bugünkü gibi.
- **Aynı şablona iki bağ girişi, biri hazır (r6, F-1):** hazır girişin istemcisi de 409 alır (şablon düzeyi, fail-closed).
- **CRM / Inventory şablonuna `decision` içeren v2 sürüm (r6, F-2; r6b, DD-3: `role:` içeren, `decision`'sız sürüm 200, AC-53 (k)):**
  yayın 400 aynı kod; `crm.` / `commercial.` önekli ya
  da `quarantine.decision` nesne türüyle genel başlatma, etkin sürüm yasağı çiğniyorsa 409, claim'den önce; hiçbir şey yazılmaz. CRM
  bunu kullanıcıya 400 `workflow_request_rejected` (ön siparişte 503), Inventory 400 `WorkflowRejected` olarak gösterir (§19.2 r6).
- **Rol dizini: boş `InternalApiKey` ya da boş kiracı, Auth 401 / 403, öteki 2xx dışı yanıt, 2xx bozuk gövde (r6, F-3):** yayında 503
  `WORKFLOW_ROLE_DIRECTORY_UNAVAILABLE`, sürüm yok (400 `WORKFLOW_DEFINITION_ROLE_UNKNOWN` değil); adım açılışında 409
  `WORKFLOW_NO_ELIGIBLE_APPROVER`.

## 14. Authorization Convention

- Policy: mevcut `WorkflowDefinitionsController` `[Authorize]` + eylem başına `[HasPermission]` (ebeveyn §8). Güvenilir başlatma mevcut
  iç politika (`TrustedWorkflowStartAuthorizationOptions`).
- Yeni izin anahtarı **yok**. Kullanılanlar (PKS-001, değişmez): `platform.workflow.definitions.publish`,
  `platform.workflow.instances.start`, `platform.workflow.instances.view`, `platform.workflow.tasks.approve`, `.reject`, `.delegate`,
  `.request-info`, `.cancel`, `platform.workflow.escalations.run`.
- Aktör: `tenant_user` (çalışma anahtarları kiracı API izinleri, ebeveyn WP-0023-FX notu), güvenilir servis istemcisi (iç uç).
- İzin karar yetkisi vermez: izin "bu eylemi deneyebilir" der; "bu görevde karar verebilir" anlık görüntü (kullanıcı / koltuk /
  yönetici) ya da canlı rol üyeliğiyle verilir (§8.4).

## 15. Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz**. Yeni uç yok; değişen yalnız mevcut uçların gövdesi (eklemeli alan) ve davranışı. Güvenilir
başlatma iç ucu Gateway'den geçmez (ölçüm: `api/internal/v1/...` rotası; Gateway kaydı ölçülmedi, değişmediği için gerekmez). DL-6 yeni
bir arama ucu isterse (ör. rol listesi) ayrı integration-agent görevi olur; CT önerisi: istemez (rol kodu serbest metin, yayında
doğrulanır).

## 16. Acceptance Criteria

Ortak kurallar:

- Her AC gerçek handler ve gerçek depo yoluyla ölçülür. Sahte depo kanıt değildir. Eşzamanlılık ve işlem AC'leri gerçek Mongo replika
  kümesinde koşar.
- Her zorunlu AC'de bir **Sabotaj** ya da **Ölçüm** satırı vardır (r2, F-11).
  - Sabotaj, kuralı bozan tek bir geçici değişikliktir. Test kırmızıya dönmezse AC geçmemiştir.
  - Ölçüm, sabotajın anlamsız olduğu yerde ölçülen değeri ve yöntemi yazar.
- Sabotajlar üretim kodunda yapılır ve geri alınır. Tüketilen dosyalara (`LineManagerResolver.cs`,
  `AuthServiceApprovalRoleDirectory.cs`) yapılan sabotaj da geçicidir; kalıcı değişiklik değildir.

**DL-1 — şema v2 + bağlam**

- [ ] AC-1 (zorunlu) — v1 değişmeden çalışır.
  - Mevcut Workflow testleri değiştirilmeden yeşil kalır.
  - `SchemaVersion = "1.0"` ve `workflow_schema_v1` ile yayımlanan tanım (tanınmayan alan dahil) 200 alır. Başlatma, onay, ret ve
    sonraki adım bugünkü sonucu verir.
  - Ekler (F-5):
    - (a) v1 tanım, adımda aday yok, istekte aday `role:ops` → anlık görüntü bugünkü gibi çıplak `role:ops` metnini taşır ve hiçbir rol
      sorgusu yapılmaz (sahte Auth işleyicisi çağrı sayısı 0).
    - (b) v1 tanımın eskalasyon kuralında aday `manager:requester` → bugünkü gibi metin olarak kalır, yönetici zinciri çözülmez.
    - (c) v2 tanımla başlatmada istekteki `candidatePrincipalIds` görev adaylarını değiştirmez.
  - Sabotaj **S-1:** v2 katı doğrulayıcıyı v1 yayınına da uygula → v1 tanınmayan alan testi kırmızı.
  - Sabotaj **S-1b:** çözücüde önek yorumunu dil parametresinden bağımsız yap → (a) ve (b) kırmızı.
- [ ] AC-2 (zorunlu) — v2 tanımda aşağıdakilerin her biri 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID` alır; yanıtta JSON yolu bulunur ve
  sürüm satırı yazılmaz:
  - kökte, aşamada, adımda, `assignment`, `requirements`, `sla`, `decision` ve `when` içinde tanınmayan alan;
  - `approval` dışında bir `type`; bilinmeyen önek; çıplak kimlik;
  - adayı boş adım;
  - `sla.escalationPrincipalIds` içinde `role:` / `manager:` (F-5);
  - yalnız `user:` belirteçli adımda n'nin tekil kullanıcı sayısından büyük olması (F-15);
  - (r3, F-10) kökte `schemaVersion` yok ya da istekteki `SchemaVersion`'dan farklı; v1 istekte kök `workflow_schema_v2` (v1 istekte
    kökte başka değer 200 kalır).
  - Sabotaj **S-2:** yayın doğrulamasını kapat → şema testi kırmızı.
  - Sabotaj **S-2b:** kök `schemaVersion` eşitlik denetimini kaldır → eşitsizlik testleri 200 ile kırmızı.
- [ ] AC-3 (zorunlu) — Çalışma zamanı v2'yi yalnız `DefinitionSchemaLevel = 2`'den tanır. `SchemaVersion` metni v2 metnine eşit ama
  işaretsiz (eski) bir sürüm v1 gibi yürür.
  - Sabotaj **S-3:** çalışma zamanında metne göre karar ver → test kırmızı.
- [ ] AC-4 (zorunlu; r3 F-8; sahip kararı CC-3) — Güvenilir başlatma `context` alanını kabul eder; genel başlatma etmez.
  - Güvenilir başlatmada §12 içerik ihlalleri 400 `WORKFLOW_CONTEXT_INVALID` alır ve hiçbir şey yazılmaz (örnek / görev / günlük sayısı
    değişmez). Biçim ihlalleri AC-50'dedir.
  - Geçerli bağlam örnekte kanonik biçimde ve özetiyle saklanır.
  - `POST api/v1/workflow/instances` dolu `context` (boş nesne dahil) ile 400 `WORKFLOW_CONTEXT_REQUIRES_TRUSTED_START` alır; v1 ve v2
    tanımda aynı; örnek, görev, günlük ve anahtar kaydı yazılmaz. `context` yok ya da `null` → bugünkü davranış.
  - `GET instances/{id}` bağlam değerini döndürmez; yalnız özet ve anahtar adlarını döndürür (F-16).
  - Sabotaj **S-4:** kanonikleştirmede anahtar sıralamasını kaldır → aynı bağlamın farklı anahtar sırasıyla gelen iki isteği farklı
    özet üretir; test kırmızı.
  - Sabotaj **S-4b:** genel başlatma doğrulayıcısındaki `context` reddini kaldır → genel başlatma testi 200 ile kırmızı.
- [ ] AC-5 (zorunlu) — Bağlamsız başlatmanın iki parmak izi bugünkü değerlerle bayt bayt aynıdır. Sabit beklenen değerli test, genel ve
  güvenilir yol için ayrı ayrı (genel yol hiçbir zaman bağlam taşımaz: CC-3; U-4'ün genel yoldaki parmak izi yarısı daraltıldı).
  - Sabotaj **S-5:** bağlamsız istekte de yeni etiketi kullan → sabit değer testi kırmızı.
- [ ] AC-6 (zorunlu; r3 F-7) — İki yol iki ayrı kodla ölçülür:
  - **Güvenilir yol:** aynı anahtar + aynı bağlam → 200 tekrar (`idempotentReplay = true`), ikinci örnek yok. Aynı anahtar + farklı
    bağlam (tutar, para birimi ya da öznitelik) ya da bağlamlı / bağlamsız fark → 409 `WORKFLOW_START_IDEMPOTENCY_CONFLICT`
    (`WorkflowInstanceStartCoordinator.cs:251-254`), ikinci örnek yok.
  - **Genel yol:** bağlam kabul edilmediği için (AC-4) bağlam farkı ölçülmez. Bugünkü anahtar tekrarı sözleşmesi değişmez: aynı anahtar +
    farklı gövde → 409 `WORKFLOW_INSTANCE_START_CONFLICT` (`StartWorkflowInstanceHandler.cs:760`); mevcut test değiştirilmeden yeşil.
  - Sabotaj **S-6:** bağlamı güvenilir parmak izinden çıkar → güvenilir tekrar testi kırmızı.
- [ ] AC-7 (zorunlu) — Bağlam değişmez.
  - Başlatma dışındaki hiçbir yazma yolu `RoutingContext` / `RoutingContextHash` yazmaz. Mimari testi: alanın atandığı tek yer
    başlatmadır.
  - Onay, ret ve eskalasyon sonrasında değer aynı kalır.
  - Sabotaj **S-7:** onay yolunda bağlama yaz → test kırmızı.
- [ ] AC-8 (zorunlu) — Güvenilir tüketici sözleşmesi eklemelidir: `context` göndermeyen mevcut taşıma isteği aynen bağlanır ve aynı yanıtı
  alır (sözleşme testi). Paralel adım ekleri AC-8b'dedir (DL-5); ayrıştırıcının `context` kuralları AC-50'dedir (r3, F-5).
  - Sabotaj **S-8:** taşıma modelinde `Context`'i zorunlu yap → eski istek testi kırmızı.
- [ ] AC-9 (zorunlu; T-9 kararı "evet" ise) — Yayın merkezi denetime yazar.
  - `workflow.definition.published` olayı `audit_events`'e düşer: TemplateId, VersionNumber, SchemaVersion, tanım özeti; tanım JSON'u
    yok.
  - `PublishWorkflowDefinitionCommand` "Bilinen borç" listesinden çıkar ve defter testi yeşil kalır.
  - T-9 "hayır" ise AC-9 düşmez; bunun yerine "Bilinen borç" satırının kaldığı kanıtlanır.
  - Sabotaj **S-9:** olay yazımını kaldır → denetim testi kırmızı.

- [ ] AC-47 (zorunlu; r3 F-4) — v2 doğrulayıcısı yalnız teslim edilmiş dilimlerin alanlarını kabul eder (§8.1.2).
  - DL-1 kabulünde: `decision`, `when`, `role:x`, `manager:requester` ya da `manager:requester:2` içeren v2 tanımların her biri 400
    `WORKFLOW_DEFINITION_SCHEMA_INVALID` alır; yanıtta JSON yolu bulunur; sürüm satırı yazılmaz.
  - DL-2…DL-5'in her birinin kabulünde iki test: (a) bu dilimin alanı artık kabul edilir ve çalışma zamanında uygulanır (önceki dilimde
    400 alan test girdisi aynen kullanılır, beklenen sonuç bu dilimin değişikliğinde güncellenir); (b) henüz teslim edilmemiş dilimlerin
    alanları hâlâ 400 alır.
  - Test, teslim edilmiş dilim kümesini tek bir tablodan okur; DL-2, DL-3 ve DL-4 hangi sırayla gelirse gelsin aynı test geçerlidir.
  - Sabotaj **S-47:** DL-1'de izinli kümeye `when` ekle (çalışma zamanı yokken) → "teslim edilmemiş alan 400" testi kırmızı.
- [ ] AC-50 (zorunlu; r3 F-5) — Güvenilir ayrıştırıcı (`TrustedWorkflowConsumerRequestParser`) `context`'i iç içe okur.
  - `context` içermeyen bugünkü istek baytları, değişiklikten önceki ayrıştırıcıyla aynı `TrustedWorkflowStartTransportRequest` değerini
    üretir (`Context = null`); sabit girdi, alan alan karşılaştırma. Mevcut `TrustedWorkflowConsumerSecurityTests` değiştirilmeden yeşil.
  - Geçerli `context` ayrıştırılır ve komuta aynen taşınır.
  - Şunların her biri 400 `WORKFLOW_TRUSTED_START_INVALID` alır ve hiçbir şey yazılmaz: `context` nesne değil; `context`'te `amount` /
    `attributes` dışında anahtar; `amount`'ta eksik ya da fazla anahtar; `value` JSON sayısı; öznitelik değeri JSON sayısı, `null`, dizi
    ya da nesne; tekrarlanan anahtar; ham `context` 8193 bayt (8192 bayt kabul edilir).
  - Sabotaj **S-50a:** `StartProperties`'e `context` ekleme → bağlamlı güvenilir başlatma 400 alır; AC-4 güvenilir testi kırmızı.
  - Sabotaj **S-50b:** öznitelik tür denetimini kaldır (JSON sayısı kabul) → tür testi kırmızı.
  - Sabotaj **S-50c:** 8 KB denetimini kaldır → 8193 bayt testi kırmızı.

**DL-2 — `manager:requester[:n]`**

- [ ] AC-10 (zorunlu) — `manager:requester` adımı, başlatanın birincil koltuğunun `ReportsToPositionId` sahiplerine görev açar.
  - Koltuk boşsa bir üst dolu koltuğa gider (`ManagerResolution = ManagerChain`).
  - Başlatan aday listesinde yer almaz.
  - Sabotaj **S-10:** çözümde `ReportsToPositionId` yerine kişinin kendi koltuğunu kullan → test kırmızı.
- [ ] AC-11 (zorunlu) — Doğrudan üst koltuk boş, iki üstteki dolu → onaycı iki üstteki koltuğun sahibidir.
  - Sabotaj **S-11:** boş koltukta yukarı çıkmayı kaldır (ilk seviyede dur) → test kırmızı.
- [ ] AC-12 (zorunlu) — Kökte kimse yoksa (ya da birincil koltuk yoksa) başlatma 409 `WORKFLOW_NO_ELIGIBLE_APPROVER` alır; örnek, görev ve
  günlük yazılmaz.
  - Güvenilir başlatmada 409 **rezervasyondan önce** döner: idempotency anahtarıyla örnek okunduğunda sonuç yoktur (F-10).
  - Aynı durum ara adımda: onay 409 alır, adım ilerlemez.
  - Sabotaj **S-12:** kök-boş denetimini rezervasyondan sonraya taşı → "örnek yok" testi kırmızı.
- [ ] AC-13 (zorunlu) — Org şemasında döngü (A → B → A) varsa çözüm sonlanır ve 409 döner.
  - "İlk 32 üst koltuk boş, 33. dolu" → 409 (döngü yalnız 32 üst koltuğa bakar, `LineManagerResolver.cs:21`, `:66`).
  - Sınır: "31 boş, 32. dolu" → 32. koltuğun sahibi adaydır.
  - Sabotaj **S-13:** ziyaret kontrolünü kaldır → test zaman aşımıyla kırmızı.
  - Sabotaj **S-13b:** `MaxChainDepth`'i 33 yap → "33. dolu" testi kırmızı.
- [ ] AC-14 (zorunlu; F-13; r5: T-3 X-3 ile kapandı, koşulsuz)
  - `manager:requester:2` ikinci dolu seviyeyi, `:3` üçüncüyü verir; aday listesi yalnız o seviyenin sahipleridir. İkinci seviyenin
    yürüyüşü birinci seviyenin koltuğundan başlar (`ResolveFromPositionAsync`, §8.3); arada boş koltuk varsa yukarı çıkar.
  - `:0`, `:4` ve `:x` yayında 400 alır.
  - Herhangi bir seviyede kimse yoksa 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`; n. seviyenin koltuğu önceki bir seviyenin koltuğuna eşitse
    (A → B → A) 409.
  - Sabotaj **S-14:** seviye sayacını bir azalt → test kırmızı.
  - Sabotaj **S-14b:** seviye k'yı koltuktan değil yine kullanıcıdan (`ResolveAsync`) yürüt → `:2` birinci seviyeyi verir; test kırmızı.
  - Sabotaj **S-14c:** çok seviyeli döngü denetimini kaldır → A → B → A testinde `:3` birinci seviyenin yöneticisini verir; kırmızı.
- [ ] AC-15 (zorunlu) — Başlatan kendi zincirinde (kendini raporlayan koltuk) atlanır.
  - Sabotaj **S-15:** başlatan dışlamasını kaldır → SoD testi kırmızı.
- [ ] AC-16 (zorunlu) — Başka kiracının koltuğu ya da kullanıcısı hiçbir zaman aday olmaz (iki kiracılı Mongo testi).
  - Sabotaj **S-16:** `LineManagerResolver`'daki kiracı korumasını (`:42-49`) kaldır → test kırmızı.

**DL-3 — `role:{kod}`**

- [ ] AC-17 (zorunlu) — Yayında:
  - bilinmeyen rol 400 `WORKFLOW_DEFINITION_ROLE_UNKNOWN` alır;
  - Auth erişilemezse (sahte HTTP işleyicisi: taşıma hatası ve 5xx) 503 `WORKFLOW_ROLE_DIRECTORY_UNAVAILABLE` döner, sürüm yazılmaz
    (r5, X-3: T-2 kapandı); Auth 2xx ile rolü bulamazsa 400 `WORKFLOW_DEFINITION_ROLE_UNKNOWN`;
  - `role:` ile `decision` aynı adımda yazılırsa 400 alır (BB-1; ikisinin de teslim edildiği dilimde ölçülür, §8.1.2).
  - Sabotaj **S-17:** yayında rol çözümünü atla → bilinmeyen rol testi kırmızı.
  - (r6, F-3; CT kararı) `AuthServiceApprovalRoleDirectory.TryResolveAsync` yalnız 2xx + geçerli gövdeyi "ulaşıldı" sayar. Aşağıdakilerin
    her biri yayında 503 `WORKFLOW_ROLE_DIRECTORY_UNAVAILABLE` döner, sürüm yazılmaz (400 değil), aynı durum adım açılışında 409
    `WORKFLOW_NO_ELIGIBLE_APPROVER` verir:
    - boş `InternalApiKey` ile kurulan dizin (gerçek `Program` sunucusu, yapılandırma `AuthService:InternalApiKey = ""`) ve boş kiracı
      (birim testi, `ITenantContext.TenantId = Guid.Empty`);
    - sahte HTTP işleyicisinden 401, 403 ve 404;
    - 2xx bozuk gövde: geçersiz JSON, `null` gövde ve aynı ada iki satır (bu sonuncusu yalnız yayında ölçülür; adım açılışındaki
      istisna §8.4);
    - kontrol: 2xx, geçerli gövde, rol listede yok → 400 `WORKFLOW_DEFINITION_ROLE_UNKNOWN` (yukarıdaki satır).
  - Sabotaj **S-17b** (r5): `AuthServiceApprovalRoleDirectory.TryResolveAsync`'te 5xx dalını `DirectoryReachable = true` yap → 503 testi
    400 ile kırmızı.
  - Sabotaj **S-17c** (r6, F-3): erken dönüş dalını (boş anahtar / kiracı) `DirectoryReachable = true` yap → boş anahtar ve boş kiracı
    testleri 400 ile kırmızı.
  - Sabotaj **S-17d** (r6, F-3): 2xx dışı 4xx dalını bugünkü gibi boş sözlük + `true` yap → 401, 403 ve 404 testleri 400 ile kırmızı.
  - Sabotaj **S-17e** (r6, F-3): bozuk gövde dalını (`JsonException`, `null` gövde, `ArgumentException`) `true` + boş sözlük yap → üç
    bozuk gövde testi 400 ile kırmızı.
- [ ] AC-18 (zorunlu) — Rol üyesi (başlatan değil) onaylar → 200, adım ilerler. Üye olmayan → 403 `WORKFLOW_ACTOR_DENIED`, görev açık
  kalır.
  - Sabotaj **S-18:** rol kontrolünü her zaman `true` döndür → üyelik testi kırmızı.
- [ ] AC-19 (zorunlu) — Görev açıldıktan sonra rolden çıkarılan kişi onay, ret, delege ya da bilgi iste denediğinde 403 alır; hiçbir şey
  yazılmaz (karar anında canlı denetim, U-2).
  - Sabotaj **S-19:** rol denetimini yalnız onayda çağır (ret / delege / bilgi iste yolunda atla) → üç eylemin testi kırmızı.
- [ ] AC-20 (zorunlu) — Auth karar anında erişilemezse 403 döner, hiçbir şey yazılmaz (sahte HTTP işleyicisiyle hata).
  - Sabotaj **S-20:** `UserHasRoleAsync` hata dalında (`AuthServiceApprovalRoleDirectory.cs:89-105`) `false` yerine `true` döndür →
    test kırmızı.
- [ ] AC-21 (zorunlu) — Başlatan rol üyesiyse onay 409 `SOD_VIOLATION` alır.
  - Sabotaj **S-21:** rol yolunda SoD kontrolünü atla → test kırmızı.
- [ ] AC-22 (zorunlu) — `tasks/mine` ve Görev Merkezi rol görevini rol sahibine listeler, olmayana listelemez. Listedeki görevin düğmeleri
  karar kuralıyla aynı kaynaktan gelir.
  - Ölçüm: listeleme sırasında sahte Auth işleyicisine çağrı sayısı 0'dır (görev başına çağrı yok, F-7).
  - Sabotaj **S-22:** rol kimliği eşleşmesini kaldır → rol sahibi testi kırmızı.
- [ ] AC-46 (zorunlu, F-7 / F-14) — Yalnız rolden oluşan adım:
  - görev açılır; aday sayısı korumaları reddetmez;
  - anlık görüntüde `CandidatePrincipalIds` boştur, `RoleTokens` doludur, `ResolvedPrincipalId` = `AssigneeRef` = `role:{RoleId}`;
  - aktör kimliği tam olarak `role:{RoleId}` metni olsa bile 403 alır;
  - Guid olmayan aktör Auth'a sorulmadan 403 alır.
  - Karışık adım (kullanıcı + rol): kullanıcı aday listeden karar verir, öteki aktör için rol canlı sorulur.
  - Rol adım açılırken çözülmezse 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`.
  - Sabotaj **S-46:** `DecidingPrincipals` rol görevinde `ResolvedPrincipalId`'ye geri düşsün → `role:` metinli aktör testi kırmızı.

**DL-4 — `when` koşulu**

- [ ] AC-23 (zorunlu) — `when: amount gte 5000 EUR` koşullu Finans adımı, güvenilir başlatmada:
  - 4.999,99 € → adım atlanır; geçmişte `StepSkipped` satırı (`step_skipped:condition:{stage}/{step}`) görünür;
  - 5.000,00 € → Finans adımı açılır.
  - Sabotaj **S-23:** koşulu ters çevir → eşik testi kırmızı.
- [ ] AC-24 (zorunlu) — `gt`, `gte`, `lt`, `lte`, `eq` ve `in` her biri sınırın iki yanında ölçülür. Ondalık karşılaştırma tamdır
  (4999.9999 < 5000); kayan nokta yok.
  - Sabotaj **S-24:** `gte`'yi `gt` olarak uygula → sınır testi kırmızı.
- [ ] AC-25 (zorunlu) — USD bağlamı + EUR koşulu → 400 `WORKFLOW_CONTEXT_CURRENCY_MISMATCH`, hiçbir şey yazılmaz; çeviri yapılmaz.
  - Sabotaj **S-25:** para birimi denetimini kaldır → test kırmızı (örnek yazılır).
- [ ] AC-26 (zorunlu; r3 F-2) — Güvenilir başlatma bütün adımların `when` alanlarını bağlama karşı denetler. Üç adımlı tanımda yalnız
  **üçüncü** adımın `when`'i sorunluyken:
  - okunan alan bağlamda yok → 400 `WORKFLOW_CONTEXT_INVALID`;
  - para birimi farklı → 400 `WORKFLOW_CONTEXT_CURRENCY_MISMATCH`;
  - tür uymuyor (`gte` sayıya çevrilemeyen öznitelik metnini okuyor; metinli `eq` koşulu bool değer okuyor) → 400
    `WORKFLOW_CONTEXT_INVALID`;
  - tanımda `when` var, bağlam yok → 400 `WORKFLOW_CONTEXT_INVALID`;
  - her durumda rezervasyondan önce: örnek belgesi yok; aynı anahtarın tekrarı aynı 400'ü alır.
  - Hiçbir adım uygulanmıyorsa 409 `WORKFLOW_NO_APPLICABLE_STEP`.
  - Sabotaj **S-26:** alan yokken adımı atla (400 yerine) → test kırmızı.
  - Sabotaj **S-49a:** statik denetimi yalnız ilk adıma uygula → üçüncü adım testleri 200 ile kırmızı.
- [ ] AC-27 (zorunlu) — Atlama ve başlatma (F-10):
  - (a) **Ara adımda tek işlem.** Onay, atlama satırları ve sonraki görev tek işlemde yazılır. İşlem ortasında kesinti enjekte edilir:
    ya hepsi yazılır ya hiçbiri. Satır sırası §8.6.7'ye uyar.
  - (b) **Güvenilir başlatmada ilk adım atlanır.** `Start` sıra 1'dir; `StepSkipped` satırları 2'den başlar. İlk görev ilk uygulanabilir
    adımın görevidir; `CurrentStep` o adımdır. Kanıt sorgusu "henüz terminal değil" (tutarlı) döner; sonuç sorgusu ilk görevi döner.
  - (c) **Hiçbir adım uygulanmıyor.** 409 rezervasyondan önce döner; örnek belgesi yoktur; aynı anahtarın tekrarı aynı 409'u alır.
  - (d) **Kurtarma.** `StartLogPersisted` sonrasında kesilen başlatmanın tekrarı aynı kimliklerle tamamlanır; çift satır oluşmaz.
    Kapatılan başlatmanın geri çekme yolu bütün görevleri geri çeker.
  - Sabotaj **S-27a:** atlama satırını işlem dışında ayrı yaz → (a) kesinti testi kırmızı.
  - Sabotaj **S-27b:** koşul değerlendirmesini rezervasyondan sonraya taşı → (c) "örnek yok" testi kırmızı.
- [ ] AC-43 (zorunlu, AA-14 / F-2; r3 F-8) — Genel başlatma + `when` içeren v2 tanım → 400
  `WORKFLOW_CONDITION_REQUIRES_TRUSTED_START`; örnek, görev ve günlük yazılmaz.
  - Bağlam yok: bu kod. Bağlam var (tutar düşük ya da yüksek): doğrulayıcı önce davranır, 400 `WORKFLOW_CONTEXT_REQUIRES_TRUSTED_START`
    (AC-4). Üç durumda da hiçbir şey yazılmaz ve hiçbir adım atlanmaz.
  - Aynı tanım güvenilir başlatmada değerlendirilir.
  - `when` içermeyen v2 tanım genel başlatmada (bağlamsız) çalışır.
  - Sabotaj **S-43:** genel başlatmadaki `when` reddini kaldır → bağlamsız genel başlatma beklenen kodu almaz; test kırmızı.
- [ ] AC-49 (zorunlu; r3 F-2) — Ara adımda koşul değerlendirme hatası fail-closed'dur. Test kurulumu, statik denetimden geçmiş bir
  örneğin `RoutingContext` belgesinden ikinci adımın okuduğu alanı gerçek Mongo'da doğrudan siler (üretim yolu bunu yapamaz, AC-7):
  - birinci adımı tamamlayan onay 409 `WORKFLOW_CONDITION_EVALUATION_FAILED` alır;
  - görev açık kalır; örnek, görev ve günlük sayıları ile örnek sürümü değişmez; ikinci adım ne açılır ne atlanır;
  - aynı örnekte ret bugünkü gibi çalışır (sonraki adımı değerlendirmez).
  - Sabotaj **S-49b:** değerlendirme hatasında adımı atla → test kırmızı (atlama satırı yazılır).
  - Sabotaj **S-49c:** değerlendirme hatasında adımı aç → test kırmızı (sonraki görev yazılır).

**DL-5 — paralel ve n'de m**

- [ ] AC-28 (zorunlu) — `decision.mode: all`, 3 aday → 3 görev açılır (aday başına, ayrı anlık görüntü, aynı `StepRunId`). 3 onaydan önce
  adım ilerlemez; 3. onayla tam bir sonraki görev açılır.
  - Sabotaj **S-28:** kota hesabında `StepQuorum` yerine 1 kullan → ilk onayda ilerler; test kırmızı.
- [ ] AC-29 (zorunlu, F-4) — `quorum: 2`, 3 aday. Gerçek Mongo replika kümesinde eşzamanlılık zorlanır.
  - İki eşzamanlı onay → ikisi de kayıtlı ve ikisi de 200 alır; adım tam bir kez ilerler (tek sonraki görev, tek atama satırı); 3. görev
    `Cancelled` / `WORKFLOW_STEP_CLOSED` olur.
  - Ekler:
    - (a) Kaybeden taraf 503 almaz.
    - (b) Zorlanan sıra numarası çakışması 500 vermez; yeniden denemeyle 200 döner.
    - (c) Üç denemenin üçünde de çakışma enjekte edilirse 409 `WORKFLOW_TRANSITION_CONFLICT` döner ve hiçbir şey yazılmaz.
    - (d) "İşlem kullanılamıyor" + ilerlemiş örnek sürümü yeni denemeye yol açar, 503'e değil.
    - (e) (r3, F-6) `all`, m = 32 aday, 32 eşzamanlı onay: her yanıt 200 ya da 409 `WORKFLOW_TRANSITION_CONFLICT`'tir (409'da hiçbir
      şey yazılmaz); 500 ve 503 yok; kayıtlı onay sayısı 200 sayısına eşit; 409 alanlar aynı anahtarla yeniden gönderilince adım tam bir
      kez ilerler, tek sonraki görev açılır. `quorum: 2`, m = 32, 32 eşzamanlı onay: tam iki onay kaydedilir; öteki istekler 409
      `WORKFLOW_TASK_INVALID_STATE` ya da `WORKFLOW_TRANSITION_CONFLICT` alır; adım bir kez ilerler; 30 kardeş `WORKFLOW_STEP_CLOSED`
      olur.
  - Sabotaj **S-29:** örnek sürüm kontrolünü kaldır → yarış testi kırmızı.
  - Sabotaj **S-29b:** `AfterUnavailableAsync`'in örnek sürümü okumasını kaldır → (d) 503 ile kırmızı.
  - Sabotaj **S-29c:** sıra çift anahtar hatasını yeniden denemek yerine yukarı fırlat → (b) 500 ile kırmızı.
- [ ] AC-30 (zorunlu, AA-15, BB-1) — `all` ve açık `any`:
  - `all`, 3 aday: tek ret → adım ve örnek `Rejected`; açık iki kardeş `Cancelled` / `WORKFLOW_STEP_CLOSED`; her biri için `Cancel`
    satırı ret satırından önce yazılır.
  - Açık `any`, 3 aday: 1. ret → örnek `Active`, iki görev açık; 2. ret → `Active`; 3. ret → `Rejected`.
  - `any`: ret ardından onay → adım ilerler; kalan kardeş kapanır.
  - `decision` yazılmamış adımda tek ret → `Rejected` (bugünkü davranış).
  - (r6b, DD-8 — T-21 kapandı; §8.6.5 "Eskale kardeş") Genel iptal, eskale kardeş: `all`, 3 aday (A, B, C), A'nın görevi eskale değil.
    - B'nin görevi `Status = Escalated`; A'nın görevine genel uçtan iptal (`AllowEscalated` yok) → 409 `WORKFLOW_TASK_INVALID_STATE`;
      A, B, C ve örnek önceki durumda; o örneğe yeni geçiş günlüğü satırı yok (merkezi denetimde yalnız `Failed` sonuçlu satır, AC-41);
      aynı anahtarla tekrar aynı 409.
    - Ayrı koşu: C eskale olduktan sonra delege edilmiş (`Status = WaitingApproval`, `EscalationLevel > 0`), B eskale değil → aynı 409.
    - Aynı durumda sahip modülün süreç içi geri çekmesi (`CancelWorkflowTaskCommand` `AllowEscalated = true`) → örnek `Cancelled`, A
      `Cancelled`, B ve C `Cancelled` / `WORKFLOW_STEP_CLOSED`.
    - Hiçbir kardeş eskale değilken genel iptal → bugünkü gibi örnek ve kardeşler kapanır (§8.6.5 "Genel iptal").
  - Sabotaj **S-30:** kardeş iptalini kaldır → test kırmızı.
  - Sabotaj **S-30b:** `any`'de ilk reti adım reddi say (veto) → test kırmızı.
  - Sabotaj **S-30c** (r6b, DD-8): kardeş sınamasını kaldır (yalnız verilen görevin `WasEscalated`'ı sınanır) → B koşusu 200 ile kırmızı.
  - Sabotaj **S-30d** (r6b, DD-8): kardeş sınamasında `WasEscalated` yerine `Status == Escalated` kullan → C koşusu 200 ile kırmızı.
  - Sabotaj **S-30e** (r6b, DD-8): kardeş sınamasını `allowEscalated`'dan bağımsız yap → geri çekme koşusu 409 ile kırmızı.
- [ ] AC-31 (zorunlu, AA-15) — `quorum: 2`, 3 aday:
  - ret → `Active` (0 + 2 ≥ 2);
  - ikinci ret → `Rejected`, son açık kardeş `Cancelled`;
  - onay–ret–onay → adım ilerler;
  - onay–ret–ret → `Rejected` (1 + 0 < 2).
  - Sabotaj **S-31:** imkânsızlık koşulunu `A + O <= q` yap → onay–ret–onay testi kırmızı.
- [ ] AC-32 (zorunlu) — `decision` yazılmamış adım ve v1 adımı bugünkü gibi tek görev açar (v1 ile aynı sonuç).
  - Sabotaj **S-32:** `decision` yazılmamış adımda da aday başına görev aç → test kırmızı.
- [ ] AC-33 (zorunlu) — Görev Merkezi'nde her aday yalnız kendi paralel görevini görür; kapanan kardeş listeden düşer; sayaç = liste.
  - Sabotaj **S-33:** projeksiyonda kapalı kardeş filtresini kaldır → test kırmızı.
- [ ] AC-34 (zorunlu) — Görev başına SLA:
  - her paralel görev kendi `DueAt`'iyle bir kez eskale olur;
  - kapanmış kardeş hiç eskale olmaz;
  - tarama tekrarında çift eskalasyon olmaz;
  - (d) (r3, F-11) açık paralel görevler varken şablonun yeni sürümü farklı `sla` ile yayımlanır → sonraki tarama eski örneğin görevlerini
    yeni kuralla değerlendirir (bugünkü sürümsüz davranış; sabitlenir);
  - (e) (r3, F-11) yeni sürümde adımın `sla`'sı yok → eski örneğin açık paralel görevleri eskale olmaz.
  - Sabotaj **S-34:** taramanın durum filtresine `Cancelled`'ı ekle (kapalı kardeşi de tara) → test kırmızı.
- [ ] AC-35 (zorunlu) — Uygun aday < kota → 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`. Aynı kişi iki belirteçten gelirse tek görev açılır.
  - Sabotaj **S-35:** tekilleştirmeyi kaldır → test kırmızı.
- [ ] AC-36 (zorunlu) — Paralel görev, aynı adım koşusunda görevi olan kişiye (aday ya da karar veren) devredilemez: 409
  `WORKFLOW_STEP_DUPLICATE_APPROVER`, hiçbir şey yazılmaz.
  - Sabotaj **S-36:** delege kısıtını kaldır → test kırmızı.
- [ ] AC-37 (zorunlu, F-1) — Güvenilir terminal karar kanıtı, paralel adımlı örnekte tutarlı yanıt verir. Hiçbir senaryo
  `WORKFLOW_TERMINAL_EVIDENCE_INCONSISTENT` almaz:
  - **Completed:** `quorum: 2` ile onay–ret–onay → onay kanıtı; terminal satır son.
  - **Rejected:** `all` ile tek ret; `quorum: 2` ile iki ret → ret kanıtı.
  - **Cancelled:** genel iptal ve güvenilir iptal → "karar olmadan kapandı".
  - **TimedOut** → "karar olmadan kapandı".
  - **Açık paralel örnek** (kısmi onay, adımı bitirmeyen ret, eskale kardeş) → "henüz terminal değil".
  - v1 kanıt testleri değişmeden yeşil kalır. Platform tarafındaki Treasury / MDM sözleşme testleri yeşil kalır.
  - Sabotaj **S-37a:** kardeş satırlarını karar satırından sonra yaz → Completed / Rejected / Cancelled / TimedOut kanıt testleri
    inconsistent ile kırmızı.
  - Sabotaj **S-37b:** K-2 (b)'yi kaldır → onay–ret–onay testi kırmızı.
  - Sabotaj **S-37c:** K-5'i `== 1` bırak → açık paralel test kırmızı.
  - (r3, F-9) Ek pozitif senaryolar: eskale kardeş açıkken adımı bitirmeyen onay, sonra Completed (K-2 a `Escalated`); adımı
    bitirmeyen retten sonra genel iptal ve zaman aşımı (K-6 `Rejected` genişlemesi).
  - Sabotaj **S-37d:** K-2 (a)'da `Escalated` kabulünü kaldır → eskale kardeşli Completed ve açık paralel (eskale kardeş) testleri
    inconsistent ile kırmızı.
  - Sabotaj **S-37e:** K-6'da `Rejected` genişlemesini kaldır → adımı bitirmeyen retten sonra iptal / zaman aşımı testleri kırmızı.
  - Sabotaj **S-37f:** K-4'ü kaldır → AC-48 (b) ve (g) tutarlı döner; kırmızı.
  - Sabotaj **S-37g:** K-3 kota sayımını kaldır → AC-48 (a), (c), (d), (f) tutarlı döner; kırmızı.
  - Sabotaj **S-37h:** K-6 kota sayımını kaldır → AC-48 (e) tutarlı döner; kırmızı.
- [ ] AC-48 (zorunlu; r3 F-1 / F-9) — Gerçekten tutarsız paralel örnekte kanıt 409 `WORKFLOW_TERMINAL_EVIDENCE_INCONSISTENT` döner.
  Test kurulumu belgeleri gerçek Mongo'ya doğrudan yazar (sahte depo yok); handler gerçektir:
  - (a) `all`, 3 aday: tek `Approve`, iki kardeş `Cancelled` / `WORKFLOW_STEP_CLOSED`, örnek `Completed` (kota dolmadan Completed);
  - (b) `quorum: 2`, 3 aday: iki `Approve`, örnek `Completed`, üçüncü görev hâlâ `WaitingApproval` (açık görev varken Completed);
  - (c) `quorum: 2`, 3 aday: bir `Approve`, bir `Reject` (terminal), bir kardeş `WORKFLOW_STEP_CLOSED`, örnek `Rejected` (A + C = 2:
    kota hâlâ mümkünken ret);
  - (d) `quorum: 2`, 3 aday: üç `Approve`, örnek `Completed` (A > q);
  - (e) `quorum: 2`, 3 aday: iki `Approve`, üçüncü görev `Cancelled`, örnek `Cancelled` (kota dolmuşken kararsız kapanış);
  - (f) aynı `StepRunId`'de görevlerin `StepQuorum` değerleri farklı;
  - (g) kardeş `Cancel` satırının `ReasonCode`'u `WORKFLOW_STEP_CLOSED` değil ya da `ToStatus`'u terminal örnek durumu (F-12);
  - (h) (r4, F-3) `quorum: 2`, 3 aday, T1 eskale (AC-45 kurulumu), T2 ve T3 onaylar: T1'in kardeş `Cancel` satırı `FromState =
    Escalated` taşır → tutarlı (Completed). Aynı kurulumda kardeş satırının `FromState`'i `Approved` → inconsistent;
  - her senaryonun tek alanı düzeltilmiş tutarlı eşi tutarlı yanıt alır; v1 kanıt testleri değişmeden yeşil kalır.
  - Sabotajlar: S-37f, S-37g, S-37h (AC-37).
  - Sabotaj **S-48h** (r4, F-3): K-4'ün `FromState` kümesinden `Escalated`'ı çıkar → (h) tutarlı senaryosu inconsistent ile kırmızı.
- [ ] AC-8b (zorunlu, F-6; r3 BB-3) — Paralel ilk adımlı güvenilir başlatma ve örnek düzeyi güvenilir iptal:
  - Yanıt biçimi aynıdır. `ApprovalTaskId` = `InitialApprovalTaskId` = ordinal sıradaki ilk adayın görevi. Sonuç sorgusu aynı görevi
    döner. Tekrar aynı yanıtı alır.
  - **İlk görev açıkken** güvenilir iptal: bütün açık kardeşler ve örnek tek işlemde kapanır; kapanış görevi ilk görevdir; satır sırası
    §8.6.7'ye uyar; terminal kanıt "karar olmadan kapandı" döner; iptal kanıtının `ApprovalTaskId`'si ilk görevdir.
  - **İlk aday onaylamış, iki kardeş açık** (`quorum: 2`, 3 aday; BB-3):
    - preflight 200; biçim aynı; görev alanları ilk görevin değerleri (`TaskStatus = Approved`);
    - iptal (ilk görevin sürümü ve örnek sürümüyle) 200: iki açık görev ve örnek tek işlemde kapanır; ilk görev `Approved` kalır;
    - kardeş `Cancel` satırı önce, istek sahibinin `Cancel` satırı ordinal sıradaki ilk açık görevde ve son;
    - iptal kanıtının `ApprovalTaskId`'si bu kapanış görevidir; terminal kanıt "karar olmadan kapandı" (K-6 kota: A = 1 < 2,
      A + C′ = 3 ≥ 2).
  - **v2 sıralı iki adım** (paralel değil): 1. adım onaylanmış, 2. adım açıkken ilk görevle iptal → 200; kapanış görevi 2. adımın
    görevi; aynı kurallar.
  - **Tekrar:** aynı anahtarla ikinci istek `isReplay = true` ile aynı kanıtı alır (örnek düzeyi arama); aynı anahtar ve farklı gövde
    bugünkü gibi 409.
  - **Reddedilenler:** açık görevlerden biri eskale olmuşsa (ya da örnek `Escalated` ise) preflight 404, iptal 409; örnek terminalse 404 /
    409; bilinen görevin ya da örneğin sürümü uymuyorsa iptal 409; başka örneğin görevi 404.
  - **v1 regresyonu:** v1 örnekte bilinen görev karara bağlıyken preflight 404, iptal 409 (bugünkü test değişmeden yeşil).
  - Sabotaj **S-8b:** güvenilir iptalde kardeş kapanışını kaldır → kanıt testi inconsistent ile kırmızı.
  - Sabotaj **S-8c:** v2 yolunda bilinen görevin "açık" koşulunu geri koy → "ilk aday onaylamış" testi 404 ile kırmızı.
  - Sabotaj **S-8d:** v2 tekrar aramasını bilinen görev kimliğiyle yap → tekrar testi 409 ile kırmızı.
  - Sabotaj **S-8e:** örnek düzeyi çözümü v1 örneğe de uygula → v1 regresyon testi kırmızı.
- [ ] AC-44 (zorunlu, F-3; BB-2) — Paralel adımda bir görev zaman aşımına uğrar:
  - örnek `TimedOut` olur;
  - açık kardeşler aynı işlemde `Cancelled` / `WORKFLOW_STEP_CLOSED` olur; satırları `Timeout` satırından önce yazılır ve §8.6.7
    alanlarını taşır (aktör `SystemActor`);
  - sonraki tarama açık kardeş bulmaz;
  - kanıt "karar olmadan kapandı" döner;
  - (e) (r3, F-11) zaman aşımı eşiği taramanın o anda okuduğu kuraldan gelir: yeni sürüm `timeoutAfterMinutes`'ı kaldırdıysa eski
    örneğin görevi zaman aşımına uğramaz (bugünkü sürümsüz davranış; sabitlenir).
  - Sabotaj **S-44:** zaman aşımında kardeş kapanışını kaldır → kanıt ve "açık kardeş yok" testleri kırmızı.
- [ ] AC-45 (zorunlu, F-8) — `quorum: 2`, görevler T1 / T2 / T3; T1 eskale olur:
  - eskalasyon adayları {X (T2'nin adayı), Y} → yeni aday yalnız Y olur;
  - adaylar yalnız {X} → eskalasyon yazılmaz, görev park edilir (`WORKFLOW_NO_ELIGIBLE_APPROVER`);
  - T3'ü onaylamış Z de çıkarılır;
  - örnek durumu §8.6.4 kuralına uyar.
  - Sabotaj **S-45:** kısıtı kaldır → X aynı adımda iki görevin sahibi olur; test kırmızı.
- [ ] AC-51 (zorunlu; r3 F-6) — Aday başına görevli adımda en fazla 32 aday:
  - güvenilir başlatmada 33 uygun aday (`position:` ile) → 400 `WORKFLOW_STEP_TOO_MANY_CANDIDATES`, rezervasyondan önce, örnek yok;
    32 aday → 32 görev açılır;
  - genel başlatmada aynı sonuç (claim işleminden önce, yazma yok);
  - ara adımda sonraki adımın 33 adayı varsa onay 409 aynı kod alır; görev açık kalır, adım ilerlemez;
  - yalnız `user:` belirteçli adımda 33 tekil kullanıcı → yayın 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID`;
  - `decision` yazılmamış adımda 33 aday → bugünkü gibi tek görev (sınır uygulanmaz).
  - Sabotaj **S-51:** sınırı 33 yap → 33 aday testleri kırmızı.
- [ ] AC-52 (zorunlu; r4, CC-1; r5, X-1 ve F-2 — DL-5 tüketici bağı kapısı) — Çok görevli v2 sürüm hiçbir MDM şablonuna bağlanamaz
  (§8.6.5). Test yapılandırması iki bağ girişi taşır: (i) `ObjectType = Item`, `TemplateCode = ITEM-ACTIVATION` ve (ii) başka bir şablona
  `TemplateId` ile bağlı giriş; ikisinde de `MultiTaskEvidenceReady` verilmez:
  - (a) (i)'nin şablonuna `decision: quorum(2)` adımlı v2 sürüm → yayın 400 `WORKFLOW_DEFINITION_CONSUMER_BINDING_CONFLICT`; sürüm satırı
    yok;
  - (b) iki adımlı (paralel değil) v2 sürüm → aynı 400;
  - (c) tek adımlı, `decision` yazılmamış v2 sürüm ve her v1 sürüm → 200 (bugünkü davranış);
  - (d) bağ yokken yayımlanmış çok görevli v2 sürüm; sonra giriş eklenir → güvenilir başlatma 409 aynı kod, rezervasyondan önce; örnek,
    görev, günlük yok; aynı anahtarın tekrarı aynı 409;
  - (e) aynı girişte `MultiTaskEvidenceReady = true` (yalnız test yapılandırması; FU05'te gerçek yapılandırmada `true` yok, X-1) → (a) ve
    (b) 200, (d) başlatma çalışır;
  - (f) bağlı olmayan başka bir şablona çok görevli v2 sürüm → 200; (ii)'nin (`TemplateId` ile bağlı) şablonuna (a) ile aynı sürüm → aynı
    400;
  - (g) (r5, X-1 genel yol) şablon kodu `MDM-COMP-PROPOSAL` olan şablona (a) ve (b) sürümleri → 400 aynı kod; Platform yapılandırmasına
    `MdmTemplateCodes = ["MDM-X"]` eklenince `MDM-X` için de 400; yapılandırma sabiti çıkaramaz (`MDM-COMP-PROPOSAL` hâlâ 400);
  - (h) (r5) kümede olmayan bir şablona yayımlanmış çok görevli v2 sürümle `ObjectType = mdm.competitor-proposal` genel başlatma → 409 aynı
    kod, claim'den önce; örnek, görev, günlük ve anahtar kaydı yok; aynı şablonla `ObjectType = other.x` → bugünkü davranış (r6: r5'teki
    kontrol türü `crm.x` artık CRM satırının önekine düşer, AC-53 (j));
  - (i) (r5, F-2; r6, F-1) politika arayüzünün yeni yöntemi gövdeli (varsayılan arayüz yöntemi) eklenir; `IWorkflowInstanceStartCoordinator`
    ve `StartTrustedWorkflowInstanceHandler` değişmez. Mevcut `TrustedWorkflowConsumerSecurityTests`, `TrustedWorkflowStartAuthorizationTests`
    (politika sahteleri `:107` `FixedPolicy`, `:112` `CapturingPolicy`; koordinatör Strict Moq `:22-37`), `ItemActivationTrustedStartAuthorizationTests`
    (`:114` `RecordingCoordinator`), koordinatörü doğrudan kuran `TrustedWorkflowCancellationMongoTests.cs:251` ve
    `TrustedWorkflowTerminalDecisionEvidenceMongoTests.cs:306`, ve yapılandırma doğrulayıcı testleri **değiştirilmeden derlenir ve yeşil
    kalır** (`git diff --stat origin/main --` bu test dosyaları boş). Bu sahtelerle kurulan bir sunucuda (a) ve (d) yine 400 / 409 verir
    (varsayılan gövde fail-closed); yayın işleyicisi politika olmadan (`null`) kurulduğunda (a) yine 400; koordinatör politika olmadan
    (`null`, doğrudan kuran testlerin biçimi) kurulduğunda (d)'nin çok görevli v2 sürümüyle güvenilir başlatma 409, örnek, görev, günlük
    yok; aynı koordinatörle v1 başlatma bugünkü gibi 201;
  - (j) (r6, F-1; CT kararı r6) aynı şablona iki giriş: (i)'nin girişi `MultiTaskEvidenceReady = true`, başka `ClientId`'li ikinci giriş
    hazır değil → yayın 400 ve (i)'nin istemcisiyle güvenilir başlatma 409 (şablon düzeyi); ikinci giriş kaldırılınca ikisi de çalışır.
  - Sabotaj **S-52a:** yayındaki bağ denetimini kaldır → (a) ve (b) 200 ile kırmızı.
  - Sabotaj **S-52b:** güvenilir başlatmadaki bağ denetimini kaldır → (d) örnek yazılır; kırmızı.
  - Sabotaj **S-52c:** "çok görevli" tanımından çok adımlı sürümü çıkar (yalnız `decision`'a bak) → (b) 200 ile kırmızı.
  - Sabotaj **S-52d** (r5, F-3): `MultiTaskEvidenceReady` okumasını kaldır (işaret yok sayılır; her giriş hazır değil sayılır) → (e) 400 /
    409 ile kırmızı.
  - Sabotaj **S-52e** (r5, F-3; iki ayrı koşu): (1) `HasUnreadyMultiTaskBinding`'den `TemplateCode` eşleşmesini kaldır (yalnız
    `TemplateId` eşleşmesi) → (a) 200 ile kırmızı; (2) `TemplateId` eşleşmesini kaldır (yalnız `TemplateCode` eşleşmesi) → (f)'nin
    (ii) satırı 200 ile kırmızı.
  - Sabotaj **S-52f** (r5, F-3): tek adımlı, `decision`'sız v2 muafiyetini kaldır (her v2 sürüm çok görevli sayılır) → (c) 400 ile
    kırmızı.
  - Sabotaj **S-52g** (r5): MDM genel kodlarını kümeden çıkar → (g) 200 ile kırmızı.
  - Sabotaj **S-52h** (r5): genel başlatmadaki nesne türü denetimini kaldır → (h) örnek yazılır; kırmızı.
  - Sabotaj **S-52i** (r5, F-2): `HasUnreadyMultiTaskBinding`'in varsayılan gövdesini `false` yap → `FixedPolicy` ile (a) 200; kırmızı.
  - Sabotaj **S-52j** (r6, F-1): `ConfiguredTrustedWorkflowStartAuthorizationPolicy.HasUnreadyMultiTaskBinding`'i "şablona bağlı en az
    bir hazır giriş varsa `false`" biçimine çevir → (j)'de yayın 200 ve başlatma örnek yazar; kırmızı.
- [ ] AC-53 (zorunlu; r5, X-2 — T-19 kapandı; inceleme F-1) — TimeEntry onay, Tasks onay ve Tasks inceleme şablonlarında `decision` ve
  `role:` reddedilir (§8.6.5 tek görev şablon kümesi). `task-review`'ın kapsama girmesi CT kararıdır (r5; X-2'nin kapsam genişletmesi; Ali'ye
  bilgi); `task-upward-request` kapsam dışıdır (CT kararı r5).
  - (a) `timesheet-approval` (`TimeEntryModels.cs:147`), `task-approval` (`TaskApprovalService.cs:135` varsayılanı) ve `task-review`
    (`TaskReviewService.cs:142` varsayılanı) şablonlarının her birine `role:` belirteçli v2 sürüm → 400
    `WORKFLOW_DEFINITION_CONSUMER_BINDING_CONFLICT`, sürüm yok (DL-3 kabulünde ölçülür);
  - (b) aynı üç şablona `decision` adımlı v2 sürüm → aynı 400 (DL-5 kabulünde ölçülür);
  - (c) aynı üç şablona `decision` ve `role:` içermeyen v2 sürüm (çok adımlı dahil) ve her v1 sürüm → 200; modüllerin kendi kurulum yolu
    (`SchemaVersion: "1.0"`) değişmeden çalışır (mevcut TimeEntry / Tasks testleri değiştirilmeden yeşil);
  - (d) `TaskApprovalOptions.TemplateCode = "custom-approval"` ile kurulan sunucuda `custom-approval` 400 alır, `task-approval` artık
    kümede değildir (200); `TaskReviewOptions` için aynısı;
  - (e) kümede olmayan bir şablona yayımlanmış `decision` adımlı v2 sürümle `ObjectType = task-review` (ve ayrıca `task`, `timesheet-week`)
    genel başlatma → 409 aynı kod, claim'den önce; örnek, görev, günlük ve anahtar kaydı yok;
  - (f) `task-upward-request` şablonu ve `ObjectType = task-request` etkilenmez (200 / bugünkü başlatma); başka şablonlar etkilenmez.
  - **r6 (inceleme F-2; CT kararı r6; Ali'ye ve CRM / Inventory sahiplerine bilgi) — CRM ve Inventory satırları (§8.6.5 tablosu):**
  - (g) CRM sabit kodlarının her birine (`CRM-OBJ-RESP`, `CRM-VISIT-EVIDENCE-EXC`, `COM-PRICING-PUBLISH`, `COM-PREORDER-APPROVAL`,
    `CLAIM-CORE-MLR`) ve önekli birer koda (`CLAIM-LOCAL-MLR-TR`, `KP-MLR-TR`, `KP-REG-TR`) `decision` adımlı v2 sürüm → 400 (DL-5
    kabulünde); `decision` içermeyen v2 (r6b, DD-3: `role:` belirteçli dahil, (k)) ve her v1 sürüm → 200;
    `Workflow:SingleTaskConsumers:CrmTemplateCodes = ["CRM-X"]` eklenince `CRM-X`'e `decision` adımlı v2 de 400; yapılandırma sabiti
    çıkaramaz;
  - (h) `INV-QUARANTINE-RELEASE`'e `decision` adımlı v2 sürüm → 400 (DL-5; r6b, DD-3: `role:` belirteçli v2 → 200, (k)); Inventory'nin
    kendi yayımladığı biçimdeki v1 tanım
    (`SchemaVersion = "workflow_schema_v1"`, tek adım, `QuarantineWorkflowPort.cs:86-94`) → 200; `InventoryTemplateCodes` eki CRM satırıyla
    aynı biçimde ölçülür;
  - (i) önek tam ön ektir: `KP-MLR-TR` 400, ama `XKP-MLR-TR` ve `KP-ML` kümede değildir (200);
  - (j) kümede olmayan bir şablona yayımlanmış `decision` adımlı v2 sürümle genel başlatma, `ObjectType` her biri için ayrı:
    `crm.objection-response`, `crm.claim`, `commercial.pre-order`, `commercial.price-list`, `quarantine.decision` → 409 aynı kod, claim'den
    önce; örnek, görev, günlük ve anahtar kaydı yok; `ObjectType = quarantine.other` → bugünkü davranış (Inventory türü tam eşitlikle
    denetlenir).
  - (k) (r6b, DD-3 sahip kararı — CRM / Inventory'de `role:` serbest) (g)'deki sekiz CRM koduna ve `INV-QUARANTINE-RELEASE`'e `decision`
    yazılmamış, `role:` belirteçli v2 sürüm (tek adımlı ve çok adımlı birer tane) → 200, sürüm yazılır; kümede olmayan bir şablona
    yayımlanmış aynı biçimdeki sürümle `ObjectType` = `crm.claim`, `commercial.pre-order` ve `quarantine.decision` ile genel başlatma (her
    biri ayrı; rolü çözen sahte dizinle) → `WORKFLOW_DEFINITION_CONSUMER_BINDING_CONFLICT` yok, örnek açılır ve tek açık görev oluşur.
    Aynı rol belirteçli sürüm `timesheet-approval`'a → 400 (X-2 satırı değişmedi; (a)). DL-3 kabulünde ölçülür, DL-5 kabulünde yinelenir
    (`decision` yasağı geldikten sonra da 200 kalır).
  - Sabotaj **S-53a:** yayındaki küme denetimini kaldır → (a) ve (b) 200 ile kırmızı.
  - Sabotaj **S-53b:** Tasks inceleme satırını kümeden çıkar → `task-review` testleri 200 ile kırmızı (inceleme F-1 kapsamı).
  - Sabotaj **S-53c:** genel başlatmadaki küme denetimini kaldır → (e) örnek yazılır; kırmızı.
  - Sabotaj **S-53d:** yasaktan `role:` denetimini çıkar (yalnız `decision`) → (a) 200 ile kırmızı.
  - Sabotaj **S-53e:** Tasks kodlarını seçenekten değil sabit varsayılandan oku → (d) kırmızı.
  - Sabotaj **S-53f** (r6; r6b daraldı): CRM satırını kümeden çıkar → (g)'nin `decision` adımlı sürümleri 200 ile kırmızı.
  - Sabotaj **S-53g** (r6; r6b daraldı): Inventory satırını kümeden çıkar → (h)'nin `decision` adımlı sürümü 200 ile kırmızı.
  - Sabotaj **S-53h** (r6): CRM öneklerini tam kod eşitliğine çevir → (g)'nin `CLAIM-LOCAL-MLR-TR`, `KP-MLR-TR`, `KP-REG-TR` satırları 200 ile
    kırmızı.
  - Sabotaj **S-53i** (r6): genel başlatmadaki `commercial.` önekini ve `quarantine.decision` türünü kümeden çıkar (iki ayrı koşu) → (j)'nin
    ilgili satırlarında örnek yazılır; kırmızı.
  - Sabotaj **S-53j** (r6b, DD-3): CRM ve Inventory satırlarının yasağına `role:` denetimini geri koy (X-2 satırlarının yasağıyla aynı
    yap; CRM ve Inventory için iki ayrı koşu) → (k)'nin ilgili yayın satırları 400, başlatma satırları 409 ile kırmızı.
- [ ] AC-54 (zorunlu; r5, X-3 ve F-2; r6, F-1 — arayüz şartı; DL-2, DL-3, DL-5) — Yeni yöntemler soyut üye değil varsayılan arayüz
  yöntemidir; koordinatör arayüzü değişmez; mevcut sahteler değişmeden derlenir:
  - `IApprovalRoleDirectory.TryResolveAsync` (§8.4): `DocumentApprovalRouteTests.cs:596` `FakeApprovalRoleDirectory` ve `:627`
    `MissingApprovalRoleDirectory` değiştirilmeden derlenir; `DocumentApprovalRouteTests` değiştirilmeden yeşil (DL-3);
  - `ILineManagerResolver.ResolveFromPositionAsync` (§8.3): `W5Fix2InternalDispatchMongoTests.cs:368` `NoLineManagers` değiştirilmeden
    derlenir; bildirim testleri ve mevcut `LineManagerResolver` testleri değiştirilmeden yeşil (DL-2);
  - `ITrustedWorkflowStartAuthorizationPolicy.HasUnreadyMultiTaskBinding` (§8.6.5; r6: tek yöntem): `TrustedWorkflowStartAuthorizationTests.cs:107`,
    `:112` (DL-5; AC-52 (i));
  - (r6, F-1; CT kararı r6) `IWorkflowInstanceStartCoordinator` **değişmez**; koordinatör sınıfına yalnız sona isteğe bağlı kurucu
    parametresi eklenir: `ItemActivationTrustedStartAuthorizationTests.cs:114` `RecordingCoordinator` ve `TrustedWorkflowStartAuthorizationTests.cs:22-37`
    (Strict Moq; `StartAsync` kurulumu `:38-40`) değiştirilmeden derlenir ve yeşil; koordinatörü doğrudan kuran
    `TrustedWorkflowCancellationMongoTests.cs:251` ve `TrustedWorkflowTerminalDecisionEvidenceMongoTests.cs:306` değiştirilmeden derlenir
    ve yeşil (DL-5);
  - varsayılan gövdeler fail-closed'dır ve birim testle ölçülür: geçersiz kılmayan sahteyle `:2` → 409; ulaşılamayan dizinli sahte yerine
    varsayılan gövde → yayın 400 (503 değil, yine ret); politika sahtesiyle çok görevli v2 → 400; politikasız (`null`) koordinatörle çok
    görevli v2 güvenilir başlatma → 409 (r6).
  - Ölçüm: `git diff --stat origin/main -- services/Diten.Platform/tests/Diten.Platform.Application.Tests/DocumentManagement/DocumentApprovalRouteTests.cs services/Diten.Platform/tests/Diten.Platform.Application.Tests/Notifications/W5Fix2InternalDispatchMongoTests.cs services/Diten.Platform/tests/Diten.Platform.Application.Tests/Workflow/TrustedWorkflowStartAuthorizationTests.cs services/Diten.Platform/tests/Diten.Platform.Application.Tests/Workflow/ItemActivationTrustedStartAuthorizationTests.cs services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/Services/IWorkflowInstanceStartCoordinator.cs services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/StartTrustedWorkflowInstanceHandler.cs`
    boş; `TrustedWorkflowCancellationMongoTests.cs:251` ve `TrustedWorkflowTerminalDecisionEvidenceMongoTests.cs:306`'daki kurucu çağrıları
    değişmemiş (bu iki dosyaya DL-5 testleri eklenebilir); `Diten.Platform` çözümü derlenir.
  - Sabotaj **S-54a:** `TryResolveAsync`'in gövdesini kaldır (soyut üye) → derleme `DocumentApprovalRouteTests.cs`'te CS0535 ile kırmızı.
  - Sabotaj **S-54b:** `ResolveFromPositionAsync`'in gövdesini kaldır → derleme `W5Fix2InternalDispatchMongoTests.cs`'te CS0535 ile kırmızı.
  - Sabotaj **S-54c:** `ResolveFromPositionAsync`'in varsayılan gövdesini kullanıcının birinci seviyesini dönecek biçimde yaz → fail-closed
    birim testi kırmızı.
  - Sabotaj **S-54d** (r6, F-1): `IWorkflowInstanceStartCoordinator.StartAsync`'e sona isteğe bağlı parametre ekle (r5'in kapalı yolu) →
    derleme `ItemActivationTrustedStartAuthorizationTests.cs:114`'te CS0535 ve `TrustedWorkflowStartAuthorizationTests.cs:38-39`'da CS0854
    (ifade ağacında isteğe bağlı argüman) ile kırmızı.
  - Sabotaj **S-54e** (r6, F-1): koordinatörde `null` politikayı "bağ yok" say (denetimi atla) → politikasız koordinatörle çok görevli v2
    güvenilir başlatma testi örnek yazar; kırmızı.

**DL-6 — tasarım ekranı (isteğe bağlı)**

- [ ] AC-38 (isteğe bağlı) — Dokunulan `Views/Platform/Workflow/*.cshtml` dosyalarında `Layout = "_LayoutTenantShell"` açıkça yazılıdır.
  Tasarım ekranı `decision`, `when`, `role:` ve `manager:` alanlarını yazar ve v2 yayınında 400 alan yolu gösterir.
  - (r3, F-10) v2 metni seçiliyken `Designer` ve `VisualDesigner` tür listesinde yalnız `approval` sunar; v1'de bugünkü üç seçenek
    kalır. Yeni v2 alanları yalnız `Designer`'dadır. Tasarım ekranının yazdığı JSON kökündeki `schemaVersion` yayın isteğindeki
    `SchemaVersion` ile aynıdır.
  - Ölçüm: dosya taraması ve ekran testi.
- [ ] AC-39 (isteğe bağlı) — Kullanıcıya görünen her yeni metin resx'ten gelir (en ve tr zorunlu; T-11); hardcoded metin yok.
  - Ölçüm: RESX parite testi.

**Ortak**

- [ ] AC-40 (zorunlu) — Kiracılar arası: başka kiracının görev / örnek kimliğiyle yapılan her eylem ve okuma 404 alır; üst veri sızmaz.
  Her dilim bunu kendi testinde ölçer.
  - Sabotaj **S-40:** kardeş görev okumasını kiracısız sorguyla yap → başka kiracı testi kırmızı.
  - (CT kararı r4, F-3) S-40'ın hedefi kardeş okumasıdır ve kardeş okuması DL-5'te doğar; bu yüzden S-40 **DL-5 kabulünde yinelenir**
    (§24). DL-1'deki S-40 koşusu aynı sabotajı DL-1'in yeni okumasına (`GET instances/{id}` bağlam özeti) uygular.
- [ ] AC-41 (zorunlu) — Denetim:
  - §21 tablosundaki her komut kendi izinde satır üretir;
  - atlama ve kardeş iptali geçiş günlüğünde (`GET instances/{id}/history`) görünür; `StepSkipped` → `"step-skipped"` (F-12);
  - denetim ve günlük satırlarında bağlam değeri yoktur;
  - (r3, F-12) geçmiş satırları `SequenceNo` sırasıyla döner (kardeş → atlama → karar → sonraki); motor satırlarında (`StepSkipped`,
    `WORKFLOW_STEP_CLOSED` gerekçeli `Cancel`) `Comment` boştur.
  - (r4, F-3) AC-45 kurulumunda (T1 eskale) adım T2 ve T3'ün onayıyla kapanınca T1'in kardeş satırı geçmişte `FromState = Escalated`,
    `ToState = Cancelled`, `ReasonCode = WORKFLOW_STEP_CLOSED` ile görünür ve karar satırından önce gelir.
  - Sabotaj **S-41:** günlüğe bağlam değeri yaz → "bağlam değeri yok" testi kırmızı. (CT kararı r4, F-3) S-41 **DL-4 ve DL-5
    kabulünde yinelenir**: DL-4'te `StepSkipped` satırına, DL-5'te kardeş `Cancel` satırına bağlam değeri yazılır (§24).
  - Sabotaj **S-41b** (r4, F-3): kardeş satırının `FromState`'ini sabit `WaitingApproval` yaz → eskale kardeş satırı testi kırmızı.
- [ ] AC-42 (zorunlu) — Yeni izin anahtarı yok; `[HasPermission]` öznitelikleri değişmez.
  - Ölçüm: mimari / izin testi yeşil; izin anahtarı listesinin farkı boş.

## 17. Test Expectations

- **Birim.** v2 doğrulayıcı (alan başına olumsuz durum), koşul değerlendirici (op × sınır), bağlam kanonikleştirme ve özet, sabit parmak
  izi, sayım kuralı (A / O / q tablosu), kanıt kuralları K-1…K-6 ve kota sayımı (A / R / C / q tablosu, r3), ayrıştırıcının `context`
  biçimi (r3), dilim başına izinli küme (r3), `when` statik denetimi (r3).
- **Gerçek Mongo replika kümesi (işlem ve yarış).** AC-6, AC-8b, AC-12, AC-26, AC-27, AC-29, AC-30, AC-31, AC-34, AC-37, AC-40, AC-44,
  AC-45, AC-48, AC-49, AC-51.
  Platform'da makine çapında Mongo kilidi vardır; iki Platform koşusu aynı anda yapılmaz (bilinen ortam kuralı).
- **HTTP düzeyi.** AC-2, AC-4, AC-17…AC-20, AC-43, AC-46, AC-47, AC-50, AC-52 (gerçek `Program` sunucusu, sahte Auth HTTP işleyicisi;
  güvenilir uçta gerçek ayrıştırıcı, yürütücü ve yapılandırılmış bağ girişleri; AC-52 (d) gerçek Mongo'da örnek yokluğunu da ölçer).
  r5: AC-53 (koşulsuz; Tasks seçenekleri yapılandırılmış sunucu), AC-14 (gerçek org şeması verisi, Mongo), AC-17 503 dalı.
  r6: AC-17'nin boş anahtar, 401 / 403 / 404 ve bozuk gövde satırları (sahte Auth HTTP işleyicisi; boş kiracı birim testi), AC-52 (j),
  AC-53 (g)…(j) (CRM / Inventory kodları ve nesne türleri; `CrmTemplateCodes` / `InventoryTemplateCodes` yapılandırılmış sunucu).
- **Derleme.** AC-54: mevcut sahte dosyalarının farkı boş ve çözüm derlenir; S-54a / S-54b / S-54d derleme kırmızısıdır (TRX yerine
  derleme çıktısı kanıttır).
- **Mimari.** AC-7 (bağlam tek yazıcı), AC-42 (izin), denetim defteri testi (AC-9).
- **Sabotaj kanıtı.** Her biri ayrı koşu, kırmızı TRX ve geri alma ile: S-1, S-1b, S-2, S-2b, S-3…S-9, S-4b, S-8b…S-8e, S-10…S-16,
  S-13b, S-17…S-22, S-23…S-26, S-27a, S-27b, S-28, S-29, S-29b, S-29c, S-30, S-30b, S-31…S-36, S-37a…S-37h, S-40, S-41, S-41b,
  S-43…S-46, S-47, S-48h, S-49a…S-49c, S-50a…S-50c, S-51, S-52a…S-52j (S-52e iki koşu), S-53a…S-53i (S-53i iki koşu), S-54a…S-54e,
  S-14b, S-14c, S-17b (r5), S-17c…S-17e (r6). S-40 DL-1 ve DL-5'te, S-41 DL-1,
  DL-4 ve DL-5'te ayrı koşulur (r4, F-3; §24). Yalnız ölçümle kapanan AC'ler: AC-38, AC-39, AC-42.
- **Tam Platform paketi** (filtre yok): taban koşusu ve son koşu. Parmak izi `check` sonucu BİLİNEN=0 YENİ=0 (§17 DL-2 işçi raporu
  biçimi).
- **Build.** `Diten.Platform` çözümü. DL-6'da `frontend/Diten.Web` + vitest ve RESX paritesi.
- **Kanıt seviyesi E4:** kalıcılık, RBAC, kiracı, denetim, hata yolları (`docs/guides/operations/control-tower-operating-card.md:691`).
- Bu oturumda **hiçbir test ve build koşulmadı** (görev kuralı).

## 18. Ready-for-dev Checklist

- [ ] Golden Reference uygulanmaz (`shell: none`, DataTable yok); ebeveyn §6 dosya biçimi okundu.
- [ ] Frontmatter zorunlu alanları dolu (service, shell, golden_reference, entity_base, risk, risk_reason).
- [ ] Layout & Shell Contract: DL-6 için `_LayoutTenantShell` açıkça yazılı.
- [ ] Backend File Convention ebeveynle aynı.
- [ ] Validation Rules her alan için yazılı.
- [ ] Failure Path ≥ 4 senaryo (duplicate = aynı anahtar farklı bağlam, missing, unauthorized, concurrency).
- [ ] Authorization: izin listesi + policy + aktör; yeni anahtar yok.
- [ ] Gateway kararı açık (gereksiz).
- [ ] Lookup kararı: yeni Platform lookup anahtarı yok; DL-6'da rol listesi araması yok (AA-16).
- [ ] AC'ler test edilebilir. r6 durumu: AC-1…AC-54 ve AC-8b'den zorunlu olan 53 AC'nin her birinde **Sabotaj** ya da **Ölçüm**
      satırı var (§16; r5'te AC-53 koşulsuz oldu, AC-54 eklendi; r6'da yeni AC yok, AC-17, AC-52, AC-53 ve AC-54'e satır ve sabotaj
      eklendi). Sabotajsız, yalnız ölçümle kapanan zorunlu AC: AC-42. r1'deki "her zorunlu AC'nin
      sabotajı ya da ölçümü yazılı" iddiası yanlıştı (F-11) ve düzeltildi.
- [ ] Audited Events her yazma komutunu tam bir kez içeriyor.
- [ ] §25 açık kararları: T-1, T-2, T-3, T-13…T-21 kapandı (AA-16, X-3, X-3, AA-15, BB-2, AA-14, BB-1, BB-3, X-1, X-2, CC-3, DD-8;
      T-21 r6b). Açık: T-4…T-12; §24'teki dilim kapısında kapanır. Ali'ye açık XMC-001 sorusu kalmadı; r5'in iki kapsam kararı (MDM genel yolu,
      `task-review`) Ali'ye bilgi olarak gider. r6: CRM ve Inventory şablonlarının kümeye girmesi (CT kararı) Ali'ye ve CRM / Inventory
      sahiplerine bilgi olarak gider; FU05 o servislerin dosyalarına dokunmadığı için XMC-001 sorusu değildir.
- [ ] r3 CT kararları (F-1, F-2, F-4…F-12; "CT kararı (r3)" işaretli), r4 CT kararları ("CT kararı (r4)" işaretli: K-4 `FromState`,
      çok görevli tanımın tanımı, S-40 / S-41 yinelenmesi) ve r5 CT kararları ("CT kararı (r5)" işaretli: MDM genel yolu, `task-review`
      dahil / `task-upward-request` hariç, tek görev şablon kümesinin kaynakları ve başlatmadaki nesne türü denetimi, fail-closed varsayılan
      gövdeler, çok seviyeli döngü, dilim penceresi) ve r6 CT kararları ("CT kararı (r6)" işaretli: koordinatöre isteğe bağlı politika
      parametresi, şablon düzeyi başlatma denetimi ve `IsMultiTaskEvidenceReady`'nin düşmesi, CRM / Inventory satırları, kod önekleri ve
      yapılandırma listeleri, rol dizininde "ulaşıldı" tanımı) onaylayan tarafından görüldü.
- [ ] WF-S17-DL2 kabul kaydı kapandı (T-10).
- [ ] r6 için CT-APR-02 bağımsız inceleme + CT-APR-01 onay satırı (HIGH, yazan ≠ onaylayan).
- [ ] Sayfa yardımı ve tur: §26.

## 19. Implementation Notes

### 19.1 Okunan kaynaklar (bu oturum; kod origin/main `7eb4c8354`, çalışma ağacı `c667a9e51`)

`AGENTS.md` çekirdeği (`.claude/rules/agents-core.md`), `.antigravity/rules/module-pack-standard.md`, sahip kararları
`ct-owner-decisions-2026-12-02-03.md`, düzeltme planı D-27, ana paket MOD-0023 (§1–§12, §16, §17 başı, Teslim dilimleri), iş kuyruğu
`CT-QUEUE.tsv`, `approvals.tsv` (MOD-0023 satırları), `approvers.tsv`, `audit-ledger/Diten.Platform.md`, CONTRACT §3.2, işletme kartı E4
satırı, `MOD-0181-FU01` (biçim emsali), WF-S17-DL2 işçi raporu başı. Kod: §19.2'deki dosyalar `git show origin/main:<yol>` ile.

**r2 (2026-12-02) için ek okunanlar.**

- Belgeler: bağımsız inceleme `docs/records/reviews/MOD-0023/2026-12-02-2a305583.md`; sahip kararları
  `ct-owner-decisions-2026-12-02-04.md` (AA-14…AA-16) ve `ct-owner-decisions-2026-12-02-03.md:9-14` (U-1…U-6).
- Kod (origin/main `7eb4c8354`, `git show` ile):
  - `GetTrustedWorkflowTerminalDecisionEvidenceHandler.cs` (tamamı);
  - `WorkflowTerminalTransitionWriter.cs` (`:1-60`, `:200-420`, `:489-490`);
  - `WorkflowTaskTransitionSupport.cs` (`:120-420`, `:629-700`, `:894-955`);
  - `StartWorkflowInstanceHandler.cs` (`:120-520`, `:730-811`);
  - `WorkflowInstanceStartCoordinator.cs` (`:100-440`, `:730-760`, `:853-864`);
  - `RunWorkflowEscalationsHandler.cs` (`:150-470`);
  - `TrustedWorkflowCancellationCoordinator.cs` (`:1-200`, `:319-345`) ve `GetTrustedWorkflowCancellationPreflightHandler.cs`;
  - `GetTrustedWorkflowStartResultHandler.cs` (`:60-95`);
  - `WorkflowCandidateResolver.cs`, `GetMyWorkflowTasksHandler.cs`, `GetWorkflowInstanceHistoryHandler.cs` (`:125-145`);
  - `LineManagerResolver.cs` (`:60-91`), `AuthServiceApprovalRoleDirectory.cs` (`:60-110`);
  - `ICurrentUserContext.cs`, `WorkAggregationModels.cs` (`:1440-1465`), `WorkflowTransitionAction.cs`;
  - `IWorkflowRepositories.cs` (imza satırları), `PlatformSchemaManifest.WorkflowWorkCenter.cs` (`:200-228`);
  - `tests/architecture/audit-ledger/Diten.Platform.md` (iz satırları).

**r3 (2026-12-02) için ek okunanlar** (kod origin/main `6bf6e1d38`; `7eb4c8354..6bf6e1d38` arasında `Features/Workflow/**`,
`Diten.Platform.API/**` ve `Views/Platform/Workflow/**` değişmedi).

- Belgeler: bağımsız inceleme `docs/records/reviews/MOD-0023/2026-12-02-3eb075f7.md`; sahip kararları
  `ct-owner-decisions-2026-12-02-05.md` (BB-1…BB-3).
- Kod (`git show origin/main:<yol>`):
  - `TrustedWorkflowConsumerRequestParser.cs` (`:1-150`, `:186-330`), `TrustedWorkflowConsumerRequestExecutor.cs` (`:15`,
    `:295-325`), `InternalTrustedWorkflowConsumerController.cs` (`:1-120`);
  - `GetTrustedWorkflowTerminalDecisionEvidenceHandler.cs` (`:60-200`, `:300-370`);
  - `TrustedWorkflowCancellationCoordinator.cs` (`:25-360`);
  - `WorkflowTaskTransitionSupport.cs` (`:190-250`; günlük alanları `:311-314`, `:834-837`);
  - `PublishWorkflowDefinitionHandler.cs` (`:140-217`), `CreateSlaEscalationRuleHandler.cs` (`:40-99`), `RunWorkflowEscalationsHandler.cs`
    (kural okuması ve anahtar satırları);
  - `WorkflowModels.cs` (`:35-50`, `:395-410`), `StartWorkflowInstanceHandler.cs` (`:752-765`), `WorkflowInstanceStartCoordinator.cs`
    (`:245-258`), `GetWorkflowInstanceHistoryHandler.cs` (sıralama ve `Comment` satırları);
  - `Designer.cshtml` (`:140-149`), `VisualDesigner.cshtml` (`:112-120`), `designer-page.js` ve `visual-designer-page.js`
    (`schemaVersion` satırları).

**r4 (2026-12-02) için ek okunanlar** (kod origin/main `e4b57133f`; `6bf6e1d38..e4b57133f` arasında Workflow, TimeEntry, Tasks, API ve
Workflow görünümleri değişmedi).

- Belgeler: bağımsız inceleme `docs/records/reviews/MOD-0023/2026-12-02-0b19c432.md`; sahip kararları
  `ct-owner-decisions-2026-12-02-06.md` (CC-1…CC-3); U-4 metni için `ct-owner-decisions-2026-12-02-03.md`, BB-3 için `-05.md`.
- MDM (`services/Diten.MdmService/src/**`, `git show`):
  - `Diten.MdmService.Infrastructure/Workflow/PlatformProductIdentityWorkflowClient.cs` (`:37-145` çağrı satırları, `:240-265`,
    `:300-413`);
  - `Diten.MdmService.Application/Features/ItemMaster/Activation/ItemActivationWorkflowProcessor.cs` (`:255-345`, `:725-780`,
    `:931-956`, `:1060-1061`, `:1080-1110`);
  - `ProductIdentityWorkflowFaultPolicy.cs` (`:126-128`); öteki işlemciler ve depolar yalnız `git grep` satırıyla.
- Platform (`git show`): `TimesheetApprovalService.cs` (`:155-285`), `ApprovalWeekFacts.cs` (`:40-80`), `TaskApprovalService.cs`
  (`:225-256`, `:340-440`), `SweepWorkflowOrphansHandler.cs` (`:55-110`), `WorkflowTaskTransitionSupport.cs` (`:625-700`, `:885-912`),
  `GetTrustedWorkflowTerminalDecisionEvidenceHandler.cs` (`:100-125`), `TrustedWorkflowStartAuthorizationOptions.cs`,
  `ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs` (`:1-45`), `appsettings.Development.json` (`:228-277`), `appsettings.json`
  (bölüm araması), `Seed/workflow-templates/product-identity-templates.json` (`:3`, şablon kodları), `TimeEntryModels.cs:147`.

**r5 (2026-12-02) için ek okunanlar** (kod origin/main `e4b57133f`; bu oturumda `git fetch` sonrası değişmedi).

- Belgeler: bağımsız inceleme `docs/records/reviews/MOD-0023/2026-12-02-41210a6e.md`; Ali'nin cevapları
  `docs/records/decisions/2026-12/ali-answers-workflow-fu05-2026-12-02.md` (X-1…X-3).
- Platform (`git show`): `TaskReviewService.cs` (`:1-175`, `:200-340`, `:400-470`, `:528-536`), `TaskUpwardRequestService.cs` (tamamı,
  `:1-150`, `:203-208`), `TaskApprovalSourceResolver.cs` (`:10-60`), `CreateTaskItemHandler.cs` (`:486-520`),
  `SweepWorkflowOrphansHandler.cs` (`:30-105`), `TimesheetApprovalService.cs` (`:236-272`), `TaskApprovalService.cs` (`:128-143`),
  `TimeEntryModels.cs` (`:143-150`); `IApprovalRoleDirectory.cs` (tamamı), `ILineManagerResolver.cs` (tamamı),
  `ITrustedWorkflowStartAuthorizationPolicy.cs` (tamamı), `ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs` (`:1-100`),
  `StartTrustedWorkflowInstanceHandler.cs` (`:1-40`), `PublishWorkflowDefinitionHandler.cs` (kurucu `:31-43`).
- Testler (`git show` / `git grep`, yalnız sahte ve kayıt satırları): `TrustedWorkflowStartAuthorizationTests.cs` (`:100-125`),
  `DocumentApprovalRouteTests.cs` (`:596`, `:627`), `W5Fix2InternalDispatchMongoTests.cs` (`:368`), `PlatformContainerValidationTests.cs`
  (`:130-136`, `:782-788`), `DependencyInjectionSmokeTests.cs` (`:38-43`); `new PublishWorkflowDefinitionHandler(` arayan üç test dosyası.
- MDM (`git show` / `git grep`): `Diten.MdmService.Api/appsettings.Development.json` (`:15-62`), `Diten.MdmService.Api/Program.cs`
  (`:112-175`), `Diten.MdmService.Api/Configuration/*WorkflowOptions.cs` (yalnız `TemplateCode` satırları),
  `Features/Approvals/WorkflowApprovalCore.cs` (`:1-60`, `:280-320`, `:366-392`, `:636-660`),
  `Infrastructure/Workflow/GatewayWorkflowClient.cs` (`:45-200`), `Infrastructure/Workflow/ConfigurationMdmApprovalSettings.cs` (tamamı),
  `PlatformProductIdentityWorkflowClient.cs` (`:16-20`).

### 19.2 Ölçülen gerçekler (origin/main `7eb4c8354`; r3 satırları `6bf6e1d38`)

- `WorkflowDefinitionRuntimePlan.cs`: `stages[].steps[]` düz listeye açılır (`:43-89`); `type` okunur (`:63`), `StepType` yalnız kayıtta
  bildirilir (`:10`), depoda başka kullanımı yok (`git grep StepType` → tek satır); aday yalnız `assignment.candidatePrincipalIds`
  (`:154-170`); geçersiz JSON → boş plan (`:93-96`).
- `WorkflowCandidateResolver.cs`: önekler `user:`, `position:` (`:26-27`), diğer her şey çıplak kimlik (`:63`); `role:` / `manager:` yok.
- `WorkflowTaskTransitionSupport.cs`: aday değilse 403 (`:136-143`), başlatan onaylayamaz 409 (`:150-157`), sonraki adımın adayları
  başlatansız boşsa 409 `WORKFLOW_NO_ELIGIBLE_APPROVER` (`:216-227`), tek sonraki görev = ilk aday (`:246`), sonraki adım = sıradaki indeks
  (`:349-376`), ret örneği bitirir (`:230-233`), ara onay tek işlem (`:293-324`), iptal örneği `Cancelled` yapar (`:687-693`),
  "karar verebilen" listesi anlık görüntüden (`:903-908`).
- `WorkflowModels.cs:294-307` (`StartWorkflowInstanceRequest`) ve `:326-337` (`TrustedWorkflowStartRequest`): tutar / bağlam alanı yok;
  `StartWorkflowInstanceHandler.cs:129-138` ilk adımı plandan ya da istek adaylarından alır.
- Parmak izleri: genel `StartWorkflowInstanceHandler.cs:767-789`, güvenilir `WorkflowInstanceStartCoordinator.cs:697-791`.
- `PublishWorkflowDefinitionHandler.cs:61-72`: yalnız JSON ayrıştırması denetlenir; imza adımı dışında alan denetimi yok (`:76-101`);
  `SchemaVersion` olduğu gibi saklanır (`:150`).
- Tasarım ekranı `assignment.mode: 'candidate_principals'` ve `schemaVersion: 'workflow_schema_v1'` yazar (`designer-page.js:242`, `:268`).
- Yapı taşları: `Position.ReportsToPositionId` (`Position.cs:10`); `LineManagerResolver` (`:21`, `:63-89`); `ApproverResolver.cs:58-88`;
  `IApprovalRoleDirectory.cs:3-12`; `AuthServiceApprovalRoleDirectory.cs:29-106`.
- Tek açık görev varsayımı: `GetTrustedWorkflowTerminalDecisionEvidenceHandler.cs:284`; `IApprovalTaskRepository.GetActiveByInstanceIdAsync`
  (`IWorkflowRepositories.cs:205`) geçiş kapısında (`EvaluateWorkflowTransitionGateHandler.cs:40-42`).
- Denetim: onay / ret / delege / bilgi iste / iptal komutları yol `a` (`ApproveWorkflowTaskCommand.cs:11-24` örneği); genel başlatma
  günlüğe `CreateAsync` ile yazar (`StartWorkflowInstanceHandler.cs:701`, iz `is-akisi-gecis-gunlugu`, yol c); güvenilir başlatma, güvenilir
  iptal ve eskalasyon "Dolaylı" (origin/main `audit-ledger/Diten.Platform.md:47-49`); `PublishWorkflowDefinitionCommand` "Bilinen borç"ta
  (origin/main `audit-ledger/Diten.Platform.md:130`).
- PR #49 açık (`gh pr view 49`: OPEN, `feature/pss/mod-0023-fu01-global-object-transition-gate-support`); dosyaları arasında
  `EvaluateWorkflowTransitionGateHandler.cs` ve `WorkflowModels.cs` var. FU05 `WorkflowModels.cs`'i değiştirir → PR #49 ileride
  birleşirse çatışma onun tarafında çözülür (U-6: FU05 onu beklemez).
- Tasarım ekranları `_LayoutTenantShell` kullanır (`Designer.cshtml:7`) ve `WorkflowIndex` resx'i 7 dildedir (`Resources/Views/Platform/Workflow/WorkflowIndex.{ar,en,es,fr,ru,tr,zh}.resx`).

- r2 ölçümleri (F-1…F-16 için):
  - Kanıt handler'ı:
    - terminal satır son kuralı `:135`;
    - önceki karar satırları yalnız Approve `:136-137`;
    - açık örnekte yalnız Approve `:271-272`, tam bir açık görev `:284`;
    - önceki onay `ToStatus = Active` `:364`;
    - kapalı örnek: görev kümesi `:335-337`, Approve sayısı `:334`, kapatan satır `MaxBy(SequenceNo)` `:341-347`;
    - "inconsistent" cevabının tüketici etkisi yorumu `:108-116`; bir kez yeniden okuma `:117-122`.
  - Ara onay: karar satırı + `Start` / `next_step:` satırı (`WorkflowTaskTransitionSupport.cs:300-322`). Sıra numarası işlem dışında
    okunuyor (`:285`, `:300`). Oturumlu sıra okuması var (`IWorkflowRepositories.cs:410`); güvenilir iptal onu kullanıyor
    (`TrustedWorkflowCancellationCoordinator.cs:147`).
  - `AfterUnavailableAsync` yalnız görev sürümüne bakıyor (`WorkflowTerminalTransitionWriter.cs:379-380`); 6 okuma × 100 ms
    (`:489-490`).
  - Günlük benzersiz indeksleri: sıra (`PlatformSchemaManifest.WorkflowWorkCenter.cs:208`) ve görev + eylem + anahtar (`:220`; yalnız
    `ApprovalTaskId` ve `IdempotencyKey` doluyken).
  - Eskalasyon: başlatan çıkarımı ve park yolu `RunWorkflowEscalationsHandler.cs:320-341`; zaman aşımında görev + örnek `TimedOut`
    `:288-293`; eskalasyon örneği `Escalated` yapıyor `:378`.
  - Güvenilir iptal / preflight tek görev ve iki sürüm istiyor, eskale görevi reddediyor (`TrustedWorkflowCancellationCoordinator.cs:52-54`,
    `:115-121`). Sonuç sorgusu `InitialApprovalTaskId` ve sıra 1'de `Start` satırı istiyor (`GetTrustedWorkflowStartResultHandler.cs:67-91`).
  - Genel başlatmanın tekrarı / kurtarması `GetFirstByInstanceIdAsync` kullanıyor (`StartWorkflowInstanceHandler.cs:386`, `:572`, `:739`).
    Güvenilir başlatma kontrol noktaları: `Reserved → … → StartLogPersisted → Completed` (`WorkflowInstanceStartCoordinator.cs:204`,
    `:347-443`).
  - Geçmiş eylem adı: `StepSkipped` için varsayılan dal `stepskipped` dönüyor (`GetWorkflowInstanceHistoryHandler.cs:129-141`).
  - `LineManagerResolver`: `MaxChainDepth = 32` (`:21`), döngü `depth = 1 … 32` (`:66`).
  - `UserHasRoleAsync` Guid istiyor, boş Guid'de `false` dönüyor (`AuthServiceApprovalRoleDirectory.cs:71-77`).
  - `WorkItemActor` (`WorkAggregationModels.cs:1448-1451`) ve `ICurrentUserContext` rol kimliği taşımıyor.
  - `WorkflowTransitionAction` son değeri `Cancel = 7`; `StepSkipped = 8` sona eklenebilir.

- r3 ölçümleri (F-1…F-12 için):
  - Güvenilir başlatma gövdesi 10 anahtarlık kapalı kümeyle okunur (`TrustedWorkflowConsumerRequestParser.cs:7-19`); bilinmeyen ya da
    tekrarlanan anahtar reddedilir (`:206-212`); `MaxDepth = 8` (`:198`); `candidatePrincipalIds` boş olamaz (`:298-301`); ret 400
    `WORKFLOW_TRUSTED_START_INVALID` (`TrustedWorkflowConsumerRequestExecutor.cs:307-309`); gövde ≤ 32 KB (`:15`).
  - Kanıt K-3 alan denetimleri `:142-161`; kota sayımı yok. `decisionLogs` yalnız Approve / Reject (`:75-78`).
  - Güvenilir iptal: preflight ve iptal bilinen görevin açık olmasını ister (`:50-51`, `:115-116`); tekrar araması görev kimliğiyle
    (`:105-109`, `:217-221`, `:237-241`); iptal kanıtı bilinen görevin `Cancelled` olmasını ve satırın o görevde olmasını ister
    (`:279-291`); iptal satırı `FromState` / `ToState`'e örnek, `FromStatus` / `ToStatus`'a görev durumunu yazar (`:173-176`). Genel
    kural tersidir: State = görev, Status = örnek (`WorkflowTaskTransitionSupport.cs:834-837`; kanıt `:155-156`, `:363-364`).
  - Ara adımda sonraki adım onay anında çözülür (`WorkflowTaskTransitionSupport.cs:196-228`).
  - Hata kodları: genel yol `WORKFLOW_INSTANCE_START_CONFLICT` (`StartWorkflowInstanceHandler.cs:760`), güvenilir yol
    `WORKFLOW_START_IDEMPOTENCY_CONFLICT` (`WorkflowInstanceStartCoordinator.cs:251-254`, `WorkflowModels.cs:42`).
  - SLA kuralları yayında `sla`'dan üretilir; her yayında şablonun bütün kuralları pasifleşir ve yeniden yazılır
    (`PublishWorkflowDefinitionHandler.cs:177-203`); bağımsız uç v2 denetimi olmadan yazar (`CreateSlaEscalationRuleHandler.cs:56-81`);
    tarama kuralı görev başına o anda okur (`RunWorkflowEscalationsHandler.cs:229-242`); tarama anahtarı `{run}:{taskId:N}:{action}`
    (`:578-584`).
  - İki tasarım ekranı `approval`, `review` ve `task` sunuyor; etiketler hardcoded (`Designer.cshtml:143-147`,
    `VisualDesigner.cshtml:114-118`). `designer-page.js` kök `schemaVersion`'ı bir alandan (`:268`, varsayılan `workflow_schema_v1`),
    yayın isteğinin `SchemaVersion`'ını başka alandan (`:338-344`) okur; iki metnin eşitliği bugün denetlenmiyor.
  - Geçmiş `SequenceNo` sırasıyla okunur (`GetWorkflowInstanceHistoryHandler.cs:63`); `Start` satırında `Comment` döndürülmez (`:114`).

- r4 ölçümleri (origin/main `e4b57133f`; F-1…F-3 için):
  - **MDM güvenilir tüketici bağı (F-1, CC-1).** Yollar `services/Diten.MdmService/src/` altındadır.
    - İstemci (`Diten.MdmService.Infrastructure/Workflow/PlatformProductIdentityWorkflowClient.cs`): preflight doğrulaması `:352-363`
      — görev kimliği istekteki kimliğe eşit (`:356`), örnek `Active` (`:362`), görev durumu yalnız `WaitingApproval` /
      `WaitingEvidence` (`:363`). İptal kanıtı doğrulaması `:364-386` — görev kimliği eşit (`:368`), `TaskStatus == "Cancelled"`
      (`:382`), görev sürümü istekteki beklenen sürümden büyük (`:385`). Terminal kanıt doğrulaması `:329-341` — görev kimliği yalnız
      boş değil (`:332`). Doğrulamayı geçmeyen 200 yanıtı sözleşme ihlalidir: `Invalid` + `ResponseInvalid` (`:252-253`, `:412-413`).
    - İşlemci (`Diten.MdmService.Application/Features/ItemMaster/Activation/ItemActivationWorkflowProcessor.cs`): yalnız `Retryable` /
      `Timeout` yeniden denenir (`:1060-1061`); preflight ya da iptal başka bir sonuç alırsa (`:272-279`, `:311-318`)
      `ClosedBeforeWithdrawalAsync` kaydı `AwaitingDecision`'a döndürür ve geri çekmeyi siler (`:931-940`). Terminal kanıtta görev
      kimliği başlatma görevine eşit değilse karantina `ITEM_ACTIVATION_WORKFLOW_EVIDENCE_CONFLICT` (`:747`, `:759`). Kayıtlı geri çekme
      kanıtı görev kimliğini kayıttan alır (`:1098`) ve `TaskStatus == "Cancelled"` ister (`:1109`); tutmazsa karantina
      `ITEM_ACTIVATION_WITHDRAWAL_EVIDENCE_INVALID` (`:333-335`). Kararsız kapanış ayrı yoldur: `Conflict` + kapanış kodu
      (`ProductIdentityWorkflowFaultPolicy.cs:126-128`; işlemci `:727-729`).
    - Aynı görev kimliği eşitliği öteki MDM işlemcilerinde ve depolarda (yalnız `git grep` satırı; gövdeler okunmadı):
      `GlobalProductIdentityWorkflowProcessor.cs:1621`, `FirstGskuIdentityWorkflowProcessor.cs:1350`, `:1822`,
      `GlobalProductCorrectionWorkflowProcessor.cs:538`, `GlobalProductRetirementRequestWorkflowProcessor.cs:520`,
      `GskuCorrectionWorkflowProcessor.cs:441`, `GskuRetirementRequestWorkflowProcessor.cs:408`, `LskuIdentityWorkflowProcessor.cs:1010`,
      `:1750`, `LskuRetirementRequestWorkflowProcessor.cs:419`; `ItemWorkflowOperationRepository.cs:444`,
      `FirstGskuIdentityWorkflowOperationRepository.cs:735`, `LskuIdentityWorkflowOperationRepository.cs:506`.
    - Bağlar: Platform `appsettings.Development.json:228-277` yedi MDM girişi (`ServiceName = Diten.MDM`, `TemplateCode` ile);
      `appsettings.json`'da `TrustedWorkflowStartAuthorization` bölümü yok (grep). Bağ girişi `TrustedWorkflowStartAuthorizationOptions.cs:11-19`;
      eşleşme `ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs:32-41`. Tohum açıklaması: "One stage, one approval step, no
      assignment: the candidates MDM sends decide who approves." (`product-identity-templates.json:3`).
    - Çıkarımlar: (1) çok görevli v2 örnekte terminal kanıtın görevi başlatma görevinden farklı olabilir → MDM karantinası (`:747`); bu
      çok adımlı v1 tanımda da bugün geçerlidir. (2) BB-3 preflight'ı (bilinen görev karara bağlı) MDM'de geri çekmeyi "reddedildi" diye
      kapatır; örnek açık kalır. (3) Tohumdaki MDM şablonlarının adımında aday yok; v2 yayını adayı boş adımı reddettiği için (§8.1) bu
      şablonlar bugünkü haliyle v2'ye geçemez.
  - **Platform içi TimeEntry / Tasks (F-2, CC-2).**
    - İkisi de genel başlatma komutunu süreç içinden çağırır, güvenilir ucu değil: `TimesheetApprovalService.cs:164-179`,
      `TaskApprovalService.cs:231-252` (`StartWorkflowInstanceCommand`). Şablonlar: `timesheet-approval` (`TimeEntryModels.cs:147`) ve
      yapılandırılabilir `task-approval` (`TaskApprovalService.cs:135`); ikisi de modülün kendisi tarafından `SchemaVersion: "1.0"` ile
      yayımlanır (`TimesheetApprovalService.cs:366`, `TaskApprovalService.cs:536`).
    - Tek görev okuması: TimeEntry başlatmada atanan kişiyi `GetActiveByInstanceIdAsync ?? GetFirstByInstanceIdAsync` ile tek görevden
      okur (`TimesheetApprovalService.cs:200-201`); `AssigneeRef` Guid değilse atanan boştur (`:202`). Hafta işaretleri tek açık görevden
      (`ApprovalWeekFacts.cs:64-66`).
    - Görev başına iptal: TimeEntry geri çekmesi açık (`WaitingApproval` / `WaitingEvidence` / `Escalated`) görevleri listeler ve her
      birine ayrı `CancelWorkflowTaskCommand` gönderir; biri başarısızsa `false` (`TimesheetApprovalService.cs:248-271`); örnek karara
      bağlanmışsa `false` (`:239-244`). Tasks aynı deseni izler (`TaskApprovalService.cs:360-391`, liste `:418-422`, süzgeç `:419`).
      Yetim taraması da görev başına iptal eder; başarısızlıkta sonuç gerekçe kodudur (`SweepWorkflowOrphansHandler.cs:76-101`). Üçü de
      `AllowEscalated: true` gönderir.
    - Motor: kapalı görevde iptal 409 (`WorkflowTaskTransitionSupport.cs:674-677`); genel uç eskale görevi iptal etmez (`:679-682`).
    - Çıkarımlar (FU05 kurallarıyla): paralel v2 örnekte (a) ilk iptal örneği ve kardeşleri kapatır, ikinci komut 409 alır ve tüketici
      geri çekmeyi başarısız sayar (örnek kapanmış olsa da); (b) atanan ve hafta işaretleri adaylardan yalnız birini gösterir; (c) rol
      adımında `AssigneeRef = role:{RoleId}` Guid değildir → atanan boş; (d) `when` içeren v2 tanım genel başlatmada 400 alır (AA-14) →
      TimeEntry haftası `Draft` kalır (`:181-186`). Kiracı yöneticisinin bu şablonlara yeni sürüm yayımlayıp yayımlayamadığı ölçülmedi.
  - **Eskale görev (F-3).** `IsDecidable` `Escalated` durumlu görevi açık sayar (`WorkflowTaskTransitionSupport.cs:894-895`); paralel
    adımda kardeş kapanışı böyle bir görevi de kapatır. Eskalasyonun görev durumunu yazan satırı bu oturumda yeniden okunmadı.

- r5 ölçümleri (origin/main `e4b57133f`; X-1…X-3 ve inceleme F-1…F-3 için):
  - **Tasks inceleme (`task-review`, inceleme F-1).** `TaskReviewService` genel başlatma komutunu süreç içinden çağırır
    (`TaskReviewService.cs:289-322`, şablon kimliğiyle, `TemplateCode: null` `:291`); şablon kodu seçenektir, varsayılan `task-review`
    (`:142`), nesne türü `task-review` (`:178`); şablonu kendisi `SchemaVersion: "1.0"` ile yayımlar (`:530-534`). Geri çekme açık
    (`WaitingApproval` / `WaitingEvidence` / `Escalated`) görevleri listeler (`:467-470`) ve her birine ayrı `CancelWorkflowTaskCommand`
    gönderir (`:424-436`, `AllowEscalated: true` `:436`, görev başına anahtar `task-review-cancel:{görevId}` `:432`); ilk başarısız komutta
    `false` döner ve bağ korunur (`:438-443`). Yetim taraması bu türü de tarar (`SweepWorkflowOrphansHandler.cs:52-53`). Sonuç: TimeEntry /
    Tasks onayıyla aynı risk → yasağa girdi (CT kararı r5).
  - **Tasks iş talebi (`task-upward-request`).** `TaskUpwardRequestService` yalnız başlatır (`:90-144`; genel başlatma `:102-125`; şablon
    kodu seçenek, varsayılan `task-upward-request` `:50`; nesne türü `task-request` `:65`; `SchemaVersion: "1.0"` `:207`). Bağ yalnız
    görev oluşturulurken yazılır (`CreateTaskItemHandler.cs:497-501`) ve yalnız eşleyicide okunur (`TaskItemMapper.cs:130`); iptal
    komutu gönderen yol yok (Platform'da `CancelWorkflowTaskCommand(` çağıranlar: TimeEntry, Tasks onay, Tasks inceleme, yetim taraması,
    API denetleyicisi); yetim taraması bu türü taramaz (`:52-53`). Sonuç: X-2'nin iki riski oluşmaz → dışarıda (CT kararı r5).
  - **TimeEntry doğrulaması.** `TimesheetApprovalService.cs:239-244` (r4 incelemesinde doğrulanmamıştı): örnek kapalıysa `false`;
    `:248-271` görev başına iptal döngüsü, ilk başarısızlıkta `false` (`:267-270`).
  - **MDM şablonları (X-1).**
    - Güvenilir yol: MDM istemcisi yalnız güvenilir iç uçları çağırır (`PlatformProductIdentityWorkflowClient.cs:16-20`). Şablon kodları
      MDM yapılandırmasındadır (`Diten.MdmService.Api/appsettings.Development.json:22` GP kimlik, `:30` GSKU kimlik, `:37` GSKU düzeltme,
      `:40` GSKU emeklilik talebi, `:44` LSKU kimlik, `:51` LSKU emeklilik talebi, `:55` kalem etkinleştirme); seçenek sınıfları
      `ProductIdentityWorkflowOptions.cs:11`, `GlobalProductCorrectionWorkflowOptions.cs:10`, `GlobalProductRetirementRequestWorkflowOptions.cs:10`,
      `FirstGskuIdentityWorkflowOptions.cs:11`, `GskuCorrectionWorkflowOptions.cs:10`, `GskuRetirementRequestWorkflowOptions.cs:10`,
      `LskuIdentityWorkflowOptions.cs:10`, `LskuRetirementRequestWorkflowOptions.cs:10`, `ItemActivationWorkflowOptions.cs:14` (hepsi
      `Diten.MdmService.Api/Configuration/`). GP düzeltme ve GP emeklilik talebi akışları GP kimlik şablonunu da yapılandırmalarına alır
      (`Program.cs:118-140`); kendi kodları geliştirme yapılandırmasında yok.
    - Platform bağ doğrulayıcısı: `ServiceName` yalnız `Diten.MDM` (`ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs:79`), `Audience`
      yalnız `TRUSTED_WORKFLOW_CONSUMER` (`:80`), `TemplateId` ve `TemplateCode`'dan tam olarak biri (`:82`). Kayıt `Program.cs:233`.
    - Genel yol: rakip ürün önerisi onayı, şablon kodu `Mdm:CompetitorProposals:Workflow:TemplateCode`, varsayılan `MDM-COMP-PROPOSAL`
      (`ConfigurationMdmApprovalSettings.cs:12-15`, `WorkflowApprovalCore.cs:30`); nesne türü `mdm.competitor-proposal` (`:41-42`); MDM
      onay çekirdeği nesne türünü `mdm.*` diye yönlendirir (`:10-11`); başlatma `POST /api/v1/workflow/instances` (`GatewayWorkflowClient.cs:80`,
      aday göndermez `:62-63`). Geri çekme ilk açık görevi seçip tek iptal gönderir (`WorkflowApprovalCore.cs:288-303`); karar `tasks/mine`'daki
      ilk açık görevle verilir (`:366-392`); uzlaştırma onaylayanı son `ActionedBy`'dan okur (`:641-645`). Çıkarım: bu yol güvenilir kanıt
      bağı taşımaz ama X-1 bütün MDM şablonlarını kapsar → kümeye girdi (CT kararı r5).
  - **Arayüzler ve sahteler (X-3, F-2).** `IApprovalRoleDirectory` iki üyeli (`IApprovalRoleDirectory.cs:5-12`); uygulamalar:
    `AuthServiceApprovalRoleDirectory.cs:10`, `DocumentApprovalRouteTests.cs:596`, `:627`. `ILineManagerResolver` tek üyeli
    (`ILineManagerResolver.cs:39-42`); uygulamalar `LineManagerResolver.cs:18`, `W5Fix2InternalDispatchMongoTests.cs:368`; kayıt
    `DependencyInjection.cs:322`, `TimeEntryModuleRegistration.cs:34`. `ITrustedWorkflowStartAuthorizationPolicy` tek üyeli
    (`ITrustedWorkflowStartAuthorizationPolicy.cs:3-6`); uygulamalar `ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs:7-8`,
    `TrustedWorkflowStartAuthorizationTests.cs:107`, `:112`; tek tüketici `StartTrustedWorkflowInstanceHandler.cs:12-16`, `:27-33`. Kaydı
    kopyalayan testler `PlatformContainerValidationTests.cs:132-133`, `:784-785`, `DependencyInjectionSmokeTests.cs:40-41`. Moq /
    NSubstitute ile bu arayüzlerden sahte üreten satır bulunmadı (`git grep`). `PublishWorkflowDefinitionHandler` kurucusu isteğe bağlı
    parametrelerle biter (`:31-43`).

- r6 ölçümleri (origin/main `e4b57133f`; inceleme F-1…F-3 için; tam gövdeler `git show` ile okundu):
  - **Koordinatör (F-1).** `IWorkflowInstanceStartCoordinator` tek üyeli: `StartAsync(request, serviceClientId, delegatedMakerUserId,
    correlationId, ct = default)` (`IWorkflowInstanceStartCoordinator.cs:5-12`); `ServiceName` / `Audience` yok. İşleyici `IsAuthorized`'ı
    sorar, sonra koordinatörü aynı beş argümanla çağırır (`StartTrustedWorkflowInstanceHandler.cs:27-47`). Sahteler:
    `ItemActivationTrustedStartAuthorizationTests.cs:114-127` (`RecordingCoordinator`, beş parametreli `StartAsync`),
    `TrustedWorkflowStartAuthorizationTests.cs:22`, `:37` (Strict Moq), `:38-40` (`Setup(value => value.StartAsync(...))` ifade ağacı).
    Koordinatör kurucusu isteğe bağlı üç parametreyle biter (`WorkflowInstanceStartCoordinator.cs:35-45`); kayıt
    `DependencyInjection.cs:387-388`; doğrudan kuran testler `TrustedWorkflowCancellationMongoTests.cs:251-253`,
    `TrustedWorkflowTerminalDecisionEvidenceMongoTests.cs:306-313` (yedi konumsal argüman). Şablon `:85`'te, etkin sürüm `:100`'de
    çözülür; `WorkflowTemplate.TemplateCode` zorunlu alandır (`WorkflowTemplate.cs:14`).
  - **CRM (F-2).** Tek istemci `GatewayClaimWorkflowClient` (`IClaimWorkflowClient`, `IWorkflowDecisionClient`; `:22`): genel başlatma
    `:52-105` (`POST /api/v1/workflow/instances` `:80`; kullanıcının `Authorization` ve `X-Tenant-Id` başlıkları `:304-321`); örnek
    görevleri `GET /api/v1/workflow/tasks` (`:142-169`); tek görev iptali `:171-186`; `tasks/mine` `:190-212`; karar `:214-233`. Başlatma
    sonucu eşlemesi: 401 / 403 → `Forbidden`, 404 ve şablon nedenleri → `TemplateMissing`, 5xx → `Unavailable`, öteki 4xx (409 dahil) →
    `Rejected` (`:94-103`). Başlatma çağrıları: `WorkflowApprovalCore.cs:168` (itiraz yanıtı, ziyaret kanıtı istisnası, fiyat listesi,
    fiyat kuralı), `PreOrderApprovalService.cs:77`, `ClaimReviewHandlers.cs:136`, `:274`, `KnowledgePathReviewHandlers.cs:140`,
    `RegulatoryTextLifecycle.cs:198` (`git grep "new ClaimWorkflowStartRequest("`). Kodlar ve nesne türleri §8.6.5 CRM alt tablosunda.
    Tek görev varsayımı: Revizyon 6 notu (satırlarıyla).
  - **Inventory (F-2).** Tek istemci `GatewayWorkflowClient` (`IQuarantineWorkflowClient`): genel başlatma `:51-98` (`:76`); `tasks`
    `:142-154`; tek görev iptali `:156-163`; şablonu kendisi oluşturur ve yayımlar (`:165-210`). Başlatan tek yol karantina kararı onayı
    (`QuarantineWorkflow.cs:39-80`; kod `INV-QUARANTINE-RELEASE`, `QuarantineContract.cs:17`; nesne türü `quarantine.decision`,
    `QuarantineWorkflowPort.cs:88`; tanım tek adımlı v1, `:86-94`). Geri çekme `WorkflowHandlers.cs:121-145`; uzlaştırma
    `QuarantineWorkflow.cs:215-276`.
  - **Öteki genel başlatıcılar.** `git grep "api/v1/workflow" origin/main -- 'services/*/src/*.cs'` Platform dışında yalnız CRM, Inventory
    ve MDM dosyalarını buldu.
  - **Rol dizini (F-3).** `AuthServiceApprovalRoleDirectory.ResolveAsync`: boş kiracı / boş anahtar / boş ad listesinde Auth'a gitmeden
    boş sözlük (`:33-38`); 2xx dışı her yanıtta boş sözlük (`:49-52`); `null` gövdede boş sözlük (`:54-59`); taşıma, zaman aşımı, JSON
    ve içerik türü hatasında boş sözlük (`:65-68`); aynı ada iki satırda `ToDictionary` `ArgumentException` fırlatır, filtre onu yakalamaz
    (`:55-58`, `:65`). Seçenek bölümü `AuthService` (`AuthServiceOptions.cs:5`, `DependencyInjection.cs:115`).

### 19.3 Ölçülmeyenler

- Üretim / dev veride `SchemaVersion` metinleri ve v2 metnine eşit eski satır olup olmadığı.
- (r2'de ölçüldü: `WorkItemActor` rol kimliği taşımıyor.) Rol kimliklerini aktöre taşımanın yükü ve sahipliği (T-12).
- Tüketicilerin (MDM, Treasury) "inconsistent" yanıtında kaydı gerçekten serbest bırakıp bırakmadığı. Bu yalnız kanıt handler'ının
  yorumundan biliniyor (`:108-116`); tüketici kodu okunmadı.
- (r3'te ölçüldü: `SlaEscalationRule` kaynağı ve ömrü, §8.6.4.)
- (r4'te MDM için ölçüldü, §19.2 r4 ve §8.6.5: preflight, iptal kanıtı ve terminal kanıttaki görev kimliği / görev durumu bağı.) Hâlâ
  ölçülmeyen: Treasury'nin bu alanları nasıl okuduğu; MDM öteki işlemcilerinin gövdeleri (yalnız `git grep` satırları); MDM karantinasının
  nasıl çözüldüğü; MDM'nin ve Treasury'nin ortam yapılandırmalarındaki bağ girişleri.
- (r5) Ortam yapılandırmalarında MDM'nin rakip ürün önerisi şablon kodu (`Mdm:CompetitorProposals:Workflow:TemplateCode`) ve Tasks
  şablon kodları; Treasury'nin güvenilir başlatmayı bugün nasıl bağladığı (doğrulayıcı yalnız `Diten.MDM` kabul eder, `:79`; Treasury
  kodu okunmadı); GP düzeltme / GP emeklilik talebi akışlarının hangi Platform şablonunu başlattığı (yapılandırma `Program.cs:118-140`
  okundu, fabrika gövdeleri okunmadı); MDM'de başka genel başlatmalı akış olup olmadığı (`api/v1/workflow` araması yalnız
  `GatewayWorkflowClient.cs`'i buldu; onay çekirdeğine bağlı başka tür yalnız `CompetitorProposal`, `WorkflowApprovalCore.cs:41`).
- (r6; r5'te yalnız MDM / Platform içi tüketiciler ölçülmüştü, CRM ve Inventory ölçülmemişti — inceleme F-2. r6'da ölçüldü, §19.2 r6.)
  Hâlâ ölçülmeyen:
  - CRM ve Inventory'nin ortam yapılandırmalarındaki şablon kodları (yalnız kod varsayılanları ve CRM `appsettings.json`'daki claim
    bölümü okundu); Platform listesine hangi ek kodların yazılacağı bu ölçüme bağlıdır.
  - CRM şablonlarını kuran W3-CFG / W6-CFG adımlarının hangi şema metniyle ve kaç adımla yayımladığı.
  - CRM'in olay yolu (tamamlanma olayının `completedBy`'ı nasıl doldurduğu) ve claim / bilgi yolu / düzenleyici metin uygulayıcılarının
    gövdeleri (yalnız `WorkflowApprovalCore`, `PricingApproval` ve `PreOrderApprovalService` uzlaştırması okundu); Inventory olay kutusu
    (`IQuarantineEventInbox`) ve `QuarantineOutcomeApplier`'ın dört göz denetiminin gövdesi.
  - (r6b, DD-3) `role:` adımının CRM / Inventory'de yukarıdaki okunmayan gövdelerdeki etkisi. Ölçülen üç tek görev varsayımını bozmadığı
    ölçüldü (Revizyon 6b gerekçesi). Rol adımında görevin `AssigneeRef`'i `role:{RoleId}` olabilir (§8.4); CRM claim adım listesi bu alanı
    yalnız gösterir (`ClaimReviewHandlers.cs:481`), Inventory okumaz (`services/Diten.InventoryService/src` araması).
  - C# dışı tüketiciler (betikler, ön yüz) ve `services/*/src` dışındaki kod: arama yalnız `services/*/src/*.cs`'i kapsadı.
  - Auth'un `internal/roles/resolve` ucunun aynı ada iki satır döndürüp döndüremediği (§8.4 istisnası).
- Güvenilir tüketicilerin `context` gönderen istemci kodu ve 400 `WORKFLOW_TRUSTED_START_INVALID` / `WORKFLOW_CONTEXT_INVALID`'i nasıl
  işlediği (tüketici kodu okunmadı).
- 32 eşzamanlı kararın gerçek Mongo replika kümesinde süre ve deneme dağılımı (AC-29 e ölçer).
- `ix_approval_tasks_tenant_instance_status`'un sayım okumasına yetip yetmediği.
- Tüketicilerin (güvenilir: Treasury, MDM; genel başlatma: TimeEntry, Tasks — r4) 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`'ı ve yeni 400 kodlarını nasıl işlediği
  (MDM'nin 409'u karantinaya aldığı yalnız koordinatör yorumundan, `WorkflowInstanceStartCoordinator.cs:739-741`). r6: CRM ve Inventory
  için başlatma 409'unun işlenişi ölçüldü (§19.2 r6, Revizyon 6); MDM, TimeEntry ve Tasks için ölçülmedi.
- `GET instances/{id}/history` okuyan tüketicilerin yeni `StepSkipped` eylem değerine toleransı.
- Gateway'de `api/v1/workflow/**` kapsamı (değişiklik olmadığı için gerekmedi).
- RESX parite testinin Workflow resx'inde 7 dili zorunlu kılıp kılmadığı.
- Hiçbir build ve test koşulmadı.

### 19.4 Çıkarımlar

- Bugünkü çok adaylı adım zaten "any / ilk yanıtlayan" davranışıdır (`DecidingPrincipals`, `:903-908`); `any` modu yeni kod değil, ad
  verilmiş bugünkü davranıştır.
- Paralel sayımın doğal sıraya sokma noktası örnek belgesidir: her karar örneği günceller; sürüm kontrolü kaybedeni yeniden okumaya zorlar.
- (r6) CRM'in görevler ayrılığı (yazar, son düzenleyen, gönderen) yalnız son onaylayana bakar; Inventory onaylayanı ve imza kimliğini
  yalnız son karar satırından okur (§19.2 r6). CRM'de bu, bugünkü çok adımlı v1 tanımda da önceki adımların onaylayanlarını CRM
  denetiminin dışında bırakır (Platform yalnız başlatanı dışlar); FU05'in tek görevli çok adımlı v2 sürümü aynı riski taşır, yasak
  yalnız aday başına görevi (`decision`) ve `role:`'u kapatır. Değişiklik tüketici sahiplerinin işidir (bilgi notu).

## 20. Follow-up Items

- Kaynak modüllerin tanımlarını v2'ye taşıması (D-27'yi doğuran süreçler: Procurement / Finans eşikleri) — her biri kendi paketiyle.
- Rol üyelerine bildirim (Auth üye listesi ucu gerekir — Auth sahibi Ali; bugün gerekmez).
- WF-TPL-01 (Treasury şablonları) v2 özelliklerini kullanacaksa paket eki.
- PR #49 (MOD-0023-FU01) birleşirse `WorkflowModels.cs` çatışması — onun sahibinde.
- v2 tanıma geçen güvenilir tüketicinin, iptal ve terminal kanıttaki `ApprovalTaskId`'nin bildiği görevden farklı olabileceğini ve
  preflight'taki görev durumunun karara bağlı olabileceğini işlemesi (BB-3, CC-1; §8.6.5, §8.6.6) — tüketicinin kendi paketi. MDM için
  ileride MDM'de ayrı iş (X-1): bağ gevşeyince ilgili bağ girişinde `MultiTaskEvidenceReady = true` aynı değişiklikle yazılır; genel
  başlatmalı MDM şablonu için kümeden çıkarma da aynı işin parçasıdır.
- TimeEntry / Tasks onay / Tasks inceleme / yetim taramasının çok görevli örneğe toleransı (görev başına iptal döngüsü, tek görev okuması;
  ör. örnek zaten iptalse geri çekmeyi başarı saymak) — **Ali'nin sonraki işi** (X-2). O iş gelene kadar AC-53 yasağı kalır; yasağın
  kaldırılması o işle aynı değişiklikte yapılır (kümeden satır çıkarma).
- `task-upward-request`'in kümeye alınması — Ali isterse (r5 CT kararıyla dışarıda; Ali'ye bilgi).
- (r6) CRM onay akışlarının ve Inventory karantina onayının çok görevli örneğe toleransı (onaylayanların hepsine görevler ayrılığı / dört
  göz ve imza; tur başına birden çok karar kaydı; eskale kardeşte geri çekme) — CRM ve Inventory sahiplerinin işi. O iş gelene kadar
  AC-53 (g)…(j) yasağı kalır; kaldırılması o işle aynı değişiklikte yapılır (kümeden satır çıkarma). Ön siparişte başlatma reddinin 503
  "ulaşılamadı" diye gösterilmesi (`PreOrderApprovalService.cs:84-93`) CRM sahibine bilgi olarak gider; FU05 değiştirmez.
- (r6) CRM ve Inventory ortam yapılandırmalarındaki şablon kodlarının ölçülüp Platform listelerine (`CrmTemplateCodes`,
  `InventoryTemplateCodes`) yazılması — DL-3 kabulünden önce (§24).
- ~~Genel iptalde eskale kardeş (T-21) kararından sonra AC eki (AC-30 / AC-41).~~ r6b: yapıldı (DD-8; AC-30 eki, S-30c…S-30e).
- Sürüme bağlı SLA kuralları (bugün kurallar şablon başınadır ve her yayında yeniden yazılır, §8.6.4) — gerekirse ayrı takip işi.
- Güvenilir iptal satırının ters alan kullanımının (`TrustedWorkflowCancellationCoordinator.cs:173-176`) düzeltilmesi — kanıt ve tüketici
  etkisi ölçülmeden yapılmaz; gerekirse ayrı takip işi.
- Görev açıkken adayın uygunluğunu yitirmesini algılama (§2.2) — gerekirse ayrı takip işi.
- Rol silinip yeniden oluşturulunca açık görevlerin yeniden bağlanması (§8.4) — gerekirse ayrı takip işi.

## 21. Audited Events

Servisin denetim altyapısı **bugün var**: `platform-merkezi` (yol a) ve `is-akisi-gecis-gunlugu` (yol c), ikisi de kabul edilmiş
(`tests/architecture/audit-ledger/Diten.Platform.md:12`, `:15`). Workflow K2 sınıfında sayılmadı (origin/main aynı dosya `:201`, "K2 borcu" notu); kayıt
yazılamazsa işlemin durması bu FU'da K2 gereği değil, bugünkü işlem içi günlük yazımı korunur. Bu FU yeni yazma komutu eklemez; aşağıdaki
mevcut komutların davranışı değişir (AUD-001 geçiş kuralı gereği hepsi tabloda).

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| PublishWorkflowDefinitionCommand | `workflow.definition.published` (yeni, CT önerisi) | WorkflowTemplateVersion | a (T-9 evetse; hayırsa "Bilinen borç"ta kalır) | AfterState: TemplateId, VersionNumber, SchemaVersion, DefinitionSchemaLevel, tanım özeti (JSON değil); r4: tüketici bağı reddi (400, CC-1) sürüm ve olay yazmaz; r5: tek görev şablon kümesi reddi (400, X-1 / X-2) ve rol dizinine ulaşılamama (503, X-3) de yazmaz; r6: CRM / Inventory satırlarının reddi ve genişleyen 503 durumları (F-2, F-3) de yazmaz | — |
| StartWorkflowInstanceCommand | geçiş günlüğü `Start` (+ kardeş `Start`; AA-14 gereği `StepSkipped` yok) | WorkflowInstance, ApprovalTask | c (`is-akisi-gecis-gunlugu`) | aktör, durum, adım; bağlam yok (genel başlatma `context` kabul etmez, r3 F-8); r5: tek görev şablon kümesi reddi (409) satır yazmaz | — |
| StartTrustedWorkflowInstanceCommand | geçiş günlüğü `Start` (+ `StepSkipped`, kardeş `Start`) | WorkflowInstance, ApprovalTask | c (Dolaylı, `IWorkflowInstanceStartCoordinator`) | aktör, durum, adım; `RoutingContextHash` (değer değil); satır sırası §8.5.1; r6: tüketici bağı reddi (409, şablon düzeyi ya da politikasız koordinatör) satır yazmaz | — |
| ApproveWorkflowTaskCommand | `workflow.task.approve` + günlük `Approve` (+ `StepSkipped`, kardeş `Cancel`) | ApprovalTask | a + c | görev / örnek önceki → sonraki durum, sayım, kardeş iptalleri; r3'ün yeni 409'ları (F-2, F-6) satır yazmaz | — |
| RejectWorkflowTaskCommand | `workflow.task.reject` + günlük `Reject` (+ kardeş `Cancel`) | ApprovalTask | a + c | aynı; adımı bitirmeyen ret (AA-15) de satır yazar | — |
| DelegateWorkflowTaskCommand | mevcut olay + günlük `Delegate` | ApprovalTask | a + c | yeni ret yolu (403 rol, 409 bir kişi bir oy) yazmaz | — |
| RequestInfoWorkflowTaskCommand | mevcut olay + günlük `RequestInfo` | ApprovalTask | a + c | rol kontrolü eklenir | — |
| CancelWorkflowTaskCommand | mevcut olay + günlük `Cancel` (+ kardeş `Cancel`) | ApprovalTask, WorkflowInstance | a + c | kardeş iptalleri | — |
| RunWorkflowEscalationsCommand | günlük `Escalate` / `Timeout` (+ kardeş `Cancel`) | ApprovalTask, WorkflowInstance | c (Dolaylı, `WorkflowTerminalTransitionWriter`) | görev başına; zaman aşımında kardeş kapanışı (§8.6.4) | — |
| CancelTrustedWorkflowInstanceCommand | geçiş günlüğü `Cancel` (+ kardeş `Cancel`) | ApprovalTask, WorkflowInstance | c (Dolaylı, `ITrustedWorkflowCancellationCoordinator`; origin/main `audit-ledger/Diten.Platform.md:48`) | v2 örnekte örnek düzeyi çözüm (BB-3): bütün açık görevlerin kapanışı, kapanış görevi; satır sırası ve alanlar §8.6.7 | — |

Kayda yazılmayacak: bağlam değerleri (tutar, öznitelik metinleri) — yalnız `RoutingContextHash` ve anahtar adları; tanım JSON'u — yalnız
özeti. Parola / token / özel nitelikli veri yok. Reddedilen kararlar (403 / 409) bugünkü gibi `AuditBehavior` ile "denendi" olarak
(yol a) kayda girer; geçiş günlüğüne satır yazılmaz (ölçüm: ret yolları `Response.Fail` döner, günlük yazmadan).

## 22. Record Codes

Yeni kayıt türü yok; görünen kod üretilmez (RCS-001 kapsamı dışında).

## 23. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek: tanım şeması v2 (katı yayın, dilim başına izinli küme, v1 aynen) + başlatma bağlamı (yalnız güvenilir; genel başlatmada 400; güvenilir ayrıştırıcı; değişmez; parmak izi) + yayın denetimi | Owned Objects, Entity Fields, Şema sürümü (DL-1), Başlatma bağlamı (DL-1), Validation Rules, Failure Path to Verify, Authorization Convention, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | `manager:requester[:n]`, n ∈ 1…3 (döngü güvenli, en fazla 32 koltuk, başlatan atlanır, kökte 409; `:n > 1` koltuktan başlayan varsayılan arayüz yöntemiyle, X-3) | Runtime Constraints, Validation Rules, Failure Path to Verify | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | `role:{kod}` (karar anında canlı üyelik, 403, yayında 503 ayrımı — X-3, Görev Merkezi gösterimi) + TimeEntry / Tasks şablonlarında `role:` yasağı (X-2); r6b, DD-3: CRM ve Inventory şablonlarında `role:` serbest (AC-53 (k)) | Runtime Constraints, Validation Rules, Failure Path to Verify, Authorization Convention | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | `when` koşulu (yalnız güvenilir başlatma, AA-14) + `step_skipped:condition` kaydı | Runtime Constraints, Validation Rules, Failure Path to Verify, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-5 | `decision.mode` (all / any / quorum(n); BB-1), aday başına görev (en fazla 32), sürümlü sayım ve yeniden deneme, imkânsızlık reddi (AA-15), kardeş iptali, zaman aşımı (BB-2), güvenilir kanıt (kota sayımı) / örnek düzeyi güvenilir iptal (BB-3), tüketici bağı kapısı (CC-1, X-1: MDM'nin bütün şablonları), TimeEntry / Tasks şablonlarında `decision` yasağı (X-2; r6: CRM ve Inventory şablonlarında da), Görev Merkezi projeksiyonu, görev başına SLA | Runtime Constraints, Entity Fields, Failure Path to Verify, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-6 | isteğe bağlı, ayrı onay: tasarım ekranı alanları ve etiketleri | Layout & Shell Contract, Frontend File Contract | E4 | plan kimliği yok | plan satırı yok |

"Runtime Constraints" girdisinin dilime düşen alt bölümleri (alt başlık adları virgül taşıdığından sütunda değil burada; r6c, yalnız biçim):
DL-2 §8.3 Talep edenin yöneticisi `manager:requester[:n]` (DL-2, U-3); DL-3 §8.4 Rol onaycısı `role:{kod}` (DL-3, U-2) ve §8.6.5
İptal, delege ve güvenilir tüketici sözleşmesi (tek görev şablon kümesi); DL-4 §8.5 Koşul `when` (DL-4, U-4); DL-5 §8.6 Paralel ve
n'de m (DL-5, U-5).

DL-2…DL-6 DL-1'e dayanır (v2 şeması ve bağlam). DL-2, DL-3, DL-4 birbirinden bağımsızdır; DL-5 DL-3'ün "rol yalnız `decision` yazılmamış adımda" kuralını
(BB-1) kullanır (DL-3'ten önce gelirse `role:` yayında henüz tanınmaz, kural kendiliğinden tutar). Plan hizalaması: plan satırı bu oturuma
verilmedi; plan dosyası depoda değil → "plan satırı yok" (`module-pack-standard.md` §16). Teslim: MOD-0023 sahibinin WP'si; her dilim
ayrı WP, paketin tamamı tek WP'ye verilmez. Her dilim v2 izinli kümesini kendi alanıyla, kendi çalışma zamanı koduyla aynı
değişiklikte genişletir (§8.1.2, AC-47).

## 24. Dilim kapıları ve bağlı kararlar

Paket onaylanmadan (künye `approved` / `ready-for-dev` + r6 için CT-APR-02 + CT-APR-01) hiçbir dilim başlamaz.

| Dilim | Başlamadan kapanması gereken | XMC-001 | AC | Sabotajlar |
|---|---|---|---|---|
| DL-1 | WF-S17-DL2 kabulü (T-10); T-4, T-5, T-6 (v2 metni), T-9 | yok | AC-1…AC-9, AC-47, AC-50, AC-40…AC-42 | S-1, S-1b, S-2, S-2b, S-3…S-9, S-4b, S-47, S-50a…S-50c, S-40, S-41 |
| DL-2 | DL-1; T-8. `:n > 1` kapısı **açıldı** (r5: T-3, X-3 ile kapandı). | X-3 karşılandı (Ali onayı): `ILineManagerResolver` / `LineManagerResolver` yalnız varsayılan arayüz yöntemi (MOD-0288 / PLT-NOTIFY kökenli kod); `W5Fix2InternalDispatchMongoTests.cs:368` sahtesi değişmez | AC-10…AC-16, AC-47, AC-54, AC-40 | S-10…S-16, S-13b, S-14b, S-14c, S-54b, S-54c |
| DL-3 | DL-1; T-2 **kapandı** (r5, X-3); T-12 (ölçüm: aktör rol kimliği taşımıyor, §8.4); rol yalnız `decision` yazılmamış adımda (T-16, BB-1 ile kapandı); TimeEntry / Tasks şablonlarında `role:` yasağı aynı değişiklikte (X-2, AC-53 (a)); r6b, DD-3: CRM ve Inventory şablonlarında `role:` serbest; `role:` kabulüyle aynı değişiklikte bu serbestliği koruyan AC-53 (k) (S-53j); CRM / Inventory ortam şablon kodlarının ölçülüp Platform listelerine yazılması (§20) | X-3 karşılandı (Ali onayı): `IApprovalRoleDirectory` / `AuthServiceApprovalRoleDirectory` yalnız varsayılan arayüz yöntemi (DocumentManagementApproval kodu; `DocumentApprovalRouteTests.cs:596`, `:627` sahteleri değişmez); Auth'a yeni uç yok. T-12'de `WorkItemActor` eklemeli `RoleIds` gerekirse Görev Merkezi sahibine (sahiplik ölçülmedi). TimeEntry / Tasks dosyalarına dokunulmaz (yalnız sabit ve seçenek okunur); r6: CRM / Inventory dosyalarına dokunulmaz (değerler Platform'da sabit), sahiplerine bilgi | AC-17…AC-22, AC-46, AC-47, AC-53 (a), (c), (d), (f), (k), AC-54, AC-40 | S-17…S-22, S-17b, S-17c…S-17e, S-46, S-53a, S-53b, S-53d, S-53e, S-53j, S-54a |
| DL-4 | DL-1; T-6, T-7 (T-15, AA-14 ile kapandı) | yok | AC-23…AC-27, AC-43, AC-47, AC-49, AC-40, AC-41 | S-23…S-26, S-27a, S-27b, S-43, S-49a…S-49c, S-41 (r4: `StepSkipped` satırında yinelenir) |
| DL-5 | DL-1 (T-13, T-14, T-16, T-17 kapandı: AA-15, BB-2, BB-1, BB-3); T-21 (genel iptalde eskale kardeş) **kapandı** (r6b, DD-8 sahip kararı: 409 `WORKFLOW_TASK_INVALID_STATE`; AC-30 eki). **CC-1 / X-1 kapısı:** çok görevli v2 tanım hiçbir MDM şablonuna bağlanamaz (güvenilir bağlar ve genel başlatmalı MDM şablonu); DL-5 bu kuralı kendi içinde zorlar (§8.6.5, AC-52). **X-2 kapısı:** TimeEntry / Tasks onay / Tasks inceleme şablonlarında `decision` yasağı aynı değişiklikte (AC-53 (b), (e)). **r6 kapıları:** CRM / Inventory şablonlarında `decision` yasağı ve genel başlatmada nesne türü denetimi aynı değişiklikte (AC-53 (g)…(j)); koordinatöre sona isteğe bağlı politika parametresi, şablon düzeyi başlatma denetimi (AC-52 (i), (j)). T-18 ve T-19 kapandı (X-1, X-2). | Ali'ye açık soru yok. FU05 MDM, TimeEntry / Tasks, CRM ve Inventory kodlarına dokunmaz; PR #49 dosyalarına dokunmaz. Politika arayüzü yalnız tek varsayılan arayüz yöntemi (`TrustedWorkflowStartAuthorizationTests.cs:107`, `:112` sahteleri değişmez); r6: `IWorkflowInstanceStartCoordinator` ve `StartTrustedWorkflowInstanceHandler` değişmez (`ItemActivationTrustedStartAuthorizationTests.cs:114`, `TrustedWorkflowStartAuthorizationTests.cs:22-37` değişmez) | AC-8b, AC-28…AC-37, AC-44, AC-45, AC-47, AC-48, AC-51, AC-52, AC-53 (b)…(k) ((k) r6b: DL-3 ölçümü yinelenir), AC-54, AC-40, AC-41 | S-8b…S-8e, S-28…S-36, S-29b, S-29c, S-30b, S-30c…S-30e (r6b, DD-8), S-37a…S-37h, S-44, S-45, S-51, S-48h, S-41b, S-52a…S-52j (S-52e iki koşu), S-53a…S-53c, S-53e…S-53j (S-53i ve S-53j iki koşu), S-54d, S-54e, **S-40 ve S-41 (r4, F-3: yinelenir — kardeş okuması ve kardeş `Cancel` satırı DL-5'te doğar)** |
| DL-6 | DL-1…DL-5'ten ilgili olanlar; ayrı onay; brief + mockup; T-11 | yok | AC-38, AC-39 | — (ölçüm) |

## 25. Açık kararlar (TBD)

| # | Soru | CT önerisi / durum | Kim |
|---|---|---|---|
| T-1 | Auth'a rol üyesi listeleme ucu eklensin mi? | **Kapandı (AA-16, 2026-12-02): hayır.** Sonuç: rol adımında başlatma anında "uygun onaycı var mı" denetlenemez; rol üyelerine bildirim gitmez; rol aday başına görevli adımda kullanılamaz. | — |
| T-2 | Auth erişilemezken yayında 503 / kararda 403 ayrımı için `IApprovalRoleDirectory`'ye eklemeli yöntem ("ulaşılamadı ≠ üye değil") eklensin mi? | **Kapandı (X-3, Ali, 2026-12-02): evet, varsayılan arayüz yöntemi olarak.** Auth "rolde değil" ile hatayı zaten ayırır; yalnız Platform istemcisi değişir; Auth'a uç yok. Yayında 503, kararda 403 (öneri aynen). İmza §8.4; AC-17, AC-54. Şart: mevcut sahteler (`DocumentApprovalRouteTests.cs:596`, `:627`) değişmeden derlenir. | — |
| T-3 | `manager:requester:n` (n > 1) nasıl çalışsın? | **Kapandı (X-3, Ali, 2026-12-02): onaylandı.** n ∈ 1…3; `ILineManagerResolver`'a koltuktan başlayan varsayılan arayüz yöntemi (mevcut yöntem değişmez); süreç içinde koltuk verisiyle çalışır, Auth'a uç yok. İmza §8.3; AC-14, AC-54. Şart: `W5Fix2InternalDispatchMongoTests.cs:368` sahtesi değişmeden derlenir. | — |
| T-4 | `RoutingContext` hangi biçimde saklansın? | Kanonik JSON metni + özet (sorgulanmaz; özet sabit). | CT |
| T-5 | Alan adı `context` mi `routingContext` mi olsun? | `routingContext` (mevcut `displayContext` ile karışmasın). **r2'de daraltıldı (F-16):** bağlam değerleri hiçbir API yanıtında dönmez; `GET instances/{id}` yalnız `routingContextHash` ve anahtar adlarını döner. Değerler yalnız koşul değerlendirmesi için saklanır. **r3:** alan yalnız güvenilir başlatmada kabul edilir (F-8). | sahip (ad) |
| T-6 | v2 metni ne olsun; `when` yalnız VE mi; koşulun okuduğu alan yoksa başlatma 400 mü alsın yoksa adım mı atlansın; v1 tanımla gelen bağlam ne olsun? | `workflow_schema_v2`; yalnız VE; **400** (sessiz atlama yok); v1 tanımla gelen bağlam kabul edilir ve saklanır, yönlendirmeyi etkilemez. Koşullar yalnız güvenilir başlatmada değerlendirilir (AA-14). **r3:** "alan yoksa 400" kuralı başlatmada bütün adımlara uygulanır (F-2, CT kararı); açık kalan: v2 metni, yalnız VE, v1 tanımla gelen bağlam. | sahip |
| T-7 | Atlama satırı için yeni eylem değeri `StepSkipped` mı, mevcut değer + yorum mu? | Yeni değer (`StepSkipped = 8`, sona eklenir); geçmiş adı `step-skipped`. Geçmiş okuyan tüketicilerin toleransı DL-4'te ölçülür. | CT + tüketici sahipleri |
| T-8 | Güvenilir başlatmada `manager:` kökü boşsa 409 (U-3) dönsün mü, 503 mü kalsın? MDM 409'u karantinaya alır. | U-3 gereği 409, rezervasyondan önce (AC-12). Güvenilir tüketicilerin v1 tanımları `manager:` kullanmadığı için bugün etkisi yok; v2'ye geçen tüketici 409'u kalıcı ret olarak işler. | sahip |
| T-9 | `PublishWorkflowDefinitionCommand` yol `a` ile denetlenip "Bilinen borç"tan çıksın mı? | **Evet**, DL-1'de (AUD-001 geçiş kuralı: yazma komutunu değiştiren ilk iş). | CT |
| T-10 | "WF-S17-DL2 main'e girdikten sonra" (U-1) koşulu nasıl okunmalı? Kod commit'i `1e5615697` zaten origin/main'in atası; kuyruk `VERIFYING`. | Kapı, kuyrukta WF-S17-DL2'nin kabul kaydıdır (`DONE`); yalnız main'de olması yetmez. | sahip |
| T-11 | DL-6 dil kapsamı ne olsun? Görev "Platform modülü 2 dil" diyor; ölçüm: ekran `_LayoutTenantShell`, resx 7 dilde. | en + tr zorunlu; öteki beş dil için RESX parite testi ölçülür; test istiyorsa 7 dil. | sahip |
| T-12 | Rol görevi Görev Merkezi'nde ve `tasks/mine`'da nasıl gösterilsin? | Ölçüm: `ICurrentUserContext` ve `WorkItemActor` (`WorkAggregationModels.cs:1448-1451`) rol kimliği taşımıyor; `ITenantAuthorizationContext.RoleIds` var. Öneri: eşleşme `ITenantAuthorizationContext.RoleIds` ile yapılır; `WorkItemActor`'a eklemeli `RoleIds` eklenir (varsayılan boş). Görev başına Auth çağrısı yasak. DL-3'ün kapısıdır. | CT + Görev Merkezi sahibi (XMC-001 gerekirse) |
| T-13 | U-5'in n'de m yorumu: ilk ret veto mu? | **Kapandı (AA-15, 2026-12-02): çoğunluk.** Ret, kotaya ulaşmak imkânsızlaşınca adımı reddeder; `all`'da tek ret, `any`'de bütün adayların reddi. | — |
| T-14 | Paralel adımda bir görevin zaman aşımı ne anlama gelsin? | **Kapandı (BB-2, 2026-12-02):** örnek `TimedOut`; açık kardeş görevler aynı işlemde kapanır (§8.6.4, AC-44). | — |
| T-15 | Tutar eşiği güveni (F-2): `when` bağlamı genel başlatmadan kabul edilsin mi? | **Kapandı (AA-14, 2026-12-02): hayır.** Yalnız güvenilir tüketici başlatması; genel başlatmada `when` içeren tanım 400 (§8.5, AC-43). | — |
| T-16 | `decision` yazılmamış adım ile açık `any` farkı. | **Kapandı (BB-1, 2026-12-02):** `decision` yazılmamış adım bugünkü tek ortak görevdir (ilk onay ya da ilk ret sonucu belirler); açık `decision.mode: any` aday başına görev açar, biri onaylarsa geçer, bütün adaylar reddedince ret; rol onaycısı yalnız `decision` yazılmamış adımda. | — |
| T-17 | v2 örnekte tüketicinin bildiği görev karara bağlanmışken (ör. paralel adımda ilk onaydan sonra) güvenilir iptal ne olsun? | **Kapandı (BB-3, 2026-12-02):** iptal edilebilir; tüketicinin bildiği görevden bağımsız olarak örnek ve açık görevler kapanır (örnek düzeyinde; sözleşme biçimi değişmez). v1 örnekte bugünkü kural kalır (CT kararı r3, §2.3 kural 1). §8.6.5, AC-8b. **r4:** CC-1 ile aynen teyit; iptal ve terminal kanıtındaki görev kimliğinin bilinen görevden farklı olabileceği yazıldı. | — |
| T-18 | MDM'nin güvenilir kanıt bağı (`ApprovalTaskId` eşitliği, preflight'ta yalnız açık görev, iptal kanıtında `TaskStatus == "Cancelled"`) gevşetilsin mi; MDM şablonları ne zaman çok görevli v2 tanıma bağlanabilir? | **Kapandı (X-1, Ali, 2026-12-02):** yasak kalır ve **kapsam genişler**: FU05'te çok görevli tanım MDM'nin **bütün** iş akışı şablonlarına bağlanamaz (kalem etkinleştirme, GP, GSKU, LSKU kimlik akışları ve öteki MDM şablonları). Gevşetme ileride MDM'de ayrı iş. Uygulama §8.6.5: güvenilir bağlar (bugün hepsi MDM, `ConfiguredTrustedWorkflowStartAuthorizationPolicy.cs:79`; FU05'te `MultiTaskEvidenceReady` hiçbir girişte `true` değil) + genel başlatmalı MDM şablonu `MDM-COMP-PROPOSAL` ve `mdm.` nesne türü (**CT kararı r5; X-1'in ölçümle kapsamı; Ali'ye bilgi**). AC-52. | — |
| T-19 | TimeEntry / Tasks şablonlarında (`timesheet-approval`, `task-approval`) `decision` (paralel) ve `role:` adımı ne olsun? | **Kapandı (X-2, Ali, 2026-12-02): "evet", şimdilik yasak.** Bugün her adımda tek görev açıldığı için mevcut kullanım etkilenmez. AC-53 koşulsuz ve sabotajlı. Kapsam (**CT kararı r5; X-2'nin kapsam genişletmesi; Ali'ye bilgi**): `timesheet-approval`, Tasks onay (seçenek, varsayılan `task-approval`) ve Tasks inceleme (seçenek, varsayılan `task-review`; aynı görev başına iptal döngüsü `TaskReviewService.cs:424-445`, inceleme F-1). `task-upward-request` ölçüldü, riski taşımıyor → dışarıda (CT kararı r5). Kalıcı çözüm (örnek zaten iptalse geri çekmeyi başarı saymak) Ali'nin sonraki işi (§20). | — |
| T-20 | U-4'ün "bağlam değişmez saklanır, idempotency parmak izine girer" kuralı genel (elle) başlatmada da geçerli mi? | **Kapandı (CC-3, 2026-12-02): hayır.** Genel başlatmada bağlam hiç kabul edilmez (400 `WORKFLOW_CONTEXT_REQUIRES_TRUSTED_START`); U-4'ün genel yoldaki saklama ve parmak izi kısmı bu kararla daraltıldı; bağlam yalnız güvenilir tüketici başlatmasından gelir. §2.1, §8.2, AC-4, AC-5. | — |
| T-21 | Paralel adımda genel iptal (genel uç, `allowEscalated = false`) eskale bir kardeşi kapatabilsin mi? | **Kapandı (DD-8, Beste, 2026-12-02; `ct-owner-decisions-2026-12-02-07.md`): hayır.** Paralel adımda eskale kardeşi genel yoldan kapatma girişimi 409 `WORKFLOW_TASK_INVALID_STATE`; görev, kardeş, örnek ve geçiş günlüğü yazılmaz. `WasEscalated` (`Status = Escalated` ya da `EscalationLevel > 0`; `WorkflowTaskTransitionSupport.cs:1031-1032`) ölçütü verilen görevdeki B3 sınamasıyla (`:670-682`) aynıdır; `allowEscalated = true` (sahip modülün geri çekmesi) bütün kardeşleri kapatır. §8.6.5, §13, AC-30 eki (S-30c…S-30e); DL-5. | — |

## 26. Page Help (UXH-001)

DL-1…DL-5: sayfa yok; yardım anahtarı eklenmez. DL-6: mevcut tasarım sayfasının yardım metnine yeni alanların adımı eklenir (anahtarlar
DL-6 brief'inde). **Tur yok** (beş akıştan biri değil).
