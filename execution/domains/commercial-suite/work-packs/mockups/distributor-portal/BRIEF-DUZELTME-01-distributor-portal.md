# MOCKUP DÜZELTME VE EK — Distribütör portalı

> **Tarih:** 2026-12-25 · **Hazırlayan:** CT · **Düzeltilecek dosya:** `Distributor Fiyat Listesi (standalone).html` (ekran A–H).
> Bu belge tek başına yeterlidir. Tam kural metni gerekirse: `BRIEF-distributor-price-portal.md`.

Mevcut mockup doğru yönde; görsel dilini, yapısını ve üstteki "Mockup" denetim çubuğunu **koru**. Yalnız aşağıdakileri değiştir ve ekle.
Aynı tek HTML dosyasını güncelle.

## 1. Düzeltmeler

**1.1 Düşüş uyarısı (hata; D ve H).** Bugün artış ve düşüş aynı sınırı kullanıyor. Eşik 100 seçilince fiyat 12,80'den 3,00'e inse de uyarı
çıkmıyor. Doğru kural:
- Artışta sınır = ayardaki eşik. Düşüşte sınır = eşik ile 50'den **küçük olanı**. Tam sınırda uyarı çıkmaz, sınır aşılınca çıkar.
- Kodda: `over = f => f > 0 ? f*100 > S.thr + 1e-9 : -f*100 > Math.min(S.thr, 50) + 1e-9`

| Eşik | Değişim | Uyarı |
|---|---|---|
| 50 | 10,00 → 15,00 | yok (tam sınır) |
| 50 | 10,00 → 15,10 | var |
| 100 | 10,00 → 19,00 | yok |
| 100 | 10,00 → 4,00 | **var** |
| 30 | 10,00 → 6,90 | var |

**1.2 D'deki uyarı metni.** "3 ürünün fiyatı %50'den fazla değişti" yerine: "3 ürünün fiyatı uyarı sınırını aştı (artış %100, düşüş %50)."
Sayılar ayardan gelir.

**1.3 H'deki açıklama.** Yeni metin: "Yeni fiyat, son listenizdekinden bu orandan fazla yüksekse yayımdan önce sizi uyarırız. Düşüşte sınır
aynıdır, ama en çok %50'dir. Yayımı durdurmaz." Kaydedildi mesajı da iki sınırı söylesin. Eşik değiştirme penceresinde aynı metin.

**1.4 D'ye yeni hâl:** "Eşik 100, büyük düşüş" (yukarıdaki 10,00 → 4,00 örneği gibi).

## 2. Mevcut ekranlara eklenecekler

**2.1 Distribütörün kendi ürün kodu (C, B, E).** Distribütör kendi sisteminde ürüne başka kod veriyor, örneğin `XF-118`.
- Excel şablonunda isteğe bağlı sütun: "Sizin ürün kodunuz". Bizim ürün kodumuz yine vardır.
- İki kod bir kez birlikte yazılıp liste yayımlanınca eşleşme hatırlanır; sonraki dosyada yalnız kendi kodu yeter ve şablona hazır yazılır.
- B ve E'de, ürün kodunun altında küçük ve salt okunur: "Sizin kodunuz: XF-118". Kod yoksa hiçbir şey yazmaz. Ekrandan elle girilmez.
- E'deki arama bu kodla da bulsun.
- C'de yeni hata satırları: "Satır 9: XF-300 kodunuz tanınmadı. Bizim ürün kodumuzu da yazın." · "Satır 12: XF-118 kodunuz başka bir ürüne
  bağlı (PRD-0012)."

**2.2 C'ye yeni hâl: formüllü hücre.** "D14 hücresinde formül var. Yerine değeri yazın." Dosya alınmaz.

**2.3 Oturum uyarısı (B, C, D).** Giriş en çok 8 saat sürer. 10 dakika kala üstte uyarı: "Oturumunuz 10 dakika içinde kapanacak.
Değişikliklerinizi kaydedin." ve "Kaydet" düğmesi (kaydedilecek bir şey varsa).

## 3. Yeni ekran: I — Ortak giriş

> Giriş kuralları **taslaktır**, sistemin yetki sorumlusu henüz onaylamadı. Bu bölümü "Taslak" etiketiyle çiz.

Tedarikçi, distribütör ve müşteri portalları **aynı giriş tasarımını** kullanacak. Denetim çubuğuna bir seçim ekle: Distribütör / Tedarikçi /
Müşteri. Yalnız başlık ve karşılama metni değişsin. Üstte logo ve dil seçimi; iç menü yok.

| Kod | Ekran | İçerik ve hâller |
|---|---|---|
| I1 | Giriş | E-posta, şifre, "Devam et". Tek hata: "E-posta ya da şifre yanlış." Hesabın olmadığını ya da kilitli olduğunu **söyleme**. Altta: "Şifrenizi unuttuysanız şirketteki ilgili kişiden yeni davet isteyin." |
| I2 | E-posta kodu | Her girişte zorunlu, 6 hane. "Kodu yeniden gönder" (geri sayımlı). Hâller: yanlış kod, süresi dolmuş kod, yeni kod gönderildi |
| I3 | Şirket seçimi | Kişi birden çok şirketimizle çalışıyorsa çıkar; biri seçilir. Tek şirket varsa hiç görünmez |
| I4 | Davetle ilk şifre | Yeni şifre ve tekrarı, şifre kuralları. Hâller: şifreler farklı, bağlantının süresi dolmuş, bağlantı kullanılmış |
| I5 | Oturum doldu | "Güvenliğiniz için oturumunuz kapandı. Yeniden giriş yapın." |
| I6 | Müşteri çeşidi | Şifre yok: yalnız e-posta ve kod. Önce telefon (390 px) için çizilir |

Kullanıcı menüsündeki "Çıkış" I1'e, I2 sonrası "Devam et" A'ya gitsin. "Şifre değiştir" için: mevcut şifre, yeni şifre, tekrarı.

## 4. Çizme

- Ana distribütör – alt distribütör ilişkisi. İkisi ayrı hesaptır; hiçbir metin ötekinin varlığını ya da fiyatını söylemez.
- Yapay zekâ ajanının girişi: ekranı yoktur.
- Satış Excel'i ve stok ekranları: sonraki iş, kuralları henüz yazılmadı.
- İskonto, mal fazlası, maliyet, sipariş, eczane ve temsilci bilgisi.

## 5. Teslim ve denetim

Aynı HTML, ekran A–I; açık ve koyu tema; 1440 px ve 390 px; sağdan sola görünüm. Bitince şunları dene ve sonucunu yaz:
1. 1.1 tablosundaki beş satır doğru sonuç veriyor.
2. I1'de yanlış şifre, olmayan hesap ve kilitli hesap **aynı** metni gösteriyor.
3. Yeni ekranlar 390 px'te yatay kaymıyor; klavyeyle baştan sona kullanılabiliyor.
4. Eski hâllerin hepsi (A–H) hâlâ açılıyor.
