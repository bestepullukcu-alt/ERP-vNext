---
id: MOD-0168-FU02
name: Distributor As Seller
parent: MOD-0168
parent_name: Order Capture
siblings: MOD-0168-FU01 (Pre-Order Mobile Hardening) · MOD-0156-FU04 (Distributor Price Lists) · MOD-0156-FU03 (Destination Country And Distributor In Discount Rules)
domain: commercial-suite
service: Diten.CrmService
frontend: frontend/Diten.Web (mevcut ön sipariş ekranlarına alan; yeni ekran yok — K-DS-5)
shell: tenant
golden_reference: compact
data_mode: server
screens: PreOrders (form + ayrıntı + onay + belge, mevcut) · PreOrderSettings (mevcut)
entity_base: EntityBase (yeni entity yok; `PreOrder` ve `PreOrderSettings`'e eklemeli alan)
status: draft
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0168-fu02-distributor-as-seller
started: 2026-12-25
target: TBD (CT-APR-02 + ready-for-dev + CT-APR-01 sonrası)
form_field_count: 1
decision_ids: [K-DF-3, K-DF-4, K-DS-1, K-DS-2, K-DS-3, K-DS-4, K-DS-5]
predecessor: MOD-0168 · MOD-0168-FU01 (main'de, b0b6c0e02)
consumers: mobil uygulamalar (Android, iOS) · Web · depo ve eczane (dış belge ve e-posta)
dependencies:
  - MOD-0168 + MOD-0168-FU01 (ön sipariş; kod main'de)
  - MOD-0156-FU04 (distribütör fiyat listesi — DL-2 için onun DL-2 dilimi)
  - MOD-0149 (Account — distribütör, depo, üst hesap; salt okuma)
  - MOD-0150 (Account Relationship — `served-by`; salt okuma)
  - MOD-0151 (Territory — temsilcinin güncel ataması ve modelin ülkesi; salt okuma)
  - Platform bildirim kataloğu ve şablonları (yalnız DL-5; beyan edilmiş dokunuş, XMC-001)
---

# MOD-0168-FU02 — Siparişte satan taraf: distribütör

> **TASLAK — kod izni vermez.** Sıra: CT-APR-02 bağımsız inceleme → `ready-for-dev` sahip kararı → aynı SHA'ya CT-APR-01
> onay satırı → kod.
>
> **Ne getirir:** eczaneye satan taraf distribütördür. Sipariş bunu kaydeder, fiyatı onun son geçerli listesinden alır; depo
> belgesi ve e-posta satıcı, alıcı ve bizim şirketimizi doğru rollerle gösterir. Temsilci satan şirket seçmez; kendi
> ülkesindeki depolardan birini seçer.
>
> **Kararlar:** `docs/records/decisions/2026-12/rc4-rc5-owner-decisions-01.md` (üç paketin dilim sırası da orada, tek tabloda).
>
> **Kod kanıtı:** `dosya:satır` atıfları `origin/main` b0b6c0e02'den ölçüldü, 2026-12-25. Ölçülmeyen yerde "ölçülmedi" yazar.
>
> **Revizyon 2 (2026-12-25):** K-DS-2 (kendi ülkesi), K-DS-3 (temsilci adı) ve K-DF-3 (son geçerli liste) sahip kararları
> işlendi, öteki kararlar kapandı; MOD-0168-FU01 atıfları main'e taşındı. Bulgu tablosu §18'de.

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0168-FU02 --name "Distributor As Seller" --parent MOD-0168` | çıkış 0, `OK  MOD-0168-FU02: proven against Blueprint/registry.` | b0b6c0e02, 2026-12-25 |
| Numara boş mu | Araç bunu ölçmez. Ayrı bakıldı: paket klasöründe ve en yeni 120 dal / uzak ref'te bu numara yok; FU01 dolu; MOD-0168-FU03 başka bir iş için aday olarak anılıyor, kullanılmadı | `git ls-tree`, 2026-12-25 |
| Mükerrer | `--discover "distributor as seller"` → çıkış 0, eşleşme yok; rapor-sha256 `1cd6058a6b6db96d14ee95ab14de454574d60113822cacb86e1ebd7c027b1376` | 2026-12-25 |

**Ev kararı.** Siparişin tarafları ve belgesi MOD-0168'indir; liste MOD-0156-FU04'ündür. Ayrımın gerekçesi MOD-0156-FU04 §0'da.
Kayıt defteri satırı bu pakette yazılmadı; CT işidir.

## 1. Module Summary

**Amaç.** Ticari gerçek şudur: distribütör satar, eczane alır, distribütörün deposu teslim eder; biz tedarikçiyiz. Bugün
sipariş, belge ve fiyat bizim şirketimizi satan gösterir.

**Hedef kullanıcı.** Temsilci (mobil ve Web), onaylayan yönetici, depo, eczane.

**Bugün.** `PreOrder.Seller` şirketimizdir (`PreOrder.cs:85-97`); fiyat kipi depo seçilmeden şirketimizin listesinden belirlenir
(`PreOrderContext.cs:212`, `PreOrderCommandHandlers.cs:313`); belge başlığı şirketimizdir (`PreOrderDocumentRenderer.cs:67-78`).

**Kapsam içi:** siparişte distribütör kaydı; seçilen depoya göre fiyat; her siparişte temsilcinin kendi ülkesinden başka depo
seçebilme; süresi dolmuş liste bilgisi; belge ve e-postada taraflar, irtibat ve dil.

**Kapsam dışı (adıyla):**

| Konu | Nerede |
|---|---|
| Distribütör fiyat listesinin girişi ve onayı | MOD-0156-FU04 |
| Varış ülkesine ve distribütöre göre iskonto | MOD-0156-FU03 (distribütörü bu paketin DL-1'inden okur) |
| Çok depolu tek ekran siparişi (RC-6) | ayrı iş; sipariş başına **tek depo** kalır |
| Sipariş yöneticisi onayı (RC-3) | ayrı iş; onaycı bugünkü gibi |
| Kural yoksa kapalı (RC-2) | dokunulmaz |
| Depo stoğu gösterimi / paylaşımı | ayrı iş; depo stoğu MOD-0173 değildir |
| Sipariş takibi (RC-7), gerçek satış (RC-8) | ayrı işler |
| Fatura | kapsam dışı; faturayı distribütör keser |

## 2. Ownership and Boundaries

| Bilgi | Sahip | Bu paket |
|---|---|---|
| Sipariş, taraf kayıtları, belge | MOD-0168 | değiştirir |
| Distribütör, depo, üst hesap | MOD-0149 | okur, siparişe o günkü değeri yazar |
| Temsilcinin bölge ataması ve ülkesi | MOD-0151 | okur |
| Fiyat listesi | MOD-0156 | değerlendirme arayüzüyle okur |
| E-posta şablonu, değişken kataloğu | Platform bildirim | DL-5'te beyan edilmiş dokunuş |

Temsilci satan şirketi, fiyatı ve para birimini **seçmez** (MOD-0168 §2.3 aynen).

## 3. Owned Objects

| Nesne | Değişiklik | Dilim |
|---|---|---|
| `PreOrder.Distributor` | yeni blok | DL-1 |
| `PreOrderParty` | `CountryCode` (depo ve eczane için) | DL-1 |
| `PreOrderDto` | `distributor`, taraflarda `countryCode` | DL-1 |
| `PreOrderSettings.PriceSource` | yeni ayar | DL-2 |
| `PreOrder.PriceSource` | gönderilen siparişin fiyat kaynağı | DL-2 |
| `PreOrderPriceSnapshot` | `SellerAccountId`, `SellerAccountName`, `ValidTo`, `Expired` | DL-2 |
| `GET context`, `POST preview` | isteğe bağlı `depotAccountId`; yanıtta `distributor` | DL-1 |
| aynı uçlar | yanıtta `priceState` | DL-2 |
| Depo seçici | temsilcinin ülkesi, isteğe bağlı `scope=all`, kalemde `linked` ve `countryCode` | DL-3 |
| Belge ve e-posta | roller, irtibat, dil | DL-4, DL-5 |
| Web ekranları | alan ve metin | DL-6 |

Yeni komut, koleksiyon, uç, izin anahtarı: **yok**.

## 4. Entity Fields

### 4.1 Taraflar

| Blok | Bugün | Bu paketten sonra |
|---|---|---|
| `seller` | şirketimiz | **değişmez**: şirketimiz (tedarikçi). Numara ön eki, onay ve mobil istemciler buna bağlı |
| `distributor` (yeni) | — | satan taraf: `accountId`, `name`, `accountCode`, `address`, `countryCode` |
| `depot` | teslim eden | aynı + `countryCode` |
| `pharmacy` | alıcı | aynı + `countryCode` |

- **Neden `seller` yeniden kullanılmadı.** Alanın anlamını değiştirmek mobil için kırıcıdır ve eski siparişleri yanlış
  gösterir. Ekranda ve belgede "Satan" etiketi `distributor`'dan, "Tedarikçi" etiketi `seller`'dan gelir.
- **Distribütör nasıl bulunur** (K-DF-4): seçilen deponun üst hesabı distribütör / toptancı türündeyse o; değilse deponun
  kendisi. Tek basamak çıkılır, zincir yürünmez. Bugün ayrı "depo" türü yoktur: depo zaten `distributor` ya da `wholesaler`
  hesabıdır (`PreOrderPorts.cs:104-116`).
- Taslakta depo değişince blok yeniden hesaplanır; gönderimde bir kez daha okunur ve sabitlenir. Kopyalama bugünkü değerle açar.
- `Distributor.AccountId` için sınıf eşlemesi (metin Guid) zorunlu (`DependencyInjection.cs:1527-1528` kalıbı).
- `context` ve `preview` isteğe bağlı `depotAccountId` alır ve o deponun `distributor` bloğunu döner. DL-1'de fiyatı etkilemez;
  MOD-0156-FU03 DL-3 distribütör kuralını, DL-2 fiyat kaynağını bununla seçer.

### 4.2 Fiyat kaynağı

| `PriceSource` | Davranış |
|---|---|
| `own-list` (varsayılan) | bugünkü: şirketimizin listesi |
| `seller-list` | seçilen deponun, yoksa distribütörün son geçerli listesi (MOD-0156-FU04 §4.3); şirketimizin listesine **düşülmez** |

- Ayar kiracı düzeyindedir (`PreOrderSettings`). Ayar kaydı olmayan kiracı `own-list` sayılır. Böylece bugünkü kiracılarda hiçbir
  fiyat değişmez.
- `priceState` (yanıtta, eklemeli): `in-force` · `expired` (süresi dolmuş distribütör listesi kullanılıyor, K-DF-3) · `none` (hiç liste
  yok; şirketimizin listesinde süresi bitmiş liste de budur) · `depot-required` (kaynak `seller-list` ve depo seçilmedi).
- **`expired` engel değildir ve bulgu değildir:** sonuç, onay gereği ve iskonto hakkı aynı kalır. Gönderimde kullanılan liste, sahibi,
  bitiş tarihi ve `Expired` siparişe yazılır; sonradan değişmez. Bugünkü kayıt yalnız liste kimliği, sürümü, adı ve başlangıcını
  taşır (`PreOrderCommandHandlers.cs:473-475`).
- **Kim görür:** temsilci, onaylayan ve satış operasyonu (Web, mobil). Depo ve eczane belgesine ve dış e-postaya yazılmaz.
- `seller-list` ve depo yok: kip `quantity`; taslak kaydedilir; iskonto girilmişse bugünkü 400 `pre_order_discount_not_allowed`.
- `seller-list` ve hiç liste yok: adet kipi; sipariş fiyatsız ve iskontosuz gönderilir (K-DF-3 ek).
- Gönderim (`PreOrderCommandHandlers.cs:443-477`) ve önizleme (`PreOrderQueryHandlers.cs:186-208`) aynı yardımcıdan hesap sırasını alır:
  depo, sonra distribütör.
- Ülkeye göre fiyat kademesi (`TierFor`): `seller-list` kaynağında deponun ülkesiyle, `own-list` kaynağında bugünkü gibi
  şirketimizin ülkesiyle aranır.
- MF ve iskonto kuralları şirketimizindir; distribütör listesinde de aynı uygulanır. Distribütöre özel kural MOD-0156-FU03'tedir.
- Kur: `FxAsync` değişmez. Liste para birimi şirketimizin para biriminden farklıysa ve kur varsa yerel karşılık yazılır;
  kur yoksa sipariş yine alınır (`PreOrderContext.cs:268-284`).

### 4.3 Depo seçimi

**Karar (K-DS-2):** temsilci yalnız kendi ülkesindeki bütün depo ve distribütörleri görür; eczaneye bağlı olanlar işaretli gelir.

**Bugün.** Eczanenin `served-by` bağı varsa seçici yalnız bağlı depoları, yoksa kiracının bütün depolarını gösterir; ülkeye hiç
bakmaz (`PreOrderPickerQueryHandlers.cs:89-103`). Web formu bu ucu kullanmaz: `api/crm/accounts` okur (`PreOrdersController.cs:539-543`,
`:585`), o uç ise artık satır görünürlüğüyle süzülür (MOD-0149-FU02, `GetAccountListHandler.cs:58`) — temsilci Web'de yalnız bölgesindeki depoları
bulur. DL-6 formu seçici uca taşır.

**"Kendi ülkesi" nereden gelir — ölçüm.** Temsilci kaydında ülke alanı yoktur; kodda iki kaynak var:

| Kaynak | Ne söyler | Boş olabilir mi |
|---|---|---|
| Güncel bölge ataması → model `CountryScope` (`RepTerritoryCoverage.cs:16-36`, `TerritoryModel.cs:18`) | temsilcinin çalıştığı ülke; eczane seçicisi aynı atamayı kullanır | evet (isteğe bağlı alan; canlı doluluk ölçülmedi) |
| Kadro → şirket → MDM ülkesi (`PreOrderContext.cs:146-178`) | şirketimizin ülkesi | hayır: yoksa sipariş zaten 422 alır |

Kural (Y-4, sahip teyidi bekliyor): güncel atamaların ülkeleri; birden çoksa hepsi. Hiçbiri ülke vermiyorsa şirketin ülkesi. Neden bu sıra:
şirketi bir ülkede, bölgesi başka ülkede olan temsilci için şirket ülkesi yanlış depoları gösterirdi. MOD-0151-FU09 kapsamı
(yol hazırlığı) ülke vermez; kullanılmadı. Atama okunamazsa 503; "atama yok" sayılmaz.

- Ülke süzgeci her çağrıda uygulanır (`AccountRowFilter`'ın ülke dalı, `IAccountRepository.cs:61-66`; tanınmayan ülke dalı kapalı).
- **Ülkesi boş ya da tanınmayan depo listelenmez** (Y-5, sahip teyidi bekliyor); canlıdan önce sayılır ve tamamlanır (§7).
- `scope=all`: ülkedeki bütün depolar, `source = all`, bağlı olanlar `linked: true`. Parametre yoksa bugünkü kural ülke içinde
  çalışır: bağlı depo varsa yalnız onlar, yoksa ülkedeki bütün depolar.
- Yanıt `countries` (kullanılan ülkeler) ve `linkedOutsideCountry` (başka ülkede olduğu için gösterilmeyen bağlı depo sayısı) taşır.
- Seçici bir kolaylıktır, yetki kapısı değildir (K-PO-2 b): oluşturma başka ülkenin deposunu bugünkü gibi kabul eder; eski sipariş kopyalanabilir.
- Farklı ürünler farklı depolardan alınacaksa her depo için ayrı sipariş açılır (RC-6'ya kadar).

**İhracat: eczanenin ülkesi temsilcinin ülkesinden farklıysa**

| Konu | Hangi ülke |
|---|---|
| Seçicide görünen depolar | temsilcinin ülkesi; eczanenin ülkesindeki depo, eczaneye bağlı olsa da görünmez, yalnız `linkedOutsideCountry` sayılır (Y-6, sahip teyidi bekliyor) |
| İskonto / MF kuralının varış ülkesi | eczanenin ülkesi (MOD-0156-FU03) |
| Fiyat listesi ve para birimi | seçilen deponun ya da distribütörünün listesi |
| Fiyat kademesi (`seller-list`) | deponun ülkesi |
| Belge ve e-posta dili | depo nüshası deponun, eczane nüshası eczanenin ülkesi |

Sonuç: o ülkenin distribütörü seçilecekse temsilcinin o ülkede bölge ataması olmalıdır.

### 4.4 Numara, belge ve dil

| Konu | Kural |
|---|---|
| Sipariş numarası | değişmez: şirketimizin ön eki, `{ÖNEK}-ORD-000123` (`PreOrderCommandHandlers.cs:214-226`). Sipariş bizim kaydımızdır; distribütöre göre sayaç açılmaz, kilitli ön ek kuralı bozulmaz |
| Belge içeriği | satan: distribütör (ad, adres) ve depo · alıcı: eczane · tedarikçi: şirketimiz · tarih · ürünler |
| Temsilcinin adı (K-DS-3) | **yalnız depo nüshasında ve depoya giden iletim e-postasında.** Bugün iki nüshaya da basılıyor (`PreOrderDocuments.cs:139`, `PreOrderDocumentRenderer.cs:78`), e-postaya hiç yazılmıyor (`PreOrderNotifications.cs:228-234`): eczane nüshasından çıkar, depo e-postasına girer. Kural eski siparişte de geçerlidir. İptal e-postası ve yanıt adresi (`PreOrderNotifications.cs:184`) değişmez (Y-7) |
| Vergi no, GLN | Account'ta yok; belge satırı boşsa basılmaz (bugünkü davranış) |
| Dil ve saat dilimi | alıcının ülkesi (K-DS-4): depo nüshası ve depo e-postası deponun, eczane nüshası ve e-postası eczanenin ülkesiyle. Bugün hepsi şirketimizin ülkesiyle (`PreOrderDocuments.cs:109-110`, `:125`, `PreOrderNotifications.cs:201-202`) |
| Ülke bilinmiyor | bugünkü yedek dil |

### 4.5 Eski kayıtlar

| Kayıt | Nasıl okunur | Taşıma |
|---|---|---|
| `distributor` bloğu olmayan sipariş | blok `null`; belge, dil ve e-posta **bugünkü** kuralla üretilir; tek fark eczane nüshasında temsilci adının basılmamasıdır (K-DS-3) | yok |
| fiyat kaydında yeni alanı olmayan sipariş | `null`; süresi bilinmiyor, işaret gösterilmez | yok |
| eski taslak | açılıp kaydedilince ya da gönderilince blok dolar | yok |
| onayda bekleyen ya da iletilen sipariş | saklı fiyat ve parmak izi aynı; yeniden iletimde eski belge biçimi | yok |
| ayar kaydı | alan yoksa `own-list` | yok |

Tekrar anahtarı etkilenmez: `PreOrderInput` değişmez, `depotAccountId` zaten içindedir.

### 4.6 İndeks

Yeni indeks yok. Distribütöre göre sipariş süzgeci bu pakette istenmez (§20).

### 4.7 Mobil sözleşme değişiklikleri — kapalı tablo

| No | Değişiklik | Tür |
|---|---|---|
| M-1 | sipariş yanıtında `distributor`, taraflarda `countryCode`, `priceSource` | eklemeli |
| M-2 | `GET context?depotAccountId=` ve `POST preview` gövdesinde `depotAccountId`; yanıtta `distributor` | isteğe bağlı girdi / eklemeli |
| M-3 | `context` ve `preview` yanıtında `priceState`; `priceList` içinde liste sahibi, `validTo`, `expired`; sipariş yanıtında aynı alanlar | eklemeli |
| M-4 | depo seçicide `scope=all`, `linked`, `countryCode`, `countries`, `linkedOutsideCountry`; `source = all` | isteğe bağlı / eklemeli |
| M-5 | `seller-list` açık kiracıda `priceMode`, `currency` ve fiyatlar depo seçimine göre değişir | **davranış**; ayar açılmadan görünmez |
| M-6 | depo seçici yalnız temsilcinin ülkesini döner; parametresiz çağrı da daralır | **davranış** (K-DS-2) |

M-5 yüzünden ayar, mobil sürüm `depotAccountId` göndermeye başlamadan açılmamalıdır: göndermeyen istemci önizlemede fiyat görmez,
gönderimde ise sipariş listeden fiyatlanır.

## 5. Repo Scope

| Yol | Dilim |
|---|---|
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Commercial/PreOrder.cs`, `PreOrderSettings.cs` | DL-1, DL-2 |
| `services/Diten.CrmService/src/Diten.CrmService.Persistence/DependencyInjection.cs` (eşleme) | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Commercial/PreOrders/` | DL-1…DL-4 |
| `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/Commercial/PreOrderDocumentRenderer.cs`, `Resources/PreOrderDocument*.resx` | DL-4 |
| CRM API ön sipariş denetleyicisi (sorgu parametreleri) | DL-1, DL-3 |
| `services/Diten.Platform/src/Diten.Platform.Application/Features/Crm/SelfRegistration/CrmManifestProvider.cs`, `services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Configurations/NotificationTemplateSeed.PreOrders.cs`, aynı klasörde `NotificationTemplateSeed.cs` (yükseltme çiftleri) | DL-5 |
| `frontend/Diten.Web/Views/Commercial/PreOrders/`, `PreOrderSettings/`, ilgili JS, iki denetleyici, resx | DL-6 |
| `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/Commercial/PreOrders/` | hepsi |

## 6. Protected Paths

`Features/Commercial/Pricing/**` (MOD-0156), `Features/Account/**` (yalnız okuma), `gateway/**`, §5'teki üç dosya dışında
`services/Diten.Platform/**`, `_Layout.cshtml`, `.antigravity/**`.

## 7. Dependencies

| Bağımlılık | Dilim | Durum |
|---|---|---|
| MOD-0168-FU01 | hepsi | karşılandı: main'de (PR 577, b0b6c0e02) |
| MOD-0156-FU04 DL-2 | DL-2 | taslak |
| MOD-0156-FU02 (kur paketi) | DL-2 | yerel dal; aynı iki çağrı noktasını değiştirir, sonra birleşen ötekini alır |
| MOD-0156-FU03 | yok | DL-2 aynı iki çağrı noktasına dokunur, sıra serbest; onun DL-3'ü bu paketin DL-1'ini bekler |
| Depo hesabında e-posta, ülke, üst hesap; bölge modelinde ülke | canlıya çıkış (ülke: DL-3) | doluluk ölçülmedi; DL-3 canlıya çıkmadan ülkesiz depo sayısı ölçülür |
| Denetim izi | — | var, yol b — engel yok |

## 8. Runtime Constraints

- CRM Service 5061; mobil ve Web Gateway (5000) üzerinden.
- Kiracı: depo, distribütör ve liste `TenantId` ile okunur; başka kiracının hesabı "yok" sayılır, başka kiracının siparişi 404.
- Fail-closed: hesap ya da ilişki okunamazsa 503 `pre_order_context_unavailable`; şirketimizin listesine sessizce düşülmez.
- Görev ayrılığı, imza kuralı, durum makinesi ve soft delete aynen.
- Dış e-postada CRM bağlantısı olmaz (aynen).
- **Mimari kapı (RC-6 ile ortak):** temsilciye dönen hiçbir yanıt ve hiçbir temsilci ekranı kampanya ya da strateji adı veya kimliği
  taşımaz. Depo önerisi ya da işareti yalnız bağ ve ülke bilgisiyle açıklanır.

## 9. Layout & Shell Contract

`shell: tenant`. Değişen görünümler `Layout = "_LayoutTenantShell"` atamasını korur; belge ve onay bağlantısı görünümlerinin mevcut
`Layout` ataması değişmez. Yeni görünüm yok. UAS-001 aynen.

## 10. Backend File Convention

Ön sipariş özelliğinin düzeni korunur: `Commands/`, `Queries/`, `Handlers/CommandHandlers/`, `Handlers/QueryHandlers/`; yeni handler yok.
Handler ve doğrulayıcı adında `Command` / `Query` soneki yok. Durum değişikliği yalnız `PreOrderStateMachine`'de. `Response<T>` aynen.

## 11. Frontend File Contract

| Ekran | Değişiklik |
|---|---|
| `PreOrders/_Form.cshtml`, `form.js`, `PreOrdersController.cs` | depo araması seçici uçtan (`scope=all`), bağlı depolar işaretli, `linkedOutsideCountry` metni; depo seçilince fiyat yeniden istenir; "Satan" satırı distribütör, "Tedarikçi" satırı şirketimiz; `priceState` metni |
| `PreOrders/Details.cshtml`, `Approve.cshtml`, `ApprovalLink.cshtml` | taraflar; "fiyat listesinin süresi {tarih} doldu" bilgi satırı |
| `PreOrderSettings/Index.cshtml`, `settings.js` | fiyat kaynağı seçimi ve uyarısı |

Liste ekranı (`_DataTable.cshtml`) değişmez. Metinler 7 dil + nötr = 8 resx.

## 12. Validation Rules

| Alan | Kural | Yanıt |
|---|---|---|
| `depotAccountId` (context, preview) | yok ya da bu kiracının deposu | 400 `pre_order_depot_invalid` |
| `scope` (seçici) | yok ya da `all` | 400 `pre_order_picker_query_invalid` |
| `priceSource` (ayar) | `own-list` ya da `seller-list`; gövdede yoksa kayıtlı değer korunur | 400 `pre_order_settings_invalid` |
| depo (gönderim) | zorunlu, e-postası var | 400 / 422 (mevcut) |
| iskonto, fiyat listesi yokken | girilemez | 400 `pre_order_discount_not_allowed` (mevcut) |

## 13. Failure Path to Verify

| Yol | Beklenen |
|---|---|
| deponun üst hesabı yok | distribütör = depo |
| üst hesap başka tür (ör. kurumsal grup) ya da silinmiş | distribütör = depo |
| taslakta depo değişti | distribütör, kip ve para birimi yenilenir |
| gönderim anında distribütör listesinin süresi dolmuş | sipariş o listeyle gönderilir, `expired` kaydı düşer; onay gereği değişmez |
| hiç liste yok | adet kipi; iskonto varsa 400 |
| temsilcinin atamasında ülke yok | şirketin ülkesi; o da yoksa 422 (mevcut `SellerAsync` yanıtı) |
| bağlı depoların hepsi başka ülkede | ülkedeki depolar gelir, hiçbiri `linked` değildir, `linkedOutsideCountry` > 0 |
| onay beklerken yeni liste yayımlandı | saklı fiyat değişmez |
| ayar `own-list`'ten `seller-list`'e geçti, taslak açık | taslak gönderimde yeni kaynakla fiyatlanır; önizleme aynı sonucu verir |
| başka kiracının deposu | 400, varlığı belli edilmez |
| eski `expectedVersion` | 409 (mevcut) |
| yetkisiz | 403 |
| Platform eski sürümdeyken CRM yeni değişken gönderir | CRM DL-4'te yalnız bugün tanımlı değişkenleri kullanır; yenisi DL-5 canlıda olunca gönderilir |

## 14. Authorization Convention

Yeni izin anahtarı yok. Aktör `tenant_user`; PKS-001. `context`, `preview`, seçiciler: `commercial.pre-orders.create`; gönderim: `.submit`; belge: `.read`;
ayar: `commercial.pre-order-settings.update`.

## 15. Gateway / API Routing Decision

Gateway değişikliği **gereksiz**: `/api/commercial/pre-orders` ve `/api/commercial/pre-order-settings` rotaları `{everything}` ile var
(`ocelot.json:3629-3891`). Yeni uç yok; sorgu parametreleri aynen iletilir.

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Deponun üst hesabı distribütörse sipariş onu, değilse deponun kendisini satan taraf olarak saklar (S-1).
- [ ] AC-2 (zorunlu) — `seller` bloğu, sipariş numarası ve ön ek değişmez (S-2).
- [ ] AC-3 (zorunlu) — Gönderimden sonra hesap adı ya da üst hesap değişse de siparişteki distribütör değişmez (S-3).
- [ ] AC-4 (zorunlu) — `distributor` bloğu olmayan eski sipariş okunur; belgesi, dili ve e-postası, temsilci adı kuralı (AC-14) dışında, bugünküyle aynı çıkar (S-4).
- [ ] AC-5 (zorunlu) — Ayar `own-list` iken bağlam, önizleme ve gönderim sonuçları değişiklik öncesiyle aynıdır (S-5).
- [ ] AC-6 (zorunlu) — Ayar `seller-list` iken fiyat ve para birimi seçilen deponun ya da distribütörün son geçerli listesinden gelir (sıra MOD-0156-FU04 §4.3); şirketimizin listesi hiç kullanılmaz (S-6).
- [ ] AC-7 (zorunlu) — Aynı satırlar için önizleme ile gönderim aynı liste, fiyat ve bulguları verir (S-7).
- [ ] AC-8 (zorunlu) — Depo seçilmeden `priceState = depot-required` döner; taslak kaydedilir, gönderim 400 alır (S-8).
- [ ] AC-9 (zorunlu) — Hiç liste yokken sipariş adet kipinde gönderilir, iskonto 400 alır ve `priceState = none` döner (S-9).
- [ ] AC-10 (zorunlu) — Art arda iki siparişte aynı eczane için iki ayrı depo seçilebilir; her sipariş kendi listesinden fiyatlanır (S-10).
- [ ] AC-11 (zorunlu) — Seçici yalnız temsilcinin ülkesindeki depoları verir; `scope=all` ile hepsini ve doğru `linked` değerini, parametresiz çağrıda ülke içindeki bugünkü sonucu döner (S-11).
- [ ] AC-12 (zorunlu) — Depo belgesinde satan (distribütör ve depo), alıcı, tedarikçi şirketimiz, tarih ve ürünler bulunur (S-12).
- [ ] AC-13 (zorunlu) — Depo nüshası ve e-postası deponun, eczane nüshası ve e-postası eczanenin ülkesinin dilindedir; bilinmeyen ülkede yedek dil kullanılır (S-13).
- [ ] AC-14 (zorunlu) — Temsilcinin adı depo nüshasında ve depoya giden iletim e-postasının değişkenlerinde vardır; eczane nüshasında ve eczane e-postasında yoktur (S-14).
- [ ] AC-15 (zorunlu) — Ayar değişikliği eski ve yeni değerle ayar geçmişine yazılır (S-15).
- [ ] AC-16 (zorunlu) — Başka kiracının deposu bağlamda, önizlemede ve siparişte kabul edilmez (gerçek Mongo ile) (S-16).
- [ ] AC-17 (zorunlu) — Yeni alanları göndermeyen eski istemcinin oluşturma, kopyalama ve gönderme istekleri `own-list` kiracıda aynen çalışır ve tekrar anahtarı aynı sonucu verir (S-17).
- [ ] AC-18 (zorunlu) — E-posta şablonları 7 dilde distribütörü satan olarak yazar; kiracının elle değiştirdiği şablon korunur (S-18).
- [ ] AC-19 (zorunlu) — Web formu depo değişince fiyatı yeniler; satan ve tedarikçi ayrı etiketle görünür; metinler 8 resx dosyasındadır (S-19).
- [ ] AC-20 (zorunlu) — Belge metinleri 7 dilde vardır; Arapça nüsha sağdan sola bozulmadan basılır (görsel kanıt) (S-20).
- [ ] AC-21 (zorunlu) — Süresi dolmuş distribütör listesiyle sipariş gönderilir; `priceState = expired` döner, siparişe liste kimliği, sürümü, sahibi, bitiş tarihi ve `Expired` yazılır (S-21).
- [ ] AC-22 (zorunlu) — Süresi dolmuş liste, aynı listenin süresi dolmamış haline göre sonucu ve onay gereğini değiştirmez (S-22).
- [ ] AC-23 (zorunlu) — Süre bilgisi depo ve eczane belgesinde ve dış e-posta değişkenlerinde yer almaz (S-23).
- [ ] AC-24 (zorunlu) — Temsilcinin ülkesi güncel atamalarının ülkelerinden, onlar boşsa şirketin ülkesinden gelir; atama okunamazsa 503 (S-24).
- [ ] AC-25 (zorunlu) — Eczanenin ülkesi farklıyken seçici yine temsilcinin ülkesini kullanır; başka ülkedeki bağlı depo listelenmez ve `linkedOutsideCountry` ile sayılır (S-25).
- [ ] AC-26 (zorunlu) — Ülkesi boş ya da tanınmayan depo seçicide listelenmez (S-26).
- [ ] AC-27 (zorunlu) — Dış e-postada CRM bağlantısı yoktur (S-27).
- [ ] AC-28 (zorunlu) — Bağlam, önizleme, seçici ve sipariş yanıtlarında adı kampanya ya da strateji taşıyan alan yoktur (S-28).
- [ ] AC-29 (zorunlu) — `context` ve `preview`, `depotAccountId` verilince siparişin saklayacağı distribütörün aynısını döner; verilmeyince alan boştur ve sonuç bugünküdür (S-29).

## 17. Test Expectations

| No | Sabotaj (üretim kodunda) | Kırmızıya dönen test |
|---|---|---|
| S-1 | Sabotaj: üst hesabı okuma | AC-1 |
| S-2 | Sabotaj: ön eki distribütörden al | AC-2 |
| S-3 | Sabotaj: yanıtı hesaptan yeniden oku | AC-3 |
| S-4 | Sabotaj: blok yokken yeni belge kuralını uygula | AC-4 |
| S-5 | Sabotaj: varsayılanı `seller-list` yap | AC-5 |
| S-6 | Sabotaj: liste yoksa şirketimizin listesine düş | AC-6 |
| S-7 | Sabotaj: önizlemede depoyu yok say | AC-7 |
| S-8 | Sabotaj: depo yokken `none` döndür | AC-8 |
| S-9 | Sabotaj: liste yokken gönderimi reddet | AC-9 |
| S-10 | Sabotaj: ilk siparişin deposunu eczaneye sabitle | AC-10 |
| S-11 | Sabotaj: `linked` değerini hep `true` yap; ayrı koşuda ülke süzgecini kaldır | AC-11 |
| S-12 | Sabotaj: belgede satan adını `seller`'dan al | AC-12 |
| S-13 | Sabotaj: eczane nüshasında depo ülkesini kullan | AC-13 |
| S-14 | Sabotaj: eczane nüshasına temsilci adını bas; ayrı koşuda depo e-postasından adı çıkar | AC-14 |
| S-15 | Sabotaj: ayar farkından `priceSource` satırını çıkar | AC-15 |
| S-16 | Sabotaj: depo okumasından kiracı denetimini çıkar | AC-16 |
| S-17 | Sabotaj: `PreOrderInput`'a dolu varsayılanlı alan ekle | AC-17 |
| S-18 | Sabotaj: tohumlamada değiştirilmiş şablonu ez | AC-18 |
| S-19 | Sabotaj: formda depo değişince önizleme çağrısını kaldır | AC-19 (Diten.Web.Tests) |
| S-20 | Sabotaj: Arapça belge resx dosyasından bir anahtarı sil | AC-20 (metin testi; sağdan sola görünüm ayrıca görsel kanıtla) |
| S-21 | Sabotaj: sipariş kaydına `ValidTo` ve `Expired` yazma | AC-21 (gerçek Mongo ile) |
| S-22 | Sabotaj: süresi dolmuş listeyi onay nedeni say | AC-22 |
| S-23 | Sabotaj: süre bilgisini depo belgesine bas | AC-23 |
| S-24 | Sabotaj: her zaman şirketin ülkesini kullan; ayrı koşuda okunamayan atamayı "atama yok" say | AC-24 |
| S-25 | Sabotaj: ülke süzgecine eczanenin ülkesini ver | AC-25 |
| S-26 | Sabotaj: tanınmayan ülke dalını aç | AC-26 |
| S-27 | Sabotaj: dış e-postaya CRM bağlantısı koy | AC-27 |
| S-28 | Sabotaj: önizleme yanıtına `campaignName` alanı ekle | AC-28 (yanıt türlerini tarayan test) |
| S-29 | Sabotaj: önizlemede distribütör olarak deponun kendisini dön | AC-29 |

Mevcut `PreOrder*Tests.cs` beklentileri `own-list` ile değişmeden yeşil kalır. Platform için bildirim kataloğu ve şablon testleri koşulur.

## 18. Ready-for-dev Checklist

- [x] Künye, düzen, doğrulama, hata yolu, yetki, Gateway, denetim bölümleri yazılı.
- [x] Tur gerekiyor mu: tur yok (UXH-001).
- [x] MOD-0168-FU01 main'de (PR 577); atıflar b0b6c0e02'ye karşı yeniden ölçüldü.
- [x] Sahip kararları K-DF-3, K-DS-2 ve K-DS-3 işlendi.
- [ ] K-DF-4, K-DS-1, K-DS-4 ve K-DS-5 CT önerisiyle yazıldı; sahip teyidi bekliyor.
- [ ] CT-APR-02 bağımsız inceleme.
- [ ] `ready-for-dev` sahip kararı ve aynı SHA'ya CT-APR-01 onay satırı.
- [ ] Kayıt defteri satırı (CT).

### Kararlar

| No | Karar | Kaynak | Pakette |
|---|---|---|---|
| K-DF-3 | Yenisi yayımlanana dek son geçerli distribütör listesi; iç kullanıcıya bilgi, engel değil | sahip, 2026-12-25 | §4.2, AC-21…AC-23 |
| K-DF-3 ek | Hiç liste yoksa sipariş adet kipinde açılır | CT önerisi, sahip teyidi bekliyor | §4.2, AC-9 |
| K-DF-4 | Depo hesabının üst hesabı distribütördür | CT önerisi, sahip teyidi bekliyor | §4.1, AC-1 |
| K-DS-1 | Distribütör listesiyle fiyatlama kiracı ayarıdır, kapalı başlar | CT önerisi, sahip teyidi bekliyor | §4.2, AC-5 |
| K-DS-2 | Temsilci kendi ülkesindeki bütün depo ve distribütörleri görür, bağlılar işaretli | sahip, 2026-12-25; ülke kaynağı ve ihracat sonucu CT yorumu (Y-4…Y-6) | §4.3, AC-11, AC-24…AC-26 |
| K-DS-3 | Temsilcinin adı yalnız depo nüshasında ve depo e-postasında | sahip, 2026-12-25 | §4.4, AC-14 |
| K-DS-4 | Dış belge ve e-posta alıcının ülkesinin dilinde | CT önerisi, sahip teyidi bekliyor | §4.4, AC-13 |
| K-DS-5 | Mevcut forma alan ve bir ayar; mockup yok | CT önerisi, sahip teyidi bekliyor | §11 |

### Bulgu → nerede kapandı (revizyon 2)

| Bulgu | Nerede |
|---|---|
| Süresi dolan liste "liste yok" sayılıyordu; S-9 yeni kararın tersini sınıyordu | §4.2, AC-9, AC-21, S-9 |
| Seçici ülkeye bakmıyordu | §4.3, DL-3 |
| Web formu seçici ucu kullanmıyor; satır görünürlüğü depoları gizliyor | §4.3, §11, AC-19 |
| Temsilci adı bugün eczane nüshasına da basılıyor | §4.4, AC-14 |
| `depotAccountId` DL-2'deydi, onu sınayan AC-16 DL-1'deydi | §3, §4.1, DL-1 |
| Bir AC iki kuralı tek sabotajla ölçüyordu (ad ve bağlantı) | AC-14, AC-27 |

## 19. Implementation Notes

- **Plan satırı verilmedi.** Paket istenirken plan yetenek kimliği ve plan MVP'si iletilmedi; dilim tablosu bunu yazar.
- **MOD-0168-FU01 ile temas.** Kodu main'de; aynı üç dosya (`PreOrderCommandHandlers.cs`, `PreOrderQueryHandlers.cs`,
  `PreOrderPickerQueryHandlers.cs`) değişir. K-PO-1'in "bağlı depo varsa yalnız onlar" sonucu parametresiz çağrıda ülke içinde
  korunur; `scope=all` eklenir. `PreOrderFu01PickerTests.cs` beklentileri ülkesi dolu test verisiyle yeşil kalmalıdır.
- **RC-3.** Onaycı seçimi ve onay görevi bu pakette değişmez.
- **RC-2.** "Liste yok" (K-DF-3 ek) ile "kural yok" (RC-2) ayrı kapılardır. RC-2 açıldığında distribütör listeli siparişte de kural şartı
  aranır; bu paket bir ayrıcalık yazmaz.
- **RC-6.** Tek depo, tek distribütör, tek liste, tek para birimi siparişin temelidir. RC-6 tek ekrandan depo başına ayrı sipariş
  üretirse bu paket değişmez; tek siparişte çok depo isterse §4.1 ve §4.2 yeniden açılır. RC-6 seçiciyi ülke kuralı ve mimari kapıyla (§8) birlikte alır.
- **`repName` değişkeni.** Platform kataloğunda bütün ön sipariş olayları için zaten tanımlı (`CrmManifestProvider.cs:437-438`); CRM
  DL-4'te gönderebilir, görünmesi DL-5'in şablon metnine bağlıdır. Distribütör adı yeni değişkendir.
- **Şablon tohumu.** Kodda değişen metin canlıya kendiliğinden gitmez: DL-5 eski ve yeni içeriği yükseltme çifti olarak yazar
  (`NotificationTemplateSeed.cs:67-110`). Elle değiştirilmiş şablon korunur; orada eski metin kalır ve elle güncellenir.
- Belgede bugün "faturayı depo keser" notu basılır (`PreOrderDocumentRenderer.cs:131`); DL-4 metni distribütöre göre gözden geçirir.

## 20. Follow-up Items

- Distribütöre göre sipariş süzgeci ve rapor. · Seçicide "yürürlükte listesi var" işareti. · Distribütörün vergi numarası ve GLN'si
  (Account alanı ister). · Distribütörün kendi sipariş numarasını kaydetme (RC-7 ile).

## 21. Audited Events

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`,
`crm-merkezi-iletim`, yol b. Yeni komut yok; defter değişmez.

| Komut | Olay adı | Nesne (tür) | Yol | Değişen alanlar | İstisna |
|---|---|---|---|---|---|
| `CreatePreOrderCommand` | Create | PreOrder | b | + distribütör hesap kimliği (olay satırı) | — |
| `UpdatePreOrderCommand` | Update | PreOrder | b | + eski / yeni distribütör hesap kimliği | — |
| `CopyPreOrderCommand` | Create | PreOrder | b | + distribütör | — |
| `SubmitPreOrderCommand` | mevcut | PreOrder | b | + distribütör, fiyat kaynağı, kullanılan liste ve bitiş tarihi | — |
| `TransmitPreOrderCommand` | mevcut | PreOrder | b | değişmez (belge içeriği değişir) | — |
| `UpdatePreOrderSettingsCommand` | Update | PreOrderSettings | b | + `priceSource` eski / yeni | — |

E-posta adresi ve irtibat kişisi denetim kaydına yazılmaz.

## 22. Page Help (UXH-001)

| Sayfa kodu | Değişen metin |
|---|---|
| `COMPREORDERFORM` | depo seçimi fiyatı belirler; satan distribütördür; yalnız kendi ülkenizin depoları gelir; süresi dolmuş liste bilgisi |
| `COMPREORDERAPPROVE` | satan ve tedarikçi satırlarının anlamı |
| `PREORDERSETTINGS` | fiyat kaynağı ayarı ve açmadan önce yapılacaklar |

`Help.{KOD}.Step{n}` metinleri 7 dilde güncellenir; yeni sayfa ve yeni adım yok. Tur yok.

## Mobil notu

1. Depo seçilince `context` ve `preview` çağrılarına `depotAccountId` ekleyin; fiyat, para birimi ve kip depoya göre değişebilir.
2. `priceState = depot-required` ise "önce depo seçin", `none` ise "bu distribütörün fiyat listesi yok" gösterin. `expired` ise
   "fiyat listesinin süresi doldu" bilgisini `priceList.validTo` ile gösterin; siparişi durdurmayın.
3. Satan taraf için `distributor`, tedarikçi için `seller` alanını gösterin; `distributor` boşsa eski sipariştir.
4. Depo seçici yalnız temsilcinin ülkesini döner (bu dilim canlıya çıkınca parametresiz çağrı da daralır). `scope=all` ile ülkedeki
   bütün depolar gelir; `linked: true` olanları işaretleyin. `linkedOutsideCountry` sıfırdan büyükse "bağlı depo başka ülkede" bilgisini gösterin.
5. Sözleşme kırılmaz. Kiracıda `seller-list` ayarı ancak bu dört madde sizde yayımlandıktan sonra açılır.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Satan taraf: distribütör bloğu, bağlam ve önizlemede depo, taraf ülkeleri, eski kayıtlar (AC-1…AC-4, AC-16, AC-17, AC-28, AC-29) | Entity Fields, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Fiyat kaynağı ayarı; bağlam, önizleme ve gönderim depoya göre fiyatlar; süresi dolmuş liste izi (AC-5…AC-10, AC-15, AC-21…AC-23) | Entity Fields, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Depo seçicide temsilcinin ülkesi, bütün depolar, bağ işareti — DL-1'den bağımsız (AC-11, AC-24…AC-26) | Entity Fields, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Depo ve eczane belgesi, e-posta dili ve temsilci adı (AC-12…AC-14, AC-20, AC-27) | Entity Fields, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-5 | Platform bildirim kataloğu ve 7 dil şablon metni (AC-18) | Repo Scope, Dependencies, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-6 | Web ekranları, ayar ve yardım metni (AC-19) | Layout & Shell Contract, Frontend File Contract, Page Help (UXH-001), Acceptance Criteria | CT-E2 | plan kimliği yok | plan satırı yok |

### Dilim tahmini ve bağımlılık

| Dilim | Beklediği | Boyut | Kod süresi (kod ajanı) |
|---|---|---|---|
| DL-1 | **hiçbir şey** | orta (~10 dosya, ~600 satır) | ~1 saat |
| DL-2 | DL-1, MOD-0156-FU04 DL-2 | orta (~12 dosya, ~900 satır) | ~1–1,5 saat |
| DL-3 | **hiçbir şey** | küçük (~6 dosya, ~400 satır) | ~45 dk |
| DL-4 | DL-1 | orta (~13 dosya, 7'si resx) | ~1 saat |
| DL-5 | DL-4 | küçük (~4 dosya, 7 dil metin) | ~45 dk |
| DL-6 | DL-2, DL-3 | orta (~21 dosya, çoğu resx) | ~1–1,5 saat |

Üç paketin ortak sırası: karar kaydı § "Dilim sırası" (tek tablo).

Boyut kıyası: MOD-0168-FU01 DL-1 8 dosya / 696 satır, DL-3 14 dosya / 811 satır (`git show --shortstat`). Süre tahmindir, ölçüm
değildir; derleme ve test dahildir, inceleme, onay, ekran denemesi ve mobil iş dahil değildir.

## Handoff

- **Sahibe:** durduran soru yok; Y-4…Y-7 sahip teyidi bekliyor (Y-4…Y-6 yalnız DL-3'ü, Y-7 yalnız DL-4'ü etkiler).
- **CT'ye:** kayıt defteri satırı; CT-APR-02 incelemesi; DL-3 canlısından önce ülkesiz depo sayımı.
- **Mobil ekibe:** "Mobil notu" ve §4.7 kapalı tablo; ayar açılmadan önce sürüm teyidi.
- Bu paket kod, commit, push ya da dağıtım izni değildir.
