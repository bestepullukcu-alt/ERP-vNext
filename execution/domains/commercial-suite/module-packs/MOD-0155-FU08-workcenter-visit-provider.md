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
projeksiyon ve onay turu başlığı bunları **taşımaz**. Sabotaj ve test: §16 AC-WC-6, §17.

## 2. Ownership and Boundaries

**Kapsam içi (CRM — Beste):**
- Sağlayıcı uçları: projeksiyon (GET) + eylem (POST), CRM servisinde (§3).
- Kalem eşlemesi (§4.1), iptal eylemi köprüsü, bağlantı (deep link) üretimi.
- Hafta onayı: yeni küçük kayıt (`PlanningWeekApproval`, §4.2), "Onaya gönder" / "Geri çek" komutları, MOD-0023 sonuç
  uygulayıcısına yeni tür, hafta durumunun ekranda gösterimi (mevcut Ziyaret Çalışma Alanı / Ziyaret Planlama hafta
  başlığı).
- Kiracı ayarı (`VisitPlanApprovalPolicy`, §4.3) ve mevcut Ziyaret Kanıt Ayarları sayfasına küçük bir bölüm (T8-AYAR).
- CRM'in kendi çeviri anahtarları 7 dilde (T8-5; §11.3).
- Mevcut `CancelPlannedVisitCommand` ve hafta onayı yoluna merkezi denetim bildirimi (AUD-001; §21).
- Yeni izin anahtarı CRM manifestinde (§14) + `Perm.Entity` satır adı 7 dilde (Rol İzinleri defteri).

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
- `.antigravity/**`, `ocelot.json`, Platform kodu, Workflow motoru, başka domain'ler.

**Sahip olunan nesneler** §3'te. **SoR sınırı:** ziyaret ve hafta planı CRM'de (MOD-0155) kalır; Work Center durum
tutmaz (`lifecycleOwner = crm-visits`); onay turu MOD-0023'tedir, sonucu CRM uygular.

## 3. Owned Objects

### 3.1 Sağlayıcı

| Tür | Ad | Not |
|---|---|---|
| Controller | `VisitWorkItemProviderController` (`Diten.CrmService.Api/Controllers/CRM/`) | yalnız iki eylem; `[RequireTokenTenant]` her iki eylemde (K-11 emsali, `Diten.CrmService.Api/Filters/RequireTokenTenantAttribute.cs:7-19`) |
| Uç (okuma) | `GET api/crm/work-items/projection?scope=self\|team` | `[HasPermission("crm.planned-visit.read")]`; `scope=team` → boş liste (v1, ekip yok; DCP-004 §7.2) |
| Uç (yazma) | `POST api/crm/work-items/{itemId}/actions/{actionCode}` | `actionCode` kapalı küme: `cancel`; `[HasPermission("crm.planned-visit.manage")]` |
| Query | `GetVisitWorkItemsQuery` + `GetVisitWorkItemsHandler` (QueryHandlers/) | `VisitWorkStatus.Derive` yeniden kullanılır |
| Command | `DispatchVisitWorkItemActionCommand` + handler (CommandHandlers/) | `cancel` → mevcut `CancelPlannedVisitCommand`'a çevirir (yeni iş kuralı yok) |
| DTO | `VisitWorkItemProjectionDto` ve alt kayıtları | DCP-004 §2 alanları; isteğe bağlı alan GÖNDERİLMEZ (null değil) |
| Sabit | `VisitWorkItemContract` (`ProviderCode = "crm-visits"`, `ContractVersion = "1.0"`, durum eşlemesi, eylem kodları, `reason_code`'lar) | |

Yol seçimi: CRM rotaları `api/crm/...` biçimindedir; satırdaki `ProjectionPath` / `ActionPathTemplate` varsayılanı
(`api/v1/work-items/...`, `services/Diten.Platform/src/Diten.Platform.Infrastructure/Settings/RemoteWorkItemProviderOptions.cs`)
satırda geçersiz kılınır (alanlar bu amaçla var). Gerekçe: CRM'in rota sözleşmesi + Gateway'deki `/api/v1/work-items/*`
rotaları Platform'a (5057) gider (`ocelot.json:2023-2047`), adların karışması önlenir.

### 3.2 Hafta planı yönetici onayı

| Tür | Ad | Not |
|---|---|---|
| Entity | `PlanningWeekApproval` (EntityBase, `IWorkflowApprovable`) | §4.2; koleksiyon `crm_planning_week_approvals` |
| Repository | `IPlanningWeekApprovalRepository` + Mongo uygulaması | kiracı kapsamlı her okuma |
| Command | `SubmitPlanningWeekForApprovalCommand` | ayar açıkken "haftayı onayla" yerine; atomlar yazılır, hafta `pending_approval`, MOD-0023 turu başlar |
| Command | `WithdrawPlanningWeekApprovalCommand` | yalnız gönderen; tur iptal, hafta taslağa döner (WorkflowApprovalCore withdraw, `WorkflowApprovalCore.cs:199`) |
| Uygulayıcı | `WorkflowApprovalOutcomeApplier`'a yeni tür `crm.visit-plan-week` | `approve` → hafta `approved`; `return` → hafta `returned` + gerekçe (§4.2) |
| Uç | `POST api/crm/visit-plan/sessions/{planningSessionId}/weeks/{weekStart}/submit` | `crm.visit-plan.apply` + `crm.planned-visit.manage` (apply ile aynı ikili, `VisitPlanningController.cs:46-48`) |
| Uç | `POST api/crm/visit-plan/sessions/{planningSessionId}/weeks/{weekStart}/withdraw` | aynı ikili |
| Workflow türü | `WorkflowApprovalKind.VisitPlanWeek` = (`crm.visit-plan-week`, `CRM_VISIT_PLAN_WEEK`, bağlantı `/CRM/VisitWorkspace?week={weekStart}`) | `WorkflowApprovalCore.cs:37-48` kalıbı |
| Ayar | `IAuthoringApprovalSettings.VisitPlanWeekTemplateCode` + varsayılan `CRM-VISIT-PLAN-WEEK` | `WorkflowApprovalCore.cs:20-33` kalıbı (yapılandırma, kod sabiti değil) |

### 3.3 Kiracı ayarı

| Tür | Ad | Not |
|---|---|---|
| Entity | `VisitPlanApprovalPolicy` (EntityBase; kiracı başına tek kayıt) | §4.3 |
| Query / Command | `GetVisitPlanApprovalPolicyQuery`, `UpdateVisitPlanApprovalPolicyCommand` | `ExpectedVersion` zorunlu |
| Uç | `GET` / `PUT api/crm/visit-plan-approval-policy` | okuma `crm.visit-plan.read`; yazma `crm.visit-plan-approval-policy.manage` (YENİ, §14) |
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
| `actions` | §8 | yalnız `cancel` (koşullu) | boş dizi |
| `primaryActionCode` | — | GÖNDERİLMEZ: iptal hiçbir zaman satırın ana eylemi değildir (K-FU08-3, Ali 2026-12-07; `WorkAggregationModels.cs:392-396`) | — |
| `concurrency` | `PlannedVisit.Version` (`EntityBase.cs:15`) | `{ kind: version, token }` | eylem varsa zorunlu (`ReferenceWorkItemProviderController.cs:233`) |
| `priority`, `assignee`, `requester`, `checklist`, `subtasks`, `gates`, `escalation`, `waitingContext` | — | GÖNDERİLMEZ | — |

**Yasak alanlar (ARCH GATE):** `CampaignId`, `StrategyTemplateId`, `SegmentId`, içerik yolculuğu / aşama adları, ürün
öncelik bilgisi — projeksiyonun hiçbir yerinde (başlık, etiket, bağlantı sorgusu dahil) yer almaz.

**Kalem seçimi.** Çağıranın kaynağı (`ResourceId`) için, iptal / arşiv dışındaki planlı ziyaretler; türetilmiş durum
∈ {`today`, `in_progress`, `missed`, `report_missing`}. Pencere: `PlannedDate` ∈ [bugün − 3 gün, bugün] (48 saat
kuralı planlı günün sonundan sayıldığı için 3 günden eskisi `expired` olur, `VisitReportDeadline.cs:16-23`). Üst sınır:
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
Tarihçe eylemleri (`PlanningWeekActions`, `:155-158`) ekleri: `submit`, `withdraw`, `return`.

**Akış (ayar açık):**
1. Temsilci "Onaya gönder" → bugünkü `ApproveWeekAsync` gibi atomlar yazılır (`PlanningSessionCommandHandlers.cs:476-509`)
   ama hafta `approved` değil `pending_approval` olur; `PlanningWeekApproval` `in_review`; MOD-0023 turu çağıranın
   token'ıyla başlar (`WorkflowApprovalCore.cs:162`). MOD-0023 kapalıysa 503 ve **hiçbir şey değişmez** (aynı satır).
2. Beklerken: ziyaretler **yapılabilir** (başlat, rapor); hafta temsilcinin düzenlemesine kapalıdır (pin, ekstra,
   yeniden aç → 409 `week_pending_approval`). Temsilci "Geri çek" ile turu iptal edip haftayı taslağa döndürebilir.
3. Onay (`approve`) → hafta `approved`, `ApprovedAt/By` = karar veren.
4. İade (`return`) → hafta `returned`, gerekçe tarihçeye; **raporu olmayan ziyaretler `week_returned` koduyla iptal
   edilir, raporlananlar kalır** (yeniden açma mekaniği, `PlanningSessionCommandHandlers.cs:671`, `:711`) — K-FU08-2 KAPANDI (Beste, 2026-12-02: evet).
5. Görev ayrılığı: gönderen kendi turunu onaylarsa uygulayıcı onaylamaz, taslağa döndürür (mevcut kural,
   `WorkflowApprovalCore.cs:10-16`).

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
  `VisitPlanningController.cs` (submit / withdraw eylemleri), `VisitPlanApprovalPolicyController.cs` (yeni).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitWorkItems/` (yeni klasör: sözleşme, query,
  command, handler'lar).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitPlanning/` (submit / withdraw komutları,
  hafta durumu ekleri).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Approvals/WorkflowApprovalCore.cs` (yeni tür +
  şablon ayarı; mevcut iki tür DEĞİŞMEZ).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/PlannedVisit/Commands/CancelPlannedVisitCommand.cs`
  (yalnız `ICentralAuditDeclaration` eklenir; davranış değişmez).
- `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/` — `PlanningWeekApproval.cs`, `VisitPlanApprovalPolicy.cs`
  (yeni), `PlanningSession.cs` (durum sabitleri ekleri).
- `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/` — iki repository + class-map + indeksler.
- `services/Diten.CrmService/tests/**` — §17.
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Crm/SelfRegistration/CrmManifestProvider.cs` — yalnız
  yeni izin anahtarı satırı (DL-3b emsali; Platform'a tek dokunuş) + testi.
- `frontend/Diten.Web/` — Ziyaret Çalışma Alanı (`?visit=` / `?week=` sorgu parametresi, hafta başlığı durumları,
  "Onaya gönder" / "Geri çek"), Ziyaret Planlama hafta başlığı, Ziyaret Kanıt Ayarları üçüncü sekme, CRM'in kendi
  resx dosyaları (7 dil), `SharedResource.*.resx` `Perm.Entity` satırı (7 dil).
- `frontend/Diten.Web/Resources/Views/WorkCenterNext/WorkCenterNextIndex.*.resx` — YALNIZ `CrmVisits_*` anahtarları
  eklenir; **Ali onayladı** (XMC-001; K-FU08-1, 2026-12-07): yalnız `CrmVisits_` önekli anahtarlar, 7 dilin hepsinde;
  dosyadaki başka satırlara dokunulmaz.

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
| Reference Data `visit-outcome-reason` (applies_to ∋ cancel) | iptal neden kodu | var (WP-VW-W2, `CancelPlannedVisitCommand.cs:15-19`) |

## 8. Runtime Constraints

- **Port ve çağrı yolu.** CRM 5061 (`AGENTS.md` §3). Platform CRM'i servisler arası adresle çağırır (satırdaki
  `BaseUrl`); tarayıcı CRM sağlayıcı uçlarını hiç çağırmaz.
- **Kimlik.** Platform çağıranın JWT'sini ve `X-Tenant-Id`'yi iletir (DCP-004 §7.4). Uçlar `[RequireTokenTenant]`
  taşır: token'da `tenant_id` yoksa 400.
- **Kiracı.** Her okuma kiracı kapsamlı; başka kiracının ziyareti 404 (`reason_code` sıradan bulunamadı kodu; yeni
  çapraz kiracı kodu YOK — DCP-004 §7.4, BL-323).
- **Süre.** Platform bütçesi `WorkAggregation:Resilience:ProviderTimeout` = 10 sn
  (`services/Diten.Platform/src/Diten.Platform.API/appsettings.json:11`); projeksiyon tek kiracı sorgusu + sınırlı
  pencere (§4.1) ile bütçenin çok altında kalmalı (AC-WC-9).
- **Sürüm el sıkışması.** Yanıt `data` = `{ contractVersion: "1.0", items: [] }` nesnesi; çıplak dizi değil
  (DCP-004 §7.2).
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
- `?visit={id}` ve `?week={yyyy-MM-dd}` sorgu parametresi: sayfa ilgili ziyaretin gününü / haftayı açar, ziyaret
  panelini seçer; `panel=report` rapor panelini açar. Bugün `Index()` parametre almaz
  (`frontend/Diten.Web/Controllers/CRM/VisitWorkspaceController.cs:70-71`); okuma istemci tarafında yapılır.

### 11.3 Çeviri

T8-5: CRM kendi anahtarlarını ekler; 7 dil en, tr, fr, es, zh, ar, ru.
- Work Center `resource` etiketlerini **WorkCenterNextIndex resx**'ten çözer (`wwwroot/assets/js/WorkCenterNext/mock-data.js:100-130`);
  bulunamayan anahtar ham anahtar olarak görünür. CRM anahtarları `CrmVisits_` önekiyle bu dosyaya eklenir:
  `CrmVisits_NativeStatus_Today`, `_InProgress`, `_Missed`, `_ReportMissing`, `CrmVisits_Title_Unnamed`,
  `CrmVisits_Error_*` (§13). İptal eylem etiketi için mevcut `WorkAggregation_Action_Cancel` kullanılır
  (`WorkCenterNextIndex.en.resx:1551`). Dosya Ali'nin modülünde; **K-FU08-1 kapandı** (Ali, 2026-12-07: "Evet, eklesin" — yalnız `CrmVisits_` önekli
  anahtarlar, 7 dilin hepsi; başka satıra dokunulmaz; iptal etiketi mevcut `WorkAggregation_Action_Cancel`).
- Workflow onay turu başlığı / özeti: WorkflowApprovalCore'un mevcut görüntü bağlamı (`ClaimWorkflowDisplayContext`)
  kalıbıyla; yeni metinler CRM resx'inde.
- CRM ekran metinleri: Ziyaret Çalışma Alanı, Ziyaret Planlama ve Ziyaret Kanıt Ayarları resx'leri (7 dil).
- `SharedResource.*.resx`: `Perm.Entity.VISITPLANAPPROVALPOLICY` 7 dilde (Rol İzinleri satır adı; #476 / #469 dersi —
  defter yalnız küçülür).

## 12. Validation Rules

| Girdi | Kural | Hata |
|---|---|---|
| `itemId` | GUID; çağıranın kiracısında ve çağıranın kaynağında planlı ziyaret | yoksa / başkasınınsa 404 (read-all sahibi hariç değil: Work Center yalnız `scope=self`) |
| `actionCode` | ∈ {`cancel`} | diğerleri 400 `CRM_VISIT_WI_ACTION_UNKNOWN` |
| `providerCode` (gövde) | = `crm-visits` | 400 |
| `payload.expectedVersion` | zorunlu int; kayıt sürümüne eşit | 409 (sessiz üzerine yazma yok) |
| `payload.reasonCode` | `visit-outcome-reason` setinde, applies_to ∋ cancel | 400 (mevcut iptal doğrulaması) |
| `payload.reason` (not) | ≤ 500; neden `requires_note` ise zorunlu | 400 (mevcut) |
| iptal edilebilir durum | `draft` / `planned` / `confirmed` ve iş durumu ∈ {`today`, `missed`} | aksi 409 `CRM_VISIT_WI_NOT_CANCELLABLE` |
| `weekStart` (submit / withdraw) | Pazartesi, `yyyy-MM-dd`; geçmiş hafta değil | 400 / 409 (`week_in_past` mevcut kodu) |
| submit | ayar açık; hafta taslak ya da `returned` | ayar kapalıyken 409 `week_approval_not_required` |
| withdraw | yalnız gönderen; tur açık | 403 / 409 (mevcut withdraw kuralı) |
| ayar `PUT` | `ExpectedVersion` zorunlu; tek bool | 400 / 409 |

## 13. Failure Path to Verify

| Senaryo | Beklenen |
|---|---|
| Token'da `tenant_id` yok | 400 (`RequireTokenTenant`); eylem çalışmaz |
| JWT ve `X-Tenant-Id` farklı kiracı | 400 (DCP-004 §7.4 durum 1) — ölçülmedi, AC-WC-4 testi zorunlu |
| Başka kiracının ziyareti | 404, sıradan bulunamadı kodu; aynı kimlik sahibine 200 (farklı-çift test) |
| Başka temsilcinin ziyareti | 404 (çağıran kaynak değil; varlık sızmaz) |
| İzinsiz iptal | Platform düğmeyi `PERMISSION_DENIED` ile kapatır; CRM yine 403 |
| Eşzamanlılık | 409 `CRM_VISIT_WI_VERSION_CONFLICT`; Work Center "veri değişti" |
| Ziyaret başlamış / raporlanmış iken iptal | 409 `CRM_VISIT_WI_NOT_CANCELLABLE` |
| CRM kapalı | Platform kaynağı "erişilemiyor" gösterir; boş liste DEĞİL (DCP-004 §7.5) |
| MOD-0023 kapalıyken "Onaya gönder" | 503; atom yazılmaz, hafta değişmez |
| Şablon tanımsız | 409 açık kod `CRM_VISIT_PLAN_WEEK_TEMPLATE_MISSING`; hafta değişmez |
| Gönderen kendi turunu onaylar | uygulayıcı onaylamaz, taslağa döndürür |
| Beklerken temsilci haftayı düzenler | 409 `week_pending_approval` |

Tüm `reason_code`'lar kararlı kod; Work Center 7 dilde çözer (DCP-004 §7.3).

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
- Hafta submit / withdraw ve ayar uçları Web proxy'si üzerinden mevcut `/api/crm/visit-plan*` rotalarıyla taşınır —
  DL-2'de rota kapsamı **ölçülür**; eksikse integration-agent işi olarak ayrı yazılır (bu FU `ocelot.json` yazmaz).
- Takvim ucunun Gateway rotası MOD-0024 paketinde (Ali).

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — `GET api/crm/work-items/projection` yanıtı `data = { contractVersion: "1.0", items: [...] }`; her kalem `source.providerCode == "crm-visits"` ve Work Center'ın çalıştırılabilir sözleşmesinden (`fixture-contract.js`) hatasız geçer (sözleşme doğrulayıcısıyla test).
- [ ] AC-2 (zorunlu) — Kalemler yalnız çağıranın kaynağına ait, iş durumu ∈ {today, in_progress, missed, report_missing} olan planlı ziyaretlerdir; `planned`, `expired`, `cancelled`, `reported`, `not_done`, `rescheduled` ve başka temsilcinin ziyareti listede yoktur (her durum için ayrı test).
- [ ] AC-3 (zorunlu) — İş durumu `VisitWorkStatus.Derive` ile hesaplanır; projeksiyon kendi kuralını yazmaz (aynı veri için takvim ucu ve projeksiyon aynı durumu verir).
- [ ] AC-4 (zorunlu) — Kiracı: token'da `tenant_id` yoksa 400; JWT ile `X-Tenant-Id` çelişirse 400; başka kiracının ziyaret kimliği projeksiyonda yok ve iptalde 404, aynı kimlik sahibine 200 (farklı-çift test).
- [ ] AC-5 (zorunlu) — İsteğe bağlı alanlar JSON'da hiç yer almaz (null yok); boş alanlı kalem için serileştirme testi.
- [ ] AC-6 (zorunlu) — ARCH GATE: projeksiyon JSON'unda `campaign`, `strategyTemplate`, `segment` ya da bu alanların değerleri hiçbir yerde geçmez; test kaydı bu alanları dolu tohumlar ve yanıt metninde arar.
- [ ] AC-7 (zorunlu) — `cancel` eylemi yalnız iş durumu ∈ {today, missed} ve başlamamış ziyarette projekte edilir; `requiresReason: true`; gövde `expectedVersion` + `reasonCode` + not ile mevcut `CancelPlannedVisitCommand`'ı çalıştırır; sonuç ziyaret Çalışma Alanı'nda iptal edilmiş görünür.
- [ ] AC-8 (zorunlu) — Kalem `actionDepth: "deeplink"` ve `source.deepLink` göreli `/CRM/VisitWorkspace?visit={id}` (rapor eksikse `&panel=report`); Çalışma Alanı bu parametreyle ilgili ziyareti açar.
- [ ] AC-9 (zorunlu) — Pencere ve üst sınır: en çok 50 kalem, `dueAt` artan; 50'den fazla adayda kesme günlüğe yazılır; projeksiyon tek kiracı sorgusuyla (N+1 yok) yanıt verir.
- [ ] AC-10 (zorunlu) — Eşzamanlılık: eski `expectedVersion` ile iptal 409 ve kayıt değişmez.
- [ ] AC-11 (zorunlu) — Ayar kapalı (ya da kayıt yok) iken hafta onayı bugünkü gibi çalışır: "Haftayı onayla" → `approved`; Workflow turu başlamaz.
- [ ] AC-12 (zorunlu) — Ayar açıkken "Onaya gönder" atomları yazar, haftayı `pending_approval` yapar, `PlanningWeekApproval` `in_review` ve MOD-0023'te `crm.visit-plan-week` türünde tek tur açılır (idempotency anahtarı tur numarasıyla).
- [ ] AC-13 (zorunlu) — Beklerken ziyaret başlatılabilir ve raporlanabilir; hafta düzenleme / yeniden açma 409 `week_pending_approval`.
- [ ] AC-14 (zorunlu) — `approve` sonucu haftayı `approved` yapar; `return` sonucu `returned` + gerekçe tarihçe; raporu olmayan ziyaretler `week_returned` ile iptal, raporlananlar kalır (K-FU08-2, Beste 2026-12-02).
- [ ] AC-15 (zorunlu) — Gönderenin kendi turunu onaylaması haftayı onaylamaz (görev ayrılığı); test.
- [ ] AC-16 (zorunlu) — "Geri çek" yalnız gönderende çalışır; tur iptal, hafta taslağa döner.
- [ ] AC-17 (zorunlu) — MOD-0023 kapalıyken "Onaya gönder" 503 ve hiçbir kayıt değişmez (atom yazılmaz).
- [ ] AC-18 (zorunlu) — Ayar sekmesi: `crm.visit-plan.read` yoksa sekme çizilmez; `crm.visit-plan-approval-policy.manage` yoksa düğme salt okunur; kaydet `ExpectedVersion` ile, 409'da yeniden yükle uyarısı.
- [ ] AC-19 (zorunlu) — Yeni anahtar `crm.visit-plan-approval-policy.manage` CRM manifestinde, yalnız CRM Admin rolünde; Rol İzinleri defter testi (`role-assignments-label-ledger.test.js`) yeşil — `Perm.Entity.VISITPLANAPPROVALPOLICY` 7 dilde.
- [ ] AC-20 (zorunlu) — Yeni kullanıcı metinleri 7 dilde (en, tr, fr, es, zh, ar, ru); `CrmVisits_*` anahtarları Work Center'da ham anahtar olarak görünmez (K-FU08-1 kapandı, Ali 2026-12-07); WorkCenterNextIndex resx'lerinde `CrmVisits_` öneki dışında satır değişmez.
- [ ] AC-21 (zorunlu) — Denetim: §21'deki her yazma komutu merkezi denetime `SourceModule = "CRM"`, kategori `Crm` ile bir kayıt bırakır; Work Center'dan iptal tek kayıt bırakır (çift kayıt yok).
- [ ] AC-22 (zorunlu) — Yetkisiz kullanıcıya yeni düğme / sekme çizilmez, yönlendirme yapılmaz (UAS-001).
- [ ] AC-24 (zorunlu) — Workflow sonucu uygulanınca hafta sonucu ve `week_returned` ile iptal edilen her ziyaret için denetim yayını yapılır (aktör = karar veren); aynı sonucun ikinci uygulaması yeni yayın üretmez (K-FU08-4).
- [ ] AC-23 (zorunlu, kabulde canlı — K-FU08-3, Ali 2026-12-07) — Platform satırı (Ali) yazıldıktan sonra canlı: temsilci Work Center'da bugünkü ziyaretini görür; iptal listede satır menüsünde, detayda "CRM'de tamamla" bağlantısının altındaki kırmızı bölümde çizilir ve satırın ana düğmesi değildir; iptal eder; Çalışma Alanı aynı durumu gösterir (E4).
- [ ] AC-25 (zorunlu) — Projeksiyonda `primaryActionCode` gönderilmez; `cancel` hiçbir kalemde ana eylem olarak işaretlenmez (K-FU08-3).

## 17. Test Expectations

**Sabotaj → onu yakalayan test (her biri için, "for each"):**

| # | Sabotaj | Yakalayan test |
|---|---|---|
| S-1 | Projeksiyona `CampaignId` / `StrategyTemplateId` / `SegmentId` eklemek | `VisitWorkItemProjectionArchGateTests.Projection_never_carries_play_fields` (AC-6) |
| S-2 | Kaynak filtresini kaldırmak (tüm temsilciler) | `VisitWorkItemProjectionTests.Only_callers_own_visits` (AC-2) |
| S-3 | Kiracı filtresini kaldırmak | `VisitWorkItemCrossTenantTests.Foreign_visit_is_404_owner_is_200` (AC-4) |
| S-4 | `[RequireTokenTenant]`'ı kaldırmak | `VisitWorkItemProviderControllerTests.Tokenless_tenant_is_400` (AC-4) |
| S-5 | `planned` / `expired` durumunu kaleme almak | `VisitWorkItemProjectionTests.Status_filter_for_each_work_status` (AC-2; 10 durumun her biri) |
| S-6 | İş durumunu `VisitWorkStatus.Derive` yerine yerel kuralla hesaplamak | `VisitWorkItemProjectionTests.Same_status_as_calendar` (AC-3) |
| S-7 | İsteğe bağlı alanı null göndermek | `VisitWorkItemSerializationTests.Optional_fields_are_omitted` (AC-5) |
| S-8 | `cancel`'ı başlamış ziyarette projekte etmek | `VisitWorkItemActionsTests.Cancel_offered_only_when_cancellable` (AC-7) |
| S-9 | `expectedVersion` denetimini atlamak | `VisitWorkItemActionsTests.Stale_version_is_409_and_unchanged` (AC-10) |
| S-10 | `actionCode` kümesine `start` eklemek | `VisitWorkItemActionsTests.Only_cancel_is_dispatchable` (T8-2) |
| S-11 | Üst sınırı kaldırmak | `VisitWorkItemProjectionTests.Caps_at_50_ordered_by_due` (AC-9) |
| S-12 | Ayar kapalıyken Workflow turu başlatmak | `PlanningWeekApprovalTests.Setting_off_keeps_todays_behaviour` (AC-11) |
| S-13 | Beklerken düzenlemeye izin vermek | `PlanningWeekApprovalTests.Pending_week_is_locked_for_edits` (AC-13) |
| S-14 | Beklerken ziyaret başlatmayı engellemek | `PlanningWeekApprovalTests.Pending_week_visits_are_executable` (AC-13) |
| S-15 | Uygulayıcıda görev ayrılığını kaldırmak | `PlanningWeekApprovalTests.Submitter_approval_returns_to_draft` (AC-15) |
| S-16 | MOD-0023 hatasında atomları yazmak | `PlanningWeekApprovalTests.Workflow_down_changes_nothing` (AC-17) |
| S-17 | İadede raporlu ziyareti iptal etmek | `PlanningWeekApprovalTests.Return_keeps_reported_visits` (AC-14) |
| S-18 | `CancelPlannedVisitCommand`'dan denetim bildirimini kaldırmak | `CrmCentralAuditDeclarationTests` (komut listesi; AC-21) |
| S-19 | Yeni anahtarı manifestten çıkarmak | `CrmManifestVisitPlanApprovalPermissionTests` (AC-19) |
| S-20 | `Perm.Entity.VISITPLANAPPROVALPOLICY` bir dilden silmek | Web `role-assignments-label-ledger.test.js` (AC-19) |
| S-21 | Uygulayıcıdaki denetim yayınını silmek ya da iptal edilen ziyaret başına yayını atlamak | `PlanningWeekApprovalOutcomeAuditTests` (AC-24) |
| S-22 | Projeksiyonda `primaryActionCode = cancel` göndermek | `VisitWorkItemProjectionTests.Cancel_is_never_primary` (AC-25) |

**Diğer:** CRM birim + API testleri (Mongo gerçek test sunucusu, `localhost:27017`'ye değil), Platform manifest testi,
Web vitest (sekme ve hafta başlığı çizimi, `?visit=` okuma), `verify_datatable_page.py` gerekmez (yeni liste yok),
build 0 hata, mimari testler taban sınıflarında.

## 18. Ready-for-dev Checklist

- [x] K-FU08-1 (WorkCenterNext resx'ine CRM anahtarları) kapandı — Ali 2026-12-07: evet, yalnız `CrmVisits_` önekli anahtarlar, 7 dil.
- [x] K-FU08-2 (iadede raporsuz ziyaretlerin iptali) sahip kararıyla kapandı — Beste 2026-12-02: evet, `week_returned`.
- [x] K-FU08-3 (Work Center'da `deeplink` kalemde satır içi `cancel` çizimi) kapandı — Ali 2026-12-07 (main'de ölçtü): çizilir; şart `cancel` ana eylem değil (AC-25, S-22); kabulde canlı deneme (AC-23).
- [x] K-FU08-4 (Workflow sonuç uygulayıcısının denetim kaydı yolu) ölçüldü — CT 2026-12-02: açık yayın (§21 notu).
- [ ] CT-APR-02 bağımsız inceleme (UYGUN ya da açık engel yok) + CT-APR-01 onay satırı.
- [ ] Platform satırı (`crm-visits`) için Ali'nin takvimi; MOD-0024 takvim paketi tarihi.
- [ ] `status: ready-for-dev` + `runtime_code_allowed: true` sahip kararı.

## 19. Implementation Notes / Decisions

- **Kararlar:** T8-1…T8-6 ve T8-AYAR — `docs/records/decisions/2026-12/mod0155-fu08-owner-decisions-01.md`.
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

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| `CancelPlannedVisitCommand` (mevcut; Work Center'dan da çağrılır) | Lifecycle | PlannedVisit | b | kimlik; durum `→ cancelled`, neden kodu (not metni değil) | — |
| `DispatchVisitWorkItemActionCommand` | — | — | — | — | İ2 — kendi kaydı değiştirmez; çağırdığı `CancelPlannedVisitCommand` denetlenir (çift kayıt yok) |
| `ApplyPlanningSessionCommand` (hafta onayı, ayar kapalı) | Lifecycle | PlanningSession | b | kimlik; hafta `→ approved` | — |
| `SubmitPlanningWeekForApprovalCommand` | Lifecycle | PlanningWeekApproval | b | kimlik; `→ in_review`, hafta `→ pending_approval` | — |
| `WithdrawPlanningWeekApprovalCommand` | Lifecycle | PlanningWeekApproval | b | kimlik; `→ draft` | — |
| MOD-0023 sonuç uygulayıcısı (`approve` / `return`) | Lifecycle | PlanningWeekApproval | açık yayın (K-FU08-4; komut hattı dışında) | kimlik; `→ approved` / `→ returned`; karar veren | — |
| MOD-0023 sonuç uygulayıcısı — iadede ziyaret iptali | Lifecycle | PlannedVisit | açık yayın (K-FU08-4) | kimlik; durum `→ cancelled`, neden kodu `week_returned`; karar veren | — |
| `UpdateVisitPlanApprovalPolicyCommand` | Update | VisitPlanApprovalPolicy | b | `WeekApprovalRequired` önce/sonra | — |
| `ReopenPlanningWeekCommand` (mevcut) | Lifecycle | PlanningSession | b | değişmez (zaten bildirir, `PlanningSessionCommands.cs:76-82`) | — |

**K-FU08-4 ölçümü (CT, origin/main 170cc09a2):** CRM'in merkezi denetimi MediatR komut hattında `ICentralAuditDeclaration`
ile yazılır (`CrmCentralAudit`). Workflow sonucu ise komut hattının **dışında** uygulanır: olay tüketicisi
(`Infrastructure/Eventing/ClaimWorkflowOutcomeConsumer.cs`) ya da okumada uzlaştırıcı (`WorkflowApprovalReconciler`,
`WorkflowApprovalCore.cs:597-619`) `WorkflowApprovalOutcomeApplier`'ı (`WorkflowApprovalCore.cs:420`) çağırır ve uygulayıcıda
denetim çağrısı yoktur (`:420-516`). Emsal kayıtlarda (itiraz yanıtı, kanıt istisnası, fiyat listesi) karar yalnız MOD-0023'ün
görev kaydında ve kaydın onay turu tarihçesinde kalır. **Karar (K-FU08-4 kapandı):** FU08 bu boşluğu taşımaz — uygulayıcı,
hafta sonucunu (`approved` / `returned`) ve `week_returned` ile iptal ettiği her ziyareti **açık yayınla** denetime yazar:
`IVisitEvidenceAuditPublisher` kalıbında bir CRM denetim yayıncısı (`VisitEvidenceLayers.cs:680`; varsayılan günlük,
`Crm:Audit:Mode=http` → `HttpCrmAuditPublisher`), aktör = Workflow görevinden okunan karar veren (karar vereni bilinmeyen
sonuç zaten uygulanmaz, `WorkflowApprovalCore.cs:417`). Uzlaştırıcı ve tüketici aynı sonucu iki kez uygularsa ikinci uygulama
yeni denetim kaydı üretmez (idempotent; AC-24). Emsal uygulayıcılardaki boşluk §20'de ayrı takip işidir.

Kayda yazılmayanlar: not ve gerekçe metinleri, kişi adları, konum (AUD-001 §3). Sınıf: K2 değil (kimlik, yetki, GxP
ya da özel nitelikli veri değiştirmez; K-AUD-2 emsali `CrmCentralAudit.cs:13-15`).

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | crm-visits sağlayıcısı: projeksiyon + iptal eylemi, ARCH GATE, kiracı, denetim bildirimi (AC-1…AC-10, AC-21, AC-25; S-1…S-11, S-18, S-22) — çekirdek | Sağlayıcı, Projeksiyon kalemi, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations, Audited Events (Denetlenen Olaylar) | CT-E2 + canlı E4 (Ali'nin satırı sonrası) | plan kimliği yok | plan satırı yok |
| DL-2 | Hafta planı yönetici onayı: kayıt, submit / withdraw, Workflow türü, uygulayıcı, ayar kaydı ve uçları, manifest anahtarı (AC-11…AC-17, AC-19, AC-24; S-12…S-17, S-19, S-21) | Hafta planı yönetici onayı, Kiracı ayarı, Hafta onay kaydı, Onay ayarı kaydı, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events (Denetlenen Olaylar) | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Ekranlar ve çeviri: ayar sekmesi, hafta başlığı durumları, ziyaret bağlantısı, CRM ve WorkCenterNext anahtarları, Perm.Entity (AC-8, AC-18, AC-20, AC-22; S-20) | Layout & Shell Contract, Ayar sekmesi, Hafta başlığı ve ziyaret bağlantısı, Çeviri, Acceptance Criteria, Test Expectations | CT-E2 + E4 (görsel) | plan kimliği yok | plan satırı yok |

## Handoff

- **Sıradaki adım:** CT-APR-02 bağımsız inceleme (yazandan ayrı oturum) → bulguların kapanışı → CT-APR-01 onay satırı.
- **Ali'ye:** T8-2 sapması (başlat = bağlantı), onay kalemlerinin Workflow'dan geleceği, K-FU08-1 (resx), K-FU08-3
  (deeplink + satır içi iptal), satır alanları (`ProviderCode crm-visits`, `ContractVersion 1.0`, `BaseUrl` CRM 5061
  servisler arası, `ProjectionPath api/crm/work-items/projection`, `ActionPathTemplate api/crm/work-items/{itemId}/actions/{actionCode}`,
  `Actions { cancel: crm.planned-visit.manage }`).
- **Açık kararlar:** yok. K-FU08-2 (Beste) ve K-FU08-4 (CT ölçümü) 2026-12-02; K-FU08-1 ve K-FU08-3 (Ali) 2026-12-07 kapandı.
- Bu paket kod, commit, push ya da dağıtım izni değildir.
