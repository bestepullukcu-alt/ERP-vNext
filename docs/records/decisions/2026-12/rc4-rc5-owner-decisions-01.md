---
status: kayıt — sahip teyidi bekleyen soru yok
opened: 2026-12-25
module: MOD-0156, MOD-0168
work_package: MOD-0156-FU03 (kuralda varış ülkesi ve distribütör), MOD-0156-FU04 (distribütör fiyat listeleri), MOD-0156-FU05 (distribütörün kendi girişi), MOD-0168-FU02 (satan taraf distribütör) — paketler (`ready-for-dev`) `execution/domains/commercial-suite/module-packs/` altında
decision_ids: K-HU-1, K-HU-4, K-DF-1, K-DF-3, K-DS-2, K-DS-3, K-DS-4, Y-1, Y-2, Y-4, Y-5, Y-6, Y-7, FU05-ONAY, Y-3, K-DF-3 ek, K-DF-6, S-A, S-E, S-H, S-I, S-K, S-L, S-M, S-N, S-O, S-I ek, S-Q, S-R, S-T, Y-8, Y-9, Y-10, Y-7 ek, S-L ek, S-T ek, S-U, K-DF-8, K-DF-4, S-W, S-X, S-Y, S-Z, S-AA, S-AA ek, K-HU-2, K-HU-3, K-HU-5, K-DF-2, K-DF-5, K-DF-7, S-V, K-DS-1, K-DS-5, Y-8 ek, Y-10 ek, S-BB, S-CC, S-DD, S-X ek (sahip, 2026-12-25), RFD-1 (sahip, 2026-12-26)
---

# RC-4 ve RC-5 — distribütör fiyatı, satan taraf ve iskonto kuralı: ortak karar kaydı (2026-12-25)

> **Karar sahibi:** commercial-suite sahibi (Beste, K2). Sorular paket yazımında çıkarıldı; her birinde CT önerisi vardı.
> **Sınır:** Bu kayıt push, PR, birleştirme, kod ya da dağıtım izni değildir. `ready-for-dev` kararı 2026-12-26'da verildi (RFD-1).

## Kaynak

- Üç taslak paketin 1. sürümü (fb6fe8135) §18 soruları.
- Aynı gün CT'nin sahibe sorduğu ikinci, üçüncü, dördüncü, beşinci ve altıncı soru turu (aşağıda soru ve yanıt birlikte).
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
| S-H | "Distribütörün ilk listesini bizim ekip mi girsin? Önerim: evet, böylece doğru para birimi ve ürün kodları hazır olur." | «sıra farketmez» | **CT yorumu:** ilk listeyi distribütör de bizim ekip de girebilir; bizim girmemiz şart değil. Para birimi ve ürün kodu altıncı turda (S-R, S-Q) | FU05 §4.3.1, §4.9 |
| S-I | "Hatalı bir distribütör listesini bizden tek kişi geri alabilsin mi? Önerim: evet, nedenini yazarak." | «tamam» | aynen | FU05 §4.5 |
| S-K | "Fiyat eskisinden çok farklıysa (örneğin %50) sistem yayımı durdursun mu? Önerim: hayır, yalnız uyarsın ve "Doğru, devam et" onayı istesin." | «tamam» | Yayım durmaz, açık onay ister; onayı sunucu da arar ve onaysız istekte sapan satırları döner | FU05 §4.3.2 |

### Altıncı tur

| Kimlik | Soru | Sahip sözü | Pakete işlenen kural | Pakette |
|---|---|---|---|---|
| S-L | "Bizim girdiğimiz liste: Distribütörün hesabı varsa onayını bekler, o sırada eski liste kullanılır. Hesabı yoksa hemen yayımlanır." | «tamam» | aynen; ret ve onay yeri sorulmadı (S-L ek) | FU05 §4.7 |
| S-M | "Distribütör yanıt vermezse: 3. ve 7. gün hatırlatma gider, 7. gün bize de haber gelir. Liste kendiliğinden yayımlanmaz." | «tamam» | aynen | FU05 §4.7 |
| S-N | "'Yeni liste yayımlandı' e-postası: Ayarlarda yazan tek adrese gider. Adres boşsa son listeyi girene ve onaylayana gider." | «tamam» | aynen | FU05 §4.8 |
| S-O, S-I ek | "Listeyi geri alma: Biz geri alırsak distribütöre e-posta gider. Distribütör de kendi listesini nedenini yazarak geri alabilir." | «tamam» | aynen; neden iki tarafta da zorunlu | FU05 §4.5, §4.8 |
| S-Q | "Excel şablonu: Ürün kodu ve adı hazır gelir, fiyat sütunu boş olur." | «tamam» | aynen | FU05 §4.9 |
| S-T | "Fiyat uyarısı: Son listeye göre %50'den fazla değişimde çıkar." | «bunu da ayara eklesek onlar belirlese uyarının ne zaman çıkacağını» | Eşik sabit değil ayardır. **CT yorumu:** "onlar" distribütördür; teyit için soruluyor (S-T ek) | FU05 §4.3.3 |
| S-R | İlk liste ülkesinin para birimiyle girilir, başka para birimindeki ilk listeyi bizim ekip girer; amaç yanlış para birimini önlemek | «neden seçilebilir olsun para birimi»; CT'nin dört maddelik özetine «tamamdır» | (1) Hazır gelen değer son listenin, yoksa ülkenin para birimi; (2) distribütör başka birim seçebilir, bizi beklemez; (3) hazır gelenden farklıysa yayımlarken "Fiyatlar USD olarak yayımlanacak. Doğru mu?" sorulur, onaylarsa yayımlanır; (4) bir listede tek para birimi. Öteki ayrıntılar (409, onayın taslak sürümüne bağlılığı) CT teknik kararı | FU05 §4.3.1 |
| Y-10 | "İskontonun maliyeti: Kuralda seçilmemişse bizim şirkete yazılır." | «tamam» | aynen; öteki ayrıntılar yazar yorumu (Y-10 ek) | FU03 §4.2.1 |
| Y-8 | "Ülkesi yazılmamış eczane: Temsilci onu yalnız kendi bölgesindeyse görür." | «tamam» | aynen | 0168-FU02 §4.3 |
| Y-9 | "Ülke denetimi: Sipariş açan ofis çalışanına da uygulanır." | «tamam» | aynen | 0168-FU02 §4.3 |
| Y-7 ek | "E-postaya yanıt: Eczane yanıtlarsa temsilciye gider. Adı belgede yazmaz ama eczane yanıt adresini görebilir." | «tamam» | aynen | 0168-FU02 §4.4 |

S-R sonrası dördüncü turun (c) maddesindeki "yanlış para birimi" tanınmayan ya da etkin olmayan para birimi demektir; farklı ama etkin birim
yayımı durdurmaz, onay ister.

FU03, FU04 ve 0168-FU02 paketleri bağımsız incelemede olduğu için baytları bu turda değiştirilmedi; Y-8, Y-9, Y-10 ve Y-7 ek için oradaki
"teyit bekliyor" satırları sonraki revizyonlarda güncellendi (son olarak 7. revizyon).

### Yedinci tur

| Kimlik | Soru | Sahip sözü | Pakete işlenen kural | Pakette |
|---|---|---|---|---|
| S-T ek | "Uyarı yüzdesi: Her distribütör kendi portalından belirler. Belirlemezse %50 geçerli olur, 5 ile 100 arasında seçebilir." | «tamam» | aynen; bizim ekibin görüp değiştirememesi CT yorumu olarak kalır | FU05 §4.3.3 |
| S-L ek | "Distribütör bizim girdiğimiz listeyi reddederse: Nedenini yazar, liste bizde taslağa döner, düzeltip yeniden göndeririz. Onay ve ret e-postadan değil, yalnız portala girilerek verilir. Böylece e-postayı ele geçiren biri fiyat onaylayamaz." | «tamam» | aynen; Auth yanıt vermezse listenin beklemesi CT teknik kararı | FU05 §4.7 |

Paket metni (FU05, sha256 `108c7de1…`) bu iki kuralı zaten taşıyor; bağımsız incelemesi bu sürüme bağlı başladığı için oradaki "teyit
bekliyor" işaretleri inceleme bulgularıyla birlikte kaldırılacak.

### Sekizinci tur

| Kimlik | Soru | Sahip sözü | Pakete işlenecek kural | Pakette |
|---|---|---|---|---|
| S-U | "Bekleyen listeyi geri çekme: Bizim girdiğimiz liste distribütörün onayını beklerken hata fark edersek listeyi taslağa geri alıp düzeltebiliriz." | «tamam» | aynen; nedenini yazma zorunluluğu CT yorumu | FU05 DL-7 |
| K-DF-8 | "Ürün kodu: Distribütörün Excel dosyasında bizim ürün kodumuz kullanılır, kendi kodu değil." | «ama onları tutalım onların kodunu da tutabiliriz» | Bizim kodumuz da distribütörün kendi kodu da tutulur. **CT yorumu:** ikisi bir satırda gelince eşleşme distribütör başına kaydedilir; sonra yalnız kendi koduyla da tanınır; aynı kod iki ürüne gidiyorsa satır reddedilir | FU04 DL-3, FU05 DL-3 |
| K-DF-4 | "Depo–distribütör bağı: Depo kaydındaki 'üst hesap' alanı o deponun distribütörünü gösterir." | «ama bir distribütorün 1 den fazla deposu olabilir ya da aynı depo o ülkedeki başka distributör için de olamaz mı» | Bir distribütörün çok deposu olabilir (öneri bunu zaten karşılıyor). Ortak depo **açık** (S-W) | 0168-FU02 DL-1 |
| S-X | (sahip kendisi ekledi) | «aynı zamanda 1 distributörün sybdistributörleri de olabilir» | Alt distribütör vardır; satış ve fiyat kuralı **açık** | 0168-FU02, FU03, FU04 |

**Eski sistemde ölçülen (stok dökümü ve distribütör stokları sayfaları, kod okuması, 2026-12-25):**

- Her deponun tek distribütörü vardır; bir distribütörün bir ana, birden çok yan deposu olabilir. Ortak depo yoktur.
- Alt distribütör ve eczane zinciri, distribütör gibi ayrı firma kaydıdır (yalnız firma türü farklı); kendi deposu olabilir. Hangi ana distribütöre bağlı
  olduğu firma kaydında yazmaz; mal geçişi depodan depoya satış belgesiyle, bölge bağı ay ay tutulur.
- Stok depo + ürün + ay ile tutulur, distribütöre göre ayrılmaz: ortak depoda kimin malı olduğu bilinemezdi.
- Distribütörün kendi ürün kodu ilk eşleşmede kaydedilir. Kod aranırken distribütör süzülmez; iki distribütör aynı kodu kullanırsa yanlış ürün
  bulunabilir. Yeni sistemde anahtar distribütör + koddur.
- Stok dökümü: devir + fatura + depolar arası giriş/çıkış − eczane satışı (Excel, elle, otomatik) − iade / alacak notu = hesaplanan stok; ay sonunda
  distribütörün bildirdiği stok girilir, fark kayıp / kör satış olarak ayrılır, ay kilitlenir, parti (lot) bazında izlenir.

Stok hareketleri RC-4 / RC-5 kapsamında **değildir**; ayrı iş olarak ele alınır.

### Dokuzuncu tur

| Kimlik | Soru | Sahip sözü | Pakete işlenecek kural | Pakette |
|---|---|---|---|---|
| S-W, K-DF-4 | "Ortak depo: Aynı binayı iki distribütör kullanıyorsa her biri için ayrı depo kaydı açalım. Yoksa siparişte kimin sattığı ve stoğun kime ait olduğu karışır." | maddeyi alt distribütör maddesiyle birlikte aynen yazdı, ikisinin sonuna «tamam» | Bir depo kaydı tek distribütöre bağlıdır (üst hesap) | 0168-FU02 DL-1, FU05 DL-2 |
| S-X | "Alt distribütör: Kendi adına satar. Kendi fiyat listesi ya da iskonto kuralı varsa o, yoksa ana distribütörünki geçerli olur." | «tamam» | aynen | FU04 DL-1 (çözümleyici), DL-2; 0168-FU02 DL-1, DL-2; FU03 DL-3 |
| S-Y | "Eczacının imzası: İmzadan sonra depo ya da distribütör değişirse imza silinir, eczacı yeniden imzalar. Çünkü satan firma ve fiyat değişmiş olabilir." | «tamam» | aynen | 0168-FU02 DL-1 |
| S-Z | "Bizim yanlış listemiz: Yayımladığımız liste yanlışsa nedenini yazıp hemen geri alabiliriz. Şu an en erken ertesi gün düzeltilebiliyor." | «tamam» | aynen | FU05 DL-4 |
| S-AA | (sahip kendisi ekledi) | «distribütör portalı yaparken tedarikçi portalı müşteri portalı ajan girişi bunları da göz önünde bulundurarak auth tarafında yapacağımız düzeltmeleri onlaraa göre yapalım» | Şirket dışı kullanıcı girişi ortak tasarlanır (giriş, e-posta kodu, hesap bağı); her portalın yetkisi ayrıdır. "Ajan"ın kim olduğu soruluyor. Karar ve paket: Auth sahibi (S-B) | FU05 DL-5 |

Stok takibi ve satış Excel'i (sahip: «iş planımızda bunlar yoksa bunları da ekleyelim», «logicleri tam almamıza gerek yok … bunları da sonrasında yapacağız»)
iş planına RC-8 ve RC-10 olarak yazıldı; bu paketlerin kapsamına girmez.

### Onuncu tur

CT sekiz maddeyi düz sözle sordu; sahip her maddeyi aynen yazıp sonuna «tamam» dedi (2026-12-25).

| Kimlik | Soru | Sahip sözü | Pakette |
|---|---|---|---|
| S-V | "Depo başka distribütöre geçerse, eskisinin o depo için girdiği fiyatlar artık kullanılmaz." | «tamam» | FU04 DL-2 |
| K-HU-2 | "Siparişin ülkesi: Eczanenin ülkesi sayılır." | «tamam» | FU03 DL-2 |
| K-HU-3, Y-8 ek | "Eczanenin ülkesi yazılmamışsa: Ülkeye özel iskonto kuralı varken sipariş yönetici onayına gider." | «tamam» | FU03 DL-2 |
| K-DF-2 | "Fiyat listesi: Hem depo hem distribütör için ayrı ayrı girilebilir. Bir siparişte tek liste kullanılır." | «tamam» | FU04 DL-2 |
| K-DF-5 | "Distribütör hangi şirketimizle çalışıyor: Yayımlanan fiyat listesinden anlaşılır, ayrıca girilmez." | «tamam» | FU04 DL-1 |
| K-DS-1 | "Distribütör fiyatıyla sipariş: Bir ayar olur ve kapalı başlar. Fiyatlar girilince siz açarsınız." | «tamam» | 0168-FU02 DL-2 |
| Y-10 ek | "İskontonun maliyeti: Eski kurallarda ve distribütörsüz siparişte bizim şirkete yazılır. Seçim hem iskontoyu hem bedava malı kapsar." | «tamam» | FU03 DL-1, DL-3 |
| K-HU-5, K-DF-7, K-DS-5 | "Kural, fiyat ve sipariş ekranlarına yalnız birkaç alan ekleneceği için yeni mockup yapılmaz. Distribütör portalı hariç, onun mockup'ı yapılacak." | «tamam» | FU03 DL-4, FU04 DL-4, 0168-FU02 DL-6 |
| S-AA ek | "Ajan girişi: dış satış temsilcisi mi, yapay zekâ ajanı mı?" | «Claude gibi bir yapay zekâ ajanını mı kastettin? bunu kastettim» | FU05 DL-5 (yalnız ortak tasarım; ajanın kendi girişinin paketi henüz yok, MOD-0024-FU01 yalnız okuma sözleşmesidir) |

Dört paketin 7. revizyonu bu maddeleri sahip kararı olarak taşır; hiçbir dilim artık onları beklemez.

### On birinci tur

CT dört soruyu düz sözle sordu; sahip her soruyu aynen yazıp sonuna «evet» dedi (2026-12-25).

| Kimlik | Soru | Sahip sözü | Pakette |
|---|---|---|---|
| S-BB | "Temsilci, kendi ülkesinde iskonto sınırı daha geniş olan depoyu da serbestçe seçebilsin mi?" | «evet» | FU03 DL-3 |
| S-CC | "Başka ülkenin ya da ülkesi yazılmamış deponun siparişi reddedilsin mi?" | «evet» | 0168-FU02 DL-3 |
| S-DD | "Alt distribütör ana distribütörün kuralını kullanırsa maliyet ana distribütöre yazılsın. Genel kuralda ya da ülke kuralında ise satan alt distribütöre yazılsın. Uygun mu?" | «evet» | FU03 DL-3 |
| S-X ek | "Alt distribütörün kendi listesi eskimiş, ana distribütörünki güncel olsun. Yine alt distribütörün kendi listesi mi kullanılsın?" | «evet» | FU04 DL-2 |

S-X ek, aşağıdaki "Liste sırası" CT kararını doğrular; FU04 ve FU05 paketlerinin metni değişmedi.

S-BB'nin sonucu sahibe aynı gün ayrıca bildirildi: sınır içindeki siparişlerin onaysız gittiği şirkette, iskonto sınırı daha geniş depoyla verilen sipariş
kimseye sorulmadan gider. Sahip değişiklik istemedi.

### On ikinci tur

CT, dört paketin "geliştirmeye hazır" durumuna geçmesini ayrı bir soru olarak sordu (2026-12-26).

| Kimlik | Soru | Sahip sözü | Pakette |
|---|---|---|---|
| RFD-1 | "Dört distribütör paketini 'geliştirmeye hazır' durumuna geçireyim mi?" (soruda: son kısa inceleme, sonra Ali'nin onayı; kod yine ayrı onayla başlar) | «geçir» | FU03, FU04, FU05, 0168-FU02 künyesi |

### CT uygulama kararları (revizyon 7, sahip sözüne dayanır)

- **Liste sırası (S-X, K-DF-3, Y-3):** depo ve satan arasında önce güncel, yoksa süresi dolmuş son liste; ana distribütörün listesi yalnız ikisinin de hiç
  başlamış listesi yoksa. Dayanak: «Kendi fiyat listesi … varsa o, yoksa ana distribütörünki» ve «geçerli olan son fiyatlar». Tek yer: FU04 §4.3.
- **İmza (S-Y):** imzadan sonra deponun ilk kez seçilmesi de değişikliktir (0168-FU02 §4.1).
- **İlk liste (S-H «sıra farketmez»):** ilk listeyi kimin girdiği serbesttir. Portal açılmadan önce her şirket için en az bir yayımlı liste ya da kural
  bulunması ayrı bir veri koşuludur (FU05 §7), bu söze engel değildir.
- **MOD-0149 takip işi (soru değil):** sahip «Temsilci başka ülkedeki eczaneyi görememesi lazım» dedi. "Müşterilerim" ekranı bunu henüz karşılamaz: bölge
  ataması olmayan temsilci kiracının bütün hesaplarını, `crm.account.read-all` taşıyan başka ülkenin eczanesini görür (0168-FU02 §4.3.1). Ayrı işle
  düzeltilir; bu paketlerin dilimlerini durdurmaz.

### Kodlama notları (CT kararı; tur 4 ve tur 5 bulguları, paketler değişmeden)

FU03 rev 8 (`4eeeb3a5`, UYGUN), FU04 rev 9 (`33efdffb`, UYGUN), 0168-FU02 rev 8 (`e0c81e83`, KOŞULLU, engel yok)
ve FU05 rev 9 (`6155b936`, KOŞULLU, engel yok) içerik için yeni sürüm almaz; `ready-for-dev` sürümleri (FU03 rev 9, FU04 rev 10,
FU05 rev 10, 0168-FU02 rev 9) yalnız künyeyi değiştirir ve bu bölüme bağlanır. Aşağıdakiler ilgili dilimin kod isteminde
**zorunlu ek ölçüttür**; dilimin kod incelemesi bunları da ölçer ve inceleme kaydındaki satırı kapatır.

**Öncelik:** paketin metniyle ayrıldığı yerde bu notlar geçerlidir; paketler revizyon notlarıyla bu bölüme kendileri bağlanır.

Son dar inceleme (2026-12-26) dört `ready-for-dev` sürümünü de UYGUN buldu: `a7b34452`, `b385a991`, `7243f8b0`, `1cc4a836`. Beş düşük bulgusu
(FU04 F-1, FU05 F-1 ve F-2, 0168-FU02 F-33 ve F-34) aşağıdaki tabloda ve öncelik cümlesinde karşılandı; paketlerin baytları değişmedi.

| Bulgu | Dilim | Koda yazılacak |
|---|---|---|
| FU03 F-1 | FU03 DL-4 | Deneme yanıtındaki `priceSource`, `PreOrderSettings.PriceSource`'tan gelir; ayar kaydı yoksa `own-list`. CRM testi iki değeri de ölçer; sabotaj: yanıtta hep `own-list` dön. |
| FU03 F-2 | FU04 DL-1 (kodu ve metnini ilk yazan), FU03 DL-1 (oluşturma), DL-4 (deneme) | Hesap ya da ilişki okunamazsa iki uç da 503 `pricing_account_data_unavailable` döner, kayıt yapılmaz; 400 `pricing_distributor_invalid`'e çevrilmez. Metni 7 dilde yazılır, test eklenir. FU04'ün kod belirtmediği aynı 503'ler de bu kodu kullanır. |
| FU04 tur 5 F-1 | FU04 DL-1 | S-42'nin ortak kod koşusu, yeniden okunan kayıttaki **iki** denetimi (durum ve aynı iş akışının turu) birlikte kaldırır; yalnız biri kalkarsa AC-42 yeşil kalır. |
| FU05 tur 5 F-1 | FU05 DL-2, DL-7, DL-8 | E-postanın yineleme anahtarı üç parçadan oluşur: olay adı, listenin kimliği, tur ya da hatırlatma sırası (`PreOrderNotifications.cs:34-36` kalıbı). Test: yayım e-postası gitmiş liste geri alınınca geri alma e-postası da gider; iki hatırlatma ve ikinci turun isteği ayrı ayrı gider. Sabotaj: anahtardan olay adını, ayrı koşuda sırayı çıkar. |
| FU05 tur 5 F-2 | FU05 DL-2, DL-7, DL-8 | DL-7 ve DL-8, DL-2'nin yazdığı **aynı** süzgeç işlevini kullanır; ölçü ikinci kez yazılmaz. Liste uçlarındaki geçmiş bağ süzgecinin ölçüsü bugünkü satan değil, **listenin `DistributorAccountId`'sidir**: satıcı ondan farklıysa satıcı ve ondan önceki her hesap süzgece girer. Bağdan önceki dönemden kalan ve bizim girdiğimiz liste de gizli kalır (güvenli yön). Görünmeyen listenin e-postasında bağlantı olmaz. Test: üst hesap boşaltıldıktan ve bağ yenilendikten sonra da görünmez. Sabotaj: ölçüyü bugünkü satana çevir. |
| FU05 tur 5 F-3 | FU05 DL-2 | Onarım `PublishedBy` ve `PublishedAt`'i listeden alır; değişiklik kaydının yapanı ve zamanı da odur. Test: onarımı aynı distribütörün ikinci kullanıcısı yapar. Sabotaj: isteği yapanı yaz. |
| FU05 tur 5 F-4 | FU05 DL-7 | Geçmiş bağ süzgecine takılan listenin distribütör onayı beklemeden yayımlanması **CT teknik kararıdır**, sahip sözü değildir; iki kişilik iç onay sürer. Bilinen sınır: alt distribütörün kendi hesabı olsa da ona sorulmaz. |
| 0168-FU02 F-29 | 0168-FU02 DL-1 | İmza silindiğinde (422'de ve taslak kaydında) çizim ve imzalayan adı temizlenir, imzayı kaydet düğmesi kapanır; eczacı yeniden çizer (S-Y). Sabotaj: eski çizimi bırak. |
| 0168-FU02 F-33 | 0168-FU02 DL-1 | F-29'un sınırı: çizim ve ad, depo ya da satır **değiştiği anda** temizlenir. Değişiklikten sonra çizilen yeni imza korunur: imzayı kaydet düğmesi önce taslağı kaydediyorsa, bu kaydın eski imzayı silmesi yeni çizimi temizlemez. Boş çizim ya da boş ad sunucuya hiç gönderilmez. Test: imzalı taslakta depo değişir, yeni imza çizilir, kaydedilir; tek seferde geçer (satır değişikliğiyle de). Sabotaj: kayıttan sonra çizimi koşulsuz temizle. |
| 0168-FU02 F-30 | 0168-FU02 DL-1 | 422'den sonra önizleme yeniden istenir. Neden, önizleme yanıtından sonra da yeni imzaya kadar görünür ve satanın değiştiğini söyler; metin 7 dilde, resx dosyaları DL-1 kapsamındadır. |
| 0168-FU02 F-31 | 0168-FU02 DL-3 | Boş ülke kümesi seçici süzgecine ve sipariş denetimine testte **doğrudan** verilir; iki yer de süzgeçsiz okumaz. |
| 0168-FU02 F-32 | 0168-FU02 DL-1, DL-2 | `PreOrderFu01WithdrawTests` içindeki kapalı liste yeni alanlar ve yeni kod için bilinçli genişletilir. Yeni kod `PreOrderErrors` içinde durur ki Web metin testi görsün. |

## Başkasının yanıtını bekleyenler

Sahip teyidi bekleyen soru yok.

MOD-0156-FU05'in portal adresi (S-D) sahibin ve Ali'nin; S-B, S-C, S-J ve S-P Ali'nindir.

## Dilim sırası — tek tablo, iki hat

**Ana hat.** "Beklediği" sütunu zorunlu bağdır; sıra numarası önerilen kod sırasıdır (aynı dosyalara dokunan dilimler art arda gelir).

| Sıra | Dilim | Ne | Beklediği | Neden |
|---|---|---|---|---|
| 1 | FU04 DL-1 | listenin sahibi, elle giriş, ortak satan çözümleyicisi (alt distribütör bağı dahil), tekil indeks | ortak onay kodundaki çift gönderim düzeltmesi (dal `fix/crm/approval-double-submit`) ana dalda; canlısı: bağlar ilk satıcılı listeden önce girilir | — |
| 2 | FU03 DL-1 | kural ölçütleri ve maliyet seçimi; yazma kapısı kapalı başlayan sunucu ayarı | FU04 DL-1 | satan çözümleyicisi |
| 3 | 0168-FU02 DL-1 | siparişte distribütör; önizlemede depo; imzanın silinmesi | FU04 DL-1 | satan çözümleyicisi |
| 4 | 0168-FU02 DL-3 | temsilcinin ülkesi: eczane ve depo; formun araması | — | bağımsızdır, canlı için acil; bağlam ve önizlemedeki depo denetimini (AC-41) 3 ile 4'ten sonra birleşen ölçer |
| 5 | FU04 DL-2 | son geçerli listeyi okuma, ana distribütör | FU04 DL-1 | listenin sahibi |
| 6 | FU03 DL-2 | siparişin varış ülkesi | FU03 DL-1 | kuralın ülkesi |
| 7 | FU03 DL-3 | siparişin distribütörü kurala gider; satırda maliyet kopyası | FU03 DL-2, 0168-FU02 DL-1, FU04 DL-2 | distribütörü sipariş, ana distribütörü çözümleyici bilir |
| 8 | 0168-FU02 DL-2 | fiyat distribütör listesinden; `seller-list` seçiminin kapalı başlayan sunucu kapısı | 0168-FU02 DL-1, FU04 DL-2 | listeyi FU04 okur |
| 9 | FU04 DL-3 | Excel içe aktarma, distribütör ürün kodu, yanlış eşleşmeyi gerekçeyle kaldırma ucu | FU04 DL-1 | listenin sahibi |
| 10 | FU04 DL-4 | fiyat ekranları | FU04 DL-1, FU04 DL-3 | içe aktarma ekranı |
| 11 | 0168-FU02 DL-4 | belge, dil, temsilci adı | 0168-FU02 DL-1 | satan taraf |
| 12 | 0168-FU02 DL-5 | Platform şablon metinleri | 0168-FU02 DL-4, Platform izni | gönderilen değişkenler |
| 13 | 0168-FU02 DL-6 | sipariş ekranı ve ayar | 0168-FU02 DL-2, 0168-FU02 DL-3, FU03 DL-3 | fiyat durumu, seçici, `ruleState` |
| 14 | FU03 DL-4 | kural ekranları | FU03 DL-3, 0168-FU02 DL-2 | maliyet kopyası; deneme ekranı fiyat kaynağını okur |
| 15 | FU04 DL-5 | distribütöre bilgi e-postası | FU04 DL-1, FU04 DL-4, Platform izni | yayım adımı, yardım metni |

**Paralel hat — distribütörün kendi girişi.** Ana hattın hiçbir dilimi bunu beklemez.

| Sıra | Dilim | Ne | Beklediği | Neden |
|---|---|---|---|---|
| P0a | MOD-0360 takip paketi (numarası yok; sahibi Ali) | distribütör hesabı, girişi, bağı, etkin hesap sorgusu | Ali'nin kararı | Auth güvenlik işi |
| P0b | MOD-0033 takip paketi (numarası yok; sahibi Ali) | CRM'in servis kimliği | Ali'nin kararı | dış kullanıcının belirteciyle ürün okunamaz |
| P0c | MOD-0290-FU08 DL-1 ve CRM'in izin satırı (MDM sahibi) | MDM iç ürün okuması | MDM sahibi | aynı |
| P1 | FU05 DL-1 | taslak kaydı ve uçları (dışa kapalı; liste ve depo ayakları P2'de) | — | — |
| P1a | FU05 DL-9 | Platform: para birimi kümesi için iç okuma ucu (CRM istemcisi P2'de) | Platform izni | dış kullanıcının belirteciyle küme okunamaz |
| P2 | FU05 DL-2 | denetim, para birimi seçimi, uyarı eşiği ayarı, onaysız yayım, listeleri görme ve kopyalama, geri alma | FU05 DL-1, FU04 DL-1, FU04 DL-2 | listenin sahibi, son geçerli liste |
| P3 | FU05 DL-3 | distribütörün Excel dosyası ve şablonu | FU05 DL-2, FU04 DL-3 | aynı satır denetimi; distribütör ürün kodu |
| P4 | FU05 DL-4 | mevcut fiyat ekranında geri alma; `seller-list` açılışının ön koşulu | FU05 DL-2, FU04 DL-4 | aynı ekran |
| P5 | FU05 DL-7 | bizim girdiğimiz listede distribütör onayı (kapalı çıkar) | FU05 DL-2, FU05 DL-4, FU04 DL-1, FU04 DL-3 | aynı liste ve ekran; ürün kodu yazıcısı |
| P6 | FU05 DL-8 | e-postalar ve bildirim adresi | FU05 DL-2, FU05 DL-7, FU04 DL-5, 0168-FU02 DL-6, Platform izni | olaylar, şablon ve ayar ekranı |
| P7 | FU05 DL-5 | dışa açma ve izin bildirimi | P0a, P0b, P0c, iki anahtarın Auth'ta açık atama kaydı (Ali; bildirimden önce), Gateway hız sınırı (MOD-0360-FU01 FU-A), FU05 DL-2, FU05 DL-9, FU04 DL-3 **canlıda** (yanlış ürün kodu eşleşmesi düzeltilebilsin), MOD-0360-FU01 DL-3, Gateway ve denetim izinleri; veri: alt distribütör bağları ve her şirket için bir liste ya da kural | dış belirteç, ürün okuma |
| P8 | FU05 DL-6 | distribütör ekranı | FU05 DL-3, FU05 DL-5, FU05 DL-7, **mockup** ve portal adresi | giriş ve kabuk |

Distribütör onayı (DL-7), portal ekranı ve e-postalar canlıya çıkınca açılır; o ana kadar bizim iki kişilik onayımız listeyi yayımlar.

(FU03 = MOD-0156-FU03, FU04 = MOD-0156-FU04, FU05 = MOD-0156-FU05, 0168-FU02 = MOD-0168-FU02.)

**FU03 yazma kapısı** (ölçütlü kural ve "distribütör" maliyet seçimi) şu dördü tamam olmadan açılmaz: FU03 DL-4, 0168-FU02 DL-3 ve
0168-FU02 DL-6 canlıda; mobil sürüm yayımda (önizlemede depoyu ve eczaneyi gönderir, `ruleState`'i gösterir). Hiçbir dilim kapıyı açmaz; elle açılır.

**`seller-list` sunucu kapısı şu dördü tamam olmadan açılmaz** (kiracı ayarı ancak kapı açıkken seçilebilir, K-DS-1)**:** MOD-0168-FU02 DL-6 canlıda; en az bir yayımlı distribütör listesi var; MOD-0156-FU05 DL-4 canlıda
(yanlış liste hemen geri alınabilsin, S-Z); mobil sürüm yayımlandı.

MOD-0156-FU02 (kur paketi, yerel dal) 6–8 ile aynı çağrı noktalarına
dokunur; sonra birleşen ötekini alır.

## RC-6 teması

RC-6 (tek ekranda çok depo) bu paketleri sipariş başına tek depo ve tek listeyle bulur. Ortak mimari kapı: temsilci arayüzünde
ve temsilciye dönen yanıtta kampanya ya da strateji adı görünmez; depo önerisi yalnız bağ ve ülke bilgisiyle açıklanır.
