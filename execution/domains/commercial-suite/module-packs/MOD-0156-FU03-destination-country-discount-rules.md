---
id: MOD-0156-FU03
name: Destination Country And Distributor In Discount Rules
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
target: TBD (CT-APR-02 + ready-for-dev + CT-APR-01 sonrası)
form_field_count: 16
decision_ids: [K-HU-1, K-HU-2, K-HU-3, K-HU-4, K-HU-5, Y-1, Y-2, Y-10]
predecessor: MOD-0156 (kural, onay, değerlendirme) · MOD-0168-FU01 (main'de, b0b6c0e02)
consumers: MOD-0168 (ön sipariş önizleme ve gönderim) · Web kural ekranları · mobil (yalnız sonuç)
dependencies:
  - MOD-0156 (ana paket — kural kayıt sistemi)
  - MOD-0168 + MOD-0168-FU01 (ön sipariş; kod main'de)
  - MOD-0168-FU02 DL-1 (siparişin distribütörü — yalnız DL-3 için)
  - MOD-0149 (Account — eczanenin ülkesi, distribütör hesabı; salt okuma)
  - MOD-0048 (BRD `country` kümesi; salt okuma)
  - MOD-0023 (dört göz onayı; değişmez)
---

# MOD-0156-FU03 — İskonto ve MF kuralında varış ülkesi ve distribütör

> **TASLAK — kod izni vermez.** Sıra: CT-APR-02 bağımsız inceleme → `ready-for-dev` sahip kararı → aynı SHA'ya CT-APR-01
> onay satırı → kod.
>
> **Ne getirir:** iskonto / MF kuralı isteğe bağlı bir varış ülkesi ve isteğe bağlı bir distribütör taşır. Aynı üründe
> distribütöre özel kural ülke kuralını, ülke kuralı genel kuralı yener; ikisi de boş kural bugünkü gibi her yerde geçerlidir.
>
> **Kararlar:** `docs/records/decisions/2026-12/rc4-rc5-owner-decisions-01.md` (sahip sözü, CT önerisi ve sahip teyidi bekleyen
> yorumlar ayrı başlıklarda; paketlerin dilim sırası orada, tek tabloda).
>
> **Kod kanıtı:** bütün `dosya:satır` atıfları `origin/main` 911ed3a72'den ölçüldü, 2026-12-25. Ölçülmeyen yerde
> "ölçülmedi" yazar.
>
> **Revizyon 2 (2026-12-25):** K-HU-1 sahip kararıyla distribütör ölçütü eklendi (dosya adı aynı kaldı), DL-3 yeni, ekranlar
> DL-4 oldu; MOD-0168-FU01 atıfları main'e taşındı. Bulgu tablosu §18'de.
>
> **Revizyon 3 (2026-12-25):** sahip Y-1 ve Y-2'yi onayladı; K-HU-4 açık karar oldu (kodu etkilemez); atıflar 911ed3a72'de
> yeniden ölçüldü.
>
> **Revizyon 5 (2026-12-25):** sahip K-HU-4 özetini onayladı; içerik aynı. **Revizyon 4 (2026-12-25):** K-HU-4 kapandı: kurala "maliyeti kim üstlenir" seçimi eklendi (§4.2.1; AC-27…AC-33). Tutarlar değişmez.

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0156-FU03 --name "Destination Country And Distributor In Discount Rules" --parent MOD-0156` | çıkış 0, `OK  MOD-0156-FU03: proven against Blueprint/registry.` | 911ed3a72, 2026-12-25 |
| Numara boş mu | Araç bunu ölçmez (dolu MOD-0156-FU01 için de `OK` verir). Ayrı bakıldı: paket klasöründe bu numara yok; en yeni 120 dal / uzak ref tarandı. FU01 (Cost Model) ve FU02 (merkez bankası kuru) dolu | `git ls-tree`, 2026-12-25 |
| Mükerrer | `--discover "destination country"` → çıkış 0, eşleşme yok; rapor-sha256 `a76ed45ad5e0d92de118548fd3ddf15d190e46f16acce4c4bcf333e324d361ad`. `--discover "distributor discount rule"` → çıkış 3, tek bulgu bu paketin kendisi; rapor-sha256 `194cf5cfeec4223a4be7e1e7d6927d8339febc2b799ad578e09add3930a220c6` | 2026-12-25 |

**Ev kararı.** Kural kaydının sahibi MOD-0156'dır; varış ülkesi ve distribütör kuralın birer ölçütüdür. Kayıt defteri satırı
(`module-id-registry.md`) bu pakette yazılmadı; CT işidir.

## 1. Module Summary

**Amaç.** İskonto ve MF sınırı malın gittiği ülkeye ve satan distribütöre göre değişebilmeli.

**Hedef kullanıcı.** Kuralı yazan pazarlama, onaylayan satış operasyonu; saha temsilcisi yalnız sonucu görür.

**Bugün.** Kural anahtarı satan şirketimiz × ürün × segment × dönemdir; ülke ve distribütör yoktur (`PricingRule.cs`). Siparişin
`CountryCode` alanı şirketimizin ülkesidir (`PreOrderCommandHandlers.cs:219`), varış ülkesi değildir.

**Kapsam içi:** kuralda varış ülkesi ve distribütör; iskonto ve bedava malın maliyetini kimin üstlendiği (şirketimiz / distribütör); en özgül kuralın seçimi; kural deneme; siparişin varış ülkesini ve
distribütörünü değerlendirmeye vermesi; kural listesi, formu, ayrıntısı ve yardım metni.

**Kapsam dışı (adıyla):**

| Konu | Nerede |
|---|---|
| Distribütör fiyat listesi | MOD-0156-FU04 |
| Satan taraf, depo belgesi, e-posta | MOD-0168-FU02 |
| Kural yoksa satışı kapatma (RC-2) | ayrı iş; bu paket dokunmaz (§19 çelişki notu) |
| Sipariş yöneticisi onayı (RC-3) | ayrı iş |
| Çok depolu tek ekran siparişi (RC-6), sipariş takibi (RC-7), gerçek satış (RC-8) | ayrı işler |
| Depo stoğu gösterimi / paylaşımı | ayrı iş |
| Maliyet payının hesaplanması, distribütörle mutabakat ve ödeme | RC-8; bu paket yalnız seçimi kaydeder |
| Gümrük, ihracat belgesi, ülkeye göre satış yasağı | kapsam dışı |

## 2. Ownership and Boundaries

| Bilgi | Sahip | Bu paketin yaptığı |
|---|---|---|
| Kural, sürüm, onay | MOD-0156 | alan ekler |
| Eczanenin ülkesi, distribütör hesabı | MOD-0149 Account `CountryRef`, `ParentAccountId` | okur, yazmaz |
| Siparişin distribütörü | MOD-0168-FU02 `PreOrder.Distributor` | okur, kendisi hesaplamaz |
| Ülke kodları | MOD-0048 BRD `country` | doğrular, kopyalamaz |
| Sipariş | MOD-0168 | DL-2'de bir alan, DL-2 ve DL-3'te iki çağrı noktası; `Features/Commercial/PreOrders/**` MOD-0156 §6'da korunur → bu paketin onayı o dokunuşun iznidir (XMC-001; aynı servis, aynı ekip) |

Kural şirketimizin kuralıdır; distribütör kural yazmaz.

## 3. Owned Objects

| Nesne | Değişiklik | Dilim |
|---|---|---|
| `PricingRule` | `DestinationCountryCode`; `DistributorAccountId`, `DistributorName`, `DistributorCode` | DL-1 |
| `PricingRule`, `PricingRuleInput`, `PricingRuleDto`, onay metni, değişiklik günlüğü | `CostBearer` | DL-1 |
| `AppliedRuleRef` (`PricingContracts.cs:64`) | `CostBearer` (sonda, varsayılanlı) | DL-1 |
| `PreOrderRuleRef` (`PreOrder.cs:179-183`), sipariş ve önizleme satırı | `CostBearer` — anlık kopya | DL-3 |
| `RuleSpecificity` | ülke ve distribütör ağırlığı, seçim ve çakışma | DL-1 |
| `EvaluationRequest` | isteğe bağlı `DestinationCountryCode`, `DistributorAccountId` | DL-1 |
| `PricingRuleInput`, `PricingRuleDto`, liste süzgeci, `PricingTrialInput`, onay metni | aynı alanlar | DL-1 |
| `PreOrder` | `DestinationCountryCode` (gönderim anındaki değer) | DL-2 |
| Önizleme yanıtı | `ruleState` | DL-3 |
| Kural ekranları, kural deneme | alan, kolon, süzgeç | DL-4 |

Yeni komut, koleksiyon, uç, izin anahtarı: **yok**.

## 4. Entity Fields

### 4.1 Kural alanları

| Alan | Tür | Zorunlu | Kural |
|---|---|---|---|
| `DestinationCountryCode` | string? | hayır | iki büyük harf (`CountryCodes.Normalize`); `null` = bütün ülkeler |
| `DistributorAccountId` | Guid? | hayır | bu kiracının, silinmemiş, türü `distributor` / `wholesaler` olan hesabı; `null` = bütün distribütörler |
| `DistributorName`, `DistributorCode` | string? | sunucu yazar | oluşturma anındaki ad ve kod |

- **Kural depoya değil distribütöre yazılır.** Üst hesabı distribütör / toptancı olan hesap depodur (K-DF-4) ve kuralda kabul
  edilmez (400; sahip kararı Y-2): sipariş distribütörü üst hesap olarak kaydettiği için depoya yazılan kural hiçbir siparişte çalışmazdı.
- **İki ölçüt de oluşturmadan sonra sabittir** — şirket ve ürün gibi (`PricingRuleHandlers.cs:136-139`). Başka ülke ya da
  distribütör için yeni kural yazılır. Neden: düzenleme gövdesi kuralı baştan yazar (`PricingRuleValidators.cs:106-115`); alanı
  bilmeyen eski bir istemci göndermezse dar kural sessizce herkese açılırdı. Gövdede yoksa kayıtlı değer korunur; başka değer → 400.
- `Copy` (`PricingRuleHandlers.cs:193-207`) iki ölçütü taşır: revizyon ve emeklilik sürümleri aynı kapsamda kalır.
- Değişiklik günlüğü (`Fields`, `PricingRuleValidators.cs:120-128`) `destinationCountry` ve `distributor` satırlarını kazanır.
- Onay metni (`PricingRuleHandlers.cs:347`) bugün ürün ve şirketi yazar; ülke ve distribütör eklenir, yoksa onaylayan kuralın
  kapsamını görmeden karar verirdi.
- `DistributorAccountId` için sınıf eşlemesi zorunlu: `nullableStringGuid` (`DependencyInjection.cs:1492-1499`).

### 4.2 Hangi kural uygulanır

Aday kural: şirket + ürün + etkin + dönem içinde + (ülke boş **veya** siparişin varış ülkesine eşit) + (distribütör boş **veya**
siparişin distribütörüne eşit). Özgüllük değeri: distribütör 8, ülke 4, segment 2 (kapalı), dönem 1; en yüksek toplam kazanır.

| Öncelik | Kuralda dolu olan | Değer (dönemsiz / dönemli) |
|---|---|---|
| 1 | distribütör ve ülke | 12 / 13 |
| 2 | yalnız distribütör | 8 / 9 |
| 3 | yalnız ülke | 4 / 5 |
| 4 | ikisi de boş (genel) | 0 / 1 |

- Ağırlıklar ikinin katı olduğu için üst satır alt satırı her koşulda yener: dönemli ülke kuralı (5) dönemsiz distribütör
  kuralını (8) geçemez. Bugünkü 0–3 değerleri ve aralarındaki sıra değişmez (`RuleSpecificity.cs:15-26`).
- **Eşitlik.** Aynı değerdeki iki aday aynı ölçütleri taşır; dönemleri kesişiyorsa ikincisi gönderimde ve onayda 409
  `pricing_rule_overlap` alır. `Overlaps` (`RuleSpecificity.cs:49-63`) ülke ve distribütör eşitliğini de arar; ölçütü farklı kurallar
  çakışmaz. Yine de iki etkin kural kalırsa (eşzamanlı onay) bugünkü sıra belirler: en geç başlayan, sonra `RuleKey`
  (`RuleSpecificity.cs:41-45`); sonuç okuma sırasına bağlı değildir.
- Seçilen kural **tek başına** uygulanır; genel kuralın sınırlarıyla birleştirilmez (bugünkü davranış). Yalnız adet sınırı yazılmış
  bir distribütör kuralı, genel kuralın iskonto sınırını o distribütörde kaldırır; yardım metni bunu söyler (§22).
- Sınırlar yüzde ve adet olduğu için liste para biriminden bağımsızdır; distribütör listesiyle de aynı çalışır.

### 4.2.1 Maliyeti kim üstlenir (K-HU-4)

**Sahip kararı (2026-12-25):** «bence bunu iskontaya seçim gibi ekleyelim biz de mi distributorde mi gibi».

| Alan | Tür | Değerler (kapalı liste) | Etiket |
|---|---|---|---|
| `CostBearer` | string | `own-company`, `distributor` | "Şirketimiz" / "Distribütör"; 7 dilde kaynak dosyasından, ekrana ham değer yazılmaz |

- **Hesaba girmez.** İskonto sınırı, indirim tutarı, bedava adet, KDV, eczanenin ödediği, bulgular, onay gereği ve `RuleSetFingerprint`
  iki değerde de aynıdır. Alan RC-8 mutabakatının verisidir.
- **Çakışmada** kazanan kuralın (§4.2) değeri geçer. Alan ölçüt değildir: özgüllüğe ve `Overlaps`'a girmez; yalnız bu alanı farklı iki
  kural 409 `pricing_rule_overlap` alır.
- **Sonradan değişir**, ama ülke ve distribütörden farklı olarak sınırlar gibi: revizyonla ve dört göz onayıyla. Gövdede yoksa kayıtlı
  değer korunur (`Apply` alanları baştan yazar, `PricingRuleValidators.cs:106-115`); `Copy` onu taşır.
- **Siparişte anlık kopya (DL-3).** Gönderimde her satırın kural bilgisine (`PreOrderContext.cs:242`) yazılır; kural sonradan değişse de
  sipariş değişmez. Kural uygulanmayan satırda boştur. Değerlendirme ve kural deneme kuralın değerini döner; depo seçili önizleme siparişe
  yazılacak değeri, deposuz önizleme boş döner (distribütör henüz belli değildir).
- **Belgede yok.** Depo ve eczane nüshasına, dış e-postaya yazılmaz.

**Yazar yorumu, sahip teyidi bekliyor (Y-10).** Sahip bu üç durumu konuşmadı; öneri tektir: **belirsizse maliyet şirketimizindir.**

| Durum | Öneri |
|---|---|
| Alanı olmayan eski kural; yeni kuralda alan gönderilmemiş | `own-company` sayılır; eski belge yeniden yazılmaz, form bu değerle açılır |
| Kuralda `distributor`, ama siparişte distribütör yok (şirketimizin doğrudan sattığı sipariş) | siparişe `own-company` yazılır: borçlanacak distribütör yoktur. Bugün ön siparişte depo zorunlu olduğu için bu durum oluşmaz |
| Aynı seçim hem iskontoyu hem bedava malı (MF) kapsar mı | evet, kuralda tek seçim |

### 4.3 Varış ülkesi (sipariş) — DL-2

- Kaynak eczanenin `CountryRef` değeridir (K-HU-2). Temsilcinin ya da deponun ülkesi kuralı etkilemez.
- Önizleme (`PreOrderQueryHandlers.cs:189`) ve gönderim (`PreOrderCommandHandlers.cs:445`) aynı yardımcıyı kullanır.
  Önizleme gövdesi `pharmacyAccountId` alanını zaten taşır (`PreOrderModels.cs:18`).
- Gönderimde siparişe yazılır; sonradan değişmez. `CountryCode` alanının anlamı değişmez.
- **Ülke bilinmiyorsa (K-HU-3):** ülke bilinseydi seçilebilecek, uygulanan kuraldan daha özgül bir ülkeli kural varsa satır yumuşak
  bulgu `discount.destination-unknown` alır ve sipariş yönetici onayına gider. Böyle bir kural yoksa bulgu yazılmaz.

### 4.3.1 Distribütör (sipariş) — DL-3

- Kaynak MOD-0168-FU02'nin `Distributor` bloğudur (depo seçilince belli olur). Fiyat kaynağı ayarından bağımsızdır: `own-list`
  kiracıda da distribütör kuralı çalışır.
- Gönderimde depo zorunlu olduğu için distribütör her zaman bilinir. Önizleme deposuz çağrılabilir: o durumda distribütör kuralı
  uygulanmaz ve üründe etkin distribütör kuralı varsa yanıt `ruleState = depot-required` taşır; yoksa `final`. Böylece ekran
  gönderimde değişecek bir sonucu kesin göstermez.

### 4.4 Eski kayıtlar

| Kayıt | Yeni alanı nasıl okur | Taşıma |
|---|---|---|
| mevcut kurallar | iki ölçüt `null` = her ülke ve distribütör, bugünkü sonuç; `CostBearer` yok = `own-company` (Y-10) | yok |
| mevcut siparişler | `null` (`CostBearer` için "kaydedilmemiş"; geriye dönük değer yazılmaz); saklı sonuç ve `RuleSetFingerprint` aynı kalır | yok |
| onaydaki kurallar | `null`; onay akışı aynı | yok |

`RuleSetFingerprint` formülü **değişmez** (`PricingEvaluator.cs:229-234`): seçilen kuralın anahtarı ve sürümü zaten içindedir,
varış ülkesi ve distribütör siparişte ayrı saklanır. Böylece eski parmak izleri karşılaştırılabilir kalır.

**Geri dönüş uyarısı.** Ölçütlü bir kural onaylandıktan sonra eski CRM sürümüne dönülürse eski kod ölçütü okumaz ve kuralı bütün
siparişlere uygulayabilir. Geri dönüşten önce ölçütlü kurallar emekliye ayrılır (komut var: `RequestPricingRuleRetirementCommand`).

### 4.5 İndeks

Yeni indeks yok. Kural okuması şirket + ürün + durumla yapılır (`ix_commercial_pricing_rules_tenant_le_sku_status`,
`DependencyInjection.cs:2424-2427`); ülke ve distribütör bellekte elenir. Ürün başına kural sayısı ölçülmedi.

## 5. Repo Scope

| Yol | Dilim |
|---|---|
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Commercial/PricingRule.cs` | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Repositories/Commercial/IPricingRepositories.cs` (süzgeç) | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Persistence/Repositories/Commercial/PricingRepositories.cs` (süzgeç) | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Commercial/Pricing/Evaluation/`, `Contracts/`, `PricingRules/`, `PricingReasonCodes.cs`, yeni `PricingCountryReference.cs`; `services/Diten.CrmService/src/Diten.CrmService.Persistence/DependencyInjection.cs` (eşleme) | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Commercial/PreOrder.cs` ve `Features/Commercial/PreOrders/` içinde `PreOrderContext.cs`, `PreOrderModels.cs`, `PreOrderCommandHandlers.cs`, `PreOrderQueryHandlers.cs` | DL-2, DL-3 |
| `frontend/Diten.Web/Views/Commercial/PricingRules/`, `Views/Commercial/Pricing/Trial.cshtml`, ilgili JS, `CommercialPricingController.cs`, resx | DL-4 |
| `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/Commercial/` | hepsi |

## 6. Protected Paths

`gateway/**`, `services/Diten.Platform/**`, `services/Diten.MdmService/**`, `_Layout.cshtml`, `.antigravity/**`,
fiyat listesi dosyaları (MOD-0156-FU04), `PreOrders/` altında §5'te sayılmayan her dosya.

## 7. Dependencies

| Bağımlılık | Tür | Durum |
|---|---|---|
| MOD-0168-FU01 | ön koşul, DL-2 | karşılandı: main'de (PR 577, b0b6c0e02) |
| MOD-0168-FU02 DL-1 (`PreOrder.Distributor`, önizlemede `depotAccountId`) | ön koşul, DL-3 | taslak |
| MOD-0156-FU02 (kur paketi) | aynı iki sipariş çağrı noktası, DL-2 ve DL-3 | yerel dal; hangisi önce birleşirse öteki onu alır |
| BRD `country` kümesinin kiracıda yayımı | veri | Account ülke doğrulaması aynı kümeyi kullanır (`ContactReferenceValidation.cs:16`); canlı değerler ölçülmedi |
| Denetim izi | var | `crm-merkezi-iletim`, yol b — engel yok |

## 8. Runtime Constraints

- CRM Service 5061; Web Gateway (5000) üzerinden.
- Her okuma ve yazma `TenantId` ile sınırlı; başka kiracının kuralı 404.
- Ülke doğrulaması `PricingCurrencyReference` kalıbıyla: geçersiz → 400, küme okunamıyor → 503, hiçbir şey yazılmaz.
  Karşılaştırma büyük / küçük harfe duyarsızdır (`GatewayReferenceDataValidator.cs:207`); kayıt büyük harfle tutulur.
- `COUNTRY_CODES` kullanılmaz: Account `country` kümesini kullanır, iki küme farklıdır.
- Dört göz onayı, görev ayrılığı ve soft delete aynen.
- **Mimari kapı (RC-6 ile ortak):** temsilciye dönen kural sonucu yalnız bulgu kodu ve değerleridir; kampanya ya da strateji adı,
  kimliği veya "bu kural şu kampanyadan" bilgisi taşımaz.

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
| `PricingRules/_Form.cshtml` + `form.js` | "Varış ülkesi" (boş = "Bütün ülkeler") ve "Distribütör" (boş = "Bütün distribütörler") seçimi; düzenlemede kilitli. "İskontonun maliyeti" seçimi (Şirketimiz / Distribütör), düzenlenebilir |
| `PricingRules/_DataTable.cshtml`, `_Filter.cshtml`, `index.js` | ülke ve distribütör için kolon ve süzgeç, maliyet için kolon; liste ekranı dokunma protokolü (BL-440) uygulanır, sapmalar sahibe sorulur |
| `PricingRules/Details.cshtml` | üç alan |
| öncelik metinleri (`PricingIndex.cs:34`, `Specificity_0…3`) | ölçütlü değerler için `Specificity_4`, `_5`, `_8`, `_9`, `_12`, `_13`; bugün metni olmayan değer sayı olarak görünür |
| `Pricing/Trial.cshtml` | varış ülkesi ve distribütör seçimi; sonuçta uygulanan kuralın maliyet değeri |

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
| `distributorAccountId` (oluşturma) | boş ya da bu kiracının distribütör / toptancı hesabı; üst hesabı distribütör / toptancı ise kabul edilmez | 400 `pricing_distributor_invalid` |
| aynı (DL-3 birleşmeden) | dolu değer kabul edilmez | 400 `pricing_distributor_not_enabled` |
| aynı (düzenleme / revizyon) | yok ya da kayıtlı değere eşit | farklıysa 400 |
| `costBearer` | yok (oluşturmada `own-company`, düzenlemede kayıtlı değer) ya da `own-company` / `distributor` | 400 `pricing_cost_bearer_invalid` |
| aynı (DL-3 birleşmeden) | `distributor` kabul edilmez | 400 `pricing_cost_bearer_not_enabled` |
| deneme `destinationCountryCode`, `distributorAccountId` | oluşturma ile aynı biçim denetimi | 400 |

**Neden DL-1'de yazma kapalı.** Sipariş varış ülkesini DL-2'ye, distribütörü DL-3'e kadar vermez; o güne kadar onaylanan bir
ölçütlü kural siparişte sessizce uygulanmazdı. Kapılar ayrı ayrı açılır; ikisini birden taşıyan kural DL-3'ü bekler. `distributor` maliyeti de DL-3'ü bekler: siparişe kopyası o dilimde yazılır. Segment için aynı kapı bugün var (`PricingRuleValidators.cs:28-31`).

## 13. Failure Path to Verify

| Yol | Beklenen |
|---|---|
| aynı şirket + ürün + ülke + distribütör + kesişen dönem ikinci kural | 409 `pricing_rule_overlap`, onayda da yeniden |
| aynı ürün için genel, ülkeli, distribütörlü ve ikisini taşıyan kural | dördü de etkin olabilir; §4.2 tablosu seçer |
| kuraldaki distribütör sonradan silindi ya da bir üst hesaba bağlandı | kural durur ama hiçbir siparişe uymaz; genel / ülke kuralı uygulanır |
| genel kuralda maliyet `own-company`, distribütör kuralında `distributor` | distribütör kuralı kazanır, siparişe `distributor` yazılır |
| kuralın maliyeti sipariş gönderildikten sonra değişti | sipariş eski değeri taşır |
| deposuz önizleme, üründe distribütör kuralı var | `ruleState = depot-required` |
| yayımlı olmayan ülke kodu | 400, kayıt yok |
| BRD kapalı | 503, kayıt yok |
| eczanenin ülkesi boş ya da tanınmıyor | §4.3: yumuşak bulgu → yönetici onayı |
| başka kiracının kuralı | 404 |
| yetkisiz | 403 |
| eski `expectedVersion` | 409 (mevcut) |
| kuralı yazan kendi onaylıyor | 403 `pricing_rule_sod` (mevcut, `PricingRuleHandlers.cs:419-423`) |

## 14. Authorization Convention

Yeni izin anahtarı yok. Aktör `tenant_user`; PKS-001. Kural uçları mevcut `commercial.pricing-rules.read` / `.create` / `.update` /
`.submit` / `.publish`; deneme `.read`; sipariş mevcut `commercial.pre-orders.create` / `.submit`.

## 15. Gateway / API Routing Decision

Gateway değişikliği **gereksiz**: `/api/commercial/pricing-rules` ve `/api/commercial/pre-orders` rotaları `{everything}` ile var
(`ocelot.json:3629-3891`). Yeni uç yok.

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Varış ülkesi ve distribütörü olmayan bir kural kümesinde değerlendirme sonucu, seçilen kural ve `RuleSetFingerprint` değişiklik öncesiyle birebir aynıdır (S-1).
- [ ] AC-2 (zorunlu) — Aynı ürün için genel ve ülkeli kural varken eşleşen varış ülkesinde yalnız ülkeli kuralın sınırları uygulanır (S-2).
- [ ] AC-3 (zorunlu) — Başka ülkenin kuralı hiçbir siparişe uygulanmaz; genel kural varsa o, yoksa bugünkü "kural yok" sonucu döner (S-3).
- [ ] AC-4 (zorunlu) — Ülkeli kural, dönemli genel kurala üstün gelir; ülke + dönem yalnız ülkeye üstün gelir (S-4).
- [ ] AC-5 (zorunlu) — Ölçütleri aynı ve dönemi kesişen iki kuralın ikincisi gönderimde ve onayda 409 alır; ülkesi ya da distribütörü farklı kurallar çakışmaz (S-5).
- [ ] AC-6 (zorunlu) — Düzenleme ve revizyonda alan gönderilmezse kayıtlı ülke ve distribütör korunur; farklı değer 400 alır (S-6).
- [ ] AC-7 (zorunlu) — Revizyon ve emeklilik sürümü ülkeyi ve distribütörü taşır (S-7).
- [ ] AC-8 (zorunlu) — BRD'de yayımlı olmayan kod 400, okunamayan küme 503 döner ve iki durumda da kayıt oluşmaz (S-8).
- [ ] AC-9 (zorunlu) — DL-1 tek başına main'deyken ülkeli kural oluşturma 400 `pricing_destination_not_enabled`, distribütörlü kural 400 `pricing_distributor_not_enabled`, `costBearer = distributor` 400 `pricing_cost_bearer_not_enabled` döner (S-9).
- [ ] AC-10 (zorunlu) — Kural deneme varış ülkesi ve distribütörle siparişin alacağı sonucu verir ve hiçbir şey kaydetmez (S-10).
- [ ] AC-11 (zorunlu) — Önizleme ile gönderim aynı eczane için aynı varış ülkesini ve aynı kuralı kullanır (S-11).
- [ ] AC-12 (zorunlu) — Gönderilen siparişin varış ülkesi saklanır; eczanenin ülkesi sonradan değişince sipariş değişmez (S-12).
- [ ] AC-13 (zorunlu) — Varış ülkesi bilinmiyorken daha özgül bir ülkeli kural varsa satır `discount.destination-unknown` yumuşak bulgusunu alır ve sipariş onaya gider; yoksa bulgu yazılmaz (S-13).
- [ ] AC-14 (zorunlu) — Başka kiracının ölçütlü kuralı değerlendirmeye girmez (gerçek Mongo ile) (S-14).
- [ ] AC-15 (zorunlu) — Değişiklik günlüğü oluşturmada `destinationCountry` ve `distributor` değerlerini gösterir (S-15).
- [ ] AC-16 (zorunlu) — Kural listesi varış ülkesini ve distribütörü kolon ve süzgeç olarak gösterir; boş değer "Bütün ülkeler" / "Bütün distribütörler" yazar; form düzenlemede iki alanı kilitler (S-17).
- [ ] AC-17 (zorunlu) — Yeni metinler 8 resx dosyasında vardır ve `_LayoutTenantShell` ataması korunur (S-18).
- [ ] AC-18 (zorunlu) — Mobil sipariş isteği değişmeden çalışır; yanıta yalnız eklemeli alan gelir (S-16).
- [ ] AC-19 (zorunlu) — Aynı üründe distribütör kuralı ile ülke kuralı varken distribütör kuralı uygulanır; ülke kuralı dönemli olsa da sonuç değişmez (S-19).
- [ ] AC-20 (zorunlu) — Ülke ve distribütörü birlikte taşıyan kural, ikisi de uyduğunda öteki üçünü yener; biri uymuyorsa hiç aday olmaz (S-20).
- [ ] AC-21 (zorunlu) — Başka distribütörün kuralı siparişe uygulanmaz (S-21).
- [ ] AC-22 (zorunlu) — Eczane, başka kiracının hesabı ve üst hesabı distribütör olan depo kuralın distribütörü olamaz: 400, kayıt yok (S-22).
- [ ] AC-23 (zorunlu) — Depo seçili önizleme ile gönderim aynı distribütörle değerlendirilir ve aynı kuralı seçer; distribütör yazma kapısı bu dilimde açılır (S-23).
- [ ] AC-24 (zorunlu) — Deposuz önizlemede üründe etkin distribütör kuralı varsa `ruleState = depot-required`, yoksa `final` döner (S-24).
- [ ] AC-25 (zorunlu) — Aynı değerde iki etkin kural kalsa da seçim okuma sırasından bağımsız olarak hep aynıdır (S-25).
- [ ] AC-26 (zorunlu) — Onay görevinin metni kuralın ülkesini ve distribütörünü gösterir (S-26).
- [ ] AC-27 (zorunlu) — `CostBearer` kapalı listedir: başka değer 400; alanı olmayan eski kural ve alanı göndermeyen istek `own-company` sayılır (S-27).
- [ ] AC-28 (zorunlu) — Yalnız `CostBearer` değeri farklı iki kural aynı satırda aynı tutarı, bedava adedi, bulguyu, onay gereğini ve `RuleSetFingerprint` değerini verir (S-28).
- [ ] AC-29 (zorunlu) — Düzenleme ve revizyonda alan gönderilmezse kayıtlı değer korunur; değişiklik revizyon onayından geçer, onay metninde ve değişiklik günlüğünde görünür (S-29).
- [ ] AC-30 (zorunlu) — Gönderilen siparişin her satırı kazanan kuralın değerini taşır; kural sonradan değişince sipariş değişmez; önizleme aynı değeri döner (S-30).
- [ ] AC-31 (zorunlu) — Distribütörü olmayan siparişte `distributor` seçimli kuralın satırına `own-company` yazılır; kuralsız satırda ve deposuz önizlemede alan boştur (S-31).
- [ ] AC-32 (zorunlu) — `CostBearer` depo ve eczane belgesinde ve dış e-postada yer almaz (S-32).
- [ ] AC-33 (zorunlu) — Form, liste, ayrıntı ve deneme ekranı değeri yerelleştirilmiş etiketle gösterir; ham kod görünmez, etiketler 8 resx dosyasındadır (S-33).

## 17. Test Expectations

| No | Sabotaj (üretim kodunda) | Kırmızıya dönen test |
|---|---|---|
| S-1 | Sabotaj: ölçütsüz kurala da ülke ağırlığı ver | AC-1 karakterizasyon testi |
| S-2 | Sabotaj: seçimde ülke ağırlığını kaldır | AC-2 |
| S-3 | Sabotaj: adaylıkta ülke eşitliğini kaldır | AC-3 |
| S-4 | Sabotaj: ülke ağırlığını 1 yap | AC-4 |
| S-5 | Sabotaj: `Overlaps` içinden ülkeyi, ayrı koşuda distribütörü çıkar | AC-5 |
| S-6 | Sabotaj: `Apply` iki ölçütü gövdeden yazsın | AC-6 |
| S-7 | Sabotaj: `Copy` içinden iki ölçütü çıkar | AC-7 |
| S-8 | Sabotaj: okunamayan kümeyi geçerli say | AC-8 |
| S-9 | Sabotaj: üç yazma kapısını ayrı koşularda aç | AC-9 |
| S-10 | Sabotaj: denemede iki ölçütü değerlendirmeye verme | AC-10 |
| S-11 | Sabotaj: önizlemede şirket ülkesini ver | AC-11 |
| S-12 | Sabotaj: siparişi okurken ülkeyi eczaneden yeniden oku | AC-12 |
| S-13 | Sabotaj: bilinmeyen ülkeyi sessizce geç | AC-13 |
| S-14 | Sabotaj: kural okumasından kiracı süzgecini çıkar | AC-14 |
| S-15 | Sabotaj: `Fields` içinden iki satırı sil | AC-15 |
| S-16 | Sabotaj: `PreOrderInput`'a zorunlu alan ekle | AC-18 |
| S-17 | Sabotaj: düzenlemede iki alanın kilidini ve boş değer metnini kaldır | AC-16 (Diten.Web.Tests) |
| S-18 | Sabotaj: Arapça resx dosyasından bir yeni anahtarı sil | AC-17 (Diten.Web.Tests) |
| S-19 | Sabotaj: distribütör ağırlığını 4 yap | AC-19 |
| S-20 | Sabotaj: distribütör doluyken ülke ağırlığını sayma | AC-20 (test `RuleKey` sırasını ters kurar) |
| S-21 | Sabotaj: adaylıkta distribütör eşitliğini kaldır | AC-21 |
| S-22 | Sabotaj: üst hesap denetimini, ayrı koşuda tür denetimini kaldır | AC-22 |
| S-23 | Sabotaj: önizlemede distribütörü değerlendirmeye verme | AC-23 |
| S-24 | Sabotaj: `ruleState` değerini hep `final` döndür | AC-24 |
| S-25 | Sabotaj: seçimden son iki sıralama ölçütünü sil | AC-25 (kurallar ters sırada verilir) |
| S-26 | Sabotaj: onay metninden distribütörü çıkar | AC-26 |
| S-27 | Sabotaj: liste denetimini kaldır; ayrı koşuda eksik alanı `distributor` say | AC-27 |
| S-28 | Sabotaj: `distributor` seçiliyken iskontoyu tutardan düşme; ayrı koşuda değeri parmak izine ekle | AC-28 |
| S-29 | Sabotaj: `Apply` alanı gövdeden koşulsuz yazsın; ayrı koşuda onay metninden çıkar | AC-29 |
| S-30 | Sabotaj: sipariş okunurken değeri kuraldan yeniden oku; ayrı koşuda genel kuralın değerini yaz | AC-30 |
| S-31 | Sabotaj: distribütör yokken kuralın değerini aynen yaz; ayrı koşuda deposuz önizlemede değeri doldur | AC-31 |
| S-32 | Sabotaj: değeri depo nüshasının modeline ekle | AC-32 |
| S-33 | Sabotaj: listede ham kodu yaz; ayrı koşuda Arapça etiketi sil | AC-33 (Diten.Web.Tests) |

AC-9 testi DL-2'de (ülke) ve DL-3'te (distribütör, maliyet) bilinçli değişir (kapı açılır); değişiklik dilim raporunda yazılır. Mevcut kural ve değerlendirme testleri
(`PricingEvaluationTests.cs`, `PricingRuleAndFxTests.cs`) değişmeden yeşil kalır. Web için `verify_datatable_page.py` çalıştırılır.

## 18. Ready-for-dev Checklist

- [x] Künye, düzen, doğrulama, hata yolu, yetki, Gateway, denetim bölümleri yazılı.
- [x] Tur gerekiyor mu: tur yok (UXH-001).
- [x] Sahip kararları K-HU-1, K-HU-4, Y-1 ve Y-2 işlendi.
- [ ] K-HU-2, K-HU-3 ve K-HU-5 CT önerisiyle yazıldı; sahip teyidi bekliyor.
- [ ] Y-10 (eski kural, distribütörsüz sipariş, tek seçim) yazar yorumu; sahip teyidi bekliyor.
- [ ] CT-APR-02 bağımsız inceleme.
- [ ] `ready-for-dev` sahip kararı ve aynı SHA'ya CT-APR-01 onay satırı.
- [ ] Kayıt defteri satırı (CT).

### Kararlar

| No | Karar | Kaynak | Pakette |
|---|---|---|---|
| K-HU-1, Y-1, Y-2 | Kural distribütöre de bağlanır; ikisi birlikteyse distribütörünki geçerlidir; distribütör kuralı bütün depolarını kapsar | sahip, 2026-12-25 | §4.1, §4.2, AC-19…AC-26 |
| K-HU-2 | Varış ülkesi = eczanenin ülkesi | CT önerisi, sahip teyidi bekliyor | §4.3, AC-11, AC-12 |
| K-HU-3 | Ülke bilinmiyorsa yumuşak bulgu → yönetici onayı | CT önerisi, sahip teyidi bekliyor | §4.3, AC-13 |
| K-HU-4 | Maliyeti kimin üstlendiği kuralda seçilir: şirketimiz ya da distribütör | sahip, 2026-12-25 («bence bunu iskontaya seçim gibi ekleyelim…»; CT özetine «hepsi tamam») | §4.2.1, AC-27…AC-33 |
| Y-10 | Belirsizse maliyet şirketimizindir: eski kural, distribütörsüz sipariş; iskonto ve MF için tek seçim | yazar yorumu, sahip teyidi bekliyor | §4.2.1, AC-27, AC-31 |
| K-HU-5 | Mevcut forma ve listeye alan; mockup yok | CT önerisi, sahip teyidi bekliyor | §11 |

### Bulgu → nerede kapandı (revizyon 2)

| Bulgu | Nerede |
|---|---|
| Kural distribütöre bağlanamıyordu | §4.1, §4.2, §4.3.1, DL-3 |
| MOD-0168-FU01 "birleşmedi" yazıyordu | künye, §7, dilim tablosu |
| Görev ayrılığı yanıtı 409 yazılmıştı; kod 403 döner | §13 |
| Onaylayan kuralın kapsamını görmüyordu | §4.1, AC-26 |
| K-HU-3 her ülkeli kuralda bulgu yazardı | §4.3: yalnız daha özgül kural varsa |
| Rev. 4: maliyeti kimin üstlendiği hiçbir kayıtta yoktu | §4.2.1, DL-1, DL-3, DL-4 |

## 19. Implementation Notes

- **Plan satırı verilmedi.** Bu paket istenirken plan yetenek kimliği ve plan MVP'si iletilmedi; dilim tablosu bu yüzden
  "plan kimliği yok / plan satırı yok" yazar.
- `EvaluationRequest` iki paketin ortak sözleşmesidir (MOD-0156 §4.6.1, MOD-0168 §4.2): yeni üyeler sonda ve varsayılanı `null`.
- **RC-2 çelişkisi.** Bugün kural yoksa sınır yoktur (`PricingEvaluator.cs:116`). Yalnız ülkeli ya da distribütörlü kural yazılan bir ürün,
  ötekilerde kuralsız kalır: bugün sınırsız, RC-2 sonrası kapalı olur. RC-2 paketi "kural yok" tanımını bu paketteki seçimden
  sonra uygulamalıdır.
- **RC-8 ile sınır.** Bu paket "kim üstlenir" bilgisini siparişte saklar; tutarı bölmez, borç yazmaz. RC-8 satırın iskontosunu ve bedava
  adedini zaten siparişten okur, bu alan yalnız kime yazılacağını söyler.
- **RC-3.** K-HU-3 siparişi onaya yollar; onaycı değişirse aynı sinyal yeni onaycıya gider.
- **Dışa aktarma eki.** `docs/crm/mod0156-export-pack-01` dalı kural listesine dışa aktarma ekler; o dal önce birleşirse
  DL-4 yeni kolonları dosyaya da ekler ("dosya = ekran").

## 20. Follow-up Items

- Depoya özel kural (bugün istenmedi; kural distribütör düzeyindedir).
- Segment ölçütü (mevcut kapalı kapı; bu paket açmaz).
- Kural listesinde ülke ya da distribütör kuralı eksik ürünleri gösteren rapor.

## 21. Audited Events

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`,
`crm-merkezi-iletim`, yol b. Yeni komut yok; defter değişmez.
Merkezi kayda değişen alan **adlarını** yazma yolu (PR 578) CRM'de kurulu değil: servis alan kataloğu kaydetmiyor
(`ICentralAuditFieldCatalog.cs:9`); bu paket kurmaz. Tablodaki alanlar CRM'in kendi değişiklik kaydındadır.

| Komut | Olay adı | Nesne (tür) | Yol | Değişen alanlar | İstisna |
|---|---|---|---|---|---|
| `CreatePricingRuleCommand` | Create | PricingRule | b | + `destinationCountry`, `distributor` hesap kodu, `costBearer` (değişiklik günlüğü) | — |
| `UpdatePricingRuleCommand` | Update | PricingRule | b | iki ölçüt sabit, revizyona taşınır; `costBearer` değişebilir | — |
| `RequestPricingRuleRetirementCommand` | mevcut | PricingRule | b | iki ölçüt taşınır | — |
| `SubmitPreOrderCommand` | mevcut | PreOrder | b | + varış ülkesi, satırda `costBearer` (siparişte saklı) | — |

## 22. Page Help (UXH-001)

| Sayfa kodu | Değişen metin |
|---|---|
| `COMPRICINGRULEFORM` | anahtar adımı: varış ülkesi ve distribütör seçimi, boş = hepsi, sonradan değişmez; seçilen kural tek başına uygulanır. Sınır adımı: iskontonun maliyeti kimde; eczanenin ödediği değişmez |
| `COMPRICINGRULELIST` | öncelik adımı: distribütör kuralı ülke kuralından, ülke kuralı genel kuraldan önce gelir |
| `COMPRICINGTRIAL` | giriş adımı: varış ülkesi ve distribütör |

`Help.{KOD}.Step{n}` metinleri 7 dilde güncellenir; yeni sayfa ve yeni adım yok, `PageHelpCatalog` ikonları aynı. Tur yok.

## Mobil notu

Eklemeli, kırıcı değil. İstek gövdesi değişmez. Sipariş yanıtına `destinationCountryCode`, önizleme yanıtına `ruleState`, satırlara `costBearer` gelir
(`own-company` / `distributor` / boş); fiyatı etkilemez, temsilciye gösterilmesi gerekmez.
Aynı satırlar eczanenin ülkesine ve seçilen depoya göre farklı sınır alabilir; önizleme sonucu gösterilir, istemci kural
hesaplamaz. `ruleState = depot-required` ise sınırların depo seçilince değişebileceği söylenir. Yeni bulgu kodu
`discount.destination-unknown`; tanınmayan bulgu kodu genel uyarı olarak gösterilmelidir.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Kuralda varış ülkesi ve distribütör, en özgül kural seçimi, çakışma, kural deneme, onay metni, maliyet seçimi; üç yazma kapısı kapalı (AC-1…AC-10, AC-14, AC-15, AC-19…AC-22, AC-25…AC-29) | Entity Fields, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Sipariş varış ülkesini verir, bilinmeyen ülke davranışı, ülke yazma kapısı açılır (AC-11…AC-13, AC-18) | Entity Fields, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Sipariş distribütörü verir, `ruleState`, distribütör ve maliyet yazma kapıları açılır, satırda maliyet kopyası (AC-23, AC-24, AC-30…AC-32) | Entity Fields, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Kural ekranları, kural deneme ekranı, yardım metni (AC-16, AC-17, AC-33) | Layout & Shell Contract, Frontend File Contract, Page Help (UXH-001), Acceptance Criteria | CT-E2 | plan kimliği yok | plan satırı yok |

### Dilim tahmini ve bağımlılık

| Dilim | Beklediği | Boyut | Kod süresi (kod ajanı) |
|---|---|---|---|
| DL-1 | **hiçbir şey** | orta (~15 dosya, ~900 satır) | ~1,5 saat |
| DL-2 | DL-1 | küçük (~8 dosya, ~350 satır) | ~45 dk |
| DL-3 | DL-2, MOD-0168-FU02 DL-1 | küçük (~8 dosya, ~350 satır) | ~45 dk |
| DL-4 | DL-3 | orta (~18 dosya, çoğu resx) | ~1 saat |

Paketlerin ortak sırası: karar kaydı § "Dilim sırası" (tek tablo).

Boyut kıyası: MOD-0168-FU01 DL-1 8 dosya / 696 satır, DL-3 14 dosya / 811 satır (`git show --shortstat`). Süre tahmindir, ölçüm
değildir; derleme ve test dahildir, inceleme, onay ve ekran denemesi dahil değildir.

## Handoff

- **Sahibe:** DL-1'i durduran soru yok. K-HU-2 ve K-HU-3 (DL-2), K-HU-5 (DL-4) sahip teyidi bekliyor; Y-10 yazar yorumudur; DL-1'i etkiler.
- **CT'ye:** kayıt defteri satırı; CT-APR-02 incelemesi.
- **Sıra:** DL-1 paket onayından sonra hemen; DL-3, MOD-0168-FU02 DL-1'den sonra.
- Bu paket kod, commit, push ya da dağıtım izni değildir.
