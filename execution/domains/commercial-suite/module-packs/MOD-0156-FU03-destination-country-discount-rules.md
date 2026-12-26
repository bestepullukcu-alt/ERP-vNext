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
status: ready-for-dev
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0156-fu03-destination-country-rules
started: 2026-12-25
target: TBD (CT-APR-01 onay satırı ve kod izni sonrası)
form_field_count: 16
decision_ids: [K-HU-1, K-HU-2, K-HU-3, K-HU-4, K-HU-5, K-DF-4, S-W, S-X, S-BB, S-DD, Y-1, Y-2, Y-10, Y-10 ek]
predecessor: MOD-0156 (kural, onay, değerlendirme) · MOD-0168-FU01 (main'de, b0b6c0e02)
consumers: MOD-0168 (ön sipariş önizleme ve gönderim) · Web kural ekranları · mobil (yalnız sonuç)
dependencies:
  - MOD-0156 (ana paket — kural kayıt sistemi)
  - MOD-0168 + MOD-0168-FU01 (ön sipariş; kod main'de)
  - MOD-0156-FU04 DL-1 (ortak satan çözümleyicisi), DL-2 (ana distribütör — yalnız DL-3 için)
  - MOD-0168-FU02 DL-1 (siparişin distribütörü — yalnız DL-3 için), DL-2 (fiyat kaynağı ayarı — yalnız DL-4 için)
  - MOD-0149 (Account — eczanenin ülkesi, distribütör hesabı; salt okuma)
  - MOD-0048 (BRD `country` kümesi; salt okuma)
  - MOD-0023 (dört göz onayı; değişmez)
---

# MOD-0156-FU03 — İskonto ve MF kuralında varış ülkesi ve distribütör

> **`ready-for-dev` — onay satırı bekler; tek başına kod izni vermez.** Sıra: bu sürümün CT-APR-02 incelemesi → aynı SHA'ya CT-APR-01 onay
> satırı → sahibin ayrı kod izni → kod. `runtime_code_allowed: false` bunu söyler; onaydan sonra künye değişmez.
>
> **Ne getirir:** iskonto / MF kuralı isteğe bağlı bir varış ülkesi ve isteğe bağlı bir distribütör taşır. Aynı üründe
> distribütöre özel kural ülke kuralını, ülke kuralı genel kuralı yener; ikisi de boş kural bugünkü gibi her yerde geçerlidir.
>
> **Kararlar:** `docs/records/decisions/2026-12/rc4-rc5-owner-decisions-01.md` (sahip sözü ve CT yorumu ayrı
> başlıklarda; paketlerin dilim sırası orada, tek tabloda).
>
> **Kod kanıtı:** bütün `dosya:satır` atıfları `origin/main` 911ed3a72'den ölçüldü, 2026-12-25; bbcf42ba2'ye kadar atıf yapılan kod değişmedi.
> Ölçülmeyen yerde "ölçülmedi" yazar.
>
> **Revizyon 9 (2026-12-26):** künye `ready-for-dev` oldu (sahip kararı: «geçir»). Kural, alan, dilim ve ölçüt değişmedi. Tur 4 (UYGUN) incelemesinden kalan
> bulgular karar kaydının "Kodlama notları" bölümünde **zorunlu ek ölçüttür**: FU03 F-1, F-2.
>
> **Revizyon 8 (2026-12-25):** bağımsız inceleme tur 3'ün 3 bulgusu işlendi (`docs/records/reviews/MOD-0156-FU03/2026-12-25-9d848021.md`; tablo
> §18'de). Başlıca değişiklikler: eczanesiz önizleme ülke kuralını bildirir (`pharmacy-required`); kural deneme yalnız kural seçimini gösterir ve eksik
> distribütörü söyler; yazma kapısı kodda silinmez, kapalı başlayan sunucu ayarıyla açılır (§12).
>
> **Revizyon 2–7 (2026-12-25):** kurala distribütör ölçütü (K-HU-1), "maliyeti kim üstlenir" seçimi (K-HU-4), ortak çözümleyici, alt distribütör
> kuralı (S-X); maliyet seçimi temsilciye ve mobile dönmez; yazma kapısı denetimlerden sonra; "eczane yok" ile "ülke bilinmiyor" ayrı; geri dönüşte
> taslak ve onaydaki kurallar da kapatılır.

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0156-FU03 --name "Destination Country And Distributor In Discount Rules" --parent MOD-0156` | çıkış 0, `OK  MOD-0156-FU03: proven against Blueprint/registry.` | 911ed3a72, 2026-12-25 |
| Numara boş mu | Araç bunu ölçmez (dolu MOD-0156-FU01 için de `OK` verir). Ayrı bakıldı: paket klasöründe bu numara yok; en yeni 120 dal / uzak ref tarandı. FU01 (Cost Model) ve FU02 (merkez bankası kuru) dolu | `git ls-tree`, 2026-12-25 |
| Mükerrer | `--discover "destination country"` ve `--discover "distributor discount rule"` → ikisi de çıkış 3; bulunanlar yalnız bu paket ve kayıt defterindeki satırı, başka modül yok | 2026-12-25 |

**Ev kararı.** Kural kaydının sahibi MOD-0156'dır; varış ülkesi ve distribütör kuralın birer ölçütüdür. Kayıt defteri satırı var
(`module-id-registry.md:309`).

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
| Eczanenin ülkesi, distribütör hesabı | MOD-0149 Account | okur, yazmaz |
| Hangi hesap satandır, hangisi depo, ana distribütör kim | ortak çözümleyici, MOD-0156-FU04 §4.1.1 | çağırır, yeniden yazmaz |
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
| `PreOrderRuleRef` (`PreOrder.cs:179-183`) | `CostBearer` — anlık kopya; yanıtlara konmaz (§8) | DL-3 |
| Bulgu kodu `destination.unknown` ve sözleşme listesi | yeni | DL-2 |
| `RuleSpecificity` | ülke ve distribütör ağırlığı, seçim ve çakışma | DL-1 |
| `EvaluationRequest` | isteğe bağlı `DestinationCountryCode`, `DistributorAccountId`; `DestinationUnknown` (varsayılan `false`); `MainDistributorAccountId` | DL-1; DL-2; DL-3 |
| Kural deneme yanıtı | `destinationState` (`selected` / `not-selected`), `distributorState` (`selected` / `not-selected` / `required`); `priceSource` | DL-2; `priceSource` DL-4 |
| `PricingRuleInput`, `PricingRuleDto`, liste süzgeci, `PricingTrialInput`, onay metni | aynı alanlar | DL-1 |
| `PreOrder` | `DestinationCountryCode` (gönderim anındaki değer) | DL-2 |
| Önizleme yanıtı | `ruleState` (`final` / `depot-required` / `pharmacy-required`) | DL-3 |
| Sunucu ayarı `Commercial:Pricing:ScopedRuleWritesEnabled` | yeni; üç yazma kapısı, kapalı başlar (§12) | DL-1 |
| Kural ekranları, kural deneme | alan, kolon, süzgeç, bilgi satırları | DL-4 |

Yeni komut, koleksiyon, uç, izin anahtarı: **yok**.

## 4. Entity Fields

### 4.1 Kural alanları

| Alan | Tür | Zorunlu | Kural |
|---|---|---|---|
| `DestinationCountryCode` | string? | hayır | iki büyük harf (`CountryCodes.Normalize`); `null` = bütün ülkeler |
| `DistributorAccountId` | Guid? | hayır | bu kiracının, silinmemiş, türü `distributor` / `wholesaler` olan hesabı; `null` = bütün distribütörler |
| `DistributorName`, `DistributorCode` | string? | sunucu yazar | oluşturma anındaki ad ve kod |

- **Kural depoya değil distribütöre yazılır.** Distribütör kuralının bütün depolarını kapsaması sahip kararıdır (Y-2). Hangi hesabın depo olduğunu ortak
  çözümleyici söyler (MOD-0156-FU04 §4.1.1): satanı kendisi olmayan hesap kuralda kabul edilmez (400), çünkü sipariş satanı kaydeder ve depoya
  yazılan kural hiçbir siparişte çalışmazdı. Sipariş aynı çözümleyiciyi kullandığı için üç basamaklı ya da silinmiş üst hesapta da kuralın hesabı ile
  siparişin distribütörü aynı çıkar. Bir depo kaydı tek distribütöre bağlıdır (S-W; sahip onayladı, karar kaydı Dokuzuncu tur).
- **İki ölçüt de oluşturmadan sonra sabittir** — şirket ve ürün gibi (`PricingRuleHandlers.cs:136-139`). Başka ülke ya da
  distribütör için yeni kural yazılır. Neden: düzenleme gövdesi kuralı baştan yazar (`PricingRuleValidators.cs:106-115`); alanı
  bilmeyen eski bir istemci göndermezse dar kural sessizce herkese açılırdı. Gövdede yoksa kayıtlı değer korunur; başka değer → 400.
- `Copy` (`PricingRuleHandlers.cs:193-207`) iki ölçütü taşır: revizyon ve emeklilik sürümleri aynı kapsamda kalır.
- Değişiklik günlüğü (`Fields`, `PricingRuleValidators.cs:120-128`) `destinationCountry` ve `distributor` satırlarını kazanır.
- Onay metni (`PricingRuleHandlers.cs:347-349`) bugün ürün ve şirketi yazar; ülke ve distribütör eklenir, yoksa onaylayan kuralın
  kapsamını görmeden karar verirdi. Metin sunucuda dilsiz kurulur (bugün `ChangeKind` da kod olarak yazılır): ülke ISO kodu, distribütör adı ve
  maliyet kodu (`own-company` / `distributor`) yazılır; yerelleştirilmiş etiket kural ayrıntı sayfasındadır.
- `DistributorAccountId` için sınıf eşlemesi zorunlu: `nullableStringGuid` (`DependencyInjection.cs:1492-1499`).

### 4.2 Hangi kural uygulanır

Aday kural: şirket + ürün + etkin + dönem içinde + (ülke boş **veya** siparişin varış ülkesine eşit) + (distribütör boş **veya**
siparişin satan distribütörüne eşit). Özgüllük değeri: distribütör 8, ülke 4, segment 2 (kapalı), dönem 1; en yüksek toplam kazanır.

| Öncelik | Kuralda dolu olan | Değer (dönemsiz / dönemli) |
|---|---|---|
| 1 | distribütör ve ülke | 12 / 13 |
| 2 | yalnız distribütör | 8 / 9 |
| 3 | yalnız ülke | 4 / 5 |
| 4 | ikisi de boş (genel) | 0 / 1 |

- **Alt distribütör (S-X, sahip onayladı, karar kaydı Dokuzuncu tur; DL-3).** Siparişin satanının ana distribütörü varsa ananın kuralı da adaydır. Seçim
  önce distribütör eşleşmesine bakar: satanın kuralı, sonra ananın kuralı, sonra distribütörsüz kurallar; aynı eşleşmede yukarıdaki değer geçer. Sonuç
  sıra: satan, ana, ülke, genel. Çakışma kuralı değişmez. Kural deneme de anayı aynı çözümleyiciyle bulur (`PricingRuleHandlers.cs:507`): kendi kuralı
  olmayan alt distribütör denenince siparişteki gibi ananın kuralı görünür. Maliyetin kime yazılacağı §4.2.1'dedir (S-DD).
- **Kural deneme yalnız kural seçimini gösterir.** Verilen ülke ve distribütörle siparişin seçeceği kuralı bulur; siparişin fiyatını söz vermez.
  Distribütör verilmediyse ve üründe etkin distribütör kuralı varsa yanıt `distributorState = required` taşır, çünkü siparişte distribütör her zaman
  bellidir; öyle bir kural yoksa `not-selected`. Denemenin distribütörü kural oluşturmadaki denetimden geçer (depo → 400). Deneme fiyatı şirketimizin
  listesinden okur; `seller-list` ayarlı kiracıda (`PreOrderSettings.PriceSource`, MOD-0168-FU02 DL-2) yanıt `priceSource` taşır ve ekran farkı yazar.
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
| `CostBearer` | string | `own-company`, `distributor` | "Şirketimiz" / "Distribütör"; 7 dilde kaynak dosyasından, ekrana ham değer yazılmaz (onay görevinin metni hariç, §4.1) |

- **Hesaba girmez.** Aynı kural anahtarı ve sürümünde iskonto sınırı, indirim tutarı, bedava adet, KDV, eczanenin ödediği, bulgular ve onay gereği iki
  değerde de aynıdır; alan `RuleSetFingerprint` formülüne eklenmez. (Ayrı iki kuralın parmak izi zaten farklıdır: formül anahtar ve sürüm taşır,
  `PricingEvaluator.cs:66`, `:229-234`.) Alan RC-8 mutabakatının verisidir.
- **Çakışmada** kazanan kuralın (§4.2) değeri geçer. Alan ölçüt değildir: özgüllüğe ve `Overlaps`'a girmez; yalnız bu alanı farklı iki
  kural 409 `pricing_rule_overlap` alır.
- **Sonradan değişir**, ama ülke ve distribütörden farklı olarak sınırlar gibi: revizyonla ve dört göz onayıyla. Gövdede yoksa kayıtlı
  değer korunur (`Apply` alanları baştan yazar, `PricingRuleValidators.cs:106-115`); `Copy` onu taşır.
- **Siparişte anlık kopya (DL-3).** Gönderimde her satırın kural bilgisine (`PreOrderContext.cs:242`) yazılır; kural sonradan değişse de
  sipariş değişmez. Kural uygulanmayan satırda boştur.
- **Kim görür:** kural ekranlarını ve kural denemeyi kullanan. Temsilciye ve mobile dönen sipariş ve önizleme yanıtına **konmaz**; `PreOrderDto` satırı alan
  nesnesiyle verdiği için (`PreOrderModels.cs:52`, `:215`) yanıt eşlemesi alanı çıkarır. Depo ve eczane nüshasına, dış e-postaya da yazılmaz.

**Sahip kararı (Y-10, 2026-12-25):** "Kuralda seçilmemişse bizim şirkete yazılır." → «tamam». Eski kurallar, distribütörsüz sipariş ve tek seçimin
iskonto ile bedava malı birlikte kapsaması da sahip kararıdır (Y-10 ek, karar kaydı Onuncu tur):

| Durum | Kural |
|---|---|
| Alanı olmayan eski kural; yeni kuralda alan gönderilmemiş | `own-company` sayılır; eski belge yeniden yazılmaz, form bu değerle açılır. Belgeye yalnız `distributor` yazılır (§4.4) |
| Kuralda `distributor`, ama siparişte distribütör yok (şirketimizin doğrudan sattığı sipariş) | siparişe `own-company` yazılır: borçlanacak distribütör yoktur. Bugün ön siparişte depo zorunlu olduğu için bu durum oluşmaz |
| Aynı seçim hem iskontoyu hem bedava malı (MF) kapsar mı | evet, kuralda tek seçim |

**Alt distribütörün siparişinde "distribütör" kimdir (S-DD, sahip onayladı, karar kaydı On birinci tur).** Ananın kuralı uygulandıysa maliyet kuralın
sahibine, **ana** distribütöre; genel ya da ülke kuralı uygulandıysa siparişi **satan** alt distribütöre yazılır. İkisi de siparişte zaten bulunan kural
anahtarı (kuralın distribütörü değişmez, §4.1) ve satan bloğundan okunur; ayrı alan gerekmez.

### 4.3 Varış ülkesi (sipariş) — DL-2

- Kaynak eczanenin `CountryRef` değeridir (K-HU-2, sahip onayladı). Temsilcinin ya da deponun ülkesi kuralı etkilemez.
- Önizleme (`PreOrderQueryHandlers.cs:189`) ve gönderim (`PreOrderCommandHandlers.cs:445`) aynı yardımcıyı kullanır.
  Önizleme gövdesi `pharmacyAccountId` alanını zaten taşır (`PreOrderModels.cs:18`); bugün isteğe bağlıdır ve okunmaz (`PreOrderQueryHandlers.cs:161-213`).
  **Alan yoksa** ülke denetimi ve ülke bulgusu yapılmaz, sonuç bugünküdür; **geçersizse** 400 `pre_order_pharmacy_invalid`.
- Gönderimde siparişe yazılır; sonradan değişmez. `CountryCode` alanının anlamı değişmez. MOD-0168-FU02'nin `pharmacy.countryCode` alanı aynı hesap
  okumasından gelir ve yalnız gösterim içindir; kuralın esas aldığı alan `DestinationCountryCode`'dur.
- **Üç durum ayrıdır.** Boş `DestinationCountryCode` tek başına "bilinmiyor" demek değildir. Çağıran `DestinationUnknown = true` verir ancak eczane
  okunmuş ve ülkesi boş ya da tanınmıyorsa (ölçü MOD-0168-FU02 §4.3 ile aynı: `CountryCodes.IsCanonicalStored`; "Az" tanınmaz). Eczanesiz önizleme ve ülke seçilmemiş kural deneme `false` verir: bulgu yazılmaz, yalnız ülkesiz kurallar
  aday olur. Deneme yanıtı bu durumda `destinationState = not-selected` taşır, ekran "Ülke seçilmedi" der.
- **Ülke bilinmiyorsa (K-HU-3, sahip onayladı):** ülke bilinseydi seçilebilecek, uygulanan kuraldan daha özgül bir ülkeli kural varsa satır yumuşak
  bulgu `destination.unknown` alır ve sipariş yönetici onayına gider. Böyle bir kural yoksa bulgu yazılmaz. Önek bilerek `discount` değildir: onay ekranı
  bulguyu kodun ilk parçasına göre hücreye koyar (`preorders-core.js:195-207`) ve iskonto sınırının yerine geçerdi; yeni önek yalnız "Neden onayımda?"
  listesinde görünür (`:211-223`), ekran kodu değişmez. Listenin başlığı (`Why_me_soft`) ve formdaki `Need_soft` bugün "Bir satır yumuşak sınırı aşıyor"
  der (`PreOrdersIndex.tr.resx:490`, `:697`); yalnız ülkesi bilinmeyen siparişte aşılan sınır yoktur. İki metin 8 dosyada "sınır aşımı ya da eksik
  bilgi" anlamına genişletilir.

### 4.3.1 Distribütör (sipariş) — DL-3

- Kaynak MOD-0168-FU02'nin `Distributor` bloğudur (depo seçilince belli olur). Fiyat kaynağı ayarından bağımsızdır: `own-list`
  kiracıda da distribütör kuralı çalışır.
- Gönderimde depo da eczane de zorunludur; önizleme ikisi olmadan çağrılabilir. O durumda ilgili kural uygulanmaz ve yanıt bunu söyler:

| Önizlemede eksik olan | Üründe etkin kural | `ruleState` |
|---|---|---|
| eczane (depo olsun olmasın) | ülke ölçütlü | `pharmacy-required` |
| depo (yukarıdaki satır tutmuyorsa) | distribütör ölçütlü | `depot-required` |
| hiçbiri tutmuyor | — | `final` |

İkisi de eksikse önce eczane söylenir; eczane verilince yanıt gerekirse `depot-required` olur. Böylece ekran gönderimde değişecek bir sonucu kesin
göstermez. Web formu önizlemeyi eczanesiz çağırmaz (`form.js:152-154`); `depot-required` metnini MOD-0168-FU02 DL-6 yazar.
- **Depo seçerek daha geniş sınır alma (S-BB, sahip onayladı, karar kaydı On birinci tur).** Serbesttir. Distribütörü sunucu bulur ama depoyu temsilci seçer; başka
  ülkenin deposunu MOD-0168-FU02 DL-3 reddeder (S-CC, sahip onayladı). Aynı ülkede ise temsilci, iskonto sınırı daha geniş distribütörün deposunu seçebilir;
  engel ya da ek bulgu yoktur. Onayı "sınır içindeyse kendiliğinden" olan kiracıda böyle sipariş hiç kimseye sorulmadan gider
  (`PreOrderCommandHandlers.cs:484-510`); öteki ayarda onaylayan depo ve distribütörü görür. Bu sonuç sahibe
  soruda açıkça söylenmedi; CT cevabı verirken bildirdi.

### 4.4 Eski kayıtlar

| Kayıt | Yeni alanı nasıl okur | Taşıma |
|---|---|---|
| mevcut kurallar | iki ölçüt `null` = her ülke ve distribütör, bugünkü sonuç; `CostBearer` yok = `own-company` | yok |
| mevcut siparişler | `null` (`CostBearer` için "kaydedilmemiş"; geriye dönük değer yazılmaz); saklı sonuç ve `RuleSetFingerprint` aynı kalır | yok |
| onaydaki kurallar | `null`; onay akışı aynı | yok |

`RuleSetFingerprint` formülü **değişmez** (`PricingEvaluator.cs:229-234`): seçilen kuralın anahtarı ve sürümü zaten içindedir,
varış ülkesi ve distribütör siparişte ayrı saklanır. Böylece eski parmak izleri karşılaştırılabilir kalır.

**Geri dönüş.** CRM sınıf eşlemeleri katıdır: eski sürüm tanımadığı alanı taşıyan kuralı ya da siparişi okuyamaz, hata verir
(`DependencyInjection.cs:768-772`; `PricingRule` `:1492-1499` ve `PreOrder` `:1519-1525` eşlemesinde `SetIgnoreExtraElements` yok). Bu yüzden boş alan ve
`own-company` kuralda hiç yazılmaz (`SetIgnoreIfNull`, `PreOrder.Idempotency` kalıbı, `:1524`): yeni ölçütleri kullanmayan kural eski biçimde kalır.
DL-2'den sonra her yeni sipariş varış ülkesi taşır.

- **Hazırlık (ayrı izinle).** Alan silinince dar kural herkese açılırdı. Önce yazma kapısı kapatılır (§12), ölçütlü taslaklar
  atılır, onaydakiler sonuçlandırılır, sonra etkin olanlar
  emekliye ayrılır (`RequestPricingRuleRetirementCommand`; etkin olmayanı ve açık taslağı olanı 409 ile reddeder, `PricingRuleHandlers.cs:236-244`).
- **Sıra (dört pakette aynı): yazım durdurulur, yedek alınır, silme betiği çalışır, kalan yeni alan sayısının 0 olduğu ölçülür, sonra eski sürüm açılır.**
- Betik yeni alanları kurallardan ve siparişlerden siler (`$unset`); ölçütlü **taslak, onaydaki ya da etkin** kural varsa hiçbir şey yapmadan durur.
  DL-1'de yazılır, DL-2 ve DL-3 kendi alanını ekler. Silinen varış ülkesi ve maliyet bilgisi geri gelmez, fiyat ve bulgular kalır.

### 4.5 İndeks

Yeni indeks yok. Kural okuması şirket + ürün + durumla yapılır (`ix_commercial_pricing_rules_tenant_le_sku_status`,
`DependencyInjection.cs:2424-2427`); ülke ve distribütör bellekte elenir. Ürün başına kural sayısı ölçülmedi.

## 5. Repo Scope

| Yol | Dilim |
|---|---|
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Commercial/PricingRule.cs` | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Repositories/Commercial/IPricingRepositories.cs` (süzgeç) | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Persistence/Repositories/Commercial/PricingRepositories.cs` (süzgeç) | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Commercial/Pricing/Evaluation/`, `Contracts/`, `PricingRules/`, `PricingReasonCodes.cs`, yeni `PricingCountryReference.cs` ve kapı arayüzü | DL-1, DL-2, DL-3; denemede `priceSource` DL-4 |
| `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/Commercial/` (kapıyı okuyan yeni sınıf), aynı projede `DependencyInjection.cs` (kayıt); `services/Diten.CrmService/src/Diten.CrmService.Api/appsettings.json` | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Persistence/DependencyInjection.cs` (eşleme) | DL-1, DL-2, DL-3 |
| `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/Commercial/PricingControllers.cs` (`:168-172` liste süzgeci) | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Commercial/Pricing/PricingHistory/PricingHistoryFeature.cs` (bulgu sözleşmesi, `:75-90`) | DL-2 |
| `frontend/Diten.Web/Resources/Views/Commercial/CommercialRules*.resx` (8 dosya) | DL-1 (hata ve kapı kodları), DL-2 (bulgu) |
| `frontend/Diten.Web/Resources/Views/Commercial/PreOrders/PreOrdersIndex*.resx` (8 dosya; `Why_me_soft`, `Need_soft`) | DL-2 |
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Commercial/PreOrder.cs` ve `Features/Commercial/PreOrders/` içinde `PreOrderContext.cs`, `PreOrderModels.cs`, `PreOrderCommandHandlers.cs`, `PreOrderQueryHandlers.cs` | DL-2, DL-3 |
| `frontend/Diten.Web/Views/Commercial/PricingRules/`, `Views/Commercial/Pricing/Trial.cshtml`, ilgili JS, `CommercialPricingController.cs`, resx | DL-4 |
| `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/Commercial/` | hepsi |
| `scripts/golive/` (geri dönüş betiği) | DL-1, DL-2, DL-3 |
| `frontend/Diten.Web.Tests/` (`Controllers/PreOrdersWebTests.cs` dahil) | DL-1, DL-2, DL-4 |

**Kod ekleyen dilim metnini de yazar:** `PreOrdersWebTests.cs:373-420` `PricingErrors` ve `PricingReasonCodes` sabitlerini `CommercialRules` anahtarlarıyla ve
sözleşme listesiyle birebir karşılaştırır, "tam 12 bulgu kodu" bekler (`:388`; DL-2 bunu 13 yapar).

## 6. Protected Paths

`gateway/**`, `services/Diten.Platform/**`, `services/Diten.MdmService/**`, `_Layout.cshtml`, `.antigravity/**`,
fiyat listesi dosyaları (MOD-0156-FU04), `PreOrders/` altında §5'te sayılmayan her dosya.

## 7. Dependencies

| Bağımlılık | Tür | Durum |
|---|---|---|
| MOD-0168-FU01 | ön koşul, DL-2 | karşılandı: main'de (PR 577, b0b6c0e02) |
| MOD-0156-FU04 DL-1 (ortak çözümleyici, satan) | ön koşul, DL-1 | taslak |
| MOD-0156-FU04 DL-2 (ana distribütör) | ön koşul, DL-3 | taslak |
| MOD-0168-FU02 DL-1 (`PreOrder.Distributor`, önizlemede `depotAccountId`) | ön koşul, DL-3 | taslak |
| Bu paketin DL-4'ü, MOD-0168-FU02 DL-3 (deponun ülke denetimi) ve DL-6 (form depoyu önizlemeye verir, `ruleState` metni) canlıda; mobil sürüm yayımda (önizlemede depoyu ve `pharmacyAccountId`'yi gönderir, `ruleState`'i gösterir) | **yazma kapısını açma koşulu:** dördü tamam olmadan ayar `true` yapılmaz (§12). Bugünkü form önizlemeye depo göndermez (`form.js:154`); temsilci genel sınırı kesin görür, gönderimde 422 alırdı. Mobilin bugün eczaneyi gönderip göndermediği ölçülmedi | taslak |
| MOD-0168-FU02 DL-2 (`PreOrderSettings.PriceSource`) | ön koşul, DL-4 (deneme ekranının bilgi satırı) | taslak |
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
  kimliği veya "bu kural şu kampanyadan" bilgisi taşımaz. `CostBearer` da dönmez (§4.2.1).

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
| `Pricing/Trial.cshtml` | varış ülkesi ve distribütör seçimi; ülke seçilmediyse "Ülke seçilmedi"; `distributorState = required` ise "Distribütör seçilmedi. Bu üründe distribütör kuralı var, siparişte sonuç değişebilir"; `priceSource = seller-list` ise "Sipariş fiyatı distribütör listesinden gelir, sonuç farklı olabilir"; sonuçta uygulanan kuralın maliyet değeri |

Ülke adları referans veriden gelir; ekranda sabit liste yazılmaz. Metinler 7 dil (en, tr, fr, es, zh, ar, ru) + nötr resx = 8 dosya.
Web'de ülke seçimi için bir okuma vekili gerekir; mevcut Account ülke okumasının yeniden kullanılıp kullanılamayacağı ölçülmedi.

## 12. Validation Rules

| Alan | Kural | Yanıt |
|---|---|---|
| `destinationCountryCode` (oluşturma) | boş ya da iki harf | 400 `pricing_request_invalid` |
| aynı | BRD `country` içinde yayımlı | 400 `pricing_destination_invalid` |
| aynı | küme okunamıyor | 503 `pricing_reference_data_unavailable` |
| aynı (oluşturma, yazma kapısı kapalı) | dolu değer kabul edilmez | 400 `pricing_destination_not_enabled` |
| aynı (düzenleme / revizyon) | yok ya da kayıtlı değere eşit | farklıysa 400 |
| `distributorAccountId` (oluşturma) | boş ya da bu kiracının distribütör / toptancı hesabı; satanı kendisi olmalı (MOD-0156-FU04 §4.1.1) | 400 `pricing_distributor_invalid` |
| aynı (oluşturma, yazma kapısı kapalı) | dolu değer kabul edilmez | 400 `pricing_distributor_not_enabled` |
| aynı (düzenleme / revizyon) | yok ya da kayıtlı değere eşit | farklıysa 400 |
| `costBearer` | yok (oluşturmada `own-company`, düzenlemede kayıtlı değer) ya da `own-company` / `distributor` | 400 `pricing_cost_bearer_invalid` |
| aynı (yazma kapısı kapalı) | `distributor` seçilemez; kayıtlı değer zaten `distributor` ise geçer | 400 `pricing_cost_bearer_not_enabled` |
| deneme `destinationCountryCode` | iki harf | 400 `pricing_request_invalid` |
| deneme `distributorAccountId` | oluşturma ile aynı denetim (satanı kendisi olmalı); yazma kapısına bakılmaz | 400 `pricing_distributor_invalid`; hesap okunamazsa 503 |

**Yazma kapısı (DL-1).** Üç kapının tek anahtarı vardır: `Commercial:Pricing:ScopedRuleWritesEnabled`. Kalıp CRM'dekiyle aynıdır: arayüz Application'da,
ayarı açılışta okuyan tekil sınıf Infrastructure'dadır (`ConfigurationPreOrderDocumentSettings`, `PlatformPreOrderDocumentStore.cs:144-154`).
`appsettings.json`'a `false` yazılır; yalnız `true` açar, eksik ya da okunamayan değer kapalı sayılır. Zorunlu bir bağlantı ayarı değildir: eksikliğinde
durmak yerine kapalı kalmak güvenli yöndür (`configuration-safety`).

- **Neden var.** Sipariş varış ülkesini DL-2'ye, distribütörü ve maliyet kopyasını DL-3'e kadar vermez: o güne kadar onaylanan ölçütlü kural siparişte
  sessizce uygulanmazdı. Ekranlar da DL-4'e kadar dar kuralı genel kural gibi gösterir.
- **Açılması.** Hiçbir dilim kapıyı açmaz ya da silmez; bir dilimin ana dala birleşmesi ya da başka bir işin dağıtımı yazımı açmaz. §7'deki koşullar
  tamamlanınca dağıtım listesinde elle `true` yapılır ve bütün CRM örnekleri yeniden başlatılır.
- **Kapatılması** yalnız yeni ölçütlü kuralı ve maliyette "distribütör" seçimini durdurur. Var olan ölçütlü kurallar değerlendirilmeye devam eder; revize
  edilir, gönderilir, onaylanır ve emekliye ayrılır. Değerlendirme de dursaydı dar sınır sessizce genel sınıra dönerdi; onay dursaydı açık tur asılı kalır,
  yanlış kural düzeltilemezdi.
- **Yeri.** Kapı bütün öteki denetimlerden **sonra**, kayıttan hemen önce çalışır; segment kapısının yeri (okumalardan önce, `PricingRuleHandlers.cs:62`)
  örnek alınmaz. Böylece kapı kapalıyken de yanlış kod kendi 400'ünü, okunamayan küme 503'ü, geçersiz distribütör kendi 400'ünü alır; geçerli istek
  `…_not_enabled` ile durur ve ekran bu kodun metnini gösterir.

## 13. Failure Path to Verify

| Yol | Beklenen |
|---|---|
| aynı şirket + ürün + ülke + distribütör + kesişen dönem ikinci kural | 409 `pricing_rule_overlap`, onayda da yeniden |
| aynı ürün için genel, ülkeli, distribütörlü ve ikisini taşıyan kural | dördü de etkin olabilir; §4.2 tablosu seçer |
| kuraldaki distribütör sonradan silindi ya da bir üst hesaba bağlandı | kural durur ama hiçbir siparişe uymaz; genel / ülke kuralı uygulanır |
| üç basamaklı hesap (A → B → C): B'ye kural | 400; kural C'ye yazılır ve A'nın da B'nin de siparişine uyar |
| üst hesabı silinmiş depo | kendisi satandır; ona kural yazılabilir |
| satanın kuralı yok, ana distribütörün var | ananın kuralı (S-X); denemede de |
| kural denemede ülke seçilmedi | bulgu yok; `destinationState = not-selected` |
| kural denemede distribütör seçilmedi, üründe distribütör kuralı var | `distributorState = required`; ekran söyler |
| kural denemede depo hesabı seçildi | 400 `pricing_distributor_invalid` |
| ölçütlü kural etkinken yazma kapısı kapatıldı | kural uygulanır, revize edilir, emekliye ayrılır; yeni ölçütlü kural 400 |
| kapı ayarı yok ya da değeri bozuk | kapalı |
| geri dönüşte ölçütlü taslak ya da onaydaki kural kaldı | betik durur, hiçbir alan silinmez |
| önizlemede eczane yok | ülke bulgusu yok, bugünkü sonuç; üründe ülke kuralı varsa `ruleState = pharmacy-required` |
| önizlemede eczane geçersiz | 400 `pre_order_pharmacy_invalid` |
| genel kuralda maliyet `own-company`, distribütör kuralında `distributor` | distribütör kuralı kazanır, siparişe `distributor` yazılır |
| kuralın maliyeti sipariş gönderildikten sonra değişti | sipariş eski değeri taşır |
| eczaneli, deposuz önizleme, üründe distribütör kuralı var | `ruleState = depot-required` |
| yayımlı olmayan ülke kodu | 400 `pricing_destination_invalid`, kapı kapalıyken de; kayıt yok |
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
- [ ] AC-8 (zorunlu) — BRD'de yayımlı olmayan kod 400 `pricing_destination_invalid`, okunamayan küme 503 `pricing_reference_data_unavailable` döner; yazma kapısı kapalıyken de kod bunlardır ve kayıt oluşmaz (S-8).
- [ ] AC-9 (zorunlu) — Yazma kapısı ayarı yokken, `false` ya da okunamaz değerdeyken ülkeli kural oluşturma 400 `pricing_destination_not_enabled`, distribütörlü kural 400 `pricing_distributor_not_enabled`, `costBearer = distributor` seçimi 400 `pricing_cost_bearer_not_enabled` döner; `true` iken üçü de geçer. Kapı kapalıyken var olan ölçütlü kural değerlendirilir, aynı ölçütlerle revize edilir, onaylanır ve emekliye ayrılır (S-9).
- [ ] AC-10 (zorunlu) — Kural deneme, verilen varış ülkesi ve distribütörle siparişin seçeceği **kuralı** seçer ve hiçbir şey kaydetmez; satanı kendisi olmayan distribütör yazma kapısı kapalıyken de 400 `pricing_distributor_invalid` alır (ana distribütörün kuralı DL-3'te, AC-37) (S-10).
- [ ] AC-11 (zorunlu) — Önizleme ile gönderim aynı eczane için aynı varış ülkesini ve aynı kuralı kullanır (S-11).
- [ ] AC-12 (zorunlu) — Gönderilen siparişin varış ülkesi saklanır; eczanenin ülkesi sonradan değişince sipariş değişmez (S-12).
- [ ] AC-13 (zorunlu) — Varış ülkesi bilinmiyorken (boş ya da "Az" gibi tanınmayan) daha özgül bir ülkeli kural varsa satır `destination.unknown` yumuşak bulgusunu alır ve sipariş onaya gider; yoksa bulgu yazılmaz (S-13).
- [ ] AC-14 (zorunlu) — Başka kiracının ölçütlü kuralı değerlendirmeye girmez; depo okuması ve değerlendirici ayrı ayrı ölçülür (gerçek Mongo ile) (S-14).
- [ ] AC-15 (zorunlu) — Değişiklik günlüğü oluşturmada `destinationCountry` ve `distributor` değerlerini gösterir (S-15).
- [ ] AC-16 (zorunlu) — Kural listesi varış ülkesini ve distribütörü kolon ve süzgeç olarak gösterir; boş değer "Bütün ülkeler" / "Bütün distribütörler" yazar; form düzenlemede iki alanı kilitler (S-17).
- [ ] AC-17 (zorunlu) — Yeni metinler 8 resx dosyasında vardır ve `_LayoutTenantShell` ataması korunur (S-18).
- [ ] AC-18 (zorunlu) — Mobil sipariş isteği değişmeden çalışır; yanıta yalnız eklemeli alan gelir (S-16).
- [ ] AC-19 (zorunlu) — Aynı üründe distribütör kuralı ile ülke kuralı varken distribütör kuralı uygulanır; ülke kuralı dönemli olsa da sonuç değişmez (S-19).
- [ ] AC-20 (zorunlu) — Ülke ve distribütörü birlikte taşıyan kural, ikisi de uyduğunda öteki üçünü yener; biri uymuyorsa hiç aday olmaz (S-20).
- [ ] AC-21 (zorunlu) — Başka distribütörün kuralı siparişe uygulanmaz (S-21).
- [ ] AC-22 (zorunlu) — Eczane, başka kiracının hesabı ve depo (satanı kendisi olmayan hesap; üç basamakta ara hesap dahil) kuralın distribütörü olamaz: yazma kapısı kapalıyken de 400 `pricing_distributor_invalid`, kayıt yok; üst hesabı silinmiş hesap olabilir (S-22).
- [ ] AC-23 (zorunlu) — Depo seçili önizleme ile gönderim aynı distribütörle değerlendirilir ve aynı kuralı seçer (S-23).
- [ ] AC-24 (zorunlu) — Önizlemede `ruleState` §4.3.1 tablosunu verir: eczane yok ve üründe etkin ülke kuralı varsa `pharmacy-required` (depo verilmiş olsa da); eczane var ya da ülke kuralı yok, depo yok ve etkin distribütör kuralı varsa `depot-required`; ikisi de eksik ve iki tür kural da varsa `pharmacy-required`; kalanında `final` (S-24).
- [ ] AC-25 (zorunlu) — Aynı değerde iki etkin kural kalsa da seçim okuma sırasından bağımsız olarak hep aynıdır (S-25).
- [ ] AC-26 (zorunlu) — Onay görevinin metni kuralın ülkesini ve distribütörünü gösterir (S-26).
- [ ] AC-27 (zorunlu) — `CostBearer` kapalı listedir: başka değer 400; alanı olmayan eski kural ve alanı göndermeyen istek `own-company` sayılır (S-27).
- [ ] AC-28 (zorunlu) — `CostBearer` hesaba ve parmak izi formülüne girmez: aynı kural anahtarı ve sürümünde iki değer aynı tutarı, bedava adedi, bulguyu, onay gereğini ve `RuleSetFingerprint` değerini verir (S-28).
- [ ] AC-29 (zorunlu) — Düzenleme ve revizyonda alan gönderilmezse kayıtlı değer korunur; değişiklik revizyon onayından geçer, onay metninde ve değişiklik günlüğünde görünür (S-29).
- [ ] AC-30 (zorunlu) — Gönderilen siparişin her satırı kazanan kuralın değerini saklar; kural sonradan değişince sipariş değişmez (S-30).
- [ ] AC-31 (zorunlu) — Distribütörü olmayan siparişte `distributor` seçimli kuralın satırına `own-company` yazılır; kuralsız satırda alan boştur (S-31).
- [ ] AC-32 (zorunlu) — `CostBearer` sipariş, önizleme ve bağlam yanıtlarında, depo ve eczane belgesinde ve dış e-postada yer almaz (S-32).
- [ ] AC-33 (zorunlu) — Form, liste, ayrıntı ve deneme ekranı değeri yerelleştirilmiş etiketle gösterir; ham kod görünmez, etiketler 8 resx dosyasındadır (S-33).
- [ ] AC-34 (zorunlu) — Yeni ölçüt kullanmayan kuralın belgesinde yeni alan adı bulunmaz; alansız eski kural ve sipariş okunur; geri dönüş betiğinden sonra kalan yeni alan sayısı 0'dır; ölçütlü taslak, onaydaki ya da etkin kural varken betik hiçbir şey silmeden durur (gerçek Mongo ile) (S-34).
- [ ] AC-35 (zorunlu) — `pharmacyAccountId` göndermeyen önizleme ve ülkesi seçilmemiş kural deneme ülke bulgusu almaz; önizleme bugünkü satır sonuçlarını verir (eksikliği DL-3'ten sonra `ruleState` söyler, AC-24), deneme `destinationState = not-selected` döner; geçersiz eczane 400 alır (S-35).
- [ ] AC-36 (zorunlu) — Onay ekranında `destination.unknown` iskonto sınırı hücresine yazılmaz, aynı satırdaki yumuşak iskonto bulgusunu gizlemez ve "Neden onayımda?" listesinde yerelleştirilmiş metniyle görünür; listenin ve formun başlığı yalnız sınır aşımından söz etmez (8 resx) (S-36).
- [ ] AC-37 (zorunlu) — Satanın kuralı yoksa ana distribütörün kuralı uygulanır; satanın kuralı ananınkini, ananınki ülke kuralını yener; siparişle ilgisi olmayan distribütörün kuralı aday olmaz; kural deneme aynı alt distribütörle siparişin seçtiği kuralı seçer (S-37).
- [ ] AC-38 (zorunlu) — Distribütörsüz denemede üründe etkin distribütör kuralı varsa `distributorState = required`, yoksa `not-selected` döner (DL-2); deneme ekranı bunu ve `seller-list` ayarında sipariş fiyatının distribütör listesinden geleceğini yazar, `own-list`'te yazmaz (DL-4) (S-38).

## 17. Test Expectations

| No | Sabotaj (üretim kodunda) | Kırmızıya dönen test |
|---|---|---|
| S-1 | Sabotaj: ölçütsüz kurala da ülke ağırlığı ver | AC-1 karakterizasyon testi |
| S-2 | Sabotaj: seçimde ülke ağırlığını kaldır | AC-2 (genel kuralın `RuleKey`'i küçük seçilir; eşitlikte o kazanır) |
| S-3 | Sabotaj: adaylıkta ülke eşitliğini kaldır | AC-3 |
| S-4 | Sabotaj: ülke ağırlığını 1 yap | AC-4 |
| S-5 | Sabotaj: `Overlaps` içinden ülkeyi, ayrı koşuda distribütörü çıkar | AC-5 |
| S-6 | Sabotaj: `Apply` iki ölçütü gövdeden yazsın | AC-6 |
| S-7 | Sabotaj: `Copy` içinden iki ölçütü çıkar | AC-7 |
| S-8 | Sabotaj: okunamayan kümeyi geçerli say; ayrı koşularda yayımlı olmayan kodu kabul et ve kapıyı denetimlerden önce çalıştır | AC-8 (dönen kod karşılaştırılır) |
| S-9 | Sabotaj: kapının varsayılanını açık yap; ayrı koşularda üç kapıyı tek tek kaldır, okunamayan değeri açık say, kapalıyken ölçütlü kuralı adaylıktan çıkar ve ölçütü değişmeyen revizyonu reddet | AC-9 |
| S-10 | Sabotaj: denemede iki ölçütü değerlendirmeye verme; ayrı koşuda distribütörün satan denetimini kaldır | AC-10 |
| S-11 | Sabotaj: önizlemede şirket ülkesini ver | AC-11 |
| S-12 | Sabotaj: siparişi okurken ülkeyi eczaneden yeniden oku | AC-12 |
| S-13 | Sabotaj: bilinmeyen ülkeyi sessizce geç; ayrı koşuda ülkeyi `Normalize` ile tanı | AC-13 |
| S-14 | Sabotaj: depo okumasından kiracı süzgecini çıkar (test depoyu doğrudan okur); ayrı koşuda depo ve değerlendiricideki (`PricingEvaluator.cs:48-49`) iki süzgeci birlikte çıkar | AC-14 |
| S-15 | Sabotaj: `Fields` içinden iki satırı sil | AC-15 |
| S-16 | Sabotaj: `PreOrderInput`'a zorunlu alan ekle | AC-18 |
| S-17 | Sabotaj: düzenlemede iki alanın kilidini ve boş değer metnini kaldır | AC-16 (Diten.Web.Tests) |
| S-18 | Sabotaj: Arapça resx dosyasından bir yeni anahtarı sil | AC-17 (Diten.Web.Tests) |
| S-19 | Sabotaj: distribütör ağırlığını 4 yap | AC-19 |
| S-20 | Sabotaj: distribütör doluyken ülke ağırlığını sayma | AC-20 (test `RuleKey` sırasını ters kurar) |
| S-21 | Sabotaj: adaylıkta distribütör eşitliğini kaldır | AC-21 |
| S-22 | Sabotaj: satan denetimini, ayrı koşuda tür denetimini kaldır; ayrı koşuda ara hesabı kabul et | AC-22 (dönen kod karşılaştırılır) |
| S-23 | Sabotaj: önizlemede distribütörü değerlendirmeye verme | AC-23 |
| S-24 | Sabotaj: `ruleState` değerini hep `final` döndür; ayrı koşularda eksik eczaneyi sayma ve iki eksikte önceliği ters çevir | AC-24 |
| S-25 | Sabotaj: seçimden son iki sıralama ölçütünü sil | AC-25 (kurallar ters sırada verilir) |
| S-26 | Sabotaj: onay metninden distribütörü, ayrı koşuda ülkeyi çıkar | AC-26 |
| S-27 | Sabotaj: liste denetimini kaldır; ayrı koşuda eksik alanı `distributor` say | AC-27 |
| S-28 | Sabotaj: `distributor` seçiliyken iskontoyu tutardan düşme; ayrı koşuda değeri parmak izine ekle | AC-28 (aynı anahtar ve sürümle iki değer) |
| S-29 | Sabotaj: `Apply` alanı gövdeden koşulsuz yazsın; ayrı koşuda onay metninden çıkar | AC-29 |
| S-30 | Sabotaj: sipariş okunurken değeri kuraldan yeniden oku; ayrı koşuda genel kuralın değerini yaz | AC-30 |
| S-31 | Sabotaj: distribütör yokken kuralın değerini aynen yaz; ayrı koşuda kuralsız satıra `own-company` yaz | AC-31 |
| S-32 | Sabotaj: değeri depo nüshasının modeline ekle; ayrı koşuda yanıt eşlemesindeki çıkarmayı kaldır | AC-32 |
| S-33 | Sabotaj: listede ham kodu yaz; ayrı koşuda Arapça etiketi sil | AC-33 (Diten.Web.Tests) |
| S-34 | Sabotaj: `SetIgnoreIfNull`'u kaldır; ayrı koşularda `own-company`'yi yaz, betikten bir alanı ve durma koşulundan onaydakileri çıkar | AC-34 |
| S-35 | Sabotaj: eksik eczaneyi bilinmeyen ülke say; ayrı koşularda ülkesiz denemeyi bilinmeyen ülke say ve geçersiz eczaneyi yok say | AC-35 |
| S-36 | Sabotaj: bulgu kodunun önekini `discount` yap; ayrı koşuda Arapça `Why_me_soft` metnini eskisine döndür | AC-36 (Diten.Web.Tests; kod sabit yazılmaz, `PricingReasonCodes.cs`'ten okunur) |
| S-37 | Sabotaj: ana eşleşmesini kaldır; ayrı koşularda satan ile anayı eşit say ve denemede anayı çözme | AC-37 (ananın kuralı aynı gün başlar ve `RuleKey`'i küçük seçilir; eşitlikte o kazanır) |
| S-38 | Sabotaj: distribütörsüz denemede hep `not-selected` dön; ayrı koşularda ekrandan iki bilgi satırını tek tek kaldır | AC-38 (ekran yarısı Diten.Web.Tests) |

Ölçütlü kural isteyen testler yazma kapısını test ayarıyla açar; böylece oluşturma yolu DL-1'de uçtan ölçülür. Mevcut kural ve değerlendirme testleri
(`PricingEvaluationTests.cs`, `PricingRuleAndFxTests.cs`) değişmeden yeşil kalır. Web için `verify_datatable_page.py` çalıştırılır.

## 18. Ready-for-dev Checklist

- [x] Künye, düzen, doğrulama, hata yolu, yetki, Gateway, denetim bölümleri yazılı.
- [x] Tur gerekiyor mu: tur yok (UXH-001).
- [x] Sahip kararları K-HU-1, K-HU-4, Y-1 ve Y-2 işlendi.
- [x] S-W (K-DF-4 bununla kapandı) ve S-X sahip onayıyla işlendi (karar kaydı, Dokuzuncu tur).
- [x] K-HU-2, K-HU-3, K-HU-5 ve Y-10 ek sahip onayıyla işlendi (karar kaydı, Onuncu tur).
- [x] S-BB ve S-DD sahip onayıyla işlendi (karar kaydı, On birinci tur). Sahip yanıtı bekleyen dilim yok.
- [ ] CT-APR-02 bağımsız inceleme (tur 1: UYGUN DEĞİL, 18 bulgu; tur 2: KOŞULLU, 10 bulgu; tur 3: KOŞULLU, 3 bulgu revizyon 8'de işlendi; tur 4 bekliyor).
- [x] `ready-for-dev` sahip kararı (2026-12-26, karar kaydı).
- [ ] Aynı SHA'ya CT-APR-01 onay satırı.
- [x] Kayıt defteri satırı var.

### Kararlar

| No | Karar | Kaynak | Pakette |
|---|---|---|---|
| K-HU-1, Y-1, Y-2 | Kural distribütöre de bağlanır; ikisi birlikteyse distribütörünki geçerlidir; distribütör kuralı bütün depolarını kapsar | sahip, 2026-12-25 | §4.1, §4.2, AC-19…AC-26 |
| K-HU-2 | Varış ülkesi = eczanenin ülkesi | sahip onayladı, 2026-12-25 (karar kaydı, Onuncu tur) | §4.3, AC-11, AC-12 |
| K-HU-3 | Ülke bilinmiyorsa yumuşak bulgu → yönetici onayı | sahip onayladı, 2026-12-25 (karar kaydı, Onuncu tur) | §4.3, AC-13, AC-36 |
| K-HU-4 | Maliyeti kimin üstlendiği kuralda seçilir: şirketimiz ya da distribütör | sahip, 2026-12-25 («bence bunu iskontaya seçim gibi ekleyelim…»; CT özetine «hepsi tamam») | §4.2.1, AC-27…AC-33 |
| Y-10 | Kuralda seçilmemişse maliyet şirketimize yazılır | sahip, 2026-12-25 («tamam») | §4.2.1, AC-27 |
| Y-10 ek | Alanı olmayan eski kural ve distribütörsüz sipariş de şirketimiz sayılır; iskonto ve MF için tek seçim | sahip onayladı, 2026-12-25 (karar kaydı, Onuncu tur) | §4.2.1, AC-27, AC-31 |
| K-DF-4 / S-W | Üst hesabı distribütör olan hesap depodur; bir depo kaydı tek distribütöre bağlıdır | sahip onayladı, 2026-12-25 (karar kaydı, Dokuzuncu tur) | §4.1, AC-22 |
| S-BB | Temsilci kendi ülkesindeki depolardan, iskonto sınırı daha geniş olanı da serbestçe seçebilir | sahip onayladı, 2026-12-25 (karar kaydı, On birinci tur) | §4.3.1 |
| S-DD | Alt distribütör ananın kuralıyla iskonto alınca "distribütör" maliyeti anaya; genel ya da ülke kuralında siparişi satan alt distribütöre yazılır | sahip onayladı, 2026-12-25 (karar kaydı, On birinci tur) | §4.2.1 |
| S-X | Alt distribütörün kendi kuralı varsa o, yoksa ana distribütörünki; sonra ülke, genel | sahip onayladı, 2026-12-25 (karar kaydı, Dokuzuncu tur) | §4.2, AC-37 |
| — | Maliyet temsilciye dönmez; yazma kapısı kapalı başlayan sunucu ayarıdır ve denetimlerden sonra çalışır; eczanesiz önizleme bugünkü sonucu ve eksikliği söyler; deneme yalnız kural seçimini gösterir | CT kararı | §4.2, §4.2.1, §4.3, §4.3.1, §12 |
| K-HU-5 | Mevcut forma ve listeye alan; mockup yok | sahip onayladı, 2026-12-25 (karar kaydı, Onuncu tur) | §11 |

### Bulgu → nerede kapandı

**Tur 3 (9d848021), revizyon 8:**

| Bulgu | Nerede |
|---|---|
| F-1 eczanesiz önizleme sonucu kesin gösteriyordu | §4.3.1 tablosu, §7, §13, Mobil notu, AC-24, AC-35 |
| F-2 deneme siparişin sonucunu her durumda vermez | §4.2 "Kural deneme", §11, §12, §13, AC-10, AC-38 |
| F-3 canlı koşulunu tutan teknik engel yoktu | §12 "Yazma kapısı", §7, §5, AC-9, dilim tablosu |
| Raporun iki notu (varsayılan değer, keşif çıkışı) | §19, §0 |

**Tur 2 (034667fa), revizyon 7:**

| Bulgu | Nerede |
|---|---|
| F-1 geri dönüşte taslak ve onaydaki kurallar | §4.4, §13, AC-34 |
| F-2 yazma kapısının yeri | §12 "Yazma kapısı", AC-8, AC-22 |
| F-3 "eczane yok" ile "ülke bilinmiyor" | `DestinationUnknown`, §4.3, AC-35 |
| F-4 canlı koşulu eksikti | §7, Handoff; karar kaydı sıra 14 |
| F-5 deneme anayı bilmiyordu | §4.2, AC-37, DL-3 |
| F-6 depo seçerek geniş sınır | §4.3.1; S-BB, sahip onayladı |
| F-7 maliyet kime yazılır | §4.2.1; S-DD, sahip onayladı |
| F-8 yanlış başlık metni | §4.3, §5, AC-36 |
| F-9 komşu paketin satırı | MOD-0156-FU04 §7 |
| F-10 zayıf sabotajlar, onay kartı | S-36, S-37; aşağıdaki F-18 satırı |

**Tur 1 (ef2b0ad6), revizyon 6:**

| Bulgu | Nerede |
|---|---|
| F-1, F-3 metin ve sözleşme dosyaları kapsamda yoktu | §5, dilim tablosu |
| F-2 eski sürüm yeni alanı okuyamaz | §4.4, AC-34 |
| F-4 bulgu iskonto hücresine düşüyordu | `destination.unknown`, §4.3, AC-13, AC-36 |
| F-5 `ruleState` metni | §4.3.1; MOD-0168-FU02 DL-6 |
| F-6 maliyet temsilciye dönüyordu | §4.2.1, §8, AC-30, AC-32, Mobil notu |
| F-7 AC-28 sağlanamazdı | §4.2.1, AC-28 |
| F-8 K-DF-4 kesin kural gibiydi | sahip onayladı (S-W); künye, §4.1, Kararlar |
| F-9 üç basamak ve silinmiş üst hesap | ortak çözümleyici, §4.1, §13, AC-22 |
| F-10 eczanesiz ve geçersiz eczaneli önizleme | §4.3, §13, AC-35 |
| F-11 depo seçerek geniş sınır | §4.3.1; MOD-0168-FU02 DL-3 |
| F-12 bekleyen kararlar dilimde yoktu | dilim tablosu, Handoff |
| F-13 ekran dar kuralı genel gösteriyordu | yazma kapısı DL-4 canlı olmadan açılmaz, §7, §12, AC-9 |
| F-14, F-15 zayıf sabotajlar | S-2, S-8, S-14, S-26 |
| F-16 ülke iki alanda | §4.3 |
| F-17 onay metninin dili | §4.1 |
| F-18 onay kartı | revizyon satırları; Kararlar tablosundaki işaret |

**Önceki revizyonlar:**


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
- `EvaluationRequest` iki paketin ortak sözleşmesidir (MOD-0156 §4.6.1, MOD-0168 §4.2): yeni üyeler sonda ve varsayılanı
  `null`, `DestinationUnknown` için `false`.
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
| `COMPRICINGTRIAL` | giriş adımı: varış ülkesi ve distribütör; deneme kural seçimini gösterir, siparişin fiyatı farklı olabilir |

`Help.{KOD}.Step{n}` metinleri 7 dilde güncellenir; yeni sayfa ve yeni adım yok, `PageHelpCatalog` ikonları aynı. Tur yok.

## Mobil notu

Eklemeli, kırıcı değil. Sipariş isteği değişmez. **Önizlemede `pharmacyAccountId` ve `depotAccountId` her zaman gönderilmelidir:** ikisi de isteğe bağlı kalır, ama
eczane yoksa ülke kuralı, depo yoksa distribütör kuralı sonuca girmez ve gönderim 422 alabilir. Sipariş yanıtına `destinationCountryCode`, önizleme yanıtına `ruleState` gelir;
maliyet seçimi (`costBearer`) gönderilmez.
Aynı satırlar eczanenin ülkesine ve seçilen depoya göre farklı sınır alabilir; önizleme sonucu gösterilir, istemci kural
hesaplamaz. `ruleState = depot-required` ise sınırların depo, `pharmacy-required` ise eczane seçilince değişebileceği
söylenir; tanınmayan `ruleState` değeri "kesin değil" sayılır. Yeni bulgu kodu
`destination.unknown`; tanınmayan bulgu kodu genel uyarı olarak gösterilmelidir.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Kuralda varış ülkesi ve distribütör, en özgül kural seçimi, çakışma, kural deneme, onay metni, maliyet seçimi, hata metinleri; kapalı başlayan yazma kapısı ayarı (AC-1…AC-10, AC-14, AC-15, AC-19…AC-22, AC-25…AC-29, AC-34) | Entity Fields, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Sipariş varış ülkesini verir, bilinmeyen ülke davranışı ve metni; denemede eksik ölçüt bilgisi (AC-11…AC-13, AC-18, AC-34…AC-36, AC-38) | Entity Fields, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Sipariş distribütörü verir, `ruleState`, satırda maliyet kopyası, ana distribütörün kuralı (AC-23, AC-24, AC-30…AC-32, AC-34, AC-37) | Entity Fields, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Kural ekranları, kural deneme ekranı, yardım metni; yazma kapısını açmaz (AC-16, AC-17, AC-33, AC-38) | Layout & Shell Contract, Frontend File Contract, Page Help (UXH-001), Acceptance Criteria | CT-E2 | plan kimliği yok | plan satırı yok |

### Dilim tahmini ve bağımlılık

| Dilim | Beklediği (kod) | Beklediği (sahip yanıtı) | Boyut | Kod süresi (kod ajanı) |
|---|---|---|---|---|
| DL-1 | MOD-0156-FU04 DL-1 (çözümleyici) | — | orta (~30 dosya, 8'i resx; ~1.100 satır) | ~2 saat |
| DL-2 | DL-1 | — | orta (~27 dosya, 16'sı resx; ~500 satır) | ~1,25 saat |
| DL-3 | DL-2, MOD-0168-FU02 DL-1, MOD-0156-FU04 DL-2 | — | küçük (~10 dosya, ~500 satır) | ~1 saat |
| DL-4 | DL-3, MOD-0168-FU02 DL-2 | — | orta (~21 dosya, çoğu resx) | ~1,25 saat |

Paketlerin ortak sırası: karar kaydı § "Dilim sırası" (tek tablo).

Boyut kıyası: MOD-0168-FU01 DL-1 8 dosya / 696 satır, DL-3 14 dosya / 811 satır (`git show --shortstat`). Süre tahmindir, ölçüm
değildir; derleme ve test dahildir, inceleme, onay ve ekran denemesi dahil değildir.

## Handoff

- **Sahibe:** bu paketin hiçbir dilimi sahip yanıtı beklemez.
- **CT'ye:** CT-APR-02 incelemesi.
- **Sıra:** DL-1, MOD-0156-FU04 DL-1'den sonra; DL-3, MOD-0168-FU02 DL-1'den ve MOD-0156-FU04 DL-2'den sonra; DL-4, MOD-0168-FU02 DL-2'den sonra.
- **Dağıtım listesine:** `Commercial:Pricing:ScopedRuleWritesEnabled = true` yalnız §7'deki dört koşul tamamlanınca, elle, bütün CRM örneklerinde.
- Bu paket kod, commit, push ya da dağıtım izni değildir.
