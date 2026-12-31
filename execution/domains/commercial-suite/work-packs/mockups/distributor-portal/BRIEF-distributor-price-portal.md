# MOCKUP BRIEF — Distribütör portalı: kendi fiyat listesini girme ve onaylama

> **Tarih:** 2026-12-25 · **Hazırlayan:** CT · **İsteyen:** ürün sahibi («evet yaptırayım mockup briefini ver», 2026-12-25).
> **Paket:** MOD-0156-FU05 (taslak). Bu belge kod izni değildir.
> **Okuyan:** ekranı çizecek tasarımcı ya da tasarım aracı. Sistemi bilmesi gerekmez; gereken her şey burada yazılıdır.

## Tek cümlede

Ürünlerimizi eczanelere satan **distribütör**, kendi satış fiyatlarını bu portala girer ve yayımlar. Temsilcimiz eczaneden ön sipariş
alırken bu fiyatlar kullanılır.

## Kullanıcı

- Distribütörün fiyat sorumlusu. **Bizim çalışanımız değildir**, sistemi ayda birkaç kez kullanır, eğitim almamıştır.
- Örnek kişi: Leyla Hasanova, Xəzər Farma'nın fiyat sorumlusu.
- Masaüstü öncelikli. Telefonda listeleri görebilsin ve bekleyen listeyi onaylayabilsin; fiyat girişi telefonda zorunlu değildir.

## Görsel dil

- Dış kullanıcı ekranıdır: **bizim iç menümüz, modül adlarımız ve şirket içi bilgiler görünmez.** Sade üst çubuk: logo, distribütörün adı,
  dil seçimi, kullanıcı menüsü (ayarlar, şifre değiştir, çıkış).
- Ürünün mevcut diliyle uyumlu olsun: beyaz kartlar, yuvarlak köşe, ince kenarlık, simgeli alanlar. Ana renk **tema değişkenidir**; sabit
  lacivert ya da mor kullanma. Açık ve koyu tema.
- Listelerde: süzgeç kartı, tablo, sağ üstte birincil düğme. Sekme gerekirse hap biçimli sekme kartı.
- Türkçe çiz. Ekran 7 dilde çalışacak (tr, en, fr, es, zh, ar, ru): düğmelerde uzun metin payı bırak; Arapçada sağdan sola bozulmasın.
- Durum yalnız renkle anlatılmaz, yanında yazı da olur. Klavyeyle kullanılabilir olsun.

## Ekranların anlatması gereken kurallar

1. Distribütör **yalnız kendisinin ve kendi depolarının** listelerini görür.
2. İlk listeyi distribütör de bizim ekip de girebilir; sıra fark etmez. Distribütörün kendi girdiği liste **bizden onay beklemez**; "Yayımla" deyince geçerli olur. Bu yüzden yayımdan önce ne değiştiği açıkça gösterilir.
3. Listeyi **bizim ekip** girdiyse distribütörün onayına düşer. O onaylayana kadar eski liste kullanılır.
4. Liste, yenisi gelene kadar kullanılır; süresi dolsa da geçerli kalır. Ekran "süresi doldu, hâlâ kullanılıyor" diyebilmelidir.
5. Fiyat iki yoldan girilir: **tek tek ekrandan** ya da **Excel'le**. İkisi aynı denetim ekranına çıkar.
6. Bir satır bile hatalıysa **hiçbir şey yayımlanmaz**; bütün hatalı satırlar birlikte gösterilir.
7. Yayımlanan liste değiştirilemez. Yanlışsa **geri alınır** (neden yazılır) ve yeni liste girilir. Geri alınınca bir önceki liste geçerli olur.
   Gönderilmiş siparişler değişmez.
8. Terimler: **fiyat listesi, taslak, yayımla, geri al, onayla, reddet.** "Fatura", "sipariş onayı" gibi sözler kullanma.

## Alanlar

**Liste:** kimin için (distribütörün kendisi ya da bir deposu; zorunlu), para birimi (zorunlu, seçmeli; hazır değerle gelir), başlangıç tarihi (zorunlu, bugün ya da sonrası),
bitiş tarihi (isteğe bağlı), not (isteğe bağlı; yalnız distribütör görür).

**Para birimi:** distribütör listeden seçer. Hazır gelen değer son listesinin para birimidir, yoksa ülkesininki; ikisi de yoksa alan boştur.
Bir listede tek para birimi olur.

**Satır:** ürün kodu (bizim ürün kodumuz), distribütörün kendi ürün kodu (isteğe bağlı; yalnız Excel'den gelir, ekranda salt okunur), ürün adı (koddan kendiliğinden gelir), depo fiyatı, eczacı alış fiyatı, halka satış fiyatı, KDV %.
Üç fiyattan en az biri zorunlu, yazılan fiyat sıfırdan büyük. En çok 2.000 satır.

**Durumlar:** Taslak · Onayınızı bekliyor · Yürürlükte · İleri tarihli · Süresi doldu, kullanılıyor · Eski · Geri alındı.

## Çizilecek ekranlar

### A — Giriş sonrası ana ekran: "Fiyat listelerim"
- Üstte, varsa, dikkat çeken kutu: **"Onayınızı bekleyen 1 liste var"** ve "İncele" düğmesi.
- Şu an kullanılan listenin özeti: kimin için, para birimi, başlangıç tarihi, ürün sayısı.
- Tablo: kimin için, para birimi, başlangıç, bitiş, ürün sayısı, giren (siz / şirket), durum. Süzgeç: depo, durum, tarih.
- Birincil düğme "Yeni fiyat listesi". Seçenekler: boş liste, **son listeden kopyala** (önerilen), Excel yükle.

### B — Fiyat listesi girişi (taslak)
- Üstte liste alanları, altta düzenlenebilir satır tablosu: satır ekle, sil, ara, "yalnız hatalıları göster".
- Son listeden kopyalandıysa her satırda **eski fiyat** küçük harfle; değişen satır işaretli.
- Kaydedilmemiş değişiklik göstergesi ve sayfadan çıkarken uyarı (kendiliğinden kaydetme yok). Alt çubukta sabit: "Taslağı sil",
  "Kaydet", "Denetle", "Yayımla".

### C — Excel yükleme
- Şablon indir (son listenizle dolu ya da boş) → dosya seç → okuma sonucu.
- Hatalı satırlar satır numarası ve düz bir açıklamayla: "Satır 14: PRD-0098 kodlu ürün bulunamadı."
- Dosyadaki para birimi listeninkinden farklıysa hata: "Satır 8: para birimi USD, listeniz AZN."
- Dosyada isteğe bağlı "Sizin ürün kodunuz" sütunu. Bir kez iki kod birlikte yazılıp liste yayımlanınca eşleşme hatırlanır; sonraki dosyada
  yalnız distribütörün kodu yeter. Tanınmayan kod: "Satır 9: XF-300 kodunuz tanınmadı. Bizim ürün kodumuzu da yazın."
- Formül taşıyan hücre alınmaz: "D14 hücresinde formül var. Yerine değeri yazın."
- Hataları ekranda düzeltme ya da dosyayı yeniden yükleme.

### D — Denetim ve yayım onayı
- Özet: eklenen, çıkan, değişen, aynı kalan ürün sayısı. Değişenlerde eski fiyat → yeni fiyat ve fark %. Eskiden dolu olup boş bırakılan fiyat "kaldırıldı" diye gösterilir.
- **Çok sapan fiyat uyarısı** (eski fiyattan, **ayardaki eşikten** fazla farklı; bkz. H): yayımı durdurmaz, "Doğru, devam et" onayı ister. İlk listede eski fiyat
  yoktur, bu uyarı çıkmaz (deponun ilk listesi distribütörün listesiyle karşılaştırılır). Metin sabit sayı yazmaz, ayardaki değeri yazar: "3 ürünün fiyatı uyarı sınırını aştı (artış %{eşik}, düşüş %{düşüş sınırı})." Yanında "Eşiği
  değiştir" bağlantısı; eşik değişirse denetim yeniden yapılır.
- **Farklı para birimi onayı:** seçilen birim hazır gelenden farklıysa "Fiyatlar USD olarak yayımlanacak. Doğru mu?" → "Evet, USD" / "Geri dön".
  Bu durumda eski fiyatla fark yüzdesi gösterilmez.
- Son pencere: "Bu liste 1 Ocak 2027'den itibaren siparişlerde kullanılacak. Yayımlanan liste değiştirilemez." → "Yayımla" / "Vazgeç".
- Başarı hâli ve sistem ürünleri okuyamadığında çıkan hâl: "Şu an denetleyemiyoruz. Taslağınız kayıtlı, biraz sonra yeniden deneyin."

### E — Liste ayrıntısı
- Salt okunur başlık ve satırlar, ürün arama, Excel'e aktarma, kısa geçmiş (ne zaman girildi, yayımlandı, geri alındı).
- Yürürlükteki **kendi** listesinde "Geri al": neden zorunlu; sonucu anlatan metin ("12 Kasım listesi yeniden geçerli olur").
- Bizim ekip de hatalı bir listeyi, nedenini yazarak geri alabilir. Şirketin geri aldığı listede neden görünür, kişi adı görünmez ("Şirket tarafından geri alındı").

### F — Bizim girdiğimiz listeyi onaylama
- "Şirket sizin adınıza bir fiyat listesi girdi." Yürürlükteki listeye göre farklar (D'deki tablo).
- **"Onayla"** ve **"Reddet"** (neden zorunlu). Reddedilen liste bize döner ve distribütörün listelerinden kalkar; "Reddiniz iletildi" mesajı. Onaylanana kadar hangi listenin kullanıldığı yazılı.
- Telefonda da rahat kullanılmalı.

### G — E-postalar (4 kısa şablon; hatırlatma, birinciyle aynı şablondur)
1. Distribütöre: "Onayınızı bekleyen bir fiyat listesi var". Düğme portala götürür; **e-postanın içinden onay verilmez**, giriş gerekir.
2. Distribütöre (portal hesabı yoksa): "Adınıza yeni fiyat listesi yayımlandı". Bilgi amaçlı, düğme yok.
3. Bizim ekibe: "Xəzər Farma yeni fiyat listesi yayımladı". Başlangıç tarihi, değişen ürün sayısı, düğme.
4. Distribütöre: "Şirket, fiyat listenizi geri aldı". Başlangıç tarihi, düğme; neden portalda okunur.
- Hiçbir e-postada fiyat yazmaz.

### H — Ayarlar: "Fiyat uyarısı eşiği (%)"
- Kullanıcı menüsünden açılan küçük ekran ya da pencere; tek alan ve "Kaydet".
- Varsayılan **50**; tam sayı, en az 5, en çok 100. Uyarı tamamen kapatılamaz.
- Açıklama metni: "Yeni fiyat, son listenizdekinden bu orandan fazla yüksekse yayımdan önce sizi uyarırız. Düşüşte sınır aynıdır, ama en çok
  %50'dir. Yayımı durdurmaz." Örnek: 100 seçilirse fiyat iki katını aşınca ya da yarısının altına inince uyarı çıkar.
- Hâller: hiç değiştirilmemiş (50), kaydedildi, sınır dışı değer ("5 ile 100 arasında bir tam sayı yazın"), başka kullanıcı aynı anda değiştirdi.

### I — Ortak giriş (taslak; kurallar Auth sahibinin onayını bekliyor)
- Tedarikçi, distribütör ve müşteri portalları **aynı giriş tasarımını** kullanır; yalnız başlık ve karşılama metni değişir.
- **I1 Giriş:** e-posta, şifre, "Devam et". Hata hep aynıdır: "E-posta ya da şifre yanlış." Hesabın var olup olmadığı ya da kilitli olduğu
  söylenmez. Şifresini unutana: "Şirketteki ilgili kişiden yeni davet isteyin."
- **I2 E-posta kodu:** her girişte zorunlu, 6 hane; yeniden gönder (geri sayımlı); yanlış kod; süresi dolmuş kod.
- **I3 Şirket seçimi:** kişi birden çok şirketimizle çalışıyorsa giriş sonrası biri seçilir. Tek ise ekran hiç çıkmaz.
- **I4 Davetle ilk şifre:** davet bağlantısından gelir; yeni şifre ve tekrarı; süresi dolmuş ya da kullanılmış bağlantı hâli.
- **I5 Oturum doldu:** en çok 8 saat sonra yeniden giriş. Kaydedilmemiş fiyat girişi varsa kaybolacağı önceden, 10 dakika kala söylenir.
- **I6 Müşteri çeşidi:** şifresiz; yalnız e-posta ve kod. Telefonda çizilir.

### Her ekran için ayrıca
Boş hâl (ilk giriş, hiç liste yok: "İlk listenizi oluşturun" ve ürün kodları dolu Excel şablonunu indirme), yükleniyor, hata, yetkisi kaldırılmış hesap, 2.000 satırlık uzun liste.

## Demo verisi (uydurma)

- Distribütör: Xəzər Farma (Azerbaycan). Depoları: Bakı Mərkəz Deposu, Gəncə Deposu. Para birimi: AZN.
- Ürünler: PRD-0012 Örnek A 35 mg 60 tablet · PRD-0045 Örnek B 10 mg 30 tablet · PRD-0098 Örnek C 850 mg 60 tablet.
- Fiyatlar: PRD-0012 depo 11,20 · eczacı 12,80 · halka 16,00 · KDV %18. Yeni listede eczacı fiyatı 13,10.
- Tarihler: yürürlükteki liste 12 Kasım 2026, yeni liste 1 Ocak 2027.

## Çizme

- İskonto ve mal fazlası kuralları, iskontonun maliyetini kimin üstlendiği, siparişler, eczane ve temsilci adları, başka distribütörler:
  distribütör bunları **görmez**.
- Ana distribütör – alt distribütör ilişkisi: ikisi de ayrı hesaptır ve birbirinin listesini görmez. Hiçbir metin ötekinin varlığını söylemez.
- Yapay zekâ ajanının girişi: ekranı yoktur, ayrı bağlantıyla çalışır.
- Bizim ekibin iç ekranları.

## Seçenekli gösterilebilecek açık konular

- Reddedilen listede şirkete yazışma alanı olsun mu, yoksa tek neden kutusu yeter mi (öneri: tek kutu).

## Teslim

Tek HTML dosyası ya da ekran başına bir HTML; açık ve koyu tema; masaüstü 1440 px, ana ekran ve onay ekranı için ayrıca 390 px.
Ekran adları yukarıdaki harflerle (A…I) eşleşsin.
