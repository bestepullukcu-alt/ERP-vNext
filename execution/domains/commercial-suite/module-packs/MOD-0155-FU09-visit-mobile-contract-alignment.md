---
id: MOD-0155-FU09
name: Visit Mobile Contract Alignment
parent: MOD-0155
parent_name: Field Sales / Visit Planning
siblings: MOD-0155-FU01 (Planned Visit) · MOD-0155-FU02 (Visit Report) · MOD-0155-FU08 (Work Center Visit Provider) · MOD-0155-FU03 / FU04 / FU05 / FU06 / FU06B / FU07
domain: commercial-suite
service: Diten.CrmService
frontend: ziyaret sunum sayfasının tür düğmesi (iki JS; K-FU09-8, K-FU09-10) ve hekim / eczane rapor sayfalarının ziyaret türü alanı (dört JS; K-FU09-9) — görünüm dosyası ve metin değişmez (§11)
shell: none
golden_reference: none (yeni ekran yok; on küçük sunucu kuralı ve sözleşme eki — Golden DataTable yüzeyi değil, `verify_datatable_page` gerekmez)
data_mode: n/a (liste ekranı yok)
entity_base: n/a (yeni entity yok; dokunulan kayıtlar mevcut EntityBase türleri — PlannedVisit, VisitExecution, VisitReport, VisitNotificationSettings)
status: draft
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0155-fu09-visit-mobile-contract-alignment
started: 2026-12-07
target: TBD (sahip onayı + CT-APR-02 bağımsız inceleme + ready-for-dev geçişi sonrası; birleşme FU08 ve MOD-0162-FU06'dan sonra — K-FC-16)
form_field_count: 0
decision_ids: [K-FC-1, K-FC-2, K-FC-3, K-FC-4, K-FC-5, K-FC-6, K-FC-7, K-FC-12, K-FC-13, K-FC-16, K-FU09-1, K-FU09-2, K-FU09-3, K-FU09-4, K-FU09-5, K-FU09-6, K-FU09-7, K-FU09-8, K-FU09-9, K-FU09-10]
predecessor: MOD-0155-FU01 (PlannedVisit, onay, iptal) · MOD-0155-FU02 (rapor, 48 saat kuralı, VisitWorkStatus) · WP-VW-W3 / W3E (yürütme, konum, fotoğraf, QR) · WP-VW-W4 (rapor v2, rakip kullanımı) · WP-VW-W5 (bildirim ayarı)
consumers: mobil uygulamalar (Android, iOS — Cihan'ın ekibi) · Web (eklemeli alanlar; sunum sayfasının tür düğmesi, rapor sayfalarının tür alanı §11)
dependencies:
  - MOD-0155 (parent — saha ziyaret kayıt sistemi)
  - MOD-0155-FU01 / FU02 / WP-VW-W3 / W4 / W5 (ZORUNLU ÖNCÜL — bu FU onların kurallarını daraltır ya da eklemeli alan ekler; kaydı yeniden şekillendirmez)
  - MOD-0048 (Business Reference Data — §5-9 setlerinin yayımı Faz F işi; bu FU yalnız yayımlanmış seti okur)
  - MDM rakip ürün okuması (mevcut `GET api/mdm/competitor-products/{id}`; yeni MDM ucu YOK — 50 üstü toplu okuma dış bağımlılık, §18)
  - Platform tüketilebilir set listesi (`BusinessReferenceData:ConsumableSets`) — iki set kodunu FU09 kendisi ekler (K-FU09-3; XMC-001 sahip izni, Beste 2026-12-08; §5); dağıtım sırası Platform → CRM (K-FU09-5; §8)
---

# MOD-0155-FU09 — Ziyaret mobil sözleşme hizalaması

> **⛔ TASLAK — KOD YETKİSİ YOKTUR (`runtime_code_allowed: false`).**
> Bu paket bir planlama + hazırlık belgesidir. `ready-for-dev` geçişi ve kod izni AYRI sahip kararıdır; önce CT-APR-02
> bağımsız inceleme, sonra CT-APR-01 onay satırı gerekir. `@orchestrator` bu paketle kod yazamaz.
>
> **Ne getirir (beş dilim; Faz C'den sekiz madde ve ziyaret türü kuralı):** CRM mobil backend planının Faz C maddelerinden MOD-0155'e düşen sekizi
> (K-FC-1): uzaktan ziyarette konum ve başlangıç fotoğrafı muafiyeti (A20-9, §5-5), günü geçen ziyaretin onayına 409
> (§5-12), planlı ziyaret liste satırına `workStatus` / `reportDeadline` (A05-2.6), rapor listesinde tarih ve sayfa (P-4),
> rakip kullanımında "liste boşsa dönemde görülenler" + ad ve firma (P-3), rapor kodlarının referans setine karşı
> doğrulanması (§5-9), bildirim ayarında posta adresi maskesi (W5-1). İncelemelerden doğan tür kuralı (K-FU09-8, 9, 10):
> uzaktan başlayan ziyaret yüz yüzeye dönmez, rapordaki ziyaret türü gerçek ziyaretle aynıdır (DL-1, DL-5).
>
> **Kaynak:** sahip kararları K-FC-1…K-FC-17 (Beste, 2026-12-07;
> `docs/records/decisions/2026-12/crm-mobile-faz-c-owner-decisions-01.md`). Bu FU K-FC-2, 3, 4, 5, 6, 7, 12, 13 ve 16'nın
> sahibidir; kapsamı K-FC-1 çizer. Mobil cevap belgeleri: PR #508 (dal `docs/crm/mobile-backend-answers-2026-12-07-r2`,
> 8993d858e). Tüm kod atıfları `origin/main` 108e6137e'den ölçüldü (2026-12-07); üçüncü turun (K-FU09-5, K-FU09-6, inceleme
> F-1…F-9) yeni atıfları `origin/main` 6b1be4f2d'den ölçüldü (2026-12-08; dokunulan CRM ve Platform dosyaları 108e6137e ile
> aynı — `git diff --stat 108e6137e 6b1be4f2d -- services/Diten.CrmService services/Diten.Platform tests/architecture` boş).
>
> **Dördüncü tur (2026-12-09).** Mobilin 8 Aralık sorusu 11 üzerine sahip kararı K-FU09-7 (Beste, 2026-12-09): sözleşme
> ucu uzaktan başlatılabilen türleri `remoteAllowedVisitTypes` olarak döner; mobil "Uzaktan" seçeneğini bu listeye göre
> gösterir, listeyi koda gömmez (§3.1, M-4, AC-9, S-51, Mobil notu madde 2). Atıflar `origin/main` a728bdab6'dan ölçüldü
> (`VisitExecutionModels.cs:104-131` değişmedi).
>
> **Beşinci tur (2026-12-16).** CT-APR-02 (`docs/records/reviews/MOD-0155-FU09/2026-12-16-d28f8602.md`, KOŞULLU, 0 engel)
> F-9…F-17 işlendi (§19 "Tur 5 işlenişi"). Yeni atıflar `origin/main` 9833e66d6'dan ölçüldü; FU09'un dokunduğu CRM
> kökleri 108e6137e'den bu yana kaymadı (inceleme ölçümü).
>
> **Altıncı tur (2026-12-25).** CT-APR-02 (`docs/records/reviews/MOD-0155-FU09/2026-12-25-c5c5a62c.md`, KOŞULLU, 0 engel)
> F-14 ve F-18…F-25 işlendi (§19 "Tur 6 işlenişi"). Kayan satır atıfları `origin/main` b0b6c0e02'den yeniden ölçüldü
> (`AuditTrailStandardTests.cs:68` 911ed3a72'den). K-FU09-8 (`capture` / `finish` ile tür değişimi) **sahip kararı,
> 2026-12-25** (Beste; §18).
>
> **Yedinci tur (2026-12-26).** CT-APR-02 tur 6 (`docs/records/reviews/MOD-0155-FU09/2026-12-26-6851772c.md`, KOŞULLU,
> 0 engel) F-26…F-33 işlendi (§19 "F-26…F-33 işlenişi"). Sahip kararları K-FU09-9 (rapordaki ziyaret türü) ve K-FU09-10
> (yüz yüzeye dönüş yalnız uzaktan başlayanda kapalı) — Beste, 2026-12-26. Yeni atıflar yerel `origin/main` 5f2784028'den
> ölçüldü.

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
| A20-9 + §5-5 uzaktan başlatma | `kind=remote` konum ve fotoğraf kuralına türe bakmadan girer; `capture` / `finish` türü serbestçe değiştirir | uzak tür (`remote-visit`, `phone`, `digital-detailing`) + `remote` → konum ve fotoğraf muaf, `location.status = remote`; `field-visit` + `remote` → 409; başladıktan sonra tür değişimi aynı kurala bağlı, uzaktan başlayan yüz yüzeye dönemez | K-FC-2, K-FC-3, K-FU09-8, K-FU09-10 |
| Rapor v2'de ziyaret türü | taslak, gönderme ve düzeltme her bilinen `visitKindCode`'u kabul eder; telefonla yapılan ziyaret "yüz yüze" raporlanabilir | rapordaki tür yürütme kaydındaki türe eşittir, değilse 409; Web'de kilitli gelir | K-FU09-9 |
| §5-12 onay | günü geçmiş ziyaret onaylanır | planlanan gün < bugün (UTC) → 409 `visit_confirm_past_day` | K-FC-4 |
| A05-2.6 liste satırı | `workStatus` / `reportDeadline` yalnız ayrıntıda | `GET api/crm/planned-visits` satırında da | K-FC-5 |
| P-4 rapor listesi | tarih ve sayfa yok | `from` / `to` / `page` / `pageSize` isteğe bağlı; parametresiz istek bugünkü tam liste | K-FC-6 |
| P-3 rakip kullanımı | boş liste 400; satırda yalnız kimlik | boş liste → dönemde görülen rakipler (≤ 100); satıra ad + firma; < 5 hücre kuralı aynen | K-FC-7 |
| §5-9 rapor kodları | 80 karakter serbest metin | set yayımlıysa bilinmeyen kod 400; yayımlı değilse bugünkü gibi; okunamazsa 503. "Tüketilemez" set işareti süreç ömrü yerine 5 dk sürer; dağıtım sırası Platform → CRM | K-FC-12, K-FU09-5 |
| W5-1 ayar okuması | PV / MSL adresi `.read` sahibine açık | `.settings.manage` olmayana `***@alan.com` | K-FC-13 |

**Yeni kullanıcı metni yok.** Mobil uygulama kodun kendi dilindeki metnini gösterir (`errors[]` içindeki mesaj
geliştiricinindir — mobil cevaplar soru 10); Web görünümü ve metni değişmez (§11). Kiracı modülünün 7 dil kuralı (en, tr, fr, es,
zh, ar, ru) bu yüzden yeni resx satırı doğurmaz; AC-36 bunu fark denetimiyle ölçer.

## 2. Ownership and Boundaries

**Kapsam içi (CRM — Beste):**
- Yürütme başlangıç kapısı: tür × `kind` kuralı, uzak muafiyet, yeni konum durumu ve sözleşme eki; `capture` / `finish` ile tür
  değişimi (K-FU09-8, K-FU09-10) (§3.1).
- Rapor v2 taslak, gönderme ve düzeltmede ziyaret türünün yürütme kaydına bağlanması; ön doldurma yanıtına izinli türler
  (K-FU09-9) (§3.6, §4.7).
- Planlı ziyaret onayına gün kuralı; liste satırına iki türetilmiş alan (§3.2).
- Rapor listesine tarih / sayfa; rakip kullanımına "hepsi" kipi + ad / firma (§3.3).
- v1 rapor gönderme ve düzeltmede `outcomeCode` / `itemType` set doğrulaması (§3.4); CRM'in "tüketilemez set" işaretinin
  süreli olması ve Platform → CRM dağıtım sırası (K-FU09-5; §3.4, §4.4, §8).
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
- "Bugün"ün tanımı (UTC) — K-FC-4'ün MOD-0155 kısmı MOD-0155-FU11 (iş saati; OD-12 A — dal `docs/crm/mod0155-fu11-pack-01`, taslak) ile öne alındı. OD-12 A: FU09 ve FU11'den hangisi ikinci birleşirse üç noktayı — onay gün kuralı (§3.2), rapor listesi gün süzgeci (§4.3), liste satırının `workStatus` / `reportDeadline`'ı (§4.2) — iş saatine o bağlar; FU09 önce birleşirse bugünkü UTC kuralını kullanır (tur 5 F-12).
- Yürütmesi başlamış planın `VisitType`'ının değiştirilmesi (`UpdatePlannedVisitHandler`) — bilinen sınır (§18), izleme işi (§20).
- `.antigravity/**`, Web görünümleri ve resx, §5'teki altı JS dışındaki Web kodu, başka domain'ler.

**SoR sınırı.** Planlı ziyaret, yürütme, rapor ve bildirim ayarı CRM'de (MOD-0155) kalır. Rakip ürün kaydı MDM'de;
CRM yalnız okur. Referans setleri MOD-0048'de; CRM yalnız okur.

## 3. Owned Objects

**Yeni yazma komutu YOK.** Yeni uç YOK. Değişen her şey mevcut bir handler'ın kuralı, mevcut bir DTO'nun eklemeli alanı ya
da mevcut bir sorgunun eklemeli parametresidir. Üç mevcut yazma komutu merkezi denetim bildirimini kazanır (§21).

### 3.1 Başlangıç kuralları

| Tür | Ad | Değişiklik |
|---|---|---|
| Kapı | `VisitStartGate.PlanAsync` (`VisitQrCheck.cs:21-41`) | `kind` bilinen değerse ve `remote` ise planın `VisitType`'ı uzak türler kümesinde değilse 409 `visit_remote_not_allowed`. Kapı başlangıç ve QR ön kontrolünün ortak kapısıdır (`VisitQrCheck.cs:158`, `VisitExecutionCommandHandlers.cs:114`); iki uç aynı cevabı verir |
| Kural | `VisitExecutionRules` (yeni sabit) `RemoteExemptVisitTypes` = {`remote-visit`, `phone`, `digital-detailing`} | tür sabitleri `PlannedVisit.cs:411-422`; `event`, boş ve bilinmeyen tür bu kümede DEĞİL → `remote` ile 409 (K-FU09-1) |
| Handler | `StartVisitExecutionHandler` (`VisitExecutionCommandHandlers.cs:106-180`) | muaf uzak başlangıçta konum kuralı (`:138-144`) ve fotoğraf kuralı (`:170-175`) uygulanmaz; konum kaydı §4.1'deki gibi yazılır. Koordinat biçim denetimi (`:120-124`), QR (uzakta zaten `not_applicable`, `VisitQrVerifier.cs:67`) ve cihaz beyanı (`:164-168`) AYNEN |
| Sabit | `VisitLocationStatus.Remote = "remote"` + yeni `VisitLocationStatus.All` (`VisitExecution.cs:298-305`) | kapalı küme: `ok`, `far`, `missing`, `inaccurate`, `account_unknown`, `remote` |
| Sabit | `VisitExecutionErrorCodes.RemoteNotAllowed = "visit_remote_not_allowed"` (409) + `All`'a ekleme (`VisitExecutionContract.cs:22-73`) | mobil sözleşme `GET api/crm/visit-execution/contract` `errorCodes`'ta görür |
| DTO | `VisitExecutionContractDto` (`VisitExecutionModels.cs:104-131`) eklemeli `LocationStatuses` ve `RemoteAllowedVisitTypes` (sonda, isteğe bağlı parametre — W3E alanlarının kalıbı; K-FU09-7) | sözleşme ucu `VisitLocationStatus.All`'u ve kapının kullandığı **aynı** `VisitExecutionRules.RemoteExemptVisitTypes` kümesini döner (`VisitExecutionQueryHandlers.cs:44-59` kalıbı); ikinci bir liste yazılmaz |
| Kural (K-FU09-8, K-FU09-10 — sahip kararları) | `VisitExecutionRules.KindChange(plan, execution, kind)` (yeni) | `capture` ve `finish`'in ortak yolunda (`VisitExecutionCaptureHandler.WriteAsync`, `VisitExecutionCommandHandlers.cs:340-427`) biçim denetiminden (`:380`) hemen sonra, kategori denetiminden (`:385`) önce çağrılır; §4.1 "Tür değişimi" tablosu; başlangıç türünü `execution.Location.Status`'tan okur, yeni alan yok. Bugün `ApplyCapture` gövdedeki `kind`'ı plan türüne bakmadan yazar (`VisitExecutionRules.cs:281-286`; `:152` yalnız bilinen değeri denetler) |
| Sabit (K-FU09-8) | `VisitExecutionErrorCodes.KindChangeNotAllowed = "visit_kind_change_not_allowed"` (409) + `All` | uzaktan **başlamış** ziyaretin yüz yüzeye çevrilmesinin reddi (K-FU09-10) |

### 3.2 Planlı ziyaret

| Tür | Ad | Değişiklik |
|---|---|---|
| Handler | `ConfirmPlannedVisitHandler` (`ConfirmPlannedVisitHandler.cs:41-109`) | `TimeProvider` alır (bugün `DateTimeOffset.UtcNow`, `:102`); geçiş denetiminden (`:60-65`) sonra, sürüm ve rıza denetiminden (`:67-100`) ÖNCE: `PlannedDate < bugün (UTC)` → 409 `visit_confirm_past_day`. Ret hiçbir şey yazmaz (rıza kararı da yazılmaz) |
| Sabit | `VisitWorkspaceErrorCodes.ConfirmPastDay = "visit_confirm_past_day"` + `All` | emsal: iptalin `CancelPastDay` sabiti aynı dosyada (`VisitWorkspaceErrorCodes.cs:20`); kural iptalle aynı (`CancelPlannedVisitHandler.cs:93-103`) |
| Command | `ConfirmPlannedVisitCommand` | yalnız `ICentralAuditDeclaration` (yol b; §21) — davranış değişikliği handler'da |
| DTO | `PlannedVisitListItemDto` (`PlannedVisitModels.cs:11-45`) eklemeli `WorkStatus` (string?) ve `ReportDeadline` (DateTimeOffset?) | ayrıntıdaki alanlarla aynı ad ve anlam (`PlannedVisitModels.cs:104-108`); `ManagerAttention` EKLENMEZ (K-FC-5 iki alan sayar) |
| Handler | `ListPlannedVisitsHandler` (`ListPlannedVisitsHandler.cs:32-113`) | Uç bugün sayfasızdır: kiracının bütün planlarını okur (`:40`), kapsam ve süzgeçleri bellekte uygular (`:42-96`) ve kalan satırların TÜMÜNÜ döner (`:99`, `:112`); FU09 bunu değiştirmez (K-FC-5 yalnız iki alan). Dönen satırlar için raporları ve yürütmeleri toplu okumayla alır (`IVisitReportRepository.cs:29-30`, `IVisitExecutionRepository.cs:18-19`): kimlik listesi en çok **500** kimlikli parçalara bölünür, her parça her depo için tek çağrıdır (n satır → depo başına ⌈n / 500⌉ çağrı; satır başına okuma yok — §4.2, AC-15, AC-42). Durum tek "şimdi" ile `VisitWorkStatus.Derive` ile türetilir — takvim emsali `GetVisitCalendarHandler.cs:96-115` ve `:148-150` |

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
| Adaptör | `GatewayReferenceDataValidator` yeni arayüzü de uygular | yalnız Platform'un `reference_set_not_published` 404'ü (`GatewayReferenceDataValidator.cs:90-94`) `NotPublished`; başka her hata `Unavailable`. Mevcut üç arayüzün davranışı DEĞİŞMEZ; yalnız sınıf yorumundaki "süreç ömrü boyunca" ifadesi (`:19-20`) "5 dk" olur |
| Bellek | `ConsumableReferenceSetRouting` (`ConsumableReferenceSetRouting.cs:14-23`) — K-FU09-5 | Bugün `reference_set_not_tenant_accessible` yanıtı (`GatewayReferenceDataValidator.cs:97-99`) seti süreç ömrü boyunca "tüketilemez" işaretler (`ConsumableReferenceSetRouting.cs:16`, `:20`) ve `IsKnownNotConsumable` (`:18`; çağrı `GatewayReferenceDataValidator.cs:77`) tüketilebilir yolu bir daha denemez. FU09: işaret **5 dk** sürer (`NotConsumableFor = TimeSpan.FromMinutes(5)`); kurucu `TimeProvider? clock = null` alır (CRM kalıbı, ör. `GetVisitCalendarHandler.cs:47`); süresi dolan işaret yok sayılır ve sonraki okuma tüketilebilir yolu yeniden dener; Platform yine "listede yok" derse işaret 5 dk yenilenir. DI kaydı değişmez (`DependencyInjection.cs:272`, `AddSingleton`); `TimeProvider` CRM'de CentralAudit kaydıyla `TimeProvider.System` olarak gelir (`Program.cs:64` `AddCentralAudit` → `CentralAuditCoreServiceCollectionExtensions.cs:37` `TryAddSingleton(TimeProvider.System)`; tur 5 F-15), kurucu onu alır. Bütün CRM set okumalarını etkiler: listede olmayan bir set süreç başına bir yerine 5 dk'da bir fazladan istek yapar |
| Sabit | set kodları `crm-visit-feedback-outcome` (`outcomeCode`) ve `crm-visit-sample-item-type` (`itemType`) (K-FU09-2) — `VisitReportReferenceSets` sınıfında iki sabit | sürüklenme koruması bu sınıfı okur (`CrmReferenceSetDriftGuardTests.cs:15-33`) → FU09 iki kodu Platform listesine kendisi ekler (K-FU09-3, §5) |
| Sabit | `VisitReportErrorCodes.OutcomeCodeUnknown = "visit_report_outcome_code_unknown"`, `SampleItemTypeUnknown = "visit_report_sample_item_type_unknown"` (400) | ret 503'te mevcut `reference_data_unavailable` (`VisitWorkspaceErrorCodes.cs:17`) |
| Handler | `SubmitVisitReportHandler` (`SubmitVisitReportHandler.cs:147-151`) ve `AmendVisitReportHandler` (`AmendVisitReportHandler.cs:100-104`) | doğrulayıcı **biçim denetiminden sonra, ilk yazmadan önce** çağrılır: Submit'te `:147-151` biçim denetiminin hemen ardından (plan okuması `:86` ondan önce kalır — bugünkü sıra), Amend'de `:100-104`'ün hemen ardından. Biçim hatası olan istek bugünkü biçim kodunu alır ve doğrulayıcı çağrılmaz; doğrulayıcı reddinde (400 / 503) hiçbir yazım yapılmaz. Submit'in `completed` dışı yolu (`:136-139`, `FinaliseOutcomeAsync` istek gövdesini almaz) doğrulayıcıya uğramaz (AC-44) |
| Command | `SubmitVisitReportCommand`, `AmendVisitReportCommand` | `ICentralAuditDeclaration` — yol b, K2 değil (K-FU09-4; §21) |

### 3.5 Bildirim ayarı maskesi

| Tür | Ad | Değişiklik |
|---|---|---|
| Handler | `VisitNotificationSettingsHandlers` — `GetVisitNotificationSettingsQuery` (`VisitNotifications.cs:654-657`) | `ICallerScope` alır; çağıran `crm.visit-notifications.settings.manage` taşımıyorsa DTO'daki `PvEmail` / `MslEmail` maskelenir (§4.5) |
| Kural | `VisitNotificationRules.Mask(string?)` (yeni, `VisitNotifications.cs` içinde) | saf fonksiyon; birim testli |
| Değişmeyen | `PUT …/settings` yanıtı (`VisitNotificationsController.cs:54-57`) | yalnız `.settings.manage` çağırır — maske uygulanmaz |

### 3.6 Rapor v2 ziyaret türü

K-FU09-9 — sahip kararı, 2026-12-26. Kural tablosu §4.7.

| Tür | Ad | Değişiklik |
|---|---|---|
| Kural | `VisitReportV2Rules.AllowedVisitKinds(plan, execution)` (yeni, saf) | yürütme kaydı varsa yalnız kayıttaki `Kind`; yoksa `in_person` ve plan türü `VisitExecutionRules.RemoteExemptVisitTypes`'taysa ayrıca `remote`. İkinci tür listesi yazılmaz (AC-9) |
| Handler | `VisitReportV2Handlers` — taslak (`VisitReportV2Handlers.cs:553-599`), gönderme (`:601-718`), düzeltme (`:720-776`) | gövdedeki tür izinli değilse 409; ilk yazmadan, MDM öneri iletiminden ve kod okumasından ÖNCE (sıra §12). Düzeltme bugün yürütme kaydını kendisi okumaz; okur |
| Sabit | `VisitReportErrorCodes.VisitKindMismatch = "visit_report_visit_kind_mismatch"` (409) + `All` | rapor sözleşmesi ucu yayımlar (`GetVisitReportContractHandler.cs:78`); v2'nin kendi kodları (`VisitReportV2Handlers.cs:89-96`) sözleşmede yayımlanmadığı için oraya yazılmaz. 409: istek biçimi doğru, kayıtlı ziyaretle çelişiyor (M-1b ile aynı düzen) |
| DTO | `VisitReportV2PrefillDto` (`VisitReportV2Handlers.cs:25-44`) eklemeli `AllowedVisitKinds` (sonda, isteğe bağlı) | istemci kuralı kendisi hesaplamaz: tek değer → alan kilitli |
| Handler | `VisitReportV2Service.PrefillAsync` (`VisitReportV2Handlers.cs:189-247`) | kesinleşmemiş taslaktaki tür izinli değilse ve tek izinli tür varsa yanıtta o tür döner; kayıt okumada yazılmaz ve depodan gelen nesne değiştirilmez (kopya). Kesinleşmiş raporda saklı değer aynen döner |

## 4. Entity Fields

Saklanan alan değişikliği YOK; göç YOK; indeks YOK. Aşağıdakiler yanıt / istek alanlarıdır.

### 4.1 Uzak başlangıç ve konum kaydı

| `kind` | Plan `VisitType` | Sonuç |
|---|---|---|
| `remote` | `remote-visit` · `phone` · `digital-detailing` | muaf: konum kuralı, kurum konumu yokken `block` kuralı (`VisitExecutionRules.cs:56-67`) ve fotoğraf kuralı uygulanmaz; `location.status = remote`; konum bayrağı yazılmaz; gönderilen koordinat / doğruluk / `locationError` olduğu gibi kaydedilir ("konum kaydedilir, bayrak / 409 yok" — mobil cevaplar soru 5); `distanceMeters` hesaplanmaz; fotoğraf gönderildiyse bugünkü gibi doğrulanır ve saklanır |
| `remote` | `field-visit` | 409 `visit_remote_not_allowed`; hiçbir şey yazılmaz (yürütme, fotoğraf, QR sayacı) |
| `remote` | `event` · boş · bilinmeyen | 409 `visit_remote_not_allowed` (K-FU09-1); hiçbir şey yazılmaz — `field-visit` ile aynı ret |
| `remote` | plansız ziyaret (`Source = unplanned`) + boş tür | 409 `visit_remote_not_allowed` (K-FU09-1; kural yalnız türe bakar, `Source`'a bakmaz); hiçbir şey yazılmaz |
| `remote` | plansız ziyaret (`Source = unplanned`) + uzak tür | muaf — ilk satırla aynı (plansız olmak ne muafiyet ne ret sebebidir) |
| `in_person` ya da yok | her tür | bugünkü kurallar birebir (uzak türde bile — K-FC-2 muafiyeti yalnız `remote` başlangıca tanır) |

**Plansız ve türsüz kayıt nereden gelir (ölçüm, 6b1be4f2d; satırlar b0b6c0e02).** Plansız ziyaret `CreatePlannedVisitHandler` ile `unplanned: true`
olarak yaratılır (`CreatePlannedVisitHandler.cs:142-149`, `Source` `:221`) ve tür bugün o yolda boş geçemez: biçim denetimi
(`:93-96` → `PlannedVisitValidation.cs:219`, boş değer `:70-76`'da `VisitType is required`) ve `CreatePlannedVisitValidator.cs:23`
(`NotEmpty`). Tür kaydedilirken yalnız normalize edilir (`CreatePlannedVisitHandler.cs:213`). Türsüz plansız kayıt bu yüzden
yalnız bu yolun dışında doğabilir (taşıma / içe aktarma / depoya doğrudan yazım; yeniden planlama türü kaynaktan kopyalar,
`SubmitVisitReportHandler.cs:337`). Kural iki durumda da aynıdır ve AC-41 kaydı depoya doğrudan tohumlayarak ölçer.

Cihaz beyanı her satırda bugünkü gibi kaydedilir, `flag` kipinde bayrak yazılır, ret sebebi değildir (K-FC-3;
`VisitExecutionCommandHandlers.cs:162-168`). Kiracı istisnası (`started_with_exception`) bugünkü gibi işlenir.

**Tür değişimi — `capture` / `finish` (K-FU09-8 — sahip kararı, 2026-12-25; tur 6 F-18).** Kural yalnız gövdedeki `kind`
kayıttakinden FARKLIYSA işler; `kind` yoksa ya da aynıysa bugünkü gibi (dağıtımdan önce başlamış ziyaretler takılmaz).

| Kayıttaki `kind` | Gövdedeki `kind` | Plan `VisitType` | Sonuç |
|---|---|---|---|
| `in_person` | `remote` | üç uzak tür | kabul; `location` ve bayraklar başlangıçtaki gibi kalır |
| `in_person` | `remote` | öteki her tür (boş, bilinmeyen dahil) | 409 `visit_remote_not_allowed`; hiçbir şey yazılmaz |
| `remote`, ziyaret uzaktan başlamış (`location.status = remote`) | `in_person` | her tür | 409 `visit_kind_change_not_allowed`; hiçbir şey yazılmaz (muaf başlangıçta konum ve fotoğraf istenmedi) |
| `remote`, ziyaret yüz yüze başlamış (`location.status` başka her değer) | `in_person` | her tür | kabul (K-FU09-10): konum ve fotoğraf kuralı başlangıçta uygulandı; `location`, fotoğraf ve bayraklar başlangıçtaki gibi kalır |

**Başlangıç türü nereden bilinir (K-FU09-10; ölçüm 5f2784028).** `location.status` yeterlidir, yeni alan gerekmez: `Location`
yalnız başlangıçta yazılır (`VisitExecutionCommandHandlers.cs:191`; `capture`, `finish` ve imza dokunmaz) ve FU09'dan sonra
`remote` değerini yalnız muaf uzak başlangıç yazar. Muaf dal konum kipine bakmaz: `required` da `info` da olsa `remote`
yazılır ("kapalı" kipi yoktur, `VisitEvidencePolicy.cs:91-97`); yüz yüze başlangıç hiçbir kipte `remote` almaz.

**Dağıtımdan önce başlamış ziyaretler (CT uygulaması).** Bu kayıtlarda `remote` durumu hiç yoktur; `kind = remote` olsa bile
yüz yüze başlamış gibi işlenir ve `in_person`'a dönebilir. Gerekçe: o gün konum ve fotoğraf kuralı türe bakmadan uygulandı
(`VisitExecutionCommandHandlers.cs:138-144`, `:170-175`), atlanan bir kanıt yoktur. Uzaktan mı başladığı kayıttan
anlaşılamaz (QR'ın `not_applicable` durumu QR kapalıyken de yazılır, `VisitQrVerifier.cs:67-70`). Göç yok; durum planlanan günden
48 saat sonra kendiliğinden biter (`VisitExecutionCommandHandlers.cs:367-370`).

Kural olmazsa telefonla planlanmış ziyaret konumsuz ve fotoğrafsız başlatılıp `finish`'te yüz yüzeye çevrilebilir ve rapor ön
dolumu bu değeri alır (`VisitReportV2Rules.cs:75`). Raporun kendi türü §4.7'de ayrıca kayda bağlanır.

### 4.2 Planlı ziyaret liste satırı

| Alan | Kaynak | Değer |
|---|---|---|
| `workStatus` | `VisitWorkStatus.Derive(plan, rapor, şimdi, yürütme)` | ayrıntı ucuyla aynı değer (`GetPlannedVisitByIdHandler.cs:81`) |
| `reportDeadline` | `VisitReportDeadline.For(PlannedDate)` (`VisitReportDeadline.cs:21`) | her kayıtlı satırda dolu (planlanan günün sonu UTC + 48 saat − 1 sn) |

**Toplu okuma üst sınırı (F-4).** Liste ucu sayfasızdır ve süzgeç verilmezse kiracının erişilen bütün planlarını döner
(bugünkü davranış, §3.2). FU09'un eklediği rapor ve yürütme okuması bu yüzden yalnız DÖNEN satırların kimlikleriyle yapılır
ve tek çağrıdaki kimlik sayısı **en çok 500**'dür: n satır için depo başına ⌈n / 500⌉ çağrı (20 satır → 1, 1.201 satır → 3);
parçaların birleşimi dönen satırların kimliklerine eşittir; satır başına okuma yoktur. Listenin kendisine sayfa ya da zorunlu
tarih aralığı eklemek bugünkü Web ve mobil çağrılarını bozacağından FU09 kapsamı değildir (§20); mobil listeyi her zaman
mevcut `plannedDateFrom` / `plannedDateTo` süzgeciyle ister (Mobil notu madde 4).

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

**"Tüketilemez" işaretli set (K-FU09-5).** Platform iki set kodunu tüketilebilir listesinde taşımıyorsa (Platform CRM'den
sonra dağıtılmışsa) tüketilebilir yol `reference_set_not_tenant_accessible` döner ve CRM seti işaretler
(`GatewayReferenceDataValidator.cs:97-99`). İşaret sürdükçe okuma doğrudan Platform tüketici yoluna gider
(`GatewayReferenceDataValidator.cs:77`, `:112`); o yol `Platform.BusinessReferenceData.Consumer.Read` ister
(`BusinessReferenceDataController.cs:337-338`).

| Durum | Temsilci (tüketici okuma izni yok) | Tüketici okuma izni olan çağıran |
|---|---|---|
| İşaretli (Platform listesi eksik ya da işaret 5 dk dolmadı) | Platform tüketici yolu reddeder → `Unavailable` → v1 `submit` / `amend` 503 `reference_data_unavailable`; hiçbir şey yazılmaz. Serbest metin KABUL EDİLMEZ (okunamayan set yayımlanmamış sayılmaz) | tüketici yolunun yanıtı yukarıdaki tabloyla okunur (`Published` / `NotPublished` / `Unavailable`) |
| İşaret süresi doldu, Platform seti listeliyor | tüketilebilir yol yeniden denenir; yanıt yukarıdaki tabloyla okunur (set yayımlı değilse `NotPublished` → serbest metin) — CRM yeniden başlatılmaz | aynı |
| İşaret süresi doldu, Platform hâlâ listelemiyor | işaret 5 dk yenilenir; 503 sürer | tüketici yolu |

Bu yüzden dağıtım sırası **Platform → CRM**'dir (§8): doğru sırada işaret hiç oluşmaz; ters sırada 503 Platform dağıtılana
kadar ve ondan sonra en çok 5 dk sürer.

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
| M-1 | `POST api/crm/visit-execution/start`, `POST …/qr-check` | uzak üç tür dışında planlanmış ziyaret (`field-visit`, `event`, türsüz — plansız `source=unplanned` kayıt dahil, §4.1) `kind=remote` | `visit_remote_not_allowed` (yeni) | 409 | DL-1 |
| M-1b | `PUT …/visit-execution/{id}/capture`, `POST …/{id}/finish` (K-FU09-8, K-FU09-10) | gövdedeki `kind` kayıttakinden farklı: uzak üç tür dışında yüz yüze → uzak; uzaktan başlamış ziyarette uzak → yüz yüze (§4.1) | `visit_remote_not_allowed`; `visit_kind_change_not_allowed` (yeni) | 409 | DL-1 |
| M-2 | `start` yanıtı ve yürütmeyi döndüren okumalar (`GET …/visit-execution/by-plan/{id}`, `PUT …/capture`, `finish`, `POST …/signature` — `VisitExecutionController.cs:34`, `:48`, `:120`, `:126`, `:132`) ile `GET api/crm/visit-evidence-flags` satırı (`VisitEvidenceFlagsHandlers.cs:216`) `location.status` | yeni kapalı değer; saklanır, uzaktan başlatılmış yürütmeyi okuyan her istemci görür. **Eski istemci riski:** `remote`'u tanımayan sürüm bilinmeyen değerle karşılaşır — Mobil notu madde 2 (asgari sürüm) | `remote` (yeni) | 201 (`start`) / 200 (ötekiler) | DL-1 |
| M-3 | `start` | uzak tür + `remote`: `visit_photo_required`, `visit_location_required` / `_too_far` / `_inaccurate`, `visit_account_location_unknown` artık dönmez | — | 201 | DL-1 |
| M-4 | `GET api/crm/visit-execution/contract` | eklemeli `locationStatuses` ve `remoteAllowedVisitTypes` (K-FU09-7); `errorCodes`'a M-1 ve M-1b kodları | `locationStatuses`: `ok`, `far`, `missing`, `inaccurate`, `account_unknown`, `remote`; `remoteAllowedVisitTypes`: `remote-visit`, `phone`, `digital-detailing` | 200 | DL-1 |
| M-5 | `POST api/crm/planned-visits/{id}/confirm` | planlanan gün < bugün (UTC) | `visit_confirm_past_day` (yeni) | 409 | DL-2 |
| M-6 | `GET api/crm/planned-visits` | satıra eklemeli `workStatus`, `reportDeadline` | ayrıntıdakiyle aynı | 200 | DL-2 |
| M-7 | `GET api/crm/visit-report` | eklemeli `from`, `to`, `page`, `pageSize` | `visit_report_list_query_invalid` (yeni) | 400 | DL-3 |
| M-8 | `GET api/crm/visit-report/v2/competitor-usage` | boş `competitorIds` artık 400 değil; satıra `name`, `company`; gövdeye `namesResolved` | — | 200 | DL-3 |
| M-9 | `POST api/crm/visit-report`, `POST …/{id}/amend` | set yayımlıyken bilinmeyen kod | `visit_report_outcome_code_unknown`, `visit_report_sample_item_type_unknown` (yeni) | 400 | DL-3 |
| M-10 | aynı iki uç | set okunamadı (Platform hatası ya da §4.4 "tüketilemez" işareti sürerken — ters dağıtım sırasında Platform dağıtımından sonra en çok 5 dk) | `reference_data_unavailable` (mevcut kod, bu uçlarda yeni) | 503 | DL-3 |
| M-11 | `PUT api/crm/visit-report/v2/draft`, `POST …/v2/submit`, `POST api/crm/visit-report/{id}/amend` (v2 gövdesi) (K-FU09-9) | `general.visitKindCode` izinli tür değil (§4.7) | `visit_report_visit_kind_mismatch` (yeni) | 409 | DL-5 |
| M-12 | `GET api/crm/visit-report/v2/prefill` | eklemeli `allowedVisitKinds`; kesinleşmemiş taslakta izinli olmayan tür düzeltilmiş döner | `["in_person"]`, `["remote"]` ya da `["in_person", "remote"]` | 200 | DL-5 |

`GET api/crm/visit-notifications/settings` maskesi (DL-4) mobil sözleşme değişikliği değildir: mobil bu ucu çağırmaz
(W5 notu AÇIK-1).

### 4.7 Raporda ziyaret türü kuralları

**Sahip kararı (K-FU09-9, 2026-12-26):** rapordaki ziyaret türü gerçek ziyaretle aynı olmak zorundadır. Yürütme kaydı olmayan
ziyaretin satırları ve gönderilmemiş türün satırı **CT uygulamasıdır**.

| Yürütme kaydı | Gövdede `general.visitKindCode` | Plan `VisitType` | Taslak, gönderme, düzeltme |
|---|---|---|---|
| var | kayıttaki `kind` ile aynı | bakılmaz | kabul |
| var | kayıttakinden farklı | bakılmaz | 409 `visit_report_visit_kind_mismatch`; hiçbir şey yazılmaz |
| yok (CT uygulaması) | `in_person` | her tür | kabul |
| yok (CT uygulaması) | `remote` | üç uzak tür | kabul |
| yok (CT uygulaması) | `remote` | öteki her tür (boş, bilinmeyen dahil) | 409 `visit_report_visit_kind_mismatch`; hiçbir şey yazılmaz |
| var ya da yok (CT uygulaması) | gönderilmemiş | bakılmaz | taslak: kabul (yarım kalabilir); gönderme: 400 `report_incomplete` (aynen); düzeltme: kayıt varsa 409, yoksa bugünkü gibi |

- **60 dakika içinde yeniden gönderme** göndermedir; aynı kural işler.
- **Eski taslak.** Taslak kaydedildikten sonra ziyaretin türü değiştiyse ya da taslak dağıtımdan önce kaydedildiyse ön
  doldurma izinli türü döner (§3.6); temsilci takılmaz.
- **Dağıtımdan önce gönderilmiş ve türü uyuşmayan rapor (CT uygulaması).** Okuma bozulmaz: ayrıntı ve ön doldurma saklı
  değeri döner, göç yapılmaz. Rapor düzeltilirken (gerekçeli düzeltme ya da 60 dakika içinde yeniden gönderme) gövde izinli
  türü taşımak zorundadır (kayıt varsa kayıttaki tür); eski değer yeniden gönderilirse 409. Web bu türü kendisi koyar.
  Gerekçeli düzeltmede değişiklik düzeltme geçmişine `general.visitKindCode` eski / yeni değeriyle yazılır
  (`VisitReportV2Rules.DiffBodies`, `VisitReportV2Rules.cs:398-414`); 60 dakika içindeki yeniden gönderme bugünkü gibi yerinde
  yazar, geçmiş satırı bırakmaz.
- v1 rapor gövdesinde ziyaret türü yoktur; v1 uçları değişmez.

## 5. Repo Scope

Dilime göre gruplu; ayrıntı §3, §17, §21. Onay kartı ilk 30 dolu satırı gösterir — bölüm buna sığar.

**DL-1 — başlangıç kuralları**
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitExecution/VisitQrCheck.cs` (`VisitStartGate.PlanAsync`: tür × `remote` kuralı; QR ön kontrolü aynı kapı).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitExecution/VisitExecutionCommandHandlers.cs` (`StartVisitExecutionHandler`: uzak muafiyet, `remote` konum kaydı; `WriteAsync`: tür değişimi kuralı — K-FU09-8).
- Aynı klasörde `VisitExecutionRules.cs` (uzak tür kümesi, `KindChange` — K-FU09-8, K-FU09-10), `VisitExecutionContract.cs` (yeni kodlar), `VisitExecutionModels.cs` + `VisitExecutionQueryHandlers.cs` (sözleşmede `LocationStatuses` ve `RemoteAllowedVisitTypes` — K-FU09-7).
- `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/VisitExecution.cs` (yalnız `VisitLocationStatus.Remote` + `All`).
- `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitPresentation/presentation-core.js` + `visit-presentation.js` (tür düğmesi, `capture` yanıtı ve 409'da türün geri alınması — K-FU09-8, K-FU09-10, §11).

**DL-2 — planlı ziyaret (DL-1'den bağımsız)**
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/PlannedVisit/Handlers/CommandHandlers/ConfirmPlannedVisitHandler.cs` (saat + gün kuralı) ve `Commands/ConfirmPlannedVisitCommand.cs` (yalnız `ICentralAuditDeclaration`).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitWorkspace/VisitWorkspaceErrorCodes.cs` (yalnız `ConfirmPastDay`).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/PlannedVisit/PlannedVisitModels.cs` (satıra iki alan) + `Handlers/QueryHandlers/ListPlannedVisitsHandler.cs` (toplu okuma, 500 kimlikli parça — F-4).

**DL-3 — rapor (DL-1'den bağımsız)**
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitReport/` — `Queries/ListVisitReportsQuery.cs`, `Handlers/QueryHandlers/ListVisitReportsHandler.cs`, `Contract/VisitReportErrorCodes.cs`, yeni `VisitReportCodeValidator.cs` + `VisitReportReferenceSets`, `Handlers/CommandHandlers/SubmitVisitReportHandler.cs` / `AmendVisitReportHandler.cs`, `Commands/SubmitVisitReportCommand.cs` / `AmendVisitReportCommand.cs` (yalnız `ICentralAuditDeclaration` — K-FU09-4).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitReport/V2/VisitReportV2Handlers.cs` (yalnız rakip kullanımı sorgusu ve DTO'ları) + `V2/IMdmCompetitorClient.cs`.
- `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/Mdm/GatewayMdmCompetitorClient.cs` (kart okuma; tavan 50 aynen).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Common/ReferenceValidation/` (yeni yayım okuyucu arayüzü) + `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/ReferenceValidation/GatewayReferenceDataValidator.cs` (eklemeli uygulama; sınıf yorumu) + aynı klasörde `ConsumableReferenceSetRouting.cs` ("tüketilemez" işareti 5 dk, `TimeProvider` — K-FU09-5).
- `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/VisitReportController.cs` (yalnız `List` ucunun dört sorgu parametresi).
- `services/Diten.Platform/src/Diten.Platform.API/appsettings.json` — `BusinessReferenceData:ConsumableSets` (`appsettings.json:104`): `crm-recommendation-level` satırının (`:164`) ardına YALNIZ iki satır, `crm-visit-feedback-outcome` ve `crm-visit-sample-item-type`.
- `services/Diten.Platform/src/Diten.Platform.Application/Features/BusinessReferenceData/Services/BusinessReferenceDataConsumableSetsOptions.cs` — `DefaultConsumableSets` (`BusinessReferenceDataConsumableSetsOptions.cs:34`): `:111` ardına YALNIZ aynı iki kod satırı; yorum satırı YOK (kayıt yalnız iki kod satırına izin verir — `crm-mobile-faz-c-owner-decisions-01.md:71`; tur 5 F-14). Platform izni: K-FU09-3, XMC-001 sahip izni (Beste, 2026-12-08); başka Platform satırı yok (AC-38).

**DL-4 — bildirim ayarı (DL-1'den bağımsız)**
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitNotifications/VisitNotifications.cs` (ayar okumasında maske + `Mask` kuralı).

**DL-5 — raporda ziyaret türü (DL-1'e bağlı: tür kümesi oradadır)**
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitReport/V2/VisitReportV2Rules.cs` (`AllowedVisitKinds`) + `V2/VisitReportV2Handlers.cs` (taslak, gönderme, düzeltme, ön doldurma) + `Contract/VisitReportErrorCodes.cs` (yeni kod) — K-FU09-9.
- `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitReport/visit-report.js` + `report-core.js` ve `frontend/Diten.Web/wwwroot/assets/js/CRM/PharmacyReport/pharmacy-report.js` + `report-pharmacy-core.js` (yalnız ziyaret türü alanı — §11).

**Denetim defteri ve birleşme sırası (DL-2, DL-3 — K-FC-16)**
- `tests/architecture/audit-ledger/Diten.CrmService.md` (`## Bilinen borç`'tan üç satır: `ConfirmPlannedVisitCommand` `:99`, `SubmitVisitReportCommand` `:176`, `AmendVisitReportCommand` `:63` — K-FU09-4) + `tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs` (CRM `Debt` = uygulama günündeki değer − 3; `Exceptions: 0` aynen).
- Birleşme sırası (tur 5 F-13): MOD-0155-FU08 **kodu** (dal `feature/crm/mod-0155-fu08-workcenter-visit-provider`, defterden 2 satır) ve MOD-0162-FU06 **kodu** (dal `feature/crm/mod-0162-fu06-field-rep-content-file-access`, defterden 5 satır) ÖNCE birleşir (iki paket de main'de); MOD-0155-FU10 FU09'dan SONRA birleşir (K-FU10-7; liste DTO'sunda `CampaignId` silmesi 33 → 32); MOD-0168-FU01 ve MOD-0149-FU01 (PR #547) defteri değiştirmez, sıraları serbest; MOD-0155-FU11 ile sıra OD-12 A'ya göre (§8); FU09 dalı main'i alır, defterden yalnız kendi üç satırını siler ve sayıyı o günkü değerden 3 düşer; öbür dalların sildiği satırları geri eklemez (§18). WP-VW-W4 işleri (F-26, F-33): `wp/vw-w4-fix-f` (eczane stok adedi) DL-5'ten ÖNCE birleşir; ortak dosyalar `VisitReportV2Rules.cs`, `pharmacy-report.js`, `report-pharmacy-core.js`, `pharmacy-report-smoke.js`. WP-VW-W4-FIX-h (rapordan ön sipariş; ortak dosyalar `pharmacy-report.js`, `VwW4PharmacyThresholdsWebTests.cs`) ve WP-VW-W4-FIX-g (kısa ziyaret; paketi `docs/crm/vw-w4-fix-fg-01` dalında) ile sıra serbest, ikinci birleşen uyarlar. FIX-g'nin ortak dosyaları: DL-1 `visit-presentation.js`; DL-2 `PlannedVisitModels.cs`; DL-5 `VisitReportV2Rules.cs`, `VisitReportV2Handlers.cs` (`VisitReportV2PrefillDto`) ve dört rapor JS dosyası. FIX-g okuma yanıtına `visitDepth` ekler: `PlannedVisitListItemDto`'ya da eklerse şekil testindeki alan sayısını (`VisitPlanningTests.cs:313-339`; AC-43'te 33) ikinci birleşen kendi eklediği kadar artırır ve öbürünün alanını silmez.

**Testler**
- `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/**` (§17); mevcut beş dosyada değişiklik: `VisitExecution/VisitExecutionW3Tests.cs` (`Seed`'e isteğe bağlı `visitType` parametresi, `:79-112`; `:363`'teki tohum uzak tür alır, çünkü `:367` `capture` ile `remote` gönderir — K-FU09-8), `VisitExecution/VwW3EVisitQrTests.cs` (`:197` satırı, tohum `:215`) ve `VisitExecution/VwW3EBeCTests.cs` (`:140` satırı, tohum `:158`) — ikisi de türsüz planı `remote` ile sınıyor, K-FU09-1 ile 409 olur; `remote` senaryosunda uzak tür tohumlanır (F-30), `VisitPlanning/VisitPlanningTests.cs` (`The_mobile_planned_visit_contract_only_gains_trailing_fields`, `:313-339` — F-9, AC-43) ve `GatewayReferenceDataValidatorTests.cs` (işaret süresi testleri — AC-39, AC-40). Web: `frontend/Diten.Web.Tests/Controllers/VisitPresentationWebTests.cs` (AC-46, AC-47), `VisitReportWebTests.cs` ve `VwW4PharmacyThresholdsWebTests.cs` (AC-51) ile bu üçünün `Js/*-smoke.js` senaryoları. K-FU09-9 mevcut hiçbir testi kırmızıya çevirmez (§17.2).
- Platform testinde satır değişikliği YOK (2026-12-08 ölçümü): `BusinessReferenceDataConsumableSetsTests.cs:37` ayarı kod varsayılanıyla sıralı küme olarak karşılaştırır (sayı sabiti yok), öteki katalog testleri yalnız `Assert.Contains` kullanır.

## 6. Protected Paths

- `.antigravity/**` (kullanıcı onayı).
- `gateway/Diten.ApiGateway/**/ocelot.json` (yalnız integration-agent; bu FU rota gerektirmez, §15).
- `services/Diten.MdmService/**` — MDM kodu (XMC-001); toplu okuma gerekirse MDM sahibine sorulur (§18).
- `services/Diten.Platform/**` — §5'teki iki dosyanın iki set kodu satırı DIŞINDA (yorum satırı da yok) (K-FU09-3, XMC-001 sahip izni — Beste, 2026-12-08); Platform'un öteki ayarları, kodu ve testleri dokunulmaz (AC-38).
- `frontend/Diten.Web/**` — §5'teki iki sunum ve dört rapor JS dosyası DIŞINDA; görünüm ve resx değişmez (AC-36 fark denetimi).
- `services/Diten.CrmService/src/**/Commercial/**`, `**/Account/**` ve MOD-0168 / MOD-0149 dosyaları (kardeş paketler).
- `PlannedVisitModels.cs` içindeki `CampaignId` alanı (ayrı iş; FU09 ne ekler ne kaldırır).
- `_Layout.cshtml`, Archive.
- FU01 / FU02 / W3 / W4 / W5 kuralları — bu paketin §3'te adlandırdığı değişiklikler DIŞINDA davranış değişmez (48 saat kilidi, rıza kapısı, iptal, QR, cihaz beyanı, görünürlük kapsamları).

## 7. Dependencies

| Bağımlılık | Ne için | Durum |
|---|---|---|
| `VisitWorkStatus.Derive` (`VisitWorkStatus.cs:42`), `VisitReportDeadline.For` (`VisitReportDeadline.cs:21`) | liste satırı alanları | var (main) |
| Toplu okumalar `ListByPlannedVisitIdsAsync` (rapor, yürütme) | liste satırında N+1'siz türetme | var (main) |
| MDM `GET api/mdm/competitor-products/{id}` (`CompetitorProductsController.cs:132-135`; yanıt `Name`, `Company`, `MergedIntoId`, `Survivor` — `CompetitorProductModels.cs:71-85`) | rakip adı ve firması | var (main); çağıranın token'ıyla Gateway üzerinden (`GatewayMdmCompetitorClient.cs:106-121`) |
| MDM toplu okuma (kimlik listesiyle) | 50'den fazla satırın tamamına ad | **YOK** — dış bağımlılık, MDM sahibi (§18). Yokken davranış §4.3 |
| MOD-0048 yayımlı setler (§5-9) | kod doğrulaması | setler yok; Faz F (veri sahibi + MOD-0048). Yayımlanana kadar davranış bugünkü gibi (K-FC-12) |
| Platform `BusinessReferenceData:ConsumableSets` | temsilci token'ıyla set okuması (`GatewayReferenceDataValidator.cs:15-22`) | FU09 ekler (§5; K-FU09-3, XMC-001 sahip izni — Beste, 2026-12-08) |
| Dağıtım sırası **Platform → CRM** (K-FU09-5) | Platform listesi CRM'den önce canlıda olmalı; ters sırada v1 `submit` / `amend` 503 (§4.4) | FU09 sürüm notu maddesi (§8); işaret süresi (5 dk) ters sırayı kendiliğinden düzeltir, CRM yeniden başlatılmaz |
| CRM merkezi denetim iletici (`crm-merkezi-iletim`, yol b) | AUD-001 | var — defterin `## İzler` tablosunda kabul edilmiş iz (`tests/architecture/audit-ledger/Diten.CrmService.md:18`) |
| `ICallerScope.HasPermission` (`ICallerScope.cs:16`) | maske kararı | var (main) |
| WP-VW-W4-FIX-f (dal `wp/vw-w4-fix-f`) | DL-5 ile ortak dosyalar (§5) | main'de değil (5f2784028); DL-5 kodundan önce birleşir |
| Mobil: `capture` / `finish`'te `kind` ve raporda `visitKindCode` davranışı | yeni 409'lar bugünkü sürümü takabilir (F-29) | bilinmiyor; yanıt ve asgari sürüm CRM dağıtımının önkoşulu (§8, §18) |

## 8. Runtime Constraints

- **Port ve çağrı yolu.** CRM Service 5061 (`AGENTS.md` §3); mobil ve Web Gateway (5000) üzerinden gelir. Yeni uç yok.
- **Kiracı.** Her okuma ve yazma kiracı kapsamlı; başka kiracının planı / raporu 404 ya da görünmez (liste). Dokunulan
  hiçbir uçta kiracı kuralı değişmez; parametre kazanan üç uçta (planlı ziyaret listesi, rapor listesi, rakip kullanımı)
  kiracı ayrımı ayrıca testlidir (AC-17, AC-22, AC-27).
- **Fail-closed aynen.** Yetki, kiracı, rıza kapısı, QR doğrulayıcısı yokken 503, kanıt deposu 503 — değişmez. §5-9'da set
  okunamazsa 503 (§4.4).
- **"Bugün" = UTC günü** (`VisitReportValidation.cs:125`) — FU09 FU11'den önce birleşirse. FU11 önce birleşirse (OD-12 A) FU09
  üç noktayı FU11'in iş saatinden (temsilcinin bölgesi) okur: onay gün kuralı, rapor listesi `from` / `to` günü, liste
  satırının `workStatus` / `reportDeadline`'ı (tur 6 F-19); AC-11, AC-14, AC-19
  aynı sabit saatli testlerle iş saati sahtesi üzerinden yazılır (UTC temsilcisi için beklenen değerler aynı kalır). Kural tek kaynakta: MOD-0155-FU11 (iş saati; OD-12 A — dal `docs/crm/mod0155-fu11-pack-01`, taslak).
- **`errors[]` sırası** modülün bugünkü sırasıdır: yürütme, planlı ziyaret, rapor v1 / v2 `[mesaj, kod]` (mobil cevaplar
  soru 10). Yeni kodlar bu sırayla döner.
- **MDM bütçesi.** İstek başına en çok 50 MDM okuması, okuma başına 3 sn zaman aşımı (`GatewayMdmCompetitorClient.cs:21-22`);
  MDM sorunu yanıtı bozmaz (MDM okunamazsa ad boş kalır, yanıt yine 200 — bugünkü gibi).
- **Soft delete.** Değişmez; FU09 silme yapmaz.
- **Dağıtım sırası: Platform → CRM (K-FU09-5).** FU09'un Platform'daki iki set kodu satırı (§5) CRM'den ÖNCE canlıya çıkar.
  Ters sırada CRM iki seti "tüketilemez" işaretler ve temsilcinin v1 `submit` / `amend`'i 503 `reference_data_unavailable`
  alır (§4.4); işaret 5 dk sonra düşer, Platform listesi geldiyse CRM yeniden başlatılmadan tüketilebilir yola döner
  (AC-39, AC-40). Sürüm notuna girecek madde (aynen): *"MOD-0155-FU09: önce Platform (BusinessReferenceData:ConsumableSets
  listesine `crm-visit-feedback-outcome` ve `crm-visit-sample-item-type`), sonra CRM dağıtılır. Ters sırada ziyaret raporu
  gönderme / düzeltme, CRM dağıtımından Platform dağıtımından sonraki en geç 5. dakikaya kadar 503
  `reference_data_unavailable` döner; CRM yeniden başlatılmaz."* İkinci madde (aynen; tur 5 F-16,
  F-29): *"MOD-0155-FU09: CRM dağıtımından ÖNCE iki mobil uygulamanın `capture` / `finish`'te `kind` ve raporda
  `visitKindCode` için ne gönderdiği yazılı bilinmeli; asgari mobil sürüm (numara mobil ekipten) yayımlanmış ve zorunlu
  güncelleme olarak işaretlenmiş olmalı. Bu sürüm `location.status = remote`'u tanır, `capture` / `finish`'te kayıttaki türü
  gönderir ya da `kind` göndermez, raporda ön doldurmanın `allowedVisitKinds` listesindeki türü gönderir."*
- **Dağıtım sırası: Web, CRM'den önce ya da birlikte (F-28).** Eski sunum sayfası yanlış türü her kayıtta yeniden gönderir ve
  yeni CRM'den 409 alır; eski rapor sayfası türü serbest seçtirir. Yeni Web eski CRM ile çalışır: sunum sayfası sözleşmede
  `remoteAllowedVisitTypes` yokken `remote`'a geçiş düğmesi çizmez, rapor sayfası `allowedVisitKinds` yokken bugünkü gibi davranır.
  Sürüm notunun üçüncü maddesi (aynen): *"MOD-0155-FU09: sıra Platform → Web → CRM; Web ile CRM aynı anda da çıkabilir. CRM,
  Web'den önce çıkarılmaz."*

## 9. Layout & Shell Contract

- `shell: none`. Yeni ya da değişen Razor görünümü YOK; bu yüzden `Layout = "..."` ataması yazılacak bir görünüm de yok.
  Mevcut CRM görünümleri (`Views/CRM/VisitWorkspace/*`, `Views/CRM/PlannedVisits/*`, `Views/CRM/VisitNotifications/*`)
  ve onların mevcut `Layout` atamaları değişmez; tür düğmesinin sayfası `Views/CRM/VisitPresentation/Index.cshtml` de
  (`:7` `Layout = "_LayoutTenantShell"`) ve rapor sayfaları `Views/CRM/VisitReport/Index.cshtml` ile
  `Views/CRM/PharmacyReport/Index.cshtml` (ikisi de `:7`, aynı layout) değişmez — AC-36 görünüm ve resx farkının boş olduğunu ölçer.
- Yetkisiz kullanıcıya iskelet / yönlendirme kuralı (UAS-001) etkilenmez: ekran değişikliği yok.

## 10. Backend File Convention

Golden Reference düzeni mevcut klasörlerde korunur: komut ve sorgu tipleri `Commands/` / `Queries/`, handler'lar
`Handlers/CommandHandlers/` / `Handlers/QueryHandlers/` (planlı ziyaret ve rapor v1); W3 / W4 / W5 özellikleri bugünkü tek
dosya düzenindedir (`VisitExecution*.cs`, `VisitReportV2Handlers.cs`, `VisitNotifications.cs`) ve FU09 onları yeniden
düzenlemez. Yeni sınıflar yalnız §3'tekiler: `VisitReportCodeValidator`, `VisitReportReferenceSets`,
`IReferenceSetPublicationReader`. `Response<T>` zarfı aynen; yeni ad soneki (`…CommandHandler`) yok.

## 11. Frontend File Contract

Ziyaret sunum sayfasının tür düğmesi (K-FU09-8, K-FU09-10; DL-1) ve hekim / eczane rapor sayfalarının ziyaret türü alanı
(K-FU09-9; DL-5) değişir; görünüm dosyası, metin ve resx değişmez. Ölçülen etkiler:
- **Tür düğmesi (tur 6 F-18).** Sunum sayfası `capture` ve `finish` gövdesinde her zaman `kind` gönderir
  (`presentation-core.js:208`) ve temsilci yüz yüze / uzaktan düğmesiyle türü bugün serbestçe değiştirir
  (`visit-presentation.js:189-193`, `:779`). Yalnız sunucu kuralı konsaydı yanlış tür seçilen ziyarette sonraki her kayıt 409
  alır, işaret ve notlar kaydolmazdı. FU09: `presentation-core.js` `kindChoices(execution, visit, contract)` yalnız izinli
  türleri döner — kayıttaki tür her zaman; kayıt `in_person` ve planın `visitType`'ı sözleşmenin `remoteAllowedVisitTypes`
  listesindeyse ayrıca `remote`; kayıt `remote` ve kayıttaki `location.status` okunmuş, `remote` değilse ayrıca `in_person`
  (K-FU09-10: yüz yüze başlamış ziyaret dönebilir). Sözleşme ya da ziyaret okunamadıysa `remote`, konum durumu okunamadıysa `in_person` eklenmez.
  Sayfa yalnız bu düğmeleri çizer; yeni metin gerekmez (`Kind_*` mevcut). Okumalar bugün yapılıyor
  (`visit-presentation.js:85-86`).
- **Kayıt yanıtı ve 409 (F-28).** Bugün `capture()` başarılı yanıtı okumaz (`visit-presentation.js:671-679`), sayfa eski türü
  bilir. FU09: başarılı `capture` yanıtındaki `kind` ve `location` sayfadaki kayda alınır, düğmeler yeniden çizilir; süre,
  işaret ve notlara dokunulmaz (`adopt()` çağrılmaz — kayıt sürerken yazılan silinirdi). `capture`
  `visit_remote_not_allowed` ya da `visit_kind_change_not_allowed` alırsa tür sayfadaki kaydın türüne döner, düğmeler yeniden
  çizilir ve aynı kayıt bir kez yeniden gönderilir (süre ve işaretler kaybolmaz); o da aynı 409'u alırsa kayıt `by-plan` ile
  okunur, tür oradan alınır ve otomatik gönderim temsilcinin sonraki değişikliğine kadar durur. `finish` bu 409'u alırsa tür
  aynı biçimde geri alınır, sayfa açık kalır, bitirme kendiliğinden yinelenmez; temsilci yeniden basar. İleti mevcut genel
  hata metnidir.
- **Rapor sayfaları (K-FU09-9).** Bugün iki sayfa da iki türü seçtirir (`visit-report.js:332`, `pharmacy-report.js:225`).
  FU09: ön doldurmanın `allowedVisitKinds` listesi tek değerliyse iki düğme de devre dışı çizilir ve değer listedeki türdür;
  iki değerliyse bugünkü gibi seçilir; alan yoksa (eski CRM) bugünkü gibi. Salt okunur raporda saklı tür görünür; rapor
  yazılabilir olunca (taslak, 60 dakika içinde yeniden açma, gerekçeli düzeltme) izinli olmayan tür tek izinli türe çekilir.
  Kural iki çekirdekte (`report-core.js`, `report-pharmacy-core.js`) saf işlevdir. 409'da mevcut iletiler kullanılır; hekim
  sayfası taslak 409'unda ön doldurmayı zaten yeniden okur (`visit-report.js:749-752`).
- Web temsilci başlangıcı her zaman `kind: 'in_person'` gönderir (`visit-workspace.js:691`) → M-1 Web'den tetiklenmez.
- Kanıt işaretleri sayfası uzak satırda konum yerine "—" çizer (`VisitEvidenceFlags/index.js:313-314`) → M-2 Web'de yeni
  metin istemez.
- Web rakip kullanımını hep dolu kimlik listesiyle çağırır (`competitor-pages.js:167-171`) → M-8'in "hepsi" kipi Web'de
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
| `kind=remote` × plan `VisitType` | `VisitType` ∈ {`remote-visit`, `phone`, `digital-detailing`}; `Source`'a bakılmaz (plansız kayıt da aynı kural) | `field-visit`, `event`, boş ve bilinmeyen tür → 409 `visit_remote_not_allowed` (K-FU09-1; plansız + türsüz dahil, AC-41) |
| `capture` / `finish` `kind` (K-FU09-8, K-FU09-10) | yok ya da kayıttakiyle aynı: bugünkü gibi; farklı: §4.1 "Tür değişimi" | 409 `visit_remote_not_allowed` / `visit_kind_change_not_allowed`; sıra: bitmiş 409 → süre 409 → biçim 400 → tür değişimi 409 → kategori / ortak ziyaretçi |
| muaf uzak başlangıçta koordinat | biçim kuralı aynen (`VisitExecutionRules.cs:105-117`) | 400 `visit_capture_invalid` (aynen) |
| `confirm` planlanan gün | `PlannedDate ≥ bugün (UTC)` | 409 `visit_confirm_past_day`; sıra: arşiv 409 → geçiş 409 → gün 409 → sürüm 409 → rıza 409 |
| P-4 `from` / `to` | tam `yyyy-MM-dd`; `from ≤ to` | 400 `visit_report_list_query_invalid` |
| P-4 `page` | tam sayı ≥ 1 | 400 `visit_report_list_query_invalid` |
| P-4 `pageSize` | 1–100 | 400 `visit_report_list_query_invalid` (101 ve 0 dahil; kırpılmaz) |
| P-3 `competitorIds` | virgüllü GUID listesi, 0–100 kimlik | biçim 400 `report_v2_invalid` (aynen, `VisitReportController.cs:136-141`); > 100 400 (aynen) |
| P-3 `months` | 1–24'e kırpılır, varsayılan 3 (aynen) | — |
| v1 `feedback.outcomeCode` | bugünkü biçim (dolu, ≤ 80) ÖNCE, sonra §4.4 set kuralı (biçim hatası varsa set okunmaz — AC-44) | biçim: mevcut kod; set: 400 `visit_report_outcome_code_unknown`; okunamadı: 503 `reference_data_unavailable` |
| v1 `samples[].itemType` | bugünkü biçim (dolu, ≤ 80) + §4.4 set kuralı | biçim: `visit_report_sample_invalid`; set: 400 `visit_report_sample_item_type_unknown`; okunamadı: 503 |
| rapor v2 `general.visitKindCode` (K-FU09-9) | bilinen değer (`VisitReportV2Rules.cs:292`), sonra §4.7 | bilinmeyen: 400 `report_v2_invalid` (aynen); izinli değil: 409 `visit_report_visit_kind_mismatch`. Sıra — taslak: biçim 400 → kesinleşmiş 409 → sürüm 409 → tür 409; gönderme: bugünkü denetimler → sürüm 409 → biçim 400 → tür 409 → eksik 400 → kod 400 / 503; düzeltme: bugünkü denetimler → sürüm 409 → biçim 400 → tür 409 → kod 400 / 503 |

## 13. Failure Path to Verify

| Senaryo | Beklenen |
|---|---|
| Sahada planlanmış ziyaret uzaktan başlatılır | 409 `visit_remote_not_allowed`; yürütme kaydı yok, fotoğraf saklanmaz |
| Aynı ziyaret QR ön kontrolünde `kind=remote` | 409 `visit_remote_not_allowed` (ortak kapı) |
| Etkinlik (`event`) ya da türü boş ziyaret uzaktan başlatılır | 409 `visit_remote_not_allowed`; hiçbir şey yazılmaz (K-FU09-1) |
| Plansız (`source=unplanned`) ve türü boş ziyaret uzaktan başlatılır | 409 `visit_remote_not_allowed`; hiçbir şey yazılmaz (AC-41) |
| Plansız ziyaret `phone` türüyle uzaktan başlatılır | 201, `location.status = remote` (muaf; AC-41 farklı-çift) |
| Telefonla planlanmış ziyaret yüz yüze başlatılır, konum yok, `locationMode=required` | 409 `visit_location_required` (bugünkü kural — muafiyet yalnız `remote`'a) |
| Telefonla planlanmış ziyaret uzaktan başlatılıp `finish`'te `kind=in_person` gönderilir | 409 `visit_kind_change_not_allowed`; ziyaret bitmez, kayıt değişmez (K-FU09-8, AC-45) |
| Telefonla planlanmış ziyaret yüz yüze başlar, `remote`'a alınır, sonra `in_person`'a döner | 200; konum ve fotoğraf başlangıçtaki gibi kalır (K-FU09-10, AC-45) |
| Dağıtımdan önce `remote` başlamış ziyaret `finish`'te `in_person` gönderir | 200 (CT uygulaması: konum ve fotoğraf kuralı o başlangıçta uygulanmıştı; §4.1) |
| Uzaktan yapılan ziyaret `in_person` raporlanır (taslak, gönderme, düzeltme) | 409 `visit_report_visit_kind_mismatch`; rapor, içgörü, yolculuk, öneri ve e-posta yazılmaz (AC-48) |
| Yürütme kaydı olmayan saha ziyareti `remote` raporlanır | 409 `visit_report_visit_kind_mismatch` (CT uygulaması; AC-49) |
| Dağıtımdan önce yanlış türle gönderilmiş rapor açılır | 200, saklı tür aynen görünür; düzeltme kayıttaki türü ister (AC-50) |
| Yüz yüze başlatılmış saha ziyaretinde `capture` `kind=remote` | 409 `visit_remote_not_allowed`; süreler ve işaretler yazılmaz (AC-45) |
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
| CRM, Platform'dan önce dağıtıldı (set "tüketilemez" işaretli), temsilci rapor gönderir | 503 `reference_data_unavailable`; rapor yazılmaz; serbest metin kabul edilmez (AC-40) |
| Platform listesi geldi, işaretin 5 dk'sı doldu | CRM yeniden başlatılmadan tüketilebilir yol yeniden denenir; set yayımlı değilse serbest metin kabul (AC-39, AC-40) |
| Biçimi bozuk ve sette olmayan `outcomeCode` birlikte | bugünkü biçim kodu (400); set okunmaz (AC-44) |
| Planlı ziyaret listesi 1.201 satır döner | rapor ve yürütme deposu üçer çağrı, her biri ≤ 500 kimlik; satır başına okuma yok (AC-42) |
| `.read` sahibi ayarı okur | adresler maskeli; öteki alanlar aynı |
| İki anahtarı da olmayan kullanıcı ayarı okur | 403 (aynen; gövde G8'e göre değişebilir, test yalnız durum koduna bakar) |
| Eşzamanlılık | FU09 yeni yazma yolu açmaz; onay ve rapor yazımının sürüm çakışması 409'u aynen |

## 14. Authorization Convention

Hiçbir anahtar eklenmez, kaldırılmaz, değişmez. Dokunulan her uç bugünkü kapısını korur ve testle sabitlenir (AC-10,
AC-17, AC-22, AC-27, AC-35, AC-48):

| Uç | Kapı | Kaynak |
|---|---|---|
| `POST api/crm/visit-execution/start`, `…/qr-check` | `[HasPermission("crm.visit-execution.record")]` | `VisitExecutionController.cs:48-49`, `:114-115` |
| `PUT …/visit-execution/{id}/capture`, `POST …/{id}/finish` | `[HasPermission("crm.visit-execution.record")]` (aynen) | `VisitExecutionController.cs:120`, `:126` |
| `GET api/crm/visit-execution/contract` | `[HasPermission("crm.visit-execution.read")]` | `VisitExecutionController.cs:29-30` |
| `POST api/crm/planned-visits/{id}/confirm` | `[HasPermission("crm.planned-visit.confirm")]` | `PlannedVisitsController.cs:111` |
| `GET api/crm/planned-visits` | `[HasPermission("crm.planned-visit.read")]`; read-all yoksa yalnız kendi planları | `PlannedVisitsController.cs:32-33`; `ListPlannedVisitsHandler.cs:41-43` |
| `GET api/crm/visit-report` | `[HasPermission("crm.visit-report.read")]`; read-all yoksa yalnız kendi planlarının raporları | `VisitReportController.cs:45-46`; `ListVisitReportsHandler.cs:40-48` |
| `GET api/crm/visit-report/v2/competitor-usage` | `[HasPermission("crm.visit-report.read-aggregate")]` (temsilciye hibe A20-6b — kiracı yöneticisinin rol işi) | `VisitReportController.cs:131-132` |
| `POST api/crm/visit-report`, `…/{id}/amend` | `record` + `planned-visit.manage` / `amend` | `VisitReportController.cs:76-77`, `:89-90` |
| `PUT api/crm/visit-report/v2/draft`, `POST …/v2/submit` | `record` + `planned-visit.manage` (aynen) | `VisitReportController.cs:113-115`, `:121-123` |
| `GET api/crm/visit-report/v2/prefill` | `[HasPermission("crm.visit-report.read")]` (aynen) | `VisitReportController.cs:107-108` |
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

- [ ] AC-1 (zorunlu) — Sahada planlanmış (`field-visit`) ziyaret `kind=remote` ile başlatılınca `POST api/crm/visit-execution/start` 409 `visit_remote_not_allowed` döner ve hiçbir şey yazılmaz (yürütme kaydı yok, fotoğraf deposu çağrılmaz); aynı plan `kind=in_person` ile ve geçerli konumla 201 döner (başlangıç başarısı bugün 201 — `VisitExecutionCommandHandlers.cs:270-271`) (farklı-çift test) (S-1, S-2).
- [ ] AC-2 (zorunlu) — Uzak türde planlanmış ziyaret `kind=remote` ile, `locationMode=required`, `photoMode=required`, konum ve fotoğraf YOKKEN 201 döner; yanıtta `location.status = remote`, konum bayrağı yok, fotoğraf yok. Üç tür için üç ayrı test: `remote-visit`, `phone`, `digital-detailing` (S-3, S-4).
- [ ] AC-3 (zorunlu) — Muafiyet yalnız `remote` başlangıca tanınır: telefonla planlanmış ziyaret `kind=in_person` ile, konumsuz ve `locationMode=required` iken 409 `visit_location_required` döner ve `location.status` `remote` OLMAZ; `photoMode=required` + fotoğrafsız `in_person` 400 `visit_photo_required` (iki ayrı test) (S-5).
- [ ] AC-4 (zorunlu) — Muaf uzak başlangıçta kurum konumu yokken `accountWithoutLocation=block` kuralı uygulanmaz: 201, `location.status = remote`, `visit_account_location_unknown` yok; aynı ayarla `in_person` başlangıç 409 `visit_account_location_unknown` (farklı-çift) (S-6).
- [ ] AC-5 (zorunlu) — K-FC-3: muaf uzak başlangıçta cihaz beyanı bugünkü gibi kaydedilir; `antiFraudMode=flag` + `mock_location` beyanı 201 döner ve `mock_location` bayrağı yazılır (ret sebebi değil) (S-7).
- [ ] AC-6 (zorunlu) — Muaf uzak başlangıçta gönderilen geçerli koordinat, doğruluk ve `locationError` kaydedilir, `distanceMeters` `null`; bozuk koordinat (yalnız enlem) 400 `visit_capture_invalid` (aynen) (S-8).
- [ ] AC-7 (zorunlu) — `POST api/crm/visit-execution/qr-check` aynı kapıyı kullanır: `field-visit` + `remote` 409 `visit_remote_not_allowed`; `remote-visit` + `remote` bugünkü gibi `not_applicable` (iki ayrı test) (S-9).
- [ ] AC-8 (zorunlu) — K-FU09-1: uzak üç tür dışındaki her plan türü `kind=remote` ile başlatılınca 409 `visit_remote_not_allowed` döner ve hiçbir şey yazılmaz; `event`, boş `VisitType` ve kümede olmayan bir tür (depoya doğrudan tohumlanan `webinar`) için üç ayrı test; aynı `event` planı `kind=in_person` ile ve geçerli konumla 201 (farklı-çift) (S-10).
- [ ] AC-9 (zorunlu) — `GET api/crm/visit-execution/contract` yanıtında `errorCodes` `visit_remote_not_allowed`'ı içerir ve `locationStatuses` tam olarak `ok`, `far`, `missing`, `inaccurate`, `account_unknown`, `remote` kümesidir (eksik ya da fazla değer yok) (S-11). Aynı yanıtta `remoteAllowedVisitTypes` tam olarak `VisitExecutionRules.RemoteExemptVisitTypes` kümesidir (bugün `remote-visit`, `phone`, `digital-detailing`); test listeyi sabitten okur ve listedeki her tür için `kind=remote` başlangıcının 409 almadığını, listede olmayan `field-visit` için 409 `visit_remote_not_allowed` aldığını aynı testte doğrular (K-FU09-7, S-51). Tek kaynak yapısal olarak da sabitlenir (tur 5 F-11): CRM `src` altında `PlannedVisitType.RemoteVisit` ve `PlannedVisitType.DigitalDetailing` yalnız `PlannedVisit.cs` (tanım) ve `VisitExecutionRules.cs` (`RemoteExemptVisitTypes`) dosyalarında geçer; dizgi olarak `"remote-visit"` / `"digital-detailing"` bu iki dosya ve `ConsentRecord.cs` (rıza kanalı, ayrı kavram) dışında geçmez (kaynak taraması; b0b6c0e02'de doğru). `VisitExecutionRules.cs` içinde bu iki sabit tam birer kez geçer, `PlannedVisitType.All`, `.FieldVisit` ve `.Event` hiç geçmez (çıkararak türetme yok); `VisitExecutionQueryHandlers.cs` alanı doğrudan `VisitExecutionRules.RemoteExemptVisitTypes`'tan doldurur (tur 6 F-22) (S-52).
- [ ] AC-10 (zorunlu) — Başlangıçta kiracı ve yetki aynen: başka kiracının plan kimliği 404, aynı kimlik sahibine 201 (farklı-çift); başka temsilcinin planı 404 / read-all sahibine 403 `resource_not_caller`; `start` ve `qr-check` eylemleri `[HasPermission("crm.visit-execution.record")]` taşır (yansıma testi) (S-12).
- [ ] AC-11 (zorunlu) — `POST api/crm/planned-visits/{id}/confirm` planlanan günü bugünden (UTC) önce olan planda 409 `visit_confirm_past_day` döner; plan `planned` kalır, `Version` ve rıza kaydı değişmez (depo çağrılmaz). Saat 2026-12-08T00:00:01Z'de 2026-12-07 planı 409 (sınır testi) (S-13, S-14).
- [ ] AC-12 (zorunlu) — Aynı saatte bugünün (2026-12-08) planı 200 ve `confirmed`; yarının planı 200 (iki ayrı test; AC-11 ile farklı-çift) (S-13).
- [ ] AC-13 (zorunlu) — Başarılı onay merkezi denetime tek kayıt yazar (`LifecycleTransition`, `PlannedVisit`, kategori `Crm`, kaynak modül `CRM`, varlık kimliği plan); günü geçen ret kayıt yazmaz; `ConfirmPlannedVisitCommand` defterin `## Bilinen borç`'unda yoktur ve `AuditTrailStandardTests` yeşildir (S-15, S-41).
- [ ] AC-14 (zorunlu) — `GET api/crm/planned-visits` her satırında `workStatus` ve `reportDeadline` vardır ve aynı planın ayrıntı ucundaki değerlere eşittir. Her türetilmiş durum ayrı test: `planned`, `today`, `in_progress`, `missed`, `report_missing`, `reported`, `expired`, `cancelled`. FU11 önce birleştiyse iki alan UTC dışı temsilciyle de ayrıntıya eşittir: saat 2026-12-15T21:00Z'de Bakü temsilcisinin 15 Aralık planı listede ve ayrıntıda `missed` (tur 6 F-19) (S-16).
- [ ] AC-15 (zorunlu) — Liste raporları ve yürütmeleri birer toplu okumayla alır: sahte depo 20 satırlık listede `ListByPlannedVisitIdsAsync`'i rapor ve yürütme için birer kez, `GetByPlannedVisitIdAsync`'i hiç görmez (S-17).
- [ ] AC-16 (zorunlu) — Liste satırının JSON özellik kümesi bugünkü küme + tam olarak `workStatus`, `reportDeadline`'dır (`managerAttention` ve başka yeni alan yok; `campaignId` bugünkü gibi durur — ayrı iş) (S-18).
- [ ] AC-17 (zorunlu) — Liste ve onayda kiracı / kapsam aynen: read-all yoksa yalnız kendi planları; başka kiracının planı listede yok ve onayda 404; `List` `[HasPermission("crm.planned-visit.read")]`, `Confirm` `[HasPermission("crm.planned-visit.confirm")]` taşır (yansıma testi) (S-19).
- [ ] AC-18 (zorunlu) — Geriye uyum (K-FC-6): `GET api/crm/visit-report` parametresiz istekte depo sırasını karıştırılmış 7 raporlu tohumla bugünkü handler'la aynı satırları aynı sırada döner, `totalCount` = 7, gövdenin özellik kümesi `{ items, totalCount }` (S-20).
- [ ] AC-19 (zorunlu) — `from` / `to` `ExecutedAt`'in UTC gününe göre iki uç dahil süzer; dört ayrı test: `from`'dan bir gün önce dışarıda, `from` günü 00:00:00Z içeride, `to` günü 23:59:59Z içeride, `to`'dan sonraki gün 00:00:00Z dışarıda; yalnız `from` / `to` verilince sıra depo sırasıdır (S-21).
- [ ] AC-20 (zorunlu) — `page` / `pageSize` verilince sıra `ExecutedAt` azalan, eşitlikte kimlik artan; `totalCount` sayfadan önceki süzülmüş sayı; son sayfadan sonraki sayfa boş `items` ve aynı `totalCount`; yalnız `pageSize` → sayfa 1; yalnız `page` → `pageSize` 25 (dört ayrı test) (S-22).
- [ ] AC-21 (zorunlu) — Altı geçersiz girdi her biri ayrı testte 400 `visit_report_list_query_invalid` döner: `from=2026-13-01`, `to=12/07/2026`, `from` > `to`, `page=0`, `pageSize=0`, `pageSize=101`; `pageSize=100` 200 döner (S-23).
- [ ] AC-22 (zorunlu) — Rapor listesinde kapsam sayfadan önce uygulanır: read-all olmayan temsilci yalnız kendi planlarının raporlarını görür ve `totalCount` yalnız onları sayar; başka kiracının raporu hiçbir parametreyle görünmez; `List` `[HasPermission("crm.visit-report.read")]` taşır (S-24).
- [ ] AC-23 (zorunlu) — Rakip kullanımında `competitorIds` yok ya da boşken 200 döner ve dönemde (`months`) bitmiş v2 raporlarda görülen rakiplerin yaşayan kayıtlarını en çok 100 satırla verir; dönem dışında görülen rakip yoktur; 101 farklı rakipte 100 satır döner ve düşen satır §4.3 sırasının SON satırıdır (≥ 5 grubu sayıya göre azalan, ardından 1–4 tek grubu kimlik artan) — 1–4 grubunda bu en büyük kimlikli rakiptir, en az görülen olmayabilir: 101 rakibin hepsi 1–4 grubunda, en büyük kimlikli 4 raporlu ve en küçük kimlikli 1 raporlu tohumda 4 raporlu en büyük kimlikli düşer, 1 raporlu kalır; 101 kimlikli istek 400 (aynen) (S-25).
- [ ] AC-24 (zorunlu) — Küçük hücre kuralı iki kipte de aynen: 1–4 sayı "<5"; "hepsi" kipinde 4 raporlu ve 1 raporlu iki rakip sayıyla değil kimlikle sıralanır; 5 ve 9 raporlu iki rakip sayıyla (9 önce) sıralanır (iki ayrı test) (S-26).
- [ ] AC-25 (zorunlu) — Her satır MDM kartından `name` ve `company` taşır; birleşmiş kaydın satırı yaşayan kaydın adını taşır; MDM okunamazken 200, sayılar aynı, `name` / `company` `null`, `namesResolved = false` (üç ayrı test) (S-27).
- [ ] AC-26 (zorunlu) — Bir istek en çok 50 MDM okuması yapar (sahte istemci okumaları sayar) ve kart okuması birleşme çözümüyle aynı okumalardır (60 rakiplik tohumda toplam okuma = 50); 50'yi aşan satırlarda ad `null` ve `namesResolved = false`; yeni bir MDM yolu çağrılmaz (S-28).
- [ ] AC-27 (zorunlu) — Rakip kullanımında kiracı ayrımı: B kiracısının raporunda görülen rakip A kiracısının "hepsi" yanıtında yoktur ve A'nın sayılarına girmez; uç `[HasPermission("crm.visit-report.read-aggregate")]` taşır; dolu kimlik listesiyle yanıtın mevcut alanları bugünküyle aynıdır (yalnız `name`, `company`, `namesResolved` eklenir) (S-29).
- [ ] AC-28 (zorunlu) — Set yayımlanmamışken (`NotPublished`) v1 `submit` ve `amend` bugünkü serbest metni kabul eder: `outcomeCode` için bir test, `itemType` için bir test, her iki uç için (dört test) (S-30).
- [ ] AC-29 (zorunlu) — Set yayımlıyken: sette olmayan `outcomeCode` 400 `visit_report_outcome_code_unknown`, setteki kod kabul; sette olmayan `itemType` 400 `visit_report_sample_item_type_unknown`, setteki kod kabul (kabulde başarı kodu bugünkü gibi: `submit` yeni raporda 201 — `SubmitVisitReportHandler.cs:217`, taslağın yeniden gönderiminde 200; `amend` 200); `submit` ve `amend` için kabul de ret de ayrı test; ret hiçbir şey yazmaz (S-31, S-32).
- [ ] AC-30 (zorunlu) — Set okunamazken (`Unavailable`) `submit` ve `amend` 503 `reference_data_unavailable` döner ve hiçbir şey yazmaz; yayım okuyucusu Platform'un `reference_set_not_published` 404'ünü `NotPublished`, 500 / zaman aşımı / 403'ü `Unavailable` okur (adaptör testi, her durum ayrı) (S-33).
- [ ] AC-31 (zorunlu) — K-FU09-4: `SubmitVisitReportCommand` ve `AmendVisitReportCommand` `ICentralAuditDeclaration` taşır (yol b, K2 değil); başarılı `submit` tek kayıt (`LifecycleTransition`, `VisitReport`), başarılı `amend` tek kayıt (`Update`, `VisitReport`) yazar, kategori `Crm`, kaynak modül `CRM`; kod reddi (400) ve set okunamazlığı (503) kayıt yazmaz; iki komut defterin `## Bilinen borç`'unda yoktur ve CRM `Debt` FU09'dan önceki değerden 3 düşüktür (S-34, S-42, S-41).
- [ ] AC-32 (zorunlu) — Sürüklenme koruması yeşil: `CrmReferenceSetDriftGuardTests` iki yeni set kodunu Platform listesinde bulur (FU09 ekler — K-FU09-3); Platform `BusinessReferenceDataConsumableSetsTests` (ayar = kod varsayılanı) yeşil (S-35).
- [ ] AC-33 (zorunlu) — `GET api/crm/visit-notifications/settings`: yalnız `crm.visit-notifications.read` taşıyan çağıran `pvEmail = ***@alan.com`, `mslEmail = ***@ornek.org` görür; aynı tohumla `crm.visit-notifications.settings.manage` taşıyan çağıran açık adresleri görür (farklı-çift) (S-36).
- [ ] AC-34 (zorunlu) — Maske kuralı: `null` → `null`; `@` içermeyen değer → `***`; öteki alanlar (`overdueReminders`, `reportSummary`, `version`, `isDefault`, `updatedAt`, `updatedBy`, `updatedByName`) iki çağıranda aynı; `PUT …/settings` yanıtı maskesiz (üç ayrı test) (S-37).
- [ ] AC-35 (zorunlu) — Ayar okumasında yetki ve kiracı aynen: iki anahtarı da olmayan çağırana 403 (yalnız durum kodu okunur — G8); ayar deposu çağıranın kiracısıyla okunur, başka kiracının ayarı hiçbir çağırana dönmez (S-38).
- [ ] AC-36 (zorunlu) — Kullanıcıya görünen metin eklenmez: `git diff --name-only origin/main...HEAD -- frontend/Diten.Web` her dilim dalında tam o dilimin listesini verir — DL-1: `presentation-core.js`, `visit-presentation.js`; DL-5: `report-core.js`, `visit-report.js`, `report-pharmacy-core.js`, `pharmacy-report.js`; DL-2, DL-3 ve DL-4: boş. Bir dal birden çok dilim taşıyorsa beklenen, o dilimlerin listelerinin birleşimidir. Hiçbir `*.resx` ve `*.cshtml` dosyası değişmez (S-39).
- [ ] AC-37 (zorunlu) — §4.6 kapalı tablosundaki her yeni kod kendi modülünün `All` listesindedir ve o modülün sözleşme ucundan döner: `visit_remote_not_allowed` ve `visit_kind_change_not_allowed` yürütme sözleşmesinde, `visit_confirm_past_day` ziyaret çalışma alanı sözleşmesinde, DL-3'ün üç kodu ve `visit_report_visit_kind_mismatch` (DL-5) rapor sözleşmesinde; tabloda olmayan yeni kod yoktur (her kod ayrı test) (S-40).
- [ ] AC-38 (zorunlu) — Platform dokunuşu yalnız izinli satırlardır (K-FU09-3, XMC-001): `git diff origin/main...HEAD -- services/Diten.Platform` yalnız `appsettings.json` ve `BusinessReferenceDataConsumableSetsOptions.cs`'i gösterir; `appsettings.json`'da tam iki eklenen satır, Options'ta tam iki (iki kod satırı, yorum satırı yok), iki dosyada da silinen satır yok; eklenen iki kod iki dosyada aynıdır (S-43).
- [ ] AC-39 (zorunlu) — K-FU09-5 işaret süresi: `ConsumableReferenceSetRouting` `TimeProvider` ile çalışır; Platform `reference_set_not_tenant_accessible` dediği set T0'da işaretlenir, T0 + 4 dk 59 sn'deki okuma tüketilebilir yolu denemez (tek istek, tüketici yolu), T0 + 5 dk'daki okuma tüketilebilir yolu yeniden dener ve Platform artık listeliyorsa okuma oradan karşılanır, işaret kalkar; Platform hâlâ listelemiyorsa işaret 5 dk yenilenir (üç ayrı test). Mevcut `A_Set_The_Platform_Does_Not_List_Is_Remembered_So_The_Second_Read_Is_One_Request` (`GatewayReferenceDataValidatorTests.cs:234`) yeşil kalır (S-44, S-45).
- [ ] AC-40 (zorunlu) — K-FU09-5 işaretliyken v1 davranışı: set işaretliyken temsilci token'ıyla yayım okuyucusu tüketici yolunun reddini (403) `Unavailable` okur (`NotPublished` DEĞİL) ve v1 `submit` 503 `reference_data_unavailable` döner, hiçbir şey yazmaz; aynı süreçte işaretin süresi dolup Platform seti listelediğinde (yayımsız: `reference_set_not_published`) okuyucu `NotPublished` döner ve aynı `submit` serbest metinle kabul edilir — yeniden başlatma yok (iki ayrı test) (S-46).
- [ ] AC-41 (zorunlu) — Plansız ziyaret (F-2): depoya doğrudan tohumlanan `Source = unplanned`, `VisitType` boş plan `kind=remote` ile başlatılınca 409 `visit_remote_not_allowed` döner ve hiçbir şey yazılmaz; aynı plan `kind=remote` ve `phone` türüyle tohumlanınca 201 ve `location.status = remote` (farklı-çift; iki ayrı test) (S-47).
- [ ] AC-42 (zorunlu) — Planlı ziyaret listesinin toplu okuma üst sınırı (F-4): 1.201 satırlık listede rapor ve yürütme depolarının `ListByPlannedVisitIdsAsync`'i üçer kez çağrılır, her çağrı en çok 500 kimlik taşır, çağrıların kimlik birleşimi dönen 1.201 satırın kimliklerine eşittir ve `GetByPlannedVisitIdAsync` hiç çağrılmaz; her satırın `workStatus`'u ayrıntı ucuyla aynıdır (S-48).
- [ ] AC-43 (zorunlu) — Mobil şekil testi (F-9; FIX-g ile sayı uyarlaması §5): `VisitPlanningTests.The_mobile_planned_visit_contract_only_gains_trailing_fields` (`VisitPlanningTests.cs:313-339`) güncellenir ve yeşildir: `PlannedVisitListItemDto` kurucusu 33 parametredir (bugün 31 — `PlannedVisitModels.cs:11-46`, yorum satırları hariç; 108e6137e…9833e66d6 aynı; tur 5 F-9), önceki sekiz ad (`Version` … `TargetInactive`) `list[^10..^2]`, yeni iki ad tam olarak `WorkStatus`, `ReportDeadline` sırasıyla `list[^2..]`; iki yeni parametre isteğe bağlıdır (`= null`) (S-49).
- [ ] AC-44 (zorunlu) — Doğrulayıcının yeri (F-6): `submit` ve `amend`'de biçim hatası ile sette olmayan kod birlikte gelirse bugünkü biçim kodu (400) döner ve yayım okuyucusu hiç çağrılmaz; sette olmayan kodlu (biçimi doğru) istekte doğrulayıcı reddinden önce hiçbir yazım yoktur (rapor deposunun ekleme / güncelleme yöntemleri çağrılmaz); `completed` dışı sonuçla (`missed`) gelen `submit` yayım okuyucusunu çağırmaz (dört ayrı test: `submit` biçim, `amend` biçim, yazım öncesi ret, `missed`) (S-50).
- [ ] AC-45 (zorunlu; K-FU09-8 ve K-FU09-10 — sahip kararları, 2026-12-25 ve 2026-12-26) — `capture` ve `finish` uzak tür kuralını aşamaz; her satır iki uçta ayrı test: (a) `field-visit` planı yüz yüze başlatılmış, gövdede `kind=remote` → 409 `visit_remote_not_allowed`; (b) `phone` planı uzaktan başlatılmış (`location.status = remote`), gövdede `kind=in_person` → 409 `visit_kind_change_not_allowed`, `locationMode` `required` ve `info` iken; iki rette kayıt değişmez (`ReplaceAsync` çağrılmaz, `finish`'te durum `started` kalır); (c) `phone` planı yüz yüze başlatılmış, gövdede `kind=remote` → 200, `kind = remote`, `location` değişmez; (d) `kind` yok ya da kayıttakiyle aynı → 200, bugünkü davranış; (e) `in_person` → `remote` → `in_person`: `phone` planı yüz yüze başlatılmış, `capture` ile `remote`'a alınmış, ardından `kind=in_person` → 200, `kind = in_person`, `location` ve fotoğraf başlangıçtaki gibi; (f) dağıtımdan önceki kayıt (depoya `kind = remote`, `location.status = ok` tohumlanır), gövdede `kind=in_person` → 200 (S-53, S-55).
- [ ] AC-46 (zorunlu; K-FU09-8 ve K-FU09-10) — Web sunum sayfası yalnız izinli türleri çizer (üretim JS'i Node ile, `kindChoices`): `field-visit` + kayıt `in_person` → yalnız `in_person`; `phone` + `in_person` → ikisi; kayıt `remote` ve `location.status = remote` → yalnız `remote`; kayıt `remote` ve `location.status = ok` → ikisi; sözleşme ya da ziyaret okunamadı ve kayıt `in_person` → yalnız `in_person`; kayıt `remote` ve konum durumu yok → yalnız `remote` (altı ayrı satır) (S-54).
- [ ] AC-47 (zorunlu; F-28) — Sunum sayfası 409'da takılmaz (sayfa düzeyi, üretim JS'i sahte belge ile — `visit-presentation-smoke.js` senaryoları): (a) `remote` kaydedilir, sonraki `in_person` kaydı 409 `visit_kind_change_not_allowed` alır → etkin düğme `remote`'a döner ve aynı kayıt `kind=remote` ile bir kez yeniden gönderilir; (b) kayıt yanıtı beklenirken yazılan not ve ilerleyen süre yanıttan sonra durur; (c) yeniden gönderim de 409 alırsa `by-plan` bir kez okunur ve temsilci bir şey değiştirmeden yeni gönderim yapılmaz; (d) `finish` 409 alırsa sayfa açık kalır, tür kayıttakine döner ve ikinci basışta gövde kayıttaki türü taşır (dört ayrı test) (S-56).
- [ ] AC-48 (zorunlu; K-FU09-9 — sahip kararı, 2026-12-26) — Yürütme kaydı varken rapordaki tür kayıttaki türe eşittir. Taslak, gönderme ve gerekçeli düzeltme için ayrı ayrı, iki yönde: kayıt `remote` + rapor `in_person` → 409 `visit_report_visit_kind_mismatch`; kayıt `in_person` + rapor `remote` → aynı 409, plan türü `phone` iken de; kayıtla aynı tür → bugünkü başarı kodu. Ret hiçbir şey yazmaz: rapor deposu, MDM önerisi, doktor içgörüsü, yolculuk ve e-posta çağrılmaz. 60 dakika içinde yeniden gönderme de aynı 409'u alır; `visitKindCode` göndermeyen taslak kabul, gönderme 400 `report_incomplete` (aynen), düzeltme 409 (S-57).
- [ ] AC-49 (zorunlu; K-FU09-9, CT uygulaması) — Yürütme kaydı yokken: `remote` üç uzak plan türünde kabul, `field-visit`, `event`, boş ve bilinmeyen türde 409 `visit_report_visit_kind_mismatch`; `in_person` yedi durumun hepsinde kabul (her tür ayrı test satırı); `visitKindCode` göndermeyen düzeltme bugünkü gibi kabul (S-58).
- [ ] AC-50 (zorunlu; K-FU09-9) — Ön doldurma ve eski raporlar: `allowedVisitKinds` kayıt `remote` iken `["remote"]`, kayıt `in_person` iken `["in_person"]`, kayıt yokken `phone` planında ikisi, `field-visit` planında `["in_person"]`; `in_person` saklanmış taslak, kayıt `remote` ise `remote` döner ve depodaki taslak değişmez; dağıtımdan önce `in_person` gönderilmiş ama kaydı `remote` olan rapor ayrıntıda ve ön doldurmada `in_person` okunur (200), `in_person` ile düzeltme 409, `remote` ile düzeltme 200 ve düzeltme geçmişinde `general.visitKindCode` eski / yeni değeri vardır (S-59).
- [ ] AC-51 (zorunlu; K-FU09-9) — Hekim ve eczane raporu Web sayfalarında tür kilitli gelir (her sayfa için ayrı test, üretim JS'i Node ile): `allowedVisitKinds = ["remote"]` → iki düğme de devre dışı, etkin olan `remote`, gönderilen gövdede `remote`; iki değer → ikisi de seçilebilir; alan yok → bugünkü davranış; salt okunur eski raporda saklı `in_person` görünür, 60 dakika içinde yeniden açılınca ve gerekçeli düzeltmede gövde `remote` taşır (S-60).

## 17. Test Expectations

### 17.1 Sabotaj → onu yakalayan test

Her zorunlu AC'nin en az bir satırı vardır. Yeni test dosyaları: `VisitExecution/VisitExecutionFu09RemoteStartTests.cs`,
`PlannedVisit/PlannedVisitFu09ConfirmPastDayTests.cs`, `PlannedVisit/PlannedVisitFu09ListWorkStatusTests.cs`,
`VisitReport/VisitReportFu09ListPagingTests.cs`, `VisitReport/CompetitorUsageFu09Tests.cs`,
`VisitReport/VisitReportFu09CodeValidationTests.cs`, `VisitWorkspace/VwW5Fu09SettingsMaskTests.cs`,
`CentralAudit/CrmCentralAuditFu09Tests.cs` (hepsi `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/`
altında; yazılacak) ve `VisitWorkspace/VwW4Fu09VisitKindTests.cs` (kısmi sınıf `VwW4ReportV2Tests`; aynı test dünyası). Değişen mevcut test dosyaları: `VisitExecution/VisitExecutionW3Tests.cs` (`Seed` parametresi, `:363`), `VisitExecution/VwW3EVisitQrTests.cs` (`:197`, `:215`), `VisitExecution/VwW3EBeCTests.cs` (`:140`, `:158`), Web `VisitPresentationWebTests.cs` (AC-46, AC-47), `VisitReportWebTests.cs` ve `VwW4PharmacyThresholdsWebTests.cs` (AC-51), `GatewayReferenceDataValidatorTests.cs` (yeni yayım okuyucusu ve işaret
süresi testleri) ve `VisitPlanning/VisitPlanningTests.cs` (yalnız `The_mobile_planned_visit_contract_only_gains_trailing_fields`).

| # | Sabotaj | Yakalayan test |
|---|---|---|
| S-1 | Tür × `remote` denetimini `VisitStartGate`'ten kaldırmak | `VisitExecutionFu09RemoteStartTests.Field_visit_started_remote_is_409_and_writes_nothing` (AC-1) |
| S-2 | Denetimi `in_person`'a da uygulamak | `VisitExecutionFu09RemoteStartTests.Field_visit_started_in_person_is_201` (AC-1 farklı-çift) |
| S-3 | Muafiyeti yalnız `remote-visit`'e tanımak (`phone` ya da `digital-detailing`'i düşürmek) | `VisitExecutionFu09RemoteStartTests.Remote_visit_type_is_exempt`, `.Phone_type_is_exempt`, `.Digital_detailing_type_is_exempt` (AC-2; her tür ayrı) |
| S-4 | Muaf başlangıçta fotoğraf kuralını bırakmak | `VisitExecutionFu09RemoteStartTests.Exempt_remote_needs_no_photo_under_photo_required` (AC-2) |
| S-5 | Muafiyeti `kind`'a bakmadan yalnız plan türüne bağlamak | `VisitExecutionFu09RemoteStartTests.Phone_type_started_in_person_keeps_location_rule` + `.Phone_type_started_in_person_keeps_photo_rule` (AC-3) |
| S-6 | Muaf başlangıçta `block` kuralını uygulamak | `VisitExecutionFu09RemoteStartTests.Exempt_remote_ignores_account_without_location_block` + `.In_person_still_blocked_without_account_location` (AC-4) |
| S-7 | Uzak başlangıçta cihaz beyanını atlamak ya da `mock_location`'ı ret yapmak | `VisitExecutionFu09RemoteStartTests.Exempt_remote_records_device_flag_without_refusal` (AC-5) |
| S-8 | Muaf başlangıçta koordinatı düşürmek ya da biçim denetimini atlamak | `VisitExecutionFu09RemoteStartTests.Exempt_remote_records_fix_without_distance` + `.Exempt_remote_still_rejects_half_coordinate` (AC-6) |
| S-9 | Kuralı yalnız `StartVisitExecutionHandler`'a yazmak (ortak kapıya değil) | `VisitExecutionFu09RemoteStartTests.Qr_check_refuses_field_visit_remote` + `.Qr_check_remote_type_is_not_applicable` (AC-7) |
| S-10 | Uzak türler kümesini kara liste yazmak (yalnız `field-visit`'i reddetmek) ya da `event` / boş / bilinmeyen türü muaf saymak | `VisitExecutionFu09RemoteStartTests.Event_type_started_remote_is_409`, `.Empty_type_started_remote_is_409`, `.Unknown_type_started_remote_is_409`, `.Event_type_started_in_person_is_201` (AC-8; her tür ayrı) |
| S-11 | Kodu `All`'a eklememek ya da `LocationStatuses`'tan `remote`'u düşürmek | `VisitExecutionFu09RemoteStartTests.Contract_lists_new_code_and_exact_location_statuses` (AC-9) |
| S-12 | Kapıda kiracı süzgecini ya da `[HasPermission]`'ı kaldırmak | `VisitExecutionFu09RemoteStartTests.Foreign_tenant_plan_is_404_owner_is_201` + `.Start_and_qr_check_keep_record_permission` (AC-10) |
| S-13 | Gün denetimini `<=` yazmak (bugünü de reddetmek) ya da hiç yazmamak | `PlannedVisitFu09ConfirmPastDayTests.Yesterday_is_409_visit_confirm_past_day` + `.Today_is_confirmed` + `.Tomorrow_is_confirmed` (AC-11, AC-12) |
| S-14 | Gün denetimini rıza değerlendirmesinden SONRAYA koymak (rıza kararı yazılır) ya da `DateTimeOffset.UtcNow` bırakmak (saat sabitlenemez) | `PlannedVisitFu09ConfirmPastDayTests.Past_day_refusal_writes_nothing` + `.Utc_boundary_one_second_after_midnight` (AC-11) |
| S-15 | `ConfirmPlannedVisitCommand`'dan bildirimi kaldırmak | `CrmCentralAuditFu09Tests.Commands` (komut listesi: işlem + nesne türü) + `.Refused_confirm_writes_no_record` (AC-13) |
| S-16 | Liste satırında durumu `Derive` yerine plan durumundan hesaplamak | `PlannedVisitFu09ListWorkStatusTests.Row_equals_detail_for_planned` … `.Row_equals_detail_for_cancelled`; FU11 önce birleştiyse `.Row_equals_detail_for_a_non_utc_rep` (AC-14; sekiz durum, sekiz test) |
| S-17 | Satır başına rapor / yürütme okumak (N+1) | `PlannedVisitFu09ListWorkStatusTests.One_bulk_read_each_for_reports_and_executions` (AC-15) |
| S-18 | Satıra `managerAttention` ya da başka alan eklemek | `PlannedVisitFu09ListWorkStatusTests.Row_json_properties_are_today_plus_two` (AC-16) |
| S-19 | Listede read-all kapsamını ya da kiracıyı düşürmek; `[HasPermission]`'ı değiştirmek | `PlannedVisitFu09ListWorkStatusTests.Rep_sees_only_own_and_no_foreign_tenant` + `.List_and_confirm_keep_permissions` (AC-17) |
| S-20 | Parametresiz istekte sıralamak ya da gövdeye `page` / `pageSize` eklemek | `VisitReportFu09ListPagingTests.No_parameters_is_todays_response` (AC-18) |
| S-21 | Tarihi `ExecutedAt`'in yerel saatine göre ya da `to`'yu dışarıda bırakarak süzmek | `VisitReportFu09ListPagingTests.From_minus_one_day_excluded`, `.From_day_start_included`, `.To_day_end_included`, `.To_plus_one_day_excluded`, `.Date_filter_alone_keeps_repository_order` (AC-19) |
| S-22 | `totalCount`'u sayfa boyuna eşitlemek ya da sırayı kararsız bırakmak | `VisitReportFu09ListPagingTests.Total_count_is_before_paging`, `.Order_is_executed_at_desc_then_id`, `.Page_past_end_is_empty`, `.Page_size_only_is_page_one`, `.Page_only_defaults_to_25` (AC-20) |
| S-23 | Aralık dışı değeri kırpmak | `VisitReportFu09ListPagingTests.Invalid_from`, `.Invalid_to`, `.From_after_to`, `.Page_zero`, `.Page_size_zero`, `.Page_size_101`, `.Page_size_100_is_ok` (AC-21) |
| S-24 | Sayfayı kapsam süzgecinden önce uygulamak | `VisitReportFu09ListPagingTests.Scope_before_paging_and_no_foreign_tenant` + `.List_keeps_read_permission` (AC-22) |
| S-25 | Boş listede 400'ü bırakmak, dönem süzgecini düşürmek, 100 tavanını kaldırmak ya da kesmeyi gerçek sayıya göre yapmak (1–4 grubunda en az görüleni düşürmek) | `CompetitorUsageFu09Tests.Empty_ids_lists_period_competitors`, `.Outside_period_excluded`, `.Caps_at_100_drops_last_row_of_band_then_id_order`, `.Over_100_ids_is_400` (AC-23) |
| S-26 | "hepsi" kipinde 1–4 sayıları gerçek sayıyla sıralamak ya da "<5"i kaldırmak | `CompetitorUsageFu09Tests.Small_cells_tie_and_order_by_id` + `.Large_counts_order_by_count` (AC-24) |
| S-27 | Adı kaynak (birleşmiş) kayıttan almak ya da MDM hatasında 503 dönmek | `CompetitorUsageFu09Tests.Row_carries_mdm_name_and_company`, `.Merged_row_carries_survivor_name`, `.Mdm_down_names_null_counts_intact` (AC-25) |
| S-28 | Kart okuması için ikinci tur okuma yapmak ya da 50 tavanını kaldırmak | `CompetitorUsageFu09Tests.At_most_50_mdm_reads_shared_with_survivor_resolution` (AC-26) |
| S-29 | Rapor okumasında kiracı süzgecini kaldırmak (`VisitReportV2Handlers.cs:808`) ya da mevcut alanı değiştirmek | `CompetitorUsageFu09Tests.Foreign_tenant_competitor_never_listed` + `.Asked_ids_response_is_today_plus_new_fields` + `.Keeps_read_aggregate_permission` (AC-27) |
| S-30 | Set yayımlanmamışken kodu reddetmek | `VisitReportFu09CodeValidationTests.Submit_outcome_free_text_when_unpublished`, `.Submit_item_type_free_text_when_unpublished`, `.Amend_outcome_free_text_when_unpublished`, `.Amend_item_type_free_text_when_unpublished` (AC-28) |
| S-31 | Yayımlı sette bilinmeyen `outcomeCode`'u kabul etmek ya da setteki kodu da reddetmek | `VisitReportFu09CodeValidationTests.Submit_unknown_outcome_is_400`, `.Submit_known_outcome_is_201`, `.Resubmit_draft_with_known_codes_is_200`, `.Amend_unknown_outcome_is_400`, `.Amend_known_outcome_is_200` (AC-29) |
| S-32 | `itemType` denetimini atlamak ya da setteki değeri de reddetmek | `VisitReportFu09CodeValidationTests.Submit_unknown_item_type_is_400`, `.Submit_known_item_type_is_201`, `.Amend_unknown_item_type_is_400`, `.Amend_known_item_type_is_200` (AC-29) |
| S-33 | Okunamayan seti "yayımlanmamış" saymak (okuma hatasında serbest metni kabul etmek) | `VisitReportFu09CodeValidationTests.Unavailable_set_is_503_and_writes_nothing` + `GatewayReferenceDataValidatorTests.Publication_reader_not_published_404_is_not_published`, `.Publication_reader_500_is_unavailable`, `.Publication_reader_timeout_is_unavailable`, `.Publication_reader_403_is_unavailable` (AC-30) |
| S-34 | `submit` ya da `amend` komutunun bildirimini kaldırmak | `CrmCentralAuditFu09Tests.Commands` (komut listesi: işlem + nesne türü; iki komut ayrı satır) + `.Submit_writes_one_record` + `.Amend_writes_one_record` (AC-31) |
| S-35 | Set kodunu Platform listesine eklemeden sabit yazmak | `CrmReferenceSetDriftGuardTests` (mevcut) + Platform `BusinessReferenceDataConsumableSetsTests` (mevcut) (AC-32) |
| S-36 | Maskeyi herkese ya da kimseye uygulamak | `VwW5Fu09SettingsMaskTests.Read_only_caller_sees_masked` + `.Settings_manager_sees_clear` (AC-33 farklı-çift) |
| S-37 | `null`'ı `***` yapmak, alan adını da gizlemek ya da `PUT` yanıtını maskelemek | `VwW5Fu09SettingsMaskTests.Mask_rule_null_and_no_at`, `.Other_fields_identical`, `.Put_response_unmasked` (AC-34) |
| S-38 | `MayRead` kapısını kaldırmak ya da ayarı kiracısız okumak | `VwW5Fu09SettingsMaskTests.No_key_is_403` + `.Settings_read_is_tenant_scoped` (AC-35) |
| S-39 | Bir resx'e, görünüme ya da öteki Web dosyalarına satır eklemek | Fark denetimi (CT-E2 kapısı): `git diff --name-only origin/main...HEAD -- frontend/Diten.Web '*.resx'` AC-36'daki dilim listesini verir: DL-1'de iki sunum, DL-5'te dört rapor JS dosyası, öteki dilimlerde boş (AC-36) |
| S-40 | Yeni bir kodu `All` dışında bırakmak ya da tabloda olmayan kod eklemek | `VisitExecutionFu09RemoteStartTests.Contract_lists_new_code_and_exact_location_statuses`, `.Contract_lists_kind_change_not_allowed`, `PlannedVisitFu09ConfirmPastDayTests.Workspace_contract_lists_confirm_past_day`, `VisitReportFu09CodeValidationTests.Report_contract_lists_list_query_invalid`, `.Report_contract_lists_outcome_code_unknown`, `.Report_contract_lists_sample_item_type_unknown`, `VwW4ReportV2Tests.Fu09_report_contract_lists_visit_kind_mismatch` (AC-37; her kod ayrı test — tur 5 F-17) |
| S-41 | Defterde borç satırını bırakmak ya da birleşmede öbür dalın sildiği satırı geri eklemek | `AuditTrailStandardTests` (CRM `Debt` sabiti + "liste yalnız küçülür") (AC-13, AC-31) |
| S-42 | Reddedilen `submit` / `amend`'de denetim kaydı yazmak | `CrmCentralAuditFu09Tests.Refused_submit_writes_no_record` + `.Refused_amend_writes_no_record` (AC-31) |
| S-43 | Platform'da izin dışı satır değiştirmek ya da kodu yalnız bir dosyaya eklemek | Fark denetimi (CT-E2 kapısı): `git diff --numstat origin/main...HEAD -- services/Diten.Platform` tam iki satır verir, `2 0 …/appsettings.json` ve `2 0 …/BusinessReferenceDataConsumableSetsOptions.cs`; tek dosyaya ekleme ayrıca `BusinessReferenceDataConsumableSetsTests` (`BusinessReferenceDataConsumableSetsTests.cs:37`) ile kırmızı (AC-38) |
| S-44 | İşaret süresini sonsuz yapmak (`NotConsumableFor = TimeSpan.MaxValue` ya da süre denetimini silmek — bugünkü kalıcı işaret) | `GatewayReferenceDataValidatorTests.Not_consumable_mark_expires_after_five_minutes_and_consumable_route_is_retried` + `.Expired_mark_is_renewed_while_platform_still_does_not_list` (AC-39) |
| S-45 | İşareti hiç tutmamak (süre 0) ya da `TimeProvider` yerine `DateTimeOffset.UtcNow` okumak (saat sabitlenemez) | `GatewayReferenceDataValidatorTests.Not_consumable_mark_holds_for_five_minutes` + mevcut `.A_Set_The_Platform_Does_Not_List_Is_Remembered_So_The_Second_Read_Is_One_Request` (AC-39) |
| S-46 | İşaretliyken tüketici yolunun 403'ünü `NotPublished` saymak (serbest metni kabul etmek) ya da süre dolunca yine işaretli kalmak | `GatewayReferenceDataValidatorTests.Publication_reader_marked_set_rep_403_is_unavailable` + `VisitReportFu09CodeValidationTests.Marked_set_submit_is_503_then_free_text_after_expiry_without_restart` (AC-40) |
| S-47 | Kuralı `Source`'a bağlamak (plansız kaydı muaf saymak ya da plansız uzak türü reddetmek) | `VisitExecutionFu09RemoteStartTests.Unplanned_untyped_started_remote_is_409` + `.Unplanned_phone_started_remote_is_exempt` (AC-41) |
| S-48 | Parçalamayı kaldırmak (1.201 kimlik tek çağrıda), parça boyunu 500'ün üstüne çıkarmak ya da satır başına okumak | `PlannedVisitFu09ListWorkStatusTests.Bulk_reads_are_chunked_at_500_ids` (AC-42) |
| S-49 | Yeni iki alanı satırın sonuna değil ortasına eklemek, sıralarını değiştirmek ya da şekil testini `list[^8..]` bırakıp yeni adları denetlememek | `VisitPlanningTests.The_mobile_planned_visit_contract_only_gains_trailing_fields` (güncellenmiş: uzunluk 33, `list[^10..^2]`, `list[^2..]`) (AC-43) |
| S-50 | Doğrulayıcıyı biçim denetiminden önce ya da ilk yazımdan sonra çağırmak; `completed` dışı yola da koymak | `VisitReportFu09CodeValidationTests.Submit_format_error_wins_and_reader_not_called`, `.Amend_format_error_wins_and_reader_not_called`, `.Unknown_code_refused_before_any_write`, `.Missed_outcome_does_not_read_the_set` (AC-44) |
| S-51 | `remoteAllowedVisitTypes`'ı kapının kümesinden değil **farklı içerikli** ayrı bir listeden doldurmak, bir türü düşürmek ya da alanı kaldırmak (aynı içerikli ikinci liste bu testi geçer; onu S-52'nin dosya, geçiş sayısı ve doğrudan başvuru denetimleri yakalar) | `VisitExecutionFu09RemoteStartTests.Contract_remote_allowed_types_match_the_gate` (AC-9; sabotajda liste ile kapı ayrışır → kırmızı) |
| S-52 | Sözleşme ucunda ya da kapıda aynı içerikli ikinci bir sabit yazmak (`new[] { PlannedVisitType.RemoteVisit, … }` ya da dizgiler; `VisitExecutionRules.cs`'in içinde de) ya da listeyi `PlannedVisitType.All`'dan çıkararak türetmek | `VisitExecutionFu09RemoteStartTests.Remote_visit_types_are_listed_only_in_the_gate_constant`, `.Contract_reads_the_gate_constant_directly` (AC-9; kaynak taraması) |
| S-53 | Tür değişimi kuralını silmek, yalnız `capture`'a (ya da yalnız `finish`'e) yazmak, değişmeyen `kind`'ı da reddetmek ya da yalnız bir yönü denetlemek | `VisitExecutionFu09RemoteStartTests.Capture_field_visit_to_remote_is_409`, `.Finish_field_visit_to_remote_is_409`, `.Capture_remote_to_in_person_is_409`, `.Finish_remote_to_in_person_is_409`, `.Capture_phone_in_person_to_remote_is_200`, `.Finish_phone_in_person_to_remote_is_200`, `.Same_or_absent_kind_is_todays_behaviour` (AC-45 a–d) |
| S-54 | `kindChoices`'ı her zaman iki tür döndürmek, okuma yokken `remote`'u açmak ya da uzaktan başlamış kayıtta `in_person`'ı da çizmek | `VisitPresentationWebTests.Kind_choices_follow_the_server_rule` (AC-46; altı satır) |
| S-55 | Dönüş kuralını başlangıca değil kayıttaki güncel türe bağlamak (her `remote` → `in_person`'ı reddetmek), `location.status`'a hiç bakmadan dönüşü açmak ya da `remote` durumunu yalnız `required` kipinde yazmak | `VisitExecutionFu09RemoteStartTests.Capture_in_person_to_remote_and_back_is_200`, `.Finish_in_person_to_remote_and_back_is_200`, `.Remote_start_in_info_mode_cannot_turn_in_person`, `.Pre_deploy_remote_record_may_turn_in_person` (AC-45) |
| S-56 | `capture` yanıtındaki türü kayda almamak, 409'da türü geri almamak, yanıtı `adopt()` ile işlemek (yazılan not silinir), 409'da sınırsız yeniden göndermek ya da `finish` 409'unda özete geçmek | `VisitPresentationWebTests.Kind_refusal_returns_to_the_recorded_kind_and_resends_once`, `.Capture_answer_never_wipes_what_was_typed_meanwhile`, `.Second_kind_refusal_reads_the_record_and_stops`, `.Finish_kind_refusal_keeps_the_page_and_the_recorded_kind` (AC-47) |
| S-57 | Rapor kuralını üç yoldan birine yazmamak, yalnız bir yönü denetlemek, kayıt varken plan türüne bakmak ya da denetimi ilk yazmadan sonraya koymak | `VwW4ReportV2Tests.Fu09_draft_kind_must_equal_the_execution`, `.Fu09_submit_kind_must_equal_the_execution`, `.Fu09_amend_kind_must_equal_the_execution`, `.Fu09_resubmit_in_the_window_follows_the_same_rule`, `.Fu09_kind_refusal_writes_nothing`, `.Fu09_missing_kind_per_path` (AC-48; ilk üçü iki yön ve eşit tür satırlarıyla) |
| S-58 | Kayıt yokken `remote`'u her türde kabul etmek, `in_person`'ı uzak türde reddetmek ya da ikinci bir tür listesi yazmak | `VwW4ReportV2Tests.Fu09_without_execution_kind_follows_the_plan_type`, `.Fu09_amend_without_execution_and_kind_is_todays_behaviour` (AC-49) + `VisitExecutionFu09RemoteStartTests.Remote_visit_types_are_listed_only_in_the_gate_constant` |
| S-59 | `allowedVisitKinds`'ı düşürmek, eski taslağı düzeltmeden dönmek, okumada depodaki kaydı değiştirmek, kesinleşmiş raporun saklı türünü okumada değiştirmek ya da eski raporun düzeltmesinde eski türü kabul etmek | `VwW4ReportV2Tests.Fu09_prefill_lists_allowed_kinds`, `.Fu09_prefill_corrects_a_stale_draft_without_writing`, `.Fu09_a_mismatched_submitted_report_reads_as_stored`, `.Fu09_amending_a_mismatched_report_needs_the_recorded_kind` (AC-50) |
| S-60 | Kilidi bir sayfada unutmak, düğmeyi yalnız görünüşte kapatıp gövdede eski türü göndermek ya da yeniden açılan raporda türü düzeltmemek | `VisitReportWebTests.Fu09_doctor_report_kind_is_locked_to_the_visit`, `VwW4PharmacyThresholdsWebTests.Fu09_pharmacy_report_kind_is_locked_to_the_visit` (AC-51; her testte tek tür, iki tür, alan yok, eski rapor senaryoları) |

### 17.2 Diğer testler

- CRM birim + API testleri gerçek Mongo test sunucusunda (bugünkü test düzeni); saat her testte `TimeProvider` ile
  sabitlenir.
- Mevcut testler yeşil kalır; özellikle `GatewayReferenceDataValidatorTests` (işaret testleri `:234`, `:250`, `:265` süre
  içinde aynen), `VisitPlanningTests` (şekil testi AC-43 ile güncellenmiş hâliyle), `VisitExecutionW3Tests`, `VwW3EVisitQrTests` ve `VwW3EBeCTests` (üçü §17.1'deki tohum değişikliğiyle), `VisitExecutionW3EDeviceTests`,
  `VisitReportRuntimeTests`, `VisitWorkspaceW2Tests`, `VwW5NotificationsTests`, `CrmCentralAuditF8bTests`,
  `PlannedVisitRbacTests`.
- **Kırmızıya dönecek mevcut testler (F-30; ölçüm 5f2784028).** K-FU09-1 ve K-FU09-8 yüzünden üç yer:
  `VisitExecutionW3Tests.Capture_is_a_full_replacement_and_after_the_finish_it_is_409` (`:361-380`),
  `VwW3EVisitQrTests.Qr_start_table_row`'un `required` / `remote` satırı (`:197`) ve
  `VwW3EBeCTests.QrCheck_answers_every_table_row_as_the_start_does_and_writes_nothing`'in aynı satırı (`:140`). Üçü de aynı
  kısmi sınıfın `Seed`'ini kullanır (`VisitExecutionW3Tests.cs:79-112`, `VisitType` vermez); beklenen değerler değişmez,
  yalnız tohum uzak tür alır.
- K-FU09-9 mevcut testi kırmızıya çevirmez: CRM'de rapor v2 yazan dört dosya (`VwW4ReportV2Tests`, `VwW5SubmitNotificationTests`,
  `VwW6C1MailboxLanguageTests`, `VwW4FixEReportJourneyTests`) yürütme kaydı olmadan `in_person` gönderir; kaydı `remote` olan
  tek test (`VwW4ReportV2Tests.cs:43-75`) yalnız ön doldurmayı okur ve beklediği `remote` aynen gelir. Web testlerinin sahte
  ön doldurması `allowedVisitKinds` taşımaz → bugünkü davranış. Okumayla belirlendi, test koşulmadı.
- Build 0 hata; mimari testler (`AuditTrailStandardTests`) taban sınıflarında; `verify_datatable_page.py` gerekmez (ekran yok).

## 18. Ready-for-dev Checklist

- [x] Golden Reference okundu: ekran yok (`golden_reference: none`); backend düzeni mevcut klasörlerde korunur (§10).
- [x] Frontmatter zorunlu alanları dolu; `status: draft`, `runtime_code_allowed: false`, `decision_ids`.
- [x] Layout & Shell Contract: görünüm değişmez (`_LayoutTenantShell` aynen, §9), AC-36 ölçer.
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
- [x] **K-FU09-5 (kapalı — Beste, 2026-12-08; inceleme F-1):** dağıtım sırası Platform → CRM pakette ve sürüm notu
  maddesinde; "tüketilemez" set işareti 5 dk sonra kendiliğinden düşer (süre paket yazarının önerisi, karar süreyi yazara
  bıraktı), CRM yeniden başlatılmaz; işaretliyken v1 davranışı yazılı — §3.4, §4.4, §7, §8, AC-39, AC-40, S-44…S-46.
- [x] **K-FU09-7 (kapalı — Beste, 2026-12-09; mobil soru 11, 8 Aralık belgesi):** sözleşme ucu uzaktan başlatılabilen türleri `remoteAllowedVisitTypes` olarak döner (kapının kümesiyle aynı kaynak); mobil seçeneği bu listeye göre gösterir, sabit gömmez — §3.1, M-4, AC-9, S-51, Mobil notu madde 2. Kayıt: `docs/records/decisions/2026-12/crm-mobile-answers-2026-12-09-owner-decisions.md`.
- [x] **K-FU09-6 (kapalı — Beste, 2026-12-08; inceleme F-7):** §19 "kararın doldurduğu boşluklar" listesi kabul edildi;
  Handoff'taki onay satırı kaldırıldı — §19.
- [x] K-FC-1…K-FC-17 ve K-FU09-1…K-FU09-10 karar kayıtlarında kapalı.
- [x] **K-FU09-8 (kapalı — Beste, 2026-12-25; tur 6 F-18): A.** «Uzaktan başlayan ziyaret sonradan yüz yüzeye çevrilemez. Yüz
  yüzeden uzaktana geçiş yalnız izinli türlerde olur.» `capture` / `finish` ile tür değişimi. Bugün temsilci Web sunum
  sayfasında türü serbestçe değiştirebiliyor; mobil bu uçlarda `kind` gönderiyor mu bilinmiyor (Mobil notu madde 10).
  - **A (karar):** §4.1 "Tür değişimi" kuralı (iki yönde 409) ve Web'de yalnız izinli tür düğmesi — bu paketteki metin; uzaktan
    yüz yüzeye yönü K-FU09-10 ile daraltıldı.
  - **B (seçilmedi):** `kind` bu iki uçta yok sayılır (409 yok, kayıttaki tür kalır); istemci değiştirdiğini sanır, kayıt sessizce farklı olur.
  - **C (seçilmedi):** bugünkü gibi kalır, bilinen açık olarak yazılır.
- [x] **K-FU09-9 (kapalı — Beste, 2026-12-26; F-26):** rapordaki `visitKindCode` gerçek ziyaretle aynı olmak zorundadır; kayıt
  varsa kayıttaki türe eşittir ve Web'de kilitli gelir. Taslak, gönderme ve gerekçeli düzeltme kapsamda. Kaydı olmayan
  ziyaretin kuralı, eski raporun düzeltilmesi ve hata kodu CT uygulamasıdır — §3.6, §4.7, §11, AC-48…AC-51.
- [x] **K-FU09-10 (kapalı — Beste, 2026-12-26; F-27):** yalnız uzaktan BAŞLAYAN ziyaret yüz yüzeye dönemez; yüz yüze başlayıp
  `remote`'a çevrilen ziyaret dönebilir. Başlangıç türü `location.status`'tan okunur, dağıtımdan önce başlamış kayıtların
  kuralı CT uygulamasıdır — §4.1, AC-45, AC-46.
- [ ] CT-APR-02 bağımsız inceleme (UYGUN ya da açık engel yok) + CT-APR-01 onay satırı.
- [ ] `status: ready-for-dev` + `runtime_code_allowed: true` sahip kararı.

**Dış bağımlılıklar (FU09 kodu değil):**

| Bağımlılık | Sahip | Ne zaman |
|---|---|---|
| MDM toplu okuma (kimlik listesiyle `name`, `company`, `mergedIntoId`) — 50'den fazla satırın hepsine ad için | MDM sahibi (XMC-001; FU09 MDM'ye dokunmaz) | gerekmez: yokken davranış §4.3 (ilk 50, `namesResolved = false`). Soru MDM sahibine bilgi olarak iletilir; gelirse ayrı küçük iş |
| §5-9 setlerinin oluşturulması ve yayımı, mobilin bugün gönderdiği değer listesi | veri sahibi + MOD-0048 (Faz F); liste mobil ekipten (mobil cevaplar soru 9) | FU09 kodu beklemez (yayımlanmamış = bugünkü davranış); kural yayım günü devreye girer |
| Web v1 rapor ekranının seçiciye dönmesi | CRM Web (Faz F yayım kapısı) | set yayımından ÖNCE (§11, §20) |
| Birleşme sırası (K-FC-16; tur 5 F-13) | Beste | MOD-0155-FU08 ve MOD-0162-FU06 **kodu** ÖNCE birleşir; FU10 FU09'dan sonra (K-FU10-7); MOD-0168-FU01 ve MOD-0149-FU01 serbest. Üçü de `tests/architecture/audit-ledger/Diten.CrmService.md` `## Bilinen borç`'tan satır siler ve `AuditTrailStandardTests.cs:68` CRM `Debt`'ini düşürür (bugün 167; FU08 −2, FU06 −5, FU09 −3). FU09, defterden satır silen bu üç dal içinde en son birleşir: main'i alır, yalnız kendi üç satırını siler, sayıyı o günkü değerden düşer; sıra bozulursa defter satırları elle birleştirilir, hiçbir dal öbürünün sildiği satırı geri eklemez |
| Dağıtım sırası Platform → CRM (K-FU09-5) | dağıtımı yapan (sürüm notu maddesi §8) | her ortamda FU09'un CRM dağıtımından önce; ters sırada etki §4.4, kendiliğinden düzelme AC-39 |
| `location.status = remote`'u tanıyan asgari mobil sürüm yayımda ve zorunlu güncelleme (Mobil notu madde 2; tur 5 F-16) | mobil ekip (sürüm numarası); dağıtımı yapan denetler (sürüm notu ikinci maddesi §8) | FU09'un CRM dağıtımından ÖNCE |
| Mobil yanıtı: `capture` / `finish`'te `kind` gönderiliyor mu, sabit mi (Mobil notu madde 10; F-29). Sabit `in_person` gönderen sürüm uzaktan başlayan ziyareti bitiremez, bitmeyen ziyaret raporlanamaz (`VisitExecutionReportBinding.cs:29-32`). Gerekirse kayıttaki türü gönderen ya da `kind` göndermeyen asgari sürüm | mobil ekip; dağıtımı yapan denetler | DL-1'in CRM dağıtımından ÖNCE |
| Mobil yanıtı: raporda `visitKindCode` nereden geliyor (Mobil notu madde 11; K-FU09-9). Gerekirse `allowedVisitKinds`'a uyan asgari sürüm | mobil ekip; dağıtımı yapan denetler | DL-5'in CRM dağıtımından ÖNCE |
| Dağıtım sırası Web, CRM'den önce ya da birlikte (F-28) | dağıtımı yapan (sürüm notu üçüncü maddesi §8) | DL-1 ve DL-5'in CRM dağıtımında |
| WP-VW-W4-FIX-f main'de (F-26) | CT / Beste | DL-5 kodundan önce; FIX-g ve FIX-h ile sıra serbest, ikinci birleşen uyarlar (§5) |
| MOD-0155-FU11 iş saati (OD-12 A; tur 5 F-12) | CT / Beste (birleşme sırası) | FU11 önce birleşirse FU09 §8'deki üç noktayı FU11'in saatine bağlar; FU09 önce birleşirse FU11 bu üç noktayı kendi envanterine ekler (liste satırı FU11 A39) |
| G8 (CRM 403 gövdesi) | MOD-0149-FU01 | bağımsız: FU09 testleri 403'ü durum koduyla okur |
| Temsilci rolüne `crm.visit-report.read-aggregate` (A20-6b) | kiracı yöneticisi (rol işi, kod değil) | P-3 mobil canlı kullanımı öncesi |

**Bilinen sınır (F-31; FU09 çözmez).** Tür kuralı planın o anki `VisitType`'ına bakar. `UpdatePlannedVisitHandler` yalnız arşivli
ve iptal edilmiş planı reddeder, yürütme kaydına bakmaz ve türü yeniden yazar (`UpdatePlannedVisitHandler.cs:91-102`, `:178`).
`crm.planned-visit.manage` izni olan kişi `field-visit` planı `phone` yapıp uzaktan başlatabilir ya da başlamış ziyareti
`remote`'a alabilir. Uzaktan başlayan ziyaretin yüz yüzeye dönüşü ve kaydı olan ziyaretin raporu bu yolla dolanılamaz: ikisi
plan türüne değil yürütme kaydına bakar. İzleme işi §20.

## 19. Implementation Notes / Decisions

- **Kilitli sahip kararları (Beste, 2026-12-07, 2026-12-08, 2026-12-09, 2026-12-25 ve 2026-12-26; karar kayıtları `docs/records/decisions/2026-12/crm-mobile-faz-c-owner-decisions-01.md` (K-FU09-8 "Dördüncü tur", K-FU09-9 ve K-FU09-10 "Beşinci tur") ve K-FU09-7 için `docs/records/decisions/2026-12/crm-mobile-answers-2026-12-09-owner-decisions.md`):**

  | Kimlik | Karar (özet) | Pakette |
  |---|---|---|
  | K-FC-1 | üç paket; FU09 kapsamı sekiz madde | §0, §2 |
  | K-FC-2 | muafiyet yalnız uzak türde; `field-visit` + `remote` 409; yeni kapalı değer `remote` | §3.1, §4.1, §4.6, AC-1…AC-9 |
  | K-FC-3 | uzak ziyarette cihaz işaretleri kaydedilir, ret sebebi değil | §4.1, AC-5 |
  | K-FC-4 | geçmiş gün onayı 409 `visit_confirm_past_day`; UTC bugün MOD-0155-FU11 ile değişir (OD-12 A: ikinci birleşen bağlar) | §3.2, §8, AC-11, AC-12 |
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
  | K-FU09-5 | dağıtım sırası Platform → CRM; "tüketilemez" işareti süreli (5 dk), CRM yeniden başlatılmadan düzelir; AC + sabotaj | §3.4, §4.4, §7, §8, AC-39, AC-40 |
  | K-FU09-6 | aşağıdaki "kararın doldurduğu boşluklar" listesi kabul; Handoff onay satırı kalkar | §19, Handoff |
  | K-FU09-7 | sözleşme ucu `remoteAllowedVisitTypes`'ı kapının kümesinden döner; mobil listeyi koda gömmez | §3.1, M-4, AC-9, S-51, S-52, Mobil notu madde 2 |
  | K-FU09-8 | uzaktan başlayan ziyaret yüz yüzeye çevrilmez; yüz yüze → uzak yalnız izinli türlerde (iki yönde 409, Web yalnız izinli düğme) | §3.1, §4.1, §11, M-1b, §18, AC-45, AC-46, Mobil notu madde 10 |
  | K-FU09-9 | rapordaki ziyaret türü yürütme kaydındaki türle aynıdır; Web'de kilitli gelir (kayıt yokken kural: CT uygulaması) | §3.6, §4.7, §11, M-11, M-12, AC-48…AC-51, Mobil notu madde 11 |
  | K-FU09-10 | yalnız uzaktan başlayan ziyaret yüz yüzeye dönemez; yüz yüze başlayıp uzaktana alınan döner | §4.1, §11, M-1b, AC-45, AC-46, Mobil notu madde 10 |

- **Kararın doldurduğu boşluklar — K-FU09-6 ile kabul edildi (Beste, 2026-12-08).** Paket yorumu olarak yazıldı; bağımsız
  inceleme (CT-APR-02, `docs/records/reviews/MOD-0155-FU09/2026-12-08-f6328b33.md`) F-1 dışında itiraz etmedi, F-1'in 503
  tarafı K-FU09-5 ile güvenceye alındı:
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
- **Üçüncü turda pakete giren yorumlar (K-FU09-5'in yazara bıraktığı ve inceleme önerilerinden; sahip kararı değil):**
  - İşaret süresi 5 dk: Platform listesi geldikten sonra en geç 5 dk'da düzelme; listede olmayan set için 5 dk'da bir fazladan
    istek (bugün süreç başına bir). Ayar değil sabit (`NotConsumableFor`), çünkü yalnız dağıtım geçişini kapatır.
  - Planlı ziyaret listesinde toplu okuma parçası 500 kimlik (F-4); listenin sayfası / zorunlu tarih aralığı §20'ye.
  - AC-23 kesmesi §4.3 sırasının son satırı (F-5); doğrulayıcı yeri "biçim denetiminden sonra, ilk yazmadan önce" (F-6).
- **Araştırmadan sapmalar (yeniden ölçüm):** fotoğraf kuralı `VisitExecutionCommandHandlers.cs:170-175` (araştırma
  169-175: 169 boş satır); ayrıntı alanları `PlannedVisitModels.cs:104-108` (araştırma 103-108: 103 bir önceki alan);
  `CampaignId` `PlannedVisitModels.cs:30` (araştırma bir yerde `:31`). Öteki atıflar aynı.
- **Ölçülen ek bulgular:**
  - `GatewayMdmCompetitorClient.ResolveSurvivorsAsync` 50'den fazla kimlikte kalanları sessizce kendisi sayar ve yine de
    `mergeResolved = true` döner (`GatewayMdmCompetitorClient.cs:93-104`, `VisitReportV2Handlers.cs:816-817`, `:847`).
    FU09 bu bayrağın anlamını DEĞİŞTİRMEZ (mevcut sözleşme); yeni `namesResolved` dürüst bayraktır. Ayrı takip (§20).
  - `ConfirmPlannedVisitHandler` rıza reddinde rıza kararını yazıp başarısız döner (`ConfirmPlannedVisitHandler.cs:111-119`);
    ortak iletici yalnız başarılı komutu yazdığı için bu yazım merkezi kayda girmez. FU09 bu davranışı değiştirmez; §21.
  - İnceleme F-2 "plansız ziyaret bugün türsüz yaratılabilir" dedi; ölçüm (6b1be4f2d) bunu yaratma ucunda doğrulamadı:
    `CreatePlannedVisitHandler` boş türü biçim denetiminde reddeder (`CreatePlannedVisitHandler.cs:93-96`,
    `PlannedVisitValidation.cs:70-76`, `:219`; `CreatePlannedVisitValidator.cs:23`). Türsüz plansız kayıt yalnız bu ucun dışında
    doğabilir; kural ve test (AC-41) iki durumda da aynıdır (§4.1).
  - Ayar okuma ucunda `[HasPermission]` özniteliği YOK; kapı eylem içi VEYA kuralıdır (`VisitNotificationsController.cs:31-33`).
    FU09 bu kapıyı korur ve testle sabitler (AC-35).
- **Tur 5 işlenişi (2026-12-16; inceleme `2026-12-16-d28f8602.md`):**

  | Bulgu | Ne yapıldı |
  |---|---|
  | F-9 ORTA | AC-43 ve S-49: liste DTO'su bugün 31, FU09 sonrası 33 parametre (CT 9833e66d6'da yeniden saydı); FU10'un silmesi 33 → 32 (§5) |
  | F-10 ORTA | Başarı kodları koddaki gibi: başlangıç 201 (AC-1, 2, 4, 5, 8, 10, 41; M-2, M-3; §13; S-2, S-10, S-12 test adları), yeni rapor gönderimi 201, taslak yeniden gönderim ve `amend` 200 (AC-29; S-31, S-32). Davranış değişmez |
  | F-11 DÜŞÜK | S-51 "farklı içerikli liste"ye daraltıldı; aynı içerikli ikinci liste için kaynak taraması AC-9'a ve S-52'ye eklendi |
  | F-12 DÜŞÜK | "Faz G" yerine MOD-0155-FU11 ve OD-12 A (§3, §8, §18, §19 K-FC-4, §20, mobil not 3 ve 5) |
  | F-13 DÜŞÜK | Birleşme sırası kod dallarıyla; FU10 sonra, MOD-0168-FU01 ve MOD-0149-FU01 serbest (§5, §18, Handoff) |
  | F-14 DÜŞÜK | §19'a K-FU09-7 satırı ve iki kaydın yolu; DL-1 Repo Scope'a `RemoteAllowedVisitTypes`; Options'taki yorum satırı kaldırıldı (kayıt yalnız iki kod satırına izin verir) |
  | F-15 DÜŞÜK | `TimeProvider`'ın CentralAudit kaydıyla geldiği yazıldı (§3.4) |
  | F-16 DÜŞÜK | Asgari mobil sürüm önkoşulu §18 tablosuna ve §8 sürüm notuna (ikinci madde) girdi |
  | F-17 DÜŞÜK | S-40'ta üç rapor kodu üç ayrı test |

- **Tur 6 işlenişi (2026-12-25; inceleme `2026-12-25-c5c5a62c.md`; ölçüm b0b6c0e02):**

  | Bulgu | Ne yapıldı |
  |---|---|
  | F-14 ORTA | AC-38 Options'ta tam iki satır; S-43 `2 0` |
  | F-18 ORTA | K-FU09-8 (sahip kararı, 2026-12-25): §3.1, §4.1 "Tür değişimi", M-1b, §12, §13, §18, AC-45, S-53. Web sunum sayfası `kind` gönderdiği için tür düğmesi de kapsamda: §5, §11, AC-36, AC-46, S-54 |
  | F-19 DÜŞÜK | OD-12 A üç nokta: liste satırı eklendi (§2, §8, §18, AC-14, S-16); FU11 paketine A39 yazıldı |
  | F-20 DÜŞÜK | Asgari mobil sürüm önkoşulu DL-1 satırında ve Handoff'ta; "en son" → üç dal içinde en son (§18) |
  | F-21 DÜŞÜK | S-31, S-32: `amend` kabulü (iki test) ve taslağın yeniden gönderimi 200 |
  | F-22 DÜŞÜK | AC-9, S-51, S-52: dosya içi geçiş sayısı, `All`'dan türetme yasağı, sözleşme ucunun doğrudan başvurusu |
  | F-23 DÜŞÜK | M-2 ve Mobil notu madde 2: `capture`, `signature`; M-2'ye kanıt işaretleri okuması |
  | F-24 DÜŞÜK | Toplu mobil notun FU09 bölümü bu paketten yeniden üretildi (`remoteAllowedVisitTypes` dahil), kaynak satırı güncel |
  | F-25 DÜŞÜK | Kayan atıflar b0b6c0e02'den (§3.1, §3.4, §4.1, §7, §11, §14, §19) |

- **F-26…F-33 işlenişi (2026-12-26; inceleme `2026-12-26-6851772c.md`; ölçüm 5f2784028):**

  | Bulgu | Ne yapıldı |
  |---|---|
  | F-26 ORTA | K-FU09-9: rapor türü yürütme kaydına bağlandı; yeni DL-5 (§3.6, §4.7, M-11, M-12, §11, AC-48…AC-51, S-57…S-60) |
  | F-27 ORTA | K-FU09-10: ret yalnız uzaktan başlamış ziyarette; ayırt edici `location.status`, yeni alan yok; dağıtım öncesi kayıtlar (§4.1, AC-45 e ve f, AC-46, S-55) |
  | F-28 ORTA | `capture` yanıtı kayda alınır, 409'da tür geri alınır (§11, AC-47, S-56); Web önce ya da birlikte (§8, §18) |
  | F-29 ORTA | Mobil `kind` ve `visitKindCode` yanıtı ile asgari sürüm CRM dağıtımının önkoşulu (§7, §8, §18, DL-1, DL-5, Handoff, Mobil notu 2, 10, 11) |
  | F-30 ORTA | `VwW3EVisitQrTests`, `VwW3EBeCTests` ve `Seed` tohumu §5 ve §17'de; K-FU09-9 için başka kırmızı test bulunmadı (§17.2) |
  | F-31 DÜŞÜK | Bilinen sınır §18, izleme işi §20 |
  | F-32 DÜŞÜK | AC-36 ve S-39 DL-1 ve DL-5'te, dilim başına dosya listesiyle |
  | F-33 DÜŞÜK | FIX-g, FIX-h ve FIX-f ortak dosyaları ve uyarlama yükümlülüğü (§5, §18) |

- **Plan hizalaması:** `docs/roadmap/plans/**` altında MOD-0155 için plan satırı yok (2026-12-07 araması: yalnız kimlik
  göçü belgesi ve bir başka modülün taban dosyası anıyor) → dilim tablosunda `plan kimliği yok` / `plan satırı yok`.

## 20. Follow-up Items

- `CampaignId`'nin temsilciye dönen planlı ziyaret liste satırından gizlenmesi (ARCH GATE) — ayrı küçük iş; sunucuda mı,
  yalnız temsilci rolü için mi olacağı o işte sahibe sorulur (karar kaydı "Faz C dışında tutulan bulgu").
- Web v1 rapor ekranının (`visit-execution.js`) `outcomeCode` / `itemType` için set seçicisine dönmesi — Faz F yayımından önce.
- `mergeResolved`'in 50 üstü kimlikte dürüst olmaması — ayrı takip (MDM toplu okumasıyla birlikte çözülebilir).
- Rapor listesi ve ayrıntısına `workStatus` / `reportDeadline` (K-FC-5 "şimdi değil").
- "Bugün"ün kiracı / ülke saat dilimine göre tanımı — MOD-0155-FU11 (OD-12 A; §8).
- `GET api/crm/planned-visits` sayfasız ve süzgeçsiz istekte kiracının erişilen bütün planlarını döner (F-4) — sayfa ya da
  zorunlu tarih aralığı ayrı karar ister (Web ve mobil çağrıları değişir); FU09 yalnız toplu okumayı 500'lük parçaya böler.
- Yürütmesi başlamış planın `VisitType`'ının değiştirilmesi (F-31, §18) — reddedilsin mi, yoksa tür başlangıçta yürütme kaydına mı
  yazılsın: ayrı iş, sahibe o işte sorulur.

## 21. Audited Events (Denetlenen Olaylar)

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`
tablosunda `crm-merkezi-iletim | b | işaret | ICentralAuditDeclaration` kabul edilmiş (`:18`). Engel yok.

**Yeni yazma komutu YOK.** FU09 yeni komut, yeni uç ya da yeni yazma yolu eklemez. Aşağıdaki tablo FU09'un davranışına
dokunduğu mevcut yazma komutlarıdır (§10.1 geçiş kuralı: dokunulan iş mevcut komutları da kapsar).

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| `StartVisitExecutionCommand` (mevcut; uzak muafiyet ve yeni ret) | Create | VisitExecution | b | değişmez (zaten bildirir, `VisitExecutionModels.cs:174-191`); ret kayıt yazmaz | — |
| `CaptureVisitExecutionCommand`, `FinishVisitExecutionCommand` (mevcut; tür değişimi reddi — K-FU09-8) | bugünkü | VisitExecution | b | değişmez (zaten bildirirler, `VisitExecutionModels.cs:203-215`); ret kayıt yazmaz | — |
| `SaveVisitReportV2DraftCommand`, `AmendVisitReportV2Command` (mevcut; ziyaret türü reddi — K-FU09-9) | Update | VisitReport | b | değişmez (zaten bildirirler, `VisitReportV2Handlers.cs:64-70`, `:80-85`); düzeltmede tür değişikliği rapor içi geçmişte (`Amendments`); ret kayıt yazmaz | — |
| `SubmitVisitReportV2Command` (mevcut; ziyaret türü reddi — K-FU09-9) | Lifecycle | VisitReport | b | değişmez (zaten bildirir, `VisitReportV2Handlers.cs:72-78`); ret kayıt yazmaz | — |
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
`AuditTrailStandardTests.cs:68` CRM `Debt` = uygulama günündeki değer − 3; `Exceptions: 0` aynen; yeni iz ve
istisna satırı yok. Birleşme sırası §18.

## Mobil notu (mobil ekip — Cihan)

> CRM'den mobil ekibe; FU09 main'e girdiğinde geçerli olur. O güne kadar bugünkü davranış sürer.

1. **Uzaktan ziyaret (A20-9, §5-5).** Planlı ziyaretin türü `remote-visit`, `phone` ya da `digital-detailing` ise
   `kind=remote` ile başlatın: konum ve başlangıç fotoğrafı istenmez; konum gönderirseniz kaydedilir, bayrak ya da 409
   üretmez. Yanıtta `location.status = "remote"` gelir — bu yeni kapalı değeri tanıyın. Sahada (`field-visit`) planlanmış
   ziyaret `kind=remote` ile başlatılırsa `409 visit_remote_not_allowed`. Etkinlik (`event`) ve türü boş ziyaret dahil
   öteki her tür için de aynı 409. **Plansız ziyaret** (`unplanned: true` ile yaratılan, `source=unplanned`) aynı kurala
   tabidir: uzaktan başlatılacaksa yaratırken `visitType` olarak `remote-visit`, `phone` ya da `digital-detailing` gönderin;
   türsüz plansız kayıt `kind=remote` ile 409 alır. Cihaz beyanını uzak ziyarette de göndermeye devam edin (kayıt edilir, ret
   sebebi değil). QR ön kontrolü (`qr-check`) başlangıçla aynı cevabı verir.
2. **Sözleşme ucu ve eski sürümler.** `GET api/crm/visit-execution/contract` yanıtı `locationStatuses` listesini (6 değer),
   uzaktan başlatılabilen türleri `remoteAllowedVisitTypes` (bugün `remote-visit`, `phone`, `digital-detailing`; K-FU09-7)
   ve `errorCodes`'ta yeni kodları taşır; sabit gömmeyin, buradan okuyun. "Uzaktan" seçeneğini yalnız planın türü bu listede
   ise gösterin; alan gelmiyorsa (FU09 öncesi sunucu) seçeneği bugünkü gibi gösterin. `location.status = "remote"` saklanır: uzaktan
   başlatılmış yürütmeyi okuyan her istemci (`start`, `capture`, `finish`, `signature`, `by-plan`) bu değeri görür — yöneticinin ya da başka bir
   cihazın eski sürümü dahil. Kapalı kümeyi uygulamaya gömmüş eski sürüm bilinmeyen değerde çökebilir ya da yanlış durum
   gösterebilir; CRM'de istemci sürümü kapısı YOK (`appVersion` yalnız cihaz kanıtı olarak kaydedilir —
   `VisitExecutionController.cs:63`, `:94-101`), sunucu eski sürüme farklı değer döndürmez. Bu yüzden: (a) bilinmeyen
   `location.status` değerini hata değil "konum durumu yok" olarak gösterin; (b) `remote`'u tanıyan sürüm **asgari mobil
   sürüm** olarak FU09'un CRM dağıtımından ÖNCE yayımlanır ve zorunlu güncelleme olarak işaretlenir; sürüm numarasını siz
   belirleyip CRM'e bildirin (sürüm notuna yazılır). Aynı sürüm madde 10 ve 11'deki tür davranışını da taşır.
3. **Geçmiş günün onayı (§5-12).** Planlanan günü bugünden (UTC; MOD-0155-FU11 ile temsilcinin bölgesinin günü) önce olan ziyaret onaylanırsa
   `409 visit_confirm_past_day`. İptal kuralıyla aynı (`visit_cancel_past_day`).
4. **Planlı ziyaret listesi (A05-2.6).** `GET api/crm/planned-visits` satırları artık `workStatus` ve `reportDeadline`
   taşır (ayrıntıdakiyle aynı anlam). Ayrıntıyı yalnız bunlar için çağırmanız gerekmez. Liste sayfasızdır: her zaman
   `plannedDateFrom` / `plannedDateTo` ile isteyin (süzgeçsiz istek erişilen bütün planları döner).
5. **Rapor listesi (P-4).** `GET api/crm/visit-report?from=yyyy-MM-dd&to=yyyy-MM-dd&page=1&pageSize=25`. Hepsi isteğe
   bağlı; hiçbiri yoksa bugünkü tam liste. Tarih `executedAt`'in UTC günüdür (MOD-0155-FU11 ile temsilcinin bölgesinin günü), iki uç dahil. `pageSize` 1–100; aralık
   dışı `400 visit_report_list_query_invalid` (kırpılmaz). Sayfalı istekte sıra `executedAt` azalan; `totalCount` toplam
   sayıdır.
6. **Rakip kullanımı (P-3).** `competitorIds` göndermezseniz seçili dönemde (`months`, varsayılan 3) raporlarda görülen
   rakipler gelir (en çok 100). Her satırda `name` ve `company` vardır; MDM okunamazsa ya da satır 50'yi aşarsa bu ikisi
   `null` olabilir ve gövdede `namesResolved: false` gelir — o zaman kimliği gösterin. Sayılar 1–4 ise `"<5"` (aynen).
7. **Rapor kodları (§5-9).** `feedback.outcomeCode` (`crm-visit-feedback-outcome`) ve `samples[].itemType` (`crm-visit-sample-item-type`)
   için set yayımlanınca (Faz F) bilinmeyen kod
   `400 visit_report_outcome_code_unknown` / `visit_report_sample_item_type_unknown`; set okunamazsa
   `503 reference_data_unavailable` (yeniden deneyin). Yayımdan önce bugünkü serbest metin geçerli. Dağıtım geçişinde
   (Platform'dan önce CRM çıkarsa) bu 503 birkaç dakika görülebilir ve CRM yeniden başlatılmadan kendiliğinden geçer
   (Platform dağıtımından sonra en çok 5 dk); 503'te hiçbir şey yazılmaz, aynı isteği yeniden gönderin. **Sizden istenen:**
   iki uygulamanın bu alanlara bugün gönderdiği değerlerin listesi (mobil cevaplar soru 9).
8. **Bildirim ayarı.** `GET api/crm/visit-notifications/settings`'i çağırmayın (W5 notu AÇIK-1); çağrılırsa
   `.settings.manage` olmayana adresler `***@alan.com` gelir.
9. **Hata dizisi.** Kodu konumundan değil biçiminden tanıyın (`^[a-z0-9_]+$`); bu uçlarda sıra `[mesaj, kod]`.
   Tanımadığınız yeni kodu genel hata olarak gösterin.
10. **Ziyaret başladıktan sonra tür değişimi (sahip kararları, 2026-12-25 ve 2026-12-26).** **Sizden istenen (yanıt CRM
   dağıtımının önkoşuludur):** iki uygulama `capture` (`PUT …/visit-execution/{id}/capture`) ve `finish` gövdesinde `kind`
   gönderiyor mu; gönderiyorsa sabit bir değer mi (ör. her zaman `in_person`), yoksa kayıttaki tür mü; temsilci başladıktan
   sonra türü değiştirebiliyor mu? FU09 ile `kind` göndermemek ya da kayıttakini göndermek her zaman geçerlidir. Planın türü
   `remoteAllowedVisitTypes`'ta değilken `remote`'a geçiş `409 visit_remote_not_allowed`; **uzaktan başlatılmış** ziyareti
   (`location.status = "remote"`) `in_person` yapmak `409 visit_kind_change_not_allowed` alır ve o istekteki süre, işaret ve
   notlar yazılmaz. Yüz yüze başlayıp `remote`'a alınan ziyaret `in_person`'a dönebilir. Sabit `in_person` gönderen sürüm
   uzaktan başlayan ziyareti bitiremez ve raporlayamaz: öyleyse kayıttaki türü gönderen ya da `kind` göndermeyen sürüm,
   madde 2'deki asgari sürümün parçasıdır. 409 alınca türü kayıttakine çevirip aynı isteği yeniden gönderin.
11. **Raporda ziyaret türü (sahip kararı, 2026-12-26).** `general.visitKindCode` gerçek ziyaretle aynı olmak zorundadır: yürütme
   kaydı varsa kayıttaki `kind`; yoksa `in_person` her zaman, `remote` yalnız planın türü `remoteAllowedVisitTypes`'ta ise.
   Taslak (`PUT …/v2/draft`), gönderme (`POST …/v2/submit`) ve düzeltme (`POST …/{id}/amend`) uymayan türde
   `409 visit_report_visit_kind_mismatch` döner, hiçbir şey yazılmaz. Kuralı kendiniz hesaplamayın: ön doldurma yanıtındaki yeni
   `allowedVisitKinds` listesini okuyun; tek değer varsa alanı kilitleyin ve o değeri gönderin. Cihazda bekleyen eski
   taslağı göndermeden önce ön doldurmayı yeniden okuyun. Daha önce yanlış türle gönderilmiş rapor okunmaya devam eder;
   düzeltirken `allowedVisitKinds`'taki türü gönderin. **Sizden istenen (yanıt CRM dağıtımının önkoşuludur):** raporda
   `visitKindCode` bugün nereden geliyor — ön doldurmadan mı, temsilcinin seçiminden mi, sabit mi? Gerekirse bu davranış da
   asgari sürüme girer.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Başlangıç kuralları — uzak muafiyet, `field-visit` + `remote` 409, `location.status = remote`, sözleşme eki, kiracı ve yetki sabitleme, plansız + türsüz uzak başlangıç, `capture` / `finish` tür değişimi ve Web sunum sayfası (K-FU09-8, K-FU09-10) (AC-1…AC-10, AC-36 iki sunum JS'i, AC-37 yürütme kodları, AC-41, AC-45, AC-46, AC-47; S-1…S-12, S-39, S-40 yürütme parçası, S-47, S-51…S-56) — çekirdek. Dağıtım önkoşulu (§18): `remote`'u tanıyan ve `capture` / `finish`'te kayıttaki türü gönderen (ya da `kind` göndermeyen) asgari mobil sürüm yayımda, madde 10 yanıtlı; Web CRM'den önce ya da birlikte | Başlangıç kuralları, Uzak başlangıç ve konum kaydı, Mobil sözleşme değişiklikleri — kapalı tablo, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events (Denetlenen Olaylar), Mobil notu (mobil ekip — Cihan) | CT-E2 + mobil ekip teyidi (E4: mobil uygulamadan bir uzak, bir saha başlangıcı) | plan kimliği yok | plan satırı yok |
| DL-2 | Planlı ziyaret — DL-1'den bağımsız; günü geçen onay 409, onayın merkezi denetimi ve defter satırı, liste satırına `workStatus` / `reportDeadline`, 500 kimlikli toplu okuma, mobil şekil testi (AC-11…AC-17, AC-37 çalışma alanı kodu, AC-42, AC-43; S-13…S-19, S-40 parçası, S-41, S-48, S-49) | Planlı ziyaret, Planlı ziyaret liste satırı, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events (Denetlenen Olaylar) | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Rapor — DL-1'den bağımsız; P-4 tarih / sayfa, P-3 "hepsi" kipi + ad / firma, §5-9 kod doğrulaması ve yayım okuyucusu, gönderme / düzeltme denetimi, süreli "tüketilemez" işareti ve dağıtım sırası, doğrulayıcı yeri (AC-18…AC-32, AC-37 üç rapor kodu, AC-38, AC-39, AC-40, AC-44; S-20…S-35, S-40 parçası, S-41…S-46, S-50); Platform set listesine iki kod (K-FU09-3); Platform → CRM sırası (K-FU09-5) | Rapor listesi ve rakip kullanımı, Rapor kod doğrulaması, Rapor listesi ve rakip kullanımı kuralları, Rapor kodları (§5-9), Dependencies, Runtime Constraints, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events (Denetlenen Olaylar) | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Bildirim ayarı maskesi — DL-1'den bağımsız (AC-33…AC-35; S-36…S-38) | Bildirim ayarı maskesi, Posta adresi maskesi, Authorization Convention, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-5 | Raporda ziyaret türü — DL-1'e bağlı (tür kümesi) ve WP-VW-W4-FIX-f'ten sonra; taslak, gönderme ve düzeltmede tür = yürütme kaydı, ön doldurmada `allowedVisitKinds`, hekim ve eczane rapor sayfalarında kilitli tür (K-FU09-9) (AC-36 dört rapor JS'i, AC-37 `visit_report_visit_kind_mismatch`, AC-48…AC-51; S-39, S-40 parçası, S-57…S-60). Dağıtım önkoşulu (§18): Mobil notu madde 11 yanıtlı ve gerekiyorsa asgari sürüm yayımda; Web CRM'den önce ya da birlikte | Rapor v2 ziyaret türü, Raporda ziyaret türü kuralları, Mobil sözleşme değişiklikleri — kapalı tablo, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events (Denetlenen Olaylar), Mobil notu (mobil ekip — Cihan) | CT-E2 + CT-E4 (telefonla yapılmış bir ziyaretin hekim ve eczane raporu) | plan kimliği yok | plan satırı yok |

## Handoff

- **Sıradaki adım:** 2026-12-26 incelemesinin (6851772c, KOŞULLU) F-26…F-33'ünün bu
  sürümde kapandığının denetimi (CT-APR-02 tur 7, yazandan ayrı oturum) → CT-APR-01 onay satırı → `ready-for-dev` sahip kararı.
- **MDM sahibine (bilgi):** 50'den fazla rakip kimliği için toplu kart okuması ihtiyacı (§18); FU09 MDM'ye dokunmaz.
- **Mobil ekibe:** "Mobil notu" bölümü; §4.6 kapalı tablo. §5-9 değer listesi isteği; `remote`'u tanıyan asgari mobil
  sürüm numarası (madde 2); `capture` / `finish`'te `kind` sorusu (madde 10) ve raporda `visitKindCode` sorusu (madde 11) —
  son ikisinin yanıtı CRM dağıtımının önkoşulu (F-29).
- **Dağıtımı yapana:** sürüm notunun üç maddesi §8 — Platform → CRM (K-FU09-5); CRM'den önce mobil yanıtlar ve asgari mobil sürüm (tur 5 F-16,
  F-29); Web, CRM'den önce ya da birlikte (F-28).
- **Birleşme sırası:** FU08 kodu → MOD-0162-FU06 kodu → FU09 → FU10 (K-FC-16, K-FU10-7; §5, §18); MOD-0168-FU01 ve MOD-0149-FU01 serbest; FU11 ile OD-12 A.
  WP-VW-W4-FIX-f → DL-5; FIX-g ve FIX-h ile ikinci birleşen uyarlar (§5).
- Bu paket kod, commit, push ya da dağıtım izni değildir.
