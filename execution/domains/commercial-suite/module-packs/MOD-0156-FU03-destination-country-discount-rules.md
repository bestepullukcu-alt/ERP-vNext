---
id: MOD-0156-FU03
name: Destination Country In Discount Rules
parent: MOD-0156
parent_name: Price Lists & Discount Guardrails
siblings: MOD-0156-FU04 (Distributor Price Lists) · MOD-0168-FU02 (Distributor As Seller) · MOD-0156-FU02 (merkez bankası kuru — yerel dalda)
domain: commercial-suite
service: Diten.CrmService
frontend: frontend/Diten.Web (mevcut ekranlara alan; yeni ekran yok)
shell: tenant
golden_reference: compact
data_mode: server
screens: PricingRules (liste + form + ayrıntı, mevcut) · Pricing/Trial (mevcut)
entity_base: EntityBase (yeni entity yok; `PricingRule` ve `PreOrder`'a eklemeli alan)
status: draft
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0156-fu03-destination-country-rules
started: 2026-12-25
target: TBD (sahip kararları + CT-APR-02 + ready-for-dev + CT-APR-01 sonrası)
form_field_count: 15
decision_ids: [K-HU-1, K-HU-2, K-HU-3, K-HU-4, K-HU-5]
predecessor: MOD-0156 (kural, onay, değerlendirme) · MOD-0168-FU01 (PR #577)
consumers: MOD-0168 (ön sipariş önizleme ve gönderim) · Web kural ekranları · mobil (yalnız sonuç)
dependencies:
  - MOD-0156 (ana paket — kural kayıt sistemi)
  - MOD-0168 + MOD-0168-FU01 (ön sipariş; PR #577 main'de olmalı — yalnız DL-2 ve DL-3 için)
  - MOD-0149 (Account — eczanenin ülkesi; salt okuma)
  - MOD-0048 (BRD `country` kümesi; salt okuma)
  - MOD-0023 (dört göz onayı; değişmez)
---

# MOD-0156-FU03 — İskonto ve MF kuralında varış ülkesi

> **TASLAK — kod izni vermez.** Sıra: sahip kararları (§18) → CT-APR-02 bağımsız inceleme → `ready-for-dev` sahip kararı →
> aynı SHA'ya CT-APR-01 onay satırı → kod.
>
> **Ne getirir:** iskonto / MF kuralı isteğe bağlı bir varış ülkesi taşır. Aynı ürün için ülkeye özel sınır yazılabilir;
> ülkesi boş kural bugünkü gibi her ülkede geçerlidir.
>
> **Kod kanıtı:** bütün `dosya:satır` atıfları `feature/crm/mod-0168-fu01-pre-order-mobile-hardening` 7d812f90b'den
> (PR #577, main'de değil) okundu, 2026-12-25. Ölçülmeyen yerde "ölçülmedi" yazar.

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0156-FU03 --name "Destination Country In Discount Rules" --parent MOD-0156` | çıkış 0, `OK  MOD-0156-FU03: proven against Blueprint/registry.` | b321fb4b6, 2026-12-25 |
| Numara boş mu | Araç bunu ölçmez (dolu MOD-0156-FU01 için de `OK` verir). Ayrı bakıldı: paket klasöründe bu numara yok; en yeni 120 dal / uzak ref tarandı. FU01 (Cost Model) ve FU02 (merkez bankası kuru) dolu | `git ls-tree`, 2026-12-25 |
| Mükerrer | `--discover "destination country"` → çıkış 0, eşleşme yok; rapor-sha256 `a76ed45ad5e0d92de118548fd3ddf15d190e46f16acce4c4bcf333e324d361ad` | 2026-12-25 |

**Ev kararı.** Kural kaydının sahibi MOD-0156'dır; varış ülkesi kuralın bir ölçütüdür. Kayıt defteri satırı
(`module-id-registry.md`) bu pakette yazılmadı; CT işidir.

## 1. Module Summary

**Amaç.** İhracat yaptığımız için iskonto ve MF sınırı malın gittiği ülkeye göre değişebilmeli.

**Hedef kullanıcı.** Kuralı yazan pazarlama, onaylayan satış operasyonu; saha temsilcisi yalnız sonucu görür.

**Bugün.** Kural anahtarı satan şirketimiz × ürün × segment × dönemdir; ülke yoktur (`PricingRule.cs`). Siparişin
`CountryCode` alanı şirketimizin ülkesidir (`PreOrderCommandHandlers.cs:219`), varış ülkesi değildir.

**Kapsam içi:** kuralda varış ülkesi; en özel kuralın seçimi; kural deneme; siparişin varış ülkesini değerlendirmeye
vermesi; kural listesi, formu, ayrıntısı ve yardım metni.

**Kapsam dışı (adıyla):**

| Konu | Nerede |
|---|---|
| Distribütör fiyat listesi | MOD-0156-FU04 |
| Satan taraf, depo belgesi, e-posta | MOD-0168-FU02 |
| Kural yoksa satışı kapatma (RC-2) | ayrı iş; bu paket dokunmaz (§19 çelişki notu) |
| Sipariş yöneticisi onayı (RC-3) | ayrı iş |
| Çok depolu tek ekran siparişi (RC-6), sipariş takibi (RC-7), gerçek satış (RC-8) | ayrı işler |
| Depo stoğu gösterimi / paylaşımı | ayrı iş |
| Gümrük, ihracat belgesi, ülkeye göre satış yasağı | kapsam dışı |

## 2. Ownership and Boundaries

| Bilgi | Sahip | Bu paketin yaptığı |
|---|---|---|
| Kural, sürüm, onay | MOD-0156 | alan ekler |
| Eczanenin ülkesi | MOD-0149 Account `CountryRef` | okur, yazmaz |
| Ülke kodları | MOD-0048 BRD `country` | doğrular, kopyalamaz |
| Sipariş | MOD-0168 | DL-2'de bir alan ve iki çağrı noktası; `Features/Commercial/PreOrders/**` MOD-0156 §6'da korunur → bu paketin onayı o dokunuşun iznidir (XMC-001; aynı servis, aynı ekip) |

Kural şirketimizin kuralıdır; distribütör kural yazmaz.

## 3. Owned Objects

| Nesne | Değişiklik | Dilim |
|---|---|---|
| `PricingRule` | `DestinationCountryCode` (yeni alan) | DL-1 |
| `RuleSpecificity` | ülke ağırlığı, seçim ve çakışma | DL-1 |
| `EvaluationRequest` | isteğe bağlı `DestinationCountryCode` | DL-1 |
| `PricingRuleInput`, `PricingRuleDto`, liste süzgeci, `PricingTrialInput` | aynı alan | DL-1 |
| `PreOrder` | `DestinationCountryCode` (gönderim anındaki değer) | DL-2 |
| Kural ekranları, kural deneme | alan, kolon, süzgeç | DL-3 |

Yeni komut, koleksiyon, uç, izin anahtarı: **yok**.

## 4. Entity Fields

### 4.1 Kural alanı

| Alan | Tür | Zorunlu | Kural |
|---|---|---|---|
| `DestinationCountryCode` | string? | hayır | iki büyük harf (`CountryCodes.Normalize`); `null` = bütün ülkeler |

- **Oluşturmadan sonra sabittir** — şirket ve ürün gibi (`PricingRuleHandlers.cs:136-139`). Başka ülke için yeni kural
  yazılır. Neden: düzenleme gövdesi kuralı baştan yazar (`PricingRuleValidators.cs:106-115`); alanı bilmeyen eski bir
  istemci göndermezse ülke kuralı sessizce bütün ülkelere açılırdı. Gövdede yoksa kayıtlı değer korunur; başka değer → 400.
- `Copy` (`PricingRuleHandlers.cs:193-207`) alanı taşır: revizyon ve emeklilik sürümleri aynı ülkede kalır.
- Değişiklik günlüğü (`Fields`, `PricingRuleValidators.cs:120-128`) `destinationCountry` satırını kazanır.

### 4.2 Hangi kural uygulanır

- Aday kural: şirket + ürün + etkin + dönem içinde + (`DestinationCountryCode` boş **veya** siparişin varış ülkesine eşit).
- Özgüllük: ülke 4, segment 2, dönem 1; toplam en yüksek olan kazanır. Bugünkü 0–3 değerleri ve aralarındaki sıra değişmez
  (`RuleSpecificity.cs:15-26`).
- Seçilen kural **tek başına** uygulanır; genel kuralın sınırlarıyla birleştirilmez (bugünkü davranış).
- Çakışma (409 `pricing_rule_overlap`): bugünkü ölçütlere ülke eklenir. Ülkesiz kural ile ülkeli kural çakışmaz.
- Sınırlar yüzde ve adet olduğu için liste para biriminden bağımsızdır; distribütör listesiyle de aynı çalışır.

### 4.3 Varış ülkesi (sipariş) — DL-2

- Kaynak K-HU-2'ye bağlıdır; öneri eczanenin `CountryRef` değeri.
- Önizleme (`PreOrderQueryHandlers.cs:189`) ve gönderim (`PreOrderCommandHandlers.cs:445`) aynı yardımcıyı kullanır.
  Önizleme gövdesi `pharmacyAccountId` alanını zaten taşır (`PreOrderModels.cs:18`).
- Gönderimde siparişe yazılır; sonradan değişmez. `CountryCode` alanının anlamı değişmez.

### 4.4 Eski kayıtlar

| Kayıt | Yeni alanı nasıl okur | Taşıma |
|---|---|---|
| mevcut kurallar | `null` = bütün ülkeler, bugünkü sonuç | yok |
| mevcut siparişler | `null`; saklı sonuç ve `RuleSetFingerprint` aynı kalır | yok |
| onaydaki kurallar | `null`; onay akışı aynı | yok |

`RuleSetFingerprint` formülü **değişmez** (`PricingEvaluator.cs:229-234`): seçilen kuralın anahtarı ve sürümü zaten içindedir,
varış ülkesi siparişte ayrı saklanır. Böylece eski parmak izleri karşılaştırılabilir kalır.

### 4.5 İndeks

Yeni indeks yok. Kural okuması şirket + ürün + durumla yapılır (`ix_commercial_pricing_rules_tenant_le_sku_status`,
`DependencyInjection.cs:2424-2427`); ülke bellekte elenir. Ürün başına kural sayısı ölçülmedi.

## 5. Repo Scope

| Yol | Dilim |
|---|---|
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Commercial/PricingRule.cs` | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Repositories/Commercial/IPricingRepositories.cs` (süzgeç) | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Persistence/Repositories/Commercial/PricingRepositories.cs` (süzgeç) | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Commercial/Pricing/Evaluation/`, `Contracts/`, `PricingRules/`, `PricingReasonCodes.cs`, yeni `PricingCountryReference.cs` | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Commercial/PreOrder.cs` ve `Features/Commercial/PreOrders/` içinde `PreOrderContext.cs`, `PreOrderModels.cs`, `PreOrderCommandHandlers.cs`, `PreOrderQueryHandlers.cs` | DL-2 |
| `frontend/Diten.Web/Views/Commercial/PricingRules/`, `Views/Commercial/Pricing/Trial.cshtml`, ilgili JS, `CommercialPricingController.cs`, resx | DL-3 |
| `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/Commercial/` | hepsi |

## 6. Protected Paths

`gateway/**`, `services/Diten.Platform/**`, `services/Diten.MdmService/**`, `_Layout.cshtml`, `.antigravity/**`,
fiyat listesi dosyaları (MOD-0156-FU04), `PreOrders/` altında §5'te sayılmayan her dosya.

## 7. Dependencies

| Bağımlılık | Tür | Durum |
|---|---|---|
| PR #577 (MOD-0168-FU01) main'de | ön koşul, DL-2 ve DL-3 | birleşmedi (2026-12-25) |
| MOD-0156-FU02 (kur paketi) | aynı iki sipariş çağrı noktası, DL-2 | yerel dal; hangisi önce birleşirse öteki onu alır |
| BRD `country` kümesinin kiracıda yayımı | veri | Account ülke doğrulaması aynı kümeyi kullanır (`ContactReferenceValidation.cs:16`); canlı değerler ölçülmedi |
| Denetim izi | var | `crm-merkezi-iletim`, yol b — engel yok |

## 8. Runtime Constraints

- CRM Service 5061; Web Gateway (5000) üzerinden.
- Her okuma ve yazma `TenantId` ile sınırlı; başka kiracının kuralı 404.
- Ülke doğrulaması `PricingCurrencyReference` kalıbıyla: geçersiz → 400, küme okunamıyor → 503, hiçbir şey yazılmaz.
  Karşılaştırma büyük / küçük harfe duyarsızdır (`GatewayReferenceDataValidator.cs:207`); kayıt büyük harfle tutulur.
- `COUNTRY_CODES` kullanılmaz: Account `country` kümesini kullanır, iki küme farklıdır.
- Dört göz onayı, görev ayrılığı ve soft delete aynen.

## 9. Layout & Shell Contract

`shell: tenant`. Değişen görünümler `Layout = "_LayoutTenantShell"` atamasını korur. Yeni görünüm yok. Yetkisiz kullanıcıya
iskelet çizilmez (UAS-001, mevcut davranış).

## 10. Backend File Convention

Pricing özelliğinin bugünkü düzeni korunur: `Commands/`, `Queries/`, `Handlers/CommandHandlers` ve `QueryHandlers` ayrımı ya da
özelliğin mevcut tek-dosya handler'ı; yeni handler açılmaz. İsimlerde `Command` / `Query` soneki handler ve doğrulayıcıda yok.
`Response<T>` zarfı aynen.

## 11. Frontend File Contract

| Ekran | Değişiklik |
|---|---|
| `PricingRules/_Form.cshtml` + `form.js` | "Varış ülkesi" seçimi; boş = "Bütün ülkeler"; düzenlemede kilitli |
| `PricingRules/_DataTable.cshtml`, `_Filter.cshtml`, `index.js` | kolon ve süzgeç; liste ekranı dokunma protokolü (BL-440) uygulanır, sapmalar sahibe sorulur |
| `PricingRules/Details.cshtml` | alan |
| öncelik metinleri (`PricingIndex.cs:34`, `Specificity_0…3`) | ülkeli değerler için `Specificity_4…7`; bugün metni olmayan değer sayı olarak görünür |
| `Pricing/Trial.cshtml` | varış ülkesi seçimi |

Ülke adları referans veriden gelir; ekranda sabit liste yazılmaz. Metinler 7 dil (en, tr, fr, es, zh, ar, ru) + nötr resx = 8 dosya.
Web'de ülke seçimi için bir okuma vekili gerekir; mevcut Account ülke okumasının yeniden kullanılıp kullanılamayacağı ölçülmedi.

## 12. Validation Rules

| Alan | Kural | Yanıt |
|---|---|---|
| `destinationCountryCode` (oluşturma) | boş ya da iki harf | 400 `pricing_request_invalid` |
| aynı | BRD `country` içinde yayımlı | 400 |
| aynı | küme okunamıyor | 503 `pricing_reference_data_unavailable` |
| aynı (DL-2 birleşmeden) | dolu değer kabul edilmez | 400 `pricing_destination_not_enabled` |
| aynı (düzenleme / revizyon) | yok ya da kayıtlı değere eşit | farklıysa 400 |
| deneme `destinationCountryCode` | boş ya da iki harf | 400 |

**Neden DL-1'de yazma kapalı.** Sipariş varış ülkesini DL-2'ye kadar vermez; o güne kadar onaylanan bir ülke kuralı siparişte
sessizce uygulanmazdı. Segment için aynı kapı bugün var (`PricingRuleValidators.cs:28-31`).

## 13. Failure Path to Verify

| Yol | Beklenen |
|---|---|
| aynı şirket + ürün + ülke + kesişen dönem ikinci kural | 409 `pricing_rule_overlap`, onayda da yeniden |
| aynı ürün için biri ülkesiz, biri ülkeli kural | ikisi de etkin olabilir |
| yayımlı olmayan ülke kodu | 400, kayıt yok |
| BRD kapalı | 503, kayıt yok |
| eczanenin ülkesi boş ya da tanınmıyor | K-HU-3; öneri yumuşak bulgu → yönetici onayı |
| başka kiracının kuralı | 404 |
| yetkisiz | 403 |
| eski `expectedVersion` | 409 (mevcut) |
| kuralı yazan kendi onaylıyor | 409 görev ayrılığı (mevcut) |

## 14. Authorization Convention

Yeni izin anahtarı yok. Aktör `tenant_user`; PKS-001. Kural uçları mevcut `commercial.pricing-rules.read` / `.create` / `.update` /
`.submit` / `.publish`; deneme `.read`; sipariş mevcut `commercial.pre-orders.create` / `.submit`.

## 15. Gateway / API Routing Decision

Gateway değişikliği **gereksiz**: `/api/commercial/pricing-rules` ve `/api/commercial/pre-orders` rotaları `{everything}` ile var
(`ocelot.json:3629-3891`). Yeni uç yok.

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Varış ülkesi olmayan bir kural kümesinde değerlendirme sonucu, seçilen kural ve `RuleSetFingerprint` değişiklik öncesiyle birebir aynıdır (S-1).
- [ ] AC-2 (zorunlu) — Aynı ürün için genel ve ülkeli kural varken eşleşen varış ülkesinde yalnız ülkeli kuralın sınırları uygulanır (S-2).
- [ ] AC-3 (zorunlu) — Başka ülkenin kuralı hiçbir siparişe uygulanmaz; genel kural varsa o, yoksa bugünkü "kural yok" sonucu döner (S-3).
- [ ] AC-4 (zorunlu) — Ülkeli kural, dönemli ülkesiz kurala üstün gelir; ülke + dönem yalnız ülkeye üstün gelir (S-4).
- [ ] AC-5 (zorunlu) — Aynı şirket + ürün + ülke + özgüllükte kesişen iki kuralın ikincisi gönderimde ve onayda 409 alır; ülkesiz ile ülkeli kural çakışmaz (S-5).
- [ ] AC-6 (zorunlu) — Düzenleme ve revizyonda alan gönderilmezse kayıtlı ülke korunur; farklı değer 400 alır (S-6).
- [ ] AC-7 (zorunlu) — Revizyon ve emeklilik sürümü ülkeyi taşır (S-7).
- [ ] AC-8 (zorunlu) — BRD'de yayımlı olmayan kod 400, okunamayan küme 503 döner ve iki durumda da kayıt oluşmaz (S-8).
- [ ] AC-9 (zorunlu) — DL-1 tek başına main'deyken ülkeli kural oluşturma 400 `pricing_destination_not_enabled` döner (S-9).
- [ ] AC-10 (zorunlu) — Kural deneme varış ülkesiyle siparişin alacağı sonucu verir ve hiçbir şey kaydetmez (S-10).
- [ ] AC-11 (zorunlu) — Önizleme ile gönderim aynı eczane için aynı varış ülkesini ve aynı kuralı kullanır (S-11).
- [ ] AC-12 (zorunlu) — Gönderilen siparişin varış ülkesi saklanır; eczanenin ülkesi sonradan değişince sipariş değişmez (S-12).
- [ ] AC-13 (zorunlu) — Varış ülkesi bilinmiyorken üründe etkin ülkeli kural varsa K-HU-3'te seçilen davranış uygulanır (S-13).
- [ ] AC-14 (zorunlu) — Başka kiracının ülkeli kuralı değerlendirmeye girmez (gerçek Mongo ile) (S-14).
- [ ] AC-15 (zorunlu) — Değişiklik günlüğü oluşturmada `destinationCountry` değerini gösterir (S-15).
- [ ] AC-16 (zorunlu) — Kural listesi varış ülkesini kolon ve süzgeç olarak gösterir; boş değer "Bütün ülkeler" yazar; form düzenlemede alanı kilitler (S-17).
- [ ] AC-17 (zorunlu) — Yeni metinler 8 resx dosyasında vardır ve `_LayoutTenantShell` ataması korunur (S-18).
- [ ] AC-18 (zorunlu) — Mobil sipariş isteği değişmeden çalışır; yanıta yalnız eklemeli alan gelir (S-16).

## 17. Test Expectations

| No | Sabotaj (üretim kodunda) | Kırmızıya dönen test |
|---|---|---|
| S-1 | Sabotaj: ülkesiz kurala da ülke ağırlığı ver | AC-1 karakterizasyon testi |
| S-2 | Sabotaj: seçimde ülke ağırlığını kaldır | AC-2 |
| S-3 | Sabotaj: adaylıkta ülke eşitliğini kaldır | AC-3 |
| S-4 | Sabotaj: ülke ağırlığını 1 yap | AC-4 |
| S-5 | Sabotaj: `Overlaps` içinden ülkeyi çıkar | AC-5 |
| S-6 | Sabotaj: `Apply` alanı gövdeden yazsın | AC-6 |
| S-7 | Sabotaj: `Copy` içinden alanı çıkar | AC-7 |
| S-8 | Sabotaj: okunamayan kümeyi geçerli say | AC-8 |
| S-9 | Sabotaj: yazma kapısını aç | AC-9 |
| S-10 | Sabotaj: denemede alanı değerlendirmeye verme | AC-10 |
| S-11 | Sabotaj: önizlemede şirket ülkesini ver | AC-11 |
| S-12 | Sabotaj: siparişi okurken ülkeyi eczaneden yeniden oku | AC-12 |
| S-13 | Sabotaj: bilinmeyen ülkeyi sessizce geç | AC-13 |
| S-14 | Sabotaj: kural okumasından kiracı süzgecini çıkar | AC-14 |
| S-15 | Sabotaj: `Fields` satırını sil | AC-15 |
| S-16 | Sabotaj: `PreOrderInput`'a zorunlu alan ekle | AC-18 |
| S-17 | Sabotaj: düzenlemede ülke alanının kilidini ve boş değer metnini kaldır | AC-16 (Diten.Web.Tests) |
| S-18 | Sabotaj: Arapça resx dosyasından bir yeni anahtarı sil | AC-17 (Diten.Web.Tests) |

AC-9 testi DL-2'de bilinçli değişir (kapı açılır); değişiklik dilim raporunda yazılır. Mevcut kural ve değerlendirme testleri
(`PricingEvaluationTests.cs`, `PricingRuleAndFxTests.cs`) değişmeden yeşil kalır. Web için `verify_datatable_page.py` çalıştırılır.

## 18. Ready-for-dev Checklist

- [x] Künye, düzen, doğrulama, hata yolu, yetki, Gateway, denetim bölümleri yazılı.
- [x] Tur gerekiyor mu: tur yok (UXH-001).
- [ ] Aşağıdaki açık kararlar sahipçe verildi.
- [ ] CT-APR-02 bağımsız inceleme.
- [ ] `ready-for-dev` sahip kararı ve aynı SHA'ya CT-APR-01 onay satırı.
- [ ] Kayıt defteri satırı (CT).

### Açık sahip kararları

| No | Soru | Seçenekler ve sonucu | Öneri | Durdurduğu dilim |
|---|---|---|---|---|
| K-HU-1 | Kural neye bağlansın? | (a) yalnız varış ülkesi: en az kural, yazması kolay · (b) yalnız distribütör: ihracat isteğini karşılamaz · (c) ikisi: en esnek, kural sayısı ülke × distribütör kadar artar ve dört göz yükü büyür | (a); gereken yerde distribütör sonra eklemeli olarak gelir | hiçbirini; (b) / (c) ek dilim ister |
| K-HU-2 | Siparişin varış ülkesi nereden gelsin? | (a) eczanenin ülkesi: mal oraya gider · (b) deponun ülkesi: depo seçilmeden bilinmez · (c) temsilci seçer: hata riski, bugünkü "temsilci ülke seçmez" kuralına aykırı | (a) | DL-2 |
| K-HU-3 | Eczanenin ülkesi yoksa ve üründe ülkeli kural varsa? | (a) genel kural sessizce uygulanır: yanlış iskonto görünmez kalır · (b) yumuşak bulgu, sipariş yönetici onayına gider · (c) gönderim durur: eksik veri satışı keser | (b), kod `discount.destination-unknown` | DL-2 |
| K-HU-4 | İskontonun ve bedava malın maliyetini kim taşır? | (a) biz: kural bizim olduğu için en yalın · (b) distribütör: onun kabulü gerekir · (c) paylaşım: oran ve mutabakat kaydı ister | (a); sistem tutarı gösterir, paylaşım hesaplamaz; mutabakat gerçek satış işine (RC-8) kalır | hiçbirini |
| K-HU-5 | Ekran için mockup gerekli mi? | (a) mevcut forma ve listeye alan, mockup yok · (b) önce mockup | (a) | DL-3 |

## 19. Implementation Notes

- **Plan satırı verilmedi.** Bu paket istenirken plan yetenek kimliği ve plan MVP'si iletilmedi; dilim tablosu bu yüzden
  "plan kimliği yok / plan satırı yok" yazar.
- `EvaluationRequest` iki paketin ortak sözleşmesidir (MOD-0156 §4.6.1, MOD-0168 §4.2): yeni üye sonda ve varsayılanı `null`.
- **RC-2 çelişkisi.** Bugün kural yoksa sınır yoktur (`PricingEvaluator.cs:116`). Yalnız ülkeli kural yazılan bir ürün, öteki
  ülkelerde kuralsız kalır: bugün sınırsız, RC-2 sonrası kapalı olur. RC-2 paketi "kural yok" tanımını bu paketteki seçimden
  sonra uygulamalıdır.
- **RC-3.** K-HU-3 (b) siparişi onaya yollar; onaycı değişirse aynı sinyal yeni onaycıya gider.
- **Dışa aktarma eki.** `docs/crm/mod0156-export-pack-01` dalı kural listesine dışa aktarma ekler; o dal önce birleşirse
  DL-3 yeni kolonu dosyaya da ekler ("dosya = ekran").

## 20. Follow-up Items

- Distribütöre bağlı kural (K-HU-1 b / c seçilirse).
- Segment ölçütü (mevcut kapalı kapı; bu paket açmaz).
- Kural listesinde ülkesi eksik ürünleri gösteren rapor.

## 21. Audited Events

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`,
`crm-merkezi-iletim`, yol b. Yeni komut yok; defter değişmez.

| Komut | Olay adı | Nesne (tür) | Yol | Değişen alanlar | İstisna |
|---|---|---|---|---|---|
| `CreatePricingRuleCommand` | Create | PricingRule | b | + `destinationCountry` (değişiklik günlüğü) | — |
| `UpdatePricingRuleCommand` | Update | PricingRule | b | ülke sabit; revizyona taşınır | — |
| `RequestPricingRuleRetirementCommand` | mevcut | PricingRule | b | ülke taşınır | — |
| `SubmitPreOrderCommand` | mevcut | PreOrder | b | + varış ülkesi (siparişte saklı) | — |

## 22. Page Help (UXH-001)

| Sayfa kodu | Değişen metin |
|---|---|
| `COMPRICINGRULEFORM` | anahtar adımı: varış ülkesi seçimi, boş = bütün ülkeler, sonradan değişmez |
| `COMPRICINGRULELIST` | öncelik adımı: ülkeye özel kural genel kuraldan önce gelir |
| `COMPRICINGTRIAL` | giriş adımı: varış ülkesi |

`Help.{KOD}.Step{n}` metinleri 7 dilde güncellenir; yeni sayfa ve yeni adım yok, `PageHelpCatalog` ikonları aynı. Tur yok.

## Mobil notu

Eklemeli, kırıcı değil. İstek gövdesi değişmez. Sipariş yanıtına `destinationCountryCode` gelir. Aynı satırlar eczanenin
ülkesine göre farklı sınır alabilir; önizleme sonucu gösterilir, istemci kural hesaplamaz. K-HU-3 (b) seçilirse yeni bulgu kodu
`discount.destination-unknown` gelir; tanınmayan bulgu kodu genel uyarı olarak gösterilmelidir.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Kuralda varış ülkesi, en özel kural seçimi, çakışma, kural deneme; yazma kapısı kapalı (AC-1…AC-10, AC-14, AC-15) | Entity Fields, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Sipariş varış ülkesini verir, bilinmeyen ülke davranışı, yazma kapısı açılır (AC-11…AC-13, AC-18) | Entity Fields, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Kural ekranları, kural deneme ekranı, yardım metni (AC-16, AC-17) | Layout & Shell Contract, Frontend File Contract, Page Help (UXH-001), Acceptance Criteria | CT-E2 | plan kimliği yok | plan satırı yok |

### Dilim tahmini ve bağımlılık

| Dilim | Beklediği | Boyut | Kod süresi (kod ajanı) |
|---|---|---|---|
| DL-1 | **hiçbir cevap; PR #577 de gerekmez** | orta (~12 dosya, ~600 satır) | ~1 saat |
| DL-2 | PR #577, DL-1, K-HU-2, K-HU-3 | küçük (~8 dosya, ~350 satır) | ~45 dk |
| DL-3 | DL-2, K-HU-5 | orta (~18 dosya, çoğu resx) | ~1 saat |

Boyut kıyası: MOD-0168-FU01 DL-1 8 dosya / 696 satır, DL-3 14 dosya / 811 satır (`git show --shortstat`). Süre tahmindir, ölçüm
değildir; derleme ve test dahildir, inceleme, onay ve ekran denemesi dahil değildir.

## Handoff

- **Sahibe:** K-HU-2, K-HU-3 ve K-HU-5 dilim durdurur; K-HU-1 ve K-HU-4 kapsamı netleştirir.
- **CT'ye:** kayıt defteri satırı; CT-APR-02 incelemesi.
- **Sıra:** DL-1 hemen paket onayından sonra; DL-2 PR #577'den sonra.
- Bu paket kod, commit, push ya da dağıtım izni değildir.
