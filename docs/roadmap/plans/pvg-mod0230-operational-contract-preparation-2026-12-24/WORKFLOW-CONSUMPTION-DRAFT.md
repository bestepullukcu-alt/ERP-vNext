# PVG-MOD0230-WorkflowTransitionGate-v1 — tüketim kanıt taslağı

**TASLAK · imzalı değil · runtime closed · 2026-12-24.** Kaynak S=`6ff4349ca8d53f790b705c466da31b6621047316`. Bu belge M103-WORKFLOW devamıdır; karar, adapter seçimi veya uygulama talimatı üretmez.

Ali’nin 21 Aralık kabulü yedi satırın önerilen imza/rol/bağımlılık politikasını kabul eder; kaynak-owner imzası, QPPV klinik onayı, çalışan PVG adapter’i veya E5 üretmez. İsimler TBD kalır. Güncel MOD-0230 revision **23**, `status:ready-for-dev`, `approval_status:approved`, `build_gate:open`, `operational_runtime_gate:closed`; onay, dar ACL kaynak geçişi kapsamındadır. Tarihsel M103’ün revision 22 ölçümü bugüne taşınmaz. Domain, ortak workflow temelini tüketmeyi öngörür; PVG motor kurmaz. [ACCEPT; PACK:1–55; DOMAIN:350–409]

## Gerçek giriş ve yazma sırası

API `POST /api/v1/pv-case-intake-triage/{intakeDraftId}/triage|route` için authorization ister. Tenant, `X-Tenant-Id` ile doğrulanmış `tenant_id` GUID eşliğinden; actor, subject/`actor_type` claim’lerinden; correlation, `X-Correlation-Id` başlığından oluşur. HTTP gövdesi Triage için `TriageOutcome/TriageReasonCode/TriageReason/ExpectedVersion`, Route için `RouteTargetQueue/ExpectedVersion` taşır. [API:27–33,166–236,385–463,614–694]

| Public uygulama mutasyonu | Gerçek sıra | Workflow kapısı |
|---|---|---|
| Create | tenant → actor/correlation/permission → validation → field → varsa evidence → Add → success/audit intent | Çağrılmaz |
| Update | aynı ilk kontroller → field → tenant-scoped snapshot → editable/link kontrolleri → varsa evidence → version → Replace → success/intent | Çağrılmaz |
| Triage | tenant → actor/correlation/permission → validation → tenant-scoped read/not-found → field → workflow → evidence → MarkTriaged → Replace(ExpectedVersion) → success/intent | Yazmadan önce; tenant-scoped okumadan sonra |
| Route | Triage ile aynı kapı sırası → MarkRoutePending(trimmed request queue) → Replace(ExpectedVersion) → success/intent | Yazmadan önce; tenant-scoped okumadan sonra |

[APP:47–457,558–723] Triage field çağrıları `TriageOutcome/TriageReason`, Route çağrısı `RouteTargetQueue`; raw value/free-text `null`. Evidence çağrısında `EvidenceReference/EvidenceText=null`. Store, tenant+ID+version ile değiştirir; Mongo ayrıca `IsDeleted=false`, memory `TryUpdate` kullanır. Workflow ile store arasında ortak transaction veya kararın version’a bağlandığı iddiası kurulmaz. Audit intent başarıdan sonra oluşturulur; bu, durable audit/fail-closed teslim kanıtı değildir. [APP:558–632,714–723; STORE; MONGO:56–141; MEMORY:29–84]

## Sekiz alanın kaynağı

`IPvgWorkflowTransitionGate.EvaluateAsync(PvgWorkflowTransitionRequest, CancellationToken)` içindeki alanların tamamı port çağıran PVG uygulaması tarafından doldurulur; bağımsız workflow otoritesi beyanı değildir. [WFREQ; WFPORT; APP:312–324,408–420,582–607]

| Alan | Mevcut çağrılardaki değer / köken |
|---|---|
| Operation | Uygulama sabiti `Triage` / `Route` |
| TenantId | Çözümlenen server context |
| CaseId | HTTP route’tan intakeDraftId; önce tenant-scoped kayıt bulunur |
| ActorId | Server actor context |
| FromState | Okunan `draft.Status.ToString()` |
| ToState | Sabit `Triaged` / `RoutePending` |
| RouteTargetQueue | **İki çağrıda da null**; Route gövdesindeki gerçek queue gate’e aktarılmaz |
| ReasonText | Helper tarafından **null**; triage gerekçesi aktarılmaz |

`TriageOutcome`, `TriageReasonCode`, `ExpectedVersion`, correlation, assignment, SLA, workflow-instance/definition/version ve karar-reference request’te yoktur. `TriageReasonCode` validator’a girer; entity’de ayrı alan olarak saklanmaz. Bunun üstüne yeni klinik politika veya önkoşul eklenmez. [TRIAGEREQ; ENTITY:45–76; VALIDATOR:109–151]

## Karar ve açık tüketim semantiği

`PvgPortDecision` yalnız `IsAllowed/IsSatisfied/ReasonCode` taşır. Devam için iki bool da true gerekir; diğer kombinasyonlar verilen reason ile `Blocked` olur. `DenyAllWorkflowTransitionGate` her istekte false/false ve `PVG_WORKFLOW_TRANSITION_GATE_UNAVAILABLE` üretir. Host bunu yalnız `UseNonProductionAdapters` dalında kaydeder; aynı dalda permission/field/evidence DenyAll da vardır. Normal akış daha önce durabilir. [DECISION; WFDENY; REASONS; HOST:117–120; APP:591–607]

| Sınır | Kaynakta görülen / henüz sağlandığı gösterilmeyen |
|---|---|
| Queue/assignment/SLA | Route validator yalnız boşluğu reddeder; queue registry, yetki/görünürlük, atama ve SLA otoritesi tüketilmez; pack bunları MOD-0023’te bırakır |
| Transition | Triage/Route mutasyonlarında yerel önceki-state allowlist yok; geçiş kararı porta bırakılır. Entity Mark* metotları state’i atar |
| Reason | Validator’ın mevcut kod kümesi ve uzunluk kontrolü vardır; gate’e gerekçe/kod taşınmaz; owner-approved reason eşlemesi gösterilmez |
| Denied/unavailable/failed/pending | Ayrı workflow outcome modeli yok. Deny default’un unavailable kodu nettir; pending/durable handoff, timeout/exception→safe-result, failed ayrımı bu sınırda teslim edilmiş sayılmaz |

[PACK:1335; VALIDATOR:14–25,109–151; APP:268–457; ENTITY:63–76] Mevcut state kümesi: `Draft, IntakeCreated, IntakeUpdated, TriagePending, Triaged, RoutePending, Routed`. Bu mutasyonlar `IntakeCreated/IntakeUpdated/Triaged/RoutePending` yazar; `RoutePending` tamamlanmış atama/`Routed` teslimi değildir. Triage outcome’ları `Triaged/Rejected/Duplicate`; validator reason literal’leri `PVG_TRIAGE_REASON_VALID/REJECTED/DUPLICATE` (her biri `PVG_TRIAGE_REASON_` önekli). [STATUS; OUTCOME; VALIDATOR:20–25]

M103’te kabul edilen kalan kanıt: aynı sürüm owner+QPPV triage/queue politikası; blocked/unavailable/missing-policy, cross-tenant, no-PHI, gate-before-commit ve queue görünürlüğü. İmzalar ve kaynakla bağlı bağımsız tüketim/E5 kanıtı açık kalır; genel Platform controller’ı veya allow stub bu PVG sözleşmesinin yerine geçmez. Exception sonucu, runtime PASS veya audit atomicity ölçülmedi. [M103:22; PACK:2750–2766]

## Kaynak anahtarları

Tam S/path/blob/ham Git SHA-256/bayt/satır/okuma kapsamı [gelecek pin kaydında](../../../records/audits/2026-12/pvg-operational-contract-preparation-28/workflow-author/SOURCE-PINS.json) yer alacaktır (bu teslimde aynı adlı dış dosya; henüz entegre değil). Bu yeni kayıt hedefi S’de mevcut kabul edilmez. Aşağıdaki yollar gelecekteki hedef belge konumuna göredir.

- [PACK](../../../../execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md), [DOMAIN](../../../../execution/domains/pharmacovigilance/domain-config.md), [ACCEPT](../../../records/decisions/2026-12/pvg-owner-decisions-approval-2026-12-21.md), [M103](../pvg-owner-decisions-2026-12-21/M1-03-OPERATIONAL-APPROVALS.md).
- [APP](../../../../services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/PvgIntakeDraftApplicationService.cs), [API](../../../../services/Diten.PvgService/src/Diten.PvgService.Api/PvgCaseIntakeTriageEndpoints.cs), [HOST](../../../../services/Diten.PvgService/src/Diten.PvgService.Api/PvgServiceApiHost.cs).
