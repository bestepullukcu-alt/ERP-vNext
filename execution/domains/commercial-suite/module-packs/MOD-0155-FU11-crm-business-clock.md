---
id: MOD-0155-FU11
name: CRM Business Clock (Tenant and Country Time Zone)
parent: MOD-0155
parent_name: Field Sales / Visit Planning
siblings: MOD-0155-FU01 (Planned Visit) · MOD-0155-FU02 (Visit Report) · MOD-0155-FU09 (Visit Mobile Contract Alignment) · MOD-0155-FU10 (Rep Visit Provenance Gate) · MOD-0155-FU03 / FU04 / FU05 / FU06 / FU06B / FU07 / FU08
domain: commercial-suite
service: Diten.CrmService
frontend: frontend/Diten.Web (yalnız "bugün"ün kaynağı: Ziyaret Çalışma Alanı ve Ziyaret Planlama ayrıntısının JS'i; OD-7b ile kanıt istisnası ve planlı ziyaret oluşturma formları — §11; yeni ekran, yeni metin yok)
shell: tenant
golden_reference: none (yeni ya da değişen liste ekranı yok; dokunulan sayfalar takvim / ayrıntı sayfasıdır, Golden DataTable yüzeyi değil — `verify_datatable_page` gerekmez, §11.3)
data_mode: n/a (liste ekranı yok)
entity_base: n/a (yeni entity yok, şema değişmez — OD-3 A kararı, 2026-12-15; dokunulan kayıtlar mevcut EntityBase türleri)
status: ready-for-dev
runtime_code_allowed: false
risk: "HIGH — OD-2 A kararıyla (2026-12-15) Platform'a kiracı kapsamlı yeni bir salt-okur uç gelir (XMC-001 Platform sahibi izni; yer ve kapı OD-2b, 2026-12-16 — Gateway değişmez); ayrıca (1) ziyaret yaşam döngüsünün iş günü anlamı değişir: her ülkede rapor kilidi yerel gece yarısına çekilir, yani bugünkünden ülkenin UTC farkı kadar erken düşer (TR ve BY 3, AZ ve GE 4, UZ, TM ve KZ 5, UA 2/3, ES ve PL 1/2 saat — §19), açık pencereler kısalır (OD-6 A ve OD-6b, kabul edildi); (2) okumalar Platform ve MDM'ye çağıranın token'ıyla çağrı ekler (gecikme, OD-8 A: eşik +300 ms); (3) arka plan işi token taşımaz, tarama UTC'de kalır (OD-3 A). Şema değişmez (OD-3 B reddedildi)."
owner: module-pack-author
branch: feature/crm/mod-0155-fu11-crm-business-clock
started: 2026-12-15
target: TBD (OD-1…OD-12 karara bağlandı 2026-12-15 · OD-2b, OD-6b ve OD-9 değişikliği 2026-12-16 · OD-7b 2026-12-25 · OD-13 2026-12-26 · ready-for-dev sahip kararı 2026-12-28 · sırada bu sürümün CT-APR-02 incelemesi + CT-APR-01 onay satırı + E-0 sayılarının raporu + sahibin kod izni; dağıtımdan önce E-0 kapısı (§18); dağıtım DL-1…DL-4 birlikte (DL-5 bağımsız), 00:00 – (24 − E-0 (e)'de ölçülen en büyük fark) UTC; tablo değerleriyle 00:00–19:00 — OD-6b, tur 3 F-17)
form_field_count: 0
decision_ids: [K-FC-4, OD-1, OD-2, OD-3, OD-4, OD-5, OD-6, OD-7, OD-8, OD-9, OD-10, OD-11, OD-12, OD-2b, OD-6b, OD-7b, OD-13]
decision_record: docs/records/decisions/2026-12/mod0155-fu11-owner-decisions-01.md (OD-1…OD-12 KARAR 2026-12-15; K-FC-4 öne alındı; OD-2b, OD-6b ve OD-9 değişikliği 2026-12-16; OD-7b 2026-12-25; OD-13 2026-12-26)
predecessor: MOD-0155-FU01 (PlannedVisit, iptal kuralı) · MOD-0155-FU02 (rapor, 48 saat kuralı, VisitWorkStatus) · WP-E2E-FIX-1 (UTC "bugün") · WP-VW-W1/W2/W3/W3E/W3L/W4/W5 (çalışma durumu, çalışma alanı, yürütme, QR, kanıt istisnası, rapor v2, bildirim) · WP-VP-3A/4A (plan haftası durumu)
consumers: mobil uygulamalar (Android, iOS — Cihan'ın ekibi) · Web Ziyaret Çalışma Alanı ve Ziyaret Planlama · CRM arka plan bildirim işi
dependencies:
  - MOD-0155 (parent — saha ziyaret kayıt sistemi)
  - Platform organizasyon koltuğu (mevcut `GET api/platform/organization/seats/{userId}` ve `POST …/seats/lookup`; mevcut `IOrganizationSeatReader`) — salt okuma
  - MDM tüzel kişilik ülkesi (mevcut `GET api/legal-entities/{id}`; mevcut `ILegalEntityCountryReader`) — salt okuma
  - Platform kiracı saat dilimi (`Tenant.Settings.Timezone` / `Tenant.DefaultTimezone`) — bugün kiracı kullanıcısının okuyabileceği uç yok; OD-2 A kararı: Platform'a tek salt-okur uç `GET api/platform/tenant-security/time-zone` (Platform sahibinin XMC-001 izni verildi 2026-12-15; yer ve kapı OD-2b, 2026-12-16; Gateway değişmez)
  - MOD-0151 bölge ataması ve düğüm ülkesi (`TerritoryNode.CountryCode`) — kullanılmaz (OD-1 A kararı; bölge düğümü halkası OD-1 B ile reddedildi)
---

# MOD-0155-FU11 — CRM iş saati (kiracı ve ülke saat dilimi)

> **`ready-for-dev` — onay satırı bekler; tek başına kod izni vermez.** Sıra: bu sürümün CT-APR-02 incelemesi → aynı SHA'ya
> CT-APR-01 onay satırı → sahibin ayrı kod izni → kod. `runtime_code_allowed: false` bunu söyler; onaydan sonra künye değişmez.
> E-0 sayıları kod izninden önce sahibe raporlanır (§17.3). Açık sorular
> OD-1…OD-12 karara bağlandı (2026-12-15, CT önerileri aynen); Platform XMC-001 izni verildi; 2026-12-16'da OD-2b (uç
> yeri ve kapısı) ve OD-6b (yerel gece yarısı bütün ülkeler için) karara bağlandı, OD-9 değişti (GMG kiracı saat dilimi
> değiştirilmez). Tur 1 bağımsız incelemesinin (300b7b55, UYGUN DEĞİL) 16 bulgusu tur 2'de işlendi; tur 2 incelemesinin (38084c43, KOŞULLU) 8 bulgusu tur 3'te işlendi (§19). Tur 3 incelemesinin (d1f65cb7, KOŞULLU; 0 engel, 0 orta) 5 düşük bulgusu tur 4'te işlendi (§19). Tur 4 incelemesinin (c04b7c2a, KOŞULLU; 0 engel, 2 orta, 6 düşük) F-25…F-32'si tur 5'te işlendi (2026-12-25, §19); OD-7b **sahip kararı, 2026-12-25** (A). OD-13 (durağın koordinatı) **sahip kararı, 2026-12-26**; tur 6'da işlendi. Tur 5 incelemesinin (f4c3aac4, KOŞULLU; 0 engel, 1 orta, 7 düşük) F-33…F-40'ı tur 7'de işlendi (2026-12-26, §19; yeni sahip kararı yok). 2026-12-28: künye `ready-for-dev` oldu (sahip kararı, Beste: «geçir»); önceki sürüm d112eef8 UYGUN'du, iki düşük bulgusu (F-57, F-58) işlendi (§19 Tur 12).
>
> **Ne getirir (beş dilim):** CRM'in "bugün" sorusunu tek bir soyutlamaya (`ICrmBusinessClock`) bağlar. Ziyaret
> planlama, çalışma alanı, rapor, yürütme, QR, kanıt istisnası ve hedef durumu "bugün"ü UTC'den değil temsilcinin
> saat diliminden alır; rapor teslim süresi yerel gece yarısından hesaplanır; takvim okumaları eklemeli `today` ve
> `timeZone` alanı taşır; Web ve mobil "bugün"ü sunucudan okur. Beşinci, küçük dilim iki takvim okumasındaki her durağa kurumunun koordinatını ekler (OD-13).
>
> **Kaynak:** canlı bulgu (AZ saha açılışı, kiracı GMG, Bakü UTC+4): yerel 00:00–04:00 arasında sunucu bir önceki günde
> sanıyor — plan haftası durumu, ziyaret çalışma durumu (bugün / kaçırıldı / planlandı), rapor süresi, geçmiş gün
> denetimleri, yeniden planlama seçenekleri, QR denetimi, kanıt politikası ve hedefin "bu hafta" hesabı bir gün geride
> kalıyor (sahip teyidi, CT üzerinden iletildi, 2026-12-15). Önceki karar **K-FC-4** "UTC bugün"ü Faz G'ye bırakmıştı
> (`docs/records/decisions/2026-12/crm-mobile-faz-c-owner-decisions-01.md:35`); sahip 2026-12-15'te bu konuyu öne aldı
> ve bu paketi istedi. Öne alma ve OD-1…OD-12 kararları `docs/records/decisions/2026-12/mod0155-fu11-owner-decisions-01.md`'de kayıtlıdır
> (2026-12-15; sahip: «kararlar önerilerin gibi»).
> Kod atıfları `origin/main` 2ddfd66aa'dan ölçüldü (2026-12-15); kayan satırlar tur 5'te b0b6c0e02'den yeniden ölçüldü (2026-12-25; `AuditTrailStandardTests.cs:68` 911ed3a72'den); OD-13 atıfları (§3.6) ve tur 7'nin Web atıfları (§11, §17.2) 5f2784028'den (2026-12-26). Mobil atıf yok: mobil kaynak bu depoda değil.

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0155-FU11 --name "CRM Business Clock" --parent MOD-0155` | çıkış 0, `OK  MOD-0155-FU11: proven against Blueprint/registry.` | 2ddfd66aa, 2026-12-15 (CT ve paket yazarı ayrı ayrı koşturdu) |
| Aynı komut tam adla (`--name "CRM Business Clock (Tenant and Country Time Zone)"`) | çıkış 0, aynı satır | 2ddfd66aa, 2026-12-15 |
| Önceki kullanım | `git log --all -S "MOD-0155-FU11"` boş; kimlik hiçbir dalda paket adı değil | 2ddfd66aa |
| `verify_module_id.py . --discover "crm business clock tenant time zone"` | çıkış 3 ("inceleme gerekli"); bulgular: blueprint 0 · sor 0 · registry 0 · paket 0 · **gateway 1** (`'crm' → servis port(lar)ı 5061`) · görev 0; 627 ref; rapor-sha256 `630b3987…` | 2ddfd66aa, 2026-12-15 |
| Gateway bulgusunun kararı | **Çakışma değil — üretici-tüketici ilişkisi.** Eşleşme CRM'in kendi rotalarıdır (`/api/crm/...` → CRM Service 5061); FU11 yeni CRM rotası açmaz (OD-2b ucu mevcut `/api/platform/tenant-security/{everything}` rotasından geçer, Gateway değişmez — 2026-12-16), mevcut `/api/crm/visit-workspace/{everything}`, `/api/crm/visit-report/{everything}` ve ziyaret planlama rotalarındaki yanıtlara eklemeli alan koyar (§15). Başka bir servisin "iş saati" ya da "saat dilimi" yeteneği bulunmadı | ocelot.json okuması, 2026-12-15 |
| Mükerrer | CRM'de saat dilimi yalnız bir yerde var: `CountryTimeZones` (ön sipariş belgesinin saatlerini satıcı şirketin ülkesinde basar — `PreOrderDocuments.cs:125`). Platform'da kiracı saat dilimi ve `IWorkingHoursProvider` var ama kendi içinde (Görev / Zaman Girişi); CRM onları okumuyor. Açık paket ya da görev yok | `git grep`, 2026-12-15 |

**Ev kararı.** "Bugün"ü kullanan bütün kurallar MOD-0155'in kayıt sisteminde: planlı ziyaret (FU01), rapor ve çalışma
durumu (FU02), plan haftası (WP-VP-3A/4A), çalışma alanı (W2), yürütme ve QR (W3/W3E), kanıt istisnası (W3L), rapor v2
ve hekim içgörüsü (W4), bildirim (W5). Tek bir soyutlama hepsine hizmet eder; ayrı FU, çünkü iş günü anlamı ve mobil
sözleşme değişir ve ayrı onay döngüsü ister. Saat `Application/Common/` altında yaşar ki öteki CRM modülleri (ön sipariş
MOD-0168, fiyat, bölge MOD-0151) sonradan aynı saati tüketebilsin — ama FU11 onların kodunu değiştirmez (XMC-001, OD-11).
Kardeş FU'lar (FU09, FU10) bu paketin kapsamı DEĞİLDİR; FU09 ile sıra OD-12 A kararıdır (hangisi ikinci birleşirse saati o kullanır).

## 1. Module Summary

**Amaç.** CRM bugün "bugün"ü her yerde `DateOnly.FromDateTime(<şimdi>.UtcDateTime)` ile hesaplar; kodun kendi yorumu
"CRM holds no tenant time zone" der (`VisitReportValidation.cs:98-99`, `VisitReportDeadline.cs:9`). FU11, "bugün"ü ve
rapor teslim süresini temsilcinin iş saat diliminden hesaplayan tek bir Application soyutlaması getirir, bütün iş günü
noktalarını ona taşır ve bir mimari koruma testiyle geri dönüşü engeller.

**Hedef kullanıcı.** Saha temsilcisi (mobil ve Web), ekip lideri / yönetici (başkasının takvimi, kanıt işaretleri),
CRM'in arka plan bildirim işi.

**Kapasite özeti.**

| Madde | Bugün | Bu FU sonrası | Karar |
|---|---|---|---|
| "Bugün" | UTC takvim günü | temsilcinin iş saat dilimindeki takvim günü (çözüm zinciri §3.2) | OD-1 |
| Rapor teslim süresi (`reportDeadline`, kilit) | planlanan günün UTC gece yarısı + 48 saat | planlanan günün **yerel** gece yarısı + 48 saat, UTC anı olarak (ülkenin UTC farkı kadar erken: TR 3, Bakü 4, Taşkent 5 saat; §19) | OD-6, OD-6b |
| Plan haftası durumu (`past`), geçmiş hafta açma | UTC gününe göre | yerel güne göre | OD-1 |
| Çalışma durumu (`today` / `missed` / `planned` / `expired`) | UTC | yerel | OD-1, OD-6 |
| Geçmiş gün denetimleri (iptal, oluşturma, güncelleme, plansız ziyaret, yeniden planlama seçenekleri) | UTC | yerel | OD-1 |
| QR / başlatma "kendi gününde" kuralı | UTC | yerel | OD-1 |
| Kanıt istisnası evreleri, politika okuması, kanıt işaretleri varsayılan penceresi | UTC | yerel (istisna: temsilcinin; pencere: çağıranın) | OD-4 |
| Hedef durumu (bu hafta, son ziyaret günü) | UTC | yerel | OD-1 |
| Gecikme e-postası taraması (arka plan) | UTC | UTC kalır (token yok); e-posta en çok ofset kadar geç, asla erken değil | OD-3 |
| Okuma yanıtları | "bugün" yok | eklemeli `today` (`yyyy-MM-dd`) ve `timeZone` (IANA) | OD-7 |
| Web çalışma alanı "bugün"ü | tarayıcının **UTC** günü (`visit-workspace.js:58`) | sunucunun `today`'i | OD-10 |
| Durağın koordinatı | iki takvim satırında yok; mobil kurum kayıtlarını tek tek okuyor | satırda eklemeli `latitude` / `longitude` (§3.6) | OD-13 |
| UTC kiracı / UTC'ye düşen temsilci | — | bugünküyle bayt bayt aynı (gerileme yok) | — |

**Yeni kullanıcı metni yok** (OD-7 A: ekranda saat dilimi etiketi yok — §11.4).

**Durak koordinatı neden burada (OD-13).** Saat konusu değildir; FU11 aynı iki takvim ucunun yanıtına, handler'ına ve mobil notuna
zaten dokunduğu için, aynı dosyalarda ikinci bir paket açmamak üzere küçük ve bağımsız bir dilim (DL-5) olarak eklendi.

## 2. Ownership and Boundaries

**Kapsam içi (MOD-0155 özellik klasörleri).** `Features/` altında `VisitPlanning`, `VisitWorkspace`, `VisitReport`,
`VisitExecution`, `VisitEvidence`, `VisitEvidenceFlags`, `VisitNotifications`, `PlannedVisit`, `DoctorInsights` ve
`VisitQr` (bugün iş günü noktası yok; koruma kapsamında). Tam envanter §4.1.

**Kapsam dışı — iş günü ama başka modül (XMC-001, OD-11; §4.2):** ön sipariş "bugün"ü (`PreOrderContext.cs:94-95`,
MOD-0168; mobil notunda AÇIK-6 — `MOBILE-NOTE-W6-pre-order.md:480`), fiyat listesinin "bugün"ü (`PricingCommon.cs:26`),
bölge hazırlığı (`TerritoryReadinessHandlers.cs:402`, MOD-0151), bilgi ve iddia içeriği (`ConceptChainTemplateOutputs.cs:154`,
`ClaimV2Support.cs:315`, MOD-0162). FU11'in saati onların takip işlerinde tüketilir; FU11 bu dosyalara dokunmaz.

**Kapsam dışı (genel):** Platform kodu — tek istisna OD-2 A kararının salt-okur kiracı saat dilimi ucu (Platform
sahibinin XMC-001 izniyle, verildi 2026-12-15; yer ve kapı OD-2b); MDM kodu; Gateway kodu ve `ocelot.json` (hiçbiri
değişmez; OD-2b ucu mevcut tenant-security rotasından geçer, §15); çalışma takvimi
(MOD-0362 — saat dilimi alanı yok, gün türünü verir, FU11 onu değiştirmez); zaman damgaları (`CreatedAt`, `ExecutedAt`,
`StartedAt`, bildirim kuyruğu tıkları) — bunlar UTC anıdır ve UTC kalır (§4.1 C sınıfı); `.antigravity/**`,
`_Layout.cshtml`, Archive, başka domain'ler.

**Durak koordinatı (OD-13):** yalnız okuma. Kurum kaydı ve koordinatı MOD-0149'dadır; FU11 onu yazmaz, düzeltmez, tahmin etmez.

**SoR sınırı.** Kiracı saat dilimi Platform'dadır (`Tenant.cs:42`, `:131`); koltuk Platform'da; tüzel kişilik ülkesi
MDM'de; ülke → saat dilimi tablosu CRM'de (`CountryTimeZones.cs:14-30`, FU-MDM-LE-TIMEZONE gelene kadar). FU11 hiçbirini
yazmaz; yalnız okur. CRM'de saklanan hiçbir tarih değişmez (göç yok): `PlannedDate` zaten bir takvim günüdür
(`yyyy-MM-dd`), yalnız "bugün" ve "teslim anı" hesabı değişir.

## 3. Owned Objects

### 3.1 İş saati soyutlaması (ICrmBusinessClock)

Yeni dosya `services/Diten.CrmService/src/Diten.CrmService.Application/Common/CrmBusinessClock.cs` (Application katmanı;
`CountryTimeZones` ve `ExternalRecipientLanguage` yanında):

- `sealed record BusinessZone(TimeZoneInfo Zone, string IanaId, string Source)` — `Source` ∈ `country` | `tenant` |
  `utc` (OD-1 A; bölge düğümü halkası yok). `IanaId` her zaman IANA biçimidir. Kural (tur 2 F-14): kimlik önce
  olduğu gibi çözülür (`TimeZoneInfo.TryFindSystemTimeZoneById`; .NET 8 iki biçimi de çözer); çözülemezse bir sonraki halka.
  Çözülen bölgenin IANA adı `zone.HasIanaId ? zone.Id : TimeZoneInfo.TryConvertWindowsIdToIanaId(zone.Id, out iana)` ile
  alınır; IANA adı bulunamazsa bir sonraki halka. Zaten IANA olan kimlik (`Asia/Baku`) çevrilmeye çalışılmaz; UTC için `"UTC"`
  (`CountryTimeZones.Utc` ile aynı).
- `interface ICrmBusinessClock` (CT adları `ZoneFor` / `TodayFor`; CRM'de asenkron yöntemler `Async` son eki taşır):
  - `Task<BusinessZone> ZoneForAsync(Guid tenantId, string? resourceId, CancellationToken ct)` — `resourceId` boşsa
    çağıranın (`ICallerScope.CallerResourceId`, `ICallerScope.cs:14`) bölgesi; doluysa o kaynağın (temsilcinin).
  - `Task<DateOnly> TodayForAsync(Guid tenantId, string? resourceId, CancellationToken ct)` — `LocalDateOf(now, zone)`.
  - `Task<IReadOnlyDictionary<string, BusinessZone>> ZonesForAsync(Guid tenantId, IReadOnlyCollection<string>
    resourceIds, CancellationToken ct)` — çok temsilcili okumalar için; koltuklar `IOrganizationSeatReader.LookupAsync`
    ile 100'erli okunur (`VisitEvidenceLayers.cs:76-82`), tek tek değil.
  - `DateTimeOffset Now` — enjekte `TimeProvider`'ın anı (bugünkü `_clock.GetUtcNow()`).
  - statik ve saf: `DateOnly LocalDateOf(DateTimeOffset instant, BusinessZone zone)`,
    `DateTimeOffset StartOfDay(DateOnly day, BusinessZone zone)` (yerel gece yarısının UTC anı; tur 5 F-27),
    `ReportDeadline DeadlineFor(DateOnly plannedDate, BusinessZone zone, int hours)` (§3.3; `StartOfDay`'i kullanır).
- `sealed class CrmBusinessClock : ICrmBusinessClock` — istek kapsamlı (`AddScoped`); istekler arası önbellek YOK (OD-8).
  İstek içinde üç düzey saklar (tur 2 F-7): (tenantId, resourceId) → bölge; (tenantId, legalEntityId) → MDM ülkesi
  (tüzel kişilik başına bir MDM çağrısı, temsilci başına değil); tenantId → kiracı saat dilimi (istek başına en çok bir
  Platform çağrısı). MDM okuyucusu değişmez (§6). **Zaman aşımı yakalanır (tur 3 F-7):** okuyucu kendi belirteci düşünce
  `OperationCanceledException`'ı yeniden fırlatır (`PreOrderClients.cs:168`); saat her MDM okumasını
  `CancellationTokenSource.CreateLinkedTokenSource(çağıranınki)` + `CancelAfter(okuma bütçesi)` ile çağırır ve
  `catch (OperationCanceledException) when (!çağıranınBelirteci.IsCancellationRequested)` ile halkayı "sorulamadı" sayar
  (OD-5). Çağıran isteği iptal ettiyse istisna yayılır, "sorulamadı" sayılmaz (istek zaten bitmiştir).
  **Bütçeler (tur 4 F-21):**
  - **MDM:** her okumanın bütçesi = min(3 sn, istek MDM bütçesinin kalanı); istek MDM bütçesi toplam 5 sn. Tüzel kişilik
    okumaları sırayla yapılır; kalan bütçe 0 olunca okunmamış tüzel kişilikler sorulmadan "sorulamadı" sayılır ve o
    temsilciler 2. halkaya düşer. Zaman aşımına düşen okuma, kendisine verilen bütçenin tamamını tüketmiş sayılır (ölçülen
    süre değil); böylece 3 tüzel kişilikte verilen bütçeler tam olarak 3 + 2 + 0'dır ve üçüncüsü sorulmaz (tur 5 F-30).
  - **Koltuk:** saat koltuk okuyucusuna **ek bütçe sarmaz**, yalnız çağıranın belirtecini verir. Okuyucu her HTTP çağrısına
    (tek temsilci `GetAsync` ya da 100'lük `LookupAsync` partisi) kendi 3 sn bütçesini, tekrar dahil, verir ve kendi zaman
    aşımında fırlatmaz, o partinin kimliklerini boş döner (`PlatformOrganizationSeatReader.cs:27`, `:74-78`, `:100-135`).
    Saat bütün kimliklerle `LookupAsync`'i **bir kez** çağırır; boş dönen temsilci "sorulamadı" sayılır. Dış bir bütçe
    sarılsaydı tamamlanmış partilerin sonucu da kaybolurdu.
  - **Kiracı saat dilimi:** yeni Platform istemcisi (§6) koltuk okuyucusunun profiliyle yazılır: kendi 3 sn bütçesi, tek
    tekrar, kendi zaman aşımında fırlatmaz. Saat ona da ek bütçe sarmaz.
  - Koltuk ve kiracı istemcisinden yine de bir istisna gelirse (çağıran iptali dışında) aynı `catch … when` süzgeci
    halkayı "sorulamadı" sayar.
  - **Saat kaynağı:** bütçeler gerçek zamanla ölçülür (`CancelAfter`); iş anı (`Now`) enjekte `TimeProvider`'dandır. Bütçe
    süreleri iç `CrmBusinessClockBudgets` kaydıyla yapıcıdan verilir (varsayılan MDM okuması 3 sn, istek MDM toplamı 5 sn);
    MDM testleri milisaniyelik bütçe ve iptal edilene kadar bekleyen sahte okuyucu kullanır ve süreyi değil **sorulan tüzel
    kişilik sayısını** ve verilen bütçeyi ölçer (`CancelAfter` bütçe dolunca ya da biraz sonra düşer). Koltuk okuyucusunun
    3 sn'si özel sabittir (`PlatformOrganizationSeatReader.cs:27`), bu kayıt onu kapsamaz (tur 5 F-30; §17).
- `CountryTimeZones`'a eklemeli `TryForCountry(string? countryCode, out TimeZoneInfo zone, out string ianaId)` — tablo
  dışındaki ülke ya da yüklenemeyen bölge `false` döner (bugünkü `ForCountry` aynen kalır; ön sipariş belgesi onu
  kullanır, `PreOrderDocuments.cs:125`). Ayrım şart: bugün tablo dışı ülke sessizce UTC'ye döner
  (`CountryTimeZones.cs:41-47`), oysa zincir o durumda bir sonraki halkaya geçmelidir.
- `UtcCalendarDay.Of(DateTimeOffset value)` (aynı dosya, statik) — **saklı** takvim gününün (UTC gece yarısı kodlanmış
  dönem sınırı) UTC günü. "Bugün" için kullanılamaz; koruma testi (§3.5) bunu ölçer.
- `UtcCalendarDay.FromInput(string? text)` (aynı dosya, statik; tur 3 F-3) — girdi metninin günü: salt `yyyy-MM-dd` aynen,
  ofsetli girdi UTC günü, ayrıştırılamazsa `null`. `PlannedVisitValidation.cs:37-44` ve `VisitReportValidation.cs:35-42`'deki
  `DateTimeOffset.TryParse … out var dto ? DateOnly.FromDateTime(dto.UtcDateTime)` bloğu bu tek çağrıya taşınır (davranış aynı).
- DI: `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/DependencyInjection.cs`'te
  `IExternalRecipientLanguageResolver` kaydının yanına (`:141`) `AddScoped<ICrmBusinessClock, CrmBusinessClock>()`
  (saat `IOrganizationSeatReader` ve `ILegalEntityCountryReader`'ı alır; ikisinin kaydı aynı dosyada, `:140`, `:179`).

### 3.2 Saat dilimi çözüm zinciri

**Karar (OD-1 A, 2026-12-15)** — ilk cevap veren halka kazanır; her halka "bilinmiyor" ya da "sorulamadı" ise bir
sonrakine geçilir:

| # | Halka | Nasıl | Kaynak / emsal |
|---|---|---|---|
| 1 | Temsilcinin ülkesi | birincil koltuk → tüzel kişilik (`IOrganizationSeatReader.GetAsync`) → MDM ülkesi (`ILegalEntityCountryReader.CountryOfAsync`) → `CountryTimeZones.TryForCountry` | W5 dış alıcı dili yolu birebir (`ExternalRecipientLanguage.cs:74-96`); MDM okuyucu `PreOrderClients.cs:290-301`; ön sipariş aynı ülkeyi yazar (`PreOrderCommandHandlers.cs:219`) |
| 2 | Kiracı saat dilimi | Platform `Tenant.Settings.Timezone`, yoksa `Tenant.DefaultTimezone` (Platform'un kendi sırası: `WorkingHoursProvider.cs:346-359`) | bugün CRM'in okuyabileceği uç yok; **OD-2 A kararı:** Platform'a tek salt-okur uç (Platform sahibinin XMC-001 izni verildi 2026-12-15, §18) |
| 3 | UTC | — | bugünkü davranış |

**Reddedilen alternatif (OD-1 B — paket yazarının önerisiydi; sahip 2026-12-15'te A'yı seçti):** 1. halkadan önce temsilcinin güncel bölge atamasının düğüm ülkesi
(`TerritoryNode.CountryCode`, `TerritoryNode.cs:24`; atama `RepTerritoryCoverage.CurrentAssignmentsAsync`,
`RepTerritoryCoverage.cs:16`). CRM içidir, token istemez, arka plan işinde (OD-3) ve başkasının takviminde (OD-4) de
cevap verir. Risk: bir temsilcinin birden çok ülkede ataması olabilir (sıra kuralı gerekir) ve düğümlerin
`CountryCode` doluluğu ölçülmedi (E-0).

**Hata davranışı (OD-5 A, karar 2026-12-15).** Platform ya da MDM sorulamazsa (zaman aşımı, 5xx, 403, ayrıştırılamayan
gövde — okuyucular bunu zaten "yok" diye döner, `PlatformOrganizationSeatReader.cs:18-21`) zincir bir sonraki halkaya
geçer; okuma ve yazma uçları bu yüzden hiçbir zaman 5xx dönmez, ekranda hata gösterilmez. Geri düşüş `crm.business_clock.fallback` uyarısıyla günlüğe
yazılır (kiracı, kaynak kimliği, düşülen halka; kişisel veri yok).

**Başkasının takvimi (OD-4 A, karar 2026-12-15).** Ziyaret başına kurallar (çalışma durumu, teslim süresi, geçmiş gün)
ziyaretin **kaynağının** (temsilcinin) bölgesini kullanır; liste penceresi varsayılanları (kanıt işaretlerinin `to`'su)
**çağıranın** bölgesini kullanır. Başka bir kullanıcının koltuğunu okumak Platform'da `platform.organization-seats.read`
ister (`PlatformOrganizationSeatReader.cs:18-20`); yöneticide bu anahtar yoksa 1. halka "sorulamadı" olur ve zincir
2. / 3. halkaya düşer (sahip bu riski OD-4 A ile kabul etti).

**Arka plan (OD-3).** `VisitNotificationHostedService` (`VisitNotificationHostedService.cs:16`, `:54-60`) kendi DI
kapsamında, HTTP isteği ve token olmadan çalışır; Platform / MDM okuyucuları token'sız cevap alamaz. Bugünkü zincirle
tarama her zaman UTC'ye düşer: temsilcinin gecikme e-postası ülkesinin UTC farkı kadar (GMG ülkelerinde en çok 5 saat) geç gider (ülke
tablosundaki her ülke UTC'nin doğusunda ya da UTC'de olduğu için asla erken değil. **Sınır (tur 2 F-13):** 2. halka kiracı
saat dilimi serbest metindir (`Tenant.cs:42`, `:131`); UTC'nin batısında bir bölge yazılmış bir kiracıda bu temsilcilerin
e-postası uygulamadaki kilitten önce gider ve yalnız gün olarak gönderilmiş `ExecutedAt` (UTC gece yarısı saklanır —
`VisitReportValidation.cs:45-51`) A14'te bir önceki yerel güne düşer. FU11 batı bölgeleri için tasarlanmadı; GMG'nin
kiracı saati E-0 (c) ile okunur, batıdaysa dağıtım durur ve sahibe sorulur. AC-20'deki bir test satırı bu sınırı sabitler) ve e-postadaki `deadline` (`VisitNotifications.cs:408`)
uygulamanın gösterdiğinden o fark kadar sonrayı yazar. **Karar (OD-3 A, 2026-12-15):** tarama yalnız token istemeyen
halkaları kullanır; OD-1 A ile bu UTC'dir (saatin UTC bölgesi — `UtcCalendarDay` ya da `DateOnly.FromDateTime` değil,
koruma testi kapsamında kalır). Bu gecikme sonucu kabul edildi; şema değişmez (OD-3 B reddedildi).

### 3.3 Rapor teslim süresi (DeadlineFor)

Bugün: kilit = planlanan günün ertesi UTC gece yarısı + `ReportDeadlineHours` (48, `VisitReport.cs:260`);
`reportDeadline` = kilit − 1 sn (`VisitReportDeadline.cs:16-23`).

FU11 (OD-6 A kararı, 2026-12-15 — **yerel duvar saati**): kilit = `plannedDate + 1 + hours/24` gününün **yerel** gece
yarısı, UTC anına çevrilmiş (`TimeZoneInfo.ConvertTimeToUtc`); `reportDeadline` = kilit − 1 sn. `hours` 24'ün katı
değilse kalan saat yerel duvar saatine eklenir. Yaz saati geçişinde kilit her zaman yerel 00:00'dır:

| Bölge | `plannedDate` | Kilit (`LocksAt`, UTC) | `reportDeadline` |
|---|---|---|---|
| UTC | 2026-12-16 | 2026-12-19T00:00:00Z (bugünküyle aynı) | 2026-12-18T23:59:59Z |
| Asia/Baku (+04, yaz saati yok) | 2026-12-16 | 2026-12-18T20:00:00Z | 2026-12-18T19:59:59Z |
| Europe/Paris (yaz saati 2026-10-25'te biter) | 2026-10-23 | 2026-10-25T23:00:00Z (yerel 26 Ekim 00:00, +01) | 2026-10-25T22:59:59Z |

Reddedilen alternatif (OD-6 B — geçen saat): kilit = yerel gece yarısı (ertesi gün) + 48 gerçek saat; Paris örneğinde
2026-10-25T22:00:00Z (yerel 23:00). Geçersiz yerel an (gece yarısında ileri sarılan bölgeler) bir sonraki geçerli ana,
belirsiz an (geri sarma) önceki ofsete çözülür; bu kural testlenir (AC-6).

`VisitReportDeadline`'ın tarih alan eski imzaları (`LocksAt(DateOnly)`, `For(DateOnly)`, `IsPassed(DateOnly, …)`)
**kaldırılır**, bölge alan imzalarla değiştirilir: derleyici bütün çağıranları gösterir, UTC'ye sessiz geri dönüş kalmaz.
Aynı kural `VisitWorkStatus.Derive` (bölge parametresi), `VisitReportValidation.Today(TimeProvider)` (kaldırılır) ve
`PlanningWeekCalendar.Today(DateTimeOffset)` (kaldırılır) için geçerlidir.

### 3.4 Okuma yanıtlarına eklemeli alanlar

OD-7 A kararı (2026-12-15) — bu üç okuma ucu iki eklemeli alan taşır (yeniden planlama seçenekleri ve planlı
ziyaret ayrıntısı taşımaz); mevcut alanlar yeniden adlandırılmaz, sırası değişmez. Aynı iki alanı OD-7b
(2026-12-25) ile iki uç daha taşır (tablonun altında); toplam beş uç, başka uç yok:

| Uç | DTO | Eklenen alanlar | Kimin bölgesi |
|---|---|---|---|
| `GET api/crm/visit-workspace/calendar` (`VisitWorkspaceController.cs:30`) | `WorkspaceCalendarDto` (`VisitWorkspaceModels.cs:110-118`) | `Today` (`yyyy-MM-dd`), `TimeZone` (IANA) — kayıt sonuna, isteğe bağlı | takvimin `resourceId`'si (yoksa çağıran) |
| `GET api/crm/visit-report/calendar` (`VisitReportController.cs:34`) | `VisitCalendarDto` (`VisitReportModels.cs:151`) | aynı | `resourceId` verildiyse o; yoksa çağıran (satır başına kurallar yine satırın kaynağıyla — OD-4) |
| `GET api/crm/visit-plan/sessions/{id}` (CRM Api `VisitPlanningController.cs:157`) | `PlanningSessionDto` (`VisitPlanningModels.cs:229-266`) | aynı | oturumun `ResourceId`'si |

**OD-7b A — sahip kararı, 2026-12-25 (tur 5 F-26).** İki Web formu bugün UTC gününü kullanıyor (§11.5) ve sunucu kuralı yerele
geçince Bakü'de 00:00–04:00 arasında kendi varsayılan gününü reddettirir. Karar: formların okuduğu iki uç aynı iki eklemeli alanı
(sonda, isteğe bağlı) taşır; yeni uç ve yeni anahtar yok:

| Uç | DTO | Kimin bölgesi |
|---|---|---|
| `GET api/crm/visit-evidence-policy/effective?resourceId=` | `VisitEvidenceEffectiveDto` (`VisitEvidencePolicyReads.cs:32-37`) | seçilen temsilci |
| `GET api/crm/planned-visits/contract` | `PlannedVisitContractDto` (`PlannedVisitContract.cs:10-23`) | çağıran |

JSON: `"today": "2026-12-16"`, `"timeZone": "Asia/Baku"`. `reportDeadline` biçimi değişmez (UTC anı, `Z`); yalnız değeri
yerel gece yarısından hesaplanır. Emsal: Platform'un kendi zaman girişi ve iş takvimi yanıtları aynı bilgiyi
`TimeZoneId` / `LocalToday` adıyla taşır (`TimeEntryModels.cs:340-344`, `WorkCalendarModels.cs:33-34`) — OD-7 A bu
adları (B) değil `today` / `timeZone`'u seçti.

### 3.5 Mimari koruma testi

Yeni test `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/BusinessClock/BusinessClockGuardTests.cs`
(emsal: üretim kaynağını tarayan `PreOrderStructureAndMongoTests.cs:66-82`, kök `CrmSourceTree.ApplicationRoot()`):

- Tarama kökü (tur 2 F-3): `Features/` altında adı `Visit` ile başlayan **her** klasör (bugün `VisitContentSequence`,
  `VisitEvidence`, `VisitEvidenceFlags`, `VisitExecution`, `VisitFrequencyPolicy`, `VisitNotifications`, `VisitPlanning`,
  `VisitPresentation`, `VisitQr`, `VisitReport`, `VisitWorkspace`; FU08 birleşince `VisitWorkItems` kendiliğinden girer),
  ayrıca `PlannedVisit`, `DoctorInsights` ve `Common/` (`CrmBusinessClock.cs` hariç). Klasör listesi testte sabit yazılmaz,
  dizinden okunur; test her kökte en az bir `.cs` bulur. 9833e66d6'da yeni kökler (`VisitContentSequence`,
  `VisitFrequencyPolicy`, `VisitPresentation`, `Common`) desene takılan satır içermez (CT ölçümü).
- Yasak desenler: `DateOnly.FromDateTime(` · `.UtcDateTime.Date` · `.UtcNow.Date` · `GetUtcNow().Date` · `now.Date` /
  `Now.Date` (`DateTimeOffset.Date`) · `.UtcDateTime.ToString("yyyy-MM-dd"` · `new DateOnly(` argümanında `.Year`
  (an'dan gün kurmak) · `DateOnly.FromDayNumber(` · `DateTime.Today` · `DateTime.Now` · `DateTimeOffset.Now` · an'ı gün
  metnine çevirmek (tur 3 F-3): alıcısı `GetUtcNow()`, `UtcNow`, `.UtcDateTime`, `.LocalDateTime`, `now` / `Now` ya da adı
  `At` ile biten bir alan (an alanı adlandırması: `ExecutedAt`, `CreatedAt`) olan `.ToString("yyyy-MM-dd"` /
  `.ToString(…DateFormat` — düzenli ifade (tur 4 F-20: nullable alanın `.Value`'su da)
  `(GetUtcNow\(\)|UtcNow|UtcDateTime|LocalDateTime|\b[nN]ow|\w+At)(\??\.Value)?\??\.ToString\(\s*("yyyy-MM-dd"|[\w.]*DateFormat)`
  (nitelikli sabit de — `PlanningWeekCalendar.DateFormat`; tur 5 F-29);
  metin içi biçim (tur 4 F-20), aynı alıcı listesiyle:
  `\{\s*[\w.]*(GetUtcNow\(\)|UtcNow|UtcDateTime|LocalDateTime|\b[nN]ow|\w+At)(\??\.Value)?\s*:\s*yyyy-MM-dd`.
  Ölçüm (606e6df47; tur 3 inceleme ölçümüyle düzeltildi, tur 4 F-20): kapsam köklerinde 36 gün biçimlemesi var, 27'si tam
  `ToString("yyyy-MM-dd")` (A34 dahil); iki desene takılan tek satır A34'tür (`VisitExecutionQueryHandlers.cs:168`), A34
  taşınınca sıfır. Nitelikli sabitli desen b0b6c0e02'de yeniden koşuldu (181 dosya): takılan yine yalnız A34; sabiti `DateOnly`
  üzerinde kullanan üç satır (`PlanningDayPins.cs:152`, `PlanningSessionMapper.cs:123`, `PlanningWeekCalendar.cs:110`) takılmaz.
- **Gün → an çevrimi (tur 5 F-27; ifade tur 7 F-39'da genişledi):**
  `TimeOnly\.MinValue\)?\s*,\s*(TimeSpan\.Zero|DateTimeKind\.Utc)` yasaktır (yerel gün UTC gece yarısına çevrilmez;
  `StartOfDay` kullanılır). Üç yazımı da yakalar: `new DateTimeOffset(gun.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero)`,
  `new DateTimeOffset(gun, TimeOnly.MinValue, TimeSpan.Zero)`, `gun.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)`.
  5f2784028'de kapsam köklerinde iki satır takılır — `VisitEvidenceFlagsHandlers.cs:123` (A30), `VisitReportDeadline.cs:17`
  (A23) — ikisi de taşınınca sıfır. Hafta hesabındaki `ToDateTime(TimeOnly.MinValue)` (`PlanningWeekCalendar.cs:111`,
  `GetWorkspaceCalendarHandler.cs:312`) an üretmez, takılmaz.
- **Bilinen sınır (tur 4 F-20):** tarama satır tabanlıdır, türü izlemez. Bir anı yerel değişkene alıp ondan gün metni
  kurmak (`var t = _clock.GetUtcNow(); t.ToString("yyyy-MM-dd")`) yakalanmaz. Bu kaçış kod incelemesine bırakılır ve
  E2 raporunda "taramanın görmediği" olarak yazılır; S-7'de satırı yoktur.
- `UtcCalendarDay.Of(...)`'un argümanı **biçimle** sabitlenir, adla değil (tur 3 F-3): yalnız son üyesi `StartDate` ya da
  `EndDate` olan üye erişimi (`period.StartDate`, `p?.EndDate`) — düzenli ifade
  `UtcCalendarDay\.Of\(\s*[\w.?]+\.(StartDate|EndDate)\s*\)`; başka her argüman — `GetUtcNow()`, `now`, `dto`, `at`, herhangi bir
  yerel değişken — kırmızıdır. Girdi yorumu `UtcCalendarDay.FromInput(string)` ile yapılır. Argümanı istekten gelen
  metindir; argümanında `.ToString(` ya da `$"` geçen her çağrı kırmızıdır (tur 4 F-20: bir anı metne çevirip vermek,
  ör. `UtcCalendarDay.FromInput(_clock.GetUtcNow().ToString("o"))`, anın UTC gününü verir ve kaçıştır) — düzenli ifade
  `UtcCalendarDay\.FromInput\([^;]*(\.ToString\(|\$")`.
- İzin: yalnız `Application/Common/CrmBusinessClock.cs` (saatin kendisi ve `UtcCalendarDay`).
- Saklı gün dönüşümleri (§4.1 B sınıfı) `UtcCalendarDay.Of(...)`'a taşınır; böylece desen listesi dosya / satır izni
  taşımaz (kırılgan izin listesi yok).
- Testin kırmızısı dosya:satır:metin listesidir. Sabotaj kanıtı S-7 (§17.1).

### 3.6 Durak koordinatı (OD-13)

Sahip kararı, 2026-12-26: durağın koordinatı haftalık plana ve ajandaya eklenir. İhtiyaç mobil ekibin: iki yanıtta koordinat yok, rota
için kurum kayıtlarını tek tek okuyorlar. Ölçüm (5f2784028):

| Uç | Durak satırı | Bugün | OD-13 |
|---|---|---|---|
| `GET api/crm/visit-workspace/calendar` (`VisitWorkspaceController.cs:30`) — haftalık plan; tek gün istenince günün ajandası | `WorkspaceVisitDto` (`VisitWorkspaceModels.cs:28-77`): yazılmış ziyaret ve taslak haftanın önizleme ziyareti | `accountId`, `accountDisplayName`, `accountAddress` var; koordinat yok | **eklenir** |
| `GET api/crm/visit-report/calendar` (`VisitReportController.cs:34`) — eski takvim; mobile "yeni geliştirmede kullanmayın" denmiş (`MOBILE-ANSWERS-2026-12-07.md`, soru 7), kaldırılmadı | `VisitCalendarItemDto` (`VisitReportModels.cs:87-124`) | koordinat yok; hekim ziyaretinde kurum kimliği ve adı da yok (yalnız hedefin adı) | **eklenir** |
| `GET api/crm/visit-plan/sessions/{id}` (`VisitPlanningController.cs:157`) | durak satırı **yok**: `PlanningSessionDto` seçilen kurum / hekimleri ve hafta durumlarını taşır, gün ya da sıra taşımaz (`VisitPlanningModels.cs:229-266`) | aynı planın `…/sessions/{id}/targets` ucu seçilen kurumların koordinatını tek istekte zaten verir (`VisitTargetStatusModels.cs:105-106`) | değişmez |

- **Alanlar.** İki kaydın da **sonuna** `double? Latitude = null, double? Longitude = null` (JSON `latitude`, `longitude`; ad ve tür emsali
  `MyAccountItemDto`, `GetMyAccountsQuery.cs:39-42`). İsteğe bağlıdır; mevcut alanların adı, türü ve sırası değişmez, eski
  istemci etkilenmez.
- **Kaynak: ziyaretin kendi kurumu.** Satırın `AccountId`'si; o boşsa ve hedefin kendisi kurumsa `TargetId` — adresin bugünkü kuralı
  (`GetWorkspaceCalendarHandler.cs:346`). Birden çok kurumda çalışan hekimde ziyaretin yazıldığı kurum geçerlidir; hekimin
  öteki kurum bağlarına bakılmaz. Taslak ziyarette önizleme satırının `AccountId`'si kullanılır.
- **Ek okuma yok.** İki handler da kurumları adları için zaten tek toplu sorguyla okur (`VisitTargetNameReader.cs:29-34` →
  `AccountRepository.cs:18-28`, `$in`; çağrılar `GetVisitCalendarHandler.cs:121`, `GetWorkspaceCalendarHandler.cs:241`) ve kaydın
  tamamını alır. `NamedTarget`'ın (`VisitTargetNameReader.cs:61-62`) sonuna iki isteğe bağlı alan eklenir, aynı okumadan dolar.
  Satır başına okuma ve ikinci toplu okuma yasaktır.
- **Değer yoksa null.** Ziyaretin kurumu yoksa, kurum bulunamıyorsa (silinmiş, başka kiracı) ya da kurumda koordinat yoksa iki alan da
  `null`'dır. Kurumda enlem ya da boylamdan yalnız biri doluysa ikisi de `null`'dır (başlatma kuralı da bunu "koordinatsız"
  sayar — `VisitExecutionRules.cs:56`). `0,0` ya da şehir merkezi değeri üretilmez; kayıtlı değer olduğu gibi döner.
- **Görünürlük: kurum adıyla aynı kural.** Bugün çalışma alanı satırındaki kurum adı ve adresi MOD-0149-FU02'nin bölge süzgecine girmez: FU02 yalnız
  Hesaplar ve Kişiler uçlarını daraltır, `ListByIdsAsync`'i ve ziyaret hedef adlarını bilerek dışarıda bırakır (FU02 §6). Koordinat
  da aynı kurala uyar: satır geliyorsa gelir. Temsilci kendi ziyaretinin kurumunu, kurum sonradan bölgesinin dışına çıksa bile, adı ve koordinatıyla
  görür; kurum kartı ise 404 kalır. Satırı göremeyen koordinatı da göremez: başka temsilcinin takvimi `crm.planned-visit.read-all`
  ister; yoksa çalışma alanı 403 `resource_not_caller` (`GetWorkspaceCalendarHandler.cs:107-112`), eski takvim o satırları döndürmez
  (`GetVisitCalendarHandler.cs:87`). Anahtarı olan yönetici satırı koordinatıyla görür. Eski takvimde kurum adı alanı eklenmez. Yeni kapı ve yeni süzgeç yok.
- **Eklenmeyenler:** yerleşmemiş ziyaretler (`WorkspaceUnplacedDto` — günü ve sırası yok, durak değil), `POST …/visit-plan/preview`
  (taslak duraklar çalışma alanı takviminde zaten var) ve planlı ziyaret listesi. Web ekranı değişmez.

## 4. Entity Fields

Yeni entity, alan ya da indeks yok (OD-3 A kararı, §4.3; OD-13 var olan `Account.Latitude` / `Longitude`'u okur, `Account.cs:31-32`). Bu bölüm "bugün" ve gün türetmesi yapan her noktanın
envanteridir.

### 4.1 İş günü noktaları envanteri (kapsam içi)

Tarama: `git grep -nE "DateOnly\.FromDateTime\(|UtcNow\.Date|UtcDateTime\.Date|GetUtcNow\(\)\.Date|DateTime\.Today|DateTimeOffset\.Now\b|DateTime\.Now\b"`
CRM `Application`, `Infrastructure`, `Persistence`, `Api`, `Domain` üzerinde (2ddfd66aa; tur 2'de 9833e66d6'da yeniden ölçüldü —
kayan satırlar A7, A25, A26 ve §5 DL-4 JS satırları güncellendi; `.UtcDateTime.ToString("yyyy-MM-dd"` deseniyle A34 eklendi): `Api` ve `Infrastructure`'da sonuç
yok; `Persistence`'ta yalnız serileştirici; geri kalanı aşağıda. Ek olarak "bugün" yardımcılarının ve teslim süresinin
bütün çağıranları (`PlanningWeekCalendar.Today`, `VisitReportValidation.Today`, `VisitWorkStatus.Derive`,
`VisitReportDeadline.*`) aranıp eklendi. Tur 5'te (b0b6c0e02) iki tarama ve çağıran araması yeniden koşuldu: envanterde olmayan tek
yeni iş günü noktası A38'dir (6ed3533d1, PR 550 ile girdi).

**A — iş günü / iş anı → saate taşınır** (dilim sütunu §Teslim dilimleri):

| # | Yer | Ne | Kimin bölgesi | Dilim |
|---|---|---|---|---|
| A1 | `PlanningWeekCalendar.cs:27-28` | `Today(now)` = UTC günü (yardımcı; kaldırılır) | — | DL-2 |
| A2 | `PlanningSessionCommandHandlers.cs:246`, `:273` | seçim güncellemesinde hafta durumu ve ek dönem | oturumun kaynağı | DL-2 |
| A3 | `PlanningSessionCommandHandlers.cs:629-630` | geçmiş hafta yeniden açılamaz (409 `week_in_past`) | oturumun kaynağı | DL-2 |
| A4 | `PlanningSessionQueryHandlers.cs:116` | oturum listesi hafta durumu (çok temsilci → `ZonesForAsync`) | her oturumun kaynağı | DL-2 |
| A5 | `PlanningSessionQueryHandlers.cs:244` | oturum ayrıntısı, `CurrentWeekStart` / `NextDraftWeekStart` | oturumun kaynağı | DL-2 |
| A6 | `VisitPlanningEngine.cs:317` | üretim ufku "bugünün haftası"ndan başlar | oturumun kaynağı | DL-2 |
| A7 | `GetWorkspaceCalendarHandler.cs:305` | çalışma alanı hafta durumu | takvimin kaynağı | DL-2 |
| A8 | `WorkspacePreviewCache.cs:115-116` | önizleme önbellek anahtarı "bugün"ü içerir (yerel gece yarısında anahtar değişmeli) | oturumun kaynağı | DL-2 |
| A9 | `GetRescheduleOptionsHandler.cs:61` | yeniden planlama seçenekleri bugünden başlar | ziyaretin kaynağı | DL-2 |
| A10 | `CreatePlannedVisitHandler.cs:143` (kullanımları `:144`, `:152-156`) | plansız ziyaret yalnız bugüne (422 `unplanned_visit_today_only`); planlı ziyarette geçmiş tarih yasak (`planned_visit_date_in_past`) | ziyaretin kaynağı | DL-2 |
| A11 | `UpdatePlannedVisitHandler.cs:120` | taslak olmayan planda geçmiş tarih yasak (`planned_visit_date_in_past`); bugün enjekte saat bile kullanmıyor (`DateTimeOffset.UtcNow`) | ziyaretin kaynağı | DL-2 |
| A12 | `CancelPlannedVisitHandler.cs:94` | günü geçen ziyaret iptal edilmez (409 `visit_cancel_past_day`) | ziyaretin kaynağı | DL-2 |
| A13 | `GetAccountDoctorsQuery.cs:182`, `GetSessionTargetsQuery.cs:108` | hedef durumu "bugün" (bu hafta / kalan) | oturumun kaynağı | DL-2 |
| A14 | `ContactPeriodStatusReader.cs:180` | son ziyaret günü = `ExecutedAt` anının UTC günü → yerel gün (`LocalDateOf`) | oturumun kaynağı | DL-2 |
| A15 | `VisitReportValidation.cs:124-125` | `Today(clock)` UTC (yardımcı; kaldırılır) | — | DL-3 |
| A16 | `SubmitVisitReportHandler.cs:142`, `:234`, `:279` | rapor "henüz günü gelmedi" (409 `visit_not_yet_due`) | ziyaretin kaynağı | DL-3 |
| A17 | `RecordVisitOutcomeHandler.cs:138`, `:157` | sonuç "henüz günü gelmedi"; yeniden planlamada bugün | ziyaretin kaynağı | DL-3 |
| A18 | `VisitReportV2Handlers.cs:626` | rapor v2 gönderimi "henüz günü gelmedi" (CT özetinde yoktu; tarama buldu) | ziyaretin kaynağı | DL-3 |
| A19 | `VisitQrCheck.cs:55`, `:71` | başlatma yalnız kendi gününde (409 `visit_not_today`) ve teslim kilidi | ziyaretin kaynağı | DL-3 |
| A20 | `VisitWorkStatus.cs:62`, `:85` | çalışma durumu: `expired` (kilit) ve `missed` / `today` / `planned` (gün) | ziyaretin kaynağı | DL-3 |
| A21 | `GetPlannedVisitByIdHandler.cs:81`, `:85` | ayrıntıda `workStatus` ve `reportDeadline` | ziyaretin kaynağı | DL-3 |
| A22 | `GetVisitCalendarHandler.cs:115`, `:149` | takvim satırında `workStatus` ve `reportDeadline` (çok temsilci → `ZonesForAsync`) | her satırın kaynağı | DL-3 |
| A23 | `VisitReportDeadline.cs:16-23` | teslim kuralının kendisi (§3.3) | — | DL-1 |
| A24 | `VisitReportValidation.cs:117-121` | 409 `visit_report_deadline_passed` ve mesajdaki an | ziyaretin kaynağı | DL-3 |
| A25 | `VisitExecutionCommandHandlers.cs:367`, `:525` | yakalama / bitirme ve imzada teslim kilidi | ziyaretin kaynağı | DL-3 |
| A26 | `VisitExecutionRules.cs:411` | yürütme yanıtındaki `reportDeadline` | ziyaretin kaynağı | DL-3 |
| A27 | `VisitEvidenceExceptions.cs:224` (kullanımları `:263`, `:285`, `:314`, `:428`, `:494`, `:525`) | kanıt istisnasının evresi ve tarih doğrulaması | istisnanın kaynağı (temsilci) | DL-3 |
| A28 | `VisitEvidencePolicyReads.cs:174` | etkin politika okumasında istisna evresi | istenen `resourceId` | DL-3 |
| A29 | `VisitEvidencePolicyResolution.cs:94` | politika çözümünde etkin istisna (CT özetinde yoktu; tarama buldu) | `resourceId` | DL-3 |
| A30 | `VisitEvidenceFlagsHandlers.cs:151`, `:230`; `:123` (`StartOf`; kullanımları `:171`, `:237`) | kanıt işaretleri listesi / özeti: varsayılan pencere **ve** seçilen `from` / `to` günlerinin ana çevrimi (`StartOfDay`; tur 5 F-27) | çağıran (OD-4: liste penceresi) | DL-3 |
| A31 | `VisitNotifications.cs:543`, `:545`, `:557` | gecikme taraması: pencere, kilit, `expired` | UTC (OD-3 A — token yok) | DL-3 |
| A32 | `VisitNotifications.cs:408` | gecikme e-postasındaki `deadline` | UTC (OD-3 A — token yok) | DL-3 |
| A33 | `DoctorInsightsRules.cs:96-99` | hekim içgörüsü 90 gün eskime ("UTC days" yorumlu) | çağıran (temsilci) | DL-3 |
| A34 | `VisitExecutionQueryHandlers.cs:168` | ziyaret özetindeki son ziyaret günü `ExecutedAt.UtcDateTime.ToString("yyyy-MM-dd")` → `LocalDateOf` (tur 2 F-2; A14 ile aynı sınıf) | ziyaretin kaynağı | DL-3 |
| A38 | `UpdatePlannedVisitExtraProductsHandler.cs:81` | ek ürün yazımı çalışma durumuna bağlı (`:82-88`): `planned` / `today` / `in_progress` dışı 409 `planned_visit_extra_products_closed` (tur 5 F-25) | ziyaretin kaynağı | DL-3 |

A35, A36 ve A39 FU09'a, A37 FU08'e, A40 WP-VW-W4-FIX-k'ye ayrılmıştır (§7; yalnız o iş önce birleşirse).

**B — saklı takvim günü (UTC gece yarısı kodlu) → değişmez, yalnız `UtcCalendarDay.Of`'a taşınır** (koruma testi için):
`PlanningSessionCommandHandlers.cs:229-230`, `:272`, `:613-614`; `PlanningSessionQueryHandlers.cs:127-128`, `:242-243`;
`VisitPlanningEngine.cs:306-307`; `TargetStatusPeriods.cs:17-18`; `VisitWorkspaceDays.cs:76-77` — hepsi CyclePeriod
`StartDate` / `EndDate`, yazılırken UTC gününe sabitlenir (`CyclePeriodValidation.cs:25-26`). Girdi yorumu:
`PlannedVisitValidation.cs:43`, `VisitReportValidation.cs:41` — salt gün biçimine uymayan, ofsetli girdinin UTC günü;
mobil ve Web `yyyy-MM-dd` gönderir, davranış değişmez (§19). Bu ikisi `UtcCalendarDay.Of`'a değil `UtcCalendarDay.FromInput`'a
taşınır (tur 3 F-3).

**C — zaman damgası → UTC kalır:** `CreatedAt` / `UpdatedAt` (`EntityBase.cs:13`), yürütme ve rapor anları, bildirim
kuyruğu tıkları, `DateTimeOffset.UtcNow` ile yazılan bütün denetim / sürüm anları. Koruma testi `UtcNow`'ı yasaklamaz;
yalnız ondan **gün** türetmeyi yasaklar.

**Persistence:** `DateOnlyStringSerializer.cs:39` — serileştirme, değişmez.

### 4.2 Kapsam dışı bırakılan iş günü noktaları (başka modül — OD-11)

| Yer | Modül | Not |
|---|---|---|
| `PreOrderContext.cs:94-95` (`Today`; kullanımları `PreOrderCommandHandlers.cs:191`, `:254`, `:313`, `:444`, `:717`, `:726`; `PreOrderQueryHandlers.cs:153`, `:189`, `:207`, `:314`) | MOD-0168 | teslim tarihi "bugün ya da sonrası", fiyat modu günü, dışa aktarım dosya adı; mobil AÇIK-6. Ön sipariş satıcı ülkesini zaten biliyor — takip işinde aynı saat |
| `PricingCommon.cs:26` (kullanımları `PriceListQueryHandlers.cs:54`, `:90` (tur 7 F-37), `:183`; `PriceListCommandHandlers.cs:51`, `:256`; `PriceListImportHandlers.cs:161`; `PricingRuleHandlers.cs:550`) | fiyatlandırma (MOD-0156 kuralı) | yürürlükteki fiyat günü |
| `TerritoryReadinessHandlers.cs:112`, `:132`, `:367`, `:402` | MOD-0151 | etkin tarih verilmezse UTC günü |
| `ConceptChainTemplateOutputs.cs:154`, `ClaimV2Support.cs:315` | MOD-0162 | içerik / iddia geçerlilik penceresi |
| `CampaignCycleBindingGuard.cs:143`, `CycleCapacityValidation.cs:39`, `CycleCapacityMonthRules.cs:25-30`, `CycleCapacityCalculator.cs:156-157`, `CyclePeriodValidation.cs:25-26`, `TerritoryPlanVsCurrentEngine.cs:278-279`, `ContactAvailabilityValidation.cs:230`, `:235` | MOD-0165 / MOD-0151 / MOD-0150 | saklı günlerin karşılaştırması (B sınıfı) — "bugün" değil, değişiklik gerekmez |
| `PreOrderDocuments.cs:125-132` | MOD-0168 | zaten satıcı ülkesinin yerel günü (`CountryTimeZones.Local`) — doğru, dokunulmaz |
| `PreOrderModels.cs:145`, `:149` | MOD-0168 | UTC ayı: içinde bulunulan ay ve siparişin `CreatedAt` ayı (tur 2 F-16, tur 7 F-37) |
| `PreOrderQueryHandlers.cs:82-83` | MOD-0168 | liste süzgecinin `from` / `to` günleri UTC gece yarısına çevrilir (tur 7 F-37) |
| `CampaignTargetCommandHandlers.cs:48` | MOD-0165 | elle seçim gerekçesinin metnindeki gün UTC anından (`{now:yyyy-MM-dd}`); kural değil, metin (tur 7 F-37) |
| `CampaignScopeQueryHandlers.cs:208` | MOD-0165 | `UtcNow.Year` ile yıl (tur 2 F-16) |
| `TerritoryReadinessHandlers.cs:343` | MOD-0151 | UTC günün saati (tur 2 F-16) |
| `KnowledgePathStudio.cs:179` | MOD-0162 | UTC gün (tur 2 F-16) |
| `PreOrderNotifications.cs:100`, `CyclePeriodUsageRules.cs:87` | MOD-0168 / MOD-0165 | `.UtcDateTime.ToString("yyyy-MM-dd")` ile metin günü (CT taraması, tur 2) |

### 4.3 Şema

Yeni alan, koleksiyon ya da indeks yok (OD-3 A kararı, 2026-12-15). Reddedilen OD-3 B `PlannedVisit`'e eklemeli
`BusinessTimeZone` (IANA dizgesi) anlık görüntüsü yazardı; tarama gecikmesi sorun olursa ayrı iş (§20).

## 5. Repo Scope

**DL-1 — saat, çözüm zinciri, teslim kuralı ve koruma (çekirdek)**
- Yeni `services/Diten.CrmService/src/Diten.CrmService.Application/Common/CrmBusinessClock.cs` (§3.1).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Common/CountryTimeZones.cs` (yalnız eklemeli `TryForCountry`).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitReport/VisitReportDeadline.cs` (bölge alan imzalar; eski imzalar kaldırılır — derleme kırılan çağıranlar DL-2 / DL-3'te taşınır, DL-1 dalında geçici köprü YOK: DL-1 tek başına birleşmez, §Teslim dilimleri).
- `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/DependencyInjection.cs` (tek kayıt satırı).
- OD-2 A kararıyla: Platform okuma ucu için CRM tarafında yeni `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/VisitEvidence/PlatformTenantTimeZoneReader.cs` (koltuk okuyucusunun taşıma profiliyle: 3 sn, bir tekrar, `Authorization` / `X-Tenant-Id` iletilir).
- OD-2 A / OD-2b — Platform tarafı (Platform sahibinin XMC-001 izni verildi, 2026-12-15; yer ve kapı 2026-12-16): `services/Diten.Platform/src/Diten.Platform.API/Controllers/Platform/TenantSecuritySettingsController.cs`'e tek eylem `GET api/platform/tenant-security/time-zone`. Kapı: sınıfın `[Authorize]`'ı; eyleme `[HasPermission]` KONMAZ (her kiracı kullanıcısı kendi kiracısının saat dilimini okur; yeni izin anahtarı yok). Eylem adı `GetTimeZone`; **`[LoginOnly("the caller's own tenant time zone; tenant from the resolved context, no subject parameter")]` taşır** (tur 2 F-1 — DCP-004 BL-410: Platform'da anahtarsız her eylem adlı işaretle listelenir; Çekirdek kural 3'ün bu istisnası `OrganizationSeatsController.Get` ve `WorkCalendarController.GetCalendar` ile aynı duruştur) ve `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Authorization/LoginOnlyEndpointGuardTests.cs` `ExpectedLoginOnly` listesine (`:37-65`) gerekçe yorumuyla `"TenantSecuritySettingsController.GetTimeZone"` satırı eklenir. Kiracı yoldan değil, çözülmüş kiracı bağlamından alınır (sınıfın mevcut deseni); `tenant-security` yolu Platform `TenantResolutionMiddleware.cs:328` ve Gateway `TenantResolutionMiddleware.cs:479` listelerinde zaten kiracı kapsamlıdır, `platform_admin` reddedilir. Yanıt `{ timeZone }` Platform'un kendi sırasıyla (`WorkingHoursProvider.cs:349-359`; tur 2 F-9): her değer kırpılır, ana makinede çözülemeyen değer atlanır; `Settings.Timezone` → `DefaultTimezone` → `"UTC"`; dönen değer çözülen ilk değerin kırpılmış kayıtlı kimliğidir (IANA çevirisini CRM yapar). Test: `services/Diten.Platform/tests/Diten.Platform.Application.Tests/` altında yeni `Tenancy/TenantTimeZoneEndpointTests.cs` (kendi kiracısı, ayar boşken varsayılan, ikisi de boşken UTC, çözülemeyen ayar + geçerli varsayılan → varsayılan (F-9), kimliksiz istekte `X-Tenant-Id` yoksa 400 `Missing Tenant` (`TenantResolutionMiddleware.cs:167`) ve başlık varsa 401 (F-10), platform yöneticisi 403). Platform manifest, mevcut eylemler ve Gateway değişmez.
- Testler: yeni `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/BusinessClock/` (`CrmBusinessClockTests.cs`, `ReportDeadlineTests.cs`, `BusinessClockGuardTests.cs`, `TestDoubles.cs`); Platform: yeni `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Tenancy/TenantTimeZoneEndpointTests.cs` ve `Authorization/LoginOnlyEndpointGuardTests.cs` (tek satır) (tur 2 F-15).

**DL-2 — planlama ve çalışma alanı** (§4.1 A1–A14)
- `Features/VisitPlanning/PlanningWeekCalendar.cs`, `Features/VisitPlanning/Handlers/CommandHandlers/PlanningSessionCommandHandlers.cs`,
  `Features/VisitPlanning/Handlers/QueryHandlers/PlanningSessionQueryHandlers.cs`, `Features/VisitPlanning/VisitPlanningEngine.cs`,
  `Features/VisitPlanning/TargetStatus/GetAccountDoctorsQuery.cs`, `GetSessionTargetsQuery.cs`, `ContactPeriodStatusReader.cs`,
  `TargetStatusPeriods.cs` (B sınıfı), `Features/VisitPlanning/VisitPlanningModels.cs` (`PlanningSessionDto` eki).
- `Features/VisitWorkspace/Handlers/QueryHandlers/GetWorkspaceCalendarHandler.cs`, `GetRescheduleOptionsHandler.cs`,
  `Features/VisitWorkspace/WorkspacePreviewCache.cs`, `Features/VisitWorkspace/VisitWorkspaceDays.cs` (B sınıfı),
  `Features/VisitWorkspace/VisitWorkspaceModels.cs` (`WorkspaceCalendarDto` eki).
- `Features/PlannedVisit/Handlers/CommandHandlers/CreatePlannedVisitHandler.cs`, `UpdatePlannedVisitHandler.cs`,
  `CancelPlannedVisitHandler.cs`, `Features/PlannedVisit/PlannedVisitValidation.cs` (B sınıfı).
- Testler (`BusinessClock/`): `PlanningBusinessDayTests.cs`, `WorkspaceBusinessDayTests.cs`, `PlannedVisitBusinessDayTests.cs`.

**DL-3 — rapor, yürütme, kanıt ve bildirim** (§4.1 A15–A34, A38)
- `Features/VisitReport/VisitReportValidation.cs`, `VisitWorkStatus.cs`, `Handlers/CommandHandlers/SubmitVisitReportHandler.cs`,
  `RecordVisitOutcomeHandler.cs`, `Handlers/QueryHandlers/GetVisitCalendarHandler.cs`, `V2/VisitReportV2Handlers.cs`,
  `VisitReportModels.cs` (`VisitCalendarDto` eki), `Handlers/QueryHandlers/GetVisitReportContractHandler.cs` (yalnız `:40` ve `:48`
  metinleri: "UTC calendar day" ve "planned day (UTC)" yerine temsilcinin iş günü — tur 5 F-28).
- `Features/PlannedVisit/Handlers/QueryHandlers/GetPlannedVisitByIdHandler.cs`,
  `Features/PlannedVisit/Handlers/CommandHandlers/UpdatePlannedVisitExtraProductsHandler.cs` (A38).
- `Features/VisitExecution/VisitQrCheck.cs`, `VisitExecutionCommandHandlers.cs`, `VisitExecutionRules.cs`, `VisitExecutionQueryHandlers.cs` (A34).
- `Features/VisitEvidence/VisitEvidenceExceptions.cs` (hata metnindeki "(UTC today or later)" dahil, `:153` — F-28), `VisitEvidencePolicyReads.cs`, `VisitEvidencePolicyResolution.cs`;
  `Features/VisitEvidenceFlags/VisitEvidenceFlagsHandlers.cs`.
- `Features/VisitNotifications/VisitNotifications.cs` (OD-3 A: tarama saatin UTC bölgesiyle).
- `Features/DoctorInsights/DoctorInsightsRules.cs`.
- Testlerde bu yardımcıların imzası değiştiği için derleme düzeltmesi (yalnız çağrı biçimi; iddia değişmez — §17.2).
- Testler (`BusinessClock/`): `ReportBusinessDayTests.cs`, `ExecutionBusinessDayTests.cs`, `EvidenceBusinessDayTests.cs`, `OverdueSweepBusinessDayTests.cs`.

**DL-4 — sözleşme eki, Web ve mobil not**
- `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitWorkspace/visit-workspace.js` (`todayYmd` → sunucu `today`; `:58`,
  kullanımları `:84-85`, `:389`, `:397`, `:554`, `:592`, `:1215`, `:1256` — b0b6c0e02; `load` `:108-127` ve `saveUnplanned`
  `:1248-1261` — tur 7 F-33).
- **Gün değişimi (tur 7 F-33, §11.6):** `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitPlanning/format.js` (tek ortak işlev
  `businessToday`), `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitPlanning/page.js` (`setSession` `:65` yanıtın geliş anını tutar),
  `frontend/Diten.Web/Views/CRM/PlannedVisits/Create.cshtml` (**yalnız bir satır**: `form.js`'ten (`:17`) önce `VisitPlanning/format.js` betiği).
- OD-10 A kararıyla: `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitPlanning/weeks.js` (`:54-56`, `:122`, `:244`,
  `:330`, `:568`), `doctor-panel.js` (`:115`, `:69`), `details.js` (`:829`, `:1696`).
- `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitPlanning/index.js` **dokunulmaz** (`:266` yalnız "etkin dönem var mı"
  bandı; liste ekranıdır, BL-440 tetiklenmez).
- **OD-7b — sahip kararı, 2026-12-25 (§11.5):** CRM `Features/VisitEvidence/VisitEvidencePolicyReads.cs` (`VisitEvidenceEffectiveDto`
  eki), `Features/PlannedVisit/Contract/PlannedVisitContract.cs` + `Handlers/QueryHandlers/GetPlannedVisitContractHandler.cs`
  (`PlannedVisitContractDto` eki); Web `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitEvidenceSettings/visit-evidence-settings.js`
  (`:809-823`, `:847`, `:856-866`, `:870-894`) ve `evidence-core.js` (`:215`, `:637` `todayUtc` kaldırılır),
  `frontend/Diten.Web/Controllers/CRM/PlannedVisitsController.cs` (yalnız `:84`), `frontend/Diten.Web/wwwroot/assets/js/CRM/PlannedVisits/form.js` (`:60-69` ve gönderim anı, §11.6).
- Bu dalda yeni yazılan mobil not: `execution/domains/commercial-suite/work-packs/mobile/2026-12-15-business-clock/MOBILE-NOTE-MOD-0155-FU11-business-clock.md`.
- Testler: `BusinessClock/BusinessClockContractTests.cs` (HTTP); Web testleri `frontend/Diten.Web.Tests/` altında (`VisitWorkspaceTodayTests`, `VisitPlanningTodayTests`; OD-7b ile `VisitEvidenceExceptionTodayTests`, `PlannedVisitCreateTodayTests`; gün değişimi için `BusinessTodayRolloverTests`; §17.2).
  Değişen mevcut test dosyaları (tur 7 F-34): `Js/visit-evidence-settings-smoke.js` (yalnız sahte veri) ve
  `Controllers/VisitPlanningRouteMoveWebTests.cs` (`:67`, tek metin) — §17.2.

**DL-5 — durak koordinatı** (OD-13, §3.6)
- `Features/PlannedVisit/VisitTargetNameReader.cs` (`NamedTarget`'a iki isteğe bağlı alan, aynı okumadan).
- `Features/VisitWorkspace/VisitWorkspaceModels.cs` (`WorkspaceVisitDto` eki) + `Handlers/QueryHandlers/GetWorkspaceCalendarHandler.cs`.
- `Features/VisitReport/VisitReportModels.cs` (`VisitCalendarItemDto` eki) + `Handlers/QueryHandlers/GetVisitCalendarHandler.cs`.
- Mobil not dosyası: 8. madde kopyada var (2026-12-26); DL-5 onu değiştirmez.
- Test: yeni `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/VisitWorkspace/VisitStopCoordinatesTests.cs`.

**Hiçbir dilimde:** MDM, Auth, Gateway kodu. Platform kodu yalnız OD-2 A / OD-2b'nin tek salt-okur eylemi
(XMC-001 izniyle, DL-1). Gateway değişmez (§15).

## 6. Protected Paths

- `.antigravity/**` (kullanıcı onayı); `gateway/Diten.ApiGateway/**` (değişmez; OD-2b ucu mevcut
  `/api/platform/tenant-security/{everything}` rotasından geçer, §15).
- `services/Diten.Platform/**` — XMC-001 izni verildi (OD-2, 2026-12-15; yer ve kapı OD-2b, 2026-12-16). Değişen yalnız:
  `TenantSecuritySettingsController.cs`'e tek eylem, yeni test dosyası ve `LoginOnlyEndpointGuardTests.cs`'te tek
  `ExpectedLoginOnly` satırı (tur 2 F-1, F-8). Platform manifest, öteki eylemler ve öteki testler değişmez.
- `services/Diten.MdmService/**`, `services/Diten.AuthService/**` — değişmez.
- §4.2'deki başka modül dosyaları (MOD-0168, fiyat, MOD-0151, MOD-0162, MOD-0165, MOD-0150) — değişmez (XMC-001).
- `CountryTimeZones.ForCountry` ve `CountryTimeZones.Local` davranışı — değişmez (ön sipariş belgesi kullanıyor).
- Komut kayıtları (`record … Command`) ve denetim beyanları — değişmez (§21).
- `IAccountRepository`, `AccountRepository`, kurum uçları ve MOD-0149-FU02'nin görünürlük kodu — değişmez (OD-13 yalnız var olan toplu okumayı kullanır).
- `IOrganizationSeatReader`, `PlatformOrganizationSeatReader`, `ILegalEntityCountryReader`, `MdmLegalEntityCountryReader` —
  değişmez (çağrılır, kopyalanmaz).
- Web görünümleri (`Views/CRM/VisitWorkspace/Index.cshtml`, `Views/CRM/VisitPlanning/*.cshtml`, `Views/CRM/VisitEvidenceSettings/*`,
  `Views/CRM/PlannedVisits/*`) — değişmez (§9); tek istisna `PlannedVisits/Create.cshtml`'e eklenen bir betik satırı (tur 7 F-33, §5);
  `_Layout.cshtml`, Archive.

## 7. Dependencies

| Bağımlılık | Ne için | Durum |
|---|---|---|
| `IOrganizationSeatReader` (`VisitEvidenceLayers.cs:76-82`) + Platform `seats/{userId}`, `seats/lookup` | 1. halka: koltuk → tüzel kişilik | var (main); kendi koltuğu anahtarsız, başkasınınki `platform.organization-seats.read` ister |
| `ILegalEntityCountryReader` (`ExternalRecipientLanguage.cs:48-51`) → `MdmLegalEntityCountryReader` (`PreOrderClients.cs:290-301`) | 1. halka: tüzel kişilik → ülke | var (main); MDM `api/legal-entities/{id}` çağıranın token'ıyla, 10 sn (`PreOrderClients.cs:27`); çağıranda `mdm.legal-entities.read` gerekir (E-0) |
| `CountryTimeZones` (`CountryTimeZones.cs:14-48`) | ülke → IANA (AZ → `Asia/Baku`) | var (main); `TryForCountry` eklenir |
| Platform kiracı saat dilimi (`Tenant.cs:42`, `:131`; yazan `UpdateTenantCommandHandler.cs:82-85`, `UpdateTenantSettingsCommandHandler.cs:32`) | 2. halka | **CRM'in okuyabileceği uç yok**: `GET api/admin/tenants/{id}/settings` `PlatformActor` politikasında (`TenantsController.cs:15-16`, `:187-197`); `GET api/v1/work/calendar` yalnız çağıranın kendi takvimini, görev ve toplantılarla birlikte verir (`WorkCalendarController.cs:16`, `:34`) — saat için uygun değil. **OD-2 A kararı: Platform'a tek salt-okur uç — Platform sahibinin XMC-001 izni verildi (2026-12-15)** |
| Platform `IWorkingHoursProvider` (`IWorkingHoursProvider.cs:9`; `WorkingHoursProvider.cs:67`) | emsal (kişi → atama → birim → tüzel kişilik → kiracı zinciri; v1 yalnız kiracı halkası) | Platform içi; HTTP ucu yok, CRM çağıramaz |
| `RepTerritoryCoverage.CurrentAssignmentsAsync` (`RepTerritoryCoverage.cs:16`) + `TerritoryNode.CountryCode` (`TerritoryNode.cs:24`) | kullanılmaz (OD-1 A kararı; bölge düğümü halkası OD-1 B ile reddedildi) | var (main); FU11 okumaz |
| Enjekte `TimeProvider` | sabit saatli testler | var (handler'ların çoğunda); `UpdatePlannedVisitHandler` ve `PlannedVisit` komutlarının bir kısmı `DateTimeOffset.UtcNow` kullanıyor — yalnız iş günü noktası (A11) saate taşınır |
| CRM merkezi denetim iletici (`crm-merkezi-iletim`, yol b — `tests/architecture/audit-ledger/Diten.CrmService.md:18`) | dokunulan komutların denetimi (değişmez) | var |
| MOD-0155-FU09 (`ready-for-dev`, f7837050; dal `docs/crm/mod0155-fu09-pack-02` OD-12 A'yı aynı kuralla yazar) | `visit_confirm_past_day` (K-FC-4), rapor listesi `from` / `to` günü ve planlı ziyaret liste satırının `workStatus` / `reportDeadline`'ı — üçü de "bugün" / gün kuralı | **main'de kod yok**. Sıra OD-12 A: hangisi ikinci birleşirse saati o kullanır. **FU09 önce birleşirse** (tur 2 F-6) FU11 envantere üç satır ekler — A35 `ConfirmPlannedVisitHandler` gün kuralı (DL-2; AC-13'e satır: T₁'de Bakü temsilcisinin 15 Aralık planı 409 `visit_confirm_past_day`, 16 Aralık planı 200; S-13'e satır) ve A36 rapor listesi `from` / `to` günü (DL-3; kimin bölgesi (tur 3 F-6): `from` / `to` verilmezse liste FU09'daki gibi tam döner, FU11 varsayılan pencere eklemez (tur 4 F-24; FU09 Mobil notu madde 5); verilen sınır her satırın `executedAt` gününe uygulanır ve o gün **satırın kaynağının** (temsilcinin) bölgesiyle — FU09'un "temsilcinin bölgesi" ifadesi (FU09 §8, Mobil notu madde 5) bu satır kuralıdır, temsilcinin kendi listesinde ikisi aynıdır; A35 ziyaret başına kuraldır, ziyaretin kaynağının bölgesi; AC-16'ya satır: `ExecutedAt = 2026-12-15T21:00Z` olan rapor Bakü temsilcisinde `from=2026-12-16` ile içeride; S-16'ya satır) ve A39 `ListPlannedVisitsHandler` satırındaki `workStatus` / `reportDeadline` (DL-3; her satırın kaynağı, `ZonesForAsync`; AC-15'e satır: liste ayrıntıyla aynı değeri verir; S-15'e satır — FU09 tur 6 F-19). A36 satır kuralı, A30 (kanıt işaretleri) çağıranın liste penceresidir; ikisi OD-4'ün iki yarısıdır, çelişmez. FU11 önce birleşirse bu üç noktayı FU09 bağlar |
| MOD-0155-FU08 (draft; paket dalı `docs/crm/mod0155-fu08-pack-02`, 6b0c4b517, tur 7 F-38; kod dalı `feature/crm/mod-0155-fu08-workcenter-visit-provider`) | Dört UTC kuralı: (1) `VisitReportDeadline.For(DateOnly)` imzası (`report_missing` kaleminin `dueAt`'i, FU08 :246); (2) saatsiz ziyarette `dueAt` "günün sonu, UTC" (:246); (3) kalem penceresi [bugün − 2, bugün] ve 00:00Z kilit anı (:294-296, AC-9 :671); (4) iade iptalinde "`PlannedDate` ≥ bugün (UTC)" (:367-368, K-FU08-6) | **main'de kod yok.** **FU08 önce birleşirse** (K-FC-16 bunu öngörür) FU11 dördünü de A37 olarak envantere ve DL-3'e ekler: kilit yeni imzayla, gün sonu (ertesi günün `StartOfDay`'i), pencere ve iade kapsamının "bugün"ü ziyaretin kaynağının bölgesiyle; AC-15 ve AC-17'ye, S-15 ve S-17'ye birer satır. `VisitWorkItems` koruma taramasına kendiliğinden girer (§3.5), ama (4) `VisitPlanning` altında yazılır ve orada da taranır. (4) token'sız olay tüketicisinde de çalışır (FU08 §4.2 U-1): orada 1. halka sorulamaz, gün UTC'ye düşer — birleşme anında ölçülüp yazılır. **FU11 önce birleşirse** aynı dört noktayı FU08 bağlar (tur 2 F-6). FU08 paketi FU11'i anmıyor; önerilen karşı satır §20'de |
| WP-VW-W4-FIX-f (eczane stok adedi; PR 594 ile main'de, 1a4a09d44) | — | ortak dosya yok (`VisitReportV2Rules.cs` ve eczane rapor ekranı; FU11 `VisitReportV2Handlers.cs`'e dokunur) |
| WP-VW-W4-FIX-g (onaylı; kod yok) | `WorkspaceVisitDto`'ya `visitDepth`, plansız ziyaret gövdesi ve penceresi (`visit-workspace.js`) | DL-4 ve DL-5 ile ortak dosya; ayrıca DL-2 dosyaları (`CreatePlannedVisitHandler.cs`, `VisitPlanningEngine.cs`, `ContactPeriodStatusReader.cs`) ve DL-3 dosyası (`VisitReportV2Handlers.cs`) (tur 10 F-52). Sıra serbest; ikinci birleşen çakışmayı çözer ve kendi alanını öncekilerin ardına ekler. FIX-g'nin bu dört dosyada yeni gün kuralı yazmadığı birleşme anında ölçülür; yazdıysa §3 envanterine satır eklenir. FIX-g sonra birleşirse plansız ziyaret günü yine `todayYmd()`'den gelir |
| WP-VW-W4-FIX-i (onaylı; kodu yazılıyor) | hafta sonu sütunları "bugün cumartesi / pazar mı" sorusuna bağlı (`visit-workspace.js`, `workspace-core.js`) | DL-4 ile ortak dosya. FIX-i önce birleşir: o kuralın "bugün"ü de `todayYmd()`'den (§11.6) gelir, tarayıcı gününden değil; AC-24'e ve S-23'e satır: `2026-12-18T21:30Z`'de (Bakü 19 Aralık cumartesi 01:30, UTC cuma; T₁ değil — T₁ Bakü'de çarşambadır) hafta sonu sütunları açıktır (tur 10 F-49) |
| MOD-0155-FU10 (`ready-for-dev`) | ortak dosyalar `SubmitVisitReportHandler.cs`, `VisitPlanningModels.cs`, `details.js`; OD-7b ile planlı ziyaret sözleşmesi (`PlannedVisitContract.cs`, handler'ı) | davranış çakışması yok (FU10 alan siler, FU11 gün hesabını değiştirir); kendi sırası FU08 → MOD-0162-FU06 → FU09 → FU10 (K-FU10-7). FU11 bu sıradan bağımsızdır; ikinci birleşen metin çakışmasını çözer (tur 2 F-6) |
| MOD-0155-FU09 (7734c9de) ve FU10 — yalnız OD-13 için | `WorkspaceVisitDto`, `VisitCalendarItemDto`, `NamedTarget` | FU09 `WorkspaceVisitDto`'nun sonuna `VisitType` (string?) ekler (K-FU09-13); FU10 bu üç kayda alan eklemez. İkisi de alan silmez. FU10'un mimari kapısı ilk ikisini kök tür olarak tarar; `Latitude` / `Longitude` yasak sözcük değildir, kök listesi değişmez. **Birleşme kuralı:** hangi paket sonradan alan eklerse, önce birleşenin alanlarının **ardına** ekler; önce birleşenin alanı silinmez, yeri değişmez. Sıra serbest |
| WP-VW-W4-FIX-k (sahip onayı 2026-12-28; dal `docs/crm/wp-vw-w4-fix-k`) | yeni plan açarken dönemin bitiş günü `PlanningWeekCalendar.Today` ile denetlenir (409 `planning_session_period_not_open`) | **main'de kod yok.** **FIX-k önce birleşirse** FU11 envantere A40'ı ekler: `CreatePlanningSessionHandler`, DL-2 (dosya zaten DL-2'de), bölge planın kaynağının (temsilcinin) bölgesi; AC-13'e satır: T₁'de Bakü temsilcisi bitiş günü 15 Aralık olan dönemle 409, 16 Aralık olanla 201 alır; S-13'e satır. FU11 önce birleşirse saati FIX-k bağlar |
| MOD-0149 kurum kaydı (`Account.cs:31-32`) ve MOD-0149-FU02 (main'de, b321fb4b6) | durak koordinatının kaynağı ve görünürlük kuralı (OD-13, §3.6) | var (main); koordinatın doluluğu kurum kaydına bağlıdır, FU11 doldurmaz |

## 8. Runtime Constraints

- **Port ve çağrı yolu.** CRM Service 5061; Platform Service 5057; MDM 5059 (`AGENTS.md` §3). CRM, Platform ve MDM'yi
  Gateway (5000) üzerinden çağıranın token'ıyla okur (koltuk okuyucusu ve ön sipariş MDM istemcisi kalıbı). Servis
  portu çağrılmaz.
- **Kiracı.** Saat her çağrıda `tenantId` alır; önbellek anahtarı (tenantId, resourceId); kiracılar arası bölge
  sızmaz (AC-5). Sabit ya da varsayılan kiracı yok; GMG'nin kimliği depoya yazılmaz.
- **Gecikme (tur 2 F-7, tur 4 F-21).** Bir istekte dış çağrılar: koltuk okuması (tek temsilci `GetAsync`, çok temsilci
  tek `LookupAsync` çağrısı, okuyucu içinde 100'erli HTTP partileri; HTTP çağrısı başına 3 sn, tekrar dahil — okuyucunun
  kendi bütçesi, saat ek bütçe sarmaz, §3.1), farklı tüzel kişilik başına bir MDM okuması (okuma başına min(3 sn, kalan);
  istek başına toplam 5 sn) ve 2. halkaya düşen varsa bir Platform kiracı saat dilimi okuması (toplam 3 sn, tekrar dahil —
  koltuk okuyucusunun profili). Koltuk okuması zaman aşımına düşerse MDM hiç
  çağrılmaz. En kötü durum (tur 3 F-7 düzeltmesi): tek temsilcide koltuk 3 + MDM 3 + kiracı 3 ≈ **9 sn**; çok temsilcide
  koltuk partisi başına 3 + MDM 5 + kiracı 3 sn. Her zaman aşımı bir sonraki halkaya düşer (OD-5). Kanıt: yerel 97c5'te çalışma alanı takvimi p95
  artışı ölçülür ve E2 raporuna yazılır; eşik +300 ms (OD-8 A).
- **Hiçbir okuma saat yüzünden 5xx dönmez** (OD-5). Yazma denetimleri de aynı zinciri kullanır (OD-5 A kararı);
  geri düşüş günlüğe yazılır.
- **IANA / Windows.** `TimeZoneInfo.FindSystemTimeZoneById` / `TryFindSystemTimeZoneById` .NET 8'de iki biçimi de
  çözer (ICU); Platform'un saat dilimi seçim listesi ana makinenin sistem bölgelerinden gelir
  (`PlatformLookupProvider.cs:476-496`) — Windows ana makinede Windows kimliği (`Azerbaijan Standard Time`), Linux'ta
  IANA kimliği yazılır. Saat ikisini de kabul eder, yanıtta her zaman IANA döner. Canlı ana makinenin işletim sistemi bu
  depoda yazılı değil (doğrulanmadı — §19).
- **Durak koordinatı (OD-13)** okuma eklemez: iki takvimdeki toplu kurum okuması sayısı aynı kalır (AC-36). Koordinat günlüğe yazılmaz.
- **Soft delete, kiracı yalıtımı, yetki** değişmez. **GlobalEntity yok.**

## 9. Layout & Shell Contract

- `shell: tenant`. Dokunulan sayfaların yerleşimi değişmez (tek görünüm farkı `PlannedVisits/Create.cshtml`'deki betik satırı, §5); `Layout = "_LayoutTenantShell";` bugün AÇIKÇA yazılı ve
  öyle kalır: `frontend/Diten.Web/Views/CRM/VisitWorkspace/Index.cshtml:7`, `frontend/Diten.Web/Views/CRM/VisitPlanning/Details.cshtml:8`;
  OD-7b ile `Views/CRM/VisitEvidenceSettings/Index.cshtml:7`, `Views/CRM/PlannedVisits/Create.cshtml:7`
  (AC-26). Yeni görünüm yok. UAS-001 (yetkisiz kullanıcıya iskelet çizilmez) değişmez.

## 10. Backend File Convention

Mevcut CQRS düzeni korunur; FU11 yeni komut, sorgu ya da handler yazmaz. `ICrmBusinessClock` bir Application servisidir
(`Application/Common/`, `ExternalRecipientLanguageResolver` emsali), MediatR handler'ı değildir; uygulaması Platform ve
MDM'yi mevcut Application portları (`IOrganizationSeatReader`, `ILegalEntityCountryReader`) üzerinden okur, kendi HTTP
istemcisi yoktur (OD-2 A kararının kiracı saat dilimi okuyucusu hariç — `Infrastructure/` altında, port Application'da). `Response<T>` zarfı aynen.

## 11. Frontend File Contract

### 11.1 Web Ziyaret Çalışma Alanı

- Bugün: `const todayYmd = () => new Date().toISOString().slice(0, 10);` (`visit-workspace.js:58`) — tarayıcının **UTC**
  günü. Bakü'de 00:00–04:00 arasında bir önceki gün; FU11 sunucusu yerel günü kullanınca plansız ziyaret gönderimi
  (`visit-workspace.js:1256`, sunucu kuralı A10) 422 alır. Bu yüzden DL-4, DL-2 ile **aynı sürümde** çıkar.
- FU11: `todayYmd()` günü takvim yanıtının `today`'inden, gün değişmişse ilerletilmiş olarak verir (§11.6); ilk yüklemede
  (yanıt gelmeden) tarayıcı günüyle hafta istenir, yanıttaki `today` farklı haftadaysa durum `today`'in haftasına çekilir ve
  takvim bir kez yeniden istenir. Takvim okuması **başarısız** olursa (`load` hatada `state.data`'yı boşaltır, `visit-workspace.js:119`) son
  geçerli yanıtın `today` / `timeZone` / geliş anı ayrıca saklandığı için korunur; tarayıcı gününe dönülmez (tur 9 F-43). Yanıtta `today` yoksa (eski sunucu) ekran bugünkü gibi çalışır: gün, tarayıcının bugünkü ifadeyle
  hesaplanan günüdür (tur 7 F-34; mobil notu 3 ile aynı kural). Bu ifade dosyada tek yerde kalır: ilk istek ve `today`'siz yanıt.
  `workspace-core.js` (`:284` `ymd` UTC biçimleyicisi) değişmez — tarih biçimlemesidir, "bugün" değil.
- OD-13'ün `latitude` / `longitude` alanları Web'de çizilmez; ekran değişmez.

### 11.2 Web Ziyaret Planlama ayrıntısı (OD-10)

- `weeks.js`, `doctor-panel.js`, `details.js` "bugün"ü tarayıcının **yerel** gününden alıyor (`weeks.js:54-56`,
  `doctor-panel.js:115`, `details.js:829`). Bakü'deki tarayıcı için doğru, başka bölgedeki yönetici için yanlış.
  OD-10 A kararı: üç dosya da oturum ayrıntısının `today`'ine, `page.js`'teki tek yerden geçer (§11.6; `today` yoksa bugünkü
  tarayıcı günü). `details.js:116` ve `form.js:56` "gelecek Pazartesi" hesabı (yeni plan formu) değişmez.

### 11.3 Golden / BL-440

Dokunulan JS dosyaları takvim ve ayrıntı sayfalarınındır; liste ekranının `Index.cshtml` / `_DataTable.cshtml` /
`_Filter.cshtml` / `index.js` dosyalarına dokunulmaz — `verify_datatable_page.py` koşturulmaz (§5 DL-4: `VisitPlanning/index.js`
bilerek dışarıda).

### 11.4 Metin

Yeni kullanıcı metni yok; mevcut "Bugün" rozeti (`L.TodayBadge`) aynen. OD-7 A: ekranda saat dilimi etiketi yok, yeni
resx anahtarı yok. Etiket ileride istenirse ayrı iştir ve 7 dil (en, tr, fr, es, zh, ar, ru) kuralı geçerlidir (§20).

### 11.5 UTC gününü kullanan iki form (OD-7b)

Sahip kararı, 2026-12-25: «Ziyaret oluşturma ve kanıt istisnası formları yerel günü kullanır.» (§18, OD tablosu).

- **Kanıt istisnası formu.** Bugün başlangıç günü, en küçük tarih ve ön denetim `C.todayUtc(Date.now())`'dan gelir
  (`visit-evidence-settings.js:811-816`, `:847`, `:874`; `evidence-core.js:215`); sunucu kuralı A27 yerele geçince ret
  `visit_evidence_exception_invalid`. FU11: temsilci seçilene kadar tarih boş, `min` yok; seçilince zaten yapılan etkin politika
  okumasının (`:860`) `today`'i başlangıç gününe (kullanıcı yazmadıysa), `min`'e ve ön denetime geçer. `today` yoksa istemci
  geçmiş gün denetimi yapmaz, kararı sunucu verir. Form gece yarısını açık geçerse §11.6.
- **Planlı ziyaret oluşturma formu.** Bugün `PlannedDate = DateTimeOffset.UtcNow` (`PlannedVisitsController.cs:84`); A10 yerele geçince
  `planned_visit_date_in_past`. FU11: denetleyici günü doldurmaz; `form.js` zaten okuduğu sözleşmenin (`:61`) `today`'ini
  yalnız oluşturmada ve alan boşken yazar. Sözleşme okunamazsa alan boş kalır (zorunlu alan, kullanıcı seçer). Form gece yarısını açık geçerse §11.6.
- İki form da DL-2 / DL-3 ile **aynı sürümde** çıkar (§11.1 ile aynı gerekçe). Yeni metin yok.

### 11.6 Gün değişince: tek kural (tur 7 F-33)

`today` yanıtın geldiği andaki gündür. Bugün Web günü her çağrıda canlı hesaplar (`visit-workspace.js:58`); `today` olduğu gibi
saklanırsa gece yarısını açık geçen sekme dünü gönderir (plansız ziyaret açma ve kaydetme takvimi yeniden okumaz, `:1210-1220`,
`:1248-1261`). Bu yüzden Web'in her yerinde ve mobilde aynı kural geçerlidir:

> **bugün = yanıttaki `today` + yanıtın geldiği andan şimdiye, `timeZone` bölgesinde değişen gün sayısı** (en az 0).

- **Tek yer.** `VisitPlanning/format.js`'e `businessToday({ today, timeZone, readAt }, now)`; `readAt` yanıtın geldiği cihaz anıdır.
  Gün `Intl.DateTimeFormat` ile, `timeZone` bölgesinde, parçalarından (`formatToParts`; Gregoryen takvim, Latin rakam) okunur. Bölge
  tanınmazsa `today` olduğu gibi döner; `today` yoksa `null` döner ve ekran kendi "`today` yok" kuralını uygular (§11.1, §11.2, §11.5).
- **Neden saatten doğrudan değil, farktan.** Ölçüm (Node 16, ICU 2022f, 2026-12-26; paket yazarının denemesi, üretim kodu değil):

  | Durum (`today` = 15 Aralık, Bakü; 19:50Z'de okundu, 20:10Z'de soruldu) | Bu kural | Yalnız cihaz saati + `timeZone` |
  |---|---|---|
  | Cihaz saati doğru | 16 Aralık (doğru) | 16 Aralık |
  | Cihaz saati 3 gün ileri | 16 Aralık (doğru) | 19 Aralık |
  | Cihaz saati 3 gün geri | 16 Aralık (doğru) | 13 Aralık |
  | Cihaz saati 3 saat geri | 15 Aralık (gün 3 saat geç değişir) | 15 Aralık |
  | Tanınmayan bölge | 15 Aralık (`today`) | hesaplanamaz |

  Cihazın saat **dilimi** ayarı sonucu değiştirmez (New York ayarıyla aynı sonuç). Her kullanımdan önce takvimi yeniden okumak
  seçilmedi: günün değiştiğini anlamak yine bir saat ister ve her pencere açılışına bir okuma ekler.
- **Şüpheli okuma yenilenir (tur 9 F-42).** `readAt`'in bölge günü `today`'den farklıysa (cihaz birkaç dakika ileri ya da yanıt gece
  yarısını geçerken gelmiş) farktan sayma günü bir gün geride tutar; cihaz gerideyse günü bir gün **ileri** atar (tur 10 F-50: cihaz 2
  dakika geri, okuma 20:01Z, `today` 16 Aralık → 20:02Z'den sonra 17 Aralık). Bu yüzden **çalışma alanı**, günü bir isteğe koymadan
  önce fark varsa ve okuma 10 dakikadan eskiyse takvimi yeniden okur; sonra kural yeni yanıtla işler. Planlama ayrıntısında bu yenileme
  **yoktur** (tur 11 F-53): gün kapalı çizilince tarayıcı bırakma olayını hiç göndermez, yani yenileyecek an yoktur; durum bilinen sınırdır
  (aşağıda). Cihaz saati günlerce yanlışsa fark kalıcıdır: en çok 10
  dakikada bir ek okuma olur, sonuç yine doğrudur. Yeniden okuma başarısızsa eldeki değerle sürülür.
- **Son söz sunucunun.** Plansız ziyaret 422 `unplanned_visit_today_only` alırsa Web takvimi bir kez yeniden okur (`load(true)`),
  penceredeki günü yeniler ve bugünkü hata metnini gösterir; isteği kendiliğinden yeniden göndermez. Geçen güne taşınan ziyareti sunucu
  400 `pin_not_working_day` ile reddeder (`PlanningDayPins.cs:105`); planlama ayrıntısı bu yanıtta oturumu bir kez yeniden okur, "bugün"ü
  yeniler ve bugünkü hata metnini gösterir (`weeks.js:562-563`), taşımayı kendiliğinden yinelemez.
- **Çalışma alanı.** Plansız ziyaretin günü kaydetme anında yeniden hesaplanır (`C.unplannedBody(target, todayYmd(), …)` çağrısı aynen
  kalır); pencerenin yazdığı gün de yenilenir.
- **Planlama ayrıntısı.** `page.js` `setSession` geliş anını tutar, üç dosyanın "bugün"ü oradan gelir. Bırakma kuralı bugün de bırakma anında
  çalışır (`weeks.js:604-605` → `dropDays` `:568`; `details.js:1696`): geçen gün, çizimde açık görünse bile bırakmayı almaz.
- **Kanıt istisnası ve planlı ziyaret formları (tur 9 F-41).** Sunucu yalnız geçmiş günü reddeder; ileri kaymış gün hatasız kaydolurdu.
  Bu yüzden kendiliğinden dolmuş ve kullanıcının dokunmadığı gün gönderimden önce **yeniden okunur**: form kaynağını (etkin politika ya da
  sözleşme) bir kez daha okur ve o yanıtın `today`'ini yazar; `min` ve ön denetim de o günü kullanır. Okuma başarısızsa (ağ hatasında
  istisna atan `getJson` dahil, `form.js:50-51`; istisna yakalanır) gün yukarıdaki kuralla ilerler ve form yine gönderilir. Kullanıcının yazdığı gün hiçbir zaman değiştirilmez ve onun için okuma yapılmaz.
- **Bilinen sınır.** Açık sekmede zamanlayıcı yoktur: rozet ve kartların sunucudan gelen `workStatus`'u bir sonraki çizim ya da okumada
  yenilenir (bugünkü davranış). Cihaz saati sekme açıkken düzeltilirse gün bir sonraki okumaya kadar yanlış ilerleyebilir. Geri kalan günü sunucu reddeder; ileri giden günü
  plansız ziyarette sunucu reddeder, iki formda yeniden okuma önler. Yeniden okuma da başarısızsa ileri günle kayıt oluşabilir.
- **Bilinen sınır — planlama ayrıntısında yanlış cihaz saati (tur 11 F-53…F-55).** Cihaz saati yanlışsa (ileri: cihazın gece yarısından
  gerçek gece yarısına kadar; geri: gece yarısından hemen sonra, saat farkı kadar süre içinde okunmuş oturumda) gün erken ilerler ve
  bugünün sütunu ile sekmesi bırakmayı almaz, "Güne taşı" penceresi o günü göstermez. Yanlış kayıt oluşmaz; sayfa yenilenince düzelir.
  Aynı erken gün üç görüntüyü de kaydırır: hekim paneli bugünün ziyaretini "sıradaki ziyaret" saymaz, bugünün taslak ziyareti onaylı
  görünür, pazar günü hafta şeridindeki "Bugün" sonraki haftaya geçer. Cihazın saati **ve** saat dilimi verisi doğruysa bu durum yoktur;
  bölge verisi eskiyse saat doğruyken de olur (KZ: eski veri +6, bugünkü kural +5; tur 12 F-58).

## 12. Validation Rules

Yeni kullanıcı girdisi yok. Mevcut kurallar aynı hata koduyla kalır; yalnız "bugün"ün tanımı değişir:

| Kural | Kod | FU11 sonrası "bugün" |
|---|---|---|
| Plansız ziyaret yalnız bugüne | 422 `unplanned_visit_today_only` | ziyaret sahibinin yerel günü |
| Taslak olmayan planda geçmiş tarih | `planned_visit_date_in_past` | aynı |
| Günü geçen ziyaret iptal edilmez | 409 `visit_cancel_past_day` | aynı |
| Ziyaret yalnız kendi gününde başlatılır | 409 `visit_not_today` | aynı |
| Günü gelmeden sonuç / rapor yok | 409 `visit_not_yet_due` | aynı |
| Teslim süresi geçti | 409 `visit_report_deadline_passed` | yerel gece yarısından (§3.3) |
| Geçmiş hafta yeniden açılmaz | 409 `week_in_past` | oturum sahibinin yerel günü |
| Tarih girdisi `yyyy-MM-dd` | değişmez | — |

## 13. Failure Path to Verify

| Senaryo | Beklenen |
|---|---|
| Bakü temsilcisi, 2026-12-15T21:30Z (yerel 16 Aralık 01:30), 16 Aralık ziyaretini başlatır | 200 (bugün UTC'de 409 `visit_not_today`) |
| Aynı anda 15 Aralık ziyaretine (başlatılmamış) ek ürün yazmaya çalışır | 409 `planned_visit_extra_products_closed` (bugün UTC'de 200; A38) |
| Aynı anda kanıt istisnası ya da planlı ziyaret formunu açar (OD-7b) | önerilen gün 16 Aralık; gönderim geçmiş gün reddi almaz |
| Aynı anda 15 Aralık ziyaretini iptal etmeye çalışır | 409 `visit_cancel_past_day` (bugün UTC'de 200) |
| Koltuğu yok / koltukta tüzel kişilik yok / MDM ülkesi tablo dışı (`XX`) | 2. halka (kiracı saat dilimi, OD-2 A) ya da UTC; 200; `timeZone` düşülen halkanın |
| Platform koltuk okuması 503 / zaman aşımı | zincir devam eder; okuma 200, yazma kuralı düşülen bölgeyle; `crm.business_clock.fallback` günlüğü |
| MDM 403 (çağıranda `mdm.legal-entities.read` yok) | aynı (1. halka sorulamadı) |
| Kiracı saat dilimi kimliği ana makinede yüklenemez (`Mars/Olympus`) | bir sonraki halka; istisna yok |
| Yönetici (koltuk okuma anahtarı yok) temsilcinin takvimini okur | satır kuralları 2. / 3. halkayla (OD-4); 5xx yok |
| Durağın kurumu yok, silinmiş ya da koordinatsız (OD-13) | 200; `latitude` ve `longitude` ikisi de `null` |
| Kurum temsilcinin bölgesinden çıkmış, ziyaret onun (OD-13) | satırda kurum adı ve koordinat birlikte gelir; kurum kartı 404 (FU02, değişmez) |
| Başka kiracının ziyareti | 404 (değişmez) |
| Sekme ya da uygulama gece yarısını açık geçer, yanıt önbellektedir (tur 7 F-33) | gün §11.6 kuralıyla ilerler; yine de eski gün giderse 422 `unplanned_visit_today_only` gelince takvim, 400 `pin_not_working_day` gelince oturum bir kez yeniden okunur (tur 10 F-50); istek kendiliğinden yinelenmez |
| Takvim okuması başarısız (tur 9 F-43) | son geçerli `today` / `timeZone` / geliş anı kullanılır; hiç geçerli yanıt gelmediyse §11.1'in ilk istek kuralı |
| Dağıtımdan önce açılmış sekme (tur 9 F-47) | eski betik UTC gününü gönderir, plansız ziyaret 422 alabilir; sayfa yenilenince düzelir (§19) |
| Tarayıcı `timeZone`'u tanımaz | `today` olduğu gibi kullanılır; hata yok |
| Eşzamanlı yazma (sürüm çakışması) | bugünkü 409 sürüm çakışması; FU11 sırayı değiştirmez |
| Yetkisiz çağıran | bugünkü 403 (uç kapıları değişmez) |
| Arka plan taraması, token yok | UTC kilidiyle (OD-3 A); tarama Platform / MDM çağırmaz, durmaz, istisna fırlatmaz |

## 14. Authorization Convention

- **Yeni izin anahtarı yok; hiçbir uç kapısı değişmez.** CRM kiracı modülüdür; `Platform.*` biçimi kullanılmaz.
- **Aktör:** kullanıcı (HTTP) ve CRM arka plan işi (bildirim taraması; token yok — OD-3).
- **Platform / MDM okumaları çağıranın token'ıyla** yapılır; çağıranın kendi koltuğu anahtarsızdır, başkasının koltuğu
  `platform.organization-seats.read` ister, tüzel kişilik `mdm.legal-entities.read` ister. Bu anahtarlar FU11 ile
  verilmez; yoksa zincir düşer (OD-4, E-0).
- **Durak koordinatı (OD-13)** iki takvimin mevcut kapısına bağlıdır (çalışma alanı `crm.visit-report.read` + `crm.visit-plan.read`, eski takvim `crm.visit-report.read`; başkasının takvimi için
  `crm.planned-visit.read-all`); kurum adıyla aynı kural (§3.6).
- **OD-2 A / OD-2b** Platform'daki yeni uç (`GET api/platform/tenant-security/time-zone`) kiracı aktörüne açık, yalnız
  çözülmüş kiracının saat dilimini döndürür (yol parametresinde kiracı kimliği yok — kiracılar arası okuma yapısal olarak
  imkânsız; `platform_admin` / `partner_admin` ara katmanda 403). Kapı: `[Authorize]` + `[LoginOnly(reason)]`; yeni izin
  anahtarı yok. Bu, Çekirdek kural 3'ün ("her eylem `[HasPermission]`") DCP-004 BL-410 istisnasıdır: Platform'da anahtarsız
  eylem adlı `[LoginOnly]` işaretiyle ve sabitlenmiş listeyle (`LoginOnlyEndpointGuardTests.cs:37-65`) izin verilir (tur 2 F-1).

## 15. Gateway / API Routing Decision

Karar: CRM tarafında Gateway değişikliği **gereksiz**. FU11 yeni CRM ucu açmaz; eklemeli alanlar (OD-13 dahil) mevcut
`/api/crm/visit-workspace/{everything}` (`ocelot.json:3476-3484`) ve `/api/crm/visit-report/{everything}`
(`ocelot.json:3458-3466`) rotalarından ve ziyaret planlama rotasından geçer. Koltuk okuması mevcut
`/api/platform/organization/seats/{userId}` ve `/seats/lookup` rotalarını kullanır (`ocelot.json:244`, `:276`).

**OD-2b kararıyla (2026-12-16):** uç `GET api/platform/tenant-security/time-zone`; mevcut `/api/platform/tenant-security/{everything}` rotası (`ocelot.json:301-315`,
GET dahil) ve iki kiracı ara katmanı listesi onu zaten taşır. Gateway görevi YOKTUR; bu paket `ocelot.json`'a ve Gateway
koduna dokunmaz. Reddedilen seçenek: ayrı `api/platform/tenant-context/time-zone` yolu (iki ara katman listesine birer
satır + yeni Ocelot rotası).

## 16. Acceptance Criteria

Sabit saat: `2026-12-15T21:30:00Z` = Bakü 16 Aralık 2026 Çarşamba 01:30 ("**T₁**"). Hafta sınırı: `2026-12-20T22:00:00Z`
= Bakü 21 Aralık Pazartesi 02:00 ("**T₂**"). "Bakü temsilcisi" = birincil koltuğunun tüzel kişiliği MDM'de `AZ` olan
temsilci; "UTC temsilcisi" = zinciri UTC'ye düşen temsilci.

**DL-1 — saat, zincir, teslim kuralı, koruma**
- [ ] AC-1 (zorunlu) — Bakü temsilcisi için `ZoneForAsync` → `IanaId = "Asia/Baku"`, `Source = country`; T₁'de `TodayForAsync` → `2026-12-16`; UTC temsilcisi için `2026-12-15` (S-1).
- [ ] AC-2 (zorunlu) — Zincir sırası (OD-1 A: tüzel kişilik ülkesi → kiracı saat dilimi → UTC): (a) koltuk yok, (b) koltukta tüzel kişilik yok, (c) MDM ülkesi tablo dışı (`XX`), (d) MDM ülkesi boş, (e) bölge kimliği ana makinede yüklenemez → her biri bir sonraki halkaya geçer; son halka UTC ve `Source = utc`; her durum ayrı test satırı (S-2).
- [ ] AC-3 (zorunlu) — OD-5 A: Platform koltuk okuması "sorulamadı" ya da MDM 403 / 5xx / zaman aşımı → zincir devam eder, saat istisna fırlatmaz, okuma ucu 200 döner, yazma kuralı düşülen bölgeyle çalışır (503 yok) ve `crm.business_clock.fallback` uyarısı günlüğe bir kez yazılır ; ayrıca gerçek `MdmLegalEntityCountryReader`, iptal edilene kadar bekleyen sahte HTTP işleyicisiyle ve milisaniyelik bütçeyle (`CrmBusinessClockBudgets`, §3.1): okuma 200, temsilci 2. halkaya düşer, istisna yok (tur 3 F-7); 3 tüzel kişilik ve iptal edilene kadar bekleyen okuyucuyla **tam iki** tüzel kişilik sorulur, üçüncüsü sorulmadan 2. halkaya düşer; verilen bütçeler sırayla okuma bütçesi ve kalanıdır (varsayılan değerlerle 3 ve 2 sn; saatin verdiği bütçe listesi ölçülür, geçen süre değil — süre yalnız geniş bir üst sınırla, istek bütçesi + 5 sn, denetlenir; tur 5 F-30); çağıran belirteci iptal edilince `OperationCanceledException` yayılır ve "sorulamadı" sayılmaz (tur 4 F-21) (S-3).
- [ ] AC-4 (zorunlu) — Windows kimliği (`Azerbaijan Standard Time`) ve IANA kimliği (`Asia/Baku`) aynı bölgeye çözülür; yanıttaki `timeZone` her ikisinde de `Asia/Baku`'dur; UTC için `"UTC"` (S-4).
- [ ] AC-5 (zorunlu) — İstek kapsamlı önbellek ve kiracı: aynı istekte aynı temsilcinin 50 satırı için koltuk okuyucusu 1, MDM okuyucusu 1 kez çağrılır; 150 farklı temsilci için koltuk okuyucusunun `LookupAsync`'i 150 kimlikle 1 kez çağrılır ve gerçek okuyucu + sahte HTTP işleyicisi satırında Platform'a 2 HTTP çağrısı gider (100 + 50; sayaç HTTP çağrısıdır, tur 4 F-21); bir parti düşerse (sahte işleyici o partide `TaskCanceledException` atar; ayrı satırda iki kez 503 döner — gerçek 3 sn beklenmez, tur 5 F-30) yalnız o partinin temsilcileri 2. halkaya düşer, diğer partinin sonucu korunur; 150 temsilcinin koltukları 2 tüzel kişiliğe bağlıysa MDM okuyucusu 2 kez, 2. halkaya düşen temsilciler için Platform kiracı saat dilimi okuyucusu istekte 1 kez çağrılır (tur 2 F-7); iki ayrı istek önbelleği paylaşmaz; A kiracısındaki çözüm B kiracısının aynı `resourceId`'sine dönmez (S-5).
- [ ] AC-6 (zorunlu) — OD-6 A (yerel duvar saati): `DeadlineFor` §3.3 tablosunun üç satırını tam verir (UTC, Bakü, Paris yaz saati sonu — Paris kilidi `2026-10-25T23:00:00Z`, geçen saatle hesaplanan `2026-10-25T22:00:00Z` DEĞİL); ileri sarılan bir bölgede yerel gece yarısı geçersizse kilit bir sonraki geçerli andır (test bölgesi uygulayıcı seçer, adı testte yazılı) (S-6).
- [ ] AC-7 (zorunlu) — Koruma testi (§3.5) üretim kaynağını tarar ve yeşildir; §17.1'deki sabotajların her biri onu kırmızı yapar (S-7).
- [ ] AC-8 (zorunlu) — UTC gerilemesi: bütün kiracı / temsilciler UTC'ye düştüğünde mevcut CRM testleri (`VisitPlanning/*`, `VisitWorkspace/*`, `VisitReport/*`, `VisitExecution/*`, `VisitEvidence/*`, `VisitNotifications/*`) iddiaları değişmeden yeşildir; `reportDeadline` değerleri bugünküyle bayt bayt aynıdır (S-8).
- [ ] AC-31 (zorunlu) — Platform ucu (OD-2b; tur 2 F-1, F-9, F-10): `TenantSecuritySettingsController.GetTimeZone` `[LoginOnly]` taşır, `[HasPermission]` taşımaz ve `ExpectedLoginOnly`'de listelidir; Platform `LoginOnlyEndpointGuardTests` yeşildir. `TenantTimeZoneEndpointTests` yedi ayrı satır: kendi kiracısının `Settings.Timezone`'u; ayar boşken `DefaultTimezone`; ikisi boşken `"UTC"`; çözülemeyen ayar + geçerli varsayılan → varsayılan; kimliksiz ve `X-Tenant-Id`'siz 400; kimliksiz ve başlıklı 401; `platform_admin` token'ı 403 (S-27, S-28).

**DL-2 — planlama ve çalışma alanı**
- [ ] AC-9 (zorunlu) — T₂'de Bakü temsilcisinin oturum ayrıntısında 14 Aralık haftası `past`, `currentWeekStart = 2026-12-21`; UTC temsilcisinde 14 Aralık haftası güncel; oturum listesinde iki temsilcinin oturumu aynı istekte kendi bölgesiyle durumlanır (S-9).
- [ ] AC-10 (zorunlu) — T₂'de Bakü temsilcisi 14 Aralık haftasını yeniden açarsa 409 `week_in_past`; aynı anda UTC temsilcisi açabilir (S-10).
- [ ] AC-11 (zorunlu) — Plan üretimi T₂'de Bakü temsilcisi için 21 Aralık haftasından başlar (14 Aralık haftası üretilmez); önizleme önbelleği T₁'den önceki ve sonraki yerel günde farklı anahtar üretir (aynı UTC gününde bile) (S-11).
- [ ] AC-12 (zorunlu) — Çalışma alanı takvimi T₂'de Bakü temsilcisi için 14 Aralık haftasını `past` döndürür; yeniden planlama seçeneklerinin ilki T₁'de `2026-12-16`'dır (UTC temsilcisinde `2026-12-15`) (S-12).
- [ ] AC-13 (zorunlu) — T₁'de Bakü temsilcisi: plansız ziyaret `2026-12-16` için 201, `2026-12-15` için 422 `unplanned_visit_today_only`; planlı ziyaret oluşturma 15 Aralık için `planned_visit_date_in_past`, 16 Aralık için 201; 15 Aralık ziyaretinin iptali 409 `visit_cancel_past_day`; onaylı planın tarihini 15 Aralık'a güncellemek `planned_visit_date_in_past`; `UpdatePlannedVisitHandler` artık enjekte saati kullanır (sabit saatli test geçer) (S-13).
- [ ] AC-14 (zorunlu) — Hedef durumu: T₁'de Bakü temsilcisi için "bugün" 16 Aralık; `ExecutedAt = 2026-12-15T21:00Z` olan raporun son ziyaret günü `2026-12-16`'dır (UTC'de `2026-12-15`) (S-14).

**DL-3 — rapor, yürütme, kanıt, bildirim**
- [ ] AC-15 (zorunlu) — Çalışma durumu T₁'de Bakü temsilcisi için: 16 Aralık ziyareti `today` (UTC'de `planned`), 15 Aralık ziyareti `missed` (UTC'de `today`); ayrıntı (`GET api/crm/planned-visits/{id}`) ve takvim (`GET api/crm/visit-report/calendar`) aynı değeri verir; üçüncü uç, ek ürün yazımı (A38): T₁'de başlatılmamış 15 Aralık ziyaretine 409 `planned_visit_extra_products_closed` (UTC temsilcisinde 200), 16 Aralık ziyaretine 200 (tur 5 F-25) (S-15).
- [ ] AC-16 (zorunlu) — T₁'de 16 Aralık ziyareti için sonuç kaydı, rapor gönderimi (v1 ve v2) `visit_not_yet_due` VERMEZ; UTC temsilcisinde 409 `visit_not_yet_due` (S-16).
- [ ] AC-17 (zorunlu) — Bakü temsilcisinin 16 Aralık ziyareti için `2026-12-18T19:59:59Z`'de yedi uç — sonuç (`RecordVisitOutcomeHandler.cs:94`), v1 gönderim (`SubmitVisitReportHandler.cs:166`, `:259`), v2 gönderim (`VisitReportV2Handlers.cs:638`), yakalama ve bitirme (`VisitExecutionCommandHandlers.cs:367`), imza (`:525`), başlatma (`VisitQrCheck.cs:71`) — kilide takılmaz (tur 2 F-11), `2026-12-18T20:00:00Z`'de 409 `visit_report_deadline_passed` alır ve çalışma durumu `expired`'dır; yanıtlardaki `reportDeadline = 2026-12-18T19:59:59Z`; her uç ayrı test satırı (S-17).
- [ ] AC-18 (zorunlu) — Başlatma / QR "kendi gününde": T₁'de 16 Aralık ziyareti başlatılır (UTC temsilcisinde 409 `visit_not_today`); ziyaret özetinde `ExecutedAt = 2026-12-15T21:00Z` olan son ziyaretin günü Bakü temsilcisi için `2026-12-16`'dır (UTC'de `2026-12-15`; A34) (S-18).
- [ ] AC-19 (zorunlu) — Kanıt istisnası evresi temsilcinin yerel gününe göre: `StartDate = 2026-12-16` olan istisna T₁'de `Active`, UTC'de değil; etkin politika okuması ve politika çözümü aynı kararı verir; kanıt işaretlerinin varsayılan penceresi çağıranın yerel bugününde biter (OD-4); açık `from=to=2026-12-16` Bakülü çağıranda [`2026-12-15T20:00Z`, `2026-12-16T20:00Z`) aralığıdır: `StartedAt = 2026-12-15T21:00Z` içeride, `2026-12-16T21:00Z` dışarıda, liste ve özet aynı (tur 5 F-27) (S-19).
- [ ] AC-20 (zorunlu) — OD-3 A: gecikme taraması token istemeyen halkayla, yani UTC bölgesiyle çalışır ve Platform / MDM okuyucularını çağırmaz; Bakü temsilcisinin 16 Aralık ziyareti için e-posta `2026-12-18T20:00:00Z`'de (yerel kilit) DEĞİL, UTC kilidinden (`2026-12-19T00:00:00Z`) sonra tam bir kez gider (en çok ofset kadar geç, asla erken değil); e-postadaki `deadline` UTC kilidinden 1 sn öncedir (`2026-12-18T23:59:59Z`); tarama hiçbir durumda istisna fırlatmaz; sınır satırı (tur 2 F-13): kiracı saat dilimi `America/New_York` ve koltuğu olmayan temsilcide e-posta yine UTC kilidinden sonra gider ve bu, uygulama kilidinden (`2026-12-19T04:59:59Z`) önce olur — bilinen sınır olarak sabitlenir (S-20).
- [ ] AC-21 (zorunlu) — Hekim içgörüsü 90 gün eskimesi temsilcinin yerel gün farkıyla hesaplanır (yerel 90. gün güncel, 91. gün süresi dolmuş) (S-21).

**DL-4 — sözleşme eki, Web, mobil not**
- [ ] AC-22 (zorunlu) — `GET api/crm/visit-workspace/calendar`, `GET api/crm/visit-report/calendar`, `GET api/crm/visit-plan/sessions/{id}` yanıtları `data.today` (`yyyy-MM-dd`) ve `data.timeZone` (IANA) taşır (OD-7 A); öteki alanlar ve sıraları bugünkü gibidir (mevcut sözleşme testleri değişmeden yeşil; yeni test JSON anahtar listesini ölçer; ziyaret satırındaki iki koordinat alanı AC-34'tedir); `GET api/crm/visit-report/contract` metinlerinde ve kanıt istisnasının geçmiş gün hata metninde "UTC" geçmez, temsilcinin iş günü yazar (tur 5 F-28) (S-22).
- [ ] AC-23 (zorunlu) — `reportDeadline` biçimi değişmez (`yyyy-MM-ddTHH:mm:ssZ`, UTC); değeri §3.3'e uyar (S-17 ile birlikte S-22).
- [ ] AC-24 (zorunlu) — Web çalışma alanı "bugün"ü yanıtın `today`'inden alır: Web testi sahte yanıtta `today = "2026-12-16"` ve tarayıcı saati `2026-12-15T21:30Z` iken "Bugün" rozeti 16 Aralık sütunundadır ve plansız ziyaret gövdesi `plannedDate = "2026-12-16"` taşır; `visit-workspace.js`'te "bugün" için `toISOString().slice(0, 10)` yalnız tek yerde kalır (ilk istek ve `today`'siz yanıt, §11.1); `today` taşımayan yanıtta ekran bugünkü gibi çalışır, o günkü duman betikleri değişmeden yeşildir (tur 7 F-34); WP-VW-W4-FIX-i main'deyse `2026-12-18T21:30Z`'de (Bakü 19 Aralık cumartesi 01:30, UTC cuma) hafta sonu sütunları açıktır (S-23).
- [ ] AC-25 (zorunlu) — OD-10 A: planlama ayrıntısı (`weeks.js`, `doctor-panel.js`, `details.js`) "bugün"ü oturum yanıtından alır; Web testi tarayıcı günü başka bir **haftadayken** (şerit günü değil haftayı işaretler) hafta şeridinin "Bugün" işaretini ve sürüklenebilir günleri sunucu `today`'ine göre ölçer (S-24).
- [ ] AC-26 (zorunlu) — `Views/CRM/VisitWorkspace/Index.cshtml`, `Views/CRM/VisitPlanning/Details.cshtml`, `Views/CRM/VisitEvidenceSettings/Index.cshtml` ve `Views/CRM/PlannedVisits/Create.cshtml` `Layout = "_LayoutTenantShell"` satırını AÇIKÇA taşımaya devam eder.
- [ ] AC-27 (zorunlu) — Yeni kullanıcı metni yok (OD-7 A: saat dilimi etiketi yok): görünümlerde ve JS'de yeni sabit metin ve yeni resx anahtarı yok; resx eşlik testi yeşil (S-25).
- [ ] AC-28 (zorunlu) — Bu dalda yeni yazılan mobil not dosyası paketin "Mobil notu" bölümüyle aynı maddeleri taşır; iletim sahibin kararıdır ve FU11 canlıya çıkmadan mobil ekibe iletilmiş olur.
- [ ] AC-32 (zorunlu; OD-7b — sahip kararı, 2026-12-25) — Kanıt istisnası formu: etkin politika yanıtı seçilen temsilcinin `today` / `timeZone`'unu taşır (T₁'de Bakü temsilcisi `2026-12-16`, UTC temsilcisi `2026-12-15`); Web testi tarayıcı saati T₁ iken temsilci seçilmeden tarihin boş, seçilince başlangıç ve `min`'in `2026-12-16` olduğunu, 15 Aralık'ın istemcide `XErrPast` aldığını ölçer; kullanıcının yazdığı gün temsilci değişince ezilmez (S-29).
- [ ] AC-33 (zorunlu; OD-7b — sahip kararı, 2026-12-25) — Planlı ziyaret oluşturma formu: sözleşme yanıtı çağıranın `today` / `timeZone`'unu taşır; T₁'de Bakü temsilcisinin formu `2026-12-16` ile açılır; dolu alan ezilmez, düzenleme formu değişmez, sözleşme okunamazsa alan boştur; oluşturma sayfasının modelinde gün yoktur (S-30).
- [ ] AC-38 (zorunlu; tur 7 F-33) — Gün değişimi, ortak işlev ve çalışma alanı: takvim `2026-12-15T19:50Z`'de `today = "2026-12-15"`, `timeZone = "Asia/Baku"` ile okunmuş, saat yeniden okuma olmadan `20:10Z`'ye geçmişken plansız ziyaret gövdesi `2026-12-16` taşır, pencere ve bir sonraki çizimde "Bugün" rozeti 16 Aralık'tır; sunucu 422 `unplanned_visit_today_only` dönerse takvim tam bir kez yeniden okunur ve ikinci gönderim yapılmaz; `businessToday` §11.6 tablosunun beş satırını verir; cihaz 2 dakika ileriyken okunan takvim ertesi gün ilk plansız ziyarette bir kez yeniden okunur ve gövde doğru günü taşır, 10 dakika içinde ikinci okuma yapılmaz; takvim okuması başarısız olduktan sonra gün son geçerli yanıttan gelir, UTC gününden değil; şüpheli okumanın yenilemesi başarısızsa plansız ziyaret eldeki günle yine gönderilir (S-35, S-38).
- [ ] AC-39 (zorunlu; tur 7 F-33) — Gün değişimi, planlama ayrıntısı: oturum 15 Aralık'ta okunmuş, Bakü'de gün 16 Aralık'a geçmişken 15 Aralık sütununa ve sekmesine bırakma istek göndermez, 16 Aralık'a bırakma kaydeder; hafta şeridi ayrı bir satırdır, çünkü günü değil haftayı işaretler: oturum 20 Aralık pazar okunmuş, gün 21 Aralık pazartesiye geçmişken bir sonraki çizimde "Bugün" 21 Aralık haftasının kartındadır. `weeks.js` satırı ağ isteğinin gitmediğini, `details.js` satırı `request:move-visit` olayının yayılmadığını ölçer (yoksa öteki dosyanın denetimi sabotajı gizler); 400 `pin_not_working_day` gelince oturum tam bir kez yeniden okunur ve taşıma kendiliğinden yinelenmez (S-36).
- [ ] AC-40 (zorunlu; tur 7 F-33) — Gün değişimi, iki OD-7b formu: 15 Aralık'ta açılan ve gününe dokunulmayan form 16 Aralık'a geçildikten sonra `2026-12-16` gönderir; cihaz 3 saat ileri olup sunucunun günü hâlâ 15 Aralık'ken `2026-12-15` gönderir (gün yeniden okumadan gelir); kullanıcının yazdığı gün aynen gider; kanıt formunda kullanıcının yazdığı 15 Aralık gün değişince istemcide `XErrPast` alır; gönderim öncesi okuma başarısızsa (ağ hatası ve 5xx ayrı satır) iki form da ilerletilmiş günle gönderilir (S-37).

**DL-5 — durak koordinatı (OD-13 — sahip kararı, 2026-12-26)**
- [ ] AC-34 (zorunlu) — `GET api/crm/visit-workspace/calendar` ve `GET api/crm/visit-report/calendar` ziyaret satırında `latitude` ve `longitude` ziyaretin kurumunun değerleridir: yazılmış hekim ziyareti, taslak hafta ziyareti (yalnız çalışma alanı) ve hedefi eczane olan ziyaret ayrı test satırı; A ve B kurumunda çalışan hekimin B'ye yazılmış ziyareti B'nin koordinatını verir. İki alan, DL-5'ten önceki son anahtarın hemen ardında ve bu sıradadır; önceki anahtarlar ve sıraları bugünkü gibidir. Sonradan birleşen işin alanları (FU09 `visitType`, FIX-g `visitDepth`) bunların ardına gelebilir ve testi kırmaz (S-31).
- [ ] AC-35 (zorunlu) — Kurumsuz ziyaret, koordinatsız kurum, yalnız enlemi dolu kurum, silinmiş kurum ve başka kiracının kurumu: beş ayrı satırda iki alan da `null`; hiçbirinde `0` ya da başka bir değer yok, yanıt 200 (S-32).
- [ ] AC-36 (zorunlu) — Ek okuma yok: 1 ve 30 kurumlu pencerede kurum deposunun `ListByIdsAsync` çağrı sayısı DL-5 öncesiyle aynıdır (eski takvimde 1, çalışma alanında 2) ve `GetByIdAsync` çağrılmaz (S-33).
- [ ] AC-37 (zorunlu) — Görünürlük kurum adıyla aynıdır: temsilcinin bölgesi dışındaki kuruma yazılmış kendi ziyaretinde koordinat iki uçta da gelir (çalışma alanında kurum adıyla birlikte); `crm.planned-visit.read-all` taşıyan yönetici başka temsilcinin satırında da görür; taşımayan çağıran çalışma alanında 403 `resource_not_caller` alır, eski takvimde o satırı hiç görmez (S-34).

**Ortak**
- [ ] AC-29 (zorunlu) — Build 0 hata; CRM ve Web testleri ile mimari testler (`AuditTrailStandardTests`) yeşil; CRM `Debt` (167) ve `Exceptions` (0) değişmez (`AuditTrailStandardTests.cs:68`); denetim defterinde fark yok (S-26). DL-5 ayrı birleşirse aynı ölçüt onun birleşmesinde de aranır.
- [ ] AC-30 (zorunlu) — Canlı kabul (E4, §17.3): GMG'de bir AZ temsilcisi Bakü saatiyle 00:00–04:00 arasında Web çalışma alanında ve mobilde bugünün ziyaretini "Bugün" görür, başlatır ve plansız ziyaret ekleyebilir; bir önceki günün ziyareti "kaçırıldı" görünür; iki OD-7b formunun kaydettiği gün ekranda seçilen gündür (8. adım) ve gece yarısını açık geçen sekme yeni günle kaydeder (9. adım).

## 17. Test Expectations

### 17.1 Sabotaj → onu yakalayan test

Yeni test dosyaları `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/BusinessClock/`:
`CrmBusinessClockTests.cs` (zincir; sahte koltuk / MDM okuyucusu her çağrıyı sayar), `ReportDeadlineTests.cs`,
`BusinessClockGuardTests.cs`, `PlanningBusinessDayTests.cs`, `WorkspaceBusinessDayTests.cs`,
`PlannedVisitBusinessDayTests.cs`, `ReportBusinessDayTests.cs`, `ExecutionBusinessDayTests.cs`,
`EvidenceBusinessDayTests.cs`, `OverdueSweepBusinessDayTests.cs`, `BusinessClockContractTests.cs` (HTTP; JSON anahtarları). DL-5'in
testleri ayrı dosyadadır: `VisitWorkspace/VisitStopCoordinatesTests.cs` (sahte kurum deposu okuma sayar — `PlannedVisitTestDoubles.cs:80-98`).
Her test iş anı için sabit `TimeProvider` (T₁ / T₂) kullanır (emsal `PricingClock`, `PricingTestWorld.cs:201`). MDM bütçe
testleri (AC-3) ayrıca milisaniyelik `CrmBusinessClockBudgets` ve iptal edilene kadar bekleyen sahte okuyucu ya da HTTP
işleyicisi kullanır ve sorulan tüzel kişilik sayısıyla verilen bütçeyi ölçer; koltuk partisi testi (AC-5) `TaskCanceledException`
atan ya da iki kez 503 dönen sahte işleyici kullanır, süre ölçmez (§3.1, tur 5 F-30).

| # | Sabotaj (üretim kodunda) | Yakalayan |
|---|---|---|
| S-1 | Saatin `TodayForAsync`'inde `now.UtcDateTime`'ın gününü döndürmek | `CrmBusinessClockTests.Baku_rep_today_is_local` (AC-1) |
| S-2 | Tablo dışı ülkeyi `ForCountry` ile UTC'ye çevirip zinciri kesmek ya da bir halkayı atlamak | `CrmBusinessClockTests.Chain_falls_through_each_missing_ring` (beş satır) (AC-2) |
| S-3 | Okuyucu "sorulamadı" dediğinde istisna fırlatmak ya da 503 dönmek; saatin kendi bütçesiyle düşen `OperationCanceledException`'ı yakalamamak; istek başına MDM bütçesini kaldırmak (tur 3); okuma bütçesini kalan bütçeyle sınırlamamak; süzgeci kaldırıp çağıran iptalini de "sorulamadı" saymak; koltuk okumasını dış bütçeyle sarmak (tur 4) | `CrmBusinessClockTests.Unavailable_falls_back_never_throws` + `BusinessClockContractTests.Read_is_200_when_platform_down` + `CrmBusinessClockTests.Real_mdm_reader_timeout_falls_back` + `.Mdm_budget_per_request` + `.Mdm_read_budget_capped_by_remaining` + `.Caller_cancel_propagates` (AC-3) + `.Seat_batch_timeout_keeps_other_batch` (AC-5) |
| S-4 | Windows kimliğini IANA'ya çevirmeden yanıta yazmak | `CrmBusinessClockTests.Windows_and_iana_ids_answer_iana` (AC-4) |
| S-5 | Önbelleği tekil (singleton) yapmak, anahtardan kiracıyı çıkarmak, çok temsilcide tek tek okumak ya da MDM / kiracı saat dilimi okumasını temsilci başına yapmak | `CrmBusinessClockTests.Request_cache_and_tenant_key` (çağrı sayaçları) (AC-5) |
| S-6 | Teslim süresini UTC gece yarısından hesaplamak ya da yaz saatinde geçen saati kullanmak (OD-6 A) | `ReportDeadlineTests` — üç bölge + geçersiz yerel an satırı (AC-6) |
| S-7 | Kapsam içi bir handler'a `DateOnly.FromDateTime(_clock.GetUtcNow().UtcDateTime)` geri koymak; `UtcCalendarDay.Of(_clock.GetUtcNow())` yazmak; taramadan bir klasörü çıkarmak; ayrıca her kaçış ayrı satır (tur 2 F-3): `_clock.GetUtcNow().Date`, `now.Date`, `.UtcDateTime.ToString("yyyy-MM-dd")`, `new DateOnly(now.Year, now.Month, now.Day)`, `var at = _clock.GetUtcNow(); UtcCalendarDay.Of(at)`, `var dto = _clock.GetUtcNow(); UtcCalendarDay.Of(dto)` (tur 3), `_clock.GetUtcNow().ToString("yyyy-MM-dd")` (tur 3), `report.ExecutedAt.ToString("yyyy-MM-dd")` (tur 3), `DateOnly.FromDayNumber(…)` (tur 3), `report.ExecutedAt.Value.ToString("yyyy-MM-dd")` (tur 4), `$"{now:yyyy-MM-dd}"` (tur 4), `UtcCalendarDay.FromInput(_clock.GetUtcNow().ToString("o"))` (tur 4), `_clock.GetUtcNow().ToString(PlanningWeekCalendar.DateFormat, CultureInfo.InvariantCulture)` (tur 5), `new DateTimeOffset(day.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero)` (tur 5), `new DateTimeOffset(day, TimeOnly.MinValue, TimeSpan.Zero)` (tur 7), `day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)` (tur 7), yeni bir `Features/Visit*` klasörüne UTC gün türetmesi; yerel değişken kaçışı satırsızdır, bilinen sınır (§3.5) | `BusinessClockGuardTests.No_utc_business_day_in_visit_features` + `Guard_scans_every_visit_folder` (dizinden okunan kök listesi ve her kökte en az bir `.cs`) + `Guard_catches_each_escape` (kaçış başına satır) (AC-7) |
| S-8 | UTC bölgesinde teslim / durum hesabını bugünkünden farklı yapmak | mevcut `VisitReport` / `VisitWorkspace` testleri + `ReportDeadlineTests.Utc_zone_is_byte_identical` (AC-8) |
| S-9 | Oturum ayrıntısında ya da listesinde hafta durumunu UTC'den ya da çağıranın bölgesinden hesaplamak | `PlanningBusinessDayTests.Week_status_by_owner_local_day` (AC-9) |
| S-10 | Hafta açmada UTC günü kullanmak | `PlanningBusinessDayTests.Reopen_past_week_by_local_day` (AC-10) |
| S-11 | Motorun ufkunu UTC haftasından başlatmak ya da önizleme anahtarında UTC günü bırakmak | `PlanningBusinessDayTests.Generation_horizon_and_preview_key` (AC-11) |
| S-12 | Çalışma alanı hafta durumunu ya da yeniden planlama başlangıcını UTC'den almak | `WorkspaceBusinessDayTests.Calendar_and_reschedule_start_local` (AC-12) |
| S-13 | Plansız / oluşturma / iptal / güncelleme kurallarından birinde UTC günü bırakmak ya da `DateTimeOffset.UtcNow` kullanmak | `PlannedVisitBusinessDayTests` — dört kural ayrı satır (AC-13) |
| S-14 | Hedef durumunda "bugün"ü ya da son ziyaret gününü UTC'den almak | `PlanningBusinessDayTests.Target_status_today_and_last_visit_local` (AC-14) |
| S-15 | `VisitWorkStatus.Derive`'da UTC günü kullanmak ya da ayrıntı / takvim / ek ürün yazımından birine UTC bölgesi vermek | `ReportBusinessDayTests.Work_status_today_missed_local` (iki uç) + `.Extra_products_closed_by_local_day` (A38) (AC-15) |
| S-16 | Rapor v1, v2 ya da sonuç kaydında "henüz günü gelmedi"yi UTC'den hesaplamak | `ReportBusinessDayTests.Not_yet_due_by_local_day` (üç komut ayrı satır) (AC-16) |
| S-17 | Yedi kilit noktasından birinde eski UTC kilidini kullanmak | `ExecutionBusinessDayTests.Deadline_lock_local` (yedi uç ayrı satır, 19:59:59 ve 20:00:00) (AC-17, AC-23) |
| S-18 | QR / başlatma "kendi gününde" kuralında UTC günü | `ExecutionBusinessDayTests.Start_on_local_day` + `.Summary_last_visit_day_local` (A34) (AC-18) |
| S-19 | İstisna evresinde, politika okumasında, politika çözümünde ya da işaret penceresinde UTC günü; seçilen `from` / `to`'yu UTC gece yarısına çevirmek | `EvidenceBusinessDayTests` — dört nokta ayrı satır + `.Explicit_range_is_the_callers_local_days` (liste ve özet) (AC-19) |
| S-20 | Taramada istisnayı yutmamak, iki kez e-posta göndermek, taramada Platform / MDM okuyucusunu çağırmak ya da `deadline`'ı UTC kilidi dışında bir kilitten yazmak | `OverdueSweepBusinessDayTests` (AC-20) |
| S-21 | Hekim içgörüsü eskimesinde UTC gün farkı | `ReportBusinessDayTests.Doctor_insights_due_local_days` (AC-21) |
| S-22 | Bir yanıttan `today` / `timeZone`'u kaldırmak, bir alanı yeniden adlandırmak ya da `reportDeadline` biçimini değiştirmek; sözleşme ya da hata metninde "UTC" gününü bırakmak | `BusinessClockContractTests.Additive_fields_and_unchanged_keys` (üç uç) + `.Published_texts_name_the_business_day` (üç metin) (AC-22, AC-23) |
| S-23 | Web çalışma alanında `today` varken "bugün"ü tarayıcının UTC gününden almak; `today` yokken boş ya da hatalı gün üretmek; FIX-i main'deyse "hafta sonu mu" sorusunu tarayıcı gününe sormak (`2026-12-18T21:30Z` satırı) | Web `VisitWorkspaceTodayTests` (AC-24) |
| S-24 | Planlama ayrıntısında "bugün"ü tarayıcıdan almak | Web `VisitPlanningTodayTests` (AC-25) |
| S-25 | Yeni sabit metin yazmak ya da bir dili eksik bırakmak | Web resx eşlik testi + `VisitWorkspaceTodayTests.No_new_literal_text` (AC-27) |
| S-26 | Bir komutun denetim beyanını değiştirmek / defteri büyütmek | `AuditTrailStandardTests`, `CrmCentralAuditF8bTests` (AC-29) |
| S-27 | `GetTimeZone`'dan `[LoginOnly]`'yi kaldırmak ya da `ExpectedLoginOnly` satırını silmek | Platform `LoginOnlyEndpointGuardTests` (mevcut `:192`, `:212` testleri) (AC-31) |
| S-28 | Çözülemeyen `Settings.Timezone`'u atlamamak, `DefaultTimezone`'u atlamak ya da kiracıyı yoldan / sorgudan almak | `TenantTimeZoneEndpointTests` (yedi satır) (AC-31) |
| S-29 | Kanıt istisnası formunda günü tarayıcıdan almak ya da yanıta temsilci yerine çağıranın gününü koymak | Web `VisitEvidenceExceptionTodayTests` + `BusinessClockContractTests.Effective_policy_carries_the_reps_today` (AC-32) |
| S-30 | Oluşturma sayfasında `DateTimeOffset.UtcNow`'ı bırakmak, dolu alanı ezmek ya da sözleşmeden `today`'i kaldırmak | Web `PlannedVisitCreateTodayTests` + `BusinessClockContractTests.Planned_visit_contract_carries_the_callers_today` (AC-33) |
| S-31 | Bir uçta ya da taslak satırında iki alanı doldurmamak; koordinatı hekimin ilk kurum bağından almak; hedefi kurum olan ziyarette `TargetId`'yi atlamak; alanları kaydın ortasına koymak | `VisitStopCoordinatesTests.Stop_carries_the_visits_own_institution` (üç ziyaret türü, iki uç) + `.Doctor_with_two_institutions` + `.Coordinates_follow_the_former_last_key` (AC-34) |
| S-32 | `?? 0` yazmak, şehir merkezine düşmek ya da yarım koordinatı olduğu gibi döndürmek | `VisitStopCoordinatesTests.Missing_coordinate_is_null_on_both` (beş satır) (AC-35) |
| S-33 | Koordinatı satır başına `GetByIdAsync` ile ya da ikinci bir toplu okumayla almak | `VisitStopCoordinatesTests.No_extra_account_read` (AC-36) |
| S-34 | Koordinatı addan ayrı bir kurala bağlamak (bölge dışı kurumda ad gelirken koordinatı düşürmek) ya da eski takvimin satır kapısını (`MayAccess`) kaldırmak | `VisitStopCoordinatesTests.Visibility_follows_the_institution_name` (temsilci, yönetici, anahtarsız çağıran) (AC-37) |
| S-35 | `businessToday`'de `today`'i ilerletmeden döndürmek; günü yalnız cihaz saatinden hesaplamak; `readAt`'i yanıtın gelişi yerine soru anından almak; 422'de takvimi yeniden okumamak ya da isteği kendiliğinden yinelemek | Web `BusinessTodayRolloverTests.Shared_function_table` (beş satır) + `VisitWorkspaceTodayTests.Unplanned_after_midnight` + `.Refused_day_rereads_once` (AC-38) |
| S-36 | `page.js`'te geliş anını tutmamak ya da günü sayfa açılışında bir kez hesaplamak; `dropOn`'da ya da `accepts`'te gün denetimini kaldırmak; hafta şeridinin "Bugün"ünü oturumun okunduğu günden almak; 400'den sonra oturumu okumamak ya da taşımayı kendiliğinden yinelemek | Web `VisitPlanningTodayTests.Gone_day_takes_no_drop_after_midnight` (iki dosya ayrı satır: `weeks.js` ağ isteği, `details.js` `request:move-visit` olayı) + `.Week_strip_today_moves_to_the_next_week` (20 → 21 Aralık) + `.Refused_move_rereads_session_once` (AC-39) |
| S-37 | Formda günü yalnız açılışta yazıp gönderimde yenilememek; gönderimden önce yeniden okumadan günü cihaz saatiyle ilerletmek; kullanıcının yazdığı günü de ilerletmek; okuma hatasını yakalamamak (form hiç gitmez); `Create.cshtml`'den `format.js` satırını silmek | Web `VisitEvidenceExceptionTodayTests.Untouched_day_advances` + `.Failed_reread_still_submits` + `PlannedVisitCreateTodayTests.Untouched_day_advances` + `.Failed_reread_still_submits` + `.Create_page_loads_the_shared_day` (AC-40) |
| S-38 | Şüpheli okumayı (`readAt` günü `today`'den farklı) yenilememek; her kullanımda yeniden okumak; başarısız okumada tarayıcı gününe dönmek; yenileme başarısızsa gönderimi durdurmak | Web `VisitWorkspaceTodayTests.Suspicious_read_is_refreshed_once` + `.Failed_read_keeps_last_known_day` + `.Failed_refresh_still_submits` (AC-38) |

### 17.2 Diğer testler

- **Bilerek değişen iddia yok** (tek metin farkı aşağıdaki Web maddesinde). Mevcut CRM testleri UTC'ye düşen bir saatle (sahte koltuk okuyucusu "koltuk yok") koşar ve
  iddiaları aynen kalır (AC-8). Yardımcı imzaları değiştiği için (`VisitReportDeadline`, `VisitWorkStatus.Derive`,
  `PlanningWeekCalendar.Today`, `VisitReportValidation.Today`) testlerdeki çağrılar yeni imzaya taşınır — yalnız çağrı
  biçimi. Bir mevcut test UTC dışı bir bölgeyle koşuyorsa ve iddiası değişecekse uygulayıcı durur ve CT'ye bildirir.
- **Mevcut Web testleri (tur 7 F-34; ölçüm 5f2784028, koşturulmadı).**
  - `Js/visit-evidence-settings-smoke.js:51`: etkin politika yanıtına `today` (betiğin kendi `today`'i, `:31`) ve `timeZone: 'UTC'` eklenir.
    Başlangıç günü artık bu yanıttan dolar; `VisitEvidenceSettingsWebTests.cs:241-244` iddiaları değişmez. `…-w3e-smoke.js` ve
    `…-w3l-smoke.js` yeni istisna göndermez, değişmez.
  - `Js/visit-workspace-smoke.js`, `-design-`, `-plan-`, `-qr-`, `-start-`, `-unplanned-smoke.js`: takvim verisinde `today` yoktur; §11.1'in
    "`today` yok" kuralıyla değişmeden yeşil kalır ve o kuralın kanıtıdır. `W6FixeWebTests.cs` içindeki takvim verisi de öyle.
  - `VisitPlanningRouteMoveWebTests.cs:67` kaynak metni sabitler (`>= ymd(new Date())`); yeni ifadeyle değişir. Ölçtüğü kural ("geçen güne
    bırakılmaz") aynıdır; davranışı AC-39 ölçer.
  - `todayYmd()` adını sabitleyen testler (`VwW4FixEWebTests.cs:132`, `VisitPlanningWeeksTabWebTests.cs:312`, `:314`,
    `VisitPlanningMockupCultureWebTests.cs:129`) değişmez: işlev adı ve çağrı biçimi korunur.
- Testlerde `ICrmBusinessClock` için "UTC" test çifti `BusinessClock/TestDoubles.cs`'te yazılır; yeni testler gerçek
  `CrmBusinessClock`'u sahte okuyucularla koşar.
- Yeşil kalması gerekenler: `VisitPlanning/*`, `VisitWorkspace/*`, `VisitReport/*`, `VisitExecution/*`, `VisitEvidence/*`,
  `VisitNotifications/*`, `Commercial/PreOrders/*` (dokunulmadığının kanıtı), `CentralAudit/*`; Web `VisitWorkspace` ve
  `VisitPlanning` testleri.
- **Kanıt adımı olan AC'ler (sabotaj sütunu yok):** AC-26 — Web `VisitWorkspaceTodayTests` dört görünümde
  `Layout = "_LayoutTenantShell"` satırını okur (negatif: satırı silmek testi kırmızı yapar). AC-28 — mobil not dosyasının
  paket bölümüyle aynı olduğu CT K13 adımında `diff` ile ölçülür. AC-30 — §17.3 E4 adımları (canlı kabul; negatif adım: E4 3. adımda dünün ziyaretinin iptali reddedilir, 6. adımda TR kullanıcısında gerileme olmadığı ölçülür).
- Build 0 hata (CRM, Web); mimari testler.

### 17.3 Canlı E-0 ve E4

**E-0 (salt okuma, CT ya da kiracı yöneticisi; yalnız sayılar, kişisel veri yok).** İki ayrı eşik (tur 5 F-31): **sayılar**
sahibin kod izninden önce sahibe raporlanır (2026-12-28'e kadar eşik `ready-for-dev`'di; tur 12); **kapı ölçütü** ve eksik koltuk bağları dört dilimin ortak dağıtımından önce
tamamlanır, kod yazımını bekletmez. GMG'de (a) **ülke
başına** (temsilcisi olan her ülke: TR, AZ, GE, BY, UA, UZ, TM, KZ, ES, PL …) birincil koltuğu olan ve koltuk tüzel kişiliğinin
MDM ülkesi temsilcinin çalıştığı ülke olanların sayısı / toplam (OD-6b). Küme (tur 2 F-5, tur 3 F-5): GMG'de temsilci rolündeki etkin
kullanıcılar — rol kodları E-0 raporunda adıyla yazılır (GMG'de "medikal temsilci" pozisyonundaki kullanıcıların rolleri;
sahip E-0 öncesi onaylar). Karşılaştırma **kişi bazında** canlıda yapılır (kiracı yöneticisi ya da CT, salt okur): her
temsilci için koltuğun tüzel kişiliğinin MDM ülkesi ile temsilcinin çalıştığı ülke (kaynak: sahibin verdiği temsilci →
ülke listesi; depoya yazılmaz) karşılaştırılır; rapora ülke başına yalnız sayılar girer — toplam, eşleşen, **uyuşmayan**
(çapraz yanlış bağlama dahil: TR temsilcisi AZ tüzel kişiliğinde) ve eksik; ölçüm ayrıca koltuğu olmayan, koltuğunda tüzel kişilik
olmayan ve tüzel kişiliğinin MDM ülkesi boş olan temsilcileri ülke başına sayar; (b)
temsilci ve yönetici rollerinde `mdm.legal-entities.read` ve `platform.organization-seats.read` durumu; (c) Platform'da
GMG kiracısının `Settings.Timezone` / `DefaultTimezone` değeri (yalnız okunur; OD-9 2026-12-16: değiştirilmez); (d) — ölçülmez (bölge düğümü doluluğu yalnız
reddedilen OD-1 B için gerekiyordu); (e) canlı ana makinenin işletim sistemi (saat dilimi kimliği biçimi) **ve** (tur 3 F-17) (a)'da temsilcisi bulunan her ülkenin tablo bölgesinin CRM ana makinesinde 2026-12-16 için UTC farkı (tur 4 F-22: ölçüm servisin çalıştığı yerde — kapsayıcıdaysa kapsayıcının içinde — yapılır. Linux: `TZ=<iana> date -d '2026-12-16 12:00 UTC' +%z`; yalnız `date +%z` ölçüm anının farkını verir, kullanılmaz. Windows: PowerShell 7 (`pwsh`, .NET 8) ile `[TimeZoneInfo]::FindSystemTimeZoneById('<iana>').GetUtcOffset([DateTimeOffset]'2026-12-16T12:00:00Z')`; Windows PowerShell 5.1 (.NET Framework) IANA kimliğini çözmez ve "kimlik bulunamadı" hatası verir, kullanılmaz); değerler §19 ülke tablosuyla karşılaştırılır (bu makinede Windows .NET 8.0.33 `Asia/Almaty` için +6 veriyor, IANA 2026f +5); **ayrıca (tur 7 F-35)** Web ana makinesinin kendi saat dilimi, Web uygulamasının çalıştığı yerde (Linux `date +%Z%z`, Windows `[TimeZoneInfo]::Local.Id`): UTC'nin doğusundaysa planlı ziyaret formunun gönderdiği gün bir geri kayabilir (`PlannedVisitsController.cs:259`, §19) — kapı değildir, sonuç sahibe raporlanır. **Kapı ölçütü (tur 2 F-5, tur 3 F-5):** her ülke için (a)'da
eksik = 0 VE uyuşmayan = 0 VE (b)'de temsilci rolünde `mdm.legal-entities.read` var (anahtar yoksa MDM okuyucusu boş döner —
`PreOrderClients.cs:296-299` — ve temsilci 2. halkaya düşer). (a) bir ülkede tam
değilse eksik temsilciler 2. halkaya (GMG kiracı saat dilimi) düşer — kiracı saati o ülkeninkiyle aynı değilse yanlış gün;
OD-9 değişikliğiyle her ülkenin tek doğru yolu 1. halkadır, bu yüzden (a) her ülke için ortak dağıtımın kapısıdır: eksik
temsilcinin birincil koltuğu kendi ülkesinin tüzel kişiliğine bağlanır (§18); sonuç sahibe raporlanır, gerekirse sahip OD-1 /
OD-2'yi yeniden açar.

**E4 (dağıtımdan sonra, sahip ya da CT; ayrı tarayıcı sekmesi; Bakü saatiyle 00:00–04:00 arası):**
1. AZ temsilcisi Web `/CRM/VisitWorkspace`: "Bugün" rozeti yerel bugünde; bugünün ziyareti `today`, dünün ziyareti `missed`.
2. Aynı temsilci bugünün ziyaretini başlatır (409 yok); plansız ziyaret ekler (422 yok).
3. Aynı temsilci dünün ziyaretini iptal etmeye çalışır → "günü geçmiş" uyarısı.
4. Mobil (Android): aynı üç adım; takvim yanıtında `today` ve `timeZone = Asia/Baku` (ağ kaydı).
5. Ziyaret planlama ayrıntısı Pazartesi 00:00–04:00 arasında: yeni hafta güncel, geçen hafta `past`.
6. Bir TR temsilcisi (Istanbul) İstanbul saatiyle 00:00–03:00 arasında aynı adımlarda: "Bugün" yerel bugündür (eskiden
   dün) ve 16 Aralık ziyaretinin `reportDeadline`'ı `2026-12-18T20:59:59Z`'dir (eskiden `…23:59:59Z`). Kilidin 3 saat
   erken düşmesi beklenen davranıştır (OD-6b), gerileme değildir. Temsilcisi olan öteki ülkelerde aynı kural: kilit =
   yerel 23:59:59 (ör. Taşkent `…18:59:59Z`, Varşova ve Madrid kışın `…22:59:59Z`).
7. DL-5 (saatten bağımsız, günün her anında): bir temsilcinin haftasında takvim yanıtındaki durağın `latitude` / `longitude`'u kurum
   kartındaki değerle aynıdır; koordinatı boş bir kurumda ikisi de `null`'dır (ağ kaydı).
8. İki OD-7b formu (tur 7 F-35): AZ temsilcisi 00:00–04:00 arasında planlı ziyaret oluşturma formunu önerilen günle kaydeder; kaydın
   `plannedDate`'i ekranda görünen gündür. Yetkili kullanıcı aynı saatte AZ temsilcisine bugün başlayan kanıt istisnası açar; `startDate`
   ekrandaki gündür. Planlı ziyarette gün bir geri kayarsa ya da `planned_visit_date_in_past` gelirse Web ana makinesinin saat dilimi
   nedenidir: ayrı düzeltme işi açılır (§20).
9. Gün değişimi (tur 7 F-33): Web çalışma alanı 23:50'de açılır, yenilenmeden 00:05'te plansız ziyaret eklenir → kayıt yeni gündedir, 422 yok.

## 18. Ready-for-dev Checklist

- [x] Golden Reference: yeni ya da değişen liste ekranı yok (`golden_reference: none`); BL-440 tetiklenmez (§11.3).
- [x] Frontmatter zorunlu alanları dolu (`service`, `shell`, `golden_reference`, `data_mode`, `entity_base`); `status: ready-for-dev`, `runtime_code_allowed: false`, `risk`.
- [x] Layout & Shell Contract: `_LayoutTenantShell` açık (§9, AC-26).
- [x] Backend File Convention: mevcut düzen; yeni komut / sorgu yok (§10).
- [x] Frontend File Contract: §11 (yeni ekran ve metin yok; iki JS dosya grubu, OD-7b ile iki form, tek ortak gün işlevi §11.6).
- [x] Validation Rules, Failure Path (yok, yetkisiz, kiracı dışı, eşzamanlılık, dış servis arızası), Authorization, Gateway kararı yazılı.
- [x] Lookup & Reference Data Decision: yeni lookup yok; ülke → bölge tablosu mevcut `CountryTimeZones`; sabit geri düşüş listesi eklenmez (tablo bugün de var — FU-MDM-LE-TIMEZONE takibi).
- [x] Audited Events: dokunulan her yazma komutu tabloda (§21).
- [x] Sayfa yardım metni (UXH-001): yeni sayfa yok (Page Help bölümü).
- [x] Açık sorular OD-1…OD-12 sahip cevabı (2026-12-15, CT önerileri aynen: «kararlar önerilerin gibi»).
- [x] Karar kaydı `docs/records/decisions/2026-12/mod0155-fu11-owner-decisions-01.md` (K-FC-4'ün öne alınması dahil).
- [x] OD-2 A (karar): Platform sahibinin XMC-001 izni VERİLDİ (Beste, 2026-12-15; karar kaydı "OD-2 — Platform sahibinin XMC-001 izni verildi"). Uç yeri ve kapısı OD-2b (2026-12-16): tenant-security altında, yalnız `[Authorize]`; Gateway görevi yok.
- [ ] E-0 sayıları sahibe raporlandı — kod izninden önce (ülke başına; kapının geçmesi burada aranmaz — aşağıdaki dağıtım kapısı).
- [x] **OD-7b (kapalı — Beste, 2026-12-25; tur 5 F-26):** iki form "bugün"ü sunucunun yerel gününden alır — A (OD tablosu).
- [x] **OD-13 (kapalı — Beste, 2026-12-26):** durağın koordinatı iki takvim satırına eklenir (§3.6, DL-5).
- [ ] CT-APR-02 bağımsız inceleme (yazandan ayrı oturum; önceki sürüm d112eef8 UYGUN, bu sürüm için yeniden).
- [ ] CT-APR-01 onay satırı.
- [x] `status: ready-for-dev` — sahip kararı, 2026-12-28 (Beste: «geçir»). Kod izni ayrıdır; onay satırından ve E-0 sayılarının raporundan sonra sahip verir, künyede `runtime_code_allowed: false` kalır.

**Dağıtım kapısı (`ready-for-dev` koşulu değil; DL-1…DL-4'ün ortak dağıtımından önce — tur 5 F-31; DL-5 için aranmaz):**

- [ ] E-0 kapısı geçti: her ülke için (a) eksik 0 ve uyuşmayan 0 ve (b) temsilci rolünde `mdm.legal-entities.read` var; GMG kiracı saati (c) UTC ya da doğusunda; (e) ana makinenin ülke farkları §19 tablosuyla aynı (KZ +6 çıkarsa sahibe sorulur) ve dağıtım penceresi 00:00 – (24 − ölçülen en büyük fark) UTC olarak yazıldı — dağıtım öncesi sahip onayı (tur 2 F-5, F-13; tur 3 F-5, F-17).

**Dış bağımlılıklar (FU11 kodu değil):**

| Bağımlılık | Sahip | Ne zaman |
|---|---|---|
| Temsilcisi olan **her ülkede** (TR, AZ, GE, BY, UA, UZ, TM, KZ, ES, PL …) her temsilcinin birincil koltuğu kendi ülkesinin tüzel kişiliğinde (E-0 (a); OD-6b ve OD-9 değişikliği, 2026-12-16 — GMG kiracı saat dilimi değiştirilmez; tur 4 F-23) | kiracı yöneticisi (canlı) | dört dilimin ortak dağıtımından önce (dağıtım kapısı); eksik ya da uyuşmayan temsilci GMG kiracı saat dilimine düşer |
| Temsilci / yönetici rollerinde `mdm.legal-entities.read`, yöneticide `platform.organization-seats.read` (E-0'a göre) | kiracı yöneticisi (canlı) | dört dilimin ortak dağıtımından önce; yoksa zincir düşer |
| Mobil notun iletilmesi | Beste | FU11 dağıtımından önce |
| iOS kaynağı (bu depoda yok) | mobil ekip | etki analizi mobil ekibindir |

## 19. Implementation Notes / Decisions

- **Neden tek soyutlama.** Bugün "bugün" üç yardımcıda (`PlanningWeekCalendar.Today`, `VisitReportValidation.Today`,
  `VisitWorkStatus.Derive` içinde) ve on beşten fazla satırda ayrı ayrı UTC'dir. Tek saat + eski imzaların kaldırılması +
  koruma testi, yeni bir noktanın UTC'ye sessizce dönmesini derleme ve test düzeyinde durdurur.
- **Neden ülke halkası önce (OD-1 A, karar 2026-12-15).** Koltuk → tüzel kişilik → MDM ülkesi yolu CRM'de iki kez kanıtlanmış (W5 dış
  alıcı dili, ön sipariş satıcısı) ve FU-MDM-LE-TIMEZONE gelene kadar ülke tablosu tek bölge kaynağıdır. Bir ülkede
  birden çok bölge varsa başkentin bölgesi alınır (`CountryTimeZones.cs:3-8` sınırı) — RU, KZ gibi ülkelerde bilinçli sınır.
- **Paket yazarının çekincesi (OD-1 B — reddedildi).** Ülke halkası token ister; arka plan işi ve koltuk okuma anahtarı
  olmayan yönetici bu halkaya ulaşamaz. Bölge düğümünün ülkesi CRM içidir ve her iki durumda da cevap verirdi. Sahip
  2026-12-15'te OD-1 A'yı seçti; çekincenin bedeli OD-3 A (tarama UTC'de) ve OD-4 A (anahtarı olmayan yöneticide zincir
  düşer) ile kabul edildi.
- **Tur 2 işlenişi (2026-12-16; inceleme `docs/records/reviews/MOD-0155-FU11/2026-12-16-300b7b55.md`, UYGUN DEĞİL):**

  | Bulgu | Ne yapıldı |
  |---|---|
  | F-1 ENGEL | Platform eylemi `[LoginOnly(reason)]` + `ExpectedLoginOnly` satırı; guard testi Repo Scope'ta; Çekirdek kural 3 istisnası §14'te; AC-31, S-27 |
  | F-2 ORTA | A34 (`VisitExecutionQueryHandlers.cs:168`) DL-3'e; AC-18 / S-18 satırı |
  | F-3 ORTA | Koruma kökü `Features/Visit*` + PlannedVisit + DoctorInsights + Common (dizinden); yeni desenler; `UtcCalendarDay.Of` argüman beyaz listesi; S-7 kaçış başına satır |
  | F-4 ORTA | OD-6b (sahip, 2026-12-16): bütün ülkeler; ülke tablosu ve dağıtım penceresi bu bölümde; E4 6. adım |
  | F-5 ORTA | E-0 kümesi ve kapı ölçütü ((a) eksik 0 + (b) anahtar, ülke başına); §18 onay satırı |
  | F-6 ORTA | §7'ye FU08 ve FU10 satırları; FU09 önce birleşirse A35 / A36 ve AC / S satırları; FU08 önce birleşirse A37 |
  | F-7 ORTA | İstek içinde tüzel kişilik ve kiracı düzeyinde önbellek; MDM'ye 3 sn iptal; AC-5 satırı; §8 en kötü durum |
  | F-8 DÜŞÜK | Karar kaydındaki eski satırlar "geçersiz, bkz. 2026-12-16" ile işaretlendi; §6 ve §14 güncellendi |
  | F-9 DÜŞÜK | Platform yanıtı çözülebilen ilk değer (Platform sırası); test satırı |
  | F-10 DÜŞÜK | Kimliksiz istek: başlıksız 400, başlıklı 401 (iki test satırı) |
  | F-11 DÜŞÜK | AC-17 / S-17 yedi uç, dosya:satırla |
  | F-12 DÜŞÜK | §21'e `ApplyPlanningSessionCommand` ve `ReplanPlanningSessionCommand` |
  | F-13 DÜŞÜK | Batı bölgesi sınırı yazıldı (§3.2), AC-20 sınır satırı, §18 kapısında kiracı saati UTC ya da doğusunda |
  | F-14 DÜŞÜK | IANA kuralı: önce olduğu gibi çöz, sonra IANA adını al (§3.1) |
  | F-15 DÜŞÜK | Dilim kanıtı ortak E2 (Teslim dilimleri); test dosyaları dilimlerin Repo Scope'una dağıtıldı |
  | F-16 DÜŞÜK | §4.2'ye altı satır; kayan atıflar 9833e66d6'da güncellendi |

- **Tur 3 işlenişi (2026-12-17; inceleme `docs/records/reviews/MOD-0155-FU11/2026-12-16-38084c43.md`, KOŞULLU):**

  | Bulgu | Ne yapıldı |
  |---|---|
  | F-3 DÜŞÜK | `UtcCalendarDay.Of` argümanı biçimle (yalnız `…StartDate` / `…EndDate`); girdi yorumu yeni `UtcCalendarDay.FromInput(string)`; an → gün metni deseni ve `DateOnly.FromDayNumber`; S-7'ye dört satır |
  | F-5 DÜŞÜK | E-0 (a) kişi bazında karşılaştırma, ülke başına yalnız sayılar (uyuşmayan dahil); rol kodları raporda adıyla; kapıya uyuşmayan = 0 |
  | F-6 DÜŞÜK | A35 / A36 için kimin bölgesi yazıldı; FU09'un "temsilcinin bölgesi" ifadesinin satır kuralı olduğu belirtildi |
  | F-7 ORTA | Saat zaman aşımını kendi bağlı belirteciyle yakalar (OD-5); istek başına MDM bütçesi 5 sn; §8 en kötü durum ≈ 9 sn; AC-3 / S-3'e gerçek okuyucu satırı |
  | F-16 DÜŞÜK | Üç kaymış atıf düzeltildi |
  | F-17 ORTA | E-0 (e) ana makinede ülke farklarını ölçer; dağıtım penceresi 24 − ölçülen en büyük fark; KZ +6 çıkarsa sahibe sorulur |
  | F-18 DÜŞÜK | §21 "sekiz komut" |
  | F-19 DÜŞÜK | OD-6b karar kaydına, frontmatter'a, §19 sahip paragrafına, OD giriş cümlesine ve mobil not üst bilgisine işlendi |
- **Tur 4 işlenişi (2026-12-17; inceleme `docs/records/reviews/MOD-0155-FU11/2026-12-17-d1f65cb7.md`, KOŞULLU; 0 engel, 0 orta, 5 düşük):**

  | Bulgu | İşleniş |
  |---|---|
  | F-20 DÜŞÜK | `.Value` ve metin içi biçim (`{now:yyyy-MM-dd}`) desenleri; `FromInput` argümanında `.ToString(` / `$"` kırmızı; yerel değişken kaçışı §3.5'te bilinen sınır; sayı 36 biçimleme (27'si tam `ToString("yyyy-MM-dd")`); S-7'ye üç satır |
  | F-21 DÜŞÜK | MDM okuma bütçesi min(3 sn, kalan), istek toplamı 5 sn; koltuk ve kiracı istemcisine ek bütçe sarılmaz (okuyucunun HTTP çağrısı başına kendi 3 sn'si); bütçe gerçek zaman, süreler `CrmBusinessClockBudgets` ile; AC-3 iptal edilene kadar bekleyen okuyucu + çağıran iptali satırı; AC-5 sayacı HTTP çağrısı ve parti zaman aşımı satırı; S-3 genişledi |
  | F-22 DÜŞÜK | E-0 (e): Linux `date -d '2026-12-16 12:00 UTC' +%z`, Windows PowerShell 7 / .NET 8; 5.1 kullanılmaz; ölçüm servisin çalıştığı yerde |
  | F-23 DÜŞÜK | §19 girdi yorumu `FromInput`; OD-6b satırı ve karar kaydında pencere kuralı; §18 ve Handoff her ülke; künyeye OD-6b |
  | F-24 DÜŞÜK | A36'daki `from` / `to` varsayılanı kaldırıldı; verilmezse liste tam döner (FU09:824-825) |

- **Tur 5 işlenişi (2026-12-25; inceleme `docs/records/reviews/MOD-0155-FU11/2026-12-25-c04b7c2a.md`, KOŞULLU; ölçüm b0b6c0e02):**

  | Bulgu | İşleniş |
  |---|---|
  | F-25 ORTA | A38 (`UpdatePlannedVisitExtraProductsHandler.cs:81`) DL-3'e; §5, §13, §21, AC-15, S-15. Yeniden tarama: aynı sınıftan başka kaçak yok |
  | F-26 ORTA | OD-7b (sahip kararı, 2026-12-25): iki form DL-4'te, kaynak iki mevcut okumanın eklemeli `today`'i — §3.4, §5, §11.5, §13, §18, AC-32, AC-33, S-29, S-30 |
  | F-27 DÜŞÜK | `StartOfDay` (§3.1); A30 seçilen günleri de kapsar; gün → an deseni (§3.5, S-7); AC-19, S-19; Web aralığı bilinen sınır (aşağıda, §20) |
  | F-28 DÜŞÜK | Üç metin DL-3'te (§5); AC-22, S-22 |
  | F-29 DÜŞÜK | Desende `[\w.]*DateFormat`; S-7 satırı |
  | F-30 DÜŞÜK | Zaman aşımına düşen okuma verilen bütçeyi tüketmiş sayılır; AC-3 sayıyı ve bütçeyi, AC-5 sahte işleyicinin hatasını ölçer (§3.1, §17.1) |
  | F-31 DÜŞÜK | E-0 sayıları `ready-for-dev`'den önce (tur 12'de "kod izninden önce" oldu); kapı ve koltuk bağı ortak dağıtımdan önce (§17.3, §18, Handoff) |
  | F-32 DÜŞÜK | Kayan atıflar b0b6c0e02'den (§1, §3.2, §3.4, §4.1, §4.2, §5, §11, §17.1) |
  | FU09 tur 6 F-19 | §7: A39 (liste satırı), OD-12 üç nokta |

- **Tur 6 işlenişi (2026-12-26; sahip kararı OD-13, inceleme bulgusu değil; ölçüm 5f2784028):** §1, §2, §3.6, §5–§8, §11.1, §13–§15,
  AC-34…AC-37, S-31…S-34, §18, §20, §21, OD tablosu, Mobil notu 8, DL-5. Öteki bölümlerin kuralı değişmedi.
- **Tur 8 işlenişi (2026-12-28; CT, inceleme bulgusu değil):** §7'de FU09 satırı güncellendi (`VisitType`) ve WP-VW-W4-FIX-k satırı
  eklendi (A40; yalnız o iş önce birleşirse). Kural, dilim ve ölçüt değişmedi.
- **Tur 9 işlenişi (2026-12-28; inceleme `docs/records/reviews/MOD-0155-FU11/2026-12-28-921b0922.md`, incelemenin sayımıyla tur 6, KOŞULLU,
  sekiz düşük; ölçüm 1a4a09d44). Yeni sahip kararı yok:**

  | Bulgu | İşleniş |
  |---|---|
  | F-41 DÜŞÜK | İki formda dokunulmamış gün gönderimden önce sunucudan yeniden okunur — §11.6, AC-40, S-37 |
  | F-42 DÜŞÜK | Şüpheli okuma 10 dakikadan eskiyse yenilenir; planlama ayrıntısı 400'den sonra oturumu bir kez okur — §11.6, AC-38, AC-39, S-36, S-38, Mobil notu 3 |
  | F-43 DÜŞÜK | Başarısız okumada son geçerli gün korunur — §11.1, §13, AC-38, S-38 |
  | F-44 DÜŞÜK | `details.js` satırı olayın yayılmadığını ölçer — AC-39, S-36 |
  | F-45 DÜŞÜK | Ölçüt "önceki son anahtarın hemen ardında" oldu — AC-34, S-31 |
  | F-46 DÜŞÜK | §7'de FIX-f yenilendi, FIX-g ve FIX-i eklendi |
  | F-47 DÜŞÜK | Bilinen sınır (aşağıda), §13, dağıtım kuralı |
  | F-48 DÜŞÜK | Bilinen sınır (aşağıda) |

- **Tur 10 işlenişi (2026-12-28; inceleme `docs/records/reviews/MOD-0155-FU11/2026-12-28-d800de7a.md`, incelemenin sayımıyla tur 7, KOŞULLU,
  dört düşük). Yeni sahip kararı yok:**

  | Bulgu | İşleniş |
  |---|---|
  | F-49 DÜŞÜK | FIX-i satırı ayrı bir an kullanır (`2026-12-18T21:30Z`), betik sayısı "o günkü" oldu — §7, AC-24, S-23 |
  | F-50 DÜŞÜK | Şüpheli okuma iki yönlü yazıldı (planlama ayrıntısına da verilmişti; tur 11'de geri alındı); §13'te oturum / takvim ayrıldı — §11.6, §13, AC-39, S-36 |
  | F-51 DÜŞÜK | Başarısız yeniden okuma ve kendiliğinden yinelememe ölçülür — §11.6, AC-38…AC-40, S-36…S-38 |
  | F-52 DÜŞÜK | FIX-g satırına DL-2 ve DL-3 dosyaları eklendi — §7 |

- **Tur 11 işlenişi (2026-12-28; inceleme `docs/records/reviews/MOD-0155-FU11/2026-12-28-ab4ef0b7.md`, incelemenin sayımıyla tur 8, KOŞULLU,
  bir orta, üç düşük). Yeni sahip kararı yok:**

  | Bulgu | İşleniş |
  |---|---|
  | F-53 ORTA | Planlama ayrıntısındaki "reddetmeden önce oturumu yeniden oku" kuralı kaldırıldı, bilinen sınır yazıldı — §11.6, AC-39, S-36 |
  | F-54 DÜŞÜK | Aynı kuralın sırasıydı; kural kalkınca konusu kalmadı — §11.6 |
  | F-55 DÜŞÜK | İki saat durumu bilinen sınırda — §11.6 |
  | F-56 DÜŞÜK | AC-24'e koşullu hafta sonu cümlesi eklendi — AC-24, S-23 |

- **Tur 12 işlenişi (2026-12-28; inceleme `docs/records/reviews/MOD-0155-FU11/2026-12-28-d112eef8.md`, incelemenin sayımıyla tur 9, UYGUN,
  iki düşük):**

  | Konu | İşleniş |
  |---|---|
  | F-57 DÜŞÜK | Hafta şeridi satırı haftayı geçen bir çiftle ölçülür (20 → 21 Aralık) — AC-25, AC-39, S-36 |
  | F-58 DÜŞÜK | Bilinen sınıra eski bölge verisi ve üç görüntü etkisi eklendi — §11.6 |
  | `ready-for-dev` | Sahip kararı (Beste, 2026-12-28). E-0 sayılarının raporu "`ready-for-dev`'den önce" yerine "kod izninden önce" istenir: **CT uygulaması**, sahip kararı değildir. Amaç aynıdır (sahip OD-1 / OD-2'yi kod başlamadan yeniden açabilsin); dağıtım kapısı değişmedi — §17.3, §18, Handoff |

- **Bilinen sınır — dağıtımdan önce açılmış sekme (tur 9 F-47).** Eski betik günü UTC'den hesaplar (`visit-workspace.js:58`). Bakü'de
  00:00–04:00 arasında plansız ziyaret 422 alır; kullanıcı sayfayı yenileyince düzelir. Sürüm notuna "açık sekmeleri yenileyin" yazılır.
- **Bilinen sınır — hatadan sonra yeniden çizilen planlı ziyaret formu (tur 9 F-48).** Sunucu hatasında form dolu modelle yeniden çizilir
  (`PlannedVisitsController.cs:103`, `:116`) ve "dokunulmadı" bilgisi kaybolur. Form gece yarısını böyle geçerse eski gün gider ve
  `planned_visit_date_in_past` alır; kullanıcı günü elle düzeltir. Yanlış kayıt oluşmaz.
- **Tur 7 işlenişi (2026-12-26; inceleme `docs/records/reviews/MOD-0155-FU11/2026-12-26-f4c3aac4.md`, incelemenin sayımıyla tur 5, KOŞULLU; ölçüm 5f2784028):**

  | Bulgu | İşleniş |
  |---|---|
  | F-33 ORTA | §11.6 tek kural: `today` + `timeZone`'da geçen gün; `format.js` `businessToday`; §5, §6, §9, §11.1, §11.2, §11.5, §13, Mobil notu 3; AC-38…AC-40, S-35…S-37, E4 9. adım |
  | F-34 DÜŞÜK | Çalışma alanında `today` yoksa bugünkü tarayıcı günü (§11.1); değişen test dosyaları §5 ve §17.2; AC-24, S-23 |
  | F-35 DÜŞÜK | E-0 (e) Web ana makinesinin saat dilimini de ölçer; E4 8. adım; AC-30; kayma çıkarsa ayrı iş (§20) |
  | F-36 DÜŞÜK | Bilinen sınır (aşağıda); ürün kararı alınmadı, soru sahibe bildirilir |
  | F-37 DÜŞÜK | §4.2: dört nokta (`PriceListQueryHandlers.cs:90` mevcut `PricingCommon.Today` satırına, `PreOrderModels.cs:149` mevcut UTC ayı satırına, iki yeni satır) |
  | F-38 DÜŞÜK | §7 FU08 satırı 6b0c4b517'den; A37 dört kuralı kapsar; karşı satır önerisi §20 |
  | F-39 DÜŞÜK | Gün → an ifadesi üç yazımı yakalar (§3.5); S-7'ye iki satır |
  | F-40 DÜŞÜK | Bilinen sınır (aşağıda, §20) |

- **Neden ayrı dilim (OD-13).** Koordinat saate dayanmaz ve E-0 kapısını beklemesi gerekmez; DL-4'e konsaydı dört dilimin ortak
  dağıtımına bağlanırdı. **Sonuç, bilinerek:** bölge dışına çıkmış kurumun koordinatı temsilcinin kendi ziyaret satırında görünür; adı
  ve adresi bugün de görünüyor (§3.6).

- **Bilinen sınır — Web liste aralıkları (tur 5 F-27).** Kanıt işaretleri ve bildirim sayfaları varsayılan `from` / `to`'yu Web
  sunucusunun UTC gününden hesaplayıp her istekte gönderir (`VisitEvidenceFlagsController.cs:66-70`, `:99`, `:192`, `:230`;
  `VisitNotificationsController.cs:71-75`): Bakü'de 00:00–04:00 arasında varsayılan aralık dünde biter, kullanıcı aralığı seçerse
  bugünü görür. Yalnız görüntüdür, ret üretmez; FU11 dokunmaz (§20).

- **Bilinen sınır — başka temsilci adına planlı ziyaret (tur 7 F-36).** Oluşturma formu **çağıranın** gününü önerir (sözleşme okuması); A10
  ise ziyaretin kaynağının gününü kullanır. `crm.planned-visit.read-all` taşıyan kullanıcı `ResourceId`'yi değiştirip
  (`_Form.cshtml:150`, `CreatePlannedVisitHandler.cs:80-82`) gün farkı olan başka bir ülkedeki temsilci için plan yaparsa önerilen gün o
  temsilcide dün olabilir: sunucu `planned_visit_date_in_past` ile reddeder, kullanıcı günü elle seçer. Yanlış kayıt oluşmaz. Kaynak
  değişince günün boşaltılması ya da yeniden okunması ürün kararıdır; alınmadı.
- **Bilinen sınır — eski Ziyaret Yürütme sayfası (tur 7 F-40).** `VisitExecution/visit-execution.js:49` (kullanımı `:142`) "henüz günü
  gelmedi" kararını tarayıcının yerel gününden verir. Temsilcinin bölgesindeki tarayıcıda doğrudur; başka bölgedeki tarayıcıda düğme durumu
  sunucu kuralından ayrışabilir. Yalnız düğme durumudur, kararı sunucu verir (A16, A17, A19). FU11 dokunmaz: kaynak metni
  `VisitExecutionFix1WebTests.cs:152` ile sabittir ve sayfa `format.js`'i yüklemez (§20).

- **Neden rapor kilidi yerelden.** "Planlanan günün sonu + 48 saat" kuralı (K-FC ve W1 kararları) bir iş günü kuralıdır;
  UTC gece yarısı Bakü'de 04:00'tür. Sonuç: kilit her ülkede bugünkünden ülkenin UTC farkı kadar erken düşer. Sahip bunu
  önce AZ için (OD-6 A, 2026-12-15), sonra temsilcisi olan bütün ülkeler için kabul etti (OD-6b, 2026-12-16). Ülke tablosundan
  (`CountryTimeZones.cs:17-23`) GMG ülkeleri:

  | Ülke | Bölge | Kilit ne kadar erken (kış / yaz) |
  |---|---|---|
  | TR | `Europe/Istanbul` | 3 / 3 saat |
  | BY | `Europe/Minsk` | 3 / 3 |
  | AZ | `Asia/Baku` | 4 / 4 |
  | GE | `Asia/Tbilisi` | 4 / 4 |
  | UZ | `Asia/Tashkent` | 5 / 5 |
  | TM | `Asia/Ashgabat` | 5 / 5 |
  | KZ | `Asia/Almaty` (tablo başkent değil Almatı; ülke 2024'ten beri tek bölge UTC+5 — ana makinenin bölge verisi eskiyse +6, E-0 (e)) | 5 / 5 (ana makine +6 verirse KZ günü yerel 23:00'te değişir ve kilit 6 saat erken düşer — E-0 (e) kapısı, sahibe sorulur; tur 3 F-17) |
  | UA | `Europe/Kiev` | 2 / 3 |
  | ES | `Europe/Madrid` (Kanarya Adaları'ndaki temsilci de Madrid saatini alır — tablo sınırı) | 1 / 2 |
  | PL | `Europe/Warsaw` | 1 / 2 |

  Dağıtım anında açık pencereler kısalır; yeni kilitten sonra kalan ziyaretler ilk okumada `expired` görünür ve gecikme
  e-postası (OD-3 A) UTC kilidinden sonra bir kez gider. **Dağıtım penceresi 00:00 – (24 − en büyük fark) UTC** (tur 3
  F-17): en büyük fark E-0 (e)'de canlı ana makinede, temsilcisi olan ülkeler için ölçülür. Tablo değerleriyle (en çok 5
  saat) pencere 00:00–19:00 UTC'dir (TR 03:00–22:00); bu pencerede hiçbir açık pencere dağıtım anında kapanmaz. KZ ana
  makinede +6 çıkarsa ya da daha doğudaki bir ülkenin temsilcisi varsa (tabloda CN +8, KG +6 — `CountryTimeZones.cs:17-23`)
  pencere buna göre kısalır.
- **Çalışma takvimi.** MOD-0362 gün türünü verir, bölge taşımaz; FU11 onu değiştirmez. Platform'daki
  `IWorkingHoursProvider` aynı zinciri (kişi → … → kiracı) hedefliyor ama v1'de yalnız kiracı halkası dolu
  (`IWorkingHoursProvider.cs:6-12`); ileride Platform bir "kişinin iş bölgesi" okuma ucu açarsa FU11'in 1. ve 2. halkası
  o uca taşınabilir (§20).
- **Platform emsali.** Platform'un zaman girişi "her bugün kiracının yerel bugünüdür" kuralını zaten uyguluyor
  (`WeekCalendar.cs:12-14`) ve yanıtında `TimeZoneId` + `LocalToday` taşıyor (`TimeEntryModels.cs:340-344`). CRM aynı
  ilkeye geliyor; alan adları OD-7 A ile `today` / `timeZone`.
- **Girdi yorumu değişmez.** `PlannedVisitValidation.cs:43` ve `VisitReportValidation.cs:41` yalnız `yyyy-MM-dd` dışındaki
  ofsetli girdiyi UTC gününe çevirir; Web ve mobil `yyyy-MM-dd` gönderir (mobil notu madde 1). FU11 bu yolu
  `UtcCalendarDay.FromInput`'a taşır (tur 3 F-3; tur 4 F-23 metin düzeltmesi), davranışını değiştirmez.
- **Doğrulanmayanlar.** (1) Canlı ana makinenin işletim sistemi ve saat dilimi kimliği biçimi (depoda Dockerfile yok);
  (2) GMG temsilcilerinin koltuk ve MDM ülkesi doluluğu; (3) bölge düğümlerinin `CountryCode` doluluğu; (4) mobilin
  "bugün"ü nasıl hesapladığı (kaynak depoda değil) — hepsi E-0 ya da mobil ekip sorusudur;
  (5) planlı ziyaret formunun gövdesi günü `UtcDateTime` ile yazar (`PlannedVisitsController.cs:259`): Web ana makinesi UTC'nin
  doğusundaysa gün bir geri kayabilir — koşturulmadı, FU11 kapsamında değil; E-0 (e) ve E4 8. adım ölçer (tur 7 F-35, §20);
  (6) gün değişimi kuralı (§11.6) yalnız Node'da denendi, tarayıcıda koşturulmadı.
- **Sahip kararları (2026-12-15).** CT, OD-1…OD-12'yi önerileriyle sordu; sahip (Beste, kule sohbeti 780dee5f · CT ·
  CRM): «kararlar önerilerin gibi». Kayıt: `docs/records/decisions/2026-12/mod0155-fu11-owner-decisions-01.md`. Aynı kayıt K-FC-4'ün
  ("UTC bugün Faz G'de değişir", `crm-mobile-faz-c-owner-decisions-01.md:35`) MOD-0155 kısmının öne alındığını yazar
  (sahibin aynı günkü isteği: «tamam bunu hazırla»). Platform XMC-001 izni verildi (2026-12-15). 2026-12-16: OD-2b (uç
  tenant-security altında, yalnız `[Authorize]`, Gateway görevi yok) ve OD-9 değişikliği (GMG kiracı saat dilimi
  değiştirilmez; AZ 1. halkadan) ve OD-6b (rapor kilidi ve "bugün" bütün ülkelerde temsilcinin yerel gece yarısından;
  sahip: «sadece tr için değil uz ua by ge tm kz es polonya hepsi için olması gerek»). 2026-12-25: OD-7b A (iki form yerel günü kullanır). 2026-12-26: OD-13 (durak koordinatı; sahip: «yedi karar da önerin gibi»). Açık kalan: E-0 raporu (yürütme).
- **Plan hizalaması.** Plan satırı bu oturumda verilmedi (plan dosyası depoda değil): teslim dilimlerinde
  `plan kimliği yok` / `plan satırı yok` yazıldı; değer uydurulmadı. Mobil Backend İş Planı'nda konu "Faz G" ve mobil
  notunda "A05-4" adıyla geçiyor (`MOBILE-NOTE-W6-pre-order.md:19`); bu FU yalnız MOD-0155 kısmını öne alır.

## 20. Follow-up Items

- **Başka modüllerin "bugün"ü (OD-11):** MOD-0168 ön sipariş (`PreOrderContext.Today` — mobil AÇIK-6), fiyat listesi
  günü, MOD-0151 bölge hazırlığı, MOD-0162 içerik / iddia pencereleri. Her biri aynı `ICrmBusinessClock`'u tüketir; her
  biri kendi paketinde / FU'sunda (DCP-002 ön kontrolüyle).
- **FU-MDM-LE-TIMEZONE:** MDM tüzel kişiliğine saat dilimi alanı — gelirse 1. halka ülke tablosu yerine onu okur.
- **Platform "kişinin iş bölgesi" okuma ucu** (`IWorkingHoursProvider` halkalarıyla) — gelirse zincir tek çağrıya iner.
- OD-3 A kararıyla tarama UTC'dedir; gecikme sorun olursa ziyarete bölge anlık görüntüsü (reddedilen OD-3 B) ayrı iş.
- **Web liste aralıkları:** kanıt işaretleri ve bildirim sayfalarının varsayılan aralığı sunucu `today`'inden (§19 bilinen sınır).
- **Planlı ziyaret formunun gövdesi** (`PlannedVisitsController.cs:259`, `_Form.cshtml:76`): UTC'nin doğusundaki Web ana makinesinde gün
  kayması E-0 (e) ve E4 8. adımda ölçülür; doğrulanırsa ayrı düzeltme (tur 7 F-35).
- **Eski Ziyaret Yürütme sayfası** (`VisitExecution/visit-execution.js:49`): "bugün"ü okuduğu ziyaret takviminin `today`'inden (tur 7 F-40).
- **FU08 paketine önerilen karşı satır (tur 7 F-38; FU08 paketine FU11 dokunmaz, sahibi işler):** «MOD-0155-FU11 (CRM iş saati): hangi paket ikinci
  birleşirse şu dört UTC kuralını ziyaretin kaynağının bölgesine taşır — `VisitReportDeadline.For` çağrısı, saatsiz ziyarette `dueAt` gün sonu,
  [bugün − 2, bugün] penceresi (AC-9), iade iptalinde `PlannedDate` ≥ bugün (K-FU08-6).»
- **Koordinatın öteki satırlara eklenmesi** (planlı ziyaret listesi, plan önizlemesi): mobil 8. maddeye "bunları okuyoruz" derse ayrı iş.
- Ziyaret Çalışma Alanı ve Planlama ekranlarında saat dilimi etiketi (OD-7 A ile bu FU'da yok; istenirse ayrı iş, 7 dil).

## 21. Audited Events (Denetlenen Olaylar)

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`
tablosunda `crm-merkezi-iletim | b | işaret | ICentralAuditDeclaration` (`:18`). Engel yok.

**FU11 yeni yazma komutu eklemez ve hiçbir komutun kaydını, alanını ya da denetim beyanını değiştirmez.** Kanıt: §5'teki
bütün değişiklikler handler içindeki "bugün" / "kilit" hesabı ya da okuma yanıtı ekidir (OD-13 yalnız iki okumaya dokunur); komut kayıtları (`record … Command`) §6'da korunan
yoldur. Bir komutun 409 / 422 dalı (günü gelmedi, kilit geçti, günü geçti) bugün de yazmaz ve denetim kaydı üretmez
(ortak iletici yalnız başarılı komutu yazar); FU11 yalnız o dalın hangi anda açıldığını değiştirir. Saatin Platform / MDM
okumaları okumadır; AUD-001 okuma denetimi istemez. İş günü kuralı değişen komutlar ve bugünkü denetim durumları:

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| `CreatePlannedVisitCommand` | — | PlannedVisit | — (defter `## Bilinen borç` `:128`) | değişmez | — ; FU11 denetim davranışını değiştirmez, borç satırı aynen |
| `UpdatePlannedVisitCommand` | — | PlannedVisit | — (borç `:206`) | değişmez | aynı |
| `CancelPlannedVisitCommand` | — | PlannedVisit | — (borç `:96`) | değişmez | aynı |
| `UpdatePlannedVisitExtraProductsCommand` | Update | PlannedVisit | b | değişmez (`UpdatePlannedVisitExtraProductsCommand.cs:16-22` `ICentralAuditDeclaration`); çalışma durumu kuralı A38 (tur 5 F-25) | — |
| `RecordVisitOutcomeCommand` | — | VisitReport | — (borç `:164`) | değişmez | aynı |
| `SubmitVisitReportCommand` | — | VisitReport | — (borç `:176`) | değişmez | aynı |
| `SubmitVisitReportV2Command` | (bugünkü beyan) | VisitReport | b | değişmez (`VisitReportV2Handlers.cs:72-73` `ICentralAuditDeclaration`) | — |
| `StartVisitExecutionCommand` | (bugünkü beyan) | VisitExecution | b | değişmez (`VisitExecutionModels.cs:174-187` `ICentralAuditDeclaration`) | — |
| `CaptureVisitExecutionCommand` | (bugünkü beyan) | VisitExecution | b | değişmez (`VisitExecutionModels.cs:203-204`) | — |
| `FinishVisitExecutionCommand` | (bugünkü beyan) | VisitExecution | b | değişmez (`VisitExecutionModels.cs:210-211`) | — |
| `SignVisitExecutionCommand` | (bugünkü beyan) | VisitExecution | b | değişmez (`VisitExecutionModels.cs:217-218`) | — |
| `ReopenPlanningWeekCommand` | (bugünkü beyan) | PlanningSession | b | değişmez (`PlanningSessionCommands.cs:76-80` `ICentralAuditDeclaration`) | — |
| `UpdatePlanningSessionSelectionCommand` | — | PlanningSession | — (borç `:207`) | değişmez | aynı |
| `ApplyPlanningSessionCommand` | — | PlanningSession | — (borç `:65`) | değişmez; plan üretim ufku A6 (tur 2 F-12) | aynı |
| `ReplanPlanningSessionCommand` | — | PlanningSession | — (borç `:168`) | değişmez; plan üretim ufku A6 (tur 2 F-12) | aynı |
| `CreateVisitEvidenceExceptionCommand`, `UpdateVisitEvidenceExceptionCommand`, `SubmitVisitEvidenceExceptionCommand`, `WithdrawVisitEvidenceExceptionCommand`, `DecideVisitEvidenceExceptionCommand`, `CancelVisitEvidenceExceptionCommand`, `EndVisitEvidenceExceptionEarlyCommand` | (bugünkü beyan) | VisitEvidenceException | b | değişmez (`VisitEvidenceExceptions.cs:82-125` `ICentralAuditDeclaration`) | — |

"(bugünkü beyan)": komutun `ICentralAuditDeclaration` beyanındaki işlem ve nesne türü; paket yazarı bunları ayrı ayrı
okumadı (FU11 beyana dokunmaz, `CrmCentralAuditF8bTests` değişmeden yeşil kalır — AC-29).

**Borç.** Sekiz komut bugün defterin `## Bilinen borç` bölümündedir; FU11 onları borçtan çıkarmaz ve borca satır eklemez;
`AuditTrailStandardTests.cs:68` CRM `Debt: 167`, `Exceptions: 0` değişmez (AC-29).

**Arka plan işi.** Gecikme taraması bir yazma komutu değildir (bildirim kuyruğuna satır yazar; W5'in kendi kuralı); FU11
taramanın yalnız "kilit geçti mi" sorusunu değiştirir.

**K2 sınıfı değil.** Hiçbir komut kimlik, rol / izin, kiracı durumu, GxP kaydı ya da KVKK özel nitelikli veri değiştirmez.
OD-2 A kararının Platform ucu bir okumadır (AUD-001 okuma denetimi istemez); OD-3 B (ziyarete bölge alanı) reddedildi,
şema ve komut beyanları değişmez.

## Page Help (UXH-001)

Yeni sayfa yok. Ziyaret Çalışma Alanı ve Ziyaret Planlama sayfalarının yardım metni FU11 ile değişmez; "bugün"ün
temsilcinin saatine göre olduğu ileride anlatılabilir; OD-7 A ile ekranda etiket yok. Tur yok.

## Açık kararlar (OD)

Sahip kararı alındı (Beste, 2026-12-15, kule sohbeti 780dee5f · CT · CRM). CT'nin sorusu: «MOD-0155-FU11'deki 12 kararı
(OD-1…OD-12) tablodaki önerilerle kabul ediyor musunuz, yoksa değiştirmek istediğiniz var mı?» Cevap: «kararlar önerilerin
gibi». Her OD CT önerisiyle aynen karara bağlandı; kayıt `docs/records/decisions/2026-12/mod0155-fu11-owner-decisions-01.md`
(K-FC-4'ün öne alınması dahil). Platform izni verildi (2026-12-15); OD-2b ve OD-9
değişikliği ile OD-6b 2026-12-16 (aşağıdaki üç satır: OD-2b, OD-6b, OD-9). OD-7b 2026-12-25. OD-13 2026-12-26. Açık kalan: E-0
(yürütme, §18).

| Kimlik | Konu | Seçenekler | Karar (2026-12-15) | Pakette |
|---|---|---|---|---|
| OD-1 | Bölge çözüm sırası | A: temsilcinin tüzel kişilik ülkesi → kiracı bölgesi → UTC. B (paket yazarı): bölge düğümü ülkesi → tüzel kişilik ülkesi → kiracı → UTC. C: yalnız kiracı bölgesi → UTC | **KARAR 2026-12-15: A** | §3.2, AC-1, AC-2 |
| OD-2 | Kiracı bölgesinin okuma sözleşmesi (Platform'da kiracı kullanıcısının okuyabileceği uç yok) | A: Platform'a tek salt-okur uç (token'daki kiracının `timeZone`'u; XMC-001 sahibi izni). B: 2. halka şimdilik yok (zincir: ülke → UTC); Platform ucu takip işi | **KARAR 2026-12-15: A** — Platform sahibinin XMC-001 izni verildi (2026-12-15) | §3.2, §5, §7, §14, §15 |
| OD-2b | Ucun yeri ve kapısı | A: yeni `api/platform/tenant-context/time-zone` (iki ara katman listesi + Ocelot rotası, integration-agent). B: `GET api/platform/tenant-security/time-zone` (mevcut rota ve listeler, Gateway değişmez) | **KARAR 2026-12-16: B** (Beste, Platform sahibi); kapı yalnız `[Authorize]`, yeni anahtar yok | §5, §6, §15 |
| OD-3 | Token'sız arka plan taraması | A: tarama yalnız token istemeyen halkaları kullanır (OD-1 B ise bölge düğümü; değilse UTC) — e-posta en çok ofset kadar geç, erken değil. B: ziyarete yazılırken `BusinessTimeZone` anlık görüntüsü (eklemeli alan, şema; HIGH risk). C: CRM'e servis kimliği (bugün yok) | **KARAR 2026-12-15: A** — OD-1 A ile tarama UTC'de | §3.2, §4.3, AC-20 |
| OD-4 | Başkasının takvimine bakan yönetici | A: ziyaret başına kurallar ziyaretin kaynağının bölgesiyle, liste penceresi çağıranın bölgesiyle; koltuk okuma anahtarı yoksa zincir düşer. B: her şey çağıranın bölgesiyle | **KARAR 2026-12-15: A** | §3.2, AC-19 |
| OD-5 | Platform / MDM sorulamazsa | A: zincir düşer, okuma da yazma da 5xx vermez, günlüğe yazılır. B: okuma düşer, yazma kuralı 503 verir (sınırda yanlış kabul / ret riski yerine ret) | **KARAR 2026-12-15: A** (okuma ve yazma; ekranda hata yok, günlüğe yazılır) | §3.2, §8, AC-3 |
| OD-6 | Teslim kilidi ve yaz saati; dağıtım etkisi | A: yerel duvar saati (kilit her zaman yerel 00:00). B: yerel gece yarısı + 48 gerçek saat. Alt soru: AZ'de kilidin 4 saat erkene kayması ve dağıtım anında açık pencerelerin kısalması kabul mü, dağıtım saati | **KARAR 2026-12-15: A**; AZ kilidinin 4 saat erkene kayması kabul; dağıtım Bakü 04:00 sonrası (dağıtım saati OD-6b ile genişledi) | §3.3, AC-6, AC-17 |
| OD-6b | Yerel gece yarısının kapsamı (inceleme 2026-12-16 F-4) | A: temsilcisi olan bütün ülkeler (TR 3, UZ / TM / KZ 5 saat …). B: yalnız AZ | **KARAR 2026-12-16: A** (Beste: «sadece tr için değil uz ua by ge tm kz es polonya hepsi için olması gerek»); dağıtım 00:00 – (24 − E-0 (e)'de ölçülen en büyük fark) UTC; tablo değerleriyle 00:00–19:00 (tur 4 F-23) | risk, §3.3, §17.3, §19, Mobil notu |
| OD-7 | Yanıt alan adları ve kapsamı; ekranda bölge etiketi | A: `today` + `timeZone`, üç okuma ucu, etiket yok. B: Platform emsali `localToday` + `timeZoneId`. Alt: yeniden planlama seçenekleri ve planlı ziyaret ayrıntısı da taşısın mı; etiket (7 dil) | **KARAR 2026-12-15: A** (üç uç; etiket yok; iki uç daha OD-7b ile) | §3.4, §11.4, AC-22 |
| OD-7b | UTC gününü kullanan iki Web formu (kanıt istisnası, planlı ziyaret oluşturma) "bugün"ü nereden alır (inceleme 2026-12-25 F-26) | A: formların zaten okuduğu iki uç (`…/visit-evidence-policy/effective`, `…/planned-visits/contract`) eklemeli `today` / `timeZone` taşır; OD-7'nin üç ucu beşe çıkar. B: formlar gün önermez, `min` koymaz, kararı sunucu verir (DTO değişmez, her seferinde gün elle seçilir). C: iki form UTC'de kalır; 00:00–yerel fark arasında önerilen gün reddedilir, bilinen sınır yazılır (AC-32, AC-33, S-29, S-30 çıkar) | **KARAR 2026-12-25: A** (Beste: «Ziyaret oluşturma ve kanıt istisnası formları yerel günü kullanır.») | §3.4, §5, §11.5, AC-32, AC-33 |
| OD-8 | Önbellek ve gecikme | A: yalnız istek kapsamlı; p95 artışı ölçülür, eşik çalışma alanı takviminde +300 ms. B: istekler arası bellek önbelleği (kiracı + kaynak, ≤ 15 dk) | **KARAR 2026-12-15: A** (eşik +300 ms) | §3.1, §8 |
| OD-9 | GMG kiracı ayarı `Asia/Baku` (yalnız OD-2 A ile anlamlı) | kim: Platform operatörü; nereden: Platform › Kiracılar düzenleme formu (`create.js:559` mevcut değeri yükler, `UpdateTenantCommandHandler.cs:82-85` iki alanı da yazar); betikle veri yaması YOK | ~~KARAR 2026-12-15: GMG = `Asia/Baku`~~ → **DEĞİŞTİ 2026-12-16 (Beste): GMG kiracı saat dilimi değiştirilmez.** Gerekçe: GMG Türkiye merkezli kiracıdır; kiracı ayarı Platform'da bütün GMG kullanıcılarının görev, zaman çizelgesi ve iş takvimi saatini belirler (`WorkingHoursProvider.cs:67`, `:97`). AZ kullanıcısı saatini AZ tüzel kişiliğinden alır (1. halka); E-0 (a) dağıtım kapısıdır | §17.3, §18 |
| OD-10 | Web "bugün"ü | A: çalışma alanı (zorunlu — sunucu kuralıyla çakışır) + planlama ayrıntısı sunucu `today`'ine geçer. B: yalnız çalışma alanı | **KARAR 2026-12-15: A** | §11, AC-24, AC-25 |
| OD-11 | Başka modüllerin "bugün"ü (ön sipariş, fiyat, bölge hazırlığı, içerik) | A: FU11 dokunmaz, takip işleri saati tüketir. B: FU11 kapsamına alınır (XMC-001 her modül için) | **KARAR 2026-12-15: A** | §2, §4.2, §20 |
| OD-12 | FU09 ile sıra (`visit_confirm_past_day`, rapor listesi gün süzgeci) | A: hangisi ikinci birleşirse o saati kullanır (FU11 önce ise FU09 paketi güncellenir; FU09 önce ise FU11 iki noktayı ekler). B: FU09 FU11'i bekler | **KARAR 2026-12-15: A**; aynı kural üçüncü noktaya da uygulanır: FU09'un liste satırı alanları (A39; tur 5, ölçüm — yeni karar değil) | §7 |
| OD-13 | «Durağın koordinatı haftalık plana ve ajandaya eklensin mi?» (kaynak: mobil ekibin ihtiyacı) | A (öneri): «Evet, MOD-0155-FU11'e eklerim». B: eklenmez, mobil kurum kayıtlarını tek tek okumayı sürdürür | **KARAR 2026-12-26: A** (Beste: «yedi karar da önerin gibi») | §3.6, §5 DL-5, AC-34…AC-37, S-31…S-34 |

## Mobil notu (mobil ekip — Cihan)

> CRM'den mobil ekibe; FU11 main'e girip canlıya çıktığında geçerli olur (8. madde DL-5 ile, ayrı çıkabilir). O güne kadar bugünkü (UTC) davranış sürer.
> Ayrı dosya: `execution/domains/commercial-suite/work-packs/mobile/2026-12-15-business-clock/MOBILE-NOTE-MOD-0155-FU11-business-clock.md`
> (bu bölümün kopyası, 1–8. maddeler; tek doğru kaynak bu pakettir, AC-28 ölçer). Mobil kaynak bu depoda değil; atıf yok.

1. **Tarih biçimi değişmez.** Ziyaret tarihleri (`plannedDate`, hafta başları) `yyyy-MM-dd` metin olarak kalır; siz de
   `yyyy-MM-dd` göndermeye devam edin.
2. **"Bugün" artık temsilcinin saat dilimidir.** Sunucu "bugün"ü temsilcinin şirketinin ülkesinden (AZ → Bakü) hesaplar
   (ülke bulunamazsa kiracının saat dilimine, o da yoksa UTC'ye düşer). Bu yalnız AZ için değil, temsilcisi olan her ülke
   için geçerlidir (TR, BY, GE, UA, UZ, TM, KZ, ES, PL …). Bakü'de gece 00:00–04:00 arasında bugünkü "dün" hataları
   biter: o saatte bugünün ziyareti başlatılabilir, plansız ziyaret bugüne eklenebilir, dünün ziyareti "kaçırıldı" görünür.
3. **Sunucunun "bugün"ünü kullanın.** Çalışma alanı takvimi (`GET api/crm/visit-workspace/calendar`), ziyaret takvimi
   (`GET api/crm/visit-report/calendar`) ve plan ayrıntısı (`GET api/crm/visit-plan/sessions/{id}`) yanıtına iki eklemeli
   alan gelir: `today` (`yyyy-MM-dd`) ve `timeZone` (IANA, örn. `Asia/Baku`; bölge bulunamazsa `UTC`). "Bugün" rozeti,
   plansız ziyaret tarihi ve "geçmiş gün" kararları için cihaz tarihini değil `today`'i kullanın. Alan yoksa (eski sunucu)
   bugünkü gibi davranın. Alan adları kesindir (sahip kararı, 2026-12-15).
   **Gün değişince `today`'i ilerletin.** `today`, yanıtın geldiği andaki gündür. Uygulama gece yarısını açık geçerse ya da yanıt
   önbellekten / çevrimdışı okunursa olduğu gibi kullanmayın: yanıtla birlikte geldiği cihaz anını saklayın; o andan şimdiye
   `timeZone` bölgesinde kaç gün değiştiyse `today`'e o kadar gün ekleyin (hiçbir zaman geri gitmeyin). Yanıt geldiği anda cihazın
   o bölgedeki günü `today`'den farklıysa (cihaz saati ileri / geri) ve okuma 10 dakikadan eskiyse günü kullanmadan önce takvimi yeniden okuyun. Cihazın saat dilimi ayarını
   kullanmayın; bölge cihazda tanınmazsa `today`'i olduğu gibi alın. Bağlantı gelince takvimi yeniden okuyun. Son sözü sunucu söyler:
   `unplanned_visit_today_only` ya da `visit_not_today` gelirse takvimi bir kez yeniden okuyup günü yenileyin, isteği kendiliğinden
   yeniden göndermeyin.
4. **`reportDeadline` biçimi aynı, değeri erken.** Hâlâ UTC anı (`…Z`). Artık planlanan günün **yerel** gece yarısından
   hesaplanır: Bakü'de 16 Aralık ziyaretinin süresi `2026-12-18T19:59:59Z`'dir (eskiden `2026-12-18T23:59:59Z`); İstanbul'da
   `2026-12-18T20:59:59Z`, Taşkent'te `2026-12-18T18:59:59Z`. Geri sayımı
   bu alandan yapın; kendi hesabınızı yapmayın.
5. **Hata kodları aynı.** `visit_not_today`, `visit_not_yet_due`, `visit_cancel_past_day`, `unplanned_visit_today_only`,
   `visit_report_deadline_passed`, `week_in_past` aynen; yalnız açıldıkları an yerel güne göredir.
6. **Sizden istenen:** uygulamanın bugün "bugün"ü nasıl hesapladığı (cihaz yerel tarihi mi, UTC mi) — Android ve iOS ayrı.
   Cihaz yerel tarihiyse FU11 sonrası sunucuyla hizalanırsınız; yine de 3. maddeyi uygulayın (cihaz saat dilimi yanlış
   ayarlı olabilir).
7. **iOS.** Aynı uçları çağırıyorsa aynı maddeler geçerlidir; kaynak bu depoda olmadığı için CRM ölçemedi.
8. **Durağın koordinatı satırda gelir.** Çalışma alanı takviminde (`GET api/crm/visit-workspace/calendar`, `visits[]`; taslak haftalar dahil)
   ve eski ziyaret takviminde (`GET api/crm/visit-report/calendar`, `items[]`) her satırın sonuna `latitude` ve `longitude` (ondalık sayı) eklenir:
   ziyaretin yapılacağı kurumun koordinatı. Rota için kurum kayıtlarını tek tek okumanız gerekmez. Kurum ya da koordinat yoksa
   ikisi de `null`'dır (`0,0` uydurmayız); o durağı haritada göstermeyin, listede tutun. Alan hiç yoksa (eski sunucu) bugünkü gibi
   davranın. Plan ayrıntısı (`GET api/crm/visit-plan/sessions/{id}`) durak taşımaz; seçilen kurumların koordinatı bugün de
   `…/sessions/{id}/targets`'ta. Bu madde 1–7'den önce canlıya çıkabilir. Mobil ekibin
   2026-12-26 uç listesi (iOS ve Android aynı) haftalık planı ve ajandayı çalışma alanı takviminden okuduğunuzu yazıyor; ek uç gerekmez.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | İş saati, çözüm zinciri, teslim kuralı, koruma testi ve Platform ucu — çekirdek (AC-1…AC-8, AC-31; S-1…S-8, S-27, S-28) | İş saati soyutlaması (ICrmBusinessClock), Saat dilimi çözüm zinciri, Rapor teslim süresi (DeadlineFor), Mimari koruma testi, Runtime Constraints, Failure Path to Verify, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Planlama ve çalışma alanı (AC-9…AC-14; S-9…S-14) — DL-1'e dayanır | İş günü noktaları envanteri (kapsam içi), Repo Scope, Validation Rules, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Rapor, yürütme, kanıt ve bildirim (AC-15…AC-21, A34, A38; S-15…S-21; AC-22'nin sözleşme metinleri) — DL-1'e dayanır | İş günü noktaları envanteri (kapsam içi), Rapor teslim süresi (DeadlineFor), Audited Events (Denetlenen Olaylar), Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Sözleşme eki, Web ve mobil not (AC-22…AC-28, AC-32, AC-33, AC-38…AC-40; S-22…S-25, S-29, S-30, S-35…S-38) — DL-1'e dayanır | Okuma yanıtlarına eklemeli alanlar, Web Ziyaret Çalışma Alanı, Web Ziyaret Planlama ayrıntısı (OD-10), UTC gününü kullanan iki form (OD-7b), Gün değişince: tek kural (tur 7 F-33), Layout & Shell Contract, Mobil notu (mobil ekip — Cihan), Acceptance Criteria | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-5 | Durak koordinatı (AC-34…AC-37; S-31…S-34) — öteki dilimlere dayanmaz | Durak koordinatı (OD-13), Repo Scope, Acceptance Criteria, Test Expectations, Mobil notu (mobil ekip — Cihan) | CT-E2 | plan kimliği yok | plan satırı yok |

Kanıt kuralı (tur 2 F-15): DL-1…DL-4 tek dalda sırayla commit edilir; DL-1 commit'i tek başına derlenmediği için CT-E2 kanıtı dilim başına değil, dört dilim tamamlandıktan sonra **ortak E2** koşusunda alınır ve rapor AC'leri dilim tablosuna göre dilim başına gösterir. DL-5 tek başına derlenir ve kendi CT-E2 kanıtını verir.

Dağıtım kuralı: DL-1…DL-4 ayrı iş paketleri olabilir ama **birlikte birleşir ve canlıya birlikte çıkar** — DL-1 eski
UTC imzalarını kaldırdığı için tek başına derlenmez; DL-2 tek başına çıkarsa Web çalışma alanı (UTC "bugün") plansız ziyarette
422 alır (§11.1). DL-2 ve DL-3 Web'siz çıkarsa §11.5'teki iki form da kendi önerdiği günü reddettirir. AC-29 (S-26) ve AC-30 bu dört
dilimin ortak kapanışıdır. DL-5 tek başına ya da onlarla birlikte birleşip çıkabilir; E-0 kapısı ve dağıtım penceresi onu bekletmez. Dağıtımdan sonra açık Web
sekmeleri yenilenir (sürüm notu; §19, tur 9 F-47).

## Handoff

- **Yapıldı (2026-12-15):** OD-1…OD-12 sahip cevabı (CT önerileri aynen) ve karar kaydı `docs/records/decisions/2026-12/mod0155-fu11-owner-decisions-01.md`
  (K-FC-4'ün öne alınması dahil).
- **Yapıldı (2026-12-26):** OD-13 (durak koordinatı) sahip kararı işlendi; karar kaydına yeni bölüm eklendi.
- **Yapıldı (2026-12-26):** tur 5 incelemesinin F-33…F-40'ı işlendi (§19 Tur 7); yeni sahip kararı yok.
- **Yapıldı (2026-12-28):** tur 6 incelemesinin F-41…F-48'i işlendi (§19 Tur 9); yeni sahip kararı yok.
- **Yapıldı (2026-12-28):** tur 7 incelemesinin F-49…F-52'si işlendi (§19 Tur 10); yeni sahip kararı yok.
- **Yapıldı (2026-12-28):** tur 8 incelemesinin F-53…F-56'sı işlendi (§19 Tur 11); yeni sahip kararı yok.
- **Yapıldı (2026-12-28):** `ready-for-dev` (sahip kararı) ve tur 9 incelemesinin F-57, F-58'i (§19 Tur 12).
- **Sıradaki adım:** bu sürümün CT-APR-02 incelemesi (yazandan ayrı oturum; önceki sürüm d112eef8 UYGUN) → CT-APR-01 onay satırı →
  E-0 ölçümü (salt okuma, §17.3; ülke farkları dahil; paralel yürür) ve sayıların sahibe raporu → sahibin kod izni. Platform izni verildi; uç yeri ve kapısı OD-2b; Gateway görevi
  yok; GMG kiracı saat dilimi değiştirilmez (OD-9, 2026-12-16) — temsilcisi olan her ülkede temsilcilerin koltuk bağı
  ve E-0 kapısı dört dilimin ortak dağıtımından önce tamamlanır (OD-6b; tur 4 F-23, tur 5 F-31).
- **Mobil ekibe:** "Mobil notu" bölümü / ayrı not dosyası; 6. maddenin cevabı istenir; 8. madde 2026-12-26'da yanıtlandı (çalışma alanı takvimi) (iletim sahibin kararı; FU11
  dağıtımından önce).
- **Dağıtım:** DL-1…DL-4 birlikte, DL-5 bağımsız; 00:00 – (24 − E-0 (e)'de ölçülen en büyük fark) UTC; tablo değerleriyle 00:00–19:00 (OD-6b, tur 3 F-17).
- Bu paket kod, commit, push ya da dağıtım izni değildir.
