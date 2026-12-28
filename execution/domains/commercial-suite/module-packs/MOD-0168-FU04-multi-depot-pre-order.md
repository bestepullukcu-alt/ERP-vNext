---
id: MOD-0168-FU04
name: Multi-Depot Pre-Order
parent: MOD-0168
parent_name: Order Capture
siblings: MOD-0168-FU01 (Pre-Order Mobile Hardening) · MOD-0168-FU02 (Distributor As Seller) · MOD-0168-FU03 (yalnız adaydı — depo stoku satırı bu paketin DL-6'sına geçti; paketi ve kayıt satırı yok)
domain: commercial-suite
service: Diten.CrmService
frontend: frontend/Diten.Web (ön sipariş açma ekranı, liste, ayrıntı ve onay)
shell: tenant
golden_reference: compact
data_mode: server
screens: PreOrders (yeni ön sipariş — çok depolu form; liste, ayrıntı ve onay — kardeş sipariş işareti)
entity_base: EntityBase (yeni entity yok; `PreOrder`'a tek eklemeli alan)
status: ready-for-dev
runtime_code_allowed: false
owner: module-pack-author
branch: feature/crm/mod-0168-fu04-multi-depot-pre-order
started: 2026-12-28
target: 2027-01-10 (DL-1, DL-2, DL-3, DL-5; inceleme ve kod izni zamanında gelirse)
form_field_count: 9
decision_ids: [K-MD-1, K-MD-2, K-MD-3, K-MD-4, K-MD-5, K-MD-6, K-MD-7, K-MD-8, K-MD-9]
predecessor: MOD-0168 (ön sipariş), MOD-0168-FU01 (tekrar anahtarı, geri çekme, depo seçici)
consumers: Web ön sipariş ekranları · mobil uygulama
dependencies:
  - MOD-0168 ve MOD-0168-FU01 (main'de)
  - MOD-0168-FU01 FIX-a (dal `wp/mod0168-fu01-fix-a`; main'de değil — DL-1 onun birleşmesini bekler)
  - MOD-0168-FU02 DL-2 ve DL-3 (DL-4 ikisini, DL-6 yalnız DL-3'ü bekler)
  - Depo stoku veri paketi (RC-10; paketi ve kimliği henüz yok — yalnız DL-6 bekler)
  - MOD-0156 (fiyat ve kural; salt tüketim) · MOD-0149 (eczane ve depo hesabı; salt okuma)
---

# MOD-0168-FU04 — Tek ekrandan birden çok depoya ön sipariş

> **`ready-for-dev` — revizyon 6. Onay satırı bekler; tek başına kod izni vermez.** Dokuz sahip kararının hepsi verildi (2026-12-28; §18). Sıra: bu sürümün
> CT-APR-02 incelemesi → aynı SHA'ya CT-APR-01 onay satırı → sahibin ayrı kod izni → kod. `runtime_code_allowed: false` bunu söyler; onaydan sonra künye değişmez.
>
> **Ne getirir:** temsilci tek ekranda bir eczanenin ürünlerini girer, her ürünün deposunu seçer. Kaydedince **depo başına ayrı ön
> sipariş** oluşur: her birinin kendi numarası, onayı ve e-postası vardır.
>
> **Sonraki adım (DL-6):** depo seçilince o deponun o üründen kaç kutusu olduğu. Verinin kaynağı bugün yok; ayrı stok paketini bekler, 10 Ocak'ı durdurmaz.
>
> **Ne getirmez:** birden çok depolu tek sipariş, sepet kaydı, toplu uç, stok verisinin kendisi (toplama, yükleme, saklama).
>
> **Revizyon 6 (2026-12-28):** sahip paketi `ready-for-dev` yaptı; tur 4'ün (UYGUN) tek bulgusu F-30 kapandı (`docs/records/reviews/MOD-0168-FU04/2026-12-28-3da0e59a.md`).
>
> **Revizyon 5 (2026-12-28):** bağımsız inceleme tur 3'ün 5 bulgusu işlendi (F-24, F-26…F-29; `docs/records/reviews/MOD-0168-FU04/2026-12-28-75de9b27.md`; tablo §18'de).
> Yeni sahip kararı K-MD-9: yalnız toplam aşılamaz sınırı geçerse sipariş yöneticiye gider.
>
> **Revizyon 4 (2026-12-28):** bağımsız inceleme tur 2'nin 10 bulgusu işlendi (`docs/records/reviews/MOD-0168-FU04/2026-12-28-30491d2c.md`; tablo §18'de).
> Başlıca değişiklikler: kopya, bölünen miktar kuralından kaçamaz; onaycı toplama giren kardeşlerin numarasını, deposunu ve adedini görür; `groupQuantities` alanları yazıldı.
>
> **Revizyon 3 (2026-12-28):** üç sahip kararı işlendi. K-MD-7 "evet": bölünen ürünün toplamı da sınırla karşılaştırılır (DL-5; F-5 kapandı). K-MD-4: mockup kabul
> edildi, Düzen 1. K-MD-8: depodaki adet ekranda görünür (DL-6). 10 Ocak hedefi DL-1, DL-2, DL-3 ve DL-5 oldu.
>
> **Revizyon 2 (2026-12-28):** bağımsız inceleme tur 1'in 15 bulgusu işlendi (`docs/records/reviews/MOD-0168-FU04/2026-12-28-b7b654e8.md`; tablo §18'de).
> Başlıca değişiklikler: bir grupta depo başına tek etkin sipariş; yanıtı kaybolan oluşturmada önce eski istek; depo değişince imza silinir.
>
> **Revizyon 1 (2026-12-28):** ilk taslak; altı sahip kararı (K-MD-1…K-MD-6) aynı gün işlendi.
>
> **Kod kanıtı:** `dosya:satır` atıfları `origin/main` 102615700'de okundu, 2026-12-28; 202dde1d2'ye kadar ön sipariş ve fiyat kodu değişmedi. Ölçülmeyen yerde "ölçülmedi" yazar.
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
| Depodaki adet: ekrandaki satır | bu paket, DL-6 | yalnız gösterir ve uyarır (§4.13) |
| Depodaki adet: verinin kendisi | ayrı stok paketi (RC-10; henüz yok) | **kapsam dışı**: toplamaz, saklamaz, hesaplamaz |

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
| `PreOrderApprovalReasons` | yeni neden `group-quantity` (DL-5, §4.6) |
| `PreOrderApprovalRequirement` | `GroupQuantities` (isteğe bağlı liste, DL-5; alanları §4.6) |
| `PreOrderGroupQuantity`, `PreOrderGroupQuantityOrder` (yeni gömülü tipler) | DL-5, §4.6 |
| `PreOrder.CopiedFromPreOrderId` (var) | alan aynı; DL-5 onu kopyanın ilk yazımına alır (§4.6) |
| `PreOrderPreviewInput`, `PreOrderPreviewDto` | isteğe bağlı `groupId`, `preOrderId`, `depotAccountId`; yanıtta `groupQuantities` (DL-5, §4.6) |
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
- Kopya (`PreOrderCommandHandlers.cs:698-746`) grup kimliği **taşımaz**: yeni taslak bağımsızdır. Tek istisna bölünen miktar ölçüsüdür: kaynağı iletilmemiş kopya, kaynağın grubuyla birlikte toplanır (§4.6).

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
  dayanmaz, onlar her okumada ayrıca uygulanır. Bölünen miktar toplamı da sahiplik kuralına güvenmez, temsilci süzgecini kendisi uygular (§4.6).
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

**"Sonuç bilinmiyor"** şu yanıtlardır: ağ hatası (Web'de durum 0), 408, 429, 500, 502, 504 ve **kodsuz** 503. Web vekili süre aşımı dahil her gönderim hatasını 502 yapar
(`CrmGatewayProxy.cs:120-139`); CRM işi bitirmiş olabilir. 500 de böyledir: kayıt yazıldıktan sonra
görünürlük okunur ve o okuma hata verebilir (`PreOrderCommandHandlers.cs:237-243`). Bu yanıtlar kesin hata sayılmaz.

**Oluşturma.** Her siparişin kendi `Idempotency-Key`'i vardır. İstemci oluşturmaları sırayla gönderir. Kesin sonuç gelene dek anahtarı ve gönderdiği **gövdeyi birebir** saklar.

| Durum | İstemci ne yapar |
|---|---|
| 201 | siparişi karta yazar, saklı isteği siler |
| sonuç bilinmiyor | **eski anahtar ve eski gövdeyle** yeniden sorar; kart bu arada değişmiş olsa bile. Kayıt oluşmuşsa sunucu onu döner (`Idempotency-Replayed: true`). Karttaki değişiklik, dönen siparişe `PUT` ile yazılır |
| 409 `pre_order_idempotency_in_progress` | kısa bekler, aynı anahtar ve gövdeyle yeniden sorar |
| 400 `pre_order_group_depot_taken` | grubu yeniden okur ve o deponun var olan siparişini gösterir. Taslaksa kart "Bu depo için zaten bir taslak var" der; "Taslağa kaydet" **ya da** "Taslakları kaydet" girilenleri var olan taslağa **ekler** (aşağıda). Gönderilmişse yeni ön sipariş gerekir |
| 422 `pre_order_idempotency_key_reused` | bu anahtarla bir sipariş **vardır** (`PreOrders/Handlers/QueryHandlers/PreOrderQueryHandlers.cs:126-134`); "kayıt oluşmadı" sayılmaz. Grubu yeniden okur: o deponun siparişi gruptaysa karta bağlar, farkı `PUT` ile yazar. Grupta yoksa istemci hatasıdır: kart hatayı yazar; yeni anahtar ancak temsilci yeniden kaydederse üretilir |
| 503 `pre_order_context_unavailable` (kodlu) | bu istek kayıt **oluşturmadı** (`PreOrders/PreOrderContext.cs:154-168`): kart "şu an kaydedilemedi" der, **aynı anahtarla** yeniden denenir. Kartı kilitlemez, imzayı kapatmaz. Aynı anahtarın daha önce sonucu bilinmeyen bir denemesi varsa kart yine "sonuç bilinmiyor" sayılır |
| öteki **kesin 4xx** = CRM'in yukarıda sayılmayan `pre_order_…` kodlu 4xx yanıtı | kayıt oluşmamıştır; yalnız o kart hatasını gösterir. Düzeltilince **yeni** anahtar üretilir |
| 401, 403 ya da kodsuz 4xx | istek tekrar denetimine ulaşmamış olabilir: önceki sonucu kanıtlamaz. Saklı istek silinmez; oturum yenilenince önce o gönderilir |

- Yeni anahtar yalnız kesin bir 4xx'ten sonra üretilir. Sonuç bilinmiyorken üretilen yeni anahtar ikinci sipariş açardı.
- **Taslağa ekleme.** `PUT` bütün alanları birden değiştirir (`PreOrderCommandHandlers.cs:328-330`), bu yüzden istek taslağın kendi değerlerini de taşır:
  - Taslağın satırları durur, girilenler eklenir. Aynı ürün iki yanda da varsa adet toplanmaz, ekran uyarır ve o kart kaydedilmez.
  - Taslağın notu, teslim tarihi ve ziyaret bağı **korunur**. Kartta dolu ve farklı bir değer varsa ekran hangisinin kalacağını sorar; yanıt gelmeden istek gitmez. Boş kart taslağın değerini silmez.
  - Taslağın tarihi geçmişse sunucu 400 verir (`PreOrders/Validators/PreOrderValidators.cs:28-31`); ekran yeni tarih ister.
  - Birleşen satırlar 50'yi aşarsa ekleme **yapılmaz**, taslak değişmez. Kart kendi başına yeni taslak da olamaz (depoda tek etkin sipariş); ekran bunu açıkça yazar: "Bu deponun taslağında 45 ürün var; 8 ürün daha
    eklenemez, en çok 50. Ürünleri azaltın ya da başka depo seçin."
- Web `groupId`'yi, anahtarları ve yanıtı bekleyen gövdeleri `sessionStorage`'da kiracı ve kullanıcıya bağlı saklar; adres ilk istekten **önce** grup adresine döner.
  Sayfa yenilenince ekran önce bekleyen istekleri sonuçlandırır, sonra grubu okur. Mobil aynısını cihaz deposunda yapar.
- **Web'de sonucu bilinmeyen kart kilitlidir** ve hiçbir sipariş için imza alınmaz: özet, sonucu belli olmayan siparişi doğru gösteremez. Kart "Yeniden kontrol et" ile sonuçlanır. Daha önce
  imzalanmış öteki siparişler gönderilebilir.
- Sunucunun depo kuralı (§4.2, sıra 3) ikinci korumadır; istemci kuralının yerine geçmez.

Oluşan kardeşler geri alınmaz: taslaktırlar, kimseye bir şey gitmemiştir.

**Gönderim.** Gönderimde tekrar anahtarı yoktur ve bu paket eklemez.

| Durum | İstemci ne yapar |
|---|---|
| 200 | kart kilitlenir, durumu gösterilir |
| 400 / 422 | sipariş taslak kalır, nedeni kartta yazar; ötekiler gönderilir (K-MD-2) |
| sonuç bilinmiyor, ya da kodlu 503 | siparişi yeniden okur. Durum taslak değilse gönderilmiştir; taslaksa yeniden gönderir. Okuma da yanıtsızsa göndermez, "sonuç bilinmiyor" der |
| 409 `pre_order_stale_version` | yalnız o siparişi yeniden okur, özeti yeniler; içerik değiştiyse imza yeniden istenir (§4.5) |
| 409 `pre_order_not_editable`, `pre_order_invalid_transition` | sipariş artık taslak değildir: yeniden okur, kilitli gösterir (`PreOrderCommandHandlers.cs:912-917`) |
| 409 `pre_order_workflow_template_missing` | taslak kalır; "onay akışı hazır değil, yöneticinize bildirin" yazar, kendiliğinden yeniden denenmez (`PreOrders/PreOrderApprovalService.cs:91-95`) |

### 4.5 İmza

Karar (K-MD-1): **eczacı bir kez imzalar.** İmza alanının üstünde bütün siparişlerin özeti durur: depo, ürün, adet, MF ve fiyat biliniyorsa tutar.
İstemci aynı imza görüntüsünü ve imzalayan adını her siparişe mevcut imza ucuyla ayrı kaydeder. Belge üretimi değişmez.

- **İmza, özetin sonuna kadar inilmeden açılmaz.** Özet ekrana sığıyorsa koşul baştan sağlanmıştır. Özet değişirse koşul yeniden aranır.
- Kaydedilmemiş ya da özette görünmeyen sipariş imzalanmaz. **Kendi satırı aşılamaz sınırı aşan sipariş özete girmez**; düzeltilince kendi imzasını ister. Reddedilen ve iptal edilen de özette yoktur.
- Sonucu bilinmeyen kart varken imza alanı kapalıdır (§4.4).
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
- Bir siparişin **kendi** sınır aşımı ötekini onaya göndermez. Tek ortak ölçü, aşağıdaki bölünen miktardır.
- Ekran her kart için ayrı `preview` çağırır. Genel toplam yalnız adet için, ya da bütün kartlar aynı para birimindeyse tutar için gösterilir (AC-UI-2).
- **Genel özet** yalnız etkin siparişleri sayar; reddedilen ve iptal edilen girmez. Kutu toplamına **MF kutuları dahil değildir**.

#### Bölünen miktar (K-MD-7, DL-5)

**Kural:** aynı gruptaki siparişlere bölünen bir ürünün **toplam** adedi de miktar sınırıyla karşılaştırılır. Toplam sınırı geçerse sipariş kendiliğinden onaylanmaz, yöneticiye gider.
Örnek: sınır 50 kutu; temsilci iki depoya 40 + 40 yazar; toplam 80 sayılır, iki sipariş de yöneticiye gider. 25 + 25 yazarsa toplam 50'dir, sınır geçilmemiştir.

*Bugün:* miktar sınırı tek siparişin satırına bakar (`Pricing/Evaluation/PricingEvaluator.cs:140-153`) ve gönderim yalnız kendi siparişini değerlendirir (`PreOrderCommandHandlers.cs:445`).

| Konu | Kesin kural |
|---|---|
| Hangi siparişler toplanır | aynı kiracı, **aynı temsilci**, aynı `groupId`, aynı ürün (SKU), **etkin** (§4.2). Taslak, onay bekleyen, onaylanmış, iletilmiş ve iletimi başarısız olan sayılır; reddedilen ve iptal edilen sayılmaz. Bu gruptan alınmış etkin kopyalar da, kaynakları iletilmemişse, sayılır (aşağıda, "Kopya") |
| Hangi adet | satırın adedi; MF kutuları sayılmaz. Tek siparişteki sınır da böyle ölçülür (`PricingEvaluator.cs:82`) |
| Ne zaman | her gönderimde, siparişin o anki satırları ve kardeşlerin saklı satırlarıyla. Ürün bu kümede yalnız bu siparişteyse ikinci ölçüm yapılmaz |
| Nasıl | aynı değerlendirme arayüzü toplam adetle, MF ve iskonto verilmeden ikinci kez çağrılır; yalnız iki miktar üst sınırı bulgusu okunur. En az miktar siparişin kendi satırında kalır. MOD-0156 formülü kopyalanmaz (AC-PRICE-2) |
| Toplam, onay sınırını geçti | onay nedeni `group-quantity` eklenir; iki onay kipinde de yönetici karar verir |
| Toplam, **aşılamaz** sınırı geçti, siparişin kendi satırı geçmedi | reddedilmez, **yöneticiye gider** (K-MD-9); onay ekranı bunun aşılamaz sınır olduğunu yazar |
| Siparişin **kendi** satırı aşılamaz sınırı geçti | bugünkü gibi 422 `pre_order_hard_limit`; toplam bunu yumuşatmaz (K-MD-9) |
| Kardeş taslak henüz gönderilmedi | yine sayılır; bu yüzden ilk gönderilen sipariş de yöneticiye gider. Temsilci taslağı atarsa ya da adedi azaltırsa sonraki gönderimde toplam düşer |
| İki kardeş **aynı anda** gönderildi | ikisi de ötekinin saklı satırlarını okur, ikisi de yöneticiye gider. Önce kendi siparişi, **sonra** kardeşler okunur ve yazım sürüm koşulludur; bu yüzden biri tam o anda değiştiriliyorsa en az biri güncel toplamı görür. Sınır bütün kardeşlerde aynıysa sınırı aşan grubun siparişlerinin hepsi onaysız geçmez |
| Kardeş **önce** gönderilmiş ya da kendiliğinden onaylanmış | geri çağrılmaz; durumu, onayı ve e-postası değişmez. Ama toplama girer: sınırı aşan yeni sipariş yöneticiye gider |
| Onay beklerken toplam değişti | bekleyen siparişin nedeni gönderim anındaki hâliyle kalır; yönetici kararı verir. Geri çekilip yeniden gönderilirse yeniden ölçülür |
| Yönetici ne görür | ürün, toplam, sınır, sınırın türü ve toplama giren **her kardeşin yalnız numarası, deposu ve o ürünün adedi**; hepsi gönderim anındaki değerlerdir ve siparişle saklanır (`GroupQuantities`). **Taslak kardeş de toplama girer**, bu yüzden o da yazılır. Onaycının kardeşi görme hakkı aranmaz |
| Bu bilgi ne **vermez** | kardeşin kimliğini, bağlantısını, eczanesini, notunu, fiyatını, durumunu; kardeşi açma hakkını. Kardeşin kendisi bugünkü görünürlük kuralıyla açılır (`PreOrders/PreOrderContext.cs:42-44`); göremeyen 404 alır. DL-3'ün bağlantılı bölümü yalnız görülebilenleri listeler |
| Temsilci ne görür | önizleme `groupId` alınca aynı ölçümü yapar: "3 depodaki toplam 180 kutu, sınır 100: yönetici onayı gerekir." Kaydedilmemiş kart sayılmaz; "Kaydet"ten sonra önizleme yenilenir |

*Neden ayrıca saklanır:* kendiliğinden onaylanan kardeşte onaycı listesi boştur (`PreOrderCommandHandlers.cs:496`), taslakta onay gereği yoktur. Onaycı Platform'un hat yöneticisinden
(`PreOrders/PreOrderPorts.cs:39-50`), ekip ise bölge atamasından gelir (`VisitEvidenceFlagsHandlers.cs:58-74`); onaycı o kardeşleri göremeyebilir ve "toplam 80"in nereden geldiğini bilemezdi.

**`groupQuantities` alanları** (saklanan kayıtta, sipariş yanıtında ve önizleme yanıtında aynı şekil; ürün başına bir öğe):

| Alan | Tür | Anlam |
|---|---|---|
| `skuId` | UUID | ürün |
| `skuName` | metin | ürünün siparişteki adı |
| `total` | tam sayı | bu siparişin ve kardeşlerin toplam adedi; MF kutuları hariç |
| `limit` | tam sayı | aşılan sınır; ikisi de aşıldıysa aşılamaz olan |
| `limitKind` | `soft` / `hard` | onay sınırı / aşılamaz sınır |
| `depotCount` | tam sayı | toplama giren farklı depo sayısı, bu siparişinki dahil; deposuz taslak sayılmaz |
| `orders[]` | liste | toplama giren **öteki** siparişler; bu siparişin kendisi yoktur |
| `orders[].code` | metin | sipariş numarası |
| `orders[].depotName` | metin, boş olabilir | depo adı; deposuz taslakta boş |
| `orders[].quantity` | tam sayı | o siparişte bu ürünün adedi |

`total` = bu siparişin adedi + `orders[].quantity` toplamı.

```json
"approvalRequirement": {
  "required": true,
  "reasons": ["group-quantity"],
  "groupQuantities": [
    { "skuId": "<ürün>", "skuName": "<ürün adı>", "total": 80, "limit": 50, "limitKind": "soft", "depotCount": 2,
      "orders": [ { "code": "MG-ORD-000043", "depotName": "<depo B>", "quantity": 40 } ] }
  ]
}
```

- Önizleme yanıtında alan en üst düzeydedir (`groupQuantities`); toplam sınırı aşmıyorsa iki yanıtta da boştur.
- Önizlemede bu siparişin deposu, DL-5'in girdiye eklediği isteğe bağlı `depotAccountId`'dir (MOD-0168-FU02 aynı alanı önce getirirse o kullanılır, ikincisi açılmaz); gönderilmezse `preOrderId`'deki kayıtlı siparişin deposu alınır,
  o da yoksa `depotCount` yalnız bilinen depoları sayar.
- **Eşleme:** iki yeni gömülü tipin her biri `DependencyInjection.cs`'te ayrı eşlenir; `skuId` metin olarak saklanır (`DependencyInjection.cs:1516-1551` kalıbı). Liste boşsa `null` tutulur ve belgeye yazılmaz.
- Bu liste siparişi görebilen herkese aynı döner. Depo ve eczane belgesine, hiçbir e-postaya **yazılmaz**: depo öteki deponun adedini görmez.

Onaycı sonradan bulunduğunda onay gereği nedenlerden yeniden kurulur (`PreOrders/PreOrderApprovalService.cs:58-69`, `:481`); yeni liste
orada da taşınır, yoksa yönetici toplamı göremez.

**Kopya.** Reddedilen ya da iptal edilen siparişin kopyası grupsuzdur; tek başına ölçülseydi yöneticinin reddettiği bölünme kopyayla onaysız geçerdi. Yeni alan gerekmez: kopya kaynağını zaten saklar
(`CopiedFromPreOrderId`, `PreOrderCommandHandlers.cs:742`). Gönderilen ya da önizlenen sipariş grubun üyesi de olsa kopyası da olsa **aynı küme** ölçülür:

1. Sipariş kopyaysa kaynak zinciri gruplu bir siparişe, **iletilmiş** bir kaynağa ya da zincirin başına kadar izlenir; kopyanın kopyası da böyle çözülür.
2. Bir gruba varılırsa o grubun etkin siparişleri toplama girer.
3. O gruptan alınmış, kaynağı iletilmemiş bütün etkin kopyalar da girer: iki kardeş de reddedilip ikisi de kopyalanırsa toplam yine 80'dir. Gruptaki kardeş kopyadan **sonra** gönderilirse kopya onun toplamında da vardır.
4. Gruba varılmazsa (grupsuz siparişin kopyası) davranış bugünkü gibidir.

**Kaynağın durumu** her ölçümde, o anda okunur. Zincirin her halkasında, kopya gönderilirken de kardeşi gönderilirken de aynı ölçüt geçerlidir:

| Kaynağın o anki durumu | Kopya |
|---|---|
| iletilmemiş: `draft`, `pending_approval`, `approved`, `transmission_failed`, `rejected`, `cancelled` | bağlıdır: toplama girer, kaynağın grubu da toplanır |
| iletilmiş: `transmitted` | **yeni bir sipariştir**: toplama girmez, kaynağın grubunu toplatmaz |

Durumlar `PreOrder.cs:332-344`'tekilerin tamamıdır. `transmitted`'dan sonra gelen tek durum `cancelled`'dır (`PreOrderStateMachine.cs:44`) ve iletilmemiş sayılır: kopyası onun yerine geçer.
Deponun yanıtı durum değil alandır (`:57-58`). İleride `transmitted`'dan sonra iptal dışında bir durum eklenirse o da iletilmiş sayılır.

*Bugün:* yalnız reddedilen ve iptal edilen sipariş kopyalanabilir (`PreOrderStateMachine.cs:55`) ve o durumlardan çıkış yoktur. Yani kaynak bugün hep iletilmemiştir; `transmitted` satırı, kopyalama iletilmiş
siparişe de açılırsa olağan yeniden siparişin yöneticiye gitmemesi içindir. Bu paket kopyalama hakkını genişletmez.

- Tablodaki öteki ölçütler aynıdır: aynı temsilci, aynı ürün, etkin. Başka temsilcinin siparişini kopyalayan yalnız kendi siparişleriyle ölçülür.
- Kopyanın grubu yine boştur (AC-9); grubun depo ve 5 sipariş sınırına girmez. Kullanıcıya görünen yeni alan ve izin yok. Arama mevcut kiracı ve temsilci indeksiyle yapılır.
- **Kaynak kimliği kopyanın ilk yazımında saklanır.** Bugün ikinci bir yazımla eklenir ve o yazımın sonucuna bakılmaz (`PreOrderCommandHandlers.cs:739-744`); ikinci yazım kaybolursa kopya kaynaksız kalır ve bu kural
  çalışmazdı. DL-5 bunu düzeltir.
- Bilinen sonuç: reddedilen ya da iptal edilen eski bir sipariş çok sonra kopyalanırsa, grubundaki iletilmiş kardeşler etkin olduğu için yine toplanır. Yöneticiye fazladan bir sipariş gidebilir; onaysız geçiş olmaz.
- Bilinen sonuç: **eczanesi değiştirilen kopya da toplanır** ve ilk eczanenin onay tablosunda numarası, deposu ve adediyle görünür. Eczane ölçütü bilerek yoktur: fark zinciri koparsaydı, kopya başka eczaneye çevrilip atılır,
  onun kopyası ilk eczaneye geri çevrilir ve kural atlatılırdı.

**Bilinen sınırlar**

- *Sınır kardeşlerde farklıysa:* kural gönderim gününe göre seçilir (`PricingEvaluator.cs:61-63`) ve her sipariş toplamı kendi sınırıyla karşılaştırır. Örnek: B'nin sınırı 50, A'nınki 100; B 40 ile tek başına geçer,
  sonra A 40 ile gelir, toplam 80 yüzün altındadır ve ikisi de onaysız geçer.
- *İletilmiş kaynağın kopyası:* iletildiği gün bile kopyalansa toplama girmez; grup dışında açılan iki ayrı siparişle aynı durumdur.
- *Ayrı açılan siparişler:* kural aynı gruba ve o gruptan alınan kopyalara bakar. Temsilci ayrı ayrı ön sipariş açarsa, ayrı gruplar kullanırsa ya da `groupId` göndermeyen bir istemciyle çalışırsa siparişler bugünkü gibi
tek tek değerlendirilir; o yol açık kalır. Onu eczane ve dönem bazlı bir miktar kuralı kapatır; bu MOD-0156'nın ayrı işidir (§20).

### 4.7 Taslak düzenleme

**Kart = sipariş.** Her etkin siparişin bir kartı vardır. Aynı deponun yeni satırları yalnız o deponun **taslağına** girer.

| İş | Nasıl |
|---|---|
| ürünü başka depoya taşı | önce hedef siparişe eklenir, başarılı olunca kaynaktan çıkarılır. Arada hata olursa ürün iki yerde görünür ve ekran bunu söyler; ürün kaybolmaz |
| aynı ürün hedef kartta zaten var | adetler kendiliğinden toplanmaz; ekran uyarır, temsilci düzeltir (bir siparişte aynı ürün iki satırda olamaz, `PreOrders/Validators/PreOrderValidators.cs:56-59`) |
| bir kartın **bütün** ürünleri yeni bir depoya geçti | o taslağın deposu `PUT` ile değişir; numara korunur, 5 sınırına takılmaz, imzası silinir |
| yeni depo | aynı `groupId` ile yeni oluşturma |
| deponun siparişi gönderilmiş ya da onaylanmış | o depo satırda seçilemez; "Bu depoya ek ürün için yeni ön sipariş açın." |
| o depoda zaten taslak var (başka cihazdan) | girilenler taslağa eklenir (§4.4) |
| deponun siparişi reddedilmiş | reddedilen kilitli kart kalır; genel özete ve 5 depo sınırına sayılmaz; aynı depoya yeni taslak açılabilir |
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
  Reddedilen ve iptal edilenler de durumuyla görünür. Görülemeyen kardeş burada yoktur; bölünen miktara girdiyse numarası, deposu ve adedi onay gereğindeki tabloda yazar (§4.6). İmza bilgisi her kardeşin ayrıntı okumasından gelir (en çok birkaç okuma); liste satırına kişi adı eklenmez. Onaycı her siparişe ayrı karar verir.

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
- Stok bu yanıtta **yoktur**. Depodaki adet DL-6'nın işidir (§4.13); bugün boş alan ya da yer tutucu konmaz.

### 4.11 Eski kayıtlar ve geri dönüş

`groupId` olmayan sipariş okunur, tek siparişlidir, bugünkü düzenleme formunda açılır. Veri taşıma yok.

1. **Ekran sorunu:** Web ayarı `FeatureFlags:EnablePreOrderMultiDepotForm` (yeni, kapalı başlar) kapatılır; "Yeni ön sipariş" bugünkü forma döner.
   Çok depolu ekranla açılmış taslaklar bugünkü formda tek tek düzenlenir ve gönderilir. Kod geri alınmaz.
2. **CRM'i eski sürüme alma:** ön sipariş eşlemeleri katıdır (`DependencyInjection.cs:1519-1600`); eski sürüm `GroupId` taşıyan siparişi okuyamaz. MOD-0168-FU02
   §4.5'in sırası geçerlidir: yazım durdurulur, yedek alınır, silme betiği çalışır, kalan alan sayısının 0 olduğu ölçülür, sonra eski sürüm açılır.
   Silinen kardeş bağı ve (DL-5'ten sonra) `GroupQuantities` ile `group-quantity` nedenidir; siparişler, numaralar ve imzalar kalır. Betiği DL-1 yazar, DL-5 kendi alanını ekler.
   Yalnız DL-5 geri alınacaksa aynı sıra yalnız onun alanı için uygulanır.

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
| M-9 | `preview` gövdesinde `groupId` ve `preOrderId` (kaydedilmiş siparişin kendisi iki kez sayılmasın; kopyada `groupId` yoktur, `preOrderId` tek başına gönderilir) ve `depotAccountId` (depo sayısı için, §4.6); yanıtta `groupQuantities` (alanları §4.6) | isteğe bağlı girdi / eklemeli | DL-5 |
| M-10 | `approvalReasons` ve `approvalRequirement.reasons` içinde yeni değer `group-quantity` | eklemeli; tanınmayan nedeni genel "onay gerekiyor" diye gösterin | DL-5 |
| M-11 | `groupId` taşıyan sipariş, tek başına sınır içindeyken de yöneticiye gidebilir | **davranış**, yalnız gruplu siparişte ve kopyasında; `groupId` göndermeyen sürüm de karşılaşabilir | DL-5 |
| M-12 | sipariş yanıtında `approvalRequirement.groupQuantities` (alanları §4.6) | eklemeli; yoksa ya da boşsa hiçbir şey göstermeyin | DL-5 |

**Yayımlama koşulu:** **`groupId` gönderen mobil sürüm, DL-3 ve DL-5 canlıda olmadan yayımlanmaz.**

`groupId` göndermeyen bugünkü mobil sürüm için tek değişiklik M-8'dir, gruplu sipariş ve kopyası hariç (AC-35, AC-50): Web'de açılmış gruplu taslağı düzenleyen ya da gönderen bugünkü sürüm de M-5 ve M-10…M-12 ile, gruplu siparişi kopyalayan M-10…M-12 ile karşılaşabilir; `groupId` sunucuda saklıdır. Boş alan parmak izine girmez (`PreOrders/PreOrderIdempotency.cs:17-24`), bu yüzden eski
istemcinin saklı anahtarı aynı sonucu vermeye devam eder. Depodaki adedin mobil sözleşmesi bu tabloda **yoktur**: onu stok paketi verir (§4.13).

### 4.13 Depodaki adet (K-MD-8, DL-6)

Sahip: «o depoda o üründen kaç adet olduğu bilgisi de olsun bir yerde».

**Anlamı:** seçilen deponun ya da distribütörün **kendi** stoku. Bizim ambarımız (MOD-0173 Inventory) değildir; oradan okunmaz, oraya yazılmaz (sahip kararı 2026-12-21,
`WP-VW-W4-FIX-f-product-stock-quantity.md` §0).

**Kaynak bugün yok.** Veriyi ayrı stok paketi toplar ve sunar (plan adı RC-10; paketi ve kimliği henüz açılmadı). Uç adını, alan adlarını, birimi, tazelik kuralını ve yetkiyi **o paketin sözleşmesi**
belirler; burada ad uydurulmaz. DL-6 o sözleşme donmadan başlamaz.

**Kim sahiplenir (öneri):** ekrandaki satır **bu paketin DL-6'sıdır**, veri RC-10 paketinindir. MOD-0168-FU03 adayı ayrıca açılmaz: aynı satırı ikinci bir paket yazardı. RC-10 kimliğini ve evini kendi
araştırmasıyla alır (DCP-002).

| Durum | Ürün satırının altında |
|---|---|
| depo ve ürün seçili, kayıt var | "Depoda 120 kutu · 27.12.2026" |
| kayıt var, adet 0 | "Depoda yok · 27.12.2026" |
| kaynak kurulu, bu depo ve ürün için kayıt yok | "Stok bilgisi yok" |
| hiç stok kaynağı kurulmamış | satır **hiç çizilmez**; yer tutucu yok |
| okuma başarısız | "Stok bilgisi alınamadı"; "Stok bilgisi yok" ile karıştırılmaz |
| satırın depodan çıkacak kutusu (adet + MF kutuları) depodakinden fazla | uyarı: "Depoda 120 kutu var, 150 gerekiyor." Kaydetmeyi, imzayı ve gönderimi **engellemez** |

- **Tarih zorunludur:** tarihi olmayan kayıt gösterilmez, "Stok bilgisi yok" sayılır. Tarih ve sayı kullanıcının dilinde yazılır.
- Adet bilgi amaçlıdır: ayırma yapılmaz, siparişe, belgeye ve e-postaya yazılmaz, onay gereğini değiştirmez.
- **Yetki:** temsilci yalnız kendi ülkesinin depolarının adedini görür; ülke kuralı MOD-0168-FU02 DL-3'ünkidir. Yanıt yalnız sorulan depo ve ürünü taşır; başka depo ya da distribütör hakkında ad, sayı
  ya da kayıt varlığı söylemez. Başka ülkenin ve başka kiracının deposu, var olmayan depoyla aynı yanıtı alır.
- Kilitli (gönderilmiş) kartta adet gösterilmez: o günün bilgisi değildir.

## 5. Repo Scope

| Yol | Dilim |
|---|---|
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/Commercial/PreOrder.cs` | DL-1, DL-5 (`GroupQuantities`, onay nedeni) |
| `services/Diten.CrmService/src/Diten.CrmService.Domain/Repositories/Commercial/IPreOrderRepositories.cs` | DL-1, DL-3, DL-5 |
| `services/Diten.CrmService/src/Diten.CrmService.Persistence/DependencyInjection.cs` (eşleme, indeks) | DL-1, DL-5 (eşleme) |
| `services/Diten.CrmService/src/Diten.CrmService.Persistence/Repositories/Commercial/PreOrderRepositories.cs` | DL-1, DL-3, DL-5 |
| `services/Diten.CrmService/src/Diten.CrmService.Application/Features/Commercial/PreOrders/` | DL-1, DL-3, DL-4, DL-5 (gönderim, kopyalama, önizleme, onay servisi, modeller) |
| `services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/Commercial/PreOrderControllers.cs` | DL-1 (süzgeç), DL-4 (uç) |
| `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/Commercial/PreOrders/` | DL-1, DL-3, DL-4, DL-5 |
| aynı klasörde `PreOrderFu01WithdrawTests.cs:411-436`: kapalı sözleşme testi yanıt alanlarını ve hata kodlarını birebir sayar; `GroupId` ve dört kod bilerek eklenir | DL-1 (DL-3'ün `groupCount`'u satır tipindedir, bu test onu saymaz) |
| `frontend/Diten.Web/Resources/Views/Commercial/CommercialRules*.resx` (8 dosya): `PreOrdersWebTests.cs:374` metinleri CRM kodlarıyla birebir karşılaştırır, kodla aynı dilimde gelir | DL-1 |
| `scripts/golive/` (geri dönüş betiği, yazılacak) | DL-1, DL-5 |
| `frontend/Diten.Web/Controllers/Commercial/PreOrdersController.cs` | DL-2, DL-3, DL-4 (DL-5'te değişmez: önizleme gövdesi aynen iletilir) |
| `frontend/Diten.Web/Views/Commercial/PreOrders/`, `frontend/Diten.Web/wwwroot/assets/js/Commercial/PreOrders/` | DL-2, DL-3, DL-4, DL-5, DL-6 |
| `frontend/Diten.Web/Resources/Views/Commercial/PreOrders/PreOrdersIndex*.resx` (8 dosya) | DL-2, DL-3, DL-4, DL-5, DL-6 |
| `frontend/Diten.Web/Services/Help/PageHelpCatalog.cs`, `frontend/Diten.Web/Resources/PageHelpResource*.resx` | DL-2, DL-3, DL-5, DL-6 |
| `frontend/Diten.Web/appsettings.json` (ayar, kapalı) | DL-2 |
| `frontend/Diten.Web.Tests/Controllers/PreOrdersWebTests.cs`, `frontend/Diten.Web/tests/` (vitest) | DL-2, DL-3, DL-4, DL-5, DL-6 |
| stok okumasının sunucu ve vekil dosyaları | DL-6: stok paketinin sözleşmesi donunca yazılır; şimdi ad verilmez |

## 6. Protected Paths

`Features/Commercial/Pricing/**` (MOD-0156; yalnız tüketim), `Features/Account/**` (yalnız okuma), `gateway/**`, `services/Diten.Platform/**`,
`_Layout.cshtml`, `_LayoutTenantShell.cshtml`, `.antigravity/**`.

## 7. Dependencies

| Bağımlılık | Dilim | Durum |
|---|---|---|
| MOD-0168-FU01 (tekrar anahtarı, geri çekme, depo seçici) | hepsi | karşılandı: main'de |
| MOD-0168-FU02 DL-1 | hiçbiri | beklenmez; imza kuralının depo koşulu bu paketin DL-1'indedir (§4.5), hangisi önce birleşirse öteki uyar (§19) |
| MOD-0168-FU02 DL-2 (depoya göre fiyat) | DL-4 | kod yok; onun beklediği: MOD-0168-FU02 DL-1, MOD-0156-FU04 DL-1 ve DL-2 |
| MOD-0168-FU02 DL-3 (temsilcinin ülkesi) | DL-4, DL-6 | kod yok; başka dilim beklemez. DL-2'nin canlıya açılmasıyla ilişkisi K-MD-6 |
| Sahip yanıtları | hepsi | tamam: K-MD-1…K-MD-9, 2026-12-28 (§18) |
| Depo stoku veri paketi (RC-10) | DL-6 | paketi ve kimliği yok; sözleşmesi donmadan DL-6 başlamaz. Başka dilim beklemez |
| MOD-0168-FU01 FIX-a (`wp/mod0168-fu01-fix-a`, d1bc248b1) | DL-1 | **bekleniyor:** main'de değil; önce o birleşir (§19). 10 Ocak hedefi buna bağlıdır |
| Mockup (K-MD-4) | DL-2 | **kabul edildi**, Düzen 1 (2026-12-28; §11). Brief: `execution/domains/commercial-suite/work-packs/mockups/multi-depot-pre-order/BRIEF-multi-depot-pre-order.md` (yeni) |
| Mobil ekip | — | DL-1 test ortamında olunca başlayabilir. **`groupId` gönderen mobil sürüm, DL-3 ve DL-5 canlıda olmadan yayımlanmaz.** Bölünen miktar kuralı ve yöneticinin öteki siparişleri görmesi sunucudadır |
| Denetim izi | — | var, yol b — engel yok |

**`seller-list` kapısı:** MOD-0168-FU02 §7 kapıyı kendi formunun (DL-6) canlıda olmasına bağlar. Çok depolu ekran açıksa aynı koşul bu paketin **DL-4'ünü de**
kapsar: `priceState` ve `ruleState` metinleri bu ekrana orada gelir.

## 8. Runtime Constraints

- CRM 5061; Web ve mobil Gateway (5000) üzerinden.
- **Kiracı:** grup sorgusu `TenantId` ile sınırlıdır. Başka kiracının siparişi 404; başka kiracının grup kimliğiyle süzgeç boş liste.
- **Görünürlük:** grup kimliği ek hak vermez. Süzgeç, sayı ve kardeş bölümü bugünkü kapsam kuralından geçer
  (`PreOrders/Handlers/QueryHandlers/PreOrderQueryHandlers.cs:58-87`). Tek bilinçli istisna: bölünen miktar tablosu, siparişi görebilen kişiye toplama giren kardeşlerin numarasını, deposunu ve o ürünün
  adedini yazar (K-MD-7, §4.6); kardeşi açma hakkı doğmaz.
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
| `_Form.cshtml`, `Edit.cshtml` | değişmez; tek sipariş düzenlemesi | — |
| `form.js`, `preorders-core.js`, `preorders-ui.js`, `approve.js` | yeni onay nedeni ve toplamlar. Bugün tanınmayan neden iki yerde "yumuşak sınır" diye yazılır (`form.js:177`, `preorders-ui.js:316`), iki yerde hiç yazılmaz (`preorders-core.js:147`, `:214-216`); dördü de düzeltilir. Bölünen miktar tablosu kardeşlerin numara, depo ve adedini bağlantısız yazar. Kayıtlı taslak bugünkü formda açılınca önizlemeye `preOrderId`, ekranda seçili `depotAccountId` ve gruplu ise `groupId` de gider | DL-5 |
| `PreOrdersController.cs` | yeni sayfa yolu `/Commercial/PreOrders/Group/{groupId}` (`read` **ve** `create` izni); vekil `Idempotency-Key` başlığını iletir (bugün iletmiyor; `CrmGatewayProxy.cs:36-37` başlık kabul ediyor); `groupId` süzgeci | DL-2 |
| `_DataTable.cshtml`, `index.js`, `PreOrdersController.cs` satır alanları | işaret ve süzgeç; BL-440 dokunma protokolü uygulanır | DL-3 |
| `Details.cshtml`, `Approve.cshtml`, `details.js`, `approve.js` | "Birlikte açılan diğer siparişler" | DL-3 |
| `group-form.js` (yeni, DL-2'den) | depo seçerken fiyat karşılaştırması; `priceState` ve `ruleState` metni | DL-4 |
| `group-form.js`, `group-core.js` (yeni, DL-2'den) | kartta bölünen miktar satırı | DL-5 |
| aynı dosyalar (yeni, DL-2'den) | ürün satırının altında depodaki adet ve uyarı (§4.13) | DL-6 |

**Kabul edilen mockup:** `Cok Depolu On Siparis (standalone).html`, SHA-256 `e72d103d10fe3cbbfe258616e8dd7e20b1190737b8adcf6f2df8c11d267146ff`; depoda değildir, sahiptedir. **Düzen 1:** tek ürün tablosu,
depo satırda seçilir, kartlar altta kendiliğinden oluşur. Düzen 2 yapılmaz. Mockup ile fark çıkarsa bu paket geçerlidir. Depodaki adet mockup'ta yoktur (karar sonradan geldi); yeri §4.13'tedir.

**Durum rozeti renkleri ürünündür**, mockup'ınki değil: `preorders-core.js:13-21` (ör. onay bekliyor `warning`, onaylandı `info`, iletildi `success`).

**Formun akışı**

1. Eczane seçilir. Ziyaretten gelindiyse `visitId` bütün siparişlere yazılır.
2. Ürün satırında adet, MF, iskonto ve **depo** girilir. Son seçilen depo sonraki satıra önerilir, değiştirilebilir.
3. Ekran satırları depoya göre kartlara ayırır (kart = sipariş, §4.7): depo, ürünler, önizleme sonucu, onay gerekip gerekmediği, teslim tarihi, not.
4. "Kaydet" yeni kartları **sırayla** oluşturur, değişenleri günceller, değişmeyene istek göndermez. Adres ilk istekten önce `/Commercial/PreOrders/Group/{groupId}` olur; sayfa yenilense de iş kaybolmaz (§4.4).
5. Eczacı özetin sonuna kadar iner ve altına imzalar (§4.5).
6. Sonucu bilinmeyen kart kilitlidir; o sonuçlanana dek imza alınmaz. Kodlu 503 bu sınıfa girmez (§4.4).
7. "Hepsini gönder" siparişleri sırayla gönderir; sonuç kart kart yazılır. Düğme, **gönderilebilir en az bir kart** varken açıktır;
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
| var olan taslağa ekleme | birleşen satırlar en çok 50; not, tarih ve ziyaret bağı farklıysa seçim zorunlu (§4.4) | ekran durdurur, istek gitmez; sunucuda mevcut 400 |
| depodaki adet (DL-6) | satırın adedi + MF kutuları depodakinden fazla olabilir | hata değil, ekran uyarısı |
| depo | taslakta isteğe bağlı, gönderimde zorunlu (mevcut); çok depolu ekran her ürün için ister | 400 (mevcut) |
| `groupId` (önizleme, DL-5) | yok ya da çağıranın grubu. `preOrderId` tek başına da gelebilir (kopya); `groupId` de geldiyse o grupta olmalı | 400 `pre_order_group_invalid` |
| `preOrderId` (önizleme, DL-5) | çağıranın kendi siparişi | 404, olmayan siparişle aynı yanıt; toplam ve numara verilmez |
| bölünen miktar (gönderim, DL-5) | toplam sınırı geçerse hata **değildir** | 200, `pending_approval`, neden `group-quantity` |
| `skuIds`, `depotAccountIds` (DL-4) | 1–50, 1–20; bu kiracının deposu ve temsilcinin ülkesinde | 400; depoda `pre_order_depot_invalid` |

## 13. Failure Path to Verify

| Yol | Beklenen |
|---|---|
| üç siparişten ikincisi 400 alıyor | birinci ve üçüncü oluşur; ikinci kart hatasını gösterir, düzeltilip aynı gruba oluşturulur |
| oluşturma yanıtı kayboldu (0, 502, 504, kodsuz 503) ya da 500 geldi | aynı anahtar ve gövdeyle tekrar aynı siparişi döner; grupta tek kayıt vardır |
| oluşturma yanıtı kayboldu, kart **sonra değişti** | önce eski anahtar ve eski gövde gider; değişiklik dönen siparişe `PUT` ile yazılır; depoya tek sipariş vardır |
| oluşturma 502 aldı, tekrarı 401 aldı | yeni anahtar üretilmez; oturum açılınca eski istek sorulur |
| oluşturma kodlu 503 `pre_order_context_unavailable` aldı | kart kilitlenmez, imza kapanmaz; aynı anahtarla yeniden denenir |
| aynısı, ama anahtarın önceki denemesinin sonucu bilinmiyor | kart kilitli kalır |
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
| aynı anahtar, farklı `groupId` | 422 `pre_order_idempotency_key_reused` (mevcut); ekran grubu yeniden okur, kendiliğinden yeni anahtar üretmez |
| üç siparişten birinin deposunun e-postası yok | ikisi gönderilir; o sipariş 422 ile taslak kalır |
| birinin iskontosu sert sınırı aşıyor | yalnız o 422 alır; ötekilerin sonucu değişmez |
| sınır 50, iki depoya 40 + 40, kendiliğinden onay açık (DL-5) | ikisi de onaya gider, neden `group-quantity`, toplam 80 |
| aynı durum, iki gönderim aynı anda (DL-5) | ikisi de onaya gider |
| 40 kendiliğinden onaylandı ve iletildi, sonra gruba 40 daha eklendi (DL-5) | ilki aynen kalır; ikincisi onaya gider |
| kardeşlerden biri reddedildi ya da iptal edildi, öteki yeniden gönderiliyor (DL-5) | reddedilen ve iptal edilen toplama girmez |
| 40 + 40'tan ikincisi reddedildi, temsilci onu kopyalayıp gönderdi (DL-5) | kopya grupsuzdur ama toplam 80'dir: onaya gider |
| ikisi de reddedildi, ikisi de kopyalandı (DL-5) | iki kopya birbirini sayar; ikisi birden onaysız geçmez |
| kopya onaysız geçti (toplam 50), sonra gruptaki kardeşin adedi artırılıp gönderildi (DL-5) | kopya sayılır: kardeş onaya gider |
| kaynak onaydayken alınmış kopya (kayıt olarak hazırlanır), sonra kaynak iptal edildi (DL-5) | kopya iki durumda da toplama girer: onaya gider |
| kaynağı iletilmiş kopya (kayıt olarak hazırlanır), sınır içinde (DL-5) | toplam ölçülmez, kendiliğinden onaylanır; kardeşin toplamına da girmez |
| kopya da reddedildi, yeniden kopyalandı (DL-5) | zincir gruba kadar izlenir; yine onaya gider |
| onaycı, kendiliğinden onaylanmış ya da taslak kardeşi göremiyor (DL-5) | tabloda numara, depo ve adet yazar; kardeşin kendisi 404 |
| iki gönderim sürerken iki siparişin adedi artırıldı (DL-5) | ikisi birden onaysız geçmez |
| toplam aşılamaz sınırın üstünde, her satır altında (DL-5) | reddedilmez, onaya gider |
| satırın kendisi aşılamaz sınırın üstünde (DL-5) | 422, bugünkü gibi |
| onaycı gönderimde bulunamadı, sonra bulundu (DL-5) | toplam ve sınır onay ekranında durur |
| o depoda başka cihazdan açılmış taslak var, "Taslakları kaydet"e basıldı | girilenler taslağa eklenir, eski satırlar durur; aynı ürün varsa uyarı |
| aynı durum, kartın notu ya da tarihi taslağınkinden farklı | ekran sorar; seçim yapılmadan istek gitmez. Boş kart taslağın değerini silmez |
| aynı durum, birleşen satırlar 50'yi aşıyor | ekleme yapılmaz, taslak değişmez, açık hata metni yazar |
| bir oluşturmanın sonucu bilinmiyor, eczacı imzalamak istiyor | imza kapalı, nedeni yazar |
| stok kaynağı kurulmamış; kayıt yok; okuma başarısız (DL-6) | satır yok; "Stok bilgisi yok"; "Stok bilgisi alınamadı". Üçünde de sipariş gönderilir |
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
| yönetici grubun yalnız bir kısmını görebiliyor | sayı ve bağlantılı liste yalnız gördüklerini içerir; bölünen miktar tablosu §4.6'daki üç bilgiyi ayrıca yazar |
| ayar kapatıldı, gruplu taslaklar var | bugünkü formda tek tek açılır, düzenlenir, gönderilir |
| yetkisiz | 403 |

## 14. Authorization Convention

Yeni izin anahtarı yok. Aktör `tenant_user`; PKS-001 (`PreOrders/PreOrderPermissions.cs:7-15`).

| İş | Anahtar |
|---|---|
| oluşturma, düzenleme, imza, önizleme, depo fiyatları | `commercial.pre-orders.create` |
| grup sayfası (kayıtlı grubu açma) | `commercial.pre-orders.read` **ve** `commercial.pre-orders.create`: liste ve ayrıntı okuması `read` ister (`PreOrderControllers.cs:31-32`, `:91-92`) |
| gönderme | `commercial.pre-orders.submit` |
| grup süzgeci, kardeş bölümü | `commercial.pre-orders.read` |
| iptal, onay | `commercial.pre-orders.cancel`, `commercial.pre-orders.approve` (aynen) |
| depodaki adet (DL-6) | anahtarı stok paketi belirler; burada yeni anahtar yazılmaz |

## 15. Gateway / API Routing Decision

Gateway değişikliği **gereksiz**: `/api/commercial/pre-orders` ve `/api/commercial/pre-orders/{everything}` rotaları GET ve POST ile var
(`ocelot.json:3831-3891`); DL-4'ün ucu ikincisine girer. `integration-agent` işi yok.
DL-6 için karar stok paketinin sözleşmesiyle verilir.

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Aynı `groupId` ile üç ayrı depoya oluşturulan üç sipariş üç ayrı numara, tek depo ve kendi satırlarını taşır (S-1).
- [ ] AC-2 (zorunlu) — `groupId` göndermeyen istemcinin oluşturma, düzenleme, kopyalama ve gönderme istekleri aynen çalışır; önceki sürümde saklanmış tekrar anahtarı aynı siparişi döner. AC-33 ile gruplu sipariş ve kopyası hariç (AC-35, AC-50) (S-2).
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
- [ ] AC-15 (zorunlu) — Web her oluşturma isteğinde siparişe özgü `Idempotency-Key` gönderir ve vekil onu CRM'e iletir; sonuç bilinmiyorken (0, 500, 502, 504, kodsuz 503) kart değişse de önce eski anahtar ve eski gövde gider, değişiklik `PUT` ile yazılır; yeni anahtar yalnız kesin 4xx'ten sonra üretilir; `pre_order_idempotency_key_reused` alınca grup yeniden okunur ve kendiliğinden yeni anahtar üretilmez; sayfa yenilenince anahtar, gövde ve `groupId` korunur (S-15).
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
- [ ] AC-35 (zorunlu) — Kendiliğinden onay açıkken sınır 50 ve iki depoya 40 + 40 ise iki sipariş de `group-quantity` nedeniyle yöneticiye gider; 25 + 25 kendiliğinden onaylanır (S-35).
- [ ] AC-36 (zorunlu) — Toplama yalnız aynı kiracının, aynı temsilcinin, aynı grubun, aynı ürününün etkin siparişleri girer (kopya: AC-50): taslak sayılır; reddedilen, iptal edilen, başka gruptaki ve kopya olmayan grupsuz sipariş ile MF kutuları sayılmaz; sipariş kendini iki kez saymaz (gerçek Mongo ile) (S-36).
- [ ] AC-37 (zorunlu) — Önce kendiliğinden onaylanmış ya da iletilmiş kardeş toplama girer; kendi durumu, onayı ve e-postası değişmez (S-37).
- [ ] AC-38 (zorunlu) — Toplam aşılamaz sınırı geçer, satırların hiçbiri geçmezse sipariş reddedilmez, yöneticiye gider; satırın kendisi geçerse 422 `pre_order_hard_limit` (K-MD-9) (S-38).
- [ ] AC-39 (zorunlu) — Sınırı aşan iki kardeş aynı anda gönderilince ikisi de yöneticiye gider; iki gönderim sürerken iki siparişin adedi 10'dan 40'a çıkarılırsa (sınır 50) ikisi birden onaysız geçmez (gerçek Mongo ile) (S-39).
- [ ] AC-40 (zorunlu) — `groupId` ile önizleme, saklı kardeşler için gönderimle aynı onay gereğini ve toplamı verir; başkasının grubunda 400, başkasının `preOrderId`'sinde 404 döner; ikisinde de toplam ve sipariş numarası sızmaz; `groupId` göndermeyen önizleme bugünkü yanıtı verir, gruplu sipariş ve kopyası hariç (AC-35, AC-50); gruplu taslağın deposu bugünkü formda değiştirilip henüz kaydedilmemişse `depotCount` yeni depoyu sayar (S-40).
- [ ] AC-41 (zorunlu) — Onay ekranı, kart ve bugünkü form ürünü, toplamı, sınırı ve türünü 7 dilde yazar; yeni nedeni "yumuşak sınır" diye göstermez; onaycı sonradan bulunduğunda da toplam görünür (S-41).
- [ ] AC-42 (zorunlu) — Boş `GroupQuantities` belgeye yazılmaz, dolu olan aynen okunur; geri dönüş betiğinden sonra alan ve yeni neden kalmaz (gerçek Mongo ile) (S-42).
- [ ] AC-43 (zorunlu) — O depoda zaten taslak varsa "Taslağa kaydet" de "Taslakları kaydet" de girilenleri taslağa ekler; taslağın satırları, notu, tarihi ve ziyaret bağı durur; not, tarih ya da ziyaret farklıysa ekran sorar; aynı ürünün adedi toplanmaz, ekran uyarır; birleşen satırlar 50'yi aşarsa istek gitmez, taslak değişmez ve ekran nedeni yazar (S-43).
- [ ] AC-44 (zorunlu) — Sonucu bilinmeyen kart kilitlidir ve sonuçlanana dek hiçbir siparişe imza kaydı gitmez; kodlu 503 `pre_order_context_unavailable` kartı kilitlemez, imzayı kapatmaz ve aynı anahtarla yeniden denenir (S-44).
- [ ] AC-45 (zorunlu) — Aşılamaz sınırı aşan sipariş imza özetinde yoktur ve imzalanmaz; reddedilen ve iptal edilen genel özete ve 5 depo sınırına girmez; kutu toplamı MF kutularını içermez (S-45).
- [ ] AC-46 (zorunlu) — Durum rozetleri ürünün bugünkü renk ve simge tablosundan gelir (S-46).
- [ ] AC-47 (zorunlu) — Depo seçilince satırın altında adet ve tarih yazar; 0 "Depoda yok"tur; kayıt yok, tarih yok, okuma hatası ve kaynak kurulmamış halleri §4.13'teki gibi ayrıdır; metin, tarih ve sayı 7 dilde doğrudur (S-47).
- [ ] AC-48 (zorunlu) — Depodan çıkacak kutu (adet + MF kutuları) depodakinden fazlaysa uyarı çıkar (stok 11, "10+2" → uyarı); kaydetme, imza, gönderim ve onay gereği değişmez (S-48).
- [ ] AC-49 (zorunlu) — Başka ülkenin ya da başka kiracının deposunun adedi görülmez, yanıt var olmayan deponunkiyle aynıdır; yanıt sorulmayan depo ya da distribütör hakkında bilgi taşımaz; adet belgeye ve e-postaya yazılmaz (S-49).
- [ ] AC-50 (zorunlu) — Kendiliğinden onay açıkken sınır 50 ve 40 + 40'ta ikinci sipariş reddedilip ya da iptal edilip kopyalanınca kopya `group-quantity` ile yöneticiye gider; kopyanın kopyası da; ikisi de reddedilip ikisi de kopyalanırsa ikisi birden onaysız geçmez; kopyadan sonra gönderilen kardeş kopyayı da sayar; kopyanın önizlemesi aynı sonucu verir; grupsuz siparişin kopyası bugünkü gibi değerlendirilir, kopyaları birbirine toplanmaz; başka temsilcinin siparişini kopyalayan yalnız kendi siparişleriyle ölçülür ve temsilcinin toplamına ve tablosuna girmez; eczanesi değiştirilen kopya da toplanır; kaynak onaydayken alınmış kopya, kaynak sonra iptal edilse de toplama girer; iletilmiş kaynağın kopyası fazladan onaya gitmez ve kardeşin toplamına girmez (bu iki koşunun kaydı testte hazırlanır); kaynak kimliği kopyanın ilk yazımındadır (gerçek Mongo ile) (S-50).
- [ ] AC-51 (zorunlu) — Sipariş ve önizleme yanıtındaki `groupQuantities` tam olarak §4.6'daki alanları taşır ve `total` = kendi adedi + `orders[].quantity` toplamıdır; temsilcisi bölge ekibinde olmayan onaycı, kendiliğinden onaylanmış ve taslak kardeşin numarasını, deposunu ve adedini görür, ama o siparişi açınca 404 alır; bilgi depo ve eczane belgesine ve e-postalara yazılmaz (gerçek Mongo ile) (S-51).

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
| S-15 | Sabotaj: vekilde başlığı düşür; ayrı koşuda kart değişince yeni anahtar üret; ayrı koşularda 500'ü, 502'yi, 401'i kesin hata say; ayrı koşuda `key_reused`'da kendiliğinden yeni anahtar üret; ayrı koşuda yenilemede anahtarı unut | AC-15 |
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
| S-35 | Sabotaj: toplam ölçümünü kaldır; ayrı koşuda sınıra eşit toplamı aşım say | AC-35 |
| S-36 | Sabotaj: taslakları sayma; ayrı koşularda reddedileni say, iptal edileni say, grup süzgecini kaldır, kiracı süzgecini kaldır, temsilci süzgecini kaldır, ürün süzgecini kaldır, MF kutularını ekle, siparişin kendisini iki kez say | AC-36 |
| S-37 | Sabotaj: onaylanmış kardeşi sayma; ayrı koşuda onu da onaya çevir | AC-37 |
| S-38 | Sabotaj: toplamdaki aşılamaz sınırı 422 yap; ayrı koşuda kendi satırının 422'sini onaya çevir | AC-38 |
| S-39 | Sabotaj: kardeşleri kendi siparişinden **önce** oku; ayrı koşuda yalnız gönderilmiş kardeşleri say. Test iki gönderimi iki okumanın arasında aynı noktada bekletir, o sırada iki siparişin adedini değiştirir **ve ikisini yeniden imzalar** (adet değişikliği imzayı siler), sonra ikisini birden bırakır. Gönderimler `expectedVersion` **taşımaz**; yoksa sabotajlı kod 409 ya da 422 alır ve test yeşil kalırdı | AC-39 |
| S-40 | Sabotaj: önizlemede toplamı ölçme; ayrı koşuda grubun sahibini denetleme; ayrı koşuda `preOrderId`'nin sahibini denetleme; ayrı koşuda sunucuda `depotAccountId`'yi yok say; ayrı koşuda bugünkü formdan `depotAccountId` gönderme | AC-40 |
| S-41 | Sabotaj: nedeni eski eşlemede bırak; ayrı koşuda onaycı yeniden bulunurken toplamı taşıma | AC-41 |
| S-42 | Sabotaj: boş listeyi yazdır; ayrı koşuda betikten yeni alanı çıkar | AC-42 |
| S-43 | Sabotaj: taslağın satırlarını girilenlerle değiştir; ayrı koşuda aynı ürünün adedini topla; ayrı koşuda boş kartın notunu gönder; ayrı koşuda farklı tarihte sormadan kartınkini yaz; ayrı koşuda 50 sınırını kaldır | AC-43 |
| S-44 | Sabotaj: bilinmeyen sonuç varken imzayı aç; ayrı koşuda kartı düzenlenebilir bırak; ayrı koşuda kodlu 503'ü "sonuç bilinmiyor" say | AC-44 |
| S-45 | Sabotaj: aşılamaz sınırdakini özete koy; ayrı koşuda reddedileni toplama kat; ayrı koşuda MF kutularını ekle | AC-45 |
| S-46 | Sabotaj: onay bekleyenin rengini mockup'takiyle değiştir | AC-46 |
| S-47 | Sabotaj: 0'ı "bilgi yok" yaz; ayrı koşuda tarihsiz kaydı göster; ayrı koşuda okuma hatasını "bilgi yok" say; ayrı koşuda kaynak yokken satırı çiz | AC-47 |
| S-48 | Sabotaj: adet fazlayken gönderimi kapat; ayrı koşuda uyarıyı kaldır; ayrı koşuda MF kutularını karşılaştırmadan çıkar | AC-48 |
| S-49 | Sabotaj: ülke denetimini kaldır; ayrı koşuda kiracı süzgecini kaldır; ayrı koşuda yanıta öteki depoların kayıt sayısını ekle; ayrı koşularda adedi depo belgesine ve e-postaya yazdır | AC-49 |
| S-50 | Sabotaj: kopyayı yalnız kendi satırlarıyla ölç; ayrı koşuda grupsuz siparişin kopyalarını birbirine topla; ayrı koşuda kopyada temsilci süzgecini kaldır; ayrı koşuda eczanesi değişen kopyada zinciri kes; ayrı koşuda zinciri bir adımda kes; ayrı koşuda öteki kopyaları sayma; ayrı koşuda kopyaları yalnız kopya gönderilirken say; ayrı koşuda iptal edilen kaynağı iletilmiş say; ayrı koşuda onaydaki kaynağı iletilmiş say; ayrı koşuda iletilmiş kaynağın kopyasını da topla; ayrı koşuda kaynağın durumunu yalnız kopya gönderilirken denetle; ayrı koşuda önizlemede kaynağa bakma; ayrı koşuda kaynak kimliğini ikinci yazıma bırakıp o yazımı düşür | AC-50 |
| S-51 | Sabotaj: kardeş listesini görünürlük süzgecinden geçir; ayrı koşuda taslağı listeden çıkar; ayrı koşuda kardeşin kimliğini ekle; ayrı koşuda onaycıya kardeşi açtır; ayrı koşularda listeyi depo belgesine ve e-postaya yazdır | AC-51 |

**Nerede:** kural, sözleşme ve gerçek Mongo testleri CRM test projesinde; vekil ve metin testleri `PreOrdersWebTests.cs`'te; ekran kuralları `group-core.js` (yeni) için
vitest'te (`web-js-tests` iş akışı). Yalnız ekran kopyasını ölçen test kanıt sayılmaz.

**Canlıya yakın deneme:** iki farklı depoyla iki sipariş → bir imza → hepsini gönder → iki ayrı depo e-postası, iki ayrı onay satırı; birinin iptali ötekini değiştirmez.
Sınırı bilinen bir ürünü iki depoya bölüp gönder → iki sipariş de yöneticiye düşer, yönetici toplamı ve öteki siparişin numarasını, deposunu, adedini görür. Birini reddet, kopyala, gönder → kopya da yöneticiye düşer.

## 18. Ready-for-dev Checklist

- [x] Künye, düzen, doğrulama, hata yolu, yetki, Gateway, denetim bölümleri yazılı.
- [x] Tur gerekiyor mu: tur yok (UXH-001).
- [x] Kayıt defteri satırı var (`ready-for-dev`).
- [x] Sahip kararları K-MD-1, K-MD-2, K-MD-4, K-MD-5, K-MD-6 (2026-12-28).
- [x] Sahip kararı K-MD-3: en çok 5 depo (2026-12-28).
- [x] Mockup kabulü: Düzen 1 (2026-12-28, K-MD-4).
- [x] Sahip kararı K-MD-7: evet (2026-12-28).
- [x] Sahip kararı K-MD-8: depodaki adet görünsün (2026-12-28); DL-6.
- [x] Sahip kararı K-MD-9: yalnız toplam aşılamaz sınırı geçerse yöneticiye (2026-12-28); DL-5.
- [ ] CT-APR-02 bağımsız inceleme (tur 1: KOŞULLU, 15 bulgu revizyon 2 ve 3'te kapandı; tur 2: KOŞULLU, 10 bulgu revizyon 4'te işlendi; tur 3: KOŞULLU, 5 bulgu revizyon 5'te işlendi; tur 4: UYGUN, 1 düşük bulgu revizyon 6'da kapandı; bu sürümün kapanış incelemesi bekliyor).
- [x] `ready-for-dev` sahip kararı («geçir» — Beste, 2026-12-28).
- [ ] Aynı SHA'ya CT-APR-01 onay satırı ve ayrı kod izni.

### Sahip kararları

| No | Soru | Öneri | Günlük örnek | Durum |
|---|---|---|---|---|
| K-MD-1 | Eczacı bütün siparişler için bir kez mi imzalasın, her sipariş için ayrı ayrı mı? | **Bir kez.** İmzanın üstünde bütün siparişler görünür; imza her siparişin belgesine ayrı basılır. Sonradan değişen sipariş yeniden imza ister | Eczacı üç depoya giden siparişi tek sayfada görür, tek imza atar; üç depo da imzalı belge alır | **karar:** bir kez — Beste, 2026-12-28 |
| K-MD-2 | Siparişlerden biri gönderilemezse ötekiler gitsin mi? | **Gitsin.** Gidemeyen taslak kalır, nedeni yazar | Üç depodan birinin e-postası kayıtlı değil: ikisi hemen gider, üçüncüsü e-posta tamamlanınca gönderilir | **karar:** gitsin — Beste, 2026-12-28 |
| K-MD-3 | Bir seferde en çok kaç depo? | **5.** Sonradan artırmak küçük iştir | Eczane ürünlerini altı depoya bölmek isterse temsilci altıncısı için ikinci bir ön sipariş açar | **karar:** 5 depo — Beste, 2026-12-28 |
| K-MD-4 | Yeni ekran için önce çizim (mockup) hazırlansın mı? | **Beklenmesin.** Ekran bugünkü formun kartlarından kurulur; ilk hâli test ortamında gösterilir, düzeltme oradan alınır | Çizim beklenirse 10 Ocak zorlaşır; CRM tarafı (DL-1) çizimi beklemez | **karar:** önce mockup — Beste, 2026-12-28 («mockup yaptıralım bir tane»). Mockup **kabul**, Düzen 1 — Beste, 2026-12-28 |
| K-MD-5 | Eczaneye sipariş başına ayrı kopya e-postası gitmesi uygun mu? | **Uygun.** Her e-posta bir deponun belgesidir; birleştirmek ayrı iştir | Üç depoya sipariş veren eczane üç e-posta alır, her birinde bir deponun siparişi vardır | **karar:** uygun — Beste, 2026-12-28 |
| K-MD-6 | Yeni ekran, "yalnız kendi ülkesinin depoları" kuralı (MOD-0168-FU02 DL-3) canlıya çıkmadan açılsın mı? | **Açılsın**, DL-3 de öne alınsın. Ekran bugünküyle aynı depo aramasını kullanır, kural gelince kendiliğinden daralır. "Hayır" denirse 10 Ocak, DL-3'e ve depo ülkelerinin tamamlanmasına bağlanır | Temsilci depo ararken bugün hangi listeyi görüyorsa yeni ekranda da onu görür | **karar:** açılsın — Beste, 2026-12-28 |
| K-MD-7 | Temsilci aynı ürünü birkaç depoya bölünce, adet sınırı siparişlerin **toplamına** da bakılsın mı? | **Bakılsın.** Toplam sınırı geçerse sipariş kendiliğinden onaylanmaz, yöneticiye gider; yönetici öteki siparişleri görür. Bedeli: küçük bir ek dilim (DL-5) ve DL-3'ün de aynı anda canlıda olması (§4.6) | Sınır 50 kutuyken temsilci 40 + 40 kutuyu iki depoya bölerse toplam 80 sayılır, yöneticiye gider | **karar:** evet — Beste, 2026-12-28 |
| K-MD-8 | Depo seçerken o depoda o üründen kaç kutu olduğu görünsün mü? | Sahibin kendi isteği. Adet tarihiyle yazılır, yalnız uyarır; kaynağı ayrı stok paketidir (§4.13) | "Depoda 120 kutu · 27.12.2026"; temsilci 150 yazarsa uyarı görür ama gönderebilir | **karar:** görünsün — Beste, 2026-12-28 («o depoda o üründen kaç adet olduğu bilgisi de olsun bir yerde») |
| K-MD-9 | Bölünen siparişin **toplamı** aşılamaz sınırı geçerse reddetmek yerine yöneticiye gitsin mi? | **Gitsin.** Yalnız toplam geçtiğinde; siparişin kendi satırı geçerse bugünkü gibi reddedilir (§4.6) | Aşılamaz sınır 100: iki depoya 60 + 60 (toplam 120) yöneticiye gider; tek siparişte 120 reddedilir | **karar:** «gitsin» — Beste, 2026-12-28 |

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
| O depoda taslak varsa iki kaydetme düğmesi de girilenleri taslağa ekler | CT kararı, 2026-12-28 (mockup a) | §4.4, AC-43 |
| Sonucu bilinmeyen kart kilitli; o sırada hiçbir sipariş için imza alınmaz | CT kararı, 2026-12-28 (mockup b) | §4.4, §4.5, AC-44 |
| Reddedilen ve iptal edilen genel özete ve 5 depo sınırına sayılmaz | CT kararı, 2026-12-28 (mockup c) | §4.2, §4.6, AC-45 |
| Aşılamaz sınırı aşan sipariş imza özetine girmez | CT kararı, 2026-12-28 (mockup d) | §4.5, AC-45 |
| Kutu toplamına MF kutuları dahil değil | CT kararı, 2026-12-28 (mockup e) | §4.6, AC-45 |
| Durum rozetinde ürünün renkleri geçerli | CT kararı, 2026-12-28 | §11, AC-46 |
| Adet + MF kutuları depodakinden fazlaysa yalnız uyarı | CT kararı, 2026-12-28 | §4.13, AC-48 |
| Kopya gönderilirken kaynağın grubundaki etkin siparişler de toplanır; yeni alan yok | CT kararı, 2026-12-28 (F-16) | §4.6, AC-50 |
| Aynı gruptan alınan **bütün kopyalar** toplanır, gruptaki kardeş gönderilirken de; kaynak kimliği kopyanın ilk yazımında saklanır | CT kararı, 2026-12-28 (F-16) | §4.6, AC-50 |
| Kopya yalnız kaynağı iletilmemişse toplanır (ölçüm anında okunur); iletilmiş kaynağın kopyası yeni sipariştir | CT kararı, 2026-12-28 (F-16) | §4.6, §13, AC-50 |
| DL-5 önizleme girdisine isteğe bağlı `depotAccountId` ekler, bugünkü form da onu gönderir; başkasının `preOrderId`'si 404 | CT kararı, 2026-12-28 (F-27, F-30) | §4.6, §12, AC-40 |
| Eczanesi değişen kopya da toplanır; eczane ölçütü yok | CT kararı, 2026-12-28 (F-28) | §4.6, AC-50 |
| Toplama giren kardeşin yalnız numarası, deposu ve o ürünün adedi onaycıya yazılır; siparişi açma hakkı doğmaz | CT kararı, 2026-12-28 (F-17) | §4.6, §8, AC-51 |
| `groupId` gönderen mobil sürüm DL-3 ve DL-5'i bekler | CT kararı, 2026-12-28 (F-18) | §4.12, §7, Mobil notu |
| 500 bilinmeyen sonuçtur; `key_reused` grubu yeniden okutur; kodlu 503 kaydı oluşturmamıştır | CT kararı, 2026-12-28 (F-20) | §4.4, AC-15, AC-44 |
| Taslağa eklemede taslağın notu, tarihi ve ziyareti korunur, farklıysa sorulur; 50 satır aşılırsa eklenmez | CT kararı, 2026-12-28 (F-23) | §4.4, AC-43 |
| Onay yardımının "öteki siparişlere bakın" cümlesi DL-3'te; dilim sırası aynı | CT kararı, 2026-12-28 (F-25) | §22 |

### Bulgu → nerede kapandı

**Tur 1 (b7b654e8): 15 bulgunun hepsi kapandı** (F-5 revizyon 3'te, ötekiler revizyon 2'de):

| Bulgu | Nerede |
|---|---|
| F-1 kart değişince çift sipariş | §4.4, §13, AC-15, AC-32, Mobil notu 3 |
| F-2 502, 503, 504 ve 409 ayrımı | §4.4, §13, AC-15, AC-19 |
| F-3 depo mu sipariş mi sayılır | §4.2, §12, AC-6, AC-32 |
| F-4 aynı depoda iki sipariş | §4.2, §4.7, AC-14, AC-22 |
| F-5 bölme ile miktar sınırı | **kapandı** (revizyon 3): K-MD-7 "evet"; §4.6, DL-5, AC-35…AC-42 |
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

**Tur 2 (30491d2c): 10 bulgunun hepsi revizyon 4'te işlendi**; tur 3 dokuzunun kapandığını ölçtü, F-24'ün S-39 kısmı revizyon 5'te:

| Bulgu | Nerede |
|---|---|
| F-16 kopya kuralı atlatır | §4.1, §4.6 "Kopya", §13, AC-50 |
| F-17 onaycının göremediği kardeşler | §4.6, §4.9, §8, §13, AC-51 |
| F-18 mobil yayımlama koşulu | Mobil notunun başı, §4.12, §7, Handoff |
| F-19 `groupQuantities` alanları | §4.6 alan tablosu, örnek ve eşleme; §4.12 M-9, M-12; AC-51 |
| F-20 oluşturma yanıtlarının sınıfları | §4.4, §13, AC-15, AC-44, Mobil notu 3 ve hata tablosu |
| F-21 farklı sınır | §4.6 eşzamanlılık satırı ve bilinen sınırlar |
| F-22 aynı temsilci | §4.2, §4.6, AC-36, S-36 |
| F-23 taslağa ekleme | §4.4, §12, §13, AC-43, S-43 |
| F-24 zayıf sabotajlar | S-36, S-39, S-49; AC-39 |
| F-25 FIX-a ve yardım cümlesi | künye, §7, §22, dilim tablosu, Handoff |

**Tur 3 (75de9b27): 5 bulgu revizyon 5'te işlendi**; kapanışını tur 4 ölçtü:

| Bulgu | Nerede |
|---|---|
| F-24 S-39'un ilk koşusu | S-39 |
| F-26 kopya kuralı ile AC-2, AC-40 ve mobil metin | §4.12, AC-2, AC-40, Mobil notunun sonu |
| F-27 önizlemede depo ve başkasının siparişi | §3, §4.6, §4.12 M-9, §12, AC-40, S-40, Mobil notu 4 |
| F-28 eczanesi değişen kopya | §4.6 bilinen sonuç, AC-50, S-50 |
| F-29 sabotajsız iki kopya kuralı | AC-50, S-50 |

**Tur 4 (3da0e59a): UYGUN**; tek düşük bulgu revizyon 6'da kapandı:

| Bulgu | Nerede |
|---|---|
| F-30 bugünkü formun önizlemesinde depo sayısı | §11 `form.js` satırı, AC-40, S-40 |

### Verilmiş kararlar (sahip ve toplantı, 2026-12-21 sonrası; yeniden sorulmaz)

| Karar | Pakette |
|---|---|
| Depo ürün başına seçilir; eczane bir depoya bağlı değildir | §11, AC-14 |
| Her depoya ayrı sipariş, numara, onay ve e-posta | §4.3, AC-1, AC-10 |
| Fiyat depo seçilirken görünür | §4.10, AC-20, AC-29 |
| Depo stoku = deponun ya da distribütörün kendi stoku, bizim ambarımız değil. İlk kapsamda değildi; K-MD-8 ile DL-6 olarak eklendi | §4.13 |
| Temsilci yalnız kendi ülkesinin depolarını görür | §8, AC-25, AC-30 |
| Temsilci kampanya ya da strateji görmez | §8, AC-12 |

## 19. Implementation Notes

- **Plan satırı verilmedi.** Paket istenirken plan yetenek kimliği ve plan MVP'si iletilmedi; dilim tablosu bunu yazar.
- **MOD-0168-FU01 FIX-a ile temas.** O dal (`wp/mod0168-fu01-fix-a`, d1bc248b1; 2026-12-28'de main'de değil) `PreOrderCommandHandlers.cs`, `PreOrderApprovalService.cs`, `PreOrderFu01WithdrawTests.cs` ve
  `PreOrderTestWorld.cs` dosyalarını değiştirir. **Sıra: önce FIX-a, sonra bu paketin DL-1'i.** DL-1 aynı komut dosyasına ve aynı test dosyasına dokunur; ondan sonra satır atıfları kayar.
- **Kapalı sözleşme testi** (`PreOrderFu01WithdrawTests.cs:411-436`) yeni alan ve kodlarla kırmızıya döner. DL-1 onu bilerek ve yalnız `GroupId` ile dört kod kadar günceller; test gevşetilmez. DL-5'in alanları onay gereği ve önizleme tiplerindedir; o test onları saymaz.
- **MOD-0168-FU02 ile temas.** İkisi de `PreOrderCommandHandlers.cs`, `PreOrderModels.cs`, `DependencyInjection.cs` dosyalarına ve kural metni resx dosyalarına dokunur; alanlar ayrıdır.
  Sonra birleşen ötekini alır. Depo değişince imzanın silinmesini hangisi önce birleşirse o yazar (§4.5); AC-33 iki sırada da yeşil kalmalıdır. Onun formda yaptığı "422'de taslağı yeniden oku" işi bu ekranda DL-2'de vardır.
- **MOD-0168-FU02 DL-3 ile temas.** Ortak dosya `PreOrdersController.cs`'tir; `form.js`'e o da dokunur, bu paketin DL-5'i de (onay nedeni ve önizleme gövdesi); sonra birleşen ötekini alır. O dilim formun depo ve eczane aramasını seçici uçlara taşır. Bu ekran aynı Web vekil yolunu çağırır; DL-3 yeni bir yol açarsa sonra birleşen dilim iki formu da ona bağlar.
- **WP-VW-W4-FIX-h ile temas.** O iş ziyaretten açılan formda eczaneyi doldurur ve `form.js` ile `PreOrdersController.cs`'e dokunur. Önce birleşirse DL-2 aynı ön doldurmayı kullanır.
- **DL-5 ve MOD-0156-FU03, MOD-0168-FU02.** Kural depoya, distribütöre ya da ülkeye göre değişince her sipariş, toplamı **kendi** kuralının sınırıyla karşılaştırır. Gönderimdeki değerlendirme girdisi genişlerse ikinci çağrı da aynı girdiyi alır.
- **RC-2, RC-3.** Kural zorunluluğu ve onaycı seçimi sipariş başına çalışır; bu paket ayrıcalık yazmaz.
- **`PreOrderInput` konumsal kayıttır:** `GroupId` sona, varsayılan `null` ile eklenir. Kopyalama komutu kaydı elle kurar (`PreOrderCommandHandlers.cs:717-719`), bu yüzden kopya kendiliğinden grupsuzdur; AC-9 bunu kilitler. DL-5 kaynak kimliğini oluşturma komutunun **iç** alanı olarak ilk yazıma taşır; API girdisi ve parmak izi değişmez.
- **İndeks** kısmi değildir: boş alanı yazılmayan belgeler için ek kural gerekmez, sorgu her zaman kiracı ve grup ile gelir.
- **Hız:** "Hepsini gönder" sırayla çalışır, paralel değil; sonuçlar okunaklı kalır ve aynı kullanıcının istekleri yarışmaz.

## 20. Follow-up Items

- **Depo stoku veri paketi (RC-10):** toplama, yükleme, tazelik, yetki ve okuma sözleşmesi. DL-6 onu bekler (§4.13).
- **Eczane ve dönem bazlı miktar kuralı (MOD-0156):** ayrı ayrı açılan ön siparişlerle bölünen miktar için (§4.6 bilinen sınır).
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
| `CopyPreOrderCommand` | Create | PreOrder | b | değişmez (grup taşınmaz; kaynak kimliği aynı, yalnız ilk yazıma girer) | — |
| `SubmitPreOrderCommand` | mevcut | PreOrder | b | DL-5: + onay nedeni `group-quantity`, ürün, toplam ve sınır (siparişin olay satırı) | — |
| imza, geri çekme, iptal, atma komutları | mevcut | PreOrder | b | değişmez; her kardeş için ayrı satır | — |

DL-4'ün ucu ve DL-6'nın okuması kayıt yazmaz; `preview` gibi denetlenmez.

## 22. Page Help (UXH-001)

| Sayfa kodu | Metin | Dilim |
|---|---|---|
| `COMPREORDERGROUP` (yeni) | 1 ürünleri ve depolarını seçin; 2 her depoya ayrı sipariş oluşur; 3 eczacı özeti görüp bir kez imzalar; 4 gönderin, gidemeyen taslak kalır | DL-2 |
| `COMPREORDERGROUP` (yeni) | 4. adıma: bir ürünü depolara bölünce toplam adet de sınıra bakar | DL-5 |
| `COMPREORDERGROUP` (yeni) | 1. adıma: depodaki adet bilgi amaçlıdır, tarihine bakın | DL-6 |
| `COMPREORDERAPPROVE` | toplam adet nedeniyle gelen siparişte öteki siparişlere bakın | DL-3 |
| `PREORDERS` | "3 depo" işaretinin anlamı | DL-3 |

`Help.{KOD}.Step{n}` metinleri 7 dilde; `PageHelpCatalog.cs:51-54` listesine yeni kod eklenir. `COMPREORDERFORM` değişmez. Tur yok.

## Mobil notu

**Yayımlama koşulu:** **`groupId` gönderen mobil sürüm, DL-3 ve DL-5 canlıda olmadan yayımlanmaz.**
Geliştirme ve test, DL-1 test ortamında olunca başlayabilir.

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

3. Yanıt gelmezse ya da 408, 429, 500, 502, 504 veya kodsuz 503 gelirse sonuç **bilinmiyordur**. Temsilci kartı bu arada değiştirmiş olsa bile önce **eski anahtar ve eski gövdeyle** yeniden sorun; değişikliği
   dönen siparişe `PUT` ile yazın. Yeni anahtarı yalnız `pre_order_…` kodlu bir 4xx'ten sonra üretin (401 ve 403 sayılmaz); yoksa aynı depoya iki sipariş açılabilir. İki ayrık durum
   (`pre_order_idempotency_key_reused`, kodlu 503) aşağıdaki tablodadır.
4. Fiyat ve sınır için her deponun satırlarıyla ayrı `POST /api/commercial/pre-orders/preview` çağırın; `depotAccountId`'yi şimdiden gönderin (bugün yok sayılır; DL-5 depo sayısı, MOD-0168-FU02 fiyat için kullanacak). Kipi ve para birimini her yanıttan ayrı okuyun; farklı para birimlerini toplamayın.
   DL-5'ten sonra `groupId` ve kaydedilmiş siparişte `preOrderId` de gönderin: bölünen ürünün toplamı sınırı geçerse yanıt `group-quantity` nedenini ve `groupQuantities` listesini verir (alanları ve örnek: §4.6). Kopya taslakta yalnız `preOrderId` gönderin. Bu bir hata değildir; sipariş
   gönderilir ve yöneticiye gider.
5. İmzayı bir kez alın, `POST /api/commercial/pre-orders/{id}/signature` ile her siparişe ayrı gönderin. Her zaman `expectedVersion` gönderin; her yanıttaki `version` değerini
   sonraki `expectedVersion` yapın. 409 gelirse sipariş başka yerde değişmiştir: **aynı çizimi yeniden göndermeyin**, siparişi okuyup özeti yenileyin ve yeniden imza alın.
   Sonucu bilinmeyen bir oluşturma varken imza almayın.
   İmzadan sonra depo değişirse de sunucu imzayı siler.
6. `POST /api/commercial/pre-orders/{id}/submit` çağrısını sipariş başına yapın. Biri hata alırsa ötekilere devam edin. Yanıt gelmezse ya da 408, 429, 500, 502, 503, 504 gelirse önce siparişi okuyun; durumu `draft` değilse gitmiştir.
7. Yarım kalan işi `GET /api/commercial/pre-orders?groupId=<uuid>` ile bulun. Liste ürünleri **taşımaz**: her sipariş için ayrıca `GET /api/commercial/pre-orders/{id}` okuyun. Bu okumalar
   `commercial.pre-orders.read`, düzenleme `commercial.pre-orders.create` ister. `can.edit` yanlışsa kartı kilitleyin.

| Kod | Durum | Ne yapmalı |
|---|---|---|
| `pre_order_group_invalid`, oluşturmada | 400 | yeni `groupId` üretin; aynı kimlikle tekrar denemeyin |
| `pre_order_group_invalid`, düzenlemede | 400 | baştan **başlamayın**: siparişi yeniden okuyun, saklı `groupId`'yi kullanın ya da alanı hiç göndermeyin |
| `pre_order_group_depot_taken` | 400 | grubu yeniden okuyun ve o deponun var olan siparişini gösterin. Taslaksa temsilciye gösterin ve girilenleri ona **ekleyerek** `PUT` ile yazın (`PUT` her şeyi değiştirir: taslağın eski satırlarını, notunu, tarihini ve `visitId`'sini de gönderin; farklıysa temsilciye sorun; toplam 50 satırı aşarsa göndermeyin); gönderilmişse yeni grup açın |
| `pre_order_group_pharmacy_mismatch` | 400 | bu eczane için yeni grup açın |
| `pre_order_group_full` | 400 | en çok 5 depo; kalanı için yeni grup açın |
| `pre_order_idempotency_key_reused` | 422 | bu anahtarla bir sipariş **var**: kendiliğinden yeni anahtar üretmeyin, grubu yeniden okuyup o siparişi gösterin |
| `pre_order_context_unavailable` | 503 | bu istek kayıt oluşturmadı: aynı anahtarla yeniden deneyin. Aynı anahtarın önceki denemesinin sonucu bilinmiyorsa madde 3 geçerlidir |

Depodaki adet için sözleşme henüz yok; stok paketi yayımlayacak. Alan adı varsaymayın.

Geri çekme ve iptal sipariş başınadır, uçları aynıdır. `groupId` göndermeyen sürüm bugünkü gibi çalışır; tek fark, imzadan sonra depo
değişince imzanın silinmesidir (M-8), gruplu sipariş ve kopyası hariç (AC-35, AC-50): `groupId` sunucuda saklı olduğu için, Web'de açılmış gruplu bir taslağı
bugünkü sürümle düzenler ya da gönderirseniz yukarıdaki `pre_order_group_…` kodlarını (M-5), `group-quantity` nedenini, yöneticiye gidişi ve `groupQuantities` listesini (M-10…M-12) görebilirsiniz.
Gruplu siparişin kopyasında M-10…M-12 geçerlidir.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek: siparişte grup kimliği, sunucu kuralları, süzgeç, hata metinleri, depo değişince imzanın silinmesi, geri dönüş betiği, mobil sözleşme (AC-1…AC-13, AC-32, AC-33) | Entity Fields, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events, Mobil notu | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-2 | Web çok depolu form: kartlar, tek imza, hepsini gönder, tekrar anahtarı, kapalı başlayan ayar, yardım; kabul edilen mockup Düzen 1 (AC-14…AC-25, AC-34, AC-43…AC-46) | Layout & Shell Contract, Frontend File Contract, Failure Path to Verify, Acceptance Criteria, Test Expectations, Page Help (UXH-001) | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-3 | Liste işareti ve süzgeci, ayrıntı ve onayda kardeş siparişler (AC-26…AC-28; AC-12 yeni alanla yeniden) | Entity Fields, Frontend File Contract, Acceptance Criteria, Test Expectations, Page Help (UXH-001) | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-4 | Depo seçerken fiyat karşılaştırması, fiyat durumu metinleri, ülke kuralının ölçülmesi (AC-29…AC-31; AC-12 yeni uçla yeniden) | Entity Fields, Frontend File Contract, Validation Rules, Acceptance Criteria, Test Expectations | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-5 | Bölünen miktar: toplam adet sınırı geçince yöneticiye; kopyanın kaynağının grubuyla ölçülmesi, önizleme, onay nedeni, onay ekranı (AC-35…AC-42, AC-50, AC-51; AC-12 yeni alanlarla yeniden) | Entity Fields, Frontend File Contract, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events, Page Help (UXH-001), Mobil notu | CT-E2 | plan kimliği yok | plan satırı yok |
| DL-6 | Depodaki adet: ürün satırının altında gösterim ve uyarı; ayrı stok paketini bekler (AC-47…AC-49; AC-12 yeniden) | Entity Fields, Frontend File Contract, Authorization Convention, Acceptance Criteria, Test Expectations, Page Help (UXH-001) | CT-E2 | plan kimliği yok | plan satırı yok |

### Dilim tahmini ve bağımlılık

| Dilim | Beklediği (kod) | MOD-0168-FU02 / MOD-0156-FU04 gerekir mi | Beklediği (sahip yanıtı) | Boyut | Kod süresi (kod ajanı) |
|---|---|---|---|---|---|
| DL-1 | MOD-0168-FU01 FIX-a (main'de değil) | **hayır** | yok | orta (~20 dosya, 8'i resx; ~800 satır) | ~1,25 saat |
| DL-2 | DL-1 | **hayır** | yok (mockup kabul edildi) | orta-büyük (~25 dosya, 15'i resx; ~1.600 satır) | ~2,5 saat |
| DL-3 | DL-1 | **hayır** | yok | orta (~20 dosya, çoğu resx; ~450 satır) | ~1 saat |
| DL-4 | DL-2, MOD-0168-FU02 DL-2 ve DL-3 | **evet** (ve onlar üzerinden MOD-0156-FU04 DL-1, DL-2) | yok | orta (~18 dosya; ~700 satır) | ~1,5 saat |
| DL-5 | DL-1, DL-2 (kart satırı) | **hayır** | yok | orta (~29 dosya, 15'i resx; ~750 satır) | ~1,75 saat |
| DL-6 | DL-2, MOD-0168-FU02 DL-3, stok paketi (RC-10) | MOD-0168-FU02 DL-3 **evet** | yok | sözleşme gelince ölçülür (kaba: ~20 dosya, 15'i resx) | kaba ~1,25 saat |

- **10 Ocak hedefi: DL-1, DL-2, DL-3 ve DL-5 — toplam ~6,5 saat kod**, FIX-a birleştikten sonra. Yeni ekran ancak dördü de canlıda denendikten sonra açılır.
- Hedef dışı: DL-4 (~1,5 saat) ve DL-6 (kaba ~1,25 saat). Altı dilimin toplamı ~9,25 saat. Revizyon 4 iki süreyi artırdı: DL-2 +0,25 (F-20, F-23), DL-5 +0,5 (F-16, F-17, F-19, F-24).
- Önerilen sıra: DL-1 → DL-2 → DL-5 → DL-3; DL-3, DL-2 ile yan yana da yazılabilir (ortak dosya: `PreOrdersController.cs`, resx).
- DL-1 tek başına mobil ekibin işini açar; Web'de görünen değer DL-2 ile gelir.
- Süreler MOD-0168-FU02'nin dilim tablosuna kıyasla **tahmindir**, ölçüm değildir. Derleme ve test dahildir; inceleme, onay, ekran denemesi, canlıya çıkış ve mobil iş dahil değildir.

## Handoff

- **Sahibe:** açık soru yok; kod izni, onay satırından sonra ayrıca istenir.
- **CT'ye:** CT-APR-02 kapanış incelemesi (revizyon 6); **MOD-0168-FU01 FIX-a'nın main'e birleşmesi** (DL-1 onu bekler, 10 Ocak hedefi ona bağlıdır); depo stoku veri paketinin (RC-10) açılması; MOD-0168-FU02 §7'ye DL-4 koşulu (§20); aynı dosyalara dokunan MOD-0168-FU02 dilimleriyle sıra.
- **Mobil ekibe:** "Mobil notu", §4.12 kapalı tablo ve §4.6 alan tablosu. **`groupId` gönderen mobil sürüm, DL-3 ve DL-5 canlıda olmadan yayımlanmaz.**
- **Dağıtım listesine:** önce CRM, sonra Web; `FeatureFlags:EnablePreOrderMultiDepotForm = true` yalnız DL-1, DL-2, DL-3 ve DL-5 canlıda denendikten sonra, elle. **`groupId` gönderen mobil sürüm, DL-3 ve DL-5 canlıda olmadan yayımlanmaz.**
- Bu paket kod, commit, push ya da dağıtım izni değildir.
