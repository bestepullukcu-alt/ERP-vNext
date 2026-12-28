---
status: kayıt — sahip kararları alındı (Beste, 2026-12-08, 2026-12-25, 2026-12-26 ve 2026-12-28); K-FU10-15 CT uygulamasıdır, sahip kararı değildir; bu belge yeni karar vermez, alınmış kararları kayda geçirir
decided: 2026-12-08 (K-FU10-1…10), 2026-12-25 (K-FU10-11…13), 2026-12-26 (K-FU10-14, K-FU10-16, K-FU10-17, K-FU10-18, K-FU10-19), 2026-12-28 (K-FU10-20, K-FU10-21)
module: MOD-0155
work_packages: MOD-0155-FU10 (Rep Visit Provenance Gate — temsilci kampanya / oyun kökenini görmez) — `ready-for-dev` (sahip kararı, 2026-12-28: «geçir»); kod izni ayrıdır
decision_ids: K-FU10-1…K-FU10-7 (kapalı, birinci tur), K-FU10-8 (kapalı, ikinci tur), K-FU10-9…K-FU10-10 (kapalı, üçüncü tur) — 2026-12-08; K-FU10-11…K-FU10-13 (kapalı, dördüncü tur) — 2026-12-25; K-FU10-14 ve K-FU10-16 (kapalı, beşinci tur), K-FU10-17…K-FU10-19 (kapalı, altıncı tur) — 2026-12-26; K-FU10-20 (kapalı, yedinci tur), K-FU10-21 (kapalı, sekizinci tur) — 2026-12-28; K-FU10-15 (CT uygulaması, sahip kararı değil) — 2026-12-26
---

# MOD-0155-FU10 — sahip kararları (2026-12-08, 2026-12-25, 2026-12-26, 2026-12-28)

> **Karar sahibi:** commercial-suite sahibi (Beste, K2). Sahip kararı koordinatör (CT) üzerinden iletildi: "hepsi önerin
> gibi" (2026-12-08).
> **Sınır:** Bu kayıt push, PR, birleştirme, kod ya da dağıtım izni değildir. Paket ayrı bağımsız inceleme (CT-APR-02) ve
> ayrı `ready-for-dev` onayı ister.

## Kaynak

- Faz C araştırmasının yan bulgusu (K-FC kaydı "Faz C dışında tutulan bulgu",
  `docs/records/decisions/2026-12/crm-mobile-faz-c-owner-decisions-01.md`, dal `docs/crm/mod0155-fu09-pack-01`): planlı
  ziyaret liste satırı temsilciye `CampaignId` döndürüyor (`PlannedVisitModels.cs:30`).
- Ayrı oturumun salt-okunur araştırması (`origin/main` 108e6137e, 2026-12-08): `CampaignId` ve köken alanları üç okuma
  ucundan dönüyor (planlı ziyaret listesi, ayrıntısı, plan oturumu); takvim ve rapor uçları döndürmüyor; hiçbir Web görünümü
  okumuyor; Android yalnız ayrıştırıyor. Kapı ("temsilci kampanya / oyun görmez, seçmez") onaylı bir pakette yazılı değil;
  onaylı MOD-0155-FU01 alanı form alanı 14, liste süzgeci ve seçim kökeni olarak tanımlıyor.
- CT ölçümü: kampanya okuma uçlarının yedek anahtarı `crm.territory.read` (`CampaignPermissions.cs:22`) main'de yalnız
  yerel 97c5 Admin rolüne tohumlu (`DataSeeder.cs:1435`); temsilci rol belgesi (PR #508) vermiyor.

## Birinci tur (2026-12-08, Beste: yedi sorunun hepsinde öneri)

| Kimlik | Soru | Karar |
|---|---|---|
| K-FU10-1 | Gizleme nerede | **A:** sunucu, temsilciye dönen ziyaret yanıtlarından alanları **herkes için** çıkarır (izne bağlı koşul yok). Veri saklanmaya devam eder; köken, denetim ve erteleme kopyası (`SubmitVisitReportHandler.cs:342`) değişmez. Yöneticinin ileride kökeni görmesi gerekirse ayrı yönetici ucu `crm.campaign.read` ile açılır (bu paket dışı) |
| K-FU10-2 | Kapsam | Üçü birden: `CampaignId`, `SegmentId`, `StrategyTemplateId` — liste satırı, ayrıntının üst düzey alanı, `Selection` içi alanlar, `Content.StrategyTemplateId` ve `PlanningSessionDto` (`CampaignId`, `SegmentId`) |
| K-FU10-3 | `?campaignId=` liste süzgeci | Kaldırılır (temsilci GUID deneyerek kampanya üyeliği çıkaramaz) |
| K-FU10-4 | JSON'dan çıkar mı, `null` mı | Anahtar JSON'dan tamamen çıkar; "anahtar da değer de yanıtta geçmez" testi (FU08 AC-6 deseni). Mobil nota "Android DTO'larında bu alanlar nullable ve varsayılanlı olmalı" maddesi; Cihan'a teyit sorusu |
| K-FU10-5 | İçerik yolculuğu ve aşama alanları | Kapsam dışı (ziyaret sunumu "Doktora göster" içerik zincirine dayanır; FU08 yasağı yalnız Work Center projeksiyonu içindir) |
| K-FU10-6 | Kampanya uçlarındaki `crm.territory.read` yedeği | Şimdi: rol belgesinin "temsilciye verilmeyecek anahtarlar" tablosuna `crm.territory.read` satırı (PR #508, d26be4e9c). Asıl düzeltme (kampanya uçlarının `crm.campaign.read`'e geçmesi) MOD-0165-FU-RBAC takibine yazılır; bu paket dışı |
| K-FU10-7 | Sahip ve onaycı | Beste (commercial-suite, K2). Paket CT döngüsüyle yazılır. Birleşme sırası FU08 → MOD-0162-FU06 → MOD-0155-FU09 → MOD-0155-FU10 (FU09 aynı liste DTO'suna `workStatus` / `reportDeadline` ekliyor) |

## İkinci tur (2026-12-08, Beste: "önerin gibi")

Taslak paket yazılırken ölçülen ek alan.

| Kimlik | Soru | Karar |
|---|---|---|
| K-FU10-8 | `POST api/crm/visit-content/preview` yanıtının üst düzey `StrategyTemplateId`'si (`VisitContentSequenceModels.cs:70`) kapıya girer mi? Uç `crm.visit-content.preview` ister (`VisitContentController.cs:33-34`); anahtar bugün hiçbir role tohumlu değil; Web vekili var, hiçbir Web JS'i çağırmıyor | **FU10 kapsamı dışında kalır.** Rol belgesinin "temsilciye verilmeyecek anahtarlar" tablosuna `crm.visit-content.preview` satırı eklenir (PR #521, 76cb075b0 — #508 birleştikten sonra). Paket §20 takibi: anahtar temsilciye verilecekse alan önce yanıttan çıkarılır (ayrı küçük FU) |

## Üçüncü tur — bağımsız inceleme sonrası (2026-12-08, Beste: "önerin gibi")

Kaynak: CT-APR-02 inceleme kaydı `docs/records/reviews/MOD-0155-FU10/2026-12-08-a0666289.md` (KOŞULLU) — F-1 ve F-4 sahip
kararı istedi; F-2, F-3, F-5, F-6 paket yazarına / CT'ye düşer ("diğerleri de önerin gibi").

| Kimlik | Soru | Karar |
|---|---|---|
| K-FU10-9 (F-1) | Temsilcinin taşıdığı `crm.knowledge.read` ile açılan `GET api/crm/knowledge/contents` (liste ve ayrıntı) `CampaignId` / `SegmentId` döndürüyor ve `?campaignId=` süzgecini kabul ediyor. Aynı okuma Knowledge yönetim formunda (`Views/CRM/Knowledge/_Form.cshtml`, `Details.cshtml`) kullanılıyor; "herkes için çıkar" yazar formunu bozar | **B: FU10 kapsamı dışında; ayrı MOD-0162 takip paketi.** Kural: çağıran `crm.knowledge.manage` taşımıyorsa iki alan Knowledge içerik yanıtlarından çıkar ve `campaignId` süzgeci yok sayılır; yazar alanları görmeye devam eder. FU10 §2'ye gerekçeli kapsam dışı satırı ve §20 takip maddesi yazılır. Açık bugün de mevcut (FU10'un yarattığı değil); takip paketi FU10'dan hemen sonra yazılır |
| K-FU10-10 (F-4) | Aynı katmandaki onaylı FU01'in maddelerini FU10'un geçersiz kılma usulü | FU10 §1.1 tablosuna eksik FU01 yerleri eklenir (frontmatter `form_field_count` :20, SoR satırı :137, "18 > 8" :684, `_Form` "18 alan" :703). **Kural:** FU10 `ready-for-dev` olduğu commit'te FU01'e tek satırlık geri işaret notu konur ("§1.1'deki maddeler MOD-0155-FU10 ile geçersiz — sahip onayı, tarih"); FU01'in öteki maddeleri ve onayı değişmez. **Not kuralının yerine 2026-12-28'de K-FU10-21 geçti** |

## Dördüncü tur — bağımsız inceleme tur 2 sonrası (Beste, 2026-12-25)

Kaynak: CT-APR-02 inceleme kaydı `docs/records/reviews/MOD-0155-FU10/2026-12-25-5020aa12.md` (KOŞULLU) — F-1, F-2 ve F-8 sahip
kararı istedi.

| Kimlik | Karar |
|---|---|
| K-FU10-11 (F-2) | Segment adı temsilciye yalnız bilgi rozeti olarak döner (`SegmentBadges`, `WorkspaceVisitDto.Badges`); K-4 teyit edildi. Temsilci segment kimliğini görmez, segment seçmez ve segmentle süzmez. |
| K-FU10-12 (F-1) | `GET api/crm/planned-visits/{id}` yanıtının `frequency` bloğundan `selectedPolicyCode`, `selectedPolicyName` ve `selectionReason` herkes için çıkar; `reasonCodes` içinden `campaign_context_missing` ve `segment_context_missing` süzülür. Sıklık durumu, politika kimliği, sıklık türü, ziyaret sayısı, dönem, öteki neden kodları ve çözüm zamanı kalır. Saklanan veri değişmez. |
| K-FU10-13 (F-8) | Hiç kullanılmayan `planned_visit_campaign_not_found` kodu ve çağrısız denetim kaldırılır; K-FU10-12'nin neden kodları da temsilciden gizlenir. |

## Beşinci tur — bağımsız inceleme tur 3 sonrası (Beste, 2026-12-26)

Kaynak: CT-APR-02 inceleme kaydı `docs/records/reviews/MOD-0155-FU10/2026-12-26-4ad3996c.md` (KOŞULLU, F-9) ve paketin §20'sindeki
açık soru. Sorular, öneriler ve sahibin sözleri koordinatörün (CT) aktardığı gibi yazıldı.

| Kimlik | Soru | Öneri | Beste'nin sözü | Karar |
|---|---|---|---|---|
| K-FU10-14 (F-9) | «Temsilci, plan önizlemesinde oyunla ilgili neden kodlarını görsün mü? Örnek: "bu doktor için oyun yok".» | gizlensin | «yedi karar da önerin gibi» (birlikte sorulan yedi sorunun hepsi için) | Oyun bilgisi plan önizlemesinde de gizlenir. `POST api/crm/visit-plan/preview` yanıtındaki `no-strategy`, `strategy_not_found` ve `multiple-plays` değerleri nötr kodlara çevrilir. Temsilci "bu ziyaret için hazır içerik yok" bilgisini almaya devam eder. Motorun iç kodları ve saklanan veri değişmez. |
| K-FU10-16 | «Planlı ziyaret ayrıntısında "Strategy" sözcüğü bugün ekranda görünüyor. Temsilciden gizleyelim mi?» | «evet, FU10'u bekletmeyen ayrı küçük bir iş olarak» | «gizleyelim» | "Strategy" sözcüğü temsilciden gizlenir. Ayrı iş olarak açılır, FU10'u bekletmez ve FU10'un hiçbir diliminde değildir. Ölçülen kapsam paketin §20'sindedir. |

K-FU10-14'ün üç nötr kodunun **adı** (`no-content`, `content_not_available`, `content_selected_by_rule`) sahibe sorulmadı; CT
uygulamasıdır.

## CT uygulaması — sahip kararı değildir (2026-12-26)

| Kimlik | CT uygulaması | Dayanak |
|---|---|---|
| K-FU10-15 | Temsilci plan dönemlerini yeni ve dar bir uçtan okur: `GET api/crm/visit-plan/cycle-periods`, mevcut `crm.visit-plan.read` ile. Yeni anahtar yok, mevcut dönem uçlarının anahtarı değişmez. Yanıt yalnız kimlik, kod, ad, başlangıç, bitiş ve durum taşır. Kampanya, segment ve politika uçları temsilciye açılmaz. Paketin ayrı küçük dilimidir (DL-3, §3.5). | `crm.territory.read` temsilciye verilmeyecek anahtarlardandır (K-FU10-6), ama temsilcinin hafta planı açarken okuduğu dönem uçları da bu anahtarı ister. Anahtar kalkınca temsilci mobilde ve Web'de yeni plan açamazdı. |

Bu uygulamadan doğan üç soruyu sahip aynı gün yanıtladı (altıncı tur).

## Altıncı tur — dönem listesinin üç sorusu (Beste, 2026-12-26)

| Kimlik | Soru | Öneri | Beste'nin sözü | Karar |
|---|---|---|---|---|
| K-FU10-17 | «Yeni dönem listesi, mobil ziyaret kuralları paketini (FU09) beklemeden canlıya çıksın mı?» | «evet, Cihan 10 Ocak'a hazırlanıyor» | «evet» | DL-3 FU09'u beklemez. K-FU10-7 sırası DL-1 ve DL-2 için aynen sürer. |
| K-FU10-18 | «Temsilci bugün bütün ülkelerin dönemlerini listede görüyor. Şimdilik böyle kalsın mı?» | «evet, yalnız kendi ülkesini göstermek ayrı bir iş olsun» | «tamam» | Liste daraltılmaz; daraltma ayrı iştir (paket §20). |
| K-FU10-19 | «Yeni listede ülke bilgisi olmadığı için Ziyaret Planlama'daki ülke alanı kalkıyor, yönetici de dönemleri ülkeye göre süzemez. Kabul mü?» | «evet, dönemin yanında kodu da görünecek» | «tamam» | Ülke alanı kalkar; dönem seçeneği "ad (kod)" yazılır. |

## Yedinci tur — onay / tercih kartı (Beste, 2026-12-28)

| Kimlik | Soru | Öneri | Beste'nin sözü | Karar |
|---|---|---|---|---|
| K-FU10-20 | «Temsilcinin geniş bölge yetkisini kaldırınca Müşteri ve Kişi ayrıntısındaki onay / tercih kartı "yetkiniz yok" gösterir. Kartı temsilciden tamamen gizleyelim mi?» | «gizlemek» | «tamam gizleyelim» | Kart, okuma yetkisi olmayan kullanıcıda hiç çizilmez. Ayrı küçük Web işidir (paket §20); `crm.territory.read` temsilci rolünden kalkmadan önce canlıda olur. |

## Sekizinci tur — eski paketlere not (Beste, 2026-12-28)

| Kimlik | Soru | Öneri | Beste'nin sözü | Karar |
|---|---|---|---|---|
| K-FU10-21 | «FU10 için üç eski pakete not eklemekten vazgeçelim mi?» | «evet» | «evet» | FU01, FU04 ve FU05'e not eklenmez, üç dosya değişmez. Neden (ölçüldü, `pack_approval.py check`): tek satır bile üç paketin ana daldaki geçerli onayını düşürüyor, sonradan geri alınsa da; K-FU10-10 ise onayın değişmemesini istiyordu. Değişen maddeler yalnız FU10 §1.1 ve §1.2'de yazılıdır. K-FU10-10'un geri kalanı aynen geçerlidir. |

## Kapının bağlayıcılığı

Kural bugün yalnız iş paketlerinde ve kod yorumlarında yazılı; onaylı MOD-0155-FU01 kampanyayı form alanı, liste süzgeci ve
seçim kökeni olarak tanımlıyor. Yetki sırası gereği (pack > iş paketi) kapı FU10 onaylanınca bağlayıcı olur; FU10, FU01'in
bu maddelerini açıkça geçersiz kılar.

## Paket

- Taslak paket (2026-12-08): `execution/domains/commercial-suite/module-packs/MOD-0155-FU10-rep-visit-provenance-gate.md`
  (FU01'in geçersiz kılınan maddeleri: paket §1.1).
