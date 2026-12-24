# Dört modül: izinler, ön koşullar ve gün gün iş sırası (10 Ocak 2027)

> **Öneri; onay değil.** Kod, başka modüle dokunma, push, birleştirme ya da canlıya çıkış izni vermez. Hazırlayan: CT, 2026-12-25.
> Kod ve belgeler okundu; servis, test ve ekran çalıştırılmadı. **Bütün saatler tahmindir.** Ölçülen yerde "ölçüldü" yazar.
> Kısaltma: Ç = Çalışan (MOD-0251), İ = İzin (MOD-0280-FU02), T = Toplantı (MOD-0357), Z = Zaman Çizelgesi (MOD-0280-FU01).
> DL, OC, S, K ve Ö numaraları kendi paketlerindeki numaralardır.

## Kısa cevap

- **Hepsi sığmıyor.** Bütün iş gerçekçi hesapla 268,65 hat saati; 6 Ocak akşamına kadar iki hatta 128 saat var.
- Yalnız hat eklemek de yetmiyor: birbirini bekleyen en uzun zincir 75,40 saat, bir hatta 64 saat var.
- **Öneri: daraltılmış plan** (§5): 119,40 saat, 8,60 saat pay. Dört modül de kullanılır; Çalışan'da onay ve aktifleşme sonra gelir.
- **10 Ocak Pazar.** Son iş günü 8 Ocak Cuma. Kod 6 Ocak'ta durmalı.

## 1. İzin tablosu

**Nasıl ölçüldü:** paketin bugünkü sha256'sı `execution/approvals/approvals.tsv` satırlarında arandı (dal ve `origin/main` `b321fb4b6`).
"Onaylı" = bugünkü sürümün satırı var. "Eski" = satırı yok ve paket, onay kuralı 2026-10-19'da başlamadan önce son kez değişmiş; kurala göre eski onayı düşmez.
Bir dosya birden çok işte geçiyorsa izin ilk satırda bir kez istenir. "Kod hattı" = kodu yazan ajan; izni yalnız sahip verir.

### 1.1 Dört modülün kendi paketi

| Paket | Bugünkü sürüm onaylı mı | Eksik adım |
|---|---|---|
| Çalışan, sürüm 6 `c6cfa1f8` | **Hayır** (onaylı olan sürüm 5) | «onayla». İnceleme UYGUN |
| İzin, sürüm 15 `adb7ff27` | **Hayır** (onaylı olan sürüm 10). İnceleme UYGUN | O-12 kararı ve "Devret" kararı; ikisi yeni sürüm (16) açar; F-107…F-109 orada kapanır; kısa inceleme; «onayla» |
| Toplantı `ee542bf9` | **Evet**; S28'i kapsar | OC işleri pakette yok. Ocak taslağı sürüm 6 `d54101c5` henüz incelenmedi (sürüm 5: KOŞULLU; bulguları sürüm 6'da işlendi). Paket eki, inceleme, «onayla» |
| Zaman Çizelgesi `6e95726d` | **Hayır** (onaylı olan `120caffe`) | K1–K8 için paket eki, inceleme, «onayla» |

### 1.2 Ön koşullar (başka modülde yazılacak iş)

| No | Ne | Modül | Neden (örnek) | Bekleyen iş | Saat | Kim yazar | Paketi ve onayı | Eksik adım |
|---|---|---|---|---|---|---|---|---|
| Ö-1 | Onay motorunda gizli içerik kuralı, İK servis yolu | MOD-0023-FU06 | İşe giriş gerekçesi ortak onay geçmişine yazılmasın | Ç DL-4; taşıma parçasını Ö-4a da bekler | 11–17 | Kod hattı | 🟠 Yalnız deneme deposunda; durumu `ready-for-dev`, **onay satırı bulunmadı** | Dalı GitHub'a gönderme izni; kimlik çakışması (§1.4); yeni sürüm (A-17); inceleme; «onayla» |
| Ö-2 | `EMP` çalışan numarası | MOD-0040-FU02 | Ayşe'nin numarası ortak servisten gelir | Ç DL-4 | 1–2 | Kod hattı | 🟠 Var, onaylı; `EMP` yok | Paket eki ve «onayla»; `.antigravity` kural tablosuna bir satır (ayrı sahip onayı) |
| Ö-3a | Servis kimliği: dört servis–alıcı çifti; İzin için Platform → HCM eki | Çalışan paketi MOD-0018 diyor; çift tablosunu **MOD-0033** paketleri (FU03, FU04) yönetiyor | İK servisi "Ayşe rehberde var mı?" diye sorabilsin | Ç DL-3 (dizin çifti), DL-4…6, DL-9; İ DL-4, DL-16 | Ö-3b ile 6–9; İzin eki 0,5–1 | Kod hattı ya da kimlik tarafı | 🔴 **PAKET YOK**: var olan paketler başka servisler için; her yeni çift ayrı onay ister | Sahibi netleşir; yeni ek paket, inceleme, «onayla» |
| Ö-3b | Onaylayıcı adayları; "bu kişi şu izinleri taşıyor mu" | MOD-0018 | Onay, izni alınmış kişiye gitmesin | Ç DL-4, DL-5 | Ö-3a satırında | aynı | 🔴 **PAKET YOK**: kapsayan paket bulunmadı | aynı |
| Ö-4a | Kişi, birim ve pozisyonu servis kimliğiyle okuma | MOD-0288 | Formda "Ayşe" yazınca aynı kişi ikinci kez açılmasın | Ç DL-3, DL-5 | 3–4 | Kod hattı | 🔴 **PAKET YOK**: ana paket `done`, eski; bu işi kapsamıyor | Ö-4a, 4b, 4c için **tek** ek paket, inceleme, «onayla» |
| Ö-4b | Kişi açma, etkinleştirme, pasifleştirme | MOD-0288 | Onaylanan Ayşe rehbere kendiliğinden girsin | Ç DL-5, DL-6 | 3,5–5,5 | Kod hattı | 🔴 **PAKET YOK** (aynı paket) | aynı |
| Ö-4c | Kullanılan pozisyon ve birimi koruma | MOD-0288 | Ayşe'nin pozisyonu yanlışlıkla silinmesin | Hiçbiri; ilk aktif çalışandan önce biter | 3–4 | Kod hattı | 🔴 **PAKET YOK** (aynı paket) | aynı |
| Ö-5 | Şirketin saat dilimini servislere açma | Platform; sahibi Çalışan paketinde adıyla yazmıyor, bugünkü kod MOD-0024'ün takvim işiyle gelmiş | "Bugün" İstanbul'a göre hesaplansın | Ç DL-3…6 | 0,5–1 | Kod hattı | 🔴 **PAKET YOK**: kapsayan paket bulunmadı | Sahip modül seçilir; küçük iş olduğu için yalnız başka modül izni yeter mi, sahip söyler |
| Ö-6 | Üç yeni çalışan izni | MOD-0018 | "Bütün şirketleri gör" kimseye kendiliğinden verilmesin | Ç DL-2, DL-3, DL-8 | 1–2 | Kod hattı | 🟡 Ana paket eski; bu işi anmıyor. Emsal: İzin'in üç anahtarı yalnız sahip izniyle eklendi | Başka modül izni |
| Ö-7 | Hesap ile kişi bağı | MOD-0360 | Ayşe girince yalnız kendi iznini görsün | Ç DL-8, DL-9; İ DL-4 | 3,5–5,5 | **Kimlik tarafı** (işi kabul etti) | 🔴 **PAKET YOK**: ana paket `done`; FU01 tedarikçi, FU02 oturum içindir | Teslim günü ve sözleşme cevabı; yeni ek paket ve «onayla» |
| Rol | Çalışan rolünün kendiliğinden gelmesi | MOD-0018 / MOD-0360 | İzin isteme yetkisi elle verilmesin | İzin'in rahat açılışı; o güne dek rol elle verilir | tahmin yok | **Kimlik tarafı** | 🔴 **PAKET YOK**: kapsayan paket bulunmadı | Ö-7 ile birlikte |
| Ö-8 | Görev Merkezi'nde işe giriş kartı | MOD-0024 (WC1) | Kartta "sebep yaz" kutusu çıkmasın | Ç DL-7 | 2–4 | Kod hattı | 🟠 Paket var; kuraldan sonra değişmiş, **onay satırı yok** | Pakete kayıt, inceleme, «onayla», izin |
| P-5 | Görev Merkezi'nde izin kartı (O-12, A yolu) | MOD-0024 (WC1) | Yönetici karta "hasta" yazıp sağlık bilgisi bırakmasın; talep başka bölüme devredilmesin | İ DL-4 ya da geçici kaynak | 1–2 | Kod hattı | 🟠 Ö-8 ile aynı paket | **Yalnız O-12 "Evet" ya da "Devret kapansın" çıkarsa:** MOD-0024'ün beş dosyasına yazma izni; önce WC1 paketine ve DCP-004'e yazılır. Ö-8 ile **tek seferde** istenir |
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

Şimdi **istenmeyecek** izinler: iptal postasının şablonu ve ortak denetim listesi (Toplantı B katmanı), kişi uygunluğu (C), izin gününün
çizelgede görünmesi (iki pakete ek ister). Hiçbiri bu planda yok.

### 1.4 Belgelerde bulunan iki uyuşmazlık

1. **MOD-0023-FU06 kimliği iki işe ayrılmış.** Deneme deposunda "gizli içerik ve İK servis yolu"; ana daldaki
   `docs/records/decisions/2026-12/mod0168-fu01-owner-decisions-01.md` (satır 40) aynı kimliği "görevi yalnız başlatan iptal eder" işine
   vermiş. Taşımadan önce biri yeni kimlik almalı. Deneme deposunda kod hazır olduğu için öneri: gizli içerik işi FU06 kalsın.
2. **Ö-3'ün sahibi.** Servis–alıcı çiftleri MOD-0018'in değil, MOD-0033 paketlerinin konusu. Aynı tabloya dokunacak MOD-0033-FU05 de
   ana dala girmemiş bir dalda bekliyor; sıra kimlik tarafıyla kararlaştırılmalı.

## 2. Sahibin vereceği sözler

Önce daraltılmış planın sözleri; bu sırayla. **1–6 hafta sonu gelmezse 28 Aralık'taki başlangıç kayar.**

| Sıra | Söz | Olmazsa duran iş |
|---|---|---|
| 1 | Daraltılmış plan: evet / hayır (§5) | Hattın sırası belli olmaz |
| 2 | Çalışan paketi sürüm 6: «onayla» | Ç'nin bütün kodu |
| 3 | İzin: karttan ret kapansın mı (O-12, öneri: evet); "Devret" kapansın mı (öneri: evet); geçici çalışan kaynağı evet / hayır; ek yazılıp incelenince «onayla» (P-1 ve küçük dosyalar adıyla) | İ'nin bütün kodu. "Devret" yanıtsız kalırsa İ DL-5 ve sonrası durur (F-107) |
| 4 | Toplantı: 4–6 tür elle girilebilir mi; S28 işi başlasın | Tür yoksa toplantı açılamaz; S28 başlamaz |
| 5 | Onay motoru eki: deneme dalı GitHub'a gönderilsin, ana depoya taşınsın; FU06 kimliği onda kalsın | Ö-1; ardından Ö-4a ve Ç DL-3 |
| 6 | Küçük izinler: Ö-5, Ö-6, Ö-9; hangi modülün işi oldukları | Ç DL-2, DL-3 |
| 7 | Yazılınca üç küçük metne «onayla»: servis çifti (Ö-3a), kişi okuma (Ö-4), Görev Merkezi kartı (P-5; MOD-0024 dosyalarına yazma izniyle) | Ç DL-3; İ'nin gerçek kullanımı |
| 8 | Toplantı paket eki (OC-03, davet saati): «onayla» | T OC-03 |
| 9 | Arayüz istisnası: iki satır | Ç DL-2 ve DL-3'ün ana dala girmesi |
| 10 | Gönderme, birleştirme isteği ve birleştirme; 7 Ocak'ta onaylayacak **ikinci kişi** hazır mı | Ana dal ve canlı |
| 11 | Canlı ölçümü (veritabanı kümesi, disk şifrelemesi, eski kayıt sayısı), yedek ve 8 Ocak yayını | Çalışan servisi canlıda açılmaz; gerçek kişi verisi girilemez |

**Sonraki parça için:** Ö-2, Ö-4b/4c, Ö-7, Ö-8, Ö-10 onayları; A-3 (yanlış onaylanan çalışan) ve A-16 (kartta "Onayla"); Toplantı'nın
kalan kararları, rol ekranı ve Zaman Çizelgesi testi izinleri; Zaman Çizelgesi'nin yedi kararı.

**Paket onayı ikinci kişiyi beklemeyebilir.** İşletim kartındaki S-115 kuralı onay satırının CT dalında yazılmasını koda başlamak için
yeterli sayıyor; ikinci kişi modül sonundaki tek birleştirmede gerekir. Defter ve Ç DL-1 iş metni ise satırın önce ana dala girmesini
bekliyor. CT kapıyı araçla ölçüp hangisinin geçerli olduğunu yazmalı; onaylayan ile yazan yine farklı kişi olmalı.

## 3. Kritik yol

Zincirin son halkası, İzin'in gerçek çalışanla kullanılmasıdır.

| Sıra | İş | Ne | Paketteki saat | İyimser, biriken | Gerçekçi, biriken |
|---|---|---|---|---|---|
| 1 | Ç DL-1 | Çekirdek kayıt | 7–11 | 8,05 | 11,70 |
| 2 | Ç DL-2 | Liste ve profil | 5–7 | 13,80 | 19,50 |
| 3 | Ç DL-3 | Yeni çalışan formu | 5,5–8,5 | 20,15 | 28,60 |
| 4 | Ç DL-4 | Onaya gönderme | 7–10 | 28,20 | 39,65 |
| 5 | Ç DL-5 | Onay ve kararın işletilmesi | 7–11 | 36,25 | 51,35 |
| 6 | Ç DL-6 | İşe başlama günü aktifleşme | 4–6 | 40,85 | 57,85 |
| 7 | Ç DL-8 | Hesap bağı | 4–6 | 45,45 | 64,35 |
| 8 | Ç DL-9 | İzin'in okuyacağı çalışan özeti | 3–5 | 48,90 | 69,55 |
| 9 | İ DL-4 | İzin gerçek çalışanı okur | 1,5–2,5 | 50,65 | 72,15 |
| 10 | İ DL-16 | İK listeleri gerçek çalışanla | 2–3 | 52,95 | 75,40 |
| | **Zincir** | | **46–70** | **52,95** | **75,40** |

- **İkinci zincir** onay motorundan başlar: Ö-1 → Ç DL-4 → … → İ DL-16. Paketteki saat 39,5–60,5, gerçekçi 65,00. Ö-1 geç başlarsa asıl zincir bu olur.
- **Yan kapılar:** Ç DL-3 için Ö-3 dizin çifti, Ö-4a, Ö-5; DL-4 için Ö-1, Ö-2, Ö-3; DL-5 için Ö-4b, Ö-10; DL-8 için Ö-7 (kimlik tarafı).
- **Çakışma.** İzin, Toplantı, Zaman Çizelgesi ve Ö'lerin çoğu aynı Platform servisindedir. Hesapta aynı anda yalnız ayrı klasörler yazıldı;
  ön koşullar kendi içinde sırayla yürüdü. Ortak dosyalar (bağımlılık kaydı, dil dosyaları) her işten önce karşılaştırılmalı.
- Platform'a gerçekten **tek** hat yazarsa o hattın işi tek başına gerçekçi 181,75 saattir; plan daha da uzar.
- Kimlik servisinde Ö-3, Ö-6 ve Ö-7 aynı anda yazılmaz.

## 4. Gün gün plan: bütün iş

### 4.1 Varsayımlar

| Konu | İyimser | Gerçekçi |
|---|---|---|
| Süre | Paketteki **alt** uç | Alt ile üst ucun ortası |
| İnceleme ve düzeltme payı | %15 | %30 |
| Payın eklenmediği yer | Toplantı: saatinin içinde zaten var | aynı |
| Hat başına günlük süre | 10 saat; 26 Aralık ve 1 Ocak 5 saat | 8 saat; hafta sonu 4; 26–27 Aralık ve 1 Ocak 0 |
| Sahibin sözü ve paketler | 26 Aralık'tan başlayarak anında | Hafta sonu; kod 28 Aralık'ta başlar, eksik paketler 29–31 Aralık'ta hazır |
| Başka modülün işi | Bitince hemen kullanılır | Ertesi gün kullanılır |
| Son kod günü | 7 Ocak | 6 Ocak |
| Hat başına toplam | 120 saat | 64 saat |

- Günlük saat ve paylar CT varsayımıdır, ölçülmedi. Windows bilgisayarı da ölçülmedi; hesap iki hattın onu kullanabildiğini sayar.
- **Ana dala alma (ölçüldü):** 1 Kasım'dan beri ana dala Cumartesi hiç, Pazar yalnız bir gün birleştirme yapılmış. Üç örnekte işin ana dala
  girmesi 2 gün, 3 gün ve bir haftada hâlâ girmemiş. Bu yüzden birleştirme 7 Ocak, canlı 8 Ocak'a kondu.
- **Saatlere girmeyenler:** paket yazımı (Toplantı A için 6–12 saat, onunla birlikte 49,5–82; ötekiler tahmin edilmedi), Ö-7 ve Çalışan rolü (kimlik tarafı), A-3 (2–3 saat),
  Zaman Çizelgesi kurulum ve denemesi (6 saat), İzin DL-17 ve DL-18, canlıya çıkış.
- Toplantı A için taslağın saati (43,5–70) kullanıldı. İnceleyenin sayısı 47–74,5 (paket işiyle 53–86,5); onunla bütün iş gerçekçi hesapta 4 saat daha uzar.
- Ö-1 (taşıma 2–4, kalan 9–13) ve Ö-3 (dizin çifti 1,5–2, kalan 4,5–7) hesap için CT'ce bölündü; toplamları pakettekidir.

| Grup | Paketteki saat (alt–üst) | İyimser hat saati | Gerçekçi hat saati |
|---|---|---|---|
| Çalışan | 43–65,5 | 49,50 | 70,55 |
| Ön koşul | 35–56 | 40,45 | 59,30 |
| İzin | 31,5–52,5 | 36,45 | 54,75 |
| Toplantı | 43,5–70 | 43,50 | 56,75 |
| Zaman | 21–21 | 24,15 | 27,30 |
| **Toplam** | 174–265 | **194,05** | **268,65** |

### 4.2 İyimser

✓ = o gün biter. Kod 5 Ocak'ta biter. **Buna güvenilmemeli:** henüz yazılmamış paketlerin bir iki günde yazılıp incelenip onaylanmasını, her tahminin alt
uçta çıkmasını ve Ö-7'nin 2 Ocak'ta hazır olmasını ister. Sonra: 6–7 Ocak birleştirme ve ortak deneme, 8 Ocak canlı, 9–10 Ocak veri girişi.

| Gün | Hat 1 | Saat | Hat 2 | Saat | Biriken |
|---|---|---|---|---|---|
| 26 Ara Cmt | Ç DL-1 | 5,00 | Ö-6✓, Ö-9✓, T S28-P1 | 5,00 | 10,00 |
| 27 Ara Paz | Ç DL-1✓, Ç DL-2✓, T S28-P2 | 10,00 | T S28-P1✓, Ö-1 taşıma✓, Ö-1 kalan | 10,00 | 30,00 |
| 28 Ara Pzt | T S28-P2✓, Ö-3 dizin çifti✓, Ö-3 kalan✓, T S28-P3 | 10,00 | Ö-1 kalan✓, Ö-5✓, Ö-2✓, Ö-4a✓, Ç DL-3 | 10,00 | 50,00 |
| 29 Ara Sal | T S28-P3✓, T S28-P4✓, Ö-4b✓, Ö-10 | 10,00 | Ç DL-3✓, Ç DL-4 | 10,00 | 70,00 |
| 30 Ara Çar | Ö-10✓, T OC-01✓, Z K1–K3 | 10,00 | Ç DL-4✓, İ DL-1✓, Ç DL-5 | 10,00 | 90,00 |
| 31 Ara Per | Z K1–K3✓, İ DL-3 | 10,00 | Ç DL-5✓, İ DL-2✓, T OC-02 | 10,00 | 110,00 |
| 1 Oca Cum | İ DL-3✓, İ DL-19✓, İ DL-5 | 5,00 | T OC-02✓, T OC-03✓, T OC-10a | 5,00 | 120,00 |
| 2 Oca Cmt | İ DL-5✓, T OC-04✓, Z K4–K8 | 10,00 | T OC-10a✓, Ç DL-6✓, İ DL-6✓, Ç DL-8 | 10,00 | 140,00 |
| 3 Oca Paz | Z K4–K8✓, Ö-3 eki✓, T OC-06 | 10,00 | Ç DL-8✓, İ DL-7✓, T OC-11a✓, P-7 rota✓, İ DL-10✓, İ DL-11 | 10,00 | 160,00 |
| 4 Oca Pzt | T OC-06✓, İ DL-14✓, İ DL-12✓, İ DL-13✓, İ DL-15 | 10,00 | İ DL-11✓, İ DL-8✓, Ç DL-9✓, P-5 kart✓, T OC-13✓, Ö-4c | 10,00 | 180,00 |
| 5 Oca Sal | İ DL-15✓, İ DL-9✓, İ DL-4✓, İ DL-16✓, Ç DL-7✓ | 6,80 | Ö-4c✓, Ö-8✓, T OC-14a✓ | 7,25 | 194,05 |

### 4.3 Gerçekçi

| Gün | Hat 1 | Saat | Hat 2 | Saat | Biriken |
|---|---|---|---|---|---|
| 28 Ara Pzt | Ç DL-1 | 8,00 | Ö-6✓, Ö-9✓, Ö-5✓, T S28-P1 | 8,00 | 16,00 |
| 29 Ara Sal | Ç DL-1✓, Ç DL-2 | 8,00 | T S28-P1✓, Ö-1 taşıma✓, T S28-P2 | 8,00 | 32,00 |
| 30 Ara Çar | Ç DL-2✓, Ö-1 kalan | 8,00 | T S28-P2✓, Ö-3 dizin çifti✓, Ö-3 kalan | 8,00 | 48,00 |
| 31 Ara Per | Ö-1 kalan | 8,00 | Ö-3 kalan✓, T S28-P3✓, T S28-P4 | 8,00 | 64,00 |
| 1 Oca Cum | — | 0,00 | — | 0,00 | 64,00 |
| 2 Oca Cmt | Ö-1 kalan✓, Ö-4a | 4,00 | T S28-P4✓, Ö-10 | 4,00 | 72,00 |
| 3 Oca Paz | Ö-4a✓, Ö-2 | 4,00 | Ö-10✓, İ DL-1 | 4,00 | 80,00 |
| 4 Oca Pzt | Ö-2✓, Ç DL-3 | 8,00 | İ DL-1✓, Ö-4b | 8,00 | 96,00 |
| 5 Oca Sal | Ç DL-3✓, Ç DL-4 | 8,00 | Ö-4b✓, T OC-01✓, İ DL-2 | 8,00 | 112,00 |
| 6 Oca Çar | Ç DL-4✓, Ç DL-5 | 8,00 | İ DL-2✓, İ DL-3✓, T OC-02 | 8,00 | 128,00 |
| 7 Oca Per | Ç DL-5 | 8,00 | T OC-02✓, Z K1–K3 | 8,00 | 144,00 |
| 8 Oca Cum | Ç DL-5✓, İ DL-19✓, T OC-03✓, İ DL-5 | 8,00 | Z K1–K3 | 8,00 | 160,00 |
| 9 Oca Cmt | İ DL-5✓, T OC-10a | 4,00 | Z K1–K3✓, Ç DL-6 | 4,00 | 168,00 |
| 10 Oca Paz | T OC-10a✓, T OC-04 | 4,00 | Ç DL-6✓, İ DL-6 | 4,00 | 176,00 |
| 11 Oca Pzt | T OC-04✓, İ DL-7✓ | 8,00 | İ DL-6✓, Ç DL-8 | 8,00 | 192,00 |
| 12 Oca Sal | P-7 rota✓, Z K4–K8 | 8,00 | Ç DL-8✓, T OC-11a✓, Ö-3 eki✓, İ DL-8 | 8,00 | 208,00 |
| 13 Oca Çar | Z K4–K8✓, T OC-06 | 8,00 | İ DL-8✓, İ DL-10✓, İ DL-11✓, Ç DL-9 | 8,00 | 224,00 |
| 14 Oca Per | T OC-06✓, P-5 kart✓, T OC-13 | 8,00 | Ç DL-9✓, İ DL-14✓, İ DL-12 | 8,00 | 240,00 |
| 15 Oca Cum | T OC-13✓, Ö-8✓, Ö-4c | 8,00 | İ DL-12✓, İ DL-13✓, İ DL-15✓, İ DL-9 | 8,00 | 256,00 |
| 16 Oca Cmt | Ö-4c✓, T OC-14a | 4,00 | İ DL-9✓, İ DL-4 | 4,00 | 264,00 |
| 17 Oca Paz | T OC-14a✓, Ç DL-7✓ | 1,35 | İ DL-4✓, İ DL-16✓ | 3,30 | 268,65 |

- Son kod günü olan 6 Ocak akşamında 128,00 saat yapılmış, 140,65 saat kalmış olur. O gün Çalışan'da onay yarım, İzin'de ekran yok.
  Yeni iki modülden hiçbiri kullanılamaz.
- 7–17 Ocak satırları, kod hiç durmadan sürseydi ne olacağını gösterir. Kod **17 Ocak**'ta biter; birleştirme ve canlı bundan sonradır.

| Hat başına günlük saat (hafta sonu yarısı) | Bütün iş biter | Daraltılmış plan biter |
|---|---|---|
| 6 | 23 Ocak | 9 Ocak |
| 8 | 17 Ocak | 6 Ocak |
| 10 | 13 Ocak | 5 Ocak |

## 5. Sığıyor mu?

**Bütün iş: hayır.** Gerçekçi hesapta gereken 268,65, var olan 128 saat. Üçüncü hat da gerçekçi hesapta 12 Ocak'ı verir.

### Tek öneri: daraltılmış plan

| Modül | 10 Ocak'ta var | Kim, ne yapar |
|---|---|---|
| Çalışan | DL-1, DL-2, DL-3 | İK çalışanları tek tek **taslak** olarak girer, benzer kişi uyarısını görür, taslakları listeler |
| İzin | DL-1, 2, 3, 19, 5, 6, 7, 8, 10…15 ve geçici çalışan kaynağı | Çalışan izin ister, yöneticisi onaylar, İK hak ve bakiyeyi yönetir; gerçek kullanım |
| Toplantı | Bugünkü ekranlar + S28 güvenliği + davette doğru saat (OC-03) | Toplantı, davet ve tutanak; toplantıyı görme hakkı olmayan kişi yazamaz |
| Zaman Çizelgesi | Bugünkü ekranlar + kurulum ve deneme (6 saat) | Haftalık giriş, gönderme, onay |

**Toplantı'yı kendi taslağının sırasıyla azaltmak yetmez:** inebilecek her şey inse de üst uç, paket işiyle, 66 saattir (inceleyenle 68,5). Öneride 17–27 saat kod var;
OC-03'ün paket yazımı ayrıca eklenir.

**Geçici çalışan kaynağı nedir?** İzin, "bu kişi çalışan mı, hangi şirkette?" bilgisini Çalışan modülünden bekliyor; o uç zincirin en sonunda.
Bugün Organizasyon rehberinde kişinin hesabı ile pozisyonu zaten bağlı (`PositionAssignment.UserId`; kod okundu). İzin bir süre "ana pozisyonu
olan etkin hesap = çalışan" der. Böylece Ö-7'yi ve Çalışan onayını beklemez. Kodu CT tahminiyle 3–5 saat; pakette yoktur, **paket eki ve inceleme ister**.

| Çıkarılan | Bedeli |
|---|---|
| Çalışan DL-4…DL-9 (ve Ö-1'in kalanı, Ö-2, 4b, 4c, 7, 8, 10) | 10 Ocak'ta onaylanmış, numaralı, aktif çalışan **yok**; yalnız taslak var. İşe giriş onayı sistem dışında yürür |
| İzin'in gerçek çalışan bağı (DL-4, DL-16) | Geçici kaynak işe giriş tarihini bilmez. Pozisyonu olan danışman da çalışan sayılır. Pozisyonu olmayan izin isteyemez. Sonra hak ve talepler gerçek çalışana **aktarılmalı**: ek iş, tahmini yok |
| İzin DL-9 (e-posta) | Yönetici onayı yalnız Görev Merkezi'nde görür |
| İzin DL-17 (takvim sonradan değişirse gün iadesi) | Yeni tatil ilan edilirse İK ilgili izinleri tek tek kendisi bulur. DL-18'e 2028'den önce gerek yok |
| Toplantı'nın öteki A işleri (OC-01, 02, 10a, 04, 11a, 06, 13, 14a) | Katılımcı toplantıyı değiştirebilir; sonradan eklenene davet gitmeyebilir; yayımlanan tutanak düzeltilemez; Meet düğmesi yok. **Ocak taslağı OC-01, OC-02'nin düğmeleri, OC-04 ve OC-14a için "inmez" diyor;** bu öneri onları 10 Ocak'tan sonraya bırakır, sahip bunu bilerek kabul etmeli |
| Zaman K1–K8 | Onaylayan kategori yerine kod görür; eksik hafta uyarısız gider; yardım metni yok. Pay kalırsa ilk K1–K3 yapılır |

| Grup | Paketteki saat (alt–üst) | İyimser hat saati | Gerçekçi hat saati |
|---|---|---|---|
| Çalışan | 17,5–26,5 | 20,15 | 28,60 |
| Ön koşul | 10–16,5 | 11,60 | 17,30 |
| İzin | 29,5–49,5 | 34,10 | 51,50 |
| Toplantı | 17–27 | 17,00 | 22,00 |
| **Toplam** | 74–119,5 | **82,85** | **119,40** |

**Gerçekçi gün gün (önerilen):**

| Gün | Hat 1 | Saat | Hat 2 | Saat | Biriken |
|---|---|---|---|---|---|
| 28 Ara Pzt | Ö-6✓, Ç DL-1 | 8,00 | Ö-9✓, Ö-5✓, T S28-P1✓, T S28-P2 | 8,00 | 16,00 |
| 29 Ara Sal | Ç DL-1✓, P-5 kart✓, Ö-1 taşıma | 8,00 | T S28-P2✓, İ DL-1✓, İ DL-2 | 8,00 | 32,00 |
| 30 Ara Çar | Ö-1 taşıma✓, P-7 rota✓, Ö-3 dizin çifti✓, Ç DL-2 | 8,00 | İ DL-2✓, İ DL-3 | 8,00 | 48,00 |
| 31 Ara Per | Ç DL-2✓, Ö-4a | 8,00 | İ DL-3✓, İ DL-19✓, İ DL-5✓, İ DL-6 | 8,00 | 64,00 |
| 1 Oca Cum | — | 0,00 | — | 0,00 | 64,00 |
| 2 Oca Cmt | Ö-4a✓, T S28-P3 | 4,00 | İ DL-6✓, İ DL-10 | 4,00 | 72,00 |
| 3 Oca Paz | T S28-P3✓, Ç DL-3 | 4,00 | İ DL-10✓, İ DL-7✓, İ DL-11 | 4,00 | 80,00 |
| 4 Oca Pzt | Ç DL-3✓, T S28-P4 | 8,00 | İ DL-11✓, İ DL-8✓, İ DL-12 | 8,00 | 96,00 |
| 5 Oca Sal | T S28-P4✓, T OC-03✓ | 7,90 | İ DL-12✓, İ DL-14✓, İ DL-13✓, İ geçici kaynak | 8,00 | 111,90 |
| 6 Oca Çar | İ DL-15✓ | 3,60 | İ geçici kaynak✓ | 3,90 | 119,40 |

| Gün | Kod dışı |
|---|---|
| 26–27 Ara | Sahibin 1–6. sözleri; eksik metinlerin yazılması ve incelenmesi |
| 7 Oca Per | Birleştirme (ikinci kişi), ortak ortamda deneme; yalnız hata düzeltme |
| 8 Oca Cum | Yedek, canlıya çıkış, kısa kontrol |
| 9–10 Oca | Türler, haklar, onaycılar, çalışma takvimi ve yetkiler; Zaman Çizelgesi kurulumu; teslim denemesi |

**İyimser gün gün:**

| Gün | Hat 1 | Saat | Hat 2 | Saat | Biriken |
|---|---|---|---|---|---|
| 26 Ara Cmt | İ DL-1✓, İ DL-2 | 5,00 | P-5 kart✓, Ö-6✓, Ö-9✓, P-7 rota✓, Ö-5✓, Ç DL-1 | 5,00 | 10,00 |
| 27 Ara Paz | İ DL-2✓, İ DL-3✓, İ DL-19✓, İ DL-5✓, İ DL-6 | 10,00 | Ç DL-1✓, Ö-1 taşıma✓, T S28-P1 | 10,00 | 30,00 |
| 28 Ara Pzt | İ DL-6✓, İ DL-7✓, İ DL-10✓, İ DL-11✓, İ DL-8✓, İ DL-12✓, İ DL-14 | 10,00 | T S28-P1✓, Ö-3 dizin çifti✓, Ö-4a✓, T S28-P2 | 10,00 | 50,00 |
| 29 Ara Sal | İ DL-14✓, İ DL-13✓, İ geçici kaynak✓, İ DL-15✓, Ç DL-3 | 10,00 | T S28-P2✓, Ç DL-2✓, T S28-P3 | 10,00 | 70,00 |
| 30 Ara Çar | Ç DL-3✓ | 5,45 | T S28-P3✓, T S28-P4✓, T OC-03✓ | 7,40 | 82,85 |

- **Pay az:** 128,00 − 119,40 = 8,60 saat (%7). İşler üst uçta çıkarsa bu plan da sığmaz (147 saat). Bu yüzden iki kontrol günü var.
- **31 Aralık akşamı:** İ DL-5 ve Ç DL-2 bitmemişse Ç DL-3 (ve Ö-4a) 10 Ocak'tan sonraya iner; Çalışan yalnız boş liste olur, bu sahibe açıkça söylenir.
- **4 Ocak akşamı:** İ DL-8 bitmemişse İzin 10 Ocak'ta yalnız deneme verisiyle gösterilir, gerçek kullanım kayar.
- **Hiçbir durumda inmeyenler:** S28 ve kiracı ayrımı. İzin kartındaki serbest metin de gerçek kullanımdan önce kapanır (O-12'de "evet" varsayıldı).
- **Geçici kaynağa "hayır" denirse** İzin 10 Ocak'ta yalnız deneme verisiyle gösterilir. Gerçek kullanım, zincir bittikten sonra, en erken Ocak'ın üçüncü haftasındadır.
- **Sonrası:** kalan 154,45 saat, 11 Ocak'ta aynı hızla sürerse kod 21 Ocak dolayında biter. Aktarma ve canlıya çıkış ayrıca eklenir.

## 6. Bugün, onay beklemeden yapılabilecek hazırlık

Hepsi okuma ve belge işidir; ürün kodu, push ve başka modül dosyası yoktur. Önem sırasıyla:

1. İzin paketine geçici kaynak eki **taslağı** (kural, sınır, sonradan aktarma) ve bağımsız incelemesi. O-12 ve "Devret" için hazır metin yazılmış durumda: `leave-o12-ready-text-2026-12-25.md`.
2. İki küçük ek paketin taslağı: kişi okuma (Ö-4) ve servis çifti (Ö-3a). Önce kimlik ön kontrolü (`verify_module_id.py`); numara uydurulmaz. Dosyanın ana pakete eklenmesi onayla olur.
3. MOD-0023-FU06 için taşıma listesi: 41 dosya, çakışma ölçümü, A-17 değişikliğinin metni, kimlik çakışması notu.
4. Görev Merkezi kartı metni: P-5 ve Ö-8 tek değişiklik önerisinde.
5. Toplantı: S28 iş metinlerindeki açık bulguların kapatılması; Ocak taslağı sürüm 6'nın kısa incelemesi; OC-03 paket eki taslağı.
6. İ DL-1 ve DL-2'nin eski iş metinlerinin sürüm 15'e göre yenilenmesi; Ç DL-1 metni v0.4'ün kısa incelemesi; Ç DL-2 ve DL-3 metin taslaklarının incelenmesi.
7. Ortak dosya çakışma listesi: hangi iş hangi ortak dosyaya yazar.
8. Sahibe tek sayfalık söz listesi (§2) ve başka modül izin metinleri, XMC-001 biçiminde.
9. Kimlik tarafına üç soru: Ö-7'nin günü, dalı, sözleşme cevabı; Ö-3a'yı kim yazar.
10. Canlıya çıkış, yedek ve geri dönüş adımlarının taslağı; veri giriş listeleri.

Windows ölçümü de bugün yapılabilir; kurulum adımlarının onayı sahibindir (`windows-machine-setup-2026-12-25.md`).

## 7. Doğrulanmayanlar

- Hiçbir süre gerçek işle ölçülmedi. İlk ölçü Ç DL-1 ve S28-P1'dir; 28 Aralık akşamı bu plan o sayıyla yenilenmeli.
- Birleştirme isteği 576'nın bugünkü durumu (ağa çıkılmadı), canlı veritabanı, Windows bilgisayarı ve kimlik tarafının teslim günü ölçülmedi.
- "Paket yok" sonucu, bu dal ile `origin/main`'deki paket adları, durumları ve ilgili metin aramalarına dayanır; her paket baştan sona okunmadı.
- İzin paketindeki dokuz hukuk sorusu (L-1…L-9; örnek: Cumartesi izin gününden sayılır mı) bu planda kapanmıyor; paket bugünkü davranışı yazar, sahip bir hukukçuya sormalı.
- Geçici çalışan kaynağının uygunluğu yalnız varlık kodundan okundu; tasarımı incelenmedi.

## Dayanak

`MOD-0251-core-hr-employee-master.md` (Ö tablosu, dilimler) · `MOD-0280-FU02-leave-absence-management.md` (Dependencies, Slice Notes) ·
`JANUARY-2027-SCOPE-DRAFT.md` sürüm 6 (§4, §9, §10) ve sürüm 5'in incelemesi · `leave-o12-ready-text-2026-12-25.md` · `mod-0280-fu01-benchmark-01/REPORT.md` (§6) · `four-modules-2027-01-10-work-ledger.md` ·
`four-modules-2027-01-10-delivery-checklist.md` · `AGENTS.md` (§4, §6.1, §9, §10) · `cross-module-change-consent.md` · `git-safety.md` ·
`control-tower-operating-card.md` (S-115) · `execution/approvals/` · deneme deposu `lane/mod-0023-restricted-content` @ `e604ddb08` (yalnız okundu).
Tablolardaki toplamlar Python ile hesaplandı.
