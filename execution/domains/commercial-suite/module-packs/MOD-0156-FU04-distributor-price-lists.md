---
id: MOD-0156-FU04
name: Distributor Price Lists
parent: MOD-0156
parent_name: Price Lists & Discount Guardrails
siblings: MOD-0156-FU03 (Destination Country And Distributor In Discount Rules) · MOD-0168-FU02 (Distributor As Seller — sipariş yanı) · MOD-0156-FU05 (Distributor Self-Service Price Entry — paralel hat)
domain: commercial-suite
service: Diten.CrmService
frontend: frontend/Diten.Web (mevcut fiyat listesi ekranlarına alan; yeni ekran yok — K-DF-7)
shell: tenant
golden_reference: compact
data_mode: server
screens: PriceLists (liste + form + ayrıntı + içe aktarma, mevcut)
entity_base: EntityBase (yeni entity yok; `PriceList` ve `PriceListImport`'a eklemeli alan)
status: draft
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0156-fu04-distributor-price-lists
started: 2026-12-25
target: TBD (CT-APR-02 + ready-for-dev + CT-APR-01 sonrası)
form_field_count: 7
decision_ids: [K-DF-1, K-DF-2, K-DF-3, K-DF-4, K-DF-5, K-DF-6, K-DF-7, K-DF-8]
predecessor: MOD-0156 (fiyat listesi, içe aktarma, onay, değerlendirme)
consumers: MOD-0168-FU02 (sipariş distribütör listesinden fiyatlanır) · MOD-0156-FU05 (distribütörün kendi yayımladığı liste aynı kayıtta tutulur) · Web fiyat ekranları
dependencies:
  - MOD-0156 (ana paket — fiyat listesi kayıt sistemi)
  - MOD-0149 (Account — distribütör ve depo; salt okuma)
  - MOD-0048 (BRD `currency-minor-units`; salt okuma)
  - MOD-0290 (MDM ürün; mevcut okuma)
  - MOD-0023 (dört göz onayı; değişmez)
  - Platform bildirim kataloğu ve şablonları (yalnız DL-5; beyan edilmiş dokunuş, XMC-001)
---

# MOD-0156-FU04 — Distribütör ve depo fiyat listeleri

> **TASLAK — kod izni vermez.** Sıra: CT-APR-02 bağımsız inceleme → `ready-for-dev` sahip kararı → aynı SHA'ya CT-APR-01
> onay satırı → kod.
>
> **Ne getirir:** bir fiyat listesi artık bir distribütörün ya da onun bir deposunun olabilir; Excel'den ya da ekrandan elle
> girilir. Yenisi yayımlanana dek distribütörün son geçerli listesi kullanılır. Şirketimizin kendi listesi ayrı yaşamaya
> devam eder ve hiçbir sonucu değişmez.
>
> **Kararlar:** `docs/records/decisions/2026-12/rc4-rc5-owner-decisions-01.md` (paketlerin dilim sırası da orada, tek tabloda).
>
> **Kod kanıtı:** `dosya:satır` atıfları `origin/main` 911ed3a72'den ölçüldü, 2026-12-25. Ölçülmeyen yerde "ölçülmedi" yazar.
>
> **Revizyon 2 (2026-12-25):** K-DF-1 (Excel ve elle giriş) ve K-DF-3 (son geçerli liste) sahip kararları işlendi, öteki altı
> karar kapandı; main ölçümü düzeltmeleri yapıldı. Bulgu tablosu §18'de.
>
> **Revizyon 3 (2026-12-25):** K-DF-1 değişti: distribütörün kendi girişi ertelenmez, MOD-0156-FU05 olarak **paralel** yürür; bu paket
> onu beklemez. Giren kişi için ayrı alan kaldırıldı (kimlik zaten saklanıyor); atıflar 911ed3a72'de yeniden ölçüldü.
>
> **Revizyon 4 (2026-12-25):** distribütörün kendi girdiği liste bizim onayımız olmadan yayımlanır (MOD-0156-FU05); bu paketin, yani
> **bizim ekibin** girdiği listenin iki kişilik onayı değişmedi.
>
> **Revizyon 5 (2026-12-25):** K-DF-6 kapandı: iki kişilik onay kalır, distribütöre bilgi e-postası gider (§4.7, DL-5). Distribütörün
> **onayı** MOD-0156-FU05 DL-7'dedir; bu paket onu beklemez. Y-3 ve K-DF-3 ekini sahip onayladı.

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0156-FU04 --name "Distributor Price Lists" --parent MOD-0156` | çıkış 0, `OK  MOD-0156-FU04: proven against Blueprint/registry.` | 911ed3a72, 2026-12-25 |
| Numara boş mu | Araç bunu ölçmez. Ayrı bakıldı: paket klasöründe ve en yeni 120 dal / uzak ref'te bu numara yok; FU01 ve FU02 dolu, FU03 kardeş paket | `git ls-tree`, 2026-12-25 |
| Mükerrer | `--discover "distributor price list"` → çıkış 3 "inceleme gerekli"; bulguların hepsi MOD-0156'nın kendisi (ana paket), mükerrer değil; rapor-sha256 `68fcb71db0633ddeba34ed6ec018c8877953a274c15389e258d57e0ce7770845` | 2026-12-25 |

**Neden iki paket (bu paket + MOD-0168-FU02).**
1. Kayıt sistemleri ayrı: liste MOD-0156'nın, sipariş MOD-0168'in; izin ön ekleri de ayrı (`commercial.price-lists.*`,
   `commercial.pre-orders.*`).
2. MOD-0156 §6 `Features/Commercial/PreOrders/**` yolunu korur; iki taraf birbirine yalnız değerlendirme arayüzüyle değer.
3. Liste yanı sipariş dosyalarına dokunmaz; ikisi ayrı ayrı ilerleyebilir.
4. Riskleri ayrı: burada yanlış liste seçimi; orada mobil sözleşme, dış belge ve Platform şablonları.

Kayıt defteri satırı bu pakette yazılmadı; CT işidir.

## 1. Module Summary

**Amaç.** Eczaneye biz satmıyoruz; distribütör satıyor. Fiyat onun listesinden, onun para biriminden gelmeli. Liste distribütöre
ve depoya göre değişebilir; haftalık ya da aylık yenilenir, bazen gecikir.

**Hedef kullanıcı.** Listeyi giren ekip, onaylayan ikinci kişi; sipariş ekranı yalnız sonucu okur.

**Bugün.** Elle giriş **var**: liste formunda kalem ekleme, değiştirme ve silme (`PriceLists/_Form.cshtml`, `form.js:60-74`, `:110`),
sunucuda aynı denetim (`PriceListItemWriter.cs:25-48`). Excel içe aktarma da var. İkisi de yalnız şirketimizin listesi içindir.
Liste şirketimiz × ülke için tektir, ülke şirketten alınır (`PriceList.cs`, `PriceListCommandHandlers.cs:105-111`).
Distribütör ya da depo alanı yoktur.

**Kapsam içi:** listenin sahibi olarak distribütör / depo; yürürlük ve çakışma anahtarı; son geçerli liste kuralı; değerlendirmenin
bu listeyi okuyabilmesi; distribütör listesinin **bizim ekipçe** Excel'den ve elle girilmesi; liste ekranları.

**Kapsam dışı (adıyla):**

| Konu | Nerede |
|---|---|
| Distribütörün kendi girişi; bizim girdiğimiz listeyi portalda onaylaması | MOD-0156-FU05 — paralel hat, ayrı onay |
| Siparişte satan taraf, belge, e-posta, fiyat kaynağını açma | MOD-0168-FU02 |
| Varış ülkesine ve distribütöre göre iskonto | MOD-0156-FU03 |
| Kural yoksa kapalı (RC-2) | dokunulmaz; §19 çelişki notu |
| Sipariş yöneticisi onayı (RC-3) | ayrı iş |
| Çok depolu tek ekran siparişi (RC-6) | ayrı iş; sipariş başına tek depo kalır |
| Depo stoğu gösterimi / paylaşımı | ayrı iş; depo stoğu MOD-0173 envanteri değildir |
| Sipariş takibi (RC-7), gerçek satış (RC-8) | ayrı işler |
| Ticari müşteri profili | Program T |

## 2. Ownership and Boundaries

| Bilgi | Sahip | Bu paket |
|---|---|---|
| Fiyat listesi, kalem, sürüm, onay | MOD-0156 | alan ekler |
| Distribütör ve depo kaydı, üst / alt bağı | MOD-0149 Account | okur, yazmaz |
| Para birimi kodları | MOD-0048 | doğrular |
| Hangi deponun hangi distribütöre bağlı olduğu | MOD-0149 (K-DF-4) | bilmez; değerlendirmeye hesap sırasını çağıran verir |

## 3. Owned Objects

| Nesne | Değişiklik | Dilim |
|---|---|---|
| `PriceList` | `SellerAccountId`, `SellerAccountName`, `SellerAccountCode`, `EntryOrigin` | DL-1 |
| `PriceListPhases` | `expired-in-use` (yalnız distribütör listesinde) | DL-1 |
| `PriceListInput`, `PriceListDto`, liste süzgeci | aynı alanlar | DL-1 |
| `ListPublishedAsync`, `ListPublishedForAsync` | liste sahibi anahtara girer | DL-1 |
| `EvaluationRequest`, `IPriceResolver` | isteğe bağlı `SellerAccountIds` | DL-2 |
| `PriceListRef` | `SellerAccountId`, `SellerAccountName`, `ValidTo`, `Expired` (sonda, varsayılanlı) | DL-2 |
| `PriceListImport`, yükleme gövdesi | liste sahibi alanları | DL-3 |
| Fiyat listesi ekranları | alan, kolon, süzgeç | DL-4 |
| `commercial.pricelist.sellerinformed` bildirim olayı ve şablonu | yeni (Platform kataloğu) | DL-5 |

Yeni komut, koleksiyon, uç, izin anahtarı: **yok**.

## 4. Entity Fields

### 4.1 Liste sahibi

| Alan | Tür | Zorunlu | Kural |
|---|---|---|---|
| `SellerAccountId` | Guid? | hayır | `null` = şirketimizin kendi listesi; doluysa Account, türü `distributor` ya da `wholesaler`, silinmemiş |
| `SellerAccountName`, `SellerAccountCode` | string? | sunucu yazar | oluşturma anındaki ad ve kod |
| `EntryOrigin` | string? | sunucu yazar | `own-team`; `seller` değerini yalnız MOD-0156-FU05'in yayım adımı yazar |

- **Kim girdi, zaten saklanıyor.** `CreatedBy` / `UpdatedBy` ad değil, belirteçteki kullanıcı kimliğidir (`HttpActorContext.cs:32`); ayrı
  alan açılmaz. `EntryOrigin` fiyatı hangi tarafın verdiğini, `SellerAccountId` listenin kimin olduğunu söyler. Gövdedeki değer yok sayılır.
- **MOD-0156-FU05 ile sınır.** Distribütör bu paketin uçlarına girmez. Kendi taslağını yazar ve yayımlar; o paketin yayım adımı otomatik
  denetimlerden sonra `EntryOrigin = seller` listesini doğrudan `published` olarak üretir. Bu paketin üç yolu (form, sürüm, içe aktarma)
  `own-team` listesidir ve iki kişilik onaydan geçer; onay bugünkü gibi listeyi yayımlar. Distribütörün etkin hesabı olduğunda araya giren onay
  adımını o paketin DL-7'si ekler. Değerlendirme iki kaynağı ayırmaz.
- **Tek alan yeter.** Depo da distribütör de Account'tır; liste ikisinden birine ait olur. Ayrı distribütör ve depo alanı
  tutulmaz; hangisinin önce geleceği değerlendirme anında belirlenir (§4.3).
- Şirketimiz (`LegalEntityId`) her listede zorunlu kalır: distribütör listesi "bu şirketin ürünleri için, bu distribütörün
  fiyatı" demektir.
- `SellerAccountId` oluşturmadan sonra değişmez (şirket gibi); yeni sürüm (`CreatePriceListVersionCommand`) onu taşır.
- `SellerAccountId` için sınıf eşlemesi zorunlu: `nullableStringGuid` (`DependencyInjection.cs:1465-1473`). Eşleme unutulursa süzgeç sessizce
  boş döner (AC-9).

### 4.2 Ülke ve para birimi

| | Şirketimizin listesi | Distribütör / depo listesi |
|---|---|---|
| Ülke | şirketten (bugünkü) | Account `CountryRef`, `CountryCodes.Normalize` ile; elle girilmez |
| Para birimi | listede seçilir, BRD'de doğrulanır | aynı; öneri değeri yok, çünkü Account'ta para birimi yok |
| KDV | kalemde | kalemde |

Hesabın ülkesi boş ya da tanınmıyorsa liste oluşturulamaz: 400 `price_list_seller_country_missing`.

### 4.3 Hangi liste yürürlükte

- Anahtar bugün (şirket, ülke); yeni anahtar **(şirket, ülke, liste sahibi)** — şirketimizin listeleri için. Distribütör listesinde
  ülke anahtara girmez, sahip yeterlidir: (şirket, liste sahibi).
- **Şirketimizin listesi:** `InForceOn` aynen (`PricingCommon.cs:104-109`): günün en son başlayan listesi; süresi bittiyse yürürlükte
  liste yoktur, eskisine düşülmez.
- **Distribütör / depo listesi (K-DF-3):** ayrı kural `LastValidOn`: başlangıcı gelmiş yayımlı listelerin en geç başlayanı. Bitiş
  tarihi listeyi düşürmez, yalnız `Expired = ValidTo < gün` işaretini koyar. Yeni liste kendi başlangıç günü gelince öncekinin yerini
  alır; o güne kadar eskisi kullanılır. Süre için üst sınır yoktur; bitiş tarihi ekranda ve siparişte görünür.
- Çağıran sıralı bir hesap listesi verir (depo, sonra distribütör). Seçim iki turludur: **önce** süresi dolmamış listesi olan ilk
  hesap; hiçbirinde yoksa süresi dolmuş son listesi olan ilk hesap. Böylece güncel distribütör listesi varken eski depo listesi
  kullanılmaz (Y-3).
- **Bütün satırlar seçilen tek listeden fiyatlanır.** Ürün bazında iki listeden karışık fiyat alınmaz: siparişte tek liste kaydı
  saklanır. Listede olmayan ürün bugünkü gibi sert bulgu alır (`price.sku-not-in-list`).
- `Expired` bir bulgu değildir. Yumuşak bulgu siparişi yönetici onayına yollardı (`PreOrderCommandHandlers.cs:489-492`); karar engel
  değil bilgi istiyor. Bilgi `PriceListRef` ile döner; ekran ve sipariş kaydı MOD-0168-FU02'dedir.
- Hiçbir hesabın başlamış yayımlı listesi yoksa sonuç adet kipidir.
- Liste ekranında bitişi geçmiş ama kullanılan distribütör listesi `expired-in-use` evresini alır; bugünkü `past` yazılsaydı ekran
  "geçmiş" derken sipariş o listeyi kullanırdı (`PricingCommon.cs:92-95`).
- `SellerAccountIds` verilmezse (`null`) davranış bugünküdür: yalnız şirketimizin listesi. Boş dizi "distribütör listesi yok"
  demektir; şirketimizin listesine düşülmez.
- Şirketimizin okuması distribütör listelerini **görmez** (süzgeç `SellerAccountId = null`; alanı olmayan eski belge de eşleşir).

### 4.4 MF, iskonto ve parmak izi

- Kurallar şirketimizindir ve yüzde / adet üzerindendir; distribütör listesinin para birimiyle aynı şekilde çalışır.
- Hiç liste yoksa iskonto girilemez, MF ve adet sınırı çalışır (bugünkü "adet" kipi). Süresi dolmuş listede iskonto girilir.
- `RuleSetFingerprint` formülü değişmez: kullanılan listenin kimliği ve sürümü zaten içindedir
  (`PricingEvaluator.cs:229-234`). Depo listesinden distribütör listesine geçiş parmak izini değiştirir.

### 4.5 Eski kayıtlar

| Kayıt | Yeni alanı nasıl okur | Taşıma |
|---|---|---|
| mevcut listeler, taslaklar, onaydakiler | sahip `null` = şirketimizin listesi; `EntryOrigin` `null` = `own-team` | yok |
| mevcut içe aktarmalar | `null` | yok |
| mevcut siparişler | saklı fiyat aynen | yok |
| kurallar | etkilenmez | yok |

**Geri dönüş uyarısı.** İlk distribütör listesi yayımlandıktan sonra eski CRM sürümüne dönülürse eski kod bu listeyi, ülkesi
şirketimizin ülkesiyle aynıysa, şirketimizin listesi sanabilir. Yayımlı listeyi yürürlükten kaldıran bir komut bugün yoktur
(`PricingControllers.cs:34-88`; `discard` yalnız taslakta); geri dönüş, o listelerin veri düzeltmesiyle birlikte ve ayrı izinle yapılır.

### 4.6 İndeks

| İndeks | Alanlar | Amaç |
|---|---|---|
| `ix_commercial_price_lists_tenant_le_seller_status_from` (yeni) | TenantId, LegalEntityId, SellerAccountId, Status, ValidFrom | distribütör listesinin okunması |
| `ix_commercial_price_lists_tenant_le_country_status_from` (mevcut, `DependencyInjection.cs:2402-2405`) | aynen | şirketimizin listesi |

Aynı gün başlayan iki listeyi engelleyen kontrol bugünkü gibi onay anındadır, tekil indeks değildir.

### 4.7 Distribütöre bilgi e-postası (K-DF-6)

Sahip: «evet hatta distributöre de mail onay falan gitsin». Bu paket e-postayı, MOD-0156-FU05 onayı getirir; aşağıdaki ayrıntı yazar
yorumudur.

- **Ne zaman:** satıcılı `own-team` liste ikinci kişimizin onayıyla `published` olunca, bir kez. Form, sürüm ve Excel aynı. Şirketimizin
  listesinde ve taslakta gitmez.
- **Kime:** liste sahibinin hesap kartındaki e-posta (`Account.ResponsiblePersonEmail`, `Account.cs:36`), o hesabın ülkesinin dilinde
  (`ExternalRecipientLanguages.ForCountry`, `ExternalRecipientLanguage.cs:30`). Yanıt adresi listeyi giren kişidir. Adres boşsa e-posta
  gitmez, günlüğe yazılır.
- **İçerik:** şirketimizin adı, başlangıç tarihi, ürün sayısı ve "yanlışlık varsa yanıtlayın". Fiyat, ek ve bağlantı yok: hesabı olmayanın
  açabileceği bir ekran yok.
- **Yol:** `IPlatformNotificationClient` (`PlatformNotificationClient.cs:21-116`), iç anahtarla. Onay kaydı yazıldıktan **sonra** gönderilir;
  hata yayımı bozmaz (`PreOrderNotifications.cs:159-169` deseni). Yineleme anahtarı listenin kimliğidir.

## 5. Repo Scope

| Yol | Dilim |
|---|---|
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Commercial/PriceList.cs`, `Repositories/Commercial/IPricingRepositories.cs` | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Persistence/Repositories/Commercial/PricingRepositories.cs`, `DependencyInjection.cs` (eşleme, indeks) | DL-1, DL-3 |
| `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Commercial/Pricing/PricingCommon.cs` (evre, `LastValidOn`), `PricingHistory/PricingHistoryFeature.cs` (evre sözlüğü) | DL-1, DL-2 |
| `Features/Commercial/Pricing/PriceLists/`, `PricingApproval.cs`, `PricingReasonCodes.cs` | DL-1 |
| `Features/Commercial/Pricing/Evaluation/`, `Contracts/` | DL-2 |
| `PriceListImport.cs`, `Features/Commercial/Pricing/PriceListImports/` | DL-3 |
| `frontend/Diten.Web/Views/Commercial/PriceLists/`, ilgili JS, `CommercialPricingController.cs`, resx | DL-4 |
| `Features/Commercial/Pricing/` (e-posta); Platform: `CrmManifestProvider.cs`, `NotificationTemplateSeed.cs` ve yanına fiyat listesi şablonu; yardım metni resx | DL-5 |
| `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/Commercial/Pricing/` | hepsi |

**Anahtarı okuyan yerler (ölçüldü; hepsi aynı dilimde değişir):** `PriceResolver.cs:45`, `PriceListImportHandlers.cs:160`,
`PriceListCommandHandlers.cs:50`, `PriceListQueryHandlers.cs:89` ve `:223`, `PricingApproval.cs:100`. Liste sahibi depoya
**zorunlu parametre** olarak eklenir; böylece unutulan bir çağrı derlenmez. `InForceOn` iki yerde okunur
(`PriceResolver.cs:47`, `PriceListImportHandlers.cs:161`); distribütör listesinde ikisi de `LastValidOn` kullanır.

## 6. Protected Paths

`Features/Commercial/PreOrders/**` (MOD-0168), `Features/Account/**` (yalnız okuma), `gateway/**`, `services/Diten.Platform/**`
(tek istisna: DL-5'in §5'teki dosyaları, XMC-001 izniyle),
`services/Diten.MdmService/**`, `_Layout.cshtml`, `.antigravity/**`, kural dosyaları (MOD-0156-FU03).

## 7. Dependencies

| Bağımlılık | Durum |
|---|---|
| MOD-0168-FU01 | gerekmez; zaten main'de (PR 577, b0b6c0e02) |
| MOD-0156-FU05 | bu paket onu **beklemez**; onun yayım ve distribütör onayı dilimleri bu paketin DL-1'ini bekler |
| Platform bildirim kataloğu | CRM'in olmayan olayı 403 alır (`InternalEventDispatchService.cs:227-236`): DL-5'te Platform CRM'den **önce** çıkar; XMC-001 izni gerekir |
| MOD-0156-FU03 | aynı değerlendirme sözleşmesine alan ekler; sıra serbest |
| Ürün eşleme (BL-584 W-04) | GTIN ile arama bugün hep boş döner (`MdmPricingDirectories.cs:104-112`); dosyaya bizim ürün kodumuz yazılır (K-DF-8) |
| `account-type` kümesinde `distributor` / `wholesaler` yayımı | şablonda var; canlı değerler ölçülmedi |
| Denetim izi | var, `crm-merkezi-iletim`, yol b — engel yok |

## 8. Runtime Constraints

- CRM Service 5061; Web Gateway (5000) üzerinden.
- Kiracı: liste ve Account okumaları `TenantId` ile; başka kiracının hesabı "yok" sayılır.
- Fail-closed: para birimi kümesi okunamazsa 503; Account okunamazsa kayıt yapılmaz.
- İçe aktarma sınırları aynen: 5 MB, 10.000 satır, en çok 4 ondalık.
- Dört göz onayı (`COM-PRICING-PUBLISH`) ve görev ayrılığı bizim ekibin girdiği her listede aynen; soft delete aynen.

## 9. Layout & Shell Contract

`shell: tenant`. Değişen görünümler `Layout = "_LayoutTenantShell"` atamasını korur; yeni görünüm yok. UAS-001 aynen.

## 10. Backend File Convention

Pricing özelliğinin mevcut klasörleri ve handler dosyaları kullanılır (`Handlers/CommandHandlers`, `Handlers/QueryHandlers`); yeni
handler yok. Handler ve doğrulayıcı adında `Command` / `Query` soneki yok. `Response<T>` aynen.

## 11. Frontend File Contract

| Ekran | Değişiklik |
|---|---|
| `PriceLists/_Form.cshtml`, `form.js` | "Liste kimin" seçimi: şirketimiz (varsayılan) ya da distribütör / depo; seçilince ülke hesaptan gelir; oluşturmadan sonra kilitli. Kalem girişi bugünkü bölümle yapılır; form ilk 200 kalemi açar (`form.js:95`), daha uzun liste Excel ile yenilenir |
| `PriceLists/Import.cshtml`, `import.js` | aynı seçim (DL-3 ile) |
| `PriceLists/_DataTable.cshtml`, `_Filter.cshtml`, `index.js`, dışa aktarma kolonu | "Liste sahibi" kolonu ve süzgeci; `expired-in-use` rozeti ("Süresi doldu, kullanılıyor") ve evre süzgecinde değeri; liste ekranı dokunma protokolü (BL-440) |
| `PriceLists/Details.cshtml` | liste sahibi, fiyatı veren taraf, süresi dolmuşsa bitiş tarihiyle bilgi satırı |

Hesap araması mevcut CRM hesap okumasından gelir. Metinler 7 dil + nötr = 8 resx (`Resources/Views/Commercial/Pricing`).

## 12. Validation Rules

| Alan | Kural | Yanıt |
|---|---|---|
| `sellerAccountId` | yok / `null` = şirketimizin listesi | — |
| aynı | bu kiracıda yok, silinmiş, ya da türü distribütör / toptancı değil | 400 `price_list_seller_invalid` |
| aynı | hesabın ülkesi yok ya da tanınmıyor | 400 `price_list_seller_country_missing` |
| aynı (düzenleme) | yok ya da kayıtlı değere eşit | farklıysa 400 |
| `entryOrigin` | gövdede gelse de yok sayılır | — |
| `currency` | BRD `currency-minor-units` | 400 / 503 (mevcut) |
| `validFrom` | aynı anahtarda aynı gün yayımlı liste yok | 409 `price_list_overlap` |

## 13. Failure Path to Verify

| Yol | Beklenen |
|---|---|
| distribütör listesi yayımlı, şirketimizin listesi yok | bugünkü değerlendirme "liste yok" der; distribütör listesini kullanmaz |
| depo ve distribütör listesi ikisi de yürürlükte | depo listesi |
| depo listesinin süresi bitti, distribütörünki yürürlükte | distribütör listesi |
| ikisinin de süresi bitti | depo listesi, `Expired = true` |
| yalnız ileri tarihli liste var | adet kipi |
| şirketimizin listesinin süresi bitti | bugünkü gibi "liste yok" |
| ikisi de yok | adet kipi; şirketimizin listesine düşülmez |
| iki distribütör aynı gün liste başlatır | ikisi de yayımlanır, çakışma değildir |
| başka kiracının hesabı | 400, varlığı belli edilmez |
| hesabı sonradan silinen distribütörün listesi | yayımlı liste durur; yeni sürüm açılamaz (400) |
| yazan kendi onaylıyor | 403 `price_list_sod` (mevcut, `PriceListCommandHandlers.cs:472-476`) |
| distribütörün e-postası yok, Platform kapalı ya da olay tanımsız | liste yine yayımlanır; e-posta gitmez, günlüğe yazılır |
| dosyada eşleşmeyen ürün | içe aktarma raporunda satır olarak görünür (mevcut) |

## 14. Authorization Convention

Yeni anahtar yok. Aktör `tenant_user`; PKS-001. `commercial.price-lists.read` / `.create` / `.update` / `.import` / `.submit` / `.publish` /
`.export` distribütör listelerini de kapsar. Bir kullanıcıyı yalnız distribütör listeleriyle sınırlamak bu pakette yok (§20).

## 15. Gateway / API Routing Decision

Gateway değişikliği **gereksiz**: `/api/commercial/price-lists` ve `/api/commercial/price-list-imports` rotaları `{everything}` ile var
(`ocelot.json:3629-3891`). Yeni uç yok.

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Hiç distribütör listesi yokken bütün değerlendirme sonuçları ve parmak izleri değişiklik öncesiyle aynıdır (S-1).
- [ ] AC-2 (zorunlu) — Aynı şirket ve ülke için yayımlı bir distribütör listesi, şirketimizin değerlendirmesini ve ekranındaki yürürlük rozetini değiştirmez (S-2).
- [ ] AC-3 (zorunlu) — Alanı hiç taşımayan eski liste belgesi gerçek Mongo'da şirketimizin listesi olarak bulunur (S-3).
- [ ] AC-4 (zorunlu) — Depo ve distribütör listesi birlikte yürürlükteyken bütün satırlar depo listesinden fiyatlanır (S-4).
- [ ] AC-5 (zorunlu) — Depo listesi yoksa ya da süresi bittiyse ve distribütörün süresi dolmamış listesi varsa distribütör listesi kullanılır (S-5).
- [ ] AC-6 (zorunlu) — İki hesabın da başlamış yayımlı listesi yoksa sonuç adet kipidir ve şirketimizin listesi kullanılmaz (S-6).
- [ ] AC-7 (zorunlu) — Aynı sahip için aynı gün başlayan ikinci liste gönderimde ve onayda 409 alır; farklı sahipler çakışmaz (S-7).
- [ ] AC-8 (zorunlu) — Distribütör listesinin ülkesi hesaptan gelir; istekle gönderilen ülke yok sayılır; ülkesi olmayan hesapta 400 (S-8).
- [ ] AC-9 (zorunlu) — `SellerAccountId` Mongo'da metin olarak yazılır ve süzgeç onu bulur (S-9).
- [ ] AC-10 (zorunlu) — Tür denetimi: eczane ya da başka kiracının hesabı liste sahibi olamaz (S-10).
- [ ] AC-11 (zorunlu) — Düzenlemede liste sahibi değişmez; yeni sürüm aynı sahibi taşır (S-11).
- [ ] AC-12 (zorunlu) — İçe aktarma, aynı sahibin kullanılan listesiyle (süresi dolmuş olsa da) karşılaştırır; dönüştürülen taslak sahibi ve `own-team` değerini taşır (S-12).
- [ ] AC-13 (zorunlu) — Bizim ekibin girdiği distribütör listesi de dört göz onayından geçer; giren kişi onaylayamaz (403) (S-13).
- [ ] AC-14 (zorunlu) — Aynı iskonto / MF kuralı distribütör listesinde de aynı yüzde ve adet sınırını uygular (S-14).
- [ ] AC-15 (zorunlu) — Başka kiracının distribütör listesi değerlendirmeye girmez (gerçek Mongo ile) (S-15).
- [ ] AC-16 (zorunlu) — Liste ekranı sahibi kolon ve süzgeç olarak, süresi dolmuş ama kullanılan listeyi kendi rozetiyle gösterir; form oluşturma sonrası sahibi kilitler; dışa aktarma dosyası kolonu içerir (S-16).
- [ ] AC-17 (zorunlu) — Yeni metinler 8 resx dosyasında vardır ve `_LayoutTenantShell` ataması korunur (S-17).
- [ ] AC-18 (isteğe bağlı) — 10.000 satırlık dosya mevcut sınırlar içinde içe aktarılır ve süresi rapora yazılır (S-18).
- [ ] AC-19 (zorunlu) — Hiçbir hesabın süresi dolmamış listesi yokken ilk hesabın başlamış son yayımlı listesi kullanılır; sonuç fiyatlıdır ve `PriceListRef` liste sahibini, bitiş tarihini ve `Expired = true` değerini taşır (S-19).
- [ ] AC-20 (zorunlu) — Şirketimizin süresi dolmuş listesi kullanılmaz; sonuç bugünkü gibi adet kipidir (S-20).
- [ ] AC-21 (zorunlu) — Başlangıcı gelmemiş distribütör listesi kullanılmaz; başlangıç günü gelince önceki listenin yerini alır (S-21).
- [ ] AC-22 (zorunlu) — Süresi dolmuş listeyle değerlendirme, aynı listenin süresi dolmamış haliyle aynı bulguları ve aynı sonucu verir; ek bulgu yazılmaz (S-22).
- [ ] AC-23 (zorunlu) — `expired-in-use` evresi yalnız kullanılan distribütör listesinde çıkar; şirketimizin süresi dolmuş listesi `past` kalır (S-23).
- [ ] AC-24 (zorunlu) — Distribütör listesi elle girilir: kalem ekleme, değiştirme ve silme şirketimizin listesiyle aynı ürün ve fiyat denetiminden geçer (S-24).
- [ ] AC-25 (zorunlu) — Bu paketin üç yolunda da (form, sürüm, içe aktarma) oluşan liste `own-team` değerini saklar; gövdeden gelen değer yazılmaz (S-25).
- [ ] AC-26 (zorunlu) — Satıcılı `own-team` liste ikinci kişinin onayıyla yayımlanınca liste sahibinin e-postasına bir kez bilgi gider; şirketimizin listesinde, taslakta ve iadede gitmez; içinde fiyat ve bağlantı yoktur (S-26).
- [ ] AC-27 (zorunlu) — Adres yoksa ya da gönderim hata verirse liste yine yayımlanır (S-27).
- [ ] AC-28 (zorunlu) — Olay Platform kataloğunda ve 7 dilde şablonuyla vardır; kodu CRM'dekiyle aynıdır (S-28).

## 17. Test Expectations

| No | Sabotaj (üretim kodunda) | Kırmızıya dönen test |
|---|---|---|
| S-1 | Sabotaj: `null` sahipte yeni yolu çalıştır | AC-1 |
| S-2 | Sabotaj: şirketimizin okumasından `SellerAccountId = null` süzgecini çıkar | AC-2 |
| S-3 | Sabotaj: süzgeci "alan var ve boş" biçimine çevir | AC-3 |
| S-4 | Sabotaj: hesap sırasını ters çevir | AC-4 |
| S-5 | Sabotaj: ilk hesapta liste yoksa dur; ayrı koşuda iki turu tek tura indir | AC-5 |
| S-6 | Sabotaj: liste yoksa şirketimizin listesine düş | AC-6 |
| S-7 | Sabotaj: çakışma denetiminden sahibi çıkar | AC-7 |
| S-8 | Sabotaj: ülkeyi şirketten al | AC-8 |
| S-9 | Sabotaj: sınıf eşlemesini sil | AC-9 |
| S-10 | Sabotaj: tür denetimini kaldır | AC-10 |
| S-11 | Sabotaj: sürüm açmada sahibi taşımayı sil | AC-11 |
| S-12 | Sabotaj: karşılaştırmayı sahipsiz yap; ayrı koşuda karşılaştırmada `InForceOn` kullan | AC-12 (ileri tarihli ikinci listeyle) |
| S-13 | Sabotaj: distribütör listesini onaysız yayımla | AC-13 |
| S-14 | Sabotaj: distribütör listesinde kural okumasını atla | AC-14 |
| S-15 | Sabotaj: liste okumasından kiracı süzgecini çıkar | AC-15 |
| S-16 | Sabotaj: dışa aktarma dosyasından liste sahibi kolonunu çıkar | AC-16 (Diten.Web.Tests) |
| S-17 | Sabotaj: Arapça resx dosyasından bir yeni anahtarı sil | AC-17 (Diten.Web.Tests) |
| S-18 | Sabotaj: satır sınırını 10.001 yap | AC-18 (10.001 satırlık dosya 400 almalı) |
| S-19 | Sabotaj: distribütör listesinde `InForceOn` kullan | AC-19 |
| S-20 | Sabotaj: şirketimizin listesinde `LastValidOn` kullan | AC-20 |
| S-21 | Sabotaj: `LastValidOn` içinden başlangıç denetimini çıkar | AC-21 |
| S-22 | Sabotaj: süresi dolmuş listede yumuşak bulgu yaz | AC-22 |
| S-23 | Sabotaj: evreyi liste sahibine bakmadan ver | AC-23 |
| S-24 | Sabotaj: distribütör listesinde kalem denetimini atla | AC-24 |
| S-25 | Sabotaj: `EntryOrigin` değerini gövdeden oku | AC-25 |
| S-26 | Sabotaj: satıcı denetimini kaldır; ayrı koşularda değişkenlere bir fiyat ekle ve yineleme anahtarını rastgele ver | AC-26 |
| S-27 | Sabotaj: gönderim hatasını dışarı fırlat | AC-27 |
| S-28 | Sabotaj: katalogdaki kodu değiştir; ayrı koşuda bir dilin şablonunu sil | AC-28 (Platform testleri) |

Mevcut `PriceListLifecycleTests.cs`, `PriceListImportTests.cs`, `PricingEvaluationTests.cs` beklentileri değişmeden yeşil kalır (yalnız
yeni parametre için derleme düzeltmesi). Web için `verify_datatable_page.py`.

## 18. Ready-for-dev Checklist

- [x] Künye, düzen, doğrulama, hata yolu, yetki, Gateway, denetim bölümleri yazılı.
- [x] Tur gerekiyor mu: tur yok (UXH-001).
- [x] Sahip kararları K-DF-1 (2026-12-25 değişen haliyle) ve K-DF-3 işlendi.
- [x] Sahip kararları Y-3, K-DF-3 ek ve K-DF-6 işlendi (2026-12-25).
- [ ] K-DF-2, K-DF-4, K-DF-5, K-DF-7 ve K-DF-8 CT önerisiyle yazıldı; sahip teyidi bekliyor.
- [ ] CT-APR-02 bağımsız inceleme.
- [ ] `ready-for-dev` sahip kararı ve aynı SHA'ya CT-APR-01 onay satırı.
- [ ] Kayıt defteri satırı (CT).

### Kararlar

| No | Karar | Kaynak | Pakette |
|---|---|---|---|
| K-DF-1 | Excel **ve** elle giriş, bizim ekip girer; distribütörün kendi girişi paralel yürür | sahip, 2026-12-25 («ikisi paralel ilerletelim») | §1, §4.1, AC-12, AC-24, AC-25; MOD-0156-FU05 |
| K-DF-2 | Depo ve distribütör listesi girilebilir; seçilen liste bütün satırlara uygulanır | CT önerisi, sahip teyidi bekliyor | §4.3, AC-4 |
| K-DF-3 | Yenisi yayımlanana dek son geçerli liste kullanılır; yalnız distribütör listelerinde | sahip, 2026-12-25 | §4.3, AC-19…AC-23 |
| K-DF-3 ek | Hiç liste yoksa sipariş fiyatsız (adet) açılır | sahip, 2026-12-25 (CT özetine «hepsi tamam») | §4.3, AC-6 |
| Y-3 | Depo listesinin süresi dolmuş, distribütörünki güncelse güncel olan kullanılır | sahip, 2026-12-25 (CT özetine «hepsi tamam») | §4.3, AC-5 |
| K-DF-4 | Depo hesabının üst hesabı distribütördür | CT önerisi, sahip teyidi bekliyor | MOD-0168-FU02 §4.1 |
| K-DF-5 | Distribütörün hangi şirketimizle çalıştığını yayımlı liste söyler | CT önerisi, sahip teyidi bekliyor | §4.1 |
| K-DF-6 | **Bizim ekibin** girdiği distribütör listesini ikinci kişimiz onaylar; distribütöre e-posta ve onay gider | sahip, 2026-12-25 («evet hatta distributöre de mail onay falan gitsin…») | AC-13, §4.7, AC-26…AC-28; distribütör onayı: MOD-0156-FU05 §4.7 |
| K-DF-7 | Mevcut ekranlara alan; mockup yok | CT önerisi, sahip teyidi bekliyor | §11 |
| K-DF-8 | Dosyaya bizim ürün kodumuz yazılır | CT önerisi, sahip teyidi bekliyor | §7 |

### Bulgu → nerede kapandı (revizyon 2)

| Bulgu | Nerede |
|---|---|
| Elle giriş kapsam dışı görünüyordu; ekranda zaten var | §1, §11, AC-24 |
| Süresi dolan distribütör listesi düşüyordu | §4.3, AC-19 |
| Ekran "geçmiş" derken sipariş o listeyi kullanırdı | §4.3 evre, AC-23 |
| Süre bilgisi yumuşak bulgu olsaydı sipariş onaya düşerdi | §4.3, AC-22 |
| Görev ayrılığı yanıtı 409 yazılmıştı; kod 403 döner | §13 |
| Geri dönüş uyarısı olmayan bir komuta dayanıyordu | §4.5 |
| Rev. 3: "bugün yalnız ad tutuluyor" yanlıştı; `CreatedBy` kullanıcı kimliğidir, `EnteredByUserId` gereksizdi | §4.1 |
| Rev. 3: distribütörün girişi "sonraki dilim" yazılıydı | §1, §4.1, §7, §20 |
| Rev. 4: dört göz kuralı her distribütör listesi için yazılıydı | §4.1, §8, AC-13: yalnız bizim ekibin girdiği |
| Rev. 5: distribütör, adına girilen listeden haberdar olmuyordu | §4.7, DL-5, AC-26…AC-28 |

## 19. Implementation Notes

- **Plan satırı verilmedi.** Paket istenirken plan yetenek kimliği ve plan MVP'si iletilmedi; dilim tablosu bunu yazar.
- Değerlendirme sözleşmesi iki paketindir (MOD-0156 §4.6.1, MOD-0168 §4.2): `SellerAccountIds` sonda ve varsayılanı `null`; MOD-0168
  bu paketle değişmeden derlenir ve aynı sonucu alır.
- Liste sahibi hesabının üst hesabını bu modül okumaz; sırayı MOD-0168 verir. Böylece K-DF-4 değişse de liste yanı değişmez.
- **RC-2.** Bu paket "kural yok = sınır yok" davranışına dokunmaz. RC-2 yalnız kuralı kapatır; "liste yok" ayrı bir durumdur
  (K-DF-3 ek) ve ikisi aynı kod yolunda birleştirilmemelidir.
- **RC-6.** "Bir sipariş bir listeden fiyatlanır" kuralı RC-6'nın tek ekranda çok depo isteğiyle çelişmez; RC-6 depo başına ayrı
  sipariş üretmelidir, yoksa bu kural yeniden açılır.
- **Mimari kapı.** Liste adı temsilciye döner (`PriceListRef.Name`); distribütör listesine kampanya ya da strateji adı yazılmaz —
  yardım metni bunu söyler (§22), sunucu metni denetlemez.
- **Durdurulamayan liste.** Son geçerli liste kuralı yüzünden çalışılmayan bir distribütörün listesi de durur; deposu seçilmedikçe
  kullanılmaz. Yanlış liste yeni sürümle düzeltilir. "Listeyi durdur" komutu bu pakette yoktur (§20).
- **MOD-0156-FU02.** Kur paketi fiyat listesine dokunmaz; çelişki yok.
- **Dışa aktarma eki** (`docs/crm/mod0156-export-pack-01`) fiyat listesi ekranını değil kural, kur ve geçmiş listelerini kapsar.

## 20. Follow-up Items

- Distribütör ürün kodu tablosu. · Bitişi yaklaşan ya da uzun süredir dolmuş liste uyarısı. · Yayımlı listeyi durdurma komutu.
- Küçük farkta otomatik onay. · Yalnız distribütör listelerini gören rol.

## 21. Audited Events

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`,
`crm-merkezi-iletim`, yol b. Yeni komut yok; defter değişmez.
Merkezi kayda değişen alan **adlarını** yazma yolu (PR 578) CRM'de kurulu değil: servis alan kataloğu kaydetmiyor
(`ICentralAuditFieldCatalog.cs:9`); bu paket kurmaz. Tablodaki alanlar CRM'in kendi değişiklik kaydındadır.

| Komut | Olay adı | Nesne (tür) | Yol | Değişen alanlar | İstisna |
|---|---|---|---|---|---|
| `CreatePriceListCommand` | Create | PriceList | b | + `seller` (hesap kodu), `entryOrigin` (değişiklik günlüğü) | — |
| `UpdatePriceListCommand` | Update | PriceList | b | sahip sabit | — |
| `CreatePriceListVersionCommand` | mevcut | PriceList | b | sahip taşınır | — |
| `SubmitPriceListCommand` | mevcut | PriceList | b | onay metninde liste sahibi adı | — |
| `DecidePriceListCommand` | mevcut | PriceList | b | değişmez; e-posta adresi hiçbir kayda yazılmaz | — |
| `UploadPriceListImportCommand` | mevcut | PriceListImport | b | + `seller` | — |
| `ConvertPriceListImportCommand` | mevcut | PriceList | b | sahip taşınır | — |

## 22. Page Help (UXH-001)

| Sayfa kodu | Değişen metin |
|---|---|
| `COMMERCIALPRICING` | liste sahibinin ne olduğu; şirketimizin ve distribütörün listesi ayrıdır; distribütör listesi yenisi yayımlanana dek kullanılır; onaylanınca distribütöre bilgi e-postası gider (bu cümle DL-5) |
| `COMPRICELISTFORM` | künye adımı: liste kimin, ülke hesaptan gelir; ada kampanya adı yazılmaz. Kalem adımı: elle giriş |
| `COMPRICELISTIMPORT` | dosya adımı: liste sahibi seçimi, ürün kodu kuralı |

`Help.{KOD}.Step{n}` metinleri 7 dilde güncellenir; yeni sayfa ve yeni adım yok. Tur yok.

## Mobil notu

Bu paket mobil sözleşmeyi değiştirmez. Fiyatın distribütör listesinden gelmesi MOD-0168-FU02 ile ve kiracı ayarı açılınca başlar.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Liste sahibi: alan, anahtar, çakışma, indeks, elle giriş, giren bilgisi, evre, şirketimizin listesinin yalıtımı (AC-1…AC-3, AC-7…AC-11, AC-13, AC-23…AC-25) | Entity Fields, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Değerlendirme sıralı hesaplardan son geçerli listeyi okur ve süresini bildirir (AC-4…AC-6, AC-14, AC-15, AC-19…AC-22) | Entity Fields, Failure Path to Verify, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Excel içe aktarma liste sahibini bilir (AC-12, AC-18) | Entity Fields, Validation Rules, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Fiyat listesi ekranları ve yardım metni (AC-16, AC-17) | Layout & Shell Contract, Frontend File Contract, Page Help (UXH-001), Acceptance Criteria | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-5 | Distribütöre bilgi e-postası: Platform olayı ve 7 dil şablonu, CRM gönderimi (AC-26…AC-28) | Repo Scope, Dependencies, Failure Path to Verify, Acceptance Criteria, Test Expectations, Page Help (UXH-001) | CT-E2 | plan kimliği yok | plan satırı yok |

### Dilim tahmini ve bağımlılık

| Dilim | Beklediği | Boyut | Kod süresi (kod ajanı) |
|---|---|---|---|
| DL-1 | **hiçbir şey** | orta (~16 dosya, ~950 satır) | ~1,5 saat |
| DL-2 | DL-1 | küçük (~6 dosya, ~500 satır) | ~1 saat |
| DL-3 | DL-1 | küçük (~6 dosya, ~350 satır) | ~45 dk |
| DL-4 | DL-1, DL-3 | orta (~20 dosya, çoğu resx) | ~1 saat |
| DL-5 | DL-1, DL-4; Platform için XMC-001 izni | küçük (~8 dosya, 7 dil metin) | ~1 saat |

Paketlerin ortak sırası ve paralel hat: karar kaydı § "Dilim sırası" (tek tablo).

Boyut kıyası: MOD-0168-FU01 DL-1 8 dosya / 696 satır, DL-3 14 dosya / 811 satır (`git show --shortstat`). Süre tahmindir, ölçüm
değildir; derleme ve test dahildir, inceleme, onay ve ekran denemesi dahil değildir.

## Handoff

- **Sahibe:** DL-1'i durduran soru yok. K-DF-2, K-DF-4, K-DF-5, K-DF-7 ve K-DF-8 sahip teyidi bekliyor.
- **CT'ye:** kayıt defteri satırı; CT-APR-02 incelemesi; DL-5 için Platform'a XMC-001 izni.
- **Veri:** distribütör ve depo hesaplarında tür, ülke ve üst hesap bilgisinin doluluğu ölçülmedi; DL-2'den önce bakılmalı.
- Bu paket kod, commit, push ya da dağıtım izni değildir.
