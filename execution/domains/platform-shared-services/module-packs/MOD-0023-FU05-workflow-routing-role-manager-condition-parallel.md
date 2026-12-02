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
status: draft
approval_status: none
revision: "r1 (2026-12-02) — ilk taslak. Girdi: sahip kararları 2026-12-02 (3) U-1…U-6 (docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-03.md), düzeltme planı D-27 (docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md:87), ana paket MOD-0023 (§17 ve Teslim dilimleri), iş kuyruğu work-packs/workflow/CT-QUEUE.tsv, motor kodu origin/main 7eb4c8354. Bağımsız inceleme (CT-APR-02) ve onay satırı (CT-APR-01) yok."
risk: HIGH
risk_reason: "Onay yetkisi (kim karar verebilir: rol üyeliği Auth'tan canlı, yönetici zinciri), durum geçişi (paralel sayım, ilk ret, kardeş iptali, koşulla atlama), kalıcı şema eki (örnek bağlamı, sürüm şema işareti, adım karar alanları), dış servis çağrısı (Auth iç uçları), güvenilir tüketici sözleşmesine eklemeli alan (Treasury / MDM / TimeEntry başlatmaları). CONTRACT §3.2 tetikleyicileri: yetki, şema değişikliği, entegrasyon; ayrıca ilk onay. Belirsizlikte HIGH."
owner: "platform-shared-services — MOD-0023 sahibi (CT · İş akışı); kodu sahip yazar, başka kişi merge eder (ana paket D32/1 emsali)"
approver: TBD
branch: TBD
started: 2026-12-02
target: TBD
evidence_level: E4
mockup: "DL-1…DL-5 ekran değiştirmez (shell: none). DL-6 isteğe bağlı ve ayrı onaylıdır; brief + mockup DL-6 açılırken."
dependencies: [MOD-0023 (ebeveyn; §17 DL-1 ve DL-2 — kuyrukta VERIFYING), MOD-0288 (pozisyon, ReportsToPositionId, ILineManagerResolver), MOD-0018 / Diten.AuthService (rol çözümü ve üyelik iç uçları — tüketilir, değişmez), MOD-0021 (merkezi denetim), Görev Merkezi (WorkAggregation, WorkflowApprovalWorkItemProvider)]
---

# MOD-0023-FU05 — İş akışı motoru yönlendirme: rol onaycısı, talep edenin yöneticisi, koşullu dal / tutar eşiği, paralel ve n'de m

> **Taslak (r1, 2026-12-02).** `status: draft`. Bu paket kod izni vermez. Kod ancak (1) künye `approved` / `ready-for-dev`, (2) bağımsız
> inceleme kaydı (CT-APR-02), (3) onay satırı (CT-APR-01; HIGH: yazan ≠ onaylayan, `approvers.tsv` `high: evet`) ve (4) §24 dilim
> kapıları kapandıktan sonra yazılır. Ana paketin onayı yalnız §17'yi kapsar (`execution/approvals/approvals.tsv:31`, "yalnız §17");
> bu FU o onaya dayanmaz (U-1). Açık PR #49 (MOD-0023-FU01) olduğu gibi kalır; FU05 onun üstüne kurulmaz (U-6).
>
> **İşaretler.** "**CT önerisi**" yazan her seçim sahip kararı değildir; §25'teki açık kararlarla birlikte onaya gider. "**ölçülmedi**"
> yazan her şey bu oturumda ölçülmemiştir ve iddia değildir.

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
(genel başlatma ve güvenilir tüketiciler: Treasury, MDM, TimeEntry, Tasks), Görev Merkezi'nde karar veren onaycılar.

## 2. Ownership and Boundaries

### 2.1 Kapsam

- Tanım şeması v2: katı yayın doğrulaması (tanınmayan tür / alan / önek → 400), v1 aynen (DL-1).
- Başlatma bağlamı (`context`): genel başlatma ve güvenilir başlatmada; değişmez saklanır; idempotency parmak izine girer (DL-1, U-4).
- Aday belirteçleri: `manager:requester[:n]` (DL-2, U-3) ve `role:{kod}` (DL-3, U-2).
- Adım koşulu `when` (sınırlı karşılaştırma) ve atlama kaydı `step_skipped:condition` (DL-4, U-4).
- Adım karar biçimi `all | any | quorum(n)`, aday başına görev, sürümlü sayım, ilk ret / imkânsız çoğunluk reddi, kardeş iptali,
  Görev Merkezi projeksiyonu, görev başına SLA (DL-5, U-5).
- İsteğe bağlı, ayrı onaylı: tasarım ekranında yeni alanlar ve etiketler (DL-6).

### 2.2 Kapsam dışı

- İfade motoru, OR / iç içe koşul, döviz çevirisi (U-4); BPMN / görsel akış motoru (ana paket §1).
- Auth'ta rol üyelerini listeleyen yeni uç (CT önerisi: gerekmez — §8.4; karar T-1). Rol üyelerine bildirim: kapsam dışı (üye
  listelenemez).
- Kaynak modüllerin (Treasury, MDM, Procurement, TimeEntry…) kendi tanımlarını v2'ye taşıması — her biri kendi paketiyle.
- PR #49'un nesne geçiş kapısı (MOD-0023-FU01) — dokunulmaz (U-6).
- `ApprovalTask` / `WorkflowInstance` silme ya da saklama politikası — ana paket §17 sahibidir.
- Delegasyonun genel yeniden tasarımı (yalnız paralel adımdaki "bir kişi bir oy" kuralı eklenir, §8.6).

### 2.3 Sınır kuralları

1. **v1 dokunulmazlığı.** Şema işareti taşımayan her yayımlanmış sürüm v1'dir ve bugünkü okuyucuyla (`WorkflowDefinitionRuntimePlan`)
   aynen yürür. v2 davranışı yalnız v2 doğrulayıcısından geçmiş sürüme uygulanır.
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
| `WorkflowInstance` | eklemeli `RoutingContext` (değişmez bağlam) + `RoutingContextHash` | DL-1 |
| `RuntimeAssignmentSnapshot` | eklemeli `RoleTokens` (rol kodu + çözülen rol kimliği), `ManagerResolution` (seviye, çözüm türü, koltuk) | DL-2, DL-3 |
| `ApprovalTask` | eklemeli `StepDecisionMode`, `StepQuorum`, `StepRunId` (aynı adım koşusunun kardeş görevlerini bağlar) | DL-5 |
| `WorkflowTransitionLog` | yeni eylem değeri `StepSkipped` (CT önerisi; karar T-7) ve kardeş iptali gerekçe kodu | DL-4, DL-5 |
| Tanım şeması v2 | `when`, `decision`, yeni aday önekleri, katı alan kümesi | DL-1…DL-5 |
| Başlatma sözleşmesi | `StartWorkflowInstanceRequest`, `TrustedWorkflowStartRequest`, `TrustedWorkflowStartTransportRequest` sona isteğe bağlı `Context` | DL-1 |

- **Komutlar** (yeni yok; davranışı değişenler): `PublishWorkflowDefinitionCommand` (DL-1), `StartWorkflowInstanceCommand` ve
  `StartTrustedWorkflowInstanceCommand` (DL-1…DL-5), `ApproveWorkflowTaskCommand`, `RejectWorkflowTaskCommand`,
  `DelegateWorkflowTaskCommand`, `RequestInfoWorkflowTaskCommand`, `CancelWorkflowTaskCommand` (DL-3, DL-5),
  `RunWorkflowEscalationsCommand` (DL-5).
- **Sorgular** (davranışı değişenler): `GetMyWorkflowTasksQuery` (rol ve paralel görevler), `GetWorkflowInstanceByIdQuery` (bağlam
  okuma — karar T-5), Görev Merkezi `WorkflowApprovalWorkItemProvider`, güvenilir terminal karar kanıtı
  (`GetTrustedWorkflowTerminalDecisionEvidenceHandler`, paralel adımda tutarlılık, §8.6).
- **API uçları:** yeni uç yok. Değişen gövdeler: `POST api/v1/workflow/definitions/{id}/publish`, `POST api/v1/workflow/instances`,
  güvenilir başlatma (`api/internal/v1/workflow/trusted-consumer`, `InternalTrustedWorkflowConsumerController.cs:16`). Davranışı
  değişen: `POST api/v1/workflow/tasks/{taskId}/{approve|reject|delegate|request-info|cancel}`, `GET api/v1/workflow/tasks/mine`,
  `GET api/v1/workflow/instances/{id}`, `GET api/v1/workflow/instances/{id}/history`.
- **İzinler:** yeni izin anahtarı yok (§14).
- **Hata kodları** (yeni; adlar CT önerisi): `WORKFLOW_DEFINITION_SCHEMA_INVALID` (400), `WORKFLOW_DEFINITION_ROLE_UNKNOWN` (400),
  `WORKFLOW_ROLE_DIRECTORY_UNAVAILABLE` (503, yalnız yayında), `WORKFLOW_CONTEXT_INVALID` (400),
  `WORKFLOW_CONTEXT_CURRENCY_MISMATCH` (400), `WORKFLOW_NO_APPLICABLE_STEP` (409), `WORKFLOW_STEP_CLOSED` (kardeş görev iptal
  gerekçesi). Mevcut ve kullanılan: `WORKFLOW_NO_ELIGIBLE_APPROVER` (`WorkflowModels.cs:94`; U-3'te 409), `WORKFLOW_ACTOR_DENIED`
  (403), `SOD_VIOLATION` (409), `WORKFLOW_TRANSITION_CONFLICT` (409), `WORKFLOW_INSTANCE_START_CONFLICT` (409).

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
| `RoutingContext` | kanonik JSON metni (CT önerisi; BSON belge seçeneği karar T-4) | isteğe bağlı | Başlatmada bir kez yazılır; hiçbir yazma yolu değiştirmez. Biçim ve sınırlar §8.2. |
| `RoutingContextHash` | string (sha256, küçük harf hex) | bağlam varsa | Kanonik bağlamın özeti; parmak izi ve denetim kaydı özeti taşır, değeri taşımaz. |

### 4.3 `RuntimeAssignmentSnapshot`

| Alan | Tip | Kural |
|---|---|---|
| `RoleTokens` | liste `{ Code, RoleId }` | `role:{kod}` adayları; `RoleId` adım açılırken `IApprovalRoleDirectory.ResolveAsync` ile çözülür. Karar anında üyelik `UserHasRoleAsync(user, RoleId)` ile canlı sorulur. |
| `ManagerResolution` | `{ Level, Resolution, PositionId }` | `manager:requester[:n]` çözümünün izi (LineManager / ManagerChain, hangi koltuk). Açıklama içindir; karar `CandidatePrincipalIds` üzerinden verilir. |

### 4.4 `ApprovalTask`

| Alan | Tip | Kural |
|---|---|---|
| `StepDecisionMode` | enum? `All`, `Any`, `Quorum` | `null` = v1 ya da `any` (bugünkü tek görev). |
| `StepQuorum` | int? | `Quorum` için n; `All` için adım açılırken çözülen uygun aday sayısı. |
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
| `src/Diten.Platform.Application/Features/Workflow/Services/WorkflowDefinitionSchemaV2.cs` (yeni) | DL-1 | katı doğrulayıcı: izinli alan kümesi, tür, önek, `decision`, `when` |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/PublishWorkflowDefinitionHandler.cs`, `Commands/PublishWorkflowDefinitionCommand.cs`, `Validators/PublishWorkflowDefinitionValidator.cs` | DL-1 (DL-3 rol çözümü) | v2 yolu, `DefinitionSchemaLevel`, denetim işareti (§21) |
| `src/Diten.Platform.Application/Features/Workflow/WorkflowModels.cs` | DL-1…DL-5 | istek sonuna isteğe bağlı `Context`; yeni hata kodu sabitleri |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/StartWorkflowInstanceHandler.cs`, `Validators/StartWorkflowInstanceValidator.cs` | DL-1…DL-5 | bağlam doğrulama ve saklama, parmak izi, ilk adım seçimi (koşul, mod) |
| `src/Diten.Platform.Application/Features/Workflow/Services/WorkflowInstanceStartCoordinator.cs`, `Handlers/CommandHandlers/StartTrustedWorkflowInstanceHandler.cs` | DL-1…DL-5 | güvenilir başlatmada aynı kurallar; parmak izi |
| `src/Diten.Platform.API/Models/Workflow/TrustedWorkflowConsumerRequestModels.cs`, `src/Diten.Platform.API/Controllers/Internal/InternalTrustedWorkflowConsumerController.cs` | DL-1 | taşıma isteğine sona isteğe bağlı `Context`, eşleme |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/WorkflowCandidateResolver.cs` | DL-2, DL-3 | `manager:` ve `role:` önekleri |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/WorkflowTaskTransitionSupport.cs` | DL-3, DL-4, DL-5 | canlı rol kontrolü, sonraki adım seçimi (koşul), paralel karar, ilk ret, kardeş iptali |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/WorkflowTerminalTransitionWriter.cs` | DL-4, DL-5 | atlama satırı, "onayla ama ilerleme", "ilerle + kardeşleri kapat" yazımları (tek Platform işlemi) |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/RunWorkflowEscalationsHandler.cs` | DL-5 | görev başına SLA; kapalı kardeş taranmaz |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/QueryHandlers/GetMyWorkflowTasksHandler.cs` | DL-3, DL-5 | rol ve paralel görev listesi |
| `src/Diten.Platform.Application/Features/Workflow/Handlers/QueryHandlers/GetTrustedWorkflowTerminalDecisionEvidenceHandler.cs` | DL-5 | `:284` "tek açık görev" koşulu paralel adıma uyarlanır |
| `src/Diten.Platform.Application/Features/WorkAggregation/Providers/WorkflowApprovalWorkItemProvider.cs` | DL-3, DL-5 | Görev Merkezi projeksiyonu |
| `src/Diten.Platform.Domain/Entities/Workflow/{WorkflowTemplateVersion,WorkflowInstance,RuntimeAssignmentSnapshot,ApprovalTask}.cs` | DL-1…DL-5 | §4 eklemeli alanlar |
| `src/Diten.Platform.Domain/Enums/Workflow/WorkflowTransitionAction.cs` (+ yeni `StepDecisionMode.cs`) | DL-4, DL-5 | sona yeni değer (mevcut sayısal değerler değişmez) |
| `src/Diten.Platform.Infrastructure/Persistence/Schema/PlatformSchemaManifest.WorkflowWorkCenter.cs` | DL-5 | yalnız §4.5 ölçümü indeks gerektirirse |
| `tests/Diten.Platform.Application.Tests/Workflow/**` | DL-1…DL-5 | birim + gerçek Mongo replika kümesi testleri |
| `tests/architecture/audit-ledger/Diten.Platform.md` | DL-1 | `PublishWorkflowDefinitionCommand` "Bilinen borç" satırının çıkarılması (karar T-9 evetse) |

DL-6 (isteğe bağlı, ayrı onay): `frontend/Diten.Web/Views/Platform/Workflow/Designer.cshtml`,
`frontend/Diten.Web/wwwroot/assets/js/Platform/Workflow/designer-page.js`,
`frontend/Diten.Web/Resources/Views/Platform/Workflow/WorkflowIndex.{en,tr}.resx` (dil kapsamı karar T-11).

**Tüketilir, değiştirilmez** (değişiklik gerekirse XMC-001 sorusu): `src/Diten.Platform.Application/Contracts/ILineManagerResolver.cs`,
`src/Diten.Platform.Application/Features/OrganizationSeats/LineManagerResolver.cs` (`:n` için karar T-3),
`src/Diten.Platform.Application/Features/DocumentManagementApproval/Services/IApprovalRoleDirectory.cs`,
`src/Diten.Platform.Infrastructure/Services/Auth/AuthServiceApprovalRoleDirectory.cs` (503 ayrımı için karar T-2).

## 6. Protected Paths

- `.antigravity/**` (kullanıcı onayı).
- `gateway/Diten.ApiGateway/**/ocelot.json` (yalnız integration-agent; bu FU rota eklemez, §15).
- `services/Diten.AuthService/**` (Auth sahibi Ali; yeni uç gerekmez — karar T-1).
- `services/Diten.Platform.Common/**` (tüketilir: `TenantScopedEntity`, `ITenantContext`, `ITenantAuthorizationContext`).
- `services/Diten.Platform/src/Diten.Platform.Application/Contracts/IWorkflowTransitionGate.cs`,
  `.../Features/Workflow/Handlers/QueryHandlers/EvaluateWorkflowTransitionGateHandler.cs`,
  `.../Features/Workflow/Validators/EvaluateWorkflowTransitionGateValidator.cs`, `.../Services/WorkflowTransitionGate.cs` ve
  `.../Features/ModuleCatalog/**` — PR #49'un dosyaları (U-6). Kapı paralel adımda da "Active → blocked" verir (§8.6), dokunma gerekmez.
- `services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/**`, `.../Features/Tasks/**`,
  `.../Features/DocumentManagementApproval/**` — başka modüllerin kodu (yalnız tüketilir).
- `frontend/Diten.Web/Views/Shared/_Layout.cshtml`, `Controllers/Archive/**`, `Views/Archive/**` (donuk).
- Başka domain servisleri (`services/Diten.MdmService/**`, `services/Diten.FinanceTreasuryService/**` vb.).
- `execution/approvals/**` (onay satırını bu paket yazmaz).

## 7. Dependencies

| Bağımlılık | Durum (ölçüm) | Kullanım |
|---|---|---|
| WF-S17-DL1 / WF-S17-DL2 (ana paket §17) | Kuyrukta ikisi de `VERIFYING` (`work-packs/workflow/CT-QUEUE.tsv`). DL-2 kod commit'i `1e5615697` **origin/main'in atası** (`git merge-base --is-ancestor` evet; CT dalı `3ddf6d8eb` üzerinden girdi). Kabul kaydı kapanmadı. | Aynı dosyalar; FU05 kodu DL-2 kabulünden sonra (karar T-10) |
| `ILineManagerResolver` / `LineManagerResolver` | origin/main'de var; en fazla 32 koltuk (`LineManagerResolver.cs:21`), döngüde durur (`:68-71`), kişi kendini bulmaz (`:73-76`), boş koltukta yukarı çıkar (`:85-86`), başka kiracıda kimse dönmez (`:42-49`). | DL-2 `manager:requester` |
| TimeEntry `ApproverResolver` | aynı çözücüyü çağırır (`ApproverResolver.cs:65`) ve üstüne kendi havuzunu ekler (`:77-85`). FU05 havuzu **almaz**. | DL-2 emsal |
| `IApprovalRoleDirectory` + `AuthServiceApprovalRoleDirectory` | `ResolveAsync` → Auth `internal/roles/resolve` (`AuthServiceApprovalRoleDirectory.cs:40`), `UserHasRoleAsync` → `internal/roles/authorize` (`:81`); her hata `false` / boş (`:89-105`). Emsal: doküman onayı 403 (`DocumentApprovalService.cs:239-247`). | DL-3 |
| Auth rol üyesi listeleme ucu | **Yok** (ölçüm: Platform'da yalnız resolve / authorize çağrısı var). | Gerekmez (T-1) |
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
  - Kod tekilliği: aşama içinde adım kodu, tanımda aşama kodu tekil (v1'de denetlenmiyor; v2'de 400).
- v1 okuyucu değişmez: geçersiz JSON boş plan, tanınmayan alan yok sayılır (`WorkflowDefinitionRuntimePlan.cs:93-96`, `:154-170`).

### 8.2 Başlatma bağlamı (DL-1)

- İstek alanı `context` (CT önerisi ad; mevcut `displayContext` ile karışmasın diye `routingContext` seçeneği karar T-5). Biçim:
  `{ "amount": { "value": "5000.00", "currency": "EUR" }, "attributes": { "<anahtar>": <metin | sayı-metni | bool> } }`.
- Sınırlar (CT önerisi): tutar ondalık metin (`decimal`, değişmez kültür, en fazla 18 basamak / 4 ondalık; kayan nokta yok); para birimi
  ISO 4217 üç büyük harf; en fazla 32 öznitelik; anahtar `^[a-z][a-zA-Z0-9_]{0,63}$`; metin en fazla 256; tüm bağlam en fazla 8 KB.
  İhlal → 400 `WORKFLOW_CONTEXT_INVALID`, hiçbir şey yazılmaz.
- Kanonik biçim: anahtarlar sıralı, tutar normalize (sondaki sıfırlar atılmış), UTF-8. `RoutingContextHash` = sha256(kanonik).
- Değişmezlik: örneği güncelleyen hiçbir yol `RoutingContext`'i yazmaz (mimari testi, AC-7).
- Parmak izi (U-4): bağlam **verilmezse** iki parmak izi de bugünkü baytlarla aynı kalır (`StartWorkflowInstanceHandler.cs:767-789`
  "generic-start-v1"; `WorkflowInstanceStartCoordinator.cs:697-715` "fingerprint:v2:declared"); bağlam verilirse olgu listesine
  `RoutingContextHash` eklenir ve yeni etiket yazılır (CT önerisi: `generic-start-v2-context`, `fingerprint:v3:context`). Böylece §17
  DL-2'nin tekrar sözleşmesi ve eski anahtarların tekrarı değişmez.
- Kişisel veri: bağlam iş verisidir; denetim kaydına ve geçiş günlüğüne **değer yazılmaz**, yalnız özet ve anahtar adları (§21).

### 8.3 Talep edenin yöneticisi `manager:requester[:n]` (DL-2, U-3)

- "Talep eden" = başlatan: genel başlatmada `StartedByUserId` (JWT `sub`), güvenilir başlatmada `DelegatedMakerUserId`
  (`WorkflowInstanceStartCoordinator.cs:202-210`).
- `n` yoksa 1. Çözüm `ILineManagerResolver.ResolveAsync(tenant, requester)`: birincil koltuğun `ReportsToPositionId` sahipleri; boşsa
  yukarı; en fazla 32 koltuk; döngüde durur; kişi atlanır.
- `n > 1` (CT önerisi: 1…3, yayında aralık dışı → 400): bir önceki seviyede bulunan **koltuktan** yukarı aynı kuralla yürünür. Bugünkü
  arayüz kullanıcıdan başlar, koltuktan değil (`ILineManagerResolver.cs:41`) → eklemeli bir yöntem gerekir: karar T-3 (XMC-001 sorusu).
- Kökte kimse yoksa (ya da birincil koltuk yoksa): başlatmada 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`, hiçbir şey yazılmaz (U-3); sonraki adım
  açılırken aynı kod, onay alınmaz ve adım ilerlemez (bugünkü D2 davranışı, `WorkflowTaskTransitionSupport.cs:216-227`).
- Not (ölçüm): bugün "bütün adaylar başlatan" başlatmada **400** döner (`StartWorkflowInstanceHandler.cs:171-179`), boş koltuk **503**
  (`:154-164`; güvenilir başlatmada da 503, `WorkflowInstanceStartCoordinator.cs:145-160` — MDM 400'ü karantinaya alır). U-3 yönetici
  zinciri için 409 ister; bu FU yalnız `manager:` adımında 409 verir, mevcut kodları değiştirmez. Güvenilir tüketiciler 409'u nasıl
  işler (MDM 409'u da karantinaya alır, koordinatör yorumu `:739-741`) — karar T-8.

### 8.4 Rol onaycısı `role:{kod}` (DL-3, U-2)

- `kod` = Auth rol adı (`ResolveAsync` adla çözer). Yayında: rol çözülmezse 400 `WORKFLOW_DEFINITION_ROLE_UNKNOWN`; Auth'a
  ulaşılamazsa 503 `WORKFLOW_ROLE_DIRECTORY_UNAVAILABLE` (CT önerisi; bugünkü istemci ikisini de boş sözlük döndürür, `:49-52`, `:65-68`
  — ayrım için istemcide eklemeli yöntem gerekir, karar T-2).
- Adım açılırken: rol yeniden çözülür, `RoleTokens`'a `{Code, RoleId}` yazılır; çözülmezse 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`.
- Karar anında (onay, ret, delege, bilgi iste, iptal — bugün `IsCandidate` ile korunan her eylem): aktör kullanıcı listesinde değilse
  `UserHasRoleAsync(actor, RoleId)` canlı sorulur. `false` ya da Auth hatası → 403 `WORKFLOW_ACTOR_DENIED`, hiçbir şey yazılmaz (U-2;
  emsal `DocumentApprovalService.cs:239-247`). Başlatan rol üyesiyse 409 `SOD_VIOLATION` (bugünkü sıra korunur: 403 → 409).
- Rol üyeleri listelenemez (Auth ucu yok). Sonuç (kabul edilen sınır, CT önerisi): boş rolde başlatma reddedilmez — görev SLA / eskalasyona
  kadar bekler; rol adımında "en az bir uygun onaycı" başlatmada denetlenemez. `decision.mode: all | quorum` ile `role:` aynı adımda
  yayında 400 (üye sayılamaz). Rol adımı yalnız `any`'dir ("rolündeki herkes, ilk yanıtlayan", D-27 a).
- Görev Merkezi ve `tasks/mine`: rol görevini, aktörün belirtecindeki rol kimliklerine göre **gösterir** (CT önerisi; belirteç yenilenene
  kadar eski olabilir), karar yine canlıdır. Aktör rol kimliklerinin Görev Merkezi aktörüne ulaşıp ulaşmadığı ölçülmedi; ulaşmıyorsa
  gösterim için görev başına `UserHasRoleAsync` çağrısı gerekir (yük ölçülmedi) — karar T-12.

### 8.5 Koşul `when` (DL-4, U-4)

- Biçim: `{ "field": "amount" | "attributes.<anahtar>", "op": "gt|gte|lt|lte|eq|in", "value": <metin | sayı-metni | dizi>, "currency": "EUR" }`.
  Birden çok koşul: `{ "all": [ ... ] }` (yalnız VE; CT önerisi, karar T-6). VEYA, iç içe, işlev, ifade yok.
- `amount` karşılaştırması `decimal`; koşulda `currency` zorunlu; bağlam para birimi farklıysa başlatma 400
  `WORKFLOW_CONTEXT_CURRENCY_MISMATCH`, hiçbir şey yazılmaz; çeviri yok (U-4).
- Koşulun okuduğu alan bağlamda yoksa: başlatma 400 `WORKFLOW_CONTEXT_INVALID` (CT önerisi: sessiz atlama yok; karar T-6).
- Değerlendirme adım açılırken yapılır (bağlam değişmez → sonuç deterministik). Tutmayan adım açılmaz, `StepSkipped` satırı yazılır
  (Comment `step_skipped:condition:{stage}/{step}`), sıradaki adıma geçilir — aynı Platform işleminde.
- Hiçbir adım tutmazsa: başlatma 409 `WORKFLOW_NO_APPLICABLE_STEP` (CT önerisi: otomatik onay yok, TimeEntry "never automatic" emsali);
  ara adımdan sonra kalan adımların hepsi atlanırsa örnek bugünkü son onay gibi `Completed` olur.

### 8.6 Paralel ve n'de m (DL-5, U-5)

- `decision.mode`: `any` (varsayılan; bugünkü tek görev, aday listesinden ilk karar), `all`, `quorum` + `decision.quorum` (2 ≤ n).
- `all | quorum`: uygun her aday için ayrı `ApprovalTask` + ayrı anlık görüntü (tek aday), aynı `StepRunId`. Aynı kişi iki belirteçten
  gelirse tek görev (tekilleştirme bugünkü `CanonicalPrincipal` kuralıyla, `WorkflowCandidateResolver.cs:85-90`). Uygun aday sayısı
  n'den azsa 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`.
- Sayım ve ilerleme: her karar, görev + örnek + günlük yazımını tek Platform işleminde yapar ve **örnek sürümünü** denetler (bugün
  ara onay tek işlem, `WorkflowTaskTransitionSupport.cs:293-324`). Onay sayısı işlem içinde `StepRunId` görevlerinden okunur. Sürüm
  çakışmasında karar yeniden okunarak en fazla 3 kez denenir (CT önerisi), sonra 409 `WORKFLOW_TRANSITION_CONFLICT`. Sonuç: iki
  eşzamanlı onay ikisi de sayılır, adım tam bir kez ilerler.
- Ret (U-5): adımdaki **ilk ret** adımı ve örneği reddeder (`Rejected`, bugünkü tek ret davranışı); bir görevin ret dışı nedenle
  kapanması (zaman aşımı, adayın uygunluğu yitirmesi) çoğunluğu imkânsız kılarsa da ret. Kalan kardeş görevler aynı işlemde `Cancelled`,
  gerekçe `WORKFLOW_STEP_CLOSED`, her biri için günlük satırı. Eşik dolunca da kalan kardeşler aynı yolla kapanır.
  Not: U-5 metni "ilk ret adımı reddeder; çoğunluk artık sağlanamıyorsa da ret" — n'de m'de ilk retin adımı reddettiği (veto) yorumu
  CT okumasıdır; teyit karar T-13.
- İptal: bugünkü `CancelAsync` örneği `Cancelled` yapar (`WorkflowTaskTransitionSupport.cs:687-693`); paralel adımda da öyle, kardeşler
  kapanır.
- Delege: paralel görev, aynı adım koşusunda zaten görevi olan kişiye devredilemez (409, "bir kişi bir oy"; CT önerisi).
- SLA: her görevin kendi `DueAt`'i; eskalasyon taraması kapalı kardeşi taramaz; zaman aşımı bugünkü gibi (görev → örnek `TimedOut`) —
  paralel adımda zaman aşımının anlamı karar T-14.
- Görev Merkezi: her aday yalnız kendi görevini görür; kapanan kardeş listeden düşer; sayaç ile liste aynı kuraldan (D-29 benzeri
  tutarsızlık olmamalı).
- Tutarlılık okuyucuları: güvenilir terminal kanıtı bugün açık örnekte **tam bir** açık görev ister
  (`GetTrustedWorkflowTerminalDecisionEvidenceHandler.cs:284`) → paralel adımda "≥ 1 açık görev, hepsi geçerli adım koşusunda"
  olarak uyarlanır. Geçiş kapısı `GetActiveByInstanceIdAsync` ile ilk açık görevi okur (`EvaluateWorkflowTransitionGateHandler.cs:40-42`);
  örnek `Active` olduğu sürece sonuç "blocked"dur, yalnız gerekçe kodu (bekleyen kanıt / bekleyen onay) ilk görevden gelir — FU05 bu
  dosyaya dokunmaz (PR #49, U-6).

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
| `manager:requester:{n}` | — | n tam sayı, 1…3 (CT önerisi) | 400 |
| `role:{kod}` | — | boş değil, Auth'ta çözülür; `all/quorum` ile aynı adımda değil | 400 / 503 |
| `decision.mode` / `decision.quorum` | — | `all`, `any` ya da `quorum`; `quorum` için 2 ≤ n ≤ 32 (CT önerisi üst sınır) | 400 |
| `when` | — | §8.5 biçimi; `op` listesi; `in` için 1…32 değer; `amount` için `currency` zorunlu | 400 |
| `context.amount.value` | koşul okuyorsa | ondalık metin, ≤ 18 basamak / 4 ondalık | 400 `WORKFLOW_CONTEXT_INVALID` |
| `context.amount.currency` | tutar varsa | ISO 4217, 3 büyük harf; koşulla aynı | 400 `WORKFLOW_CONTEXT_CURRENCY_MISMATCH` |
| `context.attributes` | Hayır | ≤ 32 anahtar, anahtar deseni, metin ≤ 256 | 400 |
| `context` (tamamı) | Hayır | ≤ 8 KB kanonik | 400 |

İlişkili kontroller: koşulun okuduğu her alan başlatmada bağlamda olmalı (T-6); v1 tanımla gelen `context` kabul edilir, saklanır ve
parmak izine girer ama yönlendirmeyi etkilemez (CT önerisi; reddetme seçeneği T-6).

## 13. Failure Path to Verify

- **Tanınmayan alan / tür / önek (v2 yayını):** 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID`, yanıtta JSON yolu; sürüm satırı yok.
- **v1 yayını tanınmayan alanla:** 200, bugünkü gibi (geri uyum).
- **Yöneticisi olmayan başlatan (kök boş):** 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`; örnek, görev, günlük yok.
- **Org şemasında döngü:** 32 koltuk ya da döngüde durur, 409; sonsuz döngü yok.
- **Rolden çıkarılan onaycı:** 403 `WORKFLOW_ACTOR_DENIED`; görev açık kalır.
- **Auth erişilemez (karar anı):** 403, hiçbir şey yazılmaz. (Yayında: 503, sürüm yok.)
- **Başlatan rol üyesi onaylıyor:** 409 `SOD_VIOLATION`.
- **Para birimi uyuşmazlığı:** 400 `WORKFLOW_CONTEXT_CURRENCY_MISMATCH`; hiçbir şey yazılmaz.
- **Hiçbir adım uygulanmıyor:** 409 `WORKFLOW_NO_APPLICABLE_STEP`.
- **Aynı anahtar, farklı bağlam:** 409 `WORKFLOW_INSTANCE_START_CONFLICT`; ikinci örnek yok.
- **Eşzamanlılık (quorum):** iki eşzamanlı onay → ikisi sayılır, adım bir kez ilerler; yeniden deneme bitince 409
  `WORKFLOW_TRANSITION_CONFLICT`, sessiz üzerine yazma yok.
- **Kapanmış kardeş görevde karar:** 409 `WORKFLOW_TASK_INVALID_STATE` (bugünkü kapalı görev kuralı).
- **Başka kiracının görev / örnek kimliği:** 404, üst veri sızmaz.
- **Yetkisiz aktör (izin yok):** 403 (`[HasPermission]`, değişmez).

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

Ortak: her AC gerçek handler ve gerçek depo yoluyla ölçülür (sahte depo kanıt değildir; eşzamanlılık ve işlem AC'leri gerçek Mongo
replika kümesinde). "Sabotaj" satırı, kuralı bozan tek değişikliktir; test kırmızıya dönmezse AC geçmemiştir.

**DL-1 — şema v2 + bağlam**

- [ ] AC-1 (zorunlu) — v1 değişmeden çalışır: mevcut Workflow testleri değişiklik yapılmadan yeşil; `SchemaVersion = "1.0"` ve
  `workflow_schema_v1` ile yayımlanan tanım (tanınmayan alan dahil) 200 alır, başlatma / onay / ret / sonraki adım bugünkü sonucu verir.
  Sabotaj **S-1:** v2 katı doğrulayıcıyı v1 yayınına da uygula → v1 tanınmayan alan testi kırmızı.
- [ ] AC-2 (zorunlu) — v2 tanımda kökte, aşamada, adımda, `assignment`, `requirements`, `sla`, `decision`, `when` içinde tanınmayan alan;
  `type` ≠ `approval`; bilinmeyen önek; çıplak kimlik → her biri 400 `WORKFLOW_DEFINITION_SCHEMA_INVALID`, yanıtta JSON yolu, sürüm
  satırı yazılmaz. Sabotaj **S-2:** yayın doğrulamasını kapat → şema testi kırmızı.
- [ ] AC-3 (zorunlu) — Çalışma zamanı v2'yi yalnız `DefinitionSchemaLevel = 2`'den tanır: `SchemaVersion` metni v2 metnine eşit ama
  işaretsiz (eski) sürüm v1 gibi yürür. Sabotaj **S-3:** çalışma zamanında metne göre karar ver → test kırmızı.
- [ ] AC-4 (zorunlu) — `POST api/v1/workflow/instances` ve güvenilir başlatma `context` kabul eder; §12 ihlalleri 400
  `WORKFLOW_CONTEXT_INVALID` ve hiçbir şey yazılmaz; geçerli bağlam örnekte kanonik biçimde ve özetiyle saklanır.
- [ ] AC-5 (zorunlu) — Bağlamsız başlatmanın iki parmak izi bugünkü değerlerle bayt bayt aynıdır (sabit beklenen değerli test, genel ve
  güvenilir). Sabotaj **S-5:** bağlamsız istekte de yeni etiketi kullan → sabit değer testi kırmızı.
- [ ] AC-6 (zorunlu) — Aynı anahtar + aynı bağlam → 200 tekrar (`idempotentReplay = true`), ikinci örnek yok; aynı anahtar + farklı
  bağlam (tutar ya da para birimi ya da öznitelik) → 409 `WORKFLOW_INSTANCE_START_CONFLICT`, ikinci örnek yok; genel ve güvenilir yolda
  ayrı ayrı. Sabotaj **S-6:** bağlamı parmak izinden çıkar → tekrar testi kırmızı.
- [ ] AC-7 (zorunlu) — Bağlam değişmez: başlatma dışındaki hiçbir yazma yolu `RoutingContext` / `RoutingContextHash` yazmaz (mimari testi:
  alanın atandığı tek yer başlatma); onay / ret / eskalasyon sonrası değer aynı. Sabotaj **S-7:** onay yolunda bağlama yaz → test kırmızı.
- [ ] AC-8 (zorunlu) — Güvenilir tüketici sözleşmesi eklemeli: `context` göndermeyen mevcut taşıma isteği aynen bağlanır ve aynı yanıtı
  alır (sözleşme testi).
- [ ] AC-9 (zorunlu) — (T-9 kararı "evet" ise; "hayır" ise AC-9 düşmez, "Bilinen borç" satırının kaldığı kanıtlanır) Yayın merkezi denetime yazar: `workflow.definition.published` olayı `audit_events`'e düşer (TemplateId,
  VersionNumber, SchemaVersion, tanım özeti; tanım JSON'u yok); `PublishWorkflowDefinitionCommand` "Bilinen borç" listesinden çıkar ve
  defter testi yeşil.

**DL-2 — `manager:requester[:n]`**

- [ ] AC-10 (zorunlu) — `manager:requester` adımı, başlatanın birincil koltuğunun `ReportsToPositionId` sahiplerine görev açar; koltuk
  boşsa bir üst dolu koltuğa (`ManagerResolution = ManagerChain`); başlatan aday listesinde yoktur.
- [ ] AC-11 (zorunlu) — Yöneticisiz başlatanda üst koltuk: doğrudan üst boş, iki üst dolu → iki üstteki sahip onaycıdır.
- [ ] AC-12 (zorunlu) — Kökte kimse yoksa (ya da birincil koltuk yoksa) başlatma 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`, örnek / görev /
  günlük yok; aynı durum ara adımda: onay 409, adım ilerlemez.
- [ ] AC-13 (zorunlu) — Org şemasında döngü (A → B → A) ve 33 koltukluk zincir: çözüm sonlanır, 409. Sabotaj **S-13:** ziyaret
  kontrolünü kaldır → test zaman aşımıyla kırmızı.
- [ ] AC-14 (zorunlu) — `manager:requester:2` ikinci dolu seviyeyi verir; `:0`, `:4`, `:x` yayında 400.
- [ ] AC-15 (zorunlu) — Başlatan kendi zincirinde (kendini raporlayan koltuk) atlanır. Sabotaj **S-15:** başlatan dışlamasını kaldır →
  SoD testi kırmızı.
- [ ] AC-16 (zorunlu) — Başka kiracının koltuk / kullanıcısı hiçbir zaman aday olmaz (iki kiracılı Mongo testi).

**DL-3 — `role:{kod}`**

- [ ] AC-17 (zorunlu) — Yayında bilinmeyen rol 400 `WORKFLOW_DEFINITION_ROLE_UNKNOWN`; Auth erişilemez 503 (T-2 evetse) ya da 400 (hayırsa);
  `role:` ile `decision.mode: all|quorum` aynı adımda 400.
- [ ] AC-18 (zorunlu) — Rol üyesi (başlatan değil) onaylar → 200, adım ilerler; üye olmayan → 403 `WORKFLOW_ACTOR_DENIED`, görev açık.
  Sabotaj **S-18:** rol kontrolünü her zaman `true` döndür → üyelik testi kırmızı.
- [ ] AC-19 (zorunlu) — Rolden çıkarılan kişi (görev açıldıktan sonra) onay / ret / delege / bilgi iste denediğinde 403; hiçbir şey
  yazılmaz (karar anında canlı, U-2).
- [ ] AC-20 (zorunlu) — Auth karar anında erişilemezse 403, hiçbir şey yazılmaz (sahte HTTP işleyicisiyle hata).
- [ ] AC-21 (zorunlu) — Başlatan rol üyesiyse onay 409 `SOD_VIOLATION`.
- [ ] AC-22 (zorunlu) — `tasks/mine` ve Görev Merkezi, rol görevini rol sahibine listeler, olmayana listelemez; listedeki görevin
  düğmeleri karar kuralıyla aynı kaynaktan.

**DL-4 — `when` koşulu**

- [ ] AC-23 (zorunlu) — `when: amount gte 5000 EUR` Finans adımı: 4.999,99 € → adım atlanır, geçmişte `StepSkipped` satırı
  (`step_skipped:condition:{stage}/{step}`); 5.000,00 € → Finans adımı açılır. Sabotaj **S-23:** koşulu ters çevir → eşik testi kırmızı.
- [ ] AC-24 (zorunlu) — `gt, gte, lt, lte, eq, in` her biri sınırın iki yanında; ondalık tam (4999.9999 < 5000); kayan nokta yok.
- [ ] AC-25 (zorunlu) — USD bağlamı + EUR koşulu → 400 `WORKFLOW_CONTEXT_CURRENCY_MISMATCH`, hiçbir şey yazılmaz; çeviri yapılmaz.
- [ ] AC-26 (zorunlu) — Koşulun okuduğu alan bağlamda yoksa 400 (T-6 kararına göre); hiçbir adım uygulanmıyorsa 409
  `WORKFLOW_NO_APPLICABLE_STEP`.
- [ ] AC-27 (zorunlu) — Atlama, atlanan adımdan önceki onayla aynı işlemde yazılır (işlem ortasında kesinti: ya onay + atlama + sonraki
  görev ya hiçbiri).

**DL-5 — paralel ve n'de m**

- [ ] AC-28 (zorunlu) — `decision.mode: all`, 3 aday → 3 görev (aday başına, ayrı anlık görüntü, aynı `StepRunId`); 3 onaydan önce adım
  ilerlemez; 3. onayla tam bir sonraki görev açılır.
- [ ] AC-29 (zorunlu) — 3'te 2 (`quorum: 2`): iki eşzamanlı onay (gerçek Mongo replika kümesi, zorlanan eşzamanlılık) → iki onay da
  kayıtlı, adım tam bir kez ilerler (tek sonraki görev, tek atama satırı), 3. görev `Cancelled` / `WORKFLOW_STEP_CLOSED`. Sabotaj
  **S-29:** örnek sürüm kontrolünü kaldır → yarış testi kırmızı.
- [ ] AC-30 (zorunlu) — Tek ret (her modda) → adım ve örnek `Rejected`; açık kardeşler `Cancelled`, her biri için günlük satırı.
  Sabotaj **S-30:** kardeş iptalini kaldır → test kırmızı.
- [ ] AC-31 (zorunlu) — Çoğunluk imkânsızlaşınca (3'te 3 gerekirken bir görev ret dışı nedenle kapanır) → `Rejected`.
- [ ] AC-32 (zorunlu) — `any` modu ve `decision` yazılmamış adım bugünkü gibi tek görev açar (v1 ile aynı sonuç).
- [ ] AC-33 (zorunlu) — Görev Merkezi: her aday yalnız kendi paralel görevini görür; kapanan kardeş listeden düşer; sayaç = liste.
- [ ] AC-34 (zorunlu) — Görev başına SLA: her paralel görev kendi `DueAt`'iyle bir kez eskale olur; kapanmış kardeş hiç eskale olmaz;
  tarama tekrarında çift eskalasyon yok.
- [ ] AC-35 (zorunlu) — Uygun aday < n → 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`; aynı kişi iki belirteçten gelince tek görev.
- [ ] AC-36 (zorunlu) — Paralel görev, aynı adım koşusunda görevi olan kişiye devredilemez (409).
- [ ] AC-37 (zorunlu) — Güvenilir terminal karar kanıtı paralel adımlı açık örnekte tutarlı döner; tamamlanan örnekte kanıt bugünkü
  biçimdedir (Treasury / MDM sözleşme testi).

**DL-6 — tasarım ekranı (isteğe bağlı)**

- [ ] AC-38 (isteğe bağlı) — Dokunulan `Views/Platform/Workflow/*.cshtml` dosyalarında `Layout = "_LayoutTenantShell"` açıkça yazılı;
  tasarım ekranı `decision`, `when`, `role:` ve `manager:` alanlarını yazar ve v2 yayınında 400 hatası alan yolunu gösterir.
- [ ] AC-39 (isteğe bağlı) — Kullanıcıya görünen her yeni metin resx'ten gelir (en, tr zorunlu; T-11); hardcoded metin yok.

**Ortak**

- [ ] AC-40 (zorunlu) — Kiracılar arası: başka kiracının görev / örnek kimliğiyle her eylem ve okuma 404, üst veri sızmaz (her dilimin
  kendi testinde).
- [ ] AC-41 (zorunlu) — Denetim: §21 tablosundaki her komut kendi izinde satır üretir; atlama ve kardeş iptali geçiş günlüğünde
  (`GET instances/{id}/history`) görünür; denetim / günlük satırında bağlam değeri yoktur.
- [ ] AC-42 (zorunlu) — Yeni izin anahtarı yok; `[HasPermission]` öznitelikleri değişmez (mimari / izin testi yeşil).

## 17. Test Expectations

- Birim: v2 doğrulayıcı (alan başına olumsuz durum), koşul değerlendirici (op × sınır), bağlam kanonikleştirme ve özet, sabit parmak izi.
- Gerçek Mongo replika kümesi: AC-6, AC-12, AC-27, AC-29, AC-30, AC-34, AC-40 (işlem ve yarış). Platform makine çapında Mongo kilidi:
  iki Platform koşusu aynı anda yapılmaz (bilinen ortam kuralı).
- HTTP düzeyi: AC-2, AC-4, AC-18…AC-20 (gerçek `Program` sunucusu, sahte Auth HTTP işleyicisi).
- Mimari: AC-7 (bağlam tek yazıcı), AC-42 (izin), denetim defteri testi (AC-9).
- Sabotaj kanıtı: S-1, S-2, S-3, S-5, S-6, S-7, S-13, S-15, S-18, S-23, S-29, S-30 — her biri ayrı koşu, kırmızı TRX ve geri alma.
- Tam Platform paketi (filtre yok) taban ve son koşu; parmak izi `check` BİLİNEN=0 YENİ=0 (§17 DL-2 işçi raporu biçimi).
- Build: `Diten.Platform` çözümü; DL-6'da `frontend/Diten.Web` + vitest; RESX paritesi.
- Kanıt seviyesi E4: kalıcılık, RBAC, kiracı, denetim, hata yolları (`docs/guides/operations/control-tower-operating-card.md:691`).
- Bu oturumda **hiçbir test ve build koşulmadı** (görev kuralı).

## 18. Ready-for-dev Checklist

- [ ] Golden Reference: uygulanmaz (`shell: none`, DataTable yok); ebeveyn §6 dosya biçimi okundu
- [ ] Frontmatter zorunlu alanlar dolu (service, shell, golden_reference, entity_base, risk, risk_reason)
- [ ] Layout & Shell Contract: DL-6 için `_LayoutTenantShell` açıkça yazılı
- [ ] Backend File Convention ebeveynle aynı
- [ ] Validation Rules her alan için
- [ ] Failure Path ≥ 4 senaryo (duplicate = aynı anahtar farklı bağlam, missing, unauthorized, concurrency)
- [ ] Authorization: izin listesi + policy + aktör; yeni anahtar yok
- [ ] Gateway kararı açık (gereksiz)
- [ ] Lookup kararı: yeni Platform lookup anahtarı yok; DL-6 rol listesi araması yok (T-1)
- [ ] AC test edilebilir, her zorunlu AC'nin sabotajı ya da ölçümü yazılı
- [ ] Audited Events her yazma komutunu tam bir kez içeriyor
- [ ] §25 açık kararlar T-1…T-14 kapandı ya da "dilimi bekletmez" diye işaretlendi
- [ ] WF-S17-DL2 kabul kaydı kapandı (T-10)
- [ ] CT-APR-02 bağımsız inceleme + CT-APR-01 onay satırı (HIGH, yazan ≠ onaylayan)
- [ ] Sayfa yardımı ve tur: §26

## 19. Implementation Notes

### 19.1 Okunan kaynaklar (bu oturum; kod origin/main `7eb4c8354`, çalışma ağacı `c667a9e51`)

`AGENTS.md` çekirdeği (`.claude/rules/agents-core.md`), `.antigravity/rules/module-pack-standard.md`, sahip kararları
`ct-owner-decisions-2026-12-02-03.md`, düzeltme planı D-27, ana paket MOD-0023 (§1–§12, §16, §17 başı, Teslim dilimleri), iş kuyruğu
`CT-QUEUE.tsv`, `approvals.tsv` (MOD-0023 satırları), `approvers.tsv`, `audit-ledger/Diten.Platform.md`, CONTRACT §3.2, işletme kartı E4
satırı, `MOD-0181-FU01` (biçim emsali), WF-S17-DL2 işçi raporu başı. Kod: §19.2'deki dosyalar `git show origin/main:<yol>` ile.

### 19.2 Ölçülen gerçekler (origin/main `7eb4c8354`)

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

### 19.3 Ölçülmeyenler

- Üretim / dev veride `SchemaVersion` metinleri ve v2 metnine eşit eski satır olup olmadığı.
- Görev Merkezi aktörüne rol kimliklerinin taşınıp taşınmadığı (`WorkItemActor`); rol görevini gösterme maliyeti.
- `ix_approval_tasks_tenant_instance_status`'un sayım okumasına yetip yetmediği.
- Güvenilir tüketicilerin (Treasury, MDM, TimeEntry, Tasks) 409 `WORKFLOW_NO_ELIGIBLE_APPROVER`'ı ve yeni 400 kodlarını nasıl işlediği
  (MDM'nin 409'u karantinaya aldığı yalnız koordinatör yorumundan, `WorkflowInstanceStartCoordinator.cs:739-741`).
- `GET instances/{id}/history` okuyan tüketicilerin yeni `StepSkipped` eylem değerine toleransı.
- Gateway'de `api/v1/workflow/**` kapsamı (değişiklik olmadığı için gerekmedi).
- RESX parite testinin Workflow resx'inde 7 dili zorunlu kılıp kılmadığı.
- Hiçbir build ve test koşulmadı.

### 19.4 Çıkarımlar

- Bugünkü çok adaylı adım zaten "any / ilk yanıtlayan" davranışıdır (`DecidingPrincipals`, `:903-908`); `any` modu yeni kod değil, ad
  verilmiş bugünkü davranıştır.
- Paralel sayımın doğal sıraya sokma noktası örnek belgesidir: her karar örneği günceller; sürüm kontrolü kaybedeni yeniden okumaya zorlar.

## 20. Follow-up Items

- Kaynak modüllerin tanımlarını v2'ye taşıması (D-27'yi doğuran süreçler: Procurement / Finans eşikleri) — her biri kendi paketiyle.
- Rol üyelerine bildirim (Auth üye listesi ucu gerekir — Auth sahibi Ali; bugün gerekmez).
- WF-TPL-01 (Treasury şablonları) v2 özelliklerini kullanacaksa paket eki.
- PR #49 (MOD-0023-FU01) birleşirse `WorkflowModels.cs` çatışması — onun sahibinde.

## 21. Audited Events

Servisin denetim altyapısı **bugün var**: `platform-merkezi` (yol a) ve `is-akisi-gecis-gunlugu` (yol c), ikisi de kabul edilmiş
(`tests/architecture/audit-ledger/Diten.Platform.md:12`, `:15`). Workflow K2 sınıfında sayılmadı (origin/main aynı dosya `:201`, "K2 borcu" notu); kayıt
yazılamazsa işlemin durması bu FU'da K2 gereği değil, bugünkü işlem içi günlük yazımı korunur. Bu FU yeni yazma komutu eklemez; aşağıdaki
mevcut komutların davranışı değişir (AUD-001 geçiş kuralı gereği hepsi tabloda).

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| PublishWorkflowDefinitionCommand | `workflow.definition.published` (yeni, CT önerisi) | WorkflowTemplateVersion | a (T-9 evetse; hayırsa "Bilinen borç"ta kalır) | AfterState: TemplateId, VersionNumber, SchemaVersion, DefinitionSchemaLevel, tanım özeti (JSON değil) | — |
| StartWorkflowInstanceCommand | geçiş günlüğü `Start` (+ `StepSkipped`) | WorkflowInstance, ApprovalTask | c (`is-akisi-gecis-gunlugu`) | aktör, durum, adım; `RoutingContextHash` (değer değil) | — |
| StartTrustedWorkflowInstanceCommand | geçiş günlüğü `Start` (+ `StepSkipped`) | WorkflowInstance | c (Dolaylı, `IWorkflowInstanceStartCoordinator`) | aynı | — |
| ApproveWorkflowTaskCommand | `workflow.task.approve` + günlük `Approve` (+ `StepSkipped`, kardeş `Cancel`) | ApprovalTask | a + c | görev / örnek önceki → sonraki durum, sayım, kardeş iptalleri | — |
| RejectWorkflowTaskCommand | `workflow.task.reject` + günlük `Reject` (+ kardeş `Cancel`) | ApprovalTask | a + c | aynı | — |
| DelegateWorkflowTaskCommand | mevcut olay + günlük `Delegate` | ApprovalTask | a + c | yeni ret yolu (403 rol, 409 bir kişi bir oy) yazmaz | — |
| RequestInfoWorkflowTaskCommand | mevcut olay + günlük `RequestInfo` | ApprovalTask | a + c | rol kontrolü eklenir | — |
| CancelWorkflowTaskCommand | mevcut olay + günlük `Cancel` (+ kardeş `Cancel`) | ApprovalTask, WorkflowInstance | a + c | kardeş iptalleri | — |
| RunWorkflowEscalationsCommand | günlük `Escalate` / `Timeout` | ApprovalTask | c (Dolaylı, `WorkflowTerminalTransitionWriter`) | görev başına | — |

Kayda yazılmayacak: bağlam değerleri (tutar, öznitelik metinleri) — yalnız `RoutingContextHash` ve anahtar adları; tanım JSON'u — yalnız
özeti. Parola / token / özel nitelikli veri yok. Reddedilen kararlar (403 / 409) bugünkü gibi `AuditBehavior` ile "denendi" olarak
(yol a) kayda girer; geçiş günlüğüne satır yazılmaz (ölçüm: ret yolları `Response.Fail` döner, günlük yazmadan).

## 22. Record Codes

Yeni kayıt türü yok; görünen kod üretilmez (RCS-001 kapsamı dışında).

## 23. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek: tanım şeması v2 (katı yayın, v1 aynen) + başlatma bağlamı (genel ve güvenilir; değişmez; parmak izi) + yayın denetimi | Owned Objects, Entity Fields, Şema sürümü (DL-1), Başlatma bağlamı (DL-1), Validation Rules, Failure Path to Verify, Authorization Convention, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | `manager:requester[:n]` (döngü güvenli, en fazla 32 koltuk, başlatan atlanır, kökte 409) | Talep edenin yöneticisi `manager:requester[:n]` (DL-2, U-3), Validation Rules, Failure Path to Verify | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | `role:{kod}` (karar anında canlı üyelik, 403, Görev Merkezi gösterimi) | Rol onaycısı `role:{kod}` (DL-3, U-2), Validation Rules, Failure Path to Verify, Authorization Convention | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | `when` koşulu + `step_skipped:condition` kaydı | Koşul `when` (DL-4, U-4), Validation Rules, Failure Path to Verify, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-5 | `decision.mode` (all / any / quorum(n)), aday başına görev, sürümlü sayım, ilk ret, kardeş iptali, Görev Merkezi projeksiyonu, görev başına SLA | Paralel ve n'de m (DL-5, U-5), Entity Fields, Failure Path to Verify, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-6 | isteğe bağlı, ayrı onay: tasarım ekranı alanları ve etiketleri | Layout & Shell Contract, Frontend File Contract | E4 | plan kimliği yok | plan satırı yok |

DL-2…DL-6 DL-1'e dayanır (v2 şeması ve bağlam). DL-2, DL-3, DL-4 birbirinden bağımsızdır; DL-5 DL-3'ün "rol yalnız `any`" kuralını
kullanır (DL-3'ten önce gelirse `role:` yayında henüz tanınmaz, kural kendiliğinden tutar). Plan hizalaması: plan satırı bu oturuma
verilmedi; plan dosyası depoda değil → "plan satırı yok" (`module-pack-standard.md` §16). Teslim: MOD-0023 sahibinin WP'si; her dilim
ayrı WP, paketin tamamı tek WP'ye verilmez.

## 24. Dilim kapıları ve bağlı kararlar

Paket onaylanmadan (künye `approved` / `ready-for-dev` + CT-APR-02 + CT-APR-01) hiçbir dilim başlamaz.

| Dilim | Başlamadan kapanması gereken | XMC-001 | AC | Sabotajlar |
|---|---|---|---|---|
| DL-1 | WF-S17-DL2 kabulü (T-10); T-4, T-5, T-6 (v2 metni), T-9 | yok | AC-1…AC-9, AC-40…AC-42 | S-1, S-2, S-3, S-5, S-6, S-7 |
| DL-2 | DL-1; T-3, T-8 | T-3 evetse `LineManagerResolver` / `ILineManagerResolver` eklemeli yöntem (MOD-0288 / PLT-NOTIFY kökenli kod) | AC-10…AC-16, AC-40 | S-13, S-15 |
| DL-3 | DL-1; T-1, T-2, T-12 | T-2 evetse `AuthServiceApprovalRoleDirectory` / `IApprovalRoleDirectory` eklemeli yöntem (DocumentManagementApproval kodu) | AC-17…AC-22, AC-40 | S-18 |
| DL-4 | DL-1; T-6, T-7 | yok | AC-23…AC-27, AC-40, AC-41 | S-23 |
| DL-5 | DL-1; T-13, T-14 | yok (PR #49 dosyalarına dokunmaz) | AC-28…AC-37, AC-40, AC-41 | S-29, S-30 |
| DL-6 | DL-1…DL-5'ten ilgili olanlar; ayrı onay; brief + mockup; T-11 | yok | AC-38, AC-39 | — |

## 25. Açık kararlar (TBD)

| # | Soru | CT önerisi | Kim |
|---|---|---|---|
| T-1 | Auth'a rol üyesi listeleme ucu eklensin mi? | **Hayır** — karar anında `UserHasRoleAsync` yeter; sonuç: rol adımında başlatmada "uygun onaycı var mı" denetlenemez, rol üyelerine bildirim yok. Gerekirse XMC-001 (Auth sahibi Ali). | sahip (Beste); Auth için Ali |
| T-2 | Auth erişilemezliği yayında 503 / kararda 403 ayrımı için `IApprovalRoleDirectory`'ye eklemeli yöntem (ulaşılamadı ≠ üye değil) eklensin mi? | Yayında evet (503); kararda gerek yok (403, U-2 "reddedilir"). Dosya DocumentManagementApproval kodu → XMC-001. | sahip |
| T-3 | `manager:requester:n` (n > 1) nasıl? | n ∈ 1…3; `ILineManagerResolver`'a koltuktan başlayan eklemeli yöntem (mevcut yöntem değişmez) — XMC-001. Hayırsa DL-2 yalnız n = 1. | sahip |
| T-4 | `RoutingContext` saklama biçimi | kanonik JSON metni + özet (sorgulanmaz; özet sabit) | CT |
| T-5 | Alan adı `context` mi `routingContext` mi; bağlam `GET instances/{id}`'de dönsün mü? | `routingContext` (mevcut `displayContext` ile karışmasın); `instances.view` ile döner | sahip |
| T-6 | v2 metni; `when` için yalnız VE (`all`); koşulun okuduğu alan yoksa başlatma 400 mü, adım atlanır mı; v1 tanımla gelen bağlam | `workflow_schema_v2`; yalnız VE; **400** (sessiz atlama yok); v1'de kabul edilir ve saklanır, yönlendirmeyi etkilemez | sahip |
| T-7 | Atlama satırı için yeni eylem değeri `StepSkipped` mı, mevcut değer + yorum mu? | yeni değer (sona); geçmiş okuyan tüketicilerin toleransı DL-4'te ölçülür | CT + tüketici sahipleri |
| T-8 | Güvenilir başlatmada `manager:` kökü boşsa 409 (U-3) — MDM 409'u karantinaya alır; 503 mü kalmalı? | U-3 gereği 409; güvenilir tüketicilerin v1 tanımları `manager:` kullanmadığı için bugün etkisi yok; v2'ye geçen tüketici 409'u kalıcı ret olarak işler | sahip |
| T-9 | `PublishWorkflowDefinitionCommand` yol `a` ile denetlensin ve "Bilinen borç"tan çıksın mı? | **Evet**, DL-1'de (AUD-001 geçiş kuralı: yazma komutunu değiştiren ilk iş) | CT |
| T-10 | "WF-S17-DL2 main'e girdikten sonra" (U-1): kod commit'i `1e5615697` zaten origin/main'in atası, kuyruk `VERIFYING` | kapı = kuyrukta WF-S17-DL2 kabul kaydı (`DONE`), yalnız main'de olması değil | sahip |
| T-11 | DL-6 dil kapsamı: görev "Platform modülü 2 dil" diyor; ölçüm: ekran `_LayoutTenantShell`, resx 7 dilde | en + tr zorunlu; diğer beş dil için RESX parite testi ölçülür, test istiyorsa 7 dil | sahip |
| T-12 | Rol görevinin Görev Merkezi'nde gösterimi: belirteçteki rol kimlikleri mi, görev başına Auth çağrısı mı? | belirteç rol kimlikleri (gösterim), karar canlı; aktöre ulaşmıyorsa DL-3 başında ölçülür | CT |
| T-13 | U-5 yorumu: n'de m'de ilk ret adımı reddeder mi (veto), yoksa yalnız çoğunluk imkânsızlaşınca mı? | metne göre **ilk ret reddeder** + ret dışı kayıplarda imkânsızlık reddi | sahip (teyit) |
| T-14 | Paralel adımda bir görevin zaman aşımı | bugünkü gibi örnek `TimedOut` (fail-closed); alternatif: görev kapanır, imkânsızlık kuralı uygulanır | sahip |

## 26. Page Help (UXH-001)

DL-1…DL-5: sayfa yok; yardım anahtarı eklenmez. DL-6: mevcut tasarım sayfasının yardım metnine yeni alanların adımı eklenir (anahtarlar
DL-6 brief'inde). **Tur yok** (beş akıştan biri değil).
