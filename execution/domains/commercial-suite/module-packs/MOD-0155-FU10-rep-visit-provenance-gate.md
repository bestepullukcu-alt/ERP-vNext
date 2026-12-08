---
id: MOD-0155-FU10
name: Rep Visit Provenance Gate
parent: MOD-0155
parent_name: Field Sales / Visit Planning
siblings: MOD-0155-FU01 (Planned Visit) · MOD-0155-FU02 (Visit Report) · MOD-0155-FU08 (Work Center Visit Provider) · MOD-0155-FU09 (Visit Mobile Contract Alignment) · MOD-0155-FU03 / FU04 / FU05 / FU06 / FU06B / FU07
domain: commercial-suite
service: Diten.CrmService
frontend: frontend/Diten.Web (yalnız bir JS isteği ve bir API model alanı — §11; görünüm ve resx değişmez)
shell: tenant
golden_reference: none (yeni ya da değişen ekran yok; Golden DataTable yüzeyi değil, `verify_datatable_page` gerekmez)
data_mode: n/a (liste ekranı değişmez)
entity_base: n/a (yeni entity yok; saklanan alan değişmez — PlannedVisit, PlanningSession mevcut EntityBase türleri)
status: draft
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0155-fu10-rep-visit-provenance-gate
started: 2026-12-08
target: TBD (sahip onayı + CT-APR-02 bağımsız inceleme + ready-for-dev geçişi sonrası; birleşme FU08 → MOD-0162-FU06 → MOD-0155-FU09'dan sonra — K-FU10-7)
form_field_count: 0
decision_ids: [K-FU10-1, K-FU10-2, K-FU10-3, K-FU10-4, K-FU10-5, K-FU10-6, K-FU10-7, K-FU10-8]
predecessor: MOD-0155-FU01 (PlannedVisit, seçim kökeni) · WP-VP-2 (B-3: köken sunucuda türetilir) · MOD-0155-FU05 / WP-VP-3A (planlama oturumu) · WP-VW-W2 (erteleme kopyası)
consumers: mobil uygulamalar (Android, iOS — Cihan'ın ekibi) · Web (Planlı Ziyaretler, Ziyaret Planlama)
dependencies:
  - MOD-0155 (parent — saha ziyaret kayıt sistemi)
  - MOD-0155-FU01 (ZORUNLU ÖNCÜL — bu FU, FU01'in kampanya / seçim kökeni maddelerini açıkça geçersiz kılar; §1.1)
  - MOD-0155-FU09 (BİRLEŞME ÖNCÜLÜ — aynı liste DTO'suna `workStatus` / `reportDeadline` ekler; K-FU10-7, §18)
  - MOD-0165 (Campaign) ve MOD-0167 (Segment, StrategyTemplate) — yalnız kavram; bu FU onların koduna dokunmaz
---

# MOD-0155-FU10 — Temsilci ziyaret kökeni kapısı

> **⛔ TASLAK — KOD YETKİSİ YOKTUR (`runtime_code_allowed: false`).**
> Bu paket bir planlama + hazırlık belgesidir. `ready-for-dev` geçişi ve kod izni AYRI sahip kararıdır; önce CT-APR-02
> bağımsız inceleme, sonra CT-APR-01 onay satırı gerekir. `@orchestrator` bu paketle kod yazamaz.
>
> **Ne getirir:** temsilciye dönen ziyaret okumalarından üç köken kimliği (`CampaignId`, `SegmentId`,
> `StrategyTemplateId`) anahtarıyla birlikte çıkar; planlı ziyaret listesindeki `?campaignId=` süzgeci kalkar. Saklanan
> veri, kökenin türetilmesi, denetim ve erteleme kopyası değişmez.
>
> **Kaynak:** sahip kararları K-FU10-1…K-FU10-8 (Beste, 2026-12-08; bu dalda eklenen karar kaydı
> `docs/records/decisions/2026-12/mod0155-fu10-owner-decisions-01.md`). Tüm kod atıfları `origin/main` 108e6137e'den
> yeniden ölçüldü (2026-12-08).

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0155-FU10 --parent MOD-0155 --name "Rep Visit Provenance Gate"` | çıkış 0, `OK MOD-0155-FU10: proven against Blueprint/registry.` | 108e6137e, 2026-12-08 |
| Önceki kullanım | `git log --all -S "MOD-0155-FU10"` yalnız d26be4e9c'yi (rol belgesi, PR #508 — kimliği yalnız anıyor) bulur; kimlik hiçbir dalda paket adı değil | ölçüldü |
| Mükerrer | `--discover "rep visit provenance gate"` → "incelenen kaynaklarda eşleşme bulunamadı", çıkış 0 | 108e6137e, 2026-12-08 |

**Ev kararı.** Gizlenen alanlar MOD-0155'in kayıt sisteminde (planlı ziyaret FU01, planlama oturumu FU05 / WP-VP-3A).
Ayrı FU, çünkü mobil sözleşmeden alan **kaldırır** (FU09 yalnız ekler) ve onaylı FU01'in maddelerini geçersiz kılar; ayrı
onay döngüsü ister.

## 1. Module Summary

**Amaç.** ARCH GATE'i sunucuda uygulamak: tıbbi temsilci kampanya, segment ya da strateji şablonu ("oyun") bilgisini
görmez, seçmez. Bu kimlikler yönetici / pazarlama kavramıdır; sunucu her doktor için türetir ve köken olarak saklar.

**Bağlayıcılık (yetki sırası).** Kural bugün yalnız iş paketlerinde (WP-VP-2 K-3 / B-3, MOBILE-CONTRACT-2026-10-08 B1,
DESIGN-SB-3 S3-9), kod yorumlarında (`VisitWorkspaceModels.cs:26`, `PlannedVisitModels.cs:110`) ve taslak FU08'de (§1,
AC-6; dal `docs/crm/mod0155-fu08-pack-01`) yazılı. **Bu paket onaylandığında ARCH GATE'in onaylı bir paketteki ilk evidir**;
pack > iş paketi sırası gereği kapı o gün bağlayıcı olur ve FU01'in §1.1'deki maddelerini geçersiz kılar.

**Hedef kullanıcı.** Saha temsilcisi (mobil ve Web). Yönetici de aynı yanıtı görür (K-FU10-1: herkes için, izne bağlı
koşul yok); yöneticinin kökeni görmesi gerekirse ayrı yönetici ucu `crm.campaign.read` ile açılır (bu paket dışı).

**Kapasite özeti.**

| Yüzey | Bugün | Bu FU sonrası | Karar |
|---|---|---|---|
| `GET api/crm/planned-visits` satırı | `campaignId` | anahtar yok | K-FU10-2, K-FU10-4 |
| `GET api/crm/planned-visits/{id}` | üst düzey `campaignId`; `selection.segmentId` / `campaignId` / `strategyTemplateId`; `content.strategyTemplateId` | beşi de yok; `selection` ve `content`'in öteki alanları aynen | K-FU10-2, K-FU10-5 |
| `GET api/crm/visit-plan/sessions/{id}` | `segmentId`, `campaignId` | anahtar yok | K-FU10-2 |
| `GET api/crm/planned-visits?campaignId=` | süzer (üyelik çıkarılabilir) | parametre yok sayılır; süzgeç sözleşmeden çıkar | K-FU10-3, §4.2 |
| Saklama, türetme, denetim, erteleme kopyası | — | değişmez | K-FU10-1 |

**Yeni kullanıcı metni yok.** Hiçbir Web görünümü bu alanları okumaz (§11); kiracı modülünün 7 dil kuralı (en, tr, fr, es,
zh, ar, ru) yeni resx satırı doğurmaz; AC-17 bunu fark denetimiyle ölçer.

### 1.1 FU01'in geçersiz kılınan maddeleri

FU01 (`ready-for-dev`) kampanyayı yazılabilir alan, liste süzgeci ve görünür seçim kökeni olarak tanımlıyor. FU10 bu
maddeleri aşağıdaki gibi geçersiz kılar; FU01'in saklama maddeleri (AC-SELECTION-1, §17 satır 14) aynen geçerlidir.

| FU01 yeri | FU01 metni | FU10 sonrası |
|---|---|---|
| §4.5 alan 25 (`MOD-0155-FU01-visit-planning-planned-visit.md:276`) | `CampaignId` form alanı, "yalnız bağlam anahtarı" | form alanı değil; sunucu türetir (kod WP-VP-2'den beri böyle, `CreatePlannedVisitHandler.cs:147-151`); temsilciye dönen okumada yok |
| §11.1 form alanı 14 (`MOD-0155-FU01-visit-planning-planned-visit.md:665`) | kullanıcı-form alanı `CampaignId` | form alanı değil (form sayısı 18 → 17; Compact kararı değişmez: 17 > 8) |
| §11.2 `_Filter.cshtml` (`MOD-0155-FU01-visit-planning-planned-visit.md:704`) | süzgeç listesinde `campaignId` | süzgeç yok; uç parametreyi yok sayar (§4.2) |
| §12.1 V16 (`MOD-0155-FU01-visit-planning-planned-visit.md:763`) | istekteki kampanya var olmalı | geçersiz; istek değeri doğrulanmaz, saklanmaz, türetilen yazılır |
| §4.6 seçim kökeni tablosu (`MOD-0155-FU01-visit-planning-planned-visit.md:358-360`) | `SegmentId` / `CampaignId` / `StrategyTemplateId` okunur köken | saklama aynen; ayrıntı yanıtında yok |
| §4.6 içerik konumu (`MOD-0155-FU01-visit-planning-planned-visit.md:342`) | `StrategyTemplateId` köken snapshot'ı | saklama aynen; ayrıntı yanıtında yok |
| §11.2 `Details.cshtml` seçim kökeni paneli (`MOD-0155-FU01-visit-planning-planned-visit.md:702`) | "selection-origin" paneli | panel yalnız seçim kipini ve karar vereni gösterir (bugünkü Web, kimlik yok) |

## 2. Ownership and Boundaries

**Kapsam içi (CRM — Beste):**
- Üç okuma ucunun yanıt DTO'larından köken kimliklerinin çıkarılması (§3.1).
- Liste süzgecinin kaldırılması ve sözleşmedeki süzgeç listesinin düzeltilmesi (§3.2).
- Kapıyı koruyan mimari test (§17, AC-11) ve mobil şekil testinin yeni şekle güncellenmesi (AC-12).
- Web'in oturum güncellemesinde bu alanları geri göndermesinin kaldırılması ve Web API modelindeki alanın silinmesi (§11).

**Kapsam dışı (açıkça):**
- İçerik yolculuğu ve aşama alanları (`contentEngagementJourneyId`, `content.journeyId`, `contentItems[].journeyId` …) —
  K-FU10-5; "Doktora göster" içerik zinciri bunlara dayanır. AC-4 bunların durduğunu ölçer.
- Kampanya okuma uçlarının `crm.territory.read` yedeği (`CampaignPermissions.cs:22`, `CampaignsController.cs:44`) —
  K-FU10-6: MOD-0165-FU-RBAC takibi; rol belgesindeki "temsilciye verilmeyecek" satırı PR #508'de (d26be4e9c).
- Yönetici ucu (kökeni gösteren) — K-FU10-1; bu paket dışı.
- İstek tarafı: planlı ziyaret oluştur / güncelle ve oturum oluştur / güncelle istekleri üç anahtarı kabul etmeye devam eder
  ve sunucu bugünkü gibi yok sayar (`CreatePlannedVisitHandler.cs:147-151`, `PlanningSessionCommandHandlers.cs:106-109`,
  `PlanningSessionCommandHandlers.cs:332-356`). Eski istemci kırılmaz (AC-8).
- Kod değerleri: `selection.selectionMode`, `content.contentSource` (`strategy` / `manual`), `contentItems[].source`
  (`play` …) ve `source` (`campaign` …) kimlik değil, sözlük değeridir; K-FU10-2 üç kimlikle sınırlı (§20 gözlem).
- Takvim / hedef kartlarındaki segment rozeti adları (`ContactPeriodStatusReader.cs:283-290`) — kimlik değil; bu paket dışı.
- `POST api/crm/visit-content/preview` yanıtının üst düzey `StrategyTemplateId`'si (`VisitContentSequenceModels.cs:70`) —
  K-FU10-8 (kapalı): bu paket dışı; uç `crm.visit-content.preview` ister ve anahtar temsilciye verilmez (rol belgesi,
  PR #508); takip §20.
- Gateway / `ocelot.json` (§15), `.antigravity/**`, başka domain'ler.

**SoR sınırı.** Planlı ziyaret ve planlama oturumu CRM'de (MOD-0155) kalır; kampanya MOD-0165'te, segment ve strateji
şablonu MOD-0167'de. FU10 yalnız MOD-0155'in okuma yanıtlarını daraltır.

## 3. Owned Objects

**Yeni yazma komutu YOK, yeni uç YOK, yeni sınıf YOK** (yalnız test sınıfları). Değişen her şey mevcut bir DTO'dan alan
silmek, mevcut bir sorgudan parametre silmek ya da mevcut bir eşleyicinin satırını silmektir.

### 3.1 Yanıt DTO'ları

| Tür | Ad | Değişiklik |
|---|---|---|
| DTO | `PlannedVisitListItemDto` (`PlannedVisitModels.cs:11-45`) | `CampaignId` (`PlannedVisitModels.cs:30`) silinir |
| DTO | `PlannedVisitDetailDto` (`PlannedVisitModels.cs:50-108`) | üst düzey `CampaignId` (`PlannedVisitModels.cs:72`) silinir; konum parametre sayısı 53 → 52 |
| DTO | `PlannedVisitContentRefDto` (`PlannedVisitModels.cs:168-178`) | `StrategyTemplateId` (`PlannedVisitModels.cs:175`) silinir; öteki dokuz alan aynen (K-FU10-5) |
| DTO | `PlannedVisitSelectionProvenanceDto` (`PlannedVisitModels.cs:180-186`) | `SegmentId`, `CampaignId`, `StrategyTemplateId` (`PlannedVisitModels.cs:181-183`) silinir; `SelectionMode`, `DecidedAt`, `DecidedBy` kalır |
| Eşleyici | `PlannedVisitMapper` (`PlannedVisitMapper.cs:12-40`, `:103-112`) | liste ve ayrıntı kurucusundan `p.CampaignId` (`PlannedVisitMapper.cs:16`, `PlannedVisitMapper.cs:28`), `ToContent`'ten ve `ToSelection`'dan silinen alanlar düşer |
| DTO | `PlanningSessionDto` (`VisitPlanningModels.cs:229-265`) | `SegmentId`, `CampaignId` (`VisitPlanningModels.cs:239-240`) silinir |
| Eşleyici | `PlanningSessionMapper.ToDto` (`PlanningSessionMapper.cs:9-33`) | `s.Selection.SegmentId`, `s.Selection.CampaignId` (`PlanningSessionMapper.cs:20-21`) düşer |

### 3.2 Liste süzgeci ve sözleşme

| Tür | Ad | Değişiklik |
|---|---|---|
| Query | `ListPlannedVisitsQuery` (`ListPlannedVisitsQuery.cs:11-21`) | `CampaignId` parametresi (`ListPlannedVisitsQuery.cs:20`) silinir |
| Handler | `ListPlannedVisitsHandler` (`ListPlannedVisitsHandler.cs:32-113`) | kampanya süzgeci (`ListPlannedVisitsHandler.cs:83-86`) silinir; kapsam, kiracı ve öteki süzgeçler aynen |
| Uç | `PlannedVisitsController.List` (`services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/PlannedVisitsController.cs:31-49`) | `[FromQuery] Guid? campaignId` silinir; `[HasPermission(Perms.Read)]` aynen |
| Sözleşme | `PlannedVisitSupportedFilters.Current` (`PlannedVisitContract.cs:47-54`) | listeden `campaignId` çıkar; sınıf yorumu ölçülen davranışa düzeltilir ("listede olmayan parametre yok sayılır, listeyi daraltmaz" — §4.2) |

### 3.3 Değişmeyen (bilerek)

| Ad | Neden |
|---|---|
| `PlannedVisit.CampaignId`, `PlannedVisitContentRef.StrategyTemplateId`, `PlannedVisitSelectionProvenance.*` (`PlannedVisit.cs:90`, `PlannedVisit.cs:246`, `PlannedVisit.cs:328-330`) | saklama değişmez (K-FU10-1) |
| `PlanningSessionSelection.SegmentId` / `CampaignId`, `PlanningSessionProvenance.*` (`PlanningSession.cs:180-182`, `PlanningSession.cs:264-266`) | saklama değişmez |
| `PlannedVisitProvenance.DeriveAsync` / `Selection` (`PlannedVisitProvenance.cs:13-30`), `VisitPlanningEngine` atom yazımı | türetme değişmez |
| `SubmitVisitReportHandler` erteleme kopyası (`SubmitVisitReportHandler.cs:342`, `SubmitVisitReportHandler.cs:347-350`) | kopya `CampaignId`, `Content`, `Selection`'ı taşımaya devam eder (K-FU10-1) |
| İstek modelleri ve komutlar (`CreatePlannedVisitCommand`, `UpdatePlannedVisitCommand`, `CreatePlanningSessionCommand`, `UpdatePlanningSessionSelectionCommand`) | eski istemci uyumu; değer bugün de yok sayılıyor |

## 4. Entity Fields

Saklanan alan değişikliği YOK; göç YOK; indeks YOK. Aşağıdakiler yanıt alanlarıdır.

### 4.1 Kaldırılan yanıt alanları — kapalı tablo

Bu tablo kapalıdır: FU10 bunların dışında hiçbir yanıt alanını eklemez, değiştirmez, kaldırmaz.

| # | Uç | JSON yolu | Saklanan kaynak | Test tohumu |
|---|---|---|---|---|
| R-1 | `GET api/crm/planned-visits` | `items[].campaignId` | `PlannedVisit.CampaignId` | G1 |
| R-2 | `GET api/crm/planned-visits/{id}` | `campaignId` | `PlannedVisit.CampaignId` | G1 |
| R-3 | aynı | `selection.segmentId` | `Selection.SegmentId` | G3 |
| R-4 | aynı | `selection.campaignId` | `Selection.CampaignId` | G2 |
| R-5 | aynı | `selection.strategyTemplateId` | `Selection.StrategyTemplateId` | G4 |
| R-6 | aynı | `content.strategyTemplateId` | `Content.StrategyTemplateId` | G5 |
| R-7 | `GET api/crm/visit-plan/sessions/{id}` | `segmentId` | `Selection.SegmentId` | G6 |
| R-8 | aynı | `campaignId` | `Selection.CampaignId` | G7 |
| R-9 | `GET api/crm/planned-visits/contract` | `supportedFilters.list[]` içindeki `"campaignId"` değeri | — (sabit) | — |

**Test tohumları.** G1…G10 birbirinden farklı, rastgele `Guid`'lerdir; planlı ziyarete G1…G5, oturuma G6…G10 yazılır
(G8 `Provenance.SegmentId`, G9 `Provenance.CampaignId`, G10 `Provenance.StrategyTemplateId` — bugün de dönmeyen alanlar;
gelecekte dönmeye başlamasını yakalamak için tohumlanır). Ham yanıt metninde aranan biçimler: `Guid.ToString("D")` ve
`ToString("N")`, büyük / küçük harf duyarsız. Aranan anahtarlar: `campaignId`, `segmentId`, `strategyTemplateId`, büyük /
küçük harf duyarsız alt dize.

**Kalan alanlar (K-FU10-5 sabitleme).** `selection` = {`selectionMode`, `decidedAt`, `decidedBy`}; `content` =
{`journeyId`, `stageId`, `stageIndex`, `stageCode`, `contentSource`, `isOverridden`, `journeyDisplayName`,
`stageDisplayName`, `resolvedAt`}; ayrıntının `contentEngagementJourneyId`, `contentEngagementJourneyStageId` ve
`contentItems[]` alanları aynen (AC-3, AC-4).

### 4.2 Liste süzgeci kararı

**Karar: `?campaignId=` yok sayılır (400 değil).** Gerekçe:
- **Ölçülen davranış.** Uç bugün listede olmayan hiçbir sorgu parametresini reddetmez: ASP.NET model bağlama bilinmeyen
  parametreyi atar (`PlannedVisitsController.List` yalnız adlandırdığı parametreleri okur). Tek bir adı 400 yapmak ayrı
  bir süzgeç kodu ister ve "bu parametre bir zamanlar vardı" bilgisini sızdırır.
- **Eski istemci.** Web vekil ucu sorgu dizesini olduğu gibi geçirir (`/api/crm/planned-visits{Request.QueryString}`);
  parametreyi hâlâ gönderen eski bir Web sekmesi ya da mobil sürüm 400 yerine tam listeyi alır.
- **Üyelik kâhini kapanır.** Yanıt parametrenin değerine bağlı değildir: doğru kampanya, rastgele GUID ve parametresiz
  istek aynı satırları döner (AC-9). 400 de değere bağlı olmadığından kâhin açmazdı; ama yukarıdaki iki neden ignore'u
  seçtirir.
- **Sözleşme dürüstlüğü.** `GET api/crm/planned-visits/contract` artık `campaignId`'yi süzgeç olarak yayımlamaz (R-9);
  sınıf yorumundaki "listede olmayan süzgeç sessizce yok sayılmaz" cümlesi bugün de ölçülen davranışla çelişiyor
  (`PlannedVisitContract.cs:47`) ve düzeltilir (§19).

## 5. Repo Scope

Dilime göre gruplu; ayrıntı §3, §11, §17. Onay kartı ilk 30 dolu satırı gösterir — bölüm buna sığar.

**DL-1 — CRM sunucu kapısı (çekirdek)**
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/PlannedVisit/PlannedVisitModels.cs` (dört DTO'dan beş alan, §3.1) + aynı klasörde `PlannedVisitMapper.cs`.
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/PlannedVisit/Queries/ListPlannedVisitsQuery.cs` + `Handlers/QueryHandlers/ListPlannedVisitsHandler.cs` (süzgeç silinir).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/PlannedVisit/Contract/PlannedVisitContract.cs` (yalnız `PlannedVisitSupportedFilters`).
- `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/PlannedVisitsController.cs` (yalnız `List` ucunun `campaignId` parametresi).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitPlanning/VisitPlanningModels.cs` (yalnız `PlanningSessionDto`) + aynı klasörde `PlanningSessionMapper.cs`.

**DL-1 testleri** (`services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/`)
- Yeni `PlannedVisit/RepVisitProvenanceGateTests.cs` (mimari kapı, AC-9 yansıma, AC-11).
- Yeni `PlannedVisit/RepVisitProvenanceApiTests.cs` + fabrikası (gerçek CRM host, `DisposableCrmMongod`; AC-1…AC-7, AC-9, AC-10, AC-13, AC-14).
- Yeni `PlannedVisit/RepVisitProvenanceHandlerTests.cs` (AC-8, AC-15).
- Mevcut `VisitPlanning/VisitPlanningTests.cs` — yalnız `The_mobile_planned_visit_contract_only_gains_trailing_fields` yeni şekle (AC-12).
- FU09 birleştikten sonra: FU09'un `PlannedVisitFu09ListWorkStatusTests.Row_json_properties_are_today_plus_two` beklenen kümesinden `campaignId` çıkar (AC-19).

**DL-2 — Web yankısı (DL-1'den bağımsız)**
- `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitPlanning/details.js` (`saveTargets` gövdesinden üç anahtar, §11).
- `frontend/Diten.Web/Models/CRM/PlannedVisitViewModels.cs` (yalnız `PlannedVisitDetailApiModel.CampaignId`).
- Yeni `frontend/Diten.Web.Tests/Controllers/RepVisitProvenanceWebTests.cs` (AC-16).

**Dokunulmayan (bilerek, AC-7 / AC-8 / AC-18 ölçer)**
- Entity'ler, `Provenance/**`, `SubmitVisitReportHandler.cs`, istek modelleri ve komutlar, `tests/architecture/audit-ledger/Diten.CrmService.md`.
- Görünümler, `*.resx`, `gateway/**`, `services/Diten.AuthService/**`, MOD-0165 / MOD-0167 kodu.

**Birleşme sırası (K-FU10-7):** FU08 → MOD-0162-FU06 → MOD-0155-FU09 → FU10. FU10 dalı FU09'lu main'i alır; ayrıntı §18.

## 6. Protected Paths

- `.antigravity/**` (kullanıcı onayı).
- `gateway/Diten.ApiGateway/**/ocelot.json` (yalnız integration-agent; bu FU rota gerektirmez, §15).
- `services/Diten.CrmService/src/Diten.CrmService.Domain/**` — entity alanları ve sınıf eşlemeleri dokunulmaz (AC-7).
- `services/Diten.CrmService/src/**/Features/PlannedVisit/Provenance/**`, `**/VisitPlanning/VisitPlanningEngine.cs`,
  `**/VisitReport/**` — türetme ve erteleme kopyası (AC-7, AC-8).
- `**/Features/Campaign/**`, `**/Features/Segment*/**`, `**/Features/StrategyTemplate/**`, `**/Features/VisitContentSequence/**`.
- `services/Diten.AuthService/**` (rol / tohum — K-FU10-6 bu paket dışı).
- `frontend/Diten.Web/Views/**` ve her `*.resx` (AC-17); §5 DL-2'deki iki dosya dışında `frontend/Diten.Web/**`.
- `_Layout.cshtml`, Archive.

## 7. Dependencies

| Bağımlılık | Ne için | Durum |
|---|---|---|
| Sunucuda türetilen köken (`PlannedVisitProvenance.cs:13-30`; oturumda istek değeri yok sayılır, `PlanningSessionCommandHandlers.cs:106-109`) | gizlenen alanın istemci girdisi olmaması | var (main, WP-VP-2) |
| Gerçek host test düzeni (`AccountLookupApiTests.cs`, `DisposableCrmMongod.cs`) | ham yanıt metni araması | var (main) |
| MOD-0155-FU09 birleşmesi | aynı liste DTO'su ve aynı şekil testleri | birleşme öncülü (K-FU10-7, §18) |
| CRM merkezi denetim iletici | AUD-001 | var — `tests/architecture/audit-ledger/Diten.CrmService.md:18`; FU10 yazma komutuna dokunmaz (§21) |
| Mobil teyit (Cihan) | Android / iOS DTO'larının üç alanı nullable ve varsayılanlı okuması | soru açık — "Mobil notu" bölümü (K-FU10-4) |

## 8. Runtime Constraints

- **Port ve çağrı yolu.** CRM Service 5061 (`AGENTS.md` §3); mobil ve Web Gateway (5000) üzerinden gelir. Yeni uç yok.
- **Kiracı.** Dokunulan dört okuma ucu (liste, ayrıntı, oturum ayrıntısı, sözleşme) kiracı kapsamlı kalır; başka kiracının
  planı / oturumu 404 ya da listede yok (`GetPlannedVisitByIdHandler.cs:52-56`, `PlanningSessionQueryHandlers.cs:200-204`).
  AC-13 her uçta ayrı ölçer.
- **Fail-closed aynen.** Kiracı bağlamı yoksa 400 ve depo okunmaz; başka temsilcinin kaydı read-all yoksa 404 (yok gibi);
  izin yoksa 403. FU10 bu dalların hiçbirine dokunmaz (AC-14, AC-15).
- **Soft delete, sürüm, eşzamanlılık.** Değişmez; FU10 yazma yolu açmaz.
- **Performans.** Alan silmek yanıtı küçültür; sorgu sayısı değişmez.

## 9. Layout & Shell Contract

- `shell: tenant` — etkilenen Web sayfaları mevcut kiracı kabuğundadır ve Razor görünümleri DEĞİŞMEZ:
  `Views/CRM/VisitPlanning/Details.cshtml` `Layout = "_LayoutTenantShell"`, `Views/CRM/PlannedVisits/Details.cshtml` ve
  `Edit.cshtml` `Layout = "_LayoutTenantShell"`. AC-16 bu atamanın durduğunu, AC-17 görünüm farkının boş olduğunu ölçer.
- Yetkisiz kullanıcıya iskelet / yönlendirme kuralı (UAS-001) etkilenmez: ekran değişikliği yok.

## 10. Backend File Convention

Golden Reference düzeni mevcut klasörlerde korunur (`Queries/`, `Handlers/QueryHandlers/`, `Contract/`, tek dosyada
DTO'lar — `PlannedVisitModels.cs`, `VisitPlanningModels.cs`). Yeni üretim sınıfı yok; yeni ad soneki yok; `Response<T>`
zarfı aynen. Positional record'dan parametre silindiği için derleyici her kurucu çağrısını yakalar (eşleyiciler, testler).

## 11. Frontend File Contract

Görünüm ve resx DEĞİŞMEZ. İki Web dosyası (DL-2):

| Dosya | Bugün | FU10 sonrası | Neden |
|---|---|---|---|
| `VisitPlanning/details.js` `saveTargets` | PUT gövdesi `segmentId`, `campaignId`, `strategyTemplateId`'yi oturum yanıtından geri gönderir (`frontend/Diten.Web/wwwroot/assets/js/CRM/VisitPlanning/details.js:1624-1625`) | üç anahtar gövdede yok | FU10 sonrası yanıt bu alanları taşımaz; yankı her zaman `null` gönderirdi. Sunucu zaten yok sayar (`PlanningSessionCommandHandlers.cs:332-356`), yani zararsızdır; ama kapıya aykırı ölü kod bırakmak, alan yanlışlıkla geri gelirse onu "kullanılıyor" gösterir |
| `PlannedVisitDetailApiModel.CampaignId` (`PlannedVisitViewModels.cs:124`) | modelde var, hiçbir görünüm / denetleyici okumaz | silinir | sözleşmede olmayan alanın Web modelinde durmaması; serileştirici eksik anahtarı sorunsuz atlar |

Ölçülen etkiler: Planlı Ziyaretler formu kampanya göndermez ve göstermez (mevcut testler
`VisitPlanningPhase2WebTests.cs:141`, `VisitPlanningPhase2WebTests.cs:160`); Planlı Ziyaret ayrıntısının seçim kökeni paneli
yalnız `SelectionMode` / `DecidedBy` okur; Ziyaret Planlama formu (`form.js`) bu anahtarları göndermez (aynı test dosyası);
Web vekil uçları sorgu dizesini geçirir (§4.2). Yeni kullanıcı metni yok (AC-17).

## 12. Validation Rules

| Girdi | Kural | Hata |
|---|---|---|
| `GET api/crm/planned-visits?campaignId=…` | parametre yok sayılır | — (200; satırlar parametresiz istekle aynı) |
| Öteki liste parametreleri | bugünkü kurallar aynen | aynen |
| `POST` / `PUT api/crm/planned-visits` gövdesinde `campaignId` / `strategyTemplateId` / `segmentId` | yok sayılır (bugün de) | — |
| `POST` / `PUT api/crm/visit-plan/sessions` gövdesinde aynı üç anahtar | yok sayılır (bugün de) | — |

FU10 yeni doğrulama kuralı ve yeni hata kodu eklemez.

## 13. Failure Path to Verify

| Senaryo | Beklenen |
|---|---|
| Temsilci, kampanya kimliğini deneyerek liste çağırır (`?campaignId=G1` ve `?campaignId=<rastgele>`) | iki yanıt ve parametresiz yanıt aynı satırları döner (kâhin yok) |
| Eski mobil sürüm yanıtı `campaignId` alanı zorunluymuş gibi ayrıştırır | istemci hatası — mobil not ve Cihan teyidi (K-FU10-4); sunucu tarafında davranış yok |
| Eski istemci oluşturma / güncellemede üç anahtarı gönderir | 201 / 200; değerler saklanmaz, türetilen yazılır (AC-8) |
| Başka kiracının planı / oturumu ayrıntısı | 404 (aynen) |
| Başka temsilcinin planı / oturumu, read-all yok | 404 (aynen) |
| İzin anahtarı olmayan çağıran | 403 (aynen; gövde G8'e göre değişebilir, test yalnız durum koduna bakar) |
| Kiracı bağlamı olmayan istek (handler) | 400, depo okunmaz (aynen) |
| Ertelenen ziyaretin kopyası okunur | kopya kökeni saklar, yanıtta yok (AC-6, AC-7) |
| Eşzamanlılık | FU10 yazma yolu açmaz; sürüm çakışması 409'ları aynen |

## 14. Authorization Convention

Hiçbir anahtar eklenmez, kaldırılmaz, değişmez; kapı izne bağlı DEĞİLDİR (K-FU10-1: herkes için). Dokunulan her uç
bugünkü kapısını korur ve testle sabitlenir (AC-14):

| Uç | Kapı | Kaynak |
|---|---|---|
| `GET api/crm/planned-visits` | `[HasPermission("crm.planned-visit.read")]`; read-all yoksa yalnız kendi planları | `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/PlannedVisitsController.cs:31-32`; `ListPlannedVisitsHandler.cs:41-43` |
| `GET api/crm/planned-visits/{id}` | `[HasPermission("crm.planned-visit.read")]`; başkasının planı 404 | `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/PlannedVisitsController.cs:51-52`; `GetPlannedVisitByIdHandler.cs:52-56` |
| `GET api/crm/planned-visits/contract` | `[HasPermission("crm.planned-visit.read")]` | `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/PlannedVisitsController.cs:26-27` |
| `GET api/crm/visit-plan/sessions/{id}` | `[HasPermission("crm.visit-plan.read")]`; başkasının oturumu 404 | `VisitPlanningController.cs:146-147`; `PlanningSessionQueryHandlers.cs:200-204` |

Aktör türü: kullanıcı (HTTP); FU10 arka plan işi eklemez. Denetleyicilerde `[Authorize]` aynen.

## 15. Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz**. Yeni uç yok; yalnız yanıt alanı ve bir sorgu parametresi kalkar. Mevcut
`/api/crm/planned-visits` ve `/api/crm/visit-plan` rotaları CRM 5061'e gider; `ocelot.json` değişmez, integration-agent
işi yok.

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — `GET api/crm/planned-visits` ham yanıt metninde, G1…G5 tohumlu planın satırı dönerken, üç anahtar adı (`campaignId`, `segmentId`, `strategyTemplateId`) ve G1…G5 değerlerinin hiçbiri ("D" ve "N" biçimi, büyük / küçük harf duyarsız) geçmez; her anahtar ve her değer ayrı test durumudur (3 + 5 durum) (S-1).
- [ ] AC-2 (zorunlu) — `GET api/crm/planned-visits/{id}` ham yanıtında üst düzey `campaignId` anahtarı ve G1 geçmez; anahtar ve değer ayrı durum (S-2).
- [ ] AC-3 (zorunlu) — Aynı ayrıntı yanıtında `selection` nesnesi vardır ve özellik kümesi tam olarak {`selectionMode`, `decidedAt`, `decidedBy`}'dır; G2, G3, G4 yanıtın hiçbir yerinde geçmez (her değer ayrı durum) (S-3).
- [ ] AC-4 (zorunlu) — Aynı ayrıntı yanıtında `content` nesnesinin özellik kümesi tam olarak §4.1'deki dokuz alandır (`strategyTemplateId` yok), G5 geçmez; `contentEngagementJourneyId`, `contentEngagementJourneyStageId` ve `contentItems[].journeyId` dolu tohumla yanıtta aynen durur (K-FU10-5; aşırı silme farklı-çifti) (S-4, S-5).
- [ ] AC-5 (zorunlu) — `GET api/crm/visit-plan/sessions/{id}` ham yanıtında, G6…G10 tohumlu oturum dönerken, üç anahtar adı ve G6…G10 değerlerinin hiçbiri geçmez; her anahtar ve her değer ayrı test durumudur (3 + 5 durum) (S-6).
- [ ] AC-6 (zorunlu) — Ertelenen ziyaret: G1…G5 tohumlu plan için `rescheduled` raporu `SubmitVisitReportHandler`'ın yeniden planlama yolundan geçer; yeni (kopya) planın liste satırında ve ayrıntısında üç anahtar adı ve G1…G5 geçmez (uç × anahtar ve uç × değer, her biri ayrı durum) (S-7).
- [ ] AC-7 (zorunlu) — Saklama değişmez (farklı-çift): AC-1, AC-2…AC-4, AC-5 ve AC-6 okumalarından SONRA depo Mongo'dan yeniden okunur; plan G1…G5'i, oturum G6…G10'u aynen taşır; ertelenen kopya orijinalin `CampaignId`, `Content.StrategyTemplateId`, `Selection.*` değerlerini taşır (her uç ayrı test) (S-8, S-9).
- [ ] AC-8 (zorunlu) — Türetme ve istek tarafı değişmez: üç anahtarı rastgele değerlerle taşıyan planlı ziyaret oluşturma 201, güncelleme 200 döner ve saklanan değerler türetilen değerlerdir; aynı üç anahtarı taşıyan oturum güncellemesi 200 döner ve saklanan `Selection.SegmentId` / `CampaignId` değişmez (iki ayrı test); mevcut `PlannedVisitRuntimeTests.Create_ignores_a_client_campaign_and_writes_the_derived_one` yeşil (S-10).
- [ ] AC-9 (zorunlu) — K-FU10-3: G1 kampanyalı iki plan ve kampanyasız bir plan tohumlu kiracıda `?campaignId=G1`, `?campaignId=<rastgele>` ve parametresiz liste istekleri 200 döner ve aynı üç satırı aynı sırada verir (üç ayrı durum); `ListPlannedVisitsQuery` ve `PlannedVisitsController.List` imzasında `campaignId` adlı parametre ya da özellik yoktur (yansıma testi) (S-11, S-12).
- [ ] AC-10 (zorunlu) — `GET api/crm/planned-visits/contract` yanıtında `supportedFilters.list` tam olarak {`plannedDateFrom`, `plannedDateTo`, `resourceId`, `targetType`, `targetId`, `planStatus`, `visitPurpose`, `territoryNodeId`, `includeArchived`}'dır (S-13).
- [ ] AC-11 (zorunlu) — Mimari kapı: `RepVisitProvenanceGateTests` sabit kök türlerden (`PlannedVisitListDto`, `PlannedVisitListItemDto`, `PlannedVisitDetailDto`, `PlannedVisitContentRefDto`, `PlannedVisitSelectionProvenanceDto`, `PlanningSessionDto`) başlayıp özellik türlerini (liste ve `Nullable<T>` argümanları dahil, `Diten.CrmService` ad alanında) özyineli gezer; adı `(?i)(campaign|segment|strategytemplate)ids?$` desenine uyan hiçbir özellik bulunmaz; gezinti en az `PlannedVisitContentItemDto`, `PlanningSessionContactDto`, `PlanningWeekDto` türlerine ulaşır (gezinti boş geçemez) (S-14, S-15).
- [ ] AC-12 (zorunlu) — Mevcut mobil şekil testi (`VisitPlanningTests.The_mobile_planned_visit_contract_only_gains_trailing_fields`) yeni şekli sabitler: `PlannedVisitContentRefDto` = dokuz parametre (`StrategyTemplateId` yok); `PlannedVisitDetailDto` 52 parametre, `Content` … `UpdatedBy` dilimi bir sola kayar; liste satırının son alanları FU09 birleştikten sonraki değerle aynıdır; başka şekil değişikliği yoktur (S-16).
- [ ] AC-13 (zorunlu) — Kiracı yalıtımı her uçta ayrı test: başka kiracının plan kimliği ayrıntıda 404, aynı kimlik sahibine 200 (farklı-çift); başka kiracının oturumu 404, sahibine 200; başka kiracının planı listede yok; read-all olmayan temsilciye başka temsilcinin planı ve oturumu 404 (S-17).
- [ ] AC-14 (zorunlu) — Yetki her uçta ayrı test: liste, ayrıntı ve sözleşme `[HasPermission("crm.planned-visit.read")]`, oturum ayrıntısı `[HasPermission("crm.visit-plan.read")]` taşır (yansıma); gerçek hostta anahtarsız imzalı token 403, tokensız istek 401 (dört uç × iki durum) (S-18).
- [ ] AC-15 (zorunlu) — Fail-closed aynen: kiracı bağlamı olmayan liste, ayrıntı ve oturum ayrıntısı istekleri handler'da 400 döner ve sahte depo hiç okunmaz (üç ayrı test) (S-19).
- [ ] AC-16 (zorunlu) — Web: `VisitPlanning/details.js` metninde `segmentId:`, `campaignId:`, `strategyTemplateId:` geçmez; `typeof(PlannedVisitDetailApiModel).GetProperty("CampaignId")` `null`; `Views/CRM/VisitPlanning/Details.cshtml` `Layout = "_LayoutTenantShell"` taşır; `VisitPlanningPhase2WebTests` yeşil (S-20).
- [ ] AC-17 (zorunlu) — Kullanıcıya görünen metin eklenmez: `git diff --name-only origin/main...HEAD -- frontend/Diten.Web` yalnız §5 DL-2'deki iki dosyayı ve yeni Web testini verir; hiçbir `*.resx` ve `Views/**` dosyası değişmez (S-21).
- [ ] AC-18 (zorunlu) — AUD-001: FU10 yeni yazma komutu eklemez ve hiçbir yazma komutunun davranışına dokunmaz; `tests/architecture/audit-ledger/Diten.CrmService.md` farkı boştur, `AuditTrailStandardTests` yeşil ve CRM `Debt` FU10'un birleştiği günkü değerle aynıdır (S-22).
- [ ] AC-19 (zorunlu) — FU09 ile birlikte: FU09'un liste satırı JSON özellik kümesi testi FU10'dan sonra "FU09 kümesi eksi `campaignId`"i bekler; `workStatus` ve `reportDeadline` satırda durur (S-23).

## 17. Test Expectations

### 17.1 Sabotaj → onu yakalayan test

Her zorunlu AC'nin en az bir satırı vardır. Yeni test dosyaları (§5): `PlannedVisit/RepVisitProvenanceGateTests.cs`,
`PlannedVisit/RepVisitProvenanceApiTests.cs` (gerçek CRM host + `DisposableCrmMongod`, `AccountLookupApiTests` düzeni;
dış HTTP okuyucuları her zaman başarılı dönen sahte), `PlannedVisit/RepVisitProvenanceHandlerTests.cs`, Web'de
`Controllers/RepVisitProvenanceWebTests.cs` (yazılacak). Ham metin araması `HttpResponseMessage.Content.ReadAsStringAsync`
üzerindedir — DTO nesnesi üzerinde değil.

| # | Sabotaj | Yakalayan test |
|---|---|---|
| S-1 | Liste satırına `CampaignId`'yi geri koymak ya da eşleyiciye `Selection` / `Content`'ten bir kimlik eklemek | `RepVisitProvenanceApiTests.List_row_never_carries_key(key)` (3 durum) + `.List_row_never_carries_value(slot)` (G1…G5, 5 durum) (AC-1) |
| S-2 | Ayrıntıya üst düzey `CampaignId`'yi geri koymak | `RepVisitProvenanceApiTests.Detail_top_level_campaign_key_absent` + `.Detail_never_carries_value(G1)` (AC-2) |
| S-3 | `Selection`'a üç kimlikten birini geri koymak ya da `selection` nesnesini tümden silmek | `RepVisitProvenanceApiTests.Detail_selection_keeps_exactly_mode_decided_at_decided_by` + `.Detail_never_carries_value(G2/G3/G4)` (AC-3) |
| S-4 | `Content.StrategyTemplateId`'yi geri koymak | `RepVisitProvenanceApiTests.Detail_content_ref_has_exactly_nine_fields` + `.Detail_never_carries_value(G5)` (AC-4) |
| S-5 | Kapıyı aşırı uygulayıp içerik yolculuğu / aşama alanlarını da silmek | `RepVisitProvenanceApiTests.Detail_keeps_content_journey_and_stage_fields` (AC-4 farklı-çift) |
| S-6 | `PlanningSessionDto`'ya `SegmentId` / `CampaignId`'yi geri koymak ya da `Provenance`'ı yanıta açmak | `RepVisitProvenanceApiTests.Session_never_carries_key(key)` (3 durum) + `.Session_never_carries_value(slot)` (G6…G10, 5 durum) (AC-5) |
| S-7 | Ertelenen kopya için ayrı bir okuma yolu / eşleyici yazıp kimliği döndürmek | `RepVisitProvenanceApiTests.Postponed_copy_list_never_carries(key|slot)` + `.Postponed_copy_detail_never_carries(key|slot)` (AC-6; her uç × anahtar ve uç × değer ayrı durum) |
| S-8 | Gizlemeyi saklamada yapmak (okuma öncesi alanı silmek ya da `null` yazmak, sınıf eşlemesinden çıkarmak) | `RepVisitProvenanceApiTests.Stored_plan_keeps_G1_to_G5_after_list_read`, `.After_detail_read`, `.Stored_session_keeps_G6_to_G10_after_read` (AC-7) |
| S-9 | Erteleme kopyasından `CampaignId` / `Content` / `Selection` taşımasını kaldırmak | `RepVisitProvenanceApiTests.Postponed_copy_stores_the_original_provenance` (AC-7) |
| S-10 | İstek modelinden anahtarları silip eski istemciyi 400'e düşürmek ya da istek değerini saklamaya başlamak | `RepVisitProvenanceHandlerTests.Create_with_three_keys_is_201_and_stores_derived`, `.Update_with_three_keys_is_200_and_stores_derived`, `.Session_put_with_three_keys_keeps_stored_selection` (AC-8) |
| S-11 | Süzgeci handler'da bırakmak (yalnız uçtan silmek) ya da yeniden eklemek | `RepVisitProvenanceApiTests.Campaign_query_parameter_does_not_narrow(G1)`, `.(random)`, `.(absent)` (AC-9; üç durum aynı satırlar) |
| S-12 | Parametreyi 400 yapmak ya da sorgu kaydında tutmak | `RepVisitProvenanceApiTests.Campaign_query_parameter_is_200` + `RepVisitProvenanceGateTests.List_query_and_action_have_no_campaign_parameter` (AC-9) |
| S-13 | Sözleşmede `campaignId`'yi bırakmak | `RepVisitProvenanceApiTests.Contract_supported_filters_are_exactly_nine` (AC-10) |
| S-14 | Kök DTO'lardan birine `Guid? CampaignId` (ya da `SegmentId`, `StrategyTemplateId`, `PlaySegmentId`) eklemek | `RepVisitProvenanceGateTests.Rep_facing_dtos_carry_no_provenance_ids` (AC-11) |
| S-15 | İç içe bir DTO'ya (`PlanningWeekDto`, `PlannedVisitContentItemDto`) aynı adı eklemek ya da gezintiyi kök dışına çıkmayacak biçimde bozmak | `RepVisitProvenanceGateTests.Rep_facing_dtos_carry_no_provenance_ids` + `.Walk_reaches_nested_dtos` (AC-11) |
| S-16 | Şekil testini güncellemeden ya da ek bir alan silerek birleştirmek | `VisitPlanningTests.The_mobile_planned_visit_contract_only_gains_trailing_fields` (AC-12) |
| S-17 | Ayrıntı ya da oturum okumasında kiracı süzgecini veya `MayAccess` dalını kaldırmak | `RepVisitProvenanceApiTests.Foreign_tenant_detail_is_404_owner_is_200`, `.Foreign_tenant_session_is_404_owner_is_200`, `.Foreign_tenant_plan_not_listed`, `.Other_rep_detail_and_session_are_404` (AC-13) |
| S-18 | Dokunulan uçlardan birinin `[HasPermission]`'ını değiştirmek ya da kaldırmak | `RepVisitProvenanceGateTests.Touched_endpoints_keep_their_permission(endpoint)` (4 durum) + `RepVisitProvenanceApiTests.Without_key_is_403(endpoint)`, `.Without_token_is_401(endpoint)` (AC-14) |
| S-19 | Kiracı bağlamı yokken depoyu okumak ya da 200 dönmek | `RepVisitProvenanceHandlerTests.No_tenant_list_is_400_and_reads_nothing`, `.No_tenant_detail_…`, `.No_tenant_session_…` (AC-15) |
| S-20 | Web yankısını bırakmak ya da `PlannedVisitDetailApiModel.CampaignId`'yi geri koymak | `RepVisitProvenanceWebTests.Session_put_payload_sends_no_provenance_keys` + `.Planned_visit_api_model_has_no_campaign` + `.Planning_details_keeps_tenant_layout` (AC-16) |
| S-21 | Bir resx'e ya da görünüme satır eklemek | Fark denetimi (CT-E2 kapısı): `git diff --name-only origin/main...HEAD -- frontend/Diten.Web` çıktısı tam üç yol; `'*.resx'` ve `frontend/Diten.Web/Views` için boş (AC-17) |
| S-22 | Bir yazma komutuna dokunup defter satırı eklemek / silmek | `AuditTrailStandardTests` (CRM `Debt` sabiti + "liste yalnız küçülür") + fark denetimi: `git diff origin/main...HEAD -- tests/architecture/audit-ledger` boş (AC-18) |
| S-23 | FU09'un özellik kümesi testinde `campaignId`'yi bırakmak ya da `workStatus`'u düşürmek | `PlannedVisitFu09ListWorkStatusTests.Row_json_properties_are_today_plus_two` (FU09'dan, FU10'da güncellenmiş beklenti) (AC-19) |

### 17.2 Diğer testler

- Gerçek host testleri tek koleksiyonda, paralelsiz (`AccountLookupApiCollection` emsali: `Program.cs` ayarlarını süreç
  değişkenlerinden okur).
- Mevcut testler yeşil kalır; özellikle `PlannedVisitRuntimeTests`, `VisitPlanningPhase2Tests`, `VisitPlanningFix2Tests`,
  `VisitPlanningTests`, `VisitWorkspaceW1Tests`, `PlannedVisitRbacTests`, Web `VisitPlanningPhase2WebTests`.
- Build 0 hata; `verify_datatable_page.py` gerekmez (liste ekranı dosyası değişmez).

## 18. Ready-for-dev Checklist

- [x] Golden Reference okundu: ekran yok (`golden_reference: none`); backend düzeni mevcut klasörlerde korunur (§10).
- [x] Frontmatter zorunlu alanları dolu; `status: draft`, `runtime_code_allowed: false`, `decision_ids` K-FU10-1…8.
- [x] Layout & Shell Contract: görünüm değişmez; `_LayoutTenantShell` AC-16'da ölçülür.
- [x] Validation Rules, Failure Path, Authorization, Gateway kararı yazılı.
- [x] Audited Events: yazma komutu yok, defter değişmez (§21, AC-18).
- [x] Sayfa yardım metni (UXH-001): yeni sayfa yok → gerekmez; tur yok.
- [x] **K-FU10-1 (kapalı — Beste, 2026-12-08):** sunucu herkes için çıkarır; saklama, türetme, denetim, erteleme kopyası
  değişmez — §1, §3.3, AC-7, AC-8.
- [x] **K-FU10-2 (kapalı):** üç kimlik, beş yanıt yeri + oturum — §3.1, §4.1, AC-1…AC-6.
- [x] **K-FU10-3 (kapalı):** `?campaignId=` kalkar; yok sayılır (§4.2) — AC-9, AC-10.
- [x] **K-FU10-4 (kapalı):** anahtar JSON'dan çıkar; "anahtar da değer de geçmez" testi; mobil not + Cihan sorusu — AC-1…AC-6, Mobil notu.
- [x] **K-FU10-5 (kapalı):** içerik yolculuğu / aşama alanları kapsam dışı — AC-4 farklı-çifti.
- [x] **K-FU10-6 (kapalı):** `crm.territory.read` yedeği bu paket dışı (MOD-0165-FU-RBAC) — §2.
- [x] **K-FU10-7 (kapalı):** sahip Beste; birleşme FU08 → MOD-0162-FU06 → FU09 → FU10 — aşağıdaki tablo.
- [x] **K-FU10-8 (kapalı — Beste, 2026-12-08):** `POST api/crm/visit-content/preview` yanıtının üst düzey
  `StrategyTemplateId`'si (`VisitContentSequenceModels.cs:70`) FU10 kapsamı dışında kalır. Ölçüm: uç
  `crm.visit-content.preview` ister (`VisitContentController.cs:33-34`); anahtar AuthService tohumunda yok; Web vekili var
  (`CrmVisitContentController.cs`) ama hiçbir Web JS'i çağırmıyor. Rol belgesinin "temsilciye verilmeyecek anahtarlar"
  tablosuna `crm.visit-content.preview` satırı eklendi (PR #508); anahtar temsilciye verilecekse alan önce çıkarılır (§20).
- [ ] Mobil teyit (Cihan) — "Mobil notu" bölümündeki soru; kod engeli değil, birleşme öncesi istenir.
- [ ] CT-APR-02 bağımsız inceleme (UYGUN ya da açık engel yok) + CT-APR-01 onay satırı.
- [ ] `status: ready-for-dev` + `runtime_code_allowed: true` sahip kararı.

**Birleşme sırası ve yeniden temellendirme notu (K-FU10-7):**

| Konu | Not |
|---|---|
| Sıra | FU08 → MOD-0162-FU06 → MOD-0155-FU09 → MOD-0155-FU10. FU08 ve MOD-0162-FU06, FU10'un dosyalarına dokunmaz (dal ölçümü: FU06 dalı yalnız belge; FU08 paketi bu dosyaları anmıyor). |
| `PlannedVisitModels.cs` | FU09 `PlannedVisitListItemDto`'nun SONUNA `WorkStatus` / `ReportDeadline` ekler; FU10 ortadaki `CampaignId` satırını siler — ayrı parçalar, metin birleşmesi temiz beklenir. FU10 dalı FU09'lu main'i alır, sonra siler. |
| `ListPlannedVisitsHandler.cs` | FU09 sayfa sonrasını (toplu okuma, türetme) değiştirir; FU10 yalnız kampanya süzgeci bloğunu siler. |
| `PlannedVisitMapper.cs` | FU09 eşleyiciye alan eklerse FU10 yalnız `p.CampaignId` argümanını siler; konumlu kurucu sırası derleyiciyle doğrulanır. |
| Testler | FU09'un `Row_json_properties_are_today_plus_two` testi `campaignId`'yi bugünkü küme içinde bekler (FU09 AC-16); FU10 o beklentiden `campaignId`'yi çıkarır (AC-19). `The_mobile_planned_visit_contract_only_gains_trailing_fields` FU09'un liste satırına alan eklemesiyle de değişir; FU10 o günkü hâli üzerine yalnız kendi silmelerini işler (AC-12). |
| Denetim defteri | FU08 / FU06 / FU09 defterden satır siler; FU10 deftere dokunmaz — sıra bozulsa da defter çakışması doğmaz. |

## 19. Implementation Notes / Decisions

- **Kilitli sahip kararları (Beste, 2026-12-08; bu dalda eklenen karar kaydı `docs/records/decisions/2026-12/mod0155-fu10-owner-decisions-01.md`):**

  | Kimlik | Karar (özet) | Pakette |
  |---|---|---|
  | K-FU10-1 | sunucu herkes için çıkarır; saklama / türetme / denetim / erteleme kopyası aynen | §1, §3.3, AC-7, AC-8 |
  | K-FU10-2 | üç kimlik: liste, ayrıntı üst düzey, `Selection`, `Content.StrategyTemplateId`, `PlanningSessionDto` | §3.1, §4.1, AC-1…AC-6 |
  | K-FU10-3 | `?campaignId=` kalkar | §3.2, §4.2, AC-9, AC-10 |
  | K-FU10-4 | anahtar JSON'dan çıkar; anahtar-ve-değer testi; mobil not + Cihan sorusu | §4.1, AC-1…AC-6, Mobil notu |
  | K-FU10-5 | içerik yolculuğu ve aşama alanları kapsam dışı | §2, AC-4 |
  | K-FU10-6 | `crm.territory.read` yedeği MOD-0165-FU-RBAC takibi | §2, §20 |
  | K-FU10-7 | sahip Beste; birleşme FU09'dan sonra | §5, §18 |
  | K-FU10-8 | `visit-content/preview` `StrategyTemplateId`'si kapsam dışı; `crm.visit-content.preview` temsilciye verilmez (PR #508); takip | §2, §18, §20 |

- **Paketin doldurduğu boşluklar (paket yorumu, sahip kararı değil — inceleme bunları denetlemeli):**
  - `?campaignId=` için yok sayma (400 değil) — §4.2 gerekçesi; sahip "önerin gibi" dedi, öneri bu yöndeydi.
  - Web yankısının **silinmesi** (zararsız olduğu belgelenip bırakılması yerine) — §11 gerekçesi.
  - `PlannedVisitSupportedFilters` sınıf yorumunun düzeltilmesi — yorum bugün de davranışla çelişiyor.
  - Oturumun `Provenance` bloğu bugün yanıtta yok; yine de G8…G10 tohumlanır ki gelecekte açılması kırmızı olsun.
  - Mimari kapının ad deseni çoğulu da kapsar (`…Ids`) ve kök türleri adla sabitler; gezinti iç içe türleri bulur.
- **Araştırmadan sapmalar (yeniden ölçüm):** `MergeSelection` yöntemi `PlanningSessionCommandHandlers.cs:332`'de başlar
  (araştırma `:337` — o satır yöntemin içinde mevcut değerleri geçiren satır); oturum oluşturmanın istek değerini yok
  saydığı yorum ve çağrı `PlanningSessionCommandHandlers.cs:106-109` (araştırma `:109` — çağrının son satırı). Öteki
  atıflar aynı.
- **Ölçülen ek bulgular:**
  - `GET api/crm/planned-visits/contract` `supportedFilters` listesinde `campaignId`'yi yayımlıyor
    (`PlannedVisitContract.cs:52`) — araştırmada yok; FU10 kapsamına alındı (R-9, AC-10).
  - Mevcut şekil testi `The_mobile_planned_visit_contract_only_gains_trailing_fields` (`VisitPlanningTests.cs:313-339`)
    `StrategyTemplateId`'yi ve ayrıntının 53 parametresini sabitliyor — FU10 bilerek kırar ve günceller (AC-12). Aynı test
    FU09'un liste satırı eklemesinde de kırılır; FU09 paketi bunu anmıyor (FU09'a bilgi).
  - Sözleşmenin sınırlama metni (`GetPlannedVisitContractHandler.cs:42`) "SegmentId/StrategyTemplateId are snapshot
    provenance only" diyor — geliştirici metni, kimlik değeri taşımaz; değişmez (§20).
  - Ziyaret Planlama Web formu ve Planlı Ziyaret formu bu anahtarları göndermiyor; yalnız oturum ayrıntısının hedef
    kaydetmesi geri gönderiyordu (`frontend/Diten.Web/wwwroot/assets/js/CRM/VisitPlanning/details.js:1624-1625`).
- **Plan hizalaması:** `docs/roadmap/plans/**` altında MOD-0155 için plan satırı yok (FU09'un 2026-12-07 araması; FU10
  için tekrarlandı, değişmedi) → dilim tablosunda `plan kimliği yok` / `plan satırı yok`.

## 20. Follow-up Items

- K-FU10-8: `POST api/crm/visit-content/preview` yanıtındaki `StrategyTemplateId` — `crm.visit-content.preview` anahtarı
  temsilciye (ya da temsilcinin taşıdığı bir role) verilmeden ÖNCE bu alan yanıttan çıkarılır; o iş ayrı küçük FU olarak
  açılır. Bugün anahtar rol belgesinde "temsilciye verilmeyecek" satırında (PR #508).
- MOD-0165-FU-RBAC: kampanya okuma uçlarının `crm.territory.read` yedeğinden `crm.campaign.read`'e geçmesi (K-FU10-6).
- Yönetici köken görünümü gerekirse ayrı uç, `crm.campaign.read` ile (K-FU10-1).
- İstek modellerinden (planlı ziyaret, oturum) üç anahtarın kaldırılması — eski istemciler bıraktıktan sonra; ayrı küçük iş.
- Gözlem (karar değil): `source = campaign`, `contentSource = strategy`, `contentItems[].source = play` sözlük değerleri ve
  sözleşme sınırlama metnindeki kimlik adları; segment rozeti adları. Sahip isterse ayrı değerlendirme.

## 21. Audited Events (Denetlenen Olaylar)

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`
tablosunda `crm-merkezi-iletim | b | işaret | ICentralAuditDeclaration` kabul edilmiş (`Diten.CrmService.md:18`). Engel yok.

**Yeni yazma komutu YOK; davranışı değişen yazma komutu YOK.** FU10'un dokunduğu her şey okumadır (üç sorgu yanıtı, bir
sorgu parametresi, bir sözleşme listesi). Web'in oturum güncellemesi gövdesi küçülür, ama
`UpdatePlanningSessionSelectionCommand` ve handler'ı değişmez ve sunucu bu üç değeri bugün de yok sayar.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| — (yeni komut yok) | — | — | — | — | — |
| `UpdatePlanningSessionSelectionCommand` (mevcut, dokunulmaz; yalnız Web gövdesi küçülür) | değişmez | PlanningSession | değişmez (defterde borç satırı `Diten.CrmService.md:207`, aynen) | değişmez | — |

**Defter ve test etkisi.** Defterde satır değişmez (eklenen, silinen yok); `AuditTrailStandardTests.cs:65` CRM `Debt`
FU10'dan etkilenmez (birleşme günündeki değer — FU08 / FU06 / FU09 düşürdükten sonraki değer — aynen); `Exceptions: 0`
aynen; yeni iz ve istisna satırı yok (AC-18). Denetim kayıtlarının içeriği de değişmez: köken kimlikleri zaten merkezi
kayda yazılmıyor ve FU10 kayda alan eklemez.

## Mobil notu (mobil ekip — Cihan)

> CRM'den mobil ekibe; FU10 main'e girdiğinde geçerli olur (FU09'dan sonra). O güne kadar bugünkü yanıt sürer.

1. **Kalkan anahtarlar.** Aşağıdaki anahtarlar yanıttan **tamamen** çıkar (değer `null` olarak değil, anahtar olarak yok):
   - `GET api/crm/planned-visits` → `items[].campaignId`
   - `GET api/crm/planned-visits/{id}` → `campaignId`, `selection.segmentId`, `selection.campaignId`,
     `selection.strategyTemplateId`, `content.strategyTemplateId`
   - `GET api/crm/visit-plan/sessions/{id}` → `segmentId`, `campaignId`
   `selection` ve `content` nesneleri kalır; öteki alanları (`selectionMode`, `decidedAt`, `decidedBy`; `journeyId`,
   `stageId`, `stageIndex`, `stageCode`, `contentSource`, `isOverridden`, `journeyDisplayName`, `stageDisplayName`,
   `resolvedAt`) aynen gelir. İçerik yolculuğu ve aşama alanları değişmez.
2. **Android / iOS DTO'ları.** Bu alanlar DTO'larınızda **nullable ve varsayılanlı** olmalı (ör. Kotlin
   `val campaignId: String? = null`); kotlinx.serialization kullanıyorsanız varsayılan değer şarttır, aksi hâlde anahtar
   yokken ayrıştırma hata verir. En temizi alanları DTO'dan silmek: 2026-10-08 raporunuza göre yalnız ayrıştırılıyor,
   gösterilmiyor ve gönderilmiyor (`ANDROID-REPORT-2026-10-08.md:86`).
3. **Liste süzgeci.** `?campaignId=` artık süzmez; gönderilirse yok sayılır (400 değil). `GET api/crm/planned-visits/contract`
   `supportedFilters` listesinde artık `campaignId` yok.
4. **İstekler.** Oluşturma / güncelleme ve oturum isteklerinde bu üç anahtarı göndermeyin; gönderilirse bugünkü gibi yok
   sayılır (hata yok).
5. **Sizden istenen teyit (K-FU10-4):** (a) Android'in bugünkü sürümünde bu üç alan nullable ve varsayılanlı mı, yoksa
   anahtar yokken ayrıştırma hatası mı verir? (b) iOS'ta aynı soru. (c) Uygulamalardan biri `?campaignId=` gönderiyor mu?
   Cevap "hata verir" ise FU10 birleşmeden önce mobil sürüm yayımlanmalıdır; sıralamayı birlikte belirleriz.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | CRM sunucu kapısı — üç okuma ucundan köken kimlikleri, liste süzgeci, sözleşme süzgeç listesi, mimari kapı testi, şekil testi, kiracı / yetki / fail-closed sabitleme, saklama farklı-çifti, FU09 testi güncellemesi (AC-1…AC-15, AC-18, AC-19; S-1…S-19, S-22, S-23) — çekirdek | Module Summary, FU01'in geçersiz kılınan maddeleri, Yanıt DTO'ları, Liste süzgeci ve sözleşme, Kaldırılan yanıt alanları — kapalı tablo, Liste süzgeci kararı, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events (Denetlenen Olaylar), Mobil notu (mobil ekip — Cihan) | CT-E2 + mobil ekip teyidi (K-FU10-4) | plan kimliği yok | plan satırı yok |
| DL-2 | Web yankısı — DL-1'den bağımsız; oturum güncellemesi gövdesinden üç anahtar, Web API modelinden `CampaignId`, kiracı kabuğu ve metin farkı denetimi (AC-16, AC-17; S-20, S-21) | Frontend File Contract, Layout & Shell Contract, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |

## Handoff

- **Sıradaki adım:** CT-APR-02 bağımsız inceleme (yazandan ayrı oturum) → CT-APR-01 onay satırı → `ready-for-dev` sahip
  kararı.
- **Beste'ye:** açık sahip kararı yok (K-FU10-1…K-FU10-8 2026-12-08'de kapandı). §19'daki "paketin doldurduğu
  boşluklar" bağımsız incelemede denetlenir; inceleme itiraz ederse bulgu olarak sahip kararına gelir.
- **Mobil ekibe:** "Mobil notu" bölümü ve 5. maddedeki teyit sorusu.
- **FU09 sahibine (bilgi):** `The_mobile_planned_visit_contract_only_gains_trailing_fields` FU09'un liste eklemesinde de
  kırılır (§19).
- **Birleşme sırası:** FU08 → MOD-0162-FU06 → FU09 → FU10 (K-FU10-7; §18).
- Bu paket kod, commit, push ya da dağıtım izni değildir.
