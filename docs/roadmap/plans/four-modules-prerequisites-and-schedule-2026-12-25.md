# Dört modül: izinler, ön koşullar ve gün gün iş sırası (10 Ocak 2027)

> **Sürüm 3, 2026-12-25. Öneri; onay değil.** Kod, başka modüle dokunma, push, birleştirme ya da canlıya çıkış izni vermez.
> Kod ve belgeler okundu; servis, test ve ekran çalıştırılmadı. **Bütün saatler tahmindir.** Ölçülen yerde "ölçüldü" yazar.
> Kısaltma: Ç = Çalışan (MOD-0251), İ = İzin (MOD-0280-FU02), T = Toplantı (MOD-0357), Z = Zaman Çizelgesi (MOD-0280-FU01), Ö ve P = ön koşul.
> Sürüm 2'nin bağımsız incelemesi KOŞULLU çıktı; üç düzeltmesi işlendi. Bu sürüm incelenmedi. Değişenler §8'de.

## Kısa cevap

| | **A: hepsi** | **B: önerilen** | **C: son çare** |
|---|---|---|---|
| Çalışan | Tam, hesap bağı ve Görev Merkezi kartıyla | Taslak, onay, numara, işe başlama günü aktifleşme | Yalnız taslak |
| İzin | Gerçek kullanım | İsteme ve onay, **deneme verisiyle**; İK'nın üç ekranı yer kalırsa | B ile aynı |
| Toplantı | A katmanının tamamı | A katmanının tamamı | S28, "inmez" işler ve Google Meet düğmesi |
| Zaman Çizelgesi | K0–K9 | K0–K3 | K0–K3 |
| Plan saati | 283,20 | **235,10** | 148,90 |
| Kod biter, 12 saatlik günle | 9 Oca | **6 Oca** | 3 Oca |
| 6 Ocak'a yetişme hissi (tahmin) | Düşük | Orta | Yüksek |

- **Öneri: B'ye söz verilsin.** Hat B'yi bitirince durmaz; A'nın kalan 48,10 saati sırada hazırdır.
- **Pay az:** 27 Aralık – 6 Ocak arasında iki hatta 240 saat var; B'den sonra 4,90 saat kalır.
- **İlk engel kod değil, onaydır.** Bütün onaylar iki gün kayarsa B 8 Ocak'a kayar. En ağır tek onay FU06'nındır: arkasında 76,90 saatlik iş bekler (§3.4).
- **Yan yana yazma ölçüldü:** Platform'da yan yana 41,10 saat var; aynı satıra yazan çift yok (§3.5).
- **B küçüldü.** Kişi rehberi işinin (Ö-4) incelemesi saati büyüttü. İzin'in İK ekranları (DL-13, 14, 15) içeride kalsaydı B 244,90 saat olur, 240'ı aşar ve 7 Ocak'ta biterdi.
  Bu üç ekran, yer kalırsa ilk yapılacak iştir.
- 10 Ocak Pazar. 7 Ocak birleştirme, 8 Ocak Cuma canlıya çıkış, 9–10 Ocak veri girişi ve deneme.

## Sahibin sözleri

Uzun izin metinleri `four-modules-prereq-drafts/owner-permissions-xmc001.md` dosyasındadır. Kapanış incelemesi KOŞULLU: **dört küçük düzeltmeden sonra**
sahibe gösterilebilir (`2026-12-25-prereq-drafts-review-v2.md` §5).
Aşağıda kısaltılmıştır; sahip oradaki sözü kopyalar. Toplu yanıt yoktur, her söz ayrı verilir.

### 26 Aralık: gerçekten en az olanlar

| No | Söz | Gelmezse |
|---|---|---|
| 1 | **Kim yazar, kim onaylar?** Onay satırını yazan ile onaylayan iki ayrı kişi olmalı; araç aynı kişiyi reddeder | **Hiçbir modülün onayı yazılamaz** |
| 2 | Çalışan paketi sürüm 6: «onayla» | Ç DL-1, Ö-5, Ö-6 ve Ö-9 27 Aralık'ta başlamaz; en uzun zincir kayar |
| 3 | Üç küçük izin, ayrı ayrı: «Ö-5: evet.» (kiracının saat dilimini okuyan iç uç) · «Ö-6: evet.» (üç izin kataloğa girer, hiçbir role kendiliğinden verilmez) · «Ö-9: evet.» (menü artık "arama" iznine bakar; yalnız "görme" izni olan menüyü görmez) | Ç DL-2 beklemeye girer |
| 4 | Toplantı: "4–6 tür elle girilebilsin" ve S28 iş metinlerine «onayla» | S28 başlamaz |
| 5 | «O-12: evet. Yalnız **izin** kartında ret, bilgi iste, devret ve not kapansın. Tek yönetici yoksa talep onu bekler.» | İzin sürüm 16 yazılamaz; 28 Aralık'ta İzin başlamaz |
| 6 | Onay motoru, üç ayrı söz: «Ö-1a: evet.» (deneme dalı `e604ddb08` yedeklensin; önce sır, e-posta ve kişi adı taraması; **depo herkese açık**) · «Ö-1b: evet.» (iki belge yeni dala alınsın) · «Ö-1c: evet.» (FU06 numarası gizli içerikte kalsın) | FU06'nın yeni sürümü 29 Aralık'a yetişmez; bir günden uzun gecikme B'yi kaydırır (§3.4) |
| 7 | "Gece ve hafta sonu kod yazılabilsin; Windows kurulsun; CT dalı GitHub'a gönderilsin" | 12 saatlik iki hat kurulamaz |

Aynı gün sahip, `o7-account-person-link.md` içindeki mesajı, incelemenin Y-7 bulgusu düzeltildikten sonra, kimlik sorumlusuna iletir ve Ö-7'nin gününü sorar. Bu bir onay değildir; yalnız A'yı etkiler.

### 27–29 Aralık'ta gerekenler

| En geç | Söz | Gelmezse |
|---|---|---|
| 27 Aralık | "B'ye söz veriyorum, yer kalırsa A'ya devam." | Kapsam kesinleşmez; ilk iki günün işi aynıdır |
| 27 Aralık | Toplantı kararları öneri gibi olsun (1, 2, 3, 4, 7, 9 ve 13) | Paket eki 30 Aralık'a yetişmez |
| 27 Aralık | "**Saat değişikliğinin denetim yazısı sonraya kalabilir.**" (öneri: evet) | "Hayır" denirse OC-06 (saat değişince yeniden sorma) iner |
| 27 Aralık | "**'Tüm toplantıları yönet' yetkisini şirket yöneticisi alsın**; başkasına elle verilsin." (öneri: evet) | OC-01'in rol ataması belirsiz kalır |
| 28 Aralık sabahı | İzin sürüm 16: «onayla» (kısa inceleme bitince; ortak dosya izinleri aynı sözün içinde) | Hat boş kaldığında yazılacak İzin işi olmaz |
| 28 Aralık | Zaman Çizelgesi: eksik hafta uyarıyla gönderilebilsin (5); kapsam B'de K0–K3, yer kalırsa hepsi (7) | Paket eki yazılamaz |
| **29 Aralık sabahı** | **Ö-1** (FU06 yeni sürümü) ve **Ö-3** (iki ek: MOD-0033 ve MOD-0018): «onayla». Ö-3'ün çifti MOD-0033-FU05'ten önce girsin (öneri: evet) | Ö-1 taşıması ve Ö-3 başlamaz |

### Sonra gerekenler

| En geç | Söz | Gelmezse |
|---|---|---|
| 30 Aralık sabahı | Ö-4, Ö-10 ve Toplantı eki: «onayla». Yanında rol ekranı sözlüğü ve Zaman Çizelgesi'ndeki bir test için dosya izni | OC işleri ve kişi rehberi başlamaz |
| 31 Aralık sabahı | Ö-2: paket ekine «onayla» ve `.antigravity` kural tablosuna `EMP` satırı (iki ayrı onay) | Ç DL-4 durur |
| 2 Ocak sabahı | Zaman Çizelgesi eki: «onayla». Çalışan için onay şablonu dosyası izni | K0–K3 ve Ç DL-4 durur |
| 2 Ocak sabahı | «E-5a: evet.» ve «E-5b: evet.» (kayıtlı görünüm aranan çalışan adını saklamasın; ortak liste dosyası ve `.antigravity` kural satırı) | İlk gerçek çalışandan önce bitmesi gereken 1–1,5 saatlik iş kalır |
| 4 Ocak | A-3: yanlış onaylanan çalışan nasıl düzeltilir (öneri: ikinci kişinin onayıyla hatalı kaydı kapatma) | Ç düzeltme işi başlamaz |
| 5 Ocak | Arayüz istisnası: iki satır | Çalışan ekranları ana dala giremez |
| 7–8 Ocak | Birleştirme (onaylayan yine ikinci kişi) ve canlıya çıkış; canlı ölçümü, yedek; **canlıda mükerrer gündem satırı sayımı** (S28-P3 ve P4'ün dağıtım kapısı; kod yazmayı bekletmez) | Canlıya çıkılmaz |

**Yalnız A için, en geç 4 Ocak:** kimlik tarafından Ö-7'nin teslimi (§3.6); Ö-8 ile P-5 kartının paket ekine «onayla»;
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
| Zaman Çizelgesi `6e95726d` | **Hayır** (onaylı olan `120caffe`) | K0–K9 için paket eki (3–6 saat), inceleme, «onayla». Ocak taslağı sürüm 3 (`40e25f3a`) incelemesi UYGUN. |

### 1.2 Ön koşullar (başka modülde yazılacak iş)

| No | Ne | Modül | Neden (örnek) | Bekleyen iş | Saat | Kim yazar | Paketi ve onayı | Eksik adım |
|---|---|---|---|---|---|---|---|---|
| Ö-1 | Onay motorunda gizli içerik kuralı, İK servis yolu | MOD-0023-FU06 | İşe giriş gerekçesi ortak onay geçmişine yazılmasın | Ç DL-4; taşıma parçasını Ö-4a da bekler | 12–19 (taşıma 2–4, A-17 2–3, DL-4 ve DL-5 8–12) | Kod hattı | 🟠 Yalnız deneme deposunda; durumu `ready-for-dev`, **onay satırı bulunmadı** | Sıra: dalı gönderme izni ve numara sözü → iki belge alınır → A-17 ile yeni sürüm → inceleme → «onayla» → **ancak o zaman** 39 kod dosyası taşınır (`o1-transfer-list.md`) |
| Ö-2 | `EMP` çalışan numarası | MOD-0040-FU02 | Ayşe'nin numarası ortak servisten gelir | Ç DL-4 | 1,5–2,5 | Kod hattı | 🟠 Var, onaylı; `EMP` yok. Ek metni hazır (`o2-o10-addenda.md`) | **İki ayrı onay:** paket ekine «onayla»; `.antigravity` kural tablosuna bir satır |
| Ö-3a | Servis kimliği: dört servis–alıcı çifti; İzin için Platform → HCM eki | Çalışan paketi MOD-0018 diyor; çift tablosunu **MOD-0033** paketleri (FU03, FU04) yönetiyor | İK servisi "Ayşe rehberde var mı?" diye sorabilsin | Ç DL-3 (dizin çifti), DL-4…6, DL-9; İ DL-4, DL-16 | Ö-3b ile 6–9; İzin eki 0,5–1 | Kod hattı ya da kimlik tarafı | 🔴 **PAKET YOK**: her yeni çift ayrı onay ister. Taslak metin hazır (`o3-service-pairs.md`) | MOD-0033 eki: kimlik ayrılır, inceleme, «onayla»; MOD-0033-FU05 ile sıra |
| Ö-3b | Onaylayıcı adayları; "bu kişi şu izinleri taşıyor mu" | MOD-0018 | Onay, izni alınmış kişiye gitmesin | Ç DL-4, DL-5 | Ö-3a satırında | aynı | 🔴 **PAKET YOK**: aynı taslakta | MOD-0018 eki: ayrı kimlik, inceleme, «onayla» |
| Ö-4a | Kişi, birim ve pozisyonu servis kimliğiyle okuma | MOD-0288 | Formda "Ayşe" yazınca aynı kişi ikinci kez açılmasın | Ç DL-3, DL-5 | 4,5–6,5 (Çalışan paketinde 3–4; harf eşlemesi, ad alanı ve sayfalama eklendi) | Kod hattı | 🔴 **PAKET YOK**: ana paket `done`, eski; bu işi kapsamıyor. Taslak metin hazır (`o4-people-directory.md`) | Ö-4a, 4b, 4c için **tek** ek; `hr-future` dalındaki eski MOD-0288-FU02 taslağının yerini aldığı yazılır; inceleme, «onayla» |
| Ö-4b | Kişi açma, etkinleştirme, pasifleştirme | MOD-0288 | Onaylanan Ayşe rehbere kendiliğinden girsin | Ç DL-5, DL-6 | 3,5–5,5 | Kod hattı | 🔴 **PAKET YOK** (aynı paket) | aynı |
| Ö-4c | Kullanılan pozisyon ve birimi koruma | MOD-0288 | Ayşe'nin pozisyonu yanlışlıkla silinmesin | Hiçbiri; ilk aktif çalışandan önce biter. Ö-3'ün Platform → HCM çiftini bekler | 6–8,5 (Çalışan paketinde 3–4; giden servis istemcisi ve yarış koruması eklendi) | Kod hattı | 🔴 **PAKET YOK** (aynı paket) | aynı |
| Ö-5 | Şirketin saat dilimini servislere açma | Platform; sahibi Çalışan paketinde adıyla yazmıyor, bugünkü kod MOD-0024'ün takvim işiyle gelmiş | "Bugün" İstanbul'a göre hesaplansın | Ç DL-3…6 | 1–1,5 | Kod hattı | 🟡 Ayrı paket gerekmez; iş Çalışan paketinde yazılı | Çalışan paketine «onayla» **ve** ayrı «Ö-5» sözü |
| Ö-6 | Üç yeni çalışan izni | MOD-0018 | "Bütün şirketleri gör" kimseye kendiliğinden verilmesin | Ö-9; Ç DL-2, DL-3, DL-8 | 1,5–2,5 | Kod hattı | 🟡 Ayrı paket gerekmez; iş Çalışan paketinde yazılı | Çalışan paketine «onayla» **ve** ayrı «Ö-6» sözü. Anahtarlar hiçbir dağıtım listesine girmez |
| Ö-7 | Hesap ile kişi bağı | MOD-0360 | Ayşe girince yalnız kendi iznini görsün | Ç DL-8, DL-9; İ DL-4 | 4–6 | **Kimlik tarafı** (işi kabul etti) | 🔴 **PAKET YOK**: ana paket `done`; FU01 tedarikçi, FU02 oturum içindir | Teslim günü ve sözleşme cevabı; yeni ek paket ve «onayla» |
| Rol | Çalışan rolünün kendiliğinden gelmesi | MOD-0018 / MOD-0360 | İzin isteme yetkisi elle verilmesin | İzin'in rahat açılışı; o güne dek rol elle verilir | tahmin yok | **Kimlik tarafı** | 🔴 **PAKET YOK**: kapsayan paket bulunmadı | Ö-7 ile birlikte |
| Ö-8 | Görev Merkezi'nde işe giriş kartı | MOD-0024 (WC1) | Kartta "sebep yaz" kutusu çıkmasın | Ç DL-7 | P-5 ile birlikte 2,5–5 | Kod hattı | 🟠 Paket var; kuraldan sonra değişmiş, **onay satırı yok** | Pakete kayıt, inceleme, «onayla»; dosya izni P-5 ile birlikte istenir |
| P-5 | Görev Merkezi'nde izin kartı (O-12, A yolu) | MOD-0024 (WC1) | Yönetici karta "hasta" yazıp sağlık bilgisi bırakmasın; talep başka bölüme devredilmesin | İ DL-4 (yalnız A) | 1–2 | Kod hattı | 🟠 Ö-8 ile aynı paket | **Yalnız O-12 "Evet" ya da "Devret kapansın" çıkarsa:** MOD-0024'ün beş dosyasına yazma izni; önce WC1 paketine ve DCP-004'e yazılır. Ö-8 ile **tek seferde** istenir |
| Ö-9 | Çalışan sayfalarının menü ve izin listesi | Platform, modül kaydı | Yeni sayfalar menüde ve rol ekranında görünsün | Ç DL-2 | 1–1,5 | Kod hattı | 🟡 Ayrı paket gerekmez; Ö-6'dan sonra yazılır | Çalışan paketine «onayla» **ve** ayrı «Ö-9» sözü |
| Ö-10 | Şirket denetimini servis kimliğiyle okuma | **MOD-0290-FU08** (MOD-0220 verinin sahibi) | Karar anında Ayşe'nin şirketi hâlâ açık mı | Ç DL-5 | 0,5–1,5; FU08 ana dala girmezse 1,5–3 | Kod hattı | 🟠 Uç FU08 dalında hazır, ana dalda değil; listesinde İK yok | FU08 ana dala girer; FU08'e ek, inceleme, «onayla». Ö-3'ün MDM çiftini bekler |
| E-5 | Kayıtlı görünüm aranan adı saklamasın | MOD-0286 (liste standardı) | "Ayşe" arayıp görünümü kaydeden uzmanın kaydında ad kalmasın | Hiçbiri; ilk gerçek çalışan kaydından önce biter | 1–1,5 | Kod hattı | 🟡 Ayrı paket gerekmez | «E-5a» ve «E-5b» sözleri |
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
| Ortak yardım dosyaları, `page-help-ledger.md`; `backbone-custom.css` | Ortak | Zaman Çizelgesi'nin yazılı yardımı ve telefon görünümü | Z K1, K4, K5 (K5 yalnız A) | Aynı anda başka yazan varsa sıra; kule düzenler |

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
  Ötekilerde inceleme düzeltmesi kısmen iki kez sayılıyor olabilir; bilerek temkinli bırakıldı.
- **Hız oranı** = gerçekten geçen hat saati ÷ plan saati. İnceleme, git geçmişindeki benzer işlerden 0,6–1,0 aralığını çıkardı; doğrudan bir ölçüm yok.
- **İzinlerin geldiği gün:** Çalışan, S28, Ö-5, Ö-6, Ö-9 27 Aralık; İzin 28 Aralık; Ö-1 ve Ö-3
  29 Aralık; Ö-4, Ö-10 ve Toplantı 30 Aralık; Ö-2 31 Aralık; Zaman 2 Ocak; Ö-7 4 Ocak.
- **Çakışma:** aynı servis alanına aynı anda tek hat yazar; Platform içinde ayrı klasörler yan yana yazılabilir. Gerçek ortak dosyası olan işler yan yana konmaz (§3.5). Başka alandaki iş ertesi gün kullanılır.
  Platform'a hiç yan yana yazılamazsa B 10 Ocak'a kayar.
- **Üçüncü hat yok:** işletim kartı en çok iki işçiye izin veriyor.
- Ç DL-3 sahte sunucuyla yazılır, kabulü gerçek uçları bekler; paket buna açıkça izin veriyor. Yazım ve kabul CT'ce %80–%20 bölündü.
- **Saatlere girmeyenler:** paket yazımı (Toplantı eki 6–12, Zaman eki 3–6 saat; ötekiler tahmin edilmedi), MOD-0290-FU08'in ana dala alınması, Ö-7 ve Çalışan rolü (kimlik tarafı), Zaman Çizelgesi
  kurulumu ve denemesi (6 saat), elle posta denemesi, makine yükü yüzünden tekrarlanan testler, birleştirme, canlıya çıkış.

| Grup | A paket saati | A plan saati | B paket saati | B plan saati | C paket saati | C plan saati |
|---|---|---|---|---|---|---|
| Çalışan | 45–68,5 | 73,80 | 37,5–56,5 | 61,10 | 17,5–26,5 | 28,60 |
| Ön koşul | 42–66 | 70,40 | 39,5–61 | 65,50 | 13–20 | 21,55 |
| İzin | 31,5–52,5 | 54,75 | 21–35 | 36,50 | 21–35 | 36,50 |
| Toplantı | 43,5–70 | 56,75 | 43,5–70 | 56,75 | 37–57 | 47,00 |
| Zaman | 26,5–28,5 | 27,50 | 14,5–16 | 15,25 | 14,5–16 | 15,25 |
| **Toplam** | 188,5–285,5 | **283,20** | 156–238,5 | **235,10** | 103–154,5 | **148,90** |

Paket saati = belgelerdeki alt–üst uç. Toplantı taslağını inceleyenin sayısı 3,5–4,5 saat daha yüksektir (47–74,5).

### Hız değişirse kod ne zaman biter

| Hız oranı | Günde 8 saat | Günde 10 saat | Günde 12 saat |
|---|---|---|---|
| 1 | A 15 Oca · **B 11 Oca** · C 6 Oca | A 11 Oca · **B 8 Oca** · C 4 Oca | A 9 Oca · **B 6 Oca** · C 3 Oca |
| 0,8 | A 11 Oca · **B 8 Oca** · C 4 Oca | A 9 Oca · **B 6 Oca** · C 3 Oca | A 7 Oca · **B 5 Oca** · C 3 Oca |
| 0,6 | A 8 Oca · **B 5 Oca** · C 3 Oca | A 6 Oca · **B 4 Oca** · C 2 Oca | A 6 Oca · **B 4 Oca** · C 2 Oca |

Her hücrede sıra o hıza göre yeniden kuruldu; sıra sabit kalırsa bir gün geç bitebilir. B'nin son kod günü 6 Ocak'tır; günde 10 saatte oran en çok 0,8, günde 8 saatte en çok 0,6 olmalıdır. Tabloda 1 = plan saati aynen tutar.

## 3. A ve B: tek sıra

İki senaryo aynı sırayı izler. **+** işaretli işler yalnız A'dadır; B'nin işi varken onlara geçilmez, hat boş kalırsa yapılır. İzin'in başka modül beklemeyen
dilimleri de boş kalan hatta öne alınır. ✓ = o gün biter. Oran 1,0, günde 12 saat:

| Gün | Hat 1 | Hat 2 | Günün saati | Biriken |
|---|---|---|---|---|
| 27 Ara Paz | Ç DL-1✓, Ö-5 | Ö-6✓, Ö-9✓, T S28-P1✓, T S28-P2 | 24,00 | 24,00 |
| 28 Ara Pzt | Ö-5✓, Ç DL-2✓, Ç DL-3 yazım | T S28-P2✓, T S28-P3✓, T S28-P4✓, İ DL-1 | 24,00 | 48,00 |
| 29 Ara Sal | Ç DL-3 yazım✓, Ö-3 dizin çifti✓, Ö-3 kalan | İ DL-1✓, Ö-1 taşıma✓, Ö-1 kalan | 24,00 | 72,00 |
| 30 Ara Çar | Ö-3 kalan✓, Ö-3 İzin çifti✓, T OC-01✓, Ö-10✓, T OC-02 | Ö-1 kalan✓, Ö-4a | 24,00 | 96,00 |
| 31 Ara Per | T OC-02✓, T OC-10a✓, T OC-03✓, T OC-04 | Ö-4a✓, Ö-2✓, Ö-4b | 24,00 | 120,00 |
| 1 Oca Cum | — | — | 0,00 | 120,00 |
| 2 Oca Cmt | T OC-04✓, Ç DL-3 kabul✓, Ç DL-4 | Ö-4b✓, Z K0–K3 | 24,00 | 144,00 |
| 3 Oca Paz | Ç DL-4✓, Ç DL-5 | Z K0–K3✓, İ DL-2✓, İ DL-3 | 24,00 | 168,00 |
| 4 Oca Pzt | Ç DL-5✓, Ç DL-6 | İ DL-3✓, İ DL-19✓, İ DL-5✓, T OC-11a✓, T OC-06 | 24,00 | 192,00 |
| 5 Oca Sal | Ç DL-6✓, Ç düzeltme (A-3)✓, P-7 rota✓, T OC-13✓, T OC-14a✓, E-5 liste araması | T OC-06✓, İ DL-6✓, İ DL-7✓, İ DL-8 | 24,00 | 216,00 |
| 6 Oca Çar | E-5 liste araması✓, İ DL-10✓, İ DL-11✓, İ DL-12✓, **+** İ DL-14 | İ DL-8✓, Ö-4c✓, **+** Ç DL-8 | 24,00 | 240,00 |
| 7 Oca Per | **+** İ DL-14✓, **+** İ DL-13✓, **+** İ DL-15✓, **+** Ç DL-9✓, **+** P-5 kart | **+** Ç DL-8✓, **+** Z K4–K9 | 24,00 | 264,00 |
| 8 Oca Cum | **+** P-5 kart✓, **+** İ DL-9✓, **+** Ö-8✓ | **+** Z K4–K9✓ | 12,35 | 276,35 |
| 9 Oca Cmt | **+** İ DL-4✓, **+** İ DL-16✓ | **+** Ç DL-7✓ | 6,85 | 283,20 |

- **B 6 Ocak'ta biter.** A 9 Ocak'ta biter; bu, birleştirme ve canlıya çıkış gününü geçer. Oran 0,8 olursa B 5 Oca, A 7 Oca.
- **B'yi uzatan zincir:** Ç DL-1 → … → DL-6 → A-3 düzeltmesi → Ö-4c: 70,55 plan saati. İki hatta asıl sınır zincir değil, toplam ajan saatidir.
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
| İzin | Deneme ortamında izin isteme ve onay baştan sona gösterilir | **Kimse gerçek izin isteyemez.** İK'nın bütün talepler, izin türleri ve hak–bakiye ekranları yer kalırsa yapılır. İzinler bugünkü yolla tutulur; açılışta İK kalan günleri girer |
| Toplantı | Toplantı açar, doğru saatle davet gider; davetli yanıtlar; saat değişince yeniden sorulur; tutanak yayımlanır ve düzeltilir. Yalnız düzenleyen ve yetkili değiştirir | Meet bağlantısını sistem üretmez; iptal postasında neden yazmaz |
| Zaman Çizelgesi | Haftasını girer, kayıt sürerken yazdığı süre kaybolmaz; eksik günü görür, gönderir; onaylayan ne onayladığını görür | Yazılı yardım ve telefonda not yok; "8.30" bugünkü gibi 8:15 okunur; "Kaydet" ilk tıklamada çalışmayabilir; izinli gün çizelgede görünmez |

**Koşullar:** (1) iki hat gerçekten günde 12 saat çalışır; (2) 26 Aralık sözleri o gün, eklerin onayı yukarıdaki günlerde gelir; MOD-0290-FU08 en geç 30 Aralık sabahı ana daldadır; (3) hız oranı en çok 1,0;
(4) Windows ölçülmüş ve çalışır; (5) ilk gerçek çalışan kaydından önce E-5, ilk aktif çalışandan önce Ö-4c biter; (6) ikinci kişi 7 Ocak'ta hazırdır.

**Riskler:**

| Risk | Etkisi | Önlem |
|---|---|---|
| Bütün onaylar gecikir | 1, 2, 3 gün gecikme: 7 Oca, 8 Oca, 9 Oca | Metinler 26–28 Aralık'ta yazılır ve incelenir |
| İşler üst uçta çıkar | 284 saat gerekir, 240 var; sığmaz | §4'teki karar noktası |
| Üç servisli işler (Ç DL-4, DL-5, Ö-1) yavaş gider | Emsal az; oran burada yükselebilir | 30 Aralık ölçümünde Ö-1 ayrı bakılır |
| FU06 onayı gecikir | 31 Aralık'ta gelirse B 7 Oca, 2 Ocak'ta gelirse 8 Oca | §3.4 |
| MOD-0290-FU08 ana dala girmez | B 236,75 saate çıkar, yine 6 Oca; ama aynı uç iki yerde yazılmış olur | Önce FU08 birleştirilir |
| İki hat aynı anda Platform'a yazar | Çakışan çift yok (§3.5); yine de tek hatta düşerse 10 Oca | Her iş metnine §3.5'teki dosya kuralı yazılır |
| Bilgisayar yetmez | Testler tekrarlanır | Windows ölçülmeden 12 saat varsayılmaz |

**Yer daralırsa iniş sırası:** İzin DL-13, 14 ve 15 (9,80 saat) zaten B'nin dışında. Sonra Toplantı taslağının kendi sırası: saat değişince yeniden sorma (OC-06), yanıt çubuğu,
devam toplantısının kişileri, "Yayımla önce kaydeder", "başlamamış" denetimi; Google Meet düğmesi en son. Bu da yetmezse İzin'in bütün işleri iner (37,15 saat);
işe giriş akışını bırakmadan **önce** bu seçenek sahibe sunulur. K0–K3, S28 ve "inmez" işler hiç inmez.

DL-15 beş İzin sayfasının son denetimlerini de taşır; yapılana kadar İzin ekranları bitmiş sayılmaz. Sahibe bugün söylenir.

### 3.2 A: hepsi

**B'ye ek olarak:** çalışan kendi hesabıyla gerçek izin ister; yönetici e-posta alır; İK listeleri gerçek çalışanla dolar; işe giriş onayı Görev Merkezi'nde görünür;
Zaman Çizelgesi'nde yardım ve telefon düzeltmeleri tamamlanır.
**Yine olmaz:** saatlik izin, izinli günün çizelgede görünmesi, Meet bağlantısını sistemin üretmesi, takvim sonradan değişince izin günlerinin iadesi (İ DL-17).

**B'ye ek koşullar:** hız oranı **en çok 0,8**; Ö-7 en geç 4 Ocak'ta; Ö-8 ve P-5 onaylı; İzin'in yetkisi rollere elle verilmiş; İzin'in hukuk soruları (L-1…L-9)
için İK'nın bugünkü davranışı kabul etmesi. Pay yoktur: oran 0,8'de bile kod 7 Ocak'ta biter.

### 3.3 C: son çare

**Yapabilir:** İK çalışanları taslak olarak girer ve listeler; Toplantı güvenli çalışır, davet doğru saatle ve sonradan eklenene de gider, tutanak düzeltilir;
Zaman Çizelgesi K0–K3 ile kullanılır; İzin deneme verisiyle gösterilir.
**Yapamaz:** çalışanı onaylayamaz, numara veremez, aktif edemez; gerçek izin isteyemez. Toplantı'da saat değişince yanıtlar sıfırlanmaz; ayrıntı sayfasında yanıt
çubuğu yoktur, verilen yanıt değiştirilemez; devam toplantısı kişisiz açılır; yayımlamadan önce elle kaydetmek gerekir; başlamamış toplantı yanlışlıkla yayımlanabilir.
**Google Meet düğmesi C'de vardır.** Toplantı taslağının iniş sırasına uyuldu: ilk beş iş iner, sahibin istediği düğme en son iner.
**Koşullar:** 26 Aralık sözleri; Ö-1'in taşıma parçası ve Ö-3'ün dizin çifti 29, Ö-4a ve Toplantı 30 Aralık'ta, Zaman 2 Ocak'ta onaylı. 148,90 plan saati:

| Gün | Hat 1 | Hat 2 | Günün saati | Biriken |
|---|---|---|---|---|
| 27 Ara Paz | T S28-P1✓, T S28-P2✓, T S28-P3 | Ç DL-1✓, Ö-6 | 24,00 | 24,00 |
| 28 Ara Pzt | T S28-P3✓, T S28-P4✓, Ö-9✓, Ö-5✓, İ DL-3 | Ö-6✓, İ DL-1✓, İ DL-2✓ | 21,30 | 45,30 |
| 29 Ara Sal | İ DL-3✓, İ DL-19✓, İ DL-5✓, Ö-3 dizin çifti✓, Ç DL-3 yazım | Ç DL-2✓, Ö-1 taşıma✓, İ DL-6 | 24,00 | 69,30 |
| 30 Ara Çar | Ç DL-3 yazım✓, Ö-4a | İ DL-6✓, T OC-01✓, T OC-02 | 24,00 | 93,30 |
| 31 Ara Per | Ö-4a✓, P-7 rota✓, İ DL-7✓, İ DL-8✓ | T OC-02✓, T OC-10a✓, T OC-03✓, T OC-04 | 20,75 | 114,05 |
| 1 Oca Cum | — | — | 0,00 | 114,05 |
| 2 Oca Cmt | Z K0–K3 | T OC-04✓, İ DL-10✓, İ DL-11✓, T OC-11a✓, T OC-13✓, T OC-14a | 24,00 | 138,05 |
| 3 Oca Paz | Z K0–K3✓, Ç DL-3 kabul✓ | T OC-14a✓, İ DL-12✓, E-5 liste araması✓ | 10,85 | 148,90 |

Dipnot: C'de OC-11a yalnız davet sonucu kuralıdır (1 saat), OC-13 yalnız boş tutanak kuralıdır (2 saat), OC-02 yanıt çubuğu olmadan 2,5–4 saat sayıldı. Son sayının
alt ucu bizim orantımızdır.

C sahibin istediği işe giriş akışını vermez; yalnız §4'teki sınır aşılırsa seçilir ve o gün sahibe söylenir.

### 3.4 FU06 onaylanmadan kod taşınamaz: B'ye etkisi

Deneme deposundaki 39 kod dosyası, FU06 paketinin yeni sürümü incelenip onaylanmadan alınmaz. Arkasında 76,90 plan saati bekler: Ö-1, Ö-4, Ç DL-3'ün kabulü, DL-4, DL-5, DL-6
ve A-3 düzeltmesi. Bekleyen süre öteki işlerle doldurularak hesaplandı:

| FU06 yeni sürümü ne zaman onaylanır | B biter | C biter |
|---|---|---|
| 29 Aralık sabahı (plan) | 6 Oca | 3 Oca |
| 30 Aralık | 6 Oca | 3 Oca |
| 31 Aralık | 7 Oca | 3 Oca |
| 2 Ocak | 8 Oca | 3 Oca |
| 3 Ocak | 9 Oca | 4 Oca |
| 4 Ocak | 10 Oca | 5 Oca |

**Bir gün gecikme emilir, ikinci gün B'yi 6 Ocak'tan çıkarır.** Bu yüzden FU06 metni 27 Aralık'ta yazılır, 28 Aralık'ta incelenir. 31 Aralık sabahı hâlâ onay yoksa
iş indirmek tarihi geri getirmez; geciken kısım uzun zincirdir. O zaman sahibe iki yol sunulur: C, ya da birleştirme gününü kaydırmak.

### 3.5 Platform'da yan yana yazılan işler: dosya ölçümü

Dosya listeleri paketlerden, taslaklardan ve S28 iş metinlerinden (v0.3) çıkarıldı. Kod yazılmadı; yazarken çıkacak ek dosyalar bilinmez.

**Aynı satıra ya da sayıya yazan çiftler.** Hiçbiri planda yan yana değildir:

| Çift | Ortak dosya | Planda nasıl ayrıldı |
|---|---|---|
| Ö-6 ↔ T OC-01 | Rol ekranı `_IndexL10n.cshtml` ve `RoleAssignmentsIndex` 7 dil | 27 ve 30 Aralık. **Ö-6 kayarsa OC-01'den önce biter** |
| Ö-1 ↔ Ö-4a ↔ Ö-4b | `TrustedServiceTokenValidationExtensions.cs` | Tek hatta, arka arkaya |
| Ö-1 ↔ Ç DL-4 | `WorkflowTemplateCatalog.cs`, güvenilir başlatma listesi | Ç DL-4 Ö-1'i bekler |
| Ö-9 ↔ Ç DL-2 ve sonrası | `HcmEmployeeMasterManifestProvider.cs` | Ö-9 önce |
| Ç DL-2 ↔ Z K5 (A) | `page-help-ledger.md` başlığındaki sayı | 28 Aralık ve 6–7 Ocak |
| T OC-01, 02, 04, 06, 10a, 13 | `MeetingCommandHandlers.cs`, `form.js`, `MeetingModels.cs`, `api.js`, toplantı dil dosyaları | Toplantı tek sıra yürür |

Plan dışından iki çakışma: `wms-ct-01` dalı servis belirteci dosyasını, MOD-0018-FU33 izin sayısını (Ö-6 ile 15 → 18, FU33 de girerse 20) değiştiriyor. Sonra giren düzeltir.
Ö-3'ün kimlik servisi dosyalarına Ö-7 de dokunur; sıra §3.6'da.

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

**B'de yan yana düşen işler** (toplam Platform içi 41,10 saat; 1 saatten kısa ve ortak dosyasız olanlar yazılmadı):

| Yan yana yazılan | Gün | Saat | Ortak dosya |
|---|---|---|---|
| T OC-01 ↔ Ö-1 kalan | 30 Ara | 6,00 | yok |
| T OC-02 ↔ Ö-4a | 30 Ara, 31 Ara | 5,50 | yok |
| T OC-04 ↔ Z K0–K3 | 2 Oca | 3,90 | yok |
| Ö-4c ↔ İ DL-11 | 6 Oca | 3,60 | yok |
| T OC-04 ↔ Ö-4b | 31 Ara, 2 Oca | 3,35 | yok |
| Ö-4c ↔ İ DL-12 | 6 Oca | 2,60 | yok |
| T OC-03 ↔ Ö-4b | 31 Ara | 2,50 | yok |
| T OC-13 ↔ İ DL-6 | 5 Oca | 2,45 | yok |
| T OC-14a ↔ İ DL-7 | 5 Oca | 1,70 | yok |
| T S28-P2 ↔ Ö-5 | 27 Ara, 28 Ara | 1,65 | yok |
| T OC-13 ↔ İ DL-7 | 5 Oca | 1,55 | yok |
| T OC-03 ↔ Ö-2 | 31 Ara | 1,50 | yok |
| T OC-10a ↔ Ö-4a | 31 Ara | 1,40 | yok |
| T OC-14a ↔ İ DL-8 | 5 Oca | 1,30 | yok |
| T OC-10a ↔ Ö-2 | 31 Ara | 1,10 | yok |
| Ö-4c ↔ İ DL-10 | 6 Oca | 1,00 | yok |
| Ç DL-5 ↔ İ DL-3 | 3 Oca, 4 Oca | 4,55 | ortak dil ve yardım; yalnız ek satır |
| Ç DL-3 yazım ↔ İ DL-1 | 28 Ara, 29 Ara | 3,90 | ortak dil ve yardım; yalnız ek satır |
| Ç DL-5 ↔ İ DL-2 | 3 Oca | 2,40 | ortak dil ve yardım; yalnız ek satır |
| Ç DL-4 ↔ İ DL-2 | 3 Oca | 1,50 | ortak dil ve yardım; yalnız ek satır |

**Sonuç:** çakışma yüzünden yer değiştiren iş ve kayan gün yok. B'nin sırası yeni saatler ve onay günleri yüzünden değişti; İzin'in üç ekranı dışarı çıkınca bitiş yine 6 Ocak.
**Kural:** her iş ortak dil dosyasında kendi anahtar öbeğinin yanına ekler, dosyanın sonuna değil; kabulden önce öteki hattın son hâlini alır ve ilgili testi yeniden koşar.

### 3.6 Ö-7: hesap ile kişinin bağı

**Kural:** Ö-7, Ö-3'ün tamamı bitmeden başlamaz; ikisi aynı kimlik servisi dosyalarını yazar. Bu yüzden Ö-3'ün İzin çifti de öne alındı; Ö-3 30 Aralık'ta biter.

- **4 Ocak hedefi tutar, payı azdır.** Ö-7 4–6 saattir, %30 payla 6,50. Kimlik tarafı 31 Aralık'ta başlarsa aynı gün, en geç 2 Ocak'ta bitebilir. 1 Ocak ve hafta sonu
  çalışmazsa 31 Aralık'ta başlayıp 4 Ocak'ta bitirmesi gerekir.
- **Şartı:** kimlik tarafının paketi 30 Aralık'a kadar yazılmış, incelenmiş ve onaylanmış olmalı. Gün sözü henüz yok.
- **B ve C hiç etkilenmez.** Yalnız A'da Ç DL-8, Ç DL-9, İ DL-4 ve İ DL-16 bekler. Ç DL-8 plana göre 6 Ocak'ta başladığı için gerçek sınır bir gün öncesinin akşamıdır (hız oranı 1,0; hat daha hızlıysa
  4 Ocak hedefi gerekir):

| Ö-7 teslimi | A biter |
|---|---|
| 4 Ocak (hedef) | 9 Oca |
| 5 Ocak | 9 Oca |
| 6 Ocak | 9 Oca |
| 7 Ocak | 9 Oca |
| 8 Ocak | 10 Oca |

- **Ö-7 gelmeden ilerleyebilenler:** Ç DL-8'in yazımı (sahte sunucuyla), Ç DL-9'un numarayla okuma ve liste uçları, İ DL-4'ün yazımı (paketteki deneme kaynağıyla), İ DL-9, Z K4–K9,
  Ö-8 ve P-5. Bunların Ö-7'ye bağlı kabul maddeleri gerçek uçla ölçülmeden bitmiş sayılmaz. Bu ayrım bizim önerimizdir; tablo onu saymaz.
- **Düzeltilecek belge:** `o7-account-person-link.md` "Ö-7, sonra Ö-3'ün kalanı" diyor; bu sıra geçersizdir.
- **Erken karar:** bağlama uçları servis belirteciyle açılacaksa Ö-3'e bir çift daha girer (+0,5–1 saat). Bu, 29 Aralık'tan önce belli olmalı; yoksa Ö-3 yeniden açılır.

## 4. Karar noktaları

**Ölçü:** hız oranı = başlatmadan kabule geçen hat saati ÷ plan saati. Onay bekleme ve kapalı bilgisayar ayrı yazılır, orana girmez.
**Tek sayı:** `günlük saat ÷ hız oranı`. Gereken = kalan plan saati ÷ (iki hat × 10 gün):

| Tek sayı | Karar | Hesap |
|---|---|---|
| 15 ve üstü | A açık kalır | 283,20 saat, son işler sırayla beklediği için 12 saat ve 0,8 oran gerekir |
| 12 ve üstü | **B**; pay varsa İ DL-13, 14, 15 | 235,10 saat → 11,8 |
| 11–12 | **B, iniş sırasıyla** | Toplantı'nın inebilen beş işi inince 11,3 |
| 11'in altı | **C hazırlığı.** Önce sahibe sorulur: İzin tümüyle insin, işe giriş akışı kalsın mı? | İzin'siz B 197,95 saat → 9,9 |
| 9,9 altı | **C** | 148,90 saat → 7,4 |

Sınıra yakınsa 30 Aralık'ta yeniden ölçülür. Örnek: günde 10 saat ve oran 0,85 → 11,8: B, iniş sırasıyla.
Plan saatleri: Ç DL-1 11,70; S28-P1 ve P2 5,00'er; Ö-1 taşıma 3,90.

| Ne zaman | Ölçülecek sayılar | Karar |
|---|---|---|
| **28 Aralık akşamı** | Ç DL-1, S28-P1 ve S28-P2'nin oranı; hat başına gerçekten çalışılan saat (iki günde en az 24 beklenir); iş başına kabul koşusu ve yük yüzünden tekrar sayısı; Windows'ta bir derleme ve test süresi | Yukarıdaki tablo; 11'in altındaysa C'ye geçiş hazırlanır |
| **29 Aralık öğlen** | Ç DL-1 kabul edildi mi; FU06 ve Ö-3'ün iki eki onaylı mı; öteki eklerin incelemesi bitti mi; kimlik tarafı Ö-7 için gün verdi mi | Ç DL-1 kabul edilmediyse **C**. Ö-7 günü 4 Ocak'tan sonraysa ya da yoksa A kapanır |
| **30 Aralık akşamı** (kesin karar) | Kabul edilen işlerin plan saati toplamı (planda 96,00, başlamış işler dahil); bütün işlerin oranı; Ö-1, Ö-3 ve Ö-4 onaylı mı | Üçü onaylıysa yukarıdaki tablo uygulanır. Biri 31 Aralık sabahına da yetişmeyecekse **C**. A, ancak tek sayı en az 15 ve Ö-7 günü 4 Ocak ya da öncesiyse sürer |

**Planda 28 Aralık akşamı bitmiş olanlar:** Ç DL-1, Ç DL-2, Ö-5, Ö-6, Ö-9, T S28-P1, T S28-P2, T S28-P3, T S28-P4.
**30 Aralık akşamı:** Ç DL-1, Ç DL-2, Ç DL-3 yazım, Ö-1 taşıma, Ö-1 kalan, Ö-3 dizin çifti, Ö-3 kalan, Ö-3 İzin çifti, Ö-5, Ö-6, Ö-9, Ö-10, İ DL-1, T S28-P1, T S28-P2, T S28-P3, T S28-P4, T OC-01.

30 Aralık'ta C'ye dönülürse o güne dek C'de olmayan yaklaşık 26 saat harcanmış olur; C'nin kalanı yaklaşık 79 saattir ve 6 Ocak'a sığar.
Kodun başlangıcı kayarsa üç nokta da aynı kadar kayar.

## 5. Geçici çalışan kaynağı: öneriden çıktı

Seçenek olarak kalır: İzin, Çalışan modülünü beklemeden pozisyon atamasından "çalışan" bilgisini okuyabilir. Net 5,5–9 saat ekler, sonradan veri aktarması ister; iki bağımsız
görüş "yapılmasın" dedi. Yalnız 10 Ocak'ta gerçek izin istemek şart olursa açılır (`leave-interim-employee-source-draft-2026-12-25.md`).

## 6. Bugün, onay beklemeden yapılabilecek hazırlık

Belge işidir; ürün kodu ve push yoktur. Sıra, bekletme gücüne göredir:

1. **FU06'nın A-17'li yeni sürümü ve incelemesi**; ardından Ö-3, Ö-4, Ö-10, Ö-2 ekleri. Taslaklar inceleme sonrası düzeltildi (`four-modules-prereq-drafts/`); Ö-4 ve izin metninin açık bulguları kapanmalı. Ö-3 ve Ö-4'ün
   kimlikleri ayrılacak. MOD-0290-FU08'in ana dala giriş günü sorulur.
2. İzin sürüm 16: hazır metnin O-12'ye göre iki hâli (O, A ve D parçaları) kontrol edilir; söz gelince aynı gün işlenir.
3. Toplantı taslağı sürüm 6'nın kısa incelemesi ve paket eki; S28 iş metinlerindeki açık bulgular. Zaman Çizelgesi taslağı sürüm 3 UYGUN; paket eki yazılır.
4. İş metinleri: Ç DL-1 v0.4 hazır (inceleme UYGUN); Ç DL-2 ve DL-3 v0.2'nin incelemesi; İ DL-1 ve DL-2.
5. A'nın kalan işleri için iş metinleri; B erken biterse hat beklemesin.
6. §3.5'teki dosya kuralının iş metinlerine yazılması.
7. Kimlik tarafına üç soru: Ö-7'nin günü ve sözleşmesi, Ö-3'ü kim yazar, Ö-3 ile Ö-6'nın sırası.
8. Canlıya çıkış, yedek ve geri dönüş adımları; veri giriş listeleri.

## 7. Doğrulanmayanlar

- Hız oranı bu iş için ölçülmedi; ilk ölçü 28 Aralık'tadır. "Düşük, orta, yüksek" sözleri tahmine dayanır, gözlem değildir.
- Windows, canlı veritabanı, birleştirme isteği 576 ve kimlik tarafının teslim günü ölçülmedi.
- Ön koşul taslaklarının kapanış incelemesi: Ö-1, Ö-2, Ö-3, Ö-5, Ö-6, Ö-8, Ö-9 ve Ö-10 UYGUN; Ö-4, Ö-7, E-5 ve izin metni KOŞULLU. Bu bir onay değildir. Ö-4c'nin saati üst uca yakın çıkabilir.
- Dosya çakışması yalnız belgelerdeki listelerden ölçüldü; Ö-4 ve OC işlerinin bağımlılık kaydına satır ekleyip eklemeyeceği yazılı değil.
- MOD-0290-FU08'in ana dala ne zaman gireceği bilinmiyor.
- "Paket yok" sonucu paket adları, durumları ve metin aramalarına dayanır; her paket baştan sona okunmadı.
- Toplantı taslağı sürüm 6'nın sürüm 5'ten farkı ayrıca incelenmedi; saatleri ondan alındı.

## 8. Sürüm 2'den farkı

| Konu | Sürüm 2 | Sürüm 3 |
|---|---|---|
| Plan saati A / B / C | 269,60 / 230,10 / 152,50 | 283,20 / 235,10 / 148,90 |
| Bitiş A / B / C (12 saat, oran 1,0) | 9 / 6 / 3 Ocak | 9 Oca / 6 Oca / 3 Oca |
| İzin DL-13, 14, 15 | B'nin içinde | B'nin dışında, yer kalırsa ilk iş |
| Toplantı'nın iki sorusu | Yoktu | 27 Aralık sözlerinde |
| C eşiği | 12'nin altı | Basamaklı; C hazırlığı 11'in altında |
| C'de Meet düğmesi | İnmişti | Duruyor; Toplantı'nın iniş sırasına uyuldu |
| Ö-7 sırası | Yazılmamıştı | Ö-3'ten sonra; §3.6 |
| Söz listesi | Dokuz söz 26 Aralık'ta, sekiz onay 29 Aralık'ta | Yedi satır 26 Aralık'ta; kalanı güne bölündü |
| Platform'da yan yana yazma | Ölçülmemişti | §3.5 |
| FU06 onayı | Etkisi yoktu | §3.4 |

**Saati değişenler:** Ö-1 12–19; Ö-2 1,5–2,5; Ö-4 14–20,5 (4a 4,5–6,5; 4b 3,5–5,5; 4c 6–8,5); Ö-5 ve Ö-9 1–1,5'er; Ö-6 1,5–2,5; Ö-7 4–6 (kimlik tarafı); Ö-8 ile P-5 birlikte 2,5–5; Ö-10 0,5–1,5 (FU08 ana dala girerse); Zaman K0–K3 14,5–16 (veri kaybını önleyen K0 eklendi),
K4–K9 12–12,5; yeni E-5 1–1,5. Ö-1, Ö-4, Ö-5 ve Ö-9'un sayıları bu sürüm yazılırken biten bağımsız incelemeden sonraki taslaklardan gelir; görevde verilen 11,5–18 ve 10–14,5'in yerini aldı.

## Dayanak

`docs/records/reviews/four-modules/2026-12-25-schedule-review-v2.md` ve `2026-12-25-schedule-review.md` · `MOD-0251-core-hr-employee-master.md` · `MOD-0280-FU02-leave-absence-management.md` sürüm 15 ·
`leave-o12-ready-text-2026-12-25.md` · `four-modules-prereq-drafts/` ve incelemeleri `2026-12-25-prereq-drafts-review.md`, `…-v2.md` · Toplantı `JANUARY-2027-SCOPE-DRAFT.md` sürüm 6 · Zaman Çizelgesi `JANUARY-2027-SCOPE-DRAFT.md` sürüm 3 (`40e25f3a`) · S28 iş metinleri `MG-MEET-S28-P1…P4` (v0.3 dosya listeleri, v0.4) ·
`four-modules-2027-01-10-work-ledger.md` · `control-tower-operating-card.md` (S-99, S-115, S-117) · `execution/approvals/` · `cross-module-change-consent.md` ·
deneme deposu `lane/mod-0023-restricted-content` @ `e604ddb08` (yalnız okundu). Toplamlar Python ile hesaplandı.
