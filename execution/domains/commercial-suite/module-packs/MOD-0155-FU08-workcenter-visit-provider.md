---
id: MOD-0155-FU08
name: Visit Work Center Provider and Week-Plan Manager Approval
parent: MOD-0155
parent_name: Field Sales / Visit Planning
siblings: MOD-0155-FU01 (Planned Visit) · MOD-0155-FU02 (Visit Report) · MOD-0155-FU03 (Route Planning) · MOD-0155-FU04 (Visit Content Sequence) · MOD-0155-FU05 (MicroTarget) · MOD-0155-FU06 / FU06B / FU07 (Cycle Capacity)
domain: commercial-suite
service: Diten.CrmService
frontend: frontend/Diten.Web
shell: tenant
golden_reference: compact
data_mode: client
data_mode_max_rows: 1
entity_base: EntityBase
status: draft
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0155-fu08-workcenter-visit-provider
started: 2026-12-02
target: TBD (sahip onayı + CT-APR-02 bağımsız inceleme + ready-for-dev geçişi sonrası; kod zamanı MOD-0024 takvim paketine bağlı — T8-1)
form_field_count: 1
predecessor: MOD-0155-FU01 (PlannedVisit, iptal) · MOD-0155-FU02 (rapor, 48 saat kuralı, VisitWorkStatus) · WP-VP-3A (hafta onayı) · WP-VW-W3 (WorkflowApprovalCore)
consumers: Platform Work Center (MOD-0024 WorkAggregation, uzak sağlayıcı satırı) · mobil (Platform work-items API'si üzerinden; CRM'e doğrudan değil)
dependencies:
  - MOD-0155 (parent — saha planlama SoR)
  - MOD-0155-FU01 / FU02 (ZORUNLU ÖNCÜL — PlannedVisit, CancelPlannedVisitCommand, VisitWorkStatus, VisitReportDeadline; bu FU onları OKUR ve yeniden KULLANIR, yeniden şekillendirmez)
  - MOD-0024-WC1 (Platform — WorkItemProjectionDto sözleşmesi, uzak sağlayıcı köprüsü; ÜRETİCİ sözleşmesi, bu FU TÜKETİR)
  - MOD-0024 takvim paketi (Ali, yazılacak — sağlayıcı kalemlerinin takvimde gösterimi + takvim Gateway rotası; T8-1)
  - MOD-0023 (Workflow — hafta planı onay turu, şablon CRM-VISIT-PLAN-WEEK)
  - MOD-0018 (RBAC — yeni anahtar CRM manifestine; Auth tohumu ayrı iş)
  - DEV-0001 (Golden Reference Compact — ayar bölümü mevcut Compact sayfada)
---

# MOD-0155-FU08 — Ziyaretlerin Work Center sağlayıcısı ve hafta planı yönetici onayı

> **⛔ TASLAK — KOD YETKİSİ YOKTUR (`runtime_code_allowed: false`).**
> Bu paket bir planlama + hazırlık belgesidir. `ready-for-dev` geçişi ve kod izni AYRI sahip kararıdır; önce CT-APR-02
> bağımsız inceleme, sonra CT-APR-01 onay satırı gerekir. `@orchestrator` bu paketle kod yazamaz.
>
> **Ne getirir (iki parça, tek paket):**
> 1. **crm-visits uzak sağlayıcısı** — temsilcinin kendi ziyaretleri (bugün, sürüyor, kaçırıldı, rapor eksik) Platform
>    Work Center'da görünür; "İptal et" Work Center içinde tamamlanır, "Ziyarete başla" ve "Raporu yaz" CRM Ziyaret
>    Çalışma Alanı'na bağlantıdır.
> 2. **Hafta planı yönetici onayı (kiracı ayarına bağlı)** — ayar açıksa temsilci haftasını "Onaya gönder"ir; onay
>    MOD-0023 Workflow turuyla yöneticiye gider ve mevcut Workflow sağlayıcısıyla Work Center'a KENDİLİĞİNDEN düşer.
>
> Kaynak: 1 Aralık 2026 toplantısı T8; Ali'nin 2026-12-02 cevabı; sahip kararları T8-1…T8-6 ve ayar ekranı kararı
> (`docs/records/decisions/2026-12/mod0155-fu08-owner-decisions-01.md`). Tüm kod atıfları `origin/main` 170cc09a2'den
> ölçüldü (2026-12-02).
>
> **İkinci tur (2026-12-07).** Bağımsız inceleme `docs/records/reviews/MOD-0155-FU08/2026-12-07-9f25cf03.md` (F-1…F-15)
> bulguları `origin/main` abfc43f0f'de yeniden ölçüldü ve pakete işlendi; ikinci tur sahip kararları K-FU08-5…K-FU08-8
> (Beste, 2026-12-07) kilitli. Work Center tarafında üç ölçülmüş boşluk Ali'ye açık karar K-FU08-9 olarak yazıldı (§18).
> Bu turda eklenen kod atıfları abfc43f0f'den ölçüldü.

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0155-FU08 --parent MOD-0155` | `OK MOD-0155-FU08: proven against Blueprint/registry.` | 170cc09a2, 2026-12-02 |
| Önceki anma | `MOD-0155-FU06B-activity-time-budget.md:71` FU08'i yalnız "denenmedi — gereksiz" diye anar; kullanılmamış | ölçüldü |
| `verify_module_id.py . --discover "crm visits work center provider" --resource work-items --sor "planned visit work item"` | çıkış 3 (inceleme gerekli); rapor-sha256 `93c119376300e6ad7d6ba46bb7ba524005dc76ef5d77768919c032cc899129ca` | 585 satır; özet + bulgu satırları okundu (kısmi okuma) |
| Keşif bulgusu MOD-0024-WC1 (registry + paket) | **Mükerrer değil — üretici-tüketici ilişkisi.** WC1 sağlayıcı sözleşmesini tanımlar; bu FU o sözleşmenin CRM tüketicisidir | `execution/domains/platform-shared-services/module-packs/MOD-0024-WC1-work-item-provider-projection.md` |
| Keşif bulgusu CAND-CAP-0006-WC1 | Eski takma ad (BİLGİ); çakışma değil | keşif raporu |
| Keşif bulgusu gateway `work-items` → 5057 | Platform'un kendi uçları; CRM rotası değil | `gateway/Diten.ApiGateway/ocelot.json:2023-2047` |

**Ev kararı.** Kalemler iki kardeş pakete yayılır (planlı ziyaret ve iptal FU01'de, rapor ve 48 saat kuralı FU02'de) ve
iş Platform'la bir sözleşmedir; ayrı onay döngüsü ister. Bu yüzden FU01 / FU02'ye ek değil, ayrı FU. Hafta onayı
WP-VP-3A'nın (Ziyaret Planlama Faz 3) davranışını kiracı ayarıyla genişletir; aynı paket içinde, çünkü onay kalemleri
Work Center'a bu FU'nun açtığı yoldan değil Workflow'dan düşse de iki parça aynı sahip kararından (T8) doğdu ve aynı
temsilci deneyimini (Work Center'daki iş listesi) tamamlar.

**Sahip kararıyla istisna.** 2026-11-13 kaydı "Görev Merkezi kısmını MVP-5 bittikten sonra ekleriz" der
(`docs/records/decisions/2026-11/workcenter-integration-analysis-2026-11-13.md:6-7`). T8 bunun sahip onaylı
istisnasıdır (T8-1, Beste 2026-12-02): paket şimdi yazılır; kodun zamanı MOD-0024 takvim paketine bağlanır.

## 1. Module Summary

**Amaç.** Temsilci gününü tek yerden yönetsin: Work Center (Platform Görev Merkezi) bugün Workflow onaylarını,
görevleri ve toplantı davetlerini gösterir; ziyaretler yalnız CRM Ziyaret Çalışma Alanı'ndadır. Bu FU:

- CRM'i Work Center'a **uzak sağlayıcı** olarak bağlar (`ProviderCode = crm-visits`); yeni Platform sınıfı yazılmaz —
  Platform'da tek yapılandırma satırı (Ali, T8-6).
- Ziyaret kalemini CRM'in zaten hesapladığı **türetilmiş iş durumundan** üretir (`VisitWorkStatus.Derive`,
  `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitReport/VisitWorkStatus.cs:42`); yeni saklanan
  alan yok.
- Kiracı ayarı açıksa hafta planı onayını temsilciden yöneticiye taşır; onay MOD-0023 turudur ve mevcut Workflow
  sağlayıcısıyla Work Center'a gelir.

**Hedef kullanıcı.** Saha temsilcisi (kendi ziyaretleri, kendi haftası); yönetici (Workflow şablonunda pozisyonla
tanımlanan onaycı); kiracı yöneticisi (ayar).

**Kapasite özeti.**

| Parça | Bugün | Bu FU sonrası |
|---|---|---|
| Ziyaret kalemi Work Center'da | yok | bugün / sürüyor / kaçırıldı / rapor eksik ziyaretler, 48 saat penceresinde |
| İptal | yalnız Ziyaret Çalışma Alanı'nda | Work Center'dan da (aynı CRM komutu) |
| Başlat / rapor | Ziyaret Çalışma Alanı (kanıtlı) | değişmez; Work Center kaleminden o ziyarete bağlantı |
| Hafta onayı | temsilci kendi haftasını onaylar (WP-VP-3A) | ayar kapalı → aynı; ayar açık → "Onaya gönder" → yönetici onayı |
| Yönetici onay kalemi | yok | Workflow sağlayıcısıyla Work Center'da (onayla / iade et) |

**ARCH GATE (bağlayıcı).** Temsilciye görünen hiçbir yüzeyde strateji şablonu, kampanya, segment ya da "play" bilgisi
yer almaz. Planlı ziyaret kaydında bu alanlar vardır (`PlannedVisit.cs:90` `CampaignId`, `:246` ve `:330`
`StrategyTemplateId`, `:328` `SegmentId` — `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/PlannedVisit.cs`);
projeksiyon ve onay turu başlığı bunları **taşımaz**; içerik yolculuğu / aşama alanları da (§4.1) aynı yasağın
içindedir. Sabotaj ve test: §16 AC-6, §17 S-1.

## 2. Ownership and Boundaries

**Kapsam içi (CRM — Beste):**
- Sağlayıcı uçları: projeksiyon (GET) + eylem (POST), CRM servisinde (§3).
- Kalem eşlemesi (§4.1), iptal eylemi köprüsü, bağlantı (deep link) üretimi.
- Hafta onayı: yeni küçük kayıt (`PlanningWeekApproval`, §4.2), "Onaya gönder" / "Geri çek" komutları, MOD-0023 sonuç
  uygulayıcısına yeni tür, hafta durumunun ekranda gösterimi (mevcut Ziyaret Çalışma Alanı / Ziyaret Planlama hafta
  başlığı).
- Kiracı ayarı (`VisitPlanApprovalPolicy`, §4.3) ve mevcut Ziyaret Kanıt Ayarları sayfasına küçük bir bölüm (T8-AYAR).
- CRM'in kendi çeviri anahtarları 7 dilde (T8-5; §11.3).
- Mevcut `CancelPlannedVisitCommand`, `ApplyPlanningSessionCommand` ve hafta onayı yoluna merkezi denetim bildirimi
  (AUD-001 yol b; Workflow sonucu işaretli iç komutla — K-FU08-7; §21).
- Yeni izin anahtarı CRM manifestinde (§14) + `Perm.Entity` satır adı 7 dilde (Rol İzinleri defteri).
- MOD-0149 `[RequireTokenTenant]` yerleşim testi `AC_AR_15` listesinin iki yeni uçla genişletilmesi ve özniteliğin
  yerleşim notunun güncellenmesi (K-FU08-5, Beste 2026-12-07; XMC-001 sahibi Beste, aynı domain).

**Kapsam dışı:**
- Platform yapılandırma satırı (`WorkAggregation:RemoteProviders`), servisler arası adres, geçici `dev-reference`
  satırının kaldırılması → **Ali / Platform** (T8-6).
- Work Center takviminde sağlayıcı kalemlerinin gösterilmesi, takvim ucunun Gateway rotası → **MOD-0024 takvim paketi
  (Ali)**.
- Workflow şablonu `CRM-VISIT-PLAN-WEEK`'in kiracıda oluşturulması → ayrı CFG adımı (W3-CFG emsali; §19).
- Yönetici kalemleri (süresi dolan rapor `NeedsManagerAttention`, `VisitWorkStatus.cs:96`), ekip görünümü
  (`scope=team`), satır bazında yönetici panosu → sonraki FU (§20).
- Mobil değişiklik: mobil Platform `work-items` API'sini kullanır (Ali, cevap 4); CRM'e yeni mobil ucu yok.
- Tüzel kişilik / iş birimi katmanlı ayar → v1'de yalnız kiracı düzeyi (T8-3).
- Work Center / Platform kodundaki üç boşluk (köprünün dil başlığı, Kanban hızlı düğmesi, `Tasks/api.js` ret haritası)
  → **Ali** (K-FU08-9, §18).
- `.antigravity/**`, `ocelot.json`, Platform kodu, Workflow motoru, başka domain'ler.

**Sahip olunan nesneler** §3'te. **SoR sınırı:** ziyaret ve hafta planı CRM'de (MOD-0155) kalır; Work Center durum
tutmaz (`lifecycleOwner = crm-visits`); onay turu MOD-0023'tedir, sonucu CRM uygular.

## 3. Owned Objects

### 3.1 Sağlayıcı

| Tür | Ad | Not |
|---|---|---|
| Controller | `VisitWorkItemProviderController` (`Diten.CrmService.Api/Controllers/CRM/`) | yalnız iki eylem (`Projection`, `Dispatch`); `[RequireTokenTenant]` her iki eylemde (K-11 emsali, `Diten.CrmService.Api/Filters/RequireTokenTenantAttribute.cs:7-19`) — yerleşim kuralı MOD-0149 testine bağlı, K-FU08-5 ile genişletilir (AC-30) |
| Uç (okuma) | `GET api/crm/work-items/projection?scope=self\|team` | `[HasPermission("crm.planned-visit.read")]`; `scope=team` → boş liste (v1, ekip yok; DCP-004 §7.2) |
| Uç (yazma) | `POST api/crm/work-items/{itemId}/actions/{actionCode}` | `actionCode` kapalı küme: `cancel`; `[HasPermission("crm.planned-visit.manage")]` |
| Zarf | `VisitWorkItemEnvelope` (yalnız bu iki uç; `data`, `statusCode`, `isSuccessful`, `errors`, `reason_code`) | CRM `Response<T>` `reason_code` taşımaz (`Diten.CrmService.Application/Common/Models/Response.cs:3-21`); Platform köprüsü yalnız `reason_code` okur (`RemoteWorkItemGateway.cs:212-218`). Emsal: `ReferenceWorkItemProviderController.cs:246-262` yerel `Envelope`'u (AC-26) |
| Query | `GetVisitWorkItemsQuery` + `GetVisitWorkItemsHandler` (QueryHandlers/) | `VisitWorkStatus.Derive` yeniden kullanılır; iptal neden listesi `GetVisitReasonsHandler`'ın okuduğu küme (`visit-outcome-reason`, applies_to ∋ cancel) |
| Query (koruma) | `GetVisitWorkItemActionTargetQuery` + handler (QueryHandlers/) | eylem hedefini doğrular: kiracı, **çağıranın kendi kaynağı** (read-all sahibi dahil başkasınınki 404), `actionCode`, iş durumu `today`; kalemin sürümünü döndürür. Yazma yapmaz |
| Command | YENİ YAZMA KOMUTU YOK | `Dispatch` eylemi koruma sorgusundan sonra mevcut `CancelPlannedVisitCommand`'ı gönderir (`ReasonCode` = `payload.reasonCode`, `Note` = `payload.note`, `CancellationReason` = null, `ExpectedVersion` = `payload.expectedVersion`); yeni iş kuralı ve denetim istisnası yok (§21) |
| DTO | `VisitWorkItemProjectionDto` ve alt kayıtları | DCP-004 §2 alanları; isteğe bağlı alan GÖNDERİLMEZ (null değil) |
| Sabit | `VisitWorkItemContract` (`ProviderCode = "crm-visits"`, `ContractVersion = "1.0"`, durum eşlemesi, eylem kodları, `reason_code`'lar) | |

Yol seçimi: CRM rotaları `api/crm/...` biçimindedir; satırdaki `ProjectionPath` / `ActionPathTemplate` varsayılanı
(`api/v1/work-items/...`, `services/Diten.Platform/src/Diten.Platform.Infrastructure/Settings/RemoteWorkItemProviderOptions.cs`)
satırda geçersiz kılınır (alanlar bu amaçla var). Gerekçe: CRM'in rota sözleşmesi + Gateway'deki `/api/v1/work-items/*`
rotaları Platform'a (5057) gider (`ocelot.json:2023-2047`), adların karışması önlenir.

**Neden ayrı yazma komutu yok (F-11).** İlk taslaktaki `DispatchVisitWorkItemActionCommand` kendi kaydını
değiştirmeyen bir yönlendiriciydi ve denetim defterinde istisna satırı isterdi (CRM istisna sabiti bugün 0,
`AuditTrailStandardTests.cs:65`). Koruma bir sorguya, yazma mevcut işaretli komuta bırakıldı. Mevcut iptal handler'ı
read-all sahibine başkasının ziyaretini açar (`CancelPlannedVisitHandler.cs:74-78`); Work Center yalnız `scope=self`
olduğundan koruma sorgusu bunu **daraltır** (yalnız kendi kaynağı). Koruma ile yazma arasında ziyaret değişirse
(`ResourceId` dahil) sürüm artar ve iptal `payload.expectedVersion` ile 409 döner (`CancelPlannedVisitHandler.cs:125-129`).

### 3.2 Hafta planı yönetici onayı

| Tür | Ad | Not |
|---|---|---|
| Entity | `PlanningWeekApproval` (EntityBase, `IWorkflowApprovable`) | §4.2; koleksiyon `crm_planning_week_approvals`; `Id` (kiracı, oturum, hafta)'dan **belirlenimli** üretilir (§4.2 gönderme sırası) |
| Repository | `IPlanningWeekApprovalRepository` + Mongo uygulaması | kiracı kapsamlı her okuma |
| Birim-iş | `IPlanningSessionApplyUnitOfWork`'e iki yöntem: `SubmitWeekForApprovalAsync` (onay kaydı + atomlar + oturum haftası) ve `ApplyWeekApprovalOutcomeAsync` (onay kaydı + oturum haftası + ziyaret iptalleri) | mevcut `ApplyAsync` / `ReopenWeekAsync` gibi tek Mongo işlemi, ya hep ya hiç (`PlanningSessionCommandHandlers.cs:475`, `:523`, `:685`; işlem açan birim-işler defter satırı `Diten.CrmService.md:33`) |
| Command | `SubmitPlanningWeekForApprovalCommand` | ayar açıkken "haftayı onayla" yerine; yazım sırası ve telafi §4.2 |
| Command | `WithdrawPlanningWeekApprovalCommand` | yalnız gönderen; tur iptal; sonucu uygulayıcı uygular (§4.2 sonuç tablosu `cancelled`) |
| Command (iç) | `ApplyPlanningWeekApprovalOutcomeCommand` (HTTP ucu YOK; `ICentralAuditDeclaration`, yol b — K-FU08-7) | MOD-0023 sonucunun TEK yazım yolu: olay tüketicisi, okumada uzlaştırıcı ve geri çekme bu komutu gönderir (§4.2, §21) |
| Uygulayıcı | `WorkflowApprovalOutcomeApplier`'a yeni tür `crm.visit-plan-week` | `Handles` + yönlendirme; bu tür için kaydı kendisi yazmaz, iç komutu gönderir |
| Uç | `POST api/crm/visit-plan/sessions/{planningSessionId}/weeks/{weekStart}/submit` | `crm.visit-plan.apply` + `crm.planned-visit.manage` (apply ile aynı ikili, `VisitPlanningController.cs:46-48`) |
| Uç | `POST api/crm/visit-plan/sessions/{planningSessionId}/weeks/{weekStart}/withdraw` | aynı ikili |
| Uç | `GET api/crm/visit-plan/week-approvals/{id}` | `crm.visit-plan.read`; onay kaydından oturum + hafta + durum + gerekçe döner (bağlantının çözümü; okumada uzlaştırma tetikler); oturumun okuma kuralı (`ICallerScope`) aynen |
| Workflow türü | `WorkflowApprovalKind.VisitPlanWeek` = (`crm.visit-plan-week`, `CRM_VISIT_PLAN_WEEK`, bağlantı `id => $"/CRM/VisitWorkspace?weekApproval={id:D}"`) | `WorkflowApprovalCore.cs:37-48` kalıbı; bağlantı `Func<Guid, string>` ile **onay kaydı kimliğinden** üretilir (`:37`), kalıp genişletilmez; sayfa kimliği yukarıdaki okuma ucuyla haftaya çözer (F-14) |
| Ayar | `IAuthoringApprovalSettings.VisitPlanWeekTemplateCode` + varsayılan `CRM-VISIT-PLAN-WEEK` | `WorkflowApprovalCore.cs:20-33` kalıbı (yapılandırma, kod sabiti değil) |

### 3.3 Kiracı ayarı

| Tür | Ad | Not |
|---|---|---|
| Entity | `VisitPlanApprovalPolicy` (EntityBase; kiracı başına tek kayıt) | §4.3 |
| Query / Command | `GetVisitPlanApprovalPolicyQuery`, `UpdateVisitPlanApprovalPolicyCommand` | `ExpectedVersion` zorunlu |
| Uç | `GET` / `PUT api/crm/visit-plan/approval-policy` | okuma `crm.visit-plan.read`; yazma `crm.visit-plan-approval-policy.manage` (YENİ, §14). Yol `visit-plan/` altında: mevcut Gateway rotası `/api/crm/visit-plan/{everything}` (GET, POST, PUT; `ocelot.json:3406-3422`) karşılar, `ocelot.json` değişmez (F-9) |
| Ekran | Ziyaret Kanıt Ayarları sayfasına (`/CRM/VisitEvidenceSettings`) üçüncü sekme "Hafta planı onayı" | T8-AYAR: mockup YOK, Golden Compact, yeni bağımsız sayfa YOK |

## 4. Entity Fields

### 4.1 Projeksiyon kalemi

Saklanmaz — okuma anında üretilir.

DCP-004 §2 kuralı: her alan için modül değeri → kalemdeki değeri → yoksa ne olur.

| Alan | CRM kaynağı | Değer | Yoksa |
|---|---|---|---|
| `fixtureKind` | sabit | `workItem` | — |
| `id` | `PlannedVisit.Id` | GUID metni | — |
| `workIntent` | sabit | `task` | — |
| `assignmentMode` / `ownershipState` / `admissionState` | sabit (kalem çağıranın kendi ziyareti) | `direct` / `assigned` / `admitted` | — |
| `normalizedStatus` | iş durumu | `today`, `missed`, `report_missing` → `Pending`; `in_progress` → `InProgress` | — |
| `taskLifecycle` / `timerState` | CRM'de karşılığı yok | `notApplicable` (DCP-004 §2 "uydurma değer değil") | — |
| `executionState` | `VisitExecution` | `in_progress` → `active`; diğerleri `notStarted` | — |
| `systemState` | sabit | `fresh` | — |
| `actionDepth` | sabit | `deeplink` (asıl iş — başlat / rapor — CRM'de; T8-2) | — |
| `title` | hedef görünen adı (hekim / kurum; kullanıcı verisi) | `{ kind: display, text, locale: "und" }` (MDM emsali, `GetProductAbbreviationWorkItemsHandler.cs:171`) | ad çözülemezse `{ kind: resource, key: "CrmVisits_Title_Unnamed" }` |
| `nativeStatus` | iş durumu kodu | `code` = iş durumu; `label` = `{ kind: resource, key: "CrmVisits_NativeStatus_<Durum>" }` | — |
| `source` | — | `providerCode: crm-visits`, `providerContractVersion: 1.0`, `objectType: crm.planned-visit`, `objectId`, `deepLink` | — |
| `source.deepLink` | iş durumu | `today` / `missed` / `in_progress` → `/CRM/VisitWorkspace?visit={id}`; `report_missing` → `/CRM/VisitWorkspace?visit={id}&panel=report` | ilk sürümde her kalemde dolu (göreli yol, `fixture-contract.js:230-234` güvenli bağlantı kuralı) |
| `lifecycleOwner` | sabit | `crm-visits` | — |
| `workItemCapabilities` | — | boş dizi (veri olmadan yetenek yok, DCP-004 §2) | — |
| `dueAt` | `PlannedDate` + `PlannedStartTime` / rapor son anı | `today` / `missed` / `in_progress` → planlı başlangıç (saat yoksa günün sonu, UTC); `report_missing` → `VisitReportDeadline.For(PlannedDate)` (`VisitReportDeadline.cs:21`) | alan gönderilmez |
| `actions` | iş durumu + neden listesi | yalnız `cancel`, yalnız iş durumu `today` olan kalemde (başlamamış: başlamış ziyaret `in_progress`, bitmiş `report_missing` olur, `VisitWorkStatus.cs:72-91`) **ve** iptale uygulanan en az bir neden okunduysa. `missed` kalemde iptal YOK (geçmiş gün 409 `cancel-past-day`, `CancelPlannedVisitHandler.cs:93-103`); yalnız bağlantı (F-2). Eylem alanları aşağıda "İptal eylemi" | boş dizi |
| `taskType` | iptal neden listesi (`visit-outcome-reason`, applies_to ∋ cancel; `GetVisitReasonsHandler.cs:58-62` süzgeci) | yalnız `cancel` projekte edilen kalemde: `{ id: "crm.planned-visit", code: "crm.planned-visit", name: "crm.planned-visit", cancellationOutcomes: [ { code, label: { kind: display, text, locale }, requiresReason } ] }`; `requiresReason` = nedenin `requires_note`'u; etiket `GetVisitReasonsHandler.LabelOf` (`:70-81`). `completionOutcomes` GÖNDERİLMEZ | gönderilmez (iptalsiz kalem) |
| `primaryActionCode` | — | GÖNDERİLMEZ: iptal hiçbir zaman satırın ana eylemi değildir (K-FU08-3, Ali 2026-12-07; `WorkAggregationModels.cs:392-396`) | — |
| `concurrency` | `PlannedVisit.Version` (`EntityBase.cs:15`) | `{ kind: version, token }` | eylem varsa zorunlu (`ReferenceWorkItemProviderController.cs:233`) |
| `priority`, `assignee`, `requester`, `checklist`, `subtasks`, `gates`, `escalation`, `waitingContext` | — | GÖNDERİLMEZ | — |

**İptal eylemi (`actions[0]`, tek eylem).** Alanlar Tasks sağlayıcısının iptal emsaliyle
(`TaskWorkItemProvider.cs:3047-3049`: `requiresConfirmation: true`, `riskLevel: "destructive"`):

| Alan | Değer | Neden |
|---|---|---|
| `code` / `semanticType` | `cancel` / `cancel` | Work Center kapanış sözlüğü `cancel` kodunu `cancellationOutcomes`'a bağlar (`WorkCenterNext/app.js:7979-7990`) |
| `label` | `{ kind: resource, key: "CrmVisits_Action_Cancel" }` | K-FU08-8 (Beste 2026-12-07): yeni anahtar, 7 dil; `WorkAggregation_Action_Cancel` "Görevi iptal et" kullanılmaz |
| `riskLevel` | `destructive` | satır önceliği yıkıcı eylemi öne almaz (`mock-data.js:264-265`, `app.js:675-678`) (F-3) |
| `requiresConfirmation` | `true` | emsal; neden listesi boşken bile tek tıkla iptal olmaz |
| `requiresReason` | `false` | **ölçüm:** `true` iken tarayıcı yalnız metin kutulu gerekçe penceresini açar ve neden kodu göndermez (`app.js:10272`, `:10441-10444` → `applyAction(item, action, reason, …)`); neden seçicisi yalnız bu dalın SONRASINDA, `taskType.cancellationOutcomes` doluysa açılır (`:10461`, `:10480`). Neden zorunluluğu seçicidedir (`ClosureOutcomeRequired`, `:10605-10608`), not zorunluluğu nedenin `requiresReason`'ındadır (`:10611-10623`). T8-2'nin "neden kodu + not zorunlu" kuralı aynen; taşıyıcısı budur (§19) |
| `targetStatus` | GÖNDERİLMEZ | Kanban sürüklemesiyle iptal tetiklenmez (`app.js:7166-7167` sürükleme yalnız `targetStatus`'lu eylemde) |
| `enabled` | `true` (izin yoksa Platform `PERMISSION_DENIED` ile kapatır, `HttpWorkItemProvider.cs:165-188`) | — |

**Gövde (ölçüldü).** Tarayıcı `cancel` için genel gövdeyi gönderir: `{ expectedVersion, reasonCode: outcomeCode || null,
note: reason || null }` (`app.js:7968-7969`, `:8270-8274`) + `idempotencyKey`; Platform bunu
`{ providerCode, payload: WorkItemActionPayloadDto }` olarak aynen iletir (`HttpWorkItemActionDispatcher.cs:99-100`,
`:186-188`; `Dispatch/WorkItemActionDispatchModels.cs:75-79`). CRM `payload.reasonCode` → `ReasonCode`,
`payload.note` → `Note` okur; `payload.reason` OKUNMAZ (bu gövdede hep null). `reasonCode` yoksa 400
`CRM_VISIT_WI_REASON_REQUIRED` — eski serbest metin yolu (`CancelPlannedVisitHandler.cs:51-60`) Work Center'dan açılmaz.

**Etiket dili — AÇIK (K-FU08-9-A).** Platform köprüsü CRM'e yalnız `Authorization`, `X-Tenant-Id`, `X-Correlation-Id`
iletir (`RemoteWorkItemGateway.cs:99-121`); `Accept-Language` yok, JWT'de dil talebi yok (ölçüldü). Dil gelmezse
`GetVisitReasonsHandler.NormalizeLanguage` `en` döner (`:84-90`) → Türkçe kullanıcı İngilizce neden adı görür. Karar
Ali'de (§18); karar gelene kadar DL-1'in iptal yarısı kabul edilemez (sözleşme taşır, dil kaynağı yok).

**Yasak alanlar (ARCH GATE):** `CampaignId`, `StrategyTemplateId`, `SegmentId` (`PlannedVisit.cs:90`, `:246`, `:328-330`),
içerik yolculuğu ve aşama alanları — `ContentEngagementJourneyId` / `ContentEngagementJourneyStageId`
(`PlannedVisitsController.cs:85-87`), içerik referansının `JourneyId`, `StageId`, `StageIndex`, `StageCode`,
`JourneyDisplayName`, `StageDisplayName`, `ContentSource` (`PlannedVisit.cs:229-249`), içerik kalemlerinin `JourneyCode`,
`StageName` (`:255-268`) — ve ürün öncelik bilgisi projeksiyonun hiçbir yerinde (başlık, etiket, `taskType`, bağlantı
sorgusu dahil) yer almaz. Takvim okuyucusunun segment rozeti (`GetWorkspaceCalendarHandler.cs:65-66`,
`IContactSegmentSetReader`) projeksiyonda **yeniden kullanılmaz**: projeksiyon takvim DTO'sunu değil, yalnız
`PlannedVisit` + rapor + yürütme + hedef adını okur (F-15).

**Kalem seçimi.** Çağıranın kaynağı (`ResourceId`) için, iptal / arşiv dışındaki planlı ziyaretler; türetilmiş durum
∈ {`today`, `in_progress`, `missed`, `report_missing`}. Pencere: `PlannedDate` ∈ [bugün − 2 gün, bugün]: kilit anı
planlı günün ertesi 00:00Z + 48 saattir (`VisitReportDeadline.cs:16-18`), yani D günü ziyareti D+3 00:00Z'de `expired`
olur; bugün − 2'den eskisi her zaman `expired`'dır (`VisitReportDeadline.cs:23`, `VisitWorkStatus.cs:62-65`). Üst sınır:
en çok 50 kalem, `dueAt` artan; kesilirse kesildiği günlüğe yazılır (BL-303 sırayla çağırma riski,
`workcenter-integration-analysis-2026-11-13.md` "Risk BL-303"). `planned` (gelecek gün) ve `expired` kalem değildir.

### 4.2 Hafta onay kaydı

`PlanningWeekApproval` — yeni, saklanır.

| Alan | Tip | Zorunlu | Kural |
|---|---|---|---|
| `Id`, `TenantId`, `Version`, `CreatedAt/By`, `UpdatedAt/By`, `IsDeleted`, `DeletedAt` | EntityBase | evet | soft delete |
| `PlanningSessionId` | Guid | evet | kiracı kapsamlı okunur |
| `WeekStart` | string `yyyy-MM-dd` (Pazartesi) | evet | `PlanningWeek.WeekStart` ile aynı biçim |
| `ResourceId` | string | evet | oturumun temsilcisi; onay turu görüntü bağlamına yalnız görünen ad girer |
| `Status` | string | evet | `draft` · `in_review` · `approved` · `returned` (IWorkflowApprovable `Status`) |
| `ReviewRounds`, `Decisions` | liste | evet | `WorkflowApprovable.cs` kalıbı |

İndeks: benzersiz `(TenantId, PlanningSessionId, WeekStart)` + `IsDeleted == false` filtresi; `(TenantId, Status)`.

**Hafta durumu (`PlanningWeekStatus`, `PlanningSession.cs:144-151`) ekleri:** `pending_approval` (saklanır), `returned`
(saklanır). Görünen durum (`PlanningWeekDisplayStatus`, `:162-167`) ekleri: `pending_approval`, `returned`.
Tarihçe eylemleri (`PlanningWeekActions`, `:155-158`) ekleri: `submit`, `withdraw`, `return`. Onay kaydı durumu:
`draft` · `in_review` · `approved` · `returned`.

**Akış (ayar açık):**
1. Temsilci "Onaya gönder" → yazım sırası aşağıda (G-1…G-6). MOD-0023 kapalıysa 503 ve **hiçbir kayıt değişmez**.
2. Beklerken: ziyaretler **yapılabilir** (başlat, rapor); hafta temsilcinin düzenlemesine kapalıdır: hafta onayı
   (`ApplyPlanningSessionCommand` `WeekStart`), yeniden planlama (`ReplanPlanningSessionCommand`), yeniden açma, pin /
   ekstra → 409 `week_pending_approval`. Temsilci "Geri çek" ile turu iptal edebilir.
3. Sonuç MOD-0023'ten gelir ve yalnız iç komutla uygulanır (U-1…U-6, sonuç tablosu).
4. Görev ayrılığı: gönderen kendi turunu onaylarsa uygulayıcı onaylamaz (mevcut kural, `WorkflowApprovalCore.cs:10-16`);
   sonuç tablosundaki "onay, görev ayrılığı reddi" satırı uygulanır.

**Gönderme — yazım sırası, birim-iş, telafi (F-7).** Çekirdek önce MOD-0023 turunu açar, sonra kaydı yazar
(`WorkflowApprovalCore.cs:168-196`); FU08 bu sırayı korur ve kayıt yazımını genişletir:

| Adım | Ne | Başarısızlıkta |
|---|---|---|
| G-1 | Doğrula: ayar açık; hafta yok / `reopened` / `returned`; geçmiş değil; açık tur yok | 400 / 409, hiçbir şey yazılmaz |
| G-2 | Atomları bellekte kur (bugünkü hafta onayıyla aynı motor çağrısı, `PlanningSessionCommandHandlers.cs:477-487`) | motor hatası aynen, hiçbir şey yazılmaz |
| G-3 | Onay kaydını yükle ya da bellekte kur; `Id` = (kiracı, oturum, hafta)'dan belirlenimli GUID; tur no = `NextRoundNo()`; idempotency anahtarı `crm.visit-plan-week:{id}:r{n}` (`WorkflowApprovalCore.cs:48`) | — |
| G-4 | MOD-0023 turunu çağıranın token'ıyla başlat | `FromStart` eşlemesi (`:84-92`): şablon yok 409 `workflow_template_missing`, 403, 400, kapalı 503 — **hiçbir kayıt yazılmamıştır** |
| G-5 | TEK Mongo işlemi (`SubmitWeekForApprovalAsync`): onay kaydı `in_review` + tur; atomlar; oturum haftası `pending_approval` + `submit` tarihçesi | sürüm çakışmasında bir kez yeniden yükle-dene (çekirdek `:179-193` kalıbı); yine olmazsa G-6 |
| G-6 | Telafi: açık MOD-0023 görevini iptal et (`CancelTaskAsync`, anahtar `…:r{n}:abort`, neden `CRM_VISIT_PLAN_WEEK_SUBMIT_ABORTED`) ve 409 (çakışma) / 503 dön | telafi de başarısızsa: CRM'de tur yazılmadığı için tur no ve anahtar aynı kalır; temsilcinin yeniden denemesi aynı anahtarla aynı turu alır ve G-5'i tamamlar. Yeniden deneme hiç olmazsa açık görev karar alınca uygulayıcıda `NoMatchingOpenRound` ile yok sayılır (`:524-528`, günlük `approval.outcome_ignored`). MOD-0023'ün aynı anahtara aynı örneği döndürmesi ölçülmedi: DL-2'de sahte istemciyle anahtar eşitliği test edilir (S-37), canlı davranış E4'te |

Belirlenimli `Id` neden: tur yazılmadan düşen bir göndermenin yeniden denemesi yeni bir kayıt kimliği ve dolayısıyla
yeni bir idempotency anahtarı üretirse MOD-0023'te ikinci, sahipsiz bir tur açılır. Benzersiz indeks yine durur.

**Sonuç uygulama — iç komut, birim-iş, yeniden deneme (F-7, K-FU08-7).** Çekirdek uygulayıcı tek kayıt değiştirir ve
kapalı tura ikinci uygulamayı yok sayar (`WorkflowApprovalCore.cs:516-528`); FU08 sonucunun yan etkileri (oturum
haftası, ziyaret iptalleri) bu yüzden onay kaydıyla **aynı işlemde** yazılır — yarıda kalan uygulama olmaz.

| Adım | Ne | Başarısızlıkta |
|---|---|---|
| U-1 | Uygulayıcı (`crm.visit-plan-week` türü) yeni bir DI kapsamı açar, kaydın kiracısını `TenantContext.SetTenant` ile sabitler (emsal `PreOrderTransmissionHostedService.cs:82-84`), sistem aktörü işaretini açar (U-6) ve `ApplyPlanningWeekApprovalOutcomeCommand(tenantId, approvalId, workflowInstanceId, outcome, completedBy, reasonCode, completedAt)` gönderir | — |
| U-2 | Komut: kaydı yükle; açık tur yok ya da örnek kimliği farklı → `IsSuccessful = false`, 409 `week_outcome_not_applicable` (uygulayıcı bunu `NoMatchingOpenRound` okur, hata saymaz) | denetim kaydı yazılmaz: ortak iletici başarısız komutu yazmaz (`CentralAuditBehavior.cs`, `ICentralAuditDeclaration.cs:5-9`) |
| U-3 | `approved` ve karar veren bilinmiyor → ertelenir (çekirdek kuralı `:508-512`) | aynı (U-2 yanıtı) |
| U-4 | Oturumu, haftayı, haftanın ziyaretlerini, raporlarını, yürütmelerini oku; sonuç tablosuna göre onay kaydı + hafta + iptal listesi hesapla | okuma hatası → komut başarısız, hiçbir şey yazılmaz, tur açık kalır |
| U-5 | TEK Mongo işlemi (`ApplyWeekApprovalOutcomeAsync`): tur kapanır + karar; onay kaydı durumu; oturum haftası durumu + tarihçe; iptal edilen ziyaretler | sürüm çakışmasında bir kez yeniden yükle-dene (`:514`); yine olmazsa başarısız, tur açık kalır → **yeniden deneme:** okumada uzlaştırma (aşağıda). Olay gelen kutusu olayı bir kez işler (`ClaimWorkflowOutcomeConsumer.cs:97`); düşen tüketici uygulamasının yeniden denemesi okumadır |
| U-6 | Komut başarıyla bitince ortak iletici bir merkezi kayıt yazar (yol b): `LifecycleTransition`, `PlanningWeekApproval`, kiracı = kaydın kiracısı, aktör türü `System` | `CrmCentralAuditScope` HTTP bağlamı yokken `System` yazar (`CrmCentralAuditScope.cs`, defter `Diten.CrmService.md:40`); okumada uzlaştırma ise okuyanın HTTP bağlamında çalışır ve kayıt okuyanı aktör yazardı → FU08 `CrmCentralAuditScope`'a uygulayıcının açtığı ortam işaretini (AsyncLocal) ekler: işaret açıkken aktör `System`, kimlik / ad boş. Karar veren merkezi kayıtta değil, onay kaydının `Decisions`'ında ve MOD-0023 görevindedir |

**Sonuç tablosu.**

| MOD-0023 sonucu | Onay kaydı | Oturum haftası | Ziyaret iptali (iptal kodu) |
|---|---|---|---|
| `approved` | `approved`, `ApprovedAt/By` = karar veren | `approved`, `ApprovedAt/By` = karar veren, `approve` tarihçesi | yok |
| `approved`, görev ayrılığı reddi | `returned`, tur neden kodu `crm_visit_plan_week_sod` | `returned`, `return` tarihçesi (aynı kod) | K-FU08-6 kapsamı (`week_returned`) |
| `rejected` (iade) | `returned` | `returned`, `return` tarihçesi + gerekçe | K-FU08-6 kapsamı (`week_returned`) |
| `timed-out` | `returned`, tur neden kodu `approval_timed_out` | `returned`, `return` tarihçesi (aynı kod) | K-FU08-6 kapsamı (`week_returned`) |
| `cancelled` (geri çekme) | `draft` | `reopened` (mevcut saklı durum: düzenlenebilir, yeniden onaylanabilir — `PlanningSessionCommandHandlers.cs:473-475`), `withdraw` tarihçesi | K-FU08-6 kapsamı (`week_withdrawn`) |

**İptal kapsamı (K-FU08-6, Beste 2026-12-07; F-6).** Yalnız `PlannedDate` ≥ bugün (UTC; iptal komutunun saati,
`CancelPlannedVisitHandler.cs:94`), **başlamamış** (yürütme kaydı yok), raporu olmayan ve iptale geçişi izinli ziyaretler
iptal edilir. Başlamış ve geçmiş günün ziyaretleri **kalır** (geçmiş gün iptal yasağı `CancelPlannedVisitHandler.cs:93-103`
ve süresi dolan raporun yönetici dikkati `VisitWorkStatus.cs:94-97` bozulmaz). Raporlananlar kalır (K-FU08-2).
Yeniden açma mekaniği (`PlanningSessionCommandHandlers.cs:642-675`) örnek alınır ama tarih ve başlama süzgeci eklenir:
yeniden açma geçmiş haftayı reddeder (`:630-634`), iade ise geçmişe kalmış haftaya da gelebilir — o hafta için iptal
listesi boştur, yalnız durum değişir. Geri çekme ve zaman aşımı aynı kapsamı kullanır (ayrı karar yok; aynı mekanik).

**Uzlaştırmayı tetikleyen okumalar.** Açık turu `ReconcileAfterSeconds`'tan (varsayılan 120 sn,
`WorkflowApprovalCore.cs:33`, `:619`) eski kayıtlar şu okumalarda MOD-0023'e sorulur: `GET api/crm/visit-plan/sessions/{id}`
(hafta başlığı), `GET api/crm/visit-plan/sessions` (oturum listesi) ve `GET api/crm/visit-plan/week-approvals/{id}`
(bağlantı çözümü). MOD-0023 sorunu okumayı bozmaz (`:668-672`).

**Ayar kapalı:** bugünkü davranış birebir (temsilci onaylar → `approved`). Ayar kapatıldığında açık turlar kendiliğinden
onaylanmaz; karar verilene ya da geri çekilene kadar sürer.

### 4.3 Onay ayarı kaydı

`VisitPlanApprovalPolicy` — yeni, kiracı başına tek kayıt.

| Alan | Tip | Zorunlu | Kural |
|---|---|---|---|
| EntityBase alanları | — | evet | |
| `WeekApprovalRequired` | bool | evet | varsayılan `false` (kayıt yoksa `false` okunur; yazım yok — okuma anı varsayılanı) |

İndeks: benzersiz `(TenantId)` + `IsDeleted == false`. Form alanı sayısı: 1 (`form_field_count: 1`).

## 5. Repo Scope

- `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/` — `VisitWorkItemProviderController.cs` (yeni),
  `VisitPlanningController.cs` (submit / withdraw eylemleri, `week-approvals/{id}` okuması), `VisitPlanApprovalPolicyController.cs`
  (yeni; rota `api/crm/visit-plan/approval-policy`).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitWorkItems/` (yeni klasör: sözleşme, zarf,
  projeksiyon sorgusu, eylem koruma sorgusu, handler'lar — yazma komutu yok).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitPlanning/` — submit / withdraw komutları, iç
  komut `ApplyPlanningWeekApprovalOutcomeCommand`, hafta durumu ekleri; `Commands/PlanningSessionCommands.cs`:
  `ApplyPlanningSessionCommand`'a `ICentralAuditDeclaration` (yol b, davranış değişmez); bekleyen hafta kilidi (409
  `week_pending_approval`) hafta onayı, yeniden planlama (`ReplanPlanningSessionHandler`) ve yeniden açma handler'larında.
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Approvals/WorkflowApprovalCore.cs` (yeni tür +
  şablon ayarı + uygulayıcıda yönlendirme; mevcut iki tür DEĞİŞMEZ).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/PlannedVisit/Commands/CancelPlannedVisitCommand.cs`
  (yalnız `ICentralAuditDeclaration` eklenir; davranış değişmez).
- `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/` — `PlanningWeekApproval.cs`, `VisitPlanApprovalPolicy.cs`
  (yeni), `PlanningSession.cs` (durum sabitleri ekleri).
- `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/` — iki repository + class-map + indeksler;
  `IPlanningSessionApplyUnitOfWork` uygulamasına iki işlem yöntemi (§3.2); olay tüketicisi
  (`Eventing/ClaimWorkflowOutcomeConsumer.cs`) yalnız `WorkflowApprovalOutcomeApplier.Handles` üzerinden yeni türü alır.
- `services/Diten.CrmService/src/Diten.CrmService.Api/CentralAudit/CrmCentralAuditScope.cs` — uygulayıcının açtığı ortam
  işaretiyle aktör `System` (§4.2 U-6) + testi.
- `services/Diten.CrmService/src/Diten.CrmService.Api/Filters/RequireTokenTenantAttribute.cs` — yalnız yerleşim notu
  (U-1 / U-3 / U-4 + iki sağlayıcı ucu) — K-FU08-5 (Beste, 2026-12-07).
- `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/AccountLookup/AccountLookupApiTests.cs` — `AC_AR_15`
  beklenen listesine `VisitWorkItemProviderController.Projection` ve `.Dispatch` eklenir (`:180-209`); başka değişiklik yok —
  K-FU08-5 (MOD-0149 sahibi Beste; BL-324 kararı genişlemez: öznitelik yine yalnız adı geçen eylemlerde).
- `services/Diten.CrmService/tests/**` — §17.
- `tests/architecture/audit-ledger/Diten.CrmService.md` — `## Bilinen borç` listesinden `ApplyPlanningSessionCommand`
  (`:65`) ve `CancelPlannedVisitCommand` (`:96`) satırları çıkar (liste yalnız küçülür); yeni satır, istisna ya da iz
  eklenmez.
- `tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs:65` — CRM sabiti
  `Debt: 167 → 165` (`Exceptions: 0` aynen). Uygulama günü main'deki değerden 2 düşülür; değer o gün yeniden ölçülür.
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Crm/SelfRegistration/CrmManifestProvider.cs` — yalnız
  yeni izin anahtarı satırı (DL-3b emsali; Platform'a tek dokunuş) + testi.
- `frontend/Diten.Web/` — Ziyaret Çalışma Alanı (`?visit=` / `?weekApproval=` sorgu parametresi, hafta başlığı durumları,
  "Onaya gönder" / "Geri çek"), Ziyaret Planlama hafta başlığı, Ziyaret Kanıt Ayarları üçüncü sekme, CRM'in kendi
  resx dosyaları (7 dil), `SharedResource.*.resx` `Perm.Entity` satırı (7 dil), Web testleri (§17).
- `frontend/Diten.Web/Resources/Views/WorkCenterNext/WorkCenterNextIndex.*.resx` — YALNIZ `CrmVisits_*` anahtarları
  (`CrmVisits_Action_Cancel` dahil, K-FU08-8) eklenir; **Ali onayladı** (XMC-001; K-FU08-1, 2026-12-07): yalnız
  `CrmVisits_` önekli anahtarlar, 7 dilin hepsinde; dosyadaki başka satırlara dokunulmaz.
- Work Center ret metinleri (`wwwroot/assets/js/Tasks/api.js` `REASON_CODE_MESSAGE_KEYS` + Tasks resx) — **kapsam DIŞI,
  K-FU08-9-C kararına bağlı**; Ali izin verirse buraya satır olarak eklenir.

## 6. Protected Paths

- `.antigravity/**` (kullanıcı onayı).
- `gateway/Diten.ApiGateway/**/ocelot.json` (yalnız integration-agent; bu FU rota gerektirmez, §15).
- `services/Diten.Platform/**` — `CrmManifestProvider.cs` satırı DIŞINDA; özellikle `appsettings*.json`
  (`WorkAggregation:RemoteProviders` satırı Ali'nin), `WorkAggregation/**`, Workflow motoru.
- `frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/**` ve WorkCenterNext görünümleri (Ali'nin modülü).
- `_Layout.cshtml`, Archive.
- FU01 / FU02 / WP-VW iş kuralları: iptal, başlatma, rapor, 48 saat kuralı — davranış değişmez.

## 7. Dependencies

| Bağımlılık | Ne için | Durum |
|---|---|---|
| Platform uzak sağlayıcı köprüsü (`HttpWorkItemProvider`, `HttpWorkItemActionDispatcher`) | okuma / yazma çağrıları, çağıranın JWT'si + `X-Tenant-Id` | var (main) |
| Platform yapılandırma satırı `crm-visits` | köprüyü bu FU'ya bağlar | **Ali** (T8-6); satır yazılmadan sağlayıcı görünmez |
| MOD-0024 takvim paketi | sağlayıcı kalemleri takvimde | **Ali**, tarih paket taslağıyla (cevap 5) |
| MOD-0023 Workflow + şablon `CRM-VISIT-PLAN-WEEK` | hafta onay turu, onaycı = şablondaki pozisyon | motor var; şablon CFG adımında (§19) |
| CRM merkezi denetim iletici (`CrmCentralAudit`, `Diten.CrmService.Application/Common/CrmCentralAudit.cs:20-45`) | AUD-001 yol b | var (main) |
| Reference Data `visit-outcome-reason` (applies_to ∋ cancel) | iptal neden kodu, `taskType.cancellationOutcomes` | var (WP-VW-W2, `CancelPlannedVisitCommand.cs:15-19`; liste okuması `GetVisitReasonsHandler.cs:58-62`) |
| Work Center kapanış nedeni seçicisi (`taskType.cancellationOutcomes`, `WorkItemTaskTypeDto`) | neden kodunun Work Center'da seçilmesi | var (main): uzak kalem `WorkItemProjectionDto`'ya çözülür (`HttpWorkItemProvider.cs:230`, `RemoteWorkItemProjectionPayload`), `TaskType` alanı orada (`WorkAggregationModels.cs:483`, `:1260-1290`), tarayıcı kalemi olduğu gibi kopyalar (`work-items-api.js:61-62`, `mock-data.js:360`) ve sözleşme yalnız biçimi doğrular (`fixture-contract.js:606-616`) |
| Çağıranın dili CRM'e (köprü başlığı) | neden etiketlerinin kullanıcının dilinde gelmesi | **yok** — K-FU08-9-A (Ali) |
| Kanban hızlı düğmesinde yıkıcı eylemin öne düşmemesi | K-FU08-3 şartı Kanban görünümünde | **yok** — Kanban `actions[0]`'a düşer (`app.js:686-690`, `:7171-7174`); K-FU08-9-B (Ali) |
| Work Center ret metni eşlemesi (`Tasks/api.js` `REASON_CODE_MESSAGE_KEYS`) | `CRM_VISIT_WI_*` kodlarının 7 dilde okunması | **yok** — eşlenmemiş kod genel "hata oluştu" olur (`Tasks/api.js:438-452`); K-FU08-9-C (Ali) |
| MOD-0023 olay tüketicisi + okumada uzlaştırıcı | sonucun CRM'e gelmesi | var (main): `ClaimWorkflowOutcomeConsumer.cs:77`, `:111`; `WorkflowApprovalCore.cs:597-672` |
| Auth izin tohumu | yeni anahtar `crm.visit-plan-approval-policy.manage`'ın CRM Admin rolüne verilmesi | ayrı iş (§18 dış bağımlılık); manifest satırı bu FU'da |
| MOD-0149 `AC_AR_15` | `[RequireTokenTenant]` yerleşim testi | K-FU08-5 kilitli (Beste, 2026-12-07): liste genişler, Repo Scope satırı §5 |

## 8. Runtime Constraints

- **Port ve çağrı yolu.** CRM 5061 (`AGENTS.md` §3). Platform CRM'i servisler arası adresle çağırır (satırdaki
  `BaseUrl`); tarayıcı CRM sağlayıcı uçlarını hiç çağırmaz.
- **Kimlik.** Platform çağıranın JWT'sini ve `X-Tenant-Id`'yi iletir (DCP-004 §7.4). Uçlar `[RequireTokenTenant]`
  taşır: token'da `tenant_id` yoksa 400.
- **Kiracı.** Her okuma kiracı kapsamlı; başka kiracının ziyareti 404 (`reason_code` sıradan bulunamadı kodu; yeni
  çapraz kiracı kodu YOK — DCP-004 §7.4, BL-323).
- **Süre.** Platform bütçesi `WorkAggregation:Resilience:ProviderTimeout` = 10 sn
  (`services/Diten.Platform/src/Diten.Platform.API/appsettings.json:11`); projeksiyon tek kiracı sorgusu + sınırlı
  pencere (§4.1) ile bütçenin çok altında kalmalı (AC-9).
- **Sürüm el sıkışması.** Yanıt `data` = `{ contractVersion: "1.0", items: [] }` nesnesi; çıplak dizi değil
  (DCP-004 §7.2).
- **Zarf.** İki sağlayıcı ucu CRM `Response<T>`'yi değil `VisitWorkItemEnvelope`'u döner: `data`, `statusCode`,
  `isSuccessful`, `errors`, `reason_code` (JSON adı tam olarak `reason_code`, `RemoteWorkItemGateway.cs:212-218`). Her
  başarısız yanıtta `reason_code` dolu; başarılıda null. Zarf olmayan gövde Platform'da "erişilemedi" sayılır
  (`RemoteWorkItemGateway.cs:159-167`), modülün kararı değil (AC-26).
- **Boş değil, eksik.** İsteğe bağlı alan gönderilmez (null gönderilen kalem tarayıcıda bütünüyle düşer,
  `ReferenceWorkItemProviderController.cs:164-171`).
- **Soft delete.** Yeni kayıtlar `IsDeleted` / `DeletedAt`; fiziksel silme yok.

## 9. Layout & Shell Contract

- `shell: tenant`; yeni sayfa YOK. Değişen görünümler mevcut CRM sayfalarıdır ve mevcut `Layout` atamalarını korur:
  `Views/CRM/VisitWorkspace/*`, `Views/CRM/VisitPlanning/*` (hafta başlığı), `Views/CRM/VisitEvidenceSettings/Index.cshtml`
  (sekme).
- Sekme: paylaşılan sekme kartı (`TabCardViewModel`, K-TABS; `VisitEvidenceSettings/Index.cshtml:10-16`) — üçüncü sekme
  `plan-approval`, yalnız ayar okuma anahtarı varken çizilir.
- Yetkisiz kullanıcı: sekme ve düğmeler çizilmez; sayfa iskeleti / yönlendirme yok (UAS-001).

## 10. Backend File Convention

Golden Reference birebir: `Commands/` + `Handlers/CommandHandlers/`, `Queries/` + `Handlers/QueryHandlers/`, ayrı
dosyalar; `Response<T>` zarfı; FluentValidation pipeline. Yeni sınıf yalnız §3'tekiler. Platform köprüsünün ikinci
uygulaması yazılmaz (yeni modül = yeni satır, `RemoteWorkItemProviderOptions.cs` sınıf notu).

## 11. Frontend File Contract (Compact)

### 11.1 Ayar sekmesi

Ziyaret Kanıt Ayarları — "Hafta planı onayı" sekmesi (T8-AYAR, kapalı karar).
- Mockup YOK; Golden Compact; yeni bağımsız sayfa YOK; mevcut `VisitEvidenceSettings` sayfasında üçüncü sekme.
- Tek alan: "Hafta planları yönetici onayına gitsin" (anahtar düğme) + kaydet; `ExpectedVersion` ile; 409'da "veri
  değişti, yenileyin".
- Bilgi metni: onaycının Workflow şablonunda tanımlandığı ve şablon yoksa göndermenin 503 / açık hata verdiği.
- "?" yardım metni (UXH-001) bu sekme için eklenir.

### 11.2 Hafta başlığı ve ziyaret bağlantısı

Ziyaret Çalışma Alanı / Ziyaret Planlama hafta başlığı (mevcut ekran, UI değişikliği).
- Ayar açıkken "Haftayı onayla" düğmesi "Onaya gönder" olur; `pending_approval` → "Onay bekliyor" rozeti + "Geri çek";
  `returned` → "İade edildi" rozeti + gerekçe.
- `?visit={id}` ve `?weekApproval={id}` sorgu parametresi: sayfa ilgili ziyaretin gününü açar ve ziyaret panelini
  seçer (`panel=report` rapor panelini açar); `weekApproval` kimliğini `GET api/crm/visit-plan/week-approvals/{id}` ile
  oturum + haftaya çözer ve o haftayı açar (onay kaydı yoksa / okunamıyorsa sayfa normal açılır, hata bildirimi gösterir). Bugün `Index()` parametre almaz
  (`frontend/Diten.Web/Controllers/CRM/VisitWorkspaceController.cs:70-71`); okuma istemci tarafında yapılır.

### 11.3 Çeviri

T8-5: CRM kendi anahtarlarını ekler; 7 dil en, tr, fr, es, zh, ar, ru.
- Work Center `resource` etiketlerini **WorkCenterNextIndex resx**'ten çözer (`wwwroot/assets/js/WorkCenterNext/mock-data.js:100-130`);
  bulunamayan anahtar ham anahtar olarak görünür. CRM anahtarları `CrmVisits_` önekiyle bu dosyaya eklenir:
  `CrmVisits_NativeStatus_Today`, `_InProgress`, `_Missed`, `_ReportMissing`, `CrmVisits_Title_Unnamed`,
  `CrmVisits_Action_Cancel` ("Ziyareti iptal et" / "Cancel visit" ve 5 dil daha). Dosya Ali'nin modülünde; **K-FU08-1
  kapandı** (Ali, 2026-12-07: "Evet, eklesin" — yalnız `CrmVisits_` önekli anahtarlar, 7 dilin hepsi; başka satıra
  dokunulmaz).
- **İptal etiketi — K-FU08-8 kilitli (Beste, 2026-12-07; F-12):** mevcut `WorkAggregation_Action_Cancel` "Görevi iptal
  et" / "Cancel task" (`WorkCenterNextIndex.tr.resx:1551-1552`, `.en.resx:1551-1552`) ziyaret kaleminde yanlış nesneyi
  adlandırır; yeni `CrmVisits_Action_Cancel` anahtarı 7 dilde eklenir (K-FU08-1 izni `CrmVisits_` önekini kapsar). Ali'nin
  2026-12-07 "mevcut anahtar" önerisinden sapma; Ali'ye bildirilir.
- **Ret metinleri ayrı yerde (ölçüm).** Work Center bir eylemin reddini WorkCenterNextIndex'ten değil `Tasks/api.js`
  `REASON_CODE_MESSAGE_KEYS` haritasından ve Tasks çevirisinden okur (`app.js:8336-8357` → `TasksApi.failureMessage`,
  `Tasks/api.js:438-452`). Bu yüzden ilk taslaktaki `CrmVisits_Error_*` anahtarları WorkCenterNextIndex'e EKLENMEZ
  (okunmazlardı); `CRM_VISIT_WI_*` kodlarının metni K-FU08-9-C kararına bağlıdır.
- **Neden etiketleri** Reference Data'dan gelir (`label_<dil>`), resx'e yazılmaz; dili K-FU08-9-A'ya bağlıdır (§4.1).
- Workflow onay turu başlığı / özeti: WorkflowApprovalCore'un mevcut görüntü bağlamı (`ClaimWorkflowDisplayContext`)
  kalıbıyla; yeni metinler CRM resx'inde.
- CRM ekran metinleri: Ziyaret Çalışma Alanı, Ziyaret Planlama ve Ziyaret Kanıt Ayarları resx'leri (7 dil).
- `SharedResource.*.resx`: `Perm.Entity.VISITPLANAPPROVALPOLICY` 7 dilde (Rol İzinleri satır adı; #476 / #469 dersi —
  defter yalnız küçülür).

## 12. Validation Rules

| Girdi | Kural | Hata |
|---|---|---|
| `itemId` | GUID; çağıranın kiracısında ve **çağıranın kendi kaynağında** planlı ziyaret (koruma sorgusu) | yoksa / başkasınınsa 404 `CRM_VISIT_WI_NOT_FOUND` — read-all sahibi de dahil (Work Center yalnız `scope=self`; mevcut iptal handler'ı read-all'a açar, `CancelPlannedVisitHandler.cs:74-78`, koruma bunu daraltır) |
| `actionCode` | ∈ {`cancel`} | diğerleri 400 `CRM_VISIT_WI_ACTION_UNKNOWN` |
| `providerCode` (gövde) | = `crm-visits` | 400 `CRM_VISIT_WI_PROVIDER_MISMATCH` |
| `payload.expectedVersion` | zorunlu int; kayıt sürümüne eşit | yoksa 400 `CRM_VISIT_WI_VERSION_REQUIRED`; farklıysa 409 `CRM_VISIT_WI_VERSION_CONFLICT` (sessiz üzerine yazma yok) |
| `payload.reasonCode` | zorunlu; `visit-outcome-reason` setinde, applies_to ∋ cancel | yoksa 400 `CRM_VISIT_WI_REASON_REQUIRED`; geçersizse mevcut iptal doğrulamasının kodu (`VisitReasonValidator`) |
| `payload.note` | ≤ 500; neden `requires_note` ise zorunlu | 400 (mevcut doğrulama) |
| `payload.reason` | OKUNMAZ (Work Center genel gövdesi bu alanı göndermez, `app.js:7968-7969`) | — |
| iptal edilebilir durum | `draft` / `planned` / `confirmed` ve iş durumu `today` | aksi 409 `CRM_VISIT_WI_NOT_CANCELLABLE` (`missed` dahil: geçmiş gün kuralı `CancelPlannedVisitHandler.cs:93-103` aynen) |
| `weekStart` (submit / withdraw) | Pazartesi, `yyyy-MM-dd`; geçmiş hafta değil | 400 / 409 (`week_in_past` mevcut kodu) |
| submit | ayar açık; hafta yok, `reopened` ya da `returned`; açık tur yok | ayar kapalıyken 409 `week_approval_not_required`; bekleyen hafta 409 `week_pending_approval` |
| hafta onayı / yeniden planlama / yeniden açma | hafta `pending_approval` değil | 409 `week_pending_approval` |
| withdraw | yalnız gönderen; tur açık | 403 / 409 (mevcut withdraw kuralı) |
| ayar `PUT` | `ExpectedVersion` zorunlu; tek bool | 400 / 409 |

## 13. Failure Path to Verify

| Senaryo | Beklenen |
|---|---|
| Token'da `tenant_id` yok | 400 (`RequireTokenTenant`); eylem çalışmaz |
| JWT ve `X-Tenant-Id` farklı kiracı | 400 (DCP-004 §7.4 durum 1) — ölçülmedi, AC-4 testi zorunlu |
| Başka kiracının ziyareti | 404 `CRM_VISIT_WI_NOT_FOUND`; aynı kimlik sahibine 200 (farklı-çift test) |
| Aynı kiracıda başka temsilcinin ziyareti (read-all sahibi dahil) | 404 `CRM_VISIT_WI_NOT_FOUND` (varlık sızmaz; AC-29) |
| İzinsiz iptal | Platform düğmeyi `PERMISSION_DENIED` ile kapatır; CRM yine 403 |
| Eşzamanlılık | 409 `CRM_VISIT_WI_VERSION_CONFLICT`; Work Center'daki metin ve yenileme K-FU08-9-C'ye bağlı (bugün eşlenmemiş kodlu 409 eşzamanlılık sayılmaz, `Tasks/api.js:421-431`) |
| Ziyaret başlamış / raporlanmış / günü geçmiş iken iptal | 409 `CRM_VISIT_WI_NOT_CANCELLABLE` (koruma sorgusu); yarışta mevcut komutun kodu (`cancel-past-day`, başlamış ziyaret kodu) zarfta `reason_code` olur |
| Neden kodu yok (eski serbest metin) | 400 `CRM_VISIT_WI_REASON_REQUIRED` |
| CRM kapalı | Platform kaynağı "erişilemiyor" gösterir; boş liste DEĞİL (DCP-004 §7.5) |
| CRM zarf dışı gövde döner | Platform "erişilemedi" sayar (`RemoteWorkItemGateway.cs:159-167`) — zarf testi bunu önler (AC-26) |
| MOD-0023 kapalıyken "Onaya gönder" | 503; hiçbir kayıt yazılmaz (§4.2 G-4) |
| Şablon tanımsız | 409 `workflow_template_missing` (çekirdek kodu, `WorkflowApprovalCore.cs:59`, `:86-87`); hiçbir kayıt yazılmaz (F-14) |
| Gönderme işlemi düşer (MOD-0023 turu açıldıktan sonra) | telafi: MOD-0023 görevi iptal, 409 / 503; telafi de düşerse yeniden deneme aynı turu alır (§4.2 G-6) |
| Sonuç uygulaması düşer | hiçbir şey yazılmaz, tur açık kalır; okumada uzlaştırma yeniden uygular (§4.2 U-5) |
| Aynı sonuç iki kez gelir (olay + uzlaştırma) | ikinci uygulama 409 `week_outcome_not_applicable`, merkezi kayıt yok (§4.2 U-2) |
| Gönderen kendi turunu onaylar | uygulayıcı onaylamaz; hafta `returned`, kod `crm_visit_plan_week_sod` (§4.2 sonuç tablosu) |
| Onay zaman aşımı | hafta `returned`, kod `approval_timed_out` (§4.2 sonuç tablosu) |
| Beklerken temsilci haftayı düzenler / yeniden planlar / yeniden açar | 409 `week_pending_approval` |

Tüm `reason_code`'lar kararlı koddur. Work Center'da hangi dilde ve hangi cümleyle görüneceği K-FU08-9-C'ye bağlıdır
(ölçüm §11.3); CRM tarafı zarfla kodu taşır (AC-26).

## 14. Authorization Convention

| Eylem | Anahtar | Kaynak |
|---|---|---|
| Projeksiyon okuma | `crm.planned-visit.read` | `PlannedVisitPermissions.cs:12` |
| İptal (satırdaki `Actions` eşlemesi + CRM `[HasPermission]`) | `crm.planned-visit.manage` | `PlannedVisitPermissions.cs:13`; `PlannedVisitsController.cs:100-102` |
| Onaya gönder / geri çek | `crm.visit-plan.apply` + `crm.planned-visit.manage` | `VisitPlanningController.cs:46-48` emsali |
| Ayar okuma | `crm.visit-plan.read` | mevcut |
| Ayar yazma | `crm.visit-plan-approval-policy.manage` | **YENİ** — CRM manifestine; yalnız CRM Admin (K-19 emsali); `Perm.Entity` adı 7 dilde |
| Onay kararı | MOD-0023 görevi (şablondaki pozisyon) | Workflow; CRM uygulayıcısında görev ayrılığı |

Başlat (`crm.visit-execution.record`, `VisitExecutionContract.cs:11`) ve rapor (`crm.visit-report.record`) bu FU'da
eylem DEĞİL, bağlantıdır; anahtarları CRM ekranı uygular. Her CRM eylemi `[HasPermission]` taşır; Platform satırındaki
eşleme yalnız düğmeyi çizer, CRM yeniden denetler (Ali, cevap 3).

## 15. Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz**.

- Platform CRM sağlayıcı uçlarını servisler arası `BaseUrl` ile çağırır; tarayıcı çağırmaz.
- Gateway'de `/api/crm/work-items/*` rotası yok ve eklenmez; `/api/v1/work-items/*` Platform'a (5057) gider
  (`ocelot.json:2023-2047`). CRM'de `/api/crm/{everything}` jokeri yok (ölçüldü).
- Hafta submit / withdraw, `week-approvals/{id}` okuması ve ayar uçları (`api/crm/visit-plan/approval-policy`) hepsi
  `/api/crm/visit-plan/` altındadır; mevcut rota `/api/crm/visit-plan/{everything}` → CRM 5061, GET / POST / PUT
  (`ocelot.json:3406-3422`) karşılar — **ölçüldü** (abfc43f0f; F-9). `ocelot.json` değişmez, integration-agent işi yok.
- Takvim ucunun Gateway rotası MOD-0024 paketinde (Ali).

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — `GET api/crm/work-items/projection` yanıtı `data = { contractVersion: "1.0", items: [...] }`; her kalem `source.providerCode == "crm-visits"` ve Work Center'ın çalıştırılabilir sözleşmesinden (`fixture-contract.js`) hatasız geçer (sözleşme doğrulayıcısıyla test; S-23).
- [ ] AC-2 (zorunlu) — Kalemler yalnız çağıranın kaynağına ait, iş durumu ∈ {today, in_progress, missed, report_missing} olan planlı ziyaretlerdir; `planned`, `expired`, `cancelled`, `reported`, `not_done`, `rescheduled` ve başka temsilcinin ziyareti listede yoktur (her durum için ayrı test).
- [ ] AC-3 (zorunlu) — İş durumu `VisitWorkStatus.Derive` ile hesaplanır; projeksiyon kendi kuralını yazmaz (aynı veri için takvim ucu ve projeksiyon aynı durumu verir).
- [ ] AC-4 (zorunlu) — Kiracı: token'da `tenant_id` yoksa 400; JWT ile `X-Tenant-Id` çelişirse 400; başka kiracının ziyaret kimliği projeksiyonda yok ve iptalde 404, aynı kimlik sahibine 200 (farklı-çift test).
- [ ] AC-5 (zorunlu) — İsteğe bağlı alanlar JSON'da hiç yer almaz (null yok); boş alanlı kalem için serileştirme testi.
- [ ] AC-6 (zorunlu) — ARCH GATE: projeksiyon JSON'unda `campaign`, `strategyTemplate`, `segment`, içerik yolculuğu ve aşama alanları (§4.1 yasak listesi: `ContentEngagementJourneyId`, `ContentEngagementJourneyStageId`, `JourneyId`, `StageId`, `StageCode`, `JourneyDisplayName`, `StageDisplayName`, `JourneyCode`, `StageName`, `ContentSource`) ya da bu alanların değerleri hiçbir yerde geçmez; test kaydı bu alanları ve ziyaretin kişisinin segment üyeliğini dolu tohumlar ve yanıt metninde arar; projeksiyon takvim segment rozeti okuyucusunu (`IContactSegmentSetReader`) çağırmaz.
- [ ] AC-7 (zorunlu) — `cancel` eylemi yalnız iş durumu `today` (başlamamış) olan ve iptale uygulanan en az bir neden okunan kalemde projekte edilir; `missed`, `in_progress`, `report_missing` kalemde yoktur. Eylem `riskLevel: destructive`, `semanticType: cancel`, `requiresConfirmation: true`, `requiresReason: false`, etiket `CrmVisits_Action_Cancel`, `targetStatus` yok; aynı kalem `taskType.cancellationOutcomes` ile iptal nedenlerini (`code`, display etiket, `requiresReason` = `requires_note`) taşır. Work Center genel gövdesi (`{ providerCode, payload: { expectedVersion, reason: null, reasonCode, note, idempotencyKey } }`) mevcut `CancelPlannedVisitCommand`'ı `ReasonCode` = `payload.reasonCode`, `Note` = `payload.note` ile çalıştırır; `reasonCode` yoksa 400 `CRM_VISIT_WI_REASON_REQUIRED`; sonuç Çalışma Alanı'nda iptal edilmiş görünür (gövde biçimi testi; S-8, S-24, S-25).
- [ ] AC-8 (zorunlu) — Kalem `actionDepth: "deeplink"` ve `source.deepLink` göreli `/CRM/VisitWorkspace?visit={id}` (rapor eksikse `&panel=report`); Çalışma Alanı bu parametreyle ilgili ziyareti açar (CRM yarısı DL-1, Web yarısı DL-3; S-27).
- [ ] AC-9 (zorunlu) — Pencere ve üst sınır: `PlannedDate` ∈ [bugün − 2, bugün] (`VisitReportDeadline.cs:16-23`); en çok 50 kalem, `dueAt` artan; 50'den fazla adayda kesme günlüğe yazılır; projeksiyon tek kiracı sorgusuyla (N+1 yok) yanıt verir.
- [ ] AC-10 (zorunlu) — Eşzamanlılık: eski `expectedVersion` ile iptal 409 `CRM_VISIT_WI_VERSION_CONFLICT` ve kayıt değişmez.
- [ ] AC-11 (zorunlu) — Ayar kapalı (ya da kayıt yok) iken hafta onayı bugünkü gibi çalışır: "Haftayı onayla" → `approved`; Workflow turu başlamaz.
- [ ] AC-12 (zorunlu) — Ayar açıkken "Onaya gönder" §4.2 G-1…G-5 sırasıyla çalışır: önce MOD-0023'te `crm.visit-plan-week` türünde tek tur açılır (idempotency anahtarı `crm.visit-plan-week:{id}:r{n}`, `id` belirlenimli), sonra tek işlemde atomlar + oturum haftası `pending_approval` + `PlanningWeekApproval` `in_review` yazılır; aynı haftanın ikinci göndermesi 409 (S-28).
- [ ] AC-13 (zorunlu) — Beklerken ziyaret başlatılabilir ve raporlanabilir; hafta onayı, yeniden planlama, yeniden açma ve düzenleme 409 `week_pending_approval` (S-13, S-14, S-35).
- [ ] AC-14 (zorunlu) — `approve` sonucu haftayı `approved` yapar; `return` sonucu `returned` + gerekçe tarihçe; iptal kapsamı K-FU08-6: yalnız bugün ve sonrası, başlamamış, raporsuz ziyaretler `week_returned` ile iptal edilir; raporlananlar (K-FU08-2), **başlamış** (yürütme kaydı var) ve **geçmiş günün** ziyaretleri kalır — her biri için ayrı test (S-17, S-42).
- [ ] AC-15 (zorunlu) — Gönderenin kendi turunu onaylaması haftayı onaylamaz (görev ayrılığı); hafta `returned`, kod `crm_visit_plan_week_sod`; test (S-15).
- [ ] AC-16 (zorunlu) — "Geri çek" yalnız gönderende çalışır (başkası 403); tur iptal; sonuç uygulanınca hafta `reopened`, kapsamdaki ziyaretler `week_withdrawn` ile iptal (S-29).
- [ ] AC-17 (zorunlu) — MOD-0023 kapalıyken "Onaya gönder" 503 ve hiçbir kayıt değişmez (atom, oturum, onay kaydı yazılmaz) (S-16).
- [ ] AC-18 (zorunlu) — Ayar sekmesi: `crm.visit-plan.read` yoksa sekme çizilmez; `crm.visit-plan-approval-policy.manage` yoksa düğme salt okunur; kaydet `ExpectedVersion` ile, 409'da yeniden yükle uyarısı (S-30).
- [ ] AC-19 (zorunlu) — Yeni anahtar `crm.visit-plan-approval-policy.manage` CRM manifestinde, yalnız CRM Admin rolünde; Rol İzinleri defter testi (`role-assignments-label-ledger.test.js`) yeşil — `Perm.Entity.VISITPLANAPPROVALPOLICY` 7 dilde (S-19, S-20).
- [ ] AC-20 (zorunlu) — Yeni kullanıcı metinleri 7 dilde (en, tr, fr, es, zh, ar, ru); `CrmVisits_*` anahtarları (`CrmVisits_Action_Cancel` dahil, K-FU08-8) Work Center'da ham anahtar olarak görünmez (K-FU08-1 kapandı, Ali 2026-12-07); WorkCenterNextIndex resx'lerinde `CrmVisits_` öneki dışında satır değişmez (S-31).
- [ ] AC-21 (zorunlu) — Denetim: §21'deki her yazma komutu merkezi denetime `SourceModule = "CRM"`, kategori `Crm` ile bir kayıt bırakır; Work Center'dan iptal tek kayıt bırakır (çift kayıt yok); denetim defteri borcu 2 satır küçülür (`AuditTrailStandardTests` CRM `Debt` sabiti) (S-18).
- [ ] AC-22 (zorunlu) — Yetkisiz kullanıcıya yeni düğme / sekme çizilmez, yönlendirme yapılmaz (UAS-001) (S-32).
- [ ] AC-23 (zorunlu, kabulde canlı — K-FU08-3, Ali 2026-12-07) — Platform satırı (Ali) yazıldıktan sonra canlı: temsilci Work Center'da bugünkü ziyaretini görür; iptal listede satır menüsünde, detayda "CRM'de tamamla" bağlantısının altındaki kırmızı bölümde çizilir ve satırın ana düğmesi değildir; **Kanban görünümünde** kartın hızlı düğmesi K-FU08-9-B kararına göre gözlenir ve kayda geçer; neden seçicisi kullanıcının dilinde neden adlarını gösterir (K-FU08-9-A); iptal eder; Çalışma Alanı aynı durumu gösterir (E4). Birim düzeyindeki karşılığı S-22.
- [ ] AC-24 (zorunlu) — Workflow sonucu yalnız işaretli iç komut `ApplyPlanningWeekApprovalOutcomeCommand` ile uygulanır (K-FU08-7, yol b): uygulanan her sonuç merkezi denetimde tam bir kayıt bırakır (`LifecycleTransition`, `PlanningWeekApproval`, kategori `Crm`, kaynak modül `CRM`, aktör türü `System` — olay tüketicisinde de okumada uzlaştırmada da); aynı sonucun ikinci uygulaması kayıt üretmez. Ölçüm merkezi kayıt (outbox satırı) üzerindendir, uygulama günlüğü değil (S-21, S-33, S-43).
- [ ] AC-25 (zorunlu) — Projeksiyonda `primaryActionCode` gönderilmez; `cancel` hiçbir kalemde ana eylem olarak işaretlenmez ve `riskLevel: destructive` taşır (K-FU08-3) (S-22).
- [ ] AC-26 (zorunlu) — İki sağlayıcı ucu `VisitWorkItemEnvelope` döner: başarısız her yanıtta `reason_code` (JSON adı tam olarak bu) dolu ve §12 / §13 kodlarından biri; Platform'un `RemoteEnvelope` biçimiyle çözülen test her ret kodunu okur (S-36).
- [ ] AC-27 (zorunlu) — Gönderme telafisi: G-5 işlemi düşerse açık MOD-0023 görevi iptal edilir ve CRM'de hiçbir kayıt kalmaz; telafi de düşerse aynı haftanın yeniden göndermesi aynı idempotency anahtarını kullanır (S-37).
- [ ] AC-28 (zorunlu) — Sonuç uygulaması atomiktir: onay kaydı, oturum haftası ve ziyaret iptalleri tek işlemde yazılır; işlem düşerse hiçbiri yazılmaz, tur açık kalır ve sonraki okumada uzlaştırma (`sessions/{id}`, `sessions`, `week-approvals/{id}`) sonucu uygular; `timed-out` haftayı `returned` yapar (onaylamaz) (S-38, S-39).
- [ ] AC-29 (zorunlu) — Aynı kiracıda başka temsilcinin ziyaretine `POST …/actions/cancel` 404 `CRM_VISIT_WI_NOT_FOUND` döner — `crm.planned-visit.read-all` sahibi için de; ziyaret değişmez (S-34).
- [ ] AC-30 (zorunlu) — `[RequireTokenTenant]` yalnız U-1 / U-3 / U-4 ve iki sağlayıcı eyleminde; `AC_AR_15` beklenen listesi bu beş eylemdir, öznitelik denetleyicide ya da genel filtrede değildir (K-FU08-5) (S-40).
- [ ] AC-31 (zorunlu) — Şablon yoksa göndermede 409 `workflow_template_missing` (çekirdek kodu) ve hiçbir kayıt yazılmaz; `WorkflowApprovalKind.VisitPlanWeek` bağlantısı onay kaydı kimliğinden `/CRM/VisitWorkspace?weekApproval={id}` üretir ve `GET api/crm/visit-plan/week-approvals/{id}` haftayı çözer (S-41).

## 17. Test Expectations

### 17.1 Sabotaj → onu yakalayan test

Her biri için ("for each"): her zorunlu AC'nin en az bir satırı vardır (AC-23 canlı kabuldür; birim karşılığı S-22).

| # | Sabotaj | Yakalayan test |
|---|---|---|
| S-1 | Projeksiyona `CampaignId` / `StrategyTemplateId` / `SegmentId`, içerik yolculuğu / aşama alanlarından birini eklemek ya da başlığa segment rozetini katmak | `VisitWorkItemProjectionArchGateTests.Projection_never_carries_play_or_content_journey_fields` (AC-6; §4.1 yasak listesinin her alanı ayrı tohum) |
| S-2 | Kaynak filtresini kaldırmak (tüm temsilciler) | `VisitWorkItemProjectionTests.Only_callers_own_visits` (AC-2) |
| S-3 | Kiracı filtresini kaldırmak | `VisitWorkItemCrossTenantTests.Foreign_visit_is_404_owner_is_200` (AC-4) |
| S-4 | `[RequireTokenTenant]`'ı kaldırmak | `VisitWorkItemProviderControllerTests.Tokenless_tenant_is_400` (AC-4) |
| S-5 | `planned` / `expired` durumunu kaleme almak | `VisitWorkItemProjectionTests.Status_filter_for_each_work_status` (AC-2; 10 durumun her biri) |
| S-6 | İş durumunu `VisitWorkStatus.Derive` yerine yerel kuralla hesaplamak | `VisitWorkItemProjectionTests.Same_status_as_calendar` (AC-3) |
| S-7 | İsteğe bağlı alanı null göndermek | `VisitWorkItemSerializationTests.Optional_fields_are_omitted` (AC-5) |
| S-8 | `cancel`'ı `missed`, `in_progress` ya da `report_missing` kalemde projekte etmek | `VisitWorkItemActionsTests.Cancel_offered_only_on_today` (AC-7; dört durumun her biri) |
| S-9 | `expectedVersion` denetimini atlamak | `VisitWorkItemActionsTests.Stale_version_is_409_and_unchanged` (AC-10) |
| S-10 | `actionCode` kümesine `start` eklemek | `VisitWorkItemActionsTests.Only_cancel_is_dispatchable` (T8-2) |
| S-11 | Üst sınırı kaldırmak ya da pencereyi bugün − 3'e açmak | `VisitWorkItemProjectionTests.Caps_at_50_ordered_by_due` + `Window_is_today_minus_two` (AC-9) |
| S-12 | Ayar kapalıyken Workflow turu başlatmak | `PlanningWeekApprovalTests.Setting_off_keeps_todays_behaviour` (AC-11) |
| S-13 | Beklerken düzenlemeye izin vermek | `PlanningWeekApprovalTests.Pending_week_is_locked_for_edits` (AC-13) |
| S-14 | Beklerken ziyaret başlatmayı engellemek | `PlanningWeekApprovalTests.Pending_week_visits_are_executable` (AC-13) |
| S-15 | Uygulayıcıda görev ayrılığını kaldırmak | `PlanningWeekApprovalTests.Submitter_approval_returns_week` (AC-15) |
| S-16 | MOD-0023 hatasında herhangi bir kaydı yazmak | `PlanningWeekApprovalTests.Workflow_down_changes_nothing` (AC-17) |
| S-17 | İadede raporlu ziyareti iptal etmek | `PlanningWeekApprovalTests.Return_keeps_reported_visits` (AC-14) |
| S-18 | §21'deki herhangi bir komuttan denetim bildirimini kaldırmak ya da defterde borç satırını bırakmak | `CrmCentralAuditFu08Tests.Commands` (komut listesi: işlem + nesne türü) + `AuditTrailStandardTests` (CRM `Debt` sabiti) (AC-21) |
| S-19 | Yeni anahtarı manifestten çıkarmak | `CrmManifestVisitPlanApprovalPermissionTests` (AC-19) |
| S-20 | `Perm.Entity.VISITPLANAPPROVALPOLICY` bir dilden silmek | Web `role-assignments-label-ledger.test.js` (AC-19) |
| S-21 | Sonucu iç komut yerine doğrudan depoya yazmak (merkezi kayıt düşer) | `PlanningWeekApprovalOutcomeAuditTests.Applied_outcome_writes_one_central_record` (AC-24; outbox satırı sayılır) |
| S-22 | Projeksiyonda `primaryActionCode = cancel` göndermek **ya da** `cancel`'ın `riskLevel`'ını `destructive` dışı yapmak | `VisitWorkItemProjectionTests.Cancel_is_never_primary_and_is_destructive` (AC-25, AC-23 birim karşılığı) |
| S-23 | Kalemi sözleşmeye aykırı üretmek (ör. display etiketinden `locale`'i düşürmek) | CRM `VisitWorkItemContractSampleTests.Sample_matches_serialization` (CRM serileştirmesi depodaki örnekle aynı) + Web `crm-visits-projection-contract.test.js` (örneği `fixture-contract.js` `validateWorkItem` ile doğrular) (AC-1) |
| S-24 | Dispatch'te `payload.note` yerine `payload.reason` okumak ya da `reasonCode`'u düşürmek | `VisitWorkItemActionsTests.Workcenter_default_body_maps_reasonCode_and_note` (gövde `app.js:7968-7969` + `RemoteWorkItemActionRequest` biçiminde; AC-7) |
| S-25 | `taskType.cancellationOutcomes`'ı göndermemek ya da eylemde `requiresReason: true` yapmak (seçici hiç açılmaz) | `VisitWorkItemProjectionTests.Cancel_carries_reason_codes_as_cancellation_outcomes` (AC-7) |
| S-26 | Neden listesi okunamazken / boşken `cancel` projekte etmek | `VisitWorkItemProjectionTests.No_reasons_no_cancel` (AC-7) |
| S-27 | Bağlantıdan `&panel=report`'u düşürmek ya da Çalışma Alanı'nın `?visit=` okumasını kaldırmak | CRM `VisitWorkItemProjectionTests.Deeplink_per_status` + Web `visit-workspace-deeplink.test.js` (AC-8) |
| S-28 | Tur numarasını anahtardan çıkarmak ya da ikinci göndermeye izin vermek | `PlanningWeekApprovalTests.Submit_opens_one_round_with_round_key` (AC-12) |
| S-29 | Geri çekmeyi gönderen dışındakine açmak | `PlanningWeekApprovalTests.Withdraw_only_by_submitter` (AC-16) |
| S-30 | Sekmeyi `crm.visit-plan.read` olmadan çizmek ya da düğmeyi yazma izni olmadan açık bırakmak | Web `visit-evidence-settings-plan-approval-tab.test.js` (AC-18) |
| S-31 | WorkCenterNextIndex'e `CrmVisits_` öneki dışında satır eklemek / değiştirmek ya da bir dili atlamak | `WorkCenterNextResxCrmVisitsTests.Only_crm_visits_keys_in_all_seven_languages` (AC-20) |
| S-32 | Yetkisiz kullanıcıya "Onaya gönder" / "Geri çek" çizmek ya da yönlendirmek | Web `visit-plan-week-header-authorization.test.js` (AC-22) |
| S-33 | İkinci uygulamanın başarılı dönmesi (ikinci merkezi kayıt) | `PlanningWeekApprovalOutcomeAuditTests.Second_apply_writes_no_record` (AC-24) |
| S-34 | Koruma sorgusunu kaldırıp read-all kuralına güvenmek | `VisitWorkItemActionsTests.Other_rep_visit_is_404_even_with_read_all` (AC-29) |
| S-35 | Bekleyen haftada yeniden planlamaya ya da yeniden onaya izin vermek | `PlanningWeekApprovalTests.Pending_week_blocks_replan_reapprove_and_reopen` (AC-13) |
| S-36 | Sağlayıcı uçlarında CRM `Response<T>`'yi döndürmek (`reason_code` yok) | `VisitWorkItemEnvelopeTests.Every_refusal_carries_reason_code` (AC-26) |
| S-37 | G-5 başarısızlığında telafiyi atlamak ya da `Id`'yi rastgele üretmek | `PlanningWeekSubmitOrderTests.Failed_write_cancels_round` + `Retry_reuses_idempotency_key` (AC-27) |
| S-38 | Onay kaydını işlem dışında yazmak (tur kapanır, iptaller düşer) | `PlanningWeekOutcomeAtomicityTests.Failed_side_effects_leave_round_open_and_reconcile_applies` (AC-28) |
| S-39 | `timed-out`'u onay gibi uygulamak | `PlanningWeekOutcomeAtomicityTests.Timed_out_returns_week` (AC-28) |
| S-40 | Özniteliği iki sağlayıcı eyleminden birinden kaldırmak ya da denetleyiciye taşımak | `AccountLookupApiTests.AC_AR_15_K11_filter_is_on_u1_u3_and_u4_only_and_never_global` (genişletilmiş liste; AC-30) |
| S-41 | Şablon yokken kendi kodunu döndürmek ya da bağlantıyı `weekStart`'tan kurmak | `PlanningWeekApprovalTests.Template_missing_is_409_workflow_template_missing` + `Kind_link_uses_approval_id` (AC-31) |
| S-42 | İadede başlamış ya da geçmiş günün ziyaretini iptal etmek | `PlanningWeekApprovalTests.Return_keeps_started_and_past_day_visits` (AC-14) |
| S-43 | Uzlaştırmada aktörü okuyan kullanıcı olarak yazmak (sistem işaretini kaldırmak) | `PlanningWeekApprovalOutcomeAuditTests.Reconcile_record_actor_is_system` (AC-24) |

### 17.2 Diğer testler

CRM birim + API testleri (Mongo gerçek test sunucusu, `localhost:27017`'ye değil), Platform manifest testi,
Web vitest (sekme ve hafta başlığı çizimi, `?visit=` / `?weekApproval=` okuma, sözleşme örneği), `verify_datatable_page.py`
gerekmez (yeni liste yok), build 0 hata, mimari testler taban sınıflarında.

## 18. Ready-for-dev Checklist

- [x] K-FU08-1 (WorkCenterNext resx'ine CRM anahtarları) kapandı — Ali 2026-12-07: evet, yalnız `CrmVisits_` önekli anahtarlar, 7 dil.
- [x] K-FU08-2 (iadede raporsuz ziyaretlerin iptali) sahip kararıyla kapandı — Beste 2026-12-02: evet, `week_returned`; kapsamı K-FU08-6 ile daraldı.
- [x] K-FU08-3 (Work Center'da `deeplink` kalemde satır içi `cancel` çizimi) kapandı — Ali 2026-12-07 (main'de ölçtü): çizilir; şart `cancel` ana eylem değil (AC-25, S-22); kabulde canlı deneme (AC-23). Kanban görünümü K-FU08-9-B'de açık.
- [x] K-FU08-4 (Workflow sonuç uygulayıcısının denetim kaydı yolu) — CT 2026-12-02 ölçümü geçerli; "açık yayın" kararının **yerine K-FU08-7 geçti** (yol b, iç komut).
- [x] K-FU08-5 — `[RequireTokenTenant]` iki yeni uçta, MOD-0149 `AC_AR_15` listesi genişler (Beste, 2026-12-07; F-5).
- [x] K-FU08-6 — iadede iptal kapsamı: yalnız bugün ve sonrası, başlamamış (Beste, 2026-12-07; F-6).
- [x] K-FU08-7 — Workflow sonucu işaretli iç komutla, yol b; AC-24 merkezi kayıtta ölçülür (Beste, 2026-12-07; F-8, F-11).
- [x] K-FU08-8 — yeni `CrmVisits_Action_Cancel` anahtarı 7 dilde; Ali'ye bildirilir (Beste, 2026-12-07; F-12).
- [ ] **K-FU08-9 (AÇIK, Ali)** — Work Center tarafında üç ölçülmüş boşluk (aşağıdaki tablo). 9-A karara bağlanmadan DL-1'in iptal yarısı kabul edilemez; 9-B ve 9-C kararı AC-23 canlı denemesinden önce gerekir.
- [ ] CT-APR-02 bağımsız inceleme (UYGUN ya da açık engel yok) + CT-APR-01 onay satırı.
- [ ] `status: ready-for-dev` + `runtime_code_allowed: true` sahip kararı.

**Açık sahip kararı (Ali / MOD-0024):**

| # | Soru (ölçüm) | Seçenekler | Öneri | Sahip |
|---|---|---|---|---|
| K-FU08-9-A | Neden etiketlerinin dili: köprü CRM'e `Accept-Language` iletmez (`RemoteWorkItemGateway.cs:99-121`), JWT'de dil talebi yok; CRM dil almazsa `en` döner (`GetVisitReasonsHandler.cs:84-90`) | (a) Platform köprüsü çağıranın `Accept-Language` başlığını iletir (yeni sözleşme alanı değil, başlık; MDM ve sonraki sağlayıcılar da kazanır) → CRM etiketi `LabelOf(dil)` ile, `locale` = o dil; (b) CRM kiracının varsayılan dilini kullanır — CRM'de kaynak yok, Platform `Tenant.DefaultLanguage`'a yeni servisler arası okuma ister ve kullanıcının dili değildir; (c) yalnız İngilizce / görünen ad — 7 dil kuralını deler | **(a)** | Ali |
| K-FU08-9-B | Kanban hızlı düğmesi: `primaryAction` birincil kod yoksa `actions[0]`'a düşer (`app.js:686-690`, `:7171-7174`) ve yıkıcılığa bakmaz; satır kuralı bakar (`:675-678`). Sözleşmede gezinme eylemi yok, satırda eşlenmemiş eylem düşürülür (`HttpWorkItemProvider.cs:172-176`) → CRM `cancel`'ın önüne yıkıcı olmayan bir eylem koyamaz | (a) Kanban `primaryAction` satır kuralıyla hizalanır (yıkıcı eylem öne düşmez); (b) Kanban'da iptal hızlı düğme olarak kalır — pencere açar, neden kodu zorunlu, tek tıkla iptal yok — ve K-FU08-3 şartından Kanban için sapma olarak kayda geçer; (c) CRM ikinci bir dispatch eylemi projekte eder — yeni CRM iş kuralı ve satır eşlemesi ister | **(a)**; olmazsa (b) | Ali |
| K-FU08-9-C | Ret metinleri: Work Center ret cümlesini `Tasks/api.js` `REASON_CODE_MESSAGE_KEYS` + Tasks çevirisinden okur (`app.js:8336-8357`, `Tasks/api.js:438-452`); eşlenmemiş kod genel "hata oluştu" olur, eşlenmemiş kodlu 409 eşzamanlılık sayılmaz ve liste yenilenmez (`Tasks/api.js:421-431`) | (a) `CRM_VISIT_WI_*` kodları haritaya ve Tasks çevirisine 7 dilde eklenir (Ali yazar ya da K-FU08-1 gibi CRM'e yalnız bu satırlar için izin verir) ve `CRM_VISIT_WI_VERSION_CONFLICT` eşzamanlılık olarak tanınır; (b) CRM sürüm çakışmasında `reason_code` göndermez (çıplak 409 bugün eşzamanlılık okunur), diğer retler genel metinle görünür — DCP-004 §7.3 "kararlı kod" kuralından geri adım | **(a)** | Ali |

**Kalan dış bağımlılıklar (FU08 kodu değil, sırası belli):**

| Bağımlılık | Sahip | Ne zaman |
|---|---|---|
| Platform `crm-visits` satırı (`WorkAggregation:RemoteProviders`), servisler arası adres, `dev-reference` satırının silinmesi | Ali / Platform (T8-6) | DL-1 canlı kabulü (AC-23) öncesi |
| MOD-0024 takvim paketi (takvimde gösterim + takvim Gateway rotası) | Ali (T8-1) | kodun zamanı buna bağlı |
| Workflow şablonu `CRM-VISIT-PLAN-WEEK` CFG adımı (kiracıda yayımlı şablon, onaycı pozisyonu) | CRM yapılandırma (W3-CFG emsali, §19) | DL-2 canlı kabulü öncesi; yoksa gönderme 409 `workflow_template_missing` |
| Auth izin tohumu: `crm.visit-plan-approval-policy.manage` → CRM Admin | Auth / MOD-0018 tohum işi | DL-2 kabulü öncesi (manifest satırı bu FU'da) |
| MOD-0149 `AC_AR_15` listesi | Beste (K-FU08-5 kilitli) | DL-1 ile aynı değişiklik |
| Gateway rotası | — | gerekmez: `/api/crm/visit-plan/{everything}` mevcut (§15) |

## 19. Implementation Notes / Decisions

- **Kararlar:** T8-1…T8-6 ve T8-AYAR — `docs/records/decisions/2026-12/mod0155-fu08-owner-decisions-01.md`.
- **Kilitli sahip kararları (ikinci tur, Beste 2026-12-07; inceleme 9f25cf03):**

  | # | Karar | Kapattığı bulgu | Pakette |
  |---|---|---|---|
  | K-FU08-5 | (a) İki yeni sağlayıcı ucu `[RequireTokenTenant]` taşır; MOD-0149 `AC_AR_15` beklenen listesi bu iki eylemle genişler, özniteliğin yerleşim notu güncellenir (sahip Beste; BL-324 kararı genişlemez) | F-5 | §3.1, §5, AC-30, S-40 |
  | K-FU08-6 | (a) İadede yalnız bugün ve sonrası, başlamamış (raporsuz) ziyaretler iptal edilir; başlamış ve geçmiş günün ziyaretleri kalır; AC-14 başlamış + geçmiş gün testleri alır | F-6 | §4.2 iptal kapsamı, AC-14, S-42 |
  | K-FU08-7 | (a) Workflow sonucu işaretli iç komutla uygulanır (`ICentralAuditDeclaration`, yol b); AC-24 merkezi kayıt üzerinden ölçülür; K-FU08-4'ün "açık yayın" kararının yerine geçer | F-8 (F-11'i tamamlar) | §3.2, §4.2 U-1…U-6, §21, AC-24, S-21, S-33, S-43 |
  | K-FU08-8 | (a) Yeni `CrmVisits_Action_Cancel` anahtarı 7 dilde (K-FU08-1'in `CrmVisits_` izni içinde); Ali'ye bildirilir | F-12 | §4.1 iptal eylemi, §11.3, AC-20 |

- **T8-2'nin uygulanışı (ölçüm, karar değişikliği değil):** T8-2 iptal için "neden kodu + not, `requiresReason`" der.
  Work Center'da eylem düzeyindeki `requiresReason: true` neden kodu seçtirmez, yalnız metin ister ve gövdeye kod koymaz
  (`app.js:10272`, `:10441-10444`); neden seçicisi `taskType.cancellationOutcomes` ile açılır ve kodu `reasonCode`'a, metni
  `note`'a yazar (`app.js:7968-7969`, `:10461-10623`). Bu yüzden eylemde `requiresReason: false`, zorunluluk seçicide
  (neden zorunlu) ve nedenin `requiresReason`'ında (not zorunlu, `requires_note`). Kural aynı; CRM ayrıca sunucuda
  `reasonCode`'u zorunlu tutar (§12). `taskType` alanı DCP-005 "görev türü" içindir; FU08 onu yalnız neden sözlüğünü
  taşımak için kullanır (`id` / `code` / `name` = `crm.planned-visit`). Bugün Work Center `taskType.name`'i çizmez
  (ölçüldü: `app.js`'de yalnız `:7988` ve `:10478` okur); Ali bir gün çizerse ad yerelleştirilmemiş kod olarak görünür —
  Ali'ye bilgi olarak iletilir.
- **Geri çekme ve zaman aşımı sonuçları (türetilmiş):** K-FU08-2 / K-FU08-6 yalnız iadeyi karara bağladı. Atomlar
  gönderimde yazıldığı için geri çekme ve zaman aşımı da haftayı düzenlenebilir duruma döndürmek zorundadır; FU08 aynı
  iptal kapsamını kullanır (§4.2 sonuç tablosu: geri çekme → `reopened` + `week_withdrawn`, zaman aşımı → `returned` +
  `approval_timed_out`). Ayrı bir sahip kararı alınmadı; Beste farklı isterse yalnız sonuç tablosu değişir.
- **Ali'nin cevabından sapma (T8-2):** Ali "Ziyarete başla"nın Work Center içinde tamamlanabileceğini önerdi (cevap 3).
  Başlatma çok parçalı form + kanıt (konum, fotoğraf, QR; `VisitExecutionController.cs:44-60`, kiracı kanıt politikası)
  ister; Work Center eylem gövdesi bunu taşımaz. Kanıtsız başlatma W3E kanıt kuralını delerdi. Bu yüzden başlat ve
  rapor bağlantıdır; satır içi yalnız iptal. Ali'ye bildirilir.
- **Ali'ye yazılan 3. madde (yönetici plan onayı) yeniden biçimlendi:** onay kalemleri `crm-visits` ile değil Workflow
  sağlayıcısıyla gelir (Workflow başlatan her modülün onayı kendiliğinden gelir — `workcenter-integration-analysis-2026-11-13.md:14`);
  `crm-visits` satırının `Actions` eşlemesinde onay eylemi yoktur.
- **Bugün yönetici plan onayı yok (ölçüm):** hafta onayı temsilcinin kendi eylemidir (`ApplyPlanningSessionCommand`
  `WeekStart`, `PlanningSessionCommands.cs:60-71`; `PlanningSessionCommandHandlers.cs:476-509`). `confirm` ayrı bir görev
  ayrılığı anahtarıdır ama yönlendirme yoktur (`PlannedVisitsController.cs:91-97`, `ConfirmPlannedVisitHandler.cs:49-50`);
  bu FU `confirm`'a dokunmaz.
- **Kanıt istisnası onayı zaten Work Center'da** (Workflow `CRM-VISIT-EVIDENCE-EXC`, `VisitEvidenceExceptions.cs:446-448`);
  bu FU onu tekrar etmez.
- **Geçici `dev-reference` satırı** "ilk gerçek modül kendi ucunu açtığı gün sil" der
  (`services/Diten.Platform/src/Diten.Platform.API/appsettings.Development.json:124`); CRM ilk gerçek uzak sağlayıcı
  olacak (MDM satırı henüz eklenmedi — Ali, cevap 1). Silme Ali'nin (T8-6).
- **Platform eylem DTO'sunda eylem başına `depth` alanı yok** (`WorkAggregationModels.cs:260-290`); tarayıcı sözleşmesi
  `action.depth`'i okur (`fixture-contract.js:235-236`). Ali ölçtü (K-FU08-3, 2026-12-07, main): Work Center eylemi
  derinliğe bakarak gizlemez; `deeplink` kalemde iptal listede satır menüsünde, detayda "CRM'de tamamla" bağlantısının
  altındaki kırmızı bölümde çizilir. Tek şart: iptal ana eylem (`primaryActionCode`) yapılmaz. Canlıda denenmedi → AC-23.
- **Workflow şablonu CFG:** `CRM-VISIT-PLAN-WEEK` kiracıda W3-CFG emsaliyle (yapılandırma adımı, kod değil) oluşturulur;
  onaycı = şablondaki pozisyon (T8-3).
- **Plan hizalaması:** `docs/roadmap/plans/**` altında MOD-0155 için plan satırı bulunmadı (2026-12-02 araması) →
  dilim tablosunda `plan kimliği yok` / `plan satırı yok`.
- **#476 (DL-3) main'de** (170cc09a2): `RequireTokenTenantAttribute` bu FU'nun kullanacağı hâliyle mevcut.

## 20. Follow-up Items

- Yönetici kalemleri: süresi dolan rapor (`expired`, `NeedsManagerAttention`), `scope=team` ekip görünümü.
- Tüzel kişilik / iş birimi katmanlı onay ayarı (W3-BE-c katmanlı ayar emsali).
- `confirm` (görev ayrılığı) için yönlendirme — ayrı karar.
- Work Center takvim gösterimi (MOD-0024 — Ali).
- Emsal Workflow sonuç uygulayıcıları (itiraz yanıtı, kanıt istisnası, fiyat listesi / kuralı, iddia, yol, düzenleyici metin) kararı merkezi denetime yazmıyor (K-FU08-4 ölçümü) — CRM geneli ayrı takip işi; FU08 kapsamı değil.

## 21. Audited Events (Denetlenen Olaylar)

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`
tablosunda `crm-merkezi-iletim | b | işaret | ICentralAuditDeclaration` kabul edilmiş (`:18`, ölçüm notu `:32`). Engel yok.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| `CancelPlannedVisitCommand` (mevcut; Work Center'dan da çağrılır) | Lifecycle | PlannedVisit | b | kimlik; durum `→ cancelled`, neden kodu (not metni değil) | — (defterde borç satırı `Diten.CrmService.md:96` çıkar) |
| `ApplyPlanningSessionCommand` (mevcut; hafta onayı ve dönem uygulaması) | Lifecycle | PlanningSession | b | kimlik; hafta `→ approved` ya da oturum `→ committed` | — (borç satırı `:65` çıkar) |
| `SubmitPlanningWeekForApprovalCommand` | Lifecycle | PlanningWeekApproval | b | kimlik; `→ in_review`, hafta `→ pending_approval` | — |
| `WithdrawPlanningWeekApprovalCommand` | Lifecycle | PlanningWeekApproval | b | kimlik; tur iptal (durum değişimi iç komutun kaydında) | — |
| `ApplyPlanningWeekApprovalOutcomeCommand` (iç; HTTP ucu yok; olay tüketicisi, uzlaştırıcı ve geri çekme gönderir — K-FU08-7) | Lifecycle | PlanningWeekApproval | b | kimlik; `→ approved` / `→ returned` / `→ draft`; aktör türü `System` (§4.2 U-6) | — |
| `UpdateVisitPlanApprovalPolicyCommand` | Update | VisitPlanApprovalPolicy | b | `WeekApprovalRequired` önce/sonra (alan içi geçmiş değil; merkezi kayıt nesneyi adlandırır) | — |
| `ReopenPlanningWeekCommand` (mevcut) | Lifecycle | PlanningSession | b | değişmez (zaten bildirir, `PlanningSessionCommands.cs:76-82`) | — |

**Yazma komutu olmayan iş.** Work Center iptal köprüsü yazma komutu DEĞİLDİR: koruma sorgusu + mevcut
`CancelPlannedVisitCommand` (§3.1). Bu yüzden istisna satırı yok, CRM istisna sabiti 0 kalır
(`AuditTrailStandardTests.cs:65`), Work Center'dan iptal tam bir kayıt bırakır (AC-21). İlk taslaktaki İ2 sınıflaması
geri alındı (İ2 teknik sinyal / zamanlayıcı içindir, `audit-trail-standard.md:234`; F-11).

**Ziyaret iptalleri (iade / geri çekme / zaman aşımı).** İç komutun TEK merkezi kaydı onay kaydını adlandırır; aynı
işlemde iptal edilen ziyaretler ayrı merkezi kayıt üretmez. Emsal: mevcut `ReopenPlanningWeekCommand` tek kayıtla
haftanın ziyaretlerini iptal eder (`PlanningSessionCommands.cs:76-82`, `PlanningSessionCommandHandlers.cs:642-686`). "Hangi
ziyaret neden iptal edildi" alan içinde okunur: ziyaretin `CancellationReason` kodu (`week_returned` / `week_withdrawn`) +
`UpdatedBy` = `workflow:mod-0023` (FU08 yazar; sabit `WorkflowApprovalRules.WorkflowActor`, `WorkflowApprovalCore.cs:72`) ve oturum haftasının tarihçesi.

**Defter ve test etkisi (F-11).** `Diten.CrmService.md` `## Bilinen borç` 2 satır küçülür (`ApplyPlanningSessionCommand`,
`CancelPlannedVisitCommand`); `AuditTrailStandardTests.cs:65` CRM `Debt` 167 → 165 (uygulama günündeki değer − 2),
`Exceptions: 0` aynen; yeni iz ve istisna satırı yok. Yeni komutlar doğrudan işaretli doğduğu için deftere girmez.

**Merkezi kaydın aktörü.** Ortak iletici aktörü komutun kapsamından okur (`CentralAuditRecorder.Begin`,
`CrmCentralAuditScope`); HTTP komutlarında çağıran kullanıcı, iç komutta `System` (§4.2 U-6). Karar veren merkezi kayıtta
yer almaz: onay kaydının `Decisions` listesinde ve MOD-0023 görevinde durur (önceki K-FU08-4 metnindeki "aktör = karar
veren" yol b ile ölçülemez; K-FU08-7 bunu kabul eder).

**K-FU08-4 ölçümü (CT, origin/main 170cc09a2) — geçerli; kararı K-FU08-7 ile değişti:** Workflow sonucu komut hattının
**dışında** uygulanır: olay tüketicisi (`Infrastructure/Eventing/ClaimWorkflowOutcomeConsumer.cs`) ya da okumada
uzlaştırıcı (`WorkflowApprovalReconciler`, `WorkflowApprovalCore.cs:597-672`) `WorkflowApprovalOutcomeApplier`'ı çağırır ve
uygulayıcıda denetim çağrısı yoktur. İlk karar "açık yayın" (`IVisitEvidenceAuditPublisher` kalıbı) idi; o iz defterde
`aday`dır ve varsayılanı yalnız uygulama günlüğüdür (`Diten.CrmService.md:17`, `:27`), dolayısıyla denetlenmiş sayılmaz
(F-8). **K-FU08-7 (Beste, 2026-12-07):** FU08 türü için uygulayıcı sonucu işaretli iç komutla yazar (yol b). Emsal
uygulayıcılardaki boşluk §20'de ayrı takip işidir.

Kayda yazılmayanlar: not ve gerekçe metinleri, kişi adları, konum (AUD-001 §3). Sınıf: K2 değil (kimlik, yetki, GxP
ya da özel nitelikli veri değiştirmez; K-AUD-2 emsali `CrmCentralAudit.cs:13-15`).

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | crm-visits sağlayıcısı: projeksiyon + iptal eylemi (neden seçicisi, gövde, zarf), ARCH GATE, kiracı ve kendi-kaynak koruması, `[RequireTokenTenant]` + `AC_AR_15`, iptal ve hafta onayı denetim bildirimi, Work Center canlı denemesi (AC-1…AC-10 CRM yarısı, AC-21, AC-23, AC-25, AC-26, AC-29, AC-30; S-1…S-11, S-18, S-22…S-27 CRM yarısı, S-34, S-36, S-40) — çekirdek; iptal yarısı K-FU08-9-A kararına bağlı | Sağlayıcı, Projeksiyon kalemi, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations, Audited Events (Denetlenen Olaylar) | CT-E2 + canlı E4 (Ali'nin satırı sonrası; AC-23 Kanban dahil) | plan kimliği yok | plan satırı yok |
| DL-2 | Hafta planı yönetici onayı: kayıt, birim-iş, submit / withdraw + telafi, iç sonuç komutu, Workflow türü ve bağlantısı, uzlaştırma, ayar kaydı ve uçları, manifest anahtarı (AC-11…AC-17, AC-19, AC-24, AC-27, AC-28, AC-31; S-12…S-17, S-19, S-21, S-28, S-29, S-33, S-35, S-37…S-39, S-41…S-43) | Hafta planı yönetici onayı, Kiracı ayarı, Hafta onay kaydı, Onay ayarı kaydı, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events (Denetlenen Olaylar) | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Ekranlar ve çeviri: ayar sekmesi, hafta başlığı durumları, `?visit=` / `?weekApproval=` okuması, CRM ve WorkCenterNext anahtarları (`CrmVisits_Action_Cancel` dahil), Perm.Entity, sözleşme örneği vitest (AC-8 Web yarısı, AC-18, AC-20, AC-22; S-20, S-23 Web yarısı, S-27 Web yarısı, S-30…S-32) | Layout & Shell Contract, Ayar sekmesi, Hafta başlığı ve ziyaret bağlantısı, Çeviri, Acceptance Criteria, Test Expectations | CT-E2 + E4 (görsel) | plan kimliği yok | plan satırı yok |

## Handoff

- **Sıradaki adım:** K-FU08-9 (Ali) cevabı → CT-APR-02 yeniden inceleme (yazandan ayrı oturum; 9f25cf03 bulgularının
  kapanışı ölçülür) → CT-APR-01 onay satırı.
- **Ali'ye:** K-FU08-9-A / 9-B / 9-C (§18 tablosu); K-FU08-8 (iptal etiketi yeni `CrmVisits_Action_Cancel`, önerisinden
  sapma); `taskType` alanının neden sözlüğü için kullanılması ve `name`'in çizilmediği ölçümü (§19); T8-2 sapması
  (başlat = bağlantı), onay kalemlerinin Workflow'dan geleceği, satır alanları (`ProviderCode crm-visits`,
  `ContractVersion 1.0`, `BaseUrl` CRM 5061 servisler arası, `ProjectionPath api/crm/work-items/projection`,
  `ActionPathTemplate api/crm/work-items/{itemId}/actions/{actionCode}`, `Actions { cancel: crm.planned-visit.manage }`).
- **Açık kararlar:** yalnız K-FU08-9 (Ali). K-FU08-1…K-FU08-8 kapalı / kilitli (K-FU08-4'ün kararı K-FU08-7 ile değişti).
- Bu paket kod, commit, push ya da dağıtım izni değildir.
