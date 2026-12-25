---
status: kayıt — sahip sözüyle kapananlar ile sahip teyidi bekleyenler ayrı bölümlerde
opened: 2026-12-25
module: MOD-0156, MOD-0168
work_package: MOD-0156-FU03 (kuralda varış ülkesi ve distribütör), MOD-0156-FU04 (distribütör fiyat listeleri), MOD-0156-FU05 (distribütörün kendi girişi), MOD-0168-FU02 (satan taraf distribütör) — taslak paketler `execution/domains/commercial-suite/module-packs/` altında
decision_ids: K-HU-1, K-HU-4, K-DF-1, K-DF-3, K-DS-2, K-DS-3, K-DS-4, Y-1, Y-2, Y-4, Y-5, Y-6, Y-7, FU05-ONAY, Y-3, K-DF-3 ek, K-DF-6, S-A, S-E, S-H, S-I, S-K (sahip, 2026-12-25); K-HU-2, K-HU-3, K-HU-5, K-DF-2, K-DF-4, K-DF-5, K-DF-7, K-DF-8, K-DS-1, K-DS-5, Y-8, Y-9, Y-10, S-I ek, S-L, S-M, S-N, S-O, S-Q, S-R, S-T (sahip teyidi bekliyor)
---

# RC-4 ve RC-5 — distribütör fiyatı, satan taraf ve iskonto kuralı: ortak karar kaydı (2026-12-25)

> **Karar sahibi:** commercial-suite sahibi (Beste, K2). Sorular paket yazımında çıkarıldı; her birinde CT önerisi vardı.
> **Sınır:** Bu kayıt push, PR, birleştirme, kod ya da dağıtım izni değildir; `ready-for-dev` kararı da değildir.

## Kaynak

- Üç taslak paketin 1. sürümü (fb6fe8135) §18 soruları.
- Aynı gün CT'nin sahibe sorduğu ikinci, üçüncü, dördüncü ve beşinci soru turu (aşağıda soru ve yanıt birlikte).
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

### Üçüncü tur

| Kimlik | Soru | Sahip sözü | Pakete işlenen kural | Pakette |
|---|---|---|---|---|
| K-HU-4 | "İskontonun maliyeti kimde kalsın?" (ikinci turda sahip soruyla dönmüştü: «bizde mi kalmalı distribütörde mi») | «bence bunu iskontaya seçim gibi ekleyelim biz de mi distributorde mi gibi» | İskonto / MF kuralına "maliyeti kim üstlenir" seçimi eklenir: şirketimiz / distribütör. Tutarı değiştirmez; siparişte anlık kopyası tutulur, RC-8 mutabakatına veridir | FU03 §4.2.1 |
| FU05-ONAY | "Distribütörün girdiği fiyat listesini yayımlanmadan önce bizden biri onaylasın mı?" | «gerek yok o onun fiyat listesi» | Distribütörün **kendi girdiği** liste bizim kabulümüz ve onayımız olmadan yayımlanır | FU05 §4.2 |

FU05-ONAY yalnız distribütörün kendi girdiği liste içindir. Listeyi **bizim ekip** girerse K-DF-6 geçerlidir (dördüncü tur).

### Dördüncü tur

CT üç maddelik bir özet gönderdi: (a) kuralda "Maliyeti kim üstlenir: biz / distribütör" seçimi, eczanenin ödediği değişmez; (b) güncel olan
liste kullanılır, hiç liste yoksa sipariş yalnız adetle açılır; (c) distribütörün kendi listesi bizden onay beklemeden yayımlanır, tanınmayan
ürün, yanlış para birimi ya da sıfır fiyat yayımı durdurur. Sahip: «hepsi tamam».

| Kimlik | Soru | Sahip sözü | Pakete işlenen kural | Pakette |
|---|---|---|---|---|
| Y-3 | "Deponun fiyat listesi eskimiş, distribütörünki güncelse güncel olanı kullanalım mı?" | «hepsi tamam» (özet b) | güncel olan kullanılır | FU04 §4.3 |
| K-DF-3 ek | "Hiç liste yoksa sipariş fiyatsız, yalnız adetle açılsın mı?" | «hepsi tamam» (özet b) | açılır | FU04 §4.3; 0168-FU02 §4.2 |
| K-HU-4, FU05-ONAY | özet a ve c | «hepsi tamam» | üçüncü turdaki kararlar doğrulandı; c'deki üç denetim de sahip kararı oldu | FU03 §4.2.1; FU05 §4.2, §4.3 |
| K-DF-6 | "Distribütörün listesini bizim ekip girerse ikinci bir kişi onaylasın mı? Önerim: evet, çünkü başkasının fiyatını yazarken hata yapabiliriz." | «evet hatta distributöre de mail onay falan gitsin distributörde sonuçta sisteme girebilecek» | Bizim ekipte ikinci kişi onaylar; ayrıca distribütöre e-posta ve onay gider. Ayrıntısı CT yorumudur (S-L) | FU04 §4.7; FU05 §4.7 |
| S-E | "Distribütör yeni liste yayımlayınca bizim ekibe e-posta gitsin mi?" | «tamam» | gider; içinde fiyat yok | FU05 §4.8 |
| S-A | "Distribütörün göreceği ekran için tasarım (mockup) yaptıracak mısın?" | «evet yaptırayım mockup briefini ver» | mockup yaptırılır; CT brief'i yazdı; ekran dilimi mockup'ı bekler | FU05 §11, DL-6 |

### Beşinci tur

| Kimlik | Soru | Sahip sözü | Pakete işlenen kural | Pakette |
|---|---|---|---|---|
| S-H | "Distribütörün ilk listesini bizim ekip mi girsin? Önerim: evet, böylece doğru para birimi ve ürün kodları hazır olur." | «sıra farketmez» | **CT yorumu:** ilk listeyi distribütör de bizim ekip de girebilir; bizim girmemiz şart değil. Para birimi ve ürün kodu hazırlığı S-R ve S-Q'da | FU05 §4.3.1, §4.9 |
| S-I | "Hatalı bir distribütör listesini bizden tek kişi geri alabilsin mi? Önerim: evet, nedenini yazarak." | «tamam» | aynen | FU05 §4.5 |
| S-K | "Fiyat eskisinden çok farklıysa (örneğin %50) sistem yayımı durdursun mu? Önerim: hayır, yalnız uyarsın ve "Doğru, devam et" onayı istesin." | «tamam» | Yayım durmaz, açık onay ister; onayı sunucu da arar ve onaysız istekte sapan satırları döner | FU05 §4.3.2 |

## Sahip teyidi bekleyenler

Sahip bu maddeleri yanıtlamadı. **Bunlar sahip sözü değildir**; paketler öneriyle yazıldı, yanıt değişirse yalnız gösterilen dilim değişir.

| Kimlik | Öneri (pakette yazılı) | Öneren | Dilim |
|---|---|---|---|
| K-HU-2 | Siparişin varış ülkesi eczanenin ülkesidir | CT | FU03 DL-2 |
| K-HU-3 | Eczanenin ülkesi yoksa ve daha özgül bir ülke kuralı varsa yumuşak bulgu yazılır, sipariş yönetici onayına gider | CT | FU03 DL-2 |
| K-HU-5 | Kural ekranına alan eklenir, mockup yok | CT | FU03 DL-4 |
| K-DF-2 | Depo ve distribütör listesi ayrı ayrı girilebilir; seçilen liste bütün satırlara uygulanır | CT | FU04 DL-2 |
| K-DF-4 | Depo hesabının üst hesabı distribütördür | CT | 0168-FU02 DL-1, FU05 DL-1 |
| K-DF-5 | Distribütörün hangi şirketimizle çalıştığını yayımlı liste söyler; Program T profili gelince oraya taşınır | CT | FU04 DL-1 |
| K-DF-7 | Fiyat ekranlarına alan eklenir, mockup yok | CT | FU04 DL-4 |
| K-DF-8 | Distribütör dosyasına bizim ürün kodumuz yazılır | CT | FU04 DL-3, FU05 DL-3 |
| K-DS-1 | Distribütör listesiyle fiyatlama kiracı ayarıdır, kapalı başlar | CT | 0168-FU02 DL-2 |
| K-DS-5 | Ön sipariş formuna alan ve bir ayar eklenir, mockup yok | CT | 0168-FU02 DL-6 |
| Y-8 | Ülkesi yazılmamış eczane yalnız temsilcinin bölgesindeyse görünür; sipariş K-HU-3 ile onaya gider | paket yazarı | 0168-FU02 DL-3 |
| Y-9 | İç kullanıcı da sipariş açarken aynı ülke denetiminden geçer; var olan siparişi görmesi değişmez | paket yazarı | 0168-FU02 DL-3 |
| Y-10 | Maliyet belirsizse şirketimizindir: alanı olmayan eski kural ve distribütörsüz sipariş `own-company` sayılır; tek seçim hem iskontoyu hem bedava malı kapsar | paket yazarı | FU03 DL-1, DL-3 |
| S-L | K-DF-6'nın uygulanışı: distribütörün etkin hesabı varsa liste, ikinci kişimizden sonra onun onayını bekler ve o ana kadar eski liste kullanılır; gerekçeyle reddederse taslağa döner. Hesabı yoksa bizim onayımızla yayımlanır, adresi varsa bilgi e-postası gider. Onay yalnız portalda, girişle | CT yorumu | FU05 DL-7; FU04 DL-5 |
| S-M | Distribütör yanıt vermezse 3. ve 7. gün hatırlatılır, 7. gün bizim ekibe haber gider; liste kendiliğinden yayımlanmaz | paket yazarı | FU05 DL-7 |
| S-N | Yayım e-postası kiracı ayarındaki tek adrese gider; boşsa o distribütörün son listesini giren ve onaylayan kişiye | paket yazarı | FU05 DL-8 |
| S-O | Bizim ekip distribütörün listesini geri alınca ona da e-posta gider | paket yazarı | FU05 DL-8 |
| S-I ek | Distribütör kendi yayımladığı listeyi de geri alabilir | paket yazarı | FU05 DL-2 |
| S-Q | Distribütör, bugün sattığımız ürünlerin kodu ve adıyla dolu, fiyatsız Excel şablonunu portaldan indirir | paket yazarı | FU05 DL-3 |
| S-R | Hiç listesi olmayan distribütör ülkesinin para birimiyle başlar; başka para birimindeki ilk listeyi bizim ekip girer | paket yazarı | FU05 DL-2 |
| S-T | Sapma eşiği %50, kodda sabit | paket yazarı | FU05 DL-2 |
| Y-7 ek | E-postaların yanıt adresi temsilci kalır; eczane yanıt yazarken adresi görebilir | CT | 0168-FU02 DL-4 |

MOD-0156-FU05'in öteki açık soruları o paketin §18'indedir: portal adresi (S-D) sahibin ve Ali'nin; S-B, S-C, S-J ve S-P Ali'nindir. S-F ve
S-G, FU05-ONAY ile düştü.

## Dilim sırası — tek tablo, iki hat

**Ana hat.** "Beklediği" sütunu zorunlu bağdır; sıra numarası önerilen kod sırasıdır (aynı dosyalara dokunan dilimler art arda gelir).

| Sıra | Dilim | Ne | Beklediği | Neden |
|---|---|---|---|---|
| 1 | FU04 DL-1 | listenin sahibi, elle giriş | — | — |
| 2 | FU03 DL-1 | kural ölçütleri ve maliyet seçimi; yazma kapıları kapalı | — | — |
| 3 | 0168-FU02 DL-1 | siparişte distribütör; önizlemede depo | — | — |
| 4 | 0168-FU02 DL-3 | temsilcinin ülkesi: eczane ve depo | — | — |
| 5 | FU04 DL-2 | son geçerli listeyi okuma | FU04 DL-1 | listenin sahibi |
| 6 | FU03 DL-2 | siparişin varış ülkesi | FU03 DL-1 | kuralın ülkesi |
| 7 | FU03 DL-3 | siparişin distribütörü kurala gider; satırda maliyet kopyası | FU03 DL-2, 0168-FU02 DL-1 | distribütörü sipariş bilir |
| 8 | 0168-FU02 DL-2 | fiyat distribütör listesinden | 0168-FU02 DL-1, FU04 DL-2 | listeyi FU04 okur |
| 9 | FU04 DL-3 | Excel içe aktarma | FU04 DL-1 | listenin sahibi |
| 10 | FU04 DL-4 | fiyat ekranları | FU04 DL-1, FU04 DL-3 | içe aktarma ekranı |
| 11 | FU03 DL-4 | kural ekranları | FU03 DL-3 | iki alan da yazılabilir olmalı |
| 12 | 0168-FU02 DL-4 | belge, dil, temsilci adı | 0168-FU02 DL-1 | satan taraf |
| 13 | 0168-FU02 DL-5 | Platform şablon metinleri | 0168-FU02 DL-4 | gönderilen değişkenler |
| 14 | 0168-FU02 DL-6 | sipariş ekranı ve ayar | 0168-FU02 DL-2, 0168-FU02 DL-3 | fiyat durumu ve seçici |
| 15 | FU04 DL-5 | distribütöre bilgi e-postası | FU04 DL-1, FU04 DL-4, Platform izni | yayım adımı, yardım metni |

**Paralel hat — distribütörün kendi girişi.** Ana hattın hiçbir dilimi bunu beklemez.

| Sıra | Dilim | Ne | Beklediği | Neden |
|---|---|---|---|---|
| P0a | MOD-0360 takip paketi (numarası yok; sahibi Ali) | distribütör hesabı, girişi, bağı, etkin hesap sorgusu | Ali'nin kararı | Auth güvenlik işi |
| P0b | MOD-0033 takip paketi (numarası yok; sahibi Ali) | CRM'in servis kimliği | Ali'nin kararı | dış kullanıcının belirteciyle ürün okunamaz |
| P0c | MOD-0290-FU08 DL-1 ve CRM'in izin satırı (MDM sahibi) | MDM iç ürün okuması | MDM sahibi | aynı |
| P1 | FU05 DL-1 | taslak kaydı, distribütör uçları (dışa kapalı) | — | — |
| P2 | FU05 DL-3 | distribütörün Excel dosyası ve şablonu | FU05 DL-1, FU04 DL-1, FU04 DL-2 | taslak kaydı; şablonun ürünleri |
| P3 | FU05 DL-2 | denetim, sapma onayı, onaysız yayım, geri alma | FU05 DL-1, FU04 DL-1, FU04 DL-2 | listenin sahibi, son geçerli liste |
| P4 | FU05 DL-4 | mevcut fiyat ekranında geri alma | FU05 DL-2, FU04 DL-4 | aynı ekran |
| P5 | FU05 DL-7 | bizim girdiğimiz listede distribütör onayı (kapalı çıkar) | FU05 DL-1, FU05 DL-4, FU04 DL-1, S-L ve S-M yanıtı | aynı liste ve ekran |
| P6 | FU05 DL-8 | e-postalar ve bildirim adresi | FU05 DL-2, FU05 DL-7, FU04 DL-5, 0168-FU02 DL-6, Platform izni, S-N ve S-O yanıtı | olaylar, şablon ve ayar ekranı |
| P7 | FU05 DL-5 | dışa açma | P0a, P0b, P0c, FU05 DL-2, MOD-0360-FU01 DL-3, Gateway ve denetim izinleri | dış belirteç, ürün okuma |
| P8 | FU05 DL-6 | distribütör ekranı | FU05 DL-3, FU05 DL-5, FU05 DL-7, **mockup** ve portal adresi | giriş ve kabuk |

Distribütör onayı (DL-7), portal ekranı ve e-postalar canlıya çıkınca açılır; o ana kadar bizim iki kişilik onayımız listeyi yayımlar.

(FU03 = MOD-0156-FU03, FU04 = MOD-0156-FU04, FU05 = MOD-0156-FU05, 0168-FU02 = MOD-0168-FU02.) Kiracıda `seller-list` ayarı 14 numaradan, en az bir yayımlı
distribütör listesinden ve mobil sürümden sonra açılır. MOD-0156-FU02 (kur paketi, yerel dal) 6–8 ile aynı çağrı noktalarına
dokunur; sonra birleşen ötekini alır.

## RC-6 teması

RC-6 (tek ekranda çok depo) bu paketleri sipariş başına tek depo ve tek listeyle bulur. Ortak mimari kapı: temsilci arayüzünde
ve temsilciye dönen yanıtta kampanya ya da strateji adı görünmez; depo önerisi yalnız bağ ve ülke bilgisiyle açıklanır.
