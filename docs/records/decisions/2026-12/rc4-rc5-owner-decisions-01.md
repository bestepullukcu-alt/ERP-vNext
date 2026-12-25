---
status: kayıt — sahip sözüyle kapananlar, bir açık karar ve sahip teyidi bekleyenler ayrı bölümlerde
opened: 2026-12-25
module: MOD-0156, MOD-0168
work_package: MOD-0156-FU03 (kuralda varış ülkesi ve distribütör), MOD-0156-FU04 (distribütör fiyat listeleri), MOD-0156-FU05 (distribütörün kendi girişi), MOD-0168-FU02 (satan taraf distribütör) — taslak paketler `execution/domains/commercial-suite/module-packs/` altında
decision_ids: K-HU-1, K-DF-1, K-DF-3, K-DS-2, K-DS-3, K-DS-4, Y-1, Y-2, Y-4, Y-5, Y-6, Y-7 (sahip, 2026-12-25); K-HU-4 (açık); K-HU-2, K-HU-3, K-HU-5, K-DF-2, K-DF-4…8, K-DS-1, K-DS-5, Y-3, Y-8, Y-9 (sahip teyidi bekliyor)
---

# RC-4 ve RC-5 — distribütör fiyatı, satan taraf ve iskonto kuralı: ortak karar kaydı (2026-12-25)

> **Karar sahibi:** commercial-suite sahibi (Beste, K2). Sorular paket yazımında çıkarıldı; her birinde CT önerisi vardı.
> **Sınır:** Bu kayıt push, PR, birleştirme, kod ya da dağıtım izni değildir; `ready-for-dev` kararı da değildir.

## Kaynak

- Üç taslak paketin 1. sürümü (fb6fe8135) §18 soruları.
- Aynı gün CT'nin sahibe sorduğu ikinci soru turu (aşağıda soru ve yanıt birlikte).
- Kod ölçümleri `origin/main` 911ed3a72 (2026-12-25); atıflar paketlerde.

## Sahip kararları (kendi sözleri)

### Birinci tur

| Kimlik | Sahip sözü | Pakete işlenen kural | Pakette |
|---|---|---|---|
| K-DF-1 | «2 türlü de olsun excel değil manuel girişte olsun Distribütorde girebilecek gibi ayarlamalarımızı yapabiliriz» | Excel ve ekrandan elle giriş, ikisi de var. Kimin girdiği ve listenin kimin olduğu ayrı tutulur. Distribütörün kendi girişinin zamanı ikinci turda değişti | FU04 §1, §4.1; FU05 |
| K-DF-3 | «Fiyat listesi her hafta güncellenmeyebilir geçerli olan son fiyatlar üzerinden olsun» | Distribütör listesinin süresi dolsa da yenisi yayımlanana dek kullanılır; kullanılan liste ve bitiş tarihi siparişte izlenir; iç kullanıcıya bilgi, engel değil. Şirketimizin listesinin kuralı değişmez | FU04 §4.3; 0168-FU02 §4.2 |
| K-HU-1 | «Distribütöre göre kural olsun» | İskonto / MF kuralı distribütöre de bağlanır; ülke kuralıyla birlikte vardır | FU03 §4.1, §4.2 |
| K-DS-2 | «kendi ülkesinddeki depo ve distribütörleri görebilsin» | Temsilci yalnız kendi ülkesindeki bütün depo ve distribütörleri görür; eczaneye bağlı olanlar işaretli gelir | 0168-FU02 §4.3 |
| K-DS-3 | «olur» (CT önerisine) | Temsilcinin adı yalnız depo nüshasında ve depo e-postasında | 0168-FU02 §4.4 |

### İkinci tur

| Kimlik | Soru | Sahip sözü | Pakete işlenen kural | Pakette |
|---|---|---|---|---|
| Y-1, Y-2 | "Hem ülke hem distribütör kuralı varsa distribütörünki geçerli. Kural distribütöre yazılır, bütün depolarını kapsar." | «tamam» | aynen | FU03 §4.1, §4.2 |
| K-DF-1 (değişti) | "Önce bizim ekip, Excel'le ya da ekrandan. Distribütörün kendi girişi sonra." | «ikisi paralel ilerletelim» | Distribütörün kendi girişi ertelenmez; bizim ekibin girişiyle paralel yürür. Ayrı paket: MOD-0156-FU05 | FU05; FU04 §1 |
| Y-4, Y-6 | "Bölge atamasından alınır, yoksa şirketinden. Eczane başka ülkede olsa da kendi ülkesinin depolarını görür." | «tamam Temsilci başka ülkedeki eczaneyi görememesi lazım» | Ülke bölge atamasından, yoksa şirketten. Temsilci başka ülkedeki eczaneyi hiç görmez ve ona sipariş açamaz; sorunun ikinci cümlesindeki durum artık oluşmaz | 0168-FU02 §4.3 |
| Y-5 | Ülkesi yazılmamış depo listede çıkmaz, canlıdan önce tamamlanır | «tamam» | aynen | 0168-FU02 §4.3 |
| Y-7, K-DS-3 | Temsilcinin adı eczane belgesinden çıkar, depo belgesinde kalır | «tamam» | aynen | 0168-FU02 §4.4 |
| K-DS-4 | Belge alıcının ülkesinin dilinde | «tamam» | aynen; e-postaya da aynı kural uygulandı | 0168-FU02 §4.4 |

## Açık karar

| Kimlik | Soru | Sahip sözü | Durum |
|---|---|---|---|
| K-HU-4 | "İskontonun maliyeti bizde kalır" | «bizde mi kalmalı distribütörde mi» | **Karar yok.** Kural, sınır ve sipariş tutarı iki yanıtta da aynıdır; hiçbir kayıtta "kim üstlenir" alanı yoktur. Dört paketin hiçbir dilimi beklemez; yanıt RC-8 mutabakatından önce gerekir (FU03 §19) |

## Sahip teyidi bekleyenler

Sahip bu maddeleri yanıtlamadı. **Bunlar sahip sözü değildir**; paketler öneriyle yazıldı, yanıt değişirse yalnız gösterilen dilim değişir.

| Kimlik | Öneri (pakette yazılı) | Öneren | Dilim |
|---|---|---|---|
| Y-3 | Depo listesinin süresi dolmuş, distribütörünki güncelse güncel olan kullanılır | CT | FU04 DL-2 |
| K-DF-3 ek | **Hiç** liste yoksa sipariş fiyatsız (adet) açılır | CT | FU04 DL-2, 0168-FU02 DL-2 |
| K-DF-6 | Distribütör listesi de dört gözden geçer; yük ölçülür | CT | FU04 DL-1 |
| K-HU-2 | Siparişin varış ülkesi eczanenin ülkesidir | CT | FU03 DL-2 |
| K-HU-3 | Eczanenin ülkesi yoksa ve daha özgül bir ülke kuralı varsa yumuşak bulgu yazılır, sipariş yönetici onayına gider | CT | FU03 DL-2 |
| K-HU-5 | Kural ekranına alan eklenir, mockup yok | CT | FU03 DL-4 |
| K-DF-2 | Depo ve distribütör listesi ayrı ayrı girilebilir; seçilen liste bütün satırlara uygulanır | CT | FU04 DL-2 |
| K-DF-4 | Depo hesabının üst hesabı distribütördür | CT | 0168-FU02 DL-1, FU05 DL-1 |
| K-DF-5 | Distribütörün hangi şirketimizle çalıştığını yayımlı liste söyler; Program T profili gelince oraya taşınır | CT | FU04 DL-1 |
| K-DF-7 | Fiyat ekranlarına alan eklenir, mockup yok | CT | FU04 DL-4 |
| K-DF-8 | Distribütör dosyasına bizim ürün kodumuz yazılır | CT | FU04 DL-3, FU05 DL-1 |
| K-DS-1 | Distribütör listesiyle fiyatlama kiracı ayarıdır, kapalı başlar | CT | 0168-FU02 DL-2 |
| K-DS-5 | Ön sipariş formuna alan ve bir ayar eklenir, mockup yok | CT | 0168-FU02 DL-6 |
| Y-8 | Ülkesi yazılmamış eczane yalnız temsilcinin bölgesindeyse görünür; sipariş K-HU-3 ile onaya gider | paket yazarı | 0168-FU02 DL-3 |
| Y-9 | İç kullanıcı da sipariş açarken aynı ülke denetiminden geçer; var olan siparişi görmesi değişmez | paket yazarı | 0168-FU02 DL-3 |
| Y-7 ek | E-postaların yanıt adresi temsilci kalır; eczane yanıt yazarken adresi görebilir | CT | 0168-FU02 DL-4 |

MOD-0156-FU05'in kendi açık soruları (mockup, Auth paketi, portal adresi, kaç iç kişi, bildirim) o paketin §18'indedir (S-A…S-H).

## Dilim sırası — tek tablo, iki hat

**Ana hat.** "Beklediği" sütunu zorunlu bağdır; sıra numarası önerilen kod sırasıdır (aynı dosyalara dokunan dilimler art arda gelir).

| Sıra | Dilim | Ne | Beklediği | Neden |
|---|---|---|---|---|
| 1 | FU04 DL-1 | listenin sahibi, elle giriş | — | — |
| 2 | FU03 DL-1 | kural ölçütleri; yazma kapıları kapalı | — | — |
| 3 | 0168-FU02 DL-1 | siparişte distribütör; önizlemede depo | — | — |
| 4 | 0168-FU02 DL-3 | temsilcinin ülkesi: eczane ve depo | — | — |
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

**Paralel hat — distribütörün kendi girişi.** Ana hattın hiçbir dilimi bunu beklemez.

| Sıra | Dilim | Ne | Beklediği | Neden |
|---|---|---|---|---|
| P0 | MOD-0360 takip paketi (numarası yok; sahibi Ali) | distribütör hesabı, girişi, bağı | Ali'nin kararı | Auth güvenlik işi |
| P1 | FU05 DL-1 | gönderim kaydı, distribütör uçları (dışa kapalı) | — | — |
| P2 | FU05 DL-3 | distribütörün Excel dosyası | FU05 DL-1 | gönderim kaydı |
| P3 | FU05 DL-2 | kabul ve geri gönderme | FU05 DL-1, FU04 DL-1 | listenin sahibi |
| P4 | FU05 DL-4 | iç gelen kutusu | FU05 DL-2, mockup yanıtı, Gateway rotası | kabul uçları |
| P5 | FU05 DL-5 | dışa açma | P0, FU05 DL-1, MOD-0360-FU01 DL-3, Gateway ve denetim izinleri | dış belirteç |
| P6 | FU05 DL-6 | distribütör ekranı | FU05 DL-3, FU05 DL-5, mockup ve portal adresi | giriş ve kabuk |

(FU03 = MOD-0156-FU03, FU04 = MOD-0156-FU04, FU05 = MOD-0156-FU05, 0168-FU02 = MOD-0168-FU02.) Kiracıda `seller-list` ayarı 14 numaradan, en az bir yayımlı
distribütör listesinden ve mobil sürümden sonra açılır. MOD-0156-FU02 (kur paketi, yerel dal) 6–8 ile aynı çağrı noktalarına
dokunur; sonra birleşen ötekini alır.

## RC-6 teması

RC-6 (tek ekranda çok depo) bu paketleri sipariş başına tek depo ve tek listeyle bulur. Ortak mimari kapı: temsilci arayüzünde
ve temsilciye dönen yanıtta kampanya ya da strateji adı görünmez; depo önerisi yalnız bağ ve ülke bilgisiyle açıklanır.
