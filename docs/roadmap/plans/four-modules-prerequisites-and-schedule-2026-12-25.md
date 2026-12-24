# Dört modül: izinler, ön koşullar ve gün gün iş sırası (10 Ocak 2027)

> **Sürüm 2, 2026-12-25. Öneri; onay değil.** Kod, başka modüle dokunma, push, birleştirme ya da canlıya çıkış izni vermez.
> Kod ve belgeler okundu; servis, test ve ekran çalıştırılmadı. **Bütün saatler tahmindir.** Ölçülen yerde "ölçüldü" yazar.
> Kısaltma: Ç = Çalışan (MOD-0251), İ = İzin (MOD-0280-FU02), T = Toplantı (MOD-0357), Z = Zaman Çizelgesi (MOD-0280-FU01), Ö ve P = ön koşul.
> Sürüm 1'in bağımsız incelemesi KOŞULLU çıktı; değişenler §8'de.

## Kısa cevap

| | **A: hepsi** | **B: önerilen** | **C: son çare** |
|---|---|---|---|
| Çalışan | Tam, hesap bağı ve Görev Merkezi kartıyla | Taslak, onay, numara, işe başlama günü aktifleşme | Yalnız taslak |
| İzin | Gerçek kullanım | Bütün ekranlar, **deneme verisiyle** | B ile aynı |
| Toplantı | A katmanının tamamı | A katmanının tamamı | S28, davet saati ve kendi taslağının "inmez" dediği işler |
| Zaman Çizelgesi | K1–K8 | K1–K3 | K1–K3 |
| Plan saati | 269,60 | **230,10** | 152,50 |
| Kod biter, 12 saatlik günle | 9 Oca | **6 Oca** | 3 Oca |
| 6 Ocak'a yetişme hissi (tahmin) | Düşük | Orta | Yüksek |

- **Öneri: B'ye söz verilsin.** Hat B'yi bitirince durmaz; A'nın kalan 39,50 saati sırada hazırdır.
- **Pay az:** 27 Aralık – 6 Ocak arasında iki hatta 240 saat var; B'den sonra 9,90 saat kalır.
- **İlk engel kod değil, onaydır.** Eksik paketlerin onayı iki gün kayarsa B 8 Ocak'a kayar.
- 10 Ocak Pazar. 7 Ocak birleştirme, 8 Ocak Cuma canlıya çıkış, 9–10 Ocak veri girişi ve deneme.

## Sahibin sözleri: B için en az liste

**26 Aralık'ta gerekenler** (gelmezse 27–28 Aralık'taki işler başlamaz):

| No | Söz | Gelmezse |
|---|---|---|
| 1 | "B'ye söz veriyorum, yer kalırsa A'ya devam." | Sıra kesinleşmez |
| 2 | **Kim yazar, kim onaylar?** Paketin onay satırını yazan ile onaylayan iki ayrı kişi olmalı; araç aynı kişiyi reddeder. Aynı ayrım 7 Ocak birleştirmesinde de geçerli | **Hiçbir modülün onayı yazılamaz** |
| 3 | Çalışan paketi sürüm 6: «onayla» | Ç DL-1 27 Aralık'ta başlamaz |
| 4 | Toplantı: 4–6 tür elle girilebilsin; S28 başlasın; taslaktaki kararlar öneri gibi olsun (A katmanı için 1, 2, 3, 4, 7, 9 ve 13) | S28 başlamaz; paket eki yazılamaz |
| 5 | İzin: karttan ret kapansın (O-12, öneri: evet), "Devret" kapansın (öneri: evet) | Sürüm 16 yazılamaz; İzin'in hiçbir dilimi başlamaz |
| 6 | Zaman Çizelgesi: eksik hafta uyarıyla gönderilebilsin (5); kapsam B'de K1–K3, yer kalırsa hepsi (7) | Paket eki yazılamaz |
| 7 | Küçük izinler: Ö-5, Ö-6, Ö-9 yazılsın | Ç DL-2 ve DL-3 beklemeye girer |
| 8 | Gece ve hafta sonu kod yazılabilsin; Windows kurulumu; CT dalı ve onay motorunun deneme dalı GitHub'a gönderilsin | 12 saatlik iki hat kurulamaz |
| 9 | MOD-0023-FU06 numarası gizli içerik işinde kalsın (§1.4) | Ö-1 paketi kesinleşmez |

**Sonra gerekenler:**

| En geç | Söz | Gelmezse |
|---|---|---|
| 28 Aralık sabahı | İzin sürüm 16: «onayla» (kısa inceleme bitince; ortak dosya izinleri aynı sözün içinde) | Hat boş kaldığında yazılacak İzin işi olmaz |
| **29 Aralık sabahı** | Yazılıp incelenen sekiz eke «onayla»: Ö-1, Ö-2, Ö-3 (iki ek: MOD-0033 ve MOD-0018), Ö-4, Ö-10, Toplantı, Zaman. Ö-3'ün çifti MOD-0033-FU05'ten önce girsin mi (öneri: evet). Yanında: `.antigravity` kural tablosuna `EMP` satırı, onay şablonu dosyası, rol ekranı sözlüğü, Zaman Çizelgesi'ndeki bir test | B her gün için bir gün kayar |
| 2 Ocak | A-3: yanlış onaylanan çalışan nasıl düzeltilir (öneri: ikinci kişinin onayıyla hatalı kaydı kapatma) | Ç DL-6 durur |
| 5 Ocak | Arayüz istisnası: iki satır | Çalışan ekranları ana dala giremez |
| 7–8 Ocak | Birleştirme ve canlıya çıkış; canlı ölçümü (veritabanı kümesi, disk şifrelemesi), yedek | Canlıya çıkılmaz |

**Yalnız A için, en geç 4 Ocak:** kimlik tarafından Ö-7'nin teslimi; Ö-8 ile P-5 kartı için «onayla» ve MOD-0024 dosyalarına yazma izni;
Çalışan kartında "Onayla" kalsın mı (A-16).

Onay satırının CT dalında durması yeter; koda başlamak için ana dala girmesi gerekmez (S-115: `POLICY-BRANCH-START.md`, `prompt_gate.py`).
Tek istisna İzin paketidir: kendi metni satırı ana dalda ister. Hazır düzeltme sürüm 16 metnindedir (`leave-o12-ready-text-2026-12-25.md`, "O parçası").

## 1. İzin tablosu

**Nasıl ölçüldü:** paketin bugünkü sha256'sı `execution/approvals/approvals.tsv` satırlarında arandı (dal ve `origin/main` `b321fb4b6`).
"Onaylı" = bugünkü sürümün satırı var. "Eski" = satırı yok ve paket, onay kuralı 2026-10-19'da başlamadan önce son kez değişmiş; kurala göre eski onayı düşmez.
Bir dosya birden çok işte geçiyorsa izin ilk satırda bir kez istenir. "Kod hattı" = kodu yazan ajan; izni yalnız sahip verir.

### 1.1 Dört modülün kendi paketi

| Paket | Bugünkü sürüm onaylı mı | Eksik adım |
|---|---|---|
| Çalışan, sürüm 6 `c6cfa1f8` | **Hayır** (onaylı olan sürüm 5) | «onayla». İnceleme UYGUN |
| İzin, sürüm 15 `adb7ff27` | **Hayır** (onaylı olan sürüm 10). İnceleme UYGUN | O-12 kararı ve "Devret" kararı; ikisi yeni sürüm (16) açar; F-107…F-109 ve "onay satırı ana dalda olsun" cümlesi orada düzelir; kısa inceleme; «onayla» |
| Toplantı `ee542bf9` | **Evet**; S28'i kapsar | OC işleri pakette yok. Ocak taslağı sürüm 6 `d54101c5` henüz incelenmedi (sürüm 5: KOŞULLU; bulguları sürüm 6'da işlendi). Paket eki, inceleme, «onayla» |
| Zaman Çizelgesi `6e95726d` | **Hayır** (onaylı olan `120caffe`) | K1–K8 için paket eki, inceleme, «onayla». Ocak taslağı sürüm 1 (`2aed1c45`) yazıldı, incelenmedi |

### 1.2 Ön koşullar (başka modülde yazılacak iş)

| No | Ne | Modül | Neden (örnek) | Bekleyen iş | Saat | Kim yazar | Paketi ve onayı | Eksik adım |
|---|---|---|---|---|---|---|---|---|
| Ö-1 | Onay motorunda gizli içerik kuralı, İK servis yolu | MOD-0023-FU06 | İşe giriş gerekçesi ortak onay geçmişine yazılmasın | Ç DL-4; taşıma parçasını Ö-4a da bekler | 11–17 | Kod hattı | 🟠 Yalnız deneme deposunda; durumu `ready-for-dev`, **onay satırı bulunmadı** | Dalı GitHub'a gönderme izni; kimlik çakışması (§1.4); yeni sürüm (A-17); inceleme; «onayla» |
| Ö-2 | `EMP` çalışan numarası | MOD-0040-FU02 | Ayşe'nin numarası ortak servisten gelir | Ç DL-4 | 1–2 | Kod hattı | 🟠 Var, onaylı; `EMP` yok | Paket eki ve «onayla»; `.antigravity` kural tablosuna bir satır (ayrı sahip onayı) |
| Ö-3a | Servis kimliği: dört servis–alıcı çifti; İzin için Platform → HCM eki | Çalışan paketi MOD-0018 diyor; çift tablosunu **MOD-0033** paketleri (FU03, FU04) yönetiyor | İK servisi "Ayşe rehberde var mı?" diye sorabilsin | Ç DL-3 (dizin çifti), DL-4…6, DL-9; İ DL-4, DL-16 | Ö-3b ile 6–9; İzin eki 0,5–1 | Kod hattı ya da kimlik tarafı | 🔴 **PAKET YOK**: her yeni çift ayrı onay ister. Taslak metin hazır (`o3-service-pairs.md`) | MOD-0033 eki: kimlik ayrılır, inceleme, «onayla»; MOD-0033-FU05 ile sıra |
| Ö-3b | Onaylayıcı adayları; "bu kişi şu izinleri taşıyor mu" | MOD-0018 | Onay, izni alınmış kişiye gitmesin | Ç DL-4, DL-5 | Ö-3a satırında | aynı | 🔴 **PAKET YOK**: aynı taslakta | MOD-0018 eki: ayrı kimlik, inceleme, «onayla» |
| Ö-4a | Kişi, birim ve pozisyonu servis kimliğiyle okuma | MOD-0288 | Formda "Ayşe" yazınca aynı kişi ikinci kez açılmasın | Ç DL-3, DL-5 | 3,5–5 (Çalışan paketinde 3–4; Türkçe harf eşlemesi eklendi) | Kod hattı | 🔴 **PAKET YOK**: ana paket `done`, eski; bu işi kapsamıyor. Taslak metin hazır (`o4-people-directory.md`) | Ö-4a, 4b, 4c için **tek** ek; `hr-future` dalındaki eski MOD-0288-FU02 taslağının yerini aldığı yazılır; inceleme, «onayla» |
| Ö-4b | Kişi açma, etkinleştirme, pasifleştirme | MOD-0288 | Onaylanan Ayşe rehbere kendiliğinden girsin | Ç DL-5, DL-6 | 3,5–5,5 | Kod hattı | 🔴 **PAKET YOK** (aynı paket) | aynı |
| Ö-4c | Kullanılan pozisyon ve birimi koruma | MOD-0288 | Ayşe'nin pozisyonu yanlışlıkla silinmesin | Hiçbiri; ilk aktif çalışandan önce biter | 3–4 | Kod hattı | 🔴 **PAKET YOK** (aynı paket) | aynı |
| Ö-5 | Şirketin saat dilimini servislere açma | Platform; sahibi Çalışan paketinde adıyla yazmıyor, bugünkü kod MOD-0024'ün takvim işiyle gelmiş | "Bugün" İstanbul'a göre hesaplansın | Ç DL-3…6 | 0,5–1 | Kod hattı | 🔴 **PAKET YOK**: kapsayan paket bulunmadı | Sahip modül seçilir; küçük iş olduğu için yalnız başka modül izni yeter mi, sahip söyler |
| Ö-6 | Üç yeni çalışan izni | MOD-0018 | "Bütün şirketleri gör" kimseye kendiliğinden verilmesin | Ç DL-2, DL-3, DL-8 | 1–2 | Kod hattı | 🟡 Ana paket eski; bu işi anmıyor. Emsal: İzin'in üç anahtarı yalnız sahip izniyle eklendi | Başka modül izni |
| Ö-7 | Hesap ile kişi bağı | MOD-0360 | Ayşe girince yalnız kendi iznini görsün | Ç DL-8, DL-9; İ DL-4 | 3,5–5,5 | **Kimlik tarafı** (işi kabul etti) | 🔴 **PAKET YOK**: ana paket `done`; FU01 tedarikçi, FU02 oturum içindir | Teslim günü ve sözleşme cevabı; yeni ek paket ve «onayla» |
| Rol | Çalışan rolünün kendiliğinden gelmesi | MOD-0018 / MOD-0360 | İzin isteme yetkisi elle verilmesin | İzin'in rahat açılışı; o güne dek rol elle verilir | tahmin yok | **Kimlik tarafı** | 🔴 **PAKET YOK**: kapsayan paket bulunmadı | Ö-7 ile birlikte |
| Ö-8 | Görev Merkezi'nde işe giriş kartı | MOD-0024 (WC1) | Kartta "sebep yaz" kutusu çıkmasın | Ç DL-7 | 2–4 | Kod hattı | 🟠 Paket var; kuraldan sonra değişmiş, **onay satırı yok** | Pakete kayıt, inceleme, «onayla», izin |
| P-5 | Görev Merkezi'nde izin kartı (O-12, A yolu) | MOD-0024 (WC1) | Yönetici karta "hasta" yazıp sağlık bilgisi bırakmasın; talep başka bölüme devredilmesin | İ DL-4 (yalnız A) | 1–2 | Kod hattı | 🟠 Ö-8 ile aynı paket | **Yalnız O-12 "Evet" ya da "Devret kapansın" çıkarsa:** MOD-0024'ün beş dosyasına yazma izni; önce WC1 paketine ve DCP-004'e yazılır. Ö-8 ile **tek seferde** istenir |
| Ö-9 | Çalışan sayfalarının menü ve izin listesi | Platform, modül kaydı | Yeni sayfalar menüde ve rol ekranında görünsün | Ç DL-2 | 0,5–1 | Kod hattı | 🟡 Ayrı paket yok; içerik Çalışan paketinde yazılı | Başka modül izni |
| Ö-10 | Şirket denetimini servis kimliğiyle okuma | MOD-0220 | Karar anında Ayşe'nin şirketi hâlâ açık mı | Ç DL-5 | 1,5–3 | Kod hattı | 🟠 Var, onaylı; servis kimliğini anmıyor | Paket eki, inceleme, «onayla», izin |
| P-7 | İzin için ağ geçidi rotası (`ocelot.json`) | Ağ geçidi | Tarayıcı İzin servisine ulaşsın | İ DL-10 ve ekranlar | 0,5 | Yalnız `integration-agent` | Ayrı paket gerekmez; İzin paketinde yazılı | İzin «onayla»sı ve ayrı görev |

### 1.3 Başka modülün dosyasına yapılacak küçük değişiklikler

Bunlar ayrı paket istemez; saatleri ilgili işin içindedir ve kod hattı yazar.

| Dosya | Sahibi | Neden (örnek) | Bekleyen iş | Eksik adım |
|---|---|---|---|---|
| `WorkflowTemplateCatalog.cs` ve güvenilir başlatma listesi | MOD-0023 | "İşe giriş onayı" şablonu tanımlansın | Ç DL-4 | Başka modül izni; Ö-1 ile aynı anda istenir |
| `tests/ui-compliance-baseline.tsv`, iki satır | MOD-0286 | Adım adım form standart listeden farklı | Ç DL-2, DL-3 | Sahibin iki ayrı izni; birleştirmeden önce |
| İzin'in Platform'daki kendi klasörleri; ortak kayıt dosyalarına ek satır; `Services/Leave/**`; `BackgroundJobContractsTests.cs` | Platform | İzin, Platform servisinin içinde yaşar | İ'nin sunucu dilimleri | 30 Ekim izni yalnız eski dilimleri kapsar; İzin «onayla»sında adıyla yenilenir (P-1) |
| `HumanCapitalManifestProvider.cs`, bir satır | Eski İnsan Kaynakları modülü | Eski "Time, Attendance & Leave" menüsü gizlensin | İ DL-11 | Aynı «onayla» içinde (P-1) |
| Rol ekranı sözlüğü: `RoleAssignments/_IndexL10n.cshtml` ve 7 dil dosyası | MOD-0018 | "Tüm toplantıları yönet" yetkisinin adı görünsün | T OC-01 | Başka modül izni |
| `TimeEntry/TimesheetNotificationHttpMongoTests.cs`, bir test | Zaman Çizelgesi (MOD-0280) | Yarınki toplantının tutanağı yayımlanamasın kuralı bu testi kırar; test saati toplantı gününe alınır, ürün kodu değişmez | T OC-13 | Test dosyasına yazma izni |
| Ortak yardım dosyaları, `page-help-ledger.md`; `backbone-custom.css` | Ortak | Zaman Çizelgesi'nin yazılı yardımı ve telefon görünümü | Z K1, K4, K5 | Aynı anda başka yazan varsa sıra; kule düzenler |

Şimdi **istenmeyecek** izinler: iptal postasının şablonu ve ortak denetim listesi (Toplantı B katmanı), kişi uygunluğu (C), izin gününün
çizelgede görünmesi (iki pakete ek ister). Hiçbiri bu planda yok.

### 1.4 Belgelerde bulunan iki uyuşmazlık

1. **MOD-0023-FU06 kimliği iki işe ayrılmış.** Deneme deposunda "gizli içerik ve İK servis yolu"; ana daldaki
   `docs/records/decisions/2026-12/mod0168-fu01-owner-decisions-01.md` (satır 40) aynı kimliği "görevi yalnız başlatan iptal eder" işine
   vermiş. Taşımadan önce biri yeni kimlik almalı. Deneme deposunda kod hazır olduğu için öneri: gizli içerik işi FU06 kalsın.
2. **Ö-3'ün sahibi.** Servis–alıcı çiftleri MOD-0018'in değil, MOD-0033 paketlerinin konusu. Aynı tabloya dokunacak MOD-0033-FU05 de
   ana dala girmemiş bir dalda bekliyor; sıra kimlik tarafıyla kararlaştırılmalı.

## 2. Çalışma varsayımları

- **İki hat, 27 Aralık'tan başlayarak her gün 12 saat; 1 Ocak boş.** Gece de çalışılır. Bu düzen denenmedi: 1 Kasım'dan beri kod commit'lerinin %10'u
  gece, %7'si hafta sonu atılmış (inceleme ölçtü).
- **Plan saati** = paketteki alt ve üst ucun ortası, artı %30 inceleme payı. Toplantı ve Zaman Çizelgesi'ne pay eklenmez; saatlerinin içindedir.
- **Hız oranı** = gerçekten geçen hat saati ÷ plan saati. İnceleme, git geçmişindeki benzer işlerden 0,6–1,0 aralığını çıkardı; doğrudan bir ölçüm yok.
- **İzinlerin geldiği gün:** Çalışan, S28, Ö-5, Ö-6, Ö-9 27 Aralık; İzin 28 Aralık; öteki bütün ekler 29 Aralık; Ö-7 4 Ocak.
- **Çakışma:** aynı servis alanına aynı anda tek hat yazar; Platform içinde ayrı klasörler yan yana yazılabilir. Başka alandaki iş ertesi gün kullanılır.
  Platform'a hiç yan yana yazılamazsa B 9 Ocak'a kayar.
- **Üçüncü hat yok:** işletim kartı en çok iki işçiye izin veriyor.
- Ç DL-3 sahte sunucuyla yazılır, kabulü gerçek uçları bekler; paket buna açıkça izin veriyor. Yazım ve kabul CT'ce %80–%20 bölündü.
- **Saatlere girmeyenler:** paket yazımı (Toplantı eki 6–12, Zaman eki 2–4 saat; ötekiler tahmin edilmedi), Ö-7 ve Çalışan rolü (kimlik tarafı), Zaman Çizelgesi
  kurulumu ve denemesi (6 saat), elle posta denemesi, makine yükü yüzünden tekrarlanan testler, birleştirme, canlıya çıkış.

| Grup | A paket saati | A plan saati | B paket saati | B plan saati | C paket saati | C plan saati |
|---|---|---|---|---|---|---|
| Çalışan | 45–68,5 | 73,80 | 37,5–56,5 | 61,10 | 17,5–26,5 | 28,60 |
| Ön koşul | 35,5–57 | 60,30 | 32–50 | 53,45 | 9,5–15,5 | 16,35 |
| İzin | 31,5–52,5 | 54,75 | 26,5–44,5 | 46,30 | 26,5–44,5 | 46,30 |
| Toplantı | 43,5–70 | 56,75 | 43,5–70 | 56,75 | 37,5–60 | 48,75 |
| Zaman | 23,5–24,5 | 24,00 | 12–13 | 12,50 | 12–13 | 12,50 |
| **Toplam** | 179–272,5 | **269,60** | 151,5–234 | **230,10** | 103–159,5 | **152,50** |

Paket saati = belgelerdeki alt–üst uç. Toplantı taslağını inceleyenin sayısı 3,5–4,5 saat daha yüksektir (47–74,5).

### Hız değişirse kod ne zaman biter

| Hız oranı | Günde 8 saat | Günde 10 saat | Günde 12 saat |
|---|---|---|---|
| 1 | A 14 Oca · **B 11 Oca** · C 7 Oca | A 11 Oca · **B 8 Oca** · C 5 Oca | A 9 Oca · **B 6 Oca** · C 3 Oca |
| 0,8 | A 11 Oca · **B 8 Oca** · C 5 Oca | A 8 Oca · **B 6 Oca** · C 3 Oca | A 6 Oca · **B 5 Oca** · C 2 Oca |
| 0,6 | A 7 Oca · **B 6 Oca** · C 3 Oca | A 6 Oca · **B 4 Oca** · C 2 Oca | A 5 Oca · **B 3 Oca** · C 2 Oca |

Hepsinde işler §3'teki sırayla yapılır. B'nin son kod günü 6 Ocak'tır; günde 10 saatte oran en çok 0,8, günde 8 saatte en çok 0,6 olmalıdır. Tabloda 1 = plan saati aynen tutar.

## 3. A ve B: tek sıra

İki senaryo aynı sırayı izler. **+** işaretli işler yalnız A'dadır; B'nin işi varken onlara geçilmez, hat boş kalırsa yapılır. İzin'in başka modül beklemeyen
dilimleri de boş kalan hatta öne alınır. ✓ = o gün biter. Oran 1,0, günde 12 saat:

| Gün | Hat 1 | Hat 2 | Günün saati | Biriken |
|---|---|---|---|---|
| 27 Ara Paz | Ç DL-1✓ | Ö-6✓, Ö-9✓, Ö-5✓, T S28-P1✓, T S28-P2 | 23,70 | 23,70 |
| 28 Ara Pzt | Ç DL-2✓, Ç DL-3 yazım | T S28-P2✓, T S28-P3✓, T S28-P4✓, İ DL-1 | 24,00 | 47,70 |
| 29 Ara Sal | Ç DL-3 yazım✓, Ö-3 dizin çifti✓, Ö-3 kalan | İ DL-1✓, Ö-1 taşıma✓, Ö-1 kalan | 24,00 | 71,70 |
| 30 Ara Çar | Ö-3 kalan✓, Ö-10✓, T OC-01✓, İ DL-2 | Ö-1 kalan✓, Ö-4a | 24,00 | 95,70 |
| 31 Ara Per | İ DL-2✓, İ DL-3✓, T OC-02✓, T OC-03 | Ö-4a✓, Ö-2✓, Ö-4b✓, İ DL-19✓, İ DL-5 | 24,00 | 119,70 |
| 1 Oca Cum | — | — | 0,00 | 119,70 |
| 2 Oca Cmt | T OC-03✓, Ç DL-3 kabul✓, Ç DL-4 | İ DL-5✓, Z K1–K3 | 24,00 | 143,70 |
| 3 Oca Paz | Ç DL-4✓, Ç DL-5 | Z K1–K3✓, T OC-10a✓, T OC-04 | 24,00 | 167,70 |
| 4 Oca Pzt | Ç DL-5✓, Ç DL-6✓, Ç düzeltme (A-3) | T OC-04✓, İ DL-6✓, İ DL-7✓, P-7 rota✓, T OC-11a | 24,00 | 191,70 |
| 5 Oca Sal | Ç düzeltme (A-3)✓, T OC-06✓, T OC-13✓, T OC-14a | T OC-11a✓, İ DL-10✓, İ DL-11✓, İ DL-8✓, İ DL-14✓, İ DL-12 | 24,00 | 215,70 |
| 6 Oca Çar | T OC-14a✓, Ö-4c✓, **+** Ç DL-8 | İ DL-12✓, İ DL-13✓, İ DL-15✓, **+** Ö-3 eki✓, **+** Z K4–K8 | 24,00 | 239,70 |
| 7 Oca Per | **+** Ç DL-8✓, **+** Ç DL-9✓, **+** P-5 kart✓, **+** İ DL-9✓ | **+** Z K4–K8✓, **+** Ö-8 | 21,90 | 261,60 |
| 8 Oca Cum | **+** İ DL-4✓, **+** İ DL-16✓ | **+** Ö-8✓ | 7,00 | 268,60 |
| 9 Oca Cmt | **+** Ç DL-7✓ | — | 1,00 | 269,60 |

- **B 6 Ocak'ta biter.** A 9 Ocak'ta biter; bu, birleştirme ve canlıya çıkış gününü geçer. Oran 0,8 olursa B 5 Oca, A 6 Oca.
- **B'yi uzatan zincir:** Ç DL-1 → … → DL-6 → A-3 düzeltmesi → Ö-4c: 65,65 plan saati. İki hatta asıl sınır zincir değil, toplam ajan saatidir.
- **A'nın zinciri** 78,65 plan saatidir:

| İş | Biriken plan saati |
|---|---|
| Ç DL-1 | 11,70 |
| Ç DL-2 | 19,50 |
| Ç DL-3 yazım | 26,80 |
| Ç DL-3 kabul | 28,60 |
| Ç DL-4 | 39,65 |
| Ç DL-5 | 51,35 |
| Ç DL-6 | 57,85 |
| Ç düzeltme (A-3) | 61,10 |
| Ç DL-8 | 67,60 |
| Ç DL-9 | 72,80 |
| İ DL-4 | 75,40 |
| İ DL-16 | 78,65 |

### 3.1 B: önerilen

| | Kullanıcı ne yapabilir | Ne yapamaz |
|---|---|---|
| Çalışan | İK kaydı taslak olarak girer, benzer kişi uyarısını görür, onaya gönderir. Başka bir yetkili onay sayfasında onaylar. Numara verilir; çalışan işe başlama günü aktif olur | Onayı Görev Merkezi kartından veremez. Çalışanın hesabı kendi kaydına bağlanmaz |
| İzin | Deneme ortamında izin isteme, onay, hak ve bakiye ekranları baştan sona gösterilir | **Kimse gerçek izin isteyemez.** İzinler bugünkü yolla tutulur; açılışta İK kalan günleri girer |
| Toplantı | Toplantı açar, doğru saatle davet gider; davetli yanıtlar; saat değişince yeniden sorulur; tutanak yayımlanır ve düzeltilir. Yalnız düzenleyen ve yetkili değiştirir | Meet bağlantısını sistem üretmez; iptal postasında neden yazmaz |
| Zaman Çizelgesi | Haftasını girer, eksik günü görür, gönderir; onaylayan ne onayladığını görür | Yazılı yardım ve telefonda not yok; izinli gün çizelgede görünmez |

**Koşullar:** (1) iki hat gerçekten günde 12 saat çalışır; (2) 26 Aralık sözleri o gün, eklerin onayı en geç 29 Aralık'ta gelir; (3) hız oranı en çok 1,0;
(4) Windows ölçülmüş ve çalışır; (5) ilk aktif çalışandan önce Ö-4c biter; (6) ikinci kişi 7 Ocak'ta hazırdır.

**Riskler:**

| Risk | Etkisi | Önlem |
|---|---|---|
| Eklerin onayı gecikir | 1, 2, 3 gün gecikme: 7 Oca, 8 Oca, 9 Oca | Metinler 26–28 Aralık'ta yazılır ve incelenir |
| İşler üst uçta çıkar | 279 saat gerekir, 240 var; sığmaz | §4'teki karar noktası |
| Üç servisli işler (Ç DL-4, DL-5, Ö-1) yavaş gider | Emsal az; oran burada yükselebilir | 30 Aralık ölçümünde Ö-1 ayrı bakılır |
| İki hat aynı anda Platform'a yazar | Tek hatta düşerse 9 Oca | Her işten önce dosya listesi karşılaştırılır |
| Bilgisayar yetmez | Testler tekrarlanır | Windows ölçülmeden 12 saat varsayılmaz |

**Yer daralırsa iniş sırası:** önce İzin DL-15, DL-14, DL-13 (9,80 saat; deneme ekranı oldukları için kimse gerçek bir işlev kaybetmez), sonra Toplantı taslağının
kendi iniş sırası (OC-06'dan başlayarak). İnceleme ilk sıraya K1–K3'ü koymuştu; Zaman Çizelgesi taslağı ise "K1–K3 yoksa çizelge gösterilmez" diyor, bu yüzden
en sona alındı. S28 ve "inmez" işler hiç inmez.

### 3.2 A: hepsi

**B'ye ek olarak:** çalışan kendi hesabıyla gerçek izin ister; yönetici e-posta alır; İK listeleri gerçek çalışanla dolar; işe giriş onayı Görev Merkezi'nde görünür;
Zaman Çizelgesi'nde yardım ve telefon düzeltmeleri tamamlanır.
**Yine olmaz:** saatlik izin, izinli günün çizelgede görünmesi, Meet bağlantısını sistemin üretmesi, takvim sonradan değişince izin günlerinin iadesi (İ DL-17).

**B'ye ek koşullar:** hız oranı **en çok 0,8**; Ö-7 en geç 4 Ocak'ta; Ö-8 ve P-5 onaylı; İzin'in yetkisi rollere elle verilmiş; İzin'in hukuk soruları (L-1…L-9)
için İK'nın bugünkü davranışı kabul etmesi. Pay yoktur: oran 0,8'de bile kod 6 Ocak'ta biter.

### 3.3 C: son çare

**Yapabilir:** İK çalışanları taslak olarak girer ve listeler; Toplantı güvenli çalışır, davet doğru saatle ve sonradan eklenene de gider, tutanak düzeltilir;
Zaman Çizelgesi K1–K3 ile kullanılır; İzin deneme verisiyle gösterilir.
**Yapamaz:** çalışanı onaylayamaz, numara veremez, aktif edemez; gerçek izin isteyemez; Toplantı'da Meet düğmesi yoktur, devam toplantısı kişisiz açılır, saat
değişince yanıtlar sıfırlanmaz.
**Koşullar:** 26 Aralık sözleri; Ö-1'in yalnız taşıma parçası, Ö-3'ün dizin çifti, Ö-4a, Toplantı ve Zaman ekleri 29 Aralık'ta onaylı. 152,50 plan saati:

| Gün | Hat 1 | Hat 2 | Günün saati | Biriken |
|---|---|---|---|---|
| 27 Ara Paz | T S28-P1✓, T S28-P2✓, T S28-P3 | Ç DL-1✓, Ö-6 | 24,00 | 24,00 |
| 28 Ara Pzt | T S28-P3✓, T S28-P4✓, Ö-9✓, Ö-5✓, İ DL-3 | Ö-6✓, İ DL-1✓, İ DL-2✓ | 20,00 | 44,00 |
| 29 Ara Sal | İ DL-3✓, İ DL-19✓, İ DL-5✓, Ç DL-2 | T OC-01✓, T OC-02✓, T OC-03 | 24,00 | 68,00 |
| 30 Ara Çar | Ç DL-2✓, T OC-04✓, İ DL-7 | T OC-03✓, İ DL-6✓, Z K1–K3 | 24,00 | 92,00 |
| 31 Ara Per | İ DL-7✓, P-7 rota✓, Ö-1 taşıma✓, Ö-3 dizin çifti✓, İ DL-8 | Z K1–K3✓, Ç DL-3 yazım | 24,00 | 116,00 |
| 1 Oca Cum | — | — | 0,00 | 116,00 |
| 2 Oca Cmt | İ DL-8✓, İ DL-10✓, İ DL-11✓, İ DL-14✓, T OC-13 | Ç DL-3 yazım✓, T OC-11a✓, Ö-4a✓, İ DL-12 | 24,00 | 140,00 |
| 3 Oca Paz | T OC-13✓, T OC-14a✓, Ç DL-3 kabul✓ | İ DL-12✓, İ DL-13✓, İ DL-15✓ | 12,50 | 152,50 |

C sahibin istediği işe giriş akışını vermez; yalnız §4'teki sınır aşılırsa seçilir ve o gün sahibe söylenir.

## 4. Karar noktaları

**Ölçü:** hız oranı = başlatmadan kabule geçen hat saati ÷ plan saati. Onay bekleme ve kapalı bilgisayar ayrı yazılır, orana girmez.
**Tek sayı:** `günlük saat ÷ hız oranı`. 12 ve üstü **B**, 15 ve üstü A açık, 12'nin altı **C** hazırlığı. Örnek: günde 10 saat ve oran 0,8 → 12,5, yani B.
Plan saatleri: Ç DL-1 11,70; S28-P1 ve P2 5,00'er; Ö-1 taşıma 3,90.

| Ne zaman | Ölçülecek sayılar | Karar |
|---|---|---|
| **28 Aralık akşamı** | Ç DL-1, S28-P1 ve S28-P2'nin oranı; hat başına gerçekten çalışılan saat (iki günde en az 24 beklenir); iş başına kabul koşusu ve yük yüzünden tekrar sayısı; Windows'ta bir derleme ve test süresi | Tek sayı 15 ve üstüyse A açık kalır, 12–15 ise B, 12'nin altındaysa C'ye geçiş hazırlanır |
| **29 Aralık öğlen** | Ç DL-1 kabul edildi mi; sekiz ekin kaçı onaylı; Ö-7 için yazılı gün var mı | Ç DL-1 kabul edilmediyse **C**. Ö-7 günü 4 Ocak'tan sonraysa ya da yoksa A kapanır |
| **30 Aralık akşamı** (kesin karar) | Kabul edilen işlerin plan saati toplamı (planda 95,70, başlamış işler dahil); bütün işlerin oranı; Ö-1, Ö-3 ve Ö-4 onaylı mı | Ö-1, Ö-3 ya da Ö-4 onaylı değilse ya da tek sayı 12'nin altındaysa **C**. Değilse **B**. A, ancak tek sayı en az 15 ve Ö-7 günü 4 Ocak ya da öncesiyse sürer |

**Planda 28 Aralık akşamı bitmiş olanlar:** Ç DL-1, Ç DL-2, Ö-5, Ö-6, Ö-9, T S28-P1, T S28-P2, T S28-P3, T S28-P4.
**30 Aralık akşamı:** Ç DL-1, Ç DL-2, Ç DL-3 yazım, Ö-1 taşıma, Ö-1 kalan, Ö-3 dizin çifti, Ö-3 kalan, Ö-5, Ö-6, Ö-9, Ö-10, İ DL-1, T S28-P1, T S28-P2, T S28-P3, T S28-P4, T OC-01.

Kodun başlangıcı kayarsa üç nokta da aynı kadar kayar.

## 5. Geçici çalışan kaynağı: öneriden çıktı

Seçenek olarak kalır: İzin, Çalışan modülünü beklemeden pozisyon atamasından "çalışan" bilgisini okuyabilir. Net 5,5–9 saat ekler, sonradan veri aktarması ister; iki bağımsız
görüş "yapılmasın" dedi. Yalnız 10 Ocak'ta gerçek izin istemek şart olursa açılır (`leave-interim-employee-source-draft-2026-12-25.md`).

## 6. Bugün, onay beklemeden yapılabilecek hazırlık

Belge işidir; ürün kodu ve push yoktur. Sıra, bekletme gücüne göredir:

1. Sekiz ekin metni ve bağımsız incelemesi. Ö-3 ve Ö-4'ün taslağı hazır (`four-modules-prereq-drafts/`), incelenmedi; kimlikleri ayrılacak. FU06 için A-17 değişikliği.
2. İzin sürüm 16: hazır metnin O-12'ye göre iki hâli (O, A ve D parçaları) kontrol edilir; söz gelince aynı gün işlenir.
3. Toplantı taslağı sürüm 6'nın kısa incelemesi ve paket eki; S28 iş metinlerindeki açık bulgular. Zaman Çizelgesi taslağının incelemesi.
4. İş metinleri: Ç DL-1 v0.4'ün kısa incelemesi, içindeki "onay ana dalda olsun" cümlesinin S-115'e göre düzeltilmesi; Ç DL-2 ve DL-3; İ DL-1 ve DL-2.
5. A'nın kalan işleri için iş metinleri; B erken biterse hat beklemesin.
6. Ortak dosya çakışma listesi; FU06 taşıma listesi (41 dosya).
7. Kimlik tarafına üç soru: Ö-7'nin günü ve sözleşmesi, Ö-3'ü kim yazar, Ö-3 ile Ö-6'nın sırası.
8. Canlıya çıkış, yedek ve geri dönüş adımları; veri giriş listeleri.

## 7. Doğrulanmayanlar

- Hız oranı bu iş için ölçülmedi; ilk ölçü 28 Aralık'tadır. "Düşük, orta, yüksek" sözleri tahmine dayanır, gözlem değildir.
- Windows, canlı veritabanı, birleştirme isteği 576 ve kimlik tarafının teslim günü ölçülmedi.
- Ö-3 ve Ö-4 taslakları incelenmedi; yalnız Ö-4a'nın saati değişti ve hesaba girdi. Ö-1, Ö-2 ve Ö-10 eklerinin metni henüz yok.
- "Paket yok" sonucu paket adları, durumları ve metin aramalarına dayanır; her paket baştan sona okunmadı.
- Toplantı taslağı sürüm 6 ve Zaman Çizelgesi taslağı sürüm 1 bağımsız incelenmedi; saatleri onlardan alındı.

## 8. Sürüm 1'den farkı

| İnceleme bulgusu | Sonuç |
|---|---|
| "Hepsi sığmıyor" koşulsuz yazılmış | Doğru; üç senaryo ve hız tablosu geldi |
| Orta seçenek yok; sahibin onay akışı ve Toplantı işleri inmiş | Doğru; B eklendi, "inmez" işler C'de de duruyor |
| OC-13'ün "inmez" kısmı söylenmeden inmiş | Doğru; C'ye kondu |
| Geçici kaynak eksik hesaplanmış | Doğru; öneriden çıktı |
| Onay satırı ana dalda olmak zorunda değil; İzin istisna | Kaynaktan doğrulandı (`POLICY-BRANCH-START.md`; İzin paketi satır 1064–1065) |
| Yazan ve onaylayan ayrı kişi olmalı | Kaynaktan doğrulandı; 26 Aralık sözlerine girdi |
| Hazır olmayan pakete gün verilmiş | Doğru; ekler 29 Aralık'tan önce başlamıyor |

**Yeni eklenenler:** Çalışan'da hatalı kaydı kapatma (A-3, 2–3 saat) B'ye girdi, çünkü onay açılınca yanlış onay düzeltilebilmeli. Zaman Çizelgesi saatleri kendi taslağından
alındı: K1–K3 12–13, K4–K8 11,5. Ö-4a 3,5–5 saate çıktı.

## Dayanak

`docs/records/reviews/four-modules/2026-12-25-schedule-review.md` · `MOD-0251-core-hr-employee-master.md` · `MOD-0280-FU02-leave-absence-management.md` sürüm 15 ·
`leave-o12-ready-text-2026-12-25.md` · `four-modules-prereq-drafts/` · Toplantı `JANUARY-2027-SCOPE-DRAFT.md` sürüm 6 · Zaman Çizelgesi `JANUARY-2027-SCOPE-DRAFT.md` sürüm 1 ·
`four-modules-2027-01-10-work-ledger.md` · `control-tower-operating-card.md` (S-99, S-115, S-117) · `execution/approvals/` · `cross-module-change-consent.md` ·
deneme deposu `lane/mod-0023-restricted-content` @ `e604ddb08` (yalnız okundu). Toplamlar Python ile hesaplandı.
