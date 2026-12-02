---
id: MOD-0290-FU04
name: Item / Material Master
parent: MOD-0290
parent_name: Product / Item / SKU Master
domain: master-data-management
service: Diten.MdmService + frontend/Diten.Web
shell: tenant
golden_reference: compact
data_mode: server
entity_base: EntityBase
status: ready-for-dev
runtime_code_allowed: true
runtime_code_scope: "Yalniz §28 Teslim dilimleri DL-1, DL-2 ve DL-3 (ITEM-ACTIVATION revizyonu, 2026-12-01), dilim basina; onay satiri ve prompt kapisi olmadan kod yazilmaz, dagitilmaz. DL-3 Platform dilimi yalniz §8.7 Repo Scope (iki Platform dosyasi + Platform testleri); sahip XMC-001 sozu 2026-12-01, kod oncesi kule teyidi; incelemesi MOD-0023 kulesinde."
owner: module-pack-author
branch: docs/mdm/item-master-s0
started: 2026-10-06
revised: 2026-12-01
target: "TBD — açık karar AK-R4 (kule tahmini, aktarılan: onay 2026-12-04, MDM kodu 2026-12-09)"
approved_by: "TBD — açık karar AK-R4 (ilk onay satırı sahipten / Beste'den; yazan ≠ onaylayan)"
form_field_count: 11
data_classification: "Kiracı içinde herkese açık ana veri (kiracı geneli, şirket kapsamı yok); kişisel veri yok."
audit_class: "Ana veri (Karar 3a) — yol b, merkezi günlük; günlük yazılamazsa iş durmaz, uyarı kalır."
dependencies:
  - MOD-0290 (Product / Item / SKU Master — ebeveyn; kod defteri, GSKU / LSKU / Bitmiş Ürün kümeleri, durum akışı, onay bağı, denetim yolu b)
  - MOD-0023 (ortak onay motoru — etkinleştirme ve kritik alan düzeltmesi onayı; onaycı = kiracının ITEM-ACTIVATION şablonunun ilk adımındaki atama, ör. kalite pozisyonu — §8.6; Platform tarafı FU04 içinde ayrı Platform dilimi DL-3, yalnız iki dosya — §8.7; kurulum ve işletme bağımlılığı §7.1)
  - MOD-0288 (organizasyon, kişi ve pozisyon dizini — onaycı pozisyonla çözülür)
  - MOD-0048 (Referans Veri Yönetimi — üç yeni evrensel liste `item-uom`, `storage-condition`, `material-type`; tanım MOD-0048-FU01'de; mevcut `uom`, `pack-applicability`, `market` listelerine dokunulmaz)
  - MOD-0018 (RBAC / katalog → Auth izin eşitlemesi — yalnız tüketim)
  - MOD-0021 (merkezi denetim günlüğü — yol b iletimi)
  - MOD-0173 / MOD-0174 (Stok Defteri ve Değerleme / Lot-Parti-Seri İzleme — okuma sözleşmesinin ilk tüketicisi; emekliye ayırmada uygunluk sorgusunun sahibi; taahhütleri §7.2)
  - MOD-0175 / MOD-0176 / MOD-0178 (Karantina-Bloke Stok / Son Kullanma-FEFO / Yerleştirme-Toplama-Paketleme — sonraki alanların ve ambalaj hiyerarşisinin sahipleri)
  - MOD-0193 (Ürün Ağacı ve Rotalar, BOM — parti reçetesinin sahibi; MDM kimliğine referansla bağlanır)
  - MOD-0141 / MOD-0142 / MOD-0143 / MOD-0145 (Satın Alma — okuma sözleşmesinin tüketicileri; doğrulayıcı değişikliği onların dosyası)
  - DEV-0001 (Golden Reference Compact — ekran şablonu)
---

# MOD-0290-FU04 — Item / Material Master (kalem / malzeme ana kaydı)

> **ready-for-dev (ITEM-ACTIVATION revizyonu, 2026-12-01) · onay satırı yok · kod yalnız §28 DL-1 / DL-2 / DL-3 (DL-3 Platform dilimi, §8.7).**
> Main'de bu paketin onay satırı yoktur; bu revizyon fiilen ilk onaya gider.
>
> **Değişen bölümler (2026-12-01, önceki sha256 `9bafec70…`, ölçüm tabanı origin/main `2cea20b67`):** künye (status,
> target, approved_by, MOD-0023 bağımlılığı); §0.4 yeni (sahip kararı); §2.6 onaycı ve bağlantı noktası satırları, yeni
> satırlar; §5 yeni satırlar DL-1 / DL-2; §7.1 MOD-0023 satırı ve yeni bağımlılık satırları; §8.1 gönder satırı; §8.4 (A)
> ve (B)'ye bağlı yeni (C); §8.6 yeni; §13 yeni satırlar; §14 insana verilemeyenler satırı; §17 S2 maddesi ve yeni
> AC-1…AC-18; §18 yeni kodlar; §19 yeni maddeler; §21 not; §23 #3, #9, #10; §26, §27, §28 yeni. Diğer bölümler
> değişmedi.
>
> **Değişen bölümler (inceleme turu 1, DÜZELT; önceki sha256 `56eda2b4…`, kayıt
> `docs/records/reviews/MOD-0290-FU04/2026-12-01-56eda2b4-son-bakis.md`):** F-1 ve sahip kararı 02 — künye
> (`runtime_code_scope`, MOD-0023 bağımlılığı), §0.4 R-3 ve yeni R-4, §2.6, §5 yeni DL-3 satırı, §7.1 Platform ayrıştırıcısı satırı ve reddedilen yer
> tutucu seçeneği, yeni §8.7 Platform dilimi, AC-4, yeni AC-24…AC-29, §26 adım 1, §28 DL-3; F-2 §8.6.2 okuma kuralı, AC-8;
> F-3 §8.6.2 altyapı hatası satırı, AC-19; F-4 §8.6.2 adım 3, §8.6.4 pencere, AC-20; F-5 §8.6.3 çitsiz kayıt satırı, AC-21;
> F-6 yeni §8.6.6, §8.6.2 adım 1, AC-13; F-7 §8.6.1 dayanak dosyaları; F-8 §8.6.2 kapanmış anahtar ve
> `ITEM_ACTIVATION_START_KEY_CONFLICT`, AC-22; F-9 §8.6.5 `TemplateId`, AC-4; F-10 §8.6.5 doğrulayıcı, AC-23; F-11 AC-14,
> §8.6.3 pencere satırı, §23 #9; F-12 R-4, AK-R8. Ayrıca boş koltuk için `ITEM_ACTIVATION_APPROVER_SEAT_EMPTY` (AC-3, AC-17),
> §13 yeni satırlar, §19, §27 AK-R7…AK-R10.
>
> **Değişen bölümler (inceleme turu 2, KOŞULLU; önceki sha256 `e0349ccf…`, kayıt
> `docs/records/reviews/MOD-0290-FU04/2026-12-01-e0349ccf-son-bakis.md`):** F-13 §8.6.2 altyapı satırı (geçici yazım
> çakışması), AC-8 (iii); F-14 §8.6.5 tekrar gövdesi kuralı, AC-4; F-15 §8.6.3 ilk iki satır, AC-11; F-16 §8.6.6 yol 1, 3,
> 4 ve "yapan kalıcı yoksa" kuralı, §8.6.3 tarama kodları, yeni AC-30; F-11 §8.6.3 denetim cümlesi, §21 notu; F-17 §6
> Platform istisnası, §26 adım 2 (`TemplateId`), §26 geri dönüş, §5 / §8.7 DL-3 test kapsamı
> (`TrustedWorkflowConsumerSecurityTests.cs`); F-18 dayanak listesinde iki `appsettings.Development.json` tam yolla. Kaynak: [sahip kararı](../../../../docs/records/decisions/2026-12/mdm-fu04-item-activation-owner-decision-01.md)
> ve kulenin 2026-12-01 yol (i) kararı (aktarılan).
>
> İlk taslak 2026-10-06 (G0); 2026-10-07 (S0) revizyonu stok ekibiyle
> varılan uzlaşmayı işler ([ürün ana verisi tamamlama planı §4a](../../../../docs/roadmap/plans/mdm-product-master-completion-plan-2026-10-02.md)).
>
> Şirketin etkin madde, yardımcı madde, hammadde, ambalaj malzemesi ve ara ürünü kaydedeceği yer bugün sistemde yok.
> Satın Alma, Stok ve Üretim bu kayda bağlanmak zorunda; kayıt gelmezse her biri kendi kalem tablosunu yazar ve aynı
> malzeme üç yerde üç kimlikle yaşar. Bu paket P1 (kalem kaydı) tasarımını
> ([mdm-item-master-p1-design-2026-10-03.md](../../../../docs/roadmap/plans/mdm-item-master-p1-design-2026-10-03.md),
> öneriler A2 + C2) ve stok paketini (plan §4a, dilimler S0–S7) yetkili bir Module Pack taslağına çevirir.
>
> **DCP-002 kimlik kapısı (modül kimliği kanonikleştirme) — PASS (2026-10-06):**
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0290-FU04 --name "Item / Material Master" --parent MOD-0290`
> → `OK MOD-0290-FU04: proven against Blueprint/registry.`
> **Tüm dallarda ölçüldü:** `git log --all -S "MOD-0290-FU0{4..10}"` = 0 commit; her dalda `git grep` = 0.
> **Neden FU03 değil:** `MOD-0290-FU03` başka dallarda *Product Legal Entity Scope Assignment* paketidir (MOD-0018-FU21 /
> FU22 onu tüketici olarak anar). Bu dalın registry'sinde satırı olmadığı için doğrulayıcı FU03'e de "OK" der.
> Doğrulayıcı yalnız bu dalın registry'sini okur; numara tüm dallarda ayrıca ölçülmelidir (§25 F8).

## 0. Kararlar

### 0.1 Sahibin devrettiği, CT'nin verdiği kararlar (2026-10-06)

| # | Soru | Karar | Bu pakete etkisi |
|---|---|---|---|
| 1 | Bitmiş Ürün bir kalem türü mü? | **(a)** Bitmiş Ürün (FG) ayrı kalır | Ayrı `Item` kümesi (A2). FG ayrı kayıt olarak kalır; S3 ona yalnız stok davranışı alanları ekler (§4.2). Okuma sözleşmesi ikisini tek biçimde döner (`itemKind`) |
| 2 | Stok ekibi: `skuLevel = Item`, kalem kimliği = SKU kimliği? | **KAPANDI — stok ekibi kabul etti (2026-10-07)** | §0.2. Sözleşme v1.1'in dondurulması artık yalnız CT kararını bekler |
| 3 | GxP sınıfı | **(a) ana veri** | Merkezi günlük (yol b); kayıt yazılamazsa iş durmaz, uyarı kalır (§21) |
| 4 | Onay ne zaman? | **(a)** yalnız etkinleştirme + kritik alan düzeltmesi | Onaycı = **kalite pozisyonu**, MOD-0023 üzerinden pozisyonla (§2.6) |
| 5 | Kalem kodu | **(c)** sistem kodu kalıcı, SOP kodu ayrı alan | v1'de yalnız sistem kodu `IT-{12 hane}` — ürün kimliği ailesi (RCS-001 §4, §22). Şirket kodlama SOP'si GMG-SCM-SOP-0001 v0.3 sahipten gelince SOP kodu ayrı alan olarak eklenir (P10 — eski kodlar ve veri taşıma paketi) |
| 6 | Görünürlük | **(a) kiracı geneli** | **"Kalem, kiracı içinde herkese açık ana veridir; şirket (tüzel kişi) kapsamı yoktur."** Stok ekibi de onayladı (soru S6) |

### 0.2 Stok ekibiyle uzlaşma (2026-10-07) — plan §4a

Kaynak: plan §4a ve stok ekibinin 2026-10-07 cevabı (sahip sohbete yapıştırdı). Ekip önerilerimizin hepsini kabul etti.
**Numara notu:** bu tablodaki S1–S8 stok ekibine sorulan **soruların** numarasıdır; bu pakette "soru S5" ya da
"cevap S5" diye geçer. Yalın "S0–S7" ise **dilimlerdir** (§20).

| Soru | Konu | Uzlaşma | Bu pakette |
|---|---|---|---|
| S1 | Kimlik | Dışarıya **tek** okuma sözleşmesi. Mevcut beş v1 yolu kalemi de cevaplar; yeni yol eklenebilir, eskilerin yerine geçmez. v1.1 (yalnız ekleme): `ItemKind` (`GlobalProduct` \| `Item`), `SkuLevel`'e `Item`, kalemde `materialType`. Kalemde kalem kimliği = SKU kimliği; SKU → kalem çözümlemesi (D-SKU-LINK) kalem için kendisini döndürür | §16 |
| S2 | Bileşim | Madde kaydı + ruhsat / etiket bileşimi MDM'de (Ürün Tanımı Sürümüne bağlı, P5 — madde + bileşim paketi); parti reçetesi MOD-0193 BOM'da (MVP-3 üretim), MDM kimliğine referansla | §2.4 |
| S3 | Alanlar | Kalem / GSKU / Bitmiş Ürün alan tablosu | §4.1, §4.2 |
| S4 | Sözleşme ekleri | Stoklanabilir kalem / SKU araması (sayfalı, `q`); toplu SKU okuma; olay MVP-1'de yok; MDM 64 KB istek başlığı kabul eder (belirteç ~35 KB) | §16, §8.5 |
| S5 | Yaşam döngüsü | Taslak hareket yok · Etkin evet · Kullanım dışı yeni giriş yok, mevcut stok çıkabilir, hurda / iade · Emekli hareket yok · her durumda ters kayıt · stoğu sıfır olmayan kalem emekliye ayrılamaz (stok uygunluk sorgusu) · sözleşmeye `Deactivated` ve `Retired` eklemeyle girer | §8 |
| S6 | Görünürlük | Kiracı geneli | §2.5 |
| S7 | Zaman / geçici kod | Stok hemen başlıyor (dondurulmuş v1'in Prism taklidine karşı); geçici kalem tablosu yok; taşınacak veri yok | §7.2 |
| S8 | Ambalaj hiyerarşisi | MVP-1'de gerekmez; kutu → koli → palet MOD-0178'de (P9 — ambalaj hiyerarşisi paketi). MVP-1 için: satış kutusu GTIN'i + temel birim ↔ kutu ↔ koli çevrimleri (`getSkuUom`) | §4.2, §16 |
| D-1 | GTIN | Bitmiş Ürün satış kutusu düzeyinde gerekli (İTS karekodundaki (01)); stoklanan SKU'dan okunur | §4.2 |
| D-2 | Bitmiş Ürünün üst kaydı | GSKU (bugünkü kod `FinishedGood.GskuId`) | §4.2 |

### 0.3 G0'dan (2026-10-06) değişenler

| G0 taslağı | Şimdi | Neden |
|---|---|---|
| Kalem türü `ItemType`: `RAW_MATERIAL`, `PACKAGING_MATERIAL`, `SEMI_FINISHED`, `CONSUMABLE` | `MaterialType`, altı değer; değer eşlemesi §16.2 | soru S3 |
| "Etken / yardımcı ayrımı tür değil, bileşimdeki roldür" | `ACTIVE_INGREDIENT` ve `EXCIPIENT` malzeme türüdür; bileşimdeki rol (P5) ayrıca kalır | soru S3 |
| İç durum `Inactive` | `Deactivated` | Plan §4a'nın durum adı; iç ve dış ad aynı |
| Sözleşmede `PendingActivation` | Sözleşmede yok; iç durumdur, `Draft` ya da `Deactivated` olarak yayımlanır (§16.3) | Plan §4a yalnız `Deactivated` + `Retired` ekler |
| Kalemde `SerialTracked` | Yok; sözleşme kalem için `serialControlled: false` döner | soru S3 "Kalem: gereksiz" |
| İç adlar `LotTracked` / `SerialTracked` | `LotControlled` / `SerialControlled` (sözleşmedeki adla aynı) | Tek ad |
| Tek saklama koşulu | Çoklu `StorageConditionCodes` | soru S3 |
| `Stockable` yok | `Stockable` (bool) | soru S3 |
| "FG'ye dokunulmaz" | S3 GSKU / LSKU / FG'ye stok davranışı alanları ekler | soru S3 |
| GTIN kapsam dışı (P6 — tanımlayıcılar paketi) | Bitmiş Ürün satış kutusu GTIN'i kapsamda; kalem GTIN'i sonra | D-1 |
| `/items/{itemId}` + `MaterialItemRef` asıl okuma | Asıl okuma mevcut beş v1 yolu; `/items/{itemId}` kısayol olarak kalır, şeması `ProductRef` | soru S1 |
| Emekliye ayırma serbest | Stok uygunluk denetimi; ulaşılamazsa ret (§8.3) | soru S5 |
| Birim çevrimi son dilim (G5) | Alan S1'de, doğrulamalar S6'da; GSKU ve Bitmiş Ürün de çevrim taşır | soru S3 |
| Dilimler G0–G5 | S0–S7 (§20) | Plan §4a |

### 0.4 ITEM-ACTIVATION revizyonu (sahip kararı, 2026-12-01)

Kaynak: [mdm-fu04-item-activation-owner-decision-01.md](../../../../docs/records/decisions/2026-12/mdm-fu04-item-activation-owner-decision-01.md)
(aktarılan söz "Evet, öyle olsun") ve kulenin aynı günkü yol kararı (aktarılan: "yol (i) — ürün kilitlenmeden önce
Platform başlatma çağrısı").

| # | Karar | Bu pakette |
|---|---|---|
| R-1 | Ara yol açılmaz: canlıda `ItemActivationWorkflow:Enabled` kapalı kalır; revizyon kabul edilip §26 canlı sırası tamamlanana kadar açılmaz | §26 |
| R-2a | Yayımlanmış ITEM-ACTIVATION şablonu olmayan (ya da şablonunda onaycı ataması olmayan) kiracıda gönderim **hiçbir kayıt açmadan ve kalemi kilitlemeden** reddedilir; zaten kayıtlı bir işlem Platform'dan 404 / 409 (tanım hazır değil) alırsa kilit bırakılır | §8.6 |
| R-2b | Onaycı servis genelinden kaldırılır, kiracının ITEM-ACTIVATION şablonunun ilk adımındaki atamaya taşınır; `ApproverPositionId` kalkar; `Enabled` yalnız canlıya alma ve acil kapatma anahtarı olarak kalır (gerekçe §8.6.5) | §2.6, §8.6 |
| R-3 | Platform tarafı MOD-0023'ün işidir (XMC-001); sahip kararı 02'ye kadar bu pakette Platform dosyası yoktu, şimdi yalnız DL-3'ün iki dosyası var (§8.7). **Ölçüm (§8.6.1):** servis kimliğiyle şablon / yayım okuma ucu bu revizyon için **gerekmez**, çünkü var olan başlatma ucu hazır olmayan kiracıya hiçbir şey yazmadan kesin cevap verir. **Ama Platform kodu değişmeden olmaz (tur 1 F-1, kule doğruladı):** güvenilir başlatma ayrıştırıcısı boş ya da eksik `candidatePrincipalIds`'i 400 ile reddeder (`TrustedWorkflowConsumerRequestParser.cs:68`, `:275-277`, `:298-300`). Gereken Platform değişikliği ayrıştırıcıda ve başlatma koordinatöründedir, okuma ucunda değil. **Sahip kararı 02 (2026-12-01, aktarılan söz "Evet, FU04 içinde"; [kayıt](../../../../docs/records/decisions/2026-12/mdm-fu04-platform-slice-owner-decision-02.md)):** bu değişiklik FU04'ün içinde ayrı **Platform dilimi DL-3** olarak yazılır, yalnız iki Platform dosyası (§8.7); XMC-001 sözü verildi, kod başlamadan kule sahibe bir kez daha teyit ettirir; dilimi MOD-0023 kulesi inceler. Canlı sırası: DL-3 → MDM (§26) | §7.1, §8.7, §26, §27 |
| R-4 (karar notu, tur 1 F-12) | Sahip kararı madde 3 Platform bağımlılığını "servis kimliğiyle şablon / yayım okuma ucu" olarak adlandırdı. Ölçümden sonra paket bu yönden **sapar**: okuma ucu yerine güvenilir başlatma ayrıştırıcısı değişikliği istenir; sahip kararı 02 ile bu değişiklik FU04'ün DL-3 Platform dilimidir (MOD-0023 dosyaları, XMC-001 sözüyle). Okuma ucundan ayrıştırıcıya dönüş sahibin kararı 02'yle kayda geçti (AK-R8 kapandı); okuma ucu ekran ihtiyacı için AK-R5'te açık kalır | §8.7, §27 |

## 1. Module Summary

`Item`, MOD-0290'ın Blueprint 8.1'de sahip olduğu **kalem kayıtları ve kalem yaşam döngüsünü** taşıyan yeni kümedir
(nesne anahtarı "ProductID + ItemID + SKUID" — kalem kimliği ürün kimliğinden ayrı). Paketin üç parçası var:

1. **Kalem kaydı** (S1, S2) — stoklanan malzemenin ana kaydı, onaylı etkinleştirme, yaşam döngüsü.
2. **Stok davranışı alanları** (S3) — GSKU / LSKU / Bitmiş Ürün'e temel birim, çevrim, raf ömrü, saklama, lot, seri,
   stoklanabilir ve Bitmiş Ürün satış kutusu GTIN'i.
3. **Okuma sözleşmesi** `product-master-bundle` v1.1 (S4) — kalem ve ürün SKU'ları tek sözleşmeden.

Malzeme türleri (`MaterialType`, soru S3; değerler sözleşme ve MOD-0048 `material-type` listesiyle birebir):

| Kod | Anlam | SAP karşılığı |
|---|---|---|
| `ACTIVE_INGREDIENT` | Etkin madde (API) | ROH (hammadde) |
| `EXCIPIENT` | Yardımcı madde | ROH |
| `RAW_MATERIAL` | Diğer hammadde (çözücü, işlem yardımcısı …) | ROH |
| `PACKAGING_PRIMARY` | Birincil ambalaj — ürünle temas eden (blister folyo, şişe, kapak) | VERP (ambalaj) |
| `PACKAGING_SECONDARY` | İkincil ambalaj — karton kutu, prospektüs, etiket | VERP |
| `INTERMEDIATE` | Ara ürün / yarı mamul (bulk, granül) | HALB (yarı mamul) |

Mamul (SAP FERT) kalem türü **değildir**: mamul = Global Ürün zinciri (`itemKind: GlobalProduct`); stoklanan mamul
MOD-0290'ın GSKU / LSKU / Bitmiş Ürün kaydıdır (Karar 1).

## 2. Ownership and Boundaries

### 2.1 SoR kararı

- Kalem kaydının ve stok davranışı alanlarının tek kaynağı (SoR) MOD-0290 / `Diten.MdmService`'tir. Satın Alma, Stok
  ve Üretim **yalnız kimlik saklar ve okuma sözleşmesiyle okur**; yerel kalem tablosu açılmaz, ad / kod / alan
  kopyalanmaz (ekranda göstermek için tutulan kopya, ana kayıt değişince eski sayılır).
- CRM'in "Product" kaydı (Model B) kalem değildir ve stok tarafından tüketilmez (DEC-INV-17 — stok ekibinin "Model A
  kanonik" kararı).
- Yazma tarafı ayrıdır (A2: `Item` ≠ `FinishedGood` ≠ `GlobalProduct`); okuma tarafı SAP ve Oracle gibi **tek
  sözleşme** gösterir (§16).
- Lot, seri, bakiye ve hareket stoktadır (MOD-0173 / MOD-0174); kalemin tanımı MDM'dedir.

### 2.2 In-scope (S1–S7)

- `Item` kümesi: taslak oluştur / düzenle, onaya gönder, geri çek, etkinleştirme kararını uygula, kullanım dışı
  bırak, yeniden etkinleştir, emekliye ayır (stok uygunluk denetimiyle); sonraki dilimde onaylı kritik alan düzeltmesi.
- Kod defterinde yeni tür `IT` (ayır → tüket → bağla; kod yeniden kullanılmaz; §22).
- Stok davranışı alanları: kalemde (S1) ve GSKU / LSKU / Bitmiş Ürün'de (S3); Bitmiş Ürün satış kutusu GTIN'i (S3).
- Birim çevrimleri: kalem, GSKU, Bitmiş Ürün (alan S1 / S3, doğrulama S6).
- Okuma sözleşmesi `product-master-bundle` v1.1 (S4).
- MOD-0048 üç yeni evrensel liste: `item-uom`, `storage-condition`, `material-type` (tanım MOD-0048-FU01 §4, tohum S1).
- **Kalemler** sayfası + GSKU / Bitmiş Ürün sayfalarında "Stok davranışı" bölümü (S5).
- Dev verisi adımları ve stok ekibine "hazır" bildirimi (S7).

### 2.3 Out-of-scope / yetkisiz

- Bitmiş Ürünü kaleme taşımak (Karar 1b reddedildi).
- Şirket (tüzel kişi) kapsamı (Karar 6).
- Madde kaydı ve ruhsat / etiket bileşimi (P5 — MDM'de ama ayrı paket); parti reçetesi (MOD-0193 BOM).
- Kalem GTIN'i (sonra); LSKU GTIN'i (v1.1'de null — CT kararı O-6); koli / palet GTIN'i ve ambalaj hiyerarşisi (MOD-0178, P9 — ambalaj
  hiyerarşisi paketi).
- Tehlike sınıfı, "CoA zorunlu mu", girişte varsayılan karantina — sonra (MOD-0175).
- GSKU seri takibi — sonra.
- Lot, seri, bakiye, hareket, rezervasyon (stok); tedarikçi ve onaylı tedarikçi listesi (Satın Alma); spesifikasyon
  (kalite); değerleme sınıfı (stok).
- Olay (event) yayını — MVP-1'de gerekmez (stok her harekette canlı okur).
- Elektronik imza (BL-519 — ortak elektronik imza işi; etkinleştirme onayı + denetim izi yeterli).
- SOP-kontrollü malzeme kodu üretimi: ebeveyn paketin **GMG-SCM-SOP-0001 delivery guard** kuralı aynen geçerlidir
  (DCP-005 — yönetişim çekirdeği onayı + yetkili sahip paketi + açık kod başlatma izni). Sistem kodu (`CanonicalCode`)
  aşırı yüklenmez.
- Toplu eski veri aktarımı (P10 — eski kodlar ve veri taşıma); genel `manage` izni; `delete` / `bulk-delete`.

### 2.4 Bileşim ayrımı (soru S2)

| Ne | Nerede | Bağ |
|---|---|---|
| Madde kaydı (ör. paracetamol) | MDM, P5 (madde + bileşim paketi) | — |
| Ruhsat / etiket bileşimi (birim başına etkin madde, güç) | MDM, P5; Ürün Tanımı Sürümüne bağlı | madde kimliği |
| Parti reçetesi (parti başına miktarlar) | MOD-0193 BOM (MVP-3 üretim) | MDM kalem / madde **kimliğine** referans; ad / kod kopyalanmaz |
| Kalem (stoklanan malzeme, ör. "Amoksisilin trihidrat") | bu paket | — |

Kalem (stoklanan, satın alınan, lotu izlenen malzeme) ile madde (bileşimdeki kavramsal madde) ayrı kayıtlardır; kalem →
madde bağı P5'te açılır, bu pakette alan yoktur. BOM'un sahibi kişi / dal MVP-3'ten sorulacak (O-19).

### 2.5 Görünürlük

**Kalem, kiracı içinde herkese açık ana veridir; şirket (tüzel kişi) kapsamı yoktur.** Stok bakiyesi ve hareketi zaten
şirket bazında tutulur (DEC-INV-18 — stok bakiyesi tüzel kişi başına). Ürün Tüzel Kişi Kapsamı (MOD-0290-FU03) kaleme
uygulanmaz. GSKU / LSKU / Bitmiş Ürün'e eklenen stok alanları satırın bugünkü kapsamına uyar; S3 kapsamı değiştirmez.

### 2.6 Onay bağlantısı (MOD-0023)

| Konu | Kural |
|---|---|
| Ne onaylanır | Kalemde etkinleştirme (Taslak → Etkin), **yeniden etkinleştirme** (Kullanım dışı → Etkin) ve etkin kalemde **kritik alan düzeltmesi** (sonraki dilim). Etkin kalemde yalnız ad ve açıklama onaysız, denetim iziyle düzenlenir; diğer bütün alanlar kritiktir (tasarım §C). Boş alanın ilk doldurulması onaysız, denetimle; onaylı GSKU / Bitmiş Ürün'de ve etkin kalemde dolu değerin değiştirilmesi MOD-0023 onayıyla (kritik alan düzeltmesi) — CT kararı O-8 |
| Onaycı | **Kiracının ITEM-ACTIVATION şablonunun ilk adımındaki atama** (`assignment.candidatePrincipalIds`, ör. `position:<QA Müdürü pozisyonu>` — OD-7). Motor pozisyonu kişilere çözer, ilk karar veren karar verir (GP-1b kalıbı). MDM adayı **göndermez** (`candidatePrincipalIds: []`; Platform'un bunu kabul etmesi DL-3 Platform dilimine bağlı — §8.7); servis genelindeki `ItemActivationWorkflow:ApproverPositionId` kalkar (R-2b, §8.6). *(2026-12-01 öncesi: servis genelinde tek pozisyon kimliği — `ItemActivationWorkflowStartRequestFactory.cs:68`.)* |
| Yapan ≠ onaylayan | Kendi kaydını onaylayan kişinin kararı uygulanmaz; `platform_admin` atlatması bu alan kuralını geçemez |
| Bağlantı noktası | GP / GSKU kalıbı (`ProductIdentityWorkflowBinding`, güvenli başlatma, iz arama); S2'de LSKU kopyası yerine **paylaşılan** bağlantı noktası. Paylaşılan dosyalar (`ProductIdentityWorkflowFaultPolicy.cs`, `IdentityApprovalBinding.cs`, `PlatformProductIdentityWorkflowClient.cs`) bu revizyonda **değişmez**; kaleme özgü sınıflama kalem işlemcisindedir (§8.6) |
| Kiracı hazırlığı | Başlatma çağrısının kendisi hazırlık denetimidir: kalem kilitlenmeden **önce** gönderilir; kesin ret (404 / 409 / aday yok) hiçbir şey yazmaz (§8.6) |
| Anahtar | `ItemActivationWorkflow:Enabled` servis genelinde canlıya alma ve acil kapatma anahtarıdır; kiracı hazırlığına karar vermez (§8.6.5) |
| Kalıcı kanıt | Karar kanıtı (aktör, zaman, görev, geçiş sırası) kalemle birlikte saklanır ve denetime iletilir |

## 3. Owned Objects

| Kök | Sorumluluk | Depolama |
|---|---|---|
| `Item` | Kalem kimliği, malzeme türü, stok davranışı alanları, birim çevrimleri, yaşam döngüsü, onay bağı, denetim niyetleri | `mdm_items` (kiracı + `IsDeleted` filtresi) |
| `ItemWorkflowOperation` | Etkinleştirme / düzeltme onay isteğinin dayanıklı işlemi (GSKU / GP kalıbı) | `mdm_item_workflow_operations` |
| `ItemUomConversion` | Kaleme özel yönlü çevrim `{FromUom, ToUom, Numerator, Denominator}` (SAP MARM gibi) | `Item` içinde gömülü liste |
| `CodeReservation` (tür `IT`) | Kod ayırma / tüketme / bağlama | mevcut kod defteri |
| GSKU / LSKU / Bitmiş Ürün stok davranışı (S3) | Ebeveyn MOD-0290 kümelerine eklenen alanlar; küme sahipliği ebeveynde kalır | mevcut koleksiyonlar, gömülü `StockBehaviour` nesnesi (öneri; S3'te ölçülür) |

**Yazma komutları** (hepsi §21'de): kalem — `CreateItemCommand`, `UpdateItemCommand`, `SubmitItemCommand`,
`WithdrawItemApprovalCommand`, `ApplyItemActivationDecisionCommand` (işçi), `DeactivateItemCommand`,
`RequestItemReactivationCommand`, `RetireItemCommand`, `AddItemUomConversionCommand` (S6, etkin kalem),
`RequestItemCriticalCorrectionCommand` ve `ApplyItemCriticalCorrectionDecisionCommand` (işçi) (sonraki dilim);
S3 — `SetGskuStockBehaviourCommand`, `SetLskuStockBehaviourCommand`, `SetFinishedGoodStockBehaviourCommand`,
`AssignFinishedGoodGtinCommand`.

**Sorgular:** ekran — `GetItemListQuery`, `GetItemByIdQuery`; sözleşme (S4) — `GetProductMasterProductQuery`,
`GetProductMasterSkuQuery`, `ResolveSkuProductQuery`, `GetSkuUomQuery`, `ValidateProductMasterRefsQuery`,
`SearchStockableItemsQuery`, `BulkReadSkusQuery`.

**Uçlar:** ekran `/api/mdm/items/*`; sözleşme `/api/product-master/*`; servisler arası
`/api/internal/v1/product-master/validate`. **Sayfa:** `ITEMS` ("Kalemler", `/MasterDataManagement/Items`).
**İzinler:** §14.

## 4. Entity Fields

### 4.1 Kalem (`Item : EntityBase`, kiracı kapsamlı)

`form_field_count = 11` ("Formda" sütunu). Etkin kalemde yalnız `Name` ve `Description` onaysız düzenlenir; "kilitli
(kritik)" alanlar yalnız onaylı kritik alan düzeltmesiyle değişir (tasarım §C — raf ömrü, yeniden test ve saklama
koşulu GxP açısından stok davranışını değiştirir). Boş kalmış kilitli alanın **ilk doldurulması** onaysızdır ve denetim
kaydı bırakır; dolu değerin değiştirilmesi MOD-0023 onaylı kritik alan düzeltmesidir ve o dilim gelene kadar
reddedilir (CT kararı O-8, 2026-10-07).

| Alan | Tür | Formda | Etkinleşince | Not |
|---|---|---|---|---|
| `CanonicalCode` | string `IT-000000000003` | hayır (sistem) | değişmez | §22 |
| `Name` | string 1–200 | evet | denetimle düzenlenir | Kiracı + malzeme türü içinde, emekli olmayanlar arasında tekil (normalize anahtar) |
| `NameNormalized` | string | hayır | — | Tekillik anahtarı (GP ad kuralı) |
| `Description` | string 0–2000 | evet | denetimle düzenlenir | |
| `MaterialType` | enum, altı değer (§1) | evet | **kilitli** | Stok ve MRP davranışı buna göre dallanır |
| `BaseUomCode` + `BaseUomSelection` | MOD-0048 `item-uom` + seçim kanıtı (`ReferenceCatalogSelection`) | evet | **kilitli** | Stok her zaman temel birimde tutulur; SAP'de de stok oluştuktan sonra temel birim değişmez |
| `UomConversions` | liste `{FromUom, ToUom, Numerator, Denominator}`; pay / payda ondalık metin | evet | eklenir; değiştirilmez, silinmez | §4.4 (ör. kg ↔ g, L ↔ mL türetilir; çapraz boyut elle) |
| `StorageConditionCodes` + seçim kanıtları | MOD-0048 `storage-condition`, **çoklu** | evet | **kilitli** | En çok bir sıcaklık koşulu (O-2) |
| `LotControlled` | bool | evet | **kilitli** | Stok kuralı `LOT_REQUIRED` |
| `Stockable` | bool | evet | **kilitli** | false → aramada görünmez ve stok yeni hareket kabul etmez, ters kayıt hariç (O-26); zorunlu stok alanları eksikken true olamaz (O-8); ambalaj dışı kalemde boş `StorageConditionCodes` ile true olamaz (O-25) |
| `ShelfLifeDays` | int? 1–3650 | evet | **kilitli** | SKT ve FEFO (MOD-0176) |
| `RetestDays` | int? 1–3650 | evet | **kilitli** | Yeniden test kuyruğu (MOD-0175); hammadde çoğunlukla yeniden test tarihiyle izlenir |
| `MinRemainingShelfLifeDays` | int? 0–3650, ≤ `ShelfLifeDays` | evet | **kilitli** | Uzlaşma tablosunda yok; isteğe bağlı kalır, stok ekibine soruldu (CT kararı O-7) |
| `LifecycleStatus` | `Draft` · `PendingActivation` · `Active` · `Deactivated` · `Retired` | hayır | — | §8 |
| `WorkflowBinding` | onay bağı (`ActivationKind = Activation \| Reactivation`) | hayır | — | GP kalıbı |
| `AuditIntents` / `AuditIntentReceipts` | denetim niyetleri ve makbuzları | hayır | — | Yol b |
| `Version` | int | hayır | — | İyimser kilit (CAS) |

**Sözleşmede kalem için sabit:** `serialControlled = false` = uygulanmaz (seri takibi kalemde yok — soru S3; O-27), `gtin = null`
(sonra). **Taslak / eksik kalem (O-25):** zorunlu stok alanı dolmamışsa `getSku`'da alan null, `getProduct`'ta alan yok döner
ve `stockable` false'tur; `ShelfLifeDays` / `RetestDays` dolu ya da null olabilir (O-9). **Yetkili okuma (O-27):** stok
davranışı için `getSku(level=Item)`; `getProduct`'taki kalem alanları aynı değerleri taşır.
**v1'de yok:** şirket kapsamı, madde bağı (P5), tedarikçi, GTIN, SOP kodu, değerleme sınıfı, tehlike sınıfı,
"CoA zorunlu mu", girişte varsayılan karantina (MOD-0175, sonra).

**Eski belge kuralı (GP / GSKU dersi):** yeni alan ilk günden vardır; sonradan eklenecek her alan için koşul
`Eq(false)` / `Eq(null)` / `Eq(0)` eksik alanı da eşlemelidir ve test alansız bir belgeyle yapılır. S3'te GSKU / LSKU /
Bitmiş Ürün'ün **mevcut** belgeleri bu alanları taşımaz — aynı kural orada da geçerlidir.

### 4.2 GSKU / LSKU / Bitmiş Ürün stok davranışı (S3)

Kaynak: plan §4a, soru S3 tablosu. "gerekli" = alan modelde var ve `Stockable = true` olabilmesi için dolu olmalı (O-8).
Eksik zorunlu alan sözleşmede (`getSku`, yetkili okuma — O-27) null döner ve kayıt `stockable: false` yayımlanır (O-25);
`stockable: false` kayıtta stok yeni hareket kabul etmez, ters kayıt hariç (O-26).

| Alan | GSKU | LSKU | Bitmiş Ürün | Kural |
|---|---|---|---|---|
| `BaseUomCode` (`item-uom`) | gerekli | GSKU'dan (O-3) | gerekli | Bitmiş Ürünün temel birimi üst GSKU'nunkiyle aynı (CT kararı O-14) |
| Birim çevrimleri | gerekli: kutu ↔ adet | GSKU'dan (O-3) | gerekli: koli ↔ kutu | §4.4. GSKU'da kutu ↔ adet mevcut `PackQuantity` + `PackUomCode`'dan türetilir, yeniden girilmez (CT kararı O-14) |
| `ShelfLifeDays` | gerekli (ruhsatlı raf ömrü) | GSKU'dan (O-3) | gerekli; boşsa üst GSKU'dan okunur | Bitmiş Ürün boş bırakırsa değer okuma anında üst GSKU'dan gelir (D-2), kopyalanmaz; sözleşme `shelfLifeDaysSource = Gsku` döner. Kendi değeri GSKU'nunkini aşamaz; doğrulamayla zorlanır (CT kararı O-15) |
| `StorageConditionCodes` (çoklu) | gerekli | GSKU'dan (O-3) | gerekli | En çok bir sıcaklık koşulu (O-2) |
| `LotControlled` | gerekli | GSKU'dan (O-3) | gerekli | Ürün / kalem düzeyinde yeterli (stok ekibi) |
| `SerialControlled` | **sonra** (v1.1'de yok) | gerekli | gerekli | Pazara bağlı (İTS) → SKU düzeyinde; v1.0'da ürün düzeyindeydi, v1.1 SKU düzeyinde ek alan açar |
| `Stockable` | gerekli | GSKU'dan (O-3) | gerekli | |
| `Gtin` | — (gereksiz) | null (O-6) | **gerekli** | Satış kutusu GTIN-14 (İTS karekodundaki (01)); GS1 kontrol hanesi doğru; kiracıda emekli olmayan Bitmiş Ürünler arasında tekil |
| Sonra | koli / palet GTIN'i, ambalaj hiyerarşisi (MOD-0178, P9) | | | |

**Ebeveyn paket revize edildi (O-16, 2026-10-07):** MOD-0290 paketinin §4 GSKU ve Bitmiş Ürün tablolarında GTIN'i
"Deferred/prohibited" (paket-yerel BL-022) sayan satırlar silinmedi; "superseded 2026-10-07" işaretlendi ve bu pakete
(sözleşme v1.1) yönlendirildi. Revizyon yalnız ekleme; ebeveyn paketin başka hiçbir kuralı değişmedi (CT kararı;
XMC-001 — başka modülde düzeltme onayı).

**Düzenleme yolu:** stok davranışı kendi komutu ve kendi izniyle düzenlenir (ürün kimliği formuna eklenmez — O-12).
Onaylı (`IdentityApproved`) kayıtlarda alanlar bugün boştur. Boş alanın ilk doldurulması onaysızdır ve denetim kaydı
bırakır; dolu değerin değiştirilmesi MOD-0023 onaylı kritik alan düzeltmesidir, o dilim gelene kadar reddedilir
(409 `STOCK_BEHAVIOUR_FIELD_LOCKED`) — CT kararı O-8. LSKU yalnız `SerialControlled`'ı kendisi taşır; diğer alanları
okuma anında üst GSKU'dan gelir (CT kararı O-3).

### 4.3 MOD-0048 listeleri

Liste tanımları (değerler, öznitelikler, yaşam döngüsü) liste sahibinin paketindedir:
[MOD-0048-FU01 §4 "Universal Item Reference Lists for MOD-0290-FU04"](../../platform-shared-services/module-packs/MOD-0048-FU01-enterprise-business-reference-data-provider.md).
Neden orası: MOD-0048 kod setlerinin ve yaşam döngüsünün sahibidir (Master 8.1 `SoR_Map`); GSKU'nun `uom` /
`pack-applicability` listeleri ve LSKU'nun `market` listesi de aynı pakette, aynı "evrensel, kod sahipli" kalıpla
tanımlı. Yeni dosya açılmadı.

| Liste | Seçim | v1 değerleri | Tüketen |
|---|---|---|---|
| `item-uom` | tek | Uzlaşılan en az küme: `C62` adet, `MGM` mg, `GRM` g, `KGM` kg, `MLT` mL, `LTR` L + kutu `XBX`, koli `XCS`. S1 ölçümü (UN/ECE Rec 20 Rev 11e, 2026-10-07): `MC` µg, `MTR` m, `MTK` m² geçerli; rulo = `XRO`. Uluslararası ünite için tek birim kodu **yok** (yalnız `HIU` = 100 IU) → stok + kalite birimine soru (CT iletti): `HIU` mı, liste dışı yerel kod mu (O-21) | Kalem, GSKU, LSKU, Bitmiş Ürün temel birimi ve çevrimleri |
| `storage-condition` | **çoklu** | `AMBIENT_15_25` (15–25°C), `COOL_2_8` (2–8°C), `FROZEN_BELOW_MINUS_20` (≤ −20°C), `PROTECT_FROM_LIGHT`, `PROTECT_FROM_MOISTURE` | Kalem, GSKU, LSKU, Bitmiş Ürün |
| `material-type` | tek | Altı değer (§1) | Kalem |

- Mevcut `uom` listesine (GSKU `PackUomCode`; beş değer), `pack-applicability` ve `market` listelerine dokunulmaz.
  `item-uom`, `uom`'un beş değerini **aynı boyut ve hassasiyetle** içerir; üçüncü bir birim sözlüğü açılmaz.
- G0 "kalem türü MOD-0048 listesi değildir" diyordu; uzlaşma (plan §4a S0) `material-type`'ı MOD-0048'e koyar.
  Kod kümesi yine kapalıdır: değerler sözleşmedeki `MaterialType` ile birebir aynıdır, yeni değer sözleşme sürümü ister.
- Ekranda yedi dilde etiket: MOD-0048 görünen adı tek dillidir; etiketin kaynağı S5'te ölçülür (O-22).

### 4.4 Birim çevrimi kuralları (alan S1 / S3, doğrulama S6)

1. **Yön:** 1 `FromUom` = `Numerator` / `Denominator` `ToUom`. Pay ve payda ondalık metindir (`"0.001"`), sıfırdan
   büyüktür, MDM yuvarlamaz ve girildiği gibi saklar (üs gösterimi ve baştaki `+` reddedilir).
2. **Zincir:** kayıtta kullanılan her birim temel birime **en çok 4 adımda** ulaşır (stok 4 adıma kadar zincirler);
   ulaşmayan çevrim kaydedilmez.
3. **Tek kayıt:** bir birim çifti bir kez yayımlanır; ters yön saklanmaz, tüketici kesin kesirle (payda / pay) türetir.
4. **Döngü yok:** `FromUom ≠ ToUom`; döngü oluşturan çevrim reddedilir.
5. **Aynı boyut:** KGM ↔ GRM, LTR ↔ MLT gibi çevrimler MOD-0048 `item-uom` çarpanından türetilir, elle girilmez,
   `getSkuUom`'da açıkça döner; çarpanla çelişen elle girilmiş çevrim reddedilir.
6. **Çapraz boyut / ambalaj:** `XBX` ↔ `C62`, `XCS` ↔ `XBX` gibi çevrimler kayda özeldir ve elle girilir (GSKU'da
   kutu ↔ adet için O-14).
7. **Bitmiş Ürün:** `getSkuUom` Bitmiş Ürünün kendi çevrimlerini (koli ↔ kutu) ve üst GSKU'nun kutu ↔ adet çevrimini
   birlikte döner; temel birim ↔ kutu ↔ koli tek çağrıda okunur (soru S8).
8. **Etkin kayıtta:** çevrim eklenir; değiştirme / silme onaylı düzeltmedir (sonraki dilim).
9. **Hassasiyet:** `item-uom` `MaximumDecimalPrecision` stoktaki miktarları sınırlar, çevrim çarpanlarını değil.

## 5. Repo Scope (S1–S7; S0'da yalnız belgeler)

| Dilim | Yollar |
|---|---|
| S0 | bu paket · `docs/analysis/contracts/product-master-bundle.openapi.yaml` (v1.1, yalnız ekleme) · `execution/domains/platform-shared-services/module-packs/MOD-0048-FU01-enterprise-business-reference-data-provider.md` (yalnız yeni planlama bölümü) · `execution/domains/master-data-management/domain-config.md` (bağlantı cümlesi) |
| S1 | `services/Diten.MdmService/src/**/Features/ItemMaster/**` (CT kararı 5: kapsam envanteri dışı ad alanı), `Domain/Entities/Item.cs`, `Domain/Enums/CodeBearingEntityType.cs` (+`Item`), `Persistence/Repositories/CodeReservationRepository.cs` (önek `switch`ine `IT` — ortak kod), kalem deposu + dizinler, stok uygunluk istemcisi (`Infrastructure`), testler (`MdmHttpHost` gerçek Mongo barındırıcısı; BL-527 — MDM testlerinin ortak test veritabanını paylaşması sorunu, geçici mongod ile); Platform: MOD-0048-FU01'in adlı adımındaki üç liste (FU01'de ayrı yetki) |
| S2 | onay işlemcisi + paylaşılan bağlantı noktası, Platform onay şablonu / güven kaydı (dev) |
| S3 | `services/Diten.MdmService/src/**/Features/ProductItemSkuMaster/**` içinde GSKU / LSKU / Bitmiş Ürün stok davranışı komutları, alanlar ve testler (kesin dosyalar S3 prompt'unda ölçülür); ebeveyn paket revize edildi (O-16, 2026-10-07) |
| S4 | `/api/product-master/*` uçları ve sözleşme sorguları, `/api/internal/v1/product-master/validate`; ağ geçidi rotası **entegrasyon işi** (korumalı dosya); Satın Alma doğrulayıcısı **Satın Alma ekibinin dosyası** |
| S5 | `frontend/Diten.Web/Views/MasterDataManagement/Items/**`, `wwwroot/assets/js/MasterDataManagement/Items/**`; `Views/MasterDataManagement/Gskus/**` ve `FinishedGoods/**` içinde "Stok davranışı" parçaları; resx (7 dil); kendini kaydetme |
| S6 | çevrim doğrulayıcısı (alan hizmeti) + testler (§4.4) |
| S7 | dev verisi adımları (R-07 — stok ekibinin dev verisi isteği) `docs/guides/operations/` altında (nasıl yapılır belgesi — docs-organization 4. soru); stok ekibine bildirim |
| DL-1 (2026-12-01) | `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ItemMaster/Handlers/CommandHandlers/ItemActivationSkeletonHandlers.cs` · `…/Features/ItemMaster/Activation/ItemActivationWorkflowProcessor.cs` · `…/Features/ItemMaster/Activation/ItemActivationWorkflowStartRequestFactory.cs` · `services/Diten.MdmService/src/Diten.MdmService.Api/Configuration/ItemActivationWorkflowOptions.cs` · `services/Diten.MdmService/src/Diten.MdmService.Api/Program.cs` (yalnız kalem onayı kaydı) · `services/Diten.MdmService/src/Diten.MdmService.Api/appsettings.Development.json` (yalnız `ItemActivationWorkflow` notu ve bölümü) · `services/Diten.MdmService/src/Diten.MdmService.Api/Services/ItemMaster/ItemActivationWorkflowRecovery.cs` · `services/Diten.MdmService/src/Diten.MdmService.Domain/Repositories/IItemWorkflowOperationRepository.cs` · `services/Diten.MdmService/src/Diten.MdmService.Persistence/Repositories/ItemWorkflowOperationRepository.cs` · kalem onayı testleri `services/Diten.MdmService/tests/**` (kesin dosyalar DL-1 prompt'unda ölçülür) · `docs/guides/operations/service-trust-chain-runbook.md` (yalnız kalem onayı bölümü). **Değişmez:** paylaşılan `ProductItemSkuMaster/Workflow/**` ve `Infrastructure/Workflow/PlatformProductIdentityWorkflowClient.cs`; Platform dosyaları yalnız DL-3'te |
| DL-3 (2026-12-01, Platform dilimi, §8.7) | Yalnız `services/Diten.Platform/src/Diten.Platform.API/Models/Workflow/TrustedWorkflowConsumerRequestParser.cs` · `services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/Services/WorkflowInstanceStartCoordinator.cs` · Platform testleri `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Workflow/**` ve `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Security/TrustedWorkflowConsumerSecurityTests.cs` (kesin dosyalar DL-3 prompt'unda ölçülür). `StartWorkflowInstanceHandler`, `WorkflowModels.cs` ve diğer Platform dosyaları **değişmez** |
| DL-2 (2026-12-01) | `frontend/Diten.Web/Views/MasterDataManagement/Items/ItemRefusals.cs` · `frontend/Diten.Web/Resources/Views/MasterDataManagement/Items/ItemRefusals.{en,tr,fr,es,zh,ar,ru}.resx` · `frontend/Diten.Web.Tests/Controllers/ItemRefusalBridgeTests.cs` |

## 6. Protected Paths

- `.antigravity/**` — kurallar (RCS-001 §3 tablosu dahil) yalnız CT tarafından değiştirilir (O-18).
- Stok / Satın Alma / Üretim servisleri ve sözleşme dosyaları (`docs/analysis/contracts/inventory-bundle.openapi.yaml`,
  `trace.openapi.yaml`, `bom.openapi.yaml`, Satın Alma sözleşmeleri) — sahipleri o ekipler; `skuLevel: Item` eklemesini
  stok ekibi yapar (§7.2).
- `gateway/**/ocelot*.json` — rota eklemesi entegrasyon işidir (integration-agent).
- `frontend/Diten.Web/Views/Shared/**` — paylaşılan yerleşim yalnız ortak liste bileşeni üzerinden tüketilir.
- MOD-0048 mevcut `uom`, `pack-applicability`, `market` listeleri ve `VerifiedGskuUniversalCatalog` davranışı — dokunulmaz.
- GP / GSKU / LSKU / Bitmiş Ürün kümeleri: S3 yalnız **ekleme** yapar (stok alanları + yeni komutlar); mevcut
  komutlar, işlemciler ve testleri değişmez ve yeşil kalır. Paylaşılan onay bağlantı noktası S2'de yalnız çıkarılır.
- MDM ve ağ geçidi `Program.cs` içindeki 64 KB başlık sınırı — düşürülemez (sözleşmenin parçası, §8.5).
- Platform: yalnız ekleme (yeni denetim işlemleri ve referans listeleri); silme / değiştirme yok. **İstisna (2026-12-01, sahip
  kararı 02, XMC-001):** DL-3 yalnız iki Platform dosyasını değiştirir — `TrustedWorkflowConsumerRequestParser.cs` ve
  `WorkflowInstanceStartCoordinator.cs` (§8.7); başka Platform dosyası değişmez.

## 7. Dependencies / Boundaries

### 7.1 Bağımlılıklar

| Bağımlılık | Durum | Engel mi |
|---|---|---|
| Denetim yolu b (`mdm-merkezi-iletim`) | **Var** (`tests/architecture/audit-ledger/Diten.MdmService.md`) | Hayır |
| MDM HTTP test barındırıcısı (`MdmHttpHost`, gerçek Mongo) | G0 ölçümü (2026-10-06): bu dalda yok; `feature/mdm/product-five-takeover` ve `feature/mdm/product-fg-accept` dallarında var. S1 prompt'unda yeniden ölçülür | **S1 için evet** |
| MOD-0023 onay motoru + pozisyonla aday | Var (GP-1b). **Ölçüldü (origin/main `2cea20b67`):** güvenilir başlatma yayımlanmış sürümün ilk adımında aday varsa onu kullanır, istekteki adaylar yok sayılır (`WorkflowInstanceStartCoordinator.cs:111-120`, `WorkflowDefinitionRuntimePlan.cs:154-170` `assignment.candidatePrincipalIds`); pozisyon kiracı kapsamlı depolarla çözülür (`WorkflowCandidateResolver.cs:29-80`, `PositionRepository.cs:10`). **Boş aday dizisi bugün reddedilir** (aşağıdaki satır; DL-3) | DL-1 kodu için hayır (MDM boş dizi gönderir, anahtar kapalı dağıtılır). Canlı için evet: §26 adım 1–4 |
| **(2026-12-01, tur 1 F-1) → DL-3** Platform güvenilir başlatma ayrıştırıcısı ve koordinatörü: boş ya da eksik `candidatePrincipalIds` kabul; şablonda da istekte de aday yoksa yeni 400, hiçbir şey ayırmadan | **Yok.** `TrustedWorkflowConsumerRequestParser.cs:68` → `TryStringArray` alan yoksa ya da dizi değilse `false` (`:275-277`), boşsa `false` (`:298-300`) → 400. Ayrıştırma geçince ilk adım adaysızsa motor bugün 503 `WORKFLOW_ASSIGNMENT_CANDIDATES_REQUIRED` döner (`WorkflowInstanceStartCoordinator.cs:111-120`, `:153-165`) — boş koltukla ayırt edilemez | **Bu paketin DL-3 dilimi** (sahip kararı 02; §8.7). MDM DL-1'i durdurmaz (anahtar kapalı dağıtılır); §26 adım 1 |
| Reddedilen seçenek (tur 1 F-1): ayrıştırıcıyı geçmek için yer tutucu aday göndermek | — | **Reddedildi.** Şablonun ilk adımı adaysızsa motor istekteki adaya düşer (`WorkflowInstanceStartCoordinator.cs:118-120`): çıplak bir değer olduğu gibi aday olur (`WorkflowCandidateResolver.cs:63`) ve görev kimsenin karar veremeyeceği bir sahibe atanır (sahipsiz onay — §8.4 A); geçerli bir pozisyon kimliği göndermek ise sahibin kaldırdığı servis geneli onaycıyı (R-2b) geri getirir. Kesin ret yerine sessiz yanlış atama verir |
| (2026-12-01) Platform servis kimliğiyle şablon / yayım okuma ucu (sahip kararı madde 3) | Yok (servis kimliğiyle açık uçlar yalnız POST `start`, `start-result`, `terminal-decision-evidence`, `cancel-preflight`, `cancel` — `InternalTrustedWorkflowConsumerController.cs:30-68`) | **Hayır — ölçümle düştü:** başlatma ucu şablon yok → 404, yayım yok → 409, aday yok → 503 / 400 cevaplarını hiçbir şey ayırmadan verir (`WorkflowInstanceStartCoordinator.cs:85-109`, `153-165`). Ekranın gönderimden önce hazırlığı göstermesi istenirse MOD-0023'te ayrı FU gerekir (AK-R5) |
| (2026-12-01) Platform canlı yapılandırması: `TrustedWorkflowStartAuthorization` satırı `{Diten.MDM, TRUSTED_WORKFLOW_CONSUMER, Item, ITEM-ACTIVATION}` | Yalnız `appsettings.Development.json:272-278`'de var; canlı yapılandırma ölçülmedi (dağıtım dosyası depoda yok) | **Canlı için evet** — §26 adım 1; sahibi MOD-0023 / işletme |
| (2026-12-01) Kiracı başına ITEM-ACTIVATION tanımı + ilk adımda onaycı ataması | Katalog şablonu atamasız (`product-identity-templates.json:138-157`); kurulum `--ensure-workflow-templates --tenant <guid> --apply` (runbook §4); atamayı kiracı yöneticisi Platform tanım düzenleyicisiyle ekler ve yayımlar (`platform.workflow.definitions.manage`) | **Kiracı canlıya alınmadan evet** — §26 adım 3. Atama eklenince kurulum aracı o kiracıda `drift` (çıkış 2) der: AK-R6 |
| MOD-0048 üç yeni liste | Tanım S0'da (FU01 §4); kod yok | S1'in ilk işi; Platform kodu için FU01 adlı adım yetkisi gerekir |
| P0 kabulü — GSKU, LSKU, Bitmiş Ürün (plan §4 P0, yazılmış parçaların kabulü) | Sürüyor | **S3 için evet** (kabul edilmemiş kümenin üstüne alan eklenmez) |
| Ebeveyn MOD-0290 paket revizyonu (O-16) | **Yapıldı** (2026-10-07; ebeveyn §4 GSKU / FG notları) | Hayır |
| Stok uygunluk sorgusu, kiracı geneli (O-11) | INVENTORY-BUNDLE v1 `/availability` tüzel kişi kapsamlı | S1 emekliye ayırmayı engellemez: sorgu yokken emekliye ayırma kapalı-başarısız reddedilir (§8.3) |
| 64 KB istek başlığı | **Var** — MDM ve ağ geçidi `Program.cs` (`MaxRequestHeadersTotalSize = 64 * 1024`, commit 9dfe859f2; ölçüldü 2026-10-07) | Hayır; S4 testle ölçer |
| Kalite birimine GxP sınıfı teyidi (Karar 3 notu) | Sorulacak | Hayır (karar a ile ilerlenir) |
| GMG-SCM-SOP-0001 v0.3 | Sahipte | Yalnız SOP kodu alanı için |

### 7.2 Sınırlar ve stok ekibinin taahhütleri

| Taraf | Taahhüt / sınır | Kaynak | MDM'ye etkisi |
|---|---|---|---|
| Stok (MOD-0173 / MOD-0174) | INVENTORY-BUNDLE (stok hareket / bakiye sözleşmesi) ve TRACE (lot / seri izleme sözleşmesi) sözleşmelerine `skuLevel: Item` ekler (yalnız ekleme) | cevap S1, 2026-10-07 | Kalemin stok satırı `(itemId, skuId, skuLevel) = (X, X, Item)`; S4 uçtan uca testi buna bağlı |
| Stok | Lot kimlik politikası `Item` düzeyini kabul eder | cevap S1 | Kalemde `lotControlled` stok kuralını sürer |
| Stok | DEC-INV-17'yi günceller (Model A + `ItemKind: Item`) | cevap S1 | Model B (CRM Product) yine tüketilmez |
| Stok | Hareket kuralını durumlara göre **stok uygular**; MDM yalnız durumu yayımlar | cevap S5 | §8.2; hareket türü eşlemesi O-20 |
| Stok | Uygunluk sorgusunu sağlar; MDM emekliye ayırmada çağırır | cevap S5 | §8.3; kiracı geneli cevap O-11 |
| Stok | Geçici kalem tablosu yok, taşınacak veri yok; dallar `feature/sce/mod-0173-inventory-ledger-valuation`, `feature/sce/mod-0174-lot-serial-tracking` | cevap S7 | Göç işi yok |
| Stok | v1.1 hazır olunca Prism köprüsünü kaldırır, gerçek MDM'ye karşı kendi G1 kapısının (stok ekibinin kimlik kapısı) maddelerini kapatır | plan §4a R-07 | S7 "hazır" bildirimi |
| Stok | Geçici "Model A seçici" rotası (W-UI-01) `/stockable-items` ile kalkar | plan §4a, soru S4 | S4 araması |
| Stok | Dev verisi isteği (R-07): birkaç Global Ürün + GSKU / LSKU + 1 lot takipli + 1 seri takipli + 1 hammadde kalemi | plan §4a | S7: paylaşılan dev verisini sahip girer, CT adımları verir |
| Stok | İstek listeleri (R-01 … R-09) bizim git'te yok (itilmemiş) | cevap ek | O-23 |
| Üretim (MOD-0193 BOM, MVP-3) | Parti reçetesi BOM'da, MDM kimliğine referansla | cevap S2 | Bu pakette alan yok; BOM sahibi O-19 |
| MDM P5 (madde + bileşim) | Madde kaydı + ruhsat / etiket bileşimi MDM'de, Ürün Tanımı Sürümüne bağlı | cevap S2 | Ayrı paket |
| Depo (MOD-0178) | Koli / palet GTIN'i, ambalaj hiyerarşisi | cevap S8 | P9 |
| Karantina (MOD-0175) | Tehlike sınıfı, CoA zorunlu mu, girişte varsayılan karantina; yeniden test kuyruğu | plan §4a, soru S3 | Sonra; `RetestDays` bugün yayımlanır |
| FEFO (MOD-0176) | Raf ömrü tüketicisi | plan §4a, soru S3 | `shelfLifeDays` |
| Satın Alma (MOD-0141/0142/0143/0145) | Kalem kimliği + birim; doğrulayıcı değişimi onların dosyası | tasarım §E | F7 |
| MOD-0048 (Platform) | Üç yeni liste; mevcut listeler değişmez | bu paket §4.3 | FU01 adlı adımı |
| MOD-0290 ebeveyn | GSKU / LSKU / Bitmiş Ürün alan tabloları | O-16 | revize edildi 2026-10-07 |

## 8. Runtime Constraints

### 8.1 Yaşam döngüsü (C2) ve geçişler

```text
Draft ──Submit──▶ PendingActivation ──onay (MOD-0023)──▶ Active ──Deactivate──▶ Deactivated ──Retire*──▶ Retired
  ▲                    │   │                                ▲                        │
  └──── Withdraw ──────┘   └── red / kapandı-kararsız ──▶ Draft│                        │
                                                               └─ onay (MOD-0023) ◀── RequestReactivation
                (yeniden etkinleştirme de PendingActivation'dan geçer; red / geri çekme → Deactivated)
                (* stok uygunluk denetimi, §8.3)                         (Retired geri dönmez)
```

| Geçiş | İzin | Onay | Not |
|---|---|---|---|
| oluştur / düzenle (Draft) | `create` / `update` | yok | Serbest düzenleme |
| Draft → PendingActivation | `submit` | başlatır | **2026-12-01 (§8.6):** önce Platform başlatma çağrısı, kalem kilitlenmeden; kesin ret (şablon yok / yayım yok / aday yok) → hiçbir kayıt yok, kalem kilitsiz, adlı hata (409 `ITEM_ACTIVATION_TEMPLATE_NOT_READY` · `ITEM_ACTIVATION_APPROVER_NOT_ASSIGNED` · `ITEM_ACTIVATION_NO_ELIGIBLE_APPROVER`); başarı → işlem kaydı + çit tek işlemde, taslak kilitlenir. Anahtar kapalıyken 503 `ITEM_ACTIVATION_APPROVAL_UNAVAILABLE`, yazım ve Platform çağrısı yok (`ItemActivationSkeletonHandlers.cs:59`). *(S1 iskeleti: 503, yazım yok; S2: önce işlem kaydı + çit, sonra başlatma — `ItemActivationWorkflowProcessor.cs:164`, `469-471`, `482`.)* |
| PendingActivation → Draft | `withdraw` | geri çekme | Motorda iptal |
| PendingActivation → Active | — (işçi) | **onaylandı** | Yapan ≠ onaylayan |
| PendingActivation → Draft | — (işçi) | reddedildi / kapandı-kararsız / kendi onayı | Taslak açılır |
| Active → Deactivated | `deactivate` | yok | Yeni girişte seçilemez; mevcut stok çıkabilir |
| Deactivated → PendingActivation → Active | `submit` (istek) · `withdraw` (geri çekme) | **onaylı** — ilk etkinleştirmeyle aynı yol | CT kararı (2026-10-06): yeniden etkinleştirme bir etkinleştirmedir (Karar 4). İşlem `ActivationKind = Reactivation` taşır; red / kapandı-kararsız / kendi onayı / geri çekme kalemi **Deactivated**'a döndürür |
| Deactivated → Retired | `retire` | yok | **Stok uygunluk denetimi geçmeli (§8.3).** Geri dönmez; kod yeniden kullanılmaz. Etkin kalem önce kullanım dışı bırakılır |
| Active → Retired | — | — | **Yok** (409; önce kullanım dışı) |
| Kritik alan düzeltmesi (Active) | `update` | **onaylı** | Sonraki dilim |

### 8.2 Stok hareket kuralı (stok uygular, MDM yayımlar)

| İç durum | Sözleşmedeki durum | Yeni giriş | Mevcut stoktan çıkış, hurda, iade | Ters kayıt (REVERSAL) |
|---|---|---|---|---|
| `Draft` | `Draft` | hayır | hayır | evet |
| `PendingActivation` (ilk etkinleştirme) | `Draft` | hayır | hayır | evet |
| `Active` | `Active` | evet | evet | evet |
| `Deactivated` | `Deactivated` | hayır | evet | evet |
| `PendingActivation` (yeniden etkinleştirme) | `Deactivated` | hayır | evet | evet |
| `Retired` | `Retired` | hayır | hayır | evet |

- Kural MDM'de **uygulanmaz**; MDM durumu sözleşmede yayımlar, stok her harekette canlı okur ve uygular. Hangi stok
  hareket türünün "giriş", "çıkış", "iade" sayılacağı (ör. müşteri iadesi, depolar arası transfer, sayım fazlası) stok
  ekibinin DEC-INV-17 güncellemesindedir (O-20).
- Durumdan bağımsız: `stockable: false` kayıtta stok yeni hareket kabul etmez, ters kayıt hariç (CT kararı O-26). Bu kural
  kalem ve ürün SKU'larının hepsine uygulanır; sözleşmede `LifecycleStatus` açıklamasında ve `x-notes`'ta yazılı.
- Yanıt enum'ları açıktır: stok bilinmeyen bir durum değeri görürse "yeni hareket yok" sayar, ters kaydı yine kabul eder.
- Emekli kalemde ters kayıtla geri gelen stok: O-24.
- Ürün satırlarının (GP / GSKU / LSKU / Bitmiş Ürün) iç durum eşlemesi: §16.3 (O-4).

### 8.3 Emekliye ayırmada stok uygunluk denetimi (soru S5; dilim S1'de yapılır)

1. `RetireItemCommand` yalnız `Deactivated` kalemde çalışır. Durum değişmeden önce MDM stok ekibinin uygunluk
   sorgusunu `(skuId = itemId, skuLevel = Item)` için çağırır.
2. **Sıfır olmayan stok:** herhangi bir tüzel kişide, herhangi bir stok durumunda (AVAILABLE, QUALITY_INSPECTION,
   QUARANTINE, BLOCKED, IN_TRANSIT) sıfırdan farklı miktar — eksi bakiye de sıfır değildir.
3. Sonuç sıfır değilse → **409 `ITEM_RETIRE_STOCK_NOT_ZERO`**; kalem `Deactivated` kalır.
4. Stok servisine ulaşılamıyorsa, bütçe dolarsa, 5xx ya da çözülemeyen cevap gelirse, cevap kiracının bütün tüzel
   kişilerini kapsamıyorsa → **503 `ITEM_RETIRE_STOCK_CHECK_UNAVAILABLE`**; kalem `Deactivated` kalır
   (kapalı-başarısız; "sessizce geçer" yoktur).
5. Çağrı MDM'nin servis kimliğiyle yapılır, kullanıcının belirteciyle değil; zaman bütçesi S1'de sabitlenir (öneri:
   MOD-0048 sağlayıcısıyla aynı 2 sn).
6. Reddedilen emekliye ayırma da denetim kaydı bırakır (`Outcome = Failed`, neden kodu ile — AUD-001 §3; §21).
7. Bugünkü engel: INVENTORY-BUNDLE v1 `/availability` "Tenant + LegalEntity scoped" — kiracı genelinde tek cevap
   vermiyor (O-11). Stok ekibinin kiracı geneli sorgusu gelene kadar madde 4 geçerlidir: emekliye ayırma reddedilir.

Aynı korumanın GSKU / LSKU / Bitmiş Ürün emekliye ayırmasında da olması önerilir; o komutlar ebeveyn paketindedir (O-11).

### 8.4 Kabul edilmiş GSKU kalıbı (WP-MDM-GSKU-ACCEPT-01; BL-552 — GP onay akışının motor cevaplarını karantinaya çevirmesi) — S2'nin tasarım kuralı

- **(A)** Kalem ancak motor bu istek için hiçbir şey tutmadığı biliniyorsa taslağa döner / kilidi bırakır: başlatma
  araması ↔ başlatma cevabı ayrıdır; "hiçbir şey gelmedi" yalnız bekleme penceresinden sonra güvenilir; motorun üç
  cevabı (açık → bekle; kapandı-kararsız → taslağa dön; çelişkili kanıt → takılı + uzlaştırma). **Sahipsiz onay olmaz.**
- **(B)** Hiçbir durum sonsuza dek, görünmeden, adlı bir çıkışı olmadan takılı kalmaz: her takılı durumun çıkışı ya
  yapanın aynı komutu ya kişidir (BL-530 — takılı onayın adlı çıkışı); iki gösterge sayar (`manual_reconciliation`,
  `needing_a_person`); depo "manuel uzlaştırma + yeniden denenebilir" çiftini reddeder; yazım sınıfları
  (kendiliğinden geçen → bekle, eşzamanlı → sayılı tekrar, diğer → takılı); makbuz bilen tekrar; yeni alanlar
  `IgnoreExtraElements` ile ve açılış denetimiyle.
- Takılı onay isteği taslağı **tutar** (GP onay akışı 3'teki karar ile aynı).
- **(C) (2026-12-01, R-2a):** "takılı tutar" kuralı yalnız motorun bir şey tutuyor olabildiği durumlar içindir. Motorun
  hiçbir şey tutmadığı **kesin** olan durumda (başlatmaya kesin ret: şablon yok, yayım yok, aday yok) kalem hiç
  kilitlenmez; kayıtlı bir işlemde aynı ret gelirse kilit (A)'nın kanıt kuralıyla bırakılır (§8.6.3). Bugünkü kodda bu
  cevaplar işlemi `AwaitingMakerReplay`'e götürür, çit kalır, işçi o işlemi taramaz
  (`ItemActivationWorkflowProcessor.cs:500-504`, `520-523`; `ProductIdentityWorkflowFaultPolicy.cs:189-197`;
  `ItemWorkflowOperationRepository.cs:162-167`) — revizyonun kapattığı açık budur.

### 8.5 Okuma yükü, başlık ve kapsam

- Stok her harekette sözleşmeyi canlı okur; MDM'ye ulaşamazsa hareketi reddeder. MDM olay yayımlamaz (MVP-1).
- MDM 64 KB'a kadar istek başlığını kabul eder (gelen belirteç ~35 KB). Ölçüldü 2026-10-07: MDM ve ağ geçidi
  `Program.cs` içinde `MaxRequestHeadersTotalSize = 64 * 1024`. Bu sınır sözleşmenin parçasıdır; düşürülmesi yasak.
- Kalem satırları kiracı genelinde, ürün satırları sunucunun çözdüğü tüzel kişi kapsamıyla süzülür. Başka kiracının
  kimliği "yok" ile aynı cevabı alır (404 / `notFound`).

### 8.6 Kiracı hazırlığı ve başlatma sırası

Ölçüm tabanı: origin/main `2cea20b67` (2026-12-01). Satır numaraları o tabana göredir; DL-1 prompt'u güncel tabanda
yeniden ölçer.

#### 8.6.1 Bugünkü durum (ölçüldü)

| Konu | Kod |
|---|---|
| Anahtar kapalıyken gönderim 503, yazım yok | `ItemActivationSkeletonHandlers.cs:48-59` (`:59`); `Program.cs:283-299` |
| Servis genelinde tek şablon ve tek onaycı pozisyonu | `ItemActivationWorkflowOptions.cs:12-15`; `ItemActivationWorkflowStartRequestFactory.cs:12-19`, `68`, `83`, `107`, `112-120` |
| Önce işlem kaydı, sonra çit, sonra başlatma | `ItemActivationWorkflowProcessor.cs:164` (`ReserveAsync`), `408-410`, `458-471` (`FenceActivationSubmitAsync`, gönderim izi), `482` (`StartAsync`); `ItemRepository.cs:241-253` |
| Çit kalemi düzenlemeye kapatır | `ItemRepository.cs:218-224` (`ActivationSubmitOperationId == null` koşulu, `ITEM_ACTIVATION_SUBMIT_IN_FLIGHT`) |
| Kilidi bırakan yol yalnız 400 / 403 | `ItemActivationWorkflowProcessor.cs:492-497` + `IdentityApprovalBinding.cs:49-52` |
| 404 / 409 (tanım hazır değil) → `AwaitingMakerReplay`, çit kalır | `ProductIdentityWorkflowFaultPolicy.cs:189-197` → `ItemActivationWorkflowProcessor.cs:500-504`; arama `NotFound` da aynı yere: `:520-523` |
| İşçi `AwaitingMakerReplay`'i taramaz | `ItemWorkflowOperationRepository.cs:162-167`, `869-878`; gösterge onu takılı sayar: `:880-892` |
| Platform 404 / 409 / aday yok hiçbir şey ayırmadan döner | `WorkflowInstanceStartCoordinator.cs:85-109` (şablon / yayım; anahtar araması `:121`'den sonra), `:153-165` (ilk çağrıda aday yok → 503 `WORKFLOW_ASSIGNMENT_CANDIDATES_REQUIRED`, yalnız yapan → 400 `WORKFLOW_NO_ELIGIBLE_APPROVER`; "Nothing is reserved") |
| Şablon adımındaki aday istekteki adayı ezer | `WorkflowInstanceStartCoordinator.cs:111-120` |
| Başlatma anahtarı belirlenimci | `ItemActivationWorkflowStartRequestFactory.cs:42-43` (`OperationIdFor(tenant, item, version, kind)` — yapanı içermez), `:64` (`item-activation:{tenant}:{operationId}`) |
| Platform aynı anahtarın tekrarına aynı örneği döner; başka yapan ya da başka bilgi → 409 | `WorkflowInstanceStartCoordinator.cs:216-255` (parmak izi yapanı, şablon sürümünü, adayları ve `dueAt`'i içerir: `:179-185`) |
| İptal | `TrustedWorkflowCancellationCoordinator.cs`: ön kontrol servis kimliğiyle, örnek `Active` + görev `WaitingApproval` / `WaitingEvidence` + yükseltilmemiş ise sürümleri döner; iptal yalnız aynı yapanın devredilmiş belirteciyle (`DelegatedMakerUserId` eşitliği, değilse 403 `WORKFLOW_TRUSTED_CANCEL_REQUESTER_FORBIDDEN`) ve sürüm eşitliğiyle. MDM istemcisinde ikisi de var (`PlatformProductIdentityWorkflowClient.cs:19-20`) |
| Güvenilir başlatma ayrıştırıcısı boş / eksik aday dizisini reddeder (tur 1 F-1) | `TrustedWorkflowConsumerRequestParser.cs:68`, `:275-277`, `:298-300` → 400; DL-3 |
| Şablon yeniden yayımlanırsa aynı anahtarın tekrarı aynı örneğe dönmez | parmak izi şablon sürümünü içerir (`WorkflowInstanceStartCoordinator.cs:179-185`) → 409 `WORKFLOW_START_IDEMPOTENCY_CONFLICT` (`:240-255`) |
| Kapanmış rezervasyonun anahtarı her tekrarda kapanış nedenini döner, canlanmaz | `WorkflowInstanceStartCoordinator.cs:264-274` (`ClosedAnswer`) |
| Rezervasyon doğrulayıcısı boş onaycı ve dolu gönderim izini reddeder | `ItemWorkflowOperationRepository.cs:588-605` (`:595` `ApproverPositionId != Guid.Empty`, `:605` `LastStartSentAtUtcTicksV1 == 0`) |

**Dayanak dosyaları (tam yol, origin/main `2cea20b67`; inceleme paketine girer):**

- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ItemMaster/Handlers/CommandHandlers/ItemActivationSkeletonHandlers.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ItemMaster/Activation/ItemActivationWorkflowProcessor.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ItemMaster/Activation/ItemActivationWorkflowStartRequestFactory.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ProductItemSkuMaster/Workflow/ProductIdentityWorkflowFaultPolicy.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ProductItemSkuMaster/Workflow/IdentityApprovalBinding.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Persistence/Repositories/ItemRepository.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Persistence/Repositories/ItemWorkflowOperationRepository.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Workflow/PlatformProductIdentityWorkflowClient.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Api/Configuration/ItemActivationWorkflowOptions.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Api/Program.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Api/Services/ItemMaster/ItemActivationWorkflowRecovery.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Api/appsettings.Development.json` (`:53-57`; tam dosya ZIP'e girer)
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/Services/WorkflowInstanceStartCoordinator.cs`
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/Services/TrustedWorkflowCancellationCoordinator.cs`
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/WorkflowDefinitionRuntimePlan.cs`
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/Handlers/CommandHandlers/WorkflowCandidateResolver.cs`
- `services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Repositories/PositionRepository.cs`
- `services/Diten.Platform/src/Diten.Platform.API/Models/Workflow/TrustedWorkflowConsumerRequestParser.cs`
- `services/Diten.Platform/src/Diten.Platform.API/Controllers/Internal/InternalTrustedWorkflowConsumerController.cs`
- `services/Diten.Platform/src/Diten.Platform.API/Seed/workflow-templates/product-identity-templates.json`
- `services/Diten.Platform/src/Diten.Platform.API/appsettings.Development.json` (`:272-278`; tam dosya ZIP'e girer)
- `frontend/Diten.Web/Views/MasterDataManagement/Items/ItemRefusals.cs`
- `docs/guides/operations/service-trust-chain-runbook.md`

#### 8.6.2 Başlatma sırası (yol i)

Gönderim ve yeniden etkinleştirme isteği (`ItemActivationRequests.StartAsync`) şu sırayla yürür; anahtar, durum,
sürüm, R-04 alan kapısı, yapan ve belirteç denetimleri bugünkü yerinde kalır (`ItemActivationSkeletonHandlers.cs:47-69`):

1. **Aynı işlem kayıtlı mı** (`OperationIdFor` belirlenimci): kayıtlıysa bugünkü makine cevap verir — **anahtardan
   bağımsız** (tur 1 F-6). Anahtar yalnız **yeni** işlemi durdurur: bugün `:59` bilinen işlemi de 503'le kesiyor; DL-1'de
   anahtar denetimi `known == false` dalına taşınır (§8.6.6).
2. **Başlatma isteği bellekte kurulur, yazılmaz.** İstekte `candidatePrincipalIds: []` (DL-3) ve `dueAt: null` gider.
   `dueAt` gönderilmez, çünkü Platform parmak izine girer (`:179-185`) ve her çağrıda yeniden hesaplanan bir değer aynı
   isteğin tekrarını 409 `WORKFLOW_START_IDEMPOTENCY_CONFLICT`'e çevirir; süre kiracı şablonunun adımındaki SLA'dan gelir.
3. **Platform `start` çağrısı** (servis kimliği + yapanın devredilmiş belirteci). Bütçe içinde aynı anahtarla en çok bir
   kez daha gönderilebilir (anahtar belirlenimci; tekrar ikinci örnek açamaz). **Pencere ve iptal belirteci (tur 1
   F-4, tek yol):** pencere başlatma isteğinin gönderildiği anda açılır. Gönderimden itibaren Platform çağrısı, tekrarı ve
   ardından gelen yerel yazım (aşağıdaki tablonun hangi satırı olursa) HTTP isteğinin iptal belirtecinden **ayrılır**;
   kendi bütçeleriyle (Platform istemcisinin 2 sn bütçesi, Mongo işlem zaman aşımı) sonuna kadar yürür. İstemci bağlantıyı
   kesse ya da ağ geçidi zaman aşımına düşse de MDM ya kaydı yazar ya da tablodaki adlı sonuca gider; "iz kalmadı" yalnız
   süreç ölümünde olur (§8.6.4).
4. Cevaba göre:

| Platform cevabı | MDM'nin yaptığı | Kullanıcıya |
|---|---|---|
| 201 / 200 başarı (örnek + görev) | Tek Mongo işleminde: işlem kaydı (`WorkflowStarted`, başlatma kanıtıyla) eklenir **ve** kalem çitlenir (koşul: sürüm = beklenen, durum = kaynak, çit boş). Ardından bugünkü `ApplyLocalPendingAsync` → `PendingActivation`. Ekleme `ReserveAsync` doğrulayıcısını kullanmaz (o `ApproverPositionId != Guid.Empty` ve `LastStartSentAtUtcTicksV1 == 0` ister — `ItemWorkflowOperationRepository.cs:595`, `:605`); yeni doğrulayıcı §8.6.5 | 202 / 200 (bugünkü gibi) |
| Başarı, çitli yazım **reddedildi** (herhangi bir nedenle: işlem kimliği çakışması, çit dolu, sürüm / durum tutmuyor) | **Önce okunur (tur 1 F-2):** `OperationId` ile işlem kaydı ve kalemin `ActivationSubmitOperationId` / `ActivationWorkflowBinding`'i. (a) Kayıt bu örneğe bağlı ya da kalemin çiti / bağı bu işleme ait → eşzamanlı aynı isteğin kazananı yazmıştır → tekrar cevabı, **iptal yok**. (b) Kayıt başka örneğe bağlı → 409, iptal yok. (c) Kayıt yok ve kalem bu işleme bağlı değil (kalem gerçekten değişti) → aynı istekte `cancel-preflight` + `cancel` (yapanın belirteci, örnek ve görev sürümleriyle); işlem kaydı yazılmaz | (a) 200 / 202 · (b) 409 `ITEM_ACTIVATION_WORKFLOW_OPERATION_CONFLICT` · (c) 409 `ITEM_ACTIVATION_SUBMIT_TARGET_CHANGED` |
| Başarı, (c) iptali de yapılamadı (onaycı o arada karar verdi, yükseltildi, Platform cevapsız) | İşlem kaydı **çitsiz** `ManualReconciliationRequired` olarak yazılır, son hata `ITEM_ACTIVATION_START_UNBOUND`; gösterge sayar (`manual_reconciliation`, `needing_a_person`); kararı kaleme uygulanmaz (kalem bağlı değil) | 409 `ITEM_ACTIVATION_WORKFLOW_MANUAL_RECONCILIATION_NEEDED` (var olan kod) |
| Başarı, yerel yazım **altyapı hatasıyla** düştü ya da commit sonucu bilinmiyor (Mongo bağlantı / zaman aşımı / yazım onayı hatası; tur 1 F-3) ya da **geçici yazım çakışması** (`WriteConflict`, `TransientTransactionError` etiketi — ör. eşzamanlı aynı isteğin işlemi açıkken; tur 2 F-13) | **İptal yok.** Geçici çakışmada tek Mongo işlemi aynı istek içinde sınırlı sayıda (en çok 3) yeniden denenir; her denemeden sonra reddedilirse yukarıdaki "çitli yazım reddedildi" okuma kuralı uygulanır. Diğer hatalarda ve denemeler tükenince önce kayıt yeniden okunur: yazılmışsa (a) gibi devam. Okunamıyor ya da yazılmamışsa: uyarı günlüğü (kiracı, kalem, işlem ve örnek kimliği — sahipsiz örnek izi, §8.6.4); yapanın aynı isteği aynı anahtarla aynı örneği alıp yazar | 503 `ITEM_ACTIVATION_WORKFLOW_RETRY_SCHEDULED` (tekrar deneyin) |
| 404 (şablon yok) · 409 `WORKFLOW_TEMPLATE_NO_ACTIVE_VERSION` / `…_VERSION_NOT_FOUND` / `…_NOT_PUBLISHED` | **Hiçbir şey yazılmaz**, çit yok, sürüm değişmez | 409 `ITEM_ACTIVATION_TEMPLATE_NOT_READY` (yeni) |
| 400 `WORKFLOW_TEMPLATE_CANDIDATES_MISSING` (DL-3: şablonun ilk adımında da istekte de aday yok) ya da 400 `WORKFLOW_ASSIGNMENT_CANDIDATES_REQUIRED` | Hiçbir şey yazılmaz; **yeniden denenmez** (kurulum eksiği) | 409 `ITEM_ACTIVATION_APPROVER_NOT_ASSIGNED` (yeni) |
| 503 `WORKFLOW_ASSIGNMENT_CANDIDATES_REQUIRED` (boş koltuk: şablonda pozisyon var, etkin sahibi yok; ilk çağrıda hiçbir şey ayrılmaz — `:153-165`) | Hiçbir şey yazılmaz; istek içinde yeniden denenmez | 503 `ITEM_ACTIVATION_APPROVER_SEAT_EMPTY` (yeni; "onay pozisyonunda şu an kimse yok, sonra yeniden gönderin") |
| 400 `WORKFLOW_NO_ELIGIBLE_APPROVER` (koltukta yalnız yapan) | Hiçbir şey yazılmaz | 409 `ITEM_ACTIVATION_NO_ELIGIBLE_APPROVER` (yeni) |
| Kapanmış rezervasyonun anahtarı (her tekrarda kapanış nedeni, `:264-274`): 400 / 503 aday yok, ya da başka 400 | Hiçbir şey yazılmaz; kod yukarıdaki aday satırlarıyla eşlenir, diğer 400'ler aşağıdaki "diğer" satırıyla | aynı yeni kodlar |
| 409 `WORKFLOW_START_IDEMPOTENCY_CONFLICT` (tur 1 F-8: aynı sürümü başka kişi gönderiyor **ya da** şablon bu anahtarın ilk çağrısından sonra yeniden yayımlandı — parmak izi şablon sürümünü içerir) | Hiçbir şey yazılmaz, iptal yok (MDM o örneğin kimliğini bilmez) | 409 `ITEM_ACTIVATION_START_KEY_CONFLICT` (yeni; cümle: "Bu kalem sürümü için onay isteği başka bilgilerle zaten başlatılmış — başka bir kişi göndermiş ya da onay şablonu değişmiş olabilir. Sayfayı yenileyin; kalemi güncelleyip yeniden gönderin.") |
| Diğer 400 / 401 / 403 (yapanın oturumu, izni, servis kimliği, tüketici izni; DL-3 canlıda yokken boş dizinin 400'ü dahil) | Hiçbir şey yazılmaz | Bugünkü eşleme: 401 oturum, 403 izin, 503 `ITEM_ACTIVATION_WORKFLOW_PROVIDER_UNAVAILABLE` |
| Bilinmeyen sonuç: zaman aşımı, diğer 5xx / 503, okunamayan ya da kabul edilemeyen başarı, 409 `WORKFLOW_START_NOT_COMPLETED` (iki denemeden sonra) | İşlem kaydı `StartOutcomeUnknown` olarak, gönderim izi (`LastStartSentAtUtcTicksV1`) ile yazılır; kalem koşulu tutuyorsa çitle, tutmuyorsa çitsiz (çitsiz kaydın sonları §8.6.3). Bundan sonrası bugünkü (A) / (B) makinesi + §8.6.3 | 503 `ITEM_ACTIVATION_WORKFLOW_RETRY_SCHEDULED` (var olan) |

**Neden bilinmeyen sonuçta kayıt yazılır:** R-2a "kayıt açılmadan red" hazır olmayan kiracı içindir; o cevaplar kesindir
ve hiçbir şey yazmaz. Bilinmeyen sonuçta motor örneği açmış olabilir; kayıt yazılmazsa o örneği MDM bir daha bulamaz
(sahipsiz onay — §8.4 A). Bu, yol (ii) değildir (kayıt açıp hemen kapatma yok); kule onayına sunulur: AK-R1.

#### 8.6.3 Kilidi bırakan vazgeçme yolu (kayıtlı işlemler)

Kayıtlı bir işlem (bilinmeyen sonuçtan ya da 2026-12-01 öncesi koddan) şu kuralla kilidini bırakır; yazım bugünkü
`AbandonBeforeStartAsync`'tir (`ItemWorkflowOperationRepository.cs:465-485`: çit yalnız kendisininse kalkar, sürüm +1,
gönderim izi karar verilen değerle aynı kalmalı; giriş noktaları `StartOutcomeUnknown`, `AwaitingMakerReplay`,
`ManualReconciliationRequired` — `:516-519`):

| Durum | Kural |
|---|---|
| Yapanın aynı isteği yeniden gönderildi, cevap 404 / 409 tanım hazır değil / aday yok (DL-3'ün 400 `WORKFLOW_TEMPLATE_CANDIDATES_MISSING`'i dahil), ve bu işlemin **hiç önceki gönderimi yoktu** (gönderim izi bu denemeden önce 0) | Hemen vazgeç (bu gönderimin cevabı kesin; Platform anahtarı okumadan reddetti — `:85-109`). Kod: yeni ret kodu (§8.6.2 tablosu) |
| Aynı cevap (400 `WORKFLOW_TEMPLATE_CANDIDATES_MISSING` dahil — tur 2 F-15: bu 400 yalnız bu gönderimin kesin cevabıdır, önceki gönderimin ne açtığını söylemez), ama işlemin önceki gönderimi vardı | Önceki gönderim örnek açmış olabilir → **doğrudan vazgeçme yok**; aynı istekte önce `start-result` araması: bulundu → `WorkflowStarted` (bugünkü yol); `NotFound` ve bekleme penceresi geçti → vazgeç; pencere içinde → `StartOutcomeUnknown`'a pencere sonuna yeniden deneme (işçi taşır; `AwaitingMakerReplay`'e gitmez, gösterge takılı saymaz — tur 1 F-11) + yeni ret kodu |
| İşçi, `StartOutcomeUnknown` işleminde arama yaptı | `NotFound` ve pencere geçti → **vazgeç** (bugün `AwaitingMakerReplay`'e gidiyordu: `ItemActivationWorkflowProcessor.cs:520-523`); pencere içinde → pencere sonuna yeniden deneme (takılı sayılmaz); `Incomplete` → bugünkü gibi |
| İşçi, `AwaitingMakerReplay` işleminde son hata `PRODUCT_IDENTITY_WORKFLOW_DEFINITION_NOT_READY`, `…_APPROVER_NOT_ASSIGNED`, `…_NO_ELIGIBLE_APPROVER`, `…_SERVICE_UNAVAILABLE_RESUBMIT`, `…_SESSION_EXPIRED`, `…_START_PERMISSION_REQUIRED`, `WORKFLOW_START_NOT_COMPLETED` ya da yeni ret kodları (başlatma tarafı park; §8.6.6 yol 1–3) | **Kurtarma taraması:** işçi bu işlemleri de bulur (tarama süzgecine yalnız bu kodlarla ek) ve **yalnız arama** yapar (başlatma göndermez — belirteç yok): bulundu → `WorkflowStarted`; `NotFound` ve pencere geçti → vazgeç; diğer → dokunmaz. Diğer `AwaitingMakerReplay` işlemleri taranmaz (bugünkü gibi) |
| **Çitsiz** `StartOutcomeUnknown` kaydı (§8.6.2 son satır; tur 1 F-5) | İki adlı son, ikisi de tarama dışı: (1) arama `NotFound` ve pencere geçti → işlem uç durum `Superseded` (son hata `ITEM_ACTIVATION_SUBMIT_TARGET_CHANGED`); **kalem yazılmaz** (`AbandonBeforeStartAsync` sürüm koşulu `:476` çitsiz kayıtta tutmaz — sürüm çatışmasında bitmeyen işlem kalmaz); (2) arama örneği **buldu** → çitsiz kayda karar uygulanmaz, `WorkflowStarted`'a geçilmez; işlem `ManualReconciliationRequired`, son hata `ITEM_ACTIVATION_START_UNBOUND` (iki gösterge sayar; işçinin belirteci olmadığından iptal edemez, çıkışı kişidir — BL-530). Yeni uç yazımı: yalnız işlem belgesini uç duruma geçiren, kaleme dokunmayan yazım (`Superseded` bugün `NotScanned`'de: `:162-167`) |

Denetim: her vazgeçme bugünkü yoldan iz bırakır (işçide `ApplyItemActivationDecisionCommand` yerine vazgeçmenin
uyarı günlüğü + işlem kaydında son hata; kullanıcı isteğinde `item.submitted` `Outcome = Failed`; ret nedeni kayıtta değil, cevapta ve uyarı günlüğünde — §21 S1 ölçümü, AC-14). Hiçbir
kayıt fiziksel silinmez; vazgeçilen işlem uç durumdadır (`AbandonedBeforeWorkflowStart`).

**Var olan kilitli kalemler (kurtarma):** canlıda anahtar hiç açılmadığından (R-1; kapalıyken gönderim yazmadan 503
döner, `ItemActivationSkeletonHandlers.cs:59`) canlıda kilitli kalem **beklenmez**; dev / test ortamlarında olabilir.
Göç yazılmaz: yukarıdaki kurtarma taraması onları bir işçi turunda bırakır. Ölçüm canlı sırasının adımıdır (§26 adım 2:
`mdm_item_workflow_operations`'ta `Checkpoint ∈ {StartOutcomeUnknown, AwaitingMakerReplay}` sayısı, kiracı başına; canlıda
beklenen 0).

#### 8.6.4 Çökme güvenliği ve sahipsiz örnek (tek kural)

Başlatma başarılı döner, MDM çitli yazımı yapamadan süreç ölürse Platform'da MDM kaydı olmayan bir örnek kalır. Kural:

> **Sahipsiz örnek kaleme hiçbir şey yazmaz; çıkışı yapanın aynı isteğidir; o olmazsa bir kişidir.**
> (1) MDM işçisi yalnız kendi işlem kayıtlarını tarar ve karar yazımı bir işlem talebi ister
> (`ItemWorkflowOperationRepository.cs:162-167`, `869-878`) — kaydı olmayan örneğin kararı hiçbir yere uygulanmaz.
> (2) Yapan aynı isteği (aynı kalem, aynı sürüm) yinelerse anahtar aynıdır (`ItemActivationWorkflowStartRequestFactory.cs:42-43`,
> `:64`; `dueAt` gönderilmediği için parmak izi de aynıdır) → Platform aynı örneği döner (`WorkflowInstanceStartCoordinator.cs:216-255`)
> → MDM kaydı ve çiti yazar; kalem bu arada değiştiyse aynı istekte iptal eder (§8.6.2). (3) Kalem değişir ve yapan
> yinelemezse örnek Platform'da açık kalır; Platform'un zaman aşımı arka plan işleri kapalıyken koşmaz; MDM onu
> bulamaz. Başarılı başlatma cevabı yazımdan **önce** uyarı günlüğüne düşer (kiracı, kalem, işlem ve örnek kimliği; kişisel
> veri yok) — sahipsiz örneği bulan iz budur; kapatma MOD-0023'ün iş akışı yönetimindedir (AK-R2).

Pencere (tur 1 F-4): başlatma isteğinin **gönderildiği** anda açılır, tek Mongo işleminin sonucu bilinince kapanır.
Gönderimden sonrası HTTP isteğinin iptal belirtecinden ayrıldığı için (§8.6.2 adım 3) istemci kopması ya da ağ geçidi zaman
aşımı pencereye girmez; bilinmeyen Platform sonucunda kayıt yazıldığı için ağ zaman aşımı da girmez; yalnız süreç ölümü
girer.

**Eşzamanlı iki gönderim (aynı kalem, aynı sürüm):** anahtar aynıdır (işlem kimliği yapanı içermez). Aynı kişi → Platform
benzersiz rezervasyonla tek örnek açar, ikinci çağrı aynı örneği alır; MDM'de tek işlem kaydı yazılır, kaybeden kayıt
çakışmasında kaydı okur, aynı örneği görür ve **iptal etmez**. Başka kişi → Platform ikinciye 409 idempotency çakışması
döner (parmak izi yapanı içerir); ikinci istek hiçbir şey yazmaz ve iptal etmez. Kaybeden kendi örneğini iptal etmek
zorunda kalmaz, çünkü kendi örneği yoktur.

**İptal yeni örneği iptal edebilir mi (ölçüldü):** evet — yeni örnek `Active`, ilk görev `WaitingApproval` (ya da
şablon kanıt isterse `WaitingEvidence`), yükseltilmemiş; ön kontrol sürümleri verir, iptal aynı yapanın belirteciyle
çalışır (yapan aynı istektedir). Yapamadığı tek durum onaycının o milisaniyelerde karar vermesi ya da yükseltmedir →
§8.6.2 "iptal de yapılamadı" satırı.

#### 8.6.5 Onaycı, yapılandırma ve anahtar

- `ItemActivationWorkflowOptions`: `ApproverPositionId`, `DueAfterSeconds` ve `TemplateId` **kalkar** (tur 1 F-9:
  `TemplateId` tek bir kiracının tanım kimliğidir, kiracılar arası tek değer olamaz); bu anahtarlardan biri yapılandırmada
  dolu ise açılış adla reddedilir (`ITEM_ACTIVATION_WORKFLOW_CONFIGURATION_INVALID`) — işletmeci etkisiz ya da tek
  kiracıya bağlı bir ayarın çalıştığını sanmasın. Kalanlar: `TemplateCode` (zorunlu; her kiracının kendi tanımı o kodla),
  `ReasonCode`, `CommentRequired`, `EvidenceRequired` (sabit, parmak izinde aynı).
- Fabrika: yeni istek `[]` aday, `null` süre ve yalnız `TemplateCode` gönderir; yeni işlem kaydına `ApproverPositionId`
  yazılmaz (`Guid.Empty`). **Tekrar gövdesi kuralı (tur 2 F-14):** `Rehydrate` (`ItemActivationWorkflowStartRequestFactory.cs:103-110`,
  aday `:107`) `ApproverPositionId == Guid.Empty` ise `candidatePrincipalIds: []` gönderir (bugün koşulsuz `position:{id}`
  kurar — boş kimlikte `position:00000000-…` giderdi). 2026-12-01 öncesi kayıtların `Rehydrate`'i saklanan pozisyonu ve şablon kimliğini göndermeye
  devam eder (aynı anahtarın aynı Platform parmak izi). MDM'nin işlem parmak izi formülü (`Fingerprint(tenant, operation,
  item, kind, version, maker, reason)`) pozisyonu içermez ve **değişmez** — eski kayıtların talep ve tekrar eşleşmesi korunur.
- **Doğrulayıcı (tur 1 F-10):** `ItemWorkflowOperationRepository.IsValidForReservation` (`:588-605`) eski yol için aynen
  kalır (`:595` `ApproverPositionId != Guid.Empty`, `:605` "hiç gönderilmedi"). Başlatmadan sonra yazılan kayıt için yeni
  doğrulayıcı: `ApproverPositionId == Guid.Empty` **zorunlu**, `WorkflowTemplateId == null` ve `WorkflowTemplateCode` dolu,
  `LastStartSentAtUtcTicksV1 > 0`, giriş durumu yalnız `WorkflowStarted` (başlatma kanıtı tam), `StartOutcomeUnknown` ya da
  `ManualReconciliationRequired` (`ITEM_ACTIVATION_START_UNBOUND`); diğer alanlar `:588-604` ile aynı.
- `Enabled` kalır, gerekçe: (1) canlı sırasının son adımı ve geri dönüş tek anahtardır (§26); (2) kiracı hazırlığına
  karar vermez (onu başlatma cevabı verir), yalnız servisin **yeni** gönderim kabul edip etmediğine; (3) kapalıyken Platform'a
  yeni başlatma gitmez. Anahtar kapalıyken **geri çekme ve kayıtlı işlemin yapan tekrarı açık kalır** (§8.6.6); işçi kendi
  anahtarıyla çalışmaya devam eder.
- Kiracı izolasyonu: başlatma, arama, ön kontrol ve iptal kiracı kimliğiyle gider; şablon ve pozisyon Platform'da kiracı
  kapsamlı depolardan okunur; bir kiracının hazır olması başka kiracıya hiçbir şey açmaz. Başka kiracının kalemi 404.

#### 8.6.6 `AwaitingMakerReplay`'e giden yollar ve çıkışları (tur 1 F-6)

DL-1'den sonra bir işlemi `AwaitingMakerReplay`'e götüren yolların tamamı yalnız **kayıtlı** işlemlerdedir (yeni yol
kesin retlerde kayıt açmaz):

| # | Yol (kod) | Çıkış |
|---|---|---|
| 1 | Kayıtlı işlemin yeniden gönderiminde Platform "yapanın işi" cevabı: oturum düştü (401), başlatma izni yok (403), onaycı yok / yalnız yapan (400), tanım hazır değil (404 / 409) — `ItemActivationWorkflowProcessor.cs:500-504` | Tanım / onaycı kodları: §8.6.3 (hemen vazgeçme ya da arama + vazgeçme) ve işçi kurtarma taraması. Oturum / izin (`PRODUCT_IDENTITY_WORKFLOW_SESSION_EXPIRED`, `…_START_PERMISSION_REQUIRED`): yapanın aynı isteği; yapan kalıcı yoksa işçinin yalnız-arama kurtarma taraması (aşağıdaki kural) |
| 2 | Servis kimliği / tüketici izni reddi, "hiçbir şey başlamadı" (`…_SERVICE_UNAVAILABLE_RESUBMIT`) — `:505-509` | İşçi kurtarma taraması (yalnız arama → vazgeçme) ya da yapanın aynı isteği |
| 3 | Arama `Incomplete` (`WORKFLOW_START_NOT_COMPLETED`) — `:520-523` | **İşçinin yalnız-arama kurtarma taramasına girer** (tur 2 F-16): bulundu → `WorkflowStarted`; `NotFound` + pencere geçti → vazgeç; yine `Incomplete` → planlı yeniden deneme. Yapanın aynı isteği de çıkıştır |
| 4 | Geri çekmenin iptali yapan belirteci bekliyor (`WithdrawalPreflightObserved` / `WithdrawalOutcomeUnknown` → park) — `:289-305` | Yapanın aynı geri çekme isteği. Yapan kalıcı yoksa (hesap kapalı, izni alındı): Platform iptali yalnız aynı yapana açıktır, MDM onu yapamaz → **kişi çıkışı: onaycının Görev Merkezi'ndeki kararı** (onay ya da red). İşçi parkı **yalnız ön kontrolle** tarar (servis kimliği, belirteç gerekmez): görev artık iptal edilemez (karar verildi) → bugünkü `ClosedBeforeWithdrawalAsync` (`:274-279`) işlemi `AwaitingDecision`'a döndürür ve olağan gözlem kararı uygular |
| — | Arama `NotFound` | DL-1'de artık `AwaitingMakerReplay`'e gitmez: pencere içinde yeniden deneme, sonra vazgeçme (§8.6.3) |

**Yapan kalıcı yoksa tek kural (tur 2 F-16):** başlatma tarafındaki park (yol 1–3) işçinin **yalnız-arama** kurtarma
taramasına girer (başlatma göndermez); geri çekme parkı (yol 4) işçinin **yalnız-ön-kontrol** taramasına girer ve kişi
çıkışı onaycının kararıdır. İkisi de yapanın belirtecini gerektirmez; bitene kadar `manual_reconciliation` sayar, geri çekme
parkı bir saatten uzun cevapsızsa `needing_a_person` da sayar (`ItemWorkflowOperationRepository.cs:851`, `:895-900`).
Onaycının da kalıcı olarak karar vermediği durum AK-R2'deki MOD-0023 yönetici yoluna bağlıdır.

**Anahtar kuralı:** anahtar yalnız yeni işlemi kapatır. `ItemActivationRequests.StartAsync`'te anahtar denetimi (`:59`) yalnız
`known == false` dalında; `WithdrawAsync`'te (`:135`) kaldırılır. Böylece 1–4'ün yapan tekrarı ve işçi kurtarma taraması
anahtar kapalıyken de çalışır; kayıtlı işlem için Platform'a yalnız işlemin kendi anahtarıyla yeniden gönderim ya da arama gider; o anahtar
altında en çok bir örnek olur.

### 8.7 Platform dilimi (DL-3 · MOD-0023 dosyaları)

Dayanak: tur 1 F-1 ve [sahip kararı 02](../../../../docs/records/decisions/2026-12/mdm-fu04-platform-slice-owner-decision-02.md)
(aktarılan söz "Evet, FU04 içinde", 2026-12-01; XMC-001 sözü — MOD-0023 onayları sahibin hesabından verilir). Emsal: ebeveyn
paketin Platform dosyalarını adıyla listeleyen dilimi (`MOD-0290-product-item-sku-master.md`, güvenilir iş akışı
dosyaları). Kod başlamadan kule XMC-001 sözünü sahibe kendi sohbetinde bir kez daha teyit ettirir; dilimi **MOD-0023 kulesi
inceler** (AK-R9). Bu dilim olmadan MDM'nin boş aday dizisi canlıda her gönderimde 400 alır.

**Kapsam — yalnız iki üretim dosyası + Platform testleri:**

| Dosya | Değişiklik |
|---|---|
| `services/Diten.Platform/src/Diten.Platform.API/Models/Workflow/TrustedWorkflowConsumerRequestParser.cs` (`:68`, `:267-305`) | Güvenilir başlatmada `candidatePrincipalIds` **eksik** ya da `[]` → boş liste (bugün `:275-277` ve `:298-300` reddediyor). Diğer kurallar aynen: dizi olmayan değer, dize olmayan / boş / sınır dışı öğe, tekrar, 100'den fazla öğe reddedilir. `TryStringArray` dosyada yalnız `:68`'de kullanılıyor (ölçüldü); değişiklik başka alanı etkilemez |
| `services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/Services/WorkflowInstanceStartCoordinator.cs` | Yalnız güvenilir başlatma yolunda: yayımlı sürümün ilk adımında aday yok **ve** istekte aday yok ise (`:111-120`'deki aday kaynağı boş) → yeni 400 `WORKFLOW_TEMPLATE_CANDIDATES_MISSING`, anahtar araması ve rezervasyondan **önce** (hiçbir şey yazılmaz). Kod sabiti bu dosyada tanımlanır (`WorkflowModels.cs` değişmez). Boş koltuk (aday var, etkin sahibi yok) bugünkü gibi 503 `WORKFLOW_ASSIGNMENT_CANDIDATES_REQUIRED` kalır (`:153-165`, tekrar `:311`) |
| Platform testleri `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Workflow/**` ve `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Security/TrustedWorkflowConsumerSecurityTests.cs` (ayrıştırıcı güvenlik / gövde testleri) | AC-24…AC-29; kesin dosyalar DL-3 prompt'unda ölçülür |

**Değişmez:** normal başlatma (`StartWorkflowInstanceHandler`), `WorkflowModels.cs`, iptal / arama / kanıt uçları, yetki
listesi (`TrustedWorkflowStartAuthorization`), şablon kataloğu ve diğer bütün Platform dosyaları. GLOBAL-PRODUCT-IDENTITY,
GSKU ve LSKU akışları istekte `position:` adayı gönderdiği için yeni 400'e düşmez (AC-29).

**MDM tarafı:** 400 `WORKFLOW_TEMPLATE_CANDIDATES_MISSING` kurulum eksiğidir, yeniden denenmez → 409
`ITEM_ACTIVATION_APPROVER_NOT_ASSIGNED`; 503 boş koltuk → 503 `ITEM_ACTIVATION_APPROVER_SEAT_EMPTY`; ikisinde de MDM hiçbir
şey yazmaz (§8.6.2). Sınıflama kalem işlemcisindedir; paylaşılan `ProductIdentityWorkflowFaultPolicy.cs` değişmez.

**Kiracı izolasyonu ve yetki:** değişiklik ayrıştırma ve aday kaynağıyla sınırlıdır; kiracı çözümü, servis kimliği
doğrulaması ve yetki listesi denetimi değişmez. Denetim: başlatma reddi Platform'da bugünkü gibi iz bırakmaz (rezervasyon
yok); MDM tarafında `item.submitted` `Outcome = Failed` (AC-14).

**Canlı sırası:** DL-3 canlıda ve doğrulanmış → MDM DL-1 / DL-2 (anahtar kapalı) → kiracı şablonları → anahtar (§26).
**Geri dönüş:** DL-3 geri alınırsa MDM'nin boş dizisi yine 400 alır ve MDM hiçbir şey yazmaz (güvenli taraf); önce MDM
anahtarı kapatılır.

## 9. Layout & Shell Contract

- Tüm `Views/MasterDataManagement/Items/*.cshtml` dosyalarında `Layout = "_LayoutTenantShell"` **açıkça** (kiracı
  kabuğu; MDM'nin diğer ekranlarıyla aynı).
- GSKU ve Bitmiş Ürün sayfaları bugün slim (offcanvas + hızlı görünüm). "Stok davranışı" hızlı görünümde ayrı bir bölüm
  ve kendi düzenleme offcanvas'ı olarak eklenir (CT kararı O-12): kimlik formu büyümez, her form 8 alanın altında kalır,
  slim → compact geçişi gerekmez. LSKU'da kendi düzenlenen tek alan seri takibidir (O-3); yeri S5'te belirlenir
  (öneri: aynı offcanvas'ın yalnız seri alanlı biçimi).
- Yetkisiz kullanıcıya iskelet çizilmez ve yönlendirme yapılmaz (UAS-001, `.antigravity/rules/unauthorized-surface-standard.md`);
  "Stok davranışı" bölümü izni olmayan kullanıcıda hiç çizilmez.

## 10. Backend File Convention

```text
services/Diten.MdmService/src/Diten.MdmService.Application/Features/Items/
├── Commands/   CreateItemCommand · UpdateItemCommand · SubmitItemCommand · WithdrawItemApprovalCommand ·
│               ApplyItemActivationDecisionCommand · DeactivateItemCommand · RequestItemReactivationCommand ·
│               RetireItemCommand · AddItemUomConversionCommand (S6) ·
│               RequestItemCriticalCorrectionCommand · ApplyItemCriticalCorrectionDecisionCommand (sonraki dilim)
├── Queries/    GetItemListQuery · GetItemByIdQuery
├── Handlers/
│   ├── CommandHandlers/  CreateItemHandler · UpdateItemHandler · SubmitItemHandler · WithdrawItemApprovalHandler ·
│   │                     ApplyItemActivationDecisionHandler · DeactivateItemHandler · RequestItemReactivationHandler ·
│   │                     RetireItemHandler · AddItemUomConversionHandler ·
│   │                     RequestItemCriticalCorrectionHandler · ApplyItemCriticalCorrectionDecisionHandler
│   └── QueryHandlers/    GetItemListHandler · GetItemByIdHandler
├── Validators/ CreateItemValidator · UpdateItemValidator · UomConversionChainValidator (S6)
├── Workflow/   ItemWorkflowProcessor (S2; paylaşılan bağlantı noktasıyla)
└── ItemModels.cs

services/Diten.MdmService/src/Diten.MdmService.Application/Features/ProductItemSkuMaster/   (S3, yalnız ekleme)
├── Commands/   SetGskuStockBehaviourCommand · SetLskuStockBehaviourCommand ·
│               SetFinishedGoodStockBehaviourCommand · AssignFinishedGoodGtinCommand
└── Handlers/CommandHandlers/  (aynı adlar, `Handler` sonekiyle) · Validators/ (aynı adlar, `Validator` sonekiyle)

services/Diten.MdmService/src/Diten.MdmService.Application/Features/ProductMasterContract/   (S4)
├── Queries/    GetProductMasterProductQuery · GetProductMasterSkuQuery · ResolveSkuProductQuery · GetSkuUomQuery ·
│               ValidateProductMasterRefsQuery · SearchStockableItemsQuery · BulkReadSkusQuery
└── Handlers/QueryHandlers/  (aynı adlar, `Handler` sonekiyle)

services/Diten.MdmService/src/Diten.MdmService.Infrastructure/   (S1)
└── IInventoryStockAvailabilityClient (+ HTTP uygulaması; servis kimliği, bütçe, kapalı-başarısız)
```

Handler / Validator adlarında `Command` / `Query` soneki yok. `Delete` / `BulkDelete` **yok** (ebeveyn paket kuralı:
iş yaşam döngüsü `retire` ile biter). Kesin klasör adları S1 / S3 / S4 prompt'larında ölçülür.

## 11. Frontend File Contract

```text
Views/MasterDataManagement/Items/                       (Compact)
├── Index.cshtml       (Layout açıkça; liste = ortak liste bileşeni `_ListShell` + `createList`, altın liste)
├── Create.cshtml · Edit.cshtml · Details.cshtml
├── _Form.cshtml       (iki bölüm: Kimlik · Stok davranışı; çevrim listesi satır ekleme ile)
├── _Filter.cshtml · _DataTable.cshtml · _IndexL10n.cshtml
└── ItemsIndex.cs
wwwroot/assets/js/MasterDataManagement/Items/ index.js · index.l10n.js

Views/MasterDataManagement/Gskus/ ve FinishedGoods/     (S5, yalnız ekleme)
├── _StockBehaviourSection.cshtml     (hızlı görünümde okuma bölümü)
└── _StockBehaviourOffcanvas.cshtml   (düzenleme; FG'de GTIN dahil)
```

`_CreateEditOffcanvas.cshtml` ve `_DetailsQuickView.cshtml` Items'ta **yok** (compact). Satır içi CSS yok (FG-003 —
sınıflar `backbone-custom.css`'te). Liste, ilk MDM ürün ekranı olarak ortak liste bileşenini kullanır (BL-440 — altın
liste geçişi dokunma protokolü). Ortak bir "Stok davranışı" parçası çıkarılırsa yeri S5'te `views-organization`
kuralıyla belirlenir.

## 12. Validation Rules

| Alan | Zorunlu | Biçim / kural | DB | Ön kontrol |
|---|---|---|---|---|
| Name | Evet | Trim, 1–200, kontrol karakteri yok | Tekil dizin (kiracı, malzeme türü, normalize ad, emekli değil) | `NameExistsAsync` |
| Description | Hayır | Trim, ≤ 2000 | — | — |
| MaterialType | Evet | Altı değerden biri (MOD-0048 `material-type` etkin değeri); Active'de değişmez | — | referans çözümleyici |
| BaseUomCode | Evet | MOD-0048 `item-uom` etkin değeri + seçim kanıtı; Active'de değişmez | — | referans çözümleyici |
| UomConversions | Hayır (liste) | §4.4 kuralları 1–6; birimler `item-uom` etkin değerleri | — | çevrim doğrulayıcısı (S6) |
| StorageConditionCodes | Hayır (liste) | Her kod `storage-condition` etkin değeri + seçim kanıtı; tekrar yok; en çok bir sıcaklık koşulu (O-2) | — | referans çözümleyici |
| LotControlled / Stockable | Evet | bool; Active'de değişmez | — | — |
| ShelfLifeDays | Hayır | 1–3650 | — | — |
| RetestDays | Hayır | 1–3650 | — | — |
| MinRemainingShelfLifeDays | Hayır | 0–3650; `ShelfLifeDays` varsa ≤ ona | — | — |
| ExpectedVersion | Evet (yazımlarda) | Mevcut sürüm | CAS | — |
| Retire | — | Yalnız `Deactivated`; stok denetimi sıfır (§8.3) | — | `IInventoryStockAvailabilityClient` |
| GSKU / LSKU / FG stok alanları (S3) | §4.2 | Aynı birim, saklama ve çevrim kuralları; FG `ShelfLifeDays` ≤ GSKU (CT kararı O-15) | — | — |
| FG `Gtin` (S3) | FG'de `Stockable = true` için evet | 14 hane, GS1 kontrol hanesi doğru | Tekil dizin (kiracı, GTIN, emekli olmayan FG) | `GtinExistsAsync` |

İlişkili kurallar: `Stockable = true` olabilmesi için kaydın seviyesindeki "gerekli" alanlar dolu olmalıdır (O-8).
ACTIVE_INGREDIENT, EXCIPIENT, RAW_MATERIAL ve INTERMEDIATE türünde `Stockable = true` iken `ShelfLifeDays` ya da
`RetestDays`'ten en az biri zorunludur; ambalajda isteğe bağlı (CT kararı O-9). Ambalaj dışı kalemde (`PACKAGING_PRIMARY` /
`PACKAGING_SECONDARY` dışı) boş `StorageConditionCodes` listesiyle `Stockable = true` olamaz (CT kararı O-25).

## 13. Failure Path to Verify (S1 / S3 / S4 HTTP testleri, gerçek Mongo)

| Durum | Beklenen |
|---|---|
| Kimliksiz | 401 (belirteç yok, tenant başlığı var). Tenant başlığı da yoksa servis geneli `TenantResolutionMiddleware` yetkilendirmeden önce 400 "Missing Tenant" döner (bütün MDM uçları; S1 ölçümü) |
| İzinsiz | 403 (ekranda yetkisiz yüz, UAS-001) |
| Başka kiracının kalemi / SKU'su | 404 (ifşa yok); toplu okumada `notFound` |
| Geçerli oluşturma | 201 + `IT-` kodu |
| Aynı ad + malzeme türü | 409 `ITEM_NAME_CONFLICT` |
| Geçersiz birim / saklama koşulu / malzeme türü | 422 |
| İki sıcaklık koşulu birden (O-2) | 422 `ITEM_STORAGE_CONDITION_CONFLICT` |
| Zincir 4 adımı aşıyor / döngü / sıfır ya da eksi pay-payda / üs gösterimi | 422 `UOM_CONVERSION_INVALID` (neden ayrıntıda) |
| Eşzamanlı yazım (eski sürüm) | 409 `ITEM_CONCURRENCY_CONFLICT` |
| Aynı Idempotency-Key ile tekrar | ilk cevap, ikinci yazım yok |
| Active'de ad / açıklama dışı **dolu** alanı onaysız değiştirme | 409 `ITEM_CRITICAL_FIELD_LOCKED` (boş alanın ilk doldurulması: 200 + denetim — O-8) |
| Active kalemi doğrudan emekliye ayırma | 409 (önce kullanım dışı) |
| Deactivated kalemde stok sıfır değil | 409 `ITEM_RETIRE_STOCK_NOT_ZERO`; kalem Deactivated kalır; ret denetimde |
| Stok servisine ulaşılamıyor / bütçe doldu / kısmi kapsam | 503 `ITEM_RETIRE_STOCK_CHECK_UNAVAILABLE`; kalem Deactivated kalır; ret denetimde |
| Kendi kaydını onaylama | uygulanmaz, taslağa döner |
| (2026-12-01) Gönderim, kiracıda ITEM-ACTIVATION tanımı yok (Platform 404) ya da yayımlı sürüm yok (409) | 409 `ITEM_ACTIVATION_TEMPLATE_NOT_READY`; işlem kaydı yok, çit yok, sürüm aynı, kalem düzenlenebilir; denetimde `Outcome = Failed` (§8.6.2) |
| (2026-12-01) Gönderim, şablonda onaycı ataması yok (400) ya da koltuk boş (503) | 409 `ITEM_ACTIVATION_APPROVER_NOT_ASSIGNED` / 503 `ITEM_ACTIVATION_APPROVER_SEAT_EMPTY`; aynı "hiçbir şey yazılmaz" |
| (2026-12-01) Gönderim, koltukta yalnız yapan (400 `WORKFLOW_NO_ELIGIBLE_APPROVER`) | 409 `ITEM_ACTIVATION_NO_ELIGIBLE_APPROVER`; aynı |
| (2026-12-01) Başlatma başarılı, kalem araya giren düzenlemeyle değişti | aynı istekte iptal; 409 `ITEM_ACTIVATION_SUBMIT_TARGET_CHANGED`; işlem kaydı yok |
| (2026-12-01) Başlatma başarılı, iptal reddedildi / cevapsız | çitsiz işlem kaydı `ManualReconciliationRequired` (`ITEM_ACTIVATION_START_UNBOUND`); 409 `ITEM_ACTIVATION_WORKFLOW_MANUAL_RECONCILIATION_NEEDED`; iki gösterge +1 |
| (2026-12-01) Aynı kişi aynı kalemi aynı anda iki kez gönderir (iki sıralama: kazanan önce yazar / kazanan yerel bekleme durumunu da yazar) | tek Platform örneği, tek işlem kaydı, kaybeden okur ve iptal etmez; ikisi de başarı ya da tekrar cevabı |
| (2026-12-01) Başka kişi aynı sürümü aynı anda gönderir | ikinciye 409 `ITEM_ACTIVATION_START_KEY_CONFLICT`; yazım ve iptal yok |
| (2026-12-01) Başlatma cevapsız (zaman aşımı) | işlem kaydı `StartOutcomeUnknown` (çitli); 503; pencere geçince arama `NotFound` → vazgeçme, çit kalkar, sürüm +1 |
| (2026-12-01) Anahtar kapalı | yeni gönderim 503 `ITEM_ACTIVATION_APPROVAL_UNAVAILABLE`, Platform çağrısı yok; bekleyen onayın geri çekilmesi ve kayıtlı işlemin yapan tekrarı çalışır (§8.6.6) |
| (2026-12-01) Yapılandırmada `ApproverPositionId`, `DueAfterSeconds` ya da `TemplateId` dolu | servis açılmaz: `ITEM_ACTIVATION_WORKFLOW_CONFIGURATION_INVALID` |
| (2026-12-01) Platform 409 `WORKFLOW_START_IDEMPOTENCY_CONFLICT` (başka kişi ya da yeniden yayımlanan şablon) | 409 `ITEM_ACTIVATION_START_KEY_CONFLICT`; yazım ve iptal yok |
| (2026-12-01) Başlatma başarılı, yerel yazım altyapı hatası / commit bilinmiyor | kayıt yeniden okunur; yoksa iptal yok, 503 `ITEM_ACTIVATION_WORKFLOW_RETRY_SCHEDULED`, sahipsiz örnek uyarı günlüğü |
| (2026-12-01) Gönderimden sonra istemci bağlantıyı keser | Platform çağrısı ve yazım iptal belirtecinden ayrık sürer; kayıt yazılır ya da adlı sonuç |
| (2026-12-01) DL-3 canlıda yokken gönderim (boş aday dizisi 400) | hiçbir şey yazılmaz; 503 `ITEM_ACTIVATION_WORKFLOW_PROVIDER_UNAVAILABLE` (canlı sırası bunu önler: DL-3 önce, anahtar en son) |
| (2026-12-01) Şablonda onaycı ataması yok (DL-3: 400 `WORKFLOW_TEMPLATE_CANDIDATES_MISSING`) | 409 `ITEM_ACTIVATION_APPROVER_NOT_ASSIGNED`; yazım yok; Platform'a tek çağrı |
| (2026-12-01) Şablonda pozisyon var, etkin sahibi yok (503 boş koltuk) | 503 `ITEM_ACTIVATION_APPROVER_SEAT_EMPTY`; yazım yok |
| Denetim günlüğü yazılamıyor | iş tamamlanır, uyarı günlüğü + gösterge (Karar 3a) |
| Retired kalemi geri alma | 409 |
| FG GTIN kontrol hanesi yanlış / başka FG'de var | 422 `FG_GTIN_INVALID` / 409 `FG_GTIN_CONFLICT` |
| Zorunlu stok alanı eksikken `Stockable = true` | 422 `STOCK_BEHAVIOUR_INCOMPLETE` (O-8) |
| Onaylı GSKU / FG'de dolu stok alanını onaysız değiştirme | 409 `STOCK_BEHAVIOUR_FIELD_LOCKED` (O-8; boş alanın ilk doldurulması 200 + denetim) |
| FG raf ömrü üst GSKU'nunkinden uzun | 422 `FG_SHELF_LIFE_EXCEEDS_GSKU` (O-15) |
| Raf ömrü ve yeniden test ikisi de boşken etkin madde / yardımcı madde / hammadde / ara ürün kaleminde `Stockable = true` | 422 `STOCK_BEHAVIOUR_INCOMPLETE` (O-9) |
| Ambalaj dışı kalemde boş saklama koşulu listesiyle `Stockable = true` | 422 `STOCK_BEHAVIOUR_INCOMPLETE` (O-25) |
| Toplu okuma 0 ya da 200'den fazla kimlik | 400 `BATCH_LIMIT_EXCEEDED` |
| Toplu okumada geçersiz UUID | 400 `INVALID_UUID` |
| Aramada `pageSize` > 100, `q` > 200 karakter ya da bilinmeyen enum değeri | 400 `INVALID_PARAMETER` |
| `/validate`'te geçersiz satır biçimi ya da 200'den uzun `refs` | 400 `INVALID_REF` / `BATCH_LIMIT_EXCEEDED` |
| `getSkuUom` bilinmeyen kimlik | 404 `UNKNOWN_SKU` |
| ~35 KB belirteçle sözleşme çağrısı | 200 (431 değil) |

## 14. Authorization Convention

Kiracı servisi biçimi `mdm.<kaynak>.<eylem>` (PKS-001 — izin anahtarı standardı); genel `manage` **yok**; `delete` **yok**.

| Anahtar | İnsana verilir | Açıklama |
|---|---|---|
| `mdm.items.read` | evet | Liste ve detay |
| `mdm.items.create` | evet | Taslak oluştur |
| `mdm.items.update` | evet | Taslak düzenle; etkin kalemde serbest alanlar; çevrim ekleme (S6); kritik düzeltme isteği |
| `mdm.items.submit` | evet | Etkinleştirme ve yeniden etkinleştirme (REACTIVATE) onayına gönder |
| `mdm.items.withdraw` | evet | Onay isteğini geri çek |
| `mdm.items.deactivate` | evet | Kullanım dışı bırak (DEACTIVATE) |
| `mdm.items.retire` | evet | Emekliye ayır (stok denetimiyle) |
| `mdm.gskus.edit-stock-behaviour` · `mdm.lskus.edit-stock-behaviour` · `mdm.finished-goods.edit-stock-behaviour` | evet | S3 stok davranışı ve FG GTIN düzenleme (CT kararı O-12) |
| `mdm.product-master.read` | evet | Sözleşme okumaları, kullanıcı oturumu: beş v1 yolu + `/items` + arama + toplu okuma (CT kararı O-13; G0'daki `mdm.stockable-items.read` kullanılmaz) |

**İnsana verilemeyenler (rol ataması yapılmaz):**

| Yetki | Kim | Neden |
|---|---|---|
| Etkinleştirme kararını uygulama | MDM işçisi (servis kimliği) | Karar motordan gelir; onay Görev Merkezi'nde kiracının ITEM-ACTIVATION şablonunun ilk adımında atanmış kişi / pozisyon (ör. kalite pozisyonu) tarafından verilir (2026-12-01, §8.6) |
| Şablona onaycı atamak | Kiracı yöneticisi, Platform'da (`platform.workflow.definitions.manage`) | MDM'de izin değil; MOD-0023'ün tanım düzenleyicisi. Gönderim izni (`mdm.items.submit`) ve uç `[HasPermission]`'ı değişmez; yeni uç ve yeni izin yoktur |
| Servisler arası `/api/internal/v1/product-master/validate` ve sözleşme okumaları | Stok / Satın Alma servis kimlikleri (güvenilir tüketici) | Sunucudan sunucuya; anahtar adı S4'te servis güven zinciriyle kesinleşir |
| Stok uygunluk sorgusu (MDM → stok) | MDM servis kimliği | Emekliye ayırma denetimi (§8.3); stok tarafının kabul etmesi gerekir (O-11) |
| Kod ayırma tüketimi / süresi dolma | sistem | Ebeveyn paket kuralı |

Yapan / onaylayan ayrımı izinle değil, alan geçişinde insan kimliği karşılaştırılarak uygulanır.

## 15. Gateway / API Routing Decision

Gerekli. Ekran uçları `/api/mdm/items/*` ve sözleşme uçları `/api/product-master/*` ağ geçidinden kullanıcı oturumuyla;
servisler arası `/api/internal/v1/product-master/validate` ağ geçidi dışından servis kimliğiyle. Rota eklemesi korumalı
dosyadır → integration-agent görevi (S4 / S5 ile). Başlık sınırı (64 KB) ağ geçidinde zaten var (ölçüldü 2026-10-07).

## 16. Okuma sözleşmesi — `product-master-bundle` v1.1 (yalnız ekleme)

Dosya: [`docs/analysis/contracts/product-master-bundle.openapi.yaml`](../../../../docs/analysis/contracts/product-master-bundle.openapi.yaml).
Sürüm `1.1.0-draft.4` (S0-FIX1, 2026-10-07). v1.0'ın değişmemiş kopyası
[`product-master-bundle.v1.0.openapi.yaml`](../../../../docs/analysis/contracts/product-master-bundle.v1.0.openapi.yaml)
dosyasındadır (git blob 4f9c63309^ ile aynı); v1.0 Prism taklidi onu kullanır. Ana dosyada v1.0 satırları yalnız
bilinçli istisnalarla değişti, hepsi changelog'un draft.4 satırında sayılı: `example` → adlı `examples` (ilk örnek v1.0
örneği, değerleri aynı — ölçüldü), ProductRef stok alanlarına `deprecated` + açıklama (O-1), getSkuUom 404, `/validate`
400, `refs` en çok 200, `UomInfo` / `ValidateRequest` / `ValidateResponse`'a eklenen açıklama, iki enum'a değer
eklenmesi. Dondurulmuş `UomConversion` şemasına dokunulmadı; pay / payda > 0 kuralı v1.1 açıklamasıdır (CT kararı). v1.1 eklemeleri CT dondurana kadar DRAFT.

### 16.1 Ekler

| Yer | v1.1 |
|---|---|
| `SkuLevel` | `+ Item` (`Gsku`, `Lsku`, `FinishedGood` aynen) |
| `ItemKind` (yeni) | `GlobalProduct` \| `Item` — `ProductRef`, `SkuRef`, `SkuProductLink`, `StockableItemRef`, `validateRefs` sonucunda |
| `MaterialType` (yeni) | Altı değer; yalnız `itemKind: Item` kayıtlarında dolu |
| `LifecycleStatus` | `+ Deactivated`, `Retired` (v1.0 değerleri aynen); hareket kuralı enum açıklamasında |
| `GET /products/{itemId}` | Kalemi de cevaplar (`itemKind`, `materialType`, `storageConditions`, `stockable`). Global Ürün türünde v1.0 ve v1.1 stok alanları dönmez, `getSku`'dan okunur (CT kararı O-1 — **davranış daralması**; v1.0 stok alanları `deprecated` işaretli, "alan yok = bilinmiyor, false / 0 varsayılmaz"; stok ekibinin yazılı onayı bekleniyor) |
| `GET /skus/{skuId}?level=Item` | Stok davranışı için **yetkili okuma** (O-27). `skuId == itemId`; ürün SKU'larında S3 alanları (`baseUomId`, `shelfLifeDays` + `shelfLifeDaysSource`, `retestDays`, `storageConditions`, `lotControlled`, SKU düzeyi `serialControlled`, `stockable`, `name`, `lifecycleStatus`); Bitmiş Ürün `gtin` = satış kutusu GTIN'i |
| `GET /skus/{skuId}/product?level=Item` | Kendisini döndürür (D-SKU-LINK); Bitmiş Ürün → GSKU (D-2) → Global Ürün; cevaba şema (`SkuProductLink`) |
| `GET /skus/{skuId}/uom` | Kalem için `skuId == itemId`; çevrim girildiği yönde, tüketici iki yönde kesin kesirle yürür; pay / payda > 0 (v1.1 açıklaması; dondurulmuş `UomConversion` şeması değişmedi); yalnız kaydın kullandığı çiftler; zincir ≤ 4 adım (adım = kenar); aynı boyut çevrimleri açıkça; Lsku'da üst GSKU'nun çevrimleri (O-3); FG'de GSKU zinciri dahil; 404 `UNKNOWN_SKU` |
| `POST /validate` | Geçerli satır biçimleri: yalnız `itemId` · `skuId` + `skuLevel` · üçü birden (bağ da denetlenir); seviye ya da bağ uyuşmazlığı `exists: false`; başka biçim 400; `refs` en çok 200; `skuLevel: Item` kabul eder; `itemId` her iki türü çözer; sonuçta `itemKind`, `lifecycleStatus`; `exists` = varlık, kullanılabilirlik `lifecycleStatus`'tan |
| `GET /items/{itemId}` | Kısayol; şema `ProductRef`; Global Ürün kimliği 404 |
| `GET /stockable-items` | Sayfalı arama: `q` (kod ön eki YA DA ad içinde; ordinal, büyük / küçük harf duyarsız, aksan katlaması yok; boş serbest), `skuLevel`, `materialType` (verilirse yalnız Item satırları), `status` (verilmezse Retired dışındaki bütün durumlar), `page`, `pageSize` (≤ 100; aşarsa 400); yalnız `stockable: true`; sıra `canonicalCode`; son sayfanın ötesi 200 + boş liste |
| `POST /skus/bulk-read` (yeni) | ≤ 200 kimlik → kimlik + seviye + kod + ad + `lifecycleStatus`, istek sırasında; Draft / Deactivated / Retired da bulunur; Global Ürün kimliği ve bulunamayanlar `notFound`; `name` yalnız gösterim (ayrıştırılmaz, anahtar değil); 400 (`BATCH_LIMIT_EXCEEDED`, `INVALID_UUID`) |
| `info.x-notes` | Açık enum kuralı (yanıtta bilinmeyen değer hata değil; `LifecycleStatus`'ta "yeni hareket yok"; istekte bilinmeyen değer 400), yetkili okuma `getSku`, O-1 davranış daralması, `itemKind` yoksa GlobalProduct, `canonicalCode` opak, `contractVersion` ile dallanılmaz, birim kodları veridir (sabit kodlanmaz; O-21), ondalıklar tam ayrıştırılır, taslak / eksik kayıt görünümü (O-25), `stockable: false` hareket kuralı (O-26), 64 KB başlık, Prism başlık notu (doğrulanmadı), 3.1 / `nullable` sözdizimi notu, olay yok, sonraki alanlar |
| `info.x-changelog` | 2026-10-06 (G0), 2026-10-07 (S0, CT kararları, S0-FIX1 — draft.4: "davranış daralması (O-1) — stok ekibinin yazılı onayı bekleniyor") |
| Örnekler | Her işlemde adlı `examples`; ilk örnek v1.0 örneği ("v1.0-mock-only", Prism varsayılanı değişmez); v1.1 örnekleri: `item` (`/products/{itemId}` dahil), `global-product`, `gsku`, `lsku`, `fg`, `item-self-link`, `item-uom` (KGM / GRM), `fg-uom` (koli / kutu + GSKU zinciri), arama ve toplu okuma örnekleri; hepsi şemaya karşı doğrulandı |
| Şema biçimi | `materialType` yanıt alanları `MaterialType`'a bağlı (`anyOf` + null); `StorageConditionCode` beş kodla enum; yalnız yeni v1.1 şemalarında `required` (StockableItemRef, StockableItemPage, BulkSkuReadItem, BulkSkuReadResponse); v1.1 alanlarında 3.1 sözdizimi, v1.0 `nullable` olduğu gibi |

**Anlam notu:** v1.0'da `itemId` "stok satırının bağlandığı kimlik" = Global Ürün kimliğidir. v1.1'de malzeme kalemleri
için aynı alan kalemin kendi kimliğidir; `itemKind` (ve `skuLevel`) hangisi olduğunu söyler. Kimlikler UUID'dir, çakışmaz.
**Kapsam notu:** v1.0 "Tenant + LegalEntity scoped" der; kalemler kiracı geneli olduğu için (Karar 6) kalem satırlarına
tüzel kişi süzmesi uygulanmaz — ürün satırlarının kapsamı aynen kalır.

### 16.2 G0 terimlerinin eşlemesi

| G0 (2026-10-06) | S0 (2026-10-07) | Tür |
|---|---|---|
| şema `ItemType` | şema `MaterialType` | yeniden adlandırma + değer eşlemesi |
| alan / sorgu parametresi `itemType` | `materialType` | yeniden adlandırma |
| `RAW_MATERIAL` (etkin + yardımcı madde dahil) | `ACTIVE_INGREDIENT` · `EXCIPIENT` · `RAW_MATERIAL` (artık yalnız diğer hammadde) | bölme |
| `PACKAGING_MATERIAL` | `PACKAGING_PRIMARY` · `PACKAGING_SECONDARY` | bölme |
| `SEMI_FINISHED` | `INTERMEDIATE` | yeniden adlandırma |
| `CONSUMABLE` | — (uzlaşma listesinde yok) | çıkarıldı (O-10) |
| `LifecycleStatus.Inactive` | `Deactivated` | yeniden adlandırma |
| `LifecycleStatus.PendingActivation` | sözleşmede yok; iç durum, `Draft` / `Deactivated` olarak yayımlanır | eşleme (§16.3) |
| `MaterialItemRef` | `ProductRef` v1.1 alanları (`/items/{itemId}` `ProductRef` döner) | birleştirme |
| `MaterialItemRef.storageCondition` (tek) | `ProductRef.storageCondition` (v1.0, tek) + `storageConditions` (v1.1, çoklu) | eşleme (O-2) |
| `StockableItemRef.itemType` | `materialType` | yeniden adlandırma |
| iç `LotTracked` / `SerialTracked` | `LotControlled` / (kalemde yok) `SerialControlled` | yeniden adlandırma |
| iç `Inactive` | `Deactivated` | yeniden adlandırma |
| `storage-condition` önerisi (AMBIENT_15_25, BELOW_25, BELOW_30, COOL_2_8, FROZEN_BELOW_MINUS_18, CONTROLLED_ROOM_20_25) | AMBIENT_15_25, COOL_2_8, FROZEN_BELOW_MINUS_20, PROTECT_FROM_LIGHT, PROTECT_FROM_MOISTURE | uzlaşma listesi |
| `item-uom` kutu `BX`, rulo `RO` | kutu `XBX`, koli `XCS`, rulo `XRO` (S1 ölçümü, O-21) | UN/ECE Rec 20 ambalaj kodları |
| izin `mdm.stockable-items.read` | `mdm.product-master.read` | yerine geçme (CT kararı O-13) |
| dilimler G0–G5 | S0–S7 (§20) | yeniden numaralandırma |

### 16.3 Durum eşlemesi (iç → sözleşme)

| Kayıt | İç durum | Sözleşme |
|---|---|---|
| Kalem | `Draft`, `PendingActivation` (ilk) | `Draft` |
| Kalem | `Active` | `Active` |
| Kalem | `Deactivated`, `PendingActivation` (yeniden) | `Deactivated` |
| Kalem | `Retired` | `Retired` |
| GP / GSKU / LSKU / Bitmiş Ürün (CT kararı **O-4**) | `Draft`, `PendingIdentityApproval` → `Draft`; `IdentityApproved` → `Active`; `Retired` → `Retired` | v1.0 `Archived` hiç yayımlanmaz |

### 16.4 Hata kuralı

Tüketiciler 503 aldığında "sessizce geçer" demez (kapalı-başarısız). Sözleşmede bilinmeyen kimlik v1.0 cevabını alır
(404 `UNKNOWN_ITEM` / `UNKNOWN_SKU`). Satın Alma'nın kendi çağıranına döndüğü 422 `UNKNOWN_ITEM` Satın Alma'nın kuralıdır.

## 17. Acceptance Criteria (dilim başına)

- **S1:** §13 tablosunun kalem satırları `MdmHttpHost` üzerinde gerçek Mongo ile birer HTTP testiyle ölçülür; kod `IT-`
  ile ve tekrarsız, ailenin tek sayacından; ad tekilliği emekli olmayanlar arasında; alansız eski belge testi; yol b
  iletimi her yazma komutu için (§21) testle; emekliye ayırmada stok denetimi: sıfır → Retired, sıfır değil → 409,
  ulaşılamıyor / bütçe / kısmi kapsam → 503, üçünde de denetim kaydı; MOD-0048 üç liste tohumlu ve `uom` /
  `pack-applicability` / `market` değişmemiş (mevcut testleri yeşil); `IgnoreExtraElements` + açılış denetimi.
- **S2:** motorun üç cevabı, bekleme penceresi, yazım sınıfları, iki gösterge, depo değişmezi, yapan ≠ onaylayan,
  takılı onayın taslağı tutması, yeniden etkinleştirme reddinde `Deactivated`'a dönüş — her biri adlı test ve
  sabotajla kırmızı. **2026-12-01 revizyonu:** "takılı onay taslağı tutar" yalnız motorun bir şey tutuyor olabildiği
  durumlar içindir (§8.4 C); kesin başlatma reddinde kalem kilitlenmez, kayıtlı işlemde kilit §8.6.3 ile bırakılır. Yeni
  ölçütler aşağıdaki AC-1…AC-30'dur (DL-1 / DL-2 / DL-3, §28).

**ITEM-ACTIVATION revizyonu (2026-12-01) — kabul ölçütleri.** Testler MDM HTTP barındırıcısında gerçek geçici mongod
ile; Platform HTTP taklidiyle (istek gövdesini ve başlıkları kaydeden, cevabı test başına seçilen). Her sabotaj üretim
koduna tam bir kez uygulanır, kırmızı = adlı test; sonra geri alınır.

- [ ] AC-1 (zorunlu) — DL-1: Platform başlatmaya 404 dönerken gönderim 409 `ITEM_ACTIVATION_TEMPLATE_NOT_READY` döner; `mdm_item_workflow_operations`'ta o kalem için belge yok, kalemde `ActivationSubmitOperationId` null, `Version` aynı, ardından düzenleme 200. Sabotaj: işlem kaydını başlatmadan önce yazan eski sıra geri konur → belge sayısı 1, test kırmızı.
- [ ] AC-2 (zorunlu) — DL-1: 409 `WORKFLOW_TEMPLATE_NO_ACTIVE_VERSION`, `…_VERSION_NOT_FOUND`, `…_NOT_PUBLISHED` her biri ayrı test satırında AC-1 ile aynı sonucu verir. Sabotaj: üç koddan biri sınıflamadan çıkarılır → o satır kırmızı.
- [ ] AC-3 (zorunlu) — DL-1: 400 `WORKFLOW_TEMPLATE_CANDIDATES_MISSING` ve 400 `WORKFLOW_ASSIGNMENT_CANDIDATES_REQUIRED` → 409 `ITEM_ACTIVATION_APPROVER_NOT_ASSIGNED`, taklide tek çağrı (yeniden deneme yok); 503 `WORKFLOW_ASSIGNMENT_CANDIDATES_REQUIRED` → 503 `ITEM_ACTIVATION_APPROVER_SEAT_EMPTY`; 400 `WORKFLOW_NO_ELIGIBLE_APPROVER` → 409 `ITEM_ACTIVATION_NO_ELIGIBLE_APPROVER`; dördünde de kayıt ve çit yok. Sabotaj: (a) 503 aday-yok genel "bilinmeyen sonuç" yoluna bırakılır → kayıt yazılır, kırmızı; (b) 400 `WORKFLOW_TEMPLATE_CANDIDATES_MISSING` yeniden denemeye bağlanır → çağrı sayısı 2, kırmızı.
- [ ] AC-4 (zorunlu) — DL-1: (a) taklidin kaydettiği ilk başlatma gövdesinde **ve** kayıtlı işlemin tekrar gövdesinde (`Rehydrate`, `ApproverPositionId == Guid.Empty`; tur 2 F-14) `candidatePrincipalIds` boş dizi, `dueAt` null, `templateId` yok, `templateCode` dolu; `ItemActivationWorkflowOptions`'ta `ApproverPositionId`, `DueAfterSeconds`, `TemplateId` yok; bu üç anahtardan biri yapılandırmada doluyken barındırıcı `ITEM_ACTIVATION_WORKFLOW_CONFIGURATION_INVALID` ile açılmaz. (b) **Adlı bağımlılık testi (tur 1 F-1):** gövdenin Platform sözleşmesine uyduğu bir HTTP taklidiyle değil, DL-3'ün Platform ayrıştırıcı testiyle (AC-24 / AC-25) kanıtlanır; o testin girdisi MDM'nin gönderdiği gövdenin birebir kopyasıdır; DL-1 kabul kaydı test adını ve main commit'ini yazar. DL-3 main'de yokken DL-1 kabul edilebilir ama §26 adım 4 atılamaz. Sabotaj: (a) fabrikaya pozisyon adayı ya da `dueAt` geri eklenir → gövde testi kırmızı; `Rehydrate` koşulsuz `position:{id}` kurar → tekrar gövdesinde `position:00000000-…`, kırmızı; açılış reddinden `TemplateId` çıkarılır → yapılandırma testi kırmızı; (b) Platform ayrıştırıcısında `items.Count == 0 → false` geri konur → AC-25 testi kırmızı (DL-3 kanıtı, DL-1 kabul kaydına bağlanır).
- [ ] AC-5 (zorunlu) — DL-1: başarılı başlatmadan sonra işlem kaydı (`WorkflowStarted`, başlatma kanıtıyla) ve kalem çiti tek Mongo işleminde yazılır; kalem `PendingActivation`'a geçer (bugünkü devam). Hata enjeksiyonu: işlem içinde çit yazımı reddedilince işlem kaydı da yoktur. Sabotaj: iki yazım işlem dışına alınır → enjeksiyon testinde yarım yazım görülür, kırmızı.
- [ ] AC-6 (zorunlu) — DL-1: taklit başlatmayı onaylarken kalem araya giren düzenlemeyle değiştirilir → aynı istekte taklit tam bir `cancel-preflight` ve tam bir `cancel` alır (örnek ve görev kimliği, yapanın belirteci); cevap 409 `ITEM_ACTIVATION_SUBMIT_TARGET_CHANGED`; işlem kaydı yok. Sabotaj: iptal çağrısı kaldırılır → iptal sayısı 0, kırmızı.
- [ ] AC-7 (zorunlu) — DL-1: AC-6 düzeninde iptal 409 / zaman aşımı döner → çitsiz işlem kaydı `ManualReconciliationRequired`, son hata `ITEM_ACTIVATION_START_UNBOUND`; `manual_reconciliation` ve `needing_a_person` göstergeleri birer artar; sonradan taklidin "onaylandı" kararı kaleme hiçbir şey yazmaz. Sabotaj: kayıt yazımı atlanır → göstergeler 0, kırmızı.
- [ ] AC-8 (zorunlu) — DL-1 (tur 1 F-2): aynı kişi aynı kalemi aynı sürümle iki kez gönderir; iki sıralama **belirlenimci** ayrı testlerle (paralel yarışa bırakılmadan, taklidin ve depo kancasının adım adım sürülmesiyle): (i) kazanan işlem kaydı + çiti yazdıktan sonra kaybeden yazar → işlem kimliği çakışması; (ii) kazanan ayrıca `ApplyLocalPendingAsync`'i de yazdıktan sonra kaybeden yazar → sürüm / durum koşulu tutmaz; (iii) kazananın Mongo işlemi **açıkken** kaybeden yazar → `WriteConflict` / `TransientTransactionError` → kaybeden sınırlı yeniden dener, sonra okuma kuralına düşer (tur 2 F-13). İkisinde de taklit aynı `Idempotency-Key`'i görür ve aynı örneği döner; kaybeden işlem kaydını ve kalemin çitini / bağını okur, tekrar cevabı verir; tek işlem kaydı; iptal sayısı 0. Başka kişi → 409 `ITEM_ACTIVATION_START_KEY_CONFLICT`, yazım ve iptal yok. Sabotaj: reddedilen yazımdan sonraki okuma kaldırılır (doğrudan iptal) → üç sıralamada da iptal sayısı 1, kırmızı; geçici çakışma altyapı hatası gibi iptale bağlanır → (iii) kırmızı.
- [ ] AC-9 (zorunlu) — DL-1: başlatma iki kez zaman aşımı → işlem kaydı `StartOutcomeUnknown`, çitli, gönderim izi dolu, 503; işçi pencere içinde arama `NotFound` görürse yeniden deneme planlar (takılı sayılmaz); pencere geçince vazgeçer: `AbandonedBeforeWorkflowStart`, çit null, `Version` +1. Sabotaj: (a) pencere denetimi kaldırılır → pencere içinde vazgeçme, kırmızı; (b) eski `AwaitingMakerReplay` dalı geri konur → çit kalır, kırmızı.
- [ ] AC-10 (zorunlu) — DL-1 kurtarma: 2026-12-01 öncesi biçimde tohumlanmış `AwaitingMakerReplay` işlemleri (son hata `PRODUCT_IDENTITY_WORKFLOW_DEFINITION_NOT_READY`, `…_APPROVER_NOT_ASSIGNED`, `…_NO_ELIGIBLE_APPROVER`, `…_SERVICE_UNAVAILABLE_RESUBMIT`) bir işçi turunda bulunur; arama `NotFound` ve pencere geçmiş → kilit kalkar; arama bulursa `WorkflowStarted`; başka son hatalı `AwaitingMakerReplay` dokunulmadan kalır ve işçi hiçbirine başlatma göndermez. Sabotaj: tarama süzgecindeki kod listesi kaldırılır → ya kurtarma olmaz ya da dokunulmaması gereken işlem taranır, kırmızı.
- [ ] AC-11 (zorunlu) — DL-1: kayıtlı işlemde yapanın aynı isteği 404 / 409 ya da DL-3'ün 400 `WORKFLOW_TEMPLATE_CANDIDATES_MISSING`'ini alır: önceki gönderimi yoksa hemen vazgeçer; varsa **doğrudan vazgeçmez**, önce arama yapar, `NotFound` + pencere geçmiş → vazgeçer, bulundu → `WorkflowStarted` (tur 2 F-15); cevap yeni ret kodudur. Ayrı test satırı: önceki gönderimli işlem + 400 `WORKFLOW_TEMPLATE_CANDIDATES_MISSING` + taklidin aramada örnek döndürmesi → işlem `WorkflowStarted`, kilit bırakılmaz. Sabotaj: (a) "önceki gönderim yok" denetimi her zaman doğru döndürülür → aramasız vazgeçme, kırmızı; (b) yeni 400 kesin-ret kısayoluna bağlanır → örnek bulunan satır kırmızı.
- [ ] AC-12 (zorunlu) — DL-1 kiracı izolasyonu: aynı test içinde A kiracısına taklit başarı, B kiracısına 404 döner → B'de kayıt ve çit yok, A'da onay bekliyor; taklit her çağrıda doğru kiracı başlığını görür; B'nin kullanıcısı A'nın kalemini 404 görür. Sabotaj: Platform çağrısının kiracısı yapılandırmadan / sabitten alınır → kırmızı.
- [ ] AC-13 (zorunlu) — DL-1 (tur 1 F-6): anahtar kapalı → yeni gönderim 503 `ITEM_ACTIVATION_APPROVAL_UNAVAILABLE`, taklide çağrı 0, kayıt yok; anahtar kapalıyken §8.6.6'nın 1–4 yollarının her biri için tohumlanmış kayıtlı işlemde yapanın aynı isteği işlenir (Platform'a yalnız işlemin kendi anahtarıyla gider), bekleyen onayın geri çekilmesi başarılı, işçi kurtarma taraması çalışır. Sabotaj: (a) anahtar denetimi Platform çağrısından sonraya alınır → yeni gönderimde çağrı 1, kırmızı; (b) anahtar denetimi `known` dalına geri konur → yapan tekrarı 503, kırmızı; (c) geri çekmedeki anahtar denetimi geri konur → 503, kırmızı.
- [ ] AC-14 (zorunlu) — DL-1 denetim (tur 1 F-11, §21 S1 ölçümüyle uyumlu): AC-1, AC-3, AC-6, AC-7 gönderimlerinin her biri yol b'de `item.submitted` kaydı bırakır, `Outcome = Failed`; ret nedeni kayıtta değil, cevapta (`errors`) ve uyarı günlüğündedir (yol b kaydı neden alanı taşımaz — §21); serbest metin yok; vazgeçme işçide uyarı günlüğü + işlem kaydında son hata. Sabotaj: ret dalında denetim kaydı atlanır → kırmızı.
- [ ] AC-15 (zorunlu) — DL-1: `[HasPermission]` değişmez — `mdm.items.submit` olmayan kullanıcıya gönderim 403, Platform çağrısı 0; yeni uç yok. Sabotaj: gönderim ucundaki öznitelik kaldırılır → mimari ve HTTP testleri kırmızı.
- [ ] AC-16 (zorunlu) — DL-1: paylaşılan `ProductIdentityWorkflowFaultPolicy.cs`, `IdentityApprovalBinding.cs`, `PlatformProductIdentityWorkflowClient.cs` dalın tabanına göre farksız; GP / GSKU / LSKU onay testleri değişmeden yeşil. Sabotaj: `ProductIdentityWorkflowFaultPolicy.cs`'te 404'ü vazgeçmeye çeviren tek satır → fark denetimi ve GSKU testi kırmızı.
- [ ] AC-17 (zorunlu) — DL-2: `ITEM_ACTIVATION_TEMPLATE_NOT_READY`, `ITEM_ACTIVATION_APPROVER_NOT_ASSIGNED`, `ITEM_ACTIVATION_NO_ELIGIBLE_APPROVER`, `ITEM_ACTIVATION_APPROVER_SEAT_EMPTY`, `ITEM_ACTIVATION_START_KEY_CONFLICT` ve eski kayıtların `PRODUCT_IDENTITY_WORKFLOW_DEFINITION_NOT_READY` / `…_APPROVER_NOT_ASSIGNED` / `…_NO_ELIGIBLE_APPROVER` kodları `ItemRefusals.cs`'te cümleye bağlı; yedi dil (en, tr, fr, es, zh, ar, ru) resx anahtarları eşit; `ItemRefusalBridgeTests` sunucu kodu taramasıyla köprüsüz kod bırakmaz. Sabotaj: `ItemRefusals.ar.resx`'ten bir anahtar silinir → kırmızı.
- [ ] AC-18 (zorunlu) — DL-2 canlı doğrulama (dev, sahip verisiyle): ITEM-ACTIVATION şablonu ilk adımında `position:<QA>` atamalı kiracıda gönderim, o pozisyondaki kişinin Görev Merkezi'nde görev açar; şablonu olmayan kiracıda ekran adlı cümleyi gösterir ve kalem düzenlenebilir kalır. Sabotaj (negatif kanıt): aynı kiracıda atama kaldırılıp yeniden yayımlanınca gönderim "onaycı atanmamış" cümlesiyle reddedilir ve kalem kilitlenmez.
- [ ] AC-19 (zorunlu) — DL-1 (tur 1 F-3): taklit başlatmayı onaylar, depo kancası tek Mongo işleminde (i) bağlantı hatası, (ii) commit sonrası zaman aşımı (yazım gerçekleşmiş) üretir. (i) → kayıt yeniden okunur, yok → iptal sayısı 0, 503 `ITEM_ACTIVATION_WORKFLOW_RETRY_SCHEDULED`, uyarı günlüğünde örnek kimliği; ardından yapanın aynı isteği aynı anahtarla aynı örneği alır ve kaydı yazar. (ii) → yeniden okuma kaydı bulur, cevap başarı, iptal yok. Sabotaj: altyapı hatası dalı iptale bağlanır → iptal sayısı 1, kırmızı.
- [ ] AC-20 (zorunlu) — DL-1 (tur 1 F-4): istemci, başlatma gönderildikten sonra isteği iptal eder (iptal belirteci tetiklenir) → Platform çağrısı ve yazım sürer; işlem kaydı yazılır (başarıda `WorkflowStarted` + çit; zaman aşımında `StartOutcomeUnknown`). Sabotaj: Platform çağrısına istek iptal belirteci geri verilir → kayıt yok, kırmızı.
- [ ] AC-21 (zorunlu) — DL-1 (tur 1 F-5): çitsiz `StartOutcomeUnknown` kaydı — (1) arama `NotFound` + pencere geçti → işlem `Superseded`, kalem yazılmadı (sürüm ve alanlar aynı), işlem bir sonraki taramada bulunmaz; (2) arama örneği buldu → karar uygulanmaz, işlem `ManualReconciliationRequired` + `ITEM_ACTIVATION_START_UNBOUND`, iki gösterge +1. Sabotaj: (1)'de vazgeçme `AbandonBeforeStartAsync`'e bağlanır → sürüm çatışmasıyla işlem bitmez, kırmızı; (2)'de `WorkflowStarted`'a geçilir → kırmızı.
- [ ] AC-22 (zorunlu) — DL-1 (tur 1 F-8): Platform 409 `WORKFLOW_START_IDEMPOTENCY_CONFLICT` → 409 `ITEM_ACTIVATION_START_KEY_CONFLICT`, yazım ve iptal yok; kapanmış anahtarın 400 / 503 aday-yok cevabı → `ITEM_ACTIVATION_APPROVER_NOT_ASSIGNED`, diğer 400 → `ITEM_ACTIVATION_WORKFLOW_PROVIDER_UNAVAILABLE`; hiçbirinde kayıt yok. Sabotaj: idempotency çakışması "bilinmeyen sonuç"a bırakılır → kayıt yazılır, kırmızı.
- [ ] AC-23 (zorunlu) — DL-1 (tur 1 F-10): yeni doğrulayıcı başlatma sonrası kaydı `ApproverPositionId == Guid.Empty`, `WorkflowTemplateId == null`, `LastStartSentAtUtcTicksV1 > 0` ile kabul eder, dolu pozisyonlu yeni kaydı reddeder; eski `IsValidForReservation` (`:595`, `:605`) eski yol için değişmez; 2026-12-01 öncesi biçimde tohumlanmış kayıt aynı parmak iziyle talep edilir ve `Rehydrate` saklı pozisyonu gönderir. Sabotaj: (a) yeni ekleme `IsValidForReservation`'dan geçirilir → başarılı başlatma kaydedilemez, kırmızı; (b) parmak izi formülüne pozisyon eklenir → eski kayıt talep edilemez, kırmızı.
- [ ] AC-24 (zorunlu) — DL-3 Platform: güvenilir başlatma gövdesinde `candidatePrincipalIds` alanı **yok** → ayrıştırıcı boş liste döner, istek 400 değildir (şablon adayı varsa başlatma 201). Sabotaj: eksik alan için `false` geri konur → 400, kırmızı.
- [ ] AC-25 (zorunlu) — DL-3 Platform: `candidatePrincipalIds: []` (MDM'nin gerçek gövdesinin kopyası) → boş liste, 201; dizi olmayan değer, dize olmayan öğe, tekrar eden öğe, 100'den fazla öğe ve 256'dan uzun öğe yine reddedilir. Sabotaj: `items.Count == 0 → false` geri konur → kırmızı; dizi-dışı değer kabul edilecek biçimde gevşetilir → ret testi kırmızı.
- [ ] AC-26 (zorunlu) — DL-3 Platform: ITEM-ACTIVATION tanımının yayımlı ilk adımında `assignment.candidatePrincipalIds: ["position:<P>"]`, istekte aday yok → görev P'nin etkin sahibine açılır, atama kanıtı (snapshot) şablonun adayını taşır; aynı anahtarın tekrarı aynı örneği döner. Sabotaj: aday kaynağı yalnız istekten alınır → aday yok, kırmızı.
- [ ] AC-27 (zorunlu) — DL-3 Platform: şablonun ilk adımında da istekte de aday yok → 400 `WORKFLOW_TEMPLATE_CANDIDATES_MISSING` (sabit koordinatörde; `WorkflowModels.cs` değişmez), örnek / rezervasyon yazılmaz, anahtar boş kalır. Sabotaj: denetim kaldırılır → 503 `WORKFLOW_ASSIGNMENT_CANDIDATES_REQUIRED`, kırmızı.
- [ ] AC-28 (zorunlu) — DL-3 Platform: şablonda pozisyon var, etkin sahibi yok (boş koltuk) → yine 503 `WORKFLOW_ASSIGNMENT_CANDIDATES_REQUIRED`, ilk çağrıda hiçbir şey ayrılmaz; tekrarın davranışı (`:311`) değişmez. Sabotaj: yeni 400 denetimi çözülmüş aday sayısına bağlanır → boş koltuk 400 olur, kırmızı.
- [ ] AC-29 (zorunlu) — DL-3 Platform: GLOBAL-PRODUCT-IDENTITY, GSKU ve LSKU güvenilir başlatmaları (istekte `position:` adayı, şablonda aday yok) değişmeden çalışır — var olan Platform güvenilir başlatma testleri ve MDM GP / GSKU / LSKU onay testleri yeşil; normal başlatma (`StartWorkflowInstanceHandler`) dalın tabanına göre farksız. Sabotaj: yeni 400 denetimi "şablonda aday yok" koşuluna (istek adayına bakmadan) bağlanır → GP / GSKU / LSKU başlatma testleri kırmızı.
- [ ] AC-30 (zorunlu) — DL-1 (tur 2 F-16): yapan belirteci olmadan — (1) `AwaitingMakerReplay` işlemleri son hata `…_SESSION_EXPIRED`, `…_START_PERMISSION_REQUIRED` ve `WORKFLOW_START_NOT_COMPLETED` ile tohumlanır; işçi turu yalnız arama yapar (taklide başlatma 0): bulundu → `WorkflowStarted`, `NotFound` + pencere geçti → vazgeçme, çit kalkar; (2) geri çekme parkı tohumlanır, taklit onaycının kararını verir (ön kontrol "iptal edilemez" döner) → işçi işlemi `AwaitingDecision`'a döndürür ve kararı uygular (red → `Draft` / `Deactivated`, onay → `Active`); taklide iptal 0. Sabotaj: (a) tarama süzgecinden üç kod çıkarılır → işlemler dokunulmadan kalır, kırmızı; (b) park taramasında ön kontrol yerine iptal çağrılır → belirteçsiz iptal denemesi, kırmızı.
- **S3:** §4.2 alanları GSKU / LSKU / Bitmiş Ürün'de; FG raf ömrü mirası (`Own` / `Gsku`); FG GTIN kontrol hanesi ve
  tekilliği; eksik zorunlu alanla `Stockable = true` reddi ve dolu alanı onaysız değiştirme reddi (O-8); FG raf ömrü ≤ GSKU (O-15);
  LSKU alanlarının GSKU'dan mirası (O-3); mevcut GSKU / LSKU / FG testleri
  değişmeden yeşil; mevcut belgeler (alan yok) okununca stok alanları boş ve `stockable` false.
- **S4:** beş v1 yolu kalemi cevaplar (`itemKind`, `skuId == itemId`, D-SKU-LINK kendisi); `skuLevel=Item` ile
  `/validate`; arama sayfalı ve kararlı sıralı; toplu okuma ≤ 200, `notFound`, 400; v1.0 örnekleriyle geriye uyum
  (v1.0 alanları aynı adla ve türle döner); 503'te kapalı-başarısız; ~35 KB belirteçle 200; sözleşme dosyasına karşı
  şema testi (cevaplar v1.1 şemasını doğrular); açık enum kuralı (bilinmeyen değerle tüketici testi stok tarafında);
  `product-master-bundle.v1.0.openapi.yaml` Prism taklidinde v1.0 davranışı değişmeden.
- **S5:** Tüm `Views/MasterDataManagement/Items/*.cshtml` dosyalarında `Layout = "_LayoutTenantShell"` açıkça;
  `verify_datatable_page.py` + `quality-gate-datatable`; yedi dil anahtar eşitliği; yetkisiz yüz (iskelet yok,
  yönlendirme yok); dar ekran; Ctrl+K'da "Kalemler"; GSKU / FG "Stok davranışı" bölümü izinsiz kullanıcıda çizilmez;
  canlı sayfa kontrolü.
- **S6:** §4.4 kuralları 1–9 her biri adlı test; aynı boyut çevrimi çarpandan türetilir; etkin kayıtta çevrim eklenir,
  değiştirilmez, silinmez; zincir 5. adımda reddedilir.
- **S7:** R-07 adımları yazılı; sahip dev verisini girdi; CT ölçtü (her kayıt sözleşmeden okunuyor); stok ekibine
  "hazır" bildirimi gitti.

## 18. Test Expectations

Yeni testler MDM HTTP barındırıcısında gerçek (geçici) mongod ile (BL-527); kural kendi kopyasıyla değil üretim koduyla
ölçülür; her koruma için sabotaj kanıtı (çapa tam bir kez, kırmızı = adlı test); Web tarafında hata kodu → cümle
köprüsü (7 dil) ve kod taraması (`GskuRefusalBridgeTests` kalıbı) — yeni kodlar: `ITEM_RETIRE_STOCK_NOT_ZERO`,
`ITEM_RETIRE_STOCK_CHECK_UNAVAILABLE`, `UOM_CONVERSION_INVALID`, `ITEM_STORAGE_CONDITION_CONFLICT`,
`STOCK_BEHAVIOUR_INCOMPLETE`, `STOCK_BEHAVIOUR_FIELD_LOCKED`, `FG_SHELF_LIFE_EXCEEDS_GSKU`, `FG_GTIN_INVALID`,
`FG_GTIN_CONFLICT`; 2026-12-01: `ITEM_ACTIVATION_TEMPLATE_NOT_READY`, `ITEM_ACTIVATION_APPROVER_NOT_ASSIGNED`,
`ITEM_ACTIVATION_NO_ELIGIBLE_APPROVER`, `ITEM_ACTIVATION_APPROVER_SEAT_EMPTY`, `ITEM_ACTIVATION_START_KEY_CONFLICT` (kullanıcıya; iç son hata `ITEM_ACTIVATION_START_UNBOUND` ekrana var olan
`…_MANUAL_RECONCILIATION_NEEDED` koduyla çıkar). Platform onay ucu (start, start-result, cancel-preflight, cancel) test
çiftiyle değil HTTP taklidiyle ölçülür (AC-1…AC-13, AC-19…AC-23); Platform dilimi (DL-3) Platform'un kendi Mongo test
barındırıcısında ölçülür (AC-24…AC-29). Stok uygunluk istemcisi test çiftiyle değil
HTTP taklidiyle (bütçe, 5xx, kısmi kapsam) ölçülür. Sözleşme testi cevapları `product-master-bundle.openapi.yaml`
şemasına karşı doğrular.

## 19. Ready-for-dev Checklist

- [x] DCP-002 kimlik kapısı (FU04, tüm dallarda ölçüldü)
- [x] Altı karar işlendi (§0.1)
- [x] Stok ekibinin cevabı (Karar 2) — kabul, 2026-10-07 (§0.2)
- [x] Denetim sınıfı ve yol (§21); kayıt kodu (§22)
- [x] Okuma sözleşmesi v1.1 taslağı uzlaşmaya göre (§16)
- [x] MOD-0048 yeni liste tanımları (MOD-0048-FU01 §4)
- [ ] CT: sözleşme v1.1'i dondurur (FROZEN v1.1)
- [x] CT kararları (2026-10-07, §25.1): O-1 … O-6, O-8, O-9, O-12 … O-15 kabul; O-7, O-10, O-11, O-16 … O-24 karara bağlandı
- [x] O-21 (birim kodları) — S1'de ölçüldü (XBX / XCS / XRO geçerli; IU için tek kod yok → stok + kaliteye soru) → kalite birimi kararıyla yerel `IU` yayımlandı (2026-10-09, ITEM-UNIVERSAL-V2)
- [ ] **MOD-0048-FU01 adlı adımı (üç listenin Platform sağlayıcısı)** — S1'in canlıda kullanılabilmesinin ön koşulu. Bugün sağlayıcı yok; kalem oluşturma 503 `ITEM_REFERENCE_LIST_UNAVAILABLE` (kapalı başarısızlık). CT'nin ayrı Platform işi; girdi: S1 raporu §5
- [ ] S5 ön koşulu: Auth `EntitlementOnlyViewerPermissions` + `mdm.items.read` (§23 #7)
- [ ] **FG kimlik işlemcisi dilimi önkoşulu (S3 incelemesi M1):** FG kimlik rezervasyonu FG'ye aynı işlemde dokunmalı (GSKU deseni, `FirstGskuIdentityWorkflowOperationRepository` rezervasyon dokunuşu); yoksa stok düzenlemesi açık FG kimlik işleminin sabitlediği sürümü kaydırabilir
- [ ] **S6 / düzeltme dilimi (S3 incelemesi M7):** GSKU düzeltmesi ya da taslak düzenlemesi `PackQuantity` / `PackUomCode`'u değiştirince türetilen kutu ↔ paket kenarı ve saklanan çevrimler yeniden doğrulanır
- [ ] **BL-574 benimseyicisi:** S3'ün dört stok komutu S1'in `IAuditDetailsProvider` mekanizmasını takeover'a girince benimser (önce / sonra, ilk doldurma)
- [ ] Stok ekibine sorular gönderildi (§25.1 sonu); O-11 cevabı gelene kadar emekliye ayırma reddedilir
- [ ] Registry'de FU03'ün (Ürün Tüzel Kişi Kapsamı) bu dala yansıması — CT yönetişim işi
- [ ] Kalite pozisyonunun dev'de kurulması — S2'den önce
- [ ] `storage-condition` ve `item-uom` değer listelerinin kalite / stok birimiyle teyidi — S1'den önce
- [x] Ebeveyn MOD-0290 paket revizyonu (O-16) — 2026-10-07
- [ ] P0 kabulü (GSKU, LSKU, Bitmiş Ürün) — S3'ten önce
- [x] Paket `ready-for-dev` (ITEM-ACTIVATION revizyonu, 2026-12-01) — yalnız §28 DL-1 / DL-2 / DL-3
- [x] Sahip kararı R-1, R-2a, R-2b, R-3 işlendi (§0.4, §8.6)
- [x] Platform ölçümü: okuma ucu bu revizyon için gerekmez; şablon adayı istek adayını ezer; iptal yeni örneği iptal edebilir (§7.1, §8.6.1, §8.6.4); boş aday dizisi bugün 400 (tur 1 F-1) → DL-3
- [x] Sahip kararı 02 (Platform dilimi FU04 içinde, XMC-001 sözü) işlendi (§8.7)
- [ ] XMC-001 sözünün DL-3 kodundan önce sahibe kendi sohbetinde teyidi (kule)
- [ ] AK-R9 DL-3'ün MOD-0023 kulesince incelenmesi — DL-3 prompt'undan önce
- [ ] Onay satırı (ilk onay) — AK-R4 (onaylayan ve `target` TBD)
- [ ] AK-R1 (bilinmeyen sonuçta kayıt yazımı) kule kabulü — DL-1 prompt'undan önce
- [ ] AK-R2 sahipsiz örneğin kapatılması — MOD-0023 cevabı; DL-1'i durdurmaz, §26 adım 4'ü durdurur
- [ ] AK-R6 kurulum aracının atamalı şablona `drift` demesi — MOD-0023 cevabı; §26 adım 3'ü durdurmaz (araç yalnız raporlar, üzerine yazmaz)

## 20. Implementation Notes — dilimler (plan §4a, yaklaşık 8–10 prompt)

| Sıra | Dilim | İçerik | Risk |
|---|---|---|---|
| S0 | Belge | Sözleşme v1.1 (yalnız ekleme) + MOD-0048 yeni listeler + bu paket + denetlenen olaylar; dondurma (CT) | 🟢 |
| S1 | Kalem sunucu çekirdeği | Taslak / düzenle / kod (`IT`, ürün kimliği ailesi) / denetim; yaşam döngüsü durumları; emekliye ayırmada stok uygunluk denetimi; MOD-0048 üç listenin Platform tohumu | 🟡 ortak kod `switch`i; `MdmHttpHost` bağımlılığı; stok sorgusu (O-11) |
| S2 | Etkinleştirme onayı | MOD-0023, paylaşılan bağlantı noktası, (A)/(B) | 🟡 |
| S3 | Stok davranışı alanları | GSKU / LSKU / Bitmiş Ürün: temel birim, çevrimler, raf ömrü, saklama, lot, seri (SKU düzeyi), stoklanabilir, Bitmiş Ürün GTIN'i | 🟡 kabul sürecindeki kümelere ekleme (P0 kabulünden sonra) |
| S4 | Okuma sözleşmesi | Mevcut 5 yolun kalemi cevaplaması, D-SKU-LINK, arama, toplu okuma, 64 KB başlık testi | 🟡 tüketiciler Prism'den gerçeğe geçer |
| S5 | Ekranlar | **Kalemler** sayfası + GSKU / Bitmiş Ürün "Stok davranışı" bölümü; 7 dil, menü, Ctrl+K, yetkisiz yüz | 🟢 |
| S6 | Birim çevrimi doğrulamaları | Zincir, yönlü çevrim, ondalık hassasiyet (P2 — ölçü birimi eşlemesi — paketinin stoğa dönük kısmı) | 🟢 |
| S7 | Dev verisi + "hazır" | R-07 adımları (sahip girer) + stok ekibine bildirim | 🟢 |

G0'daki dilimlerin karşılığı: G0 → S0, G1 → S1, G2 → S2, G3 → S4, G4 → S5, G5 → S6; S3 ve S7 yeni. S1 ile S3 farklı
kümelere dokunur ve paralel yürüyebilir; S4 S1 ve S3'ten sonra. Her dilim düzeltme turlarıyla birden çok prompt
sürebilir; yeni dilim CT kararıdır.

## 21. Audited Events (AUD-001)

Servisin denetim altyapısı **var**: `mdm-merkezi-iletim` (yol b). Defterde yeni borç açılmaz: mevcut GP / GSKU / LSKU /
FG komutları defterin "bilinen borç" listesindedir; S3'ün yeni komutları o kümelerde de **ilk günden yol b ile** doğar.
Sınıf: ana veri (Karar 3a) — iletim hatası işi durdurmaz; uyarı günlüğü ve gösterge kalır. Reddedilen komut da
kaydedilir (`Outcome = Failed` / `Denied`, AUD-001 §3). **S1 ölçümü:** yol b kaydı ret **nedenini** taşımaz (`AuditForwardRequest`'te alan yok); neden cevapta (`errors`) ve uyarı günlüğündedir, kayıtta yalnız `Outcome = Failed`. Yapısal 400'ler (doğrulayıcı, `ValidationBehavior` en dışta) yol b'ye gitmez — servis geneli davranış. Okuma sorguları (ekran ve sözleşme) denetlenmez: kişisel veri
yok, ana veri okuması (AUD-001 §7 kapsamı dışı).

| Komut | Olay adı | Nesne | Yol | Önceki / sonraki ya da değişen alanlar | İstisna |
|---|---|---|---|---|---|
| CreateItemCommand | item.created | Item | b | Sonraki: kod, ad, malzeme türü, temel birim, çevrimler, saklama koşulları, lot, stoklanabilir, raf ömrü / yeniden test / en az kalan raf ömrü | — |
| UpdateItemCommand | item.updated | Item | b | Önce / sonra: değişen alanlar (çevrim listesi dahil) | — |
| SubmitItemCommand | item.submitted | Item | b | Durum Draft → PendingActivation, onay isteği kimliği | — |
| WithdrawItemApprovalCommand | item.approval-withdrawn | Item | b | Durum → Draft (ya da yeniden etkinleştirmede → Deactivated), iptal kanıtı | — |
| ApplyItemActivationDecisionCommand (işçi) | item.activated / item.reactivated / item.activation-rejected / item.activation-not-applicable | Item | b | Durum (ilk: → Active / Draft; yeniden: → Active / Deactivated), karar kanıtı (aktör, zaman, görev, geçiş sırası) | — |
| DeactivateItemCommand | item.deactivated | Item | b | Durum Active → Deactivated, gerekçe | — |
| RequestItemReactivationCommand | item.reactivation-submitted | Item | b | Durum Deactivated → PendingActivation (`ActivationKind = Reactivation`), gerekçe, onay isteği kimliği | — |
| RetireItemCommand | item.retired · ret: item.retire-refused (`Outcome = Failed`) | Item | b | Durum Deactivated → Retired, gerekçe, stok denetimi sonucu (sıfır / sıfır değil / ulaşılamadı) ve neden kodu | — |
| AddItemUomConversionCommand (S6) | item.uom-conversion-added | Item | b | Sonraki: from, to, pay, payda | — |
| RequestItemCriticalCorrectionCommand (sonraki dilim) | item.critical-correction-requested | Item | b | İstenen: kritik alan önce / sonra, onay isteği kimliği | — |
| ApplyItemCriticalCorrectionDecisionCommand (işçi, sonraki dilim) | item.critical-correction-applied / item.critical-correction-rejected | Item | b | Önce / sonra: kritik alan, karar kanıtı | — |
| SetGskuStockBehaviourCommand (S3) | gsku.stock-behaviour-updated | Gsku | b | Önce / sonra: temel birim, çevrimler, raf ömrü, saklama koşulları, lot, stoklanabilir | — |
| SetLskuStockBehaviourCommand (S3) | lsku.stock-behaviour-updated | Lsku | b | Önce / sonra: seri takibi (diğer alanlar GSKU'dan miras — O-3) | — |
| SetFinishedGoodStockBehaviourCommand (S3) | finished-good.stock-behaviour-updated | FinishedGood | b | Önce / sonra: temel birim, çevrimler, raf ömrü (kaynak dahil), saklama koşulları, lot, seri, stoklanabilir | — |
| AssignFinishedGoodGtinCommand (S3) | finished-good.gtin-assigned | FinishedGood | b | Önce / sonra: GTIN | — |

**2026-12-01 (§8.6):** yeni olay adı yok. Kesin başlatma reddi, aynı istekte iptal ve "iptal de yapılamadı" sonuçları
`SubmitItemCommand` / `RequestItemReactivationCommand` kaydında `Outcome = Failed` olarak iz bırakır; neden kodu kayıtta değil,
cevapta (`errors`) ve uyarı günlüğündedir (yukarıdaki S1 ölçümü; AC-14)
(AUD-001 §3); işçinin vazgeçmesi uyarı günlüğü ve işlem kaydındaki son hatayla izlenir (bugünkü `AbandonAsync` yolu).

Kayda yazılmayan alan yok (kişisel veri, sır ya da belirteç taşımıyor). Platform denetim haritasına yeni işlemler
**yalnız ekleme** ile girer; `ProductAuditOperation` değerleri için 87'den önce CT'ye sorulur (2026-10-06 CT notu).

## 22. Record Codes (RCS-001)

| Kayıt türü | Sınıf | Biçim | Gerekçe |
|---|---|---|---|
| Kalem / Malzeme (`Item`) | **KALSIN ailesi — ürün kimliği ailesi** (RCS-001 §4); davranışı OTOMATİK: sistem üretir, kullanıcı değiştiremez | `IT-{12 hane}`, ör. `IT-000000000003` | RCS-001 §4 yeni ürün kimliği türünü (adıyla "Kalem / Malzeme, MOD-0290-FU04") bu aileye katar, RCS-001 `{ŞİRKET}-{TÜR}-{SAYAÇ}` biçimine değil. Kalem kiracı genelidir (Karar 6) → şirket öneki yoktur |

- **Sayaç:** ailenin tek sayacı — kiracı başına `mdm_canonical_code_counters` (GP / GS / LS / FG ile paylaşılır).
  Bu yüzden `IT` numaraları ardışık değildir; boşluk doğaldır (RCS-001 §5.8). Sayaç hiç sıfırlanmaz.
- **Defter:** ortak kod defteri, ayır → tüket → bağla; yeni `CodeBearingEntityType.Item` ve önek `IT`
  (`CodeReservationRepository.BuildCode` `switch`ine bir satır — S1). Kendi sayacı yazılmaz.
- **Benzersizlik:** `TenantId + ReservedCode`, türler arası tek ad alanı; emekli, iptal, süresi dolmuş ve yumuşak
  silinmiş kayıtların kodu da dolu sayılır ve **asla yeniden kullanılmaz**.
- **Değişmezlik:** kod oluşturulduktan sonra değiştirilemez; API de reddeder (güncelleme isteğinde kod alanı yoktur,
  gelirse 400) — yalnız ekran değil.
- **Biçim:** yalnız ASCII `A–Z`, `0–9`, `-`; kod uzunluğu **sabit 15** (2 harf + `-` + 12 hane). 10^12 tükenmesi kapsam dışı (CT kararı 4, 2026-10-07; S1 ölçüm notu).
- **Önek ölçümü (2026-10-07, bu dal):** MDM önek `switch`inde yalnız `GP`, `GS`, `LS`, `FG` var; depoda `"IT"` yalnız
  ülke kodu (İtalya, Platform sağlama listesi) ve bir iş birimi etiketi olarak geçiyor — kayıt kodu öneki olarak yok.
  Çakışma yok.
- **SOP kodu** (Karar 5c): ayrı, isteğe bağlı alan; sonra (P10), GMG-SCM-SOP-0001 koruma kuralıyla.
- **GSKU / LSKU / Bitmiş Ürün:** S3 kod üretmez; mevcut kodlar değişmez. GTIN bir kayıt kodu değildir (GS1
  tanımlayıcısı; girilir, doğrulanır, tekildir).
- **RCS-001 §6 kontrol listesi:** sınıf + gerekçe ✔ (bu bölüm); önek ölçüldü ✔; ortak kod servisi — ürün ailesi MDM
  defterini kullanır (§4 istisnası); İKİSİ DE değil; testler (S1): eşzamanlı iki oluşturma farklı kod, emekli kod
  yeniden kullanılmaz, kod ASCII, kod değiştirme reddi. **RCS-001 §3 tablosuna satır** — kural dosyası CT'nin (O-18).

## 23. Modül platform bağlantıları (10 satır)

| # | Bağlantı | Bu pakette ne olur | Dilim |
|---|---|---|---|
| 1 | Menü | Ana Veri altında "Kalemler" (`ITEMS`), yalnız `mdm.items.read` olana | S5 |
| 2 | Ctrl+K | `Nav.Page.ITEMS` kararlı kodla otomatik; yedi dilde aranır | S5 |
| 3 | l10n (7 dil) | en, tr, fr, es, zh, ar, ru — sayfa, form, "Stok davranışı" bölümü, liste etiketleri (O-22), hata kodu → cümle köprüsü; bir dil eksikse iş bitmemiştir. 2026-12-01: üç yeni gönderim reddi + eski kayıtların üç ürün kimliği kodu (`ItemRefusals.*.resx`, AC-17) | S1 / S3 (hata kodları) + S5 + DL-2 |
| 4 | Yetkisiz yüz (UAS-001) | İzinsiz kullanıcıya iskelet çizilmez, yönlendirme yapılmaz; GSKU / FG "Stok davranışı" bölümü izinsizde yok; ölçülür | S5 |
| 5 | Altın liste | `_ListShell` + `createList` (ilk MDM ürün ekranı); dokunma protokolü | S5 |
| 6 | Denetim | Yol b, §21; defterde yeni borç yok | S1–S6 |
| 7 | Manifest (kendini kaydetme) | `product-item-sku-master` modülüne `ITEMS` sayfası + eylemleri (ADD_NEW, VIEW_DETAILS, EDIT, SUBMIT, WITHDRAW_APPROVAL, DEACTIVATE, REACTIVATE, RETIRE); GSKU / FG sayfalarına `EDIT_STOCK_BEHAVIOUR` (O-12); modül sürümü 1.0.0 → 1.1.0; yeni modül yok, alan `MASTER-DATA-MANAGEMENT`. **S5 ön koşulu (S1 ölçümü):** Auth `EntitlementOnlyViewerPermissions` listesine `mdm.items.read` eklenir; eklenmezse Viewer şablonu tenant kapsamlı `*.read` ile yetkisiz Viewer'a verir → S5'te DUR | S5 |
| 8 | Plan / yetki | Katalog → Auth izin eşitlemesi; modül hakkı olan kiracının Admin'i izinleri plan eşitlemesiyle alır; kalite pozisyonu için rol önerisi; stok / satın alma servis kimlikleri (S4) | S1 / S4 / S5 |
| 9 | Gösterge | Onay işçisi: `manual_reconciliation` + `needing_a_person` (akış adı `ITEM_ACTIVATION`); denetim iletim hatası sayacı; stok uygunluk sorgusu ret / ulaşılamadı sayacı. **2026-12-01:** tanım / onaycı hazır değil kodlarıyla bekleyen işlemler kurtarma taramasından sonra `manual_reconciliation`'dan düşer; bekleme penceresi içindeki arama `StartOutcomeUnknown`'da planlı yeniden denemedir, `AwaitingMakerReplay`'e gitmez ve `manual_reconciliation` onu **saymaz** (o süzgeç `AwaitingMakerReplay`'i ve sınırına varmış yeniden denemeyi sayar — `ItemWorkflowOperationRepository.cs:880-892`; tur 1 F-11); `ITEM_ACTIVATION_START_UNBOUND` ikisinde de sayılır (§8.6.2, §8.6.3) | S1 / S2 / DL-1 |
| 10 | Runbook | `docs/guides/operations/service-trust-chain-runbook.md`'ye kalem onay akışı (durum ⇔ çıkış tablosu, ayarlar, geri alma); dev'de onay zinciri; R-07 dev verisi adımları. **2026-12-01:** kiracı başına şablon + ilk adım ataması adımı, `ApproverPositionId` kaldırma notu, sahipsiz örnek izi (§8.6.4), §26 canlı sırası ve geri dönüş | S2 / S7 / DL-1 |

KVKK: kişisel veri yok; yalnız işlemi yapanın kullanıcı kimliği. Bildirim: onay görevi motordan ve Görev Merkezi'nden;
kalemin kendi bildirimi yok; olay yayını yok (MVP-1).

## 24. SAP / Oracle karşılaştırması

| Konu | SAP S/4HANA (malzeme ana verisi) | Oracle Fusion (Product Hub / Item Master) | Bu paket |
|---|---|---|---|
| Model | Tek malzeme kaydı; **malzeme türü** (ROH, VERP, HALB, FERT …) görünümleri, numara aralığını ve stok / değerleme davranışını belirler | Tek kalem ana kaydı; **kalem sınıfı** / kullanıcı kalem türü öznitelikleri belirler | Yazmada ayrı `Item` (altı malzeme türü) + ürün zinciri ayrı (Karar 1); okumada tek sözleşme, `itemKind` ile |
| Kapsam | Genel veri (istemci) + tesis / depo görünümleri | Ana organizasyonda tanımlanır, organizasyon atamasıyla açılır | Kiracı geneli (Karar 6); şirkete özgü stok verisi stokta (SAP tesis görünümünün karşılığı) |
| Numara | İç / dış numara aralığı, malzeme türüne bağlı | Kalem numarası, otomatik ya da elle | Sistem kodu `IT-` kalıcı, ürün ailesiyle tek sayaç; SOP kodu ayrı alan, sonra |
| Temel birim + çevrim | Stok oluştuktan sonra temel birim değişmez; alternatif birimler MARM'da pay / payda (`UMREZ` / `UMREN`) | Birincil birim + standart, sınıf içi ve kaleme özel çevrimler | Etkinleşince kilitli; yönlü pay / payda ondalık metin (MARM ile aynı fikir); aynı boyut listeden türetilir |
| Durum | Çapraz-tesis malzeme durumu (`MSTAE`) satın almayı engelleyip çıkışa izin verebilir | Kalem durumu (Active, Inactive, Obsolete …) "stoklanabilir / işlem görebilir / satın alınabilir" özniteliklerini sürer | Draft → Active → Deactivated (yeni giriş yok, çıkış var) → Retired; kuralı stok uygular |
| Silme / emeklilik | Silme işareti ve arşivleme stok varken yapılamaz | Durum "Obsolete" / silme eldeki stok varken engellenir | Stoğu sıfır olmayan kalem emekliye ayrılamaz; stok sorgusu ulaşılamazsa ret |
| Saklama | Ayrı iki alan: saklama koşulu (`RAUBE`) ve sıcaklık koşulu (`TEMPB`) | Kalem öznitelikleri / öznitelik grupları | Çoklu liste; en çok bir sıcaklık koşulu (CT kararı O-2) SAP'nin ayrımıyla uyumlu |
| Lot / raf ömrü | Parti yönetimi bayrağı; toplam raf ömrü (`MHDHB`), en az kalan raf ömrü (`MHDRZ`) | Lot / seri kontrolü, raf ömrü günleri, yeniden test aralığı | `LotControlled`, SKU düzeyi `SerialControlled`, `ShelfLifeDays`, `RetestDays`, `MinRemainingShelfLifeDays` (O-7) |
| GTIN | EAN / UPC birim başına (MEAN) | GTIN çapraz referansı birim başına | Bitmiş Ürün satış kutusu GTIN'i; koli / palet sonra (P9) |
| Onay | Değişiklik belgesi her değişikliği izler; etkinleştirme onayı kuruma göre (MDG değişiklik talebi) | Yeni kalem talebi / değişiklik siparişi onay akışı | Etkinleştirme + kritik alan düzeltmesi onaylı (Karar 4a); her değişiklik denetimde |

Fark ve gerekçe: SAP ve Oracle bitmiş ürünü de aynı kayıtta tutar; burada ürün zinciri zaten yazılmış ve kabul
sürecinde olduğu için ayrı kalır (A1 🔴 regresyon). Okuma tarafında ikisi gibi tek sözleşme verildiğinden tüketici farkı
`itemKind` alanından okur.

## 25. Follow-up Items ve açık maddeler

### 25.1 Açık maddeler ve CT kararları (2026-10-07)

Sahip ürün kararlarını CT'ye devretti; CT kararlarını 2026-10-07'de verdi. "Önerimiz" sütunu S0 taslağının önerisidir;
bağlayıcı olan "CT kararı" sütunudur.

| # | Konu | Önerimiz | CT kararı (2026-10-07) | Sonraki adım / sahip | Regresyon riski |
|---|---|---|---|---|---|
| O-1 | `getProduct` Global Ürün için v1.0 stok alanlarını (`baseUomId`, `shelfLifeDays`, `storageCondition`, `lotControlled`, `serialControlled` …) ne döndürecek? Uzlaşma bu alanları SKU düzeyine koyuyor | Global Ürün türünde bu alanlar dönmez (`ProductRef`'te `required` yok); stok davranışı `getSku`'dan; v1.0 şeması değişmez | **Kabul** — davranış daralması olarak işaretli: ProductRef'in v1.0 stok alanları `deprecated: true` + "alan yok = bilinmiyor, false / 0 varsayılmaz"; v1.0 örneği "v1.0-mock-only"; changelog draft.4 (S0-FIX1) | S4 uygular; **stok ekibinin yazılı onayı bekleniyor** (aşağıdaki soru 1) | 🟡 Prism'deki v1.0 örneği Global Ürünü stok alanlarıyla gösteriyor; o örneğe bağlanan tüketici `getSku`'ya geçmeli |
| O-2 | Saklama koşulunda sıcaklık kodu sayısı ve v1.0 tek değerli `storageCondition` | En çok bir sıcaklık kodu + istenen kadar koruma kodu; v1.0 alanı o sıcaklık kodunu taşır, yoksa null (SAP `RAUBE` / `TEMPB` ayrımı) | **Kabul** | S1 / S3 doğrulaması (422 `ITEM_STORAGE_CONDITION_CONFLICT`) | 🟢 |
| O-3 | LSKU'nun seri takibi dışındaki stok alanları | Okuma anında üst GSKU'dan miras; LSKU yalnız `SerialControlled` taşır | **Kabul** | S3 / S4; stok ekibine bildirilir (aşağıdaki liste) | 🟡 LSKU'da stok tutan tüketici GSKU değerlerini görür |
| O-4 | Ürün satırlarının iç durum eşlemesi ve v1.0 `Archived` | `Draft` / `PendingIdentityApproval` → `Draft`; `IdentityApproved` → `Active`; `Retired` → `Retired`; `Archived` hiç yayımlanmaz, görülürse `Retired` gibi | **Kabul** | S4 | 🟢 |
| O-5 | Ürün SKU'larının görünen adı (GSKU / FG'de ad alanı yok) | Okuma anında türetilir, saklanmaz: Global Ürün adı · paket miktarı + birimi (LSKU'da + pazar kodu) | **Kabul** | S4 | 🟢 |
| O-6 | LSKU `gtin` (v1.0 alanı) | v1.1'de null; GTIN Bitmiş Ürün satış kutusunda; LSKU tanımlayıcıları P6'da | **Kabul** | S4 | 🟢 |
| O-7 | Kalemde `MinRemainingShelfLifeDays` (uzlaşma tablosunda yok) | İsteğe bağlı alan; stok ekibine sorulsun | **İsteğe bağlı kalır; stok ekibine soru** | stok ekibi | 🟢 |
| O-8 | Eksik stok alanları; onaylı kayıtlarda ilk doldurma ve değişiklik | Zorunlu alanlar dolmadan `Stockable = true` olamaz; boş alanın ilk doldurulması onaysız; dolu değerin değiştirilmesi onaylı | **Kabul, ayrıntıyla:** boş alanın ilk doldurulması onaysız, denetimle; onaylı GSKU / Bitmiş Ürün'de ve etkin kalemde dolu değerin değiştirilmesi MOD-0023 onayıyla (kritik alan düzeltmesi). Düzeltme dilimi gelene kadar dolu değer değiştirilemez (409) | S1 / S3; kritik alan düzeltmesi sonraki dilim | 🟡 bugün onaylı kayıtların hepsi boş |
| O-9 | Malzeme türüne göre zorunlu değer | ACTIVE_INGREDIENT, EXCIPIENT, RAW_MATERIAL, INTERMEDIATE için `Stockable = true` iken `ShelfLifeDays` ya da `RetestDays`'ten en az biri; ambalajda isteğe bağlı | **Kabul** | S1 doğrulaması | 🟢 |
| O-10 | G0'daki `CONSUMABLE` (sarf malzemesi) | MVP-1'de yok | **MVP-1'de yok**; gerekirse sözleşme v1.2'de eklemeyle | — | 🟢 |
| O-11 | Emekliye ayırma için kiracı geneli stok sorgusu (INVENTORY-BUNDLE v1 `/availability` tüzel kişi kapsamlı) | Stok ekibi yalnız ekleme bir iç sorgu açar: kiracının bütün tüzel kişileri ve stok durumları, MDM servis kimliğiyle | **Emekliye ayırma reddedilir** (503 `ITEM_RETIRE_STOCK_CHECK_UNAVAILABLE`) — stok ekibi kiracı geneli, MDM servis kimliğiyle çağrılabilen uygunluk cevabını verene kadar; stok ekibine soru. Aynı korumanın GSKU / LSKU / FG emekliye ayırmasına uygulanması bu kararın dışında, öneri olarak kalır (ebeveyn paket) | stok ekibi | 🟡 cevap gelmezse kalem emekliye ayrılamaz (güvenli taraf) |
| O-12 | GSKU / LSKU / FG stok davranışını kim, hangi izinle düzenler | Ayrı komut + ayrı izin (`mdm.<kaynak>.edit-stock-behaviour`) + ayrı offcanvas (SAP görünüm yetkisi, Oracle öznitelik grubu yetkisi) | **Kabul** | S3 / S5 | 🟢 |
| O-13 | Sözleşme okumalarının kullanıcı oturumu izni | Tek anahtar `mdm.product-master.read`; G0'daki `mdm.stockable-items.read` yerine | **Kabul** | S4 | 🟢 |
| O-14 | GSKU kutu ↔ adet çevrimi ve FG temel birimi | Kutu ↔ adet `PackQuantity` + `PackUomCode`'dan türetilir (C62 ise); FG temel birimi = üst GSKU'nunki | **Kabul** | S3 | 🟡 iki kaynaktan girilen çevrim çelişir |
| O-15 | FG kendi raf ömrü GSKU'nun ruhsatlı raf ömrünü aşabilir mi? | Hayır | **Kabul:** FG ≤ GSKU, doğrulamayla zorlanır (422 `FG_SHELF_LIFE_EXCEEDS_GSKU`) | S3 | 🟢 |
| O-16 | Ebeveyn MOD-0290 paketi GSKU / FG'de GTIN'i "deferred/prohibited" (paket-yerel BL-022) sayıyor, stok alanı taşımıyor | S3'ten önce ebeveyn paket revizyonu | **Yapıldı (2026-10-07):** ebeveyn §4 GSKU ve Bitmiş Ürün satırları yalnız ekleme ile revize edildi; eski metin silinmedi, "superseded 2026-10-07" işaretli | — | 🟢 |
| O-17 | Ağ geçidinde 64 KB başlık | Ölçüldü: ağ geçidi `Program.cs` 64 KB taşıyor (commit 9dfe859f2) | **Kapandı** | — | — |
| O-18 | RCS-001 §3 tablosunda kalem satırı yok | Kurala satır: "Kalem / Malzeme (MDM ürün kimliği ailesi) · KALSIN · `IT-` + 12 hane" | **CT satırı kendisi ekler**; bu paket kural dosyasını değiştirmez | CT | 🟢 |
| O-19 | BOM'un (MOD-0193) sahibi kişi / dal | MVP-3'e sorulur | **Sahip** | sahip → MVP-3 | 🟢 |
| O-20 | Kullanım dışı durumda hangi stok hareket türü giriş / çıkış / iade sayılır | Stok ekibinin DEC-INV-17 güncellemesinde | **Stok tarafı** (DEC-INV-17 güncellemesi) | stok ekibi | 🟢 |
| O-21 | `item-uom` ayrıntıları: kutu / koli için güncel UN/ECE Rec 20 kodu (`XBX` / `XCS`), uluslararası ünite, rulo | S1 tohumundan önce ölçülür | **Kapandı (2026-10-09):** XBX / XCS / XRO S1'de doğrulandı; uluslararası ünite yerel `IU` kodu olarak yayımlandı (`BIOLOGICAL_ACTIVITY`, hassasiyet 0, `CodeStandard = LOCAL`, Rec 20 `HIU` kullanılmaz; ITEM-UNIVERSAL-V2, WP-PLT-ITEM-LISTS-02, hat `a10bfbf5c`) | S1 / ITEM-LISTS-02 | 🟢 |
| O-22 | Evrensel listelerin yedi dilde ekran etiketi | Etiket MDM resx'inden kararlı kodla | **S5'te ölçülür** | S5 | 🟢 |
| O-23 | Stok ekibinin istek listeleri (R-01 … R-09) bizim git'te yok | Stok ekibinden itmesi istenir | **Sahip** | sahip → stok ekibi | 🟢 |
| O-24 | Emekli kalemde ters kayıtla (REVERSAL) geri gelen stok | Stok yalnız hurda / silme ile kapatır (istisna kaydıyla); MDM tarafı değişmez | **Stok tarafı** (DEC-INV-17 güncellemesi) | stok ekibi | 🟡 kapatılamayan stok |
| O-25 | Taslak ve eksik kayıtlar sözleşmede nasıl görünür (S0-FIX1 incelemesi) | — | **CT kararı:** eksik zorunlu stok alanı SkuRef'te null, ProductRef'te alan yok; kayıt `stockable: false`. Kalemde `shelfLifeDays` / `retestDays` dolu ya da null (O-9). Ambalaj dışı kalemde boş `storageConditions` listesi `stockable: true`'yu engeller | S1 / S3 doğrulaması; S4 | 🟢 |
| O-26 | `stockable: false` kayıtta stok hareketi (S0-FIX1 incelemesi) | — | **CT kararı:** `stockable: false` kayıtta stok yeni hareket kabul etmez (ters kayıt hariç); durumdan bağımsız, hareket kuralına eklendi | stok uygular; sözleşmede yazılı | 🟢 |
| O-27 | Stok davranışı için hangi okuma yetkilidir (S0-FIX1 incelemesi) | — | **CT kararı:** `getSku` (kalem için `getSku(level=Item)`); `getProduct`'taki kalem alanları aynı değeri taşır. Kalemde `serialControlled: false` = uygulanmaz | S4 | 🟢 |

#### Stok ekibine gidecek sorular

0. **O-1 — yazılı onay isteği (davranış daralması)** — v1.1 sunucusu Global Ürün (`itemKind: GlobalProduct`) için
   `getProduct` yanıtında v1.0 stok alanlarını (`baseUomId`, `shelfLifeDays`, `minRemainingShelfLifeDays`,
   `storageCondition`, `retestDays`, `lotControlled`, `serialControlled`) artık döndürmez; bu alanlar `getSku`'dan
   (yetkili okuma) okunur. Alan yok = bilinmiyor; false / 0 varsayılmaz. Prism'deki v1.0 örneği bu alanları gösterdiği
   için ona bağlandıysanız `getSku`'ya geçmeniz gerekir. Bunu kabul ettiğinizi yazılı olarak teyit eder misiniz?
1. **O-7** — Kalemde "mal kabulde en az kalan raf ömrü" (`MinRemainingShelfLifeDays`) sizin için gerekli mi? Bizde
   isteğe bağlı alan olarak duruyor; gerekliyse hangi kalemlerde zorunlu olmalı?
2. **O-11** — Emekliye ayırma denetimi için kiracının **bütün tüzel kişilerini** ve bütün stok durumlarını kapsayan,
   **MDM servis kimliğiyle** çağrılabilen "bu SKU'da sıfırdan farklı stok var mı" cevabını INVENTORY-BUNDLE'a yalnız
   ekleme olarak verebilir misiniz? Bugünkü `/availability` tek tüzel kişi kapsamlı. Cevap gelene kadar MDM kalemi
   emekliye ayırmayı reddeder.
3. **O-20** — Kullanım dışı (`Deactivated`) kalemde hangi hareket türleri kabul: müşteri iadesi (`CUSTOMER_RETURN`),
   depolar arası / yer / durum transferi, sayım fazlası (`COUNT_GAIN`)? Lütfen DEC-INV-17 güncellemesine yazın.
4. **O-24** — Emekli kalemde ters kayıtla (`REVERSAL`) geri gelen stoğu nasıl kapatacaksınız? Önerimiz: yalnız hurda /
   silme, istisna kaydıyla; DEC-INV-17'de.
5. **O-3 (bilgi)** — LSKU'nun stok alanları (temel birim, çevrimler, raf ömrü, saklama koşulları, lot, stoklanabilir)
   okuma anında üst GSKU'dan gelir; LSKU yalnız seri takibini kendisi taşır. `getSku(level=Lsku)` bu alanlarda
   GSKU'nun değerlerini döner.
6. **O-23** — İstek listeleriniz (R-01 … R-09, `mod-0290-product-master-bundle-requirements-for-mvp1-2026-10-02.md`)
   bizim git'te yok; dalınıza itebilir misiniz?

#### Stok ekibinin yazılı cevabı (2026-10-09) ve CT kararları

Kaynak: stok ekibinin istek belgesi §8 (R-01 … R-12, OD-1 … OD-7; sahip iletti). Sözleşme 1.1.0-draft.5 (hat `338171b3a`) bunlarla güncellendi.

| # | Stok / kalite cevabı | CT kararı | Uygulayan |
|---|---|---|---|
| OD-1 | O-1'e koşullu evet: `lotControlled` / `serialControlled` `getProduct`'ta kalsın (deprecated), `getSku`'ya eklensin; v2.0'da kalkar | **Kabul.** Değer kuralı (draft.7, stok ekibinin netleştirme isteği): şüphede EVET — emekli olmayan GSKU'lardan (seri: LSKU + FG) biri true ya da null → true; hepsi kesin false → false; SKU yoksa null; SKU geçerli | S4 |
| R-04 | Bayraklar `[boolean, null]`, etkinleştirmeden önce zorunlu | **Kabul.** Active kayıtta seviyesinde uygulanan bayrak null olmaz. GSKU'da seri yok (null = uygulanmaz). Bayrağı boş eski etkin kayıt `stockable: false` | S2 (kalem), S3b (ürün) |
| R-06 | `retestDays` / `minRemainingShelfLifeDays` GSKU'da, LSKU / FG devralır, isteğe bağlı | **Kabul** | S3b, S4 eşleme |
| R-09 | `materialType` / `itemKind` enum; GTIN satış kutusunda (LSKU / FG) | **Kabul**; LSKU GTIN P6'ya kadar null; "bitmiş ürün" malzeme tipi değil (`itemKind: GlobalProduct`) | sözleşme |
| R-10 | Tek durum listesi | **Kabul:** Draft / Active / Deactivated / Retired; Deactivated yalnız kalemde, onayla geri alınır | sözleşme; MOD-0290 ana paketindeki "tam dört durum" cümlesi takeover → hat birleştirmesinden SONRA düzeltilir |
| R-11 | Alan bazında boş olabilirlik, LSKU mirası, FG kuralı, `level` | **Kabul**; `getSkuUom` `level` isteğe bağlı | sözleşme, S4 |
| OD-2 | Önce push; MDM kodunu kendi dallarına alacaklar | **Push evet, birleştirme hayır** — sözleşme + Prism; MDM kodu tek PR ana dala girince ya da dev MDM üzerinden | sahip (push) |
| OD-3 / OD-4 / OD-5 / OD-6 | Kullanım dışı / emekli hareketleri, lot bilinmiyor → ret, kalem = SKU | Kabul (stok uygular) | stok |
| OD-7 | IU yerel kod (b); onaycı QA Müdürü; GxP ana veri | **Kabul**; QA Müdürü için vekil / en az iki kişi önerildi | IU: WP-PLT-ITEM-LISTS-02; S2 |
| R-12 | Tüm tüzel kişilerde stok varlığı ucu stokta | Kabul; stok INVENTORY-BUNDLE 1.1.0 önerisini gönderdi (2026-10-09: `GET /api/internal/inventory/stock-presence`, `X-Internal-Api-Key` + `X-Tenant-Id`, doğrudan servis, `SkuLevel` + `Item`). CT cevabı: kabul + iki şart (yalnız bu uca açık ayrı anahtar çifti, Platform iç olay anahtarı yeniden kullanılmaz; sabit süreli karşılaştırma, sır günlüğe yazılmaz, canlıda https, tek tip 401); `skuLevel` zorunlu kalabilir | stok yazar; MDM istemcisi BL-585 |
| D-3 | Stoklanabilir SKU seviyesi | **Kapandı (stok ekibi 2026-10-09):** GSKU seviyesinde hareket yalnız seri bayrağı açıkça false iken; true / null → LSKU / FG; GSKU'da seri null = uygulanmaz. Kalemler `Item` seviyesinde (`skuId == itemId`); stok INVENTORY sözleşmesine `Item` ekliyor | stok |
| — | Servisten servise okuma | Bu turda yok (Auth yalnız `Diten.MDM` → Platform hedef kitleleri); stok çağıranın belirtecini iletiyor | BL-583 |
| R-02 | Ağ geçidinde `/api/product-master` rotası (stoğun üretimdeki ürün seçicisi buna bağlı; hatırlatma 2026-10-09) | **Doğru, rota yok** (ölçüldü: origin/main, CT hattı, S4 dalı — 0). S4 FIX1'e eklendi: `/api/product-master/{everything}` → MDM 5059, var olan MDM rota deseni; `/api/internal/**` ağ geçidine açılmaz; rota kapsama testi + sabotaj. Canlı ön koşulu BL-592 ile birlikte | S4 FIX1 (integration-agent) |
| — | Prism ilk örneği döndürür; v1.1 işlemlerinin ilk örneği v1.0 biçimindeydi (2026-10-09) | **Kabul** — sözleşme draft.11 (`00a4d4268`): ilk örnek tam v1.1, v1.0 örnekleri sona; v1.0 taklidi ayrı dosyada | sözleşme |

### 25.2 Follow-up

| # | Konu | Sahip | Regresyon riski |
|---|---|---|---|
| F1 | ~~Stok ekibinin Karar 2 cevabı~~ — **kapandı** (kabul, 2026-10-07); kalan: CT'nin v1.1'i dondurması | CT | 🟡 dondurulmazsa tüketiciler Prism'de kalır |
| F2 | GMG-SCM-SOP-0001 v0.3 → SOP kodu alanı (P10), ebeveyn SOP koruma kuralıyla | sahip / CT | 🟢 sistem kodu kalıcı, sonradan eklenir |
| F3 | Kalite birimine GxP sınıfı teyidi (b gelirse ortak iletici işi önce) | sahip | 🟡 |
| F4 | `product-master-bundle` dosyasını beş klasörden birine taşıma (`docs/reference/architecture/contracts/`), taşıma protokolüyle | CT | 🟢 |
| F5 | Registry'de MOD-0290-FU03 (Ürün Tüzel Kişi Kapsamı) satırı bu dalda yok; FU numaraları tüm dallarda tek kaynaktan ölçülmeli | CT yönetişim | 🔴 yeni çakışma riski |
| F6 | Bileşim ve madde (P5), LSKU / kalem GTIN'i (P6), ambalaj hiyerarşisi (P9), değerleme, tehlike sınıfı | ebeveyn iş listesi | 🟢 |
| F7 | Satın Alma'nın izin verici doğrulayıcısının gerçek istemciyle değişimi | Satın Alma ekibi | 🟡 bugün her kimlik geçiyor |
| F8 | `verify_module_id.py` yalnız bulunduğu dalın registry'sini okuyor. Öneri: `--check-id` aday kimliği tüm dallarda `git log --all -S "<ID>"` ile de arasın; başka paket adıyla iz varsa BLOCKED dönsün | CT (DCP-002 sahibi) | 🔴 yeni çakışma riski sürüyor |

## 26. Canlı sıra ve geri dönüş

Sıra (her adım bir öncekinin ölçülmüş sonucunu bekler; anahtar en sondadır):

| Adım | Ne | Sahibi | Ölçüm / kapı |
|---|---|---|---|
| 1 | **Platform:** DL-3 Platform dilimi canlıda (ayrıştırıcı boş / eksik aday dizisini kabul eder, iki taraf boşsa 400 `WORKFLOW_TEMPLATE_CANDIDATES_MISSING`) **ve** canlı yapılandırmada `TrustedWorkflowStartAuthorization` satırı `{Diten.MDM, TRUSTED_WORKFLOW_CONSUMER, Item, ITEM-ACTIVATION}` (okuma ucu gerekmez — §7.1) | MDM kulesi yazar, MOD-0023 kulesi inceler; yapılandırma MOD-0023 / işletme | DL-3 sürümü canlıda; AC-24…AC-29 main'de yeşil; satır canlı yapılandırmada okundu (dev'de `appsettings.Development.json:272-278` ile aynı) |
| 2 | **MDM DL-1 + DL-2 dağıtımı**, `ItemActivationWorkflow:Enabled = false` ve yapılandırmada `ApproverPositionId` / `DueAfterSeconds` / `TemplateId` yok (varsa servis açılmaz — AC-4) | MDM | Servis açıldı; `mdm_item_workflow_operations`'ta `Checkpoint ∈ {StartOutcomeUnknown, AwaitingMakerReplay}` sayısı kiracı başına (canlıda beklenen 0; değilse kurtarma taraması bir tur sonra yeniden sayılır) |
| 3 | **Kiracı şablonları:** her kiracı için `--ensure-workflow-templates --tenant <guid> --apply` (ITEM-ACTIVATION kurulur), ardından kiracı yöneticisi ilk adıma `assignment.candidatePrincipalIds: ["position:<QA Müdürü pozisyonu>"]` ekleyip yayımlar (tohum şablonda atama yok — `product-identity-templates.json:138-157`); pozisyonun en az bir etkin sahibi olmalı (OD-7: vekil / en az iki kişi önerisi) | Kiracı yöneticisi + sahip verisi; araç MOD-0023'ün | Kiracı başına: yayımlı sürüm var, ilk adımda aday var, pozisyon `Active` ve etkin atama ≥ 1. Hazır olmayan kiracı canlıya alınmaz ama zarar da görmez: gönderim adlı hatayla reddedilir, kalem kilitlenmez (R-2a) |
| 4 | **Anahtar:** `ItemActivationWorkflow:Enabled = true` (işçi açık) | MDM / sahip onayı | AC-18 canlı doğrulaması canlıda tek kiracıda tekrarlanır; AK-R2 kapanmadan bu adım atılmaz |

**Geri dönüş:**

- Yeni gönderimi durdurmak: `Enabled = false` (yeniden başlatma). Yalnız **yeni** gönderim 503 döner, Platform'a yeni
  başlatma gitmez; kayıtlı işlemler anahtardan bağımsız sürer (§8.6.6): bekleyen onaylar işçiyle sürer, geri çekilebilir,
  kayıtlı işlemin yapan tekrarı ve işçi kurtarma taramaları çalışır. Bekleyen sayısı 0 olana kadar işçi kapatılmaz.
- Kiracıyı tek başına durdurmak: o kiracının ITEM-ACTIVATION şablonundan atamayı kaldırıp yeniden yayımlamak ya da
  sürümü yayından almak → yeni gönderim adlı hatayla reddedilir, kalem kilitlenmez; o kiracıda açık onaylar sürer.
- Kodu geri almak (DL-1 öncesi sürüme dönmek): yalnız anahtar kapalıyken ve bekleyen yeni-kod işlemi sayısı 0 iken.
  Neden: eski kod `ApproverPositionId` boş bir kaydı `position:00000000-…` adayıyla yeniden gönderir ve 404 / 409'da
  kilidi yine tutar (§8.4 C öncesi davranış); ayrıca eski kodda anahtar ancak `ApproverPositionId` ile açılır (`ItemActivationWorkflowOptions.cs:25-27`). Sayı 0 değilse geri
  alma yerine anahtar kapalı kalır.
- Veri göçü yoktur; geri alınacak göç de yoktur.

## 27. Açık kararlar (ITEM-ACTIVATION revizyonu, 2026-12-01)

| # | Karar | Kim | Durum |
|---|---|---|---|
| AK-R1 | Bilinmeyen başlatma sonucunda (zaman aşımı, 5xx) işlem kaydı ve çit yazılır (§8.6.2) — kayıt yalnız motorun örnek açmış olabildiği durumda; kesin retlerde hiçbir şey yazılmaz. Alternatif (hiç kayıt yazmamak) her ağ zaman aşımında sahipsiz örnek riskini açar | Kule | Açık — DL-1 prompt'undan önce |
| AK-R2 | Sahipsiz Platform örneğinin (§8.6.4 madde 3; §8.6.2 altyapı hatası satırı) kapatılması: MOD-0023'ün iş akışı yönetiminde yönetici iptali mi, zaman aşımı arka plan işi mi, başka yol mu | MOD-0023 kulesi / sahip | Açık — §26 adım 4'ü durdurur |
| AK-R3 | `Enabled` silinsin mi? Öneri: kalsın (canlıya alma ve acil kapatma anahtarı; kiracı hazırlığına karar vermez — §8.6.5) | Sahip / kule | Öneri yazıldı; ret gelirse §26 sırası yeniden yazılır |
| AK-R4 | `target` ve ilk onay satırını yazacak onaylayan (kule tahmini: onay 2026-12-04, MDM kodu 2026-12-09) | Sahip / Beste | TBD |
| AK-R5 | Ekranın gönderimden önce "bu kiracıda onay hazır değil" göstermesi istenir mi? İstenirse MOD-0023'te servis kimliğiyle okuma ucu için ayrı FU (sahip kararı madde 3); bu revizyon onsuz güvenlidir | Sahip | Açık — DL-1 / DL-2'yi durdurmaz |
| AK-R6 | Kiracı ilk adıma atama ekleyince `--ensure-workflow-templates` o kiracıda `drift` (çıkış 2) der; araç atama farkını kiracıya ait saymalı mı | MOD-0023 kulesi | Açık — araç üzerine yazmadığı için §26 adım 3'ü durdurmaz |
| AK-R7 | Platform'da "şablon adımı adayı istek adayını ezer" davranışını koruyan güvenilir başlatma testi | MOD-0023 kulesi | **DL-3'e girdi** (AC-26); DL-3 inceleme sonucu kapatır |
| AK-R8 | Sahip kararı 01 madde 3'teki Platform bağımlılığı (okuma ucu) yerine ayrıştırıcı + koordinatör değişikliği (tur 1 F-12) | Sahip | **Kapandı** — sahip kararı 02 (2026-12-01): FU04 içinde DL-3, yalnız iki dosya |
| AK-R9 | DL-3 Platform diliminin incelemesi ve XMC-001 sözünün kod öncesi teyidi | MOD-0023 kulesi (inceleme) · kule → sahip (teyit) | Açık — DL-3 prompt'undan önce |
| AK-R10 | Yeni Platform kodunun adı (`WORKFLOW_TEMPLATE_CANDIDATES_MISSING`, sahip kararı 02'de "ör.") — MOD-0023 kulesi başka ad seçerse MDM eşlemesi (§8.6.2, AC-3) aynı satırda güncellenir | MOD-0023 kulesi | Öneri yazıldı |

## 28. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | ITEM-ACTIVATION revizyonu, arka uç: başlatma kilitten önce, kesin retlerde kayıtsız ret, kilidi bırakan vazgeçme, kurtarma taraması, onaycı kiracı şablonunda, anahtar ve geri çekme | Onay bağlantısı (MOD-0023), Runtime Constraints, Kiracı hazırlığı ve başlatma sırası, Authorization Convention, Audited Events (AUD-001), Acceptance Criteria (dilim başına), Test Expectations, Canlı sıra ve geri dönüş | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Yeni ret kodlarının 7 dilde ekran köprüsü ve canlı doğrulama | Frontend File Contract, Acceptance Criteria (dilim başına), Test Expectations, Canlı sıra ve geri dönüş | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | Platform dilimi (MOD-0023 dosyaları, sahip kararı 02): güvenilir başlatmada boş / eksik aday dizisi kabul ve iki taraf boşsa adlı 400 — yalnız iki Platform dosyası + Platform testleri | Platform dilimi (DL-3 · MOD-0023 dosyaları), Acceptance Criteria (dilim başına), Test Expectations, Canlı sıra ve geri dönüş | E4 | plan kimliği yok | plan satırı yok |

DL-1 çekirdektir; DL-2 DL-1'in kodlarına dayanır. DL-3 kodlamada DL-1'den bağımsızdır, **canlıda DL-1'den önce** gelir (§26 adım 1); incelemesi MOD-0023 kulesindedir (AK-R9). S0–S7 (§20) bu revizyonun dilimleri değildir; yeni dilim CT kararıdır.

## Orchestrator handoff

Module pack `ready-for-dev` (ITEM-ACTIVATION revizyonu, 2026-12-01); onay satırı yok (AK-R4). Kod yalnız §28 DL-1 / DL-2 / DL-3,
her biri ayrı CT prompt'uyla; DL-3 (Platform) MOD-0023 kulesinin incelemesinden ve XMC-001 teyidinden sonra. Golden Reference **compact** şablon alındı — sapma yok.
