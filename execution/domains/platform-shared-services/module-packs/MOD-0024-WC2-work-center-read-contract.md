---
id: MOD-0024-WC2
name: Work Center read contract
parent: MOD-0024
parent_name: Task & Checklist Engine
governance_identity: MOD-0024 (Work Center / Görev Merkezi çalışma alanı; Blueprint 8.7 CAND-CAP-0006'yı MOD-0024'e kattı)
siblings: MOD-0024-WC1 (Unified Work-Item Provider Contract & Projection) · MOD-0024-WC1B (Frontend Wiring & Tenant Module Manifest)
charter: DCP-004
domain: platform-shared-services
service: Diten.Platform
shell: none
golden_reference: none
entity_base: BaseEntity (yeni entity yok; okunan kayıtlar TaskItem, ApprovalTask, Meeting, MeetingAttendee — TenantScopedEntity)
form_field_count: 0
status: draft
risk: "HIGH — okuma uçlarının yetki kuralı değişir: yeni tekil okuma ucunda izin anahtarı gövdede, kaynağa göre karar verilir (LoginOnlyEndpointGuardTests'e adlı istisna); başka kişilerin pozisyon bilgisi projeksiyona girer. CT-APR-01: izin + güvenlik + kiracı = yüksek risk."
owner: platform-team
reviewer: Work Center sahibi (aynı zamanda Auth sahibi) — inceleme; onay paketi yazmamış ve onaylayıcı listesinde `high: evet` olan biri (TBD)
branch: feature/pss/mod0024-wc2-work-center-read-contract
started: 2026-12-21
target: TBD
measured_at: origin/main 25dc6b7e5 (2026-12-21)
---

# MOD-0024-WC2 — Work Center okuma sözleşmesi

> **Taslak (draft).** Bu paket kod izni vermez. Hiçbir `.cs`, `.js`, `.cshtml`, `.resx` dosyası bu taslakla
> değişmez. Kod için: Açık kararlar bölümündeki ENGEL satırları kapanır, bağımsız inceleme (CT-APR-02) yapılır,
> onay satırı (CT-APR-01, yüksek risk) yazılır ve durum `ready-for-dev` olur.
>
> **Ne getirir:** Work Center'ın bugün tarayıcıda hesapladığı sekme ve segmenti sunucuya taşır; "benim işlerim"
> listesine süzgeç ve imleçli sayfalama, sekme / durum / SLA özet sayıları, onay ve toplantı kalemleri için tekil
> okuma, kişilerin yanına pozisyon (rol) bilgisi ve `updatedAt` ekler. Hepsi **salt okumadır**; yeni yazma komutu
> yoktur. Ekran bugünkü gibi çalışmaya devam eder (mevcut uçların şekli değişmez, yalnız alan eklenir).
>
> **Neden şimdi:** Ekranla ileride gelecek tüketicilerin (ayrı paketlerle açılacak dış bağlayıcı katmanı dahil)
> aynı soruya aynı cevabı alması için sekme kuralı tek yerde, sunucuda olmalı. Bu paket o tüketicilerin hiçbirini
> kurmaz; yalnız ortak okuma sözleşmesini kurar ve test eder. Gerçek veri sistem dışına çıkmaz.
>
> **Girdi notu:** Depo dışında tutulan bir iç ön değerlendirme girdi olarak kullanıldı (kural olarak değil); metni,
> adları ve dış belgeler depoya alınmadı. Her iddia `origin/main` 25dc6b7e5 üzerinde kodla yeniden ölçüldü;
> ön değerlendirmeden farklı çıkan ölçümler §19.3'te.

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `py -3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0024-WC2 --name "Work Center read contract"` | çıkış 0, `OK  MOD-0024-WC2: proven against Blueprint/registry.` | 25dc6b7e5, 2026-12-21 |
| `py -3 .antigravity/scripts/verify_module_id.py . --discover "Work Center read"` | özet: blueprint 0 · sor 0 · registry 0 · paket 0 · **gateway 1** · görev 0 · BİLGİ 1 | 25dc6b7e5, 2026-12-21 |
| Gateway bulgusu (`'work' → servis port(lar)ı 5057`) | **Çakışma değil.** 5057 Platform'dur (`AGENTS.md` §3); `/api/v1/work-items/{everything}` ve `/api/v1/work/calendar` bu modülün kendi rotalarıdır (`gateway/Diten.ApiGateway/ocelot.json:2055-2063`) | ocelot.json okuması |
| BİLGİ (`CAND-CAP-0006` eski takma ad) | Çakışma değil; Blueprint 8.7 onu MOD-0024'e kattı (kayıt satırı `CAND-CAP-0006`) | `execution/registries/module-id-registry.md` |
| Mükerrer | Sunucu tarafı sekme / sayfalama / özet / sağlayıcılar arası tekil okuma için açık paket, görev ya da kod yok | `git grep`, 2026-12-21 |
| **Ad çakışması (ENGEL adayı, OQ-0)** | DCP-004 §8'de **"WC-2" başka bir dilimin adıdır**: çalışma zamanı / takvim dikişi (SLA). Kodda da öyle geçer: `IWorkingTimeCalculator.cs:4`, `DependencyInjection.cs:514`, `TaskWorkItemProvider.cs:252`. Bu paketin kimliği `MOD-0024-WC2` olarak verildi; okuyucu "WC-2"yi SLA dikişiyle karıştırabilir. Alternatifler ölçüldü: `--check-id MOD-0024-FU01` ve `--check-id MOD-0024-WC6` ikisi de çıkış 0 | `execution/portfolio/delivery-capability-packs/DCP-004-work-aggregation-task-center.md` §8 |

**Ev kararı.** Work Center (Görev Merkezi) MOD-0024'ün çalışma alanıdır ve ayrı SoR değildir (Blueprint 8.7). Bu iş
WC1'in projeksiyonunu ve WC1B'nin ekran bağlantısını **tüketir**, yeni kayıt sahibi olmaz. Ayrı alt paket, çünkü yeni
uçlar, yeni bir yetki kararı (kaynağa göre tekil okuma) ve ekranla paylaşılan bir sınıflandırma kuralı getirir; WC1 ve
WC1B yeniden açılmaz. Dış bağlayıcı (MCP) sunucusu, yetkilendirme sunucusu ve görev oluşturma ekleri bu paketin
kapsamı **değildir** (§2).

## 1. Module Summary

**Amaç.** Work Center'ın okuma tarafını ekrandan bağımsız, test edilebilir bir sunucu sözleşmesine çevirmek.

**Hedef kullanıcı.** Her kiracı kullanıcısı (Work Center bugün her kiracı kullanıcısının yüzeyidir — DCP-004
"Decision amendment 2026-09-15"); ilk tüketici Work Center ekranıdır (isteğe bağlı geçiş, §20), sonraki tüketiciler
ayrı paketlerle gelir.

**Bugün (ölçüldü, 25dc6b7e5):**

| Konu | Bugünkü durum | Kanıt |
|---|---|---|
| Liste | `GET api/v1/work-items/mine?scope=` bütün panoyu tek seferde döner; süzgeç ve sayfalama yok | `WorkItemsController.cs:91-103`, `GetMyWorkItemsQuery.cs:12-18` |
| Sıralama | yalnız `DueAt` artan (boş en sonda); eşitlikte sabit sıra yok | `GetMyWorkItemsHandler.cs:154-156` |
| Sekme | tarayıcıda `tabFor` ile hesaplanır; sıra kuralı BL-016 | `mock-data.js:231-246`, mapper `mock-data.js:503` |
| Segment | tarayıcıda `segmentFor`; yalnız `islerim` sekmesinde | `mock-data.js:247-251`, `app.js:105` |
| Sekme rozeti | `inbox` ve `islerim`de ertelenmiş (snooze) kalem sayılmaz | `app.js:128`, `app.js:739`, `app.js:760-762` |
| SLA riski çipi | `slaState` `overdue` ya da `due-soon` | `app.js:353` |
| Özet sayılar | sunucuda yok; ekran sayar | — |
| Tekil okuma | `GET api/v1/work-items/{itemId}` yalnız görevler; başka her kimlik 404; `[HasPermission(platform.tasks.read)]` | `WorkItemsController.cs:118-147`, `GetTaskWorkItemByIdHandler.cs:53-79` |
| Kişi | `WorkItemPersonDto { id, displayName?, isCurrentUser }` — ad var, pozisyon yok | `WorkAggregationModels.cs:234-238` |
| Etkinlik aktörü | `Actor` bir ad dizgesi | `WorkAggregationModels.cs:1008` |
| Son değişiklik | projeksiyonda `updatedAt` yok; entity'de `UpdatedAt` var | `WorkAggregationModels.cs:369-391`, `services/Diten.Platform.Common/src/Diten.Platform.Common/Persistence/BaseEntity.cs:5-13` |
| Sağlayıcılar | 4: görevler, iş akışı onayları, toplantı davetleri, uzak modüller (HTTP köprüsü) | `TaskWorkItemProvider.cs:24`, `WorkflowApprovalWorkItemProvider.cs:19`, `MeetingWorkItemProvider.cs:24`, `HttpWorkItemProvider.cs:34` |

**Kapasite özeti.** 3 yeni okuma ucu (sayfalı liste, özet, kaynağa göre tekil okuma), mevcut iki ucun yanıtına
eklemeli alanlar, 1 saf sınıflandırıcı, 1 ortak pano toplayıcı (bugünkü sağlayıcı döngüsü tek yere çekilir), 1
pozisyon zenginleştirici. Yeni entity, yeni koleksiyon, yeni indeks, yeni izin anahtarı, yeni yazma komutu yok.

## 2. Ownership and Boundaries

**Kapsam içi:**
1. Sekme ve segmentin sunucuda hesaplanması (ekranla aynı kural, aynı kodlar) ve her kaleme `tab` / `segment` alanı.
2. "Benim işlerim" için süzgeç + sayfalama: `tab`, `status` (normalize durum), `segment`, `slaRiskOnly`, `dueBefore`,
   `pageSize` ≤ 25, opak `cursor`; mevcut `scope` korunur.
3. Özet ucu: sekme başına, normalize durum başına, SLA durumu başına sayılar (+ `islerim` segmentleri, ertelenmiş sayısı).
4. Tekil okumanın iş akışı onayı ve toplantı daveti kalemlerine genişlemesi; her kaynağın kendi okuma kuralı ve
   kiracılar arası 404 korunur.
5. Atanan / talep eden / etkinlik aktörü için ad yanında pozisyon (rol) alanı; kaleme `updatedAt`.
6. Yalnız kurgu veriyle testler; kiracı izolasyonu; yetki niteliklerinin korunması ya da gerekçeli değişmesi; her
   koruma için sabotaj kanıtı.

**Kapsam dışı (açıkça):**
- OAuth / yetkilendirme sunucusu, token, istemci kaydı, kapsam (scope) eşlemesi — ayrı paket (Auth sahibinin onayıyla).
- MCP sunucusu ve araç tanımları — ayrı paket.
- Her türlü yazma: görev oluşturma, not ekleme, önerilen durum, tekrar koruması, "kim üzerinden açıldı" işareti.
- `services/Diten.AuthService/**` — dokunulmaz.
- `gateway/Diten.ApiGateway/ocelot.json` değişikliği — gerekmiyor (§15); gerekirse yalnız integration-agent yapar.
- Takvim penceresi (`MaxDays = 42`, `WorkCalendarModels.cs:24`) — değişmez; daha geniş pencere isteği açık soru (OQ-7).
- Kişisel takvim ucu (`GET api/v1/work/calendar`, `WorkCalendarController.cs:34-35`) — değişmez.
- Uzak (HTTP köprüsü) sağlayıcılar için tekil okuma — bu pakette yok (§3.4); listede ve özette yer alırlar.
- Karar verilmiş / kapanmış onay kalemlerinin ve yanıtlanmış toplantı davetlerinin tekil okuması — panoda olmadıkları
  için bu pakette 404 döner.
- Sağlayıcı düzeyinde (veritabanı) sayfalama — sayfalama toplanmış pano üzerinde bellekte yapılır (§8); kaynak
  düzeyinde sayfalama takip işidir (§20).
- Deneme kiracısı ve kurgu veri tohumu — ayrı iş; bu paketin testleri kendi test fikstürlerini kullanır.
- Hiçbir gerçek veri sistem dışına çıkmaz; bu paket dışa açık bir uç açmaz (mevcut Gateway rotası dışında).

**Sahiplik ve onay çizgileri:**
- Platform servisi bizim ekibimizin alanıdır (paket sahibi: platform ekibi).
- Work Center / Task (MOD-0024) ve Meeting (MOD-0357) kodu Work Center sahibinin alanındadır: paket ve kod
  değişikliği Work Center sahibinin incelemesinden geçer. Bu paket yetki kararı değiştirdiği için Auth / güvenlik
  sayılır; Work Center sahibi aynı zamanda Auth sahibidir ve onun onayı olmadan birleştirme yapılmaz; kendi
  değişikliğimizi kendimiz birleştirmeyiz.
- Onay sağlayıcısı (iş akışı) ve toplantı sağlayıcısı dosyalarına dokunmadan önce Work Center sahibine sorulur
  (XMC-001; OQ-1, OQ-2).
- Paketi onaylayan, paketi yazmamış biridir (CT-APR-01 yüksek risk).
- `MOD-0024` (Tasks) ile `MOD-0023` (Approvals) sorumlulukları birleştirilmez (domain-config): bu paket onay kararı
  vermez, yalnız onay kalemini okur.

## 3. Owned Objects

### 3.1 Sekme ve segment sınıflandırıcısı

`WorkItemTabClassifier` (saf, durumsuz, `Features/WorkAggregation/Services/`): `TabFor(WorkItemProjectionDto)` ve
`SegmentFor(WorkItemProjectionDto)`. Kural §4.1 ve §4.2'deki tablodur; kodlar ekranın kodlarıyla **aynıdır**
(`app.js:88-90` `inbox · islerim · havuz · baslattiklarim · history`; `app.js:105` `aktif · bekleyen · planli`).
Sınıflandırıcı toplayıcının çıktısındaki **her** kaleme (uzak sağlayıcılarınki dahil) uygulanır; sağlayıcılar
`tab` / `segment` yazmaz.

### 3.2 Sayfalı liste ucu

- Sorgu: `GetMyWorkItemPageQuery(IsPlatformActor, GrantedPermissions, CorrelationId, Scope, Tab?, Status?, Segment?,
  SlaRiskOnly, DueBefore?, PageSize, Cursor?)` → `Response<WorkItemPageDto>`.
- Uç: `GET api/v1/work-items/mine/page` — `[LoginOnly]` (gerekçe: `mine` ile aynı; çağıran başka bir kişiyi adlandıramaz).
- DTO: `WorkItemPageDto(Items, NextCursor?, PageSize, UnavailableSources)`. `NextCursor` yoksa son sayfadır.
  `UnavailableSources` her sayfada döner (kısmi pano asla sessiz değildir — WC-D3).

### 3.3 Özet ucu

- Sorgu: `GetMyWorkItemSummaryQuery(IsPlatformActor, GrantedPermissions, CorrelationId, Scope)` → `Response<WorkItemSummaryDto>`.
- Uç: `GET api/v1/work-items/mine/summary` — `[LoginOnly]` (aynı gerekçe).
- DTO: `WorkItemSummaryDto(Tabs, Segments, NormalizedStatuses, SlaStates, Snoozed, UnavailableSources)`; sayım kuralı §4.4.

### 3.4 Tekil okuma ucu

- Sorgu: `GetWorkItemBySourceQuery(ProviderCode, ItemId, IsPlatformActor, GrantedPermissions, CorrelationId)` →
  `Response<WorkItemProjectionDto>`.
- Uç: `GET api/v1/work-items/sources/{providerCode}/{itemId:guid}`. Yöntemde `[HasPermission]` **yok** ve
  `[LoginOnly]` **değil**: gereken anahtar kaynağa göre değişir ve gövdede, talep sahibinin claim'lerinden
  `PermissionClaimEvaluator` ile değerlendirilir — `DispatchAction` ile aynı desen (`WorkItemsController.cs:149-175`).
  `LoginOnlyEndpointGuardTests` içinde adlı istisna olur (`LoginOnlyEndpointGuardTests.cs:68-70`).
- Neden `providerCode` yolda: kalem kimlikleri sağlayıcıya göre farklı varlıkların kimliğidir (görev → `TaskItem.Id`,
  onay → `ApprovalTask.Id` `WorkItemProjectionService.cs:150`, toplantı daveti → `Meeting.Id`
  `MeetingWorkItemProvider.cs:131`). Yazma ucu da sağlayıcıyı ayrıca ister (`WorkItemsController.cs:182-207`).
- Yeni dikiş: `IWorkItemByIdReader` (`Features/WorkAggregation/Providers/`, `IWorkItemActionDispatcher`'ın okuma
  kardeşi): `string ProviderCode`, `Task<WorkItemByIdReadResult> ReadAsync(Guid itemId, WorkItemActor actor, ct)`.
  Sonuç `Found(item)` ya da `NotFound` (yalnız bu iki değer; "yetkisiz" ayrı değer **değildir**, 404'e katlanır).
- Okuyucular ve kuralları (§4.6 tablosu): `tasks` (mevcut kural birebir), `workflow` ve `meetings` (pano ∧ modülün
  kendi kuralı — kesişim). Uzak sağlayıcılar için okuyucu yok → 501.
- Mevcut `GET api/v1/work-items/{itemId}` **değişmez** (yalnız görevler, `platform.tasks.read`); ekran onu kullanmaya
  devam eder.

### 3.5 Eklemeli alanlar

Mevcut DTO'lara, `JsonIgnore(WhenWritingNull)` ile ve şekli bozmadan eklenir:

| DTO | Yeni alan | Tip | Kaynak |
|---|---|---|---|
| `WorkItemProjectionDto` | `Tab` | `string?` | §3.1 sınıflandırıcı (toplayıcıda yazılır) |
| `WorkItemProjectionDto` | `Segment` | `string?` | §3.1; yalnız `tab = islerim` iken dolu |
| `WorkItemProjectionDto` | `UpdatedAt` | `DateTimeOffset?` | §4.5 |
| `WorkItemPersonDto` | `Position` | `WorkItemPositionDto?` | §4.5 |
| `WorkItemActivityEntryDto` | `ActorPosition` | `WorkItemPositionDto?` | §4.5 (yalnız görev etkinliği; aktör kimliği varsa) |
| yeni | `WorkItemPositionDto(PositionId, Label?)` | `string`, `WorkItemLabelDto?` (`display`) | birincil koltuk → pozisyon |

`DisplayName` ve `Actor` (ad) **kalır**: ekran adları göstermeye devam eder. Yalnız rol isteyen ileriki tüketiciler
adı kendi katmanlarında düşürür; bu paket adı kaldırmaz.

**İzin anahtarı:** yeni anahtar yok. Kullanılan mevcut anahtarlar: `platform.tasks.read` (`TaskModels.cs:13`),
`platform.meetings.read` ve `platform.meetings.read-all` (`MeetingModels.cs:13`, `MeetingModels.cs:25`),
`platform.workflow.instances.view` (yalnız OQ-1 seçeneğine göre).

## 4. Entity Fields

Yeni entity ve alan yok. Bu bölüm sözleşme alanlarını ve kurallarını tanımlar.

### 4.1 Sekme kuralı (karar tablosu)

Sıra kuraldır (BL-016): ilk tutan satır kazanır. Kaynak `mock-data.js:231-246`; birebir taşınır.

| Sıra | Koşul | Sekme |
|---|---|---|
| 1 | `normalizedStatus ∈ {Done, Cancelled}` ya da `taskLifecycle ∈ {Done, Cancelled}` | `history` |
| 2 | `viewerRelation == "initiator"` | `baslattiklarim` |
| 3 | `admissionState ∈ {pendingClaim, pendingOffer}` | `havuz` |
| 4 | `admissionState == "pendingAcceptance"` | `inbox` |
| 5 | `workIntent ∈ {approval, review, issue, exception, meetingInvite, inquiry}` ve `normalizedStatus == Pending` | `inbox` |
| 6 | diğer her şey | `islerim` |

Not: 1. satırın `taskLifecycle` kolu `isTerminal` tanımından gelir (`mock-data.js:648-649`); ekranın `history`
sekmesi sekme alanına değil `isTerminal`'a bakar (`app.js:742-743`). Sunucu ikisini tek kuralda birleştirir; eşitlik
testi (§17) iki kolu da ölçer.

### 4.2 Segment kuralı

Yalnız `tab == islerim` için hesaplanır (`app.js:105`); diğer sekmelerde `segment` boştur.

| Sıra | Koşul | Segment |
|---|---|---|
| 1 | `normalizedStatus == Waiting` | `bekleyen` |
| 2 | `taskLifecycle == Planned` | `planli` |
| 3 | diğer | `aktif` |

**Ölçülen fark (OQ-5).** Tarayıcı kuralının bir kolu daha var: `personal.plannedDate` dolu ve `executionState ==
notStarted` → `planli` (`mock-data.js:249`). Gerçek kalemde bu kol **hiç çalışmaz**: sunucunun kişisel kabı
(`WorkItemPersonalDto`, `WorkAggregationModels.cs:865-888`) `plannedDate` taşımaz; gerçek plan tarihi üst düzey
`plannedDate` alanında gelir (`mock-data.js:446-450`). Bu kol yalnız ekran fikstürlerinde çalışır. Varsayılan: sunucu
bugünkü gerçek davranışı taşır (2 satır). Üst düzey `plannedDate`'in de `planli` sayılıp sayılmayacağı karar ister.

### 4.3 Sıralama ve imleçli sayfalama

- **Toplam sıra (yalnız sayfalı uçta):** `DueAt` artan (boş en sonda) → `Source.ProviderCode` sıralı (ordinal) → `Id`
  sıralı (ordinal). Eşitlik kırıcı yeni; `mine` ucunun sırası **değişmez** (geriye uyum).
- **`pageSize`:** 1…25, varsayılan 25. Aralık dışı → 400.
- **İmleç:** opak, base64url; içinde sürüm, son kalemin sıra anahtarı (`dueAt|max`, `providerCode`, `id`) ve süzgeç
  + `scope` özeti vardır. Sunucu imleci yeniden çözer; süzgeç ya da `scope` değişmişse 400. İmleç imzalanmaz: yalnız
  çağıranın kendi listesindeki bir konumu taşır, yetki her istekte yeniden uygulanır; kurcalanmış imleç en çok
  çağıranın kendi listesinde atlama yapar (veri açmaz).
- **Anahtar kümeli (keyset) okuma:** sonraki sayfa = sıra anahtarı imleçtekinden büyük olan ilk `pageSize` kalem.
  Değişmeyen kalem iki sayfada iki kez görünmez ve atlanmaz; sayfalar arasında `dueAt`'i değişen kalem yer
  değiştirebilir (belgelenir, hata değildir).

### 4.4 Özet sayım kuralı

Sayılar **aynı** toplayıcı + sınıflandırıcı çıktısından hesaplanır (ikinci bir kural yazılmaz).

| Alan | Kural | Kaynak |
|---|---|---|
| `Tabs[tab]` | sekmedeki kalem sayısı; `inbox` ve `islerim`de ertelenmiş kalem sayılmaz (rozet kuralı) | `app.js:760-762` |
| `Snoozed` | `inbox` + `islerim`deki ertelenmiş kalem sayısı (rozetten düşenler) | `app.js:128`, `app.js:739` |
| `Segments[segment]` | yalnız `islerim`; ertelenmiş kalemler dahil (ekranın segment sayacı gibi süzgeçsiz taban) | `app.js:784` |
| `NormalizedStatuses[status]` | bütün kalemler (kapanmışlar dahil) | `WorkAggregationModels.cs:131-135` |
| `SlaStates[state]` | yalnız kapanmamış kalemler; dört değer `overdue · due-soon · on-track · no-sla` | `WorkAggregationModels.cs:156-159` |

"Ertelenmiş" = `personal.snoozedUntil` dolu. Sağlayıcı süresi geçmiş ertelemeyi zaten göndermez
(`TaskWorkItemProvider.cs:1481`), bu yüzden doluluk yeterlidir. Ekran "bugün"ü tarayıcının yerel tarihiyle karşılaştırır
(`app.js:739`); gün sınırındaki olası fark OQ-6'dadır.

Toplam tutarlılığı: `Σ Tabs + Snoozed` = panodaki kalem sayısı (ertelenmiş kalem yalnız `inbox`/`islerim`de olabilir).
Ekranın `inbox` rozetine eklediği `triggers` gerçek veride boştur (`app.js` gerçek yükleme yolu `state.triggers = []`)
ve özete girmez.

### 4.5 Pozisyon ve son değişiklik alanları

**Pozisyon (rol).** Kişinin **şu anki birincil koltuğu** → pozisyon. Kural tüketilir, kopyalanmaz:
`ITaskSeatDirectory.PrimarySeatsAsync` (`TaskSeatDirectory.cs:86`) + `IPositionRepository.GetByIdsAsync` — tek okuma
turu (kişi başına okuma yok). `Label` = pozisyonun adı, `display` etiketi (OQ-4). Koltuğu olmayan ya da çözülemeyen
kişide `Position` **yok** (null); etikete asla kimlik ya da kişi adı yazılmaz. Birden çok birincil koltukta
`PrimarySeatsAsync`'in kuralı (en erken başlangıç, eşitlikte kimlik) geçerlidir.

Kime uygulanır: `Assignee`, `Requester` (her sağlayıcı), görev etkinliğinde `ActorPosition` (yorumda
`AuthorUserId`, olayda `ActorUserId` — `TaskWorkItemProvider.cs:2448-2467`). Uzak sağlayıcı kişisinin kimliği
Platform kullanıcısı değilse pozisyon boş kalır.

**`updatedAt`.**

| Sağlayıcı | Değer |
|---|---|
| `tasks` | `TaskItem.UpdatedAt ?? TaskItem.CreatedAt` |
| `workflow` | `ApprovalTask.UpdatedAt ?? ApprovalTask.CreatedAt` |
| `meetings` | `max(Meeting.UpdatedAt ?? CreatedAt, MeetingAttendee.UpdatedAt ?? CreatedAt)` |
| uzak | sağlayıcı gönderirse o değer; göndermezse boş (sözleşme sürümü `1.0` kalır, alan isteğe bağlı) |

`UpdatedAt` alanı ortak `BaseEntity`'dedir (`services/Diten.Platform.Common/src/Diten.Platform.Common/Persistence/BaseEntity.cs:9`);
her yazma yolunun damgaladığı varsayılmaz, testle ölçülür (§17).

### 4.6 Tekil okuma kuralları

| `providerCode` | Kural | Anahtar | Yoksa |
|---|---|---|---|
| `tasks` | mevcut `GetTaskWorkItemByIdHandler` kuralı birebir: `ITaskReadAccessPolicy` + aynı projeksiyon (`GetTaskWorkItemByIdHandler.cs:53-76`) | `platform.tasks.read` (gövdede) | 404, mevcut görev 404'ü ile bayt bayt aynı |
| `workflow` | **pano ∧ modül:** kalem, çağıranın panosunda olurdu (aktif durum `WorkflowApprovalWorkItemProvider.cs:24-29` + aday kontrolü `WorkflowApprovalWorkItemProvider.cs:94`), tek kayıtlık sayfayla aynı projeksiyon | OQ-1 (varsayılan: anahtar yok — pano eşitliği; seçenek: `platform.workflow.instances.view`, `WorkflowDefinitionsController.cs:143-149`) | 404 |
| `meetings` | **pano ∧ modül:** çağıranın bu toplantıda yanıt bekleyen davet satırı var, toplantı `Scheduled` ve bugün ya da ileride (`MeetingWorkItemProvider.cs:61-80`) **ve** modülün kuralı `MeetingEligibility.CanView` (`MeetingQueryHandlers.cs:50-57`) | OQ-2 (varsayılan: `platform.meetings.read`, `MeetingsController.cs:54-56`) | 404 |
| bağlı ama okuyucusu yok (uzak) | okunmaz | — | 501 `PROVIDER_NOT_READABLE` |
| bağlı değil | okunmaz | — | 404 `PROVIDER_UNKNOWN` |

Her satırda: kalem yok, başka kiracıda (depo kiracı süzgeci satırı gizler) ve okunamaz — üçü de **aynı** 404'tür
(aynı ileti, durum, gerekçe kodu). Anahtar eksikliği de 404'e katlanır (403 değil): kalemin varlığı sızmaz.
Platform aktörü (`platform_admin`, `partner_admin`) anahtardan geçer (`WorkItemsController.cs:302-307`), ama kural
(aday / davet / okuma politikası) geçerliliğini korur.

## 5. Repo Scope

Kod izni verildiğinde (yalnız bu yollar):

- `services/Diten.Platform/src/Diten.Platform.Application/Features/WorkAggregation/`
  - `WorkAggregationModels.cs` (eklemeli alanlar, yeni DTO'lar, gerekçe kodları)
  - `Queries/GetMyWorkItemPageQuery.cs`, `Queries/GetMyWorkItemSummaryQuery.cs`, `Queries/GetWorkItemBySourceQuery.cs`
  - `Handlers/QueryHandlers/GetMyWorkItemPageHandler.cs`, `GetMyWorkItemSummaryHandler.cs`, `GetWorkItemBySourceHandler.cs`
  - `Handlers/QueryHandlers/GetMyWorkItemsHandler.cs` (sağlayıcı döngüsü ortak toplayıcıya taşınır; davranış aynı)
  - `Validators/GetMyWorkItemPageValidator.cs`
  - `Services/WorkItemTabClassifier.cs`, `Services/WorkItemBoardCollector.cs`, `Services/WorkItemPageCursor.cs`,
    `Services/WorkItemPositionEnricher.cs`
  - `Providers/IWorkItemByIdReader.cs`, `Providers/WorkflowApprovalWorkItemProvider.cs` (okuyucu + `updatedAt`; OQ-1 sonrası)
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Providers/TaskWorkItemProvider.cs`
  (`updatedAt`, etkinlik aktör kimliğinin zenginleştiriciye verilmesi) ve `Features/Tasks/Providers/TaskWorkItemByIdReader.cs`
  (mevcut görev tekil okumasını yeni dikişe bağlar; kural `GetTaskWorkItemByIdHandler`'dan tüketilir, kopyalanmaz).
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Providers/MeetingWorkItemProvider.cs`
  (okuyucu + `updatedAt`) — **XMC-001: Work Center sahibine sorulmadan dokunulmaz (OQ-2).**
- `services/Diten.Platform/src/Diten.Platform.Application/DependencyInjection.cs` (yeni servis ve okuyucu kayıtları).
- `services/Diten.Platform/src/Diten.Platform.API/Controllers/WorkItemsController.cs` (3 yeni eylem).
- `services/Diten.Platform/tests/Diten.Platform.Application.Tests/WorkAggregation/**` (yeni testler) ve
  `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Authorization/LoginOnlyEndpointGuardTests.cs`
  (adlı istisna satırı).
- Ortak eşitlik tablosu: `services/Diten.Platform/tests/Diten.Platform.Application.Tests/WorkAggregation/Fixtures/work-item-tab-cases.json`
  ve onu okuyan Web testi `frontend/Diten.Web/tests/wcn-server-tab-parity.test.js` (yalnız test; ekran kodu değişmez).
- Belge: DCP-004 sağlayıcı katılım notuna (`DCP-004-provider-onboarding-note.md` §7) isteğe bağlı iki alanın
  (`updatedAt`, kişi `position`) eklemeli satırı — OQ-9.

## 6. Protected Paths

- `.antigravity/**`
- `gateway/Diten.ApiGateway/**/ocelot.json` (integration-agent; bu paket gerektirmez)
- `services/Diten.AuthService/**`
- `frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/**` ve `frontend/Diten.Web/Views/WorkCenterNext/**` — bu pakette
  ekran kodu değişmez (geçiş takip işi, §20)
- `frontend/Diten.Web/Controllers/WorkCenterNextController.cs` — bu pakette yeni vekil (proxy) eklenmez
- `frontend/Diten.Web/Views/Shared/_Layout.cshtml`, `Controllers/Archive/**`, `Views/Archive/**`
- Başka domain servisleri: `services/Diten.CrmService/**`, `services/Diten.MdmService/**` ve diğerleri — uzak
  sağlayıcıların kendi projeksiyon uçları değişmez
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/**` — MOD-0023 komutları ve kuralları değişmez
- `services/Diten.Platform/src/Diten.Platform.Application/Features/WorkAggregation/Calendar/**` ve
  `WorkCalendarController.cs` — takvim değişmez
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskSeatDirectory.cs` ve
  `Features/OrganizationSeats/**` — tüketilir, değişmez

## 7. Dependencies

| Bağımlılık | Durum | Not |
|---|---|---|
| MOD-0024-WC1 projeksiyonu ve WC-D3 dayanıklılık döngüsü | main'de | `GetMyWorkItemsHandler.cs:84-152` toplayıcıya taşınır, davranış aynı |
| MOD-0024 görev okuma politikası (`ITaskReadAccessPolicy`) | main'de | tüketilir |
| MOD-0023 onay kalemi projeksiyonu (`WorkflowApprovalWorkItemProvider`) | main'de | okuyucu eklenir; OQ-1 |
| MOD-0357 toplantı daveti sağlayıcısı + `MeetingEligibility` | main'de | okuyucu eklenir; OQ-2, XMC-001 |
| MOD-0288 koltuk kuralı (`ITaskSeatDirectory.PrimarySeatsAsync`), `IPositionRepository` | main'de | tüketilir; OQ-3 |
| HTTP köprüsü (uzak sağlayıcılar) | main'de | yalnız liste/özet; tekil okuma yok |
| Ortak denetim (MOD-0021) | main'de | bu paket yazma komutu eklemez; okuma denetimi sınıfına girmez (§21) |
| Gateway catch-all `GET /api/v1/work-items/{everything}` | main'de | `ocelot.json:2055-2063` |

Önkoşul engeli yok; ENGEL olan yalnız karar satırlarıdır (OQ-0, OQ-1, OQ-2, OQ-3, OQ-10).

## 8. Runtime Constraints

- Servis: Platform (5057); dış erişim yalnız Gateway (5000) üzerinden (`AGENTS.md` §3). Yeni port yok.
- Rota biçimi `api/v1/work-items/...` (kebab-case, sürüm açık); yeni üst yol yok.
- Kiracı: her okuma depo katmanında kiracıya sınırlıdır (`TenantRepository<T>`, `WorkflowApprovalWorkItemProvider.cs:17-18`
  yorumu ve `:85`); kiracı token'dan gelir, istekten okunmaz. Kullanıcı kimliği `ICurrentUserContext`'ten gelir; yük
  (payload) ya da sorgu dizesi bir kullanıcı adlandıramaz.
- Silme yok; silinmiş (`IsDeleted`) kayıt sağlayıcı okumalarında zaten görünmez.
- **Maliyet:** sayfalı uç ve özet ucu her istekte bütün sağlayıcıları çağırır (bugünkü `mine` ile aynı maliyet);
  sayfalama yanıt boyutunu sınırlar, sağlayıcı maliyetini düşürmez. Sağlayıcılar hâlâ sırayla çalışır (BL-303).
  Kabul eşiği OQ-11.
- `GlobalEntity` yok; DTO'larda `TenantId` yok.
- Kullanıcıya görünen yeni metin yok: hata iletileri geliştirici iletisidir (mevcut desen), ekran gerekçe kodunu kendi
  yerelleştirmesiyle çevirir. Ekran ileride yeni gerekçe kodunu gösterirse kiracı modülü kuralı geçerlidir (7 dil).

## 9. Layout & Shell Contract

- `shell: none` — bu paket yalnız arka uçtur; Razor görünümü eklemez, değiştirmez.
- Work Center ekranı (`Views/WorkCenterNext/`, kiracı kabuğu `_LayoutTenantShell`) bu pakette değişmez; ekranın
  sunucu sekmesine geçişi ayrı onaylı adımdır (§20) ve o adım kendi Layout maddesini yazar.

## 10. Backend File Convention

Golden Reference klasör ve adlandırma kuralı (salt okuma olduğu için yalnız Queries / QueryHandlers / Validators kolu):

```text
Features/WorkAggregation/
├── Queries/
│   ├── GetMyWorkItemPageQuery.cs        (sealed record)
│   ├── GetMyWorkItemSummaryQuery.cs     (sealed record)
│   └── GetWorkItemBySourceQuery.cs      (sealed record)
├── Handlers/
│   └── QueryHandlers/
│       ├── GetMyWorkItemPageHandler.cs     (sealed class, Query soneki YOK)
│       ├── GetMyWorkItemSummaryHandler.cs
│       └── GetWorkItemBySourceHandler.cs
├── Validators/
│   └── GetMyWorkItemPageValidator.cs       (Query soneki YOK)
├── Services/   (mevcut klasör — saf servisler)
│   ├── WorkItemTabClassifier.cs
│   ├── WorkItemBoardCollector.cs
│   ├── WorkItemPageCursor.cs
│   └── WorkItemPositionEnricher.cs
├── Providers/
│   └── IWorkItemByIdReader.cs
└── WorkAggregationModels.cs   (TEK model dosyası; yeni DTO'lar buraya)
```

- `Commands/` ve `Handlers/CommandHandlers/` bu pakette **yok** (yazma yok).
- Toplayıcı: bugünkü döngü (sürüm el sıkışması, sağlayıcı başına bütçe, `UnavailableSources`) **taşınır**, yeniden
  yazılmaz; `mine`, `mine/page` ve `mine/summary` aynı toplayıcıyı kullanır — üç kopya olmaz.
- Handler içi sorumluluk sınırı (`handler-design`): handler toplayıcı → sınıflandırıcı → süzgeç/sayfa (ya da sayım)
  → zenginleştirici sırasını çağırır; kural kodu servislerdedir.
- Envelope: `Response<T>` (mevcut), uç `CreateActionResultInstance`.

## 11. Frontend File Contract

Bu pakette frontend dosyası **yok**. Tek istisna yalnız test: `frontend/Diten.Web/tests/wcn-server-tab-parity.test.js`
— ortak eşitlik tablosunu (`work-item-tab-cases.json`) ekranın kendi `tabFor` / `segmentFor` işlevlerine verir ve
sunucu testinin beklediği sonucu doğrular. Ekranın üretim kodu (`mock-data.js`, `app.js`) değişmez.

## 12. Validation Rules

| Alan | Zorunlu | Kural | Hata |
|---|---|---|---|
| `tab` | hayır | `inbox · islerim · havuz · baslattiklarim · history` (büyük/küçük harf duyarsız, tek değer) | 400 `WORK_ITEMS_FILTER_INVALID` |
| `status` | hayır | `Pending · InProgress · Waiting · Done · Cancelled` (tek değer) | 400 `WORK_ITEMS_FILTER_INVALID` |
| `segment` | hayır | `aktif · bekleyen · planli`; yalnız `tab = islerim` ile (başka sekmeyle → 400) | 400 `WORK_ITEMS_FILTER_INVALID` |
| `slaRiskOnly` | hayır | `true` → `slaState ∈ {overdue, due-soon}` | — |
| `dueBefore` | hayır | ISO 8601 an (saat dilimli); `DueAt < dueBefore`; `DueAt` boş kalem dışarıda | 400 `WORK_ITEMS_FILTER_INVALID` |
| `pageSize` | hayır | 1…25, varsayılan 25 | 400 `WORK_ITEMS_PAGE_SIZE_INVALID` |
| `cursor` | hayır | çözülebilir, sürümü bilinen, süzgeç + `scope` özeti istekle aynı | 400 `WORK_ITEMS_CURSOR_INVALID` |
| `scope` | hayır | mevcut davranış: tanınmayan değer `Self`'e bağlanır (`WorkItemsController.cs:78-82`) | — |
| `providerCode` (tekil) | evet | bağlı sağlayıcı kodu | 404 `PROVIDER_UNKNOWN` |
| `itemId` (tekil) | evet | GUID (rota kısıtı) | 404 (rota eşleşmez) |

Süzgeçler VE ile birleşir. Bilinmeyen sorgu parametresi yok sayılır (ASP.NET varsayılanı).

## 13. Failure Path to Verify

- **Başka kiracının kalemi (tekil, her sağlayıcı)** — Beklenen: 404, kalemin hiç olmamasıyla bayt bayt aynı yanıt.
- **Var olan ama okunamayan kalem** (görevde okuma politikası hayır; onayda aday değil; toplantıda davet yok ya da
  `CanView` hayır) — Beklenen: aynı 404.
- **Anahtarı olmayan çağıran** (görevde `platform.tasks.read` yok; OQ'lere göre toplantı/onay) — Beklenen: aynı 404,
  sağlayıcı okuyucusu hiç çağrılmaz (okumadan önce red).
- **Bilinmeyen sağlayıcı** — 404 `PROVIDER_UNKNOWN`; **bağlı ama okuyucusuz (uzak)** — 501 `PROVIDER_NOT_READABLE`.
- **Geçersiz süzgeç / sayfa boyutu / imleç** — 400 ve ilgili gerekçe kodu; sağlayıcılar çağrılmaz.
- **Başka süzgeçle üretilmiş imleç** — 400 `WORK_ITEMS_CURSOR_INVALID` (sessizce yanlış sayfa yok).
- **Bir sağlayıcı hata verir ya da süresi dolar** — sayfa ve özet 200 döner, `UnavailableSources` o sağlayıcıyı adlandırır
  (`TIMEOUT` / `ERROR` / `UNSUPPORTED_VERSION`); sayılar yalnız cevap verenlerden oluşur ve bu durum yanıtta görünür.
- **Çağıran isteği bırakır** — istek iptal edilir, kısmi pano uydurulmaz (mevcut WC-D3 kuralı korunur).
- **Eşzamanlılık:** salt okuma; sayfalar arası değişen kalem için kural §4.3 (yinelenme yok, atlama yok, yer değiştirme olabilir).
- **Giriş yapmamış çağıran** — 401 (mevcut `[Authorize]`).
- **Platform dışı aktör tipi** (kiracı rotası denetimi) — mevcut `TenantResolutionMiddleware` davranışı değişmez.

## 14. Authorization Convention

- Denetleyici: `[ApiController] [Route("api/v1/work-items")] [Authorize]` (mevcut).
- `GET mine/page` ve `GET mine/summary`: `[LoginOnly("...")]` — `mine` ile aynı gerekçe (çağıran yalnız kendisini okur;
  ekip üyeliği organizasyon şemasının cevabıdır). Eylem düğmeleri bugünkü gibi kaynak modülün anahtarıyla hesaplanır
  (`GrantedActionPermissions`, `WorkItemsController.cs:274-300`); sayfa ve özet hiçbir yazma yetkisi vermez.
- `GET sources/{providerCode}/{itemId}`: `[HasPermission]` ve `[LoginOnly]` yok; anahtar kaynağa göre gövdede
  değerlendirilir (§4.6). `LoginOnlyEndpointGuardTests`'te adlı istisna: `"WorkItemsController.GetBySource"` + gerekçe.
  Kural: okuyucu, gereken anahtarı claim'lerden **okumadan önce** sorar; anahtar yoksa okuyucu çağrılmaz.
- Mevcut `GET {itemId}`: değişmez (`[HasPermission(platform.tasks.read)]`).
- Yeni izin anahtarı yok; PKS-001 biçimi mevcut anahtarlarda korunur (`platform.{resource}.{action}`).
- Aktör tipleri: `tenant_user` (asıl kullanıcı); `platform_admin` / `partner_admin` anahtarlardan geçer, kayıt kuralından
  geçmez (§4.6).
- Bu uçlar dışarı açılmaz: tüketici yine Gateway'den, kullanıcının kendi oturum token'ıyla çağırır. Dış bağlayıcı için
  kapsam ↔ izin eşlemesi bu paketin konusu değildir.

## 15. Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz**.

- Üç yeni uç da `GET /api/v1/work-items/...` altındadır ve mevcut catch-all rota bunları 5057'ye taşır
  (`ocelot.json:2055-2063`, yöntemler `GET`, `OPTIONS`). Sorgu dizesi aktarılır.
- Mevcut POST eylem rotası (`/api/v1/work-items/{itemId}/actions/{actionCode}`) değişmez.
- **Neden v2 değil:** mevcut iki uç şekil değiştirmez (yalnız isteğe bağlı alan eklenir; `fixture-contract.js`
  bilinmeyen alanı reddetmez), yeni ihtiyaçlar yeni alt kaynak olarak eklenir. `/api/v2/...` hem `ocelot.json`
  değişikliği (integration-agent) hem de aynı mantığın iki kopyası demekti.
- Web vekili (`WorkCenterNextController.cs:70-84`) bu pakette değişmez; ekran geçişi kendi vekil satırlarını ekler (§20).
- Integration-agent görevi: **yok**.

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — `WorkItemTabClassifier`, ortak eşitlik tablosundaki her durum için `tabFor` / `segmentFor` ile aynı sekme ve segmenti verir; tablo §4.1'in 6 satırının ve §4.2'nin 3 satırının her birini ve her sıra çakışmasını (ör. `initiator` + `Done`, `initiator` + `pendingClaim`) en az bir durumla kapsar.
- [ ] AC-2 (zorunlu) — `GET api/v1/work-items/mine` yanıtındaki her kalem `tab` taşır; `tab = islerim` olan her kalem `segment` taşır, diğerleri taşımaz; mevcut alanların adı, tipi ve değeri değişmez (serileştirme anlık görüntü testi).
- [ ] AC-3 (zorunlu) — `GET api/v1/work-items/mine/page` `pageSize` 1…25 kabul eder, varsayılan 25'tir; 0 ve 26 için 400 `WORK_ITEMS_PAGE_SIZE_INVALID` döner ve hiçbir sağlayıcı çağrılmaz.
- [ ] AC-4 (zorunlu) — 60 kurgu kalemlik panoda `pageSize = 25` ile ardışık sayfalar 25 / 25 / 10 kalem verir; birleşimleri panonun tamamıdır, hiçbir kalem iki kez görünmez; aynı `dueAt`'e sahip en az 5 kalem §4.3'teki toplam sırayla dizilir; son sayfada `nextCursor` yoktur.
- [ ] AC-5 (zorunlu) — `tab`, `status`, `segment`, `slaRiskOnly`, `dueBefore` süzgeçlerinin her biri tek başına ve ikili birleşimde yalnız koşulu sağlayan kalemleri döndürür; geçersiz değer 400 `WORK_ITEMS_FILTER_INVALID`.
- [ ] AC-6 (zorunlu) — Başka süzgeç ya da `scope` ile üretilmiş, kurcalanmış ya da bilinmeyen sürümlü imleç 400 `WORK_ITEMS_CURSOR_INVALID` döner.
- [ ] AC-7 (zorunlu) — `GET api/v1/work-items/mine/summary` sayıları §4.4 kuralına uyar: her sekme için `Tabs[tab]` aynı `scope`'la `mine/page?tab=` uçlarının ertelenmemiş kalem toplamına eşittir; `inbox`/`islerim`deki ertelenmiş kalem rozete girmez, `Snoozed`'a girer; `SlaStates` kapanmış kalemi saymaz.
- [ ] AC-8 (zorunlu) — Bir sağlayıcı hata verdiğinde ya da süresi dolduğunda `mine/page` ve `mine/summary` 200 döner ve `UnavailableSources` o sağlayıcıyı doğru gerekçe koduyla adlandırır.
- [ ] AC-9 (zorunlu) — `GET api/v1/work-items/sources/tasks/{id}` mevcut `GET api/v1/work-items/{id}` ile aynı durum kodunu ve aynı gövdeyi döner (okunabilir görev, okunamayan görev, olmayan görev, başka kiracı görevi, `platform.tasks.read` olmayan çağıran).
- [ ] AC-10 (zorunlu) — `GET api/v1/work-items/sources/workflow/{id}`: çağıranın panosundaki aktif onay kalemi için 200 ve panodaki kalemle aynı projeksiyon; aday olmadığı, karara bağlanmış, olmayan ve başka kiracıdaki onay için bayt bayt aynı 404. Anahtar kuralı OQ-1 kararına göre test edilir.
- [ ] AC-11 (zorunlu) — `GET api/v1/work-items/sources/meetings/{id}`: yanıt bekleyen davetli için 200 ve panodaki kalemle aynı projeksiyon; davetli olmayan, yanıt vermiş, iptal edilmiş ya da geçmiş toplantı, olmayan ve başka kiracıdaki toplantı için aynı 404. Anahtar kuralı OQ-2 kararına göre test edilir.
- [ ] AC-12 (zorunlu) — Uzak sağlayıcı kodu ile tekil okuma 501 `PROVIDER_NOT_READABLE`, bağlı olmayan kod 404 `PROVIDER_UNKNOWN` döner.
- [ ] AC-13 (zorunlu) — `LoginOnlyEndpointGuardTests` yeşildir: `mine/page` ve `mine/summary` gerekçeli `[LoginOnly]` taşır; `GetBySource` adlı istisnadır; mevcut `GetById` hâlâ `[HasPermission(platform.tasks.read)]` taşır.
- [ ] AC-14 (zorunlu) — Birincil koltuğu olan kişi için `assignee.position` / `requester.position` `{ positionId, label }` döner (`label` `display`, pozisyonun adı); koltuğu olmayan kişide `position` alanı JSON'da hiç yoktur; etiket hiçbir durumda GUID ya da kişi adı değildir; bir sayfa için koltuk ve pozisyon depoları en çok birer kez okunur.
- [ ] AC-15 (zorunlu) — Görev etkinliğinde aktör kimliği olan her girdi `actorPosition` taşır (koltuk varsa); `actor` (ad) alanı değişmez.
- [ ] AC-16 (zorunlu) — Her kalem `updatedAt` taşır ve değeri §4.5 tablosuna uyar; görev güncellendikten sonra `updatedAt` artar (her sağlayıcı için bir test).
- [ ] AC-17 (zorunlu) — Testlerin tamamı kurgu veriyle çalışır; test fikstürlerinde gerçek kiracı, kişi ya da kurum adı yoktur; hiçbir test canlı ortama bağlanmaz.
- [ ] AC-18 (zorunlu) — Work Center ekranının mevcut Web testleri (`frontend/Diten.Web/tests/wcn-*.test.js`, `workcenter-next-*.test.js`) değişiklik olmadan yeşildir.
- [ ] AC-19 (zorunlu) — `ocelot.json`, `services/Diten.AuthService/**` ve `frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/**` diff'te yoktur.
- [ ] AC-20 (isteğe bağlı) — Web eşitlik testi (`wcn-server-tab-parity.test.js`) aynı tabloyu ekranın `tabFor` / `segmentFor` işlevleriyle koşturur ve yeşildir (vitest'in çalıştığı ortamda; çalışmadığı yerde CI sonucu kanıttır).

## 17. Test Expectations

- Birim: sınıflandırıcı (tablo güdümlü), imleç (kodla/çöz, kurcalama), sayfa (keyset), özet (sayım), zenginleştirici
  (tek okuma turu), her okuyucu (kural ve 404 eşitliği).
- HTTP: `WorkItemsForEveryTenantUserHttpTests` deseniyle (sıfır izinli kiracı kullanıcısı) sayfalı uç, özet ucu ve
  tekil okuma; iki kiracılı fikstürle kiracılar arası 404.
- Serileştirme: `WorkItemProjectionSerializationTests` genişler — yeni alanlar boşken JSON'da yoktur; dolu iken adları
  camelCase'tir.
- Yetki: `LoginOnlyEndpointGuardTests` (adlı istisna).
- Build: `services/Diten.Platform` çözümü PASS; Platform testleri `DITEN_TEST_MONGOD` ortamıyla.
- RESX: yeni kullanıcı metni yok → RESX değişmez (parite etkilenmez).
- Tarayıcı dumanı (smoke): ekran değişmediği için zorunlu değil; AC-18 Web testleri yeterli. Sunucu uçları için yerel
  Gateway üzerinden üç uç çağrısı (kurgu kullanıcıyla) kanıt olarak eklenir.

### 17.1 Sabotaj → onu yakalayan test

| # | Sabotaj (üretim kodunda, geçici) | Kırmızıya dönmesi gereken test |
|---|---|---|
| S-1 | Sekme kuralında 1. ve 2. satırın sırası değiştirilir | AC-1 tablo durumu `initiator` + `Done` |
| S-2 | 5. satırdan `inquiry` çıkarılır | AC-1 tablo durumu `inquiry` + `Pending` |
| S-3 | Sayfa sıralamasından eşitlik kırıcı kaldırılır | AC-4 (aynı `dueAt`'li kalemler) |
| S-4 | `pageSize` üst sınırı 25 yerine 26 yapılır | AC-3 |
| S-5 | İmleçteki süzgeç özeti denetimi kaldırılır | AC-6 |
| S-6 | Özette ertelenmiş kalem rozete sayılır | AC-7 |
| S-7 | Toplayıcıda sağlayıcı `try` bloğu kaldırılır | AC-8 |
| S-8 | Onay okuyucusunda aday kontrolü kaldırılır | AC-10 (aday olmayan → 200 olur) |
| S-9 | Toplantı okuyucusunda davet koşulu kaldırılır | AC-11 (yanıt vermiş davetli → 200 olur) |
| S-10 | Görev okuyucusunda anahtar denetimi kaldırılır | AC-9 (anahtarsız çağıran) |
| S-11 | Okuyucunun 404'ü farklı ileti ile döner | AC-9 / AC-10 / AC-11 bayt eşitliği |
| S-12 | `mine/page`'den `[LoginOnly]` kaldırılır | AC-13 |
| S-13 | Zenginleştirici koltuksuz kişiye kimliği etiket olarak yazar | AC-14 |
| S-14 | Zenginleştirici kişi başına koltuk okur | AC-14 (okuma sayacı) |
| S-15 | Kiracı süzgeci atlanarak sağlayıcı test deposu başka kiracı satırını döndürür | kiracılar arası 404 (AC-9…AC-11) |
| S-16 | Toplayıcı `tab`'ı yalnız görev kalemlerine yazar | AC-2 (toplantı / onay / uzak kalemde `tab` yok) |
| S-17 | `mine` ucunda yeni alanlar `null` olarak yazılır (`WhenWritingNull` kaldırılır) | AC-2 serileştirme anlık görüntüsü |
| S-18 | `dueBefore` `<` yerine `<=` ile uygulanır; `slaRiskOnly` `on-track`'i de alır | AC-5 sınır durumları |
| S-19 | Okuyucusuz bağlı sağlayıcı 404 döner | AC-12 (501 beklenir) |
| S-20 | Etkinlikte `ActorPosition` aktörün değil okuyucunun koltuğundan çözülür | AC-15 |
| S-21 | Toplantı `updatedAt`'i yalnız `Meeting`'ten alınır | AC-16 (davet yanıtı değişince artmalı) |

Kabul maddesi ↔ kanıt (testi olmayan maddeler):

| AC | Kanıt |
|---|---|
| AC-17 | test fikstürlerinde ad taraması (kurgu ad listesi dışında kişi / kurum adı yok); bağlantı dizesi yalnız `DITEN_TEST_MONGOD` |
| AC-18 | `frontend/Diten.Web` Web test koşusu (vitest çalışmıyorsa CI sonucu); negatif kanıt: ekran dosyası diff'te yok (AC-19) |
| AC-19 | `git diff --name-only origin/main...HEAD` çıktısı; üç korunan yol 0 satır |
| AC-20 | isteğe bağlı Web eşitlik testi; sabotajı S-1'in ekran karşılığıdır (tablodaki bir beklenen değer değiştirilince kırmızı) |

Her sabotaj ayrı koşturulur, kırmızı çıktı kayda geçer, sabotaj geri alınır (kanıt: koşu kaydı).

## 18. Ready-for-dev Checklist

- [x] Golden Reference: DataTable / form yok → `golden_reference: none`, `data_mode` gerekmez (liste ekranı değişmez)
- [x] Frontmatter zorunlu alanları dolu (`service`, `shell`, `golden_reference`, `entity_base`)
- [x] Layout & Shell Contract: `shell: none`, Razor yok (§9)
- [x] Backend File Convention: Queries / QueryHandlers / Validators, sonek kuralı (§10)
- [x] Frontend File Contract: yalnız test dosyası (§11)
- [x] Validation Rules her parametre için (§12)
- [x] Failure Path: kiracı, okunamaz, yetkisiz, geçersiz girdi, kısmi pano, eşzamanlılık (§13)
- [x] Authorization Convention (§14)
- [x] Gateway kararı: gereksiz (§15)
- [x] Lookup kararı: lookup / seçim listesi yok; sekme ve durum kodları sabit sözleşme kodlarıdır, referans verisi değildir
- [x] Acceptance criteria test edilebilir (§16)
- [x] Test expectations + sabotaj tablosu (§17)
- [x] Audited Events (§21)
- [ ] OQ-0 kimlik adı kararı
- [ ] OQ-1, OQ-2 Work Center sahibinin cevabı (onay ve toplantı sağlayıcıları; XMC-001)
- [ ] OQ-3 başkalarının pozisyonunun görünürlüğü kararı
- [ ] OQ-10 onaylayan (paketi yazmamış, `high: evet`)
- [ ] Bağımsız inceleme (CT-APR-02) UYGUN; onay satırı (CT-APR-01)
- [x] Sayfa yardımı: yeni sayfa yok → UXH-001 metni gerekmez; tur yok

## 19. Implementation Notes

### 19.1 Uygulama sırası

1. Toplayıcıyı çıkar (`GetMyWorkItemsHandler` aynı testlerle yeşil kalır — davranış değişmez).
2. Sınıflandırıcı + eşitlik tablosu + `tab`/`segment` alanları (DL-1).
3. Sayfalı uç + imleç + süzgeçler (DL-1).
4. Özet ucu (DL-2).
5. Okuyucu dikişi + görev okuyucusu; sonra OQ-1/OQ-2 kararıyla onay ve toplantı okuyucuları (DL-3).
6. Pozisyon zenginleştirici + `updatedAt` (DL-4).

### 19.2 Kararlar (CT önerisi; taslak)

- **K-WC2-1 Geriye uyum:** mevcut uçlar şekil değiştirmez; yeni alt kaynaklar aynı v1 ailesinde. Gerekçe §15.
- **K-WC2-2 Tek kural, sunucuda:** sınıflandırıcı tek yerde; ekranın kopyası geçiş adımına kadar yaşar ve eşitlik
  tablosu iki kopyanın ayrışmasını yakalar.
- **K-WC2-3 Bellekte keyset sayfalama:** sağlayıcı sayfalaması 4 sağlayıcıda 4 ayrı değişiklik olurdu; bugünkü toplayıcı
  zaten bütün listeyi topluyor.
- **K-WC2-4 Tekil okuma için en dar kural:** onay ve toplantıda pano ∧ modül kesişimi; tekil okuma hiçbir zaman ne
  panonun ne de modülün kendi kuralının gösterdiğinden fazlasını göstermez.
- **K-WC2-5 Ad kalır, rol eklenir:** ad kaldırmak ekranı bozardı; rol isteyen tüketici adı kendi katmanında düşürür.

### 19.3 Ön değerlendirmeyle karşılaştırma (ölçülen farklar)

| # | Ön değerlendirmedeki ifade | Kodda ölçülen |
|---|---|---|
| F-1 | "Planned" durumu tarayıcıda hesaplanır | Gerçek kalemde `planli` segmenti sunucunun gönderdiği `taskLifecycle = "Planned"`dan gelir (`TaskWorkItemProvider.cs:1183`, `TaskEnums.cs:16-25`); tarayıcının `personal.plannedDate` kolu yalnız fikstürde çalışır (§4.2) |
| F-2 | Dış tüketicinin durum sözlüğü normalize durumla uyuşmuyor | O sözlük normalize duruma değil **segment** eksenine (`aktif · bekleyen · planli`) karşılık gelir; bu yüzden pakette hem `status` hem `segment` süzgeci var |
| F-3 | `work-items/mine` ve `work-items/{id}` değişen uçlar | İkisi de değişmez; değişmeleri mevcut ekranı ve `{id}`'nin yetki niteliğini bozardı. Yeni alt uçlar eklenir (§15) |
| F-4 | Tekil okuma yalnız kimlikle genişletilir | Kimlik sağlayıcıya göre farklı varlıktır (§3.4); `providerCode` gerekir |
| F-5 | Özet sayılar ekranda sayılır | Doğru; ama rozet ertelenmiş kalemi saymaz (`app.js:760-762`) — sunucu özeti bunu taşımalı |
| F-6 | Onay kaleminin tekil okuma kuralı | MOD-0023'ün kendi tekil onay okuması yok; kendi listesi `platform.workflow.instances.view` ister (`WorkflowDefinitionsController.cs:143-149`), Work Center ise aynı kalemi anahtarsız gösterir → OQ-1 |
| F-7 | Satır atıfları | Küçük kaymalar: `tabFor` 231-246, `segmentFor` 247-251, `Summary` 581-582 (25dc6b7e5) |
| F-8 | Kimlik "MOD-0024-FU?? (aday)" | Verilen `MOD-0024-WC2`, DCP-004'teki WC-2 (çalışma zamanı dikişi) adıyla çakışır → OQ-0 |

Kodda bulunan, bu paketin düzeltmediği eski yorumlar (bilgi): `GetMyWorkItemsQuery.cs:11` "Permission:
platform.work-aggregation.inbox.view" der, uç ise `[LoginOnly]`; `WorkAggregationModels.cs:229-230` "Platform has no
user-directory seam" der, oysa sağlayıcılar adı `IUserDisplayNameResolver` ile çözer (`MeetingWorkItemProvider.cs:167`).
Kod dilimi bu iki yorumu doğrular (yalnız yorum, davranış yok).

### 19.4 Plan kaynağı

Bu modülün plan satırı bu oturumda verilmedi (plan dosyası depoda değildir): `plan satırı yok`, `plan kimliği yok`.

## 20. Follow-up Items

- **Ekranın sunucu sekmesine geçişi (isteğe bağlı, ayrı onay):** `mock-data.js`'in `tabFor`/`segmentFor`'u sunucunun
  `tab`/`segment` alanını okur; rozetler özet ucundan gelir; Web vekiline iki satır. Kiracı kabuğu, 7 dil, Work Center
  sahibinin incelemesi. Bu paket kapanıp en az bir sürüm eşitlik testi yeşil kaldıktan sonra.
- Sağlayıcı düzeyinde sayfalama ve paralel sağlayıcı çağrısı (BL-303).
- Uzak sağlayıcılar için tekil okuma (HTTP köprüsüne okuma yolu; `workcenter-bridge-standard` Y1–Y7 içinde).
- Karar verilmiş onay ve yanıtlanmış davet için geçmiş okuması.
- Takvim penceresi (42 gün) genişletme isteği — OQ-7.
- Görev oluşturma ekleri (tekrar koruması, kaynak işareti, denetim) — ayrı paket, sonra.
- Dış bağlayıcı katmanı ve yetkilendirme sunucusu — ayrı paketler; bu sözleşmenin ilk dış tüketicisi olurlar.
- Kurgu verili deneme kiracısı — ayrı iş.

## 21. Audited Events

Bu paket **yazma komutu eklemez ve değiştirmez**; `Owned Objects`'teki her nesne sorgudur.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| — (yazma komutu yok) | — | — | — | — | — |

- Sorgular ortak hatta varsayılan olarak denetlenmez (`AuditBehavior.cs:153-163`).
- Okuma denetimi gerekmez: `audit-trail-standard` §7'nin üç sınıfından hiçbirine girmez (denetim günlüğü okunmaz;
  toplu dışa aktarım yok — sayfa ≤ 25 ve yalnız çağıranın kendi işleri; KVKK özel nitelikli / İK-gizli / hasta
  güvenliği verisi tekil açılmaz).
- Platform'un denetim altyapısı var (`tests/architecture/audit-ledger/Diten.Platform.md` `## İzler`: `platform-merkezi`
  yol a); bu paket ona yeni yük getirmez.
- İleride dış tüketicinin her çağrısının kaydı, o tüketicinin paketinin işidir.

## Page Help (UXH-001)

Yeni sayfa yok → yardım metni yok. Tur yok (Görev Merkezi turu bu pakette değişmez).

## Açık kararlar

| Kimlik | Konu | CT önerisi | Karar veren (rol) | Durum |
|---|---|---|---|---|
| OQ-0 | Kimlik adı: `MOD-0024-WC2`, DCP-004'teki "WC-2" (çalışma zamanı / SLA dikişi) ile çakışır | onaydan önce `MOD-0024-FU01` (ya da `MOD-0024-WC6`) olarak yeniden adlandırmak; ikisi de `--check-id` çıkış 0 | paket sahibi + Work Center sahibi | **ENGEL — onaydan önce** |
| OQ-1 | Onay kalemi tekil okuması: anahtar | pano eşitliği (anahtar yok) ya da `platform.workflow.instances.view`; aday kuralı her iki seçenekte de geçerli | Work Center sahibi (onay sağlayıcısı için sorulmak istedi) | **ENGEL — DL-3 onay kolu** |
| OQ-2 | Toplantı daveti tekil okuması: `platform.meetings.read` şartı + `MeetingWorkItemProvider.cs` dosyasına dokunma izni (XMC-001) | modülün kuralı (anahtar + `CanView`) ∧ pano | Work Center sahibi | **ENGEL — DL-3 toplantı kolu** |
| OQ-3 | Başka kişilerin pozisyonu: koltuk okuması başkası için `platform.organization-seats.read` ister (`OrganizationSeats.cs:31-35`); projeksiyon bunu anahtarsız gösterir | kalemde zaten görünen adın yanında rol gösterilir (addan az bilgi); yalnız kalemdeki kişiler için, koltuk listesi açılmaz | Work Center sahibi + MOD-0288 sahibi | **ENGEL — DL-4** |
| OQ-4 | Pozisyon etiketi: `Position.Name` mı, `JobTitle` mı | `Name` (her pozisyonda zorunlu) | Work Center sahibi | açık |
| OQ-5 | `planli` segmenti üst düzey `plannedDate`'i de saysın mı | hayır (bugünkü gerçek davranış); isteniyorsa ekran ve sunucu birlikte değişir | Work Center sahibi | açık |
| OQ-6 | Özet ertelemede "bugün": sunucu UTC, ekran yerel tarih | sunucu: `snoozedUntil` dolu = ertelenmiş (sağlayıcı süresi geçeni zaten düşürür); gün sınırı farkı belgelenir | paket sahibi | açık |
| OQ-7 | Takvim penceresi 42 gün; daha uzun pencere isteği | bu pakette değişmez; ayrı karar | Work Center sahibi | açık |
| OQ-8 | Ekranın sunucu sekmesine geçişinin zamanı | bu paket kapandıktan sonra ayrı onay | Work Center sahibi | açık |
| OQ-9 | DCP-004 sağlayıcı katılım notuna isteğe bağlı iki alanın eklenmesi (uzak modüller için) | DL-4 ile aynı dalda belge satırı | paket sahibi | açık |
| OQ-10 | Onaylayan kişi (paketi yazmamış, `high: evet`) | TBD | paket sahibi | **ENGEL — onay** |
| OQ-11 | Sayfa/özet için başarım eşiği (her istek bütün sağlayıcıları çağırır) | p95 bugünkü `mine` ile aynı ±%10; ölçüm DL-1 kanıtında | paket sahibi | TBD |
| OQ-12 | Kurgu verili deneme kiracısı ve tohum | bu paket yalnız test fikstürü kullanır; tohum ayrı iş | paket sahibi | TBD |

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek: ortak toplayıcı, sunucu sekme/segment sınıflandırıcısı ve sayfalı liste ucu (AC-1…AC-6, AC-8, AC-13, AC-17…AC-19; S-1…S-5, S-7, S-12) | Sekme ve segment sınıflandırıcısı, Sayfalı liste ucu, Sekme kuralı (karar tablosu), Segment kuralı, Sıralama ve imleçli sayfalama, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Özet ucu (AC-7, AC-8; S-6) — DL-1'e dayanır | Özet ucu, Özet sayım kuralı, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Kaynağa göre tekil okuma (AC-9…AC-13; S-8…S-11, S-15) — DL-1'e dayanır; onay kolu OQ-1, toplantı kolu OQ-2 kararını bekler | Tekil okuma ucu, Tekil okuma kuralları, Authorization Convention, Failure Path to Verify, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Pozisyon ve `updatedAt` alanları (AC-14…AC-16; S-13, S-14) — DL-1'e dayanır; OQ-3 kararını bekler | Eklemeli alanlar, Pozisyon ve son değişiklik alanları, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
