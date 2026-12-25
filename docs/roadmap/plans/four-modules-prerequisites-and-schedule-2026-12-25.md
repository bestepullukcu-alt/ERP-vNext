# Dört modül: izinler, ön koşullar ve gün gün iş sırası (10 Ocak 2027)

> **Sürüm 6, 2026-12-25. Plan; onay değil.** Kod, başka modüle dokunma, push, birleştirme ya da canlıya çıkış izni vermez.
> Kod ve belgeler okundu; servis, test ve ekran çalıştırılmadı. **Bütün saatler tahmindir.** Ölçülen yerde "ölçüldü" yazar.
> Kısaltma: Ç = Çalışan (MOD-0251), İ = İzin (MOD-0280-FU02), T = Toplantı (MOD-0357), Z = Zaman Çizelgesi (MOD-0280-FU01), Ö ve P = ön koşul.
> **Sahip B2'yi seçti (25 Aralık).** Bu söz hiçbir paketin «onayla»sı, kod, push ya da başka modül izni değildir (`four-modules-2027-01-10-work-ledger.md`, "Sahip kararları").
> Yeni saatler ve MOD-0033-FU05 satırı bu sürümde girdi. Bu sürüm incelenmedi. Değişenler §8'de.

## Kısa cevap

**Kod 6 Ocak'ta biter; 240 saatten 18,20 saat pay kalır.** Koşulu: her onay ve FU05 gününde gelir, iki hat günde 12 saat çalışır.

| Modül | 10 Ocak'ta |
|---|---|
| Çalışan | Taslak, onay, numara, işe başlama günü aktifleşme. Hesap bağı yok |
| İzin | **Ekranı yok;** sunumda etiketli prototip. Kod 11 Ocak'tan sonra |
| Toplantı | A katmanının tamamı |
| Zaman Çizelgesi | K0–K9 |

| Ölçü | Değer |
|---|---|
| Plan saati | **221,80** (sığan 240) |
| Günde 12 saat | **6 Ocak**; 7 Ocak birleştirme, 8 Ocak Cuma canlıya çıkış, 9–10 Ocak veri girişi ve deneme |
| Günde 11 saat | 7 Ocak; her şey bir gün kayar |
| Yetişme hissi (tahmin) | Orta; FU05'e bağlı |

- **Yeni dış bağ: MOD-0033-FU05.** Kimlik tarafı yazar; kodu **en geç 4 Ocak akşamı** ana dalda olmalı. Bir gün geç gelirse kod 7 Ocak'ta biter. Karar noktası **31 Aralık akşamı** (§3.5).
- **Saat payı gün payı değildir.** Asıl sınır zincirdir: 5 Ocak'ta zincirin hattında yaklaşık 4,8 saat, son iş Ö-4c'de 2,55 saat boşluk vardır. Bütün onaylar bir gün kayarsa 7 Oca, iki gün kayarsa 8 Ocak'ta biter.
- **En ağır tek onay FU06'nındır:** arkasında 85,90 saatlik iş bekler ve bir gün bile gecikmeye yer yok (§3.3).
- **Çalışan sürüm 7:** tam metin yazıldı, incelemesi UYGUN; +4,5–7,75 saat bu sayıların içindedir. «onayla» DL-3'ü beklemeden istenir (§3.7).
- **Açık söylenmeli:** sahip "dört modül de bitsin" demişti; B2'de İzin bitmez. İzin'in 36,50 plan saatlik ilk kodu 11 Ocak'tan sonradır. Gerçek izin için ayrıca DL-4, DL-16 ve Ö-7 gerekir.
- **Yan yana yazma:** Platform'da yan yana 22,30 saat var; **listelerde** aynı satıra yazan çift yok. Bu bir kod ölçümü değildir (§3.4).
- **Pay önce zinciri korur.** Gerçekten kalırsa ve İzin sürüm 16 onaylıysa İzin DL-1 ve DL-2 başlar.
- 7–10 Ocak adımları: `four-modules-go-live-and-data-entry-2027-01.md`.

## Sahibin sözleri

Uzun izin metinleri `four-modules-prereq-drafts/owner-permissions-xmc001.md` dosyasındadır; sahip oradaki sözü kopyalar. Kapanış incelemesindeki eksikler düzeltildi;
düzeltilmiş metin ayrıca incelenmedi. Aşağıda **her satır tek sözdür**; toplu yanıt yoktur.

### Yanıtlananlar (25 Aralık)

| Soru ya da söz | Yanıt | Kalan |
|---|---|---|
| "10 Ocak'ta İzin'in deneme verisiyle çalıştığını göstermek şart mı?" | **Yanıtlandı: hayır, prototip yeter.** Plan B2'dir | — |
| Çalışan paketi sürüm 6 (`c6cfa1f8`) | Sahip onayladı | **Onay satırı ve kod ikinci kişinin onayını bekler** |
| «Ö-6»: üç izin kataloğa girsin, hiçbir role kendiliğinden verilmesin | Evet | — |
| Gece ve hafta sonu kod yazılabilsin; Windows kurulsun | Evet | Windows'ta ölçüm yapılmadı |
| CT dalı GitHub'a gönderilsin | Evet, yalnız bu dal | PR, birleştirme ve öteki dallar değil. Dal bugün gönderildi |

### 26 Aralık'ta gereken

| Kim | Söz | Gelmezse |
|---|---|---|
| **İkinci kişi** | Çalışan paketi sürüm 6: «onayla». Yazan ile onaylayan ayrı iki kişi olmalı; araç aynı kişiyi reddeder | Ç DL-1, Ö-5, Ö-6 ve Ö-9 başlamaz; en uzun zincir kayar |

**27 Aralık sabahı beş söz daha gerekir** (aşağıda ilk beş satır): ikinci hat Ö-6'yı yaklaşık 2,6 saatte bitirir, sonra Ö-9 sözünü bekler. Sabah yanıt verilemeyecekse beşi 26 Aralık'ta istenir;
yine her biri ayrı yanıtlanır.

### 27–29 Aralık'ta gerekenler

| En geç | Söz | Gelmezse |
|---|---|---|
| 27 Aralık sabahı | «Ö-9: evet.» Menü artık "arama" iznine bakar; yalnız "görme" izni olan menüyü görmez | Ç DL-2 bekler |
| 27 Aralık sabahı | «Ö-5: evet.» Kiracının saat dilimini okuyan iç uç | Ç DL-3'ün kabulü bekler |
| 27 Aralık sabahı | Toplantı S28 iş metinleri: «onayla» | İkinci hat öğleden sonra boş kalır |
| 27 Aralık sabahı | «Ö-1b: evet.» İki belge yeni dala alınsın; yalnız yerel | FU06'nın yeni sürümü pakete işlenemez; bitiş 7 Ocak'a kayar |
| 27 Aralık sabahı | «Ö-1c: evet.» FU06 numarası gizli içerikte kalsın | Aynı |
| 27 Aralık | "Saat değişikliğinin denetim yazısı sonraya kalabilir." (öneri: evet) | "Hayır" denirse OC-06 iner |
| 27 Aralık | Toplantı: "4–6 tür elle girilebilsin." | Toplantı'nın OC işleri başlamaz |
| 27 Aralık | Toplantı kararları 1, 2, 3, 4, 7, 9 ve 13 öneri gibi olsun (yedi ayrı söz) | Paket eki 30 Aralık'a yetişmez |
| 27 Aralık | "'Tüm toplantıları yönet' yetkisini şirket yöneticisi alsın; başkasına elle verilsin." (öneri: evet) | OC-01'in rol ataması belirsiz kalır |
| 28 Aralık | Zaman Çizelgesi kararı 5: eksik hafta uyarıyla gönderilebilsin | Paket eki onaylanamaz |
| 28 Aralık | Zaman Çizelgesi kararı 7: K0–K9'un hepsi | Aynı |
| **29 Aralık sabahı** | **Ö-1**, FU06 yeni sürümü: «onayla» | Ö-1 taşıması başlamaz; bitiş her gün için bir gün kayar |
| **29 Aralık sabahı** | **Ö-3**, MOD-0033 eki: «onayla». Metin sırayı yazar: ilk üç çift hemen, dördüncüsü MOD-0033-FU05'ten **sonra** | Ö-3 başlamaz |
| **29 Aralık sabahı** | **Ö-3**, MOD-0018 eki: «onayla» | Aynı |
| 29 Aralık | **"MOD-0290-FU08 30 Aralık sabahına kadar ana dala alınsın."** Birleştirmeyi ikinci kişi yapar | Ö-10 aynı ucu ikinci kez yazar: 223,45 saat olur, yine 6 Oca |
| **30 Aralık** | **MOD-0033-FU05'in inceleme ve onay satırları ana dala alınsın** (kimlik tarafının toplu onay dalı). Birleştirmeyi ikinci kişi yapar | FU05'i ne kimlik tarafı ne biz yazabiliriz; dördüncü çift bekler |

**Acele etmeyen söz:** «Ö-1a: evet.» Onay motorunun işi bugün, görüldüğü kadarıyla, yalnız bu bilgisayarda; yedek önemlidir. Ama 16 commit herkese açılır ve sır, e-posta, kişi adı taraması
önce yapılır. FU06'nın metni bu sözü beklemez. Kod Windows'ta taşınacaksa en geç 29 Aralık sabahı gerekir; gelmezse taşıma bu bilgisayarda yapılır.

Sahip 27 Aralık'ta `o7-account-person-link.md` içindeki mesajı kimlik sorumlusuna iletir. Mesaj üç yanıt ister: 28 Aralık'a kadar bağlama uçları nasıl açılacak;
Ö-7 ve **MOD-0033-FU05** 4 Ocak'a yetişir mi. Bu bir onay değildir. **B2'yi yalnız FU05 etkiler;** Ö-7 gerçek izin içindir.

### Sonra gerekenler

| En geç | Söz | Gelmezse |
|---|---|---|
| 30 Aralık sabahı | Üç ayrı «onayla»: Ö-4, Ö-10, Toplantı eki. İki dosya izni: rol ekranı sözlüğü ve Zaman Çizelgesi'ndeki bir test | OC işleri ve kişi rehberi başlamaz |
| 31 Aralık sabahı | Ö-2: paket ekine «onayla» ve `.antigravity` kural tablosuna `EMP` satırı (iki ayrı onay) | Ç DL-4 durur |
| **31 Aralık akşamı** | FU05'in kod dalı görülmezse: "FU05'i onaylı metniyle kod hattı yazsın." Kimlik sorumlusunun da sözü gerekir | Dördüncü çift, Ö-4c, Ç DL-6'nın kabulü ve ilk aktif çalışan bekler (§3.5) |
| **2 Ocak sabahı** (hedef 29 Aralık) | **Çalışan paketi sürüm 7: «onayla».** Sürüm 6'dan ayrı bir onaydır; DL-3'ün kabulünü beklemeden istenir | Ç DL-4, 5 ve 6 başlamaz; her gün bitişi bir gün kaydırır (§3.7) |
| 2 Ocak sabahı | «DL-4 izni: evet.» (iş metninde Ö-1e) Onay motoruna bir işe giriş şablonu ve bir İK girdisi eklensin; canlı ayar ayrıca sorulur | Ç DL-4 kabul edilemez |
| 2 Ocak sabahı | Zaman Çizelgesi eki: «onayla» | Zaman işleri durur |
| 2 Ocak sabahı | «E-5a: evet.» Kayıtlı görünüm aranan çalışan adını saklamasın. Kural metni (E-5b) hazırlanınca ayrıca sorulur | İlk gerçek çalışandan önce bitmesi gereken 1–1,5 saatlik iş kalır |
| 4 Ocak | A-3: yanlış onaylanan çalışan nasıl düzeltilir (öneri: ikinci kişinin onayıyla hatalı kaydı kapatma) | Ç düzeltme işi başlamaz |
| **4 Ocak akşamı** | FU05'in güvenlik kod incelemesi bitmiş, ikinci kişi ana dala almış olur | Bitiş her gün için bir gün kayar |
| 5 Ocak | Arayüz istisnası: iki satır, iki ayrı izin | Çalışan ekranları ana dala giremez |
| 7–8 Ocak | Birleştirme (onaylayan yine ikinci kişi) ve canlıya çıkış; canlı ölçümü, yedek; **canlıda mükerrer gündem satırı sayımı** (S28-P3 ve P4'ün dağıtım kapısı; kod yazmayı bekletmez) | Canlıya çıkılmaz |

**İzin için, acele etmeden (kod 11 Ocak'tan sonra):** en geç 4 Ocak "O-12: evet. Yalnız **izin** kartında ret, bilgi iste, devret ve not kapansın. Tek yönetici yoksa talep onu bekler."; en geç 8 Ocak İzin sürüm 16 «onayla».
Metin FU06'dan sonra hazırlanır. Gelmezse İzin 11 Ocak'ta başlayamaz.

Onay satırının CT dalında durması yeter; koda başlamak için ana dala girmesi gerekmez (S-115: `POLICY-BRANCH-START.md`, `prompt_gate.py`).
Tek istisna İzin paketidir: kendi metni satırı ana dalda ister. Hazır düzeltme sürüm 16 metnindedir (`leave-o12-ready-text-2026-12-25.md`, "O parçası").

## 1. İzin tablosu

**Nasıl ölçüldü:** paketin bugünkü sha256'sı `execution/approvals/approvals.tsv` satırlarında arandı (dal ve `origin/main` `b321fb4b6`).
"Onaylı" = bugünkü sürümün satırı var. "Eski" = satırı yok ve paket, onay kuralı 2026-10-19'da başlamadan önce son kez değişmiş; kurala göre eski onayı düşmez.
Bir dosya birden çok işte geçiyorsa izin ilk satırda bir kez istenir. "Kod hattı" = kodu yazan ajan; izni yalnız sahip verir.

### 1.1 Dört modülün kendi paketi

| Paket | Bugünkü sürüm onaylı mı | Eksik adım |
|---|---|---|
| Çalışan, sürüm 6 `c6cfa1f8` | **Hayır** (satırı olan sürüm 5) | Sahip onayladı; ikinci kişinin onayı ve satır bekleniyor. Ardından **sürüm 7**: tam metin hazır (`9a42a2aa`), incelemesi UYGUN; ayrı «onayla» gerekir; yalnız DL-4, 5 ve 6 bekler |
| İzin, sürüm 15 `adb7ff27` | **Hayır** (onaylı olan sürüm 10). İnceleme UYGUN | O-12 kararı ve "Devret" kararı; ikisi yeni sürüm (16) açar; F-107…F-109 ve "onay satırı ana dalda olsun" cümlesi orada düzelir; kısa inceleme; «onayla» |
| Toplantı `ee542bf9` | **Evet**; S28'i kapsar | OC işleri pakette yok. Ocak taslağı sürüm 6 `d54101c5` henüz incelenmedi (sürüm 5: KOŞULLU; bulguları sürüm 6'da işlendi). Paket eki, inceleme, «onayla» |
| Zaman Çizelgesi `6e95726d` | **Hayır** (onaylı olan `120caffe`) | K0–K9 için paket eki yazıldı, incelemesi UYGUN; sonra üç küçük cümle düzeltildi (`b87091c5`). Yedi karar (J-1…J-7) ve «onayla» |

### 1.2 Ön koşullar (başka modülde yazılacak iş)

| No | Ne | Modül | Neden (örnek) | Bekleyen iş | Saat | Kim yazar | Paketi ve onayı | Eksik adım |
|---|---|---|---|---|---|---|---|---|
| Ö-1 | Onay motorunda gizli içerik kuralı, İK servis yolu | MOD-0023-FU06 | İşe giriş gerekçesi ortak onay geçmişine yazılmasın | Ç DL-4; taşıma parçasını Ö-4a da bekler | 12,5–20 (taşıma 2–4; A-17 2–3; DL-4 ve DL-5 8–12; devredilen iş 0,5–1) | Kod hattı | 🟠 Yalnız deneme deposunda; durumu `ready-for-dev`, **onay satırı bulunmadı** | Yeni sürümün taslağı hazır, incelemesi UYGUN. Sıra: numara sözü → iki belge alınır → metin işlenir → kısa inceleme → «onayla» → **ancak o zaman** 39 kod dosyası taşınır (`o1-transfer-list.md`) |
| Ö-2 | `EMP` çalışan numarası | MOD-0040-FU02 | Ayşe'nin numarası ortak servisten gelir | Ç DL-4 | 1,5–2,5 | Kod hattı | 🟠 Var, onaylı; `EMP` yok. Ek metni hazır (`o2-o10-addenda.md`) | **İki ayrı onay:** paket ekine «onayla»; `.antigravity` kural tablosuna bir satır |
| Ö-3a | Servis kimliği: dört servis–alıcı çifti; İzin için Platform → HCM eki | Çalışan paketi MOD-0018 diyor; çift tablosunu **MOD-0033** paketleri (FU03, FU04) yönetiyor | İK servisi "Ayşe rehberde var mı?" diye sorabilsin | Ç DL-3 (dizin çifti), DL-4, DL-5; dördüncü çift: Ö-4c ve DL-6'nın kabulü. 11 Ocak sonrası İzin eki: DL-9, İ DL-4, DL-16 | 3–5 (ilk çift 1,5–2,5; ikinci ve üçüncü 0,5–1; dördüncü 1–1,5); İzin eki 0,5–1 | Kod hattı ya da kimlik tarafı | 🔴 **PAKET YOK**: her yeni çift ayrı onay ister. Tam metin hazır, incelemesi UYGUN (`o3-pack-addendum-mod-0033.md`) | Kimlik ayrılır, «onayla». Dördüncü çift ve İzin eki FU05'ten sonra girer |
| **FU05** | Platform'un MDM'den şirket adını okuyan servis kimliği | **MOD-0033-FU05** | Aynı izin tablosuna yazar; sırası bozulursa onayı düşer | Ö-3'ün dördüncü çifti; onun ardından Ö-4c ve Ç DL-6'nın kabulü | 3–6; **bizim hatlarımıza girmez** | **Kimlik tarafı** | 🟠 `ready-for-dev`; inceleme ve onay satırları kendi dalında, ana dalda değil; kodu yazılmamış | Satırlar ana dala girer; iş metni, kod, güvenlik kod incelemesi, birleştirme: en geç 4 Ocak |
| Ö-3b | Onaylayıcı adayları; "bu kişi şu izinleri taşıyor mu" | MOD-0018 | Onay, izni alınmış kişiye gitmesin | Ç DL-4, DL-5 | 4–6 | aynı | 🔴 **PAKET YOK**: tam metin hazır, incelemesi UYGUN (`o3-pack-addendum-mod-0018.md`) | Ayrı kimlik, «onayla» |
| Ö-4a | Kişi, birim ve pozisyonu servis kimliğiyle okuma | MOD-0288 | Formda "Ayşe" yazınca aynı kişi ikinci kez açılmasın | Ç DL-3, DL-5 | 4,5–6,5 (Çalışan paketinde 3–4; harf eşlemesi, ad alanı ve sayfalama eklendi) | Kod hattı | 🔴 **PAKET YOK**: ana paket `done`, eski; bu işi kapsamıyor. Taslak metin hazır (`o4-people-directory.md`) | Ö-4a, 4b, 4c için **tek** ek; `hr-future` dalındaki eski MOD-0288-FU02 taslağının yerini aldığı yazılır; inceleme, «onayla» |
| Ö-4b | Kişi açma, etkinleştirme, pasifleştirme | MOD-0288 | Onaylanan Ayşe rehbere kendiliğinden girsin | Ç DL-5, DL-6 | 3,5–5,5 | Kod hattı | 🔴 **PAKET YOK** (aynı paket) | aynı |
| Ö-4c | Kullanılan pozisyon ve birimi koruma | MOD-0288 | Ayşe'nin pozisyonu yanlışlıkla silinmesin | Hiçbiri; ilk aktif çalışandan önce biter. Ö-3'ün Platform → HCM çiftini bekler | 6–8,5 (Çalışan paketinde 3–4; giden servis istemcisi ve yarış koruması eklendi) | Kod hattı | 🔴 **PAKET YOK** (aynı paket) | aynı |
| Ö-5 | Şirketin saat dilimini servislere açma | Platform; sahibi Çalışan paketinde adıyla yazmıyor, bugünkü kod MOD-0024'ün takvim işiyle gelmiş | "Bugün" İstanbul'a göre hesaplansın | Ç DL-3…6 | 1–1,5 | Kod hattı | 🟡 Ayrı paket gerekmez; iş Çalışan paketinde yazılı | Çalışan paketine «onayla» **ve** ayrı «Ö-5» sözü |
| Ö-6 | Üç yeni çalışan izni | MOD-0018 | "Bütün şirketleri gör" kimseye kendiliğinden verilmesin | Ö-9; Ç DL-2, DL-3, DL-8 | 1,5–2,5 | Kod hattı | 🟡 Ayrı paket gerekmez; iş Çalışan paketinde yazılı | Çalışan paketine «onayla» **ve** ayrı «Ö-6» sözü. Anahtarlar hiçbir dağıtım listesine girmez |
| Ö-7 | *(10 Ocak için gerekmez)* Hesap ile kişi bağı | MOD-0360 | Ayşe girince yalnız kendi iznini görsün | Ç DL-8, DL-9; İ DL-4 | 4–6 | **Kimlik tarafı** (işi kabul etti) | 🔴 **PAKET YOK**: ana paket `done`; FU01 tedarikçi, FU02 oturum içindir | Teslim günü ve sözleşme cevabı; yeni ek paket ve «onayla» |
| Rol | *(10 Ocak için gerekmez)* Çalışan rolünün kendiliğinden gelmesi | MOD-0018 / MOD-0360 | İzin isteme yetkisi elle verilmesin | İzin'in rahat açılışı; o güne dek rol elle verilir | tahmin yok | **Kimlik tarafı** | 🔴 **PAKET YOK**: kapsayan paket bulunmadı | Ö-7 ile birlikte |
| Ö-8 | *(10 Ocak için gerekmez)* Görev Merkezi'nde işe giriş kartı | MOD-0024 (WC1) | Kartta "sebep yaz" kutusu çıkmasın | Ç DL-7 | P-5 ile birlikte 2,5–5 | Kod hattı | 🟠 Paket var; kuraldan sonra değişmiş, **onay satırı yok** | Pakete kayıt, inceleme, «onayla»; dosya izni P-5 ile birlikte istenir |
| P-5 | *(10 Ocak için gerekmez)* Görev Merkezi'nde izin kartı (O-12, A yolu) | MOD-0024 (WC1) | Yönetici karta "hasta" yazıp sağlık bilgisi bırakmasın; talep başka bölüme devredilmesin | İ DL-4 | 1–2 | Kod hattı | 🟠 Ö-8 ile aynı paket | **Yalnız O-12 "Evet" ya da "Devret kapansın" çıkarsa:** MOD-0024'ün beş dosyasına yazma izni; önce WC1 paketine ve DCP-004'e yazılır. Ö-8 ile **tek seferde** istenir |
| Ö-9 | Çalışan sayfalarının menü ve izin listesi | Platform, modül kaydı | Yeni sayfalar menüde ve rol ekranında görünsün | Ç DL-2 | 1–1,5 | Kod hattı | 🟡 Ayrı paket gerekmez; Ö-6'dan sonra yazılır | Çalışan paketine «onayla» **ve** ayrı «Ö-9» sözü |
| Ö-10 | Şirket denetimini servis kimliğiyle okuma | **MOD-0290-FU08** (MOD-0220 verinin sahibi) | Karar anında Ayşe'nin şirketi hâlâ açık mı | Ç DL-5 | 0,5–1,5; FU08 ana dala girmezse 1,5–3 | Kod hattı | 🟠 Uç FU08 dalında hazır, ana dalda değil; listesinde İK yok | FU08 ana dala girer; FU08'e ek, inceleme, «onayla». Ö-3'ün MDM çiftini bekler |
| E-5 | Kayıtlı görünüm aranan adı saklamasın | MOD-0286 (liste standardı) | "Ayşe" arayıp görünümü kaydeden uzmanın kaydında ad kalmasın | Hiçbiri; ilk gerçek çalışan kaydından önce biter | 1–1,5 | Kod hattı | 🟡 Ayrı paket gerekmez | «E-5a» sözü; kural metni (E-5b) hazırlanınca ayrıca sorulur |
| P-7 | *(10 Ocak için gerekmez)* İzin için ağ geçidi rotası (`ocelot.json`) | Ağ geçidi | Tarayıcı İzin servisine ulaşsın | İ DL-10 ve ekranlar | 0,5 | Yalnız `integration-agent` | Ayrı paket gerekmez; İzin paketinde yazılı | İzin «onayla»sı ve ayrı görev |

### 1.3 Başka modülün dosyasına yapılacak küçük değişiklikler

Bunlar ayrı paket istemez; saatleri ilgili işin içindedir ve kod hattı yazar.

| Dosya | Sahibi | Neden (örnek) | Bekleyen iş | Eksik adım |
|---|---|---|---|---|
| `product-identity-templates.json` ve `TrustedWorkflowStartAuthorization` ayarı (geliştirme ayar dosyası; canlı değeri ayrı iştir) | MOD-0023 | "İşe giriş onayı" şablonu tanımlansın | Ç DL-4 | «DL-4 izni» sözü; en geç 2 Ocak sabahı |
| `tests/ui-compliance-baseline.tsv`, iki satır | MOD-0286 | Adım adım form standart listeden farklı | Ç DL-2, DL-3 | Sahibin iki ayrı izni; birleştirmeden önce |
| İzin'in kendi klasörleri ve `HumanCapitalManifestProvider.cs`'te bir satır | Platform; eski İnsan Kaynakları modülü | İzin, Platform servisinin içinde yaşar | İ'nin dilimleri, **11 Ocak sonrası** | İzin «onayla»sında adıyla yenilenir (P-1) |
| Rol ekranı sözlüğü: `RoleAssignments/_IndexL10n.cshtml` ve 7 dil dosyası | MOD-0018 | "Tüm toplantıları yönet" yetkisinin adı görünsün | T OC-01 | Başka modül izni |
| `TimeEntry/TimesheetNotificationHttpMongoTests.cs`, bir test | Zaman Çizelgesi (MOD-0280) | Yarınki toplantının tutanağı yayımlanamasın kuralı bu testi kırar; test saati toplantı gününe alınır, ürün kodu değişmez | T OC-13 | Test dosyasına yazma izni |
| Ortak yardım dosyaları, `page-help-ledger.md`; `backbone-custom.css` | Ortak | Zaman Çizelgesi'nin yazılı yardımı ve telefon görünümü | Z K1, K4, K5 | Aynı anda başka yazan varsa sıra; kule düzenler |

Şimdi **istenmeyecek** izinler: iptal postasının şablonu ve ortak denetim listesi (Toplantı B katmanı), kişi uygunluğu (C), izin gününün
çizelgede görünmesi (iki pakete ek ister). Hiçbiri bu planda yok.

### 1.4 Belgelerde bulunan iki uyuşmazlık

1. **MOD-0023-FU06 kimliği iki işe ayrılmış.** Deneme deposunda "gizli içerik ve İK servis yolu"; ana daldaki
   `docs/records/decisions/2026-12/mod0168-fu01-owner-decisions-01.md` (satır 40) aynı kimliği "görevi yalnız başlatan iptal eder" işine
   vermiş. Taşımadan önce biri yeni kimlik almalı. Deneme deposunda kod hazır olduğu için öneri: gizli içerik işi FU06 kalsın.
2. **Ö-3'ün sahibi.** Servis–alıcı çiftleri MOD-0018'in değil, MOD-0033 paketlerinin konusu. Aynı tabloya yazan MOD-0033-FU05 ile sıra yazıldı:
   ilk üç çift, FU05, dördüncü çift (§3.5).

## 2. Çalışma varsayımları

- **İki hat, 27 Aralık'tan başlayarak her gün 12 saat; 1 Ocak boş.** Gece de çalışılır. Bu düzen denenmedi: 1 Kasım'dan beri kod commit'lerinin %10'u
  gece, %7'si hafta sonu atılmış (inceleme ölçtü).
- **Plan saati** = paketteki alt ve üst ucun ortası, artı %30 inceleme payı. Toplantı ve Zaman Çizelgesi'ne pay eklenmez; saatlerinin içindedir.
  Ötekilerde inceleme düzeltmesi kısmen iki kez sayılıyor olabilir; bilerek temkinli bırakıldı.
- **Hız oranı** = gerçekten geçen hat saati ÷ plan saati. İnceleme, git geçmişindeki benzer işlerden 0,6–1,0 aralığını çıkardı; doğrudan bir ölçüm yok.
- **İzinlerin geldiği gün:** Çalışan, S28, Ö-5, Ö-6, Ö-9 27 Aralık; Ö-1 ve Ö-3
  29 Aralık; Ö-4, Ö-10 ve Toplantı 30 Aralık; Ö-2 31 Aralık; Çalışan sürüm 7 ve Zaman 2 Ocak. **Dışarıdan gelen kod:** FU05 4 Ocak; dördüncü çift 5 Ocak'ta başlar.
- **Çakışma:** aynı servis alanına aynı anda tek hat yazar; Platform içinde ayrı klasörler yan yana yazılabilir. Gerçek ortak dosyası olan işler yan yana konmaz (§3.4). Başka alandaki iş ertesi gün kullanılır; tek istisna
  aynı hatta arka arkaya yazılan Ö-3 MDM çifti ile Ö-10'dur (30 Aralık).
  Platform'a hiç yan yana yazılamazsa bitiş 8 Ocak'a kayar.
- **Üçüncü hat yok:** işletim kartı en çok iki işçiye izin veriyor.
- Ç DL-3 sahte sunucuyla yazılır, kabulü gerçek uçları bekler; paket buna açıkça izin veriyor. Yazım ve kabul CT'ce %80–%20 bölündü.
- Ç DL-6 da aynı oranla bölündü: kabulü dördüncü çifti bekler [bizim varsayımımız].
- **Saatlere girmeyenler:** Toplantı ekinin yazımı (6–12 saat), MOD-0033-FU05 (kimlik tarafı, 3–6 saat), MOD-0290-FU08'in ana dala alınması, Zaman Çizelgesi kurulumu ve denemesi
  (6 saat; kodla birlikte 33,75–36,5), elle posta denemesi, makine yükü yüzünden tekrarlanan testler, birleştirme, canlıya çıkış.

| Grup | Paket saati | Plan saati |
|---|---|---|
| Çalışan | 42–64,25 | **69,10** |
| Ön koşul | 40–62,5 | **66,80** |
| Toplantı | 43,5–70 | **56,75** |
| Zaman | 27,75–30,5 | **29,15** |
| **Toplam** | 153,25–227,25 | **221,80** |

Paket saati = belgelerdeki alt–üst uç. Toplantı taslağını inceleyenin sayısı 3,5–4,5 saat daha yüksektir (47–74,5).

### Hız değişirse kod ne zaman biter

| Hız oranı | Günde 8 saat | Günde 10 saat | Günde 12 saat |
|---|---|---|---|
| 1 | 11 Oca | 8 Oca | 6 Oca |
| 0,8 | 8 Oca | 6 Oca | 6 Oca |
| 0,6 | 6 Oca | 6 Oca | 6 Oca |

Her hücrede sıra o hıza göre yeniden kuruldu; sıra sabit kalırsa bir gün geç bitebilir. FU05 4 Ocak'ta geldiği için hız ne olursa olsun kod 6 Ocak'tan önce bitmez. Son kod günü 6 Ocak'tır: 6 Ocak ya da öncesini gösteren hücreler tutar. Tabloda 1 = plan saati aynen tutar.

## 3. Gün gün sıra

✓ = o gün biter. Oran 1,0, günde 12 saat. Her onayın yukarıdaki günde geldiği varsayılır:

| Gün | Hat 1 | Hat 2 | Günün saati | Biriken |
|---|---|---|---|---|
| 27 Ara Paz | Ç DL-1✓ | Ö-6✓, Ö-9✓, T S28-P1✓, Ö-5✓, T S28-P2 | 23,70 | 23,70 |
| 28 Ara Pzt | Ç DL-2✓, Ç DL-3 yazım | T S28-P2✓, T S28-P3✓, T S28-P4✓ | 23,90 | 47,60 |
| 29 Ara Sal | Ç DL-3 yazım✓, Ö-3 dizin çifti✓, Ö-3 çift 2–3 ve 0018 | Ö-1 taşıma✓, Ö-1 kalan | 24,00 | 71,60 |
| 30 Ara Çar | Ö-3 çift 2–3 ve 0018✓, Ö-10✓, T OC-01✓, T OC-02 | Ö-1 kalan✓, Ö-4a | 24,00 | 95,60 |
| 31 Ara Per | T OC-02✓, T OC-03✓, T OC-10a✓, T OC-04 | Ö-4a✓, Ö-2✓, Ö-4b | 24,00 | 119,60 |
| 1 Oca Cum | — | — | 0,00 | 119,60 |
| 2 Oca Cmt | T OC-04✓, Z K0–K3 | Ö-4b✓, Ç DL-3 kabul✓, Ç DL-4 | 24,00 | 143,60 |
| 3 Oca Paz | Z K0–K3✓, T OC-11a✓, T OC-13 | Ç DL-4✓, Ç DL-5 | 24,00 | 167,60 |
| 4 Oca Pzt | T OC-13✓, T OC-14a✓, E-5 liste araması✓, T OC-06✓, Z K4–K9 | Ç DL-5✓, Ç DL-6 yazım | 24,00 | 191,60 |
| 5 Oca Sal | Z K4–K9 | Ç DL-6 yazım✓, Ç düzeltme (A-3)✓, Ö-3 dördüncü çift✓ | 19,20 | 210,80 |
| 6 Oca Çar | Z K4–K9✓, Ç DL-6 kabul✓ | Ö-4c✓ | 11,00 | 221,80 |

- **6 Ocak'ta biter.** Son iş Ö-4c'dir, o gün 9,45'inci saatte biter. 6 Ocak'ta öteki hat yaklaşık 1,5 saat çalışır (Ç DL-6'nın kabulü), sonra boştur: önce zincirde geciken iş, sonra (sürüm 16 onaylıysa) İ DL-1 ve DL-2.
- **Dördüncü çift 5 Ocak'tadır,** çünkü FU05 4 Ocak'ta ana dala girer. FU05 erken gelirse dördüncü çift öne alınır.
- **Uzun zincir:** Ç DL-1 → … → DL-6 yazımı → A-3 düzeltmesi → Ö-4c: 77,05 plan saati. Asıl sınır budur. Toplam saat azalınca bitiş günü öne gelmez, yalnız öteki işler rahatlar.

### 3.1 Ne verir, ne veremez

| | 10 Ocak'ta kullanıcı ne yapabilir |
|---|---|
| Çalışan | İK kaydı taslak olarak girer, benzer kişi uyarısını görür, onaya gönderir. Başka bir yetkili onay sayfasında onaylar. Numara verilir; çalışan işe başlama günü aktif olur |
| İzin | **Uygulamada yok.** Sunumda prototip gösterilir ve prototip olduğu söylenir. İzinler bugünkü yolla tutulur |
| Toplantı | Toplantı açar, doğru saatle davet gider; davetli yanıtlar ve yanıtını değiştirir; saat değişince herkese yeniden sorulur; tutanak yayımlanır ve düzeltilir. Yalnız düzenleyen ve yetkili değiştirir |
| Zaman Çizelgesi | Haftasını girer, kayıt sürerken yazdığı süre kaybolmaz; eksik günü görür, gönderir; onaylayan ne onayladığını görür. Yazılı yardım, telefonda not ve doğru okunan "8.30" vardır |

#### 10 Ocak'ta kullanıcı neyi yapamaz

"**Bugün de böyle**" = canlıdaki ürün bugün de yapmıyor, bu plan düzeltmiyor. "**Eklenmiyor**" = yeni ya da genişletilen modülde bu planla gelmeyen parça.

**Çalışan**

| Yapamaz | Hangisi |
|---|---|
| **Çalışanları toplu yükleyemez.** Herkes tek tek girilir ve her birini ikinci kişi onaylar; 9–10 Ocak veri girişinin yükü budur | Eklenmiyor |
| Listeyi dışa aktaramaz | Eklenmiyor |
| Onaylanmış kaydı değiştiremez: pozisyon, birim, sözleşme, iletişim bilgisi. Yanlış kayıt ikinci kişinin onayıyla kapatılır (A-3); yanlış ad ya da doğum tarihi bununla düzelmez | Eklenmiyor |
| İşten ayrılışı ve "işe başlamadı"yı işleyemez | Eklenmiyor |
| Evrak, kimlik no, sağlık, ücret, banka, ev adresi, acil durum kişisi, zimmet, eğitim, kademe ve vardiya giremez | Eklenmiyor |
| Onayı Görev Merkezi kartından veremez; onay sayfasını açar | Eklenmiyor |
| Çalışanın hesabını kaydına bağlayamaz; çalışan kendi kaydını okuyamaz | Eklenmiyor |
| Onaylayan, onay sayfasında bilgi isteyemez ve onayı devredemez | Eklenmiyor |
| Bekleyen onay için hatırlatma ve toplu "bekleyen işler" sayfası bulamaz; taslağı iptal edilene haber gitmez | Eklenmiyor |
| Yönetici kendi ekibini göremez; İK yetkisi tek şirkete daraltılamaz | Eklenmiyor |
| Çalışan türü, sözleşme ve çalışma biçimi listelerine değer ekleyemez | Eklenmiyor |

**İzin**

Hiçbir ekranı yoktur: izin istenemez, onaylanamaz, hak ve bakiye girilemez, uydurma kişiyle bile denenemez. Sunumda etiketli prototip gösterilir; izinler bugünkü yolla tutulur.
Gerçek açılışta (10 Ocak değil) İK kalan günleri açılış bakiyesi olarak girer.

**Toplantı**

| Yapamaz | Hangisi |
|---|---|
| İptal ettiği toplantıyı aynı bilgilerle yeniden açamaz; başlığı ya da saati değiştirir | Bugün de böyle; sistem artık söyler |
| **Tek bir toplantıyı ya da türü gizli yapamaz; İK birebir görüşmesi açılmamalı.** Taslak tutanağı toplantıyı gören herkes görür | Bugün de böyle |
| Kişinin dolu olup olmadığını göremez, ortak boş saat bulamaz, başka saat öneremez | Bugün de böyle |
| Değişiklik ya da iptal postası gitmezse ekrandan öğrenemez | Bugün de böyle |
| İptal postasında nedeni, değişiklik postasında eski saati göremez | Bugün de böyle |
| Meet bağlantısını sisteme ürettiremez; bağlantı "Yer" kutusuna yapıştırılır, ayrı alanı yok | Bugün de böyle |
| Yazılı sayfa yardımı bulamaz | Bugün de böyle |
| Süre seçemez (bitiş saatini yazar); gündemi formda yazamaz, davet gündemsiz gider | Bugün de böyle |
| Devam toplantısını açarken kişi çıkaramaz; yer ve açıklama taşınmaz, elle yazılır | Bugün de böyle |
| Gündem maddesini düzenleyemez; siler, yeniden ekler | Bugün de böyle |
| Tutanakta madde notu yazamaz; düzeltmede karar silemez; iki kişi aynı anda düzeltirse sonuncu geçer | Not: bugün de böyle. Düzeltme: eklenmiyor |
| Hatırlatma, "tutanak yayımlandı" ve "davetli reddetti" haberi alamaz; ret notu yazamaz | Bugün de böyle |
| Zorunlu yoklama, kalite kaydı ve e-imza kutuları iş görmez; işaretlenmemelidir | Bugün de böyle |
| Listede tutanağı eksik toplantıyı süzemez; raporda ad ve gerçek katılım oranı göremez | Bugün de böyle |
| Dış katılımcı, çağrılmadan gelen, ek dosya ve "yapılmadı" sonucu giremez; toplu devir yapamaz | Bugün de böyle |

**Zaman Çizelgesi**

| Yapamaz | Hangisi |
|---|---|
| **Süresi geçmiş hafta geri gönderilirse düzeltemez;** hafta açma ekranı yok. 8 Şubat'tan önce çıkmalı | Bugün de böyle |
| İzinli günü çizelgede göremez; o gün eksik görünür | Bugün de böyle |
| Toplu onayda ve Görev Merkezi kartında satırları ve eksik günü göremez; onay listesinde hedef yok | Bugün de böyle |
| Ekip toplamlarını göremez; göndermeden önce haftanın kime gideceğini göremez | Bugün de böyle |
| Yanlış toplantı satırını sıfırlayamaz (en az 15 dakika kalır); iki sekme açıkken kaydedilemeyen süreyi koruyamaz | Bugün de böyle |
| Devredilen ya da iptal edilen görevi listede bulup saatini yazamaz; süreyi silince not da gider | Bugün de böyle |
| Günlük 8 saat hedefini değiştiremez | Bugün de böyle |
| Sayacı ve haftalık hatırlatmayı kullanamaz; öneri kapalı tutmaktır | Ayarla kapalı |

**Koşullar:** (1) iki hat gerçekten günde 12 saat çalışır; (2) 26 ve 27 Aralık sözleri o günlerde, eklerin onayı yukarıdaki günlerde gelir; MOD-0290-FU08 30 Aralık sabahı ana daldadır; (3) günlük saat ÷ hız oranı en az 11,3'tür (§4);
(4) Windows ölçülmüş ve çalışır; (5) ilk gerçek çalışan kaydından önce E-5, ilk aktif çalışandan önce Ö-4c biter; (6) ikinci kişi 7 Ocak'ta hazırdır; (7) Çalışan sürüm 7 en geç
2 Ocak sabahı onaylıdır; (8) **MOD-0033-FU05'in kodu en geç 4 Ocak akşamı ana daldadır.**

**Riskler:**

| Risk | Etkisi | Önlem |
|---|---|---|
| Bütün onaylar gecikir | 1, 2, 3 gün gecikme: 7 Oca, 8 Oca, 9 Oca | Metinler 26–28 Aralık'ta yazılır ve incelenir |
| İşler üst uçta çıkar | 265 saat gerekir, 240 var; sığmaz | §4'teki karar noktası |
| Üç servisli işler (Ç DL-4, DL-5, Ö-1) yavaş gider | Emsal az; oran burada yükselebilir | 30 Aralık ölçümünde Ö-1 ayrı bakılır |
| FU06 onayı gecikir | 30 Aralık'ta gelirse bitiş 7 Oca, 31 Aralık'ta 8 Oca, 2 Ocak'ta 9 Oca | §3.3 |
| Çalışan sürüm 7 onayı gecikir | 3 Ocak'ta gelirse bitiş 7 Oca, 4 Ocak'ta 8 Oca | Metin ve incelemesi hazır; hedef 29 Aralık (§3.7) |
| **MOD-0033-FU05'in kodu 4 Ocak'a gelmez** | 5 Ocak'ta gelirse bitiş 7 Oca, 6 Ocak'ta 8 Oca. Hiç gelmezse Ö-4c, Ç DL-6'nın kabulü ve ilk aktif çalışan bekler | 31 Aralık akşamı karar; yedek yol §3.5 |
| MOD-0290-FU08 ana dala girmez | 223,45 saate çıkar, yine 6 Oca; aynı uç iki yerde yazılmış olur | Önce FU08 birleştirilir |
| İki hat aynı anda Platform'a yazar | Listelerde çakışan çift yok (§3.4); gerçek kod çakışırsa ve iş tek hatta düşerse 8 Oca | Her iş başlarken gerçek dosya listesi karşılaştırılır; her iş metnine §3.4'teki dosya kuralı yazılır |
| Bilgisayar yetmez | Testler tekrarlanır | Windows ölçülmeden 12 saat varsayılmaz |

**Yer daralırsa iniş sırası:** önce Zaman K4–K9 (12,25 saat; K5'ten başlanır), sonra Toplantı taslağının kendi sırası: OC-06, yanıt çubuğu, devam toplantısının kişileri, "Yayımla önce kaydeder", "başlamamış" denetimi;
Google Meet düğmesi en son. K0–K3, S28 ve "inmez" işler hiç inmez. Bu inişler geciken bir onayı karşılamaz; o yalnız zincirle ilgilidir.

### 3.2 Seçilmeyenler

- **B** (İzin uydurma kişilerle çalışır): 243,70 saat, 7 Ocak. **A** (hepsi): 295,80 saat, 10 Ocak. **C** (son çare; Çalışan yalnız taslak): İzin'siz 113,70 saat. Ayrıntıları sürüm 5'tedir (`5cb937ef0`).
- C kendiliğinden açılmaz: §4'teki sınır aşılırsa sahibe yeniden sorulur.

### 3.3 FU06 onaylanmadan kod taşınamaz: bitişe etkisi

Deneme deposundaki 39 kod dosyası, FU06 paketinin yeni sürümü incelenip onaylanmadan alınmaz. Arkasında 85,90 plan saati bekler: Ö-1, Ö-4, Ç DL-3'ün kabulü, DL-4, DL-5, DL-6
ve A-3 düzeltmesi. Bekleyen süre öteki işlerle doldurularak hesaplandı:

| FU06 yeni sürümü ne zaman onaylanır | Kod biter |
|---|---|
| 29 Aralık sabahı (plan) | 6 Oca |
| 30 Aralık sabahı | 7 Oca |
| 31 Aralık sabahı | 8 Oca |
| 2 Ocak sabahı | 9 Oca |
| 3 Ocak sabahı | 10 Oca |
| 4 Ocak sabahı | 11 Oca |

**Eşik 29 Aralık sabahıdır; emilecek gün kalmadı.** Saat payı da bunu karşılamaz; geciken kısım zincirdir. Tablonun günleri iki hat, 12 saat ve oran 1,0 içindir;
oran 0,85 ya da daha iyiyse bir günlük gecikme emilir.
FU06'nın yeni sürüm taslağı hazır ve incelemesi UYGUN; 27 Aralık'ta pakete işlenir, 28 Aralık'ta kısa inceleme yapılır. **30 Aralık sabahı gelirse birleştirme 8 Ocak'a, 31 Aralık sabahı gelirse 9 Ocak'a kayar;** canlıya çıkış da aynı kadar kayar.
İş indirmek bu günü geri getirmez, geciken kısım uzun zincirdir. O zaman sahibe iki yol sunulur: birleştirme gününü kaydırmak ya da kapsamı küçültmek (C, §3.2).

### 3.4 Platform'da yan yana yazılan işler: dosya ölçümü

Dosya listeleri paketlerden, taslaklardan ve S28 iş metinlerinden (v0.3) çıkarıldı. Kod yazılmadı; yazarken çıkacak ek dosyalar bilinmez.

**Aynı satıra ya da sayıya yazan çiftler.** Hiçbiri planda yan yana değildir:

| Çift | Ortak dosya | Planda nasıl ayrıldı |
|---|---|---|
| Ö-6 ↔ T OC-01 | Rol ekranı `_IndexL10n.cshtml` ve `RoleAssignmentsIndex` 7 dil | 27 ve 30 Aralık. **Ö-6 kayarsa OC-01'den önce biter** |
| Ö-1 ↔ Ö-4a ↔ Ö-4b | `TrustedServiceTokenValidationExtensions.cs` | Tek hatta, arka arkaya |
| Ö-1 ↔ Ç DL-4 | `product-identity-templates.json`, `TrustedWorkflowStartAuthorization` ayarı | Ç DL-4 Ö-1'i bekler |
| Ö-3'ün dört çifti ↔ FU05 | `ServiceIdentityTokenAudiencePolicy.cs` ve testleri | İlk üç çift 30 Aralık'ta biter, FU05 en geç 4 Ocak, dördüncü çift 5 Ocak |
| Ö-9 ↔ Ç DL-2 ve sonrası | `HcmEmployeeMasterManifestProvider.cs` | Ö-9 önce |
| Ç DL-2 ↔ Z K5 | `page-help-ledger.md` başlığındaki sayı | 28 Aralık ve 4–5 Ocak |
| T OC-01, 02, 04, 06, 10a, 13 | `MeetingCommandHandlers.cs`, `form.js`, `MeetingModels.cs`, `api.js`, toplantı dil dosyaları | Toplantı tek sıra yürür |

Plan dışından iki çakışma: `wms-ct-01` dalı servis belirteci dosyasını, MOD-0018-FU33 izin sayısını (Ö-6 ile 15 → 18, FU33 de girerse 20) değiştiriyor. Sonra giren düzeltir.
Ö-3'ün kimlik servisi dosyalarına Ö-7 de dokunur; sıra §3.5 ve §3.6'da.

**Birden çok işin yalnız satır eklediği dosyalar.** Yan yana yazılabilir; sonra biten birleştirir:

| Ortak dosya | Kim ekler |
|---|---|
| Bağımlılık kaydı: iki `DependencyInjection.cs` | S28-P1 bir satır; İzin'in sunucu dilimleri; Ö-8; Ö-4c'nin yeni istemcisi; Ö-4a ve 4b olabilir |
| Veritabanı kaydı: `PlatformCollections.cs`, `PlatformSchemaManifest.cs`, `SchemaProfile.cs` | İzin; Ö-4 (`PlatformSchemaManifest.Organization.cs`). S28-P3 yalnız Toplantı'nın kendi dosyasına yazar |
| Ortak dil ve yardım: `SharedResource`, `PageHelpResource` 7 dil, `PageHelpCatalog.cs` | İzin, Çalışan, Z K5. S28 ve Toplantı işleri yazmaz |
| `diten-datatable.js` (68 sayfa kullanır) | Yalnız E-5 |
| Denetim defteri `Diten.Platform.md` | Ö-4b olabilir; S28 ve İzin satır eklemez |
| `AuditTrailStandardTests.cs` sayıları | Çalışan kendi satırını; Ö-4b yeni istisna gerekirse Platform satırını |
| `BackgroundJobContractsTests.cs`; `MeetingManifestProviderTests.cs` (10 → 11) | Yalnız İzin DL-5 ve DL-16; yalnız OC-01 |

**Yan yana düşen işler** (toplam Platform içi 22,30 saat; 1 saatten kısa ve ortak dosyasız olanlar yazılmadı):

| Yan yana yazılan | Gün | Saat | Ortak dosya |
|---|---|---|---|
| T OC-01 ↔ Ö-1 kalan | 30 Ara | 6,00 | yok |
| T OC-02 ↔ Ö-4a | 30 Ara, 31 Ara | 4,85 | yok |
| T OC-04 ↔ Ö-4b | 31 Ara, 2 Oca | 4,25 | yok |
| T OC-03 ↔ Ö-4a | 31 Ara | 2,30 | yok |
| T OC-03 ↔ Ö-2 | 31 Ara | 1,70 | yok |
| T OC-10a ↔ Ö-4b | 31 Ara | 1,60 | yok |
| Z K4–K9 ↔ Ç düzeltme (A-3) | 5 Oca | 3,25 | ortak dil ve yardım; yalnız ek satır |
| Z K4–K9 ↔ Ç DL-6 yazım | 4 Oca, 5 Oca | 2,50 | ortak dil ve yardım; yalnız ek satır |

**Sonuç:** **listelerde** çakışma yok; bu yüzden yer değiştiren iş ve kayan gün yok. Ö-4 ve Ö-10 eklerinin son dosya listesi henüz onaylı değil.
**Kural:** her iş başlarken gerçek dosya listesi öteki hattınkiyle karşılaştırılır. Her iş ortak dil dosyasında kendi anahtar öbeğinin yanına ekler, dosyanın sonuna değil; kabulden önce öteki hattın son hâlini alır ve ilgili testi yeniden koşar.

### 3.5 MOD-0033-FU05 ve dördüncü çift

**Ne:** FU05, Platform'un MDM'den şirket adını okumasını sağlayan servis kimliğidir; kimlik tarafının işidir. **Neden bizi bağlıyor:** onaylı metni "Platform başka hiçbir alıcıya gidemez" diye ölçüyor.
Bizim dördüncü çift Platform'a İK servisine gitme hakkı verir; önce girerse FU05'in metni değişir ve onayı düşer. İlk üç çift FU05'i bozmaz.

| Adım | Kim | En geç |
|---|---|---|
| İlk üç çift ve MOD-0018 eki | Kod hattı | 30 Aralık |
| FU05'in inceleme ve onay satırları ana dalda | Kimlik tarafı; birleştirmeyi ikinci kişi yapar | 30 Aralık |
| FU05'in kodu, güvenlik kod incelemesi, birleştirme (3–6 saat) | Kimlik tarafı | **4 Ocak akşamı** |
| Dördüncü çift (1–1,5 saat; planda 1,65) | Kod hattı | 5 Ocak |
| Ç DL-6'nın kabulü ve Ö-4c | Kod hattı | 6 Ocak |

| FU05'in kodu ana dalda | Dördüncü çift | Kod biter |
|---|---|---|
| 4 Ocak (plan) | 5 Ocak | 6 Oca |
| 5 Ocak | 6 Ocak | 7 Oca |
| 6 Ocak | 7 Ocak | 8 Oca |
| 7 Ocak | 8 Ocak | 9 Oca |

**Hiç gelmezse** öteki işler (209,20 saat) 5 Ocak'ta biter. Bekleyen üç şey:

- **Ç DL-6'nın kabulü.** Aktifleştirme kodu bu çifti kullanmaz; kabul maddesi kullanır.
- **Ö-4c.** Sahte sunucuyla yazılabilir, kabul edilemez.
- **İlk aktif çalışan.** Onaylanan kayıt işe başlama günü kendiliğinden aktif olduğu için gerçek kişi **onaya gönderilmez**, taslakta kalır. Örnek: Ayşe'nin pozisyonunu biri siler, koruma olmadığı için kimse uyarı almaz.

DL-6 kabul edilmeden Çalışan'ı canlıya çıkarmak ayrı bir sahip kararıdır; bu plan onu varsaymaz.

**31 Aralık akşamı karar:** kimlik tarafı 4 Ocak için gün verdi mi, FU05'in kod dalı görülüyor mu?

| Yol | Ne zaman | Bedel |
|---|---|---|
| **1. Kimlik tarafı yazar** (öneri) | Dal görülüyorsa | Bize 0 |
| **2. Kod hattı FU05'i onaylı metniyle yazar** (yedek) | Dal yoksa, 2 Ocak'ta. Kimlik sorumlusunun ve sahibin sözü; onay satırı ana dalda olmalı | +5,85 plan saati: 227,65 saat olur, pay 12,35'e iner, yine 6 Oca |
| 3. Dördüncü çift önce, FU05'e yeni sürüm | Yalnız 2 de olmazsa, en geç 4 Ocak sabahı | FU05 yeniden inceleme ve «onayla» ister |

Metinler: `o3-pack-addendum-mod-0033.md`, "FU05 ve dördüncü çift".

### 3.6 Ö-7: hesap ile kişinin bağı

**10 Ocak'ı etkilemez;** gerçek izin için gerekir. Ö-3, FU05 ve Ö-7 aynı kimlik servisinin ortak dosyalarına dokunur, aynı anda yazılmaz.

- **Eski sıra değişti.** "Ö-7, Ö-3'ün tamamını bekler" deniyordu ve dört çift 30 Aralık'ta bitiyordu. Artık 30 Aralık'ta yalnız ilk üç çift ve MOD-0018 eki biter.
- **Yeni sıra [öneri]:** ilk üç çift → **FU05** → dördüncü çift (5 Ocak) → Ö-7 (4–6 saat). Kimlik tarafı Ö-7'yi FU05'ten hemen sonra bitirebiliyorsa 4 Ocak hedefi de olur; ama FU05'i geciktirmemelidir.
- İzin'in beşinci çifti de Platform'a hak verdiği için FU05'ten önce giremez; 11 Ocak'tan sonra yazılır, sırası Ö-7 ile konuşulur.
- **Erken karar:** bağlama uçları servis belirteciyle açılacaksa Ö-3'e bir çift daha girer (+0,5–1 saat). Yanıt 28 Aralık'a kadar isteniyor.
- `o7-account-person-link.md` satır 153 hâlâ eski sırayı yazıyor; düzeltilmeli.

### 3.7 Çalışan sürüm 7: ayrı onay ve etkisi

Ç DL-4'ün iş metni incelemesi (H-1) pakette bir çelişki buldu: servis gönderim ortasında durursa Ayşe'nin isteği **numarasız** onaya gidebilir. Sürüm 7'nin **tam metni yazıldı**:
`work-packs/hcm-employee/MOD-0251-REV7-FULL-DRAFT.md` (`9a42a2aa…`). Bağımsız incelemesi **UYGUN**. Bu bir onay değildir; onaylı paket dosyası değişmedi.

- **DL-1, DL-2 ve DL-3 sürüm 6 ile yazılır;** beklemez. DL-4, DL-5 ve DL-6 sürüm 7'nin ayrı «onayla» sözünü bekler.
- **Saat:** DL-4 8,5–12,5 (7–10 idi), DL-5 9,5–15,25 (7–11 idi), DL-6 4,5–7 (4–6 idi); üçü 22,5–34,75. 10 Ocak'tan önce +4,5–7,75 saat; %30 payla yaklaşık 8 plan saati.
- **10 Ocak'tan sonraya kalan:** aynı adı taşıyan 1000'den çok kişi kuralı (M-5), 0,25–0,75 saat. O güne dek böyle bir istek beklemede kalır; uyarı nedeni göstermelidir.
- **Sıra:**
  1. Tam metin ayrı bir taslak dosyada yazıldı ve incelendi (bitti).
  2. «onayla» bu metnin özetiyle, **DL-3'ü beklemeden** istenir (hedef 29 Aralık, en geç 2 Ocak sabahı).
  3. Paket dosyası çalışılan dala **DL-3 kabul edildikten sonra** alınır (planda 2 Ocak). Erken alınırsa sürüm 6'nın onayı düşer ve DL-1, DL-2, DL-3 dağıtılamaz.
  4. Ç DL-4 ondan sonra, aynı gün başlar.

| Sürüm 7 ne zaman onaylanır | Kod biter |
|---|---|
| 2 Ocak sabahı ya da daha önce (plan) | 6 Oca |
| 3 Ocak | 7 Oca |
| 4 Ocak | 8 Oca |
| 5 Ocak | 9 Oca |

**İşler ekten büyük çıkarsa** (12 saat, oran 1,0, onay zamanında):

| Ekin toplamı (orta değer) | Plan saati | Pay | Biter |
|---|---|---|---|
| Ek olmasaydı (sürüm 6) | 213,80 | 26,20 | 6 Oca |
| **+6,1 (plan; 4,5–7,75'in ortası)** | 221,80 | 18,20 | 6 Oca |
| +7,75 (ekin üst ucu) | 223,90 | 16,10 | 6 Oca |

Üç dilim plandakinden toplam 4 paket saati uzun sürerse kod 7 Ocak'ta biter ve birleştirme 8 Ocak'a kayar.

### 3.8 Hangi ön koşul 10 Ocak için gerekmez

| Ön koşul | Durum |
|---|---|
| Ö-1, Ö-2, Ö-4, Ö-5, Ö-6, Ö-9, Ö-10, E-5 | **Gerekir;** hepsi Çalışan içindir |
| Ö-3 | Dört çift gerekir; ilk üçü 30 Aralık'ta, dördüncüsü 5 Ocak'ta. Beşinci çift (İzin'in çalışan özeti) gerekmez |
| MOD-0033-FU05 | **Gerekir;** dördüncü çift onu bekler |
| Ö-7, Ö-8, Çalışan rolü, P-5, P-7 | Gerekmez; İzin'le birlikte 11 Ocak'tan sonra |

## 4. Karar noktaları

**Ölçü:** hız oranı = başlatmadan kabule geçen hat saati ÷ plan saati. Onay bekleme ve kapalı bilgisayar ayrı yazılır, orana girmez.
**Tek sayı:** `günlük saat ÷ hız oranı`. Gereken = kalan plan saati ÷ (iki hat × 10 gün):

| Tek sayı | Karar | Hesap |
|---|---|---|
| 12 ve üstü | **Plan sürer.** Pay gerçekten kalırsa ve sürüm 16 onaylıysa İ DL-1 ve DL-2 | 221,80 saat → 11,1 |
| 11,3–12 | **Plan sürer**, ek iş alınmaz | Zincir yüzünden en az 11,3 gerekir (sıralama hesabı) |
| 10,5–11,3 | Kod 7 Ocak'ta biter: sahibe sorulur, birleştirme 8 Ocak'a kaysın mı | Sıralama hesabı |
| 10,5'in altı | Sahibe sorulur: birleştirme daha çok mu kaysın, kapsam mı küçülsün (C, §3.2) | Sıralama hesabı |

Sınıra yakınsa 30 Aralık'ta yeniden ölçülür. Örnek: günde 10 saat ve oran 0,85 → 11,8: plan sürer.
Plan saatleri: Ç DL-1 11,70; S28-P1 ve P2 5,00'er; Ö-1 taşıma 3,90.

| Ne zaman | Ölçülecek sayılar | Karar |
|---|---|---|
| **28 Aralık akşamı** | Ç DL-1, S28-P1 ve S28-P2'nin oranı; hat başına gerçekten çalışılan saat (iki günde en az 24 beklenir); iş başına kabul koşusu ve yük yüzünden tekrar sayısı; Windows'ta bir derleme ve test süresi | Yukarıdaki tablo; 11,3'ün altındaysa sahibe sorulacak seçenekler hazırlanır |
| **29 Aralık öğlen** | Ç DL-1 kabul edildi mi; FU06 ve Ö-3'ün iki eki onaylı mı; öteki eklerin incelemesi bitti mi; kimlik tarafı **FU05** için gün verdi mi; FU08'in birleştirme günü | Ç DL-1 kabul edilmediyse sahibe sorulur. FU06 sabah onaylanmadıysa birleştirmenin 8 Ocak'a kayacağı sahibe aynı gün söylenir |
| **30 Aralık akşamı** (kesin karar) | Kabul edilen işlerin plan saati toplamı (planda 95,60, başlamış işler dahil); bütün işlerin oranı; Ö-1, Ö-3 ve Ö-4 onaylı mı | Üçü onaylıysa yukarıdaki tablo uygulanır. FU06 31 Aralık sabahı gelirse plan ancak birleştirme 9 Ocak'a kayarsa sürer. Biri o sabaha da yetişmeyecekse sahibe sorulur |
| **31 Aralık akşamı** | FU05: onay satırı ana dalda mı, kod dalı görülüyor mu, kimlik tarafı 4 Ocak için gün verdi mi | Görülüyorsa beklenir. Görülmüyorsa 2 Ocak sabahı kod hattı yazar (§3.5, yol 2). İkisi de olmazsa sahibe aynı akşam söylenir: ya birleştirme kayar ya da gerçek çalışan taslakta kalır |

**Planda 28 Aralık akşamı bitmiş olanlar:** Ç DL-1, Ç DL-2, Ö-5, Ö-6, Ö-9, T S28-P1, T S28-P2, T S28-P3, T S28-P4.
**30 Aralık akşamı:** Ç DL-1, Ç DL-2, Ç DL-3 yazım, Ö-1 taşıma, Ö-1 kalan, Ö-3 dizin çifti, Ö-3 çift 2–3 ve 0018, Ö-5, Ö-6, Ö-9, Ö-10, T S28-P1, T S28-P2, T S28-P3, T S28-P4, T OC-01.

Kodun başlangıcı kayarsa dört nokta da aynı kadar kayar.

## 5. Geçici çalışan kaynağı: öneriden çıktı

Seçenek olarak kalır: İzin, Çalışan modülünü beklemeden pozisyon atamasından "çalışan" bilgisini okuyabilir. Net 5,5–9 saat ekler, sonradan veri aktarması ister; iki bağımsız
görüş "yapılmasın" dedi. Yalnız 10 Ocak'ta gerçek izin istemek şart olursa açılır (`leave-interim-employee-source-draft-2026-12-25.md`).

## 6. Bugün, onay beklemeden yapılabilecek hazırlık

Belge işidir; ürün kodu ve push yoktur. Sıra, bekletme gücüne göredir:

1. **FU06 yeni sürümünün taslağı, MOD-0033 ve MOD-0018 ekleri hazır ve UYGUN;** numara sözlerinden sonra paketlere işlenir. Ardından Ö-4, Ö-10 ve Ö-2 ekleri; Ö-4 ve izin metninin açık bulguları kapanmalı. Ö-3 ve Ö-4'ün
   kimlikleri ayrılacak. MOD-0290-FU08'in ve FU05'in ana dala giriş günü sorulur.
2. İzin sürüm 16: FU06 metni bittikten **sonra** hazırlanır.
3. Toplantı taslağı sürüm 6'nın kısa incelemesi ve paket eki; S28 iş metinlerindeki açık bulgular. Zaman Çizelgesi eki hazır; sahibin yedi kararı bekleniyor.
4. İş metinleri: Ç DL-1 v0.5, DL-2 v0.4, DL-3 v0.3 ve DL-4 v0.2 metin olarak UYGUN; DL-4 sürüm 7 onayını bekler. Sırada Ç DL-5, DL-6 ve Zaman K0–K9; İzin'inkiler sonra.
5. İ DL-1 ve DL-2 iş metinleri; 6 Ocak'ta boş hat beklemesin.
6. §3.4'teki dosya kuralının iş metinlerine yazılması.
7. Kimlik tarafına üç soru: **FU05'in günü**, Ö-7'nin günü ve sözleşmesi, Ö-3'ü kim yazar.
8. Canlıya çıkış listesi yazıldı (`four-modules-go-live-and-data-entry-2027-01.md`); içindeki "bilinmiyor" satırları yayın sorumlusuna sorulur.

## 7. Doğrulanmayanlar

- Hız oranı bu iş için ölçülmedi; ilk ölçü 28 Aralık'tadır. "Düşük, orta, yüksek" sözleri tahmine dayanır, gözlem değildir.
- FU05'in kod dalı 25 Aralık'ta görülmedi (son çekilen bilgiye göre); kimlik tarafının günü bilinmiyor. Ç DL-6'nın %80–%20 bölünmesi bizim varsayımımızdır.
- Windows, canlı veritabanı, birleştirme isteği 576 ve kimlik tarafının teslim günü ölçülmedi.
- Ön koşul taslakları: Ö-1 (FU06), MOD-0033 ve MOD-0018 ekleri tam metin olarak UYGUN; Ö-2, Ö-5, Ö-6, Ö-8, Ö-9 ve Ö-10 UYGUN; Ö-4, Ö-7, E-5 ve izin metni KOŞULLU; düzeltildiler, yeniden incelenmediler. Bu bir onay değildir. Ö-4c üst uçta (11,05 plan saati) çıkarsa yine 6 Ocak'a sığar, pay 0,95 saate iner.
- Dosya çakışması yalnız belgelerdeki listelerden ölçüldü; Ö-4 ve OC işlerinin bağımlılık kaydına satır ekleyip eklemeyeceği yazılı değil.
- CT dalı taramasını CT yaptı; bu planı yazan yinelemedi.
- "Neyi yapamaz" tabloları paketlerden ve Ocak taslaklarından yazıldı; canlı ekranda denenmedi.
- MOD-0290-FU08'in ana dala ne zaman gireceği bilinmiyor.
- "Paket yok" sonucu paket adları, durumları ve metin aramalarına dayanır; her paket baştan sona okunmadı.
- Toplantı taslağı sürüm 6'nın sürüm 5'ten farkı ayrıca incelenmedi; saatleri ondan alındı.

## 8. Sürüm 5'ten farkı

| Konu | Sürüm 5 | Sürüm 6 |
|---|---|---|
| Kapsam | B2 öneri; B, A ve C açık | **Sahip B2'yi seçti;** ötekiler tek kısa bölüm (§3.2) |
| MOD-0033-FU05 | Yalnız sıra notu | Ayrı iş satırı (§1.2), §3.5, kendi karar noktası: 31 Aralık akşamı |
| Ö-3 çiftleri | Dördü 30 Aralık'ta; çift FU05'ten önce | İlk üçü 30 Aralık'ta; dördüncüsü FU05'ten sonra, 5 Ocak'ta |
| Ö-3 saati | 6–9 | 7–11 (MOD-0033 3–5, MOD-0018 4–6) |
| Ö-1 saati | 12–19 | 12,5–20 |
| Zaman Çizelgesi | Kod 26,5–28,5 | Kod 27,75–30,5; kurulumla 33,75–36,5 |
| Çalışan sürüm 7 eki | +4,25–7,25; tam metin yok | +4,5–7,75; tam metin UYGUN |
| Ç DL-6 | Tek parça | Yazım 5 Ocak, kabul 6 Ocak |
| Plan saati, pay, bitiş | 216,70 · 23,30 · 6 Oca | **221,80 · 18,20 · 6 Oca** |
| Gereken günlük saat ÷ oran | En az 11 | En az 11,3 |

## Dayanak

`docs/records/reviews/four-modules/2026-12-25-critical-pack-drafts-review.md` ve `…-v2.md` · `2026-12-25-schedule-review-v4.md` ve önceki üçü · `docs/records/reviews/MOD-0251/2026-12-25-HCM-EMP-DL4-v0.1-prompt.md` ·
`work-packs/hcm-employee/MOD-0251-REV7-FULL-DRAFT.md` (`9a42a2aa…`) ve incelemesi `…-REV7-FULL-DRAFT-v2.md` · `work-packs/hcm-time-entry/PACK-ADDENDUM-DRAFT.md` (`b87091c5…`) · `MOD-0251-core-hr-employee-master.md` · `MOD-0280-FU02-leave-absence-management.md` sürüm 15 ·
`leave-o12-ready-text-2026-12-25.md` · `four-modules-prereq-drafts/` ve incelemeleri `2026-12-25-prereq-drafts-review.md`, `…-v2.md` · Toplantı `JANUARY-2027-SCOPE-DRAFT.md` sürüm 6 · Zaman Çizelgesi `JANUARY-2027-SCOPE-DRAFT.md` sürüm 3 (`40e25f3a`) · S28 iş metinleri `MG-MEET-S28-P1…P4` (v0.3 dosya listeleri, v0.4) ·
`four-modules-2027-01-10-work-ledger.md` · `control-tower-operating-card.md` (S-99, S-115, S-117) · `execution/approvals/` · `cross-module-change-consent.md` ·
deneme deposu `lane/mod-0023-restricted-content` @ `e604ddb08` (yalnız okundu). Toplamlar Python ile hesaplandı.
