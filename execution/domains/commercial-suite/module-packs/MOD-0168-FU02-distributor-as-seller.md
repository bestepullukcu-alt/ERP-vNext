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
status: ready-for-dev
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0168-fu02-distributor-as-seller
started: 2026-12-25
target: TBD (CT-APR-01 onay satırı ve kod izni sonrası)
form_field_count: 1
decision_ids: [K-DF-3, K-DF-4, K-DS-1, K-DS-2, K-DS-3, K-DS-4, K-DS-5, S-W, S-X, S-Y, S-CC, Y-4, Y-5, Y-6, Y-7, Y-8, Y-9]
predecessor: MOD-0168 · MOD-0168-FU01 (main'de, b0b6c0e02)
consumers: mobil uygulamalar (Android, iOS) · Web · depo ve eczane (dış belge ve e-posta)
dependencies:
  - MOD-0168 + MOD-0168-FU01 (ön sipariş; kod main'de)
  - MOD-0156-FU04 (DL-1 için ortak satan çözümleyicisi, onun DL-1'i; DL-2 için son geçerli liste ve ana distribütör, onun DL-2'si)
  - MOD-0156-FU05 DL-4 (yalnız `seller-list` ayarının açılması; kod beklemez)
  - MOD-0156-FU03 DL-3 (yalnız DL-6: `ruleState` metni)
  - MOD-0149 (Account — distribütör, depo, üst hesap; salt okuma)
  - MOD-0150 (Account Relationship — `served-by`; ana distribütör bağını çözümleyici okur; salt okuma)
  - MOD-0151 (Territory — temsilcinin güncel ataması ve modelin ülkesi; salt okuma)
  - Platform bildirim kataloğu ve şablonları (yalnız DL-5; beyan edilmiş dokunuş, XMC-001)
---

# MOD-0168-FU02 — Siparişte satan taraf: distribütör

> **`ready-for-dev` — onay satırı bekler; tek başına kod izni vermez.** Sıra: bu sürümün CT-APR-02 incelemesi → aynı SHA'ya CT-APR-01 onay
> satırı → sahibin ayrı kod izni → kod. `runtime_code_allowed: false` bunu söyler; onaydan sonra künye değişmez.
>
> **Ne getirir:** eczaneye satan taraf distribütördür. Sipariş bunu kaydeder, fiyatı onun son geçerli listesinden alır; depo
> belgesi ve e-posta satıcı, alıcı ve bizim şirketimizi doğru rollerle gösterir. Temsilci satan şirket seçmez; kendi
> ülkesindeki depolardan birini seçer.
>
> **Kararlar:** `docs/records/decisions/2026-12/rc4-rc5-owner-decisions-01.md` (paketlerin dilim sırası da orada, tek tabloda).
>
> **Kod kanıtı:** `dosya:satır` atıfları `origin/main` 911ed3a72'den ölçüldü, 2026-12-25; bbcf42ba2'ye kadar atıf yapılan kod değişmedi. Ölçülmeyen
> yerde "ölçülmedi" yazar.
>
> **Revizyon 9 (2026-12-26):** künye `ready-for-dev` oldu (sahip kararı: «geçir»). Kural, alan, dilim ve ölçüt değişmedi. Tur 4 (KOŞULLU, engel yok) incelemesinden kalan
> bulgular karar kaydının "Kodlama notları" bölümünde **zorunlu ek ölçüttür**: 0168-FU02 F-29, F-30, F-31, F-32.
>
> **Revizyon 8 (2026-12-25):** bağımsız inceleme tur 3'ün 4 bulgusu işlendi (`docs/records/reviews/MOD-0168-FU02/2026-12-25-bd66da12.md`; tablo
> §18'de). Başlıca değişiklikler: tanınmayan şirket ülkesi 422 alır ve boş ülke kümesi hiçbir zaman süzgeçsiz okuma değildir; depo ve eczane için tek
> ülke ölçüsü; `seller-list` seçimi kapalı başlayan sunucu ayarının arkasındadır; Web formu imza silinince taslağı yeniden okur (DL-1).
>
> **Revizyon 2–7 (2026-12-25):** ülke, son geçerli liste, temsilci adı ve belge dili kararları; başka ülkenin eczanesi ve deposu; imzanın silinmesi
> (S-Y), ilk depo seçimi dahil; ortak satan çözümleyicisi (S-W, S-X); geri dönüş adımı; Web formunun seçici uçlara geçişi.

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0168-FU02 --name "Distributor As Seller" --parent MOD-0168` | çıkış 0, `OK  MOD-0168-FU02: proven against Blueprint/registry.` | 911ed3a72, 2026-12-25 |
| Numara boş mu | Araç bunu ölçmez. Ayrı bakıldı: paket klasöründe ve en yeni 120 dal / uzak ref'te bu numara yok; FU01 dolu; MOD-0168-FU03 başka bir iş için aday olarak anılıyor, kullanılmadı | `git ls-tree`, 2026-12-25 |
| Mükerrer | `--discover "distributor as seller"` → çıkış 3; bulunanlar yalnız bu paket ve kayıt defterindeki satırı, başka modül yok | 2026-12-25 |

**Ev kararı.** Siparişin tarafları ve belgesi MOD-0168'indir; liste MOD-0156-FU04'ündür. Ayrımın gerekçesi MOD-0156-FU04 §0'da.
Kayıt defteri satırı var (`module-id-registry.md:324`).

## 1. Module Summary

**Amaç.** Ticari gerçek şudur: distribütör satar, eczane alır, distribütörün deposu teslim eder; biz tedarikçiyiz. Bugün
sipariş, belge ve fiyat bizim şirketimizi satan gösterir.

**Hedef kullanıcı.** Temsilci (mobil ve Web), onaylayan yönetici, depo, eczane.

**Bugün.** `PreOrder.Seller` şirketimizdir (`PreOrder.cs:85-97`); fiyat kipi depo seçilmeden şirketimizin listesinden belirlenir
(`PreOrderContext.cs:212`, `PreOrderCommandHandlers.cs:313`); belge başlığı şirketimizdir (`PreOrderDocumentRenderer.cs:67-78`).

**Kapsam içi:** siparişte distribütör kaydı; seçilen depoya göre fiyat; her siparişte temsilcinin kendi ülkesinden başka depo
seçebilme; temsilcinin başka ülkedeki eczaneyi görmemesi ve ona sipariş açamaması; süresi dolmuş liste bilgisi; belge ve e-postada taraflar, irtibat ve dil.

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
| Hangi hesap satandır, ana distribütör kim | ortak çözümleyici, MOD-0156-FU04 §4.1.1 | çağırır, yeniden yazmaz |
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
| Sunucu ayarı `Commercial:PreOrders:SellerListSelectionEnabled` | yeni; `seller-list` seçiminin kapısı, kapalı başlar (§4.2) | DL-2 |
| `PreOrder.PriceSource` | gönderilen siparişin fiyat kaynağı | DL-2 |
| İmzanın silinme koşulu | deponun ilk seçimi ve değişimi, distribütör değişimi eklenir | DL-1 |
| `PreOrderPriceSnapshot` | `SellerAccountId`, `SellerAccountName`, `ValidTo`, `Expired` | DL-2 |
| `GET context`, `POST preview` | isteğe bağlı `depotAccountId`; yanıtta `distributor` | DL-1 |
| aynı uçlar | yanıtta `priceState` | DL-2 |
| Eczane ve depo seçici | temsilcinin ülkesi; depoda isteğe bağlı `scope=all`, kalemde `linked` ve `countryCode` | DL-3 |
| Sipariş oluşturma, düzenleme, kopyalama, önizleme, gönderim | eczanenin ve deponun ülke denetimi | DL-3 |
| Web formunun eczane ve depo araması | seçici uçlar | DL-3 |
| Web formunun gönderimi | imza silinmişse taslağı yeniden okur | DL-1 |
| Belge ve e-posta | roller, irtibat, dil; `Transmission.PharmacyCopyFormat` | DL-4, DL-5 |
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
- **Distribütör nasıl bulunur:** ortak çözümleyici (MOD-0156-FU04 §4.1.1); bu paket kendi kuralını yazmaz. Depodan üst hesaplara çıkılır, son distribütör /
  toptancı satandır; üst hesabı olmayan depo kendisi satandır. Bir depo kaydı tek distribütöre bağlıdır: aynı binayı iki distribütör kullanıyorsa iki
  depo kaydı açılır (S-W; sahip onayladı, karar kaydı Dokuzuncu tur). Bugün ayrı "depo" türü yoktur: depo zaten `distributor` ya da `wholesaler`
  hesabıdır (`PreOrderPorts.cs:104-116`).
- **Alt distribütör kendi adına satar** (S-X; aynı tur): siparişin distribütörü odur. Ana distribütör yalnız fiyat ve kural seçiminde kullanılır, siparişe
  taraf olarak yazılmaz; hangi listenin kullanıldığı fiyat kaydındadır.
- Taslakta depo değişince blok yeniden hesaplanır; gönderimde bir kez daha okunur ve sabitlenir. Kopyalama bugünkü değerle açar.
- **İmza (S-Y; sahip onayladı, karar kaydı Dokuzuncu tur).** İmzadan sonra depo ya da distribütör değişirse imza silinir, eczacı yeniden imzalar; `SignatureCleared`
  olayı bugünkü gibi yazılır. Bugün imzayı yalnız satır ya da eczane değişikliği siler (`PreOrderCommandHandlers.cs:275-281`). Gönderimde distribütör
  yeniden okununca imzalı olandan farklı çıkarsa taslak yeni distribütörle ve imzasız saklanır, yanıt 422 `pre_order_signature_required` olur.
  Bu durumda taslağın sürümü artar; Web formu bugün hata yanıtında taslağı yeniden okumaz (`form.js:378-383`) ve sonraki her istek 409 alırdı. Formun
  yeniden okuması bu yüzden davranışı getiren DL-1'dedir, DL-6'yı beklemez (§11).
  **Boş depodan dolu depoya geçiş de değişikliktir:** depo taslakta isteğe bağlıdır ve deposuz taslak imzalanabilir (`:300-310`, `:350-388`;
  `form.js:366`); depo sonradan seçilince imza silinir, yoksa eczacı satanı görmeden imzalamış olurdu. Tek istisna: deposu zaten dolu olan eski taslakta
  `distributor` bloğunun ilk kez dolması imzayı silmez.
- `Distributor.AccountId` için sınıf eşlemesi (metin Guid) zorunlu (`DependencyInjection.cs:1527-1528` kalıbı).
- `context` ve `preview` isteğe bağlı `depotAccountId` alır ve o deponun `distributor` bloğunu döner. DL-1'de fiyatı etkilemez;
  MOD-0156-FU03 DL-3 distribütör kuralını, DL-2 fiyat kaynağını bununla seçer.

### 4.2 Fiyat kaynağı

| `PriceSource` | Davranış |
|---|---|
| `own-list` (varsayılan) | bugünkü: şirketimizin listesi |
| `seller-list` | önce depo ve satan arasında süresi dolmamış liste, yoksa süresi dolmuş son liste (ikisinde de sıra depo, satan); ikisinin de hiç başlamış listesi yoksa ana distribütörün son geçerli listesi (tek kural: MOD-0156-FU04 §4.3). Şirketimizin listesine **düşülmez** |

- Ayar kiracı düzeyindedir (`PreOrderSettings`) ve kapalı başlar; fiyatlar girilince kiracı açar (K-DS-1, sahip onayladı). Ayar kaydı olmayan kiracı `own-list` sayılır. Böylece bugünkü
  kiracılarda hiçbir fiyat değişmez.
- **Seçimin sunucu kapısı.** `seller-list` ancak `Commercial:PreOrders:SellerListSelectionEnabled = true` iken seçilebilir; kapalıyken 400
  `pre_order_price_source_not_enabled`. Kalıp MOD-0156-FU03 §12 ile aynıdır: `appsettings.json`'da `false`; yalnız `true` açar, eksik ya da okunamayan değer
  kapalıdır; hiçbir dilim açmaz; §7'deki koşullar tamamlanınca dağıtım listesinde elle, bütün CRM örneklerinde açılır. O paketin kapısından ayrı bir
  anahtardır.
- **Kapı kapatılırsa** yalnız yeni seçim durur: `seller-list` seçmiş kiracı onunla fiyatlamayı sürdürür, öteki ayarlarını kaydedebilir ve her zaman
  `own-list`'e dönebilir. Kapı fiyat kaynağını kendiliğinden değiştirseydi açık taslakların fiyatı ve para birimi kimse karar vermeden değişirdi.
- `priceState` (yanıtta, eklemeli): `in-force` · `expired` (süresi dolmuş distribütör listesi kullanılıyor, K-DF-3) · `none` (hiç liste
  yok; şirketimizin listesinde süresi bitmiş liste de budur) · `depot-required` (kaynak `seller-list` ve depo seçilmedi).
- **`expired` engel değildir ve bulgu değildir:** sonuç, onay gereği ve iskonto hakkı aynı kalır. Gönderimde kullanılan liste, sahibi,
  bitiş tarihi ve `Expired` siparişe yazılır; sonradan değişmez. Bugünkü kayıt yalnız liste kimliği, sürümü, adı ve başlangıcını
  taşır (`PreOrderCommandHandlers.cs:473-475`).
- **Kim görür:** temsilci, onaylayan ve satış operasyonu (Web, mobil). Depo ve eczane belgesine ve dış e-postaya yazılmaz.
- `seller-list` ve depo yok: kip `quantity`; taslak kaydedilir; iskonto girilmişse bugünkü 400 `pre_order_discount_not_allowed`.
- `seller-list` ve hiç liste yok: adet kipi; sipariş fiyatsız ve iskontosuz gönderilir (K-DF-3 ek).
- Fiyat kipini belirleyen dört yer aynı yardımcıyı kullanır: doldurma (`PreOrderCommandHandlers.cs:313`), kopyalama (`:726-731`), gönderim (`:443-477`) ve
  önizleme (`PreOrderQueryHandlers.cs:186-208`). Yardımcı depoyu alır, aday sırasını çözümleyiciden kurar.
- **Kopyalama** bugün kipi depoya bakmadan hesaplar ve kip fiyatlı değilse iskontoları siler. `seller-list`'te kaynağın deposu kullanılır: deponun
  listesi varsa iskontolar kopyalanır, hiç liste yoksa silinir ve kopya oluşur.
- Ülkeye göre fiyat kademesi (`TierFor`): `seller-list` kaynağında deponun ülkesiyle, `own-list` kaynağında bugünkü gibi
  şirketimizin ülkesiyle aranır.
- MF ve iskonto kuralları şirketimizindir; distribütör listesinde de aynı uygulanır. Distribütöre özel kural MOD-0156-FU03'tedir.
- **İskontonun maliyeti (K-HU-4).** Kuraldaki şirketimiz / distribütör seçiminin sipariş satırındaki kopyasını MOD-0156-FU03 DL-3 yazar
  (`PreOrderRuleRef.CostBearer`); "distribütör var mı" bilgisini bu paketin `Distributor` bloğundan alır. Bu paket ayrı alan açmaz;
  belgeye, dış e-postaya ve temsilciye dönen yanıta yazmaz. `PreOrderDto` satırı alan nesnesiyle döner (`PreOrderModels.cs:49-56`,
  `:213-217`); yanıt eşlemesi alanı çıkarır.
- Kur: `FxAsync` değişmez. Liste para birimi şirketimizin para biriminden farklıysa ve kur varsa yerel karşılık yazılır;
  kur yoksa sipariş yine alınır (`PreOrderContext.cs:268-284`).

### 4.3 Temsilcinin ülkesi: depo ve eczane

**Kararlar (sahip, 2026-12-25):** temsilci yalnız kendi ülkesindeki bütün depo ve distribütörleri görür, eczaneye bağlı olanlar işaretli
gelir (K-DS-2). Ülke bölge atamasından, yoksa şirketinden alınır (Y-4). Başka ülkedeki eczaneyi hiç görmez, ona sipariş açamaz (Y-6).
Ülkesi yazılmamış depo listelenmez, canlıdan önce tamamlanır (Y-5).

**"Kendi ülkesi" nereden gelir.** Temsilci kaydında ülke alanı yoktur; kodda iki kaynak var:

| Kaynak | Ne söyler | Boş olabilir mi |
|---|---|---|
| Güncel bölge ataması → model `CountryScope` (`RepTerritoryCoverage.cs:16-36`, `TerritoryModel.cs:18`) | temsilcinin çalıştığı ülke; eczane seçicisi aynı atamayı kullanır | evet (isteğe bağlı alan; canlı doluluk ölçülmedi) |
| Kadro → şirket → MDM ülkesi (`PreOrderContext.cs:146-178`) | şirketimizin ülkesi | hayır: yoksa sipariş zaten 422 alır |

Kural: güncel atamaların ülkeleri; birden çoksa hepsi. Ülkesi yazılmamış **ya da tanınmayan** (`CountryCodes.Normalize` iki harfli ülke koduna
çeviremiyor: "other", "AZE") bir atama yerine şirketin ülkesi sayılır; atama hiç yoksa yine
şirketin ülkesi. Böylece biri ülkeli, biri ülkesiz iki atamada ikincisi sessizce kaybolmaz. Atama okunamazsa 503; "atama yok"
sayılmaz. Depo, eczane ve sipariş aynı tek yardımcıyı kullanır.

- **Şirketin ülkesi de tanınmıyorsa** ve kural ona düşüyorsa yanıt 422 `pre_order_no_seat`'tir (seçicilerde de). `SellerAsync` bugün yalnız boşluğa bakar
  (`PreOrderContext.cs:170-173`), MDM ise "AZE" gibi üç karakteri kabul eder. Bütün atamaların ülkesi tanınıyorsa şirketin ülkesine bakılmaz.
- **Boş ülke kümesi hiçbir zaman süzgeçsiz okuma değildir.** Yardımcı boş küme döndürmez; yine de boş gelirse seçici sıfır kayıt verir
  (`AccountRowFilter`'ın dalı olmayan hâli, `IAccountRepository.cs:61-66`), sipariş denetimi reddeder.
- **Hesabın ülkesinde tek ölçü (depo ve eczane):** `CountryCodes.IsCanonicalStored` — tam iki büyük ya da iki küçük harf (`CountryCodes.cs:28-32`). Seçicinin
  süzgeci bunu zaten kullanır (`AccountRepository.cs:128-145`); sipariş denetimi ve §7 sayımı da kullanır. "Az" ya da boşluklu değer tanınmaz:
  `Normalize` onu kabul ederdi, depo seçicide çıkmaz ama siparişe girerdi. Atamanın ve şirketin ülkesi `Normalize` ile okunur, çünkü Mongo süzgecine girmez.

#### 4.3.1 Eczane

**Ölçüm: kural bugün sağlanıyor mu?** Hayır. MOD-0149-FU02 yalnız CRM hesap uçlarını kapsar; ön sipariş kodu onu hiç çağırmaz.

| Yol | Bugün | Sağlıyor mu |
|---|---|---|
| Seçici, ataması olan temsilci | bölgesinin eczaneleri; hesabın ülkesine bakılmaz (`PreOrderPickerQueryHandlers.cs:61-63`, `:116-127`) | çoğunlukla; başka ülkede kayıtlı ama bölgeye bağlı eczane görünür |
| Seçici, ataması olmayan | **kiracının bütün eczaneleri**, bütün ülkeler (`:119-123`, kapsam `null`) | hayır |
| Oluşturma, düzenleme, kopyalama, gönderim | yalnız kiracı ve tür (`PreOrderCommandHandlers.cs:35-41`; çağıranlar `:294`, `:417`) | hayır: kimliği bilen her ülkeye sipariş açar |
| Önizleme | eczaneyi hiç okumaz (`PreOrderQueryHandlers.cs:161-213`) | hayır |
| Web formu (`api/crm/accounts`), `read-all` yok | bölge kapsamı; atama yoksa boş (`AccountVisibility.cs:62-68`, `:227-240`) | bölge kadar |
| Web formu, `crm.account.read-all` var | şirket ağacının **bütün** ülkeleri ve ülkesi yazılmamışlar; şirket kaydı yoksa bütün kiracı (`AccountVisibility.cs:197-218`, `ICompanyCountryReader.cs:35-79`) | hayır |

**Kural.**
- Eczane, ülkesi temsilcinin ülkelerinden biriyse görünür ve siparişe konur. Seçicide bölge kapsamı aynen kalır; ülke onun üstüne eklenir.
  Ataması olmayan kullanıcı şirketinin ülkesindeki eczaneleri görür.
- Aynı denetim oluşturma, düzenleme, kopyalama, önizleme ve gönderimde, depo seçicideki `pharmacyAccountId`'de de yapılır. Yanıt var
  olmayan eczaneninkiyle **aynıdır**: 400 `pre_order_pharmacy_invalid`; eczanenin varlığı belli edilmez. Seçici süzgeci tek başına yetmez:
  uç doğrudan çağrılabilir.
- Önizlemede `pharmacyAccountId` isteğe bağlıdır (`PreOrderModels.cs:18`): **yoksa** denetim yapılmaz ve sonuç bugünküdür; geçersizse 400.
- İki ülkede ataması olan temsilci iki ülkenin de eczanelerini görür; üçüncüsünü görmez.
- `crm.account.read-all` ve `commercial.pre-orders.read-all` bu denetimi **genişletmez**.
- Ülkesi boş ya da tanınmayan eczane yalnız temsilcinin bölgesindeyse görünür ve siparişe konur; bölge dışında görünmez (Y-8, sahip kararı).
  MOD-0156-FU03 DL-2 canlıya çıkınca, daha özgül bir ülke kuralı varsa bu sipariş yönetici onayına gider (K-HU-3 ve Y-8 ek, sahip
  onayladı); ondan önce ya da öyle bir kural yokken onay gereği bugünkü gibidir.

**İç kullanıcı (onaylayan, satış operasyonu, yönetici).** Var olan siparişi görme kuralı değişmez: kendi, ekip, onaycı ya da `read-all`
(`PreOrderContext.cs:108-121`); eczanenin ülkesine bakılmaz. Kendisi sipariş açarsa aynı ülke denetiminden geçer (Y-9, sahip kararı):
kodda "temsilci" ile "iç kullanıcı"yı ayıran bir alan yoktur.

**Bu paketin dışında.** CRM müşteri ekranları MOD-0149-FU02'nin kuralıyla çalışır: `crm.account.read-all` verilmiş bir temsilci orada
başka ülkenin eczanesini hâlâ görür. Anahtar yalnız elle verilir (`ExplicitGrantOnlyPermissions.cs:130`); temsilci rollerinde
bulunmadığı canlıda ölçülmedi (§7). Bölge ataması olmayan temsilci de "müşterilerim" ucunda kiracının bütün hesaplarını görür
(`GetMyAccountsQuery.cs:127-137`). İkisi de sipariş açtırmaz; düzeltmesi MOD-0149 takip işidir (§20), bu pakette yapılmaz.

#### 4.3.2 Depo

**Bugün.** Eczanenin `served-by` bağı varsa seçici yalnız bağlı depoları, yoksa kiracının bütün depolarını gösterir; ülkeye hiç
bakmaz (`PreOrderPickerQueryHandlers.cs:89-103`). Web formu bu ucu kullanmaz: `api/crm/accounts` okur (`PreOrdersController.cs:539-543`,
`:585`) ve temsilci yalnız bölgesindeki depoları bulur. DL-3 formu eczane ve depo için seçici uçlara taşır; yoksa kullanıcı formdan seçtiği
eczanede 400 alırdı. Sipariş listesinin süzgeci (`PreOrders/index.js:132`) bugünkü uçta kalır: yönetici başka ülkenin siparişini süzebilmelidir.

- Ülke süzgeci her çağrıda uygulanır (`AccountRowFilter`'ın ülke dalı, `IAccountRepository.cs:61-66`; tanınmayan ülke dalı kapalı).
- `scope=all`: ülkedeki bütün depolar, `source = all`, bağlı olanlar `linked: true`. Parametre yoksa bugünkü kural ülke içinde
  çalışır: bağlı depo varsa yalnız onlar, yoksa ülkedeki bütün depolar. Eczaneye bağlı ama başka ülkedeki depo listelenmez.
- Yanıt `countries` (kullanılan ülkeler) taşır.
- **Siparişte de denetlenir.** Sahip kararı temsilcinin yalnız kendi ülkesindeki depoları görmesidir (K-DS-2). Oluşturma, düzenleme, kopyalama, önizleme,
  bağlam ve gönderim başka ülkenin ya da ülkesi yazılmamış deposunu reddeder: 400 `pre_order_depot_invalid`, var olmayan deponunkiyle aynı gövde
  (**S-CC, sahip onayladı**, karar kaydı On birinci tur). Yoksa `seller-list`'te başka ülkenin listesi ve daha geniş iskonto sınırı kimlik yazılarak alınabilirdi.
  Bağlam ve önizleme `depotAccountId`'yi DL-1'de, ülke
  yardımcısını DL-3'te kazanır: ikisindeki denetimi (AC-41) sonra birleşen dilim bağlar ve ölçer.
- Farklı ürünler farklı depolardan alınacaksa her depo için ayrı sipariş açılır (RC-6'ya kadar).

#### 4.3.3 Hangi konuda hangi ülke

Temsilci için "eczane başka ülkede" durumu artık oluşmaz. Şirketimizin ülkesi yine farklı olabilir (bölgesi başka ülkede olan temsilci):

| Konu | Hangi ülke |
|---|---|
| İskonto / MF kuralının varış ülkesi | eczanenin ülkesi (MOD-0156-FU03) |
| Fiyat listesi ve para birimi | seçilen deponun ya da distribütörünün listesi |
| Fiyat kademesi (`seller-list`) | deponun ülkesi |
| Belge ve e-posta dili | depo nüshası deponun, eczane nüshası eczanenin ülkesi |

### 4.4 Numara, belge ve dil

| Konu | Kural |
|---|---|
| Sipariş numarası | değişmez: şirketimizin ön eki, `{ÖNEK}-ORD-000123` (`PreOrderCommandHandlers.cs:214-226`). Sipariş bizim kaydımızdır; distribütöre göre sayaç açılmaz, kilitli ön ek kuralı bozulmaz |
| Belge içeriği | satan: distribütör (ad, adres) ve depo · alıcı: eczane · tedarikçi: şirketimiz · tarih · ürünler |
| Temsilcinin adı (K-DS-3) | **yalnız depo nüshasında ve depoya giden iletim e-postasında.** Bugün iki nüshaya da basılıyor (`PreOrderDocuments.cs:139`, `PreOrderDocumentRenderer.cs:78`), e-postaya hiç yazılmıyor (`PreOrderNotifications.cs:228-234`): eczane nüshasından çıkar, depo e-postasına girer. Kural eski siparişte de geçerlidir. İptal e-postası ve yanıt adresi (`PreOrderNotifications.cs:184`) değişmez (Y-7 ek, sahip kararı) |
| Vergi no, GLN | Account'ta yok; belge satırı boşsa basılmaz (bugünkü davranış) |
| Dil ve saat dilimi | alıcının ülkesi (K-DS-4): depo nüshası ve depo e-postası deponun, eczane nüshası ve e-postası eczanenin ülkesiyle. Bugün hepsi şirketimizin ülkesiyle (`PreOrderDocuments.cs:109-110`, `:125`, `PreOrderNotifications.cs:201-202`) |
| Ülke bilinmiyor | belgede ve e-postada tek yedek dil: `Commercial:PreOrders:Document:FallbackLanguage`. Bugün belge onu, e-posta kiracının dilini kullanır (`PreOrderDocuments.cs:108-110`, `PreOrderNotifications.cs:200-202`) |
| Saklı eczane nüshası | yeniden iletim saklı dosyayı aynen gönderir (`PreOrderDocuments.cs:205-210`). DL-4'ten önce üretilen eczane nüshasında temsilcinin adı vardır: `Transmission.PharmacyCopyFormat` boşsa nüsha yeniden üretilir, eski dosya saklı kalır. Depo nüshası yeniden üretilmez |

### 4.5 Eski kayıtlar

| Kayıt | Nasıl okunur | Taşıma |
|---|---|---|
| `distributor` bloğu olmayan sipariş | blok `null`; belge, dil ve e-posta **bugünkü** kuralla üretilir; tek fark eczane nüshasında temsilci adının basılmamasıdır (K-DS-3) | yok |
| fiyat kaydında yeni alanı olmayan sipariş | `null`; süresi bilinmiyor, işaret gösterilmez | yok |
| eski taslak | açılıp kaydedilince ya da gönderilince blok dolar | yok |
| onayda bekleyen ya da iletilen sipariş | saklı fiyat ve parmak izi aynı; yeniden iletimde eski belge biçimi, eczane nüshası adsız yeniden üretilir (§4.4) | yok |
| başka ülkenin deposuyla açılmış sipariş | görülür, onaylanır, iletilir; taslağın düzenlenmesi ve gönderimi, siparişin kopyası 400 (DL-3) | yok |
| ayar kaydı | alan yoksa `own-list` | yok |

**Geri dönüş.** Ön sipariş sınıf eşlemeleri katıdır (`DependencyInjection.cs:1519-1583`): eski sürüm yeni alanı taşıyan siparişi ya da ayarı okuyamaz. Bu yüzden boş
alan ve `own-list` ayarı yazılmaz (`SetIgnoreIfNull`, `:1524` kalıbı).

- **Hazırlık (ayrı izinle):** `seller-list` kapısı kapatılır, ayar `own-list`'e alınır.
- **Sıra (dört pakette aynı): yazım durdurulur, yedek alınır, silme betiği çalışır, kalan yeni alan sayısının 0 olduğu ölçülür, sonra eski sürüm açılır.**
  Yazım sürerken silinirse tek yeni sipariş eski sürümde listeyi okunmaz yapardı. Burada durdurulan, ön sipariş ve ayar yazımıdır.
- Betik yeni alanları siparişlerden ve ayardan siler (`$unset`); DL-1'de yazılır, DL-2 ve DL-4 kendi alanını ekler. Distribütör ve liste bitiş bilgisi
  geri gelmez, fiyatlar kalır. DL-3 veri yazmaz: geri almak için kodu geri almak yeter.

Tekrar anahtarı etkilenmez: `PreOrderInput` değişmez, `depotAccountId` zaten içindedir.

### 4.6 İndeks

Yeni indeks yok. Distribütöre göre sipariş süzgeci bu pakette istenmez (§20).

### 4.7 Mobil sözleşme değişiklikleri — kapalı tablo

| No | Değişiklik | Tür |
|---|---|---|
| M-1 | sipariş yanıtında `distributor`, taraflarda `countryCode`, `priceSource` | eklemeli |
| M-2 | `GET context?depotAccountId=` ve `POST preview` gövdesinde `depotAccountId`; yanıtta `distributor` | isteğe bağlı girdi / eklemeli |
| M-3 | `context` ve `preview` yanıtında `priceState`; `priceList` içinde liste sahibi, `validTo`, `expired`; sipariş yanıtında aynı alanlar | eklemeli |
| M-4 | depo seçicide `scope=all`, `linked`, `countryCode`, `countries`; `source = all` | isteğe bağlı / eklemeli |
| M-5 | `seller-list` açık kiracıda `priceMode`, `currency` ve fiyatlar depo seçimine göre değişir | **davranış**; ayar açılmadan görünmez |
| M-6 | eczane ve depo seçici yalnız temsilcinin ülkesini döner; parametresiz çağrı da daralır | **davranış** (K-DS-2, Y-6) |
| M-7 | başka ülkedeki eczaneyle oluşturma, düzenleme, kopyalama, önizleme ve gönderim 400 `pre_order_pharmacy_invalid`; başka ülkedeki depoyla 400 `pre_order_depot_invalid` alır | **davranış** (Y-6, K-DS-2) |
| M-8 | imzadan sonra depo seçilir ya da değişirse, ya da distribütör değişirse imza silinir; gönderim 422 `pre_order_signature_required` | **davranış** (S-Y) |

M-5 yüzünden kapı, mobil sürüm `depotAccountId` göndermeye başlamadan açılmaz (§7): göndermeyen istemci önizlemede fiyat görmez,
gönderimde ise sipariş listeden fiyatlanır.

## 5. Repo Scope

| Yol | Dilim |
|---|---|
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Commercial/PreOrder.cs`, `PreOrderSettings.cs` | DL-1, DL-2 |
| `services/Diten.CrmService/src/Diten.CrmService.Persistence/DependencyInjection.cs` (eşleme) | DL-1, DL-2, DL-4 |
| `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Commercial/PreOrders/` | DL-1…DL-4 |
| `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/Commercial/PreOrderDocumentRenderer.cs`, `Resources/PreOrderDocument*.resx` | DL-4 |
| CRM API ön sipariş denetleyicisi (sorgu parametreleri) | DL-1, DL-3 |
| `services/Diten.Platform/src/Diten.Platform.Application/Features/Crm/SelfRegistration/CrmManifestProvider.cs`, `services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Configurations/NotificationTemplateSeed.PreOrders.cs`, aynı klasörde `NotificationTemplateSeed.cs` (yükseltme çiftleri) | DL-5 |
| `services/Diten.CrmService/src/Diten.CrmService.Infrastructure/Commercial/` (kapıyı okuyan yeni sınıf), aynı projede `DependencyInjection.cs` (kayıt); `services/Diten.CrmService/src/Diten.CrmService.Api/appsettings.json` | DL-2 |
| `frontend/Diten.Web/Resources/Views/Commercial/CommercialRules*.resx` (8 dosya): kapı kodunun metni; `PreOrdersWebTests.cs:373-411` CRM kodlarıyla birebir karşılaştırır | DL-2 |
| `frontend/Diten.Web/wwwroot/assets/js/Commercial/PreOrders/form.js` | DL-1 (taslağı yeniden okuma), DL-3, DL-6 |
| `frontend/Diten.Web/Controllers/Commercial/PreOrdersController.cs` (seçici uçlar) | DL-3 |
| `frontend/Diten.Web/Views/Commercial/PreOrders/`, `PreOrderSettings/`, ilgili JS, iki denetleyici, resx | DL-6 |
| `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/Commercial/PreOrders/` | DL-1…DL-4 |
| `services/Diten.Platform/tests/` (bildirim kataloğu ve şablon testleri) | DL-5 |
| `frontend/Diten.Web.Tests/` | DL-2 (metin testi değişmeden yeşil), DL-3, DL-6 |
| `frontend/Diten.Web/tests/` (vitest; CI'da `web-js-tests.yml:52`) | DL-1, DL-6 |
| `scripts/golive/` (geri dönüş betiği) | DL-1, DL-2, DL-4 |

## 6. Protected Paths

`Features/Commercial/Pricing/**` (MOD-0156), `Features/Account/**` (yalnız okuma), `gateway/**`, §5'teki üç dosya dışında
`services/Diten.Platform/**`, `_Layout.cshtml`, `.antigravity/**`.

## 7. Dependencies

| Bağımlılık | Dilim | Durum |
|---|---|---|
| MOD-0168-FU01 | hepsi | karşılandı: main'de (PR 577, b0b6c0e02) |
| MOD-0156-FU04 DL-1 (ortak çözümleyici) | DL-1 | taslak |
| MOD-0156-FU04 DL-2 (son geçerli liste, ana distribütör) | DL-2 | taslak |
| Platform dosyalarına dokunma izni (XMC-001) | DL-5 | istenmedi |
| MOD-0156-FU02 (kur paketi) | DL-2 | yerel dal; aynı iki çağrı noktasını değiştirir, sonra birleşen ötekini alır |
| MOD-0156-FU03 | DL-6 (onun DL-3'ü: `ruleState`) | taslak. DL-2 aynı iki çağrı noktasına dokunur, sıra serbest; onun DL-3'ü bu paketin DL-1'ini bekler |
| Depo hesabında e-posta, ülke, üst hesap; bölge modelinde ülke | canlıya çıkış (ülke: DL-3) | doluluk ölçülmedi. **DL-3'ün canlı koşulu:** ülkesi boş **ya da tanınmayan** etkin bölge modeli 0, ülkesi boş ya da tanınmayan etkin depo 0 (Y-5), ülkesi tanınmayan şirket (MDM) 0, temsilci rollerinde `crm.account.read-all` 0; ülkesi boş ya da tanınmayan eczane sayısı sahibe bildirilir. Ölçüler §4.3'tekilerdir: depo ve eczanede `IsCanonicalStored`, bölge modeli ve şirkette `Normalize`. Sayımı CT yapar, eksik veriyi kiracının yöneticisi doldurur |
| `seller-list` ayarının açılması | sunucu kapısı (§4.2) | **`seller-list` kapısı şu dördü tamam olmadan açılmaz:** MOD-0168-FU02 DL-6 canlıda; en az bir yayımlı distribütör listesi var; MOD-0156-FU05 DL-4 canlıda (yanlış liste hemen geri alınabilsin, S-Z); mobil sürüm yayımlandı |
| Denetim izi | — | var, yol b — engel yok |

## 8. Runtime Constraints

- CRM Service 5061; mobil ve Web Gateway (5000) üzerinden.
- Kiracı: depo, distribütör ve liste `TenantId` ile okunur; başka kiracının hesabı "yok" sayılır, başka kiracının siparişi 404.
- Fail-closed: hesap ya da ilişki okunamazsa 503 `pre_order_context_unavailable`; şirketimizin listesine sessizce düşülmez.
- Görev ayrılığı, durum makinesi ve soft delete aynen; imza kuralına yalnız §4.1'deki koşul eklenir.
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
| `PreOrders/_Form.cshtml`, `form.js`, `PreOrdersController.cs` | DL-1: gönderim 422 `pre_order_signature_required` dönünce form taslağı yeniden okur, nedeni gösterir ve imza alanını açar. DL-3: eczane ve depo araması seçici uçlardan (depo `scope=all`). DL-6: önizlemeye eczane ve depo birlikte gider; bağlı depolar işaretli; depo seçilince fiyat yeniden istenir; "Satan" satırı distribütör, "Tedarikçi" satırı şirketimiz; `priceState` metni; `ruleState = depot-required` ise "İskonto sınırı depo seçilince değişebilir"; imza silinince yeniden imza istenir |
| `PreOrders/Details.cshtml`, `Approve.cshtml`, `ApprovalLink.cshtml` | taraflar; "fiyat listesinin süresi {tarih} doldu" bilgi satırı |
| `PreOrderSettings/Index.cshtml`, `settings.js` | fiyat kaynağı seçimi ve uyarısı; kapı kapalıyken kaydetme, kodun metnini gösterir |

Liste ekranı (`_DataTable.cshtml`) değişmez. Metinler 7 dil + nötr = 8 resx.

## 12. Validation Rules

| Alan | Kural | Yanıt |
|---|---|---|
| `depotAccountId` (context, preview; siparişte depo) | yok ya da bu kiracının deposu; DL-3'ten sonra ülkesi temsilcinin ülkelerinden biri | 400 `pre_order_depot_invalid` |
| `pharmacyAccountId` (sipariş; önizleme ve depo seçicide verilmişse) | bu kiracının eczanesi ve ülkesi temsilcinin ülkelerinden biri (§4.3.1) | 400 `pre_order_pharmacy_invalid` |
| `scope` (seçici) | yok ya da `all` | 400 `pre_order_picker_query_invalid` |
| `priceSource` (ayar) | `own-list` ya da `seller-list`; gövdede yoksa kayıtlı değer korunur | 400 `pre_order_settings_invalid` |
| aynı (sunucu kapısı kapalı) | `own-list`'ten `seller-list`'e geçilemez; kayıtlı değer aynen gönderilebilir | 400 `pre_order_price_source_not_enabled`; ayarın hiçbir alanı yazılmaz |
| depo (gönderim) | zorunlu, e-postası var | 400 / 422 (mevcut) |
| iskonto, fiyat listesi yokken | girilemez | 400 `pre_order_discount_not_allowed` (mevcut) |

## 13. Failure Path to Verify

| Yol | Beklenen |
|---|---|
| deponun üst hesabı yok | distribütör = depo |
| üst hesap başka tür (ör. kurumsal grup) ya da silinmiş | distribütör = depo |
| üç basamak: depo → toptancı → distribütör | distribütör = en üstteki; MOD-0156-FU03 kuralı da ona yazılır |
| depo bir alt distribütörün | distribütör = alt distribütör; deponun ve onun hiç başlamış listesi yoksa ana distribütörünki (DL-2) |
| alt distribütörün kendi listesinin süresi dolmuş, ananınki güncel | kendi listesi, `expired` |
| imzadan sonra depo değişti | imza silinir, olay yazılır; gönderim 422 |
| deposuz taslak imzalandı, sonra depo seçildi | imza silinir, olay yazılır; gönderim 422 |
| eski taslağın deposu dolu, `distributor` bloğu yok; kaydedildi | blok dolar, imza kalır |
| imzadan sonra deponun üst hesabı değişti | gönderimde imza silinir, 422; taslak yeni distribütörle durur; Web formu onu yeniden okur, yeniden imza ve gönderim 409 almaz |
| taslakta depo değişti | distribütör, kip ve para birimi yenilenir |
| gönderim anında distribütör listesinin süresi dolmuş | sipariş o listeyle gönderilir, `expired` kaydı düşer; onay gereği değişmez |
| hiç liste yok | adet kipi; iskonto varsa 400 |
| iki atamadan biri ülkesiz ya da ülkesi tanınmıyor | ülkeli olanın ülkesi + şirketin ülkesi |
| başka ülkenin ya da ülkesiz depo (kimliği biliniyor) | 400, var olmayan depoyla aynı gövde; kayıt yok |
| temsilcinin atamasında ülke yok ya da tanınmıyor | şirketin ülkesi; o da yoksa ya da tanınmıyorsa ("AZE") 422 `pre_order_no_seat`, bütün ülkeler açılmaz |
| deponun ülkesi "Az" yazılmış | seçicide yok, siparişte 400; sayımda "tanınmayan" |
| `seller-list` kapısı kapalıyken seçiliyor | 400 `pre_order_price_source_not_enabled` |
| kiracı `seller-list` seçtikten sonra kapı kapatıldı | fiyatlama sürer; `own-list`'e dönülebilir |
| bağlı depoların hepsi başka ülkede | ülkedeki depolar gelir, hiçbiri `linked` değildir |
| başka ülkenin eczanesi (kimliği biliniyor) | 400, var olmayan eczaneyle aynı gövde; kayıt yok |
| eski taslağın eczanesi başka ülkede | taslak okunur ve iptal edilir; düzenleme ve gönderim 400 |
| başka ülkeye gönderilmiş eski sipariş | görülür, onaylanır, iletilir; kopyası 400 |
| taslak açıkken temsilcinin ataması değişti | gönderimde güncel ülke geçerlidir |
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

- [ ] AC-1 (zorunlu) — Sipariş satan tarafı ortak çözümleyicinin verdiği hesap olarak saklar: üst hesapsız depoda deponun kendisi, bir ve iki basamak yukarıda distribütör (S-1).
- [ ] AC-2 (zorunlu) — `seller` bloğu, sipariş numarası ve ön ek değişmez (S-2).
- [ ] AC-3 (zorunlu) — Gönderimden sonra hesap adı ya da üst hesap değişse de siparişteki distribütör değişmez (S-3).
- [ ] AC-4 (zorunlu) — `distributor` bloğu olmayan eski sipariş okunur; belgesi, dili ve e-postası, temsilci adı kuralı (AC-14) dışında, bugünküyle aynı çıkar (S-4).
- [ ] AC-5 (zorunlu) — Ayar `own-list` iken bağlam, önizleme ve gönderim sonuçları değişiklik öncesiyle aynıdır (S-5).
- [ ] AC-6 (zorunlu) — Ayar `seller-list` iken fiyat ve para birimi §4.2'deki sırayla gelir; satanın süresi dolmamış listesi deponun süresi dolmuş listesinden önce kullanılır; şirketimizin listesi hiç kullanılmaz (S-6).
- [ ] AC-7 (zorunlu) — Aynı satırlar için önizleme ile gönderim aynı liste, fiyat ve bulguları verir (S-7).
- [ ] AC-8 (zorunlu) — Depo seçilmeden `priceState = depot-required` döner; taslak kaydedilir, gönderim 400 alır (S-8).
- [ ] AC-9 (zorunlu) — Hiç liste yokken sipariş adet kipinde gönderilir, iskonto 400 alır ve `priceState = none` döner (S-9).
- [ ] AC-10 (zorunlu) — Art arda iki siparişte aynı eczane için iki ayrı depo seçilebilir; her sipariş kendi listesinden fiyatlanır (S-10).
- [ ] AC-11 (zorunlu) — Seçici yalnız temsilcinin ülkesindeki depoları verir; `scope=all` ile hepsini ve doğru `linked` değerini, parametresiz çağrıda ülke içindeki bugünkü sonucu döner (S-11).
- [ ] AC-12 (zorunlu) — Depo belgesinde satan (distribütör ve depo), alıcı, tedarikçi şirketimiz, tarih ve ürünler bulunur (S-12).
- [ ] AC-13 (zorunlu) — Depo nüshası ve e-postası deponun, eczane nüshası ve e-postası eczanenin ülkesinin dilindedir; belge saati de aynı ülkenin saat dilimindedir; bilinmeyen ülkede ikisi de aynı yedek dili kullanır (S-13).
- [ ] AC-14 (zorunlu) — Temsilcinin adı depo nüshasında ve depoya giden iletim e-postasının değişkenlerinde vardır; eczane nüshasında, eczane e-postasında ve DL-4'ten önce üretilmiş eczane nüshasının yeniden iletiminde yoktur (S-14).
- [ ] AC-15 (zorunlu) — Ayar değişikliği eski ve yeni değerle ayar geçmişine yazılır (S-15).
- [ ] AC-16 (zorunlu) — Başka kiracının deposu bağlamda, önizlemede ve siparişte kabul edilmez (gerçek Mongo ile) (S-16).
- [ ] AC-17 (zorunlu) — Yeni alanları göndermeyen eski istemcinin oluşturma, düzenleme, önizleme (eczanesiz dahil), kopyalama ve gönderme istekleri `own-list` kiracıda aynen çalışır ve tekrar anahtarı aynı sonucu verir; istisna yalnız DL-3'ün ülke denetimi ve AC-34'tür (S-17).
- [ ] AC-18 (zorunlu) — E-posta şablonları 7 dilde distribütörü satan olarak yazar; kiracının elle değiştirdiği şablon korunur (S-18).
- [ ] AC-19 (zorunlu) — Web formu depo değişince fiyatı yeniler; satan ve tedarikçi ayrı etiketle görünür; metinler 8 resx dosyasındadır (S-19).
- [ ] AC-20 (zorunlu) — Belge metinleri 7 dilde vardır; Arapça nüsha sağdan sola bozulmadan basılır (görsel kanıt) (S-20).
- [ ] AC-21 (zorunlu) — Süresi dolmuş distribütör listesiyle sipariş gönderilir; `priceState = expired` döner, siparişe liste kimliği, sürümü, sahibi, bitiş tarihi ve `Expired` yazılır (S-21).
- [ ] AC-22 (zorunlu) — Süresi dolmuş liste, aynı listenin süresi dolmamış haline göre sonucu ve onay gereğini değiştirmez (S-22).
- [ ] AC-23 (zorunlu) — Süre bilgisi depo ve eczane belgesinde ve dış e-posta değişkenlerinde yer almaz (S-23).
- [ ] AC-24 (zorunlu) — Temsilcinin ülkesi güncel atamalarının ülkelerinden gelir (iki ülkede ataması varsa ikisi); ülkesi yazılmamış ya da tanınmayan atama yerine ve atama yokken şirketin ülkesi sayılır; o da tanınmıyorsa seçici ve sipariş 422 alır, boş ülke kümesi hiçbir okumayı süzgeçsiz bırakmaz; atama okunamazsa 503 (S-24).
- [ ] AC-25 (zorunlu) — Eczaneye bağlı ama temsilcinin ülkesi dışındaki depo listelenmez; ülkedeki depolar gelir (S-25).
- [ ] AC-26 (zorunlu) — Ülkesi boş ya da tanınmayan ("AZE", "Az", boşluklu) depo seçicide listelenmez (gerçek Mongo ile) (S-26).
- [ ] AC-27 (zorunlu) — Dış e-postada CRM bağlantısı yoktur (S-27).
- [ ] AC-28 (zorunlu) — Bağlam, önizleme, seçici ve sipariş yanıtlarında adı kampanya, strateji ya da iskonto maliyeti (`costBearer`) taşıyan alan yoktur (S-28).
- [ ] AC-29 (zorunlu) — `context` ve `preview`, `depotAccountId` verilince siparişin saklayacağı distribütörün aynısını döner; verilmeyince alan boştur ve sonuç bugünküdür (S-29).
- [ ] AC-30 (zorunlu) — Eczane seçici başka ülkenin eczanesini vermez: ataması olan, iki ülkede ataması olan ve ataması olmayan kullanıcıda ayrı ayrı (S-30).
- [ ] AC-31 (zorunlu) — Başka ülkenin eczanesiyle oluşturma, düzenleme, kopyalama, önizleme, gönderim ve depo seçici 400 alır; gövde var olmayan eczaneninkiyle aynıdır ve kayıt oluşmaz (S-31).
- [ ] AC-32 (zorunlu) — `crm.account.read-all` ve `commercial.pre-orders.read-all` taşıyan kullanıcı da başka ülkenin eczanesine sipariş açamaz; görme hakkı olan var olan siparişi görmeye devam eder (S-32).
- [ ] AC-33 (zorunlu) — Ülkesi yazılmamış ya da tanınmayan ("Az" dahil) eczane bölge içindeyse seçilir ve siparişe konur, bölge dışındaysa ikisi de olmaz (S-33).
- [ ] AC-34 (zorunlu) — İmzadan sonra depo ilk kez seçilince ya da değişince, ya da distribütör değişince imza silinir ve `SignatureCleared` olayı yazılır; gönderimde distribütör farklı çıkarsa yanıt 422'dir ve taslak imzasızdır; ikisi de aynıysa ve deposu dolu eski taslakta yalnız blok dolduysa imza kalır (S-34).
- [ ] AC-35 (zorunlu) — Boş yeni alan ve `own-list` ayarı belgeye yazılmaz; yeni alanlar yazılıp aynen okunur; geri dönüş betiğinden sonra belgede yeni alan yoktur (gerçek Mongo ile) (S-35).
- [ ] AC-36 (zorunlu) — `seller-list`'te kopya, kaynağın deposunun listesiyle fiyatlanır ve iskontoları korur; hiç liste yoksa kopya iskontosuz oluşur (S-36).
- [ ] AC-37 (zorunlu) — Başka ülkenin ya da ülkesi boş ya da tanınmayan ("Az" dahil) deposuyla oluşturma, düzenleme, kopyalama ve gönderim 400 `pre_order_depot_invalid` alır; gövde var olmayan deponunkiyle aynıdır ve kayıt oluşmaz (S-37).
- [ ] AC-38 (zorunlu) — Alt distribütörün deposundan siparişte satan alt distribütördür; kendi listesi varsa, süresi dolmuş olsa da o, hiç başlamış listesi yoksa ana distribütörünki kullanılır ve fiyat kaydı listenin sahibini gösterir (S-38).
- [ ] AC-39 (zorunlu) — Web formunda eczane ve depo araması seçici uçları kullanır; sipariş listesinin süzgeci değişmez (S-39).
- [ ] AC-40 (zorunlu) — Önizleme `ruleState = depot-required` dönünce form, iskonto sınırının depo seçilince değişebileceğini söyler; `final` ise söylemez; form önizlemeye seçili eczaneyi her zaman, depoyu seçiliyse gönderir (S-40).
- [ ] AC-41 (zorunlu) — Bağlam ve önizleme, başka ülkenin ya da ülkesiz deposuna AC-37 ile aynı 400 yanıtını verir; DL-1 ve DL-3'ten sonra birleşen ölçer (S-41).
- [ ] AC-42 (zorunlu) — Gönderim 422 `pre_order_signature_required` dönünce Web formu taslağı yeniden okur: yeni sürüm ekrandadır, imza alanı açıktır, neden görünür; ardından imza ve gönderim yeni sürümle gider (S-42).
- [ ] AC-43 (zorunlu) — Sunucu kapısı yokken, `false` ya da okunamaz değerdeyken `seller-list` seçimi 400 `pre_order_price_source_not_enabled` alır ve ayar değişmez; `true` iken geçer. Kapı sonradan kapatılınca `seller-list` seçmiş kiracının fiyatlaması sürer, öteki ayarları kaydedilir ve `own-list`'e dönülür (S-43).

## 17. Test Expectations

| No | Sabotaj (üretim kodunda) | Kırmızıya dönen test |
|---|---|---|
| S-1 | Sabotaj: üst hesabı okuma; ayrı koşuda tek basamakta dur | AC-1 |
| S-2 | Sabotaj: ön eki distribütörden al | AC-2 |
| S-3 | Sabotaj: yanıtı hesaptan yeniden oku | AC-3 |
| S-4 | Sabotaj: blok yokken yeni belge kuralını uygula | AC-4 |
| S-5 | Sabotaj: varsayılanı `seller-list` yap | AC-5 |
| S-6 | Sabotaj: liste yoksa şirketimizin listesine düş; ayrı koşuda deponun süresi dolmuş listesini öne al | AC-6 |
| S-7 | Sabotaj: önizlemede depoyu yok say | AC-7 |
| S-8 | Sabotaj: depo yokken `none` döndür | AC-8 |
| S-9 | Sabotaj: liste yokken gönderimi reddet | AC-9 |
| S-10 | Sabotaj: ilk siparişin deposunu eczaneye sabitle | AC-10 |
| S-11 | Sabotaj: `linked` değerini hep `true` yap; ayrı koşuda ülke süzgecini kaldır | AC-11 |
| S-12 | Sabotaj: belgede satan adını `seller`'dan al | AC-12 |
| S-13 | Sabotaj: eczane nüshasında depo ülkesini kullan; ayrı koşularda saati şirketimizin ülkesinden al ve e-postada yedek dili boş bırak | AC-13 |
| S-14 | Sabotaj: eczane nüshasına temsilci adını bas; ayrı koşularda depo e-postasından adı çıkar ve eski eczane nüshasını yeniden kullan | AC-14 |
| S-15 | Sabotaj: ayar farkından `priceSource` satırını çıkar | AC-15 |
| S-16 | Sabotaj: depo okumasındaki iki kiracı katını (`AccountRepository.cs:42-49`, `PreOrderCommandHandlers.cs:69`) birlikte çıkar | AC-16 |
| S-17 | Sabotaj: `PreOrderInput`'a dolu varsayılanlı alan ekle; ayrı koşuda eczanesiz önizlemeyi reddet | AC-17 |
| S-18 | Sabotaj: tohumlamada değiştirilmiş şablonu ez | AC-18 |
| S-19 | Sabotaj: formda depo değişince önizleme çağrısını kaldır | AC-19 (Diten.Web.Tests) |
| S-20 | Sabotaj: Arapça belge resx dosyasından bir anahtarı sil | AC-20 (metin testi; sağdan sola görünüm ayrıca görsel kanıtla) |
| S-21 | Sabotaj: sipariş kaydına `ValidTo` ve `Expired` yazma | AC-21 (gerçek Mongo ile) |
| S-22 | Sabotaj: süresi dolmuş listeyi onay nedeni say | AC-22 |
| S-23 | Sabotaj: süre bilgisini depo belgesine bas | AC-23 |
| S-24 | Sabotaj: her zaman şirketin ülkesini kullan; ayrı koşularda yalnız ilk atamayı oku, ülkesiz ya da tanınmayan atamayı atla, okunamayan atamayı "atama yok" say, tanınmayan şirket ülkesinde boş küme dön ve boş kümede süzgeçsiz oku | AC-24 |
| S-25 | Sabotaj: bağlı depoları ülke süzgecinden muaf tut | AC-25 |
| S-26 | Sabotaj: tanınmayan ülke dalını aç; ayrı koşuda ülkeyi `Normalize` ile bellekte süz | AC-26 |
| S-27 | Sabotaj: dış e-postaya CRM bağlantısı koy | AC-27 |
| S-28 | Sabotaj: önizleme yanıtına `campaignName` alanı ekle; ayrı koşuda satır yanıtına `costBearer` ekle | AC-28 (yanıt türlerini tarayan test) |
| S-29 | Sabotaj: önizlemede distribütör olarak deponun kendisini dön | AC-29 |
| S-30 | Sabotaj: seçicide ülke süzgecini kaldır; ayrı koşuda yalnız atamasız dalda kaldır | AC-30 (gerçek Mongo ile) |
| S-31 | Sabotaj: ülke denetimini dört noktadan ayrı koşularda kaldır: `FillAsync` (oluşturma, düzenleme, kopyalama; `:291-298`), gönderim (`:417`), önizleme, depo seçici | AC-31 |
| S-32 | Sabotaj: `read-all` varken denetimi atla | AC-32 |
| S-33 | Sabotaj: ülkesiz eczaneyi her yerde kabul et; ayrı koşularda her yerde reddet ve "Az" değerini `Normalize` ile tanı | AC-33 |
| S-34 | Sabotaj: depo karşılaştırmasını çıkar; ayrı koşularda boş depodan geçişi değişiklik sayma, distribütör karşılaştırmasını düzenlemeden ve gönderimden çıkar, eski taslakta bloğun ilk dolmasını değişiklik say | AC-34 (iki depo aynı distribütöre bağlıdır) |
| S-35 | Sabotaj: `SetIgnoreIfNull`'u kaldır; ayrı koşularda `SellerAccountId` eşlemesini ve betikten bir alanı çıkar | AC-35 |
| S-36 | Sabotaj: kopyalamada kipi şirketimizin listesinden hesapla | AC-36 |
| S-37 | Sabotaj: depo ülke denetimini `FillAsync` ve gönderimden ayrı koşularda kaldır; ayrı koşuda denetimde `Normalize` kullan | AC-37 |
| S-38 | Sabotaj: satan olarak ana distribütörü yaz; ayrı koşularda ananın listesini adaylardan çıkar ve ananın güncel listesini satanın süresi dolmuş listesinden öne al | AC-38 |
| S-39 | Sabotaj: formun aramasını `api/crm/accounts` ucuna döndür | AC-39 (Diten.Web.Tests) |
| S-40 | Sabotaj: `ruleState` metnini hiç gösterme; ayrı koşularda her zaman göster ve önizleme gövdesinden eczaneyi çıkar | AC-40 (Diten.Web.Tests) |
| S-41 | Sabotaj: depo ülke denetimini bağlamdan, ayrı koşuda önizlemeden kaldır | AC-41 |
| S-42 | Sabotaj: 422'den sonra yeniden okumayı kaldır; ayrı koşuda taslağı oku ama eski sürümü tut | AC-42 (`frontend/Diten.Web/tests/`) |
| S-43 | Sabotaj: kapının varsayılanını açık yap; ayrı koşularda kapıyı kaldır, okunamayan değeri açık say, kapalıyken fiyatlamayı `own-list`'e düşür ve değişmeyen `seller-list`'i reddet | AC-43 |

Mevcut `PreOrder*Tests.cs` beklentileri `own-list` ile değişmeden yeşil kalır; yalnız DL-3'te test eczanelerine ve depolarına ülke yazılır. Platform için bildirim kataloğu ve şablon testleri koşulur.

## 18. Ready-for-dev Checklist

- [x] Künye, düzen, doğrulama, hata yolu, yetki, Gateway, denetim bölümleri yazılı.
- [x] Tur gerekiyor mu: tur yok (UXH-001).
- [x] MOD-0168-FU01 main'de (PR 577); atıflar 911ed3a72'ye karşı yeniden ölçüldü.
- [x] Sahip kararları K-DF-3, K-DS-2, K-DS-3, K-DS-4 ve Y-4…Y-7 işlendi.
- [x] K-DF-3 ek: sahip onayladı (2026-12-25, CT özetine «hepsi tamam»).
- [x] S-W (K-DF-4 bununla kapandı), S-X ve S-Y sahip onayıyla işlendi (karar kaydı, Dokuzuncu tur); Y-8, Y-9 ve Y-7 ek sahip kararıdır.
- [x] K-DS-1, K-DS-5 ve Y-8 ek sahip onayıyla işlendi (karar kaydı, Onuncu tur).
- [x] S-CC sahip onayıyla işlendi (karar kaydı, On birinci tur). Sahip yanıtı bekleyen dilim yok.
- [ ] CT-APR-02 bağımsız inceleme (tur 1: KOŞULLU, 19 bulgu; tur 2: KOŞULLU, 9 bulgu; tur 3: KOŞULLU, 4 bulgu revizyon 8'de işlendi; tur 4 bekliyor).
- [x] `ready-for-dev` sahip kararı (2026-12-26, karar kaydı).
- [ ] Aynı SHA'ya CT-APR-01 onay satırı.
- [x] Kayıt defteri satırı var.

### Kararlar

| No | Karar | Kaynak | Pakette |
|---|---|---|---|
| K-DF-3 | Yenisi yayımlanana dek son geçerli distribütör listesi; iç kullanıcıya bilgi, engel değil | sahip, 2026-12-25 | §4.2, AC-21…AC-23 |
| K-DF-3 ek | Hiç liste yoksa sipariş adet kipinde açılır | sahip, 2026-12-25 (CT özetine «hepsi tamam») | §4.2, AC-9 |
| K-DF-4 / S-W | Depo hesabının üst hesabı distribütördür; bir depo kaydı tek distribütöre bağlıdır | sahip onayladı, 2026-12-25 (karar kaydı, Dokuzuncu tur) | §4.1, AC-1 |
| S-X | Alt distribütör kendi adına satar; kendi listesi yoksa ana distribütörünki | sahip onayladı, 2026-12-25 (karar kaydı, Dokuzuncu tur) | §4.1, §4.2, AC-38 |
| S-CC | Başka ülkenin ya da ülkesi yazılmamış deposuyla sipariş reddedilir | sahip onayladı, 2026-12-25 (karar kaydı, On birinci tur) | §4.3.2, AC-37, AC-41 |
| S-Y | İmzadan sonra depo ya da distribütör değişirse imza silinir; ilk seçim de değişikliktir (CT) | sahip onayladı, 2026-12-25 (karar kaydı, Dokuzuncu tur) | §4.1, AC-34 |
| K-DS-1 | Distribütör listesiyle fiyatlama kiracı ayarıdır, kapalı başlar | sahip onayladı, 2026-12-25 (karar kaydı, Onuncu tur) | §4.2, AC-5 |
| K-DS-2 | Temsilci kendi ülkesindeki bütün depo ve distribütörleri görür, bağlılar işaretli | sahip, 2026-12-25 | §4.3.2, AC-11, AC-25, AC-26 |
| Y-4, Y-5 | Ülke bölge atamasından, yoksa şirketten; ülkesi yazılmamış depo çıkmaz, canlıdan önce tamamlanır | sahip, 2026-12-25 | §4.3, AC-24, AC-26 |
| Y-6 | Temsilci başka ülkedeki eczaneyi görmez, ona sipariş açamaz | sahip, 2026-12-25 | §4.3.1, AC-30…AC-32 |
| Y-8 | Ülkesi yazılmamış eczane yalnız bölge içindeyse görünür | sahip, 2026-12-25 («tamam») | §4.3.1, AC-33 |
| Y-8 ek, K-HU-3 | Ülkesiz eczanenin siparişi, özgül ülke kuralı varsa onaya gider (kodu MOD-0156-FU03 DL-2) | sahip onayladı, 2026-12-25 (karar kaydı, Onuncu tur) | §4.3.1 |
| K-PO-2 | Eski karar (`mod0168-fu01-owner-decisions-01.md:27`, `:62-66`): (a) atamasız temsilciye bütün eczaneler, (b) seçici yetki kapısı değildir. (a) ve eczane için (b) Y-6 ile, depo için (b) S-CC ile değişir | sahip / CT, 2026-12-25 | §4.3; MOD-0168-FU01 AC-2 artık "şirketinin ülkesindeki eczaneler + `unassigned`" bekler |
| Y-9 | İç kullanıcı da sipariş açarken aynı denetimden geçer | sahip, 2026-12-25 («tamam») | §4.3.1, AC-32 |
| K-DS-3, Y-7 | Temsilcinin adı eczane belgesinden çıkar, depo belgesinde kalır | sahip, 2026-12-25 | §4.4, AC-14 |
| Y-7 ek | E-postaların yanıt adresi temsilci kalır (eczane yanıt yazarken adresi görebilir) | sahip, 2026-12-25 («tamam») | §4.4 |
| K-DS-4 | Belge alıcının ülkesinin dilinde; e-postaya da aynı kural uygulandı | sahip, 2026-12-25 | §4.4, AC-13 |
| K-DS-5 | Mevcut forma alan ve bir ayar; mockup yok | sahip onayladı, 2026-12-25 (karar kaydı, Onuncu tur) | §11 |
| — | `seller-list` seçimi kapalı başlayan sunucu ayarının arkasında; hesap ülkesinde tek ölçü; tanınmayan şirket ülkesinde 422; formun yeniden okuması DL-1'de | CT kararı | §4.1, §4.2, §4.3, AC-24, AC-42, AC-43 |

### Bulgu → nerede kapandı

**Tur 3 (bd66da12), revizyon 8** (numaralar önceki turların devamıdır):

| Bulgu | Nerede |
|---|---|
| F-25 tanınmayan şirket ülkesi | §4.3, §7 canlı koşulu, §13, AC-24 |
| F-26 `seller-list` açma koşulunu uygulayan yoktu | §4.2 "Seçimin sunucu kapısı", §5, §7, §12, §13, AC-43 (DL-2) |
| F-27 "tanınmayan ülke"nin iki ölçüsü | §4.3 "tek ölçü", §7, §13, AC-26, AC-33, AC-37 |
| F-28 form eski sürümle kalıyordu | §4.1, §5, §11, §13, AC-42 (DL-1) |
| MOD-0156-FU03 F-1 eczanesiz önizleme | §11, AC-40, Mobil notu |
| Raporun iki notu | S-34 (eski taslak istisnası); dilim tablosu DL-1 (AC-41) |

**Tur 2 (72057920), revizyon 7:**

| Bulgu | Nerede |
|---|---|
| F-5 depo reddi sahibe sorulmamıştı | S-CC; §4.3.2, Kararlar, karar kaydı |
| F-7 "müşterilerim" açığı kayıtta yoktu | Handoff ve karar kaydında MOD-0149 takip işi |
| F-9 tanınmayan ülke | §4.3, §7 canlı koşulu, §13, AC-24 |
| F-18 açma koşulu yalnız öneriydi | §7, kesin koşul |
| F-20 AC-37 DL-1'e bağlıydı | AC-41 ayrıldı; DL-3 bağımsız kaldı |
| F-21 ilk depo seçimi ve imza | §4.1, §4.7 M-8, §13, AC-34 |
| F-22 geri dönüş sırası | §4.5 (dört pakette aynı sıra) |
| F-23 AC-35 DL-4'te yoktu | dilim tablosu, S-35 |
| F-24 Y-8 ek'in dilimi | karar kaydı düzeltildi: MOD-0156-FU03 DL-2 |

**Tur 1 (0e6a3b5e), revizyon 6:**

| Bulgu | Nerede |
|---|---|
| F-1 depo değişince imza kalıyordu | S-Y (sahip onayladı); §4.1, §13, AC-34 |
| F-2 geri dönüş yoktu | §4.5, AC-35 |
| F-3 eczanesiz önizleme | §4.3.1, §12, AC-17 |
| F-4 kopyalama kipi ayrı hesaplıyor | §4.2, AC-36 |
| F-5 başka ülkenin deposu | §4.3.2, §12, §13, AC-37 |
| F-6 K-PO-2 değişti | Kararlar tablosu |
| F-7 "müşterilerim" açığı | §4.3.1, §20 (MOD-0149 takip işi) |
| F-8 K-HU-3 kesin yazılmıştı | §4.3.1, Kararlar, dilim tablosu |
| F-9 ülkesiz veri, karışık atama | §4.3, §7 canlı koşulu, §13, AC-24 |
| F-10 eşleme ve test klasörleri | §5, AC-35 |
| F-11 iki zayıf sabotaj | S-16, S-31 |
| F-12 maliyet temsilciye gidiyordu | §4.2, AC-28 |
| F-13 üç basamaklı hesap | ortak çözümleyici, §4.1, §13, AC-1 |
| F-14 liste sırası | §4.2, AC-6 |
| F-15 saat dilimi ve yedek dil | §4.4, AC-13 |
| F-16 saklı eczane PDF'i | §4.4, AC-14 |
| F-17 form eski ucu okuyordu | form geçişi DL-3'te; §4.3.2, AC-39 |
| F-18 Platform izni ve ayarı açma koşulu | §7, dilim tablosu |
| F-19 kayıt satırı, bekleyen kararlar | §0, dilim tablosu |

**Önceki revizyonlar:**


| Bulgu | Nerede |
|---|---|
| Süresi dolan liste "liste yok" sayılıyordu; S-9 yeni kararın tersini sınıyordu | §4.2, AC-9, AC-21, S-9 |
| Seçici ülkeye bakmıyordu | §4.3, DL-3 |
| Web formu seçici ucu kullanmıyor; satır görünürlüğü depoları gizliyor | §4.3, §11, AC-19 |
| Temsilci adı bugün eczane nüshasına da basılıyor | §4.4, AC-14 |
| `depotAccountId` DL-2'deydi, onu sınayan AC-16 DL-1'deydi | §3, §4.1, DL-1 |
| Bir AC iki kuralı tek sabotajla ölçüyordu (ad ve bağlantı) | AC-14, AC-27 |
| Rev. 3: başka ülkenin eczanesine sipariş açılabiliyor; ataması olmayan bütün ülkeleri görüyor | §4.3.1, AC-30…AC-32, DL-3 |
| Rev. 3: `linkedOutsideCountry` alanının dayandığı durum kalktı | alan çıkarıldı (§4.3.2, §4.7) |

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

- **MOD-0149 takip işi:** bölge ataması olmayan temsilcinin "müşterilerim" ucunda ve `crm.account.read-all` taşıyanın müşteri ekranlarında başka ülkenin
  hesaplarını görmesi (§4.3.1).
- Distribütöre göre sipariş süzgeci ve rapor. · Seçicide "yürürlükte listesi var" işareti. · Distribütörün vergi numarası ve GLN'si
  (Account alanı ister). · Distribütörün kendi sipariş numarasını kaydetme (RC-7 ile).

## 21. Audited Events

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`,
`crm-merkezi-iletim`, yol b. Yeni komut yok; defter değişmez.
Merkezi kayda değişen alan **adlarını** yazma yolu (PR 578) CRM'de kurulu değil: servis alan kataloğu kaydetmiyor
(`ICentralAuditFieldCatalog.cs:9`); bu paket kurmaz. Tablodaki alanlar CRM'in kendi değişiklik kaydındadır.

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
| `COMPREORDERFORM` | depo seçimi fiyatı belirler; satan distribütördür; yalnız kendi ülkenizin eczaneleri ve depoları gelir; süresi dolmuş liste bilgisi |
| `COMPREORDERAPPROVE` | satan ve tedarikçi satırlarının anlamı |
| `PREORDERSETTINGS` | fiyat kaynağı ayarı ve seçmeden önce yapılacaklar; seçenek sunucuda henüz açılmamış olabilir |

`Help.{KOD}.Step{n}` metinleri 7 dilde güncellenir; yeni sayfa ve yeni adım yok. Tur yok.

## Mobil notu

1. Depo seçilince `context` ve `preview` çağrılarına `depotAccountId` ekleyin; fiyat, para birimi ve kip depoya göre değişebilir. `preview` çağrısında
   `pharmacyAccountId`'yi de her zaman gönderin: eczane yoksa ülke kuralı sonuca girmez (`ruleState = pharmacy-required`, MOD-0156-FU03).
2. `priceState = depot-required` ise "önce depo seçin", `none` ise "bu distribütörün fiyat listesi yok" gösterin. `expired` ise
   "fiyat listesinin süresi doldu" bilgisini `priceList.validTo` ile gösterin; siparişi durdurmayın.
3. Satan taraf için `distributor`, tedarikçi için `seller` alanını gösterin; `distributor` boşsa eski sipariştir.
4. Eczane ve depo seçici yalnız temsilcinin ülkesini döner (dilim canlıya çıkınca parametresiz çağrı da daralır). `scope=all` ile ülkedeki
   bütün depolar gelir; `linked: true` olanları işaretleyin. Çevrimdışı saklanan eczane başka ülkedeyse sipariş 400 `pre_order_pharmacy_invalid`
   alır, depo başka ülkedeyse 400 `pre_order_depot_invalid`; tekrar denemeyin, yeniden seçtirin.
5. İmzadan sonra depo seçilir ya da değişirse sunucu imzayı siler; yeniden imza isteyin. Gönderim 422 `pre_order_signature_required` dönerse taslağı yeniden okuyun.
6. Sözleşme kırılmaz. `seller-list` kapısı ancak bu maddeler sizde yayımlandıktan sonra açılır.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Satan taraf: distribütör bloğu, bağlam ve önizlemede depo, taraf ülkeleri, imzanın silinmesi ve formun taslağı yeniden okuması, eski kayıtlar ve geri dönüş (AC-1…AC-4, AC-16, AC-17, AC-28, AC-29, AC-34, AC-35, AC-42; DL-3 önce birleştiyse AC-41) | Entity Fields, Frontend File Contract, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Fiyat kaynağı ayarı ve kapalı başlayan kapısı; bağlam, önizleme ve gönderim depoya göre fiyatlar; kopyalama, alt distribütör, süresi dolmuş liste izi (AC-5…AC-10, AC-15, AC-21…AC-23, AC-35, AC-36, AC-38, AC-43) | Entity Fields, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Temsilcinin ülkesi: eczane ve depo seçici, siparişte eczane ve depo denetimi, bağ işareti, formun araması — DL-1'den bağımsız (AC-11, AC-24…AC-26, AC-30…AC-33, AC-37, AC-39; DL-1 önce birleştiyse AC-41) | Entity Fields, Frontend File Contract, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Depo ve eczane belgesi, e-posta dili ve temsilci adı (AC-12…AC-14, AC-20, AC-27, AC-35) | Entity Fields, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-5 | Platform bildirim kataloğu ve 7 dil şablon metni (AC-18) | Repo Scope, Dependencies, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-6 | Web ekranları, ayar ve yardım metni, `ruleState` metni (AC-19, AC-40) | Layout & Shell Contract, Frontend File Contract, Page Help (UXH-001), Acceptance Criteria | CT-E2 | plan kimliği yok | plan satırı yok |

### Dilim tahmini ve bağımlılık

| Dilim | Beklediği (kod) | Beklediği (sahip yanıtı) | Boyut | Kod süresi (kod ajanı) |
|---|---|---|---|---|
| DL-1 | MOD-0156-FU04 DL-1 (çözümleyici) | — | orta (~16 dosya, ~880 satır) | ~1,5 saat |
| DL-2 | DL-1, MOD-0156-FU04 DL-2 | — | orta (~26 dosya, 8'i resx; ~1.150 satır) | ~1,75 saat |
| DL-3 | — | — | orta (~14 dosya, ~950 satır) | ~1,75 saat |
| DL-4 | DL-1 | — | orta (~14 dosya, 7'si resx) | ~1 saat |
| DL-5 | DL-4, Platform izni (XMC-001) | — | küçük (~5 dosya, 7 dil metin) | ~45 dk |
| DL-6 | DL-2, DL-3, MOD-0156-FU03 DL-3 | — | orta (~21 dosya, çoğu resx) | ~1,25 saat |

Paketlerin ortak sırası: karar kaydı § "Dilim sırası" (tek tablo).

Boyut kıyası: MOD-0168-FU01 DL-1 8 dosya / 696 satır, DL-3 14 dosya / 811 satır (`git show --shortstat`). Süre tahmindir, ölçüm
değildir; derleme ve test dahildir, inceleme, onay, ekran denemesi ve mobil iş dahil değildir.

## Handoff

- **Sahibe:** bu paketin hiçbir dilimi sahip yanıtı beklemez.
- **MOD-0149 takip işi (soru değil):** "Müşterilerim" ekranı sahibin «Temsilci başka ülkedeki eczaneyi görememesi lazım» sözünü henüz karşılamıyor
  (§4.3.1, §20). Ayrı işle düzeltilir; bu paketin dilimlerini durdurmaz.
- **CT'ye:** CT-APR-02 incelemesi; DL-5 için Platform izni; DL-3 canlısından önce §7'deki veri sayımı.
- **Mobil ekibe:** "Mobil notu" ve §4.7 kapalı tablo; kapı açılmadan önce sürüm teyidi.
- **Dağıtım listesine:** `Commercial:PreOrders:SellerListSelectionEnabled = true` yalnız §7'deki dört koşul tamamlanınca, elle, bütün CRM örneklerinde.
- Bu paket kod, commit, push ya da dağıtım izni değildir.
