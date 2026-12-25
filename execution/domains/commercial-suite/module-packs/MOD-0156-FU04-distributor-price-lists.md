---
id: MOD-0156-FU04
name: Distributor Price Lists
parent: MOD-0156
parent_name: Price Lists & Discount Guardrails
siblings: MOD-0156-FU03 (Destination Country In Discount Rules) · MOD-0168-FU02 (Distributor As Seller — sipariş yanı)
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
target: TBD (sahip kararları + CT-APR-02 + ready-for-dev + CT-APR-01 sonrası)
form_field_count: 7
decision_ids: [K-DF-1, K-DF-2, K-DF-3, K-DF-4, K-DF-5, K-DF-6, K-DF-7, K-DF-8]
predecessor: MOD-0156 (fiyat listesi, içe aktarma, onay, değerlendirme)
consumers: MOD-0168-FU02 (sipariş distribütör listesinden fiyatlanır) · Web fiyat ekranları
dependencies:
  - MOD-0156 (ana paket — fiyat listesi kayıt sistemi)
  - MOD-0149 (Account — distribütör ve depo; salt okuma)
  - MOD-0048 (BRD `currency-minor-units`; salt okuma)
  - MOD-0290 (MDM ürün; mevcut okuma)
  - MOD-0023 (dört göz onayı; değişmez)
---

# MOD-0156-FU04 — Distribütör ve depo fiyat listeleri

> **TASLAK — kod izni vermez.** Sıra: sahip kararları (§18) → CT-APR-02 bağımsız inceleme → `ready-for-dev` sahip kararı →
> aynı SHA'ya CT-APR-01 onay satırı → kod.
>
> **Ne getirir:** bir fiyat listesi artık bir distribütörün ya da onun bir deposunun olabilir. Şirketimizin kendi listesi
> ayrı yaşamaya devam eder ve hiçbir sonucu değişmez.
>
> **Kod kanıtı:** `dosya:satır` atıfları `feature/crm/mod-0168-fu01-pre-order-mobile-hardening` 7d812f90b'den (PR #577,
> main'de değil) okundu, 2026-12-25. Ölçülmeyen yerde "ölçülmedi" yazar.

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0156-FU04 --name "Distributor Price Lists" --parent MOD-0156` | çıkış 0, `OK  MOD-0156-FU04: proven against Blueprint/registry.` | b321fb4b6, 2026-12-25 |
| Numara boş mu | Araç bunu ölçmez. Ayrı bakıldı: paket klasöründe ve en yeni 120 dal / uzak ref'te bu numara yok; FU01 ve FU02 dolu, FU03 kardeş paket | `git ls-tree`, 2026-12-25 |
| Mükerrer | `--discover "distributor price list"` → çıkış 3 "inceleme gerekli"; bulguların hepsi MOD-0156'nın kendisi (ana paket), mükerrer değil; rapor-sha256 `68fcb71db0633ddeba34ed6ec018c8877953a274c15389e258d57e0ce7770845` | 2026-12-25 |

**Neden iki paket (bu paket + MOD-0168-FU02).**
1. Kayıt sistemleri ayrı: liste MOD-0156'nın, sipariş MOD-0168'in; izin ön ekleri de ayrı (`commercial.price-lists.*`,
   `commercial.pre-orders.*`).
2. MOD-0156 §6 `Features/Commercial/PreOrders/**` yolunu korur; iki taraf birbirine yalnız değerlendirme arayüzüyle değer.
3. Liste yanı PR #577'yi beklemez, sipariş yanı bekler.
4. Riskleri ayrı: burada yanlış liste seçimi; orada mobil sözleşme, dış belge ve Platform şablonları.

Kayıt defteri satırı bu pakette yazılmadı; CT işidir.

## 1. Module Summary

**Amaç.** Eczaneye biz satmıyoruz; distribütör satıyor. Fiyat onun listesinden, onun para biriminden gelmeli. Liste distribütöre
ve depoya göre değişebilir ve haftalık ya da aylık yenilenir.

**Hedef kullanıcı.** Listeyi giren ekip, onaylayan ikinci kişi; sipariş ekranı yalnız sonucu okur.

**Bugün.** Liste şirketimiz × ülke için tektir, ülke şirketten alınır (`PriceList.cs`, `PriceListCommandHandlers.cs:105-111`).
Distribütör ya da depo alanı yoktur.

**Kapsam içi:** listenin sahibi olarak distribütör / depo; yürürlük ve çakışma anahtarı; değerlendirmenin bu listeyi okuyabilmesi;
Excel içe aktarma; liste ekranları.

**Kapsam dışı (adıyla):**

| Konu | Nerede |
|---|---|
| Siparişte satan taraf, belge, e-posta, fiyat kaynağını açma | MOD-0168-FU02 |
| Varış ülkesine göre iskonto | MOD-0156-FU03 |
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
| `PriceList` | `SellerAccountId`, `SellerAccountName`, `SellerAccountCode` | DL-1 |
| `PriceListInput`, `PriceListDto`, liste süzgeci | aynı alanlar | DL-1 |
| `ListPublishedAsync`, `ListPublishedForAsync` | liste sahibi anahtara girer | DL-1 |
| `EvaluationRequest`, `IPriceResolver` | isteğe bağlı `SellerAccountIds` | DL-2 |
| `PriceListRef` | `SellerAccountId`, `SellerAccountName` (sonda, varsayılan `null`) | DL-2 |
| `PriceListImport`, yükleme gövdesi | aynı alanlar | DL-3 |
| Fiyat listesi ekranları | alan, kolon, süzgeç | DL-4 |

Yeni komut, koleksiyon, uç, izin anahtarı: **yok**.

## 4. Entity Fields

### 4.1 Liste sahibi

| Alan | Tür | Zorunlu | Kural |
|---|---|---|---|
| `SellerAccountId` | Guid? | hayır | `null` = şirketimizin kendi listesi; doluysa Account, türü `distributor` ya da `wholesaler`, silinmemiş |
| `SellerAccountName`, `SellerAccountCode` | string? | sunucu yazar | oluşturma anındaki ad ve kod |

- **Tek alan yeter.** Depo da distribütör de Account'tır; liste ikisinden birine ait olur. Ayrı distribütör ve depo alanı
  tutulmaz; hangisinin önce geleceği değerlendirme anında belirlenir (§4.3).
- Şirketimiz (`LegalEntityId`) her listede zorunlu kalır: distribütör listesi "bu şirketin ürünleri için, bu distribütörün
  fiyatı" demektir.
- `SellerAccountId` oluşturmadan sonra değişmez (şirket gibi); yeni sürüm (`CreatePriceListVersionCommand`) onu taşır.
- Guid alan için sınıf eşlemesi zorunlu: `nullableStringGuid` (`DependencyInjection.cs:1465-1473`). Eşleme unutulursa süzgeç sessizce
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
- `InForceOn` kuralı aynen (`PricingCommon.cs:104-109`): günün en son başlayan listesi; o listenin süresi bittiyse yürürlükte liste
  yoktur, eskisine düşülmez.
- Çağıran sıralı bir hesap listesi verir (depo, sonra distribütör). **Yürürlükte listesi olan ilk hesap kazanır ve bütün satırlar o
  listeden fiyatlanır.** Ürün bazında iki listeden karışık fiyat alınmaz: siparişte tek liste kaydı saklanır. Listede olmayan
  ürün bugünkü gibi sert bulgu alır (`price.sku-not-in-list`).
- `SellerAccountIds` verilmezse (`null`) davranış bugünküdür: yalnız şirketimizin listesi. Boş dizi "distribütör listesi yok"
  demektir; şirketimizin listesine düşülmez.
- Şirketimizin okuması distribütör listelerini **görmez** (süzgeç `SellerAccountId = null`; alanı olmayan eski belge de eşleşir).

### 4.4 MF, iskonto ve parmak izi

- Kurallar şirketimizindir ve yüzde / adet üzerindendir; distribütör listesinin para birimiyle aynı şekilde çalışır.
- Liste yoksa iskonto girilemez, MF ve adet sınırı çalışır (bugünkü "adet" kipi).
- `RuleSetFingerprint` formülü değişmez: kullanılan listenin kimliği ve sürümü zaten içindedir
  (`PricingEvaluator.cs:229-234`). Depo listesinden distribütör listesine geçiş parmak izini değiştirir.

### 4.5 Eski kayıtlar

| Kayıt | Yeni alanı nasıl okur | Taşıma |
|---|---|---|
| mevcut listeler, taslaklar, onaydakiler | `null` = şirketimizin listesi | yok |
| mevcut içe aktarmalar | `null` | yok |
| mevcut siparişler | saklı fiyat aynen | yok |
| kurallar | etkilenmez | yok |

**Geri dönüş uyarısı.** İlk distribütör listesi yayımlandıktan sonra eski CRM sürümüne dönülürse eski kod bu listeyi, ülkesi
şirketimizin ülkesiyle aynıysa, şirketimizin listesi sanabilir. Geri dönüşten önce o listeler yürürlükten kaldırılmalıdır.

### 4.6 İndeks

| İndeks | Alanlar | Amaç |
|---|---|---|
| `ix_commercial_price_lists_tenant_le_seller_status_from` (yeni) | TenantId, LegalEntityId, SellerAccountId, Status, ValidFrom | distribütör listesinin okunması |
| `ix_commercial_price_lists_tenant_le_country_status_from` (mevcut, `DependencyInjection.cs:2402-2405`) | aynen | şirketimizin listesi |

Aynı gün başlayan iki listeyi engelleyen kontrol bugünkü gibi onay anındadır, tekil indeks değildir.

## 5. Repo Scope

| Yol | Dilim |
|---|---|
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Commercial/PriceList.cs`, `Repositories/Commercial/IPricingRepositories.cs` | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Persistence/Repositories/Commercial/PricingRepositories.cs`, `DependencyInjection.cs` (eşleme, indeks) | DL-1, DL-3 |
| `Features/Commercial/Pricing/PriceLists/`, `PricingApproval.cs`, `PricingReasonCodes.cs` | DL-1 |
| `Features/Commercial/Pricing/Evaluation/`, `Contracts/` | DL-2 |
| `PriceListImport.cs`, `Features/Commercial/Pricing/PriceListImports/` | DL-3 |
| `frontend/Diten.Web/Views/Commercial/PriceLists/`, ilgili JS, `CommercialPricingController.cs`, resx | DL-4 |
| `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/Commercial/Pricing/` | hepsi |

**Anahtarı okuyan yerler (ölçüldü; hepsi aynı dilimde değişir):** `PriceResolver.cs:45`, `PriceListImportHandlers.cs:160`,
`PriceListCommandHandlers.cs:50`, `PriceListQueryHandlers.cs:89` ve `:223`, `PricingApproval.cs:100`. Liste sahibi depoya
**zorunlu parametre** olarak eklenir; böylece unutulan bir çağrı derlenmez.

## 6. Protected Paths

`Features/Commercial/PreOrders/**` (MOD-0168), `Features/Account/**` (yalnız okuma), `gateway/**`, `services/Diten.Platform/**`,
`services/Diten.MdmService/**`, `_Layout.cshtml`, `.antigravity/**`, kural dosyaları (MOD-0156-FU03).

## 7. Dependencies

| Bağımlılık | Durum |
|---|---|
| PR #577 | **gerekmez** (bu paket `PreOrders/` klasörüne girmez); `DependencyInjection.cs`'te küçük birleşme çakışması olabilir |
| MOD-0156-FU03 | aynı değerlendirme sözleşmesine alan ekler; sıra serbest |
| Ürün eşleme (BL-584 W-04) | GTIN ile arama bugün hep boş döner (`MdmPricingDirectories.cs:104-112`) → K-DF-8 |
| `account-type` kümesinde `distributor` / `wholesaler` yayımı | şablonda var; canlı değerler ölçülmedi |
| Denetim izi | var, `crm-merkezi-iletim`, yol b — engel yok |

## 8. Runtime Constraints

- CRM Service 5061; Web Gateway (5000) üzerinden.
- Kiracı: liste ve Account okumaları `TenantId` ile; başka kiracının hesabı "yok" sayılır.
- Fail-closed: para birimi kümesi okunamazsa 503; Account okunamazsa kayıt yapılmaz.
- İçe aktarma sınırları aynen: 5 MB, 10.000 satır, en çok 4 ondalık.
- Dört göz onayı (`COM-PRICING-PUBLISH`), görev ayrılığı, soft delete aynen.

## 9. Layout & Shell Contract

`shell: tenant`. Değişen görünümler `Layout = "_LayoutTenantShell"` atamasını korur; yeni görünüm yok. UAS-001 aynen.

## 10. Backend File Convention

Pricing özelliğinin mevcut klasörleri ve handler dosyaları kullanılır (`Handlers/CommandHandlers`, `Handlers/QueryHandlers`); yeni
handler yok. Handler ve doğrulayıcı adında `Command` / `Query` soneki yok. `Response<T>` aynen.

## 11. Frontend File Contract

| Ekran | Değişiklik |
|---|---|
| `PriceLists/_Form.cshtml`, `form.js` | "Liste kimin" seçimi: şirketimiz (varsayılan) ya da distribütör / depo; seçilince ülke hesaptan gelir; oluşturmadan sonra kilitli |
| `PriceLists/Import.cshtml`, `import.js` | aynı seçim |
| `PriceLists/_DataTable.cshtml`, `_Filter.cshtml`, `index.js`, dışa aktarma kolonu | "Liste sahibi" kolonu ve süzgeci; liste ekranı dokunma protokolü (BL-440) |
| `PriceLists/Details.cshtml` | liste sahibi |

Hesap araması mevcut CRM hesap okumasından gelir. Metinler 7 dil + nötr = 8 resx (`Resources/Views/Commercial/Pricing`).

## 12. Validation Rules

| Alan | Kural | Yanıt |
|---|---|---|
| `sellerAccountId` | yok / `null` = şirketimizin listesi | — |
| aynı | bu kiracıda yok, silinmiş, ya da türü distribütör / toptancı değil | 400 `price_list_seller_invalid` |
| aynı | hesabın ülkesi yok ya da tanınmıyor | 400 `price_list_seller_country_missing` |
| aynı (düzenleme) | yok ya da kayıtlı değere eşit | farklıysa 400 |
| `currency` | BRD `currency-minor-units` | 400 / 503 (mevcut) |
| `validFrom` | aynı anahtarda aynı gün yayımlı liste yok | 409 `price_list_overlap` |

## 13. Failure Path to Verify

| Yol | Beklenen |
|---|---|
| distribütör listesi yayımlı, şirketimizin listesi yok | bugünkü değerlendirme "liste yok" der; distribütör listesini kullanmaz |
| depo ve distribütör listesi ikisi de yürürlükte | depo listesi |
| depo listesinin süresi bitti, distribütörünki yürürlükte | distribütör listesi |
| ikisi de yok | adet kipi; şirketimizin listesine düşülmez |
| iki distribütör aynı gün liste başlatır | ikisi de yayımlanır, çakışma değildir |
| başka kiracının hesabı | 400, varlığı belli edilmez |
| hesabı sonradan silinen distribütörün listesi | yayımlı liste durur; yeni sürüm açılamaz (400) |
| yazan kendi onaylıyor | 409 `price_list_sod` |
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
- [ ] AC-5 (zorunlu) — Depo listesi yoksa ya da süresi bittiyse distribütör listesi kullanılır (S-5).
- [ ] AC-6 (zorunlu) — İki hesabın da listesi yoksa sonuç adet kipidir ve şirketimizin listesi kullanılmaz (S-6).
- [ ] AC-7 (zorunlu) — Aynı sahip için aynı gün başlayan ikinci liste gönderimde ve onayda 409 alır; farklı sahipler çakışmaz (S-7).
- [ ] AC-8 (zorunlu) — Distribütör listesinin ülkesi hesaptan gelir; istekle gönderilen ülke yok sayılır; ülkesi olmayan hesapta 400 (S-8).
- [ ] AC-9 (zorunlu) — `SellerAccountId` Mongo'da metin olarak yazılır ve süzgeç onu bulur (S-9).
- [ ] AC-10 (zorunlu) — Tür denetimi: eczane ya da başka kiracının hesabı liste sahibi olamaz (S-10).
- [ ] AC-11 (zorunlu) — Düzenlemede liste sahibi değişmez; yeni sürüm aynı sahibi taşır (S-11).
- [ ] AC-12 (zorunlu) — İçe aktarma, aynı sahibin yürürlükteki listesiyle karşılaştırır ve dönüştürülen taslak sahibi taşır (S-12).
- [ ] AC-13 (zorunlu) — Distribütör listesi de dört göz onayından geçer; giren kişi onaylayamaz (S-13).
- [ ] AC-14 (zorunlu) — Aynı iskonto / MF kuralı distribütör listesinde de aynı yüzde ve adet sınırını uygular (S-14).
- [ ] AC-15 (zorunlu) — Başka kiracının distribütör listesi değerlendirmeye girmez (gerçek Mongo ile) (S-15).
- [ ] AC-16 (zorunlu) — Liste ekranı sahibi kolon ve süzgeç olarak gösterir; form oluşturma sonrası sahibi kilitler; dışa aktarma dosyası kolonu içerir (S-16).
- [ ] AC-17 (zorunlu) — Yeni metinler 8 resx dosyasında vardır ve `_LayoutTenantShell` ataması korunur (S-17).
- [ ] AC-18 (isteğe bağlı) — 10.000 satırlık dosya mevcut sınırlar içinde içe aktarılır ve süresi rapora yazılır (S-18).

## 17. Test Expectations

| No | Sabotaj (üretim kodunda) | Kırmızıya dönen test |
|---|---|---|
| S-1 | Sabotaj: `null` sahipte yeni yolu çalıştır | AC-1 |
| S-2 | Sabotaj: şirketimizin okumasından `SellerAccountId = null` süzgecini çıkar | AC-2 |
| S-3 | Sabotaj: süzgeci "alan var ve boş" biçimine çevir | AC-3 |
| S-4 | Sabotaj: hesap sırasını ters çevir | AC-4 |
| S-5 | Sabotaj: ilk hesapta liste yoksa dur | AC-5 |
| S-6 | Sabotaj: liste yoksa şirketimizin listesine düş | AC-6 |
| S-7 | Sabotaj: çakışma denetiminden sahibi çıkar | AC-7 |
| S-8 | Sabotaj: ülkeyi şirketten al | AC-8 |
| S-9 | Sabotaj: sınıf eşlemesini sil | AC-9 |
| S-10 | Sabotaj: tür denetimini kaldır | AC-10 |
| S-11 | Sabotaj: sürüm açmada sahibi taşımayı sil | AC-11 |
| S-12 | Sabotaj: karşılaştırmayı sahipsiz yap | AC-12 |
| S-13 | Sabotaj: distribütör listesini onaysız yayımla | AC-13 |
| S-14 | Sabotaj: distribütör listesinde kural okumasını atla | AC-14 |
| S-15 | Sabotaj: liste okumasından kiracı süzgecini çıkar | AC-15 |
| S-16 | Sabotaj: dışa aktarma dosyasından liste sahibi kolonunu çıkar | AC-16 (Diten.Web.Tests) |
| S-17 | Sabotaj: Arapça resx dosyasından bir yeni anahtarı sil | AC-17 (Diten.Web.Tests) |
| S-18 | Sabotaj: satır sınırını 10.001 yap | AC-18 (10.001 satırlık dosya 400 almalı) |

Mevcut `PriceListLifecycleTests.cs`, `PriceListImportTests.cs`, `PricingEvaluationTests.cs` beklentileri değişmeden yeşil kalır (yalnız
yeni parametre için derleme düzeltmesi). Web için `verify_datatable_page.py`.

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
| K-DF-1 | Distribütör listesini kim, nasıl girsin? | (a) bizim ekip, Excel ile: içe aktarma bugün var · (b) distribütör kendi girer: dış kullanıcı girişi ve ayrı yetki ister, ayrı iştir · (c) e-postadan otomatik okuma: dosya biçimi belirsiz | (a) | DL-3 |
| K-DF-2 | Fiyat hangi düzeyde, ikisi varsa hangisi? | (a) ikisi de girilebilir, depo listesi bütünüyle kazanır · (b) yalnız distribütör: depo farkı yazılamaz · (c) ürün bazında karışık: siparişte iki liste izi gerekir, açıklaması zor | (a) | DL-2 |
| K-DF-3 | Liste yoksa ya da süresi bittiyse sipariş açılsın mı? | (a) açılsın, fiyatsız (adet) ve iskontosuz: satış durmaz, fiyatı distribütör koyar · (b) açılmasın: liste gecikince satış durur · (c) son eski liste kullanılsın: yanlış fiyat riski | (a) | MOD-0168-FU02 DL-2 |
| K-DF-4 | Distribütör ile deposunun bağı Account'ta nasıl kurulsun? Bugün ayrı "depo" türü yok; depo da `distributor` / `wholesaler` hesabıdır; hesapta "üst hesap" alanı var | (a) depo hesabının üst hesabı distribütördür: alan ve ekran hazır, yalnız veri girilir · (b) yeni hesap türü "depo": referans veri yayımı ve sipariş kodunda değişiklik · (c) yeni ilişki türü: iki yayım, ek ekran işi | (a) | MOD-0168-FU02 DL-1 |
| K-DF-5 | Bir distribütörün hangi şirketimizle çalıştığını nereden bilelim? Bugün hiçbir yerde kayıt yok | (a) yayımlı liste bağın kendisidir (her liste bir şirketimize yazılır) · (b) distribütör kartına şirket bağı: yeni kayıt türü · (c) Program T ticari profili beklenir | (a); profil gelince oraya taşınır | hiçbirini; (b) ek dilim ister |
| K-DF-6 | Haftalık yenilenen distribütör listesi de dört gözden geçsin mi? | (a) evet, bugünkü gibi: iş yükü distribütör sayısı × hafta kadar artar · (b) fark küçükse otomatik: eşik ve yeni kural ister · (c) onaysız: hatalı dosya doğrudan siparişe gider | (a); yük ölçülür, gerekirse (b) ayrı iş | hiçbirini |
| K-DF-7 | Ekran için mockup gerekli mi? | (a) mevcut ekranlara alan, mockup yok · (b) distribütörlerin liste durumunu gösteren yeni özet ekranı: önce mockup | (a) | DL-4 |
| K-DF-8 | Distribütör dosyasındaki ürünler nasıl eşlensin? | (a) dosyaya bizim ürün kodumuz yazılır: hemen çalışır, elle hazırlık ister · (b) distribütör başına ürün kodu tablosu: yeni kayıt türü · (c) barkodla: bugün arama boş dönüyor, MDM işi beklenir | (a); düzenli kullanımda (b) sonraki paket | DL-3 |

## 19. Implementation Notes

- **Plan satırı verilmedi.** Paket istenirken plan yetenek kimliği ve plan MVP'si iletilmedi; dilim tablosu bunu yazar.
- Değerlendirme sözleşmesi iki paketindir (MOD-0156 §4.6.1, MOD-0168 §4.2): `SellerAccountIds` sonda ve varsayılanı `null`; MOD-0168
  bu paketle değişmeden derlenir ve aynı sonucu alır.
- Liste sahibi hesabının üst hesabını bu modül okumaz; sırayı MOD-0168 verir. Böylece K-DF-4 değişse de liste yanı değişmez.
- **RC-2.** Bu paket "kural yok = sınır yok" davranışına dokunmaz. RC-2 yalnız kuralı kapatır; "liste yok" ayrı bir durumdur
  (K-DF-3) ve ikisi aynı kod yolunda birleştirilmemelidir.
- **RC-6.** "Bir sipariş bir listeden fiyatlanır" kuralı RC-6'nın tek ekranda çok depo isteğiyle çelişmez; RC-6 depo başına ayrı
  sipariş üretmelidir, yoksa bu kural yeniden açılır.
- **MOD-0156-FU02.** Kur paketi fiyat listesine dokunmaz; çelişki yok.
- **Dışa aktarma eki** (`docs/crm/mod0156-export-pack-01`) fiyat listesi ekranını değil kural, kur ve geçmiş listelerini kapsar.

## 20. Follow-up Items

- Distribütör ürün kodu tablosu (K-DF-8 b). · Süresi yaklaşan liste uyarısı. · Distribütörün kendi girişi (K-DF-1 b).
- Küçük farkta otomatik onay (K-DF-6 b). · Yalnız distribütör listelerini gören rol.

## 21. Audited Events

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`,
`crm-merkezi-iletim`, yol b. Yeni komut yok; defter değişmez.

| Komut | Olay adı | Nesne (tür) | Yol | Değişen alanlar | İstisna |
|---|---|---|---|---|---|
| `CreatePriceListCommand` | Create | PriceList | b | + `seller` (hesap kodu, değişiklik günlüğü) | — |
| `UpdatePriceListCommand` | Update | PriceList | b | sahip sabit | — |
| `CreatePriceListVersionCommand` | mevcut | PriceList | b | sahip taşınır | — |
| `SubmitPriceListCommand` | mevcut | PriceList | b | onay metninde liste sahibi adı | — |
| `DecidePriceListCommand` | mevcut | PriceList | b | değişmez | — |
| `UploadPriceListImportCommand` | mevcut | PriceListImport | b | + `seller` | — |
| `ConvertPriceListImportCommand` | mevcut | PriceList | b | sahip taşınır | — |

## 22. Page Help (UXH-001)

| Sayfa kodu | Değişen metin |
|---|---|
| `COMMERCIALPRICING` | liste sahibinin ne olduğu; şirketimizin ve distribütörün listesi ayrıdır |
| `COMPRICELISTFORM` | künye adımı: liste kimin, ülke hesaptan gelir |
| `COMPRICELISTIMPORT` | dosya adımı: liste sahibi seçimi, ürün kodu kuralı |

`Help.{KOD}.Step{n}` metinleri 7 dilde güncellenir; yeni sayfa ve yeni adım yok. Tur yok.

## Mobil notu

Bu paket mobil sözleşmeyi değiştirmez. Fiyatın distribütör listesinden gelmesi MOD-0168-FU02 ile ve kiracı ayarı açılınca başlar.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Liste sahibi: alan, anahtar, çakışma, indeks, şirketimizin listesinin yalıtımı (AC-1…AC-3, AC-7…AC-11, AC-13) | Entity Fields, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Değerlendirme sıralı hesaplardan ilk yürürlükteki listeyi okur (AC-4…AC-6, AC-14, AC-15) | Entity Fields, Failure Path to Verify, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Excel içe aktarma liste sahibini bilir (AC-12, AC-18) | Entity Fields, Validation Rules, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Fiyat listesi ekranları ve yardım metni (AC-16, AC-17) | Layout & Shell Contract, Frontend File Contract, Page Help (UXH-001), Acceptance Criteria | CT-E2 | plan kimliği yok | plan satırı yok |

### Dilim tahmini ve bağımlılık

| Dilim | Beklediği | Boyut | Kod süresi (kod ajanı) |
|---|---|---|---|
| DL-1 | **hiçbir cevap; PR #577 de gerekmez** | orta (~14 dosya, ~800 satır) | ~1–1,5 saat |
| DL-2 | DL-1, K-DF-2 | küçük (~6 dosya, ~400 satır) | ~45 dk |
| DL-3 | DL-1, K-DF-1, K-DF-8 | küçük (~6 dosya, ~350 satır) | ~45 dk |
| DL-4 | DL-1, DL-3, K-DF-7 | orta (~20 dosya, çoğu resx) | ~1 saat |

Boyut kıyası: MOD-0168-FU01 DL-1 8 dosya / 696 satır, DL-3 14 dosya / 811 satır (`git show --shortstat`). Süre tahmindir, ölçüm
değildir; derleme ve test dahildir, inceleme, onay ve ekran denemesi dahil değildir.

## Handoff

- **Sahibe:** K-DF-2, K-DF-1, K-DF-8 ve K-DF-7 bu paketin dilimlerini; K-DF-3 ve K-DF-4 MOD-0168-FU02'yi durdurur.
- **CT'ye:** kayıt defteri satırı; CT-APR-02 incelemesi.
- **Veri:** distribütör ve depo hesaplarında tür, ülke ve üst hesap bilgisinin doluluğu ölçülmedi; DL-2'den önce bakılmalı.
- Bu paket kod, commit, push ya da dağıtım izni değildir.
