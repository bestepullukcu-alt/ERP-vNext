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
entity_base: EntityBase (tek yeni entity: `DistributorSkuCode`, DL-3; `PriceList` ve `PriceListImport`'a eklemeli alan)
status: ready-for-dev
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0156-fu04-distributor-price-lists
started: 2026-12-25
target: TBD (CT-APR-01 onay satırı ve kod izni sonrası)
form_field_count: 7
decision_ids: [K-DF-1, K-DF-2, K-DF-3, K-DF-4, K-DF-5, K-DF-6, K-DF-7, K-DF-8, Y-3, S-L, S-V, S-W, S-X, S-X ek, S-Z]
predecessor: MOD-0156 (fiyat listesi, içe aktarma, onay, değerlendirme)
consumers: MOD-0168-FU02 (sipariş distribütör listesinden fiyatlanır) · MOD-0156-FU05 (distribütörün kendi yayımladığı liste aynı kayıtta tutulur) · MOD-0156-FU03 (ortak çözümleyici: kuralın distribütörü, ana distribütör) · Web fiyat ekranları
dependencies:
  - MOD-0156 (ana paket — fiyat listesi kayıt sistemi)
  - MOD-0149 (Account — distribütör ve depo; salt okuma) · MOD-0150 (Account Relationship — alt distribütör bağı; salt okuma, DL-1)
  - MOD-0048 (BRD `currency-minor-units`; salt okuma)
  - MOD-0290 (MDM ürün; mevcut okuma)
  - MOD-0023 (dört göz onayı; değişmez) · CRM ortak onay kodunun çift gönderim düzeltmesi (ayrı dal; DL-1'den önce main'de)
  - Platform bildirim kataloğu ve şablonları (yalnız DL-5; beyan edilmiş dokunuş, XMC-001)
---

# MOD-0156-FU04 — Distribütör ve depo fiyat listeleri

> **`ready-for-dev` — onay satırı bekler; tek başına kod izni vermez.** Sıra: bu sürümün CT-APR-02 incelemesi → aynı SHA'ya CT-APR-01 onay
> satırı → sahibin ayrı kod izni → kod. `runtime_code_allowed: false` bunu söyler; onaydan sonra künye değişmez.
>
> **Ne getirir:** bir fiyat listesi artık bir distribütörün ya da onun bir deposunun olabilir; Excel'den ya da ekrandan elle
> girilir. Yenisi yayımlanana dek distribütörün son geçerli listesi kullanılır. Şirketimizin kendi listesi ayrı yaşamaya
> devam eder ve hiçbir sonucu değişmez.
>
> **Kararlar:** `docs/records/decisions/2026-12/rc4-rc5-owner-decisions-01.md` (paketlerin dilim sırası da orada, tek tabloda).
>
> **Kod kanıtı:** `dosya:satır` atıfları `origin/main` 911ed3a72'den ölçüldü, 2026-12-25; bbcf42ba2'ye kadar atıf yapılan kod değişmedi. Ölçülmeyen
> yerde "ölçülmedi" yazar.
>
> **Revizyon 10 (2026-12-26):** künye `ready-for-dev` oldu (sahip kararı: «geçir»). Kural, alan, dilim ve ölçüt değişmedi. Tur 5 (UYGUN) incelemesinden kalan
> bulgular karar kaydının "Kodlama notları" bölümünde **zorunlu ek ölçüttür**: FU04 tur 5 F-1; ayrıca FU03 F-2 (503 kodu).
>
> **Revizyon 9 (2026-12-25):** bağımsız inceleme tur 4'ün 7 bulgusu işlendi (`docs/records/reviews/MOD-0156-FU04/2026-12-25-78df81b6.md`; tablo
> §18'de). Başlıca değişiklikler: aynı anda iki gönderimi kapatan ortak düzeltme DL-1'in ön koşuludur; onayda geri çevrilen her liste 409 döner;
> yeniden hesaplama betiği liste düzeyinde yazar; geri dönüş betiği yalnız geri alınan dilimlerin alanlarını siler (MOD-0156-FU05 tur 4, F-3).
>
> **Revizyon 7–8 (2026-12-25):** tur 2 ve 3'ün 15 bulgusu: kişi kalemlerden önce yazılır; satan her adımda yeniden bulunur; onayda geri çevirmenin tek
> kuralı; gönderimden sonra değişen kalem yayımı durdurur; ürün kodu eşleşmesi onu getiren listeyle yaşar.
>
> **Revizyon 2–6 (2026-12-25):** Excel ve elle giriş, son geçerli liste, iki kişilik onay, distribütöre bilgi e-postası, ortak satan çözümleyicisi,
> tekil indeks, distribütörün ürün kodu. Distribütörün kendi girişi ve onayı MOD-0156-FU05'tedir; bu paket onu beklemez.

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

Kayıt defteri satırı var (`module-id-registry.md:310`).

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
| Hangi deponun hangi distribütöre bağlı olduğu | MOD-0149, MOD-0150 | ortak çözümleyiciyle okur (§4.1.1); değerlendirmeye hesap sırasını çağıran verir |
| Distribütörün kendi ürün kodu | bu paket (`DistributorSkuCode`, DL-3) | MOD-0156-FU05 aynı kaydı kullanır |

## 3. Owned Objects

| Nesne | Değişiklik | Dilim |
|---|---|---|
| `PriceList` | `SellerAccountId`, `SellerAccountName`, `SellerAccountCode`, `DistributorAccountId`, `EntryOrigin`, `ContributorIds`, `SubmittedItems` | DL-1 |
| `SellerResolver` (ortak çözümleyici, §4.1.1) | yeni; satan ve alt distribütör bağı DL-1'de, ana distribütörün aday olması DL-2'de | DL-1, DL-2 |
| `PriceListPhases` | `expired-in-use`, `seller-changed` (ikisi de yalnız distribütör listesinde) | DL-1 |
| `PriceListInput`, `PriceListDto`, liste süzgeci | aynı alanlar | DL-1 |
| `ListPublishedAsync`, `ListPublishedForAsync` | liste sahibi anahtara girer | DL-1 |
| `EvaluationRequest`, `IPriceResolver` | isteğe bağlı `SellerCandidates` | DL-2 |
| `PriceListRef` | `SellerAccountId`, `SellerAccountName`, `ValidTo`, `Expired` (sonda, varsayılanlı) | DL-2 |
| `PriceListImport`, yükleme gövdesi, `PriceListImportRow`, `PriceListItem` | liste sahibi alanları; satırda ve kalemde `DistributorSkuCode` ve `SkuFromRecord` (yayıma kadar taşınır) | DL-3 |
| `DistributorSkuCode` (`commercial_distributor_sku_codes`) | yeni: distribütör + distribütör kodu → bizim ürünümüz ve onu getiren listeler; gerekçeyle kaldırma ucu | DL-3 |
| Fiyat listesi ekranları | alan, kolon, süzgeç | DL-4 |
| `commercial.pricelist.sellerinformed` bildirim olayı ve şablonu | yeni (Platform kataloğu) | DL-5 |

Yeni izin anahtarı: **yok**. Yeni komut ve uç: yalnız eşleşme kaldırma (§4.6.1, DL-3). Yeni koleksiyon: yalnız `commercial_distributor_sku_codes`.

## 4. Entity Fields

### 4.1 Liste sahibi

| Alan | Tür | Zorunlu | Kural |
|---|---|---|---|
| `SellerAccountId` | Guid? | hayır | `null` = şirketimizin kendi listesi; doluysa Account, türü `distributor` ya da `wholesaler`, silinmemiş |
| `SellerAccountName`, `SellerAccountCode` | string? | sunucu yazar | oluşturma anındaki ad ve kod |
| `DistributorAccountId` | Guid? | sunucu yazar | satıcılı listenin distribütörü (§4.1.1 "satan"); taslakken her yazımda yeniden bulunur, yayımda sabitlenir; gövdeden okunmaz. MOD-0156-FU05 §4.6 görünürlüğü ve S-V buna bağlıdır |
| `ContributorIds` | string[]? | sunucu yazar | bu listeye fiyat giren, dosya yükleyen, düzenleyen ve dönüştüren herkesin kullanıcı kimliği |
| `SubmittedItems` | `RoundNo`, `Hash` | sunucu yazar | gönderilen kalemlerin özeti (aşağıda "Gönderimden sonra değişen kalem") |
| `EntryOrigin` | string? | sunucu yazar | `own-team`; `seller` değerini yalnız MOD-0156-FU05'in yayım adımı yazar |

- **Listeye dokunan hiç kimse onaylayamaz.** `CreatedBy` / `UpdatedBy` yalnız ilk ve son kişiyi tutar (belirteçteki kullanıcı kimliği,
  `HttpActorContext.cs:32`); dönüştürme ikisine de dönüştüreni yazar (`PriceListImportHandlers.cs:275-281`), yükleyen kaybolur (`:118`). Bu yüzden her
  yazım (form, kalem, yükleme, dönüştürme) kişiyi `ContributorIds`'e ekler. Karar (`PriceListCommandHandlers.cs:472`) ve onayın uygulanması
  (`PricingApproval.cs:83-96`) bugünkü `IsOwn`'a ek olarak bu alana bakar: 403 `price_list_sod`. Kural bütün fiyat listelerinde (şirketimizinki dahil)
  geçerlidir; ortak `WorkflowApprovalCore.IsOwn` **değişmez**, öteki modüller etkilenmez. Yeni sürüm boş alanla başlar: kopyalanan fiyatlar önceki
  onaydan geçmiştir. Alanı olmayan eski kayıtta bugünkü kural çalışır.
- **Önce kişi, sonra kalem.** Bugün kalemler listeden önce yazılır (`PriceListCommandHandlers.cs:211`, sonra `:216-223`); liste yazımı 409 alınca
  değişen kalem kalır. Bu yüzden sıra şudur: bütün denetimler ve MDM ürün okuması, sonra kişinin yazımı (koşulu taslak durumu ve
  okunan sürüm), sonra kalemler. Kişi yazımı tutmazsa kaleme dokunulmaz, 409 döner. Kalem ekleme, değiştirme, silme ve yarıda kesilen toplu yazım
  aynı yoldan geçer; dönüştürme ve sürüm listeyi kişiyle birlikte yazar.
- **Gönderimden sonra değişen kalem.** Kalem yazımı listenin durumuna bakmaz (`PriceListItemWriter.cs:98-154`): kişi yazıldıktan hemen sonra liste
  gönderilirse kalemler onaydaki listeye düşer. Gönderim çakışınca listeyi yeniden okuyup yine onaya geçirir (`WorkflowApprovalCore.cs:178-194`). Bu
  yüzden liste `in_review` yazılırken aynı yazımda, silinmemiş kalemlerin kimlik ve sürümlerinin sıralı özeti (SHA-256) ve tur numarası saklanır. Yer:
  fiyat listesinin kendi deposu (`PriceListStore`, `PricingApproval.cs:255`); ikinci deneme de oradan geçer, ortak onay kodu değişmez. Özet her turda **bir**
  kez yazılır: kararın kaydı da liste onaydayken aynı depodan geçer (`:336-362`) ve onu yenilemez. Onayda özet yeniden
  hesaplanır; farklıysa `price_list_items_changed` (§4.6.2). Kalemin sürümü her yazımda artar (`PricingRepositories.cs:19-33`); saat karşılaştırması
  birden çok örnekte güvenilir olmadığı için seçilmedi. Kural bütün fiyat listelerindedir; alanı olmayan eski onaylarda atlanır. Özet ile yayım yazımı
  arasındaki an kalan risktir.
- **Aynı anda iki gönderim (DL-1'in ön koşulu).** Bugün gönderimin ikinci denemesi yeniden okuduğu kaydın durumuna bakmaz (`WorkflowApprovalCore.cs:178-194`), onayın
  uygulanması da (`PricingApproval.cs:186-203`): ikinci bir açık tur kalır ve taslağa dönmüş liste kendiliğinden yayımlanabilir. Bunu ortak kodun ayrı düzeltmesi
  kapatır (§7): ikinci gönderim 409 alır ve tur yazmaz, iş akışının sonucu yalnız `in_review` kayda uygulanır. Bu paket kendi deposuna ayrı denetim eklemez,
  davranışı ölçer (AC-42).
- `EntryOrigin` fiyatı hangi tarafın verdiğini, `SellerAccountId` listenin kimin olduğunu söyler. Gövdedeki değer yok sayılır.
- **MOD-0156-FU05 ile sınır.** Distribütör bu paketin uçlarına girmez. Kendi taslağını yazar ve yayımlar; o paketin yayım adımı otomatik
  denetimlerden sonra `EntryOrigin = seller` listesini doğrudan `published` olarak üretir. Bu paketin üç yolu (form, sürüm, içe aktarma)
  `own-team` listesidir ve iki kişilik onaydan geçer; onay bugünkü gibi listeyi yayımlar. Distribütörün etkin hesabı olduğunda araya giren onay
  adımını o paketin DL-7'si ekler. Değerlendirme iki kaynağı ayırmaz.
- **Tek alan yeter.** Depo da distribütör de Account'tır; liste ikisinden birine ait olur. Ayrı distribütör ve depo alanı
  tutulmaz; hangisinin önce geleceği değerlendirme anında belirlenir (§4.3).
- Şirketimiz (`LegalEntityId`) her listede zorunlu kalır: distribütör listesi "bu şirketin ürünleri için, bu distribütörün
  fiyatı" demektir.
- `SellerAccountId` oluşturmadan sonra değişmez (şirket gibi); yeni sürüm (`CreatePriceListVersionCommand`) onu taşır.
- **Satan değişmişse.** Yeni sürüm ve içe aktarmadan dönüştürme `DistributorAccountId`'yi kopyalamaz, yeniden bulur; taslağın her kaydı da yeniler.
  Gönderim ve onay satanı bir kez daha bulur; kayıtlı değerden farklıysa `price_list_seller_changed`, bulunamıyorsa `price_list_seller_invalid`. Listenin hangi durumda kaldığı §4.6.2'dedir. Taslak
  yeniden kaydedilince yeni satanı alır.
- `SellerAccountId` ve `DistributorAccountId` için sınıf eşlemesi zorunlu: `nullableStringGuid` (`DependencyInjection.cs:1465-1473`). Eşleme unutulursa süzgeç sessizce
  boş döner (AC-9).

### 4.1.1 Ortak çözümleyici: hesaptan satan ve ana distribütör

Dört paketin tek kaynağıdır; başka yerde yeniden yazılmaz (`Features/Commercial/Sellers/SellerResolver.cs`). Kullananlar: bu paket
(`DistributorAccountId`), MOD-0168-FU02 (siparişin distribütörü), MOD-0156-FU03 (kuralın distribütörü), MOD-0156-FU05 (kapsam).

**Satan (DL-1).** Hesaptan üst hesaba çıkılır; üst hesap bu kiracıda, silinmemiş ve türü `distributor` / `wholesaler` oldukça sürer. Etkin alt distribütör
bağı olan hesapta çıkış **durur** (aşağıda). Durulan hesap satandır; satanı kendisi olmayan hesap depodur. Ayrı "depo" türü yoktur (`PreOrderPorts.cs:104-116`).

| Durum | Satan |
|---|---|
| üst hesap yok, silinmiş ya da başka türde (ör. kurumsal grup) | hesabın kendisi |
| üst hesap distribütör | üst hesap; bir distribütörün çok deposu olabilir |
| üç basamak (A → B → C, hepsi bu türlerde) | A için de B için de C; B depodur |
| hesabın etkin `sub-distributor-of` bağı var, üst hesabı ana distribütör | hesabın kendisi; ona bağlı depolar için de o |
| hesabın kendisi yok ya da silinmiş; 10 basamak aşılıyor (döngü de, A → B → A, böyle biter; ayrı ziyaret denetimi yazılmaz) | bulunamaz: çağıran kendi "geçersiz hesap" kodunu 400 ile döner (listenin gönderim ve onayında 409, §4.6.2), günlüğe yazılır |

Döngüyü bağlama ucu önler, ama okuyup sonra yazdığı ve 50 basamak baktığı için (`AccountRepository.cs:290-306`) eşzamanlı istek ya da betik onu bırakabilir.
Hesap ya da ilişki okunamazsa 503; "üst hesap yok" ya da "bağ yok" sayılmaz. Bir depo kaydı tek distribütöre bağlıdır; ortak binada her distribütör için ayrı depo kaydı açılır
(S-W; sahip onayladı, karar kaydı Dokuzuncu tur).

**Alt ve ana distribütör (S-X, sahip onayladı, karar kaydı Dokuzuncu tur).** Alt distribütör kendi adına satar; kendi fiyat listesi ya da iskonto kuralı varsa o,
yoksa ana distribütörünki uygulanır. Bağın aşağıdaki kayıt biçimi CT'nin teknik önerisidir.

- **Bağ:** alt distribütörden ana distribütöre hesap ilişkisi, tür `sub-distributor-of`. `AccountRelationship` yönü, durumu ve geçerlilik tarihini
  zaten taşır (`AccountRelationship.cs:13-26`); ön sipariş `served-by`'ı aynı kalıpla okur (`PreOrderPickerQueryHandlers.cs:130-145`).
- **Depo ile karışmaz (DL-1):** etkin (durumu etkin, bugün geçerlilik tarihleri içinde) bu bağı olan hesapta yukarı çıkış durur; üst hesabına ana
  distribütör yazılmış olsa da kendisi satandır. Bağın hedefi silinmiş ya da birden çok olsa da durur.
- **Ana distribütör (DL-2):** tek basamak okunur (ananın anası değil). Aynı anda birden çok etkin ana varsa hiçbiri kullanılmaz ve günlüğe yazılır. Hedef
  silinmişse, türü uymuyorsa ya da bağın süresi dolmuşsa ana yoktur. Süresi dolan bağ çıkışı da durdurmaz: üst hesap duruyorsa hesap yeniden depo sayılır;
  bu yüzden bağ bitirilirken üst hesap da boşaltılır.
- **Sıra:** bağlar ilk satıcılı listeden **önce** girilir (Handoff). Bağ sonradan girilirse hem o hesabın hem **ona bağlı depoların** eski listeleri ananın
  distribütör kaydını taşır ve siparişte kullanılmaz; ekranda `seller-changed` görünür (§4.3).
- **Yeniden hesaplama betiği (DL-1).** Kuru çalışma: etkin bağı olan her hesap ve satanı o olan depolar için, kaydı bugünkü satana uymayan `own-team`
  listeleri (yayımlı, taslak ve onaydaki) kimliği, hesabı, durumu, başlangıç ve yayım tarihiyle yazar. Yazma: yalnız işletmenin **tek tek adını verdiği listelerde**,
  yalnız yayımlı ve taslakta ve yalnız kayıtlı değer, bağın gösterdiği ana distribütör ya da onun üst hesap zincirindeki bir distribütörse;
  değeri bugünkü satan yapar, liste sürümünü artırır. Başka distribütörden devredilmiş deponun listesi bu koşulu tutmaz. Aynı hesapta ananın döneminden
  kalan liste ile alt distribütör adına girilen liste birlikte olabilir (devredilmiş depo ya da eskiden depo olan alt distribütör); veri ikisini ayırmaz,
  işletme tarihlerine bakıp yalnız ikincisini adlandırır. Adı verilmeyene dokunulmaz (S-V). Aynı satıcı ve günde yeni satanın listesi varsa (tekil indeks) o liste
  atlanır ve yazılır. Onaydaki liste iade edilip yeniden kaydedilir. Çıktı işletmede kalır, depoya konmaz.
- **Neden bu yol:** yeni hesap türü CRM'de ve Web'de depo listelerini değiştirirdi (`PreOrderPorts.cs:107`, `PreOrdersController.cs:60`), hangi anaya
  bağlı olduğunu da söylemezdi; üst hesap alanı tek başına depo ile alt distribütörü ayıramaz ve tarih taşımaz.
- **Veri işi:** `sub-distributor-of` değeri `account-relationship-type` kümesinde yayımlanır (yönlü). Bu, DL-1 canlıya çıkmadan yapılır. Yayımlanana dek böyle
  ilişki girilemez (`AccountRelationshipCommandHandlers.cs:91-95`) ve hiçbir hesap alt distribütör sayılmaz. Kümenin canlı değerleri
  ölçülmedi.

### 4.2 Ülke ve para birimi

| | Şirketimizin listesi | Distribütör / depo listesi |
|---|---|---|
| Ülke | şirketten (bugünkü) | Account `CountryRef`, `CountryCodes.Normalize` ile; elle girilmez |
| Para birimi | listede seçilir, BRD'de doğrulanır | aynı; hazır değer sırasıyla: satıcının son geçerli listesi, satan distribütörünki, satıcının ülkesi, yoksa boş (MOD-0156-FU05 §4.3.1 ile aynı) |
| KDV | kalemde | kalemde |

Hesabın ülkesi boş ya da tanınmıyorsa liste oluşturulamaz: 400 `price_list_seller_country_missing`.

- Hazır değerde yalnız `DistributorAccountId`'si bugünkü satana eşit listeler sayılır; ana distribütörün listesi sayılmaz. Kümede etkin olmayan aday
  atlanır, sıradakine geçilir. Değeri sunucu hesaplar ve mevcut `GET /api/commercial/pricing-contract` (`PricingControllers.cs:295`) isteğe bağlı `legalEntityId` ve
  `sellerAccountId` ile döner. Bizim girişte farklı birim için ayrı onay sorulmaz: ikinci kişi onaylar.
- **Yeni sürümde ülke** satıcılı listede hesaptan yeniden okunur (bugün eski listeden kopyalanır, `PriceListCommandHandlers.cs:273`). Sürüm numarası ülke
  süzgeciyle değil `FamilyId` ile hesaplanır (`:269`, `PriceListImportHandlers.cs:285`); hesabın ülkesi değişse de numara yinelenmez.
- **Sıfır fiyat.** Satıcılı listede yazılan her fiyat sıfırdan büyüktür; ortak denetim yalnız eksiyi reddeder (`PriceListValidators.cs:63-68`). Sahip bu
  kuralı distribütörün girişi için verdi; bizim girişe uygulanması CT kararıdır. Şirketimizin listesinde bugünkü kural sürer.

### 4.3 Hangi liste yürürlükte

- Anahtar bugün (şirket, ülke); yeni anahtar **(şirket, ülke, liste sahibi)** — şirketimizin listeleri için. Distribütör listesinde
  ülke anahtara girmez: (şirket, liste sahibi, `DistributorAccountId`). Satıcılı okuma **ülkeyle süzmez**: sipariş değerlendirmeye şirketimizin
  ülkesini verir (`PreOrderContext.cs:215-217`), distribütörün ülkesi başka olabilir.
- **Şirketimizin listesi:** `InForceOn` aynen (`PricingCommon.cs:104-109`): günün en son başlayan listesi; süresi bittiyse yürürlükte
  liste yoktur, eskisine düşülmez.
- **Distribütör / depo listesi (K-DF-3):** ayrı kural `LastValidOn`: başlangıcı gelmiş yayımlı listelerin en geç başlayanı. Bitiş
  tarihi listeyi düşürmez, yalnız `Expired = ValidTo < gün` işaretini koyar. Yeni liste kendi başlangıç günü gelince öncekinin yerini
  alır; o güne kadar eskisi kullanılır. Süre için üst sınır yoktur; bitiş tarihi ekranda ve siparişte görünür.
- **Seçim sırası (dört pakette tek kural).** Çağıran sıralı adayları verir: depo, satan ve varsa, yedek işaretiyle ana distribütör.
  1. Depo ve satan arasında süresi dolmamış listesi olan ilk hesap. Böylece güncel distribütör listesi varken eski depo listesi kullanılmaz (Y-3).
  2. İkisinde de yoksa süresi dolmuş son listesi olan ilk hesap.
  3. Ana distribütör **yalnız** deponun da satanın da hiç başlamış listesi yoksa: onun son geçerli listesi, süresi dolmuş olsa da. Sahip sözü «Kendi
     fiyat listesi … varsa o, yoksa ana distribütörünki» ve «geçerli olan son fiyatlar»dır (S-X, K-DF-3): alt distribütörün süresi dolmuş kendi
     listesi ananın güncel listesinden önce gelir.
- **Depo devri (S-V, sahip onayladı, karar kaydı Onuncu tur).** Her aday, hesabın bugünkü satanını da taşır; `DistributorAccountId`'si ona eşit olmayan
  liste kullanılmaz. Bu süzgeç seçimden **önce** uygulanır: `LastValidOn` yalnız kalan listelere bakar, "hiç başlamış listesi yok" da onlara göre
  söylenir. Sonra uygulansaydı eski distribütörün daha geç başlayan listesi yenisininkini gizlerdi.
- **Eşitlik.** Aynı gün başlayan iki yayımlı liste kalırsa (indeks kurulamadıysa) en son yayımlanan (`PublishedAt`), o da eşitse `Id`'si büyük olan
  seçilir; sonuç okuma sırasına bağlı değildir.
- **Bütün satırlar seçilen tek listeden fiyatlanır.** Ürün bazında iki listeden karışık fiyat alınmaz: siparişte tek liste kaydı
  saklanır. Listede olmayan ürün bugünkü gibi sert bulgu alır (`price.sku-not-in-list`).
- `Expired` bir bulgu değildir. Yumuşak bulgu siparişi yönetici onayına yollardı (`PreOrderCommandHandlers.cs:489-492`); karar engel
  değil bilgi istiyor. Bilgi `PriceListRef` ile döner; ekran ve sipariş kaydı MOD-0168-FU02'dedir.
- Hiçbir hesabın başlamış yayımlı listesi yoksa sonuç adet kipidir.
- **Evre ve etkin bitiş (DL-1).** Bugün ikisi "aynı anahtarın" yayımlı listelerine bakar (`PricingCommon.cs:80-98`, `:112-123`,
  `PriceListModels.cs:54-57`). Satıcılı listede bu küme aynı `DistributorAccountId`'yi taşıyan listelerdir; eski distribütörün listesi yenisininkini "geçmiş"
  yapmaz, bitişini de kısaltmaz.
  - `expired-in-use`: kümenin başlamış son listesi, süresi dolmuş. Siparişin onu kullandığını söylemez; kullanım birden çok hesaba bakılarak seçilir.
    Bugünkü `past` yazılsaydı hâlâ kullanılabilen liste "geçmiş" görünürdü (`:92-95`).
  - `seller-changed`: kaydı bugünkü satana uymayan yayımlı liste. `planned`, `in-force` ve `expired-in-use` yerine geçer; `past` olan `past` kalır. Ekran:
    "Kullanılmıyor: satan değişti". Liste okuması sayfadaki ayrı satıcıların, evreyle süzülen okuma ise sayfalamadan
    **önce** süzgeçteki bütün ayrı satıcıların satanını toplu bulur (`PriceListQueryHandlers.cs:56-66`); satan bulunamıyorsa (hesap silinmiş, döngü) tarih evresi kalır.
- `SellerCandidates` verilmezse (`null`) davranış bugünküdür: yalnız şirketimizin listesi. Boş dizi "distribütör listesi yok"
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
| mevcut listeler, taslaklar, onaydakiler | sahip `null` = şirketimizin listesi; `EntryOrigin` `null` = `own-team`; `ContributorIds` yok = bugünkü görev ayrılığı | yok |
| mevcut içe aktarmalar | `null` | yok |
| mevcut siparişler | saklı fiyat aynen | yok |
| kurallar | etkilenmez | yok |

**Geri dönüş.** CRM sınıf eşlemeleri katıdır: eski sürüm tanımadığı alanı taşıyan belgeyi okuyamaz, hata verir (`DependencyInjection.cs:768-772`;
`PriceList` eşlemesinde `SetIgnoreExtraElements` yok, `:1465-1473`). Bu yüzden boş alan hiç yazılmaz (`SetIgnoreIfNull`, `PreOrder.Idempotency` kalıbı,
`:1524`). Eski sürüme ayrı izinle ve bu sırayla dönülür (dört pakette aynı): **yazım durdurulur, yedek alınır, silme betiği çalışır, kalan yeni alan
sayısının 0 olduğu ölçülür, sonra eski sürüm açılır.** Betik **geri alınan dilimleri** parametre alır ve yalnız onların alanlarını siler (`$unset`); bir dilimi
bekleyen dilimler de onunla geri alınır. DL-1 ile yazılır, gerçek Mongo'da denenir:

- **DL-1 de geri alınıyorsa:** satıcılı listeler (her durumda), kalemleri ve içe aktarmaları ayrı koleksiyona alınır (kalırlarsa ve ülke aynıysa şirketimizin
  listesi sanılırlar); kalanlardan DL-1'in alanları silinir (her yeni liste `ContributorIds`, her gönderilen liste `SubmittedItems` taşır).
- **Yalnız sonraki dilimler geri alınıyorsa:** satıcılı listeler yerinde ve yürürlükte kalır. DL-3 için `DistributorSkuCode` ve `SkuFromRecord` silinir, satıcılı içe
  aktarmalar ayrı koleksiyona alınır (sahibi silinen içe aktarma şirketimizin listesine dönüşürdü). DL-2 kayda alan yazmaz.
- Bu paket yeni liste durumu eklemez; MOD-0156-FU05'in alanları ve durumları o paketin §4.10'undadır.

### 4.6 İndeks

| İndeks | Alanlar | Amaç |
|---|---|---|
| `ix_commercial_price_lists_tenant_le_seller_status_from` (yeni) | TenantId, LegalEntityId, SellerAccountId, Status, ValidFrom | distribütör listesinin okunması |
| `ux_commercial_price_lists_tenant_le_seller_distributor_from_published` (yeni, kısmi tekil; koşul: `SellerAccountId` metin, `Status = published`, silinmemiş) | TenantId, LegalEntityId, SellerAccountId, DistributorAccountId, ValidFrom | bir distribütörün aynı satıcı ve güne iki yayımlı listesi olmaz |
| `ix_commercial_price_lists_tenant_le_country_status_from` (mevcut, `DependencyInjection.cs:2402-2405`) | aynen | şirketimizin listesi |

Onaydaki çakışma denetimi önce okur, sonra yazar (`PricingApproval.cs:99-101`); aynı anda gelen iki onayı yalnız indeks durdurur. `DistributorAccountId`
okuma denetiminde de indekste de anahtardadır: devredilen depoda yeni distribütör, eskisinin listesinin gününe takılmaz ve o listenin varlığını öğrenmez.

- **İndekse takılan onay (DL-1).** Depo yazımı tekrar hatasını yakalamaz (`PricingRepositories.cs:19-33`); olaydan gelen onayda gelen kutusu kaydı
  uygulamadan önce yazıldığı için (`ClaimWorkflowOutcomeConsumer.cs:97-115`) fırlayan hata yeniden denenmez ve liste onayda kalırdı. Bu yüzden hata
  onayı uygulayan yerde yakalanır ve §4.6.2'nin üçüncü satırı uygulanır: liste `price_list_overlap` nedeniyle taslağa döner, olay işlenmiş sayılır.
- **İndeksin varlığı.** Kurulum hatası sessizce yutulur (`DependencyInjection.cs:2519-2522`). DL-1 kurulumdan önce aynı anahtara düşen çiftleri sayar,
  dağıtımdan **sonra** iki indeksin varlığını ölçer; yoksa satıcılı liste girilmeye başlanmaz.
- İndeks MOD-0156-FU05'in `seller` listelerini de kapsar; o paket ayrı indeks açmaz. Şirketimizin kendi listesinde bugünkü denetim sürer.

### 4.6.1 Distribütörün kendi ürün kodu (K-DF-8) — DL-3

Sahip: «ama onları tutalım onların kodunu da tutabiliriz». Aşağıdaki kural CT yorumudur (karar kaydı, sekizinci tur).

- Tek ortak kayıt: distribütörün hesabına aittir (ileride distribütörün satış dosyası da kullanabilir). `DistributorSkuCode` = kiracı, `DistributorAccountId`, distribütör kodu (kırpılmış, büyük harf) → `SkuId`, bizim kodumuz, `SourcePriceListIds`. Tekil anahtar
  (kiracı, distribütör, kod; silinmemiş): iki distribütör aynı kodu farklı ürüne kullanabilir. Depo listesinde anahtar deponun satanıdır. MOD-0156-FU05 DL-3
  aynı kaydı kullanır.
- Dosyaya isteğe bağlı "distribütör kodu" sütunu eklenir. İkisi de doluysa ürünü **bizim kodumuz** belirler ve kod taslağın kaleminde taşınır; yalnız
  distribütör kodu varsa **yaşayan** kayıttan bulunur ve satır `SkuFromRecord` taşır; bulunamazsa satır "eşleşmedi" olur. Yeni sürüm kodu kopyalamaz (eşleşme zaten kayıttadır).
- **Yaşayan eşleşme.** Kayıt, onu taşıyarak yayımlanan **bütün** listelerin kimliğini tutar (`SourcePriceListIds`). En az biri hâlâ `published` ve aynı
  distribütörünse eşleşme yaşar; yoksa **yok sayılır** ve üzerine yazılabilir. Böylece yarım kalan, geri çevrilen ya da sonradan geri alınan (`withdrawn`,
  MOD-0156-FU05) yayım kalıcı iz bırakmaz; işlem (transaction) ve temizlik gerekmez. Tek kaynak tutulmadı: aynı eşleşmeyi doğrulayan ikinci listenin
  yayımı yarım kalsa ilk listenin geçerli eşleşmesi ölürdü. Yeniden hesaplama betiği listenin distribütörünü düzeltince (§4.1.1) ananın kaydı yaşamaz olur;
  alt distribütör kodlarını bir kez yeniden, bizim kodumuzla birlikte verir.
- **Kayıt yayımda yazılır**, taslakta değil. Sıra: (1) bütün denetimler (§4.6.2) ve bütün kodlar; (2) kodların yazımı (kaydın sürümü koşullu): kayıt yoksa
  eklenir, aynı ürüneyse listenin kimliği eklenir, yaşamayan kayıt başka ürüneyse ürünü ve kaynağı değişir. `SkuFromRecord` satırı kayıt eklemez ve yaşamayan
  kaydı değiştirmez, yalnız yaşayan kayda listenin kimliğini ekler: arada kaldırılan eşleşme geri yazılmaz. Tekil anahtar ya da sürüm tutmazsa kayıt yeniden
  okunur ve adım yinelenir. Bu listenin kimliği, artık taşımadığı kodların kaydından çıkarılır; (3) kodların hepsi hâlâ bu listenin kimliğini
  ve ürününü taşıyor mu diye son okuma; (4) listenin `published` olması. Yineleme aynı sonucu verir. Yaşayan kayıt başka ürüne gidiyorsa,
  `SkuFromRecord` satırının yaşayan kaydı yoksa ya da son okuma tutmazsa `price_list_distributor_code_conflict`, liste yayımlanmaz. Aynı kodu aynı anda ayrı ürünlere yazan iki yayımdan biri
  geçer. Son okuma ile yayım arasındaki an kalan risktir: iki liste de doğru ürünle yayımlanır, kod sonuncuya bağlı kalır.
- `SkuFromRecord` taşıyan satırda eşleşme yayımda artık yaşamıyorsa aynı kod döner: kaldırılan yanlış eşleşme bekleyen taslaktan geri gelmez.
- **Ekranda düzenleme.** Kalemdeki `DistributorSkuCode` ve `SkuFromRecord`'u sunucu korur, gövdedeki değer yok sayılır. Kalem düzenlemesi ürünü değiştirmez
  (`PriceListItemWriter.cs:98-154`); yeni eklenen kalemde ikisi boştur. Distribütörün taslağında aynı kural: MOD-0156-FU05 §4.9.
- Tek yazıcı ve tek okuyucu sınıf iki paketin de yayımında kullanılır (distribütörün yayımı ve onayı: MOD-0156-FU05 §4.2, §4.7).
- **Yanlış ama yaşayan eşleşmeyi kaldırma.** `POST /api/commercial/price-lists/distributor-sku-codes/remove`; gövde: distribütör hesabı, distribütör
  kodu, gerekçe (zorunlu, en çok 500). Yetki: mevcut `commercial.price-lists.publish`; tek kişi; ekran yok. Kaydı soft delete eder, kaldıranı ve gerekçeyi
  kayıtta tutar; yanıt eşleşmeyi taşıyan yayımlı listelerin kimliklerini döner. Fiyatı değiştirmez: yanlış ürüne fiyat yazmış liste ayrıca geri
  alınır (MOD-0156-FU05 §4.5). Kod sonraki dosyada yeniden, bizim kodumuzla birlikte verilir.
- Aynı distribütör kodu dosyada ya da yaşayan kayıtta başka bir ürüne gidiyorsa satır **reddedilir** (`code-conflict`) ve kayıt değişmez. Yalnız bizim kodumuzu
  taşıyan satır her zaman girilebilir.

### 4.6.2 Onayda geri çevrilen liste — tek kural

Kodlar: `price_list_overlap`, `price_list_seller_changed`, `price_list_seller_invalid`, `price_list_items_changed`, `price_list_distributor_code_conflict` (sonuncusu
DL-3). Bugünkü yapı korunur (`PriceListCommandHandlers.cs:478-493`, `PricingApproval.cs:217-223`); yeni olan, yeni kodların aynı yolu izlemesi ve son satırdaki
yanıttır. Yeni denetimler bugünkülerden (görev ayrılığı, çakışma, boş liste) sonra çalışır.

| Nerede | Yanıt | Liste | İş akışı turu |
|---|---|---|---|
| gönderim (`price_list_items_changed` burada yoktur) | 409 ve kod | taslak kalır | açılmaz |
| karar ucu, iş akışına gitmeden **önce** (`:478`'in yeri) | 409 ve kod | onayda kalır | açık kalır; onaycı gerekçeyle iade eder, liste taslağa döner |
| onayın uygulanması: ön denetimden sonra değişmişse ya da onay iş akışından (Work Center, olay, okurken uzlaştırma) gelmişse | karar ucunda aynı 409 ve kod; olayda işlenmiş sayılır | taslağa döner, neden kodu turda | zaten kapalı |

Son satır kod listesine bağlı değildir. Karar ucu kaydı yeniden okur (`:493`): onay kararından sonra liste yayımlanmayıp taslağa dönmüşse, turun neden kodu ne
olursa olsun (ör. bugünkü `price_list_empty`) 200 yerine o kodla 409 döner; onayı olay ucu daha önce uygulamış olsa da böyledir.
Aynı kod iki durumda da geldiği için metni ikisini de anlatır: "… Liste hâlâ onaydaysa taslağa iade edin."

### 4.7 Distribütöre bilgi e-postası (K-DF-6)

Sahip: «evet hatta distributöre de mail onay falan gitsin». Bu paket e-postayı, MOD-0156-FU05 onayı getirir. Hesabı olmayan
distribütörde listenin hemen yayımlanması da sahip kararıdır (S-L, «tamam»); aşağıdaki öteki ayrıntılar CT yorumudur.

- **Ne zaman:** satıcılı `own-team` liste ikinci kişimizin onayıyla `published` olunca, bir kez. Form, sürüm ve Excel aynı. Şirketimizin
  listesinde ve taslakta gitmez.
- **Kime:** her durumda **distribütöre**: listenin `DistributorAccountId`'sindeki hesap kartının e-postası (`Account.ResponsiblePersonEmail`,
  `Account.cs:36`), depo listesinde de deponun değil; o hesabın ülkesinin dilinde
  (`ExternalRecipientLanguages.ForCountry`, `ExternalRecipientLanguage.cs:30`). Yanıt adresi listeyi giren kişidir. Adres boşsa e-posta
  gitmez, günlüğe yazılır.
- **İçerik:** şirketimizin adı, başlangıç tarihi, ürün sayısı ve "yanlışlık varsa yanıtlayın". Fiyat, ek ve bağlantı yok: hesabı olmayanın
  açabileceği bir ekran yok.
- **Yol:** `IPlatformNotificationClient` (`PlatformNotificationClient.cs:21-116`), iç anahtarla. Onay kaydı yazıldıktan **sonra** gönderilir;
  hata yayımı bozmaz (`PreOrderNotifications.cs:159-169` deseni). Yineleme anahtarı olay adı ve listenin
  kimliğidir (`PreOrderNotifications.cs:34-36` deseni): Platform anahtara olay kodunu katmaz (`InternalEventDispatchService.cs:248-249`), aynı liste
  için başka olayın e-postası yoksa gitmezdi.

## 5. Repo Scope

| Yol | Dilim |
|---|---|
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Commercial/PriceList.cs`, `Repositories/Commercial/IPricingRepositories.cs` | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Persistence/Repositories/Commercial/PricingRepositories.cs`, `DependencyInjection.cs` (eşleme, indeks) | DL-1, DL-3 |
| `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Commercial/Pricing/PricingCommon.cs` (evre, `LastValidOn`), `PricingHistory/PricingHistoryFeature.cs` (evre sözlüğü) | DL-1, DL-2 |
| `Features/Commercial/Pricing/PriceLists/`, `PricingApproval.cs`, `PricingReasonCodes.cs`; yeni `Features/Commercial/Sellers/SellerResolver.cs` ve servis kaydı | DL-1, DL-2 |
| `Evaluation/PriceResolver.cs`, `PriceListImports/Handlers/PriceListImportHandlers.cs` (yalnız zorunlu parametre için çağrı uyarlaması) | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/Commercial/PricingControllers.cs` (`:36` liste süzgeci, `:295` sözleşme ucu; `:143-158` yükleme gövdesi) | DL-1; DL-3 (eşleşme kaldırma ucu dahil) |
| `frontend/Diten.Web/Resources/Views/Commercial/CommercialRules*.resx` (8 dosya): yeni hata kodlarının ve çakışmanın metni | DL-1, DL-3 |
| `Features/Commercial/Pricing/Evaluation/`, `Contracts/` | DL-2 |
| `PriceListImport.cs`, `PriceListItem.cs`, `PricingApproval.cs` (kodların yayımda yazılması), yeni `DistributorSkuCode.cs` ve deposu (kendi klasöründe, `Features/Commercial/DistributorSkuCodes/`), `Features/Commercial/Pricing/PriceListImports/`, `PricingPorts.cs`, `PriceListFileParser.cs` (distribütör kodu sütunu); `tests/architecture/audit-ledger/Diten.CrmService.md` ve CRM denetim listesi testi (yeni komut) | DL-3 |
| `frontend/Diten.Web/Views/Commercial/PriceLists/`, ilgili JS, `CommercialPricingController.cs`, resx | DL-4 |
| `Features/Commercial/Pricing/` (e-posta sınıfı) ve servis kaydı; Platform: `CrmManifestProvider.cs`, `NotificationTemplateSeed.cs` ve yanına fiyat listesi şablonu; yardım metni resx; `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Notifications/` (`CrmVisitReportEventCodeContractTests.cs:30` bildirimdeki öteki olayları tam listeyle sabitler) | DL-5 |
| `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/Commercial/Pricing/` | hepsi |
| `scripts/golive/` (geri dönüş betiği; `DistributorAccountId` yeniden hesaplama betiği) | DL-1; geri dönüş alanları DL-3 |
| `frontend/Diten.Web.Tests/` | DL-1 ve DL-3 (hata metni sözleşmesi), DL-4 |

**Hata kodu ekleyen dilim metnini de yazar:** `PreOrdersWebTests.cs:373-420` `PricingErrors` sabitlerini `CommercialRules` anahtarlarıyla birebir
karşılaştırır; metin sonraki dilime kalırsa test kırılır. Çakışma metni bugün "Bu şirket ve ülkenin…" der (`CommercialRules.tr.resx:239`); DL-1 onu
liste sahibini de kapsayacak biçimde düzeltir.

**Anahtarı okuyan yerler (ölçüldü; hepsi aynı dilimde değişir):** `PriceResolver.cs:45`, `PriceListImportHandlers.cs:160`,
`PriceListCommandHandlers.cs:50`, `PriceListQueryHandlers.cs:89` ve `:223`, `PricingApproval.cs:100`; sürüm numarası için
`PriceListCommandHandlers.cs:269` ve `PriceListImportHandlers.cs:285` (§4.2). Satıcılı okumada `CountryCode` süzgeci kullanılmaz (bugün `PricingRepositories.cs:76-81`). Liste sahibi depoya
**zorunlu parametre** olarak eklenir; böylece unutulan bir çağrı derlenmez. `InForceOn` iki yerde okunur
(`PriceResolver.cs:47`, `PriceListImportHandlers.cs:161`); distribütör listesinde ikisi de `LastValidOn` kullanır. İçe aktarma yalnız bugünkü satanın
listelerine bakar, `:162`'deki "son yayımlı" yedeği dahil: karşılaştırılan liste yeni listenin ailesini ve numarasını da belirler (`:282-287`).
Devredilmiş depoda karşılaştırılacak liste yoksa yeni aile açılır. Karşılaştırılan liste yüklemede saklanır, dönüştürme onu olduğu gibi okur (`:274`); depo arada
devredilmiş olabilir. Dönüştürmede o listenin `DistributorAccountId`'si bugünkü satana eşit değilse karşılaştırma yok sayılır ve yeni aile açılır.

## 6. Protected Paths

`Features/Commercial/PreOrders/**` (MOD-0168), `Features/Account/**` (yalnız okuma), `gateway/**`, `services/Diten.Platform/**`
(tek istisna: DL-5'in §5'teki dosyaları ve testleri, XMC-001 izniyle),
`services/Diten.MdmService/**`, `_Layout.cshtml`, `.antigravity/**`, kural dosyaları (MOD-0156-FU03).

## 7. Dependencies

| Bağımlılık | Durum |
|---|---|
| MOD-0168-FU01 | gerekmez; zaten main'de (PR 577, b0b6c0e02) |
| Ortak onay kodunun çift gönderim düzeltmesi (dal `fix/crm/approval-double-submit`; `SubmitAsync` ve iki `ApplyAsync`) | main'de değil; DL-1'den **önce** ana dalda olmalı (§4.1) |
| MOD-0156-FU05 | bu paket onu **beklemez**. Onun DL-2'si bu paketin DL-1 ve DL-2'sini, DL-3'ü DL-3'ü, DL-4'ü DL-4'ü, DL-7'si DL-1 ve DL-3'ü, DL-8'i DL-5'i bekler |
| Platform bildirim kataloğu | CRM'in olmayan olayı 403 alır (`InternalEventDispatchService.cs:227-236`): DL-5'te Platform CRM'den **önce** çıkar; XMC-001 izni gerekir |
| MOD-0156-FU03 | bu paket onu **beklemez**. Onun DL-1'i bu paketin DL-1'ini, DL-3'ü DL-2'sini bekler; aynı değerlendirme sözleşmesine alan ekler |
| MOD-0168-FU02 | bu paket onu **beklemez**. Onun DL-1'i bu paketin DL-1'ini, DL-2'si DL-2'sini bekler |
| Ürün eşleme (BL-584 W-04) | GTIN ile arama bugün hep boş döner (`MdmPricingDirectories.cs:104-112`); ürün bizim kodumuzla ya da kayıtlı distribütör koduyla bulunur (§4.6.1) |
| `account-type` kümesinde `distributor` / `wholesaler` yayımı | şablonda var; canlı değerler ölçülmedi |
| `sub-distributor-of` değerinin `account-relationship-type` kümesinde yayımı ve alt distribütör bağlarının girilmesi | veri işi; ilk satıcılı listeden **önce** (DL-1'in canlı koşulu, S-X). Alt distribütör yoksa yalnız değer yayımlanır |
| Denetim izi | var, `crm-merkezi-iletim`, yol b — engel yok |

## 8. Runtime Constraints

- CRM Service 5061; Web Gateway (5000) üzerinden.
- Kiracı: liste ve Account okumaları `TenantId` ile; başka kiracının hesabı "yok" sayılır.
- Fail-closed: para birimi kümesi okunamazsa 503; Account okunamazsa kayıt yapılmaz.
- İçe aktarma sınırları aynen: 5 MB, 10.000 satır, en çok 4 ondalık. **Ek sınır:** bir dosyada en çok 2.000 ayrı ürün kodu. Bugün fazlası sessizce
  aranmaz ve satırlar "eşleşmedi" görünür (`MdmPricingDirectories.cs:30`, `:75`, `:96-99`); artık dosya 400 `price_list_import_too_many_codes` alır.
  Her kod en çok iki sıralı çağrıdır (`:77-80`): 2.000 kodun süresi ölçülmedi.
- Dört göz onayı (`COM-PRICING-PUBLISH`) bizim ekibin girdiği her listede aynen; görev ayrılığı fiyat yazan herkesi kapsar (§4.1); soft delete aynen.

## 9. Layout & Shell Contract

`shell: tenant`. Değişen görünümler `Layout = "_LayoutTenantShell"` atamasını korur; yeni görünüm yok. UAS-001 aynen.

## 10. Backend File Convention

Pricing özelliğinin mevcut klasörleri ve handler dosyaları kullanılır (`Handlers/CommandHandlers`, `Handlers/QueryHandlers`); tek yeni
handler `RemoveDistributorSkuCodeHandler`'dır (`Features/Commercial/DistributorSkuCodes/`, DL-3). Handler ve doğrulayıcı adında `Command` / `Query` soneki yok. `Response<T>` aynen.

## 11. Frontend File Contract

| Ekran | Değişiklik |
|---|---|
| `PriceLists/_Form.cshtml`, `form.js` | "Liste kimin" seçimi: şirketimiz (varsayılan) ya da distribütör / depo; seçilince ülke hesaptan, para birimi hazır değerden gelir (değiştirilebilir); sahip oluşturmadan sonra kilitli. Kalem girişi bugünkü bölümle yapılır; form ilk 200 kalemi açar (`form.js:95`), daha uzun liste Excel ile yenilenir |
| `PriceLists/Import.cshtml`, `import.js` | aynı seçim ve distribütör kodu sütunu; `code-conflict` satırı nedeniyle görünür (DL-3 ile) |
| `PriceLists/_DataTable.cshtml`, `_Filter.cshtml`, `index.js`, dışa aktarma kolonu | "Liste sahibi" kolonu ve süzgeci ("Hepsi", "Şirketimiz", bir hesap); `expired-in-use` ("Süresi doldu, son liste") ve `seller-changed` ("Kullanılmıyor: satan değişti") rozetleri ve evre süzgecinde değerleri (`pricing-core.js:15-22`, `CommercialPricingController.cs:62`); liste ekranı dokunma protokolü (BL-440) |
| `PriceLists/Details.cshtml` | liste sahibi, fiyatı veren taraf, süresi dolmuşsa bitiş tarihiyle bilgi satırı; `seller-changed` ise nedeni. Karar 409 alınca sayfa listeyi yeniden okur |

Hesap araması mevcut CRM hesap okumasından gelir. Metinler 7 dil + nötr = 8 resx (`Resources/Views/Commercial/Pricing`).

## 12. Validation Rules

| Alan | Kural | Yanıt |
|---|---|---|
| `sellerAccountId` | yok / `null` = şirketimizin listesi | — |
| aynı | bu kiracıda yok, silinmiş, türü distribütör / toptancı değil ya da satanı bulunamıyor (döngü, §4.1.1) | 400 `price_list_seller_invalid` |
| aynı | hesabın ülkesi yok ya da tanınmıyor | 400 `price_list_seller_country_missing` |
| aynı (düzenleme) | yok ya da kayıtlı değere eşit | farklıysa 400 |
| `entryOrigin`, `distributorAccountId`, `contributorIds`; kalemde `distributorSkuCode`, `skuFromRecord` | gövdede gelse de yok sayılır | — |
| satıcılı listede yazılan fiyat | sıfırdan büyük | 400 `price_list_item_invalid`; dosyada satır `invalid-price` |
| dosyadaki ayrı ürün kodu | en çok 2.000 | 400 `price_list_import_too_many_codes`; kayıt oluşmaz |
| dosyadaki distribütör kodu | tek ürüne gider (§4.6.1) | satır `code-conflict`, listeye girmez |
| liste süzgeci `seller` | yok = hepsi · `own` = şirketimizin listeleri · hesap kimliği | bozuk değer 400 |
| `currency` | BRD `currency-minor-units` | 400 / 503 (mevcut) |
| `validFrom` | aynı anahtarda aynı gün yayımlı liste yok | 409 `price_list_overlap` |
| gönderim ve onay | satan bulunur ve listenin `DistributorAccountId`'sine eşit (§4.1) | 409 `price_list_seller_invalid` / `price_list_seller_changed`; listenin durumu §4.6.2 |
| onay | kalemler gönderildiği gibi (§4.1) | 409 `price_list_items_changed`; §4.6.2 |
| gönderim ve onay | listedeki distribütör kodları başka ürüne bağlı değil; `SkuFromRecord` satırın eşleşmesi yaşıyor (§4.6.1) | 409 `price_list_distributor_code_conflict`; §4.6.2 |
| eşleşme kaldırma | gerekçe dolu, en çok 500; silinmemiş kayıt var | 400; 404 |

## 13. Failure Path to Verify

| Yol | Beklenen |
|---|---|
| distribütör listesi yayımlı, şirketimizin listesi yok | bugünkü değerlendirme "liste yok" der; distribütör listesini kullanmaz |
| depo ve distribütör listesi ikisi de yürürlükte | depo listesi |
| depo listesinin süresi bitti, distribütörünki yürürlükte | distribütör listesi |
| ikisinin de süresi bitti | depo listesi, `Expired = true` |
| alt distribütörün kendi listesinin süresi bitti, ananınki güncel | alt distribütörün kendi listesi, `Expired = true` |
| yalnız ileri tarihli liste var | adet kipi |
| şirketimizin listesinin süresi bitti | bugünkü gibi "liste yok" |
| ikisi de yok | adet kipi; şirketimizin listesine düşülmez |
| iki distribütör aynı gün liste başlatır | ikisi de yayımlanır, çakışma değildir |
| başka kiracının hesabı | 400, varlığı belli edilmez |
| hesabı sonradan silinen distribütörün listesi | yayımlı liste durur; yeni sürüm açılamaz (400) |
| fiyat yazmış herhangi biri onaylıyor: dosyayı yükleyip dönüştürmeyen, arada kalem düzelten, sonra bırakan | 403 `price_list_sod`; onay iş akışından gelse de liste yayımlanmaz |
| kalemler yazıldı, liste yazımı 409 aldı | kişi `ContributorIds`'tedir ve onaylayamaz |
| iki kişi aynı satıcı ve güne iki listeyi aynı anda onaylıyor | biri yayımlanır; öteki taslağa döner, tur kapalıdır; karar ucu 409 döner, olayda da liste asılı kalmaz |
| liste taslaktayken deponun distribütörü değişti | gönderim 409; yeniden kaydedilince geçer |
| liste onaydayken değişti, onaycı karar veriyor | 409; liste onayda, tur açık; iade edilince taslak |
| liste onaydayken değişti, onay Work Center'dan geldi | liste taslakta, tur kapalı, neden `price_list_seller_changed` |
| liste taslak ya da onaydayken satıcının hesabı silindi | aynı yollar, `price_list_seller_invalid` |
| iki kişi aynı taslağı aynı anda gönderdi | tek tur; ikinci gönderim 409 alır |
| kişi kalemleri yazarken başkası listeyi gönderdi | onayda `price_list_items_changed`; değişen fiyat yayımlanmaz |
| alt distribütör bağı, onun ya da deposunun listesi yayımlandıktan sonra girildi | liste `seller-changed` görünür ve kullanılmaz; betikte o liste seçilince kullanılır |
| üst hesaplar döngü yapıyor | 400, istek biter |
| ilişki okunamıyor | 503 |
| distribütörün ülkesi şirketimizinkinden farklı | listesi bulunur ve kullanılır |
| satıcılı listede sıfır fiyat | 400; dosyada satır reddedilir |
| 2.001 ayrı kodlu dosya | 400, içe aktarma kaydı oluşmaz |
| aynı distribütör kodu iki ürüne gidiyor | iki satır da reddedilir, kayıt değişmez |
| onaydan önce kod, yaşayan bir listeyle başka ürüne bağlandı | `price_list_distributor_code_conflict`; liste yayımlanmaz (§4.6.2) |
| kodları yazılan liste yayımlanamadı ya da sonra geri alındı | eşleşme yok sayılır; kod başka ürüne verilebilir |
| aynı eşleşmeyi iki liste taşıyor, biri geri alındı | eşleşme yaşar |
| yanlış eşleşme yaşayan listeden geliyor | gerekçeyle kaldırılır; eski taslak onu geri getiremez |
| depo başka distribütöre geçti, eskisinin depo listesi yayımlı | kullanılmaz; yeni satanın listesi (S-V). Eski liste `seller-changed`, yenisi kendi evresinde görünür |
| alt distribütörün ve deposunun hiç başlamış listesi yok | ana distribütörün listesi (S-X) |
| bizim girdiğimiz yanlış liste yayımlandı | §19 "Yanlış yayımlanan liste" (S-Z) |
| distribütörün e-postası yok, Platform kapalı ya da olay tanımsız | liste yine yayımlanır; e-posta gitmez, günlüğe yazılır |
| dosyada eşleşmeyen ürün | içe aktarma raporunda satır olarak görünür (mevcut) |

## 14. Authorization Convention

Yeni anahtar yok; eşleşme kaldırma `commercial.price-lists.publish` ister. Aktör `tenant_user`; PKS-001. `commercial.price-lists.read` / `.create` / `.update` / `.import` / `.submit` / `.publish` /
`.export` distribütör listelerini de kapsar. Bir kullanıcıyı yalnız distribütör listeleriyle sınırlamak bu pakette yok (§20).

## 15. Gateway / API Routing Decision

Gateway değişikliği **gereksiz**: `/api/commercial/price-lists` ve `/api/commercial/price-list-imports` rotaları `{everything}` ile var
(`ocelot.json:3629-3891`). Tek yeni uç (eşleşme kaldırma) `price-lists/{everything}` altındadır.

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Hiç distribütör listesi yokken bütün değerlendirme sonuçları ve parmak izleri değişiklik öncesiyle aynıdır (S-1).
- [ ] AC-2 (zorunlu) — Aynı şirket ve ülke için yayımlı bir distribütör listesi, şirketimizin değerlendirmesini ve ekranındaki yürürlük rozetini değiştirmez (S-2).
- [ ] AC-3 (zorunlu) — Alanı hiç taşımayan eski liste belgesi gerçek Mongo'da şirketimizin listesi olarak bulunur (S-3).
- [ ] AC-4 (zorunlu) — Depo ve distribütör listesi birlikte yürürlükteyken bütün satırlar depo listesinden fiyatlanır (S-4).
- [ ] AC-5 (zorunlu) — Depo listesi yoksa ya da süresi bittiyse ve distribütörün süresi dolmamış listesi varsa distribütör listesi kullanılır (S-5).
- [ ] AC-6 (zorunlu) — İki hesabın da başlamış yayımlı listesi yoksa sonuç adet kipidir ve şirketimizin listesi kullanılmaz (S-6).
- [ ] AC-7 (zorunlu) — Aynı satıcı ve distribütör için aynı gün başlayan ikinci liste gönderimde ve onayda 409 alır, eşzamanlı iki onayda da tek yayımlı liste kalır (gerçek Mongo ile); farklı satıcılar ve aynı deponun eski ve yeni distribütörü çakışmaz (S-7).
- [ ] AC-8 (zorunlu) — Distribütör listesinin ülkesi hesaptan gelir; istekle gönderilen ülke yok sayılır; ülkesi olmayan hesapta 400 (S-8).
- [ ] AC-9 (zorunlu) — `SellerAccountId` Mongo'da metin olarak yazılır ve süzgeç onu bulur (S-9).
- [ ] AC-10 (zorunlu) — Tür denetimi: eczane ya da başka kiracının hesabı liste sahibi olamaz (S-10).
- [ ] AC-11 (zorunlu) — Düzenlemede liste sahibi değişmez; yeni sürüm aynı sahibi taşır (S-11).
- [ ] AC-12 (zorunlu) — İçe aktarma, aynı sahibin ve bugünkü satanın kullanılan listesiyle (süresi dolmuş olsa da) karşılaştırır; devredilmiş depoda eski distribütörün listesiyle karşılaştırmaz ve onun ailesine girmez; dönüştürülen taslak sahibi ve `own-team` değerini taşır; yükleme ile dönüştürme arasında devredilen depoda yeni aile açılır ve fark eski distribütörle hesaplanmaz (S-12).
- [ ] AC-13 (zorunlu) — Bizim ekibin girdiği distribütör listesi de dört göz onayından geçer; listeye elle fiyat giren, düzenleyen ya da kalem silen herkes, ilk ya da son kişi olmasa da onaylayamaz (403), iş akışından gelen onayı da uygulanmaz; kalemler yazılıp liste yazımı 409 aldığında da kişi kayıtlıdır, kişi yazımı tutmazsa kalemler değişmez; öteki modüllerin görev ayrılığı değişmez (S-13).
- [ ] AC-14 (zorunlu) — Aynı iskonto / MF kuralı distribütör listesinde de aynı yüzde ve adet sınırını uygular (S-14).
- [ ] AC-15 (zorunlu) — Başka kiracının distribütör listesi değerlendirmeye girmez; depo okuması ve değerlendirme ayrı ayrı ölçülür (gerçek Mongo ile) (S-15).
- [ ] AC-16 (zorunlu) — Liste ekranı sahibi kolon ve süzgeç ("Hepsi" / "Şirketimiz" / hesap) olarak, sahibinin süresi dolmuş son listesini ve satanı değişmiş listeyi kendi rozetiyle gösterir; form oluşturma sonrası sahibi kilitler ve para birimini hazır değerle açar; dışa aktarma dosyası kolonu içerir; karar 409 alınca sayfa listeyi yeniden okur (S-16).
- [ ] AC-17 (zorunlu) — Yeni metinler 8 resx dosyasında vardır ve `_LayoutTenantShell` ataması korunur (S-17).
- [ ] AC-18 (zorunlu) — 10.000 satırlık ve en çok 2.000 ayrı kodlu dosya içe aktarılır, süresi rapora yazılır; 10.001 satır ve 2.001 ayrı kod 400 alır, eksik liste oluşmaz (S-18).
- [ ] AC-19 (zorunlu) — Hiçbir hesabın süresi dolmamış listesi yokken ilk hesabın başlamış son yayımlı listesi kullanılır; sonuç fiyatlıdır ve `PriceListRef` liste sahibini, bitiş tarihini ve `Expired = true` değerini taşır (S-19).
- [ ] AC-20 (zorunlu) — Şirketimizin süresi dolmuş listesi kullanılmaz; sonuç bugünkü gibi adet kipidir (S-20).
- [ ] AC-21 (zorunlu) — Başlangıcı gelmemiş distribütör listesi kullanılmaz; başlangıç günü gelince önceki listenin yerini alır (S-21).
- [ ] AC-22 (zorunlu) — Süresi dolmuş listeyle değerlendirme, aynı listenin süresi dolmamış haliyle aynı bulguları ve aynı sonucu verir; ek bulgu yazılmaz (S-22).
- [ ] AC-23 (zorunlu) — `expired-in-use` evresi yalnız bir distribütör ya da deponun başlamış son listesinin süresi dolmuşsa çıkar; aynı sahibin daha eski listeleri ve şirketimizin süresi dolmuş listesi `past` kalır. Devredilmiş depoda eski distribütörün daha geç başlayan listesi `seller-changed` olur, yeni distribütörün listesinin evresini ve etkin bitişini değiştirmez. İki sayfalık kümede `in-force` ve `seller-changed` süzgecinin satırları ve toplamı doğrudur (S-23).
- [ ] AC-24 (zorunlu) — Distribütör listesi elle girilir: kalem ekleme, değiştirme ve silme şirketimizin listesiyle aynı ürün ve fiyat denetiminden geçer (S-24).
- [ ] AC-25 (zorunlu) — Bu paketin üç yolunda da (form, sürüm, içe aktarma) oluşan liste `own-team` değerini saklar; gövdeden gelen değer yazılmaz (S-25).
- [ ] AC-26 (zorunlu) — Satıcılı `own-team` liste ikinci kişinin onayıyla yayımlanınca, depo listesinde de, **distribütörün** e-postasına bir kez bilgi gider; şirketimizin listesinde, taslakta ve iadede gitmez; içinde fiyat ve bağlantı yoktur; aynı liste için başka olay ayrıca gidebilir (S-26).
- [ ] AC-27 (zorunlu) — Adres yoksa ya da gönderim hata verirse liste yine yayımlanır (S-27).
- [ ] AC-28 (zorunlu) — Olay Platform kataloğunda ve 7 dilde şablonuyla vardır; kodu CRM'dekiyle aynıdır (S-28).
- [ ] AC-29 (zorunlu) — Ülkesi şirketimizinkinden farklı distribütörün listesi bulunur ve siparişi fiyatlar (gerçek Mongo ile) (S-29).
- [ ] AC-30 (zorunlu) — Satıcılı listede sıfır fiyat formda, sürümde ve dosyada reddedilir; şirketimizin listesinde bugünkü kural sürer (S-30).
- [ ] AC-31 (zorunlu) — Dosyayı yükleyen kişi, listeyi başkası dönüştürüp gönderse de onaylayamaz (403) (S-31).
- [ ] AC-32 (zorunlu) — `DistributorAccountId` sunucuda dolar (distribütörün kendisi ya da deponun satanı), gövdedeki değer yok sayılır; satan çözümleyicisi silinmiş, başka türdeki, üç basamaklı ve döngülü üst hesapta §4.1.1 tablosunu verir (döngüde istek biter); etkin alt distribütör bağı olan hesap, üst hesabı dolu olsa da kendisinin satanıdır, süresi dolmuş bağ sayılmaz; ilişki okunamazsa 503 (S-32).
- [ ] AC-33 (zorunlu) — Sahipsiz yeni listede satıcı alanları belgeye hiç yazılmaz; DL-1 geri alınınca betikten sonra kalan yeni alan sayısı 0'dır, satıcılı taslak ve onaydaki liste de taşınmıştır; yalnız DL-3 geri alınınca DL-3 alanlarından kalan 0'dır, satıcılı yayımlı liste yerindedir (gerçek Mongo ile) (S-33).
- [ ] AC-34 (zorunlu) — Yeni sürümün ülkesi hesaptan yeniden okunur ve hesabın ülkesi değişse de sürüm numarası yinelenmez; süzgeçte "hepsi" ile "şirketimiz" ayrı sonuç verir (S-34).
- [ ] AC-35 (zorunlu) — Deponun ve satanın hiç başlamış listesi yoksa ana distribütörünki kullanılır, süresi dolmuşsa da; satanın süresi dolmuş kendi listesi ananın güncel listesinden önce gelir; iki etkin ana, silinmiş ana ya da süresi dolmuş bağ varsa ana kullanılmaz (S-35).
- [ ] AC-36 (zorunlu) — Depo başka distribütöre geçince eski distribütörün o depo için girdiği liste kullanılmaz; daha geç başlamış olsa da yeni distribütörün depo listesini gizlemez (S-36).
- [ ] AC-37 (zorunlu) — Bizim kodumuzla birlikte gelen distribütör kodu liste yayımlanınca o distribütör için kaydedilir ve sonraki dosyada tek başına tanınır; atılan ve iade edilen taslak kayıt bırakmaz; kod arada yaşayan bir listeyle başka ürüne bağlandıysa karar ucunda ve iş akışından gelen onayda §4.6.2 uygulanır ve liste yayımlanmaz; iki distribütörün aynı kodu ayrı ürünlere gidebilir; aynı distribütörde yaşayan eşleşmesi başka ürüne giden kodun satırı reddedilir ve kayıt değişmez; kalemin fiyatı ekranda düzeltilince iki kod alanı durur, gövdeden gelen değer yok sayılır (gerçek Mongo ile) (S-37).
- [ ] AC-38 (zorunlu) — Hazır para birimi sırasıyla satıcının listesi, satan distribütörün listesi ve ülkeden gelir; kümede etkin olmayan aday atlanır, hiçbiri yoksa boştur; ana distribütörün ve deponun eski distribütörünün listesi sayılmaz (S-38).
- [ ] AC-39 (zorunlu) — Yeni sürüm ve dönüştürülen taslak satanı yeniden bulur. Satan değişmişse: gönderim 409 `price_list_seller_changed`, tur açılmaz; karar ucu aynı 409, liste onayda, tur açık ve MOD-0023'e karar gitmemiştir, iade edilince taslak olur; iş akışından gelen onayda liste taslakta, tur kapalı ve neden kodludur; ön denetimden sonra değişmişse karar ucu yine 409 döner. Satıcısı silinmiş ya da döngüye girmiş listede üç yol da `price_list_seller_invalid` ile aynıdır. Hiçbirinde liste yayımlanmaz; satanı değişmiş taslak yeniden kaydedilince geçer (S-39).
- [ ] AC-40 (zorunlu) — İndekse takılan onay listeyi `price_list_overlap` nedeniyle taslağa döndürür, tur kapalıdır; karar ucunda 409 döner, iş akışı olayından gelen onayda da liste onayda asılı kalmaz (gerçek Mongo ile). İndeks yokken aynı gün başlayan iki listeden en son yayımlanan seçilir ve sonuç okuma sırasına bağlı değildir (S-40).
- [ ] AC-41 (zorunlu) — Yeniden hesaplama betiği kuru çalışmada bağı sonradan girilen hesabın ve ona bağlı depoların uymayan listelerini kimliği ve tarihleriyle sayar ve hiçbir şey yazmaz; yazmada yalnız seçilen listelerin `DistributorAccountId` değerini düzeltir; aynı deponun seçilmeyen listesine, başka distribütörden devredilmiş deponun listesine ve bağı olmayan hesaba dokunmaz (DL-1, gerçek Mongo ile). Düzeltilen liste siparişte seçilir (DL-2) (S-41).
- [ ] AC-42 (zorunlu) — Gönderimden sonra eklenen, değişen ya da silinen kalem varsa karar ucu 409 `price_list_items_changed` döner ve liste onayda kalır; ön denetimden sonra değişen kalemde ve iş akışından gelen onayda liste aynı nedenle taslağa döner; gönderim sürüm çakışmasında yeniden denese de özet yazılır; MDM okunurken liste gönderilirse kaleme hiç dokunulmaz. Ön denetimden sonra bütün kalemler silinirse karar ucu 409 `price_list_empty` döner. Aynı anda iki gönderimde ikincisi 409 alır, tek tur kalır ve değişiklik kaydına tek "gönderildi" satırı düşer; onayda geri çevrilip yeniden kaydedilen taslak yeniden gönderilmeden hiçbir okumada yayımlanmaz (gerçek Mongo ile) (S-42).
- [ ] AC-43 (zorunlu) — Eşleşme, onu taşıyan en az bir liste `published` iken yaşar: kodları yazılıp indekse takılan ya da ikinci kodunda çakışan yayım tanınan eşleşme bırakmaz ve kod başka ürüne verilebilir; aynı eşleşmeyi doğrulayan ikinci yayım yarım kalınca ilki yaşamaya devam eder; yarım kalan listeden kod çıkarılıp liste yayımlanırsa o kodu yaşatmaz; aynı kodu aynı anda ayrı ürünlere yazan iki yayımdan biri, aynı ürüne yazan iki yayımın ikisi de yayımlanır (gerçek Mongo ile) (S-43).
- [ ] AC-44 (zorunlu) — Eşleşme kaldırma gerekçesiz 400, yetkisiz 403, olmayan kayıtta 404 alır; kaldırılan kod tek başına tanınmaz, yayımlı liste ve fiyatı değişmez, eşleşmesi kayıttan bulunmuş bekleyen taslak 409 alır; denetim izi yazılır; yayımın denetimi ile kod yazımı arasında kaldırılan eşleşme geri yazılmaz ve liste yayımlanmaz; kaldırılan kod bizim kodumuzla yeniden kaydedilebilir (gerçek Mongo ile) (S-44).

## 17. Test Expectations

| No | Sabotaj (üretim kodunda) | Kırmızıya dönen test |
|---|---|---|
| S-1 | Sabotaj: `null` sahipte yeni yolu çalıştır | AC-1 |
| S-2 | Sabotaj: şirketimizin okumasından `SellerAccountId = null` süzgecini çıkar | AC-2 |
| S-3 | Sabotaj: süzgeci "alan var ve boş" biçimine çevir | AC-3 |
| S-4 | Sabotaj: hesap sırasını ters çevir | AC-4 |
| S-5 | Sabotaj: ilk hesapta liste yoksa dur; ayrı koşuda iki turu tek tura indir | AC-5 |
| S-6 | Sabotaj: liste yoksa şirketimizin listesine düş | AC-6 |
| S-7 | Sabotaj: çakışma denetiminden sahibi çıkar; ayrı koşularda tekil indeksi kaldır (eşzamanlı onay) ve indeksten `DistributorAccountId`'yi çıkar | AC-7 |
| S-8 | Sabotaj: ülkeyi şirketten al | AC-8 |
| S-9 | Sabotaj: sınıf eşlemesini sil | AC-9 |
| S-10 | Sabotaj: tür denetimini kaldır | AC-10 |
| S-11 | Sabotaj: sürüm açmada sahibi taşımayı sil | AC-11 |
| S-12 | Sabotaj: karşılaştırmayı sahipsiz yap; ayrı koşularda karşılaştırmada `InForceOn` kullan ve `DistributorAccountId` koşulunu karşılaştırmadan, sonra dönüştürmeden kaldır (devredilmiş depo) | AC-12 (ileri tarihli ikinci listeyle) |
| S-13 | Sabotaj: distribütör listesini onaysız yayımla; ayrı koşularda aradaki düzenleyeni kararda ve onayın uygulanmasında yok say, kişiyi kalemlerden sonra yaz ve kalem silende kişiyi ekleme | AC-13 |
| S-14 | Sabotaj: distribütör listesinde kural okumasını atla | AC-14 |
| S-15 | Sabotaj: liste okumasından kiracı süzgecini çıkar (test depoyu doğrudan okur); ayrı koşuda okumadaki ve değerlendirmedeki (`PriceResolver.cs:47`) iki süzgeci birlikte çıkar | AC-15 |
| S-16 | Sabotaj: dışa aktarma dosyasından liste sahibi kolonunu çıkar; ayrı koşularda süzgeci, iki rozetin her birini, sahip kilidini, hazır para birimini ve 409 sonrası yeniden okumayı kaldır | AC-16 (Diten.Web.Tests) |
| S-17 | Sabotaj: Arapça resx dosyasından bir yeni anahtarı sil | AC-17 (Diten.Web.Tests) |
| S-18 | Sabotaj: satır sınırını 10.001 yap; ayrı koşularda 9.999 yap ve kod sınırını yalnız günlüğe yaz (bugünkü davranış) | AC-18 |
| S-19 | Sabotaj: distribütör listesinde `InForceOn` kullan | AC-19 |
| S-20 | Sabotaj: şirketimizin listesinde `LastValidOn` kullan | AC-20 |
| S-21 | Sabotaj: `LastValidOn` içinden başlangıç denetimini çıkar | AC-21 |
| S-22 | Sabotaj: süresi dolmuş listede yumuşak bulgu yaz | AC-22 |
| S-23 | Sabotaj: evreyi liste sahibine bakmadan ver; ayrı koşularda sahibin daha eski listesine de ver, evrede ve etkin bitişte `DistributorAccountId` ayrımını kaldır, `seller-changed`'i `in-force` göster ve satanı yalnız sayfadaki satırlar için bul | AC-23 |
| S-24 | Sabotaj: distribütör listesinde kalem denetimini atla | AC-24 |
| S-25 | Sabotaj: `EntryOrigin` değerini gövdeden oku | AC-25 |
| S-26 | Sabotaj: satıcı denetimini kaldır; ayrı koşularda deponun adresini kullan, değişkenlere bir fiyat ekle, yineleme anahtarını rastgele ver ve olay adını anahtardan çıkar | AC-26 |
| S-27 | Sabotaj: gönderim hatasını dışarı fırlat | AC-27 |
| S-28 | Sabotaj: katalogdaki kodu değiştir; ayrı koşuda bir dilin şablonunu sil | AC-28 (Platform testleri) |
| S-29 | Sabotaj: satıcılı okumaya ülke süzgecini geri koy | AC-29 |
| S-30 | Sabotaj: sıfır denetimini kaldır; ayrı koşuda yalnız dosya yolunda kaldır | AC-30 |
| S-31 | Sabotaj: dönüştürmede yükleyeni `ContributorIds`'e yazma | AC-31 |
| S-32 | Sabotaj: değeri gövdeden oku; ayrı koşularda tek basamakta dur, silinmiş üst hesabı geçerli say, etkin bağda yukarı çıkmayı sürdür, süresi dolmuş bağı etkin say, basamak sınırına varınca son hesabı satan say ve okunamayan ilişkiyi "yok" say | AC-32 |
| S-33 | Sabotaj: `SetIgnoreIfNull`'u kaldır; ayrı koşularda betikten bir alanı çıkar, onaydaki satıcılı listeyi atla ve dilim parametresini yok say | AC-33 |
| S-34 | Sabotaj: ülkeyi eski listeden kopyala; ayrı koşularda numarayı ülke süzgeciyle hesapla ve `own`'u "hepsi" say | AC-34 |
| S-35 | Sabotaj: ana adayını listeden çıkar; ayrı koşularda anayı ilk tura kat, iki anadan ilkini al, silinmiş anayı ve süresi dolmuş bağı geçerli say | AC-35 |
| S-36 | Sabotaj: `DistributorAccountId` karşılaştırmasını kaldır; ayrı koşuda seçimden sonra uygula | AC-36 |
| S-37 | Sabotaj: aramada distribütörü süzme; ayrı koşularda yaşayan kaydı yenisiyle ez, kaydı taslak oluşurken yaz, çakışma denetimini karar ucundan ve onayın uygulanmasından kaldır, `SkuFromRecord`'u kalem gövdesinden oku | AC-37 |
| S-38 | Sabotaj: satan basamağını atla; ayrı koşularda etkin olmayan adayı döndür, ananın listesini say ve `DistributorAccountId` koşulunu kaldır (devredilmiş depo) | AC-38 |
| S-39 | Sabotaj: yeni sürümde değeri kopyala; ayrı koşularda dönüştürmede kopyala, denetimi gönderimden, karar ucunun ön denetiminden ve onayın uygulanmasından kaldır, uygulamada geri çevrilince karar ucunda 200 dön ve "bulunamaz"ı farksız say | AC-39 |
| S-40 | Sabotaj: tekrar hatasını yakalama; ayrı koşularda geri çevrilen onayda karar ucunda 200 dön ve eşitlik sırasını sil (listeler ters sırada verilir) | AC-40 |
| S-41 | Sabotaj: betikte bağ koşulunu kaldır; ayrı koşularda aynı deponun seçilmeyen listesini de yaz, kayıtlı değer koşulunu kaldır (başka distribütörden devredilmiş deponun seçilmiş listesi), kuru çalışmada yaz ve depoları saymadan atla | AC-41 |
| S-42 | Sabotaj: özet denetimini karar ucundan, ayrı koşuda onayın uygulanmasından kaldır; ayrı koşularda özeti yalnız ilk denemede yaz, karar kaydedilirken yenile, kalem sayısından hesapla, ürün okumasını kişi yazımından sonraya al, 409'u yalnız sayılan kodlara ver, ortak kodda yeniden okunan kaydın durum denetimini ve (listeye elle açık tur konmuş koşuda) `in_review` koşulunu kaldır | AC-42 |
| S-43 | Sabotaj: kaynağı yayımlanmamış eşleşmeyi yaşıyor say; ayrı koşularda kaynak olarak yalnız son listeyi tut, son okumayı kaldır, kodları listeden sonra yaz, tekil anahtar tutmayınca yeniden okumadan çakışma dön ve bırakılan koddan listenin kimliğini çıkarma | AC-43 (gerçek Mongo ile) |
| S-44 | Sabotaj: gerekçe zorunluluğunu kaldır; ayrı koşularda silinmiş kaydı aramada say, `SkuFromRecord` denetimini kaldır, `SkuFromRecord` satırına kayıt eklet, tekil indeksten silinmemiş koşulunu çıkar ve denetim işaretini sil | AC-44 (gerçek Mongo ile) |

Mevcut `PriceListLifecycleTests.cs`, `PriceListImportTests.cs`, `PricingEvaluationTests.cs` beklentileri değişmeden yeşil kalır (yalnız
yeni parametre için derleme düzeltmesi). Web için `verify_datatable_page.py`.

## 18. Ready-for-dev Checklist

- [x] Künye, düzen, doğrulama, hata yolu, yetki, Gateway, denetim bölümleri yazılı.
- [x] Tur gerekiyor mu: tur yok (UXH-001).
- [x] Sahip kararları K-DF-1 (2026-12-25 değişen haliyle) ve K-DF-3 işlendi.
- [x] Sahip kararları Y-3, K-DF-3 ek ve K-DF-6 işlendi (2026-12-25).
- [x] K-DF-8 (iki kod da tutulur) ve S-L sahip sözüyle işlendi.
- [x] S-W (K-DF-4 bununla kapandı), S-X ve S-Z sahip onayıyla işlendi (karar kaydı, Dokuzuncu tur).
- [x] K-DF-2, K-DF-5, K-DF-7 ve S-V (karar kaydı, Onuncu tur) ile S-X ek (On birinci tur) sahip onayıyla işlendi. Sahip yanıtı bekleyen dilim yok.
- [ ] CT-APR-02 bağımsız inceleme (tur 1: UYGUN DEĞİL, 16 bulgu; tur 2: KOŞULLU, 10 bulgu; tur 3: KOŞULLU, 5 bulgu; tur 4: KOŞULLU, 7 bulgu revizyon 9'da işlendi; tur 5 bekliyor).
- [x] `ready-for-dev` sahip kararı (2026-12-26, karar kaydı).
- [ ] Aynı SHA'ya CT-APR-01 onay satırı.
- [x] Kayıt defteri satırı var.

### Kararlar

| No | Karar | Kaynak | Pakette |
|---|---|---|---|
| K-DF-1 | Excel **ve** elle giriş, bizim ekip girer; distribütörün kendi girişi paralel yürür | sahip, 2026-12-25 («ikisi paralel ilerletelim») | §1, §4.1, AC-12, AC-24, AC-25; MOD-0156-FU05 |
| K-DF-2 | Depo ve distribütör listesi girilebilir; seçilen liste bütün satırlara uygulanır | sahip onayladı, 2026-12-25 (karar kaydı, Onuncu tur) | §4.3, AC-4 |
| K-DF-3 | Yenisi yayımlanana dek son geçerli liste kullanılır; yalnız distribütör listelerinde | sahip, 2026-12-25 | §4.3, AC-19…AC-23 |
| K-DF-3 ek | Hiç liste yoksa sipariş fiyatsız (adet) açılır | sahip, 2026-12-25 (CT özetine «hepsi tamam») | §4.3, AC-6 |
| Y-3 | Depo listesinin süresi dolmuş, distribütörünki güncelse güncel olan kullanılır | sahip, 2026-12-25 (CT özetine «hepsi tamam») | §4.3, AC-5 |
| K-DF-4 / S-W | Depo hesabının üst hesabı distribütördür; bir depo kaydı tek distribütöre bağlıdır | sahip onayladı, 2026-12-25 (karar kaydı, Dokuzuncu tur); bir distribütörün çok deposu olabilir | §4.1.1, AC-32 |
| K-DF-5 | Distribütörün hangi şirketimizle çalıştığını yayımlı liste söyler; ayrıca girilmez | sahip onayladı, 2026-12-25 (karar kaydı, Onuncu tur) | §4.1 |
| K-DF-6 | **Bizim ekibin** girdiği distribütör listesini ikinci kişimiz onaylar; distribütöre e-posta ve onay gider | sahip, 2026-12-25 («evet hatta distributöre de mail onay falan gitsin…») | AC-13, §4.7, AC-26…AC-28; distribütör onayı: MOD-0156-FU05 §4.7 |
| K-DF-7 | Mevcut ekranlara alan; mockup yok | sahip onayladı, 2026-12-25 (karar kaydı, Onuncu tur) | §11 |
| K-DF-8 | Bizim ürün kodumuz da distribütörün kendi kodu da tutulur | sahip, 2026-12-25 («ama onları tutalım onların kodunu da tutabiliriz»); eşleme kuralı CT yorumu | §4.6.1, AC-37 |
| S-L | Distribütörün hesabı yoksa bizim onayımızdan sonra hemen yayımlanır; varsa onayını bekler (MOD-0156-FU05) | sahip, 2026-12-25 («tamam») | §4.7, AC-26 |
| S-X | Alt distribütörün kendi listesi yoksa ana distribütörünki | sahip onayladı, 2026-12-25 (karar kaydı, Dokuzuncu tur); süresi dolmuş kendi listenin önce gelmesi de sahip onaylı (S-X ek, On birinci tur) | §4.1.1, §4.3, AC-32, AC-35 |
| S-V | Depo devrinde eski distribütörün depo listesi kullanılmaz | sahip onayladı, 2026-12-25 (karar kaydı, Onuncu tur) | §4.3, AC-36 |
| S-Z | Bizim girdiğimiz yanlış liste neden yazılarak hemen geri alınabilir | sahip onayladı, 2026-12-25 (karar kaydı, Dokuzuncu tur) | §19; MOD-0156-FU05 §4.5 |
| — | Satan değişince 409; döngüde 400; indekse takılan onayın taslağa dönmesi; onayda geri çevirmenin tek kuralı; `seller-changed` evresi; kalem özeti | CT kararı | §4.1, §4.1.1, §4.3, §4.6, §4.6.2 |
| — | Eşleşmenin yayımda yazılması, listesiyle yaşaması ve gerekçeyle kaldırılması | CT kararı | §4.6.1 |
| — | Fiyat yazan herkes görev ayrılığında; sıfır fiyat; 2.000 kod; satıcılı tekil indeks; e-posta hep distribütöre | CT kararı | §4.1, §4.2, §4.6, §4.7, §8 |

### Bulgu → nerede kapandı

**Tur 4 (78df81b6), revizyon 9:**

| Bulgu | Nerede |
|---|---|
| F-1 aynı anda iki gönderim ikinci açık tur bırakıyordu | ortak kodun ayrı düzeltmesi (DL-1'in ön koşulu): §4.1 "Aynı anda iki gönderim", §7, §13, AC-42 |
| F-2 kaldırılan eşleşme süren yayımla geri geliyordu | §4.6.1 yazım sırası, AC-44 |
| F-3 aynı ürünlü iki yayımda gereksiz çakışma | §4.6.1 yazım sırası, AC-43 |
| F-4 satan bulunamayınca kod; 200 dönen geri çevirme | §4.1, §4.1.1, §4.6.2, §12, §13, AC-39, AC-42 |
| F-5 yükleme ile dönüştürme arasında devir | §5, AC-12 |
| F-6 betik hesap düzeyinde yazıyordu | §4.1.1 betik, §13, AC-41, Handoff |
| F-7 evre süzgeci ve sayfalama | §4.3, AC-23 |
| MOD-0156-FU05 tur 4 F-3, F-4: geri alınan dilim; düzenlenen kalemin kodu | §4.5, AC-33; §4.6.1, §12, AC-37 |

**Tur 3 (a8da6371), revizyon 8:**

| Bulgu | Nerede |
|---|---|
| F-1 geç girilen bağda depoların listeleri düşüyordu | §4.1.1 betik, §13, AC-41, Handoff |
| F-2 409 mu taslak mı; tur açık mı kapalı mı | §4.6.2, §12, §13, AC-37, AC-39, AC-40 |
| F-3 evre, etkin bitiş ve karşılaştırma distribütör ayırmıyordu | §4.3 "Evre ve etkin bitiş", §5, §11, AC-12, AC-16, AC-23 |
| F-4 onaycının görmediği fiyat yayımlanabiliyordu | §4.1 "Önce kişi", "Gönderimden sonra değişen kalem", AC-42 |
| F-5 ölçmeyen beklentiler | S-32, S-38, AC-41 (DL-1 değer, DL-2 seçim) |
| MOD-0156-FU05 tur 3 F-2: kalan ve yanlış eşleşme | §4.6.1, AC-43, AC-44 |

**Tur 2 (b44721e9), revizyon 7:**

| Bulgu | Nerede |
|---|---|
| F-1 kişi kalemlerden sonra yazılıyordu | §4.1 "Önce kişi, sonra kalem", §13, AC-13 |
| F-2 bağ sonradan girilince liste düşüyordu | bağ DL-1'de okunur, §4.1.1, Handoff; yeniden hesaplama AC-41 |
| F-3 satan değişince ne olacağı | §4.1 "Satan değişmişse", §4.3 süzgeç sırası, §12, AC-36, AC-39 |
| F-4 ana distribütörün güncel listesi öne geçiyordu | §4.3 seçim sırası 3, §13, AC-35 |
| F-5 döngü, okunamayan ilişki, süresi dolmuş bağ | §4.1.1, §13, AC-32, AC-35 |
| F-6 indekse takılan onay, indeksin varlığı, eşitlik | §4.6, §4.3, AC-40 |
| F-7 hazır para birimi | §4.2, AC-38 |
| F-8 S-15 yeşil kalabilirdi | AC-15, S-15 |
| F-9 kod eşleşmesi onaydan önce yazılıyordu | §4.6.1, AC-37 |
| F-10 komşu dilim bağları | künye, §7 |

**Tur 1 (7b8e40ca), revizyon 6:**

| Bulgu | Nerede |
|---|---|
| F-1 yükleyen ve ara düzenleyen onaylayabiliyordu | `ContributorIds`, §4.1, AC-13, AC-31 |
| F-2 "kullanılıyor" rozeti yanıltıcı | §4.3 evre tanımı, §11, AC-23 |
| F-3 eşzamanlı iki onay | kısmi tekil indeks DL-1'de, §4.6, AC-7 |
| F-4 başka ülkedeki distribütör | §4.3, §5, AC-29 |
| F-5 yanlış liste aynı gün düzelmiyor | S-Z (sahip onayladı), §19; kodu MOD-0156-FU05 DL-4 |
| F-6 2.000 kod sınırı | §8, AC-18 |
| F-7 sıfır fiyat | §4.2, §12, AC-30 |
| F-8, F-9 kapsamda eksik dosyalar | §5 |
| F-10 K-DF-5 teyitsiz | sahip onayladı (Onuncu tur) |
| F-11 e-posta depoya gidiyordu | §4.7, AC-26 |
| F-12 S-L tabloda yoktu | Kararlar |
| F-13 sürüm ülkesi, numara, süzgeç | §4.2, §12, AC-34 |
| F-14 yineleme anahtarı | §4.7, AC-26 |
| F-15 dar sabotajlar | S-13, S-16, S-18 |
| F-16 hata metinleri | §5; öneriden fark: metin DL-4'e değil kodu ekleyen DL-1 ve DL-3'e yazıldı, yoksa sözleşme testi o dilimde kırılır |

**Önceki revizyonlar:**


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
- Değerlendirme sözleşmesi iki paketindir (MOD-0156 §4.6.1, MOD-0168 §4.2): `SellerCandidates` sonda ve varsayılanı `null`; MOD-0168
  bu paketle değişmeden derlenir ve aynı sonucu alır.
- Bağ bilgisi tek yerdedir (§4.1.1): bağın kayıt biçimi değişse yalnız çözümleyici değişir; listenin anahtarı aynı kalır.
- **RC-2.** Bu paket "kural yok = sınır yok" davranışına dokunmaz. RC-2 yalnız kuralı kapatır; "liste yok" ayrı bir durumdur
  (K-DF-3 ek) ve ikisi aynı kod yolunda birleştirilmemelidir.
- **RC-6.** "Bir sipariş bir listeden fiyatlanır" kuralı RC-6'nın tek ekranda çok depo isteğiyle çelişmez; RC-6 depo başına ayrı
  sipariş üretmelidir, yoksa bu kural yeniden açılır.
- **Mimari kapı.** Liste adı temsilciye döner (`PriceListRef.Name`); distribütör listesine kampanya ya da strateji adı yazılmaz —
  yardım metni bunu söyler (§22), sunucu metni denetlemez.
- **Durdurulamayan liste.** Son geçerli liste kuralı yüzünden çalışılmayan bir distribütörün listesi de durur; deposu seçilmedikçe
  kullanılmaz.
- **Yanlış yayımlanan liste.** Yeni sürüm aynı gün başlayamaz (409), yani bizim girdiğimiz yanlış fiyat ertesi güne dek kullanılırdı. Bu yüzden (S-Z, sahip
  onayladı, karar kaydı Dokuzuncu tur) nedeni yazılarak hemen geri alınabilir: MOD-0156-FU05 DL-4'ün bizim ekibe açtığı geri alma, satıcılı `own-team` listeyi de kapsar. Bu pakette kod değişmez.
  O dilim canlıya çıkana dek risk sürer.
- **MOD-0156-FU02.** Kur paketi fiyat listesine dokunmaz; çelişki yok.
- **Dışa aktarma eki** (`docs/crm/mod0156-export-pack-01`) fiyat listesi ekranını değil kural, kur ve geçmiş listelerini kapsar.

## 20. Follow-up Items

- Yanlış kaydedilmiş distribütör kodunu ekrandan kaldırma (bugün yalnız uç, §4.6.1). · Bitişi yaklaşan ya da uzun süredir dolmuş liste uyarısı. · MDM'de kodla toplu arama (2.000
  sınırını kaldırır).
- Küçük farkta otomatik onay. · Yalnız distribütör listelerini gören rol.

## 21. Audited Events

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`,
`crm-merkezi-iletim`, yol b. Tek yeni komut eşleşme kaldırmadır (DL-3); defterdeki sayı ve AUD-001 kapısı o dilimde güncellenir.
Merkezi kayda değişen alan **adlarını** yazma yolu (PR 578) CRM'de kurulu değil: servis alan kataloğu kaydetmiyor
(`ICentralAuditFieldCatalog.cs:9`); bu paket kurmaz. Tablodaki alanlar CRM'in kendi değişiklik kaydındadır.

| Komut | Olay adı | Nesne (tür) | Yol | Değişen alanlar | İstisna |
|---|---|---|---|---|---|
| `CreatePriceListCommand` | Create | PriceList | b | + `seller`, `distributor` (hesap kodu), `entryOrigin` (değişiklik günlüğü) | — |
| `UpdatePriceListCommand` | Update | PriceList | b | sahip sabit | — |
| `CreatePriceListVersionCommand` | mevcut | PriceList | b | sahip taşınır, `distributor` yeniden bulunur | — |
| `SubmitPriceListCommand` | mevcut | PriceList | b | onay metninde liste sahibi adı | — |
| `DecidePriceListCommand` | mevcut | PriceList | b | taslağa düşüşte neden kodu; yeni kaydedilen distribütör kodu sayısı; e-posta adresi hiçbir kayda yazılmaz | — |
| `UploadPriceListImportCommand` | mevcut | PriceListImport | b | + `seller` | — |
| `ConvertPriceListImportCommand` | mevcut | PriceList | b | sahip taşınır, `distributor` yeniden bulunur | — |
| `RemoveDistributorSkuCodeCommand` (yeni) | Delete | DistributorSkuCode | b | silindi; gerekçe ve kaldıran kaydın kendisinde | — |

## 22. Page Help (UXH-001)

| Sayfa kodu | Değişen metin |
|---|---|
| `COMMERCIALPRICING` | liste sahibinin ne olduğu; şirketimizin ve distribütörün listesi ayrıdır; distribütör listesi yenisi yayımlanana dek kullanılır; onaylanınca distribütöre bilgi e-postası gider (bu cümle DL-5) |
| `COMPRICELISTFORM` | künye adımı: liste kimin, ülke hesaptan gelir; ada kampanya adı yazılmaz. Kalem adımı: elle giriş |
| `COMPRICELISTIMPORT` | dosya adımı: liste sahibi seçimi; ürün kodumuz ve distribütörün kendi kodu |

`Help.{KOD}.Step{n}` metinleri 7 dilde güncellenir; yeni sayfa ve yeni adım yok. Tur yok.

## Mobil notu

Bu paket mobil sözleşmeyi değiştirmez. Fiyatın distribütör listesinden gelmesi MOD-0168-FU02 ile ve kiracı ayarı açılınca başlar.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Liste sahibi: alan, anahtar, çakışma, indeks, ortak satan çözümleyicisi, elle giriş, görev ayrılığı, evre, onayda geri çevirme, kalem özeti, şirketimizin listesinin yalıtımı (AC-1…AC-3, AC-7…AC-11, AC-13, AC-23…AC-25, AC-30, AC-32…AC-34, AC-38…AC-42) | Entity Fields, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Değerlendirme sıralı hesaplardan son geçerli listeyi okur ve süresini bildirir; ana distribütör ve depo devri (AC-4…AC-6, AC-14, AC-15, AC-19…AC-22, AC-29, AC-35, AC-36, AC-41) | Entity Fields, Failure Path to Verify, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Excel içe aktarma liste sahibini ve distribütörün ürün kodunu bilir; eşleşme kaldırma (AC-12, AC-18, AC-30, AC-31, AC-33, AC-37, AC-39, AC-43, AC-44) | Entity Fields, Validation Rules, Acceptance Criteria, Test Expectations, Audited Events | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Fiyat listesi ekranları ve yardım metni (AC-16, AC-17) | Layout & Shell Contract, Frontend File Contract, Page Help (UXH-001), Acceptance Criteria | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-5 | Distribütöre bilgi e-postası: Platform olayı ve 7 dil şablonu, CRM gönderimi (AC-26…AC-28) | Repo Scope, Dependencies, Failure Path to Verify, Acceptance Criteria, Test Expectations, Page Help (UXH-001) | CT-E2 | plan kimliği yok | plan satırı yok |

### Dilim tahmini ve bağımlılık

| Dilim | Beklediği (kod) | Beklediği (sahip yanıtı) | Boyut | Kod süresi (kod ajanı) |
|---|---|---|---|---|
| DL-1 | ortak onay kodunun çift gönderim düzeltmesi main'de (§7) | — | orta (~32 dosya, 8'i resx; ~2.100 satır) | ~3 saat |
| DL-2 | DL-1 | — | küçük (~8 dosya, ~700 satır) | ~1,25 saat |
| DL-3 | DL-1 | — | orta (~25 dosya, 8'i resx; ~1.100 satır) | ~2 saat |
| DL-4 | DL-1, DL-3 | — | orta (~20 dosya, 8'i `PricingIndex` resx) | ~1,25 saat |
| DL-5 | DL-1, DL-4; Platform için XMC-001 izni | — | küçük (~10 dosya, 7 dil metin) | ~1 saat |

Paketlerin ortak sırası ve paralel hat: karar kaydı § "Dilim sırası" (tek tablo).

Boyut kıyası: MOD-0168-FU01 DL-1 8 dosya / 696 satır, DL-3 14 dosya / 811 satır (`git show --shortstat`). Süre tahmindir, ölçüm
değildir; derleme ve test dahildir, inceleme, onay ve ekran denemesi dahil değildir.

## Handoff

- **Sahibe:** bu paketin hiçbir dilimi sahip yanıtı beklemez.
- **CT'ye:** CT-APR-02 incelemesi; çift gönderim düzeltmesinin DL-1'den önce main'e alınması (§7); karar kaydında FU04 DL-3'ün FU05 DL-5'ten önce gelmesi; DL-5 için Platform'a (testleri dahil) XMC-001 izni.
- **Veri (ilk satıcılı listeden önce, bu sırayla):** (1) distribütör ve depo hesaplarında tür, ülke ve üst hesabın doluluğu sayılır (ölçülmedi); (2) üst hesabı
  distribütör olup kendisine bağlı hesap taşıyan kayıtlar (olası alt distribütör) listelenir; (3) `sub-distributor-of` değeri yayımlanır ve bu kayıtların
  bağı girilir; (4) DL-1 canlıya çıkar, iki indeksin varlığı ölçülür; (5) liste girişi başlar. Sonradan girilen bağ için §4.1.1'deki
  betik kuru çalıştırılır; işletme çıkan **listeleri** (deponunkiler dahil) tek tek seçer, sonra yalnız onlar yazılır.
- Bu paket kod, commit, push ya da dağıtım izni değildir.
