---
id: MOD-0155-FU10
name: Rep Visit Provenance Gate
parent: MOD-0155
parent_name: Field Sales / Visit Planning
siblings: MOD-0155-FU01 (Planned Visit) · MOD-0155-FU02 (Visit Report) · MOD-0155-FU08 (Work Center Visit Provider) · MOD-0155-FU09 (Visit Mobile Contract Alignment) · MOD-0155-FU11 (CRM Business Clock) · MOD-0155-FU03 / FU04 / FU05 / FU06 / FU06B / FU07
domain: commercial-suite
service: Diten.CrmService
frontend: frontend/Diten.Web (DL-2: bir JS isteği, iki API model alanı, Planlı Ziyaret ayrıntısının sıklık kartı; DL-3: Ziyaret Planlama'nın plan dönemi seçimi — §11; resx değişmez)
shell: tenant
golden_reference: none (yeni ekran yok; mevcut ayrıntı sayfasında bir kart satırı değişir, plan açma formlarından ülke alanı kalkar; Golden DataTable yüzeyi değil, `verify_datatable_page` gerekmez)
data_mode: n/a (liste ekranı değişmez)
entity_base: n/a (yeni entity yok; saklanan alan değişmez — PlannedVisit, PlanningSession mevcut EntityBase türleri)
status: ready-for-dev
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0155-fu10-rep-visit-provenance-gate
started: 2026-12-08
target: TBD (bu sürümün CT-APR-02 incelemesi + CT-APR-01 onay satırı + sahibin kod izni sonrası; birleşme FU08 → MOD-0162-FU06 → MOD-0155-FU09'dan sonra — K-FU10-7; DL-1'in kodu o üçü main'e girince yenilenen paket sürümüyle başlar — §18; DL-3 FU09'u beklemez — K-FU10-17, §18)
form_field_count: 0
decision_ids: [K-FU10-1, K-FU10-2, K-FU10-3, K-FU10-4, K-FU10-5, K-FU10-6, K-FU10-7, K-FU10-8, K-FU10-9, K-FU10-10, K-FU10-11, K-FU10-12, K-FU10-13, K-FU10-14, K-FU10-15, K-FU10-16, K-FU10-17, K-FU10-18, K-FU10-19, K-FU10-20, K-FU10-21]
predecessor: MOD-0155-FU01 (PlannedVisit, seçim kökeni) · WP-VP-2 (B-3: köken sunucuda türetilir) · MOD-0155-FU05 / WP-VP-3A (planlama oturumu) · WP-VW-W2 (erteleme kopyası)
consumers: mobil uygulamalar (Android, iOS — Cihan'ın ekibi) · Web (Planlı Ziyaretler, Ziyaret Planlama)
dependencies:
  - MOD-0155 (parent — saha ziyaret kayıt sistemi)
  - MOD-0155-FU01 (ZORUNLU ÖNCÜL — bu FU, FU01'in kampanya / seçim kökeni maddelerini açıkça geçersiz kılar; §1.1)
  - MOD-0155-FU09 (BİRLEŞME ÖNCÜLÜ — aynı liste DTO'suna `workStatus` / `reportDeadline` ekler; K-FU10-7, §18)
  - MOD-0165 (Campaign, CyclePeriod) ve MOD-0167 (Segment, StrategyTemplate) — bu FU onların koduna dokunmaz; DL-3 plan dönemini mevcut depo arayüzünden yalnız okur
---

# MOD-0155-FU10 — Temsilci ziyaret kökeni kapısı

> **`ready-for-dev` — onay satırı bekler; tek başına kod izni vermez.** Sıra: bu sürümün CT-APR-02 incelemesi → aynı SHA'ya
> CT-APR-01 onay satırı → sahibin ayrı kod izni → kod. `runtime_code_allowed: false` bunu söyler; onaydan sonra künye değişmez.
>
> **Ne getirir:** temsilciye dönen ziyaret okumalarından üç köken kimliği (`CampaignId`, `SegmentId`,
> `StrategyTemplateId`) anahtarıyla birlikte çıkar; ayrıntının sıklık bloğundan politika kodu, adı, seçim gerekçesi ve iki
> kampanya / segment neden kodu çıkar; planlı ziyaret listesindeki `?campaignId=` süzgeci kalkar; hafta planı önizlemesinin
> oyunu anlatan üç kodu nötr koda çevrilir. Saklanan veri, kökenin türetilmesi, denetim ve erteleme kopyası değişmez. Ayrı
> küçük dilim (DL-3): temsilci plan dönemlerini `crm.territory.read` olmadan okuyabilsin diye dar bir okuma ucu.
>
> **Kaynak:** sahip kararları K-FU10-1…K-FU10-10 (Beste, 2026-12-08) ve K-FU10-11…K-FU10-13 (Beste, 2026-12-25); karar
> kaydı `docs/records/decisions/2026-12/mod0155-fu10-owner-decisions-01.md`. K-FU10-14 ve K-FU10-16…K-FU10-19 sahip kararıdır
> (Beste, 2026-12-26); K-FU10-20 ve K-FU10-21 de sahip kararıdır (Beste, 2026-12-28). **K-FU10-15 (dönem ucunun biçimi, DL-3) CT uygulamasıdır, sahip kararı değildir.**
>
> **Revizyon 4 (2026-12-26, inceleme tur 3 — `docs/records/reviews/MOD-0155-FU10/2026-12-26-4ad3996c.md`, F-9…F-14; kapanış
> tablosu §19).** Ölçüm commit'i yerel `origin/main` 5f2784028. b0b6c0e02 (revizyon 3 ölçümü) ile arasında bu paketin atıf
> yaptığı CRM ve Web kaynağı değişmedi (`git diff --stat`); `AuditTrailStandardTests.cs:68` 5f2784028'den ölçüldü.
>
> **Revizyon 5 (2026-12-26).** K-FU10-14 sahip kararı oldu; K-FU10-15 ile DL-3 (temsilcinin dönem okuması, §3.5) eklendi;
> K-FU10-16 ayrı izleme işi olarak §20'ye yazıldı. DL-3'ün üç sorusu yanıtlandı: K-FU10-17…K-FU10-19 (sahip kararı, §19).
> Ölçüm commit'i aynı (5f2784028).
>
> **Revizyon 6 (2026-12-28).** WP-VW-W4-FIX-k (sahip onayı 2026-12-28) ile uyum: sunucu kapanmış ya da bitmiş dönemle yeni hafta
> planı açmayacak. Uç yine bütün dönemleri döndürür; AC-27'nin plan açma kolu yalnız açık dönemleri dener (§3.5, §16, S-44, Mobil
> notu 8). Uç, alan ve dilim değişmedi.
>
> **Revizyon 7 (2026-12-28, inceleme tur 4 — `docs/records/reviews/MOD-0155-FU10/2026-12-28-307540ab.md`, F-15…F-22; kapanış §19).**
> DL-1'in koduna kapı kondu (§18): listeler FU08, MOD-0162-FU06 ve FU09 main'e girince yeni sürümde yenilenir. K-FU10-20 açık.
>
> **Revizyon 8 (2026-12-28, inceleme tur 5 — `docs/records/reviews/MOD-0155-FU10/2026-12-28-0704ad6b.md`, F-23…F-27; kapanış §19).**
> K-FU10-20 kapandı: onay / tercih kartı, okuma yetkisi olmayan kullanıcıda hiç çizilmez (ayrı küçük iş). Kapı, alan ve dilim değişmedi.
>
> **Revizyon 9 (2026-12-28).** Künye `ready-for-dev` oldu (sahip kararı, Beste: «geçir»). Önceki sürümün incelemesi UYGUN'dur
> (tur 7, `docs/records/reviews/MOD-0155-FU10/2026-12-28-9a2e549d.md`); tek düşük bulgusu F-32 işlendi (§18). K-FU10-21: FU01, FU04 ve FU05
> paketlerine geri işaret notu yazılmaz; üç paket hiç değişmez (§1.1, §18). Kapı, alan, dilim ve ölçüt değişmedi.
>
> **Revizyon 10 (2026-12-28, inceleme tur 8 — `docs/records/reviews/MOD-0155-FU10/2026-12-28-85705c32.md`, F-33…F-36; kapanış §19).** Yalnız
> kod izni cümleleri, FU11 satırları ve §1.1'in gerekçesi düzeltildi. Kapı, alan, dilim ve ölçüt değişmedi.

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

**Amaç.** ARCH GATE'i sunucuda uygulamak: tıbbi temsilci kampanya ve strateji şablonunu ("oyun") görmez, seçmez; segment
kimliğini görmez, segment seçmez ve segmentle süzmez; segment adı yalnız bilgi rozetidir (K-4, K-FU10-11). Bunlar yönetici /
pazarlama kavramıdır; sunucu her doktor için türetir ve köken olarak saklar.

**Kapının dışında kalan açık.** Bu kapı Knowledge okumasını kapsamaz: `GET api/crm/knowledge/contents` (liste ve ayrıntı)
temsilciye bugün de, FU10'dan sonra da `CampaignId` / `SegmentId` döndürür ve `?campaignId=` süzgecini kabul eder; ayrı
MOD-0162 takip paketi bitene kadar açık sürer (K-FU10-9, §2, §20).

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
| `GET api/crm/planned-visits/{id}` → `frequency` | `selectedPolicyCode`, `selectedPolicyName`, `selectionReason`; `reasonCodes` içinde `campaign_context_missing`, `segment_context_missing` | üç anahtar ve iki kod yok; sıklık durumu, politika kimliği, sıklık türü, ziyaret sayısı, dönem, öteki neden kodları ve çözüm zamanı aynen | K-FU10-12 |
| `GET api/crm/visit-plan/sessions/{id}` | `segmentId`, `campaignId` | anahtar yok | K-FU10-2 |
| `GET api/crm/planned-visits?campaignId=` | süzer (üyelik çıkarılabilir) | parametre yok sayılır; süzgeç sözleşmeden çıkar | K-FU10-3, §4.2 |
| `POST api/crm/visit-plan/preview` → `content[]`, `scheduled[]` | `contentStatus = no-strategy`; `reasonCodes` içinde `strategy_not_found`, `multiple-plays` | sırasıyla `no-content`, `content_not_available`, `content_selected_by_rule`; öteki her alan ve kod aynen | K-FU10-14 |
| `GET api/crm/visit-plan/cycle-periods` (yeni, DL-3) | yok; temsilci dönemleri `crm.territory.read` isteyen üç uçtan okur | `crm.visit-plan.read` ile altı alanlı dönem listesi | K-FU10-15 |
| Saklama, türetme, denetim, erteleme kopyası | — | değişmez | K-FU10-1 |

**Yeni kullanıcı metni yok.** Web görünümleri üç kimliği okumaz; yalnız Planlı Ziyaret ayrıntısının sıklık kartı politika
adını çizer ve o satır kalkar (§11, K-FU10-12). DL-3 iki plan açma görünümünden ülke alanını kaldırır, metin eklemez. Kiracı modülünün 7 dil kuralı (en, tr, fr, es,
zh, ar, ru) yeni resx satırı doğurmaz; AC-17 bunu fark denetimiyle ölçer.

### 1.1 FU01'in geçersiz kılınan maddeleri

FU01 (`ready-for-dev`) kampanyayı yazılabilir alan, liste süzgeci ve görünür seçim kökeni olarak tanımlıyor. FU10 bu
maddeleri aşağıdaki gibi geçersiz kılar; FU01'in saklama maddeleri (AC-SELECTION-1, §17 satır 14) aynen geçerlidir.

| FU01 yeri | FU01 metni | FU10 sonrası |
|---|---|---|
| §4.5 alan 25 (`MOD-0155-FU01-visit-planning-planned-visit.md:276`) | `CampaignId` form alanı, "yalnız bağlam anahtarı" | form alanı değil; sunucu türetir (kod WP-VP-2'den beri böyle, `CreatePlannedVisitHandler.cs:165-169`, saklama `CreatePlannedVisitHandler.cs:219`); temsilciye dönen okumada yok |
| §11.1 form alanı 14 (`MOD-0155-FU01-visit-planning-planned-visit.md:665`) | kullanıcı-form alanı `CampaignId` | form alanı değil (form sayısı 18 → 17; Compact kararı değişmez: 17 > 8) |
| §11.2 `_Filter.cshtml` (`MOD-0155-FU01-visit-planning-planned-visit.md:704`) | süzgeç listesinde `campaignId` | süzgeç yok; uç parametreyi yok sayar (§4.2) |
| §12.1 V16 (`MOD-0155-FU01-visit-planning-planned-visit.md:763`) | istekteki kampanya var olmalı | geçersiz; istek değeri doğrulanmaz, saklanmaz, türetilen yazılır; çağrısız denetim ve hata kodu kalkar (§3.3, K-FU10-13) |
| §4.6 seçim kökeni tablosu (`MOD-0155-FU01-visit-planning-planned-visit.md:358-360`) | `SegmentId` / `CampaignId` / `StrategyTemplateId` okunur köken | saklama aynen; ayrıntı yanıtında yok |
| §4.6 içerik konumu (`MOD-0155-FU01-visit-planning-planned-visit.md:342`) | `StrategyTemplateId` köken snapshot'ı | saklama aynen; ayrıntı yanıtında yok |
| §4.6 sıklık kökeni tablosu (`MOD-0155-FU01-visit-planning-planned-visit.md:305`, `MOD-0155-FU01-visit-planning-planned-visit.md:307-308`) | `SelectedPolicyCode` / `SelectedPolicyName`, `SelectionReason`, `ReasonCodes` okunur köken | saklama aynen; ayrıntı yanıtında üç alan yok, `ReasonCodes` iki kampanya / segment kodu süzülerek döner (K-FU10-12) |
| §11.2 `Details.cshtml` seçim kökeni paneli (`MOD-0155-FU01-visit-planning-planned-visit.md:702`) | "selection-origin" paneli | panel yalnız seçim kipini ve karar vereni gösterir (bugünkü Web, kimlik yok); aynı satırdaki "frequency" paneli politika adını çizmez |
| frontmatter `form_field_count` (`MOD-0155-FU01-visit-planning-planned-visit.md:20`) | `form_field_count: 18` | 17 (alan 14 `CampaignId` form alanı değil); FU01 düzenlenmez; geçerli sayı bu satırdadır (K-FU10-21) |
| §2 SoR tablosu `Campaign` / `CampaignTarget` satırı (`MOD-0155-FU01-visit-planning-planned-visit.md:137`) | MOD-0165; "yalnız `CampaignId` bağlam anahtarı (§4.5)" | SoR MOD-0165 aynen; `CampaignId` yazılabilir bağlam anahtarı değil, sunucu türetir ve saklar; temsilciye dönen okumada yok |
| §11.1 Compact gerekçesi (`MOD-0155-FU01-visit-planning-planned-visit.md:684`) | "18 > 8 ⇒ `golden_reference: compact`" | 17 > 8 ⇒ Compact; karar değişmez |
| §11.2 `_Form.cshtml` (`MOD-0155-FU01-visit-planning-planned-visit.md:703`) | "§11.1'deki **18 alan**" | 17 alan; `CampaignId` formda yok (bugünkü Web de göndermez, `VisitPlanningPhase2WebTests.cs:141`) |

**Geçersiz kılma usulü (K-FU10-10).** FU01 `ready-for-dev` ve `runtime_code_allowed: true` kalır
(`MOD-0155-FU01-visit-planning-planned-visit.md:12-13`); onayı ve öteki maddeleri değişmez. Geçersiz kılma yalnız bu bölümde yazılıdır;
FU01, FU04 ve FU05 dosyalarına not eklenmez (K-FU10-21, 2026-12-28; K-FU10-10'un not kuralının yerine geçer). Neden: bu üç
paketin onayı eski usuldendir; dosyaya kural başlangıcından sonra hiçbir commit'in dokunmamış olmasına bağlıdır
(`scripts/pack_approval.py:1651-1656`). Tek satırlık not onu düşürür, sonradan geri alınan not bile. Bilinen sınır: FU01, FU04 ya da FU05'i tek başına
okuyan, değişikliği orada görmez.

### 1.2 FU04 ve FU05'in dış yüzü değişen maddeleri (K-FU10-14)

FU04 (`ready-for-dev`) çözücünün durum ve neden kodlarını tanımlar; FU05 (`ready-for-dev`) bu durumu plan önizlemesinde
gösterir. İç kodlar ve FU04'ün kendi ucu (`POST api/crm/visit-content/preview`, K-FU10-8) aynen kalır; geçersiz kalan yalnız
bu değerlerin `POST api/crm/visit-plan/preview` yanıtına çevrilmeden çıkmasıdır.

| Yer | Metin | FU10 sonrası |
|---|---|---|
| FU04 §3 sözlük, §4.1 alan 1 (`MOD-0155-FU04-visit-content-sequence.md:230`, `MOD-0155-FU04-visit-content-sequence.md:249`) | `Status` değeri `no-strategy` | çözücüde aynen; plan önizlemesinde `no-content` |
| FU04 §4.1 alan 11 (`MOD-0155-FU04-visit-content-sequence.md:259`) | `ReasonCodes` değeri `strategy_not_found` | çözücüde aynen; plan önizlemesinde `content_not_available` |
| FU04 §12 V1, §13 "Strateji yok" (`MOD-0155-FU04-visit-content-sequence.md:456`, `MOD-0155-FU04-visit-content-sequence.md:470`) | `Status=no-strategy`, `strategy_not_found` | çözücü sonucu olarak aynen; plan önizlemesinin okuyucusu nötr kodları görür |
| FU05 "Doctor with no resolvable content" satırı (`MOD-0155-FU05-microtarget-visit-planning-engine.md:503`) | FU04 durumu yüzeye çıkar (`no-strategy`) | durum yine yüzeye çıkar, adı `no-content` olur; süre ve planlama davranışı aynen |

`multiple-plays` hiçbir module pack'te tanımlı değildir; yalnız WP-VP-2'de geçer
(`WP-VP-2-rep-scope-names-territory-derivation.md:96`). Bu tabloda satırı bu yüzden yok. İki pakete not eklenmez (K-FU10-21).

## 2. Ownership and Boundaries

**Kapsam içi (CRM — Beste):**
- Üç okuma ucunun yanıt DTO'larından köken kimliklerinin çıkarılması (§3.1).
- Ayrıntının sıklık bloğundan politika kodu, adı, seçim gerekçesi ve iki neden kodunun çıkması (§3.1, K-FU10-12); sıklık
  bloğunda politikadan yalnız kimlik (`SelectedFrequencyPolicyId`) kalır. Kod ve ad kampanya ya da segment hedefli bir
  politikayı adıyla söyler; `SelectionReason` metni politika kodunu taşır (`VisitFrequencyResolveEngine.cs:285-287`).
- Çağrısız kampanya denetimi ile `planned_visit_campaign_not_found` kodunun kaldırılması (§3.3, K-FU10-13).
- Hafta planı önizlemesinin üç kodunun yanıt sınırında nötr koda çevrilmesi (§3.4, K-FU10-14). Temsilci "bu ziyaret için
  hazır içerik yok" bilgisini almaya devam eder; nedenin oyun olduğunu öğrenmez.
- Temsilcinin plan dönemlerini mevcut `crm.visit-plan.read` ile okuduğu dar uç ve Web Ziyaret Planlama'nın ona geçmesi
  (§3.5, K-FU10-15, DL-3). Yeni anahtar yok; mevcut dönem uçlarının anahtarı değişmez.
- Liste süzgecinin kaldırılması ve sözleşmedeki süzgeç listesinin düzeltilmesi (§3.2).
- Kapıyı koruyan mimari test (§17, AC-11), temsilci eylemlerini sayan test (§17.4, AC-22) ve mobil şekil testinin yeni şekle güncellenmesi (AC-12).
- Web'in oturum güncellemesinde bu alanları geri göndermesinin kaldırılması ve Web API modelindeki alanın silinmesi; sıklık
  kartının politika adını bırakıp ziyaret sayısına bağlanması (§11; paket yorumu, §19).

**Kapsam dışı (açıkça):**
- İçerik yolculuğu ve aşama alanları (`contentEngagementJourneyId`, `content.journeyId`, `contentItems[].journeyId` …) —
  K-FU10-5; "Doktora göster" içerik zinciri bunlara dayanır. AC-4 bunların durduğunu ölçer.
- Kampanya okuma uçlarının `crm.territory.read` yedeği (`CampaignPermissions.cs:22`, `CampaignsController.cs:44`) —
  K-FU10-6: MOD-0165-FU-RBAC takibi; rol belgesindeki "temsilciye verilmeyecek" satırı PR #508'de (d26be4e9c).
- Yönetici ucu (kökeni gösteren) — K-FU10-1; bu paket dışı.
- İstek tarafı: planlı ziyaret oluştur / güncelle ve oturum oluştur / güncelle istekleri üç anahtarı kabul etmeye devam eder
  ve sunucu bugünkü gibi yok sayar (`CreatePlannedVisitHandler.cs:165-169`, `PlanningSessionCommandHandlers.cs:106-109`,
  `PlanningSessionCommandHandlers.cs:332-356`). Eski istemci kırılmaz (AC-8).
- Kod değerleri: `selection.selectionMode`, `content.contentSource` (`strategy` / `manual`), `contentItems[].source`
  (`play` …) ve `source` (`campaign` …) kimlik değil, sözlük değeridir; K-FU10-2 üç kimlikle, K-FU10-14 önizlemenin üç
  durum / neden koduyla sınırlı. `strategy` ve `play` değerleri temsilciden ayrı bir işle gizlenir (K-FU10-16, §20); bu
  pakette değişmez.
- Segment adı bilgi rozeti (`ContactPeriodStatusReader.cs:283-290`) — dayanak K-4 (`ROADMAP-visit-planning.md:41`, "segment
  yalnız bilgi rozeti") ve K-FU10-11: ad `SegmentBadges` (kurum doktorları, oturum hedefleri) ve `WorkspaceVisitDto.Badges`
  (takvim) içinde dönmeye devam eder; kimlik dönmez, segment seçilmez, segmentle süzülmez (mimari kapının kapalı istisna
  listesindeki tek satır, §17.3).
- `POST api/crm/visit-content/preview` yanıtının üst düzey `StrategyTemplateId`'si (`VisitContentSequenceModels.cs:70`,
  `VisitContentSequenceResult`) — K-FU10-8 (kapalı): bu paket dışı; uç `crm.visit-content.preview` ister ve anahtar
  temsilciye verilmez (rol belgesi `ROL-VE-TEST-KULLANICISI.md:57`, 76cb075b0, PR #521); takip §20. Aynı uç `no-strategy` ve
  `strategy_not_found` kodlarını da çevrilmeden döndürmeye devam eder (temsilci bu ucu açamaz). Bu yüzden
  `VisitContentSequenceResult` mimari kapının kökü değildir (§17.3).
- **Knowledge içerik okuması — K-FU10-9 (kapalı, Beste, 2026-12-08): bu paket dışı, ayrı MOD-0162 takip paketi.**
  `GET api/crm/knowledge/contents` (liste) ve `GET api/crm/knowledge/contents/{contentId}` (ayrıntı)
  `[HasPermission(Perms.Read)]` = `crm.knowledge.read` ister (`KnowledgeContentsController.cs:28-29`, `:50-51`;
  `KnowledgePermissions.cs:12`) ve temsilci bu anahtarı taşır (rol belgesi `ROL-VE-TEST-KULLANICISI.md:35`). Yanıt
  satırı `CampaignId` ve `SegmentId` döner (`KnowledgeDtos.cs:18-19`, `KnowledgeMapper.cs:24-25`); liste ucu
  `[FromQuery] Guid? campaignId` süzgecini kabul eder (`KnowledgeContentsController.cs:39`), yani K-FU10-3'ün planlı
  ziyaret listesinde kapattığı üyelik kâhini burada bugün de açıktır (FU10'un yarattığı bir açık değil). **"Herkes için
  çıkar" (K-FU10-1 deseni) burada uygulanamaz:** aynı okuma Knowledge yönetim ekranını besler — yazar formu kampanyayı
  seçer ve segmenti gizli alanla geri gönderir (`Views/CRM/Knowledge/_Form.cshtml:345-357`), ayrıntı sayfası ikisini
  gösterir (`Views/CRM/Knowledge/Details.cshtml:366-376`); alanı herkesten çıkarmak yazar formunu bozar. Kural ayrı
  pakette izne bağlıdır (§20). `KnowledgeContentDto` FU10 mimari kapısının kökü **değildir** (Knowledge ziyaret yanıtı
  değil, FU10 kapsamı dışı); kapı takip paketinde kendi testini alır.
- **Sıklık politikası uçları (CT-APR-02 F-3): bu paket dışı.** `VisitFrequencyPolicyDto` `CampaignId` ve `SegmentId`
  taşır (`VisitFrequencyPolicyDtos.cs:14-15`) ve liste / ayrıntı uçlarından döner (`VisitFrequencyPoliciesController.cs:48-57`,
  `:86-89`); `GET api/crm/visit-frequency-policies/resolve` `campaignId` ve `segmentId` sorgu parametresi alır
  (`VisitFrequencyPoliciesController.cs:63-83`, parametreler `:71-72`) — seçilen politika bu iki bağlam değerine bağlı olduğu için
  (neden kodları `campaign_context_missing` / `segment_context_missing`, `VisitFrequencyResolveContracts.cs:34-35`)
  kampanya / segment kapsamlı politika varlığı sorgulanabilir. Okuma uçlarının hepsi (`contract`, liste, `resolve`, ayrıntı,
  `analysis`) `crm.territory.read` yedeğiyle korunur (`VisitFrequencyPoliciesController.cs:43`, `:49`, `:64`, `:87`, `:96`;
  `VisitFrequencyPolicyPermissions.cs:17`; sınıf yorumu `VisitFrequencyPoliciesController.cs:20-23`). Temsilciye dönen
  planlı ziyaret ayrıntısı seçilen politikanın kimliğini verir: `Frequency.SelectedFrequencyPolicyId`
  (`PlannedVisitModels.cs:145`) — sıklık bloğunda politikadan kalan tek alan budur (K-FU10-12); köken kimliği değildir,
  ama `crm.territory.read` taşıyan biri bu kimlikle politikayı açıp `CampaignId` / `SegmentId`'yi okuyabilir. Bugün
  temsilci bu anahtarı taşımaz (rol belgesi "temsilciye verilmeyecek anahtarlar", `ROL-VE-TEST-KULLANICISI.md:56`,
  PR #508); asıl düzeltme (uçların `crm.visit-frequency-policy.read` / `.resolve`'a geçmesi) MOD-0165-FU-RBAC takibine
  katılır (§20). Rol belgesindeki satır sıklık politikası uçlarını da anıyor (main); FU10 o belgeyi değiştirmez.
- **`crm.territory.read`'in temsilci rolünden kaldırılması: bu paket dışı, ama bu paketin etkisi ona bağlı.** Anahtar rolde
  durdukça temsilci kampanya, sıklık politikası, strateji şablonu, segment ve kapasite okumalarını doğrudan açabilir; FU10'un
  yanıtlardan çıkardığı bilgi başka uçtan okunur. Anahtar bugün kaldırılırsa temsilci yeni hafta planı açamaz (§3.5). Sıra ve
  ara dönem §18'dedir. Canlı roldeki bugünkü durum ölçülmedi.
- **İçerik yolculuğu seçim uçları (§3.5 tablosu, 4. ve 5. satır): bu paket dışı.** DL-3 onları açmaz; takip §20.
- **Kampanya, segment ve politika uçları temsilciye açılmaz** (K-FU10-15'in sınırı).
- **Ön sipariş fiyat segmenti (tur 2 F-4): bu paket dışı.** Temsilcinin `commercial.pre-orders.read` ile okuduğu
  `PreOrderDto` (`PreOrderModels.cs:51`; uçlar `PreOrderControllers.cs:31`, `PreOrderControllers.cs:91`), eczane ve depo
  içinde `PreOrderParty.SegmentCode` anahtarını taşır (`PreOrder.cs:120`). Bugün hiçbir yazma yolu doldurmaz
  (`PreOrderCommandHandlers.cs:75-81`), değer hep `null`. Kapsam dışı, çünkü MOD-0156 fiyat segmentidir, ziyaret kökeni
  değildir ve yanıt ziyaret yanıtı değildir; doldurulmadan önce temsilci görünürlüğü kararı istenir (§20).
- Gateway / `ocelot.json` (§15), `.antigravity/**`, başka domain'ler.

**SoR sınırı.** Planlı ziyaret ve planlama oturumu CRM'de (MOD-0155) kalır; kampanya MOD-0165'te, segment ve strateji
şablonu MOD-0167'de. Plan dönemi (`CyclePeriod`) MOD-0165'te kalır; DL-3 onu yalnız okur. FU10, MOD-0155'in okuma yanıtlarını
daraltır ve temsilciye bir okuma ucu ekler.

## 3. Owned Objects

**Yeni yazma komutu YOK.** DL-1 ve DL-2'de yeni uç yoktur; tek yeni üretim sınıfı saf bir kod eşleyicisidir
(`VisitPlanPreviewRepCodes`, §3.4). DL-3 tek bir okuma ucu ve onun sorgusunu ekler (§3.5). Değişen öteki her şey mevcut bir DTO'dan alan silmek, mevcut bir sorgudan parametre silmek, mevcut bir eşleyicinin satırını
silmek, iki neden kodunu eşleyicide süzmek ya da çağrısız bir denetimi silmektir.

### 3.1 Yanıt DTO'ları

| Tür | Ad | Değişiklik |
|---|---|---|
| DTO | `PlannedVisitListItemDto` (`PlannedVisitModels.cs:11-45`) | `CampaignId` (`PlannedVisitModels.cs:30`) silinir |
| DTO | `PlannedVisitDetailDto` (`PlannedVisitModels.cs:50-108`) | üst düzey `CampaignId` (`PlannedVisitModels.cs:72`) silinir; konum parametre sayısı 53 → 52 |
| DTO | `PlannedVisitContentRefDto` (`PlannedVisitModels.cs:168-178`) | `StrategyTemplateId` (`PlannedVisitModels.cs:175`) silinir; öteki dokuz alan aynen (K-FU10-5) |
| DTO | `PlannedVisitSelectionProvenanceDto` (`PlannedVisitModels.cs:180-186`) | `SegmentId`, `CampaignId`, `StrategyTemplateId` (`PlannedVisitModels.cs:181-183`) silinir; `SelectionMode`, `DecidedAt`, `DecidedBy` kalır |
| Eşleyici | `PlannedVisitMapper` (`PlannedVisitMapper.cs:12-40`, `:103-112`) | liste ve ayrıntı kurucusundan `p.CampaignId` (`PlannedVisitMapper.cs:16`, `PlannedVisitMapper.cs:28`), `ToContent`'ten ve `ToSelection`'dan silinen alanlar düşer |
| DTO | `PlannedVisitFrequencyProvenanceDto` (`PlannedVisitModels.cs:143-153`) | `SelectedPolicyCode`, `SelectedPolicyName` (`PlannedVisitModels.cs:146-147`) ve `SelectionReason` (`PlannedVisitModels.cs:151`) silinir; öteki yedi alan aynen (K-FU10-12). `PlannedVisitConsentProvenanceDto.SelectionReason` (`PlannedVisitModels.cs:164`) onay gerekçesidir, değişmez |
| Eşleyici | `PlannedVisitMapper.ToFrequency` (`PlannedVisitMapper.cs:91-95`) | üç argüman düşer; `ReasonCodes`, `FrequencyReasonCodes.CampaignContextMissing` ve `SegmentContextMissing` (`VisitFrequencyResolveContracts.cs:34-35`) süzülerek verilir, öteki kodlar sırasıyla kalır |
| DTO | `PlanningSessionDto` (`VisitPlanningModels.cs:229-265`) | `SegmentId`, `CampaignId` (`VisitPlanningModels.cs:239-240`) silinir |
| Eşleyici | `PlanningSessionMapper.ToDto` (`PlanningSessionMapper.cs:9-33`) | `s.Selection.SegmentId`, `s.Selection.CampaignId` (`PlanningSessionMapper.cs:20-21`) düşer |

### 3.2 Liste süzgeci ve sözleşme

| Tür | Ad | Değişiklik |
|---|---|---|
| Query | `ListPlannedVisitsQuery` (`ListPlannedVisitsQuery.cs:11-21`) | `CampaignId` parametresi (`ListPlannedVisitsQuery.cs:20`) silinir |
| Handler | `ListPlannedVisitsHandler` (`ListPlannedVisitsHandler.cs:32-113`) | kampanya süzgeci (`ListPlannedVisitsHandler.cs:83-86`) silinir; kapsam, kiracı ve öteki süzgeçler aynen |
| Uç | `PlannedVisitsController.List` (`services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/PlannedVisitsController.cs:32-50`) | `[FromQuery] Guid? campaignId` silinir; `[HasPermission(Perms.Read)]` aynen |
| Sözleşme | `PlannedVisitSupportedFilters.Current` (`PlannedVisitContract.cs:47-54`) | listeden `campaignId` çıkar; sınıf yorumu ölçülen davranışa düzeltilir ("listede olmayan parametre yok sayılır, listeyi daraltmaz" — §4.2) |
| Hata kodu (K-FU10-13) | `PlannedVisitErrorCodes.CampaignNotFound` (`PlannedVisitErrorCodes.cs:27`) | sabit ve `All` içindeki yeri (`PlannedVisitErrorCodes.cs:49`) silinir; `PlannedVisitWriteGuards.ValidateCampaignAsync` (`PlannedVisitWriteGuards.cs:101-116`) ve yalnız onun kullandığı `ICampaignRepository` kurucu bağımlılığı birlikte silinir (gerekçe §3.3) |

### 3.3 Değişmeyen (bilerek)

| Ad | Neden |
|---|---|
| `PlannedVisit.CampaignId`, `PlannedVisitContentRef.StrategyTemplateId`, `PlannedVisitSelectionProvenance.*` (`PlannedVisit.cs:90`, `PlannedVisit.cs:246`, `PlannedVisit.cs:336-338`) | saklama değişmez (K-FU10-1) |
| `PlanningSessionSelection.SegmentId` / `CampaignId`, `PlanningSessionProvenance.*` (`PlanningSession.cs:180-182`, `PlanningSession.cs:264-266`) | saklama değişmez |
| Saklanan `PlannedVisit.Frequency` bloğu (`PlannedVisitFrequencyProvenance`, `PlannedVisit.cs:195-207`) ve onu yazan `PlannedVisitFrequencyProbe` (`PlannedVisitFrequencyProbe.cs:37-49`) | politika kodu, adı, gerekçe ve bütün neden kodları saklanmaya devam eder; süzme yalnız yanıtta (K-FU10-12) |
| Sıklık çözücü (`VisitFrequencyResolveEngine.cs`) | MOD-0165'in kodu; kod ve ad yönetici uçlarında aynen döner |
| İçerik çözücüsünün ve türeticinin iç kodları (`VisitContentSequenceModels.cs:137`, `VisitContentSequenceModels.cs:155`, `VisitProvenanceDeriver.cs:24-25`) ve motorun bunları birleştirmesi (`VisitPlanningEngine.cs:412-414`) | K-FU10-14: çeviri yalnız yanıt sınırında; motor, çözücü ve bunların testleri değişmez. Üç kod hiçbir yere yazılmaz (önizleme kaydetmez) |
| `PlannedVisitProvenance.DeriveAsync` / `Selection` (`PlannedVisitProvenance.cs:13-30`), `VisitPlanningEngine` atom yazımı | türetme değişmez |
| `SubmitVisitReportHandler` erteleme kopyası (`SubmitVisitReportHandler.cs:342`, `SubmitVisitReportHandler.cs:347-350`) | kopya `CampaignId`, `Content`, `Selection`'ı taşımaya devam eder (K-FU10-1) |
| İstek modelleri ve komutlar (`CreatePlannedVisitCommand`, `UpdatePlannedVisitCommand`, `CreatePlanningSessionCommand`, `UpdatePlanningSessionSelectionCommand`) | eski istemci uyumu; değer bugün de yok sayılıyor |

**`planned_visit_campaign_not_found` kodu kaldırılır (K-FU10-13 — sahip kararı, 2026-12-25; tur 2 F-8).** Ölçüm
(b0b6c0e02, bütün depo): kod ve denetim yalnız iki üretim dosyasında geçer (sabit, `All`, çağrısız `ValidateCampaignAsync`);
çağıran, test, Web JS'i, resx ya da (inceleme kaydı dışında) belge yok. İstek değeri WP-VP-2'den beri doğrulanmadığı için kod hiçbir yanıtta oluşamaz,
ama sözleşme yanıtı onu temsilciye yayımlar ve "kampanya" alanının var olduğunu söyler. Bırakmak V16'yı yeniden bağlama
kapısını açık tutar; kaldırmanın maliyeti dört test kurucu çağrısıdır (`PlannedVisitRuntimeTests.cs:214`,
`VwW4FixEExtraProductsTests.cs:354`, `VisitPlanningPhase2Tests.cs:482`, `VisitPlanningPhase2Tests.cs:492`).

### 3.4 Plan önizlemesinin nötr kodları (K-FU10-14)

| Tür | Ad | Değişiklik |
|---|---|---|
| Eşleyici (yeni) | `VisitPlanPreviewRepCodes` (`Features/VisitPlanning/VisitPlanPreviewRepCodes.cs`; saf, durumsuz) | önizlemeyi alır, aşağıdaki üç değeri çevirir, başka hiçbir alana dokunmaz; kodların sırası korunur, tekrar üretmez |
| Handler | `GeneratePlanPreviewHandler` (`PlanningSessionQueryHandlers.cs:46-49`) | başarılı sonuç yanıta konmadan önce eşleyiciden geçer; 400 ve 404 dalları aynen |

| İç değer (değişmez) | Nerede üretilir | Önizlemede çıktığı alan | Dış değer |
|---|---|---|---|
| `no-strategy` | `VisitContentSequenceResolver.cs:87` | `content[].contentStatus` (`VisitPlanningModels.cs:181`), `scheduled[].contentStatus` (`VisitPlanningModels.cs:124`) | `no-content` |
| `strategy_not_found` | `VisitContentSequenceResolver.cs:83` | `content[].reasonCodes` (`VisitPlanningModels.cs:189`) | `content_not_available` |
| `multiple-plays` | `VisitProvenanceDeriver.cs:94`, `VisitPlanningEngine.cs:412-414` | `content[].reasonCodes` | `content_selected_by_rule` |

**Kodların anlamı.** `no-content` ve `content_not_available`: bu ziyaret için hazır içerik yok. `no_products` bugünkü gibi
yanında gelir (`VisitContentSequenceResolver.cs:84`). `content_selected_by_rule`: içerik sunucunun kuralıyla seçildi; birden çok
aday olduğu ya da adayın oyun olduğu yazılmaz. Üç ad da bugünkü CRM sözlüğünde yok (ölçüldü), yani mevcut bir kodun anlamı
değişmez.

**Aynı değerler başka temsilci yanıtında çıkıyor mu — hayır (ölçüm, 5f2784028).** Üç değeri üreten ya da okuyan üretim kodu
yalnız üç dosyadadır: içerik çözücüsü, türetici ve planlama motoru. Yanıtları tek tek:
- **Çalışma alanı takvimi** aynı önizlemeyi içeride kullanır, ama slotun durumunu ve neden kodlarını karta taşımaz
  (`GetWorkspaceCalendarHandler.cs:274-292`).
- **Haftayı onayla ve yeniden planla** önizlemeyi yalnız sayılar için okur; `VisitPlanApplyResult` kod taşımaz
  (`VisitPlanningModels.cs:217-226`).
- **Planlı ziyaret (liste, ayrıntı, oluştur, güncelle):** türeticinin neden kodu saklanan köken bloğuna yazılmaz
  (`PlannedVisitProvenance.cs:22-30`). Ek ürün yolu çözücüden yalnız ürün satırını alır (`PlannedVisitExtraProducts.cs:169-171`).
- **Oturum, yürütme, sunum, rapor, bildirim:** kullanım yok.
- **`POST api/crm/visit-content/preview`:** döner; K-FU10-8 ile kapsam dışı (temsilci anahtarı taşımaz).

Bu durumu AC-24 (takvim yanıtı) ve AC-25 (önizleme türlerinin tek çıkışı) testle tutar.

### 3.5 Temsilcinin plan dönemi okuması (K-FU10-15)

**Sorun.** Temsilci hafta planını bir plan dönemi seçerek açar. Dönem uçlarının hepsi `crm.territory.read` ister; bu anahtar
temsilciye verilmeyecek anahtarlar listesindedir (`ROL-VE-TEST-KULLANICISI.md:56`). Anahtar yoksa temsilci mobilde de Web'de de
yeni hafta planı açamaz.

**Ölçüm (5f2784028, kaynak taraması).** Temsilcinin ekranlarından ulaşılan ve `crm.territory.read` isteyen uçların tam listesi:

| # | Uç (kapı satırı) | Nereden çağrılır | Anahtar kalkınca | Bu pakette |
|---|---|---|---|---|
| 1 | `GET api/crm/cycle-periods` (`CyclePeriodsController.cs:34-35`) | Web Ziyaret Planlama: liste, ayrıntı, yeni plan çekmecesi, düzenleme formu (`frontend/Diten.Web/Controllers/CRM/VisitPlanningController.cs:195-197`) | dönem adları boş, yeni plan açılamaz | DL-3: Web yeni uca geçer |
| 2 | `GET api/crm/cycle-periods/scope-options` (`CyclePeriodsController.cs:73-74`) | Web Ziyaret Planlama ülke listesi (`frontend/Diten.Web/Controllers/CRM/VisitPlanningController.cs:308-310`) | ülke listesi boş; düzenleme formunda dönem seçilemez | DL-3: çağrı kalkar |
| 3 | `GET api/crm/cycle-periods/selector` (`CyclePeriodsController.cs:53-54`) | mobil: yeni hafta planı ve performansın dönem seçimi (mobil ekibin bildirimi; mobil kod bu depoda değil) | ikisi de çalışmaz | DL-3: mobil yeni uca geçer |
| 4 | `GET api/crm/knowledge/content-engagement-journeys` (`ContentEngagementJourneysController.cs:33`) | Web Planlı Ziyaret formu (`PlannedVisits/form.js:114`) | yolculuk seçimi boş kalır; **düzenlenen ziyaretin saklı yolculuğu kayıtta silinir** (aşağıda) | açılmaz; takip §20 |
| 5 | `GET api/crm/knowledge/content-engagement-journeys/{id}/stages` (`ContentEngagementJourneysController.cs:112`) | Web Planlı Ziyaret formu (`PlannedVisits/form.js:133`), eski Ziyaret Yürütme ekranı (`visit-execution.js:283`) | aşama listesi boş; yürütme ekranı planın aşamasıyla devam eder | açılmaz; takip §20 |
| 6 | `GET api/crm/consents` (`ConsentsController.cs:48-49`) ve `GET api/crm/preferences` (`PreferencesController.cs:34-35`) | Müşteri ve Kişi ayrıntısındaki onay / tercih kartı (`Views/CRM/Accounts/Details.cshtml:231`, `Views/CRM/Contacts/Details.cshtml:294`; `consent-preference-embed.js:58`, `:70`) | kart "yetkiniz yok" uyarısı gösterir; sayfanın kalanı çalışır, veri kaybı yok | açılmaz; kart, okuma yetkisi olmayan kullanıcıda çizilmez (K-FU10-20, sahip kararı 2026-12-28; ayrı iş, §20) |
| 7 | `GET api/crm/cycle-capacities` (`CycleCapacitiesController.cs:36`, `:56`) | Web Ziyaret Planlama ayrıntısının yalnız `visitModel` yokken çalışan yedek yolu (`targets.js:119`, `:125`) | yedek yol boş döner; olağan yol etkilenmez | açılmaz |

`GET api/crm/resources/me` etkilenmez: `[HasPermission]` taşımaz, yalnız `[Authorize]` ister (`ResourcesController.cs:14`,
`ResourcesController.cs:23`). Ziyaret Çalışma Alanı, Ziyaret Raporu, sunum, eczane raporu ve bildirim ekranlarında bu anahtarı
isteyen çağrı yok. `crm.territory.read` CRM'de elliden çok eylemi korur; kalanları yönetici ekranlarınındır.

**Saklı yolculuğun silinmesi (4. satır).** Form, yolculuk listesini yeniden kurarken yalnız yanıtta gelenleri yazar
(`PlannedVisits/form.js:118-119`); 403'te saklı değer listede kalmaz ve form boş gönderir. Sunucu boş yolculukta içerik
bağını boş yazar (`PlannedVisitJourneyProbe.cs:44-55`, `UpdatePlannedVisitHandler.cs:185`). Bu, FU10'dan bağımsız mevcut bir
davranıştır; anahtar kaldırılmadan önce ele alınmalıdır (§18, §20).

**Planlama oturumunun kabul ettiği dönemler.** Oturum oluşturma dönemin yalnız boş kimlik olmadığını, çağıranı ve aynı dönem
için açık plan olup olmadığını denetler (`PlanningSessionCommandHandlers.cs:43-80`). Dönemin durumuna, tarihine, ülkesine,
şirketine ya da iş birimine **bakmaz**. Motor dönemi yalnız kiracı ve kimlikle okur (`VisitPlanningEngine.cs:300`).
WP-VW-W4-FIX-k bunu değiştirir: `closed` ya da bitiş günü geçmiş dönem 409, olmayan dönem 404 alır; `draft`, `active` ve ileride
başlayan dönem kabul edilir. DL-3 o işi beklemez; sıra hangisi olursa olsun aşağıdaki liste ve AC-27 aynen geçerlidir.

**Uç.**

| Konu | Karar |
|---|---|
| Yol ve kapı | `GET api/crm/visit-plan/cycle-periods`, `[HasPermission("crm.visit-plan.read")]` (mevcut anahtar); parametre yok |
| Yanıt | `Response<VisitPlanCyclePeriodListDto>` = {`items`, `totalCount`}; satır `VisitPlanCyclePeriodDto` = {`cyclePeriodId`, `cycleCode`, `cycleName`, `startDate`, `endDate`, `cycleStatus`} |
| Alan adları | `selector` ucuyla aynı ad ve tür (`CyclePeriodModels.cs:77-90`): kimlik, kod, ad, başlangıç, bitiş, durum. Mobil yalnız yolu değiştirir |
| Dönen dönemler | kiracının silinmemiş bütün dönemleri: `draft`, `active`, `closed`; geçmiş ve gelecek; her kapsam. Oturumun kabul ettiği hiçbir dönem dışarıda kalmaz; kapanmış ve geçmiş dönemler plan listesi ve performans için gerekir, onlarla yeni plan açılmaz (FIX-k) |
| Sıra | `selector` ile aynı: yıl azalan, yıl içi sıra artan (`CyclePeriodRepository.cs`, `Ordered`) |
| Okuma | `ICyclePeriodRepository.ListAsync(tenantId)`, tek okuma. Kiracı bağlamı yoksa 400 ve depo okunmaz |
| Dosya | `Features/VisitPlanning/CyclePeriods/GetVisitPlanCyclePeriodsQuery.cs` (sorgu, DTO'lar ve handler tek dosyada; emsal `GetVisitPlanProductContentQuery.cs`); eylem `VisitPlanningController.CyclePeriods` |

**Kapsam sızıntısı.** Oturum kapsamı denetlemediği için temsilci başka ülkenin, şirketin ya da iş biriminin dönemini de listede
görür; bu `selector`'da bugün de böyledir. Yeni uç kapsamı **söyleyen** alanları taşımaz: `scopeType`, `scopeRef`,
`countryScope`, `legalEntityId`, `businessUnitId`. Liste ucunun `campaignCount`, `plannedVisitCount`, `hasCapacity` ve
`description` alanları da yoktur. Kalan iz: dönemin kodu ya da adı ülke veya iş birimi kısaltması içerebilir. Temsilcinin yalnız
kendi ülkesinin dönemlerini görmesi ayrı iştir; şimdilik bütün ülkelerin dönemleri gelir (K-FU10-18 — sahip kararı, 2026-12-26).

**Performans.** Uç, mobilin performanstaki dönem seçimini de besler: geçmiş ve kapalı dönemler döner. `year` ve
`sequenceInYear` dönmez; mobil bunları kullanıyorsa bildirir (Mobil notu 8).

**Web'de ülke alanı.** Web ülke listesini gerçekten `scope-options`'tan ve dönemlerin kapsam alanlarından kurar. Altı alanla
çekmecede ülke hep "—" görünür, düzenleme formunda ise dönem listesi açılmaz (`VisitPlanning/form.js:94-106`). Bu yüzden DL-3
ülke alanını iki görünümden kaldırır (§11). Ziyaret Planlama'yı kullanan yönetici de dönemleri ülke süzgeci olmadan görür (K-FU10-19 — sahip kararı, 2026-12-26).

## 4. Entity Fields

Saklanan alan değişikliği YOK; göç YOK; indeks YOK. Aşağıdakiler yanıt alanlarıdır.

### 4.1 Kaldırılan yanıt alanları — kapalı tablo

Bu tablo kapalıdır: FU10 mevcut uçlarda bunların dışında hiçbir yanıt alanını eklemez, değiştirmez, kaldırmaz. R-1…R-14 yanıttan kalkar;
R-15…R-17'de alan kalır, değeri nötr koda çevrilir (§3.4).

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
| R-10 | `GET api/crm/planned-visits/{id}` | `frequency.selectedPolicyCode` | `Frequency.SelectedPolicyCode` | P1, P2 |
| R-11 | aynı | `frequency.selectedPolicyName` | `Frequency.SelectedPolicyName` | P1, P2 |
| R-12 | aynı | `frequency.selectionReason` | `Frequency.SelectionReason` | P1, P2 |
| R-13 | aynı | `frequency.reasonCodes[]` içindeki `campaign_context_missing` ve `segment_context_missing` değerleri | `Frequency.ReasonCodes` | P3, P4 |
| R-14 | `GET api/crm/planned-visits/contract` | `errorCodes[]` içindeki `planned_visit_campaign_not_found` değeri (K-FU10-13) | — (sabit) | — |
| R-15 | `POST api/crm/visit-plan/preview` | `content[].contentStatus` ve `scheduled[].contentStatus` içindeki `no-strategy` → `no-content` (K-FU10-14) | — (saklanmaz) | D1 |
| R-16 | aynı | `content[].reasonCodes[]` içindeki `strategy_not_found` → `content_not_available` | — (saklanmaz) | D1 |
| R-17 | aynı | `content[].reasonCodes[]` içindeki `multiple-plays` → `content_selected_by_rule` | — (saklanmaz) | D2 |

**Test tohumları.** G1…G10 birbirinden farklı, rastgele `Guid`'lerdir; planlı ziyarete G1…G5, oturuma G6…G10 yazılır
(G8 `Provenance.SegmentId`, G9 `Provenance.CampaignId`, G10 `Provenance.StrategyTemplateId` — bugün de dönmeyen alanlar;
gelecekte dönmeye başlamasını yakalamak için tohumlanır). Ham yanıt metninde aranan biçimler: `Guid.ToString("D")` ve
`ToString("N")`, büyük / küçük harf duyarsız. Aranan anahtarlar: `campaignId`, `segmentId`, `strategyTemplateId`, büyük /
küçük harf duyarsız alt dize.

**Sıklık politikası tohumları (R-10…R-13).** Aynı kiracıda dört etkin politika, her birinin kodu ve adı farklı rastgele
metin: P1 `campaign-target` hedefli (hedef = planın kampanyası, önceliği P2'den küçük), P2 `segment` hedefli (hedef = planın segmenti), P3 ziyaretin
hedefine bağlı ama başka bir `CampaignId` ister (elenir → `campaign_context_missing`), P4 ziyaretin hedefine bağlı ama başka
bir `SegmentId` ister (elenir → `segment_context_missing`). İki plan: A (P1 seçilir) ve B (kampanyasız; P2 seçilir). Bloğu
elle değil üretim `PlannedVisitFrequencyProbe.ResolveAsync` yazar; test önce saklanan blokta kodun, adın ve iki neden kodunun
gerçekten bulunduğunu doğrular (boş geçemez).

**Önizleme tohumları (R-15…R-17).** Tek oturumda üç doktor: D1 (hiçbir etkin oyuna bağlı değil, ürün seçimi yok), D2 (iki
etkin segmentinin her birine bağlı ayrı bir etkin oyun), D3 (tek oyun, yayımlı içerik yolculuğu; içerik çözülür). Bağlar elle
yazılmış koddan değil, saklanan segment üyeliği ve strateji şablonu kayıtlarından gelir; test önce motorun kendi sonucunda üç
iç kodun gerçekten bulunduğunu doğrular (boş geçemez).

**Kalan alanlar (K-FU10-5, K-FU10-12 sabitleme).** `frequency` = {`frequencyStatus`, `selectedFrequencyPolicyId`,
`frequencyType`, `requiredVisitCount`, `periodType`, `reasonCodes`, `resolvedAt`}; `selection` = {`selectionMode`, `decidedAt`, `decidedBy`}; `content` =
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
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/PlannedVisit/PlannedVisitModels.cs` (beş DTO'dan dokuz alan, §3.1) + aynı klasörde `PlannedVisitMapper.cs`.
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/PlannedVisit/Queries/ListPlannedVisitsQuery.cs` + `Handlers/QueryHandlers/ListPlannedVisitsHandler.cs` (süzgeç silinir).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/PlannedVisit/Contract/PlannedVisitContract.cs` (yalnız `PlannedVisitSupportedFilters`); K-FU10-13: aynı klasörde `PlannedVisitErrorCodes.cs` ve `Handlers/CommandHandlers/PlannedVisitWriteGuards.cs` (yalnız çağrısız kampanya denetimi).
- `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/PlannedVisitsController.cs` (yalnız `List` ucunun `campaignId` parametresi).
- `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitPlanning/VisitPlanningModels.cs` (yalnız `PlanningSessionDto`) + aynı klasörde `PlanningSessionMapper.cs`.
- K-FU10-14: aynı klasörde yeni `VisitPlanPreviewRepCodes.cs` + `Handlers/QueryHandlers/PlanningSessionQueryHandlers.cs` (yalnız `GeneratePlanPreviewHandler`).

**DL-1 testleri** (`services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/`)
- Yeni `PlannedVisit/RepVisitProvenanceGateTests.cs` (mimari kapı, AC-9 yansıma, AC-11, AC-14 yansıma, AC-22, AC-23 yansıma, AC-25).
- Yeni `PlannedVisit/RepVisitProvenanceApiTests.cs` + fabrikası (gerçek CRM host, `DisposableCrmMongod`; AC-1…AC-7, AC-9, AC-10, AC-13, AC-14, AC-20, AC-23, AC-24).
- Yeni `PlannedVisit/RepVisitProvenanceHandlerTests.cs` (AC-8, AC-15).
- Mevcut `VisitPlanning/VisitPlanningTests.cs` — yalnız `The_mobile_planned_visit_contract_only_gains_trailing_fields` yeni şekle (AC-12); K-FU10-13: üç test dosyasında `PlannedVisitWriteGuards` kurucu çağrısı (§3.3).
- FU09 birleştikten sonra: FU09'un `PlannedVisitFu09ListWorkStatusTests.Row_json_properties_are_today_plus_two` beklenen kümesinden `campaignId` çıkar (AC-19).

**DL-2 — Web yankısı ve sıklık kartı (CRM'den önce ya da onunla birlikte dağıtılır, §18)**
- `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitPlanning/details.js` (`saveTargets` gövdesinden üç anahtar, §11).
- `frontend/Diten.Web/Models/CRM/PlannedVisitViewModels.cs` (yalnız `PlannedVisitDetailApiModel.CampaignId` ve `PlannedVisitFrequencyApiModel.SelectedPolicyName`).
- `frontend/Diten.Web/Views/CRM/PlannedVisits/Details.cshtml` (yalnız sıklık kartının koşulu ve politika adı satırı, §11).
- Yeni `frontend/Diten.Web.Tests/Controllers/RepVisitProvenanceWebTests.cs` (AC-16, AC-21).

**DL-3 — temsilcinin plan dönemi okuması (K-FU10-15; ayrı dal, öteki dilimleri bekletmez, §18)**
- CRM: yeni `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitPlanning/CyclePeriods/GetVisitPlanCyclePeriodsQuery.cs` + `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/VisitPlanningController.cs` (yalnız yeni eylem).
- Web (`frontend/Diten.Web/`): `Controllers/CRM/VisitPlanningController.cs` (iki vekil ucu), `wwwroot/assets/js/CRM/VisitPlanning/new-plan.js` ve `form.js`, `Views/CRM/VisitPlanning/_NewPlanDrawer.cshtml` ve `_Form.cshtml` (§11).
- Testler: CRM `VisitPlanning/VisitPlanCyclePeriodsTests.cs` + `VisitPlanCyclePeriodsApiTests.cs` (yeni); Web `Controllers/RepCyclePeriodsWebTests.cs` (yeni), `VisitPlanningTargetsV3WebTests.cs` ve `VisitPlanningWeeksTabWebTests.cs` (yalnız ülke beklentileri). **Yalnız WP-VW-W4-FIX-k önce birleşirse** ayrıca `Controllers/VwW4FixKNewPlanWebTests.cs` ve `Js/new-plan-smoke.js` (yalnız ülke alanı ve önseçim beklentileri; tur 5 F-25).

**Belge:** bu paket başka paket dosyası değiştirmez; FU01, FU04 ve FU05 aynen kalır (K-FU10-21).

**Dokunulmayan (bilerek, AC-7 / AC-8 / AC-17 / AC-18 / AC-20 / AC-24 ölçer)**
- Entity'ler, `Provenance/**`, `Features/CyclePeriod/**`, `SubmitVisitReportHandler.cs`, istek modelleri ve komutlar, `tests/architecture/audit-ledger/Diten.CrmService.md`.
- DL-2 ve DL-3'te adı geçen üç görünüm dışındaki görünümler, `*.resx`, `gateway/**`, `services/Diten.AuthService/**`, MOD-0165 / MOD-0167 kodu.

**Birleşme sırası (K-FU10-7):** FU08 → MOD-0162-FU06 → MOD-0155-FU09 → FU10. FU10 dalı FU09'lu main'i alır; DL-3'ün sırası ve ayrıntı §18.

## 6. Protected Paths

- `.antigravity/**` (kullanıcı onayı).
- `gateway/Diten.ApiGateway/**/ocelot.json` (yalnız integration-agent; bu FU rota gerektirmez, §15).
- `services/Diten.CrmService/src/Diten.CrmService.Domain/**` — entity alanları ve sınıf eşlemeleri dokunulmaz (AC-7).
- `services/Diten.CrmService/src/**/Features/PlannedVisit/Provenance/**`, `**/VisitPlanning/VisitPlanningEngine.cs`,
  `**/VisitReport/**` — türetme, sıklık bloğunun yazımı, motorun iç kodları ve erteleme kopyası (AC-7, AC-8, AC-20, AC-24).
- `**/Features/CyclePeriod/**`, `**/Controllers/CRM/CyclePeriodsController.cs`, `**/CyclePeriodRepository.cs` (DL-3 yalnız okur).
- `**/Features/Campaign/**`, `**/Features/Segment*/**`, `**/Features/StrategyTemplate/**`, `**/Features/VisitContentSequence/**`.
- `**/Features/Knowledge/**`, `**/Controllers/CRM/KnowledgeContentsController.cs` (K-FU10-9, MOD-0162 takip paketi) ve
  `**/Features/VisitFrequencyPolicy/**`, `**/Controllers/CRM/VisitFrequencyPoliciesController.cs` (F-3, MOD-0165-FU-RBAC).
- `services/Diten.AuthService/**` (rol / tohum — K-FU10-6 bu paket dışı).
- `frontend/Diten.Web/Views/**` ve her `*.resx` (AC-17) — istisna yalnız `Views/CRM/PlannedVisits/Details.cshtml` sıklık kartı
  (§11, §19) ve DL-3'ün iki plan açma görünümü (§11); §5 DL-2 ve DL-3'teki dosyalar dışında `frontend/Diten.Web/**`.
- `_Layout.cshtml`, Archive.

## 7. Dependencies

| Bağımlılık | Ne için | Durum |
|---|---|---|
| Sunucuda türetilen köken (`PlannedVisitProvenance.cs:13-30`; oturumda istek değeri yok sayılır, `PlanningSessionCommandHandlers.cs:106-109`) | gizlenen alanın istemci girdisi olmaması | var (main, WP-VP-2) |
| Gerçek host test düzeni (`AccountLookupApiTests.cs`, `DisposableCrmMongod.cs`) | ham yanıt metni araması | var (main) |
| DL-2'nin dağıtımı | Web sıklık kartı ziyaret sayısını bugün yalnız politika adı doluyken çizer (`PlannedVisits/Details.cshtml:207-211`); ad yanıttan çıkınca sayı ve dönem kaybolur | DL-2, CRM'den önce ya da onunla birlikte dağıtılır (paket yorumu — K-FU10-12'nin teknik sonucu, §18, §19) |
| MOD-0155-FU11 (`ready-for-dev`, dal `docs/crm/mod0155-fu11-pack-01`) | ortak dosyalar (DL-1, DL-2; DL-3'le ortak dosya yok) | sıra bağı yok; ikinci birleşen metin çakışmasını çözer (§18) |
| MOD-0155-FU09 birleşmesi | aynı liste DTO'su ve aynı şekil testleri | DL-1 ve DL-2 için birleşme öncülü (K-FU10-7, §18); DL-3'ün FU09'la ortak dosyası yok |
| Plan dönemi kaydı (MOD-0165, `ICyclePeriodRepository`) | DL-3 okuması | var (main); arayüz değişmez |
| `crm.territory.read`'in temsilci rolünden kaldırılması (rol yönetimi; kod değil) | kapının başka uçtan dolaşılamaması | DL-3, yeni mobil sürüm, saklı yolculuk düzeltmesi (WP-VW-W4-FIX-j) ve onay / tercih kartının gizlenmesinden (K-FU10-20) SONRA (§18) |
| CRM merkezi denetim iletici | AUD-001 | var — `tests/architecture/audit-ledger/Diten.CrmService.md:18`; FU10 yazma komutuna dokunmaz (§21) |
| Mobil teyit (Cihan) | Android / iOS DTO'larının kalkan alanları (üç kimlik, sıklık bloğunun üç alanı) nullable ve varsayılanlı okuması; cevap "hata verir" ise asgari / zorunlu mobil sürümün FU10 CRM dağıtımından önce yayımlanması (§13) | teyit bekleniyor — "Mobil notu" 5. ve 6. madde (K-FU10-4) |

## 8. Runtime Constraints

- **Port ve çağrı yolu.** CRM Service 5061 (`AGENTS.md` §3); mobil ve Web Gateway (5000) üzerinden gelir. DL-3 tek okuma ucu ekler (§3.5, §15).
- **Kiracı.** Dokunulan beş okuma ucu (liste, ayrıntı, oturum ayrıntısı, sözleşme, plan önizlemesi) kiracı kapsamlı kalır;
  başka kiracının planı / oturumu 404 ya da listede yok (`GetPlannedVisitByIdHandler.cs:52-56`,
  `PlanningSessionQueryHandlers.cs:200-204`, `PlanningSessionQueryHandlers.cs:35-39`).
  AC-13 her uçta ayrı ölçer. DL-3'ün ucu da yalnız çağıranın kiracısını okur (AC-28).
- **Fail-closed aynen.** Kiracı bağlamı yoksa 400 ve depo okunmaz; başka temsilcinin kaydı read-all yoksa 404 (yok gibi);
  izin yoksa 403. FU10 bu dalların hiçbirine dokunmaz (AC-14, AC-15).
- **Soft delete, sürüm, eşzamanlılık.** Değişmez; FU10 yazma yolu açmaz.
- **Performans.** Alan silmek yanıtı küçültür; önizlemenin kod çevirisi bellektedir. Mevcut uçların sorgu sayısı değişmez; DL-3'ün ucu tek
  depo okuması yapar.

## 9. Layout & Shell Contract

- `shell: tenant` — etkilenen Web sayfaları mevcut kiracı kabuğundadır; düzen ataması DEĞİŞMEZ:
  `Views/CRM/VisitPlanning/Details.cshtml` `Layout = "_LayoutTenantShell"`, `Views/CRM/PlannedVisits/Details.cshtml` ve
  `Edit.cshtml` `Layout = "_LayoutTenantShell"`. AC-16 bu atamanın durduğunu, AC-17 görünüm farkının
  yalnız `Views/CRM/PlannedVisits/Details.cshtml` olduğunu ölçer (sıklık kartı, §11). DL-3 iki parçalı görünümü
  (`Views/CRM/VisitPlanning/_NewPlanDrawer.cshtml`, `_Form.cshtml`) değiştirir; onları içeren sayfaların düzeni aynı kalır.
- Yetkisiz kullanıcıya iskelet / yönlendirme kuralı (UAS-001) etkilenmez: yetki kapısı ve sayfa iskeleti değişmez.

## 10. Backend File Convention

Golden Reference düzeni mevcut klasörlerde korunur (`Queries/`, `Handlers/QueryHandlers/`, `Contract/`, tek dosyada
DTO'lar — `PlannedVisitModels.cs`, `VisitPlanningModels.cs`). DL-1'in tek yeni üretim sınıfı `VisitPlanPreviewRepCodes`'tur (statik, saf; §3.4). DL-3'ün
sorgusu, DTO'ları ve handler'ı tek dosyadadır; emsal aynı özelliğin `ProductContent/GetVisitPlanProductContentQuery.cs` dosyası (§3.5);
yeni ad soneki yok; `Response<T>` zarfı aynen. Positional record'dan parametre silindiği için derleyici her kurucu çağrısını yakalar (eşleyiciler, testler).

## 11. Frontend File Contract

resx DEĞİŞMEZ.

**DL-2 — üç Web dosyası; tek görünüm değişikliği sıklık kartıdır:**

| Dosya | Bugün | FU10 sonrası | Neden |
|---|---|---|---|
| `VisitPlanning/details.js` `saveTargets` | PUT gövdesi `segmentId`, `campaignId`, `strategyTemplateId`'yi oturum yanıtından geri gönderir (`frontend/Diten.Web/wwwroot/assets/js/CRM/VisitPlanning/details.js:1624-1625`) | üç anahtar gövdede yok | FU10 sonrası yanıt bu alanları taşımaz; yankı her zaman `null` gönderirdi. Sunucu zaten yok sayar (`PlanningSessionCommandHandlers.cs:332-356`), yani zararsızdır; ama kapıya aykırı ölü kod bırakmak, alan yanlışlıkla geri gelirse onu "kullanılıyor" gösterir |
| `PlannedVisitDetailApiModel.CampaignId` (`PlannedVisitViewModels.cs:124`) | modelde var, hiçbir görünüm / denetleyici okumaz | silinir | sözleşmede olmayan alanın Web modelinde durmaması; serileştirici eksik anahtarı sorunsuz atlar |
| `PlannedVisitFrequencyApiModel.SelectedPolicyName` (`PlannedVisitViewModels.cs:163`) | `Views/CRM/PlannedVisits/Details.cshtml:207-209` okur | silinir | R-11 (K-FU10-12) |
| `Views/CRM/PlannedVisits/Details.cshtml:207-211` (sıklık kartı) | `@if (!string.IsNullOrWhiteSpace(frequency.SelectedPolicyName))` içinde önce politika adı, sonra ziyaret sayısı × dönem çizilir | koşul `@if (frequency.RequiredVisitCount is not null)` olur, politika adı satırı silinir; ziyaret sayısı × dönem satırı ve durum rozeti aynen | ad yanıttan çıkar (K-FU10-12); koşulun ziyaret sayısına bağlanması paket yorumudur (§19): sayı ve dönem temsilciye kalan bilgidir ve bugünkü koşul onları da gizlerdi |

Ölçülen etkiler: çözücü politika bulamazsa ziyaret sayısı da `null` döner (`VisitFrequencyResolveEngine.cs:71-75`), yani
yeni koşul "politika yok" durumunda bugünkü gibi hiçbir şey çizmez; Planlı Ziyaretler formu kampanya göndermez ve göstermez (mevcut testler
`VisitPlanningPhase2WebTests.cs:141`, `VisitPlanningPhase2WebTests.cs:160`); Planlı Ziyaret ayrıntısının seçim kökeni paneli
yalnız `SelectionMode` / `DecidedBy` okur; Ziyaret Planlama formu (`form.js`) bu anahtarları göndermez (aynı test dosyası);
Web vekil uçları sorgu dizesini geçirir (§4.2). Yeni kullanıcı metni yok (AC-17).

**DL-3 — Ziyaret Planlama'nın dönem seçimi (beş Web dosyası, K-FU10-15):**

| Dosya | Bugün | DL-3 sonrası |
|---|---|---|
| `Controllers/CRM/VisitPlanningController.cs` | `api/cycle-periods` → `/api/crm/cycle-periods` (`:195-197`); `api/scope-options` → `/api/crm/cycle-periods/scope-options` (`:308-310`) | `api/cycle-periods` → `/api/crm/visit-plan/cycle-periods`; `api/scope-options` vekili silinir (tek kullananı bu iki JS dosyasıdır) |
| `VisitPlanning/new-plan.js` | ülke dönemlerin kapsam alanından kurulur (`:61-99`, `:138-151`); bugünü kapsayan ilk dönem seçili gelir (`:56`) | ülke kodu kalkar; açık dönemlerin hepsi listelenir (`closed` süzgeci ve iki hata metni FIX-k'dedir; ikinci birleşen korur); kendiliğinden seçim yalnız bugünü **tek** dönem kapsıyorsa yapılır; birden çok dönem kapsıyorsa ya da hiçbiri kapsamıyorsa (yalnız gelecek dönemler) listenin başına boş seçenek konur, o seçili gelir ve temsilci seçer (kaydet düğmesi dönem seçilene kadar kapalıdır, `showExists`). `vp-np-period-hint` ("Aktif dönem seçildi") yalnız kendiliğinden seçim yapıldığında görünür; resx değişmez |
| `VisitPlanning/form.js` | dönem listesi ülke seçilmeden açılmaz (`:69-106`); düzenlemede ülke dönemin kapsamından bulunur (`:157`) | ülke kodu kalkar; dönem listesi doğrudan dolar, düzenlemede planın dönemi seçili gelir |
| `Views/CRM/VisitPlanning/_NewPlanDrawer.cshtml` | ülke alanı (`:25-35`) | alan silinir |
| `Views/CRM/VisitPlanning/_Form.cshtml` | zorunlu ülke seçimi ve "önce ülke seçin" ipucu (`:43-51`) | ikisi silinir; dönem seçimi baştan etkindir |

İki dosyada dönem seçeneği "ad (kod)" diye yazılır: farklı ülkelerin aynı adlı dönemleri birbirine karışmaz. `index.js` ve
`details.js` yalnız kimlik, ad ve tarih okur; DL-3'te değişmez. Kalan resx satırları (`Country`, `CountrySelfHint`,
`SelectCountryFirst`) silinmez: mevcut dil testi `CountrySelfHint`'i yedi dilde arar (`VisitPlanningTargetsV3WebTests.cs:244`).

**Önizleme kodları (K-FU10-14) Web'i değiştirmez.** `frontend/**` altında üç değerin hiçbiri geçmez; Ziyaret Planlama JS'i
önizlemenin `contentStatus` ve `reasonCodes` alanlarını okumaz, resx'te karşılık metni yoktur (ölçüldü). Web, ürünlerin
`source` değerini okur (`targets.js:34`, `targets.js:101`); o alan değişmez. Bu yüzden DL-1 ile DL-2 arasında önizleme için
sıra koşulu doğmaz.

## 12. Validation Rules

| Girdi | Kural | Hata |
|---|---|---|
| `GET api/crm/planned-visits?campaignId=…` | parametre yok sayılır | — (200; satırlar parametresiz istekle aynı) |
| Öteki liste parametreleri | bugünkü kurallar aynen | aynen |
| `POST` / `PUT api/crm/planned-visits` gövdesinde `campaignId` / `strategyTemplateId` / `segmentId` | yok sayılır (bugün de) | — |
| `POST` / `PUT api/crm/visit-plan/sessions` gövdesinde aynı üç anahtar | yok sayılır (bugün de) | — |
| `GET api/crm/visit-plan/cycle-periods` | parametresi yok; sorgu dizesi yok sayılır | — (200) |

FU10 yeni doğrulama kuralı ve yeni hata kodu eklemez (§3.4'teki nötr kodlar hata değil, 200 yanıtındaki durum bilgisidir); oluşamayan `planned_visit_campaign_not_found` kodunu kaldırır (§3.3,
K-FU10-13).

## 13. Failure Path to Verify

| Senaryo | Beklenen |
|---|---|
| Temsilci, kampanya kimliğini deneyerek liste çağırır (`?campaignId=G1` ve `?campaignId=<rastgele>`) | iki yanıt ve parametresiz yanıt aynı satırları döner (kâhin yok) |
| Ziyarete kampanya ya da segment hedefli politika seçilir; başka kampanya / segment isteyen politikalar elenir | yanıtta politika kodu, adı, gerekçe ve iki neden kodu yok; durum, sayı, dönem ve öteki neden kodları var; saklanan blok tam (AC-20) |
| Temsilci hafta planını önizler; bir doktorun oyunu yok, bir doktorun iki oyunu var | 200; "hazır içerik yok" bilgisi nötr kodla gelir, oyun / strateji adı taşıyan üç değer yanıtta yok; süre, gün ve ürünler aynen (AC-24) |
| Motora ya da çözücüye sonradan `strategy_…` / `…-play` adlı yeni bir kod eklenir | değer kapısı kırmızı (AC-25); kod ya nötr adla yazılır ya eşleyiciye eklenir |
| CRM, DL-2'den önce dağıtılır | Web ayrıntısında ziyaret sayısı ve dönem kaybolur (hata yok, bilgi kaybı) — bu yüzden DL-2 önce ya da birlikte (§18) |
| Temsilci `crm.territory.read` olmadan yeni hafta planı açar | dönemleri yeni uçtan okur, açık bir dönemle plan 201 ile açılır (AC-27) |
| Kiracıda hiç dönem yok | 200, `items` boş, `totalCount` 0; Web bugünkü "dönem yok" ipucunu gösterir |
| Yeni Web, DL-3'ün CRM ucundan önce dağıtılır | dönem listesi 404 alır, plan açılamaz — CRM önce ya da birlikte (§18) |
| Anahtar, yeni mobil sürüm telefonlara ulaşmadan kaldırılır | eski sürüm `selector`'dan 403 alır, temsilci plan açamaz — sıra §18 |
| Eski mobil sürüm yanıtı `campaignId` alanı zorunluymuş gibi ayrıştırır | istemci hatası — mobil not ve Cihan teyidi (K-FU10-4); sunucu tarafında davranış yok |
| Cihan "hata verir" der; eski sürüm cihazlarda kurulu kalır | **Asgari / zorunlu mobil sürüm, FU10'un CRM dağıtımından ÖNCE yayımlanır** ve mobil tarafta zorlanır (zorunlu güncelleme); FU10 o sürüm yayımlanmadan canlıya alınmaz (§18 birleşme notu). Gerekçe: CRM'de istemci sürümü kapısı yok — `appVersion` yalnız ziyaret başlatmada cihaz kanıtı olarak saklanır (`VisitExecutionController.cs:63`, `DeviceEvidenceRules.cs:26-43`), hiçbir uç sürüme göre farklı yanıt vermez ya da isteği reddetmez; eski kurulumu sunucu ayıramaz. **Değerlendirilen ve seçilmeyen seçenek:** geçiş döneminde anahtarı `null` değerle tutmak. Seçilmedi, çünkü K-FU10-4 anahtarın tamamen çıkmasını karara bağladı ("anahtar da değer de geçmez", AC-1…AC-6); `null` anahtar alanın varlığını yine bildirir; sürüme göre iki yanıt şekli ise CRM'de olmayan bir istemci sürümü kapısı ister (yeni kapsam). Cevap "hata vermez" ise sıralama koşulu yok |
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
| `GET api/crm/planned-visits` | `[HasPermission("crm.planned-visit.read")]`; read-all yoksa yalnız kendi planları | `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/PlannedVisitsController.cs:32-33`; `ListPlannedVisitsHandler.cs:41-43` |
| `GET api/crm/planned-visits/{id}` | `[HasPermission("crm.planned-visit.read")]`; başkasının planı 404 | `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/PlannedVisitsController.cs:52-53`; `GetPlannedVisitByIdHandler.cs:52-56` |
| `GET api/crm/planned-visits/contract` | `[HasPermission("crm.planned-visit.read")]` | `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/PlannedVisitsController.cs:27-28` |
| `GET api/crm/visit-plan/sessions/{id}` | `[HasPermission("crm.visit-plan.read")]`; başkasının oturumu 404 | `VisitPlanningController.cs:157-158`; `PlanningSessionQueryHandlers.cs:200-204` |
| `POST api/crm/visit-plan/preview` (kaydetmez) | `[HasPermission("crm.visit-plan.generate")]`; başkasının oturumu 404 | `VisitPlanningController.cs:35-36`; `PlanningSessionQueryHandlers.cs:35-39` |

DL-3'ün yeni ucu (AC-29):

| Uç | Kapı | Not |
|---|---|---|
| `GET api/crm/visit-plan/cycle-periods` | `[HasPermission("crm.visit-plan.read")]` | mevcut anahtar; `crm.territory.read` yedeği yok. Mevcut dönem uçları `crm.territory.read` istemeye devam eder (`CyclePeriodsController.cs:35`, `:54`, `:74`) |

Aktör türü: kullanıcı (HTTP); FU10 arka plan işi eklemez. Denetleyicilerde `[Authorize]` aynen.

## 15. Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz**. DL-1 ve DL-2'de yeni uç yok; yalnız yanıt alanı ve bir sorgu parametresi kalkar, önizlemenin
üç kodu çevrilir. DL-3'ün ucu mevcut `/api/crm/visit-plan/{everything}` rotasından geçer (`ocelot.json:3423-3431`, `GET` açık). Mevcut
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
- [ ] AC-11 (zorunlu) — Mimari kapı: `RepVisitProvenanceGateTests` paket dosyasından okuduğu §17.3 kapalı kök listesinden (40 tür — planlı ziyaret, plan oturumu ve oturum listesi, temsilci takvimi / workspace, yürütme, sunum, rapor ve bildirim yanıtları) başlayıp özellik türlerini (liste, dizi, sözlük ve `Nullable<T>` argümanları dahil, `Diten.CrmService` ad alanında) özyineli gezer. Gezilen her türün her açık örnek özelliği için kırmızı: (a) özellik adının ya da `JsonPropertyName` değerinin PascalCase / camelCase sözcükleri arasında `Campaign(s)`, `Segment(s)`, `Play(s)` ya da `Strategy` / `Strategies` geçer (id ile bitmese de; `Strategy` yanında `Template` aranmaz — `StrategyId`, `StrategyCode`, `StrategyName` de düşer); (b) özellik türünün ya da tür argümanlarından birinin adı aynı sözcükleri taşır (ör. `CampaignRefDto`). Eşleşme sözcük eşleşmesidir, alt dize değil (`DisplayName` `Play` sayılmaz). İstisna yalnız §17.3 kapalı istisna listesindeki (tür, özellik, özellik türü) üçlüleridir; listedeki her istisna kodda birebir var olmalı (yoksa kırmızı). Kök ve istisna listelerini test paketten okur (okuma kuralı §17.5), kendi kopyasını taşımaz; paketteki her kök adı derlemede tam bir türe karşılık gelir ve sayı 40'tır; gezinti en az §17.3'teki yedi iç türe ulaşır (gezinti boş geçemez); her kök ayrı test durumudur (S-14, S-15, S-24, S-25, S-26, S-27, S-36).
- [ ] AC-12 (zorunlu) — Mevcut mobil şekil testi (`VisitPlanningTests.The_mobile_planned_visit_contract_only_gains_trailing_fields`) yeni şekli sabitler: `PlannedVisitContentRefDto` = dokuz parametre (`StrategyTemplateId` yok); `PlannedVisitDetailDto` 52 parametre, `Content` … `UpdatedBy` dilimi bir sola kayar; liste satırının son alanları FU09 birleştikten sonraki değerle aynıdır; başka şekil değişikliği yoktur (S-16).
- [ ] AC-13 (zorunlu) — Kiracı yalıtımı her uçta ayrı test: başka kiracının plan kimliği ayrıntıda 404, aynı kimlik sahibine 200 (farklı-çift); başka kiracının oturumu 404, sahibine 200; başka kiracının oturumuyla önizleme 404, sahibine 200; başka kiracının planı listede yok; read-all olmayan temsilciye başka temsilcinin planı, oturumu ve oturumunun önizlemesi 404 (S-17).
- [ ] AC-14 (zorunlu) — Yetki her uçta ayrı test: liste, ayrıntı ve sözleşme `[HasPermission("crm.planned-visit.read")]`, oturum ayrıntısı `[HasPermission("crm.visit-plan.read")]`, plan önizlemesi `[HasPermission("crm.visit-plan.generate")]` taşır (yansıma); gerçek hostta anahtarsız imzalı token 403, tokensız istek 401 (beş uç × iki durum) (S-18).
- [ ] AC-15 (zorunlu) — Fail-closed aynen: kiracı bağlamı olmayan liste, ayrıntı, oturum ayrıntısı ve plan önizlemesi istekleri handler'da 400 döner ve sahte depo hiç okunmaz (dört ayrı test) (S-19).
- [ ] AC-16 (zorunlu) — Web: `VisitPlanning/details.js` metninde `segmentId:`, `campaignId:`, `strategyTemplateId:` geçmez; `typeof(PlannedVisitDetailApiModel).GetProperty("CampaignId")` `null`; `Views/CRM/VisitPlanning/Details.cshtml` `Layout = "_LayoutTenantShell"` taşır; `VisitPlanningPhase2WebTests` yeşil (S-20).
- [ ] AC-17 (zorunlu) — DL-2 dalında kullanıcıya görünen metin eklenmez: `git diff --name-only origin/main...HEAD -- frontend/Diten.Web` (Web testi `frontend/Diten.Web.Tests` altındadır, bu yola girmez) tam üç yol verir: `wwwroot/assets/js/CRM/VisitPlanning/details.js`, `Models/CRM/PlannedVisitViewModels.cs`, `Views/CRM/PlannedVisits/Details.cshtml`; hiçbir `*.resx` değişmez ve `Views/**` altında yalnız bu `Details.cshtml` değişir (S-21).
- [ ] AC-18 (zorunlu) — AUD-001: FU10 yeni yazma komutu eklemez ve hiçbir yazma komutunun davranışına dokunmaz; `tests/architecture/audit-ledger/Diten.CrmService.md` farkı boştur, `AuditTrailStandardTests` yeşil ve CRM `Debt` FU10'un birleştiği günkü değerle aynıdır (S-22).
- [ ] AC-19 (zorunlu) — FU09 ile birlikte: FU09'un liste satırı JSON özellik kümesi testi FU10'dan sonra "FU09 kümesi eksi `campaignId`"i bekler; `workStatus` ve `reportDeadline` satırda durur (S-23).
- [ ] AC-20 (zorunlu) — K-FU10-12: §4.1'in A ve B planları için `GET api/crm/planned-visits/{id}` ham yanıtında `selectedPolicyCode`, `selectedPolicyName`, seçilen politikanın kodu ve adı, `campaign_context_missing` ve `segment_context_missing` geçmez (plan × aranan, 2 × 6 ayrı durum); `frequency` nesnesinin özellik kümesi tam olarak §4.1'deki yedi alandır (`selectionReason` yok; onay bloğunun `consent.selectionReason` alanı aynen durur); `selectedFrequencyPolicyId`, `frequencyStatus`, `requiredVisitCount`, `periodType` ve öteki neden kodları (`frequency_policy_resolved`, `policy_selected_by_priority`) dolu döner; okumadan SONRA saklanan `Frequency` bloğu kod, ad, gerekçe ve bütün neden kodlarını aynen taşır (S-28, S-29, S-30, S-31).
- [ ] AC-21 (zorunlu) — Web sıklık kartı: `Views/CRM/PlannedVisits/Details.cshtml` metninde `SelectedPolicyName` geçmez, sayı × dönem satırı `frequency.RequiredVisitCount` koşulunun içindedir; `typeof(PlannedVisitFrequencyApiModel).GetProperty("SelectedPolicyName")` `null` (S-32).
- [ ] AC-22 (zorunlu) — Temsilci eylem sayımı (tur 2 F-3): test, CRM API derlemesindeki bütün denetleyici eylemlerini yansımayla sayar; `[HasPermission]` anahtarlarının hepsi §17.5 anahtar listesinde olan ya da hiç `[HasPermission]` taşımayan her eylem §17.5'teki eşleme, DTO olmayan eylem ya da dışlanan denetleyici listelerinden birindedir, yoksa kırmızı; eşlemedeki her isteğin `IRequest<Response<T>>` türünden okunan `T`'si (koleksiyonsa öğesi) §17.3 kök listesindedir. Test anahtar, eşleme, DTO olmayan eylem ve dışlama listelerini paket dosyasından okur (§17.5), kendi kopyasını taşımaz: paket dosyası ya da bir liste bulunamazsa, satır çözülemezse, satır sayısı §17.5'teki sayıdan farklıysa, satırın kodda karşılığı yoksa ya da eşlemedeki eylem seçime girmiyorsa kırmızıdır (S-33, S-34).
- [ ] AC-23 (zorunlu; K-FU10-13 — sahip kararı, 2026-12-25) — `GET api/crm/planned-visits/contract` yanıtının `errorCodes` listesinde `campaign` geçen kod yoktur, öteki kodlar bugünkü sırayla durur; `PlannedVisitWriteGuards` kurucusu `ICampaignRepository` almaz (S-35).
- [ ] AC-24 (zorunlu) — K-FU10-14: §4.1'in D1, D2, D3 doktorlu oturumu için `POST api/crm/visit-plan/preview` ham yanıtında `no-strategy`, `strategy_not_found` ve `multiple-plays` geçmez (her değer ayrı durum). D1'in `content[]` satırında ve `scheduled[]` slotunda `contentStatus` = `no-content`, `reasonCodes` içinde `content_not_available` ile `no_products` vardır; D2'nin `reasonCodes`'unda `content_selected_by_rule` vardır; D3'te durum `resolved`'dur ve üç nötr koddan hiçbiri yoktur. Aynı oturum için `VisitPlanningEngine.PreviewAsync` sonucu üç iç kodu taşır ve yanıtın bu üç değer dışındaki her alanı (süre, ürünler, gün, hafta, kapasite, öteki kodlar) motor sonucuyla aynıdır (çağrı başına üretilen `visitRef` ve `generatedAt` hariç). Aynı oturumun haftasını gösteren `GET api/crm/visit-workspace/calendar` ham yanıtında üç iç kod geçmez (her değer ayrı durum) (S-37, S-38, S-39, S-41).
- [ ] AC-25 (zorunlu) — Değer kapısı (AC-11 yalnız adları okur, bu ölçüt değerleri okur): (a) `VisitContentSequenceStatus`, `VisitContentSequenceReasonCodes`, `VisitProvenanceDeriver` ve `PlanningVisitReasons` sınıflarının yansımayla okunan bütün açık `const string` değerleri üretimdeki `VisitPlanPreviewRepCodes`'tan geçirilir; çıkan değerin `-` ve `_` ile ayrılan sözcükleri arasında `campaign(s)`, `segment(s)`, `play(s)`, `strategy` / `strategies` yoktur (her sabit ayrı durum) ve §3.4 tablosundaki üç değer dışında her değer aynen çıkar. (b) Application derlemesindeki `IRequest<Response<T>>` türlerinden, `T` gezintisi `VisitPlanPreview`, `PlannedSlotPreview` ya da `DoctorContentPreview` türüne ulaşan tek istek `GeneratePlanPreviewQuery`; `VisitContentSequenceResult` türüne ulaşan tek istek `PreviewVisitContentQuery`'dir (K-FU10-8 ile kapsam dışı) (S-40, S-41).
- [ ] AC-26 (zorunlu) — K-FU10-15, yanıt: `GET api/crm/visit-plan/cycle-periods` 200 döner; `data` = {`items`, `totalCount`}, her satırın özellik kümesi tam olarak {`cyclePeriodId`, `cycleCode`, `cycleName`, `startDate`, `endDate`, `cycleStatus`}'dır. Dört kapsamda (kiracı, ülke, şirket, iş birimi) tohumlanmış dönemler için ham yanıtta `scopeType`, `scopeRef`, `countryScope`, `legalEntityId`, `businessUnitId`, `campaignCount`, `plannedVisitCount`, `hasCapacity`, `description` anahtarları ile tohumlanan şirket ve iş birimi değerleri geçmez (her anahtar ve değer ayrı durum). Altı alanın adı ve değeri aynı dönem için `GET api/crm/cycle-periods/selector` satırıyla, satır sırası da onunla aynıdır (S-42, S-43).
- [ ] AC-27 (zorunlu) — K-FU10-15, dönen dönemler kiracının bütün dönemleridir: `draft`, `active` ve `closed`; geçmiş, bugünü kapsayan ve gelecek; dört kapsamda tohumlanan dönemlerin hepsi listededir (her biri ayrı durum). Yalnız §17.5'teki temsilci anahtarlarını taşıyan (`crm.territory.read` yok) çağıran listeyi okur ve listedeki her **açık** dönemle (`draft` ya da `active`, bitiş günü geçmemiş) `POST api/crm/visit-plan/sessions` 201 alır (S-44). Kapanmış ya da bitmiş dönemle plan açma bu pakette denenmez (WP-VW-W4-FIX-k).
- [ ] AC-28 (zorunlu) — K-FU10-15, kiracı ve kapalı kalma: başka kiracının dönemi listede yoktur, sahibinde vardır (farklı-çift); silinmiş dönem listede yoktur; kiracı bağlamı yokken handler 400 döner ve sahte depo hiç okunmaz (S-45, S-46).
- [ ] AC-29 (zorunlu) — K-FU10-15, yetki: yeni eylem tam olarak `[HasPermission("crm.visit-plan.read")]` taşır (yansıma); gerçek hostta anahtarsız imzalı token 403, tokensız istek 401 alır. `crm.territory.read` taşımayan temsilci token'ı `GET api/crm/cycle-periods`, `/selector`, `/scope-options` uçlarında ve kampanya, segment ile sıklık politikası listelerinde bugünkü gibi 403 alır (uç başına ayrı durum) (S-47).
- [ ] AC-30 (zorunlu) — K-FU10-15, Web: Ziyaret Planlama'nın `api/cycle-periods` vekili Gateway'de `/api/crm/visit-plan/cycle-periods` yolunu çağırır; `ScopeOptions` eylemi yoktur; `VisitPlanning/**` JS'inde `/scope-options`, `scopeType` ve `countryScope`, iki görünümde ülke alanı geçmez; `form.js`'te dönem listesi ülkeye bağlı değildir; `new-plan.js` yalnız bugünü tek dönem kapsıyorsa onu seçili getirir; birden çok dönem kapsıyorsa ve hiçbiri kapsamıyorsa boş seçenek seçilidir, ipucu gizlidir ve kaydet kapalıdır (üç ayrı durum); iki dosyada seçenek metni ad ve kodu taşır (S-48, S-49).
- [ ] AC-31 (zorunlu) — K-FU10-15, sınır: DL-3 dalında `git diff --name-only origin/main...HEAD -- frontend services gateway` yalnız §5 DL-3 satırlarındaki üretim ve test dosyalarını verir; hiçbir `*.resx`, `Features/CyclePeriod/**`, `CyclePeriodsController.cs`, `ocelot.json` ve AuthService dosyası değişmez (S-50).

## 17. Test Expectations

### 17.1 Sabotaj → onu yakalayan test

Her zorunlu AC'nin en az bir satırı vardır. Yeni test dosyaları (§5): `PlannedVisit/RepVisitProvenanceGateTests.cs`,
`PlannedVisit/RepVisitProvenanceApiTests.cs` (gerçek CRM host + `DisposableCrmMongod`, `AccountLookupApiTests` düzeni;
dış HTTP okuyucuları her zaman başarılı dönen sahte), `PlannedVisit/RepVisitProvenanceHandlerTests.cs`, Web'de
`Controllers/RepVisitProvenanceWebTests.cs`; DL-3 için `VisitPlanning/VisitPlanCyclePeriodsTests.cs`, `VisitPlanning/VisitPlanCyclePeriodsApiTests.cs`
(gerçek CRM host) ve Web'de `Controllers/RepCyclePeriodsWebTests.cs` (hepsi yazılacak). Ham metin araması `HttpResponseMessage.Content.ReadAsStringAsync`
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
| S-14 | Kök DTO'lardan birine `Guid? CampaignId` (ya da `SegmentId`, `StrategyTemplateId`, `PlaySegmentId`) eklemek | `RepVisitProvenanceGateTests.Rep_facing_dtos_carry_no_provenance_names(root)` (kök başına bir durum) (AC-11) |
| S-15 | İç içe bir DTO'ya (`PlanningWeekDto`, `PlannedVisitContentItemDto`) aynı adı eklemek ya da gezintiyi kök dışına çıkmayacak biçimde bozmak | `RepVisitProvenanceGateTests.Rep_facing_dtos_carry_no_provenance_names(root)` + `.Walk_reaches_nested_dtos` (AC-11) |
| S-16 | Şekil testini güncellemeden ya da ek bir alan silerek birleştirmek | `VisitPlanningTests.The_mobile_planned_visit_contract_only_gains_trailing_fields` (AC-12) |
| S-17 | Ayrıntı ya da oturum okumasında kiracı süzgecini veya `MayAccess` dalını kaldırmak | `RepVisitProvenanceApiTests.Foreign_tenant_detail_is_404_owner_is_200`, `.Foreign_tenant_session_is_404_owner_is_200`, `.Foreign_tenant_preview_is_404_owner_is_200`, `.Foreign_tenant_plan_not_listed`, `.Other_rep_detail_session_and_preview_are_404` (AC-13) |
| S-18 | Dokunulan uçlardan birinin `[HasPermission]`'ını değiştirmek ya da kaldırmak | `RepVisitProvenanceGateTests.Touched_endpoints_keep_their_permission(endpoint)` (5 durum) + `RepVisitProvenanceApiTests.Without_key_is_403(endpoint)`, `.Without_token_is_401(endpoint)` (AC-14) |
| S-19 | Kiracı bağlamı yokken depoyu okumak ya da 200 dönmek | `RepVisitProvenanceHandlerTests.No_tenant_list_is_400_and_reads_nothing`, `.No_tenant_detail_…`, `.No_tenant_session_…`, `.No_tenant_preview_…` (AC-15) |
| S-20 | Web yankısını bırakmak ya da `PlannedVisitDetailApiModel.CampaignId`'yi geri koymak | `RepVisitProvenanceWebTests.Session_put_payload_sends_no_provenance_keys` + `.Planned_visit_api_model_has_no_campaign` + `.Planning_details_keeps_tenant_layout` (AC-16) |
| S-21 | Bir resx'e ya da `PlannedVisits/Details.cshtml` dışındaki bir görünüme satır eklemek | Fark denetimi (CT-E2 kapısı, DL-2 dalı): `git diff --name-only origin/main...HEAD -- frontend/Diten.Web` çıktısı tam AC-17'deki üç yol; `'*.resx'` için boş, `frontend/Diten.Web/Views` için tam bir yol (AC-17) |
| S-22 | Bir yazma komutuna dokunup defter satırı eklemek / silmek | `AuditTrailStandardTests` (CRM `Debt` sabiti + "liste yalnız küçülür") + fark denetimi: `git diff origin/main...HEAD -- tests/architecture/audit-ledger` boş (AC-18) |
| S-23 | FU09'un özellik kümesi testinde `campaignId`'yi bırakmak ya da `workStatus`'u düşürmek | `PlannedVisitFu09ListWorkStatusTests.Row_json_properties_are_today_plus_two` (FU09'dan, FU10'da güncellenmiş beklenti) (AC-19) |
| S-24 | Temsilci takvim kartı `WorkspaceVisitDto`'ya (`VisitWorkspaceModels.cs:28`) `Guid? CampaignId` eklemek | `RepVisitProvenanceGateTests.Rep_facing_dtos_carry_no_provenance_names(WorkspaceVisitDto)` + `(WorkspaceCalendarDto)` (AC-11; eski altı köklü kapı bunu geçirirdi — CT-APR-02 F-2) |
| S-25 | Bir kök DTO'ya (ör. `PlannedVisitListItemDto`) id ile bitmeyen `CampaignRefDto Campaign` özelliği eklemek (yeni `CampaignRefDto(Guid Id, string? Name)` türüyle) | `RepVisitProvenanceGateTests.Rep_facing_dtos_carry_no_provenance_names(PlannedVisitListItemDto)` (özellik adı `Campaign`) + `.Property_types_carry_no_provenance_type_names(PlannedVisitListItemDto)` (tür adı `CampaignRefDto`) — ad ya da tür değiştirilip yalnız biri bırakılsa da öteki kırmızı (AC-11) |
| S-26 | `ContactPeriodStatusDto.SegmentBadges`'in türünü `IReadOnlyList<Guid>` ya da bir nesne listesi yapmak ya da aynı türe `SegmentIds` eklemek | `RepVisitProvenanceGateTests.Exceptions_are_exactly_the_closed_list` (paketten okunan tek üçlü kodda birebir var: tür + özellik + `IReadOnlyList<string>`) + `.Rep_facing_dtos_carry_no_provenance_names(AccountDoctorsDto)` (AC-11) |
| S-27 | Üretimde bir kök türün adını değiştirmek ya da türü silmek (ör. `WorkspaceVisitDto` → `WorkspaceCardDto`) ve paketi güncellememek; bir iç türü kökünden koparmak (ör. `PlanningSessionDto.SelectedContacts`'ı çıkarmak) | `RepVisitProvenanceGateTests.Every_pack_root_resolves_to_one_type` (paketten okunan 40 ad) + `.Walk_reaches_nested_dtos` (AC-11). Paketten kök satırı silmek sayı denetiminde kırmızıdır |
| S-28 | `PlannedVisitFrequencyProvenanceDto`'ya politika kodunu, adını ya da `SelectionReason`'ı geri koymak | `RepVisitProvenanceApiTests.Frequency_never_carries(plan, aranan)` (A / B × anahtar ve değer) + `.Frequency_has_exactly_seven_fields` (AC-20) |
| S-29 | Eşleyicide neden kodu süzgecini kaldırmak ya da iki koddan yalnız birini süzmek | `RepVisitProvenanceApiTests.Frequency_never_carries(plan, campaign_context_missing / segment_context_missing)` (AC-20) |
| S-30 | Aşırı uygulama: `reasonCodes`'u boşaltmak, politika kimliğini, sayıyı ya da dönemi silmek, onay bloğunun `selectionReason`'ını da silmek | `RepVisitProvenanceApiTests.Frequency_keeps_rule_values_and_other_reason_codes` + `.Consent_selection_reason_is_untouched` (AC-20 farklı-çift) |
| S-31 | Süzmeyi saklamada yapmak (`PlannedVisitFrequencyProbe` kodu, adı ya da neden kodlarını yazmaz) | `RepVisitProvenanceApiTests.Stored_frequency_block_keeps_policy_and_all_reason_codes` (AC-20) |
| S-32 | Kartın koşulunu politika adında bırakmak ya da model alanını geri koymak | `RepVisitProvenanceWebTests.Frequency_card_draws_the_count_without_a_policy_name` + `.Planned_visit_frequency_model_has_no_policy_name` (AC-21) |
| S-33 | Yeni uç eklemek: `VisitPlanningController`'a `crm.visit-plan.read` anahtarlı (ya da hiç `[HasPermission]` taşımayan) bir `GET` eylemi; aynı eylemi yeni bir denetleyicide denemek | `RepVisitProvenanceGateTests.Every_rep_reachable_action_is_mapped_or_excluded` (AC-22) |
| S-34 | Üretimde eşlenen bir isteğin yanıt türünü kök listesinde olmayan bir DTO'ya çevirmek; eşlenen bir eylemi ya da isteği yeniden adlandırmak veya silmek; `PlannedVisitsController.List`'in `[HasPermission]`'ını temsilci listesinde olmayan bir anahtara çevirmek | `RepVisitProvenanceGateTests.Mapped_requests_return_root_types` + `.Every_pack_line_exists_in_the_code` (listeler paketten okunur; eşlemedeki eylem seçime girmiyorsa da kırmızı) (AC-22) |
| S-35 | `planned_visit_campaign_not_found` kodunu sözleşmede ya da çağrısız denetimi kodda bırakmak (K-FU10-13) | `RepVisitProvenanceApiTests.Contract_error_codes_name_no_campaign` + `RepVisitProvenanceGateTests.Write_guards_take_no_campaign_repository` (AC-23) |
| S-36 | Bir kök DTO'ya `Guid? StrategyId`, `string? StrategyCode` ya da `string? StrategyName` eklemek (her biri ayrı deneme) | `RepVisitProvenanceGateTests.Rep_facing_dtos_carry_no_provenance_names(root)` (AC-11; eski `Strategy` + `Template` kuralı bunları geçirirdi — tur 2 F-7) |
| S-37 | Eşleyici çağrısını `GeneratePlanPreviewHandler`'dan kaldırmak ya da üç değerden birini çevirmeden bırakmak (her biri ayrı deneme) | `RepVisitProvenanceApiTests.Preview_never_carries(value)` (3 durum) + `.Preview_answers_with_the_neutral_codes` (AC-24) |
| S-38 | Yalnız `content[]` satırlarını çevirip `scheduled[].contentStatus`'u bırakmak (ya da tersi) | `RepVisitProvenanceApiTests.Preview_slot_and_doctor_row_are_both_neutral` (AC-24) |
| S-39 | Aşırı uygulama: kodu tümden silmek, `no_products` ya da `resolved`'u da çevirmek, iç kodları çözücüde / motorda değiştirmek | `RepVisitProvenanceApiTests.Preview_keeps_every_other_value` + `.Engine_result_keeps_the_inner_codes`; çözücüde değiştirilirse mevcut `VisitContentSequenceTests` ve `VisitPlanningPhase2Tests` da kırmızı (AC-24 farklı-çift) |
| S-40 | `VisitContentSequenceReasonCodes`'a `strategy_line_archived` gibi yeni bir sabit eklemek ya da eşleyicinin tablosundan bir satır silmek | `RepVisitProvenanceGateTests.Preview_codes_name_no_play(code)` (AC-25) |
| S-41 | Önizleme türünü eşleyicisiz ikinci bir istekten döndürmek ya da `WorkspaceVisitDto`'ya slotun `ContentStatus`'unu taşımak | `RepVisitProvenanceGateTests.Preview_types_leave_only_through_the_mapped_request` (AC-25) + `RepVisitProvenanceApiTests.Calendar_never_carries(value)` (AC-24) |
| S-42 | Satıra `ScopeType`, `CountryScope` ya da `BusinessUnitId` eklemek (her biri ayrı deneme); yeni ucu `CyclePeriodSelectorDto` döndürerek yazmak | `VisitPlanCyclePeriodsApiTests.Row_has_exactly_six_fields` + `.Response_never_carries_scope(aranan)` (AC-26) |
| S-43 | Alan adını değiştirmek (`cycleName` → `name`), kodu ya da durumu boş döndürmek, sıralamayı kaldırmak | `VisitPlanCyclePeriodsApiTests.Rows_equal_the_selector_rows_in_the_same_order` (AC-26) |
| S-44 | Listeyi yalnız `active` dönemlere, bitmemiş dönemlere ya da `tenant` kapsamına süzmek (her biri ayrı deneme) | `VisitPlanCyclePeriodsApiTests.Every_seeded_period_is_listed(period)` + `.Rep_without_territory_key_opens_a_plan_for_every_open_listed_period` (AC-27) |
| S-45 | Depo okumasında kiracı süzgecini ya da silinmiş süzgecini kaldırmak | `VisitPlanCyclePeriodsApiTests.Foreign_period_is_absent_and_present_for_its_owner` + `.Deleted_period_is_absent` (AC-28) |
| S-46 | Kiracı bağlamı yokken boş kimlikle okumak ya da 200 dönmek | `VisitPlanCyclePeriodsTests.No_tenant_is_400_and_reads_nothing` (AC-28) |
| S-47 | Yeni eylemin anahtarını `crm.territory.read` yapmak ya da `[HasPermission]`'ı silmek; mevcut dönem uçlarından birini `crm.visit-plan.read`'e çevirmek | `VisitPlanCyclePeriodsTests.Action_requires_exactly_visit_plan_read` + `VisitPlanCyclePeriodsApiTests.Without_key_is_403`, `.Without_token_is_401`, `.Rep_token_is_still_403(endpoint)` (AC-29) |
| S-48 | Web vekilini eski `/api/crm/cycle-periods` yolunda bırakmak ya da `ScopeOptions` vekilini geri koymak | `RepCyclePeriodsWebTests.Period_proxy_calls_the_visit_plan_path` + `.No_scope_options_proxy` (AC-30) |
| S-49 | `form.js`'te dönem listesini yine ülke seçimine bağlamak; `new-plan.js`'te birden çok uygun dönemden ilkini ya da ilk gelecek dönemi seçili getirmek; seçimsizken ipucunu göstermek; seçenekten kodu çıkarmak | `RepCyclePeriodsWebTests.Edit_form_lists_periods_without_a_country` + `.New_plan_preselects_only_a_single_current_period` (tek, birden çok, yalnız gelecek: üç satır) + `.Option_label_carries_name_and_code` (AC-30) |
| S-50 | DL-3 dalında `CyclePeriodsController.cs`'e, bir resx'e ya da `ocelot.json`'a dokunmak | Fark denetimi (CT-E2 kapısı, DL-3 dalı): `git diff --name-only origin/main...HEAD` çıktısı §5 DL-3 dosyalarıyla birebir (AC-31) |

### 17.2 Diğer testler

- Gerçek host testleri tek koleksiyonda, paralelsiz (`AccountLookupApiCollection` emsali: `Program.cs` ayarlarını süreç
  değişkenlerinden okur).
- Mevcut testler yeşil kalır; özellikle `PlannedVisitRuntimeTests`, `VisitPlanningPhase2Tests`, `VisitPlanningFix2Tests`,
  `VisitPlanningTests`, `VisitContentSequenceTests`, `VisitWorkspaceW1Tests`, `PlannedVisitRbacTests`, Web `VisitPlanningPhase2WebTests`.
  K-FU10-14 mevcut testleri kırmaz: iç kodları bekleyen testler çözücüyü ve türeticiyi ölçer (`VisitContentSequenceTests.cs:427-428`,
  `VisitContentSequenceTests.cs:441-442`, `VisitPlanningPhase2Tests.cs:374`, `VisitPlanningPhase2Tests.cs:393`).
- DL-3 iki mevcut Web testinin ülke beklentilerini günceller: `VisitPlanningTargetsV3WebTests.cs:215` ve
  `VisitPlanningWeeksTabWebTests.cs:260-265`. `new-plan.js` ve `form.js`'i okuyan öteki testler yeşil kalır
  (`VisitPlanningScreenWebTests`, `VisitPlanningPhase2WebTests`, `VisitPlanningFix2WebTests`, `VisitPlanningQuickFixesWebTests`).
- Build 0 hata; `verify_datatable_page.py` gerekmez (liste ekranı dosyası değişmez).

### 17.3 Mimari kapı — kök türler ve kapalı istisna listesi

CT-APR-02 F-2 ve tur 2 F-3 kapanışı. Kök = temsilcinin taşıdığı anahtarlarla (rol belgesi `ROL-VE-TEST-KULLANICISI.md` §1) açılan
ziyaret ailesi uçlarının yanıt türü. Tür tanımları ve uç satırları `origin/main` b0b6c0e02'den ölçüldü; yollar
`services/Diten.CrmService/src/Diten.CrmService.Application/Features/` ve `…/Diten.CrmService.Api/Controllers/CRM/`
altındadır. Liste kapalıdır: kök eklemek ya da çıkarmak paket değişikliğidir. Test listeyi bu tablodan okur (§17.5, S-27).

| Aile | Kök türler (tanım) | Uç (denetleyici satırı) |
|---|---|---|
| Planlı ziyaret (7) | `PlannedVisitListDto` (`PlannedVisit/PlannedVisitModels.cs:47`), `PlannedVisitListItemDto` (`:11`), `PlannedVisitDetailDto` (`:50`), `PlannedVisitContentRefDto` (`:168`), `PlannedVisitSelectionProvenanceDto` (`:180`), `PlannedVisitContractDto` (`PlannedVisit/Contract/PlannedVisitContract.cs:10`), `PlannedVisitExtraProductsDto` (`PlannedVisit/Commands/UpdatePlannedVisitExtraProductsCommand.cs:26`) | `PlannedVisitsController.cs:27`, `:32`, `:52`, `:81` |
| Plan oturumu, oturum listesi ve plan dönemi (11) | `PlanningSessionDto` (`VisitPlanning/VisitPlanningModels.cs:229`), `PlanningSessionListDto` (`:285`), `PlanningSessionListItemDto` (`:287`), `VisitPlanPreview` (`:26`), `VisitPlanApplyResult` (`:217`), `PlanningWeekReopenResult` (`:93`), `SessionTargetsDto` (`VisitPlanning/TargetStatus/VisitTargetStatusModels.cs:86`), `AccountDoctorsDto` (`:57`), `MyAccountsDto` (`VisitPlanning/MyAccounts/GetMyAccountsQuery.cs:29`), `VisitPlanProductContentDto` (`VisitPlanning/ProductContent/GetVisitPlanProductContentQuery.cs:19`), `VisitPlanCyclePeriodListDto` (DL-3'te eklenir, `VisitPlanning/CyclePeriods/GetVisitPlanCyclePeriodsQuery.cs`) | `VisitPlanningController.cs:35`, `:46`, `:60`, `:71`, `:84`, `:99`, `:118`, `:138`, `:149`, `:157`; DL-3'ün yeni eylemi |
| Temsilci takvimi / workspace (5) | `WorkspaceCalendarDto` (`VisitWorkspace/VisitWorkspaceModels.cs:110`), `WorkspaceVisitDto` (`:28`; ARCH GATE yorumu `:25-26`), `RescheduleOptionsDto` (`:19`), `VisitReasonListDto` (`:10`), `VisitWorkspaceContractDto` (`:131`) | `VisitWorkspaceController.cs:23`, `:30`, `:40`, `:49` |
| Yürütme ve sunum (5) | `VisitExecutionDto` (`VisitExecution/VisitExecutionModels.cs:12`), `VisitBriefDto` (`:69`), `VisitExecutionContractDto` (`:104`), `VisitQrCheckDto` (`VisitExecution/VisitQrCheck.cs:107`), `VisitPresentationDto` (`VisitPresentation/VisitPresentationRead.cs:16`) | `VisitExecutionController.cs:29`, `:34`, `:39`, `:48`, `:114`, `:120`, `:126`, `:132`; `VisitPresentationController.cs:23` |
| Rapor ve rapor takvimi (9) | `VisitCalendarDto` (`VisitReport/VisitReportModels.cs:151`), `VisitCalendarItemDto` (`:87`), `VisitReportListDto` (`:28`), `VisitReportDetailDto` (`:31`), `VisitReportContractDto` (`VisitReport/Contract/VisitReportContract.cs:11`), `VisitReportV2PrefillDto` (`VisitReport/V2/VisitReportV2Handlers.cs:25`), `VisitReportV2SaveResultDto` (`:48`), `CompetitorUsageDto` (`:58`), `ShelfPhotoDto` (`VisitReport/V2/ShelfPhoto.cs:13`) | `VisitReportController.cs:28`, `:34`, `:45`, `:56`, `:89` (yalnız v2 gövde), `:107`, `:113`, `:121`, `:131`, `:151` |
| Bildirim (3) | `VisitNotificationPageDto` (`VisitNotifications/VisitNotifications.cs:736`), `VisitNotificationDetailDto` (`:740`), `VisitNotificationSettingsDto` (`:570`) | `VisitNotificationsController.cs:35`, `:42`, `:48` |

**Gezinti alt sınırı (`Walk_reaches_nested_dtos`):** `PlannedVisitContentItemDto`, `PlanningSessionContactDto`,
`PlanningWeekDto`, `VisitCalendarPlannedContentDto` (`VisitReport/VisitReportModels.cs:127`), `ContactPeriodStatusDto`
(`VisitPlanning/TargetStatus/VisitTargetStatusModels.cs:20`), `VisitContentItem`
(`VisitContentSequence/VisitContentSequenceModels.cs:92`), `VisitReportV2Body` (`VisitReport/V2/VisitReportV2Rules.cs:12`).

**Bilerek kök olmayanlar:** `VisitContentSequenceResult` (`visit-content/preview`, K-FU10-8; §2), `KnowledgeContentDto`
(K-FU10-9; §2, MOD-0162 takip paketi), `VisitFrequencyPolicyDto` ve sıklık `resolve` sonucu (F-3; §2, MOD-0165-FU-RBAC),
kampanya uçları (K-FU10-6), Account / Contact / MDM / ön sipariş yanıtları (ziyaret yanıtı değil; FU10 kapsamı K-FU10-1
"temsilciye dönen ziyaret yanıtları"; ön siparişin fiyat segmenti için §2), QR hesap yönetimi ve kanıt bayrağı uçları (`VisitQrController`,
`VisitEvidenceFlagsController` — temsilci rol belgesinde anahtarları yok).

**Ölçülen bugünkü durum (paket yazarının kaynak taraması; derleme yansıması değil — geliştirici yansıma testiyle yeniden
ölçer).** b0b6c0e02'de o günkü 39 kökten 157 tür gezildi (DL-3'ün kökü henüz kodda yok; iki yeni türünün altı alanı kurala düşmez); `Strategy` tek başına arandığında yeni eşleşme çıkmadı (istisna
gerekmez). Kuralın bugün yakaladığı dokuz özellik: FU10'un sildiği sekizi (R-1…R-8'in DTO
karşılıkları: `PlannedVisitModels.cs:30`, `:72`, `:175`, `:181-183`; `VisitPlanningModels.cs:239-240`) ve aşağıdaki tek
istisna. FU10 sonrası yalnız istisna kalır.

**Kapalı istisna listesi (tam bir satır):**

| Tür | Özellik | Özellik türü | Gerekçe |
|---|---|---|---|
| `ContactPeriodStatusDto` (`VisitPlanning/TargetStatus/VisitTargetStatusModels.cs:31`) | `SegmentBadges` | `IReadOnlyList<string>` | Kimlik değil, doktorun **etkin segment adları** — bilgi amaçlı rozet, en çok `MaxSegmentBadges` = 5 (`VisitTargetStatusModels.cs:14-15`; `ContactPeriodStatusReader.cs:67`, `:283-290`). Dayanak K-4 ve K-FU10-11 (segment adı yalnız bilgi rozeti); temsilci rozetle kampanya / şablon seçemez, rozet seçim kökeni değildir. `AccountDoctorsDto` ve `SessionTargetsDto` üzerinden gezilir. Tür `string` listesi olmaktan çıkarsa ya da türe kimlik alanı eklenirse istisna düşer (S-26) |

**İstisna gerekmeyen, kurala düşmeyen meşru alanlar (kayıt için):** `PlannedVisitFrequencyProvenanceDto.SelectedFrequencyPolicyId`
(`PlannedVisitModels.cs:145`; sözcükleri Selected / Frequency / Policy / Id — §2 F-3; bloğun öteki politika alanlarını sözcük kuralı değil AC-20'nin tam küme denetimi tutar), `PlannedVisitContentRefDto.ContentSource`
ve `PlannedVisitContentItemDto.Source` (değerleri `strategy` / `play` sözlük değeridir, adları kurala düşmez; kural
değerleri okumaz — §2, §20 gözlem), `PlannedSlotPreview.ContentStatus`, `DoctorContentPreview.ContentStatus` ve
`DoctorContentPreview.ReasonCodes` (değerlerini AC-24 ve AC-25 denetler), `WorkspaceVisitDto.Badges` (`VisitWorkspaceModels.cs:70`; aynı segment adları,
`GetWorkspaceCalendarHandler.cs:364-365`; dayanak K-FU10-11; ad `Badges` olduğu için düşmez — `SegmentBadges` diye yeniden adlandırılırsa
istisna listesine sahip kararıyla eklenir), her `…DisplayName` alanı (sözcük `Display`, `Play` değil).

### 17.4 Temsilci eylem sayımı — anahtar listesi ve eşleme

Tur 2 F-3 kapanışı. Kök listesi elle yazılır; yeni bir uç eklendiğinde onu yakalayan bu sayımdır (AC-22). Ölçüm (b0b6c0e02, kaynak taraması;
geliştirici yansımayla yeniden ölçer): CRM API'de 508 eylem, 111'i aşağıdaki seçime girer — 54'ü yedi ziyaret
denetleyicisinde, 57'si dışlanan on dört denetleyicide. DL-3 birer eylem ekler: 509, 112 ve 55.

- **Seçim.** `[HasPermission]` anahtarlarının hepsi temsilci listesinde olan eylem ya da hiç `[HasPermission]` taşımayan eylem
  (kapısı kod içindedir, ör. `VisitNotificationsController.cs:31-33`). Temsilci listesi = rol belgesi §1'in CRM'de kullanılan
  21 anahtarı. Role anahtar eklenirse bu liste paket değişikliğiyle büyür.
- **Eşleme (41 eylem; biri DL-3'ün).** (denetleyici, eylem) → istek türü; §17.3 tablosunun uç sütunundaki eylemlerdir. Yanıt türü listede
  yazılmaz, isteğin `IRequest<Response<T>>`'sinden okunur. `Amend` iki istek gönderir; listede v2 isteği durur, v1
  (`AmendVisitReportCommand`) yalnız `Guid` döner.
- **Yanıtı DTO olmayan eylemler (14, kapalı).** `Guid` / `bool`, dosya, hep 404 ya da temsilcinin taşımadığı anahtarı kod
  içinde isteyen eylem.
- **Dışlanan denetleyiciler (14, kapalı).** Her satırın gerekçesi yanındadır.
- **Sınır.** Yansıma, eylemin gövdesinde hangi isteği gönderdiğini göremez: var olan bir eylem başka bir isteğe geçerse eşleme
  satırını incelemeci günceller. Eşlemedeki DL-3 satırının kodda karşılığı olmalıdır: **DL-3, DL-1'den önce ya da onunla birlikte birleşir.** Dışlanan bir denetleyiciye eklenen yeni uç da yakalanmaz; o yanıtlar FU10 kapsamı dışındadır.

### 17.5 Testin paketten okuduğu listeler

Tur 3 F-14 kapanışı. Listelerin tek kopyası bu pakettedir; test kodunda ikinci kopya yazılmaz. Okuma kuralı:
- **Dosya.** Test, depo kökünü `CrmCentralAuditDeclarationTests.RepoRoot` kalıbıyla (`CrmCentralAuditDeclarationTests.cs:245`)
  bulur ve bu paket dosyasını okur. Dosya yoksa test kırmızıdır, atlanmaz.
- **Kökler.** §17.3'ün ilk tablosunun "Kök türler" sütunundaki, geri tırnak içinde yalnız harf ve rakamdan oluşan adlar
  (`^[A-Z][A-Za-z0-9]+$`); yol ve satır atıfları bu kalıba uymaz. Sayı 40.
- **İstisnalar.** §17.3'ün "Kapalı istisna listesi" tablosunun ilk üç sütunu. Sayı 1.
- **Eylem listeleri.** Aşağıdaki blok; `[ad sayı]` satırı bölüm başlatır, boş satır atlanır. Eşleme satırı `A.B -> İstek`, öteki
  iki liste `ad | gerekçe` biçimindedir. Çözülemeyen satır ya da başlıktaki sayıdan farklı satır sayısı kırmızıdır.

```text
[anahtarlar 21]
crm.planned-visit.read
crm.planned-visit.manage
crm.planned-visit.confirm
crm.visit-plan.read
crm.visit-plan.generate
crm.visit-plan.apply
crm.visit-execution.read
crm.visit-execution.record
crm.visit-report.read
crm.visit-report.record
crm.visit-report.amend
crm.visit-report.read-aggregate
crm.visit-notifications.read
crm.account.read
crm.contact.read
crm.account-contact.read
crm.knowledge.read
commercial.pre-orders.read
commercial.pre-orders.create
commercial.pre-orders.submit
commercial.pre-orders.cancel

[esleme 41]
PlannedVisitsController.Contract -> GetPlannedVisitContractQuery
PlannedVisitsController.List -> ListPlannedVisitsQuery
PlannedVisitsController.Get -> GetPlannedVisitByIdQuery
PlannedVisitsController.UpdateExtraProducts -> UpdatePlannedVisitExtraProductsCommand
VisitPlanningController.Preview -> GeneratePlanPreviewQuery
VisitPlanningController.Apply -> ApplyPlanningSessionCommand
VisitPlanningController.ReopenWeek -> ReopenPlanningWeekCommand
VisitPlanningController.Replan -> ReplanPlanningSessionCommand
VisitPlanningController.ListSessions -> ListPlanningSessionsQuery
VisitPlanningController.MyAccounts -> GetMyAccountsQuery
VisitPlanningController.AccountDoctors -> GetAccountDoctorsQuery
VisitPlanningController.SessionTargets -> GetSessionTargetsQuery
VisitPlanningController.ProductContent -> GetVisitPlanProductContentQuery
VisitPlanningController.CyclePeriods -> GetVisitPlanCyclePeriodsQuery
VisitPlanningController.GetSession -> GetPlanningSessionByIdQuery
VisitWorkspaceController.Contract -> GetVisitWorkspaceContractQuery
VisitWorkspaceController.Calendar -> GetWorkspaceCalendarQuery
VisitWorkspaceController.Reasons -> GetVisitReasonsQuery
VisitWorkspaceController.RescheduleOptions -> GetRescheduleOptionsQuery
VisitExecutionController.Contract -> GetVisitExecutionContractQuery
VisitExecutionController.ByPlan -> GetVisitExecutionByPlanQuery
VisitExecutionController.Brief -> GetVisitBriefQuery
VisitExecutionController.Start -> StartVisitExecutionCommand
VisitExecutionController.QrCheck -> CheckVisitQrQuery
VisitExecutionController.Capture -> CaptureVisitExecutionCommand
VisitExecutionController.Finish -> FinishVisitExecutionCommand
VisitExecutionController.Signature -> SignVisitExecutionCommand
VisitPresentationController.Get -> GetVisitPresentationQuery
VisitReportController.Contract -> GetVisitReportContractQuery
VisitReportController.Calendar -> GetVisitCalendarQuery
VisitReportController.List -> ListVisitReportsQuery
VisitReportController.Get -> GetVisitReportByIdQuery
VisitReportController.Amend -> AmendVisitReportV2Command
VisitReportController.PrefillV2 -> GetVisitReportV2PrefillQuery
VisitReportController.DraftV2 -> SaveVisitReportV2DraftCommand
VisitReportController.SubmitV2 -> SubmitVisitReportV2Command
VisitReportController.CompetitorUsage -> GetCompetitorUsageQuery
VisitReportController.ShelfPhoto -> UploadShelfPhotoCommand
VisitNotificationsController.List -> ListVisitNotificationsQuery
VisitNotificationsController.Get -> GetVisitNotificationQuery
VisitNotificationsController.GetSettings -> GetVisitNotificationSettingsQuery

[dto-olmayan 14]
PlannedVisitsController.Create | Guid
PlannedVisitsController.Update | bool
PlannedVisitsController.Confirm | bool
PlannedVisitsController.Cancel | bool
PlannedVisitsController.Archive | bool
VisitPlanningController.CreateSession | Guid
VisitPlanningController.UpdateSession | bool
VisitReportController.RecordOutcome | Guid
VisitReportController.Submit | Guid
VisitExecutionController.Photo | dosya
VisitExecutionController.SignatureImage | dosya
VisitReportController.ShelfPhotoImage | dosya
VisitPresentationController.Asset | hep 404
VisitExecutionController.GetPolicy | kod içi anahtar crm.visit-evidence-policy.read / .manage

[dislanan-denetleyiciler 14]
AccountController | ziyaret yanıtı değil
AccountContactController | ziyaret yanıtı değil
ContactController | ziyaret yanıtı değil
ContactContractController | ziyaret yanıtı değil
ContactAvailabilityController | ziyaret yanıtı değil
ImportExportController | ziyaret yanıtı değil
ResourcesController | ziyaret yanıtı değil; yalnız çağıranın kimliği
PreOrdersController | ziyaret yanıtı değil; ön sipariş (§2)
PricingHistoryController | ziyaret yanıtı değil; kod içi fiyat anahtarları
KnowledgeContentsController | K-FU10-9
KnowledgeContractController | K-FU10-9
DoctorInsightsController | kod içi kapı temsilcinin taşımadığı anahtarı ister
VisitEvidenceFlagsController | kod içi kapı temsilcinin taşımadığı anahtarı ister
VisitEvidenceSettingsController | kod içi kapı temsilcinin taşımadığı anahtarı ister
```

## 18. Ready-for-dev Checklist

- [x] Golden Reference okundu: yeni ekran yok (`golden_reference: none`); backend düzeni mevcut klasörlerde korunur (§10).
- [x] Frontmatter zorunlu alanları dolu; `status: ready-for-dev`, `runtime_code_allowed: false`, `decision_ids` K-FU10-1…K-FU10-21.
- [x] Layout & Shell Contract: düzen değişmez (`_LayoutTenantShell`, AC-16); görünüm değişiklikleri sıklık kartı (DL-2; AC-17, AC-21) ve plan açma görünümlerinden kalkan ülke alanı (DL-3; AC-30).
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
  tablosuna `crm.visit-content.preview` satırı eklendi (PR #521, 76cb075b0; main'de, `ROL-VE-TEST-KULLANICISI.md:57`); anahtar
  temsilciye verilecekse alan önce çıkarılır (§20).
- [x] **K-FU10-9 (kapalı — Beste, 2026-12-08; CT-APR-02 F-1):** Knowledge içerik liste + ayrıntı ucunun `CampaignId` /
  `SegmentId`'si ve `?campaignId=` süzgeci FU10 kapsamı dışında; ayrı MOD-0162 takip paketi (izne bağlı çıkarma) — §2, §20.
- [x] **K-FU10-10 (kapalı — Beste, 2026-12-08; CT-APR-02 F-4):** FU01'in eksik dört yeri §1.1'de; not kuralının yerine
  K-FU10-21 geçti.
- [x] **K-FU10-11 (kapalı — Beste, 2026-12-25; tur 2 F-2):** segment adı temsilciye yalnız bilgi rozeti olarak döner; K-4
  teyit edildi; segment kimliği görünmez, segment seçilmez, segmentle süzülmez — §1, §2, §17.3.
- [x] **K-FU10-12 (kapalı — Beste, 2026-12-25; tur 2 F-1):** ayrıntının `frequency` bloğundan politika kodu, adı, seçim
  gerekçesi ve iki neden kodu herkes için çıkar; saklanan veri değişmez — §3.1, R-10…R-13, AC-20, AC-21.
- [x] **K-FU10-13 (kapalı — Beste, 2026-12-25; tur 2 F-8):** hiç kullanılmayan `planned_visit_campaign_not_found` kodu ve
  çağrısız denetim kaldırılır (§3.3; R-14, AC-23, S-35); K-FU10-12'nin neden kodları da temsilciden gizlenir (R-13, AC-20).
- [x] **K-FU10-14 (kapalı — Beste, 2026-12-26; tur 3 F-9):** plan önizlemesinin oyunla ilgili üç kodu temsilciden gizlenir,
  nötr koda çevrilir — §1.2, §3.4, R-15…R-17, AC-24, AC-25. Üç nötr kodun adı CT uygulamasıdır (§19).
- [ ] **K-FU10-15 (CT uygulaması, 2026-12-26; sahip kararı değil):** temsilcinin dar plan dönemi ucu, DL-3 — §3.5, AC-26…AC-31.
  Ucun biçimi paket onayıyla kesinleşir; ona bağlı üç soru aşağıda kapalıdır.
- [x] **K-FU10-17 (kapalı — Beste, 2026-12-26):** DL-3, FU09'u beklemeden birleşir ve canlıya çıkar; K-FU10-7 sırası yalnız DL-1
  ve DL-2 için geçerlidir.
- [x] **K-FU10-18 (kapalı — Beste, 2026-12-26):** temsilci şimdilik bütün ülkelerin dönemlerini görür; yalnız kendi ülkesini
  göstermek ayrı iştir (§20).
- [x] **K-FU10-19 (kapalı — Beste, 2026-12-26):** Ziyaret Planlama'daki ülke alanı kalkar, yönetici de dönemleri ülkeye göre
  süzemez; dönemin yanında kodu görünür (§3.5, §11, AC-30).
- [x] **K-FU10-16 (kapalı — Beste, 2026-12-26):** "Strategy" sözcüğü ve `play` / `strategy` değerleri temsilciden gizlenir; FU10'u
  bekletmeyen ayrı iş — §20.
- [x] **K-FU10-20 (kapalı — Beste, 2026-12-28; tur 4 F-15):** `crm.territory.read` temsilciden kalkınca Müşteri ve Kişi ayrıntısındaki
  onay / tercih kartı, okuma yetkisi olmayan kullanıcıda hiç çizilmez (UAS-001). Ayrı küçük Web işidir (§20); paketi, DL-2'yi ve DL-3'ü
  bekletmez, yalnız anahtarın rolden kalkmasını bekletir.
- [x] **K-FU10-21 (kapalı — Beste, 2026-12-28):** FU01, FU04 ve FU05 paketlerine geri işaret notu eklenmez; geçersiz kılınan ve dış
  yüzü değişen maddeler yalnız §1.1 ve §1.2'de yazılıdır. Bu dalda üç dosyanın ana daldan farkı yoktur.
- [ ] Mobil teyit (Cihan) — "Mobil notu" bölümündeki soru; kod engeli değil, birleşme öncesi istenir. Cevap "hata verir"
  ise asgari / zorunlu mobil sürüm FU10'un CRM dağıtımından önce yayımlanır (§13, Mobil notu 6).
- [ ] CT-APR-02 bağımsız inceleme: ilk tur 2026-12-08, sürüm a0666289 → KOŞULLU (0 engel, 2 orta, 4 düşük; F-1…F-6
  sonraki sürümde kapatıldı — §19 tablosu); tur 2 2026-12-25, sürüm 5020aa12 → KOŞULLU (0 engel, 3 orta, 5 düşük; F-1…F-8 — §19
  tablosu); tur 3 2026-12-26, sürüm 4ad3996c → KOŞULLU (0 engel, 1 orta, 5 düşük; F-9…F-14 — §19 tablosu); tur 4 2026-12-28, sürüm 307540ab → KOŞULLU (0 engel, 2 orta, 6 düşük; F-15…F-22); tur 5 2026-12-28, sürüm 0704ad6b → KOŞULLU (0 engel, 5 düşük; F-23…F-27); tur 6 2026-12-28, sürüm e5518c94 → KOŞULLU (0 engel, 4 düşük; F-28…F-31); tur 7 2026-12-28, sürüm 9a2e549d → UYGUN (1 düşük; F-32); tur 8 2026-12-28, sürüm 85705c32 → KOŞULLU (0 engel, 1 orta, 3 düşük; F-33…F-36); bu sürüm için yeniden inceleme (UYGUN ya da açık engel yok) + CT-APR-01 onay satırı.
- [x] `status: ready-for-dev` — sahip kararı, 2026-12-28 (Beste: «geçir»). Kod izni ayrıdır; onay satırından sonra sahip verir, künyede `runtime_code_allowed: false` kalır.

**Birleşme sırası ve yeniden temellendirme notu (K-FU10-7):**

| Konu | Not |
|---|---|
| Sıra (DL-1, DL-2) | FU08 → MOD-0162-FU06 → MOD-0155-FU09 → MOD-0155-FU10. MOD-0162-FU06, DL-1 ve DL-2'nin dosyalarına dokunmaz (dal ölçümü: FU06 dalı yalnız belge). FU08 paketi dosya adı vermez, ama hafta durumunu CRM `Features/VisitPlanning`'e ve Web hafta başlığına ekler; olası ortak dosyalar: `VisitPlanningModels.cs`, `PlanningSessionMapper.cs`, `PlanningSessionQueryHandlers.cs`, CRM testi `VisitPlanning/VisitPlanningTests.cs` ve Web `VisitPlanning/details.js`; ikinci birleşen çözer (tur 5 F-26, tur 7 F-32). İkisi de temsilci eylemi ekler (alt satır). |
| DL-1 kod kapısı: §17.3 ve §17.5 yeniden sayılır (tur 4 F-16) | FU08 ve MOD-0162-FU06 temsilci anahtarlarıyla yeni eylemler ekler; AC-22 onları listelerde bulamazsa kırmızıdır ve liste yalnız bu pakettedir. Bu yüzden **DL-1'in kodu, FU08, MOD-0162-FU06 ve FU09 main'e girmeden başlamaz**. Üçü girince CT o günkü main'de sayımı yineler, iki listeyi ve sayılarını yeni paket sürümünde günceller; o sürüm dar bağımsız inceleme ve yeni CT-APR-01 satırı alır, DL-1 onunla kodlanır. Bugünkü sürümün onay satırı yalnız DL-2 ve DL-3 içindir; kodları yine sahibin ayrı kod izniyle başlar. Yeni sürüm çıktığında henüz birleşmemiş dilim (DL-2 dahil) yeni sürümün onay satırına bağlanır; eski satır yalnız o güne kadar birleşenler için geçerlidir (tur 5 F-27). Beklenen sekiz eylem (bugünkü paket metinlerinden; adlar kodda kesinleşir): FU08 — iş kalemi izdüşümü ve dağıtımı, hafta gönderme, hafta geri çekme, hafta onayları, onay politikası okuması; MOD-0162-FU06 — `KnowledgeContentFilesController`'ın iki eylemi. Yeni kök türler onların yanıt türleridir. |
| `PlannedVisitModels.cs` | FU09 `PlannedVisitListItemDto`'nun SONUNA `WorkStatus` / `ReportDeadline` ekler; FU10 ortadaki `CampaignId` satırını siler — ayrı parçalar, metin birleşmesi temiz beklenir. FU10 dalı FU09'lu main'i alır, sonra siler. |
| `ListPlannedVisitsHandler.cs` | FU09 sayfa sonrasını (toplu okuma, türetme) değiştirir; FU10 yalnız kampanya süzgeci bloğunu siler. |
| `PlannedVisitMapper.cs` | FU09 eşleyiciye alan eklerse FU10 yalnız `p.CampaignId` argümanını siler; konumlu kurucu sırası derleyiciyle doğrulanır. |
| Testler | FU09'un `Row_json_properties_are_today_plus_two` testi `campaignId`'yi bugünkü küme içinde bekler (FU09 AC-16); FU10 o beklentiden `campaignId`'yi çıkarır (AC-19). `The_mobile_planned_visit_contract_only_gains_trailing_fields` FU09'un liste satırına alan eklemesiyle de değişir; FU10 o günkü hâli üzerine yalnız kendi silmelerini işler (AC-12). |
| Denetim defteri | FU08 / FU06 / FU09 defterden satır siler; FU10 deftere dokunmaz — sıra bozulsa da defter çakışması doğmaz. |
| DL-3 ve öteki dilimler | DL-3 ayrı daldır ve en acil dilimdir (mobil ekip 10 Ocak'a hazırlanıyor); DL-1'i ve DL-2'yi beklemez, onlar da onu dağıtım için beklemez. Tek bağ testtedir: §17.5 DL-3'ün eylemini ve kökünü sayar, bu yüzden DL-1 birleşirken DL-3 main'de ya da aynı birleşmede olmalıdır. FU06, FU09 ve FU11 ile ortak dosyası yoktur; FU08 ile olası ortak dosyalar CRM `VisitPlanningController.cs` (ikisi de yalnız eylem ekler) ve Web `VisitPlanningController.cs`'tir; ikinci birleşen çakışmayı çözer. K-FU10-7'nin gerekçesi (aynı liste DTO'su) onda yoktur. FU09'dan önce birleşir ve dağıtılır (K-FU10-17). Kod izni, onay satırından sonra sahibin ayrı kararıdır. |
| `crm.territory.read`'in rolden kaldırılması | Sıra: (1) DL-3 canlıda — CRM önce ya da Web'le birlikte; (2) yeni ucu okuyan mobil sürüm telefonlarda, asgari sürüm olarak; (3) Planlı Ziyaret formunun saklı yolculuğu silmesi giderilmiş (WP-VW-W4-FIX-j canlıda; §3.5, §20) ve onay / tercih kartının yetkisiz kullanıcıda çizilmemesi canlıda (K-FU10-20); (4) ancak sonra anahtar temsilci rolünden kalkar. DL-1 ve DL-2 bu sırayı beklemez, testleri anahtarı taşımayan token'la koşar. |
| Ara dönem riski | Anahtar rolde durdukça temsilci kampanya, sıklık politikası, strateji şablonu, segment ve kapasite uçlarını doğrudan okuyabilir. DL-1 canlıya çıksa bile bu yol açık kalır; ARCH GATE ancak 4. adımla tamamlanır. Anahtar bugün rolde değilse risk yoktur, ama temsilci DL-3'e kadar yeni plan açamaz. Canlı rol ölçülmedi. |
| MOD-0155-FU11 (`ready-for-dev`, dal `docs/crm/mod0155-fu11-pack-01`) | Sıra bağı yok: FU11 bu sıradan bağımsızdır; **ikinci birleşen metin çakışmasını çözer** (FU11 paketi §7 aynı kuralı yazar). FU10'un da değiştirdiği ortak dosyalar: `VisitPlanningModels.cs` (FU10 `PlanningSessionDto`'dan iki alan siler, FU11 aynı türe alan ekler), `PlanningSessionQueryHandlers.cs` (FU10 yalnız `GeneratePlanPreviewHandler`), `PlannedVisitContract.cs` (FU10 süzgeç listesi, FU11 `PlannedVisitContractDto` eki), `VisitPlanning/details.js` (FU10 `saveTargets` gövdesi, FU11 "bugün"ün kaynağı). `SubmitVisitReportHandler.cs`'i yalnız FU11 değiştirir; FU10 dokunmaz, AC-6 ve AC-7 onun yolundan geçer. Konumlu kurucu sırasını derleyici yakalar; FU11 önce birleşirse AC-12'nin beklediği şekil o günkü hâlden türetilir. |
| Web / CRM dağıtım sırası (paket yorumu, §19) | DL-2 (Web sıklık kartı) CRM'den ÖNCE ya da onunla birlikte çıkar. Yeni Web eski CRM ile sorunsuzdur (sayı ve dönem çizilir, ad çizilmez); eski Web yeni CRM ile ziyaret sayısını ve dönemi kaybeder. |
| Mobil sürüm (CT-APR-02 F-6) | Cihan "hata verir" derse: asgari / zorunlu mobil sürüm yayımlanır → sonra FU10 CRM'e dağıtılır. Birleşme main'e girebilir, ama CRM dağıtımı mobil sürümü bekler; CRM'de istemci sürümü kapısı yok (§13). |

## 19. Implementation Notes / Decisions

- **Kilitli sahip kararları (Beste; K-FU10-1…10 2026-12-08, K-FU10-11…13 2026-12-25, K-FU10-14 ve K-FU10-16…K-FU10-19 2026-12-26, K-FU10-20 ve K-FU10-21 2026-12-28; karar kaydı `docs/records/decisions/2026-12/mod0155-fu10-owner-decisions-01.md`):**

  | Kimlik | Karar (özet) | Pakette |
  |---|---|---|
  | K-FU10-1 | sunucu herkes için çıkarır; saklama / türetme / denetim / erteleme kopyası aynen | §1, §3.3, AC-7, AC-8 |
  | K-FU10-2 | üç kimlik: liste, ayrıntı üst düzey, `Selection`, `Content.StrategyTemplateId`, `PlanningSessionDto` | §3.1, §4.1, AC-1…AC-6 |
  | K-FU10-3 | `?campaignId=` kalkar | §3.2, §4.2, AC-9, AC-10 |
  | K-FU10-4 | anahtar JSON'dan çıkar; anahtar-ve-değer testi; mobil not + Cihan sorusu | §4.1, AC-1…AC-6, Mobil notu |
  | K-FU10-5 | içerik yolculuğu ve aşama alanları kapsam dışı | §2, AC-4 |
  | K-FU10-6 | `crm.territory.read` yedeği MOD-0165-FU-RBAC takibi | §2, §20 |
  | K-FU10-7 | sahip Beste; birleşme FU09'dan sonra | §5, §18 |
  | K-FU10-8 | `visit-content/preview` `StrategyTemplateId`'si kapsam dışı; `crm.visit-content.preview` temsilciye verilmez (rol belgesi satırı PR #521, 76cb075b0); takip | §2, §18, §20 |
  | K-FU10-9 | Knowledge içerik liste + ayrıntı ucu (`crm.knowledge.read`) `CampaignId` / `SegmentId` ve `?campaignId=` FU10 dışında; ayrı MOD-0162 takip paketi: `crm.knowledge.manage` taşımayan çağırana iki alan çıkar, süzgeç yok sayılır | §2, §17.3 (kök değil), §18, §20 |
  | K-FU10-10 | FU01'in eksik dört yeri §1.1'e; not kuralının yerine K-FU10-21 geçti | §1.1, §18 |
  | K-FU10-11 | segment adı yalnız bilgi rozeti (`SegmentBadges`, `WorkspaceVisitDto.Badges`; K-4 teyidi); kimlik yok, seçim yok, süzme yok | §1, §2, §17.3 |
  | K-FU10-12 | ayrıntının `frequency` bloğundan politika kodu, adı, seçim gerekçesi ve iki neden kodu çıkar; saklama aynen | §2, §3.1, §3.3, §4.1, §11, AC-20, AC-21, Mobil notu |
  | K-FU10-13 | hiç kullanılmayan `planned_visit_campaign_not_found` kodu ve çağrısız denetim kaldırılır; K-FU10-12'nin neden kodları da temsilciden gizlenir | §1.1, §2, §3.2, §3.3, R-13, R-14, AC-20, AC-23, S-35 |
  | K-FU10-14 | plan önizlemesindeki oyunla ilgili neden kodları temsilciden gizlenir; üç kod nötr koda çevrilir | §1.2, §3.4, R-15…R-17, AC-24, AC-25, Mobil notu 7 |
  | K-FU10-16 | Planlı Ziyaret ayrıntısındaki "Strategy" sözcüğü temsilciden gizlenir; ayrı küçük iş, FU10'u bekletmez | §2, §20 |
  | K-FU10-17 | DL-3 FU09'u beklemeden birleşir ve canlıya çıkar | §18 |
  | K-FU10-18 | temsilci şimdilik bütün ülkelerin dönemlerini görür; daraltma ayrı iş | §3.5, §20, AC-27 |
  | K-FU10-19 | Ziyaret Planlama'nın ülke alanı kalkar (yönetici dahil); seçenek "ad (kod)" | §3.5, §11, AC-30 |
  | K-FU10-20 | onay / tercih kartı, okuma yetkisi olmayan kullanıcıda hiç çizilmez; ayrı iş, FU10'u bekletmez | §18, §20 |
  | K-FU10-21 | FU01, FU04 ve FU05 paketlerine geri işaret notu eklenmez; üç paket değişmez | §1.1, §1.2, §5, §18 |

- **CT uygulaması (sahip kararı değil):** K-FU10-15 (2026-12-26) — temsilci plan dönemlerini mevcut `crm.visit-plan.read` ile dar
  bir uçtan okur; mevcut dönem uçlarının anahtarı değişmez; kampanya, segment ve politika uçları açılmaz (§3.5, DL-3, AC-26…AC-31).

- **Bağımsız inceleme sonrası tur (CT-APR-02 kaydı `docs/records/reviews/MOD-0155-FU10/2026-12-08-a0666289.md`, sürüm
  a0666289, KOŞULLU) — bulgu → kapanış:**

  | Bulgu | Önem | Kapanış | Pakette |
  |---|---|---|---|
  | F-1 | ORTA | K-FU10-9: gerekçeli kapsam dışı + MOD-0162 takip paketi | §2, §6, §17.3, §18, §20 |
  | F-2 | ORTA | kök listesi 6 → 35 tür (takvim / workspace, oturum listesi, yürütme, sunum, rapor, bildirim); ad deseni yerine sözcük kuralı + tür adı denetimi; kapalı istisna listesi (bir satır); S-24…S-27 | AC-11, §17.1, §17.3 |
  | F-3 | DÜŞÜK | sıklık politikası uçları kapsam dışı satırı; MOD-0165-FU-RBAC takibine katıldı; rol belgesi gerekçesini CT günceller | §2, §6, §20 |
  | F-4 | DÜŞÜK | K-FU10-10: §1.1'e dört yer; `ready-for-dev` şartı ve not metni; Repo Scope'a FU01 satırı (not kısmı 2026-12-28'de K-FU10-21 ile kalktı) | §1.1, §5, §18 |
  | F-5 | DÜŞÜK | `crm.visit-content.preview` satırının atfı PR #508 → PR #521 (76cb075b0) | §2, §18, §19, §20, Handoff |
  | F-6 | DÜŞÜK | eski kurulum riski: asgari / zorunlu mobil sürüm CRM dağıtımından önce; `null` anahtar seçeneği değerlendirildi, seçilmedi | §13, §18, Mobil notu 6 |

- **Tur 2 (CT-APR-02 kaydı `docs/records/reviews/MOD-0155-FU10/2026-12-25-5020aa12.md`, sürüm 5020aa12, KOŞULLU) —
  bulgu → kapanış:**

  | Bulgu | Önem | Kapanış | Pakette |
  |---|---|---|---|
  | F-1 | ORTA | K-FU10-12: sıklık bloğundan üç alan ve iki neden kodu çıkar; paket yorumu olarak Web kartı sayıya bağlanır ve dağıtım sırası yazılır | §1, §2, §3.1, §3.3, §4.1 (R-10…R-13), §7, §11, §13, §18, AC-17, AC-20, AC-21, S-21, S-28…S-32, Mobil notu |
  | F-2 | ORTA | K-FU10-11: §1 ve §2 "kimlik ve seçim yok, bilgi rozeti var"; istisnanın dayanağı K-4 ve K-FU10-11 | §1, §2, §17.3, §18 |
  | F-3 | ORTA | kök listesi 35 → 39: incelemenin üç türü ve ölçümde çıkan dördüncüsü (`ShelfPhotoDto`, `VisitReportController.cs:151`); üretim denetleyicilerini yansımayla sayan test | §17.3, §17.4, AC-11, AC-22, S-27, S-33, S-34 |
  | F-4 | DÜŞÜK | ön siparişin fiyat segmenti gerekçeli kapsam dışı; doldurulmadan önce görünürlük kararı | §2, §20 |
  | F-5 | DÜŞÜK | birleşme izi ve bütün satır atıfları b0b6c0e02'den yeniden ölçüldü | başlık bandı, aşağıdaki madde, atıf satırları |
  | F-6 | DÜŞÜK | §1'e kapının Knowledge okumasını kapsamadığı yazıldı; backlog yönü tur 3 F-12 ile tamamlandı | §1, §20, Handoff |
  | F-7 | DÜŞÜK | `Strategy` / `Strategies` tek başına yakalanır; istisna gerekmedi (157 tür tarandı) | AC-11, §17.3, S-36 |
  | F-8 | DÜŞÜK | K-FU10-13 (sahip kararı, 2026-12-25): kod ve çağrısız denetim kaldırılır | §1.1, §2, §3.2, §3.3, R-14, AC-23, S-35 |

- **Tur 3 (CT-APR-02 kaydı `docs/records/reviews/MOD-0155-FU10/2026-12-26-4ad3996c.md`, sürüm 4ad3996c, KOŞULLU) —
  bulgu → kapanış:**

  | Bulgu | Önem | Kapanış | Pakette |
  |---|---|---|---|
  | F-9 | ORTA | K-FU10-14 (sahip kararı, 2026-12-26): üç kod yanıt sınırında nötr koda çevrilir; ad kapısının okumadığı değerler için ayrı değer kapısı; başka temsilci yanıtında aynı değer yok (ölçüldü) | §1, §1.2, §2, §3.4, §4.1 (R-15…R-17), §13, §14, AC-13…AC-15, AC-24, AC-25, S-37…S-41, Mobil notu 7 |
  | F-10 | DÜŞÜK | Web kartının sayıya bağlanması ve dağıtım sırası K-FU10-12'nin metni değil, paket yorumudur; aşağıdaki listeye yazıldı, kimlik atıfları düzeltildi | §2, §7, §11, §18, §19 |
  | F-11 | DÜŞÜK | dört eski ifade düzeltildi; yazma yolundaki çağrısız denetimin kaldırılması §21'de | §5, §18, §19, §21 |
  | F-12 | DÜŞÜK | backlog satırının metni, sahibi ve hedef tarihi §20'de; satır ana dala giden ayrı belge PR'ında açılacak | §20, Handoff |
  | F-13 | DÜŞÜK | FU11 kardeş listesinde, bağımlılıklarda ve birleşme tablosunda; "ikinci birleşen çözer" kuralı yazıldı | künye, §7, §18 |
  | F-14 | DÜŞÜK | test listeleri paket dosyasından okur; testin kendi kopyasını kıran sabotajlar üretim kodunu kıranlarla değişti | §17.3, §17.4, §17.5, AC-11, AC-22, S-26, S-27, S-34 |

- **Birleşme izi (b0b6c0e02'de ölçüldü).** Paketin bütün commit'leri main'de: 20324f8a2 PR #514 (cbc9db603, 2026-12-08);
  15b555ad4, 564b75948 ve 6772cac85 PR #522 (f5f036a9f, 2026-12-10). Rol belgesindeki `crm.territory.read` satırı PR #508
  (d26be4e9c), `crm.visit-content.preview` satırı PR #521 (76cb075b0, birleştirme a728bdab6, 2026-12-09) ile main'de. FU08,
  MOD-0162-FU06 ve FU09 main'de yalnız `draft` paket olarak var, kodları yok. CT-APR-01 satırı main'e giren paketin
  SHA-256'sıyla eşleşmelidir.

- **Tur 4 (CT-APR-02 kaydı `docs/records/reviews/MOD-0155-FU10/2026-12-28-307540ab.md`, sürüm 307540ab, KOŞULLU) — bulgu → kapanış:**

  | Bulgu | Önem | Kapanış | Pakette |
  |---|---|---|---|
  | F-15 | ORTA | iki eksik satır eklendi; kartın geleceği K-FU10-20 (o gün açıktı, 2026-12-28'de kapandı; yalnız anahtarın kalkmasını bekletir) | §3.5, §18, §20 |
  | F-16 | ORTA | DL-1 kod kapısı: sayım üç paket main'e girince yenilenir, yeni sürüm ve yeni onayla | §18, Handoff |
  | F-17 | DÜŞÜK | AC-11'deki sayı 40 | AC-11 |
  | F-18 | DÜŞÜK | Handoff K-FU10-17'ye göre | Handoff |
  | F-19 | DÜŞÜK | kendiliğinden seçim yalnız tek güncel dönemde; boş seçenek; ipucu gizlenir | §11, AC-30, S-49 |
  | F-20 | DÜŞÜK | FU08 ile ortak dosya yazıldı | §18 |
  | F-21 | DÜŞÜK | mobil notun 8. maddesi paketle eşitlendi | mobil not dosyası |
  | F-22 | DÜŞÜK | backlog satırı ayrı belge PR'ında (sahip Beste); BL numarası o PR'da verilir | §20 |

- **Tur 5 (CT-APR-02 kaydı `docs/records/reviews/MOD-0155-FU10/2026-12-28-0704ad6b.md`, sürüm 0704ad6b, KOŞULLU) — bulgu → kapanış:**

  | Bulgu | Önem | Kapanış | Pakette |
  |---|---|---|---|
  | F-23 | DÜŞÜK | açık kalır: belge PR'ı sahibin gönderme iznini bekler; BL numarası o PR'da verilip §20'ye yazılır (sahip Beste, 2027-01-15). Kod dilimi beklemez | §20 |
  | F-24 | DÜŞÜK | anahtarın kalkma koşulu dört yerde aynı; K-FU10-20 künyede ve listede | §7, §18, Handoff |
  | F-25 | DÜŞÜK | FIX-k'nin iki test dosyası koşullu olarak listede | §5 |
  | F-26 | DÜŞÜK | FU08 ile olası ortak dosyalar yazıldı | §18 |
  | F-27 | DÜŞÜK | DL-1 kod kapısı ve birleşme sırası dilim satırlarında, onay geçişi yazıldı | Teslim dilimleri, §18 |

- **İnceleme tur 6 (`docs/records/reviews/MOD-0155-FU10/2026-12-28-e5518c94.md`, sürüm e5518c94, KOŞULLU) — bulgu → kapanış:**

  | Bulgu | Önem | Kapanış | Yer |
  |---|---|---|---|
  | F-28 | DÜŞÜK | kartın bakacağı anahtar yazıldı: CRM ucunun kabul ettiği | §20 |
  | F-29 | DÜŞÜK | K-FU10-20 kilitli kararlar tablosuna ve karar kaydının başına eklendi | §19, karar kaydı |
  | F-30 | DÜŞÜK | saklı yolculuk işi kimliği ve durumuyla yazıldı (WP-VW-W4-FIX-j) | §20 |
  | F-31 | DÜŞÜK | FU08 ortak dosya listesi düzeltildi | §18 |

- **İnceleme tur 7 (`docs/records/reviews/MOD-0155-FU10/2026-12-28-9a2e549d.md`, sürüm 9a2e549d, UYGUN) — bulgu → kapanış:**

  | Bulgu | Önem | Kapanış | Yer |
  |---|---|---|---|
  | F-32 | DÜŞÜK | FU08 ortak dosya listesine CRM testi `VisitPlanning/VisitPlanningTests.cs` eklendi | §18 |

- **İnceleme tur 8 (`docs/records/reviews/MOD-0155-FU10/2026-12-28-85705c32.md`, sürüm 85705c32, KOŞULLU) — bulgu → kapanış:**

  | Bulgu | Önem | Kapanış | Yer |
  |---|---|---|---|
  | F-33 | ORTA | Paket, FU01, FU04 ve FU05'e hiç dokunmayan yeni dala alındı (`docs/crm/mod0155-fu10-pack-03`); üç paketin `check` çıkışı bu dalda ölçülür | dal geçmişi |
  | F-34 | DÜŞÜK | İki cümle sahibin ayrı kod iznini yazar | §18 |
  | F-35 | DÜŞÜK | FU11 satırlarından commit kaldırıldı, dal adı kaldı | §7, §18 |
  | F-36 | DÜŞÜK | Eski onayın neye bağlı olduğu düzeltildi | §1.1 |

- **Paketin doldurduğu boşluklar (paket yorumu, sahip kararı değil — inceleme bunları denetlemeli):**
  - `?campaignId=` için yok sayma (400 değil) — §4.2 gerekçesi; sahip "önerin gibi" dedi, öneri bu yöndeydi.
  - Web yankısının **silinmesi** (zararsız olduğu belgelenip bırakılması yerine) — §11 gerekçesi.
  - `PlannedVisitSupportedFilters` sınıf yorumunun düzeltilmesi — yorum bugün de davranışla çelişiyor.
  - Oturumun `Provenance` bloğu bugün yanıtta yok; yine de G8…G10 tohumlanır ki gelecekte açılması kırmızı olsun.
  - Mimari kapı (inceleme sonrası): sözcük kuralı (`Campaign` / `Segment` / `Play` / `Strategy`, tekil ve
    çoğul, alt dize değil), tür adı denetimi, 40 köklü kapalı liste, bir satırlık kapalı istisna listesi (§17.3). Kök
    seçimi paket yorumudur (temsilci rol belgesindeki anahtarlarla açılan ziyaret ailesi uçları); inceleme denetlemeli.
  - Eylem sayımının biçimi (§17.4): yedi ziyaret denetleyicisinde eylem düzeyi, ötekilerde denetleyici düzeyi dışlama;
    `[HasPermission]` taşımayan eylemlerin de sayılması.
  - `consent.selectionReason` kalır: K-FU10-12 yalnız `frequency` bloğunu anar; onay gerekçesi kampanya bilgisi değildir.
  - **Web sıklık kartının ziyaret sayısına bağlanması (tur 3 F-10).** K-FU10-12 yalnız yanıt alanlarını ve saklamayı söyler.
    Kart bugün sayıyı ve dönemi yalnız politika adı doluyken çizer (`PlannedVisits/Details.cshtml:207-211`); ad yanıttan
    çıkınca kalan bilgi de kaybolurdu.
  - **DL-2'nin CRM'den önce ya da onunla birlikte dağıtılması (tur 3 F-10).** Aynı nedenin sonucu; karar kaydında yazmaz.
  - **K-FU10-14'ün biçimi:** üç nötr kodun adı; çevirinin motorda değil yanıt sınırında (`GeneratePlanPreviewHandler`)
    yapılması; `multiple-plays`'in silinmeyip `content_selected_by_rule`'a çevrilmesi.
  - **K-FU10-15'in biçimi:** yol ve sınıf adları; parametresiz tek liste; altı alan ve `selector` ile aynı adlar; yıl ve sıra
    numarasının dönmemesi; bütün durumların ve kapsamların dönmesi (oturum bugün hepsini kabul eder).
  - **DL-3'ün Web tarafı** (ülke alanının kalkması ve kodun görünmesi sahip kararıdır, K-FU10-19): bugünü birden çok dönem
    kapsıyorsa ya da hiçbiri kapsamıyorsa seçimin temsilciye bırakılması (bugün ilki seçili gelir, başka ülkenin dönemi olabilir).
  - `content_split_unresolved` çevrilmez: adı oyun ya da strateji söylemez, ama yalnız ürün satırı olmayan bir oyunda üretilir
    (`VisitContentSequenceResolver.cs:83`). Yani `no-content` ile `no-journey` arasındaki ayrım yanıtta kalır, nedeni yazmaz.
- **Araştırmadan sapmalar (yeniden ölçüm):** `MergeSelection` yöntemi `PlanningSessionCommandHandlers.cs:332`'de başlar
  (araştırma `:337` — o satır yöntemin içinde mevcut değerleri geçiren satır); oturum oluşturmanın istek değerini yok
  saydığı yorum ve çağrı `PlanningSessionCommandHandlers.cs:106-109` (araştırma `:109` — çağrının son satırı). Öteki
  atıflar aynı.
- **Ölçülen ek bulgular:**
  - `SelectionReason`'ın politika kodunu taşıdığı doğrulandı: iki dal da metne `{selected.PolicyCode}` yazar
    (`VisitFrequencyResolveEngine.cs:285-287`); politika bulunamazsa metin sabittir (`VisitFrequencyResolveEngine.cs:72`).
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
  açılır. Bugün anahtar rol belgesinde "temsilciye verilmeyecek" satırında (PR #521, 76cb075b0).
- **Ayrı iş — onay / tercih kartının gizlenmesi (K-FU10-20; sahip kararı, 2026-12-28).** Sahip: Beste. Kart, onay ve tercih okuma yetkisi
  olmayan kullanıcıda Müşteri ve Kişi ayrıntısında hiç çizilmez; "yetkiniz yok" uyarısı da çıkmaz. Yetkisi olan için değişmez.
  Koşul, CRM okuma uçlarının o gün gerçekten kabul ettiği anahtardır (bugün `crm.territory.read`; `ConsentsController.cs:49`,
  `PreferencesController.cs:35`). `crm.consent.read` tek başına kartı çizdirmez: Web'in bugünkü kalıbı onu da kabul eder, CRM etmez.
  Uçların anahtarı değişirse koşul aynı sürümde değişir.
  `crm.territory.read` temsilciden kalkmadan önce canlıda olur.
- **MOD-0162 takip FU — Knowledge içerik okumasında köken alanları (K-FU10-9).** Kimlik henüz yok; `verify_module_id`
  ön kontrolüyle (MOD-0162 altında FU) açılacak — burada kimlik yazılmaz. Kural: `GET api/crm/knowledge/contents` ve
  `GET api/crm/knowledge/contents/{contentId}` çağıranı `crm.knowledge.manage` taşımıyorsa yanıttan `CampaignId` ve
  `SegmentId` çıkar (anahtar da değer de yok — K-FU10-4 deseni) ve liste ucunun `campaignId` süzgeci yok sayılır
  (K-FU10-3 deseni); `crm.knowledge.manage` taşıyan yazar iki alanı görmeye ve süzmeye devam eder (yönetim formu
  `Views/CRM/Knowledge/_Form.cshtml:345-357`, `Details.cshtml:366-376`). Kapsam ve mimari kapı o pakettedir; FU10'dan
  hemen sonra yazılır. Açık bugün de canlıdır ve FU10 kapanınca sürer (§1).
  **Backlog satırı (tur 3 F-12) — ana dala giden ayrı belge PR'ında açılacak** (`docs/roadmap/backlog/product-backlog.md`; BL
  numarası orada verilir ve bu maddeye yazılır). Sahip: Beste. Hedef tarih: 2027-01-15. Satırın metni:

  ```text
  **Knowledge içerik okuması temsilciye kampanya ve segment kimliği döndürüyor (MOD-0155-FU10 K-FU10-9)**
  DURUM: AÇIK · SAHİP: Beste · HEDEF: 2027-01-15 · KAYNAK: MOD-0155-FU10 §20, inceleme tur 3 F-12
  Bugün: GET api/crm/knowledge/contents ve /{contentId}, crm.knowledge.read taşıyan temsilciye CampaignId ve SegmentId döndürür; liste ucu ?campaignId= süzgecini kabul eder.
  Yapılacak: MOD-0162 altında takip paketi (kimlik verify_module_id ile). crm.knowledge.manage taşımayan çağırana iki alan çıkmaz ve süzgeç yok sayılır; yazar formu değişmez.
  ```
- **Ön sipariş `PreOrderParty.SegmentCode` (tur 2 F-4).** Alanı dolduran iş (MOD-0156 fiyat segmenti / MOD-0168) başlamadan
  önce temsilci görünürlüğü kararı istenir: alan `commercial.pre-orders.read` yanıtında temsilciye görünür (§2).
- MOD-0165-FU-RBAC: kampanya okuma uçlarının `crm.territory.read` yedeğinden `crm.campaign.read`'e geçmesi (K-FU10-6);
  **aynı takibe sıklık politikası okuma uçları katılır (CT-APR-02 F-3):** `contract`, liste, ayrıntı, `analysis` ve
  `resolve` uçlarının `crm.territory.read` yedeğinden `crm.visit-frequency-policy.read` / `.resolve`'a geçmesi
  (`VisitFrequencyPolicyPermissions.cs:12-18`); `resolve`'un `campaignId` / `segmentId` parametrelerinin temsilci için
  anlamı da orada değerlendirilir. Rol belgesindeki `crm.territory.read` satırı bu uçları da anıyor (main).
- Yönetici köken görünümü gerekirse ayrı uç, `crm.campaign.read` ile (K-FU10-1).
- İstek modellerinden (planlı ziyaret, oturum) üç anahtarın kaldırılması — eski istemciler bıraktıktan sonra; ayrı küçük iş.
- **Ayrı iş — temsilcinin yalnız kendi ülkesinin dönemlerini görmesi (K-FU10-18).** Sahip: Beste. Oturum oluşturma da bugün ülkeye
  bakmaz; iş ikisini birlikte ele alır. Kimliği açılırken verilir.
- **Ayrı iş — "Temsilciden `play` / `strategy` değerlerinin gizlenmesi" (K-FU10-16; sahip kararı, 2026-12-26).** Sahip: Beste.
  FU10'u bekletmez, bu paketin hiçbir diliminde değildir; kimliği açılırken verilir. Kapsam, bu değeri temsilciye gösteren her
  nokta (5f2784028'de ölçüldü):
  - **Ekranda "Strategy" sözcüğü:** `PlannedVisits/Details.cshtml:127` (karar buradan doğdu) ve Planlı Ziyaret formunun rozeti
    (`PlannedVisits/form.js:106`, `PlannedVisits/_Form.cshtml:130`); metin yedi dilde aynı (`PlannedVisitsIndex.tr.resx:79`).
    Ziyaret Planlama ekranı `play`'i "önerilen" diye çizer (`VisitPlanningIndex.tr.resx:223-224`), ama ham değeri sayfanın
    `data-source` özniteliğine yazar (`targets.js:144`).
  - **Yanıtta `strategy`:** `GET api/crm/planned-visits/{id}` → `content.contentSource` (`PlannedVisitMapper.cs:106`);
    `GET api/crm/planned-visits/contract` → `vocabularies.contentSources` (`PlannedVisitContract.cs:44`).
  - **Yanıtta `play`:** `GET api/crm/planned-visits/{id}` → `contentItems[].source` (`PlannedVisitMapper.cs:83`);
    `POST api/crm/visit-plan/preview` → ürünlerin `source`'u (`VisitPlanningEngine.cs:431`); `visit-presentation` → slayt `source`'u
    (`VisitPresentationRead.cs:242`, `VisitPresentationRead.cs:270`); `GET api/crm/visit-report/calendar` → planlanan içeriğin
    `source`'u (`GetVisitCalendarHandler.cs:234`). Kaynağı yazılmamış eski kayıt da `play` okunur (`PlannedVisit.cs:291`).
  - **Aynı işte değerlendirilir:** ziyaretin `source` sözlüğündeki `campaign` değeri ve sözleşmenin sınırlama metnindeki kimlik
    adları.
  - **Kilit:** Web, `source = play` olan ürünü önerilen sayıp kilitler (`targets.js:34`, `targets.js:101`); bu işte yanıttaki
    `play` nötr bir değerle değişir ve Web'in kilit koşulu aynı sürümde o değere geçer, yoksa önerilen ürünlerin kilidi açılır.
- **İçerik yolculuğu seçimi `crm.territory.read` istiyor (§3.5, 4. ve 5. satır).** Anahtar temsilci rolünden kalkmadan önce iki
  sorun ele alınır: (a) Planlı Ziyaret formu yolculuk listesini okuyamazsa saklı yolculuğu ve aşamayı kayıtta siler — en küçük
  çözüm, listeyi okuyamayan formun saklı değeri korumasıdır; WP-VW-W4-FIX-j (Beste onayı 2026-12-27), ana dala ve canlıya girmesi bekleniyor; (b) temsilciye
  `crm.knowledge.content-engagement-journey.read` verilmez (Beste, 2026-12-26); sonucu olarak temsilci bu formda yolculuk
  seçemez, saklı olan korunur. Sahip: Beste. FU10 bu iki ucu açmaz ve formu değiştirmez.

## 21. Audited Events (Denetlenen Olaylar)

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`
tablosunda `crm-merkezi-iletim | b | işaret | ICentralAuditDeclaration` kabul edilmiş (`Diten.CrmService.md:18`). Engel yok.

**Yeni yazma komutu YOK; davranışı değişen yazma komutu YOK.** FU10'un değiştirdiği davranış yalnız okumadadır: dört sorgu
yanıtı (liste, ayrıntı, oturum ayrıntısı, plan önizlemesi), bir sorgu parametresi ve sözleşmenin iki listesi
(`supportedFilters`, `errorCodes`); DL-3 bir okuma sorgusu ekler (`GetVisitPlanCyclePeriodsQuery`, hiçbir şey yazmaz). Yazma yolunda tek kod değişikliği, `PlannedVisitWriteGuards`'tan çağrısız
`ValidateCampaignAsync` denetiminin ve onun kurucu bağımlılığının silinmesidir (K-FU10-13, §3.3): denetimi hiçbir komut
çağırmaz, bu yüzden oluşturma ve güncelleme komutlarının davranışı ve denetim kaydı değişmez. Web'in oturum güncellemesi gövdesi küçülür, ama
`UpdatePlanningSessionSelectionCommand` ve handler'ı değişmez ve sunucu bu üç değeri bugün de yok sayar.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| — (yeni komut yok) | — | — | — | — | — |
| `UpdatePlanningSessionSelectionCommand` (mevcut, dokunulmaz; yalnız Web gövdesi küçülür) | değişmez | PlanningSession | değişmez (defterde borç satırı `Diten.CrmService.md:207`, aynen) | değişmez | — |

**Defter ve test etkisi.** Defterde satır değişmez (eklenen, silinen yok); `AuditTrailStandardTests.cs:68` CRM `Debt`
FU10'dan etkilenmez (birleşme günündeki değer — FU08 / FU06 / FU09 düşürdükten sonraki değer — aynen); `Exceptions: 0`
aynen; yeni iz ve istisna satırı yok (AC-18). Denetim kayıtlarının içeriği de değişmez: köken kimlikleri zaten merkezi
kayda yazılmıyor ve FU10 kayda alan eklemez.

## Mobil notu (mobil ekip — Cihan)

> CRM'den mobil ekibe; FU10 main'e girdiğinde geçerli olur (FU09'dan sonra). O güne kadar bugünkü yanıt sürer.
> 8. madde ayrı dilimdir ve daha önce canlıya çıkabilir; tarihi ayrıca bildirilir.

1. **Kalkan anahtarlar.** Aşağıdaki anahtarlar yanıttan **tamamen** çıkar (değer `null` olarak değil, anahtar olarak yok):
   - `GET api/crm/planned-visits` → `items[].campaignId`
   - `GET api/crm/planned-visits/{id}` → `campaignId`, `selection.segmentId`, `selection.campaignId`,
     `selection.strategyTemplateId`, `content.strategyTemplateId`, `frequency.selectedPolicyCode`,
     `frequency.selectedPolicyName`, `frequency.selectionReason`
   - `GET api/crm/visit-plan/sessions/{id}` → `segmentId`, `campaignId`
   `selection` ve `content` nesneleri kalır; öteki alanları (`selectionMode`, `decidedAt`, `decidedBy`; `journeyId`,
   `stageId`, `stageIndex`, `stageCode`, `contentSource`, `isOverridden`, `journeyDisplayName`, `stageDisplayName`,
   `resolvedAt`) aynen gelir. İçerik yolculuğu ve aşama alanları değişmez. `frequency` nesnesi de kalır
   (`frequencyStatus`, `selectedFrequencyPolicyId`, `frequencyType`, `requiredVisitCount`, `periodType`, `reasonCodes`,
   `resolvedAt`); `reasonCodes` içinde `campaign_context_missing` ve `segment_context_missing` artık gelmez. Politika adını
   gösteriyorsanız yerine durum + ziyaret sayısı + dönemi gösterin. `consent.selectionReason` değişmez.
2. **Android / iOS DTO'ları.** Bu alanlar DTO'larınızda **nullable ve varsayılanlı** olmalı (ör. Kotlin
   `val campaignId: String? = null`); kotlinx.serialization kullanıyorsanız varsayılan değer şarttır, aksi hâlde anahtar
   yokken ayrıştırma hata verir. En temizi alanları DTO'dan silmek: 2026-10-08 raporunuza göre üç kimlik yalnız
   ayrıştırılıyor, gösterilmiyor ve gönderilmiyor (`ANDROID-REPORT-2026-10-08.md:86`); `frequency` alanları için ölçüm yok.
3. **Liste süzgeci.** `?campaignId=` artık süzmez; gönderilirse yok sayılır (400 değil). `GET api/crm/planned-visits/contract`
   `supportedFilters` listesinde artık `campaignId`, `errorCodes` listesinde `planned_visit_campaign_not_found` yok.
4. **İstekler.** Oluşturma / güncelleme ve oturum isteklerinde bu üç anahtarı göndermeyin; gönderilirse bugünkü gibi yok
   sayılır (hata yok).
5. **Sizden istenen teyit (K-FU10-4):** (a) Android'in bugünkü sürümünde 1. maddedeki alanlar nullable ve varsayılanlı mı,
   yoksa anahtar yokken ayrıştırma hatası mı verir? (b) iOS'ta aynı soru. (c) Uygulamalardan biri `?campaignId=` gönderiyor
   mu? (d) `frequency` içindeki üç alandan birini ekranda gösteriyor musunuz? (e) Hafta planı
   önizlemesini çağırıyor ve 7. maddedeki üç eski koda göre dallanıyor musunuz?
   Cevap "hata verir" ise 6. madde uygulanır; sıralamayı birlikte belirleriz.
6. **Cihazda kalan eski sürümler.** Cevap "hata verir" ise yalnız yeni sürümü yayımlamak yetmez: eski sürüm kurulu kalan
   cihazlar FU10 canlıya alındığı gün liste / ayrıntı / oturum ekranında ayrıştırma hatası alır. Bu yüzden:
   (a) alanları nullable + varsayılanlı okuyan (ya da hiç okumayan) sürüm **asgari / zorunlu sürüm** olarak, **FU10'un
   CRM dağıtımından ÖNCE** yayımlanır; (b) uygulama bu sürümün altındaki kurulumları zorunlu güncellemeye yönlendirir
   (zorlama mobil taraftadır); (c) CRM, sizin "asgari sürüm yayımlandı" teyidinizden sonra dağıtılır. Sunucu eski
   kurulumu ayıramaz: CRM'de istemci sürümü kapısı yok — gönderdiğiniz `appVersion` yalnız ziyaret başlatmada cihaz
   kanıtı olarak saklanır, hiçbir uç sürüme göre farklı yanıt vermez. Geçiş döneminde anahtarı `null` değerle tutmayı
   değerlendirdik ve seçmedik: karar (K-FU10-4) anahtarın tamamen çıkmasıdır ve sürüme göre iki yanıt şekli CRM'de
   olmayan bir sürüm kapısı isterdi. Cevap "hata vermez" ise bu madde gerekmez.
7. **Hafta planı önizlemesinin kodları.** `POST api/crm/visit-plan/preview` yanıtında alanlar aynı kalır, üç değer değişir:
   - `content[].contentStatus` ve `scheduled[].contentStatus`: `no-strategy` → `no-content`
   - `content[].reasonCodes[]`: `strategy_not_found` → `content_not_available`; `multiple-plays` → `content_selected_by_rule`
   İlk ikisini "bu ziyaret için hazır içerik yok" diye gösterin; `content_selected_by_rule` bilgi amaçlıdır, göstermeniz
   gerekmez. Öteki kodlar (`no_products`, `resolved`, `no-journey` …) aynen gelir. Eski üç değere göre dallanan kodunuz varsa
   yenilerini ekleyin; tanımadığınız kodu genel bilgi olarak ele alın. 2026-10-08 raporunuza göre Android bu ucu çağırmıyordu
   (`ANDROID-REPORT-2026-10-08.md:25`); iOS için ölçüm yok.
8. **Plan dönemi listesi — yeni uç.** `GET api/crm/visit-plan/cycle-periods`; anahtar `crm.visit-plan.read` (temsilcide var).
   Bugün okuduğunuz `GET api/crm/cycle-periods/selector` temsilcide kapanacak bir anahtar ister. Yeni ucu iki yerde kullanın:
   yeni hafta planı ve performansın dönem seçimi.
   - Yanıt `data.items[]` ve `data.totalCount`. Satır: `cyclePeriodId`, `cycleCode`, `cycleName`, `startDate`, `endDate`,
     `cycleStatus` (`draft`, `active`, `closed`). Adlar, türler ve sıra `selector` ile aynıdır.
   - `year`, `sequenceInYear`, `scopeType`, `scopeRef`, `countryScope`, `legalEntityId`, `businessUnitId` **gelmez**. Parametre yok.
   - Kiracının bütün dönemleri gelir, geçmiş ve kapalı olanlar dahil. Yeni planda bitmiş ve
     `closed` dönemleri siz süzün (sunucu 409 `planning_session_period_not_open` döner, WP-VW-W4-FIX-k); performansta
     hepsini gösterebilirsiniz. Aynı adlı dönemler olabilir, adın yanında kodu da gösterin.
   - **Sizden istenen:** (a) gelmeyen alanlardan birini, özellikle `year` / `sequenceInYear`'ı, kullanıyor musunuz? (b) Yeni
     ucu okuyan sürümün numarası. Sıra: uç canlıya çıkar → sürümünüz telefonlara ulaşır → `crm.territory.read` temsilci
     rolünden kalkar. O günden sonra eski sürüm `selector`'dan 403 alır ve yeni plan açamaz.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | CRM sunucu kapısı — üç okuma ucundan köken kimlikleri, sıklık bloğundan politika kodu / adı / gerekçe ve iki neden kodu, liste süzgeci, sözleşme süzgeç ve hata kodu listesi, plan önizlemesinin nötr kodları ve değer kapısı, mimari kapı testi (40 kök, sözcük + tür adı kuralı, kapalı istisna listesi), temsilci eylem sayımı, şekil testi, kiracı / yetki / fail-closed sabitleme, saklama farklı-çifti, FU09 testi güncellemesi (AC-1…AC-15, AC-18, AC-19, AC-20, AC-22, AC-23, AC-24, AC-25; S-1…S-19, S-22…S-31, S-33…S-41) — çekirdek; **kodu FU08, MOD-0162-FU06 ve MOD-0155-FU09 main'e girip listeler yeni paket sürümünde yenilenmeden ve o sürüm onaylanmadan başlamaz** (§18) | Module Summary, FU01'in geçersiz kılınan maddeleri, FU04 ve FU05'in dış yüzü değişen maddeleri (K-FU10-14), Ownership and Boundaries, Yanıt DTO'ları, Liste süzgeci ve sözleşme, Plan önizlemesinin nötr kodları (K-FU10-14), Kaldırılan yanıt alanları — kapalı tablo, Liste süzgeci kararı, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Mimari kapı — kök türler ve kapalı istisna listesi, Temsilci eylem sayımı — anahtar listesi ve eşleme, Testin paketten okuduğu listeler, Audited Events (Denetlenen Olaylar), Mobil notu (mobil ekip — Cihan) | CT-E2 + mobil ekip teyidi (K-FU10-4) | plan kimliği yok | plan satırı yok |
| DL-2 | Web yankısı ve sıklık kartı — kodu DL-1'i beklemez, birleşmesi MOD-0155-FU09'dan sonradır (K-FU10-7), dağıtımı CRM'den önce ya da onunla birlikte (§18); oturum güncellemesi gövdesinden üç anahtar, Web API modelinden `CampaignId` ve politika adı, sıklık kartının ziyaret sayısına bağlanması, kiracı kabuğu ve metin farkı denetimi (AC-16, AC-17, AC-21; S-20, S-21, S-32) | Frontend File Contract, Layout & Shell Contract, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Temsilcinin plan dönemi okuması (K-FU10-15, CT uygulaması) — `crm.visit-plan.read` ile altı alanlı dönem ucu, Web Ziyaret Planlama'nın ona geçmesi ve ülke alanının kalkması; ayrı dal, öteki dilimleri bekletmez, DL-1'den önce ya da onunla birlikte birleşir (§18) (AC-26…AC-31; S-42…S-50) | Temsilcinin plan dönemi okuması (K-FU10-15), Frontend File Contract, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations, Mobil notu (mobil ekip — Cihan) | CT-E2 + mobil sürüm numarası (rol değişikliğinden önce) | plan kimliği yok | plan satırı yok |

## Handoff

- **Sıradaki adım:** bu sürümün CT-APR-02 incelemesi (yazandan ayrı oturum; önceki sürüm 9a2e549d UYGUN) → CT-APR-01 onay satırı →
  sahibin kod izni.
- **Beste'ye:** K-FU10-1…K-FU10-14 ve K-FU10-16…K-FU10-21 kapalı. K-FU10-15 (DL-3'ün biçimi) CT uygulamasıdır; paket onayıyla kesinleşir. Anahtar rolden kalkmadan önce saklı yolculuk düzeltmesi (FIX-j) ve kartın gizlenmesi (K-FU10-20) canlıda olur (§18, §20). §19'daki "paketin doldurduğu boşluklar" yeniden incelemede denetlenir; itiraz bulgu olarak sahip kararına gelir.
- **İnceleme:** tur 1 (a0666289), tur 2 (5020aa12), tur 3 (4ad3996c), tur 4 (307540ab), tur 5 (0704ad6b) ve tur 6 (e5518c94) KOŞULLU, tur 7 (9a2e549d) UYGUN, tur 8 (85705c32) KOŞULLU; bulguların kapanışı §19 tablolarında; bu sürüm yeniden inceleme
  ister.
- **CT'ye:** MOD-0162 takip paketinin kimliği `verify_module_id` ile (K-FU10-9); backlog satırı §20'deki metin, sahip ve
  tarihle ana dala giden ayrı belge PR'ında (tur 3 F-12); mobil ekibe giden birikmiş notun özet tablosunda 3. satıra (d) ve (e)
  soruları yazıldı, 7. satır (dönem ucu) eklendi ve FU10 bölümü paketle eşitlendi; K-FU10-16 ve K-FU10-20 işlerinin açılması (§20); DL-3, mobil
  sürüm, FIX-j ve kartın gizlenmesi canlıda olunca `crm.territory.read`'in temsilci rolünden kaldırılması (§18).
- **Mobil ekibe:** "Mobil notu" bölümü (K-FU10-12 ile üç anahtar, K-FU10-14 ile üç nötr kod), 5. maddedeki teyit sorusu, 6. maddedeki eski kurulum koşulu ve 8. maddedeki yeni dönem ucu.
- **FU09 sahibine (bilgi):** `The_mobile_planned_visit_contract_only_gains_trailing_fields` FU09'un liste eklemesinde de
  kırılır (§19).
- **Birleşme sırası:** FU08 → MOD-0162-FU06 → FU09 → FU10 (K-FU10-7; §18). DL-3 ayrı dal, FU09'u beklemeden birleşir ve canlıya çıkar (K-FU10-17, sahip kararı). DL-1'in kodu ilk üçü main'de olunca, listeler yenilenmiş paket sürümüyle başlar (§18). FU11 sıradan bağımsız; ikinci birleşen çakışmayı çözer.
- Bu paket kod, commit, push ya da dağıtım izni değildir.
