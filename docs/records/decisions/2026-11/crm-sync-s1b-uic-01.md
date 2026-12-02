---
record_id: CRM-SYNC-S1B-UIC-01
status: kabul — sahip kararı; paket onayı değildir, dağıtım izni değildir
decided: 2026-11-14
decision_owner: Beste
module: MOD-0286 (UI Design System & Page Pattern Governance) + MOD-0156 (Price Lists & Discount Guardrails) + MOD-0168 (Order Capture)
decision_source: CT · commercial-suite oturumu üzerinden iletilen sahip kararları ve sahibin WP-CRM-SYNC-S1B oturumuna doğrudan onayı ("tabana yaz — onaylıyorum", 2026-11-14)
recorded_by: WP-CRM-SYNC-S1B işçisi, dal sync/crm-test-main-2026-11-09
---

# WP-CRM-SYNC-S1B — PR #425 ui-compliance kırmızılarının akıbeti (karar `crm-sync-s1b-uic-01`)

Bağlam: `test/crm-content-visit-e2e` dalına `origin/main` (`6ef2c884b`) birleştirildiğinde `scripts/uic_changed_pages.py --base origin/main`
**34 YENİ KIRMIZI** verdi. Sahibin ilk kararı (2026-11-13) "hepsi düzeltilir, tabana satır eklenmez" idi. İş sırasında 21 madde bir DUR
koşuluna ya da tasarım kararına takıldı; sahip bunları 2026-11-14'te tek tek karara bağladı. Bu kayıt 34 maddenin sonucunu ve ilk karardan
sapılan 13 satırın gerekçesini tutar.

## 1. Kararlar

| # | Konu | Karar | Sahip | Tarih |
|---|---|---|---|---|
| 1 | CI-4 — üç sayfanın ikinci tabloları (`createCrudTable(`) | "Sıra ile düzeltelim": paylaşılan `createList`'e isteğe bağlı kapsam kökü (`root`), sonra üç dosya standart listeye. Paylaşılan bileşen değişikliği bu iş için onaylı | Beste | 2026-11-14 |
| 2 | CI-3 — sunucu dışa aktarma (FxRates, PricingHistory, PricingRules) | "Kırmızıyı düzeltecekse olsun": paket ucu / izni tanımlamıyorsa DUR; üç satır tabana, dışa aktarma MOD-0156 ekiyle gelir (**FU-0156-EXPORT**). Kırmızıyı susturmak için istemci moduna geçilmez | Beste | 2026-11-14 |
| 3 | CI-3 — `window.API` + `personalizationClient` (dört fiyat sayfası) | Seçici yanlış alarmı: tabana; düzeltme seçicide (**FU-0286-UIC-PROXY**) | Beste | 2026-11-14 |
| 4 | CI-3 — `PageDescription` (FxRates, PricingHistory, PricingRules) | Düzelt: modül başına sayfa kaynağı (MOD-0156 §5) | Beste (CT iletisi) | 2026-11-14 |
| 5 | CI-3 — FxRates `Details.cshtml` | Yapılacak, mockup yok: "standart Golden Compact reference'a göre detay sayfası" | Beste | 2026-11-14 |
| 6 | CI-3 — PricingHistory `getAuthHeaders` tanım + kullanım | Seçici yanlış alarmı: tabana; düzeltme seçicide (**FU-0286-UIC-PROXY**) | Beste | 2026-11-14 |
| 7 | CI-3 — PreOrders `_Form` ↔ `Details` bölüm haritası | Düzelt (seçenek 1): ayrıntı sayfası formun kart haritasına ve sırasına hizalanır; yalnız görünüm | Beste | 2026-11-14 |
| — | Tabana yazma | "Tabana yaz — onaylıyorum": 13 satır (madde 2, 3, 6) | Beste | 2026-11-14 |

## 2. 34 maddenin akıbeti

| Kural | Sayfa / dosya | Sayı | Akıbet | Commit |
|---|---|---|---|---|
| CI-11 dil köprüsü | CRM/VisitEvidenceFlags, VisitNotifications, VisitQrCodes; Commercial/FxRates, PreOrders, PriceLists, PricingHistory, PricingRules | 8 | **düzeltildi** — `GetAllStrings(true)` (A deseni), anahtarlar ve öncelik aynı | `5968c01ad` |
| CI-6 satır içi stil | CRM/Accounts `_VisitQrCard`, PotentialThresholds `Index`, VisitEvidenceFlags `Index`, VisitQrCodes `Index` + `Print` | 5 | **düzeltildi** — sınıflara taşındı | `5968c01ad` |
| CI-4 eski tablo fabrikası | CRM/PotentialThresholds `history.js` | 1 | **düzeltildi** — `createList` + kök | `bfd0367cc`, `ac836bed3` |
| CI-4 | CRM/VisitEvidenceFlags `rep-summary.js` | 1 | **düzeltildi** — `createList` + kök | `82b5726db` |
| CI-4 | CRM/VisitEvidenceSettings `settings-tables.js` (2 eşleşme) | 1 | **düzeltildi** — iki `createList`, iki kök | `55ecc6498` |
| CI-3 `PageDescription` | Commercial/FxRates, PricingHistory, PricingRules | 3 | **düzeltildi** — `FxRatesIndex`, `PricingHistoryIndex`, `PricingRulesIndex` (nötr + 7 dil) | `1d8138b77` |
| CI-3 `Details.cshtml` | Commercial/FxRates | 1 | **düzeltildi** — ayrıntı sayfası (mevcut vekilin tekil okuması; yeni backend yok) | `66ede75ea` |
| CI-3 `_Form` ↔ `Details` bölüm haritası | Commercial/PreOrders | 1 | **düzeltildi** — formun 8 kartı, aynı sıra | `6a2305112` |
| CI-3 sunucu dışa aktarma | Commercial/FxRates, PricingHistory, PricingRules | 3 | **tabana** — FU-0156-EXPORT | bu kayıtla |
| CI-3 `window.API` servis tabanı | Commercial/FxRates, PriceLists, PricingHistory, PricingRules | 4 | **tabana** — FU-0286-UIC-PROXY | bu kayıtla |
| CI-3 `personalizationClient` kiracı başlığı | Commercial/FxRates, PriceLists, PricingHistory, PricingRules | 4 | **tabana** — FU-0286-UIC-PROXY | bu kayıtla |
| CI-3 `getAuthHeaders` tanım + kullanım | Commercial/PricingHistory | 2 | **tabana** — FU-0286-UIC-PROXY | bu kayıtla |
| | **Toplam** | **34** | 21 düzeltildi · 13 tabana | |

Sayım notu: CI-6 seçicide 5 satırdır (iş paketi 6 saymıştı); CI-4 3 dosya satırı, 4 eşleşmedir.

Ayrıca seçicinin "kapandı - satır silinmeli" dediği 11 eski CI-3 satırı tabandan silindi (`a830203cd`; CRM/EligibilityPolicies,
KnowledgePaths, VisitFrequencyPolicies, VisitPlanning; SupplyChain/Claims, Returns).

## 3. Tabana yazılan 13 satırın gerekçesi (ölçüm)

- **Sunucu dışa aktarma (3):** üç sayfa da `data_mode: server` (MOD-0156 künyesi `screens`, `_DataTable.cshtml` `DataMode = "server"`).
  Doğrulayıcı (`verify_datatable_page.py`, "Server mode: export declared server-side", BL-452) sunucu modunda `export: { mode: 'server', url }`
  ister. MOD-0156 yalnız `GET /api/commercial/price-lists/export` ucunu ve `commercial.price-lists.export` iznini tanımlar (§14, §15); CRM
  API'de (`PricingControllers.cs`) başka dışa aktarma ucu yoktur. Yeni uç + izin paket eki ister → **FU-0156-EXPORT** (CT yazar; inceleme +
  onay). O gelene kadar bu üç sayfada dosya dışa aktarması kapalıdır ya da yalnız ekrandaki sayfayı yazar.
- **`window.API` + `personalizationClient` (8):** dört sayfa paketin tarif ettiği ortak aynı köken vekilini kullanır
  (`/Commercial/Pricing/api/...`, MOD-0156 §15). Seçici vekil profilini yalnız `const endpoint = '/{Area}/{Module}/api'` kalıbıyla tanır
  (`uses_proxy_endpoint`, sahip kararı UIC-01); bu aile tanınmadığı için doğrulayıcı sayfaları "direct-gateway" profiliyle ölçer ve iki
  kontrol yanlış kırmızı verir. Sayfalar tarayıcıdan servise gitmez. Düzeltme seçicide → **FU-0286-UIC-PROXY**.
- **`getAuthHeaders` (2):** PricingHistory'nin kendi `fetch`'i yoktur; istekleri liste bileşeni atar ve yetki başlıklarını o ekler.
  Kullanılmayan bir yardımcı eklemek yalnız deseni sustururdu. Düzeltme seçicide → **FU-0286-UIC-PROXY**.

## 4. Açılan takipler

| Takip | Ne | Sahip |
|---|---|---|
| **FU-0286-UIC-PROXY** | Seçici / doğrulayıcı: ortak vekil tabanını kullanan sayfa ailesini vekil profili olarak tanımak; kendi `fetch`'i olmayan sayfada `getAuthHeaders` kontrolünü istememek. Kapanınca 10 taban satırı silinir | MOD-0286 (platform-shared-services) |
| **FU-0156-EXPORT** | MOD-0156 eki: kurallar, kurlar ve değişiklik geçmişi için dışa aktarma ucu + izin anahtarı + Web vekil + `export: { mode: 'server', url }`. Kapanınca 3 taban satırı silinir | MOD-0156 (commercial-suite; ek CT'de) |

## 5. Bu işte paylaşılan bileşene ve başka sahiplere değen değişiklikler

- `frontend/Diten.Web/wwwroot/assets/js/diten-datatable.js` — `createList({ root })` (isteğe bağlı kapsam kökü). Kök verilmeyen sayfada
  davranış aynıdır; `createList` çağıran 51 dosyadan yalnız bu işin üç sayfası kök verir
  (`tests/list-factory-two-lists-scope-real-datatables.test.js` listeyi sabitler).
- İkinci tablolar standart listeye geçince: açılışta iki istek (her sunucu modu `createList` gibi) ve kendi `pageKey`'leriyle saklanan
  görünüm okuması (Görünümü Kaydet düğmesi yok).
- `tests/ui-compliance-baseline.tsv` — 11 satır silindi, 13 satır eklendi (yukarıda).
