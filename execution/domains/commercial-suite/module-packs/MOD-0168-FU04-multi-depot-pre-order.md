---
id: MOD-0168-FU04
name: Multi-Depot Pre-Order
parent: MOD-0168
parent_name: Order Capture
siblings: MOD-0168-FU01 (Pre-Order Mobile Hardening) · MOD-0168-FU02 (Distributor As Seller) · MOD-0168-FU03 (yalnız aday — ön sipariş ekranında depo stoku; paketi yok)
domain: commercial-suite
service: Diten.CrmService
frontend: frontend/Diten.Web (ön sipariş açma ekranı, liste, ayrıntı ve onay)
shell: tenant
golden_reference: compact
data_mode: server
screens: PreOrders (yeni ön sipariş — çok depolu form; liste, ayrıntı ve onay — kardeş sipariş işareti)
entity_base: EntityBase (yeni entity yok; `PreOrder`'a tek eklemeli alan)
status: draft
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0168-fu04-multi-depot-pre-order
started: 2026-12-28
target: 2027-01-10 (DL-1 ve DL-2; sahip yanıtları, inceleme ve kod izni zamanında gelirse)
form_field_count: 9
decision_ids: [K-MD-1, K-MD-2, K-MD-3, K-MD-4, K-MD-5, K-MD-6, K-MD-7]
predecessor: MOD-0168 (ön sipariş), MOD-0168-FU01 (tekrar anahtarı, geri çekme, depo seçici)
consumers: Web ön sipariş ekranları · mobil uygulama
dependencies:
  - MOD-0168 ve MOD-0168-FU01 (main'de)
  - MOD-0168-FU02 DL-2 ve DL-3 (yalnız bu paketin DL-4'ü bekler)
  - MOD-0156 (fiyat ve kural; salt tüketim) · MOD-0149 (eczane ve depo hesabı; salt okuma)
---

# MOD-0168-FU04 — Tek ekrandan birden çok depoya ön sipariş

> **`draft` — ilk taslak.** Kod izni vermez. Altı sahip kararı verildi (2026-12-28); K-MD-7 sahip yanıtı bekliyor (§18). Sıra: CT-APR-02 incelemesi → `ready-for-dev` →
> aynı SHA'ya CT-APR-01 onay satırı → ayrı kod izni → kod.
>
> **Ne getirir:** temsilci tek ekranda bir eczanenin ürünlerini girer, her ürünün deposunu seçer. Kaydedince **depo başına ayrı ön
> sipariş** oluşur: her birinin kendi numarası, onayı ve e-postası vardır.
>
> **Ne getirmez:** birden çok depolu tek sipariş, sepet kaydı, toplu uç, depo stoku.
>
> **Revizyon 2 (2026-12-28):** bağımsız inceleme tur 1'in 15 bulgusu işlendi (`docs/records/reviews/MOD-0168-FU04/2026-12-28-b7b654e8.md`; tablo §18'de).
> Başlıca değişiklikler: bir grupta depo başına tek etkin sipariş; yanıtı kaybolan oluşturmada önce eski istek; depo değişince imza silinir.
>
> **Kod kanıtı:** `dosya:satır` atıfları `origin/main` 102615700'de okundu, 2026-12-28; 73dc7fc30'a kadar ön sipariş ve fiyat kodu değişmedi. Ölçülmeyen yerde "ölçülmedi" yazar.
> `PreOrders/` ile başlayan CRM yolları `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Commercial/PreOrders/` altındadır.

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0168-FU04 --name "Multi-Depot Pre-Order" --parent MOD-0168` | çıkış 0, `OK  MOD-0168-FU04: proven against Blueprint/registry.` | 102615700, 2026-12-28 |
| Numara boş mu | Araç bunu ölçmez. Ayrı bakıldı: kayıt defterinde, `execution/` ve `docs/` altında bu numara yok. En yeni 150 ref'te yalnız FU01 ve FU02 paketi var | `git ls-tree`, `git grep`, 2026-12-28 |
| Neden FU03 değil | FU03, "ön sipariş ekranında depo stoku" için aday gösterilmiş (`WP-VW-W4-FIX-f-product-stock-quantity.md:39`) | aynı tarih |
| Mükerrer | `--discover "Multi-Depot Pre-Order"`: tek bulgu kardeş MOD-0168-FU01 paketi; mükerrer değil | 2026-12-28 |

**Ev:** sipariş kaydı ve yaşam döngüsü MOD-0168'indir. Bu iş yeni bir kayıt sistemi açmaz, bu yüzden MOD-0168'in alt paketidir.

## 1. Module Summary

**Bugün**

| Konu | Durum | Kanıt |
|---|---|---|
| Sipariş girdisi | tek eczane, tek depo, satırlar; satan, ülke, para birimi ve kip girdide yok | `PreOrders/PreOrderModels.cs:13-16` |
| Web formu | tek sipariş ve tek depo durumu tutar | `form.js:28` |
| Numara | ilk kayıtta, sipariş başına üretilir | `PreOrders/Handlers/CommandHandlers/PreOrderCommandHandlers.cs:226` |
| Tekrar anahtarı | oluşturma ve kopyalamada var; gönderimde yok | `PreOrders/PreOrderIdempotencyGate.cs:28-56` |
| Onay | sipariş başına bir onay işi, bir bağlantı, bir e-posta | `PreOrders/PreOrderApprovalService.cs:76-128` |
| Depo e-postası, eczane kopyası | sipariş başına | `PreOrders/PreOrderNotifications.cs:132-149` |
| İmza | sipariş başına saklanır, belgeye basılır | `PreOrderCommandHandlers.cs:350-388`, `PreOrders/PreOrderDocuments.cs:155-157` |

Üç depoya sipariş vermek isteyen temsilci bugün aynı formu üç kez doldurur ve eczacıya üç kez imzalatır.

**Bu paketten sonra:** ürünler bir kez girilir, ekran onları depoya göre kartlara ayırır, eczacı bir kez imzalar (K-MD-1), temsilci
hepsini birlikte gönderir. Arkada bugünkü tek depolu sipariş akışı N kez çalışır.

**Değişmeyen temel:** bir siparişin tek deposu, tek distribütörü, tek fiyat listesi, tek para birimi vardır. MOD-0168-FU02 ve
MOD-0156-FU04 RC-6'yı bu koşulla kabul eder (MOD-0168-FU02 §19; `rc4-rc5-owner-decisions-01.md:280-283`).

## 2. Ownership and Boundaries

| Konu | Sahibi | Bu paket |
|---|---|---|
| Sipariş, numara, onay, iletim | MOD-0168 | yalnız kardeş kimliği ekler |
| Satan taraf, depoya göre fiyat, temsilcinin ülkesi | MOD-0168-FU02 | tüketir, yeniden yazmaz |
| Fiyat, iskonto ve MF kuralı | MOD-0156 | her siparişi ayrı değerlendirtir; formül yazmaz (AC-PRICE-2) |
| Kayıt kodu | RCS-001: `ORD`, otomatik | yeni kod ya da sayaç yok |
| Depo stoku | MOD-0168-FU03 adayı | **kapsam dışı** (§20) |

Kayıt kodu notu: ortak üretici gelene dek sipariş numarası CRM'deki sayaçtan gelir (`PreOrderRepositories.cs:246-280`; MOD-0168 AÇIK-3).
Her kardeş numarasını bugünkü yoldan alır; sayaç ortak servise taşınınca bu paket değişmez.

## 3. Owned Objects

| Nesne | Değişiklik |
|---|---|
| `PreOrder` | `GroupId` (Guid?, isteğe bağlı) |
| `PreOrderInput`, `PreOrderDto`, `PreOrderRowDto`, `PreOrderFilter` | `groupId` |
| İndeks | `ix_commercial_pre_orders_tenant_group` (kiracı, grup) |
| `PreOrderErrors` | dört yeni kod (§12) |
| İmza kuralı | depo değişince imza silinir (§4.5) |
| Depo fiyat karşılaştırma sorgusu (yeni, DL-4) | salt okuma; kayıt yazmaz |

Yeni entity, koleksiyon, izin anahtarı, olay adı ya da kayıt kodu yok.

## 4. Entity Fields

### 4.1 Kardeş siparişler nasıl bağlanır

| Seçenek | Sonuç |
|---|---|
| **Her siparişte grup kimliği (önerilen)** | tek alan; siparişin durum makinesi, izni, denetimi ve listesi aynen çalışır |
| Ayrı "sepet" kaydı | kendi kodu, izni, denetimi, durumu ve listesi gerekir. Sepetin durumu ile siparişlerin durumu ayrışabilir. Bugün onu isteyen bir ihtiyaç yok |
| Hiç bağ yok | ekran yarım kalan işi yeniden açamaz, liste kardeşi gösteremez |

| Alan | Tür | Kural |
|---|---|---|
| `PreOrder.GroupId` | Guid?, metin olarak saklanır | boşsa belgeye **yazılmaz** (`DependencyInjection.cs:1524` kalıbı) |

- Kimliği **istemci üretir** (rastgele UUID) ve bütün kardeşlerin oluşturma isteğine koyar. Böylece çevrimdışı mobil de çalışır.
- Yalnız oluşturmada yazılır, sonra değişmez. Düzenlemede gelmezse saklı değer korunur; farklı değer gelirse 400.
- Anlamsız bir bağdır: adı, kodu, durumu yoktur; ekranda gösterilmez; kampanya ya da strateji kimliği olarak kullanılamaz (§8).
- Çok depolu ekran tek depo seçilse de kimlik gönderir; tek üyeli grup sıradan sipariş gibi görünür.
- Kopya (`PreOrderCommandHandlers.cs:698-746`) grup kimliği **taşımaz**: yeni taslak bağımsızdır.

### 4.2 Sunucu kuralları

**Etkin sipariş:** iptal edilmemiş ve reddedilmemiş sipariş. Atılan taslak iptal durumuna geçer (`PreOrders/PreOrderStateMachine.cs:32`), etkin değildir.
Reddedilen ve iptal edilen sipariş bir daha etkin olmaz: o durumlardan çıkış yoktur (`PreOrderStateMachine.cs:30-46`).

Denetim sırası sabittir ve numara üretilmeden önce çalışır; reddedilen istek numara harcamaz.

| Sıra | Kural | Neden |
|---|---|---|
| 1 | Gruptaki bütün siparişler, durumu ne olursa olsun, çağıranındır | önce sahiplik: başkasının grubunun eczanesi ya da doluluğu öteki kodlardan anlaşılmasın |
| 2 | Gruptaki öteki etkin siparişler aynı eczanenindir (oluşturma ve düzenleme) | grup "bir temsilci, bir eczane" demektir |
| 3 | Bir depoya gruptaki **en çok bir etkin sipariş** gider (oluşturma ve depo değiştiren düzenleme) | kart = sipariş; yanıtı kaybolan istekten doğacak ikinci siparişi sunucu da durdurur |
| 4 | Grupta en çok **5 etkin sipariş** olur (yalnız oluşturma) | 3. kuralla birlikte en çok 5 depo demektir (K-MD-3) |

- Reddedilen ya da iptal edilen siparişin yerine aynı depoya yenisi açılır ve sınırda yer kaplamaz.
- Deposu seçilmemiş taslak 3. kurala girmez, 4. kuralda sayılır.
- Gönderilmiş ya da onaylanmış siparişin deposuna ek ürün gerekirse temsilci yeni bir ön sipariş (yeni grup) açar.
- **Eşzamanlı istek:** kurallar önce okur, sonra yazar; grup indeksi tekil değildir. Aynı anda gelen k istek 2., 3. ve 4. kuralı en çok k−1 siparişle aşabilir;
  boş bir grupta 1. kural da böyle aşılabilir. Bu yüzden istemci oluşturmaları **sırayla** gönderir. Tekil kayıt eklenmez: görünürlük ve kiracı sınırı bu kurallara
  dayanmaz, onlar her okumada ayrıca uygulanır.
- **Aynı anahtarlı ikiz istek:** ikisi birlikte gelirse ikincisi birincinin siparişini "depo dolu" sanabilir. Çakışan sipariş aynı tekrar anahtarını taşıyorsa kural
  `pre_order_idempotency_in_progress` döner; kapı da saklı siparişi verir (`PreOrders/PreOrderIdempotencyGate.cs:28-56`).
- Başka kiracının grup kimliği bu kiracıda boş gruptur; varlığı belli edilmez.

### 4.3 Toplu uç neden yok

İstemci **mevcut** uçları sipariş başına çağırır. Toplu "N sipariş oluştur / gönder" ucu eklenmez:

1. Her siparişin sonucu ayrıdır (201, 400, 409, 422); `Response<T>` tek durum taşır.
2. Merkezi denetim başarılı komut başına kayıt yazar (`PreOrderIdempotencyGate.cs:11-15`); toplu komut N siparişi tek satıra indirir.
3. FU01'in tekrar anahtarı sipariş başına zaten çalışır; toplu uç ikinci bir tekrar kuralı isterdi.
4. Gateway ve mobil için yeni yol gerekmez.

Bedeli: 5 depo için oluşturma, imza ve gönderimde 15 kısa çağrı. Süre ölçülmedi.

### 4.4 Yarım kalan iş

**"Sonuç bilinmiyor"** şu yanıtlardır: ağ hatası (Web'de durum 0), 408, 429, 502, 503, 504. Web vekili süre aşımı dahil her gönderim hatasını 502 yapar
(`CrmGatewayProxy.cs:120-139`); CRM işi bitirmiş olabilir. Bu yanıtlar kesin hata sayılmaz.

**Oluşturma.** Her siparişin kendi `Idempotency-Key`'i vardır. İstemci oluşturmaları sırayla gönderir. Kesin sonuç gelene dek anahtarı ve gönderdiği **gövdeyi birebir** saklar.

| Durum | İstemci ne yapar |
|---|---|
| 201 | siparişi karta yazar, saklı isteği siler |
| sonuç bilinmiyor | **eski anahtar ve eski gövdeyle** yeniden sorar; kart bu arada değişmiş olsa bile. Kayıt oluşmuşsa sunucu onu döner (`Idempotency-Replayed: true`). Karttaki değişiklik, dönen siparişe `PUT` ile yazılır |
| 409 `pre_order_idempotency_in_progress` | kısa bekler, aynı anahtar ve gövdeyle yeniden sorar |
| 400 `pre_order_group_depot_taken` | grubu yeniden okur ve o deponun var olan siparişini gösterir. Taslaksa ve temsilci onaylarsa karttaki değişiklik ona `PUT` ile yazılır; kendiliğinden üzerine yazılmaz. Gönderilmişse yeni ön sipariş gerekir |
| öteki **kesin 4xx** = CRM'in `pre_order_…` kodlu 4xx yanıtı | kayıt oluşmamıştır; yalnız o kart hatasını gösterir. Düzeltilince **yeni** anahtar üretilir |
| 401, 403 ya da kodsuz 4xx | istek tekrar denetimine ulaşmamış olabilir: önceki sonucu kanıtlamaz. Saklı istek silinmez; oturum yenilenince önce o gönderilir |

- Yeni anahtar yalnız kesin bir 4xx'ten sonra üretilir. Sonuç bilinmiyorken üretilen yeni anahtar ikinci sipariş açardı.
- Web `groupId`'yi, anahtarları ve yanıtı bekleyen gövdeleri `sessionStorage`'da kiracı ve kullanıcıya bağlı saklar; adres ilk istekten **önce** grup adresine döner.
  Sayfa yenilenince ekran önce bekleyen istekleri sonuçlandırır, sonra grubu okur. Mobil aynısını cihaz deposunda yapar.
- Sunucunun depo kuralı (§4.2, sıra 3) ikinci korumadır; istemci kuralının yerine geçmez.

Oluşan kardeşler geri alınmaz: taslaktırlar, kimseye bir şey gitmemiştir.

**Gönderim.** Gönderimde tekrar anahtarı yoktur ve bu paket eklemez.

| Durum | İstemci ne yapar |
|---|---|
| 200 | kart kilitlenir, durumu gösterilir |
| 400 / 422 | sipariş taslak kalır, nedeni kartta yazar; ötekiler gönderilir (K-MD-2) |
| sonuç bilinmiyor | siparişi yeniden okur. Durum taslak değilse gönderilmiştir; taslaksa yeniden gönderir. Okuma da yanıtsızsa göndermez, "sonuç bilinmiyor" der |
| 409 `pre_order_stale_version` | yalnız o siparişi yeniden okur, özeti yeniler; içerik değiştiyse imza yeniden istenir (§4.5) |
| 409 `pre_order_not_editable`, `pre_order_invalid_transition` | sipariş artık taslak değildir: yeniden okur, kilitli gösterir (`PreOrderCommandHandlers.cs:912-917`) |
| 409 `pre_order_workflow_template_missing` | taslak kalır; "onay akışı hazır değil, yöneticinize bildirin" yazar, kendiliğinden yeniden denenmez (`PreOrders/PreOrderApprovalService.cs:91-95`) |

### 4.5 İmza

Karar (K-MD-1): **eczacı bir kez imzalar.** İmza alanının üstünde bütün siparişlerin özeti durur: depo, ürün, adet, MF ve fiyat biliniyorsa tutar.
İstemci aynı imza görüntüsünü ve imzalayan adını her siparişe mevcut imza ucuyla ayrı kaydeder. Belge üretimi değişmez.

- **İmza, özetin sonuna kadar inilmeden açılmaz.** Özet ekrana sığıyorsa koşul baştan sağlanmıştır. Özet değişirse koşul yeniden aranır.
- Kaydedilmemiş ya da özette görünmeyen sipariş imzalanmaz.
- **İmzadan sonra bir siparişin satırı, eczanesi ya da deposu değişirse yalnız onun imzası silinir.** Bugün kod satır ve eczaneye bakar, depoya bakmaz
  (`PreOrderCommandHandlers.cs:275-281`); DL-1 depo koşulunu ekler. Deposuz imzalanmış taslağa ilk kez depo seçmek de değişikliktir. Kural bütün ön siparişler için geçerlidir,
  çünkü gruplu taslak bugünkü formda da açılabilir.
- MOD-0168-FU02 DL-1 aynı kuralı (S-Y) daha geniş yazar. O önce birleştiyse DL-1 var olanı kullanır; sonra birleşirse depo koşulunu ikinci kez yazmaz, yalnız kendi
  distribütör koşulunu ekler. Olay adı ve yükü mevcut `signature-cleared` olayınınkidir.
- İmza sonradan eklenen siparişe kendiliğinden yazılmaz: eczacı o siparişi görmemiştir.
- Bir siparişte imza kaydı başarısız olursa ötekilerin imzası kalır. **Aynı çizimle tekrar yalnız** sonuç bilinmiyorken (§4.4) ve sipariş yeniden okununca içeriği eczacının
  gördüğüyle aynıysa yapılır. İmza yeniden okumada zaten varsa tekrar gönderilmez.
- 409'da sipariş başka yerde değişmiştir: çizim o sipariş için kullanılmaz, özet yenilenir ve **yeniden imza** istenir. Sunucu yalnız sürümü karşılaştırır, sürüm gelmezse onu da
  yapmaz (`PreOrderCommandHandlers.cs:919-922`); bu yüzden imza isteği her zaman `expectedVersion` taşır.
- **Bilinen sınır (DL-3'e kadar):** aynı imzanın birden çok siparişe basıldığı hiçbir ekranda yazmaz; belge yalnız kendi siparişini gösterir. DL-3'ün kardeş bölümü imzalayanın adını
  ve imza zamanını gösterir.

### 4.6 İskonto, bedelsiz ürün ve onay

- Sınırlar, MF ve onay gereği **her sipariş için ayrı** hesaplanır; bugünkü değerlendirme zaten sipariş başınadır (`PreOrders/PreOrderContext.cs:215-220`).
- Örnek: A deposundan 6, B deposundan 4 kutu alan eczane "10+2" kazanmaz; hiçbir sipariş 10 kutuya ulaşmamıştır.
- Bir siparişin sınırı aşması ötekini onaya göndermez.
- Ekran her kart için ayrı `preview` çağırır. Genel toplam yalnız adet için, ya da bütün kartlar aynı para birimindeyse tutar için gösterilir (AC-UI-2).

**Bölünen miktar — açık sahip sorusu (K-MD-7).** Miktar sınırı bir siparişin satırına bakar: onay sınırı aşılırsa sipariş yöneticiye gider, aşılamaz sınırda reddedilir
(`Pricing/Evaluation/PricingEvaluator.cs:140-153`). Aynı ürün üç depoya bölününce hiçbir sipariş sınıra ulaşmayabilir ve kiracı `auto-within-limits` kipindeyse üçü de yönetici
görmeden depoya gider (`PreOrderCommandHandlers.cs:478-510`). Varsayılan `always` kipinde her sipariş yöneticiye gider, ama toplam ona da görünmez; aşılamaz sınır iki kipte de
bölünerek geçilebilir.

*Bugün de mümkün mü?* **Evet; kodda okundu, çalıştırılmadı.** Gönderim yalnız kendi siparişinin satırlarını değerlendirir (`PreOrderCommandHandlers.cs:445`), aynı eczanenin öteki siparişlerini
okumaz. Temsilci bugün de üç ayrı ön siparişle aynı sonuca varabilir. Bu paket açığı doğurmaz, ama yolu kısaltır. Yanıt gelene dek davranış bugünküdür.

*Öneri ("evet" denirse):*

| Konu | Davranış |
|---|---|
| Ne ölçülür | gönderilen siparişteki her ürünün, gruptaki bütün etkin siparişlerdeki (taslaklar dahil) toplam adedi |
| Nasıl | aynı değerlendirme arayüzü toplam adetle ikinci kez çağrılır, yalnız miktar bulguları okunur; MOD-0156 formülü kopyalanmaz (AC-PRICE-2) |
| Sonuç | toplam, onay sınırını ya da aşılamaz sınırı geçerse kendiliğinden onay işlemez, sipariş yöneticiye gider. Siparişin **kendi** satırı aşılamaz sınırı geçerse bugünkü gibi reddedilir |
| Yönetici ne görür | onay nedeninde ürün, toplam ve sınır; DL-3'ün kardeş bölümünde görebildiği öteki siparişler |
| Temsilci ne görür | önizlemeye isteğe bağlı `groupId` eklenir; kart göndermeden önce "toplam adet onay gerektiriyor" der |
| Neyi çözmez | temsilcinin ayrı gruplarla ya da `groupId` göndermeyen istemciyle açtığı siparişleri. Onu eczane ve dönem bazlı bir kural çözer; bu MOD-0156 işidir |

*Dilim ve boyut:* yeni **DL-5** (yalnız "evet" denirse dilim tablosuna girer; bekler: DL-1). ~20 dosya, 8'i resx, ~400 satır, ~1 saat kod. Yöneticinin kardeşleri görmesi DL-3'tedir;
bu yüzden "evet" yanıtında yeni ekran DL-3 ve DL-5 birlikte canlıdayken açılır. Ölçütler o zaman AC olarak yazılır.

### 4.7 Taslak düzenleme

**Kart = sipariş.** Her etkin siparişin bir kartı vardır. Aynı deponun yeni satırları yalnız o deponun **taslağına** girer.

| İş | Nasıl |
|---|---|
| ürünü başka depoya taşı | önce hedef siparişe eklenir, başarılı olunca kaynaktan çıkarılır. Arada hata olursa ürün iki yerde görünür ve ekran bunu söyler; ürün kaybolmaz |
| aynı ürün hedef kartta zaten var | adetler kendiliğinden toplanmaz; ekran uyarır, temsilci düzeltir (bir siparişte aynı ürün iki satırda olamaz, `PreOrders/Validators/PreOrderValidators.cs:56-59`) |
| bir kartın **bütün** ürünleri yeni bir depoya geçti | o taslağın deposu `PUT` ile değişir; numara korunur, 5 sınırına takılmaz, imzası silinir |
| yeni depo | aynı `groupId` ile yeni oluşturma |
| deponun siparişi gönderilmiş ya da onaylanmış | o depo satırda seçilemez; "Bu depoya ek ürün için yeni ön sipariş açın." |
| deponun siparişi reddedilmiş | reddedilen kilitli kart kalır; aynı depoya yeni taslak açılabilir |
| kartta ürün kalmadı | onayla o taslak atılır (mevcut `discard`); numarası yeniden kullanılmaz |
| not ve teslim tarihi | kart başına: not o deponun e-postasına girer (`PreOrderNotifications.cs:140`) |
| eczaneyi değiştir | birden çok etkin kardeş varken kapalı; yeni ön sipariş açılır |
| ürünün deposu seçilmemiş | kaydedilmez, ekran hangi ürün olduğunu söyler |

Her istek o siparişin son `expectedVersion` değerini taşır. Kart, `can.edit` doğru değilse kilitlidir: gönderilmiş sipariş ya da ekibindeki temsilcinin grubunu açan yönetici
(`PreOrders/PreOrderContext.cs:130-132`). Kilitli kart ayrıntı sayfasına bağlanır.

### 4.8 Geri çekme ve iptal

Yalnız seçilen siparişi etkiler; "hepsini iptal et" yoktur. İptal e-postası yalnız o deponun ve eczanenin siparişine aittir (bugünkü davranış,
`PreOrderCommandHandlers.cs:645-696`). İptal onayında ekran "bu gruptaki öteki siparişler etkilenmez" der.

### 4.9 Liste, ayrıntı ve onay

- Listede her kardeş **ayrı satır** kalır; numara, durum, tutar, sıralama ve sayfalama bozulmaz. Satırları toplayan görünüm yok.
- Birden çok kardeş varsa numaranın yanında küçük işaret: "3 depo". Tıklayınca liste o gruba süzülür.
- Sayı, çağıranın görebildiği **etkin** siparişlerdir; 3. kural yüzünden depo sayısına eşittir (§4.2). Sayfa başına tek ek sorguyla bulunur.
- Ayrıntı ve onay ekranı "Birlikte açılan diğer siparişler" bölümünü gösterir: numara, depo, durum, imzalayanın adı, imza zamanı, bağlantı.
  Reddedilen ve iptal edilenler de durumuyla görünür. İmza bilgisi her kardeşin ayrıntı okumasından gelir (en çok birkaç okuma); liste satırına kişi adı eklenmez. Onaycı her siparişe ayrı karar verir.

### 4.10 Depo seçerken fiyat

| Dönem | Temsilci ne görür |
|---|---|
| MOD-0168-FU02 DL-2'den önce, ya da ayar `own-list` iken | fiyat şirketimizin listesinden gelir ve **her depoda aynıdır**. DL-2 bunu kartta gösterir |
| Ayar `seller-list` iken, DL-2 ile | kart önizlemeye `depotAccountId` gönderir; depo **seçildikten sonra** onun fiyatı ve para birimi görünür |
| DL-4 ile | depo **seçilirken** aday depoların fiyatı yan yana görünür |

DL-2 `depotAccountId`'yi ilk günden gönderir. Bugünkü önizleme girdisinde bu alan yoktur (`PreOrderModels.cs:18`) ve tanınmayan alan yok sayılır, bu yüzden
sıra bağı doğmaz.

DL-4 ucu: `POST /api/commercial/pre-orders/depot-prices`.

| Yön | İçerik |
|---|---|
| girdi | `pharmacyAccountId`, `skuIds` (en çok 50), `depotAccountIds` (en çok 20) |
| çıktı, depo başına | `depotAccountId`, `priceState`, `currency`, `items[]` (`skuId`, `unitPrice`, `vatRate`, `found`) |

- Fiyat, siparişin kullandığı çözümleyiciden gelir; ayrı hesap yazılmaz. Para birimleri karışınca "en ucuz" işareti ve sıralama gösterilmez.
- İskonto ve MF bu uçta yoktur; onları kartın önizlemesi gösterir.
- Stok bu yanıtta **yoktur**. İleride depo satırına eklemeli alan olarak gelebilir; bugün boş alan ya da yer tutucu konmaz.

### 4.11 Eski kayıtlar ve geri dönüş

`groupId` olmayan sipariş okunur, tek siparişlidir, bugünkü düzenleme formunda açılır. Veri taşıma yok.

1. **Ekran sorunu:** Web ayarı `FeatureFlags:EnablePreOrderMultiDepotForm` (yeni, kapalı başlar) kapatılır; "Yeni ön sipariş" bugünkü forma döner.
   Çok depolu ekranla açılmış taslaklar bugünkü formda tek tek düzenlenir ve gönderilir. Kod geri alınmaz.
2. **CRM'i eski sürüme alma:** ön sipariş eşlemeleri katıdır (`DependencyInjection.cs:1519-1600`); eski sürüm `GroupId` taşıyan siparişi okuyamaz. MOD-0168-FU02
   §4.5'in sırası geçerlidir: yazım durdurulur, yedek alınır, silme betiği çalışır, kalan alan sayısının 0 olduğu ölçülür, sonra eski sürüm açılır.
   Silinen yalnız kardeş bağıdır; siparişler, numaralar ve imzalar kalır.

### 4.12 Mobil sözleşme değişiklikleri — kapalı tablo

| No | Değişiklik | Tür | Dilim |
|---|---|---|---|
| M-1 | `POST /api/commercial/pre-orders` gövdesinde `groupId` (UUID) | isteğe bağlı girdi | DL-1 |
| M-2 | `PUT /api/commercial/pre-orders/{id}` gövdesinde `groupId`: yoksa korunur, farklıysa 400 | isteğe bağlı girdi | DL-1 |
| M-3 | sipariş ve liste satırı yanıtında `groupId` (boş olabilir) | eklemeli | DL-1 |
| M-4 | `GET /api/commercial/pre-orders?groupId=` ve aynı süzgeçle dışa aktarma ucu | isteğe bağlı süzgeç | DL-1 |
| M-5 | yeni kodlar: `pre_order_group_invalid`, `pre_order_group_pharmacy_mismatch`, `pre_order_group_depot_taken`, `pre_order_group_full` | yalnız `groupId` taşıyan siparişte | DL-1 |
| M-6 | liste satırında `groupCount` | eklemeli | DL-3 |
| M-7 | `POST /api/commercial/pre-orders/depot-prices` | yeni uç | DL-4 |
| M-8 | imzadan sonra depo ilk kez seçilir ya da değişirse imza silinir; gönderim 422 `pre_order_signature_required` alır | **davranış**, bütün ön siparişlerde (MOD-0168-FU02 M-8 ile aynı kural) | DL-1 |

`groupId` göndermeyen bugünkü mobil sürüm için tek değişiklik M-8'dir. Boş alan parmak izine girmez (`PreOrders/PreOrderIdempotency.cs:17-24`), bu yüzden eski
istemcinin saklı anahtarı aynı sonucu vermeye devam eder.

## 5. Repo Scope

| Yol | Dilim |
|---|---|
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Commercial/PreOrder.cs` | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Repositories/Commercial/IPreOrderRepositories.cs` | DL-1, DL-3 |
| `services/Diten.CrmService/src/Diten.CrmService.Persistence/DependencyInjection.cs` (eşleme, indeks) | DL-1 |
| `services/Diten.CrmService/src/Diten.CrmService.Persistence/Repositories/Commercial/PreOrderRepositories.cs` | DL-1, DL-3 |
| `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Commercial/PreOrders/` | DL-1, DL-3, DL-4 |
| `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/Commercial/PreOrderControllers.cs` | DL-1 (süzgeç), DL-4 (uç) |
| `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/Commercial/PreOrders/` | DL-1, DL-3, DL-4 |
| aynı klasörde `PreOrderFu01WithdrawTests.cs:411-436`: kapalı sözleşme testi yanıt alanlarını ve hata kodlarını birebir sayar; `GroupId` ve dört kod bilerek eklenir | DL-1 (DL-3'ün `groupCount`'u satır tipindedir, bu test onu saymaz) |
| `frontend/Diten.Web/Resources/Views/Commercial/CommercialRules*.resx` (8 dosya): `PreOrdersWebTests.cs:374` metinleri CRM kodlarıyla birebir karşılaştırır, kodla aynı dilimde gelir | DL-1 |
| `scripts/golive/` (geri dönüş betiği, yazılacak) | DL-1 |
| `frontend/Diten.Web/Controllers/Commercial/PreOrdersController.cs` | DL-2, DL-3, DL-4 |
| `frontend/Diten.Web/Views/Commercial/PreOrders/`, `frontend/Diten.Web/wwwroot/assets/js/Commercial/PreOrders/` | DL-2, DL-3, DL-4 |
| `frontend/Diten.Web/Resources/Views/Commercial/PreOrders/PreOrdersIndex*.resx` (8 dosya) | DL-2, DL-3, DL-4 |
| `frontend/Diten.Web/Services/Help/PageHelpCatalog.cs`, `frontend/Diten.Web/Resources/PageHelpResource*.resx` | DL-2 |
| `frontend/Diten.Web/appsettings.json` (ayar, kapalı) | DL-2 |
| `frontend/Diten.Web.Tests/Controllers/PreOrdersWebTests.cs`, `frontend/Diten.Web/tests/` (vitest) | DL-2, DL-3, DL-4 |

## 6. Protected Paths

`Features/Commercial/Pricing/**` (MOD-0156; yalnız tüketim), `Features/Account/**` (yalnız okuma), `gateway/**`, `services/Diten.Platform/**`,
`_Layout.cshtml`, `_LayoutTenantShell.cshtml`, `.antigravity/**`.

## 7. Dependencies

| Bağımlılık | Dilim | Durum |
|---|---|---|
| MOD-0168-FU01 (tekrar anahtarı, geri çekme, depo seçici) | hepsi | karşılandı: main'de |
| MOD-0168-FU02 DL-1 | hiçbiri | beklenmez; imza kuralının depo koşulu bu paketin DL-1'indedir (§4.5), hangisi önce birleşirse öteki uyar (§19) |
| MOD-0168-FU02 DL-2 (depoya göre fiyat) | DL-4 | kod yok; onun beklediği: MOD-0168-FU02 DL-1, MOD-0156-FU04 DL-1 ve DL-2 |
| MOD-0168-FU02 DL-3 (temsilcinin ülkesi) | DL-4 | kod yok; başka dilim beklemez. DL-2'nin canlıya açılmasıyla ilişkisi K-MD-6 |
| Sahip yanıtları | DL-1, DL-2 | altı karar 2026-12-28'de verildi (§18). K-MD-7 bekliyor: DL-1'in kodunu durdurmaz, yeni ekranın **açılmasını** durdurur |
| MOD-0168-FU01 FIX-a (yerel dal) | DL-1 | önce o birleşir (§19) |
| Mockup (K-MD-4) | DL-2 | çizim bekleniyor; brief: `execution/domains/commercial-suite/work-packs/mockups/multi-depot-pre-order/BRIEF-multi-depot-pre-order.md` (yeni) |
| Mobil ekip | — | DL-1 test ortamında olunca başlayabilir |
| Denetim izi | — | var, yol b — engel yok |

**`seller-list` kapısı:** MOD-0168-FU02 §7 kapıyı kendi formunun (DL-6) canlıda olmasına bağlar. Çok depolu ekran açıksa aynı koşul bu paketin **DL-4'ünü de**
kapsar: `priceState` ve `ruleState` metinleri bu ekrana orada gelir.

## 8. Runtime Constraints

- CRM 5061; Web ve mobil Gateway (5000) üzerinden.
- **Kiracı:** grup sorgusu `TenantId` ile sınırlıdır. Başka kiracının siparişi 404; başka kiracının grup kimliğiyle süzgeç boş liste.
- **Görünürlük:** grup kimliği ek hak vermez. Süzgeç, sayı ve kardeş bölümü bugünkü kapsam kuralından geçer
  (`PreOrders/Handlers/QueryHandlers/PreOrderQueryHandlers.cs:58-87`).
- **Ülke:** temsilci yalnız kendi ülkesinin depolarını görür. Kuralı MOD-0168-FU02 DL-3 yazar; bu ekran aynı depo aramasını kullandığı için kural geldiğinde
  ek iş gerekmeden uygulanır. Bu ekran bugünkü tek depolu ekrandan geniş bir liste göstermez.
- **Mimari kapı:** temsilciye dönen hiçbir yanıt ve hiçbir temsilci ekranı kampanya ya da strateji adı veya kimliği taşımaz.
- **Fail-closed:** fiyat, hesap ya da kural okunamazsa bugünkü 503; kart "fiyat alınamadı" der, eski fiyatı güncelmiş gibi göstermez.
- Durum makinesi, soft delete ve görev ayrılığı aynen.

## 9. Layout & Shell Contract

`shell: tenant`. Yeni görünüm `Group.cshtml` (yazılacak) `Layout = "_LayoutTenantShell"` atamasını açıkça yapar. `Create.cshtml` aynı atamayı korur ve ayar
açıkken çok depolu formu, kapalıyken bugünkü formu çizer. UAS-001: izin yoksa sayfa iskeleti çizilmez, `_AccessDenied` gösterilir.

## 10. Backend File Convention

Ön sipariş özelliğinin düzeni korunur: `Commands/`, `Queries/`, `Handlers/CommandHandlers/`, `Handlers/QueryHandlers/`. Yeni komut yok.

| Dosya | Dilim |
|---|---|
| `PreOrders/PreOrderGroupRules.cs` (yeni): §4.2'nin tek yeri; oluşturma ve düzenleme aynısını çağırır | DL-1 |
| `PreOrders/Queries/GetPreOrderDepotPricesQuery.cs` (yeni) | DL-4 |
| `PreOrders/Handlers/QueryHandlers/GetPreOrderDepotPricesHandler.cs` (yeni) | DL-4 |

Handler ve doğrulayıcı adında `Command` / `Query` soneki yok. `Response<T>` aynen.

## 11. Frontend File Contract

| Ekran | Değişiklik | Dilim |
|---|---|---|
| `_GroupForm.cshtml`, `Group.cshtml`, `group-form.js`, `group-core.js` (yeni) | çok depolu form; `group-core.js` ekrandan bağımsız kuralları taşır (karta ayırma, engeller, tekrar kararı) ve test edilir | DL-2 |
| `Create.cshtml` | ayara göre yeni ya da bugünkü form | DL-2 |
| `_Form.cshtml`, `form.js`, `Edit.cshtml` | değişmez; tek sipariş düzenlemesi | — |
| `PreOrdersController.cs` | yeni sayfa yolu `/Commercial/PreOrders/Group/{groupId}` (`read` **ve** `create` izni); vekil `Idempotency-Key` başlığını iletir (bugün iletmiyor; `CrmGatewayProxy.cs:36-37` başlık kabul ediyor); `groupId` süzgeci | DL-2 |
| `_DataTable.cshtml`, `index.js`, `PreOrdersController.cs` satır alanları | işaret ve süzgeç; BL-440 dokunma protokolü uygulanır | DL-3 |
| `Details.cshtml`, `Approve.cshtml`, `details.js`, `approve.js` | "Birlikte açılan diğer siparişler" | DL-3 |
| `group-form.js` (yeni, DL-2'den) | depo seçerken fiyat karşılaştırması; `priceState` ve `ruleState` metni | DL-4 |

**Formun akışı**

1. Eczane seçilir. Ziyaretten gelindiyse `visitId` bütün siparişlere yazılır.
2. Ürün satırında adet, MF, iskonto ve **depo** girilir. Son seçilen depo sonraki satıra önerilir, değiştirilebilir.
3. Ekran satırları depoya göre kartlara ayırır (kart = sipariş, §4.7): depo, ürünler, önizleme sonucu, onay gerekip gerekmediği, teslim tarihi, not.
4. "Kaydet" yeni kartları **sırayla** oluşturur, değişenleri günceller, değişmeyene istek göndermez. Adres ilk istekten önce `/Commercial/PreOrders/Group/{groupId}` olur; sayfa yenilense de iş kaybolmaz (§4.4).
5. Eczacı özetin sonuna kadar iner ve altına imzalar (§4.5).
6. "Hepsini gönder" siparişleri sırayla gönderir; sonuç kart kart yazılır. Düğme, **gönderilebilir en az bir kart** varken açıktır;
   gönderilemeyen kart (kaydedilmemiş, imzasız, aşılamaz sınırı aşan) taslak kalır ve nedeni kartında yazar. Hiç gönderilebilir kart yoksa düğme kapalıdır ve nedenleri altında yazar.
   Kart başına ayrı "Gönder" de vardır.

**Grup sayfasının okuması.** Liste satırı ürün taşımaz, yalnız satır sayısı verir (`PreOrders/PreOrderModels.cs:58-62`). Sayfa önce `?groupId=` ile kimlikleri alır, sonra **her sipariş için ayrı**
`GET /pre-orders/{id}` okur. İptal edilen sipariş kart olmaz. Bir okuma başarısızsa o kart "yüklenemedi" der, grup eksik değilmiş gibi gösterilmez ve "Hepsini gönder" kapalı kalır.

Geniş ekranda kartlar yan yana, telefonda alt alta. `.diten-field`, `--bs-primary`, `window.showConfirm`; Arapçada sağdan sola.
Metinler 7 dil + nötr = 8 resx; kodda sabit metin yok.

## 12. Validation Rules

| Alan | Kural | Yanıt |
|---|---|---|
| `groupId` (biçimi bozuk) | UUID | çerçevenin kendi 400 yanıtı, **ön sipariş kodu taşımaz**: istek işleyiciye ulaşmaz (`CustomBaseController.cs:7`) |
| `groupId` (oluşturma) | yok ya da boş olmayan UUID; grupta sipariş varsa hepsi çağıranın. **İlk denetim budur** | 400 `pre_order_group_invalid`; "sizin değil" ile boş UUID aynı gövde |
| `groupId` (düzenleme) | yok ya da saklı değerle aynı | 400 `pre_order_group_invalid` |
| `pharmacyAccountId` (grupta) | öteki etkin siparişlerle aynı eczane | 400 `pre_order_group_pharmacy_mismatch` |
| `depotAccountId` (grupta) | o depoya gruptaki başka etkin sipariş yok | 400 `pre_order_group_depot_taken` |
| grup büyüklüğü (oluşturma) | en çok 5 etkin sipariş | 400 `pre_order_group_full` |
| `groupId` (liste süzgeci) | UUID | çerçevenin 400 yanıtı |
| satır sayısı | sipariş başına 1–50 (mevcut) | 400 (mevcut) |
| depo | taslakta isteğe bağlı, gönderimde zorunlu (mevcut); çok depolu ekran her ürün için ister | 400 (mevcut) |
| `skuIds`, `depotAccountIds` (DL-4) | 1–50, 1–20; bu kiracının deposu ve temsilcinin ülkesinde | 400; depoda `pre_order_depot_invalid` |

## 13. Failure Path to Verify

| Yol | Beklenen |
|---|---|
| üç siparişten ikincisi 400 alıyor | birinci ve üçüncü oluşur; ikinci kart hatasını gösterir, düzeltilip aynı gruba oluşturulur |
| oluşturma yanıtı kayboldu (0, 502, 503, 504) | aynı anahtar ve gövdeyle tekrar aynı siparişi döner; grupta tek kayıt vardır |
| oluşturma yanıtı kayboldu, kart **sonra değişti** | önce eski anahtar ve eski gövde gider; değişiklik dönen siparişe `PUT` ile yazılır; depoya tek sipariş vardır |
| oluşturma 502 aldı, tekrarı 401 aldı | yeni anahtar üretilmez; oturum açılınca eski istek sorulur |
| yanıt beklerken sayfa yenilendi | bekleyen istek aynı anahtarla sonuçlanır, sonra grup okunur |
| istemci hatası: aynı depoya yeni anahtarla ikinci oluşturma | 400 `pre_order_group_depot_taken`; ekran var olan taslağı gösterir |
| aynı anahtarlı iki istek aynı anda | ikisi de aynı siparişi alır; `depot_taken` dönmez |
| düzenlemede depo, kardeşin deposuna çevriliyor | 400 `pre_order_group_depot_taken`; taslak ve imzası değişmez |
| reddedilen siparişin deposuna yenisi, grupta 4 etkin sipariş daha var | oluşur; reddedilen sayılmaz |
| imzadan sonra bugünkü formda depo değişti | imza silinir, olay yazılır; gönderim 422 |
| imza 409 aldı | aynı çizim gönderilmez; özet yenilenir, o sipariş yeniden imzalanır |
| gönderim 502 aldı, CRM bitirmişti | yeniden okuma siparişin gittiğini gösterir; ikinci gönderim yok |
| onay akışı şablonu yok | o sipariş 409 ile taslak kalır, neden yazar |
| grup 5'te doluyken son siparişin tekrarı | aynı sipariş döner, `pre_order_group_full` değil: tekrar okuması komuttan önce çalışır |
| aynı anahtar, farklı `groupId` | 422 `pre_order_idempotency_key_reused` (mevcut) |
| üç siparişten birinin deposunun e-postası yok | ikisi gönderilir; o sipariş 422 ile taslak kalır |
| birinin iskontosu sert sınırı aşıyor | yalnız o 422 alır; ötekilerin sonucu değişmez |
| biri kendiliğinden onaylanır, öteki onaya gider | iki kart iki ayrı durum gösterir |
| gönderim 422 `pre_order_signature_required` | yalnız o sipariş yeniden okunur, imza yalnız onun için istenir |
| ürün taşınırken kaynak güncellenemedi | ürün iki kartta görünür, ekran uyarır |
| kardeşlerden biri başka cihazda değişti | yalnız o kart 409 alır ve yenilenir |
| gruba başka eczaneyle sipariş ekleniyor | 400 `pre_order_group_pharmacy_mismatch`; numara harcanmaz |
| başka temsilcinin grup kimliği; grubu dolu ya da başka eczanenin | yine 400 `pre_order_group_invalid`; ayrıntı verilmez |
| yönetici, ekibindeki temsilcinin grubunu açtı | kartlar kilitli; düzenleme, imza ve gönderim düğmesi yok |
| `create` var, `read` yok | grup sayfası açılmaz, erişim yok kartı |
| başka kiracının grup kimliği | süzgeçte boş liste; oluşturmada yeni grup gibi |
| kardeşlerden biri iptal edildi | ötekilerin durumu, onayı ve e-postası değişmez |
| yönetici grubun yalnız bir kısmını görebiliyor | sayı ve liste yalnız gördüklerini içerir |
| ayar kapatıldı, gruplu taslaklar var | bugünkü formda tek tek açılır, düzenlenir, gönderilir |
| yetkisiz | 403 |

## 14. Authorization Convention

Yeni izin anahtarı yok. Aktör `tenant_user`; PKS-001 (`PreOrders/PreOrderPermissions.cs:7-15`).

| İş | Anahtar |
|---|---|
| oluşturma, düzenleme, imza, depo fiyatları | `commercial.pre-orders.create` |
| grup sayfası (kayıtlı grubu açma) | `commercial.pre-orders.read` **ve** `commercial.pre-orders.create`: liste ve ayrıntı okuması `read` ister (`PreOrderControllers.cs:31-32`, `:91-92`) |
| gönderme | `commercial.pre-orders.submit` |
| grup süzgeci, kardeş bölümü | `commercial.pre-orders.read` |
| iptal, onay | `commercial.pre-orders.cancel`, `commercial.pre-orders.approve` (aynen) |

## 15. Gateway / API Routing Decision

Gateway değişikliği **gereksiz**: `/api/commercial/pre-orders` ve `/api/commercial/pre-orders/{everything}` rotaları GET ve POST ile var
(`ocelot.json:3831-3891`); DL-4'ün ucu ikincisine girer. `integration-agent` işi yok.

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Aynı `groupId` ile üç ayrı depoya oluşturulan üç sipariş üç ayrı numara, tek depo ve kendi satırlarını taşır (S-1).
- [ ] AC-2 (zorunlu) — `groupId` göndermeyen istemcinin oluşturma, düzenleme, kopyalama ve gönderme istekleri aynen çalışır; önceki sürümde saklanmış tekrar anahtarı aynı siparişi döner. Tek istisna AC-33'tür (S-2).
- [ ] AC-3 (zorunlu) — `groupId` düzenlemeyle değişmez: gelmezse korunur, farklı gelirse 400 (S-3).
- [ ] AC-4 (zorunlu) — Başka temsilcinin grubuna sipariş eklenemez; grup dolu, başka eczanenin ya da aynı deponun olsa da yanıt boş UUID'ninkiyle aynı gövdedir (S-4).
- [ ] AC-5 (zorunlu) — Grupta farklı eczane oluşturmada ve düzenlemede reddedilir; reddedilen istek numara harcamaz (S-5).
- [ ] AC-6 (zorunlu) — Altıncı etkin sipariş 400 `pre_order_group_full` alır; iptal edilen ve reddedilen sayılmaz: 5 siparişten biri reddedilince aynı depoya yenisi açılır (S-6).
- [ ] AC-7 (zorunlu) — Dolu grupta son siparişin tekrar isteği aynı siparişi döner; aynı anahtarlı eşzamanlı iki istek de aynı siparişi alır, `pre_order_group_depot_taken` almaz (S-7).
- [ ] AC-8 (zorunlu) — `?groupId=` yalnız çağıranın kiracısındaki ve görebildiği siparişleri döner; başka kiracının siparişi kimliğiyle 404, grup kimliğiyle boş listedir (gerçek Mongo ile) (S-8).
- [ ] AC-9 (zorunlu) — Kopyalanan sipariş grup kimliği taşımaz (S-9).
- [ ] AC-10 (zorunlu) — Bir kardeşin iptali, geri çekilmesi ya da reddi ötekilerin durumunu, onayını ve e-postasını değiştirmez (S-10).
- [ ] AC-11 (zorunlu) — Boş `GroupId` belgeye yazılmaz; dolu değer aynen okunur; geri dönüş betiğinden sonra hiçbir belgede alan yoktur ve siparişin geri kalanı aynıdır (gerçek Mongo ile) (S-11).
- [ ] AC-12 (zorunlu) — Sipariş, satır, önizleme, seçici ve depo fiyatı yanıtlarının tiplerinde adı kampanya ya da strateji taşıyan alan yoktur; yeni tip eklenince de ölçülür (S-12).
- [ ] AC-13 (zorunlu) — Dört yeni hata kodunun metni 8 resx dosyasında vardır (S-13).
- [ ] AC-14 (zorunlu) — Çok depolu form üç ürünü seçilen üç depoya göre üç karta ayırır; aynı depodaki ürünler o deponun tek taslağına girer; gönderilmiş siparişin deposu satırda seçilemez (S-14).
- [ ] AC-15 (zorunlu) — Web her oluşturma isteğinde siparişe özgü `Idempotency-Key` gönderir ve vekil onu CRM'e iletir; sonuç bilinmiyorken (0, 502, 503, 504) kart değişse de önce eski anahtar ve eski gövde gider, değişiklik `PUT` ile yazılır; yeni anahtar yalnız kesin 4xx'ten sonra üretilir; sayfa yenilenince anahtar, gövde ve `groupId` korunur (S-15).
- [ ] AC-16 (zorunlu) — Bir oluşturma hata alınca ötekiler oluşur; yeniden "Kaydet" yalnız eksik ya da değişen siparişi gönderir (S-16).
- [ ] AC-17 (zorunlu) — Tek imza çizimi, özette görünen her siparişe ayrı kaydedilir; özette olmayan ya da kaydedilmemiş siparişe kaydedilmez; özetin sonuna inilmeden imza alanı açılmaz (S-17).
- [ ] AC-18 (zorunlu) — İmzadan sonra bir siparişin satırı ya da deposu değişince yalnız onun imzası istenir; imza kaydı 409 alınca aynı çizim yeniden gönderilmez, özet yenilenip yeniden imza istenir (S-18).
- [ ] AC-19 (zorunlu) — "Hepsini gönder"de hata alan sipariş nedeniyle taslak kalır, ötekiler gider; sonucu bilinmeyen (502 dahil) gönderimden sonra ekran siparişi yeniden okur ve gitmiş siparişi ikinci kez göndermez; 409 koduna göre §4.4'teki yolu izler (S-19).
- [ ] AC-20 (zorunlu) — Her kart kendi önizlemesinin kipini, para birimini, iskonto sınırını ve onay gereğini gösterir; farklı para birimleri toplanmaz (S-20).
- [ ] AC-21 (zorunlu) — Ürün başka depoya taşınırken ikinci istek hata alırsa ürün kaybolmaz ve ekran uyarır (S-21).
- [ ] AC-22 (zorunlu) — Sayfa yenilenince grup adresi bütün kardeşleri açar: her siparişin ürünleri ayrıntı okumasından gelir, taslaklar düzenlenir, `can.edit` yanlış olan (gönderilmiş ya da başkasının) kart kilitlidir; bir okuma başarısızsa ekran bunu söyler (S-22).
- [ ] AC-23 (zorunlu) — Ayar yokken ya da `false` iken "Yeni ön sipariş" bugünkü formu açar; gruplu taslak bugünkü formda düzenlenip gönderilir (S-23).
- [ ] AC-24 (zorunlu) — Çok depolu ekranın metinleri 7 dilde ve nötr dosyada, yardımı 7 dilde vardır; Arapçada kartlar ve imza alanı sağdan sola doğru görünür (görsel kanıt) (S-24).
- [ ] AC-25 (zorunlu) — Depo araması tek depolu formla aynı Web ucunu kullanır (S-25).
- [ ] AC-26 (zorunlu) — Listede kardeşler ayrı satırdır; işaret yalnız birden çok görünür kardeşte çıkar ve çağıranın göremediği siparişi saymaz; toplam, sıralama ve dışa aktarma sütunları aynı kalır; gruba süzülmüş liste dışa aktarılınca yalnız o grup çıkar (S-26).
- [ ] AC-27 (zorunlu) — Sayfadaki kardeş sayıları tek ek sorguyla bulunur (S-27).
- [ ] AC-28 (zorunlu) — Ayrıntı ve onay ekranı yalnız görülebilen kardeşleri imzalayan adı ve imza zamanıyla listeler; onay kararı yalnız açık siparişe yazılır (S-28).
- [ ] AC-29 (zorunlu) — Depo fiyatı ucu, aynı depo ve ürün için önizlemenin verdiği birim fiyat, para birimi ve `priceState` değerini verir (S-29).
- [ ] AC-30 (zorunlu) — Depo fiyatı ucu başka kiracının ya da başka ülkenin deposunda 400 döner; gövde var olmayan deponunkiyle aynıdır (S-30).
- [ ] AC-31 (zorunlu) — Karşılaştırma farklı para birimlerinde sıralama ya da "en ucuz" işareti göstermez; listesi olmayan depoda "fiyat listesi yok" yazar (S-31).
- [ ] AC-32 (zorunlu) — Bir grupta depo başına tek etkin sipariş olur: aynı depoya ikinci oluşturma ve depoyu kardeşinkine çeviren düzenleme 400 `pre_order_group_depot_taken` alır, kayıt ve numara değişmez; ilk sipariş reddedilmiş ya da iptal edilmişse oluşturma geçer (S-32).
- [ ] AC-33 (zorunlu) — İmzadan sonra depo ilk kez seçilince ya da değişince, gruplu olsun olmasın, imza silinir, `signature-cleared` olayı yazılır ve gönderim 422 alır; depo aynıysa imza kalır (S-33).
- [ ] AC-34 (zorunlu) — "Hepsini gönder" gönderilebilir en az bir kart varken açıktır ve yalnız gönderilebilenleri gönderir; hiç yoksa kapalıdır ve nedenleri yazar (S-34).

## 17. Test Expectations

Her sabotaj üretim kodunda yapılır, ilgili test kırmızı görülür, sabotaj geri alınır. Kanıt kaydına ikisi de yazılır.

| No | Sabotaj (üretim kodunda) | Kırmızıya dönen test |
|---|---|---|
| S-1 | Sabotaj: numarayı grubun ilk siparişinden al | AC-1 |
| S-2 | Sabotaj: boş `groupId`'yi parmak izine kat | AC-2 |
| S-3 | Sabotaj: düzenlemede gelen değeri yaz; ayrı koşuda gelmeyince sil | AC-3 |
| S-4 | Sabotaj: grubun sahibini denetleme; ayrı koşuda sahipliği doluluk ve eczaneden sonra denetle | AC-4 |
| S-5 | Sabotaj: eczane denetimini yalnız oluşturmada yap; ayrı koşuda numaradan sonra çalıştır | AC-5 |
| S-6 | Sabotaj: iptal edileni say; ayrı koşuda reddedileni say; ayrı koşuda sınırı kaldır | AC-6 |
| S-7 | Sabotaj: grup denetimini tekrar okumasından önce çalıştır; ayrı koşuda aynı anahtarlı ikizi "depo dolu" say | AC-7 |
| S-8 | Sabotaj: grup sorgusundan kiracı süzgecini çıkar; ayrı koşuda görünürlük süzgecini | AC-8 |
| S-9 | Sabotaj: kopyaya grup kimliğini taşı | AC-9 |
| S-10 | Sabotaj: iptali grubun tamamına uygula; ayrı koşuda geri çekmeyi; ayrı koşuda reddi | AC-10 |
| S-11 | Sabotaj: boş alanı yazdır; ayrı koşuda betiği yalnız taslaklara uygula | AC-11 |
| S-12 | Sabotaj: satır yanıtına `campaignId` alanı ekle | AC-12 |
| S-13 | Sabotaj: bir kodun Rusça metnini sil | AC-13 |
| S-14 | Sabotaj: her satırı ayrı siparişe koy; ayrı koşuda gönderilmiş siparişin deposunu seçilebilir bırak | AC-14 |
| S-15 | Sabotaj: vekilde başlığı düşür; ayrı koşuda kart değişince yeni anahtar üret; ayrı koşuda 502'yi, ayrı koşuda 401'i kesin hata say; ayrı koşuda yenilemede anahtarı unut | AC-15 |
| S-16 | Sabotaj: ilk hatada döngüden çık; ayrı koşuda yeniden "Kaydet"te değişmeyen siparişi de gönder | AC-16 |
| S-17 | Sabotaj: imzayı yalnız ilk siparişe kaydet; ayrı koşuda özette olmayana da; ayrı koşuda kaydırma koşulunu kaldır | AC-17 |
| S-18 | Sabotaj: bir imza silinince hepsini imzasız say; ayrı koşuda 409'da aynı çizimi yeni sürümle gönder | AC-18 |
| S-19 | Sabotaj: ilk hatada dur; ayrı koşuda 502 alan gönderimi okumadan yeniden gönder; ayrı koşuda bütün 409'ları "sürüm eski" say | AC-19 |
| S-20 | Sabotaj: kipi ve para birimini ilk karttan al; ayrı koşuda iskonto sınırını; ayrı koşuda onay gereğini; ayrı koşuda farklı para birimlerini topla | AC-20 |
| S-21 | Sabotaj: önce kaynaktan çıkar, sonra hedefe ekle | AC-21 |
| S-22 | Sabotaj: gönderilmiş kardeşi düzenlenebilir çiz; ayrı koşuda başkasının taslağını; ayrı koşuda başarısız okumayı sessiz geç | AC-22 |
| S-23 | Sabotaj: ayarın varsayılanını açık yap; ayrı koşuda `groupId` taşımayan düzenlemeyi gruplu taslakta reddet | AC-23 |
| S-24 | Sabotaj: Arapça dosyadan bir anahtarı sil | AC-24 |
| S-25 | Sabotaj: depo aramasını başka uca bağla | AC-25 |
| S-26 | Sabotaj: sayıyı görünürlük süzgeci olmadan hesapla; ayrı koşuda grup süzgecini dışa aktarmaya geçirme | AC-26 |
| S-27 | Sabotaj: sayıyı satır başına sorgula | AC-27 |
| S-28 | Sabotaj: kararı bütün kardeşlere gönder; ayrı koşuda görünmeyen kardeşi listele; ayrı koşuda imzalayanı gösterme | AC-28 |
| S-29 | Sabotaj: şirketimizin listesini kullan | AC-29 |
| S-30 | Sabotaj: ülke denetimini atla; ayrı koşuda kiracı süzgecini | AC-30 |
| S-31 | Sabotaj: tutarları para birimine bakmadan sırala | AC-31 |
| S-32 | Sabotaj: depo kuralını yalnız oluşturmada uygula; ayrı koşuda reddedileni etkin say; ayrı koşuda kuralı kaldır | AC-32 |
| S-33 | Sabotaj: depo koşulunu kaldır; ayrı koşuda ilk seçimi değişiklik sayma; ayrı koşuda yalnız gruplu siparişte uygula | AC-33 |
| S-34 | Sabotaj: bir kart engelliyken düğmeyi kapat; ayrı koşuda engelli kartı da gönder | AC-34 |

**Nerede:** kural, sözleşme ve gerçek Mongo testleri CRM test projesinde; vekil ve metin testleri `PreOrdersWebTests.cs`'te; ekran kuralları `group-core.js` (yeni) için
vitest'te (`web-js-tests` iş akışı). Yalnız ekran kopyasını ölçen test kanıt sayılmaz.

**Canlıya yakın deneme:** iki farklı depoyla iki sipariş → bir imza → hepsini gönder → iki ayrı depo e-postası, iki ayrı onay satırı; birinin iptali ötekini değiştirmez.

## 18. Ready-for-dev Checklist

- [x] Künye, düzen, doğrulama, hata yolu, yetki, Gateway, denetim bölümleri yazılı.
- [x] Tur gerekiyor mu: tur yok (UXH-001).
- [x] Kayıt defteri satırı var (`draft`).
- [x] Sahip kararları K-MD-1, K-MD-2, K-MD-4, K-MD-5, K-MD-6 (2026-12-28).
- [x] Sahip kararı K-MD-3: en çok 5 depo (2026-12-28).
- [ ] Mockup kabulü (DL-2).
- [ ] Sahip yanıtı K-MD-7 (bölünen miktar).
- [ ] CT-APR-02 bağımsız inceleme (tur 1: KOŞULLU, 15 bulgu revizyon 2'de işlendi; tur 2 bekliyor).
- [ ] `ready-for-dev` sahip kararı.
- [ ] Aynı SHA'ya CT-APR-01 onay satırı ve ayrı kod izni.

### Sahip kararları

| No | Soru | Öneri | Günlük örnek | Durum |
|---|---|---|---|---|
| K-MD-1 | Eczacı bütün siparişler için bir kez mi imzalasın, her sipariş için ayrı ayrı mı? | **Bir kez.** İmzanın üstünde bütün siparişler görünür; imza her siparişin belgesine ayrı basılır. Sonradan değişen sipariş yeniden imza ister | Eczacı üç depoya giden siparişi tek sayfada görür, tek imza atar; üç depo da imzalı belge alır | **karar:** bir kez — Beste, 2026-12-28 |
| K-MD-2 | Siparişlerden biri gönderilemezse ötekiler gitsin mi? | **Gitsin.** Gidemeyen taslak kalır, nedeni yazar | Üç depodan birinin e-postası kayıtlı değil: ikisi hemen gider, üçüncüsü e-posta tamamlanınca gönderilir | **karar:** gitsin — Beste, 2026-12-28 |
| K-MD-3 | Bir seferde en çok kaç depo? | **5.** Sonradan artırmak küçük iştir | Eczane ürünlerini altı depoya bölmek isterse temsilci altıncısı için ikinci bir ön sipariş açar | **karar:** 5 depo — Beste, 2026-12-28 |
| K-MD-4 | Yeni ekran için önce çizim (mockup) hazırlansın mı? | **Beklenmesin.** Ekran bugünkü formun kartlarından kurulur; ilk hâli test ortamında gösterilir, düzeltme oradan alınır | Çizim beklenirse 10 Ocak zorlaşır; CRM tarafı (DL-1) çizimi beklemez | **karar:** önce mockup — Beste, 2026-12-28 («mockup yaptıralım bir tane»); DL-2 mockup'ı bekler, DL-1 beklemez |
| K-MD-5 | Eczaneye sipariş başına ayrı kopya e-postası gitmesi uygun mu? | **Uygun.** Her e-posta bir deponun belgesidir; birleştirmek ayrı iştir | Üç depoya sipariş veren eczane üç e-posta alır, her birinde bir deponun siparişi vardır | **karar:** uygun — Beste, 2026-12-28 |
| K-MD-6 | Yeni ekran, "yalnız kendi ülkesinin depoları" kuralı (MOD-0168-FU02 DL-3) canlıya çıkmadan açılsın mı? | **Açılsın**, DL-3 de öne alınsın. Ekran bugünküyle aynı depo aramasını kullanır, kural gelince kendiliğinden daralır. "Hayır" denirse 10 Ocak, DL-3'e ve depo ülkelerinin tamamlanmasına bağlanır | Temsilci depo ararken bugün hangi listeyi görüyorsa yeni ekranda da onu görür | **karar:** açılsın — Beste, 2026-12-28 |
| K-MD-7 | Temsilci aynı ürünü birkaç depoya bölünce, adet sınırı siparişlerin **toplamına** da bakılsın mı? | **Bakılsın.** Toplam sınırı geçerse sipariş kendiliğinden onaylanmaz, yöneticiye gider; yönetici öteki siparişleri görür. Bedeli: küçük bir ek dilim (~1 saat kod) ve DL-3'ün de aynı anda canlıda olması (§4.6) | Yönetici onayı 100 kutunun üstünde aranıyor. Temsilci üç depoya 60'ar kutu yazıyor, toplam 180. Kendiliğinden onay açık bir şirkette bugün üçü de onaysız gider; öneriyle üçü de yöneticiye düşer. Her siparişin zaten yöneticiye gittiği şirkette fark, yöneticinin toplamı görmesidir | sahip yanıtı bekliyor |

### CT kararları

| Karar | Kaynak | Pakette |
|---|---|---|
| Grupta depo başına en çok bir etkin sipariş; etkin = iptal edilmemiş ve reddedilmemiş; en çok 5 etkin sipariş; ikinci sipariş 400 `pre_order_group_depot_taken` | CT kararı, 2026-12-28 (F-3, F-4) | §4.2, AC-6, AC-32 |
| Kart = sipariş; gönderilmiş siparişin deposuna ek ürün için yeni ön sipariş | CT kararı, 2026-12-28 (F-4) | §4.7, AC-14, AC-22 |
| Sonuç bilinmiyorsa önce eski anahtar ve eski gövde; depo kuralı ikinci korumadır | CT kararı, 2026-12-28 (F-1, F-2) | §4.4, AC-15 |
| Oluşturmalar sırayla; tekil kayıt eklenmez | CT kararı, 2026-12-28 (F-9) | §4.2 |
| Depo değişince imzanın silinmesi DL-1'de | CT kararı, 2026-12-28 (F-6) | §4.5, AC-33 |
| Birleşme sırası: önce MOD-0168-FU01 FIX-a | CT kararı, 2026-12-28 (F-8) | §19 |
| İmzalayan adı ve imza zamanı DL-3'ün kardeş bölümünde; o güne dek bilinen sınır | CT kararı, 2026-12-28 (F-12) | §4.5, §4.9, AC-28 |
| "Hepsini gönder" gönderilebilir en az bir kart varken açık; imza özetin sonuna inilince açılır | CT kararı, 2026-12-28 (F-14) | §4.5, §11, AC-17, AC-34 |

### Bulgu → nerede kapandı

**Tur 1 (b7b654e8), revizyon 2:**

| Bulgu | Nerede |
|---|---|
| F-1 kart değişince çift sipariş | §4.4, §13, AC-15, AC-32, Mobil notu 3 |
| F-2 502, 503, 504 ve 409 ayrımı | §4.4, §13, AC-15, AC-19 |
| F-3 depo mu sipariş mi sayılır | §4.2, §12, AC-6, AC-32 |
| F-4 aynı depoda iki sipariş | §4.2, §4.7, AC-14, AC-22 |
| F-5 bölme ile miktar sınırı | K-MD-7, §4.6 — **sahip yanıtı bekliyor** |
| F-6 depo değişince imza | §4.5, §4.12 M-8, AC-33 |
| F-7 imza tekrarında 409 | §4.5, §13, AC-18, Mobil notu 5 |
| F-8 FIX-a ve dosya temasları | §5, §7, §19 |
| F-9 eşzamanlı istek | §4.2, §11, Mobil notu 2 |
| F-10 bozuk UUID ve denetim sırası | §4.2, §12, AC-4 |
| F-11 mobil hata tablosu | Mobil notu, hata tablosu |
| F-12 tek imzanın izi | §4.5, §4.9, AC-28 |
| F-13 zayıf sabotajlar | S-10, S-16, S-20, S-23, S-28 |
| F-14 brief farkları | §4.5, §11, AC-17, AC-34; brief 2, 3.A–C, 4 ve 7 |
| F-15 grup sayfasının okuması | §11, §14, AC-22, Mobil notu 7 |

### Verilmiş kararlar (sahip ve toplantı, 2026-12-21 sonrası; yeniden sorulmaz)

| Karar | Pakette |
|---|---|
| Depo ürün başına seçilir; eczane bir depoya bağlı değildir | §11, AC-14 |
| Her depoya ayrı sipariş, numara, onay ve e-posta | §4.3, AC-1, AC-10 |
| Fiyat depo seçilirken görünür | §4.10, AC-20, AC-29 |
| Depo stoku bu kapsamda değil | §4.10, §20 |
| Temsilci yalnız kendi ülkesinin depolarını görür | §8, AC-25, AC-30 |
| Temsilci kampanya ya da strateji görmez | §8, AC-12 |

## 19. Implementation Notes

- **Plan satırı verilmedi.** Paket istenirken plan yetenek kimliği ve plan MVP'si iletilmedi; dilim tablosu bunu yazar.
- **MOD-0168-FU01 FIX-a ile temas.** O dal (`wp/mod0168-fu01-fix-a`, d1bc248b1; 2026-12-28'de yerel) `PreOrderCommandHandlers.cs`, `PreOrderApprovalService.cs`, `PreOrderFu01WithdrawTests.cs` ve
  `PreOrderTestWorld.cs` dosyalarını değiştirir. **Sıra: önce FIX-a, sonra bu paketin DL-1'i.** DL-1 aynı komut dosyasına ve aynı test dosyasına dokunur; ondan sonra satır atıfları kayar.
- **Kapalı sözleşme testi** (`PreOrderFu01WithdrawTests.cs:411-436`) yeni alan ve kodlarla kırmızıya döner. DL-1 onu bilerek ve yalnız `GroupId` ile dört kod kadar günceller; test gevşetilmez.
- **MOD-0168-FU02 ile temas.** İkisi de `PreOrderCommandHandlers.cs`, `PreOrderModels.cs`, `DependencyInjection.cs` dosyalarına ve kural metni resx dosyalarına dokunur; alanlar ayrıdır.
  Sonra birleşen ötekini alır. Depo değişince imzanın silinmesini hangisi önce birleşirse o yazar (§4.5); AC-33 iki sırada da yeşil kalmalıdır. Onun formda yaptığı "422'de taslağı yeniden oku" işi bu ekranda DL-2'de vardır.
- **MOD-0168-FU02 DL-3 ile temas.** Ortak dosya `PreOrdersController.cs`'tir; `form.js`'e o dokunur, bu paket dokunmaz. O dilim formun depo ve eczane aramasını seçici uçlara taşır. Bu ekran aynı Web vekil yolunu çağırır; DL-3 yeni bir yol açarsa sonra birleşen dilim iki formu da ona bağlar.
- **WP-VW-W4-FIX-h ile temas.** O iş ziyaretten açılan formda eczaneyi doldurur ve `form.js` ile `PreOrdersController.cs`'e dokunur. Önce birleşirse DL-2 aynı ön doldurmayı kullanır.
- **RC-2, RC-3.** Kural zorunluluğu ve onaycı seçimi sipariş başına çalışır; bu paket ayrıcalık yazmaz.
- **`PreOrderInput` konumsal kayıttır:** `GroupId` sona, varsayılan `null` ile eklenir. Kopyalama komutu kaydı elle kurar (`PreOrderCommandHandlers.cs:717-719`), bu yüzden kopya kendiliğinden grupsuzdur; AC-9 bunu kilitler.
- **İndeks** kısmi değildir: boş alanı yazılmayan belgeler için ek kural gerekmez, sorgu her zaman kiracı ve grup ile gelir.
- **Hız:** "Hepsini gönder" sırayla çalışır, paralel değil; sonuçlar okunaklı kalır ve aynı kullanıcının istekleri yarışmaz.

## 20. Follow-up Items

- **Depo stoku** (MOD-0168-FU03 adayı): §4.10 yanıtına eklemeli alan olarak gelebilir. Kaynağı ve güncelliği orada karara bağlanır.
- Eczaneye tek birleşik kopya e-postası (K-MD-5 "birleşsin" olursa). · Listede grupları tek satırda toplayan görünüm.
- Gönderim için tekrar anahtarı: bugün durum denetimi ikinci gönderimi durduruyor; mobil ölçüm gerekçe verirse.
- MOD-0168-FU02 §7'deki `seller-list` koşullarına bu paketin DL-4'ünü eklemek (o paketin kendi değişikliği; CT).

## 21. Audited Events

**Servisin denetim altyapısı bugün var mı?** Evet: `tests/architecture/audit-ledger/Diten.CrmService.md` `## İzler`, `crm-merkezi-iletim`, yol b.
Yeni komut yok; defter değişmez.

| Komut | Olay adı | Nesne (tür) | Yol | Değişen alanlar | İstisna |
|---|---|---|---|---|---|
| `CreatePreOrderCommand` | Create | PreOrder | b | + grup kimliği (siparişin olay satırı) | — |
| `UpdatePreOrderCommand` | Update | PreOrder | b | değişmez (grup kimliği değişmez) | — |
| `CopyPreOrderCommand` | Create | PreOrder | b | değişmez (grup taşınmaz) | — |
| imza, gönderim, geri çekme, iptal, atma komutları | mevcut | PreOrder | b | değişmez; her kardeş için ayrı satır | — |

DL-4'ün ucu okur, kayıt yazmaz; `preview` gibi denetlenmez.

## 22. Page Help (UXH-001)

| Sayfa kodu | Metin | Dilim |
|---|---|---|
| `COMPREORDERGROUP` (yeni) | 1 ürünleri ve depolarını seçin; 2 her depoya ayrı sipariş oluşur; 3 eczacı özeti görüp bir kez imzalar; 4 gönderin, gidemeyen taslak kalır | DL-2 |
| `PREORDERS` | "3 depo" işaretinin anlamı | DL-3 |

`Help.{KOD}.Step{n}` metinleri 7 dilde; `PageHelpCatalog.cs:51-54` listesine yeni kod eklenir. `COMPREORDERFORM` değişmez. Tur yok.

## Mobil notu

Sunucuda yeni bir "çoklu sipariş" ucu yok. Bugün kullandığınız uçları depo başına bir kez çağırırsınız.

1. Ekran açılınca bir UUID üretin: `groupId`. Onu, anahtarları ve yanıtı bekleyen gövdeleri cihazda saklayın; uygulama kapansa da kaybolmasın.
2. Ürünleri depoya göre ayırın. Depo başına bir `POST /api/commercial/pre-orders` gönderin. İstekleri **sırayla** gönderin, birlikte değil. Her istekte **aynı** `groupId`, **ayrı** `Idempotency-Key` olur. Bir grupta depo başına tek etkin sipariş vardır:

   ```json
   {
     "pharmacyAccountId": "<eczane>",
     "depotAccountId": "<depo-A>",
     "requestedDeliveryDate": "2027-01-12",
     "note": "Bu nota yalnız depo A bakar",
     "visitId": null,
     "groupId": "<uuid>",
     "lines": [ { "skuId": "<ürün>", "quantity": 10, "mf": { "buy": 10, "free": 2 }, "discountPct": null } ]
   }
   ```

3. Yanıt gelmezse ya da 502, 503, 504 gelirse sonuç **bilinmiyordur**. Temsilci kartı bu arada değiştirmiş olsa bile önce **eski anahtar ve eski gövdeyle** yeniden sorun; değişikliği
   dönen siparişe `PUT` ile yazın. Yeni anahtarı yalnız `pre_order_…` kodlu bir 4xx'ten sonra üretin (401 ve 403 sayılmaz); yoksa aynı depoya iki sipariş açılabilir.
4. Fiyat ve sınır için her deponun satırlarıyla ayrı `POST /api/commercial/pre-orders/preview` çağırın; `depotAccountId`'yi şimdiden gönderin (bugün yok sayılır, MOD-0168-FU02 ile kullanılacak). Kipi ve para birimini her yanıttan ayrı okuyun; farklı para birimlerini toplamayın.
5. İmzayı bir kez alın, `POST /api/commercial/pre-orders/{id}/signature` ile her siparişe ayrı gönderin. Her zaman `expectedVersion` gönderin; her yanıttaki `version` değerini
   sonraki `expectedVersion` yapın. 409 gelirse sipariş başka yerde değişmiştir: **aynı çizimi yeniden göndermeyin**, siparişi okuyup özeti yenileyin ve yeniden imza alın.
   İmzadan sonra depo değişirse de sunucu imzayı siler.
6. `POST /api/commercial/pre-orders/{id}/submit` çağrısını sipariş başına yapın. Biri hata alırsa ötekilere devam edin. Yanıt gelmezse ya da 502, 503, 504 gelirse önce siparişi okuyun; durumu `draft` değilse gitmiştir.
7. Yarım kalan işi `GET /api/commercial/pre-orders?groupId=<uuid>` ile bulun. Liste ürünleri **taşımaz**: her sipariş için ayrıca `GET /api/commercial/pre-orders/{id}` okuyun. Bu okumalar
   `commercial.pre-orders.read`, düzenleme `commercial.pre-orders.create` ister. `can.edit` yanlışsa kartı kilitleyin.

| Kod | Durum | Ne yapmalı |
|---|---|---|
| `pre_order_group_invalid`, oluşturmada | 400 | yeni `groupId` üretin; aynı kimlikle tekrar denemeyin |
| `pre_order_group_invalid`, düzenlemede | 400 | baştan **başlamayın**: siparişi yeniden okuyun, saklı `groupId`'yi kullanın ya da alanı hiç göndermeyin |
| `pre_order_group_depot_taken` | 400 | grubu yeniden okuyun ve o deponun var olan siparişini gösterin. Taslaksa temsilciye sorup ona `PUT` ile yazın; gönderilmişse yeni grup açın |
| `pre_order_group_pharmacy_mismatch` | 400 | bu eczane için yeni grup açın |
| `pre_order_group_full` | 400 | en çok 5 depo; kalanı için yeni grup açın |

Geri çekme ve iptal sipariş başınadır, uçları aynıdır. `groupId` göndermeyen sürüm bugünkü gibi çalışır; tek fark, imzadan sonra depo
değişince imzanın silinmesidir (M-8).

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek: siparişte grup kimliği, sunucu kuralları, süzgeç, hata metinleri, depo değişince imzanın silinmesi, geri dönüş betiği, mobil sözleşme (AC-1…AC-13, AC-32, AC-33) | Entity Fields, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events, Mobil notu | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Web çok depolu form: kartlar, tek imza, hepsini gönder, tekrar anahtarı, kapalı başlayan ayar, yardım (AC-14…AC-25, AC-34) | Layout & Shell Contract, Frontend File Contract, Failure Path to Verify, Acceptance Criteria, Test Expectations, Page Help (UXH-001) | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Liste işareti ve süzgeci, ayrıntı ve onayda kardeş siparişler (AC-26…AC-28; AC-12 yeni alanla yeniden) | Entity Fields, Frontend File Contract, Acceptance Criteria, Test Expectations, Page Help (UXH-001) | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Depo seçerken fiyat karşılaştırması, fiyat durumu metinleri, ülke kuralının ölçülmesi (AC-29…AC-31; AC-12 yeni uçla yeniden) | Entity Fields, Frontend File Contract, Validation Rules, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |

### Dilim tahmini ve bağımlılık

| Dilim | Beklediği (kod) | MOD-0168-FU02 / MOD-0156-FU04 gerekir mi | Beklediği (sahip yanıtı) | Boyut | Kod süresi (kod ajanı) |
|---|---|---|---|---|---|
| DL-1 | — | **hayır** | yok | orta (~20 dosya, 8'i resx; ~800 satır) | ~1,25 saat |
| DL-2 | DL-1 | **hayır** | mockup kabulü (K-MD-4) | orta-büyük (~25 dosya, 15'i resx; ~1.500 satır) | ~2,25 saat |
| DL-3 | DL-1 | **hayır** | — | orta (~20 dosya, çoğu resx; ~450 satır) | ~1 saat |
| DL-4 | DL-2, MOD-0168-FU02 DL-2 ve DL-3 | **evet** (ve onlar üzerinden MOD-0156-FU04 DL-1, DL-2) | — | orta (~18 dosya; ~700 satır) | ~1,5 saat |

- **10 Ocak hedefi: DL-1 + DL-2.** Zaman kalırsa DL-3. DL-4 hedefe dahil değildir.
- **K-MD-7 "evet" olursa** DL-5 eklenir (~20 dosya, ~400 satır, ~1 saat; bekler: DL-1) ve ekranın açılışı DL-3 ile DL-5'i de bekler: hedef DL-1, DL-2, DL-3 ve DL-5 olur. "Hayır" olursa plan değişmez.
- DL-1 tek başına mobil ekibin işini açar; Web'de görünen değer DL-2 ile gelir.
- Süreler MOD-0168-FU02'nin dilim tablosuna kıyasla **tahmindir**, ölçüm değildir. Derleme ve test dahildir; inceleme, onay, ekran denemesi, canlıya çıkış ve mobil iş dahil değildir.

## Handoff

- **Sahibe:** K-MD-7 (bölünen miktar) ve mockup kabulü. İkisi de DL-1'in kodunu durdurmaz.
- **CT'ye:** CT-APR-02 incelemesi; MOD-0168-FU02 §7'ye DL-4 koşulu (§20); aynı dosyalara dokunan MOD-0168-FU02 dilimleriyle sıra.
- **Mobil ekibe:** "Mobil notu" ve §4.12 kapalı tablo.
- **Dağıtım listesine:** önce CRM, sonra Web; `FeatureFlags:EnablePreOrderMultiDepotForm = true` yalnız DL-1 ve DL-2 canlıda denendikten ve K-MD-7 yanıtlandıktan sonra, elle.
- Bu paket kod, commit, push ya da dağıtım izni değildir.
