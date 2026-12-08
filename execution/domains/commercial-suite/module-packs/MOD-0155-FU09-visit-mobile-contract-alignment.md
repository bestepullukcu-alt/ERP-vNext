---
id: MOD-0155-FU09
name: Visit Mobile Contract Alignment
parent: MOD-0155
parent_name: Field Sales / Visit Planning
siblings: MOD-0155-FU01 (Planned Visit) · MOD-0155-FU02 (Visit Report) · MOD-0155-FU08 (Work Center Visit Provider) · MOD-0155-FU03 / FU04 / FU05 / FU06 / FU06B / FU07
domain: commercial-suite
service: Diten.CrmService
frontend: none (Web görünümü ve JS değişmez — §11)
shell: none
golden_reference: none (yeni ya da değişen ekran yok; dokuz küçük sunucu kuralı ve sözleşme eki — Golden DataTable yüzeyi değil, `verify_datatable_page` gerekmez)
data_mode: n/a (liste ekranı yok)
entity_base: n/a (yeni entity yok; dokunulan kayıtlar mevcut EntityBase türleri — PlannedVisit, VisitExecution, VisitReport, VisitNotificationSettings)
status: draft
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0155-fu09-visit-mobile-contract-alignment
started: 2026-12-07
target: TBD (sahip onayı + CT-APR-02 bağımsız inceleme + ready-for-dev geçişi sonrası; birleşme FU08 ve MOD-0162-FU06'dan sonra — K-FC-16)
form_field_count: 0
decision_ids: [K-FC-1, K-FC-2, K-FC-3, K-FC-4, K-FC-5, K-FC-6, K-FC-7, K-FC-12, K-FC-13, K-FC-16, K-FU09-1, K-FU09-2, K-FU09-3, K-FU09-4]
predecessor: MOD-0155-FU01 (PlannedVisit, onay, iptal) · MOD-0155-FU02 (rapor, 48 saat kuralı, VisitWorkStatus) · WP-VW-W3 / W3E (yürütme, konum, fotoğraf, QR) · WP-VW-W4 (rapor v2, rakip kullanımı) · WP-VW-W5 (bildirim ayarı)
consumers: mobil uygulamalar (Android, iOS — Cihan'ın ekibi) · Web (değişmeden; yalnız eklemeli alanları görür)
dependencies:
  - MOD-0155 (parent — saha ziyaret kayıt sistemi)
  - MOD-0155-FU01 / FU02 / WP-VW-W3 / W4 / W5 (ZORUNLU ÖNCÜL — bu FU onların kurallarını daraltır ya da eklemeli alan ekler; kaydı yeniden şekillendirmez)
  - MOD-0048 (Business Reference Data — §5-9 setlerinin yayımı Faz F işi; bu FU yalnız yayımlanmış seti okur)
  - MDM rakip ürün okuması (mevcut `GET api/mdm/competitor-products/{id}`; yeni MDM ucu YOK — 50 üstü toplu okuma dış bağımlılık, §18)
  - Platform tüketilebilir set listesi (`BusinessReferenceData:ConsumableSets`) — iki set kodunu FU09 kendisi ekler (K-FU09-3; XMC-001 sahip izni, Beste 2026-12-08; §5)
---

# MOD-0155-FU09 — Ziyaret mobil sözleşme hizalaması

> **⛔ TASLAK — KOD YETKİSİ YOKTUR (`runtime_code_allowed: false`).**
> Bu paket bir planlama + hazırlık belgesidir. `ready-for-dev` geçişi ve kod izni AYRI sahip kararıdır; önce CT-APR-02
> bağımsız inceleme, sonra CT-APR-01 onay satırı gerekir. `@orchestrator` bu paketle kod yazamaz.
>
> **Ne getirir (dört dilim, sekiz madde):** CRM mobil backend planının Faz C maddelerinden MOD-0155'e düşen sekizi
> (K-FC-1): uzaktan ziyarette konum ve başlangıç fotoğrafı muafiyeti (A20-9, §5-5), günü geçen ziyaretin onayına 409
> (§5-12), planlı ziyaret liste satırına `workStatus` / `reportDeadline` (A05-2.6), rapor listesinde tarih ve sayfa (P-4),
> rakip kullanımında "liste boşsa dönemde görülenler" + ad ve firma (P-3), rapor kodlarının referans setine karşı
> doğrulanması (§5-9), bildirim ayarında posta adresi maskesi (W5-1).
>
> **Kaynak:** sahip kararları K-FC-1…K-FC-17 (Beste, 2026-12-07;
> `docs/records/decisions/2026-12/crm-mobile-faz-c-owner-decisions-01.md`). Bu FU K-FC-2, 3, 4, 5, 6, 7, 12, 13 ve 16'nın
> sahibidir; kapsamı K-FC-1 çizer. Mobil cevap belgeleri: PR #508 (dal `docs/crm/mobile-backend-answers-2026-12-07-r2`,
> 8993d858e). Tüm kod atıfları `origin/main` 108e6137e'den ölçüldü (2026-12-07).

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0155-FU09 --name "Visit Mobile Contract Alignment" --parent MOD-0155` | çıkış 0, `OK MOD-0155-FU09: proven against Blueprint/registry.` | 108e6137e, 2026-12-07 |
| Önceki kullanım | `git log --all -S "MOD-0155-FU09"` boş; kimlik hiçbir dalda paket adı değil | ölçüldü |
| Mükerrer | Faz C araştırmasının keşif turu (`--discover` "visit execution", "remote visit", "visit report list", "competitor usage", "visit notification settings") yalnız aynı modülün paketlerini (`MOD-0155-FU02-visit-report.md`) ve Gateway üretici-tüketici eşleşmelerini buldu — mükerrer yok | araştırma, 108e6137e |

**Ev kararı (K-FC-1).** Sekiz madde MOD-0155'in kayıt sisteminde: planlı ziyaret (FU01), rapor (FU02), yürütme (W3),
rapor v2 (W4), bildirim (W5 — `sourceModule MOD-0155`). Ayrı FU, çünkü dördü de mobil sözleşmeyi değiştirir ve ayrı onay
döngüsü ister; FU01 / FU02'yi yeniden açmaz. MOD-0168 (ön sipariş) ve MOD-0149 (hesap sürümü, CRM 403 zarfı G8) maddeleri
kardeş paketlerdedir (MOD-0168-FU01, MOD-0149-FU01) ve bu paketin kapsamı DEĞİLDİR.

## 1. Module Summary

**Amaç.** Mobil uygulamanın (Cihan'ın ekibi) beklediği ziyaret sözleşmesini sahip kararlarıyla hizalamak: dört kural
sıkılaşır ya da gevşer, üç okuma ucu eklemeli parametre / alan alır, bir okuma ucu maskelenir.

**Hedef kullanıcı.** Saha temsilcisi (mobil ve Web), yönetici (rapor listesi, rakip kullanımı), kiracı yöneticisi
(bildirim ayarı).

**Kapasite özeti.**

| Madde | Bugün | Bu FU sonrası | Karar |
|---|---|---|---|
| A20-9 + §5-5 uzaktan başlatma | `kind=remote` konum ve fotoğraf kuralına türe bakmadan girer | uzak tür (`remote-visit`, `phone`, `digital-detailing`) + `remote` → konum ve fotoğraf muaf, `location.status = remote`; `field-visit` + `remote` → 409 | K-FC-2, K-FC-3 |
| §5-12 onay | günü geçmiş ziyaret onaylanır | planlanan gün < bugün (UTC) → 409 `visit_confirm_past_day` | K-FC-4 |
| A05-2.6 liste satırı | `workStatus` / `reportDeadline` yalnız ayrıntıda | `GET api/crm/planned-visits` satırında da | K-FC-5 |
| P-4 rapor listesi | tarih ve sayfa yok | `from` / `to` / `page` / `pageSize` isteğe bağlı; parametresiz istek bugünkü tam liste | K-FC-6 |
| P-3 rakip kullanımı | boş liste 400; satırda yalnız kimlik | boş liste → dönemde görülen rakipler (≤ 100); satıra ad + firma; < 5 hücre kuralı aynen | K-FC-7 |
| §5-9 rapor kodları | 80 karakter serbest metin | set yayımlıysa bilinmeyen kod 400; yayımlı değilse bugünkü gibi | K-FC-12 |
| W5-1 ayar okuması | PV / MSL adresi `.read` sahibine açık | `.settings.manage` olmayana `***@alan.com` | K-FC-13 |

**Yeni kullanıcı metni yok.** Mobil uygulama kodun kendi dilindeki metnini gösterir (`errors[]` içindeki mesaj
geliştiricinindir — mobil cevaplar soru 10); Web görünümü değişmez (§11). Kiracı modülünün 7 dil kuralı (en, tr, fr, es,
zh, ar, ru) bu yüzden yeni resx satırı doğurmaz; AC-36 bunu fark denetimiyle ölçer.

## 2. Ownership and Boundaries

**Kapsam içi (CRM — Beste):**
- Yürütme başlangıç kapısı: tür × `kind` kuralı, uzak muafiyet, yeni konum durumu ve sözleşme eki (§3.1).
- Planlı ziyaret onayına gün kuralı; liste satırına iki türetilmiş alan (§3.2).
- Rapor listesine tarih / sayfa; rakip kullanımına "hepsi" kipi + ad / firma (§3.3).
- v1 rapor gönderme ve düzeltmede `outcomeCode` / `itemType` set doğrulaması (§3.4).
- Bildirim ayarı okumasında adres maskesi (§3.5).
- Dokunulan üç mevcut yazma komutunun merkezi denetim bildirimi ve denetim defteri borcunun küçülmesi (§21).

**Kapsam dışı (açıkça):**
- Planlı ziyaret liste satırındaki `CampaignId` (`PlannedVisitModels.cs:30`) — ARCH GATE'e aykırı görünen bu alan **ayrı
  küçük iştir** (karar kaydı "Faz C dışında tutulan bulgu"); FU09 alanı ne ekler ne kaldırır ne gizler (AC-16 alan kümesini
  sabitler).
- MOD-0168 maddelerinin hepsi (seçici uçları A05-2.3, eczane geçmişi A05-2.3b, tekrar anahtarı W6-1, geri çekme W6-5) →
  MOD-0168-FU01.
- MOD-0149 maddeleri: hesap güncellemesinin yeni sürümü (K-FC-14) ve CRM 403 zarfı G8 (K-FC-15) → MOD-0149-FU01. FU09
  testleri 403'ü yalnız durum koduyla okur (G8 gövdeyi değiştirebilir).
- Gateway / `ocelot.json` değişikliği — gerekmez (§15).
- §5-9 referans setlerinin oluşturulması ve yayımı → Faz F, veri sahibi + MOD-0048. Mobilden değer listesi beklenir.
- MDM kodu (XMC-001) — 50 üstü toplu okuma gerekirse MDM sahibine sorulur (§18); FU09 MDM'ye dokunmaz.
- "Bugün"ün tanımı (UTC) — Faz G'de değişir (K-FC-4); FU09 bugünkü UTC kuralını kullanır.
- `.antigravity/**`, Web görünümleri / JS / resx, başka domain'ler.

**SoR sınırı.** Planlı ziyaret, yürütme, rapor ve bildirim ayarı CRM'de (MOD-0155) kalır. Rakip ürün kaydı MDM'de;
CRM yalnız okur. Referans setleri MOD-0048'de; CRM yalnız okur.

## 3. Owned Objects

**Yeni yazma komutu YOK.** Yeni uç YOK. Değişen her şey mevcut bir handler'ın kuralı, mevcut bir DTO'nun eklemeli alanı ya
da mevcut bir sorgunun eklemeli parametresidir. Üç mevcut yazma komutu merkezi denetim bildirimini kazanır (§21).

### 3.1 Başlangıç kuralları

| Tür | Ad | Değişiklik |
|---|---|---|
| Kapı | `VisitStartGate.PlanAsync` (`VisitQrCheck.cs:21-41`) | `kind` bilinen değerse ve `remote` ise planın `VisitType`'ı uzak türler kümesinde değilse 409 `visit_remote_not_allowed`. Kapı başlangıç ve QR ön kontrolünün ortak kapısıdır (`VisitQrCheck.cs:158`, `VisitExecutionCommandHandlers.cs:114`); iki uç aynı cevabı verir |
| Kural | `VisitExecutionRules` (yeni sabit) `RemoteExemptVisitTypes` = {`remote-visit`, `phone`, `digital-detailing`} | tür sabitleri `PlannedVisit.cs:403-414`; `event`, boş ve bilinmeyen tür bu kümede DEĞİL → `remote` ile 409 (K-FU09-1) |
| Handler | `StartVisitExecutionHandler` (`VisitExecutionCommandHandlers.cs:106-180`) | muaf uzak başlangıçta konum kuralı (`:138-144`) ve fotoğraf kuralı (`:170-175`) uygulanmaz; konum kaydı §4.1'deki gibi yazılır. Koordinat biçim denetimi (`:120-124`), QR (uzakta zaten `not_applicable`, `VisitQrVerifier.cs:67`) ve cihaz beyanı (`:164-168`) AYNEN |
| Sabit | `VisitLocationStatus.Remote = "remote"` + yeni `VisitLocationStatus.All` (`VisitExecution.cs:298-305`) | kapalı küme: `ok`, `far`, `missing`, `inaccurate`, `account_unknown`, `remote` |
| Sabit | `VisitExecutionErrorCodes.RemoteNotAllowed = "visit_remote_not_allowed"` (409) + `All`'a ekleme (`VisitExecutionContract.cs:22-73`) | mobil sözleşme `GET api/crm/visit-execution/contract` `errorCodes`'ta görür |
| DTO | `VisitExecutionContractDto` (`VisitExecutionModels.cs:104-131`) eklemeli `LocationStatuses` | sözleşme ucu `VisitLocationStatus.All`'u döner (`VisitExecutionQueryHandlers.cs:44-59` kalıbı) |

### 3.2 Planlı ziyaret

| Tür | Ad | Değişiklik |
|---|---|---|
| Handler | `ConfirmPlannedVisitHandler` (`ConfirmPlannedVisitHandler.cs:41-109`) | `TimeProvider` alır (bugün `DateTimeOffset.UtcNow`, `:102`); geçiş denetiminden (`:60-65`) sonra, sürüm ve rıza denetiminden (`:67-100`) ÖNCE: `PlannedDate < bugün (UTC)` → 409 `visit_confirm_past_day`. Ret hiçbir şey yazmaz (rıza kararı da yazılmaz) |
| Sabit | `VisitWorkspaceErrorCodes.ConfirmPastDay = "visit_confirm_past_day"` + `All` | emsal: iptalin `CancelPastDay` sabiti aynı dosyada (`VisitWorkspaceErrorCodes.cs:20`); kural iptalle aynı (`CancelPlannedVisitHandler.cs:93-103`) |
| Command | `ConfirmPlannedVisitCommand` | yalnız `ICentralAuditDeclaration` (yol b; §21) — davranış değişikliği handler'da |
| DTO | `PlannedVisitListItemDto` (`PlannedVisitModels.cs:11-45`) eklemeli `WorkStatus` (string?) ve `ReportDeadline` (DateTimeOffset?) | ayrıntıdaki alanlarla aynı ad ve anlam (`PlannedVisitModels.cs:104-108`); `ManagerAttention` EKLENMEZ (K-FC-5 iki alan sayar) |
| Handler | `ListPlannedVisitsHandler` (`ListPlannedVisitsHandler.cs:32-113`) | süzülmüş sayfa için raporları ve yürütmeleri BİRER toplu okumayla alır (`IVisitReportRepository.cs:29-30`, `IVisitExecutionRepository.cs:18-19`), durumu tek "şimdi" ile `VisitWorkStatus.Derive` ile türetir — takvim emsali `GetVisitCalendarHandler.cs:96-115` ve `:148-150` |

### 3.3 Rapor listesi ve rakip kullanımı

| Tür | Ad | Değişiklik |
|---|---|---|
| Query | `ListVisitReportsQuery` (`ListVisitReportsQuery.cs:8-12`) | eklemeli `From`, `To` (string, `yyyy-MM-dd`), `Page`, `PageSize` (int?) |
| Handler | `ListVisitReportsHandler` (`ListVisitReportsHandler.cs:29-74`) | kapsam süzgeci (`:40-48`) ÖNCE, tarih süzgeci, sonra (yalnız sayfa istenirse) sıralama ve sayfa; `TotalCount` = süzülmüş satır sayısı |
| Uç | `VisitReportController.List` (`VisitReportController.cs:45-54`) | dört eklemeli `[FromQuery]`; `[HasPermission(Perms.Read)]` aynen |
| Sabit | `VisitReportErrorCodes.ListQueryInvalid = "visit_report_list_query_invalid"` (400) + `All` | rapor sözleşmesi ucu yayımlar |
| Handler | `GetCompetitorUsageQuery` handler'ı (`VisitReportV2Handlers.cs:797-848`) | boş liste 400 yerine "hepsi" kipi (§4.3); her satıra `Name`, `Company`; DTO'ya `NamesResolved` |
| DTO | `CompetitorUsageItemDto` (`VisitReportV2Handlers.cs:55-56`) eklemeli `Name`, `Company` (string?); `CompetitorUsageDto` (`:58`) eklemeli `NamesResolved` (bool) | mevcut alanlar ve sıraları değişmez |
| Port | `IMdmCompetitorClient` (`IMdmCompetitorClient.cs:34-49`) yeni varsayılan yöntem `ReadCardsAsync(ids)` → id ↦ (survivorId, name, company) ya da null | `GskuProductsAsync` varsayılan yöntem emsali (`:47-48`); varsayılan = okunamadı |
| Adaptör | `GatewayMdmCompetitorClient` (`GatewayMdmCompetitorClient.cs:93-104`) | aynı tekil `GET …/{id}` okuması, aynı tavan `MaxSurvivorReads = 50` (`:21`); `mergedIntoId` + `name` + `company` + `survivor` özetini okur. Yeni MDM ucu YOK |

### 3.4 Rapor kod doğrulaması

| Tür | Ad | Değişiklik |
|---|---|---|
| Doğrulayıcı | `VisitReportCodeValidator` (yeni, `Features/VisitReport/`) | `outcomeCode` ve her `samples[].itemType` için §4.4 tablosu |
| Port | `IReferenceSetPublicationReader` (yeni, `Application/Common/ReferenceValidation/`) | üç sonuç: `Published(kodlar)` · `NotPublished` · `Unavailable`. Mevcut `IReferenceDataValidator` iki durumu ayırmaz (`IReferenceDataValidator.cs:4-14`; uygulama her hatayı `SetMissing` sayar, `GatewayReferenceDataValidator.cs:193-202`, `:211-215`) |
| Adaptör | `GatewayReferenceDataValidator` yeni arayüzü de uygular | yalnız Platform'un `reference_set_not_published` 404'ü (`GatewayReferenceDataValidator.cs:90-94`) `NotPublished`; başka her hata `Unavailable`. Mevcut üç arayüzün davranışı DEĞİŞMEZ |
| Sabit | set kodları `crm-visit-feedback-outcome` (`outcomeCode`) ve `crm-visit-sample-item-type` (`itemType`) (K-FU09-2) — `VisitReportReferenceSets` sınıfında iki sabit | sürüklenme koruması bu sınıfı okur (`CrmReferenceSetDriftGuardTests.cs:15-33`) → FU09 iki kodu Platform listesine kendisi ekler (K-FU09-3, §5) |
| Sabit | `VisitReportErrorCodes.OutcomeCodeUnknown = "visit_report_outcome_code_unknown"`, `SampleItemTypeUnknown = "visit_report_sample_item_type_unknown"` (400) | ret 503'te mevcut `reference_data_unavailable` (`VisitWorkspaceErrorCodes.cs:17`) |
| Handler | `SubmitVisitReportHandler` (`SubmitVisitReportHandler.cs:147`) ve `AmendVisitReportHandler` (`AmendVisitReportHandler.cs:100`) | eşzamanlı biçim denetiminden SONRA, ilk okumadan / yazmadan ÖNCE doğrulayıcı çağrılır |
| Command | `SubmitVisitReportCommand`, `AmendVisitReportCommand` | `ICentralAuditDeclaration` — yol b, K2 değil (K-FU09-4; §21) |

### 3.5 Bildirim ayarı maskesi

| Tür | Ad | Değişiklik |
|---|---|---|
| Handler | `VisitNotificationSettingsHandlers` — `GetVisitNotificationSettingsQuery` (`VisitNotifications.cs:654-657`) | `ICallerScope` alır; çağıran `crm.visit-notifications.settings.manage` taşımıyorsa DTO'daki `PvEmail` / `MslEmail` maskelenir (§4.5) |
| Kural | `VisitNotificationRules.Mask(string?)` (yeni, `VisitNotifications.cs` içinde) | saf fonksiyon; birim testli |
| Değişmeyen | `PUT …/settings` yanıtı (`VisitNotificationsController.cs:54-57`) | yalnız `.settings.manage` çağırır — maske uygulanmaz |

## 4. Entity Fields

Saklanan alan değişikliği YOK; göç YOK; indeks YOK. Aşağıdakiler yanıt / istek alanlarıdır.

### 4.1 Uzak başlangıç ve konum kaydı

| `kind` | Plan `VisitType` | Sonuç |
|---|---|---|
| `remote` | `remote-visit` · `phone` · `digital-detailing` | muaf: konum kuralı, kurum konumu yokken `block` kuralı (`VisitExecutionRules.cs:56-67`) ve fotoğraf kuralı uygulanmaz; `location.status = remote`; konum bayrağı yazılmaz; gönderilen koordinat / doğruluk / `locationError` olduğu gibi kaydedilir ("konum kaydedilir, bayrak / 409 yok" — mobil cevaplar soru 5); `distanceMeters` hesaplanmaz; fotoğraf gönderildiyse bugünkü gibi doğrulanır ve saklanır |
| `remote` | `field-visit` | 409 `visit_remote_not_allowed`; hiçbir şey yazılmaz (yürütme, fotoğraf, QR sayacı) |
| `remote` | `event` · boş · bilinmeyen | 409 `visit_remote_not_allowed` (K-FU09-1); hiçbir şey yazılmaz — `field-visit` ile aynı ret |
| `in_person` ya da yok | her tür | bugünkü kurallar birebir (uzak türde bile — K-FC-2 muafiyeti yalnız `remote` başlangıca tanır) |

Cihaz beyanı her satırda bugünkü gibi kaydedilir, `flag` kipinde bayrak yazılır, ret sebebi değildir (K-FC-3;
`VisitExecutionCommandHandlers.cs:162-168`). Kiracı istisnası (`started_with_exception`) bugünkü gibi işlenir.

### 4.2 Planlı ziyaret liste satırı

| Alan | Kaynak | Değer |
|---|---|---|
| `workStatus` | `VisitWorkStatus.Derive(plan, rapor, şimdi, yürütme)` | ayrıntı ucuyla aynı değer (`GetPlannedVisitByIdHandler.cs:81`) |
| `reportDeadline` | `VisitReportDeadline.For(PlannedDate)` (`VisitReportDeadline.cs:21`) | her kayıtlı satırda dolu (planlanan günün sonu UTC + 48 saat − 1 sn) |

### 4.3 Rapor listesi ve rakip kullanımı kuralları

**P-4 (`GET api/crm/visit-report`).**

| Parametre | Kural | Yoksa |
|---|---|---|
| `from`, `to` | tam `yyyy-MM-dd`; `ExecutedAt`'in UTC günü, iki uç dahil; `from ≤ to` | süzgeç yok |
| `page` | ≥ 1 | sayfa istenmediyse sayfa yok; `pageSize` verilip `page` verilmediyse 1 |
| `pageSize` | 1–100 | sayfa istenmediyse sayfa yok; `page` verilip `pageSize` verilmediyse 25 |

- **Geriye uyum (K-FC-6).** Dört parametre de yoksa yanıt bugünküyle aynıdır: aynı satırlar, deponun döndürdüğü sıra,
  `totalCount` = satır sayısı, gövde `{ items, totalCount }` (AC-18).
- Yalnız `from` / `to` verilirse sıra bugünkü sıradır (yalnız süzgeç).
- `page` ya da `pageSize` verilirse sıra `ExecutedAt` azalan, eşitlikte `visitReportId` artan; `totalCount` sayfadan ÖNCEKİ
  süzülmüş satır sayısıdır; sonu aşan sayfa boş `items`, aynı `totalCount` döner.
- Aralık dışı değer 400'dür, kırpılmaz (W5 listesi emsali; mobil cevaplar W5 notu §1 satır 3). Varsayılan `pageSize` 25
  aynı emsalden.

**P-3 (`GET api/crm/visit-report/v2/competitor-usage`).**

| Girdi | Bugün | FU09 |
|---|---|---|
| `competitorIds` 1–100 kimlik | o kimlikler (birleşmişse yaşayan kayıt) | aynı satırlar; her satıra `name`, `company` |
| `competitorIds` yok / boş | 400 `report_v2_invalid` (`VisitReportV2Handlers.cs:801-805`) | "hepsi" kipi: dönemde (`months`, 1–24, varsayılan 3 — `:800`) bitmiş v2 raporlarda görülen rakiplerin yaşayan kayıtları, en çok 100 |
| `competitorIds` > 100 | 400 | 400 (aynı) |

- **Sıra ("hepsi" kipi).** Rapor sayısı ≥ 5 olanlar sayıya göre azalan; 1–4 olanlar tek eşit grup (sayıları "<5" olarak
  gizlidir, sıra da onları ayırmaz); eşitlikte kimlik artan. 100'ü aşan kuyruk düşer.
- **Küçük hücre (< 5) kuralı aynen** (`VisitReportV2Handlers.cs:850-852`): her sayı 1–4 ise "<5".
- **Ad ve firma.** Satırın yaşayan kaydının MDM kartından (`GET api/mdm/competitor-products/{id}`: `name`, `company`;
  birleşmiş kayıtta `survivor` özeti). MDM okunamazsa ya da kart okuma tavanı (50) doluysa ad / firma `null` ve
  `namesResolved = false`; sayılar etkilenmez, yanıt 200.
- **Okuma bütçesi.** Bir istekte en çok 50 tekil MDM okuması — bugünkü tavan (`GatewayMdmCompetitorClient.cs:21`, `:96`).
  Kart okuması bugünkü birleşme çözümüyle AYNI okumalardır (ikinci tur okuma yok). Okuma sırası: kimlik kipinde önce
  istenen kimlikler; "hepsi" kipinde önce dönemde en çok raporda görülen ham kimlikler (aynı sıralama anahtarıyla), sonra
  öteki kimlikler. Bugün sıra belirsizdir (`Distinct().Take(50)`); bu sıralama 50 üstünde birleşme çözümünü yalnız
  iyileştirir. 50'yi aşan toplu okuma dış bağımlılıktır (§18).

### 4.4 Rapor kodları (§5-9)

| Set durumu (`IReferenceSetPublicationReader`) | `outcomeCode` / `itemType` | Sonuç |
|---|---|---|
| `NotPublished` | her değer (≤ 80, bugünkü biçim kuralı `VisitReportValidation.cs:162-178`, `:253-266`) | kabul — bugünkü serbest metin (K-FC-12) |
| `Published` | setteki etkin bir kod (büyük / küçük harf duyarsız, mevcut doğrulayıcıyla aynı) | kabul; saklanan değer gönderilen değerin kırpılmışı (bugünkü gibi) |
| `Published` | sette yok ya da etkin değil | 400 `visit_report_outcome_code_unknown` / `visit_report_sample_item_type_unknown`; hiçbir şey yazılmaz |
| `Unavailable` (set okunamadı) | — | 503 `reference_data_unavailable`; hiçbir şey yazılmaz (fail-closed — aynı rapor akışındaki neden doğrulaması emsali, `VisitReasonValidator.cs:50-57`, `:89-91`) |

Set kodları (K-FU09-2): `outcomeCode` → `crm-visit-feedback-outcome`, `itemType` → `crm-visit-sample-item-type`. Set içeriği ve
yayımı Faz F işidir (veri sahibi + MOD-0048); FU09 yalnız okur.

Düzeltmede (`amend`) yalnız gönderilen yeni değerler doğrulanır; kayıttaki eski değerler yeniden doğrulanmaz.

### 4.5 Posta adresi maskesi

| Saklı değer | `.settings.manage` var | yok |
|---|---|---|
| `pv@alan.com` | `pv@alan.com` | `***@alan.com` |
| `null` | `null` | `null` (bugünkü anlam: tanımlı değil) |
| `@` içermeyen değer (biçim kuralı bunu yazdırmaz, `VisitNotifications.cs:595-618`) | değer | `***` |

Öteki alanlar (`overdueReminders`, `reportSummary`, `version`, `isDefault`, `updatedAt`, `updatedBy`, `updatedByName`)
değişmez.

### 4.6 Mobil sözleşme değişiklikleri — kapalı tablo

Bu tablo kapalıdır: FU09 mobil sözleşmeye bunların dışında bir şey eklemez, değiştirmez, kaldırmaz.

| # | Uç | Değişiklik | Kod / değer | HTTP | Dilim |
|---|---|---|---|---|---|
| M-1 | `POST api/crm/visit-execution/start`, `POST …/qr-check` | uzak üç tür dışında planlanmış ziyaret (`field-visit`, `event`, türsüz) `kind=remote` | `visit_remote_not_allowed` (yeni) | 409 | DL-1 |
| M-2 | `start` yanıtı `location.status` | yeni kapalı değer | `remote` (yeni) | 200 | DL-1 |
| M-3 | `start` | uzak tür + `remote`: `visit_photo_required`, `visit_location_required` / `_too_far` / `_inaccurate`, `visit_account_location_unknown` artık dönmez | — | 200 | DL-1 |
| M-4 | `GET api/crm/visit-execution/contract` | eklemeli `locationStatuses`; `errorCodes`'a M-1 | `ok`, `far`, `missing`, `inaccurate`, `account_unknown`, `remote` | 200 | DL-1 |
| M-5 | `POST api/crm/planned-visits/{id}/confirm` | planlanan gün < bugün (UTC) | `visit_confirm_past_day` (yeni) | 409 | DL-2 |
| M-6 | `GET api/crm/planned-visits` | satıra eklemeli `workStatus`, `reportDeadline` | ayrıntıdakiyle aynı | 200 | DL-2 |
| M-7 | `GET api/crm/visit-report` | eklemeli `from`, `to`, `page`, `pageSize` | `visit_report_list_query_invalid` (yeni) | 400 | DL-3 |
| M-8 | `GET api/crm/visit-report/v2/competitor-usage` | boş `competitorIds` artık 400 değil; satıra `name`, `company`; gövdeye `namesResolved` | — | 200 | DL-3 |
| M-9 | `POST api/crm/visit-report`, `POST …/{id}/amend` | set yayımlıyken bilinmeyen kod | `visit_report_outcome_code_unknown`, `visit_report_sample_item_type_unknown` (yeni) | 400 | DL-3 |
| M-10 | aynı iki uç | set yayımlıyken set okunamadı | `reference_data_unavailable` (mevcut kod, bu uçlarda yeni) | 503 | DL-3 |

`GET api/crm/visit-notifications/settings` maskesi (DL-4) mobil sözleşme değişikliği değildir: mobil bu ucu çağırmaz
(W5 notu AÇIK-1).

## 5. Repo Scope

Dilime göre gruplu; ayrıntı §3, §17, §21. Onay kartı ilk 30 dolu satırı gösterir — bölüm buna sığar.

**DL-1 — başlangıç kuralları**
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitExecution/VisitQrCheck.cs` (`VisitStartGate.PlanAsync`: tür × `remote` kuralı; QR ön kontrolü aynı kapı).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitExecution/VisitExecutionCommandHandlers.cs` (`StartVisitExecutionHandler`: uzak muafiyet, `remote` konum kaydı).
- Aynı klasörde `VisitExecutionRules.cs` (uzak tür kümesi), `VisitExecutionContract.cs` (yeni kod), `VisitExecutionModels.cs` + `VisitExecutionQueryHandlers.cs` (sözleşmede `LocationStatuses`).
- `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/VisitExecution.cs` (yalnız `VisitLocationStatus.Remote` + `All`).

**DL-2 — planlı ziyaret (DL-1'den bağımsız)**
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/PlannedVisit/Handlers/CommandHandlers/ConfirmPlannedVisitHandler.cs` (saat + gün kuralı) ve `Commands/ConfirmPlannedVisitCommand.cs` (yalnız `ICentralAuditDeclaration`).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitWorkspace/VisitWorkspaceErrorCodes.cs` (yalnız `ConfirmPastDay`).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/PlannedVisit/PlannedVisitModels.cs` (satıra iki alan) + `Handlers/QueryHandlers/ListPlannedVisitsHandler.cs` (toplu okuma).

**DL-3 — rapor (DL-1'den bağımsız)**
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitReport/` — `Queries/ListVisitReportsQuery.cs`, `Handlers/QueryHandlers/ListVisitReportsHandler.cs`, `Contract/VisitReportErrorCodes.cs`, yeni `VisitReportCodeValidator.cs` + `VisitReportReferenceSets`, `Handlers/CommandHandlers/SubmitVisitReportHandler.cs` / `AmendVisitReportHandler.cs`, `Commands/SubmitVisitReportCommand.cs` / `AmendVisitReportCommand.cs` (yalnız `ICentralAuditDeclaration` — K-FU09-4).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitReport/V2/VisitReportV2Handlers.cs` (yalnız rakip kullanımı sorgusu ve DTO'ları) + `V2/IMdmCompetitorClient.cs`.
- `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/Mdm/GatewayMdmCompetitorClient.cs` (kart okuma; tavan 50 aynen).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Common/ReferenceValidation/` (yeni yayım okuyucu arayüzü) + `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/ReferenceValidation/GatewayReferenceDataValidator.cs` (eklemeli uygulama).
- `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/VisitReportController.cs` (yalnız `List` ucunun dört sorgu parametresi).
- `services/Diten.Platform/src/Diten.Platform.API/appsettings.json` — `BusinessReferenceData:ConsumableSets` (`appsettings.json:104`): `crm-recommendation-level` satırının (`:164`) ardına YALNIZ iki satır, `crm-visit-feedback-outcome` ve `crm-visit-sample-item-type`.
- `services/Diten.Platform/src/Diten.Platform.Application/Features/BusinessReferenceData/Services/BusinessReferenceDataConsumableSetsOptions.cs` — `DefaultConsumableSets` (`BusinessReferenceDataConsumableSetsOptions.cs:34`): `:111` ardına YALNIZ bir yorum satırı + aynı iki kod. Platform izni: K-FU09-3, XMC-001 sahip izni (Beste, 2026-12-08); başka Platform satırı yok (AC-38).

**DL-4 — bildirim ayarı (DL-1'den bağımsız)**
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitNotifications/VisitNotifications.cs` (ayar okumasında maske + `Mask` kuralı).

**Denetim defteri ve birleşme sırası (DL-2, DL-3 — K-FC-16)**
- `tests/architecture/audit-ledger/Diten.CrmService.md` (`## Bilinen borç`'tan üç satır: `ConfirmPlannedVisitCommand` `:99`, `SubmitVisitReportCommand` `:176`, `AmendVisitReportCommand` `:63` — K-FU09-4) + `tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs` (CRM `Debt` = uygulama günündeki değer − 3; `Exceptions: 0` aynen).
- Birleşme sırası: MOD-0155-FU08 (dal `docs/crm/mod0155-fu08-pack-01`, defterden 2 satır) ve MOD-0162-FU06 (dal `docs/crm/mod0162-fu06-pack-01`, defterden 5 satır) ÖNCE birleşir; FU09 dalı main'i alır, defterden yalnız kendi üç satırını siler ve sayıyı o günkü değerden 3 düşer; öbür dalların sildiği satırları geri eklemez (§18).

**Testler**
- `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/**` (§17). Platform testinde satır değişikliği YOK (2026-12-08 ölçümü): `BusinessReferenceDataConsumableSetsTests.cs:37` ayarı kod varsayılanıyla sıralı küme olarak karşılaştırır (sayı sabiti yok), öteki katalog testleri yalnız `Assert.Contains` kullanır.

## 6. Protected Paths

- `.antigravity/**` (kullanıcı onayı).
- `gateway/Diten.ApiGateway/**/ocelot.json` (yalnız integration-agent; bu FU rota gerektirmez, §15).
- `services/Diten.MdmService/**` — MDM kodu (XMC-001); toplu okuma gerekirse MDM sahibine sorulur (§18).
- `services/Diten.Platform/**` — §5'teki iki dosyanın iki set kodu satırı (ve Options'taki tek yorum satırı) DIŞINDA (K-FU09-3, XMC-001 sahip izni — Beste, 2026-12-08); Platform'un öteki ayarları, kodu ve testleri dokunulmaz (AC-38).
- `frontend/Diten.Web/**` — görünüm, JS, resx, test; Web değişmez (AC-36 fark denetimi).
- `services/Diten.CrmService/src/**/Commercial/**`, `**/Account/**` ve MOD-0168 / MOD-0149 dosyaları (kardeş paketler).
- `PlannedVisitModels.cs` içindeki `CampaignId` alanı (ayrı iş; FU09 ne ekler ne kaldırır).
- `_Layout.cshtml`, Archive.
- FU01 / FU02 / W3 / W4 / W5 kuralları — bu paketin §3'te adlandırdığı değişiklikler DIŞINDA davranış değişmez (48 saat kilidi, rıza kapısı, iptal, QR, cihaz beyanı, görünürlük kapsamları).

## 7. Dependencies

| Bağımlılık | Ne için | Durum |
|---|---|---|
| `VisitWorkStatus.Derive` (`VisitWorkStatus.cs:42`), `VisitReportDeadline.For` (`VisitReportDeadline.cs:21`) | liste satırı alanları | var (main) |
| Toplu okumalar `ListByPlannedVisitIdsAsync` (rapor, yürütme) | liste satırında N+1'siz türetme | var (main) |
| MDM `GET api/mdm/competitor-products/{id}` (`CompetitorProductsController.cs:42-45`; yanıt `Name`, `Company`, `MergedIntoId`, `Survivor` — `CompetitorProductModels.cs:70-84`) | rakip adı ve firması | var (main); çağıranın token'ıyla Gateway üzerinden (`GatewayMdmCompetitorClient.cs:106-121`) |
| MDM toplu okuma (kimlik listesiyle) | 50'den fazla satırın tamamına ad | **YOK** — dış bağımlılık, MDM sahibi (§18). Yokken davranış §4.3 |
| MOD-0048 yayımlı setler (§5-9) | kod doğrulaması | setler yok; Faz F (veri sahibi + MOD-0048). Yayımlanana kadar davranış bugünkü gibi (K-FC-12) |
| Platform `BusinessReferenceData:ConsumableSets` | temsilci token'ıyla set okuması (`GatewayReferenceDataValidator.cs:15-22`) | FU09 ekler (§5; K-FU09-3, XMC-001 sahip izni — Beste, 2026-12-08) |
| CRM merkezi denetim iletici (`crm-merkezi-iletim`, yol b) | AUD-001 | var — defterin `## İzler` tablosunda kabul edilmiş iz (`tests/architecture/audit-ledger/Diten.CrmService.md:18`) |
| `ICallerScope.HasPermission` (`ICallerScope.cs:16`) | maske kararı | var (main) |

## 8. Runtime Constraints

- **Port ve çağrı yolu.** CRM Service 5061 (`AGENTS.md` §3); mobil ve Web Gateway (5000) üzerinden gelir. Yeni uç yok.
- **Kiracı.** Her okuma ve yazma kiracı kapsamlı; başka kiracının planı / raporu 404 ya da görünmez (liste). Dokunulan
  hiçbir uçta kiracı kuralı değişmez; parametre kazanan üç uçta (planlı ziyaret listesi, rapor listesi, rakip kullanımı)
  kiracı ayrımı ayrıca testlidir (AC-17, AC-22, AC-27).
- **Fail-closed aynen.** Yetki, kiracı, rıza kapısı, QR doğrulayıcısı yokken 503, kanıt deposu 503 — değişmez. §5-9'da set
  okunamazsa 503 (§4.4).
- **"Bugün" = UTC günü** (`VisitReportValidation.cs:125`); Faz G'de değişir (K-FC-4), FU09 kuralı o işte aynı kaynaktan
  okunur.
- **`errors[]` sırası** modülün bugünkü sırasıdır: yürütme, planlı ziyaret, rapor v1 / v2 `[mesaj, kod]` (mobil cevaplar
  soru 10). Yeni kodlar bu sırayla döner.
- **MDM bütçesi.** İstek başına en çok 50 MDM okuması, okuma başına 3 sn zaman aşımı (`GatewayMdmCompetitorClient.cs:21-22`);
  MDM sorunu yanıtı bozmaz (fail-open okuma, bugünkü gibi).
- **Soft delete.** Değişmez; FU09 silme yapmaz.

## 9. Layout & Shell Contract

- `shell: none`. Yeni ya da değişen Razor görünümü YOK; bu yüzden `Layout = "..."` ataması yazılacak bir görünüm de yok.
  Mevcut CRM görünümleri (`Views/CRM/VisitWorkspace/*`, `Views/CRM/PlannedVisits/*`, `Views/CRM/VisitNotifications/*`)
  ve onların mevcut `Layout` atamaları değişmez — AC-36 `frontend/Diten.Web/**` farkının boş olduğunu ölçer.
- Yetkisiz kullanıcıya iskelet / yönlendirme kuralı (UAS-001) etkilenmez: ekran değişikliği yok.

## 10. Backend File Convention

Golden Reference düzeni mevcut klasörlerde korunur: komut ve sorgu tipleri `Commands/` / `Queries/`, handler'lar
`Handlers/CommandHandlers/` / `Handlers/QueryHandlers/` (planlı ziyaret ve rapor v1); W3 / W4 / W5 özellikleri bugünkü tek
dosya düzenindedir (`VisitExecution*.cs`, `VisitReportV2Handlers.cs`, `VisitNotifications.cs`) ve FU09 onları yeniden
düzenlemez. Yeni sınıflar yalnız §3'tekiler: `VisitReportCodeValidator`, `VisitReportReferenceSets`,
`IReferenceSetPublicationReader`. `Response<T>` zarfı aynen; yeni ad soneki (`…CommandHandler`) yok.

## 11. Frontend File Contract

Web dosyası DEĞİŞMEZ. Ölçülen etkiler:
- Web temsilci başlangıcı her zaman `kind: 'in_person'` gönderir (`visit-workspace.js:675`) → M-1 Web'den tetiklenmez.
- Kanıt işaretleri sayfası uzak satırda konum yerine "—" çizer (`VisitEvidenceFlags/index.js:313-314`) → M-2 Web'de yeni
  metin istemez.
- Web rakip kullanımını hep dolu kimlik listesiyle çağırır (`competitor-pages.js:161-165`) → M-8'in "hepsi" kipi Web'de
  tetiklenmez; eklemeli alanlar yok sayılır.
- Web bildirim ayarı kartı yalnız `.settings.manage` sahibine yüklenir (`settings.js:1-6`) → maske Web'i etkilemez.
- Web planlı ziyaret listesi eklemeli iki alanı yok sayar.
- **Bilinen sonraki risk (§20):** v1 rapor ekranı `outcomeCode` ve `itemType`'ı serbest metin kutusundan gönderir
  (`visit-execution.js:402`, `:448`). Set yayımlandığı gün (Faz F) bu ekranın bilinmeyen kodu 400 alır; ekranın seçiciye
  dönmesi Faz F yayım kapısının işidir, FU09'un değil.

## 12. Validation Rules

| Girdi | Kural | Hata |
|---|---|---|
| `start` / `qr-check` `kind` | `in_person` · `remote` · yok (bugünkü küme, `VisitQrCheck.cs:35-38`) | bilinmeyen 400 `visit_capture_invalid` (aynen) |
| `kind=remote` × plan `VisitType` | `VisitType` ∈ {`remote-visit`, `phone`, `digital-detailing`} | `field-visit`, `event`, boş ve bilinmeyen tür → 409 `visit_remote_not_allowed` (K-FU09-1) |
| muaf uzak başlangıçta koordinat | biçim kuralı aynen (`VisitExecutionRules.cs:105-117`) | 400 `visit_capture_invalid` (aynen) |
| `confirm` planlanan gün | `PlannedDate ≥ bugün (UTC)` | 409 `visit_confirm_past_day`; sıra: arşiv 409 → geçiş 409 → gün 409 → sürüm 409 → rıza 409 |
| P-4 `from` / `to` | tam `yyyy-MM-dd`; `from ≤ to` | 400 `visit_report_list_query_invalid` |
| P-4 `page` | tam sayı ≥ 1 | 400 `visit_report_list_query_invalid` |
| P-4 `pageSize` | 1–100 | 400 `visit_report_list_query_invalid` (101 ve 0 dahil; kırpılmaz) |
| P-3 `competitorIds` | virgüllü GUID listesi, 0–100 kimlik | biçim 400 `report_v2_invalid` (aynen, `VisitReportController.cs:136-141`); > 100 400 (aynen) |
| P-3 `months` | 1–24'e kırpılır, varsayılan 3 (aynen) | — |
| v1 `feedback.outcomeCode` | bugünkü biçim (dolu, ≤ 80) + §4.4 set kuralı | biçim: mevcut kod; set: 400 `visit_report_outcome_code_unknown`; okunamadı: 503 `reference_data_unavailable` |
| v1 `samples[].itemType` | bugünkü biçim (dolu, ≤ 80) + §4.4 set kuralı | biçim: `visit_report_sample_invalid`; set: 400 `visit_report_sample_item_type_unknown`; okunamadı: 503 |

## 13. Failure Path to Verify

| Senaryo | Beklenen |
|---|---|
| Sahada planlanmış ziyaret uzaktan başlatılır | 409 `visit_remote_not_allowed`; yürütme kaydı yok, fotoğraf saklanmaz |
| Aynı ziyaret QR ön kontrolünde `kind=remote` | 409 `visit_remote_not_allowed` (ortak kapı) |
| Etkinlik (`event`) ya da türü boş ziyaret uzaktan başlatılır | 409 `visit_remote_not_allowed`; hiçbir şey yazılmaz (K-FU09-1) |
| Telefonla planlanmış ziyaret yüz yüze başlatılır, konum yok, `locationMode=required` | 409 `visit_location_required` (bugünkü kural — muafiyet yalnız `remote`'a) |
| Başka kiracının planı ile başlatma / onay | 404 (aynen) |
| Başka temsilcinin planı ile başlatma | 404 ya da read-all sahibine 403 `resource_not_caller` (aynen, `VisitExecutionCommandHandlers.cs:31-45`) |
| Dünün ziyareti onaylanır | 409 `visit_confirm_past_day`; plan `planned` kalır, sürüm ve rıza kaydı değişmez |
| Bugünün ziyareti eski sürümle onaylanır | 409 `planned_visit_concurrency_conflict` (aynen) |
| Rapor listesi `pageSize=101` | 400 `visit_report_list_query_invalid` |
| Rapor listesi `from=2026-12-10&to=2026-12-01` | 400 `visit_report_list_query_invalid` |
| Rakip kullanımı MDM kapalıyken | 200; sayılar dolu, `name` / `company` `null`, `namesResolved = false`, `mergeResolved = false` |
| Rakip kullanımında 50'den fazla satır | ilk 50 okumanın kapsadığı satırlarda ad; kalanlarda `null`; `namesResolved = false` |
| Set yayımlıyken bilinmeyen `outcomeCode` | 400 `visit_report_outcome_code_unknown`; rapor yazılmaz |
| Set okunamıyor (Platform hatası) | 503 `reference_data_unavailable`; rapor yazılmaz |
| Set yayımlanmamış | bugünkü serbest metin kabul |
| `.read` sahibi ayarı okur | adresler maskeli; öteki alanlar aynı |
| İki anahtarı da olmayan kullanıcı ayarı okur | 403 (aynen; gövde G8'e göre değişebilir, test yalnız durum koduna bakar) |
| Eşzamanlılık | FU09 yeni yazma yolu açmaz; onay ve rapor yazımının sürüm çakışması 409'u aynen |

## 14. Authorization Convention

Hiçbir anahtar eklenmez, kaldırılmaz, değişmez. Dokunulan her uç bugünkü kapısını korur ve testle sabitlenir (AC-10,
AC-17, AC-22, AC-27, AC-35):

| Uç | Kapı | Kaynak |
|---|---|---|
| `POST api/crm/visit-execution/start`, `…/qr-check` | `[HasPermission("crm.visit-execution.record")]` | `VisitExecutionController.cs:48-49`, `:114-115` |
| `GET api/crm/visit-execution/contract` | `[HasPermission("crm.visit-execution.read")]` | `VisitExecutionController.cs:29-30` |
| `POST api/crm/planned-visits/{id}/confirm` | `[HasPermission("crm.planned-visit.confirm")]` | `PlannedVisitsController.cs:93` |
| `GET api/crm/planned-visits` | `[HasPermission("crm.planned-visit.read")]`; read-all yoksa yalnız kendi planları | `PlannedVisitsController.cs:31-32`; `ListPlannedVisitsHandler.cs:41-43` |
| `GET api/crm/visit-report` | `[HasPermission("crm.visit-report.read")]`; read-all yoksa yalnız kendi planlarının raporları | `VisitReportController.cs:45-46`; `ListVisitReportsHandler.cs:40-48` |
| `GET api/crm/visit-report/v2/competitor-usage` | `[HasPermission("crm.visit-report.read-aggregate")]` (temsilciye hibe A20-6b — kiracı yöneticisinin rol işi) | `VisitReportController.cs:131-132` |
| `POST api/crm/visit-report`, `…/{id}/amend` | `record` + `planned-visit.manage` / `amend` | `VisitReportController.cs:76-77`, `:89-90` |
| `GET api/crm/visit-notifications/settings` | uçta öznitelik YOK: eylem içi VEYA kapısı `MayRead` (`.read` ya da `.settings.manage`), değilse 403 — bugünkü biçim aynen | `VisitNotificationsController.cs:31-33`, `:48-52`, `:59-63` |

Maskenin kararı ikinci kapı değildir: uca giriş aynı kalır, yalnız `.settings.manage` olmayanın gördüğü değer değişir.
Aktör türü: kullanıcı (HTTP); FU09 arka plan işi eklemez.

## 15. Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz**.

- Yeni uç yok; yalnız sorgu parametresi ve yanıt alanı eklenir. Mevcut rotalar CRM 5061'e gider ve FU09'un uçlarını
  karşılar: `/api/crm/visit-report` (GET, POST — `ocelot.json:3433-3438`), `/api/crm/visit-report/{everything}`
  (GET, POST, PUT — `ocelot.json:3450-3456`), `/api/crm/visit-execution/{everything}` (`ocelot.json:3484`),
  `/api/crm/planned-visits` ve `/{everything}` (`ocelot.json:3994`, `:4013`), `/api/crm/visit-notifications/{everything}`
  (`ocelot.json:3604`).
- `ocelot.json` değişmez; integration-agent işi yok.

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Sahada planlanmış (`field-visit`) ziyaret `kind=remote` ile başlatılınca `POST api/crm/visit-execution/start` 409 `visit_remote_not_allowed` döner ve hiçbir şey yazılmaz (yürütme kaydı yok, fotoğraf deposu çağrılmaz); aynı plan `kind=in_person` ile ve geçerli konumla 200 döner (farklı-çift test) (S-1, S-2).
- [ ] AC-2 (zorunlu) — Uzak türde planlanmış ziyaret `kind=remote` ile, `locationMode=required`, `photoMode=required`, konum ve fotoğraf YOKKEN 200 döner; yanıtta `location.status = remote`, konum bayrağı yok, fotoğraf yok. Üç tür için üç ayrı test: `remote-visit`, `phone`, `digital-detailing` (S-3, S-4).
- [ ] AC-3 (zorunlu) — Muafiyet yalnız `remote` başlangıca tanınır: telefonla planlanmış ziyaret `kind=in_person` ile, konumsuz ve `locationMode=required` iken 409 `visit_location_required` döner ve `location.status` `remote` OLMAZ; `photoMode=required` + fotoğrafsız `in_person` 400 `visit_photo_required` (iki ayrı test) (S-5).
- [ ] AC-4 (zorunlu) — Muaf uzak başlangıçta kurum konumu yokken `accountWithoutLocation=block` kuralı uygulanmaz: 200, `location.status = remote`, `visit_account_location_unknown` yok; aynı ayarla `in_person` başlangıç 409 `visit_account_location_unknown` (farklı-çift) (S-6).
- [ ] AC-5 (zorunlu) — K-FC-3: muaf uzak başlangıçta cihaz beyanı bugünkü gibi kaydedilir; `antiFraudMode=flag` + `mock_location` beyanı 200 döner ve `mock_location` bayrağı yazılır (ret sebebi değil) (S-7).
- [ ] AC-6 (zorunlu) — Muaf uzak başlangıçta gönderilen geçerli koordinat, doğruluk ve `locationError` kaydedilir, `distanceMeters` `null`; bozuk koordinat (yalnız enlem) 400 `visit_capture_invalid` (aynen) (S-8).
- [ ] AC-7 (zorunlu) — `POST api/crm/visit-execution/qr-check` aynı kapıyı kullanır: `field-visit` + `remote` 409 `visit_remote_not_allowed`; `remote-visit` + `remote` bugünkü gibi `not_applicable` (iki ayrı test) (S-9).
- [ ] AC-8 (zorunlu) — K-FU09-1: uzak üç tür dışındaki her plan türü `kind=remote` ile başlatılınca 409 `visit_remote_not_allowed` döner ve hiçbir şey yazılmaz; `event`, boş `VisitType` ve kümede olmayan bir tür (depoya doğrudan tohumlanan `webinar`) için üç ayrı test; aynı `event` planı `kind=in_person` ile ve geçerli konumla 200 (farklı-çift) (S-10).
- [ ] AC-9 (zorunlu) — `GET api/crm/visit-execution/contract` yanıtında `errorCodes` `visit_remote_not_allowed`'ı içerir ve `locationStatuses` tam olarak `ok`, `far`, `missing`, `inaccurate`, `account_unknown`, `remote` kümesidir (eksik ya da fazla değer yok) (S-11).
- [ ] AC-10 (zorunlu) — Başlangıçta kiracı ve yetki aynen: başka kiracının plan kimliği 404, aynı kimlik sahibine 200 (farklı-çift); başka temsilcinin planı 404 / read-all sahibine 403 `resource_not_caller`; `start` ve `qr-check` eylemleri `[HasPermission("crm.visit-execution.record")]` taşır (yansıma testi) (S-12).
- [ ] AC-11 (zorunlu) — `POST api/crm/planned-visits/{id}/confirm` planlanan günü bugünden (UTC) önce olan planda 409 `visit_confirm_past_day` döner; plan `planned` kalır, `Version` ve rıza kaydı değişmez (depo çağrılmaz). Saat 2026-12-08T00:00:01Z'de 2026-12-07 planı 409 (sınır testi) (S-13, S-14).
- [ ] AC-12 (zorunlu) — Aynı saatte bugünün (2026-12-08) planı 200 ve `confirmed`; yarının planı 200 (iki ayrı test; AC-11 ile farklı-çift) (S-13).
- [ ] AC-13 (zorunlu) — Başarılı onay merkezi denetime tek kayıt yazar (`LifecycleTransition`, `PlannedVisit`, kategori `Crm`, kaynak modül `CRM`, varlık kimliği plan); günü geçen ret kayıt yazmaz; `ConfirmPlannedVisitCommand` defterin `## Bilinen borç`'unda yoktur ve `AuditTrailStandardTests` yeşildir (S-15, S-41).
- [ ] AC-14 (zorunlu) — `GET api/crm/planned-visits` her satırında `workStatus` ve `reportDeadline` vardır ve aynı planın ayrıntı ucundaki değerlere eşittir. Her türetilmiş durum ayrı test: `planned`, `today`, `in_progress`, `missed`, `report_missing`, `reported`, `expired`, `cancelled` (S-16).
- [ ] AC-15 (zorunlu) — Liste raporları ve yürütmeleri birer toplu okumayla alır: sahte depo 20 satırlık listede `ListByPlannedVisitIdsAsync`'i rapor ve yürütme için birer kez, `GetByPlannedVisitIdAsync`'i hiç görmez (S-17).
- [ ] AC-16 (zorunlu) — Liste satırının JSON özellik kümesi bugünkü küme + tam olarak `workStatus`, `reportDeadline`'dır (`managerAttention` ve başka yeni alan yok; `campaignId` bugünkü gibi durur — ayrı iş) (S-18).
- [ ] AC-17 (zorunlu) — Liste ve onayda kiracı / kapsam aynen: read-all yoksa yalnız kendi planları; başka kiracının planı listede yok ve onayda 404; `List` `[HasPermission("crm.planned-visit.read")]`, `Confirm` `[HasPermission("crm.planned-visit.confirm")]` taşır (yansıma testi) (S-19).
- [ ] AC-18 (zorunlu) — Geriye uyum (K-FC-6): `GET api/crm/visit-report` parametresiz istekte depo sırasını karıştırılmış 7 raporlu tohumla bugünkü handler'la aynı satırları aynı sırada döner, `totalCount` = 7, gövdenin özellik kümesi `{ items, totalCount }` (S-20).
- [ ] AC-19 (zorunlu) — `from` / `to` `ExecutedAt`'in UTC gününe göre iki uç dahil süzer; dört ayrı test: `from`'dan bir gün önce dışarıda, `from` günü 00:00:00Z içeride, `to` günü 23:59:59Z içeride, `to`'dan sonraki gün 00:00:00Z dışarıda; yalnız `from` / `to` verilince sıra depo sırasıdır (S-21).
- [ ] AC-20 (zorunlu) — `page` / `pageSize` verilince sıra `ExecutedAt` azalan, eşitlikte kimlik artan; `totalCount` sayfadan önceki süzülmüş sayı; son sayfadan sonraki sayfa boş `items` ve aynı `totalCount`; yalnız `pageSize` → sayfa 1; yalnız `page` → `pageSize` 25 (dört ayrı test) (S-22).
- [ ] AC-21 (zorunlu) — Altı geçersiz girdi her biri ayrı testte 400 `visit_report_list_query_invalid` döner: `from=2026-13-01`, `to=12/07/2026`, `from` > `to`, `page=0`, `pageSize=0`, `pageSize=101`; `pageSize=100` 200 döner (S-23).
- [ ] AC-22 (zorunlu) — Rapor listesinde kapsam sayfadan önce uygulanır: read-all olmayan temsilci yalnız kendi planlarının raporlarını görür ve `totalCount` yalnız onları sayar; başka kiracının raporu hiçbir parametreyle görünmez; `List` `[HasPermission("crm.visit-report.read")]` taşır (S-24).
- [ ] AC-23 (zorunlu) — Rakip kullanımında `competitorIds` yok ya da boşken 200 döner ve dönemde (`months`) bitmiş v2 raporlarda görülen rakiplerin yaşayan kayıtlarını en çok 100 satırla verir; dönem dışında görülen rakip yoktur; 101 farklı rakipte 100 satır döner ve düşen, en az görülen ve en büyük kimliklidir; 101 kimlikli istek 400 (aynen) (S-25).
- [ ] AC-24 (zorunlu) — Küçük hücre kuralı iki kipte de aynen: 1–4 sayı "<5"; "hepsi" kipinde 4 raporlu ve 1 raporlu iki rakip sayıyla değil kimlikle sıralanır; 5 ve 9 raporlu iki rakip sayıyla (9 önce) sıralanır (iki ayrı test) (S-26).
- [ ] AC-25 (zorunlu) — Her satır MDM kartından `name` ve `company` taşır; birleşmiş kaydın satırı yaşayan kaydın adını taşır; MDM okunamazken 200, sayılar aynı, `name` / `company` `null`, `namesResolved = false` (üç ayrı test) (S-27).
- [ ] AC-26 (zorunlu) — Bir istek en çok 50 MDM okuması yapar (sahte istemci okumaları sayar) ve kart okuması birleşme çözümüyle aynı okumalardır (60 rakiplik tohumda toplam okuma = 50); 50'yi aşan satırlarda ad `null` ve `namesResolved = false`; yeni bir MDM yolu çağrılmaz (S-28).
- [ ] AC-27 (zorunlu) — Rakip kullanımında kiracı ayrımı: B kiracısının raporunda görülen rakip A kiracısının "hepsi" yanıtında yoktur ve A'nın sayılarına girmez; uç `[HasPermission("crm.visit-report.read-aggregate")]` taşır; dolu kimlik listesiyle yanıtın mevcut alanları bugünküyle aynıdır (yalnız `name`, `company`, `namesResolved` eklenir) (S-29).
- [ ] AC-28 (zorunlu) — Set yayımlanmamışken (`NotPublished`) v1 `submit` ve `amend` bugünkü serbest metni kabul eder: `outcomeCode` için bir test, `itemType` için bir test, her iki uç için (dört test) (S-30).
- [ ] AC-29 (zorunlu) — Set yayımlıyken: sette olmayan `outcomeCode` 400 `visit_report_outcome_code_unknown`, setteki kod 200; sette olmayan `itemType` 400 `visit_report_sample_item_type_unknown`, setteki kod 200; `submit` ve `amend` için ayrı testler; ret hiçbir şey yazmaz (S-31, S-32).
- [ ] AC-30 (zorunlu) — Set okunamazken (`Unavailable`) `submit` ve `amend` 503 `reference_data_unavailable` döner ve hiçbir şey yazmaz; yayım okuyucusu Platform'un `reference_set_not_published` 404'ünü `NotPublished`, 500 / zaman aşımı / 403'ü `Unavailable` okur (adaptör testi, her durum ayrı) (S-33).
- [ ] AC-31 (zorunlu) — K-FU09-4: `SubmitVisitReportCommand` ve `AmendVisitReportCommand` `ICentralAuditDeclaration` taşır (yol b, K2 değil); başarılı `submit` tek kayıt (`LifecycleTransition`, `VisitReport`), başarılı `amend` tek kayıt (`Update`, `VisitReport`) yazar, kategori `Crm`, kaynak modül `CRM`; kod reddi (400) ve set okunamazlığı (503) kayıt yazmaz; iki komut defterin `## Bilinen borç`'unda yoktur ve CRM `Debt` FU09'dan önceki değerden 3 düşüktür (S-34, S-42, S-41).
- [ ] AC-32 (zorunlu) — Sürüklenme koruması yeşil: `CrmReferenceSetDriftGuardTests` iki yeni set kodunu Platform listesinde bulur (FU09 ekler — K-FU09-3); Platform `BusinessReferenceDataConsumableSetsTests` (ayar = kod varsayılanı) yeşil (S-35).
- [ ] AC-33 (zorunlu) — `GET api/crm/visit-notifications/settings`: yalnız `crm.visit-notifications.read` taşıyan çağıran `pvEmail = ***@alan.com`, `mslEmail = ***@ornek.org` görür; aynı tohumla `crm.visit-notifications.settings.manage` taşıyan çağıran açık adresleri görür (farklı-çift) (S-36).
- [ ] AC-34 (zorunlu) — Maske kuralı: `null` → `null`; `@` içermeyen değer → `***`; öteki alanlar (`overdueReminders`, `reportSummary`, `version`, `isDefault`, `updatedAt`, `updatedBy`, `updatedByName`) iki çağıranda aynı; `PUT …/settings` yanıtı maskesiz (üç ayrı test) (S-37).
- [ ] AC-35 (zorunlu) — Ayar okumasında yetki ve kiracı aynen: iki anahtarı da olmayan çağırana 403 (yalnız durum kodu okunur — G8); ayar deposu çağıranın kiracısıyla okunur, başka kiracının ayarı hiçbir çağırana dönmez (S-38).
- [ ] AC-36 (zorunlu) — Kullanıcıya görünen metin eklenmez: `git diff origin/main...HEAD -- frontend/Diten.Web` boştur ve hiçbir `*.resx` dosyası değişmez (S-39).
- [ ] AC-37 (zorunlu) — §4.6 kapalı tablosundaki her yeni kod kendi modülünün `All` listesindedir ve o modülün sözleşme ucundan döner: `visit_remote_not_allowed` yürütme sözleşmesinde, `visit_confirm_past_day` ziyaret çalışma alanı sözleşmesinde, üç rapor kodu rapor sözleşmesinde; tabloda olmayan yeni kod yoktur (her kod ayrı test) (S-40).
- [ ] AC-38 (zorunlu) — Platform dokunuşu yalnız izinli satırlardır (K-FU09-3, XMC-001): `git diff origin/main...HEAD -- services/Diten.Platform` yalnız `appsettings.json` ve `BusinessReferenceDataConsumableSetsOptions.cs`'i gösterir; `appsettings.json`'da tam iki eklenen satır, Options'ta tam üç (bir yorum + iki kod), iki dosyada da silinen satır yok; eklenen iki kod iki dosyada aynıdır (S-43).

## 17. Test Expectations

### 17.1 Sabotaj → onu yakalayan test

Her zorunlu AC'nin en az bir satırı vardır. Yeni test dosyaları: `VisitExecution/VisitExecutionFu09RemoteStartTests.cs`,
`PlannedVisit/PlannedVisitFu09ConfirmPastDayTests.cs`, `PlannedVisit/PlannedVisitFu09ListWorkStatusTests.cs`,
`VisitReport/VisitReportFu09ListPagingTests.cs`, `VisitReport/CompetitorUsageFu09Tests.cs`,
`VisitReport/VisitReportFu09CodeValidationTests.cs`, `VisitWorkspace/VwW5Fu09SettingsMaskTests.cs`,
`CentralAudit/CrmCentralAuditFu09Tests.cs` (hepsi `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/`
altında; yazılacak).

| # | Sabotaj | Yakalayan test |
|---|---|---|
| S-1 | Tür × `remote` denetimini `VisitStartGate`'ten kaldırmak | `VisitExecutionFu09RemoteStartTests.Field_visit_started_remote_is_409_and_writes_nothing` (AC-1) |
| S-2 | Denetimi `in_person`'a da uygulamak | `VisitExecutionFu09RemoteStartTests.Field_visit_started_in_person_is_200` (AC-1 farklı-çift) |
| S-3 | Muafiyeti yalnız `remote-visit`'e tanımak (`phone` ya da `digital-detailing`'i düşürmek) | `VisitExecutionFu09RemoteStartTests.Remote_visit_type_is_exempt`, `.Phone_type_is_exempt`, `.Digital_detailing_type_is_exempt` (AC-2; her tür ayrı) |
| S-4 | Muaf başlangıçta fotoğraf kuralını bırakmak | `VisitExecutionFu09RemoteStartTests.Exempt_remote_needs_no_photo_under_photo_required` (AC-2) |
| S-5 | Muafiyeti `kind`'a bakmadan yalnız plan türüne bağlamak | `VisitExecutionFu09RemoteStartTests.Phone_type_started_in_person_keeps_location_rule` + `.Phone_type_started_in_person_keeps_photo_rule` (AC-3) |
| S-6 | Muaf başlangıçta `block` kuralını uygulamak | `VisitExecutionFu09RemoteStartTests.Exempt_remote_ignores_account_without_location_block` + `.In_person_still_blocked_without_account_location` (AC-4) |
| S-7 | Uzak başlangıçta cihaz beyanını atlamak ya da `mock_location`'ı ret yapmak | `VisitExecutionFu09RemoteStartTests.Exempt_remote_records_device_flag_without_refusal` (AC-5) |
| S-8 | Muaf başlangıçta koordinatı düşürmek ya da biçim denetimini atlamak | `VisitExecutionFu09RemoteStartTests.Exempt_remote_records_fix_without_distance` + `.Exempt_remote_still_rejects_half_coordinate` (AC-6) |
| S-9 | Kuralı yalnız `StartVisitExecutionHandler`'a yazmak (ortak kapıya değil) | `VisitExecutionFu09RemoteStartTests.Qr_check_refuses_field_visit_remote` + `.Qr_check_remote_type_is_not_applicable` (AC-7) |
| S-10 | Uzak türler kümesini kara liste yazmak (yalnız `field-visit`'i reddetmek) ya da `event` / boş / bilinmeyen türü muaf saymak | `VisitExecutionFu09RemoteStartTests.Event_type_started_remote_is_409`, `.Empty_type_started_remote_is_409`, `.Unknown_type_started_remote_is_409`, `.Event_type_started_in_person_is_200` (AC-8; her tür ayrı) |
| S-11 | Kodu `All`'a eklememek ya da `LocationStatuses`'tan `remote`'u düşürmek | `VisitExecutionFu09RemoteStartTests.Contract_lists_new_code_and_exact_location_statuses` (AC-9) |
| S-12 | Kapıda kiracı süzgecini ya da `[HasPermission]`'ı kaldırmak | `VisitExecutionFu09RemoteStartTests.Foreign_tenant_plan_is_404_owner_is_200` + `.Start_and_qr_check_keep_record_permission` (AC-10) |
| S-13 | Gün denetimini `<=` yazmak (bugünü de reddetmek) ya da hiç yazmamak | `PlannedVisitFu09ConfirmPastDayTests.Yesterday_is_409_visit_confirm_past_day` + `.Today_is_confirmed` + `.Tomorrow_is_confirmed` (AC-11, AC-12) |
| S-14 | Gün denetimini rıza değerlendirmesinden SONRAYA koymak (rıza kararı yazılır) ya da `DateTimeOffset.UtcNow` bırakmak (saat sabitlenemez) | `PlannedVisitFu09ConfirmPastDayTests.Past_day_refusal_writes_nothing` + `.Utc_boundary_one_second_after_midnight` (AC-11) |
| S-15 | `ConfirmPlannedVisitCommand`'dan bildirimi kaldırmak | `CrmCentralAuditFu09Tests.Commands` (komut listesi: işlem + nesne türü) + `.Refused_confirm_writes_no_record` (AC-13) |
| S-16 | Liste satırında durumu `Derive` yerine plan durumundan hesaplamak | `PlannedVisitFu09ListWorkStatusTests.Row_equals_detail_for_planned` … `.Row_equals_detail_for_cancelled` (AC-14; sekiz durum, sekiz test) |
| S-17 | Satır başına rapor / yürütme okumak (N+1) | `PlannedVisitFu09ListWorkStatusTests.One_bulk_read_each_for_reports_and_executions` (AC-15) |
| S-18 | Satıra `managerAttention` ya da başka alan eklemek | `PlannedVisitFu09ListWorkStatusTests.Row_json_properties_are_today_plus_two` (AC-16) |
| S-19 | Listede read-all kapsamını ya da kiracıyı düşürmek; `[HasPermission]`'ı değiştirmek | `PlannedVisitFu09ListWorkStatusTests.Rep_sees_only_own_and_no_foreign_tenant` + `.List_and_confirm_keep_permissions` (AC-17) |
| S-20 | Parametresiz istekte sıralamak ya da gövdeye `page` / `pageSize` eklemek | `VisitReportFu09ListPagingTests.No_parameters_is_todays_response` (AC-18) |
| S-21 | Tarihi `ExecutedAt`'in yerel saatine göre ya da `to`'yu dışarıda bırakarak süzmek | `VisitReportFu09ListPagingTests.From_minus_one_day_excluded`, `.From_day_start_included`, `.To_day_end_included`, `.To_plus_one_day_excluded`, `.Date_filter_alone_keeps_repository_order` (AC-19) |
| S-22 | `totalCount`'u sayfa boyuna eşitlemek ya da sırayı kararsız bırakmak | `VisitReportFu09ListPagingTests.Total_count_is_before_paging`, `.Order_is_executed_at_desc_then_id`, `.Page_past_end_is_empty`, `.Page_size_only_is_page_one`, `.Page_only_defaults_to_25` (AC-20) |
| S-23 | Aralık dışı değeri kırpmak | `VisitReportFu09ListPagingTests.Invalid_from`, `.Invalid_to`, `.From_after_to`, `.Page_zero`, `.Page_size_zero`, `.Page_size_101`, `.Page_size_100_is_ok` (AC-21) |
| S-24 | Sayfayı kapsam süzgecinden önce uygulamak | `VisitReportFu09ListPagingTests.Scope_before_paging_and_no_foreign_tenant` + `.List_keeps_read_permission` (AC-22) |
| S-25 | Boş listede 400'ü bırakmak, dönem süzgecini düşürmek ya da 100 tavanını kaldırmak | `CompetitorUsageFu09Tests.Empty_ids_lists_period_competitors`, `.Outside_period_excluded`, `.Caps_at_100_dropping_least_seen`, `.Over_100_ids_is_400` (AC-23) |
| S-26 | "hepsi" kipinde 1–4 sayıları gerçek sayıyla sıralamak ya da "<5"i kaldırmak | `CompetitorUsageFu09Tests.Small_cells_tie_and_order_by_id` + `.Large_counts_order_by_count` (AC-24) |
| S-27 | Adı kaynak (birleşmiş) kayıttan almak ya da MDM hatasında 503 dönmek | `CompetitorUsageFu09Tests.Row_carries_mdm_name_and_company`, `.Merged_row_carries_survivor_name`, `.Mdm_down_names_null_counts_intact` (AC-25) |
| S-28 | Kart okuması için ikinci tur okuma yapmak ya da 50 tavanını kaldırmak | `CompetitorUsageFu09Tests.At_most_50_mdm_reads_shared_with_survivor_resolution` (AC-26) |
| S-29 | Rapor okumasında kiracı süzgecini kaldırmak (`VisitReportV2Handlers.cs:808`) ya da mevcut alanı değiştirmek | `CompetitorUsageFu09Tests.Foreign_tenant_competitor_never_listed` + `.Asked_ids_response_is_today_plus_new_fields` + `.Keeps_read_aggregate_permission` (AC-27) |
| S-30 | Set yayımlanmamışken kodu reddetmek | `VisitReportFu09CodeValidationTests.Submit_outcome_free_text_when_unpublished`, `.Submit_item_type_free_text_when_unpublished`, `.Amend_outcome_free_text_when_unpublished`, `.Amend_item_type_free_text_when_unpublished` (AC-28) |
| S-31 | Yayımlı sette bilinmeyen `outcomeCode`'u kabul etmek | `VisitReportFu09CodeValidationTests.Submit_unknown_outcome_is_400`, `.Submit_known_outcome_is_200`, `.Amend_unknown_outcome_is_400` (AC-29) |
| S-32 | `itemType` denetimini atlamak | `VisitReportFu09CodeValidationTests.Submit_unknown_item_type_is_400`, `.Submit_known_item_type_is_200`, `.Amend_unknown_item_type_is_400` (AC-29) |
| S-33 | Okunamayan seti "yayımlanmamış" saymak (fail-open) | `VisitReportFu09CodeValidationTests.Unavailable_set_is_503_and_writes_nothing` + `GatewayReferenceDataValidatorTests.Publication_reader_not_published_404_is_not_published`, `.Publication_reader_500_is_unavailable`, `.Publication_reader_timeout_is_unavailable`, `.Publication_reader_403_is_unavailable` (AC-30) |
| S-34 | `submit` ya da `amend` komutunun bildirimini kaldırmak | `CrmCentralAuditFu09Tests.Commands` (komut listesi: işlem + nesne türü; iki komut ayrı satır) + `.Submit_writes_one_record` + `.Amend_writes_one_record` (AC-31) |
| S-35 | Set kodunu Platform listesine eklemeden sabit yazmak | `CrmReferenceSetDriftGuardTests` (mevcut) + Platform `BusinessReferenceDataConsumableSetsTests` (mevcut) (AC-32) |
| S-36 | Maskeyi herkese ya da kimseye uygulamak | `VwW5Fu09SettingsMaskTests.Read_only_caller_sees_masked` + `.Settings_manager_sees_clear` (AC-33 farklı-çift) |
| S-37 | `null`'ı `***` yapmak, alan adını da gizlemek ya da `PUT` yanıtını maskelemek | `VwW5Fu09SettingsMaskTests.Mask_rule_null_and_no_at`, `.Other_fields_identical`, `.Put_response_unmasked` (AC-34) |
| S-38 | `MayRead` kapısını kaldırmak ya da ayarı kiracısız okumak | `VwW5Fu09SettingsMaskTests.No_key_is_403` + `.Settings_read_is_tenant_scoped` (AC-35) |
| S-39 | Web'e ya da bir resx'e satır eklemek | Fark denetimi (CT-E2 kapısı): `git diff --name-only origin/main...HEAD -- frontend/Diten.Web '*.resx'` çıktısı boş olmalı (AC-36) |
| S-40 | Yeni bir kodu `All` dışında bırakmak ya da tabloda olmayan kod eklemek | `VisitExecutionFu09RemoteStartTests.Contract_lists_new_code_and_exact_location_statuses`, `PlannedVisitFu09ConfirmPastDayTests.Workspace_contract_lists_confirm_past_day`, `VisitReportFu09CodeValidationTests.Report_contract_lists_three_new_codes` (AC-37) |
| S-41 | Defterde borç satırını bırakmak ya da birleşmede öbür dalın sildiği satırı geri eklemek | `AuditTrailStandardTests` (CRM `Debt` sabiti + "liste yalnız küçülür") (AC-13, AC-31) |
| S-42 | Reddedilen `submit` / `amend`'de denetim kaydı yazmak | `CrmCentralAuditFu09Tests.Refused_submit_writes_no_record` + `.Refused_amend_writes_no_record` (AC-31) |
| S-43 | Platform'da izin dışı satır değiştirmek ya da kodu yalnız bir dosyaya eklemek | Fark denetimi (CT-E2 kapısı): `git diff --numstat origin/main...HEAD -- services/Diten.Platform` tam iki satır verir, `2 0 …/appsettings.json` ve `3 0 …/BusinessReferenceDataConsumableSetsOptions.cs`; tek dosyaya ekleme ayrıca `BusinessReferenceDataConsumableSetsTests` (`BusinessReferenceDataConsumableSetsTests.cs:37`) ile kırmızı (AC-38) |

### 17.2 Diğer testler

- CRM birim + API testleri gerçek Mongo test sunucusunda (bugünkü test düzeni); saat her testte `TimeProvider` ile
  sabitlenir.
- Mevcut testler yeşil kalır; özellikle `VisitExecutionW3Tests`, `VwW3EVisitQrTests`, `VisitExecutionW3EDeviceTests`,
  `VisitReportRuntimeTests`, `VisitWorkspaceW2Tests`, `VwW5NotificationsTests`, `CrmCentralAuditF8bTests`,
  `PlannedVisitRbacTests`.
- Build 0 hata; mimari testler (`AuditTrailStandardTests`) taban sınıflarında; `verify_datatable_page.py` gerekmez (ekran yok).

## 18. Ready-for-dev Checklist

- [x] Golden Reference okundu: ekran yok (`golden_reference: none`); backend düzeni mevcut klasörlerde korunur (§10).
- [x] Frontmatter zorunlu alanları dolu; `status: draft`, `runtime_code_allowed: false`, `decision_ids`.
- [x] Layout & Shell Contract: görünüm değişmez, AC-36 ölçer.
- [x] Validation Rules, Failure Path, Authorization, Gateway kararı yazılı.
- [x] Audited Events tablosu dokunulan her yazma komutunu içerir (§21).
- [x] Sayfa yardım metni (UXH-001): yeni sayfa yok → gerekmez; tur yok.
- [x] **K-FU09-1 (kapalı — Beste, 2026-12-08):** `kind=remote` yalnız `remote-visit`, `phone`, `digital-detailing`
  türünde; `event`, boş ve bilinmeyen tür dahil öteki her tür 409 `visit_remote_not_allowed`, her tür ayrı test —
  §3.1, §4.1, §12, AC-8, S-10.
- [x] **K-FU09-2 (kapalı — Beste, 2026-12-08):** set kodları `crm-visit-feedback-outcome` ve `crm-visit-sample-item-type`;
  set içeriği Faz F işi (veri sahibi + MOD-0048) — §3.4, §4.4.
- [x] **K-FU09-3 (kapalı — Beste, 2026-12-08; XMC-001 sahip izni):** iki set kodunu Platform tüketilebilir set
  listesine FU09 kendisi ekler ("bunu biz ekleyelim, platform tarafına da biz bakıyoruz"); yalnız §5'teki iki dosya,
  Platform testinde satır değişikliği yok — §5, §6, AC-32, AC-38.
- [x] **K-FU09-4 (kapalı — Beste, 2026-12-08):** `SubmitVisitReportCommand` ve `AmendVisitReportCommand` yol b'ye alınır,
  K2 sınıfı değil; defterden toplam üç satır çıkar (`:99`, `:176`, `:63`) — §5, §21, AC-31.
- [ ] CT-APR-02 bağımsız inceleme (UYGUN ya da açık engel yok) + CT-APR-01 onay satırı.
- [ ] `status: ready-for-dev` + `runtime_code_allowed: true` sahip kararı.

**Dış bağımlılıklar (FU09 kodu değil):**

| Bağımlılık | Sahip | Ne zaman |
|---|---|---|
| MDM toplu okuma (kimlik listesiyle `name`, `company`, `mergedIntoId`) — 50'den fazla satırın hepsine ad için | MDM sahibi (XMC-001; FU09 MDM'ye dokunmaz) | gerekmez: yokken davranış §4.3 (ilk 50, `namesResolved = false`). Soru MDM sahibine bilgi olarak iletilir; gelirse ayrı küçük iş |
| §5-9 setlerinin oluşturulması ve yayımı, mobilin bugün gönderdiği değer listesi | veri sahibi + MOD-0048 (Faz F); liste mobil ekipten (mobil cevaplar soru 9) | FU09 kodu beklemez (yayımlanmamış = bugünkü davranış); kural yayım günü devreye girer |
| Web v1 rapor ekranının seçiciye dönmesi | CRM Web (Faz F yayım kapısı) | set yayımından ÖNCE (§11, §20) |
| Birleşme sırası (K-FC-16) | Beste | MOD-0155-FU08 ve MOD-0162-FU06 ÖNCE birleşir. Üçü de `tests/architecture/audit-ledger/Diten.CrmService.md` `## Bilinen borç`'tan satır siler ve `AuditTrailStandardTests.cs:65` CRM `Debt`'ini düşürür (bugün 167; FU08 −2, FU06 −5, FU09 −3). FU09 en son birleşir: main'i alır, yalnız kendi üç satırını siler, sayıyı o günkü değerden düşer; sıra bozulursa defter satırları elle birleştirilir, hiçbir dal öbürünün sildiği satırı geri eklemez |
| G8 (CRM 403 gövdesi) | MOD-0149-FU01 | bağımsız: FU09 testleri 403'ü durum koduyla okur |
| Temsilci rolüne `crm.visit-report.read-aggregate` (A20-6b) | kiracı yöneticisi (rol işi, kod değil) | P-3 mobil canlı kullanımı öncesi |

## 19. Implementation Notes / Decisions

- **Kilitli sahip kararları (Beste, 2026-12-07 ve 2026-12-08; bu dalda eklenen karar kaydı `docs/records/decisions/2026-12/crm-mobile-faz-c-owner-decisions-01.md`):**

  | Kimlik | Karar (özet) | Pakette |
  |---|---|---|
  | K-FC-1 | üç paket; FU09 kapsamı sekiz madde | §0, §2 |
  | K-FC-2 | muafiyet yalnız uzak türde; `field-visit` + `remote` 409; yeni kapalı değer `remote` | §3.1, §4.1, §4.6, AC-1…AC-9 |
  | K-FC-3 | uzak ziyarette cihaz işaretleri kaydedilir, ret sebebi değil | §4.1, AC-5 |
  | K-FC-4 | geçmiş gün onayı 409 `visit_confirm_past_day`; UTC bugün Faz G'de değişir | §3.2, AC-11, AC-12 |
  | K-FC-5 | yalnız `GET api/crm/planned-visits` liste satırı | §3.2, §4.2, AC-14…AC-17 |
  | K-FC-6 | P-4 parametreleri isteğe bağlı; parametresiz = bugün; `pageSize` ≤ 100 | §4.3, AC-18…AC-22 |
  | K-FC-7 | P-3 "hepsi" kipi ≤ 100, ad + firma MDM'den, 50 üstü MDM sahibine, < 5 kuralı aynen | §4.3, AC-23…AC-27 |
  | K-FC-12 | §5-9 yayımlanmamış = serbest metin; yayımlı = bilinmeyen kod 400 | §4.4, AC-28, AC-29 |
  | K-FC-13 | maske `***@alan.com`, adres yoksa `null`, `.settings.manage` olmayana | §4.5, AC-33, AC-34 |
  | K-FC-16 | Faz C dalları FU08 ve FU06'dan sonra birleşir | §5, §18 |
  | K-FU09-1 | `kind=remote` yalnız üç uzak türde; öteki her tür (`event`, boş, bilinmeyen) 409 `visit_remote_not_allowed` | §3.1, §4.1, §12, AC-8 |
  | K-FU09-2 | set kodları `crm-visit-feedback-outcome`, `crm-visit-sample-item-type`; içerik Faz F | §3.4, §4.4 |
  | K-FU09-3 | iki kodu Platform listesine FU09 ekler (XMC-001 sahip izni — Beste) | §5, §6, §7, AC-32, AC-38 |
  | K-FU09-4 | `submit` / `amend` yol b, K2 değil; defter toplam −3 | §5, §21, AC-31 |

- **Kararın doldurduğu boşluklar (paket yorumu, sahip kararı değil — inceleme bunları denetlemeli):**
  - §5-9 "set okunamadı" durumu K-FC-12'de yok. Yayımlanmamış set ile okunamayan set bugün tek durumdur (`SetMissing`);
    FU09 ikisini ayırır ve okunamayanı 503 yapar (aynı rapor akışındaki neden doğrulaması emsali, fail-closed). Ayırmadan
    "yayımlanmamış" saymak, Platform kesintisinde bilinmeyen kodu sessizce kabul ederdi.
  - P-4'te `page` / `pageSize` varsayılanı (1 / 25), aralık dışında 400 ve sayfalı sıra K-FC-6'da yok; W5 bildirim
    listesinin mobilin bildiği kuralı alındı. Sayfasız istekte sıra değişmez (geriye uyum).
  - P-3'te "hepsi" kipinin sırası ve 100 kesmesi K-FC-7'de yok; < 5 kuralının sırayla delinmemesi için 1–4 tek grup.
  - P-3'te ad ve firma her iki kipte eklenir (K-FC-7 "her satıra").
  - Confirm'de gün kuralının sırası iptal emsaliyle aynı (geçişten sonra, sürüm ve rızadan önce); ret rıza kararını yazmaz.
  - Muaf uzak başlangıçta koordinat kaydedilir (mobil cevaplar soru 5: "konum kaydedilir, bayrak / 409 yok"), mesafe
    hesaplanmaz.
- **Araştırmadan sapmalar (yeniden ölçüm):** fotoğraf kuralı `VisitExecutionCommandHandlers.cs:170-175` (araştırma
  169-175: 169 boş satır); ayrıntı alanları `PlannedVisitModels.cs:104-108` (araştırma 103-108: 103 bir önceki alan);
  `CampaignId` `PlannedVisitModels.cs:30` (araştırma bir yerde `:31`). Öteki atıflar aynı.
- **Ölçülen ek bulgular:**
  - `GatewayMdmCompetitorClient.ResolveSurvivorsAsync` 50'den fazla kimlikte kalanları sessizce kendisi sayar ve yine de
    `mergeResolved = true` döner (`GatewayMdmCompetitorClient.cs:93-104`, `VisitReportV2Handlers.cs:816-817`, `:847`).
    FU09 bu bayrağın anlamını DEĞİŞTİRMEZ (mevcut sözleşme); yeni `namesResolved` dürüst bayraktır. Ayrı takip (§20).
  - `ConfirmPlannedVisitHandler` rıza reddinde rıza kararını yazıp başarısız döner (`ConfirmPlannedVisitHandler.cs:111-119`);
    ortak iletici yalnız başarılı komutu yazdığı için bu yazım merkezi kayda girmez. FU09 bu davranışı değiştirmez; §21.
  - Ayar okuma ucunda `[HasPermission]` özniteliği YOK; kapı eylem içi VEYA kuralıdır (`VisitNotificationsController.cs:31-33`).
    FU09 bu kapıyı korur ve testle sabitler (AC-35).
- **Plan hizalaması:** `docs/roadmap/plans/**` altında MOD-0155 için plan satırı yok (2026-12-07 araması: yalnız kimlik
  göçü belgesi ve bir başka modülün taban dosyası anıyor) → dilim tablosunda `plan kimliği yok` / `plan satırı yok`.

## 20. Follow-up Items

- `CampaignId`'nin temsilciye dönen planlı ziyaret liste satırından gizlenmesi (ARCH GATE) — ayrı küçük iş; sunucuda mı,
  yalnız temsilci rolü için mi olacağı o işte sahibe sorulur (karar kaydı "Faz C dışında tutulan bulgu").
- Web v1 rapor ekranının (`visit-execution.js`) `outcomeCode` / `itemType` için set seçicisine dönmesi — Faz F yayımından önce.
- `mergeResolved`'in 50 üstü kimlikte dürüst olmaması — ayrı takip (MDM toplu okumasıyla birlikte çözülebilir).
- Rapor listesi ve ayrıntısına `workStatus` / `reportDeadline` (K-FC-5 "şimdi değil").
- "Bugün"ün kiracı saat dilimine göre tanımı — Faz G.

## 21. Audited Events (Denetlenen Olaylar)

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`
tablosunda `crm-merkezi-iletim | b | işaret | ICentralAuditDeclaration` kabul edilmiş (`:18`). Engel yok.

**Yeni yazma komutu YOK.** FU09 yeni komut, yeni uç ya da yeni yazma yolu eklemez. Aşağıdaki tablo FU09'un davranışına
dokunduğu mevcut yazma komutlarıdır (§10.1 geçiş kuralı: dokunulan iş mevcut komutları da kapsar).

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| `StartVisitExecutionCommand` (mevcut; uzak muafiyet ve yeni ret) | Create | VisitExecution | b | değişmez (zaten bildirir, `VisitExecutionModels.cs:174-191`); ret kayıt yazmaz | — |
| `ConfirmPlannedVisitCommand` (mevcut; gün kuralı) | Lifecycle | PlannedVisit | b | kimlik (komutun `PlannedVisitId`'si); durum `planned → confirmed` | — (defterde borç satırı `Diten.CrmService.md:99` çıkar) |
| `SubmitVisitReportCommand` (mevcut; kod doğrulaması) | Lifecycle | VisitReport | b (K-FU09-4) | kimlik (yanıttaki rapor); durum `→ submitted` | — (borç satırı `:176` çıkar) |
| `AmendVisitReportCommand` (mevcut; kod doğrulaması) | Update | VisitReport | b (K-FU09-4) | kimlik; düzeltme sayısı artar (eski / yeni değer alan içi geçmişte, `Amendments`) | — (borç satırı `:63` çıkar) |

**Yazma komutu olmayan değişiklikler.** Liste satırı alanları, rapor listesi parametreleri, rakip kullanımı ve ayar
maskesi okumadır; denetim kaydı yazmaz, istisna satırı gerekmez. CRM istisna sabiti 0 kalır.

**K2 sınıfı değil (K-FU09-4 gerekçesi).** Planlı ziyaret onayı ve ziyaret raporu kimlik, rol / izin, kiracı durumu,
GxP kaydı (belge, imza, sapma, eğitim, kalite olayı) ya da KVKK özel nitelikli veri değiştirmez; advers olay bilgisi PV
posta kutusuna ayrı bildirimle gider (W5 `crm.visitreport.adverseevent`), raporun kendisi saha satış kaydıdır. Emsal
K-AUD-2 (`CrmCentralAudit.cs:13-18`). Kayda yazılmayanlar: geri bildirim ve not metinleri, kişi adları, konum, numune
miktarları (AUD-001 §3).

**Bilinen boşluk (değişmez).** Onayın rıza reddi rıza kararını yazıp başarısız döner; ortak iletici başarısız komutu
yazmaz (`CentralAuditBehavior`), bu yazım merkezi kayda girmez. FU09 bunu ne düzeltir ne kötüleştirir; yeni bir sessiz yazım
eklemez (gün reddi hiçbir şey yazmaz — AC-11).

**Defter ve test etkisi.** `Diten.CrmService.md` `## Bilinen borç` 3 satır küçülür (`:99`, `:176`, `:63`);
`AuditTrailStandardTests.cs:65` CRM `Debt` = uygulama günündeki değer − 3; `Exceptions: 0` aynen; yeni iz ve
istisna satırı yok. Birleşme sırası §18.

## Mobil notu (mobil ekip — Cihan)

> CRM'den mobil ekibe; FU09 main'e girdiğinde geçerli olur. O güne kadar bugünkü davranış sürer.

1. **Uzaktan ziyaret (A20-9, §5-5).** Planlı ziyaretin türü `remote-visit`, `phone` ya da `digital-detailing` ise
   `kind=remote` ile başlatın: konum ve başlangıç fotoğrafı istenmez; konum gönderirseniz kaydedilir, bayrak ya da 409
   üretmez. Yanıtta `location.status = "remote"` gelir — bu yeni kapalı değeri tanıyın. Sahada (`field-visit`) planlanmış
   ziyaret `kind=remote` ile başlatılırsa `409 visit_remote_not_allowed`. Etkinlik (`event`) ve türü boş ziyaret dahil
   öteki her tür için de aynı 409. Cihaz beyanını uzak ziyarette de göndermeye devam edin (kayıt edilir, ret sebebi değil).
   QR ön kontrolü (`qr-check`) başlangıçla aynı cevabı verir.
2. **Sözleşme ucu.** `GET api/crm/visit-execution/contract` yanıtı `locationStatuses` listesini (6 değer) ve
   `errorCodes`'ta yeni kodu taşır; sabit gömmeyin, buradan okuyun.
3. **Geçmiş günün onayı (§5-12).** Planlanan günü bugünden (UTC) önce olan ziyaret onaylanırsa
   `409 visit_confirm_past_day`. İptal kuralıyla aynı (`visit_cancel_past_day`).
4. **Planlı ziyaret listesi (A05-2.6).** `GET api/crm/planned-visits` satırları artık `workStatus` ve `reportDeadline`
   taşır (ayrıntıdakiyle aynı anlam). Ayrıntıyı yalnız bunlar için çağırmanız gerekmez.
5. **Rapor listesi (P-4).** `GET api/crm/visit-report?from=yyyy-MM-dd&to=yyyy-MM-dd&page=1&pageSize=25`. Hepsi isteğe
   bağlı; hiçbiri yoksa bugünkü tam liste. Tarih `executedAt`'in UTC günüdür, iki uç dahil. `pageSize` 1–100; aralık
   dışı `400 visit_report_list_query_invalid` (kırpılmaz). Sayfalı istekte sıra `executedAt` azalan; `totalCount` toplam
   sayıdır.
6. **Rakip kullanımı (P-3).** `competitorIds` göndermezseniz seçili dönemde (`months`, varsayılan 3) raporlarda görülen
   rakipler gelir (en çok 100). Her satırda `name` ve `company` vardır; MDM okunamazsa ya da satır 50'yi aşarsa bu ikisi
   `null` olabilir ve gövdede `namesResolved: false` gelir — o zaman kimliği gösterin. Sayılar 1–4 ise `"<5"` (aynen).
7. **Rapor kodları (§5-9).** `feedback.outcomeCode` (`crm-visit-feedback-outcome`) ve `samples[].itemType` (`crm-visit-sample-item-type`)
   için set yayımlanınca (Faz F) bilinmeyen kod
   `400 visit_report_outcome_code_unknown` / `visit_report_sample_item_type_unknown`; set okunamazsa
   `503 reference_data_unavailable` (yeniden deneyin). Yayımdan önce bugünkü serbest metin geçerli. **Sizden istenen:**
   iki uygulamanın bu alanlara bugün gönderdiği değerlerin listesi (mobil cevaplar soru 9).
8. **Bildirim ayarı.** `GET api/crm/visit-notifications/settings`'i çağırmayın (W5 notu AÇIK-1); çağrılırsa
   `.settings.manage` olmayana adresler `***@alan.com` gelir.
9. **Hata dizisi.** Kodu konumundan değil biçiminden tanıyın (`^[a-z0-9_]+$`); bu uçlarda sıra `[mesaj, kod]`.
   Tanımadığınız yeni kodu genel hata olarak gösterin.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Başlangıç kuralları — uzak muafiyet, `field-visit` + `remote` 409, `location.status = remote`, sözleşme eki, kiracı ve yetki sabitleme (AC-1…AC-10, AC-37 yürütme kodu; S-1…S-12, S-40 yürütme parçası) — çekirdek | Başlangıç kuralları, Uzak başlangıç ve konum kaydı, Mobil sözleşme değişiklikleri — kapalı tablo, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events (Denetlenen Olaylar), Mobil notu (mobil ekip — Cihan) | CT-E2 + mobil ekip teyidi (E4: mobil uygulamadan bir uzak, bir saha başlangıcı) | plan kimliği yok | plan satırı yok |
| DL-2 | Planlı ziyaret — DL-1'den bağımsız; günü geçen onay 409, onayın merkezi denetimi ve defter satırı, liste satırına `workStatus` / `reportDeadline` (AC-11…AC-17, AC-37 çalışma alanı kodu; S-13…S-19, S-40 parçası, S-41) | Planlı ziyaret, Planlı ziyaret liste satırı, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events (Denetlenen Olaylar) | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Rapor — DL-1'den bağımsız; P-4 tarih / sayfa, P-3 "hepsi" kipi + ad / firma, §5-9 kod doğrulaması ve yayım okuyucusu, gönderme / düzeltme denetimi (AC-18…AC-32, AC-36, AC-37 rapor kodları, AC-38; S-20…S-35, S-39, S-40 parçası, S-41…S-43); Platform set listesine iki kod (K-FU09-3) | Rapor listesi ve rakip kullanımı, Rapor kod doğrulaması, Rapor listesi ve rakip kullanımı kuralları, Rapor kodları (§5-9), Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events (Denetlenen Olaylar) | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Bildirim ayarı maskesi — DL-1'den bağımsız (AC-33…AC-35; S-36…S-38) | Bildirim ayarı maskesi, Posta adresi maskesi, Authorization Convention, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |

## Handoff

- **Sıradaki adım:** CT-APR-02 bağımsız inceleme (yazandan ayrı oturum) → CT-APR-01 onay
  satırı → `ready-for-dev` sahip kararı.
- **Beste'ye:** §19'daki "kararın doldurduğu boşluklar" listesinin onayı (K-FU09-1…K-FU09-4 2026-12-08'de kapandı).
- **MDM sahibine (bilgi):** 50'den fazla rakip kimliği için toplu kart okuması ihtiyacı (§18); FU09 MDM'ye dokunmaz.
- **Mobil ekibe:** "Mobil notu" bölümü; §4.6 kapalı tablo. §5-9 değer listesi isteği.
- **Birleşme sırası:** FU08 → MOD-0162-FU06 → FU09 (K-FC-16; §18).
- Bu paket kod, commit, push ya da dağıtım izni değildir.
