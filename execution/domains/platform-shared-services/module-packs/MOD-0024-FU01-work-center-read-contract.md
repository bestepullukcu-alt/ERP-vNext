---
id: MOD-0024-FU01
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
status: ready-for-dev
risk: "HIGH — yeni tekil okuma ucunda izin anahtarı gövdede, kaynağa göre karar verilir (LoginOnlyEndpointGuardTests'e adlı istisna); başka kişilerin pozisyon adı yeni uçlarda görünür. CT-APR-01: izin + güvenlik + kiracı = yüksek risk."
owner: platform-team
reviewer: Work Center sahibi (aynı zamanda Auth sahibi) — inceleme; onaylayan `GMG-ERP` (K3, `approvers.tsv` `high: evet`; paketi yazmadı — sahip kararı 2026-12-21)
branch: feature/pss/mod0024-wc2-work-center-read-contract
started: 2026-12-21
target: TBD
measured_at: origin/main b0b6c0e02 (2026-12-25)
---

# MOD-0024-FU01 — Work Center okuma sözleşmesi

> **`ready-for-dev` — onay satırı bekler.** Bu paket tek başına kod izni vermez; kod, onay satırı ve iş paketi
> istemiyle başlar. **Sıra:** bu metnin bağımsız incelemesi (CT-APR-02) → künye `ready-for-dev` → **o sürümün** incelemesi →
> onay satırı (CT-APR-01, yüksek risk). Künye değişince paketin SHA'sı değişir; onay satırı taslağa değil
> `ready-for-dev` sürümüne yazılır.
>
> **Revizyon:** tur 3 incelemesi (eabffee6) UYGUN; dört düşük bulgusu (F-26…F-29) bu `ready-for-dev` sürümünde
> işlendi (2026-12-25; tablo §19.5'te).
>
> **İlk onay yalnız DL-1 ve DL-2 içindir** (toplayıcı, sekme, sayfalı liste, özet); bu iki dilim OQ-1, OQ-2 ve
> OQ-3'ün cevabını beklemez. **DL-3 (tekil okuma) OQ-1 ve OQ-2, DL-4 (pozisyon) OQ-3 cevaplanmadan başlatılamaz.**
> Cevap pakete işlenince paket sürümü değişir; DL-3 ve DL-4 o yeni sürümün incelemesi ve onayıyla başlar. Prompt kapısı
> bu sınırı ölçmez (yalnız dilimin tabloda bulunmasına bakar), bu yüzden sınır onay satırının notuna **aynen** yazılır:
> «Yalnız DL-1 ve DL-2. DL-3, OQ-1 ve OQ-2'ye; DL-4, OQ-3'e bağlı; ikisi de yeni paket sürümü ve yeni onay ister.
> whole_pack yok.»
>
> **Ne getirir:** Work Center'ın bugün tarayıcıda hesapladığı sekme ve segmenti sunucuya taşır; "benim işlerim"
> listesine süzgeç ve imleçli sayfalama, sekme / durum / SLA özet sayıları, onay ve toplantı kalemleri için tekil
> okuma, yeni uçlarda kişi adının yanına pozisyon (rol) adı ve kaleme `updatedAt` ekler. Hepsi **salt okumadır**; yeni
> yazma komutu yoktur. Ekran bugünkü gibi çalışmaya devam eder (mevcut uçların şekli değişmez, yalnız alan eklenir).
>
> **Neden şimdi:** Ekranla ileride gelecek tüketicilerin (ayrı paketlerle açılacak dış bağlayıcı katmanı dahil)
> aynı soruya aynı cevabı alması için sekme kuralı tek yerde, sunucuda olmalı. Bu paket o tüketicilerin hiçbirini
> kurmaz; yalnız ortak okuma sözleşmesini kurar ve test eder. Gerçek veri sistem dışına çıkmaz.
>
> **Girdi notu:** Depo dışında tutulan bir iç ön değerlendirme girdi olarak kullanıldı (kural olarak değil); metni,
> adları ve dış belgeler depoya alınmadı. Her iddia `origin/main` 25dc6b7e5 üzerinde kodla ölçüldü; atıf verilen
> dosyalar b0b6c0e02'ye kadar değişmedi (`git diff`). Ön değerlendirmeden farklı çıkan ölçümler §19.3'te.

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `py -3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0024-FU01 --name "Work Center read contract"` | çıkış 0, `OK  MOD-0024-FU01: proven against Blueprint/registry.` | 25dc6b7e5, 2026-12-21 |
| `py -3 .antigravity/scripts/verify_module_id.py . --discover "Work Center read"` | özet: blueprint 0 · sor 0 · registry 0 · paket 0 · **gateway 1** · görev 0 · BİLGİ 1 | 25dc6b7e5, 2026-12-21 |
| Gateway bulgusu (`'work' → servis port(lar)ı 5057`) | **Çakışma değil.** 5057 Platform'dur (`AGENTS.md` §3); `/api/v1/work-items/{everything}` ve `/api/v1/work/calendar` bu modülün kendi rotalarıdır (`gateway/Diten.ApiGateway/ocelot.json:2055-2063`) | ocelot.json okuması |
| BİLGİ (`CAND-CAP-0006` eski takma ad) | Çakışma değil; Blueprint 8.7 onu MOD-0024'e kattı (kayıt satırı `CAND-CAP-0006`) | `execution/registries/module-id-registry.md` |
| Mükerrer | Sunucu tarafı sekme / sayfalama / özet / sağlayıcılar arası tekil okuma için açık paket, görev ya da kod yok | `git grep`, 2026-12-21 |
| **Kimlik adı (OQ-0, çözüldü 2026-12-21)** | İlk taslakta verilen `MOD-0024-WC2`, DCP-004 §8'deki "WC-2" diliminin (çalışma zamanı / takvim dikişi, SLA; kodda `IWorkingTimeCalculator.cs:4`, `DependencyInjection.cs:514`, `TaskWorkItemProvider.cs:252`) adıyla çakışıyordu. Sahip kararıyla kimlik `MOD-0024-FU01` oldu; `--check-id` çıkış 0 | `execution/portfolio/delivery-capability-packs/DCP-004-work-aggregation-task-center.md` §8 |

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

**Bugün (ölçüldü, b0b6c0e02):**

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

**Kapasite özeti.** 3 yeni okuma ucu (sayfalı liste, özet, kaynağa göre tekil okuma), `mine` yanıtına üç eklemeli alan
(`{itemId}` yanıtına yalnız `updatedAt`), 1 saf sınıflandırıcı, 1 ortak pano toplayıcı (bugünkü sağlayıcı döngüsü tek yere çekilir), 1 pozisyon zenginleştirici.
Yeni entity, yeni koleksiyon, yeni indeks, yeni izin anahtarı, yeni yazma komutu yok.

## 2. Ownership and Boundaries

**Kapsam içi:**
1. Sekme ve segmentin sunucuda hesaplanması (ekranla aynı kural, aynı kodlar) ve her kaleme `tab` / `segment` alanı.
2. "Benim işlerim" için süzgeç + sayfalama: `tab`, `status` (normalize durum), `segment`, `slaRiskOnly`, `dueBefore`,
   `pageSize` ≤ 25, opak `cursor`; mevcut `scope` korunur.
3. Özet ucu: sekme başına, normalize durum başına, SLA durumu başına sayılar (+ `islerim` segmentleri, ertelenmiş sayısı).
4. Tekil okumanın iş akışı onayı ve toplantı daveti kalemlerine genişlemesi; her kaynağın kendi okuma kuralı ve
   kiracılar arası 404 korunur.
5. Yalnız yeni uçlarda: atanan, talep eden ve etkinlik aktörünün adının yanında pozisyon adı. Her kaleme `updatedAt`.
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
- Pozisyonun `mine` ve `{itemId}` uçlarına eklenmesi — ekran kullanmıyor; bu uçlara ek okuma ve ek kişi bilgisi
  getirmez.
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
- Onay ve toplantı sağlayıcısı dosyalarına (yalnız DL-3, `updatedAt` satırı) dokunmadan önce Work Center sahibine
  sorulur (XMC-001; OQ-1, OQ-2).
- Paketi onaylayan, paketi yazmamış biridir (CT-APR-01 yüksek risk).
- `MOD-0024` (Tasks) ile `MOD-0023` (Approvals) sorumlulukları birleştirilmez (domain-config): bu paket onay kararı
  vermez, yalnız onay kalemini okur.

## 3. Owned Objects

### 3.1 Sekme ve segment sınıflandırıcısı

`WorkItemTabClassifier` (saf, durumsuz, `Features/WorkAggregation/Services/`): `TabFor(WorkItemProjectionDto)` ve
`SegmentFor(WorkItemProjectionDto)`. Kural §4.1 ve §4.2'deki tablodur; kodlar ekranın kodlarıyla **aynıdır**
(`app.js:88-90` `inbox · islerim · havuz · baslattiklarim · history`; `app.js:105` `aktif · bekleyen · planli`).
Toplayıcının çıktısındaki **her** kaleme (uzak sağlayıcılarınki dahil) ve tekil okunan kaleme uygulanır; sağlayıcının
gönderdiği `tab` / `segment` her zaman ezilir.

### 3.2 Sayfalı liste ucu

- Sorgu: `GetMyWorkItemPageQuery(IsPlatformActor, GrantedPermissions, CorrelationId, Scope, Tab?, Status?, Segment?,
  SlaRiskOnly, DueBefore?, PageSize, Cursor?)` → `Response<WorkItemPageDto>`.
- Uç: `GET api/v1/work-items/mine/page` — `[LoginOnly]` (gerekçe: `mine` ile aynı; çağıran başka bir kişiyi adlandıramaz).
- DTO: `WorkItemPageDto(Items, NextCursor?, PageSize, UnavailableSources)`. `NextCursor` yoksa son sayfadır.
  `UnavailableSources` her sayfada, o istekte cevap vermeyen kaynaklarla döner (kısmi pano asla sessiz değildir —
  WC-D3; sayfalar arası kural §4.3).

### 3.3 Özet ucu

- Sorgu: `GetMyWorkItemSummaryQuery(IsPlatformActor, GrantedPermissions, CorrelationId, Scope)` → `Response<WorkItemSummaryDto>`.
- Uç: `GET api/v1/work-items/mine/summary` — `[LoginOnly]` (aynı gerekçe).
- DTO: `WorkItemSummaryDto(Tabs, Segments, NormalizedStatuses, SlaStates, Snoozed, UnavailableSources)`; sayım kuralı §4.4.

### 3.4 Tekil okuma ucu

- Sorgu: `GetWorkItemBySourceQuery(ProviderCode, ItemId, IsPlatformActor, GrantedPermissions, CorrelationId)` →
  `Response<WorkItemProjectionDto>`.
- Uç: `GET api/v1/work-items/sources/{providerCode}/{itemId:guid}` (eylem adı `GetBySource`). `[HasPermission]` **yok**
  ve `[LoginOnly]` **değil**: gereken anahtar kaynağa göre değişir. `LoginOnlyEndpointGuardTests` içinde adlı istisna
  olur (`LoginOnlyEndpointGuardTests.cs:68-70` deseni).
- Neden `providerCode` yolda: kalem kimlikleri sağlayıcıya göre farklı varlıkların kimliğidir (görev → `TaskItem.Id`,
  onay → `ApprovalTask.Id` `WorkItemProjectionService.cs:150`, toplantı daveti → `Meeting.Id`
  `MeetingWorkItemProvider.cs:131`). Yazma ucu da sağlayıcıyı ayrıca ister (`WorkItemsController.cs:182-207`).
- Yeni dikiş `IWorkItemByIdReader` (`Features/WorkAggregation/Providers/`): `string ProviderCode`, `WorkItemReadGate Gate`,
  `Task<WorkItemProjectionDto?> ReadAsync(Guid itemId, WorkItemActor actor, CancellationToken ct)`. `null` = "bulunamadı ya
  da okunamaz"; okuyucu bu ikisini ayırt ettirmez.
- **Kapı (`WorkItemReadGate`) açıkça beyan edilir:** `Key("…")` ya da `BoardParity` (anahtar istenmez, kalem çağıranın
  panosunda olmalıdır). Üçüncü hâl — beyan yok (varsayılan değer) ya da boş anahtar — **kapalıdır**: okuyucu çağrılmaz,
  404 döner, hata günlüğe yazılır. Bugünkü eylem ucunun kuralı da budur (`WorkItemsController.cs:228-234`).
- **Anahtar nereden sorulur:** handler, okumadan önce `IActorPermissionContext.Has(anahtar)` ile claim'lerden sorar.
  `actor.Has` ile sorulmaz: o küme yalnız sağlayıcıların `RequiredActionPermissions` anahtarlarını taşır, listede olmayan
  anahtara sessizce "yok" der. `Has` boş anahtara "var" dediği için (`IActorPermissionContext.cs:31-34`) boş anahtar
  kapıda elenir.
- **İki okuyucu yeter:**
  - `TaskWorkItemByIdReader` — mevcut `GetTaskWorkItemByIdQuery`'yi çağırır; kural kopyalanmaz.
  - `BoardWorkItemByIdReader(providerCode, gate)` — `workflow` ve `meetings` için tek sınıf: o **tek** sağlayıcının kendi
    `GetWorkItemsAsync` çıktısından (kapsam her zaman `Self`) kimliği eşleşen kalemi verir. Aday, durum ve tarih kuralı
    böylece kopyalanmaz; panoda olmayan kalem tanım gereği okunamaz. Bedeli: tek sağlayıcının bugünkü pano okuması.
- Okuyucu, toplayıcıdaki sağlayıcı bütçesiyle (`ProviderTimeout`) çalışır. Hata ya da süre aşımı **404 değildir**: 503
  `WORK_ITEM_SOURCE_UNAVAILABLE` (geçici; kalemin yokluğu hakkında bir şey söylemez). Çağıranın kendi iptali yutulmaz.
- Uzak sağlayıcılar için okuyucu yok → 501.
- Mevcut `GET api/v1/work-items/{itemId}` kuralı **değişmez** (yalnız görevler, `platform.tasks.read`, anahtarsıza 403;
  gövdesine yalnız `updatedAt` eklenir); ekran onu kullanmaya devam eder.

### 3.5 Eklemeli alanlar

Mevcut DTO'lara, `JsonIgnore(WhenWritingNull)` ile ve şekli bozmadan eklenir:

| DTO | Yeni alan | Tip | Kaynak | Dilim |
|---|---|---|---|---|
| `WorkItemProjectionDto` | `Tab` | `string?` | §3.1 sınıflandırıcı | DL-1 |
| `WorkItemProjectionDto` | `Segment` | `string?` | §3.1; yalnız `tab = islerim` iken dolu | DL-1 |
| `WorkItemProjectionDto` | `UpdatedAt` | `DateTimeOffset?` | §4.5 | DL-1 (görev, uzak), DL-3 (onay, toplantı) |
| `WorkItemPersonDto` | `Position` | `WorkItemLabelDto?` (`display`) | §4.5; yalnız yeni uçlar | DL-4 |
| `WorkItemActivityEntryDto` | `ActorPosition` | `WorkItemLabelDto?` (`display`) | §4.5; yalnız görev etkinliği, yeni uçlar | DL-4 |
| `WorkItemActivityEntryDto` | `ActorUserId` | `Guid?`, `[JsonIgnore]` | zenginleştiricinin girdisi; **yanıta asla yazılmaz** | DL-4 |

Pozisyonun kimliği (`PositionId`) taşınmaz: bu sözleşmede onu kullanan yok, `candidatePositions` da yalnız ad taşır.

`DisplayName` ve `Actor` (ad) **kalır**: ekran adları göstermeye devam eder. Yalnız rol isteyen ileriki tüketiciler
adı kendi katmanlarında düşürür; bu paket adı kaldırmaz.

**İzin anahtarı:** yeni anahtar yok. Kullanılan mevcut anahtarlar: `platform.tasks.read` (`TaskModels.cs:13`),
`platform.meetings.read` (`MeetingModels.cs:13`),
`platform.workflow.instances.view` (yalnız OQ-1 öteki seçeneğe karar verirse). `platform.meetings.read-all` bu pakette
sorulmaz (§4.6).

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

**Ekran tarafının tanımı.** 1. satırın `taskLifecycle` kolu `tabFor`'da **yoktur**; ekranda `isTerminal`'dan gelir
(`mock-data.js:648-649`) ve geçmiş sekmesi ona bakar (`app.js:742-743`). `isTerminal` ham alanı değil, mapper'ın
`taskLifecycle`'dan yazdığı `lifecycle`'ı okur (`mock-data.js:365`). Bu yüzden eşitlik `tabFor` ile değil şu işlemle
ölçülür: `p = toPresentation(kalem)`; sekme = `isTerminal(p) ? 'history' : p.tab`; segment = sekme `islerim` ise
`segmentFor(p)`.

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
  + `scope` özeti vardır. Çözülemeyen, sürümü bilinmeyen ya da özeti isteğe uymayan imleç → 400. İmleç **imzalanmaz**:
  biçimi geçerli kalıp yalnız konumu değiştirilmiş imleç ayırt edilemez ve 200 döner; sonuç çağıranın **kendi**
  listesinin başka bir yeridir (veri açmaz, çünkü liste her istekte çağıran için yeniden kurulur).
- **Anahtar kümeli (keyset) okuma:** sonraki sayfa = sıra anahtarı imleçtekinden büyük olan ilk `pageSize` kalem.
  Bütün kaynaklar her sayfada cevap verdikçe değişmeyen kalem iki kez görünmez ve atlanmaz; sayfalar arasında `dueAt`'i
  değişen kalem yer değiştirebilir (belgelenir, hata değildir).
- **Eksik kaynak kuralı:** bir kaynak sayfa 1'de düşüp sayfa 2'de dönerse, imleçten önceki kalemleri bu turda görünmez.
  Sunucu bunu onarmaz, gizlemez de: düştüğü sayfanın `UnavailableSources`'ında adı vardır. Tüketici kuralı: **turun
  herhangi bir sayfasında `UnavailableSources` doluysa tur eksiktir; tam liste isteyen baştan (imleçsiz) okur.**

### 4.4 Özet sayım kuralı

Sayılar **aynı** toplayıcı + sınıflandırıcı çıktısından hesaplanır (ikinci bir kural yazılmaz) ve hepsi **tek evreni**
sayar: ertelenmemiş kalemler. Ekran da böyle sayar: ertelenmiş kalem rozetten (`app.js:760-762`), segmentten
(`segmentCount` → `passesFilters`, `app.js:783-784`, `app.js:849`) ve SLA çipinden (`app.js:806-809`) düşer.

"Ertelenmiş" = `tab` `inbox` ya da `islerim` (`app.js:128`) **ve** `personal.snoozedUntil` dolu. Sağlayıcı süresi geçmiş
ertelemeyi zaten göndermez (`TaskWorkItemProvider.cs:1481`); doluluk yeterlidir. Öteki üç sekmede erteleme sayımı
etkilemez.

| Alan | Kural |
|---|---|
| `Tabs[tab]` | sekmedeki kalemler |
| `Segments[segment]` | `islerim` kalemleri |
| `NormalizedStatuses[status]` | bütün kalemler, kapanmışlar dahil (`WorkAggregationModels.cs:131-135`) |
| `SlaStates[state]` | kapanmamış (`tab ≠ history`) kalemler; `overdue · due-soon · on-track · no-sla` (`WorkAggregationModels.cs:156-159`); boş `slaState` → `no-sla` |
| `Snoozed` | evrenin dışında kalanlar: ertelenmiş kalem sayısı |

**Boş `slaState` (teknik karar).** Alan isteğe bağlıdır; süre izlemeyen sağlayıcı onu göndermez
(`WorkAggregationModels.cs:505-510`). Özet böyle kalemi `no-sla` sayar, çünkü ekran da sağlayıcısı susan gerçek kalemi
`no-sla` okur (`mock-data.js:478-484`) ve ayrı bir "bilinmiyor" sayısının ekranda karşılığı yoktur. Bu yalnız sayım
kuralıdır: kalemin kendisine değer yazılmaz.

**Sözlük dışı `slaState` (teknik karar).** Köprü uzak modülün değerini denetlemeden geçirir (`HttpWorkItemProvider.cs:189`,
`258-263`). Özet, dört değerin dışındaki her değeri de `no-sla` sayar: beşinci anahtar yazmaz, kalemi atlamaz, hata vermez;
dört toplam eşitliği korunur. Ekran böyle kalemi sözleşmeye uymadığı için bütünüyle düşürür (`fixture-contract.js:501-503`);
bu kalemde özet ekrandan bir fazla sayar. **Bilinen fark** budur; düzeltmesi kalemi gönderen modüldedir.

Tutarlılık (testle ölçülür): `Σ Segments = Tabs[islerim]` · `Σ NormalizedStatuses = Σ Tabs` · `Σ SlaStates = Σ Tabs −
Tabs[history]` · `Σ Tabs + Snoozed` = panodaki kalem sayısı. Ekranın süzgeç açıkken yeniden hesapladığı sayaçlar özete
girmez; özet süzgeçsiz ekranın sayısıdır (tek istisna: sözlük dışı `slaState`, yukarıda). Ekranın `inbox` rozetine eklediği `triggers` gerçek veride boştur ve sayılmaz.

### 4.5 Pozisyon ve son değişiklik alanları

**Pozisyon (rol).** Kişinin **bugünkü** birincil koltuğunun pozisyon adı. Kural tüketilir, kopyalanmaz:
`ITaskSeatDirectory.PrimarySeatsAsync` (`TaskSeatDirectory.cs:86`) + `IPositionRepository.GetByIdsAsync` — istek başına tek
okuma turu. `Position` = pozisyonun adı, `display` etiketi (OQ-4).

- **Ad yoksa pozisyon da yok.** Kalemde kişinin `displayName`'i (etkinlikte `actor`) boşsa pozisyon yazılmaz. Bugün
  onay kaleminde atanan ve yedek talep eden adsız kimlikle gelir (`WorkItemProjectionService.cs:134-146`); görevde
  çözülemeyen ad boş kalır (`TaskWorkItemProvider.cs:1529-1538`). Tek istisna çağıranın kendisidir: kişinin `id`'si
  `ICurrentUserContext.UserId`'ye eşitse. Kendi koltuğunu okumak zaten anahtar istemez (`OrganizationSeatsController.Get`).
  `isCurrentUser` alanına **bakılmaz**: uzak kalemde onu modül yazar ve köprü denetlemez (`HttpWorkItemProvider.cs:189`,
  `258-263`).
- Koltuğu olmayan, çözülemeyen ya da kimliği Platform kullanıcısı olmayan kişide alan **yoktur**; etikete kimlik ya da
  kişi adı yazılmaz.
- **Kime:** `Assignee`, `Requester` ve görev etkinliğinde aktör (yorumda `AuthorUserId`, olayda `ActorUserId`,
  `TaskWorkItemProvider.cs:2448-2467`). Bahsedilenler, beklenen kişi ve öteki kişi alanları kapsam dışıdır.
- **Etkinlikte anlamı:** kişinin bugünkü pozisyonudur, olay günündeki değil. Olay satırındaki ad da bugünkü adıyla
  çözülür; kişi terfi ettiyse eski olayda yeni pozisyonu görünür (OQ-3b).
- **Nerede:** yalnız `mine/page` ve `sources/...`. `mine` ve `{itemId}` pozisyon taşımaz ve ek okuma yapmaz.
- **Pozisyonu yalnız Platform yazar.** Uzak modülden gelen `position`, kalemdeki **bütün** `WorkItemPersonDto`
  alanlarında (atanan, talep eden, beklenen, teklif edilen, yanıtlayan, izleyen, bahsedilen, yükleyen, alt görev atananı,
  karar veren) ve `actorPosition` bütün etkinlik satırlarında toplayıcıda atılır; ardından uzak kalemin atananı ve talep
  edeni de yukarıdaki kuralla çözülür.
- **Okunamazsa kalem kaybolmaz:** koltuk ya da pozisyon okuması hata verir ya da `ProviderTimeout`'u aşarsa yanıt 200 ve
  kalemler pozisyonsuz döner, uyarı günlüğe yazılır (`WorkflowApprovalWorkItemProvider.cs:259-274` deseni).

**`updatedAt`.** Kaydın kendisinin son yazılma anı (aşağıdaki iki teknik yazma dışında); yorum ya da bağlantı eklenmesi
onu değiştirmez.

| Sağlayıcı | Değer | Dilim |
|---|---|---|
| `tasks` | `TaskItem.UpdatedAt ?? TaskItem.CreatedAt` | DL-1 |
| uzak | modül gönderirse o değer; göndermezse alan yok (sözleşme sürümü `1.0` kalır) | DL-1 |
| `workflow` | `ApprovalTask.UpdatedAt ?? ApprovalTask.CreatedAt` | DL-3 |
| `meetings` | `max(Meeting.UpdatedAt ?? Meeting.CreatedAt, MeetingAttendee.CreatedAt)` | DL-3 |

Davet satırının `UpdatedAt`'i kullanılmaz: davet yanıtı onu damgalamaz (`MeetingRepositories.cs:307-314`) ve yanıtlanan
davet zaten panodan düşer. Görev, onay ve toplantı yazma yolları damgalar (`TaskRepositories.cs:242`,
`WorkflowRepositories.cs:745`, `ReadVersionWrites.cs`); bu, gerçek depoyla testte ölçülür (AC-16a, AC-16b). Onayda iki
teknik yazma damgalamaz: `ScheduleEscalationLookAsync` ve `ResetEscalationLooksAsync` (`WorkflowRepositories.cs:705-712`,
`734-735`) yalnız yükseltme işinin sonraki bakış anını ve neden kodunu yazar. Bu bilerek böyle bırakılır: kullanıcı için
bir değişiklik değildir, `updatedAt` artmaz.

### 4.6 Tekil okuma kuralları

| `providerCode` | Kural | Kapı | Yoksa |
|---|---|---|---|
| `tasks` | mevcut görev okuma kuralı: `ITaskReadAccessPolicy` + aynı projeksiyon (`GetTaskWorkItemByIdHandler.cs:53-76`) | `Key(platform.tasks.read)` | 404 |
| `workflow` | kalem çağıranın onay panosunda: aktif durum (`WorkflowApprovalWorkItemProvider.cs:24-29`) + aday kontrolü (`WorkflowApprovalWorkItemProvider.cs:94`) | OQ-1; öneri `BoardParity` | 404 |
| `meetings` | kalem çağıranın davet panosunda: yanıt bekleyen davet, toplantı `Scheduled`, bugün ya da ileride (`MeetingWorkItemProvider.cs:61-80`) | OQ-2; öneri `Key(platform.meetings.read)` | 404 |
| bağlı ama okuyucusu yok (uzak) | okunmaz | — | 501 `WORK_ITEM_PROVIDER_NOT_READABLE` |
| bağlı değil | okunmaz | — | 404 `WORK_ITEM_PROVIDER_UNKNOWN` (mevcut kod) |

**Tek 404.** Kalem yok, başka kiracıda, okunamaz, kapı anahtarı yok — dördü de handler'daki tek yerden **aynı** 404'ü alır
(`WORK_ITEM_NOT_FOUND`; aynı ileti, gerekçe kodu ve gövde). Anahtar eksikliği 403 değildir: kalemin varlığı sızmaz. Mevcut
`{itemId}` ucu anahtarsıza 403 vermeye devam eder (`[HasPermission]`); iki ucun farkı yalnız budur.

**`MeetingEligibility.CanView` ayrıca çağrılmaz.** Yanıt bekleyen davetli zaten katılımcıdır ve `CanView` katılımcıya hep
"evet" der (`MeetingCommandHandlers.cs:63-64`); ikinci çağrı hiçbir testi kırmızıya çeviremezdi. Yerine kapsama testi
vardır (AC-11): panonun verdiği her davet üretimdeki `CanView`'den de geçer; o kural bir gün daralırsa test kırmızı olur.

**Platform aktörü** (`platform_admin`, `partner_admin`) bu uçlara ulaşamaz: kiracı rotası onu 403 ile çevirir
(`TenantResolutionMiddleware.cs:171-173`). Paket ona ayrı bir geçiş tanımlamaz; ret HTTP testiyle sabitlenir (AC-13).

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
  - `Providers/IWorkItemByIdReader.cs` (arayüz + `WorkItemReadGate`), `Providers/BoardWorkItemByIdReader.cs`
  - `Providers/WorkflowApprovalWorkItemProvider.cs` (yalnız `updatedAt`; DL-3, OQ-1 sonrası)
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Providers/TaskWorkItemProvider.cs`
  (DL-1: `updatedAt`; DL-4: etkinlik satırına aktör kimliği) ve `Features/Tasks/Providers/TaskWorkItemByIdReader.cs` (DL-3).
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Providers/MeetingWorkItemProvider.cs`
  (yalnız `updatedAt`; DL-3) — **XMC-001: Work Center sahibine sorulmadan dokunulmaz (OQ-2).**
- `services/Diten.Platform/src/Diten.Platform.Application/DependencyInjection.cs` (yeni servis ve okuyucu kayıtları).
- `services/Diten.Platform/src/Diten.Platform.API/Controllers/WorkItemsController.cs` (3 yeni eylem).
- `services/Diten.Platform/tests/Diten.Platform.Application.Tests/WorkAggregation/**` (yeni testler) ve
  `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Authorization/LoginOnlyEndpointGuardTests.cs`:
  `ExpectedLoginOnly` listesine iki satır (`WorkItemsController.GetMinePage` DL-1, `WorkItemsController.GetMineSummary`
  DL-2) ve `NamedExceptions`'a bir satır (`WorkItemsController.GetBySource` DL-3). Liste birebir karşılaştırılır
  (`LoginOnlyEndpointGuardTests.cs:211-225`); satır eklenmeden test kırmızıdır.
- **Yalnız kurucu çağrısı (DL-1):** `GetMyWorkItemsHandler`'ı dört parametreyle elle kuran dört test dosyası; döngü ortak
  toplayıcıya taşınınca kurucu değişirse derlenmeleri için: `services/Diten.Platform/tests/Diten.Platform.Application.Tests/`
  altında `Meetings/RelatedRecordsHttpTests.cs`, `Tasks/TaskInquiryHttpMongoTests.cs`, `Tasks/TaskPlanCalendarHttpMongoTests.cs`,
  `Tasks/TaskRequestHttpMongoTests.cs`. Beklentileri değişmez.
- Altın dosya testlerinde yalnız **sabit `CreatedAt`** (bugün verilmiyor; varsayılanı `UtcNow`, `BaseEntity.cs:6` —
  `updatedAt` her koşuda değişir, test kalıcı kırmızı kalırdı):
  - DL-1: `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Meetings/TaskProviderContractGoldenTests.cs`
    (`TaskItem`, `:114-123`)
  - DL-3: `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Meetings/MeetingInviteProviderContractGoldenTests.cs`
    (`Meeting` ve iki `MeetingAttendee`, `:87-107`)
- Ortak eşitlik tablosu `services/Diten.Platform/tests/Diten.Platform.Application.Tests/WorkAggregation/Fixtures/work-item-tab-cases.json`
  ve onu okuyan Web testi `frontend/Diten.Web/tests/wcn-server-tab-parity.test.js` (yalnız test; ekran kodu değişmez).
- Sunucu testlerinin yazdığı altın dosyalar `frontend/Diten.Web/tests/fixtures/` altında: DL-1'de
  `task-provider-review-meeting-matrix.json` ve `task-inquiry-provider-projection.json` (bunun testi `CreatedAt`'i zaten
  sabitler, değişmez), DL-3'te `meeting-invite-provider-projection.json` yeniden üretilir; elle düzenlenmez.
- Belge: `execution/portfolio/delivery-capability-packs/DCP-004-provider-onboarding-note.md` §7.2'ye iki cümle:
  `updatedAt` gönderilebilir (isteğe bağlı); `tab`, `segment`, `position`, `actorPosition` gönderilmez, gelirse atılır
  — OQ-9, DL-1.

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
| MOD-0023 onay kalemi projeksiyonu (`WorkflowApprovalWorkItemProvider`) | main'de | genel okuyucu tüketir; OQ-1 |
| MOD-0357 toplantı daveti sağlayıcısı + `MeetingEligibility` | main'de | genel okuyucu tüketir; OQ-2, XMC-001 |
| MOD-0288 koltuk kuralı (`ITaskSeatDirectory.PrimarySeatsAsync`), `IPositionRepository` | main'de | tüketilir; OQ-3 |
| HTTP köprüsü (uzak sağlayıcılar) | main'de | yalnız liste/özet; tekil okuma yok |
| Ortak denetim (MOD-0021) | main'de | bu paket yazma komutu eklemez; okuma denetimi sınıfına girmez (§21) |
| Gateway catch-all `GET /api/v1/work-items/{everything}` | main'de | `ocelot.json:2055-2063` |

**Birleşme notu:** Work Center ekibinin yakında gelecek dört düzeltmesinden (`app.js` ≈3971, 4811, 4826, 7482; `quick-create.js`; `Tasks/form-page.js`; `TaskRepositories.cs` `ListByParentAsync` / `ListByParentsAsync`) eşlik testi (ekrandan yalnız `mock-data.js`'i okur) ve bu paketin `app.js` atıfları (en çok 849. satır) etkilenmez; yalnız `TaskRepositories.cs:242` atfı kayabilir, DL-1 başında yeniden ölçülür.

DL-1 ve DL-2'nin önkoşul engeli yok. OQ-1 ve OQ-2 yalnız DL-3'ü, OQ-3 yalnız DL-4'ü durdurur.

## 8. Runtime Constraints

- Servis: Platform (5057); dış erişim yalnız Gateway (5000) üzerinden (`AGENTS.md` §3). Yeni port yok.
- Rota biçimi `api/v1/work-items/...` (kebab-case, sürüm açık); yeni üst yol yok.
- Kiracı: her okuma depo katmanında kiracıya sınırlıdır (`TenantRepository<T>`, `WorkflowApprovalWorkItemProvider.cs:17-18`
  yorumu ve `:85`); kiracı token'dan gelir, istekten okunmaz. Kullanıcı kimliği `ICurrentUserContext`'ten gelir; yük
  (payload) ya da sorgu dizesi bir kullanıcı adlandıramaz.
- Silme yok; silinmiş (`IsDeleted`) kayıt sağlayıcı okumalarında zaten görünmez.
- **Maliyet:** sayfalı uç ve özet ucu her istekte bütün sağlayıcıları birer kez çağırır (bugünkü `mine` ile aynı
  maliyet); sayfalama yanıt boyutunu sınırlar, sağlayıcı maliyetini düşürmez. Sağlayıcılar sırayla çalışır (BL-303).
  Pozisyon, yeni uçlarda kiracının bütün koltuk atamalarını okuyan bir ek okuma getirir (`TaskSeatDirectory.cs:99-106`);
  bu maliyet kalem sayısıyla değil koltuk sayısıyla büyür.
- **Başarım eşiği (OQ-11 önerisi, AC-21):** aynı makinede, aynı test deposunda, 300 kurgu kalemle (200 görev, 50 onay,
  50 davet), **2 000 etkin koltuk ataması ve 500 pozisyonla** (kalemlerdeki kişiler koltukludur), 10 ısınma + 100 ardışık
  istek. Koltuk sayıları öneridir; gerçek kiracı büyüklüğü ölçülmedi. **Düzey:** handler (MediatR `Send`, gerçek Mongo
  deposu); HTTP ve serileştirme dahil değildir, çünkü `mine` 300, sayfa 25 kalem yazar ve fark eşiği gizlerdi. `mine/page`
  ve `mine/summary` p95'i, aynı koşudaki `mine` p95'inin 1,10 katını ya da 20 ms fazlasını (hangisi büyükse) aşmaz.
  `mine` için aynı sınır dilim öncesi sürüme göre uygulanır. DL-1, DL-2 ve DL-4 kapanışında ayrı ölçülür: DL-1'deki
  ölçüm pozisyon okumasını görmez.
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
│   ├── IWorkItemByIdReader.cs              (arayüz + WorkItemReadGate)
│   └── BoardWorkItemByIdReader.cs          (workflow + meetings)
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
— ortak eşitlik tablosunun (`work-item-tab-cases.json`) her satırını ekranın üretim koduna §4.1'deki işlemle verir
(`toPresentation` → `isTerminal` → `tab` / `segmentFor`) ve sunucu testinin beklediği sonucu doğrular. Test zorunludur ve
DL-1'dedir; `.github/workflows/web-js-tests.yml` onu her PR'da koşar. Ekranın üretim kodu (`mock-data.js`, `app.js`) değişmez.

## 12. Validation Rules

| Alan | Zorunlu | Kural | Hata |
|---|---|---|---|
| `tab` | hayır | `inbox · islerim · havuz · baslattiklarim · history` (büyük/küçük harf duyarsız, tek değer) | 400 `WORK_ITEM_FILTER_INVALID` |
| `status` | hayır | `Pending · InProgress · Waiting · Done · Cancelled` (tek değer) | 400 `WORK_ITEM_FILTER_INVALID` |
| `segment` | hayır | `aktif · bekleyen · planli`; yalnız `tab = islerim` ile (başka sekmeyle → 400) | 400 `WORK_ITEM_FILTER_INVALID` |
| `slaRiskOnly` | hayır | `true` ya da `false`; `true` → `slaState ∈ {overdue, due-soon}` | 400 `WORK_ITEM_FILTER_INVALID` |
| `dueBefore` | hayır | ISO 8601 an (saat dilimli); `DueAt < dueBefore`; `DueAt` boş kalem dışarıda | 400 `WORK_ITEM_FILTER_INVALID` |
| `pageSize` | hayır | 1…25, varsayılan 25 | 400 `WORK_ITEM_PAGE_SIZE_INVALID` |
| `cursor` | hayır | çözülebilir, sürümü bilinen, süzgeç + `scope` özeti istekle aynı | 400 `WORK_ITEM_CURSOR_INVALID` |
| `scope` | hayır | `mine` ile aynı bağlama. Kod yorumu tanınmayan değerin `Self` olduğunu söyler (`WorkItemsController.cs:78-82`); gerçekte ne döndüğü ölçülmedi, DL-1 testi bugünkü davranışı sabitler | `mine` ile aynı |
| `providerCode` (tekil) | evet | bağlı sağlayıcı kodu (büyük/küçük harf duyarsız) | 404 `WORK_ITEM_PROVIDER_UNKNOWN` |
| `itemId` (tekil) | evet | GUID (rota kısıtı) | 404 (rota eşleşmez) |

Süzgeçler VE ile birleşir. Bilinmeyen sorgu parametresi yok sayılır (ASP.NET varsayılanı). Parametreler dize olarak
bağlanır ve doğrulayıcıda çözülür; yoksa çerçeve kendi 400'ünü bizim gerekçe kodumuz olmadan döndürür. Kod
`WithErrorCode` ile verilir (`ValidationBehavior` → mevcut 400 biçimi).

## 13. Failure Path to Verify

- **Başka kiracının kalemi (tekil, her sağlayıcı)** — Beklenen: 404, kalemin hiç olmamasıyla bayt bayt aynı yanıt.
- **Var olan ama okunamayan kalem** (görevde okuma politikası hayır; onayda aday değil ya da karara bağlanmış; davette
  yanıt verilmiş, toplantı iptal ya da geçmiş) — aynı 404.
- **Kapı anahtarı olmayan çağıran** — yeni uçta aynı 404, okuyucu hiç çağrılmaz; mevcut `{itemId}` ucunda 403 (değişmez).
- **Kapısını beyan etmeyen okuyucu** — herkese 404, okuyucu çağrılmaz, hata günlüğü.
- **Bilinmeyen sağlayıcı** — 404 `WORK_ITEM_PROVIDER_UNKNOWN`; **bağlı ama okuyucusuz (uzak)** — 501
  `WORK_ITEM_PROVIDER_NOT_READABLE`.
- **Tekil okuyucu hata verir ya da süresi dolar** — 503 `WORK_ITEM_SOURCE_UNAVAILABLE`; asla 404 değil.
- **Koltuk / pozisyon okuması hata verir ya da süresi dolar** — 200, kalemler pozisyonsuz.
- **Geçersiz süzgeç / sayfa boyutu / imleç** — 400 ve ilgili gerekçe kodu; sağlayıcılar çağrılmaz.
- **Başka süzgeçle üretilmiş imleç** — 400 `WORK_ITEM_CURSOR_INVALID` (sessizce yanlış sayfa yok). **Biçimi geçerli,
  konumu değiştirilmiş imleç** — 200, çağıranın kendi listesinin başka yeri.
- **Bir sağlayıcı hata verir ya da süresi dolar** — sayfa ve özet 200 döner, `UnavailableSources` o sağlayıcıyı adlandırır
  (`TIMEOUT` / `ERROR` / `UNSUPPORTED_VERSION`); sayılar yalnız cevap verenlerden oluşur. Kaynak sonraki sayfada dönerse
  tur yine eksiktir (§4.3 eksik kaynak kuralı).
- **Çağıran isteği bırakır** — istek iptal edilir, kısmi pano uydurulmaz (mevcut WC-D3 kuralı korunur).
- **Eşzamanlılık:** salt okuma; sayfalar arası değişen kalem için kural §4.3.
- **Giriş yapmamış çağıran** — 401 (mevcut `[Authorize]`).
- **Kiracı kullanıcısı olmayan aktör** (`platform_admin`, `partner_admin`, aktörsüz token) — üç yeni uçta da 403 (mevcut
  `TenantResolutionMiddleware`).

## 14. Authorization Convention

- Denetleyici: `[ApiController] [Route("api/v1/work-items")] [Authorize]` (mevcut).
- `GET mine/page` ve `GET mine/summary`: `[LoginOnly("...")]` — `mine` ile aynı gerekçe (çağıran yalnız kendisini okur;
  ekip üyeliği organizasyon şemasının cevabıdır). Eylem düğmeleri bugünkü gibi kaynak modülün anahtarıyla hesaplanır
  (`GrantedActionPermissions`, `WorkItemsController.cs:274-300`); sayfa ve özet hiçbir yazma yetkisi vermez.
- `GET sources/{providerCode}/{itemId}`: `[HasPermission]` ve `[LoginOnly]` yok; kapı kaynağa göre handler'da, okumadan
  **önce** sorulur (§3.4, §4.6). `LoginOnlyEndpointGuardTests`'te adlı istisna: `"WorkItemsController.GetBySource"` +
  gerekçe.
- Mevcut `GET {itemId}`: değişmez (`[HasPermission(platform.tasks.read)]`).
- Yeni izin anahtarı yok; PKS-001 biçimi mevcut anahtarlarda korunur (`platform.{resource}.{action}`).
- Aktör tipi: yalnız `tenant_user`. Platform ve partner yöneticisi kiracı rotasında 403 alır (§4.6).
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

- [ ] AC-1 (zorunlu) — `WorkItemTabClassifier`, ortak eşitlik tablosundaki her satır için tablodaki sekme ve segmenti verir; tablo §4.1'in 6 satırının ve §4.2'nin 3 satırının her birini, 1. satırın iki kolunu ayrı ayrı (`normalizedStatus = Pending` + `taskLifecycle = Done` dahil) ve her sıra çakışmasını (ör. `initiator` + `Done`, `initiator` + `pendingClaim`) en az bir satırla kapsar.
- [ ] AC-2 (zorunlu) — `GET api/v1/work-items/mine` yanıtındaki her kalem `tab` taşır; `tab = islerim` olan her kalem `segment` taşır, diğerleri taşımaz; mevcut alanların adı, tipi ve değeri değişmez (serileştirme anlık görüntü testi). Yanlış `tab` ve `segment` gönderen uzak kalem sunucunun hesapladığı değerlerle döner.
- [ ] AC-3 (zorunlu) — `GET api/v1/work-items/mine/page` `pageSize` 1…25 kabul eder, varsayılan 25'tir; 0 ve 26 için 400 `WORK_ITEM_PAGE_SIZE_INVALID` döner ve hiçbir sağlayıcı çağrılmaz.
- [ ] AC-4 (zorunlu) — Bütün kaynaklar cevap verirken 60 kurgu kalemlik panoda `pageSize = 25` ile ardışık sayfalar 25 / 25 / 10 kalem verir; birleşimleri panonun tamamıdır, hiçbir kalem iki kez görünmez; aynı `dueAt`'e sahip en az 5 kalem §4.3'teki toplam sırayla dizilir; son sayfada `nextCursor` yoktur.
- [ ] AC-5 (zorunlu) — `tab`, `status`, `segment`, `slaRiskOnly`, `dueBefore` süzgeçlerinin her biri tek başına ve ikili birleşimde yalnız koşulu sağlayan kalemleri döndürür; geçersiz değer 400 `WORK_ITEM_FILTER_INVALID`.
- [ ] AC-6 (zorunlu) — Çözülemeyen, sürümü bilinmeyen ya da süzgeç + `scope` özeti isteğe uymayan imleç 400 `WORK_ITEM_CURSOR_INVALID` döner. Biçimi geçerli kalıp yalnız konumu değiştirilmiş imleç 200 döner ve yalnız çağıranın kendi kalemlerini içerir.
- [ ] AC-7 (zorunlu) — `GET api/v1/work-items/mine/summary` §4.4'e uyar: `inbox` ve `islerim`deki ertelenmiş kalem `Tabs`, `Segments`, `NormalizedStatuses` ve `SlaStates`'in hiçbirine girmez, yalnız `Snoozed`'a girer; §4.4'ün dört toplam eşitliği tutar; `Tabs[tab]`, aynı `scope`'la `mine/page?tab=` sayfalarının ertelenmemiş kalem toplamına eşittir. Pano her segmentte ve her SLA durumunda en az bir ertelenmiş, bir ertelenmemiş kalem ve `slaState` göndermeyen, kapanmamış bir uzak kalem içerir; bu kalem `SlaStates[no-sla]`'ya sayılır. Panoda sözlük dışı `slaState` gönderen, kapanmamış bir uzak kalem de vardır: `no-sla`'ya sayılır, `SlaStates` dört anahtardan başkasını taşımaz.
- [ ] AC-8a (zorunlu) — Bir sağlayıcı hata verdiğinde ya da süresi dolduğunda `mine/page` 200 döner ve o sayfanın `UnavailableSources`'ı onu doğru gerekçe koduyla adlandırır. Kaynak yalnız 1. sayfada düşüp 2. sayfada dönerse 1. sayfa onu adlandırır ve baştan okunan tur bütün kalemleri verir.
- [ ] AC-8b (zorunlu) — Aynı durumda `mine/summary` 200 döner, `UnavailableSources`'ı aynı biçimde doldurur ve yalnız cevap verenleri sayar.
- [ ] AC-9 (zorunlu) — `GET api/v1/work-items/sources/tasks/{id}`: okunabilir görev için 200 ve mevcut `GET api/v1/work-items/{id}` ile aynı gövde (yalnız yeni uçta `tab`, `segment`, DL-4'ten sonra `position`, `actorPosition` fazladır); okunamayan, olmayan ve başka kiracıdaki görev için iki uç da 404. **`platform.tasks.read` olmayan çağıran ayrı durumdur:** yeni uç olmayan kalemle bayt bayt aynı 404'ü verir ve okuyucu çağrılmaz; mevcut uç 403 vermeye devam eder.
- [ ] AC-10 (zorunlu) — `GET api/v1/work-items/sources/workflow/{id}`: çağıranın panosundaki aktif onay kalemi için 200 ve panodaki kalemle aynı projeksiyon; aday olmadığı, karara bağlanmış, olmayan ve başka kiracıdaki onay için bayt bayt aynı 404. Kapı OQ-1 kararına göre test edilir.
- [ ] AC-11 (zorunlu) — `GET api/v1/work-items/sources/meetings/{id}`: yanıt bekleyen davetli için 200 ve panodaki kalemle aynı projeksiyon; davetli olmayan, yanıt vermiş, iptal edilmiş toplantı, geçmiş toplantı, olmayan ve başka kiracıdaki toplantı için aynı 404. Panonun verdiği her davet üretimdeki `MeetingEligibility.CanView`'den (`hasReadAll = false`) geçer. Kapı OQ-2 kararına göre test edilir.
- [ ] AC-12 (zorunlu) — Uzak sağlayıcı kodu ile tekil okuma 501 `WORK_ITEM_PROVIDER_NOT_READABLE`, bağlı olmayan kod 404 `WORK_ITEM_PROVIDER_UNKNOWN` döner.
- [ ] AC-13a (zorunlu) — `mine/page` gerekçeli `[LoginOnly]` taşır ve `ExpectedLoginOnly` listesindedir; sıfır izinli kiracı kullanıcısı kendi sayfasını okur; `platform_admin`, `partner_admin` ve aktörsüz token 403 alır.
- [ ] AC-13b (zorunlu) — `mine/summary` için aynısı.
- [ ] AC-13c (zorunlu) — `GetBySource` `NamedExceptions`'tadır; aynı üç aktör 403 alır; mevcut `GetById` hâlâ `[HasPermission(platform.tasks.read)]` taşır. DI'da kayıtlı her okuyucu kapısını beyan eder; kapısız ya da boş anahtarlı test okuyucusu 404 alır ve çağrılmaz.
- [ ] AC-14 (zorunlu) — `mine/page` ve `sources/...` yanıtında, adı görünen (ya da `id`'si çağıranın kimliğine eşit olan) ve birincil koltuğu bulunan kişi `position` etiketi (`display`, pozisyonun adı) taşır. Adı görünmeyen, koltuğu olmayan ya da Platform kullanıcısı olmayan kişide alan JSON'da hiç yoktur; yanıtın hiçbir yerinde pozisyon kimliği yoktur. `isCurrentUser = true` gönderen ama `id`'si başkasına ait adsız uzak kişi pozisyon almaz. **Fikstür koşulu:** adsız atanan ile bu uzak kişi Platform kullanıcısıdır ve ikisinin de etkin birincil koltuğu ve pozisyonu vardır; yoksa S-28 ve S-37 yeşil kalır. Uzak modülün gönderdiği `position` (§4.5'teki on kişi alanının her birinde) ve `actorPosition` yanıta geçmez. `mine` ve `{itemId}` pozisyon taşımaz ve zenginleştirici için koltuk okumaz. Bir istekte zenginleştirici koltuk ve pozisyon depolarını en çok birer kez okur.
- [ ] AC-15 (zorunlu) — Görev etkinliğinde adı görünen ve koltuğu olan aktörün satırı `actorPosition` (bugünkü pozisyon) taşır; `actor` (ad) değişmez; `actorUserId` hiçbir yanıtta yoktur.
- [ ] AC-16a (zorunlu) — Görev kalemi `updatedAt` taşır, değeri §4.5'e uyar ve görev gerçek depo üzerinden yazılınca artar; uzak modülün gönderdiği `updatedAt` olduğu gibi geçer, göndermediğinde alan yoktur.
- [ ] AC-16b (zorunlu) — Onay ve toplantı kalemi için aynısı; toplantıdan sonra eklenen davette değer davetin oluşma anıdır.
- [ ] AC-17 (zorunlu) — Testlerin tamamı kurgu veriyle çalışır; test fikstürlerinde gerçek kiracı, kişi ya da kurum adı yoktur; hiçbir test canlı ortama bağlanmaz.
- [ ] AC-18 (zorunlu) — Work Center ekranının mevcut Web testleri (`frontend/Diten.Web/tests/wcn-*.test.js`, `workcenter-next-*.test.js`, `*-provider-contract-conformance.test.js`) test kodu değişmeden yeşildir (altın dosyalar yalnız `updatedAt` kadar değişebilir).
- [ ] AC-19 (zorunlu) — `ocelot.json`, `services/Diten.AuthService/**` ve `frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/**` diff'te yoktur.
- [ ] AC-20 (zorunlu) — `wcn-server-tab-parity.test.js`, AC-1 ile **aynı dosyadaki** her satır için ekranın üretim kodunun §4.1'deki işlemle aynı sekme ve segmenti verdiğini doğrular ve PR'ın `web-js-tests` işinde yeşildir. Tablo boşsa ya da okunamazsa test kırmızıdır.
- [ ] AC-21 (zorunlu) — Bir `mine/page` ya da `mine/summary` isteği her sağlayıcıyı tam bir kez çağırır (testle); §8'deki başarım eşiği DL-1, DL-2 ve DL-4 kapanışında ölçülür ve tutar (ölçüm kaydı).
- [ ] AC-22 (zorunlu) — Tekil okuyucu hata verirse ya da `ProviderTimeout`'u aşarsa yanıt 503 `WORK_ITEM_SOURCE_UNAVAILABLE`'dır, 404 değildir; çağıranın kendi iptali 503'e çevrilmez.
- [ ] AC-23 (zorunlu) — Koltuk ya da pozisyon okuması hata verir ya da süresini aşarsa `mine/page` ve tekil okuma 200 döner, bütün kalemler gelir, `position` ve `actorPosition` yoktur.

## 17. Test Expectations

- Birim: sınıflandırıcı (tablo güdümlü), imleç (kodla/çöz, bozuk, oynanmış konum), sayfa (keyset, kaynak düşmesi), özet
  (sayım ve toplam eşitlikleri), zenginleştirici (ad koşulu, tek okuma turu, hata), okuyucu kapısı.
- HTTP: `WorkItemsForEveryTenantUserHttpTests` deseniyle (sıfır izinli kiracı kullanıcısı) sayfalı uç, özet ucu ve
  tekil okuma; aktör reddi testine (`A_non_tenant_or_missing_actor_type_is_refused_on_every_work_item_route`) yeni yollar.
- Gerçek depo (`MongoIntegrationHarness`): iki kiracılı veriyle tekil okumanın kiracılar arası 404'ü (görev, onay,
  toplantı) ve `UpdatedAt` damgası. Sahte depo bu ikisini ölçemez. **Fikstür koşulu (AC-9…AC-11):** öteki kiracının
  kaydı çağıranın **aynı kullanıcı kimliğini** taşır (görevde atanan, onayda aday, davette yanıt bekleyen davetli) ve
  kiracı dışındaki bütün okuma koşullarını sağlar; yoksa 404'ü kiracı süzgeci değil kimlik koşulu verir ve S-15 yeşil kalır.
- Serileştirme: `WorkItemProjectionSerializationTests` genişler — yeni alanlar boşken JSON'da yoktur; dolu iken adları
  camelCase'tir.
- Yetki: `LoginOnlyEndpointGuardTests` (iki liste satırı, bir adlı istisna).
- Web: `wcn-server-tab-parity.test.js` (zorunlu, DL-1). Yerelde vitest çalışmıyorsa PR'ın `web-js-tests` işi kanıttır;
  S-31'in kırmızısı da orada ya da vitest'i çalışan bir ortamda alınır.
- Build: `services/Diten.Platform` çözümü PASS; Platform testleri `DITEN_TEST_MONGOD` ortamıyla.
- RESX: yeni kullanıcı metni yok → RESX değişmez (parite etkilenmez).
- Tarayıcı dumanı (smoke): ekran değişmediği için zorunlu değil; AC-18 Web testleri yeterli. Sunucu uçları için yerel
  Gateway üzerinden üç uç çağrısı (kurgu kullanıcıyla) kanıt olarak eklenir.

### 17.1 Sabotaj → onu yakalayan test

| # | Sabotaj (üretim kodunda, geçici) | Kırmızıya dönmesi gereken test | Dilim |
|---|---|---|---|
| S-1 | Sekme kuralında 1. ve 2. satırın sırası değiştirilir | AC-1 satırı `initiator` + `Done` | DL-1 |
| S-2 | 5. satırdan `inquiry` çıkarılır | AC-1 satırı `inquiry` + `Pending` | DL-1 |
| S-3 | Sayfa sıralamasından eşitlik kırıcı kaldırılır | AC-4 (aynı `dueAt`'li kalemler) | DL-1 |
| S-4 | `pageSize` üst sınırı 25 yerine 26 yapılır | AC-3 | DL-1 |
| S-5 | İmleçteki süzgeç özeti denetimi kaldırılır | AC-6 | DL-1 |
| S-6 | Özette ertelenmiş kalem rozete sayılır | AC-7 | DL-2 |
| S-7 | Toplayıcıda sağlayıcı `try` bloğu kaldırılır | AC-8a (DL-1), AC-8b (DL-2) | DL-1, DL-2 |
| S-8 | `WorkflowApprovalWorkItemProvider.IsCandidateAsync` hep `true` döner | AC-10 (aday olmayan → 200 olur) | DL-3 |
| S-9 | `ListPendingByUserIdAsync`'ten `Pending` koşulu çıkarılır | AC-11 (yanıt vermiş davetli → 200 olur; gerçek depo) | DL-3 |
| S-10 | Handler'daki kapı sorusu kaldırılır | AC-9 (anahtarsız çağıran → 200 olur) | DL-3 |
| S-11 | Okunamayan kalem için farklı ileti döner | AC-9 / AC-10 / AC-11 bayt eşitliği | DL-3 |
| S-12 | `mine/page`'den (DL-2'de `mine/summary`'den) `[LoginOnly]` kaldırılır | AC-13a, AC-13b | DL-1, DL-2 |
| S-13 | Zenginleştirici koltuksuz kişiye kimliği etiket olarak yazar | AC-14 | DL-4 |
| S-14 | Zenginleştirici kişi başına koltuk okur | AC-14 (okuma sayacı) | DL-4 |
| S-15 | Üretimdeki `TenantRepository.ExecutionFilter`'dan `TenantId` koşulu çıkarılır (`services/Diten.Platform.Common/src/Diten.Platform.Common/Persistence/Repositories.cs:75-79`) | kiracılar arası 404, gerçek depo (AC-9…AC-11; öteki kiracının kaydı aynı kullanıcı kimliğiyle, §17) | DL-3 |
| S-16 | Toplayıcı `tab`'ı yalnız görev kalemlerine yazar; sonra ayrıca dolu gelen `tab` / `segment`'e dokunmaz | AC-2 (toplantı / onay / uzak kalemde `tab` yok; uzak kalemin yanlış değeri kalır) | DL-1 |
| S-17 | Yeni alanlardan `WhenWritingNull` kaldırılır | AC-2 serileştirme anlık görüntüsü | DL-1 |
| S-18 | `dueBefore` `<` yerine `<=` ile uygulanır; `slaRiskOnly` `on-track`'i de alır | AC-5 sınır durumları | DL-1 |
| S-19 | Okuyucusuz bağlı sağlayıcı 404 döner | AC-12 (501 beklenir) | DL-3 |
| S-20 | `ActorPosition` aktörün değil okuyucunun koltuğundan çözülür; `ActorUserId`'den `[JsonIgnore]` kaldırılır | AC-15 | DL-4 |
| S-21 | Toplantı `updatedAt`'i yalnız `Meeting`'ten alınır | AC-16b (sonradan eklenen davet) | DL-3 |
| S-22 | `Segments` ve `SlaStates` ertelenmişi de sayar | AC-7 toplam eşitlikleri | DL-2 |
| S-23 | `UnavailableSources` yalnız son sayfada doldurulur | AC-8a (1. sayfada düşen kaynak) | DL-1 |
| S-24 | `ActionableStatuses`'a `Approved` eklenir | AC-10 (karara bağlanmış onay → 200 olur) | DL-3 |
| S-25 | Davet panosundan `Scheduled` koşulu, sonra ayrıca tarih koşulu çıkarılır | AC-11 (iptal edilmiş; geçmiş toplantı) | DL-3 |
| S-26 | Beyansız kapı `BoardParity` sayılır | AC-13c (kapısız test okuyucusu çağrılır) | DL-3 |
| S-27 | `CanView` yalnız düzenleyene "evet" der | AC-11 kapsama testi | DL-3 |
| S-28 | Zenginleştiriciden "ad yoksa pozisyon yok" koşulu çıkarılır | AC-14 (adsız atanan pozisyon alır) | DL-4 |
| S-29 | Uzak kalemin gönderdiği `position` hiç atılmaz; sonra ayrıca yalnız `Assignee` ve `Requester`'da atılır | AC-14 (on alanın her biri) | DL-4 |
| S-30 | Görev `updatedAt`'i `CreatedAt`'ten alınır | AC-16a | DL-1 |
| S-31 | **Ekranda** `isTerminal`'ın `lifecycle` kolu, sonra ayrıca `tabFor`'dan `inquiry` çıkarılır (`mock-data.js`) | AC-20 (Web testi) | DL-1 |
| S-32 | Tekil okuyucunun hatası 404'e çevrilir | AC-22 | DL-3 |
| S-33 | Zenginleştiricinin hata yakalaması kaldırılır | AC-23 | DL-4 |
| S-34 | Sayfa handler'ı toplayıcıyı iki kez çağırır | AC-21 (çağrı sayacı) | DL-1 |
| S-35 | `IsRefusedTenantActor` hep `false` döner | AC-13a, AC-13b, AC-13c | DL-1, DL-2, DL-3 |
| S-36 | Özet, boş ya da sözlük dışı `slaState`'li kalemi atlar; ya da sözlük dışı değeri beşinci anahtar olarak yazar (üçü ayrı) | AC-7 (`Σ SlaStates` eşitliği, `no-sla` sayısı, dört anahtar) | DL-2 |
| S-37 | Çağıran istisnası `id` eşitliği yerine `isCurrentUser` alanından okunur | AC-14 (yanlış işaretli adsız uzak kişi) | DL-4 |

Kabul maddesi ↔ kanıt (testi olmayan maddeler):

| AC | Kanıt |
|---|---|
| AC-17 | test fikstürlerinde ad taraması (kurgu ad listesi dışında kişi / kurum adı yok); bağlantı dizesi yalnız `DITEN_TEST_MONGOD` |
| AC-18 | `frontend/Diten.Web` Web test koşusu (vitest çalışmıyorsa CI sonucu); negatif kanıt: ekran dosyası diff'te yok (AC-19) |
| AC-19 | `git diff --name-only origin/main...HEAD` çıktısı; üç korunan yol 0 satır |
| AC-21 (süre kolu) | ölçüm kaydı: makine, sürüm, kalem / koltuk ataması / pozisyon sayısı, ölçüm düzeyi (handler), `mine` / `mine/page` / `mine/summary` p50 ve p95. Çağrı sayısı kolu testtir (S-34) |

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
- [x] OQ-0 kimlik adı kararı (2026-12-21: `MOD-0024-FU01`)
- [ ] DL-3'ten önce: OQ-1, OQ-2 Work Center sahibinin cevabı (DL-1 ve DL-2'yi durdurmaz)
- [ ] DL-4'ten önce: OQ-3 Work Center sahibi ve MOD-0288 sahibinin cevabı (DL-1 ve DL-2'yi durdurmaz)
- [x] OQ-10 onaylayan: `GMG-ERP` (K3), sahip kararı 2026-12-21
- [ ] Sırayla: bu metnin incelemesi UYGUN → künye `ready-for-dev` → o sürümün incelemesi (CT-APR-02) → onay satırı (CT-APR-01; notu başlıktaki metin)
- [x] Sayfa yardımı: yeni sayfa yok → UXH-001 metni gerekmez; tur yok

## 19. Implementation Notes

### 19.1 Uygulama sırası

1. DL-1: toplayıcıyı çıkar (`GetMyWorkItemsHandler` aynı testlerle yeşil kalır — davranış değişmez) → sınıflandırıcı +
   eşitlik tablosu + sunucu ve Web testi + `tab` / `segment` → görev `updatedAt`'i → sayfalı uç, imleç, süzgeçler →
   başarım ölçümü.
2. DL-2: özet ucu → başarım ölçümü.
3. **Dur.** İlk onay burada biter. DL-3, OQ-1 ve OQ-2; DL-4, OQ-3 cevaplanıp pakete işlenmeden ve yeni paket sürümü
   incelenip onaylanmadan başlatılamaz.
4. DL-3: okuyucu dikişi ve kapı → görev, onay, davet okuyucuları → onay ve toplantı `updatedAt`'i.
5. DL-4: pozisyon zenginleştirici → başarım ölçümü. DL-3'ün tekil ucuna da uygulanır; DL-3 yoksa yalnız sayfalı uca.

### 19.2 Kararlar (CT önerisi; taslak)

- **K-FU01-1 Geriye uyum:** mevcut uçlar şekil değiştirmez; yeni alt kaynaklar aynı v1 ailesinde. Gerekçe §15.
- **K-FU01-2 Tek kural, sunucuda:** sınıflandırıcı tek yerde; ekranın kopyası geçiş adımına kadar yaşar ve eşitlik
  tablosu iki kopyanın ayrışmasını yakalar.
- **K-FU01-3 Bellekte keyset sayfalama:** sağlayıcı sayfalaması 4 sağlayıcıda 4 ayrı değişiklik olurdu; bugünkü toplayıcı
  zaten bütün listeyi topluyor.
- **K-FU01-4 Tekil okuma için en dar kural:** onay ve davette kalem panodan alınır; tekil okuma hiçbir zaman panonun
  gösterdiğinden fazlasını göstermez ve kural ikinci kez yazılmaz.
- **K-FU01-5 Ad kalır, rol eklenir:** ad kaldırmak ekranı bozardı; rol isteyen tüketici adı kendi katmanında düşürür.
- **K-FU01-6 Pozisyon yalnız yeni uçlarda:** ekranın bugün kullandığı uçlara ne ek okuma ne ek kişi bilgisi gelir.

### 19.3 Ön değerlendirmeyle karşılaştırma (ölçülen farklar)

| # | Ön değerlendirmedeki ifade | Kodda ölçülen |
|---|---|---|
| Ö-1 | "Planned" durumu tarayıcıda hesaplanır | Gerçek kalemde `planli` segmenti sunucunun gönderdiği `taskLifecycle = "Planned"`dan gelir (`TaskWorkItemProvider.cs:1183`, `TaskEnums.cs:16-25`); tarayıcının `personal.plannedDate` kolu yalnız fikstürde çalışır (§4.2) |
| Ö-2 | Dış tüketicinin durum sözlüğü normalize durumla uyuşmuyor | O sözlük normalize duruma değil **segment** eksenine (`aktif · bekleyen · planli`) karşılık gelir; bu yüzden pakette hem `status` hem `segment` süzgeci var |
| Ö-3 | `work-items/mine` ve `work-items/{id}` değişen uçlar | İkisi de değişmez; değişmeleri mevcut ekranı ve `{id}`'nin yetki niteliğini bozardı. Yeni alt uçlar eklenir (§15) |
| Ö-4 | Tekil okuma yalnız kimlikle genişletilir | Kimlik sağlayıcıya göre farklı varlıktır (§3.4); `providerCode` gerekir |
| Ö-5 | Özet sayılar ekranda sayılır | Doğru; ama rozet ertelenmiş kalemi saymaz (`app.js:760-762`) — sunucu özeti bunu taşımalı |
| Ö-6 | Onay kaleminin tekil okuma kuralı | MOD-0023'ün kendi tekil onay okuması yok; kendi listesi `platform.workflow.instances.view` ister (`WorkflowDefinitionsController.cs:143-149`), Work Center ise aynı kalemi anahtarsız gösterir → OQ-1 |
| Ö-7 | Satır atıfları | Küçük kaymalar: `tabFor` 231-246, `segmentFor` 247-251, `Summary` 581-582 (25dc6b7e5) |
| Ö-8 | Kimlik "MOD-0024-FU?? (aday)" | `MOD-0024-FU01` verildi (ilk taslaktaki `MOD-0024-WC2`, DCP-004'teki WC-2 çalışma zamanı dikişiyle çakışıyordu) → OQ-0 çözüldü |

Kodda bulunan, bu paketin düzeltmediği eski yorumlar (bilgi): `GetMyWorkItemsQuery.cs:11` "Permission:
platform.work-aggregation.inbox.view" der, uç ise `[LoginOnly]`; `WorkAggregationModels.cs:229-230` "Platform has no
user-directory seam" der, oysa sağlayıcılar adı `IUserDisplayNameResolver` ile çözer (`MeetingWorkItemProvider.cs:167`).
Kod dilimi bu iki yorumu doğrular (yalnız yorum, davranış yok).

### 19.4 Plan kaynağı

Bu modülün plan satırı bu oturumda verilmedi (plan dosyası depoda değildir): `plan satırı yok`, `plan kimliği yok`.

### 19.5 İnceleme bulguları (tur 2 ve tur 3 → bu sürüm)

Kayıt: `docs/records/reviews/MOD-0024-FU01/2026-12-25-a3599958.md`.

| Bulgu | Kapanış | Yer |
|---|---|---|
| F-17 | İki altın dosya testi sabit `CreatedAt` için Repo Scope'ta, dilimiyle | §5 |
| F-18 | Onay kartı DL-3, DL-4 ve OQ-1…OQ-3'ü gösterir, DL-1 ve DL-2'yi göstermez; onay satırı notunun metni yazıldı | başlık, Teslim dilimleri, OQ tablosu |
| F-19 | Boş `slaState` özette `no-sla` | §4.4, AC-7, S-36 |
| F-20 | İstisna `id` eşitliğiyle; silme on kişi alanının hepsinde | §4.5, AC-14, S-29, S-37 |
| F-21 | Koltuk ve pozisyon sayısı, ölçüm düzeyi | §8, §17.1 kanıt tablosu, OQ-11 |
| F-22 | İki teknik yazma `updatedAt`'i değiştirmez | §4.5 |
| F-23 | Uzak kalemin yanlış `tab` / `segment` değeri ezilir | AC-2, S-16 |
| F-24 | Öteki kiracının kaydı aynı kullanıcı kimliğini taşır | §17, S-15 |
| F-25 | Sıra: inceleme → `ready-for-dev` → o sürümün incelemesi → onay satırı | başlık, §18 |
| F-26 | Repo Scope'a yalnız kurucu çağrısı için dört test dosyası (DL-1) | §5 |
| F-27 | Sözlük dışı `slaState` `no-sla` sayılır; ekranla bilinen fark | §4.4, AC-7, S-36 |
| F-28 | AC-14 fikstüründe iki adsız kişinin etkin koltuğu var | AC-14 |
| F-29 | Dilim tablosunda DL-1 ve DL-3'ün alan bölümleri | Teslim dilimleri |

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
| OQ-0 | Kimlik adı: ilk taslaktaki `MOD-0024-WC2`, DCP-004'teki "WC-2" (çalışma zamanı / SLA dikişi) ile çakışıyordu | `MOD-0024-FU01` | paket sahibi | **Çözüldü — sahip kararı 2026-12-21** |
| OQ-1 | Onay kaleminin tekil okuması ayrıca anahtar istesin mi (`platform.workflow.instances.view`)? Work Center aynı kalemi listede anahtarsız gösteriyor; modülün kendi listesi anahtar istiyor. Ayrıca `WorkflowApprovalWorkItemProvider.cs`'e `updatedAt` satırı izni | hayır: listede gören tekil de okur (`BoardParity`); aday kuralı her durumda geçerli. Satır izni: evet | Work Center sahibi | **açık karar — DL-3 başlatılamaz** |
| OQ-2 | Toplantı davetinin tekil okuması `platform.meetings.read` istesin mi? Ayrıca `MeetingWorkItemProvider.cs`'e `updatedAt` satırı izni (XMC-001) | evet: modülün kendi tekil okuması bu anahtarı istiyor (`MeetingsController.cs:54-56`), davete yanıt da onsuz verilemiyor. Satır izni: evet | Work Center sahibi | **açık karar — DL-3 başlatılamaz** |
| OQ-3 | Başkasının pozisyonu. (a) Başkasının koltuğunu okumak bugün `platform.organization-seats.read` ister (`OrganizationSeats.cs:31-35`); yeni uçlar pozisyonun **adını** bu anahtar olmadan gösterecek. (b) Etkinlikte eski olayın yanında kişinin **bugünkü** pozisyonu görünecek | (a) evet, yalnız kalemde adı görünen kişi için; ad yoksa pozisyon da yok, pozisyon kimliği hiç gitmez, koltuk listesi açılmaz. (b) evet, "bugünkü pozisyon" diye belgelenir; istenmezse `actorPosition` (AC-15, S-20) çıkar | Work Center sahibi + MOD-0288 sahibi | **açık karar — DL-4 başlatılamaz** |
| OQ-4 | Pozisyon etiketi: `Position.Name` mı, `JobTitle` mı | `Name` (her pozisyonda zorunlu; `JobTitle` boş olabilir) | Work Center sahibi | açık (DL-4 ile) |
| OQ-5 | `planli` segmenti üst düzey `plannedDate`'i de saysın mı | hayır: bugünkü gerçek davranış taşınır; değişecekse ekran ve sunucu birlikte, ayrı işte değişir | Work Center sahibi | açık (DL-1'i durdurmaz) |
| OQ-6 | Özet ertelemede "bugün": sunucu UTC anı, ekran yerel gün | sunucu kuralı kalır: `snoozedUntil` dolu = ertelenmiş (süresi geçeni sağlayıcı zaten düşürür); ekranla tek fark, süre dolduktan sonra yenilenmemiş açık sayfadır | paket sahibi | açık (DL-2'yi durdurmaz) |
| OQ-7 | Takvim penceresi 42 gün; daha uzun pencere isteği | bu pakette değişmez; gerçek bir istek gelirse ayrı iş | Work Center sahibi | açık (dilim durdurmaz) |
| OQ-8 | Ekranın sunucu sekmesine geçişinin zamanı | DL-1 ve DL-2 main'e girip eşitlik testi en az bir sürüm yeşil kaldıktan sonra, ayrı onayla | Work Center sahibi | açık (dilim durdurmaz) |
| OQ-9 | DCP-004 sağlayıcı katılım notuna ek: uzak modül ne gönderebilir | `updatedAt` isteğe bağlı gönderilir; `tab`, `segment`, `position`, `actorPosition` gönderilmez, gelirse atılır. DL-1 dalında iki cümle | paket sahibi | açık (DL-1'i durdurmaz) |
| OQ-10 | Onaylayan kişi (paketi yazmamış, `high: evet`) | `GMG-ERP` (K3) | paket sahibi | **Çözüldü — sahip kararı 2026-12-21** |
| OQ-11 | Sayfa ve özet için başarım eşiği (her istek bütün sağlayıcıları çağırır) | §8 eşiği: 300 kurgu kalem, 2 000 koltuk ataması ve 500 pozisyonla, handler düzeyinde p95 ≤ aynı koşudaki `mine` p95'inin 1,10 katı ya da +20 ms (hangisi büyükse); AC-21 ile DL-1, DL-2 ve DL-4 kapanışında ölçülür | paket sahibi | açık (öneri AC-21'e bağlı) |
| OQ-12 | Kurgu verili deneme kiracısı ve tohum | bu paket yalnız kendi test fikstürünü kurar (AC-21'in §8'deki kalem, koltuk ve pozisyonları dahil); deneme kiracısı ayrı iş | paket sahibi | açık (dilim durdurmaz) |

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek: ortak toplayıcı, sunucu sekme/segment sınıflandırıcısı, görev `updatedAt`'i ve sayfalı liste ucu (AC-1…AC-6, AC-8a, AC-13a, AC-16a, AC-17…AC-21; S-1…S-5, S-7, S-12, S-16…S-18, S-23, S-30, S-31, S-34, S-35) — önkoşul soru yok | Eklemeli alanlar, Pozisyon ve son değişiklik alanları, Sekme ve segment sınıflandırıcısı, Sayfalı liste ucu, Sekme kuralı (karar tablosu), Segment kuralı, Sıralama ve imleçli sayfalama, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Özet ucu (AC-7, AC-8b, AC-13b, AC-17, AC-19, AC-21; S-6, S-7, S-12, S-22, S-35, S-36) — DL-1'e dayanır; önkoşul soru yok | Özet ucu, Özet sayım kuralı, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | **Açık karar: OQ-1 ve OQ-2 cevaplanmadan başlatılamaz.** Kaynağa göre tekil okuma, onay ve toplantı `updatedAt`'i (AC-9…AC-12, AC-13c, AC-16b, AC-17…AC-19, AC-22; S-8…S-11, S-15, S-19, S-21, S-24…S-27, S-32, S-35) — DL-1'e dayanır | Pozisyon ve son değişiklik alanları, Tekil okuma ucu, Tekil okuma kuralları, Authorization Convention, Failure Path to Verify, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | **Açık karar: OQ-3 cevaplanmadan başlatılamaz.** Yeni uçlarda pozisyon (AC-14, AC-15, AC-17…AC-19, AC-21, AC-23; S-13, S-14, S-20, S-28, S-29, S-33, S-37) — DL-1'e dayanır | Eklemeli alanlar, Pozisyon ve son değişiklik alanları, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |

"Eklemeli alanlar" ve "Pozisyon ve son değişiklik alanları" bölümleri üç dilime bölünür: DL-1 yalnız `tab`, `segment` ve görev
`updatedAt`'ini; DL-3 yalnız onay ve toplantı `updatedAt`'ini; DL-4 yalnız pozisyon alanlarını yazar.
