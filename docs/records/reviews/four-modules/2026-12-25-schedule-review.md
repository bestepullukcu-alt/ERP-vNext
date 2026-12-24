# Dört modül takvimi: bağımsız inceleme (25 Aralık 2026)

> İncelenen: `docs/roadmap/plans/four-modules-prerequisites-and-schedule-2026-12-25.md`, sha256 `426389d7…`. İnceleyen planı yazmadı.
> Yalnız git geçmişi, belgeler ve kod okundu; servis, test ve depo betiği koşulmadı. Hesaplar ayrı bir Python betiğiyle yapıldı.
> Öneridir; onay ya da kod izni değildir. **[Ö]** ölçüldü, **[T]** tahmin ya da çıkarım.
> Kısaltmalar plandakiyle aynı: Ç Çalışan, İ İzin, T Toplantı, Z Zaman Çizelgesi, Ö ön koşul.

## Kısa cevap

- **Sonuç: KOŞULLU.** Plan kendi varsayımlarıyla doğru hesaplanmış, ama "hepsi sığmaz" kesin bir sonuç değil. Günde 8 saat ve yarım hafta sonu
  varsayımından doğuyor. Sahip gece ve hafta sonu çalışmaya izin verdi.
- **Hepsi, iki hat günde 12 saat çalışır ve işler plan saatinin %80'inde biterse 6 Ocak'ta biter.** Olasılığı yine de düşük; payı yok.
- **Asıl sınır iki hatta ajan saati, ondan önce de onaylardır.** Onaylar 28 Aralık yerine 31 Aralık'ta gelirse bitiş üç gün kayar.
- **Daraltılmış plan sahibin sözüyle uyuşmuyor.** Çalışan'da onay ve aktifleşme yok; Toplantı'nın kendi taslağının "inmez" dediği beş iş de indirilmiş.
- **Tek öneri: B'yi hedefle.** Çalışan'ın tam akışı, Toplantı'nın A katmanının tamamı, İzin'in ekranları (deneme verisiyle), Zaman K1–K3.
  A'nın kalan işleri B'nin arkasına dizilir; yer kalırsa yapılır.

## 1. Gerçek hız

### 1.1 Eylül: aynı türden işler, eski ve daha hafif kabul düzeni [Ö]

| İş | Başlangıç ve bitiş | Takvim süresi | Büyük gece boşluğu çıkınca | Dosya (dilim toplamı) |
|---|---|---|---|---|
| Zaman Çizelgesi, 5 dilim (T1a…T3) | 29 Eyl 12:35 → 30 Eyl 20:42 | 32,1 saat | 20,6 saat | 403 |
| Toplantı, 11 dilim | 11 Eyl 12:13 → 13 Eyl 00:15 | 36 saat | 24,8 saat | 393 |

- Zaman Çizelgesi'nde ilk teslimler önceki commit'ten 1,8–2,5 saat sonra geldi; düzeltmeler 0,7–3,5 saat daha sürdü (gece hariç).
- Zaman Çizelgesi ana dala 1 Ekim 13:20'de, son düzeltmeden 16,6 saat sonra girdi. Toplantı 17 Eylül'de girdi: yaklaşık 4,5 gün.
- Sonradan ek düzeltme gerekti: Zaman Çizelgesi sağlamlaştırması 1–2 Ekim'de, sürüm denetimleri 4 Ekim'de. Yani ilk "bitti" son hâl değildi.

### 1.2 Kasım sonu ve Aralık: bugünkü kabul düzeni

**Kodun yazılması hızlı** [Ö]:

| Dilim | Başlatma → ilk kod commit'i | Dosya |
|---|---|---|
| MOD-0021-FU03 DL-1, DL-2, DL-3, DL-4 | 0,9 · 1,2 · 0,8 · 1,0 saat | 21 · 19 · 11 · 17 |
| MOD-0033-FU03, FU04 | 0,7 · 1,9 saat | 10 · 10 |
| MOD-0360-FU02 DL-1 | kod 0,7, testler 1,0 saat | 67 (iki commit toplamı) |
| MOD-0023-FU06 DL-1 ve DL-2 (yan yana) | paket onayından sonra 0,7 ve 0,8 saat; birlikte kabul ve birleşme 4,5 saat | 7 ve 15 |
| MOD-0023-FU06 DL-3 | en çok 7,6 saat; son düzeltme dört gün sonra | 15 |

**Kabul yavaş** [Ö]. Başlatmadan kabule 12 dilim: 1,4 · 2,2 · 3,3 · 4,1 · 10,6 · 20,1 · 20,3 · 22,3 · 63,2 · 63,5 · 97,9 · 99,3 saat.
**Ortanca 20 saat.** (4,1 ve son iki değerde başlatma anı, yanındaki kayıttan alındı.) Aradaki fark çoğunlukla gece, hafta sonu ve bekleme.

- Yeşil kabul koşusunun ortancası 25 dakika; en uzunu 92 dakika. Neredeyse her dilimde birden çok koşu var.
- **Makine yükü gerçek bir engel:** MOD-0220-FU01 DL-1'in dört koşusu yük yüzünden boşa gitti; beşinci koşu geçti. MOD-0021-FU03 DL-3'te de yük 31'de iki
  zaman testi düştü.
- 1 Kasım'dan beri kod ve test commit'lerinin %10'u gece (22–08), %7'si hafta sonu atılmış. Gece ve hafta sonu tam çalışma **denenmiş bir düzen değil**.

### 1.3 Ana dala girme [Ö]

1 Kasım'dan beri en az beş kod dosyası taşıyan 69 birleştirmede, son commit'ten birleşmeye ortanca 2,4 saat, dörtte biri 22 saatten uzun. İlk kod
commit'inden birleşmeye ortanca 22,8 saat, dörtte biri 98 saatten uzun. Cumartesi birleştirme hiç yok; Pazar yalnız 1 Kasım. Planın bu sözü doğru.

### 1.4 Tahminle karşılaştırma

**Doğrudan tahmin/gerçek çifti bulunamadı:** incelenen kayıtların hiçbirinde eski dilimler için önceden yazılmış saat yok. Yalnız dolaylı oran çıkıyor:

| | Dosya başına saat |
|---|---|
| Çalışan paketinin tahmini (DL-1…DL-6, DL-8, DL-9; 299 dosya) | 0,18 [T] |
| İzin paketinin tahmini | yaklaşık 0,16 [T] |
| Zaman Çizelgesi, Eylül, düzeltmeler dahil | 0,05 [Ö] |
| Toplantı, Eylül | 0,06 [Ö] |
| MOD-0290-FU07 DL-1, Aralık, kabul dahil | 0,07 [Ö] |
| MOD-0021-FU03 DL-2, Aralık, kabul dahil | 0,17 [Ö] |

Büyük dilimler tahminin üçte biri ile yarısı arasında, küçük ama ağır kanıtlı dilim ise tahmin kadar sürmüş. Çalışan DL-4, DL-5 ve Ö-1 ikinci türe
yakındır (yarış, yarıda kalma, üç servis). Hesapta **çarpan 0,6 iyi, 0,8 orta, 1,0 temkinli** alındı [T]. 0,4 kullanılmadı: Eylül'ün kabulü daha hafifti.

**Commit zamanı neyi göstermez:** işin ne zaman başladığını, ajanın boş beklediği süreyi, aynı anda yürüyen başka işi, atılan denemeleri, sahibin harcadığı
zamanı. Toplu atılan commit'ler işi olduğundan kısa gösterir. Önceki commit'ten sayılan süre de kesin değildir: iş ondan önce başlamış olabilir.

## 2. Varsayımların sınanması

**Hesabın doğrulanması [Ö]:** planın bağları ve çakışma kuralı yeniden kuruldu. Bütün iş 268,3 saat ve 18 Ocak (planda 268,65 ve 17 Ocak); daraltılmış plan
119,2 saat ve 6 Ocak (planda 119,40 ve 6 Ocak). Fark yuvarlama ve sıralamadan; hesap güvenilir.

**Bütün iş, plan saatleri aynen (çarpan 1,0), izinler başlangıçta hazır, 1 Ocak tatil:**

| Hat | Günlük saat | 28 Aralık, yarım hafta sonu | 28 Aralık, tam hafta sonu | 27 Aralık | 26 Aralık |
|---|---|---|---|---|---|
| 2 | 8 | 18 Ocak | 15 Ocak | 14 Ocak | 13 Ocak |
| 2 | 10 | 13 Ocak | 11 Ocak | 10 Ocak | 9 Ocak |
| 2 | 12 | 11 Ocak | 9 Ocak | 8 Ocak | **7 Ocak** |
| 2 | 14 | 8 Ocak | **7 Ocak** | **6 Ocak** | **5 Ocak** |
| 3 | 10 | 8 Ocak | **7 Ocak** | **6 Ocak** | **5 Ocak** |
| 3 | 12 | **6 Ocak** | **6 Ocak** | **5 Ocak** | **4 Ocak** |

**Daha gerçekçi başlangıç:** kod 27 Aralık'ta, eksik paketler 29 Aralık'ta, hesap bağı (Ö-7) 4 Ocak'ta hazır; hafta sonu tam, 1 Ocak tatil:

| Çarpan | 2 hat, 10 saat | 2 hat, 12 saat | 2 hat, 14 saat | 3 hat, 10 saat | 3 hat, 12 saat |
|---|---|---|---|---|---|
| 1,0 | 10 Ocak | 8 Ocak | 7 Ocak | 7 Ocak | 7 Ocak |
| 0,8 | 8 Ocak | 6 Ocak | 5 Ocak | 6 Ocak | 5 Ocak |
| 0,6 | 6 Ocak | 4 Ocak | 4 Ocak | 5 Ocak | 4 Ocak |

### Hepsinin 7 Ocak'ta bitmesi için birlikte gerekenler

1. İki hat, 1 Ocak dışında her gün **en az 12 saat** gerçekten çalışır (gece ve hafta sonu dahil).
2. Ç DL-1 ve S28 27 Aralık'ta başlar: Çalışan sürüm 6'nın onayı o gün yazılır.
3. Bütün eksik paketler (Ö-1, Ö-3, Ö-4, Ö-8, Ö-10, P-5, Toplantı eki, Zaman eki, İzin sürüm 16) 29 Aralık'ta incelenmiş ve onaylı olur.
4. Kimlik tarafı Ö-7'yi en geç 4 Ocak'ta verir. 6 Ocak'ta verirse iki gün pay erir, 8 Ocak'ta verirse iş 8 Ocak'a kayar (çarpan 0,6'da bile).
5. İşler plan saatinin en çok %80'inde biter. Plan saati aynen tutarsa 14 saat ya da üçüncü hat gerekir.
6. Windows çalışır durumda ve ölçülmüş olur; kabul koşuları yük yüzünden tekrarlanmaz.

Bu durumda bile birleştirme, ortak deneme ve canlıya çıkış için yalnız 7–8 Ocak kalır.

### Sınırlayıcı olan ne

| Aday | Bulgu |
|---|---|
| **Ajan saati** | İki hatta birinci sınır: 268 saat, 12 saatlik günle bile 11 günden çok |
| **Onaylar** | Koddan önceki sınır. Çalışan dahil bütün onaylar 28 → 31 Aralık kayarsa (2 hat, 12 saat) bitiş çarpan 1,0'da 8 → 11, 0,8'de 6 → 9 Ocak olur |
| Zincir | 75,4 saat; 12 saatlik günle 6,3 gün. Üç hatta sınır olur, iki hatta değil |
| Ana dala alma | Kod yazmayı durdurmaz (§6.1), ama 7–8 Ocak'ın tek kapısıdır; hafta sonuna kalırsa geçmişe göre yapılmaz |
| Bilgisayar | Mac 8 GB: iki kabul koşusu yan yana güvenilir değil. Windows hazır olmadan 12 saatlik iki hat varsayılamaz |
| **Platform çakışması** | Platform'a yalnız tek hat yazabilirse bütün iş 12 saatlik günle çarpan 1,0'da 13 Ocak, 0,6'da 7 Ocak |

**Üçüncü hat önerilmez.** Kağıtta 1–3 gün kazandırıyor, ama işletim kartı (S-117) en çok iki paralel işçiye izin veriyor. Sahip istisna verse bile iki hat
birden Platform'a yazar ve bilgisayar yükü ölçülmedi. Windows ölçümü iyi çıkarsa 30 Aralık'ta yeniden sorulabilir.

## 3. Zincir kısaltılabilir mi

| Bağ | Türü | Kanıt | Kısalır mı |
|---|---|---|---|
| Ç DL-1 → DL-2 | Kod bağı | Model, işlem birimi, deneme aracı DL-1'de | Hayır |
| Ç DL-2 → DL-3 | Ortak dosya ve küçük kod bağı | Paket: "aynı anda yazılmaz ya da ortak dosyalar tek hatta kalır" | Pratikte hayır |
| Ö-3, Ö-4a, Ö-5 → Ç DL-3 | **Yalnız kabul bağı** | Paket: "Yazım Ö-4a'yı ve Ö-5'i beklemeden sahte sunucuyla başlar; kabul bekler" | **Evet** |
| Ö-1, Ö-2, Ö-3 → Ç DL-4 | Sözleşme bağı | Çağrılan uçlar başka serviste. FU06 paketi sözleşmeyi yazıyor, ama A-17 yeni sürüm istiyor | Evet, sözleşme dondurulursa [T] |
| Ö-4b, Ö-10 → Ç DL-5 | Sözleşme bağı | İstemciler DL-5'te yeni; işlem anahtarı kuralı pakette yazılı | Evet, aynı koşulla [T] |
| Ç DL-4 → DL-5 → DL-6 | Kod bağı | Karar ve istihdam kaydı sırayla doğuyor | Hayır |
| Ç DL-6 → DL-8 | Kod bağı | `EmployeeExternalOperation` ve "tek iş" kuralı DL-6'da | Hayır |
| Ç DL-6 → Ö-4c | Kod bağı | DL-6'nın sorgusunu çağırır | Hayır |
| Ç DL-8 → DL-9 | **Yarı yarıya** | `/me` bağ ister; kimlikle okuma ve liste `EmploymentRecord` ile DL-6'daki belirteç kabulüne dayanır | Kısmen [T] |
| Ç DL-9 → İ DL-4, DL-16 | **Kabul bağı** | İzin tek arayüzden okuyor; alanlar iki pakette yazılı. Paket bugün "kabul" için gerçek uç istiyor | Evet, sahte sunucuyla |

**Kazanç küçük.** Hepsi uygulanıp 3 küçük birleştirme denemesi eklenince zincir 75,4'ten 68,3 saate iner. İki hatta bitiş tarihi **değişmez**, hatta 10 saatlik
günde bir gün uzar; çünkü sınır ajan saatidir. Üç hatta en çok iki gün kazandırır. Asıl yararı başka: Ö onayları gecikirse hat boş kalmaz. Bu yüzden
Ç DL-3 ve DL-4 sahteyle yazılabilir diye iş metnine konmalı; "kabul edildi" sayılmaz.

## 4. Daraltılmış plan sahibin sözüyle uyumlu mu

**Hayır.**

1. **Çalışan:** sahip onay ve aktifleşmeyi istiyor. Plan yalnız taslak veriyor; 10 Ocak'ta aktif çalışan olmaz.
2. **Toplantı:** sahip için kritik. Kendi taslağı OC-01, OC-02'nin düğmeleri, OC-04, OC-14a ve OC-13'ün boş tutanak kuralı için "inmez" diyor. Plan bunları indiriyor
   ve ilk dördünü açıkça söylüyor; **OC-13'ü söylemiyor**. Bedeli gerçek: sonradan eklenen kişiye davet gitmez; boş tutanak iki tıkla toplantıyı geri dönüşsüz
   kapatır; "Düzelt" düğmesi düzeltmeden "düzeltildi" der. İndirilmeleri doğru değil.
   Beş iş 25,75 saattir; daraltılmış plana eklenince iki hat, 12 saatle 3 Ocak'a sığar.
3. **Geçici çalışan kaynağı:** `leave-interim-employee-source-draft-2026-12-25.md` (sha256 `29fbb7a8…`) okundu. **Yazarın "şimdi yapılmasın" önerisine katılıyorum.**
   - Planın 3–5 saati eksik. Yeni dilim 3,5–5,5, aktarma 2,5–4; net 5,5–9 saat. Bu saatler de tahmindir.
   - Eşitlemenin (DL-16) ve kart kuralının (O-12) öne çekilmesi gerektiği pakete uyuyor: İzin'in listeleri kopyadan okunuyor, gerçek talep nerede başlarsa kural orada gerekir.
   - Yeni dilim DL-15'i bekliyor. Planın gün tablosu ise kaynağı DL-15 ile aynı günlerde bitiriyor; kaynak zincirin sonuna geçer.
   - Kiracı ayrımı açısından tehlike görülmedi. Asıl risk hak verisidir: danışman, açık kalmış atama, çift hesap; aktarmada eşleşmeyen tek kişi bütün geçişi bekletir.
   - Arayüz, eşitleme ve ekranlar kalır; bağdaştırıcı, anahtar tablosu ve aktarma atılır. Yani işin çoğu geçicidir.
   - Çekince: "aktarma riski düşük" sözü bugünkü az veriyle geçerli; kişi sayısı ölçülmedi.
   - Tek geçerli neden, 10 Ocak'ta gerçek izin istemenin şart olmasıdır. Sahibin aktarılan sözünde böyle bir şart yok.

Aşağıdaki üç senaryo bu yüzden **geçici kaynaksız** kuruldu.

## 5. Üç senaryo

Bitiş tarihleri: 2 hat, 12 saat, hafta sonu tam, başlangıç 27 Aralık, eksik paketler 29 Aralık. Sağdaki yüzde bir rastgele denemenin sonucudur (300–400 koşu;
çarpan 0,45–1,1, en olası 0,7; onaylar 28–31 Aralık; Ö-7 2–10 Ocak; dilim başına yarım saat kabul). **Girdileri tahmindir; yalnız sıralama için kullanılmalı.**

| | A: hepsi | B: çekirdek ve Toplantı A | C: daraltılmış, düzeltilmiş |
|---|---|---|---|
| Çalışan | DL-1…DL-9 | DL-1…DL-6: taslak, onay, numara, işe başlama günü aktifleşme. **Yok:** Görev Merkezi kartı (onay kendi sayfasında), hesap bağı | DL-1…DL-3: yalnız taslak |
| İzin | Bütün ekranlar ve **gerçek kullanım** (DL-4, DL-16, e-posta) | Bütün ekranlar, onay ve bakiye **deneme verisiyle**. Canlıda izin istenmez | B ile aynı |
| Toplantı | A katmanının tamamı | A katmanının tamamı | S28, OC-03 ve "inmez" işler (OC-01, 02, 04, 13, 14a). **Yok:** Meet düğmesi, devam toplantısı kişileri, saat değişince yeniden sorma |
| Zaman | K1–K8 | K1–K3 | Bugünkü ekranlar, kurulum ve deneme |
| Plan saati | 268 | 228 | 140 |
| Bitiş, çarpan 1,0 / 0,8 / 0,6 | 8 / 6 / 4 Ocak | 6 / 5 / 3 Ocak | 3 / 2 Ocak / 31 Aralık |
| 6 Ocak'a yetişme, 10 / 12 saat | %1 / %12 | %25 / %56 | %99 / %100 |
| **Olasılık hissi** | **Düşük** | **Orta** | **Yüksek** |
| Neden | Altı koşulun hepsi birden ister; payı yok; Ö-7 başka ekipte | Ö-7'yi beklemez; onaylar 30 Aralık'a kadar gelirse ve hızımız plan saatinin altındaysa olur | Zincir kısa, dış bağımlılık az. Yüzdeler onayların geldiğini varsayar; gerçek belirsizlik oradadır |

**B'nin koşulları:** iki hat günde 12 saat; Çalışan sürüm 6 onayı 27 Aralık; Ö-1, Ö-3, Ö-4, Ö-10 ve Toplantı eki en geç 30 Aralık'ta onaylı; Toplantı'nın
bekleyen kararları 26–27 Aralık'ta verilmiş; Windows ölçülmüş. İlk aktif çalışandan önce Ö-4c bitmiş olmalı (B'ye dahil).

**İzin'in gerçek açılışı** B ve C'de Çalışan DL-8, DL-9 ve Ö-7'den sonradır. 10 Ocak'tan açılışa kadar izinler bugünkü yolla tutulur; İK açılışta kalan günü girer.

### Tek öneri

**B'ye söz ver, işleri A'ya devam edebilecek sırayla diz.** Sıra:

1. Hat 1: Ç DL-1 → DL-2; ardından DL-3…DL-6, her biri kendi Ö'süyle.
2. Hat 2: S28-P1…P4, sonra Ö-1 taşıma, Ö-3, Ö-4 ve Toplantı A. İzin dilimleri aralara girer.
3. B bitince sırayla: Ç DL-8, DL-9, İ DL-4, DL-16, Ç DL-7, İ DL-9, K4–K8.

Yer daralırsa önce Zaman K1–K3, sonra İzin'in ekranları (DL-13…DL-15), sonra Toplantı taslağının kendi iniş sırası iner. S28 ve "inmez" işler inmez.

### Karar noktası: ilk iki kod günü

**Ölçü:** `oran = başlatmadan kabule geçen hat saati ÷ planın gerçekçi saati`. Uyku ve onay bekleyişi ayrı yazılır, orana girmez. Ölçülecek işler:
Ç DL-1 (plan 11,7 saat), S28-P1 (5) ve S28-P2 (5).

Kod 27 Aralık'ta başlarsa ölçüm **28 Aralık akşamı**, kesin karar **30 Aralık akşamı** verilir. Başlangıç kayarsa iki gün de aynı kadar kayar.

| Görülen | Karar |
|---|---|
| 28 Aralık: üç iş kabul edilmiş, oran **0,6 ya da altı**; 29 Aralık'ta eksik paketlerin hepsi onaylı; Ö-7 için 4 Ocak ya da öncesi yazılı söz var | A açık kalır |
| Oran **0,6–1,0** ya da A'nın öteki koşullarından biri eksik | **B** |
| Oran **1,0'ın üstünde**; ya da Ç DL-1 29 Aralık öğlen hâlâ kabul edilmemiş; ya da 30 Aralık akşamı Ö-1, Ö-3 ve Ö-4 onaylı değil; ya da hat başına gerçek çalışma 10 saatin altında | **C**; Çalışan'ın onay akışının kayacağı sahibe o gün söylenir |

## 6. Hatalar, eksik izinler, çelişkiler

### 6.1 Onay satırı ana dalda olmalı mı (S-115)

**Geçerli olan S-115: satır CT dalında yeter.** Tek istisna İzin paketidir.

| Kaynak | Ne diyor |
|---|---|
| `AGENTS.md` | Paket `approved` ya da `ready-for-dev` olmalı. Satırın hangi dalda durduğunu yazmıyor |
| `.antigravity/rules/module-pack-standard.md` §16 | Dağıtımdan önce **geçerli** onay satırı; ana dal şartı yok |
| `execution/approvals/POLICY-BRANCH-START.md` | Dağıtım kapısı satırı CT'nin dalından okur; ana dalda ölçülen, birleştiren ikinci kişidir |
| `scripts/prompt_gate.py` | `pa.evaluate(…, deferred=True)`: dal okuması. Kod kuralla aynı |
| **İzin paketi**, Teslim dilimleri | "Every slice needs this version's approval row **on origin/main**" |
| Ç DL-1 iş metni v0.4 | CT, paket sürümünün ve inceleme kayıtlarının ana dala girdiğini doğrular |

- Yetki sırasında paket üsttedir; bu yüzden **İzin'de sıkı kural gerçekten geçerlidir**, araç geçse bile. Sürüm 16'da cümle S-115'e göre düzeltilmeli. Düzeltilmezse
  İzin kodu bir birleştirme bekler.
- Çalışan paketinde böyle bir şart bulunmadı. İş metnindeki cümle düzeltilmeli.
- Planın "defter de bekliyor" sözü yalnız kısmen doğru: defterin gece sonu tablosu Çalışan için bir birleştirme iznini "bekleyen" sayıyor. Defterin kuralı ise yalnız iş "bitti"
  denmeden ana dala girmesidir. Defter kural kaynağı değildir; o satır da güncellenmeli.
- Kuyruk kayıt satırları yalnız ana daldan okunur. Çalışan, İzin ve Toplantı kuyrukları orada kayıtlı [Ö]; engel yok.

### 6.2 İkinci kişi paket onayında da gerekebilir

Planın "paket onayı ikinci kişiyi beklemeyebilir" sözü eksik. **Birleştirmeyi** beklemez, ama yüksek riskli pakette onaylayan, satırı yazandan başka kişi olmak
zorunda; araç aynı kişiyi reddeder. Dört modülün geçmişteki altı onay satırının hepsinde iki ayrı kişi var [Ö]. Sahip kendi hesabıyla yazılmış paketi tek başına
onaylayamaz. Kimin yazan, kimin onaylayan olacağı **26 Aralık'ta** belirlenmeli; yoksa bütün senaryolar ilk gün durur. Satırı yazan, birleştirme isteğini
de açan kişi olmalı; birleştiren de ondan başkası.

### 6.3 Öteki bulgular

| No | Önem | Bulgu |
|---|---|---|
| 1 | Yüksek | "Hepsi sığmıyor" sözü koşulsuz yazılmış. 8 saat, yarım hafta sonu ve 28 Aralık varsayımı ölçüm değil; duyarlılık tablosu 10 saatte duruyor, tam hafta sonunu ve erken başlangıcı göstermiyor |
| 2 | Yüksek | Orta bir seçenek yok: "hepsi" ile sahibin iki isteğini de düşüren plan arasında seçim bırakılmış |
| 3 | Yüksek | OC-13'ün "inmez" kısmı indirilmiş ama yazılmamış |
| 4 | Yüksek | Geçici kaynak 3–5 saat ve bağsız sayılmış; doğrusu §4 |
| 5 | Orta | Önerilen günlerde P-5 kartı ve Ö-1 taşıma 29 Aralık'ta; aynı plan eksik paketlerin 29–31 Aralık'ta hazır olacağını söylüyor. İkisi birlikte ancak ilk günde tutar |
| 6 | Orta | Önerilen günlerde İzin 29 Aralık'ta başlıyor. Sürüm 16 yazılmadı; iki karar, inceleme ve onay hafta sonuna sığmalı |
| 7 | Orta | "Hiçbir süre gerçek işle ölçülmedi" doğru, ama git geçmişinde benzer işlerin süresi vardı ve İzin paketi bunu kullanıyor. Plan yararlanmamış |
| 8 | Orta | İki paket tahmini "en az üç derleme-test-düzeltme turu" ya da "bir düzeltme turu"nu zaten içeriyor. %30 yalnız bağımsız inceleme için düşünülmeli; bir kısmı iki kez sayılmış olabilir |
| 9 | Orta | Kabul koşuları ve yük yüzünden tekrar, saatlerde ayrı görünmüyor. Bu yönde plan iyimser |
| 10 | Orta | Üçüncü hattın S-117'deki iki işçi sınırına takıldığı yazılmamış |
| 11 | Düşük | FU06 taşıması: dalın değiştirdiği 41 dosyaya, ortak atadan beri ana dalda dokunan commit bulunmadı [Ö]. Taşımanın 2–4 saati üst sınıra yakın olabilir |
| 12 | Düşük | FU06 kimlik çakışması doğru: ana daldaki karar kaydı aynı numarayı başka işe veriyor. MOD-0024-WC1 için onay satırı olmadığı da doğru |

**Eksik ya da açıkça istenmesi gereken izinler:** paketlerin yazanı ve onaylayanı; gece ve hafta sonu çalışmanın kod hattı için de geçerli olduğu; CT dalını
gönderme izni (Windows başka türlü göremez); Windows kurulumları; deneme deposundaki onay motoru dalını gönderme; Ö-7 için tarih.

## 7. Doğrulanmayanlar

- Windows'un hızı, bugünkü birleştirme istekleri ve canlı ortam ölçülmedi. Aynı anda 12 saat çalışan iki hattın sürdürülebildiğine dair kayıt bulunmadı.
- 0,6–1,0 çarpanı dolaylı bir orandan geldi; Çalışan'ın üç servisli işleri için emsal az.
- Paketlerin ve taslakların içerik doğruluğu burada yeniden incelenmedi; yalnız bağlar, saatler ve onay kuralı okundu.
- Senaryo yüzdeleri modelin sonucudur, gözlem değildir.
