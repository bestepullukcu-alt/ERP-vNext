---
status: kayıt — 5 karar sahip sözüyle, 13 karar CT önerisiyle yazıldı ve 7 CT yorumu var; ikisi de sahip teyidi bekliyor
opened: 2026-12-25
module: MOD-0156, MOD-0168
work_package: MOD-0156-FU03 (kuralda varış ülkesi ve distribütör), MOD-0156-FU04 (distribütör fiyat listeleri), MOD-0168-FU02 (satan taraf distribütör) — taslak paketler `execution/domains/commercial-suite/module-packs/` altında
decision_ids: K-HU-1, K-DF-1, K-DF-3, K-DS-2, K-DS-3 (sahip, 2026-12-25); K-HU-2…5, K-DF-2, K-DF-4…8, K-DS-1, K-DS-4, K-DS-5 (CT önerisi, sahip teyidi bekliyor)
---

# RC-4 ve RC-5 — distribütör fiyatı, satan taraf ve iskonto kuralı: ortak karar kaydı (2026-12-25)

> **Karar sahibi:** commercial-suite sahibi (Beste, K2). Sorular paket yazımında çıkarıldı; her birinde CT önerisi vardı.
> **Sınır:** Bu kayıt push, PR, birleştirme, kod ya da dağıtım izni değildir; `ready-for-dev` kararı da değildir.

## Kaynak

- Üç taslak paketin 1. sürümü (fb6fe8135) §18 soruları.
- Kod ölçümleri `origin/main` b0b6c0e02 (2026-12-25; MOD-0168-FU01, PR 577 ile main'de); atıflar paketlerde.

## Sahip kararları (kendi sözleri)

| Kimlik | Sahip sözü | Pakete işlenen kural | Pakette |
|---|---|---|---|
| K-DF-1 | «2 türlü de olsun excel değil manuel girişte olsun Distribütorde girebilecek gibi ayarlamalarımızı yapabiliriz» | Excel içe aktarma ve ekrandan elle giriş, ikisi de ilk kapsamda ve bizim ekip için. Veri modeli kimin girdiğini ve listenin kimin olduğunu ayrı tutar. Distribütörün kendi girişi sonraki, ayrı dilimdir | FU04 §1, §4.1, §20 |
| K-DF-3 | «Fiyat listesi her hafta güncellenmeyebilir geçerli olan son fiyatlar üzerinden olsun» | Distribütör listesinin süresi dolsa da yenisi yayımlanana dek kullanılır; kullanılan liste ve bitiş tarihi siparişte izlenir; iç kullanıcıya bilgi, engel değil. Şirketimizin listesinin kuralı değişmez | FU04 §4.3; 0168-FU02 §4.2 |
| K-HU-1 | «Distribütöre göre kural olsun» | İskonto / MF kuralı distribütöre de bağlanır; ülke kuralıyla birlikte vardır | FU03 §4.1, §4.2 |
| K-DS-2 | «kendi ülkesinddeki depo ve distribütörleri görebilsin» | Temsilci yalnız kendi ülkesindeki bütün depo ve distribütörleri görür; eczaneye bağlı olanlar işaretli gelir | 0168-FU02 §4.3 |
| K-DS-3 | «olur» (CT önerisine) | Temsilcinin adı yalnız depo nüshasında ve depo e-postasında | 0168-FU02 §4.4 |

## CT önerisiyle yazılan kararlar — sahip teyidi bekliyor

CT önerisi. Sahibine 2026-12-25'te yalnız teknik kararların önerildiği gibi yazılacağı ve iki örneği (K-DS-1, K-HU-3) söylendi;
tam liste sunulmadı ve yanıtı bu kararlardan söz etmedi. **Bunlar sahip sözü değildir.**

| Kimlik | Öneri |
|---|---|
| K-HU-2 | Siparişin varış ülkesi eczanenin ülkesidir |
| K-HU-3 | Eczanenin ülkesi yoksa ve daha özgül bir ülke kuralı varsa yumuşak bulgu yazılır, sipariş yönetici onayına gider |
| K-HU-4 | İskontonun ve bedava malın maliyeti bizdedir; sistem paylaşım hesaplamaz, mutabakat RC-8'e kalır |
| K-HU-5 | Kural ekranına alan eklenir, mockup yok |
| K-DF-2 | Depo ve distribütör listesi ayrı ayrı girilebilir; seçilen liste bütün satırlara uygulanır |
| K-DF-4 | Depo hesabının üst hesabı distribütördür |
| K-DF-5 | Distribütörün hangi şirketimizle çalıştığını yayımlı liste söyler; Program T profili gelince oraya taşınır |
| K-DF-6 | Distribütör listesi de dört gözden geçer; yük ölçülür |
| K-DF-7 | Fiyat ekranlarına alan eklenir, mockup yok |
| K-DF-8 | Distribütör dosyasına bizim ürün kodumuz yazılır |
| K-DS-1 | Distribütör listesiyle fiyatlama kiracı ayarıdır, kapalı başlar |
| K-DS-4 | Dış belge ve e-posta alıcının ülkesinin dilindedir |
| K-DS-5 | Ön sipariş formuna alan ve bir ayar eklenir, mockup yok |

K-DF-3'ün eki de böyledir: **hiç** liste yoksa sipariş fiyatsız (adet) açılır.

## CT yorumları — sahip teyidi bekliyor

Sahip sözünün bıraktığı boşluklar. Paketler öneriyle yazıldı; yanıt değişirse yalnız gösterilen dilim değişir.

| No | Soru | Öneri (pakette yazılı) | Öteki seçenek | Dilim |
|---|---|---|---|---|
| Y-1 | Aynı üründe hem ülke hem distribütör kuralı varsa? | Distribütör kuralı ülke kuralını, ülke kuralı genel kuralı yener; ikisini taşıyan en özgüldür. Seçilen kural tek başına uygulanır | Ülke kuralı önce gelir ya da en dar sınır uygulanır | FU03 DL-1 |
| Y-2 | Kural depoya da yazılsın mı? | Hayır, yalnız distribütöre; bütün depolarında geçerlidir | Depo ölçütü de eklenir | FU03 DL-1 |
| Y-3 | Depo listesinin süresi dolmuş, distribütörünki güncelse? | Güncel olan kullanılır | Depo listesi yenisi gelene dek hep kazanır | FU04 DL-2 |
| Y-4 | "Kendi ülkesi" hangi kayıttan? | Temsilcinin güncel bölge atamasının ülkesi; yoksa şirketinin ülkesi | Yalnız şirketinin ülkesi | 0168-FU02 DL-3 |
| Y-5 | Kartında ülke yazmayan depo? | Listelenmez; canlıdan önce sayılır ve tamamlanır | "Ülkesi belirsiz" işaretiyle gelir | 0168-FU02 DL-3 |
| Y-6 | İhracatta eczane başka ülkedeyse? | Temsilci yine kendi ülkesinin depolarını görür; eczanenin ülkesindeki bağlı depo yalnız sayı olarak bildirilir. O ülkenin distribütörü için temsilcinin orada bölge ataması gerekir | Eczanenin ülkesindeki depolar da gelir | 0168-FU02 DL-3 |
| Y-7 | Temsilcinin adı bugün eczane nüshasına da basılıyor; ne olsun? | Eczane nüshasından çıkar. E-postaların yanıt adresi bugünkü gibi temsilcidir, yani eczane yanıt yazarken onun adresini görebilir | Eczane e-postasında yanıt adresi de değişir (ek iş) | 0168-FU02 DL-4 |

## Dilim sırası — üç paket için tek tablo

"Beklediği" sütunu zorunlu bağdır; sıra numarası önerilen kod sırasıdır (aynı dosyalara dokunan dilimler art arda gelir).

| Sıra | Dilim | Ne | Beklediği | Neden |
|---|---|---|---|---|
| 1 | FU04 DL-1 | listenin sahibi, elle giriş | — | — |
| 2 | FU03 DL-1 | kural ölçütleri; yazma kapıları kapalı | — | — |
| 3 | 0168-FU02 DL-1 | siparişte distribütör; önizlemede depo | — | — |
| 4 | 0168-FU02 DL-3 | depo seçicide temsilcinin ülkesi | — | — |
| 5 | FU04 DL-2 | son geçerli listeyi okuma | FU04 DL-1 | listenin sahibi |
| 6 | FU03 DL-2 | siparişin varış ülkesi | FU03 DL-1 | kuralın ülkesi |
| 7 | FU03 DL-3 | siparişin distribütörü kurala gider | FU03 DL-2, 0168-FU02 DL-1 | distribütörü sipariş bilir |
| 8 | 0168-FU02 DL-2 | fiyat distribütör listesinden | 0168-FU02 DL-1, FU04 DL-2 | listeyi FU04 okur |
| 9 | FU04 DL-3 | Excel içe aktarma | FU04 DL-1 | listenin sahibi |
| 10 | FU04 DL-4 | fiyat ekranları | FU04 DL-1, FU04 DL-3 | içe aktarma ekranı |
| 11 | FU03 DL-4 | kural ekranları | FU03 DL-3 | iki alan da yazılabilir olmalı |
| 12 | 0168-FU02 DL-4 | belge, dil, temsilci adı | 0168-FU02 DL-1 | satan taraf |
| 13 | 0168-FU02 DL-5 | Platform şablon metinleri | 0168-FU02 DL-4 | gönderilen değişkenler |
| 14 | 0168-FU02 DL-6 | sipariş ekranı ve ayar | 0168-FU02 DL-2, 0168-FU02 DL-3 | fiyat durumu ve seçici |

(FU03 = MOD-0156-FU03, FU04 = MOD-0156-FU04, 0168-FU02 = MOD-0168-FU02.) Kiracıda `seller-list` ayarı 14 numaradan, en az bir yayımlı
distribütör listesinden ve mobil sürümden sonra açılır. MOD-0156-FU02 (kur paketi, yerel dal) 6–8 ile aynı çağrı noktalarına
dokunur; sonra birleşen ötekini alır.

## RC-6 teması

RC-6 (tek ekranda çok depo) bu üç paketi sipariş başına tek depo ve tek listeyle bulur. Ortak mimari kapı: temsilci arayüzünde
ve temsilciye dönen yanıtta kampanya ya da strateji adı görünmez; depo önerisi yalnız bağ ve ülke bilgisiyle açıklanır.
