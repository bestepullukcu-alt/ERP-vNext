# Sahibin onaylayacağı sözler

> **TASLAK, onay değil.** Siz yazmadan hiçbir izin verilmiş sayılmaz. Hazırlık tarihi: 2026-12-25; baştan yazıldı. Dosyaların tam listesi aynı klasördeki taslaklardadır.
> **Her söz tek karardır.** Toplu "hepsine evet" yoktur. Söylemediğiniz iş durur, ötekiler sürer.
> Yalnız **Ö-1a** GitHub'a gönderme içerir. Depo **herkese açıktır**. Birleştirme, canlıya çıkış, sır, `ocelot.json` ve listede olmayan dosya hiçbir sözde yoktur.

## A. 26 Aralık'ta istenecekler

### Çalışan paketi, sürüm 6
- **Karar:** paket uygulanabilir mi? Ö-5, Ö-6 ve Ö-9 izinleri bu onay olmadan koda dönmez.
- **Örnek:** Ayşe'nin işe girişi, listesi ve onayı bu pakette yazıyor.
- **Kapsamaz:** başka modülün hiçbir dosyasını.
- **Söz:** paketin kendi onay mesajı, «onayla» (özet `c6cfa1f8…`). O mesajı CT gönderir.

### Ö-5: kiracının saat dilimi
- **Karar:** İK servisi kiracının saatini okuyabilsin mi? İstanbul'da gece 01:00'de sunucuda hâlâ dün; Ayşe'nin başlangıcı bir gün kayabilir.
- **Yer:** Platform; kiracı ayarları ve MOD-0024'ün `WorkingHoursProvider.cs` dosyası.
- **Risk:** orta. Takvimin bugünkü davranışı değişmez; başka ayar okunmaz.
- **Seçenek:** (a) bu işte, 1–1,5 saat, önerimiz · (b) ayrı iş · (c) bırak; Çalışan formu kabul edilemez.
- **Söz:** «Ö-5: evet. Yalnız kiracının saat dilimini okuyan bir iç uç, `WorkingHoursProvider` içindeki kuralın ortak sınıfa alınması ve testleri.»

### Ö-6: üç yeni çalışan izni
- **Karar:** "bütün şirketleri gör", "başkasının taslağını iptal et", "hesap bağla" izinleri açılsın mı? Örnek: yönetici Can, siz vermedikçe Ayşe'yi görmez.
- **Yer:** MOD-0018, yetkiler (`DataSeeder.cs`, `ExplicitGrantOnlyPermissions.cs`, izin kapsam listesi, testler) ve rol ekranının sözlüğü.
- **Risk:** yüksek; yanlış yapılırsa yönetici herkesi görür. Bunu ölçen test işin içindedir.
- **Seçenek:** (a) bu işte, 1,5–2,5 saat, önerimiz · (b) ayrı iş · (c) bırak; Çalışan listesi boş kalır.
- **Söz:** «Ö-6: evet. Üç izin kataloğa girer, hiçbir role kendiliğinden verilmez. Rol ekranına iki ad, 7 dilde.»

### Ö-9: çalışan menüsü
- **Karar:** menü "görme" yerine "arama" iznine baksın mı? Örnek: yalnız "görme" izni olan Can menüyü artık görmez; listeyi zaten açamıyordu.
- **Yer:** Platform modül kaydı, `HcmEmployeeMasterManifestProvider.cs` ve yeni testi. Yeni sayfa eklenmez, dört yetki satırı eklenir.
- **Risk:** orta. Onaylama ve hassas bilgiyi görme izinleri yeni kiracının yöneticisine kendiliğinden gider; Ö-6'nın "bütün şirketleri gör" izni olmadan bir şey açmaz. Bu yüzden Ö-6'dan sonra yapılır.
- **Seçenek:** (a) bu işte, 1–1,5 saat, önerimiz · (b) ayrı iş · (c) bırak; yetkiler ekrandan verilemez.
- **Söz:** «Ö-9: evet. Menü artık "arama" iznine bakar; yalnız "görme" izni olan kişi menüyü görmez. Yalnız dört yetki satırı eklenir; sonrakiler ayrıca sorulur.»

### Ö-1a: yazılmış işin yedeği
- **Karar:** onay motorunun, görüldüğü kadarıyla yalnız bu bilgisayarda duran işi GitHub'a yedeklensin mi? Örnek: disk bozulursa üç dilim kod kaybolur.
- **Yer:** deneme deposu, `lane/mod-0023-restricted-content`; 16 commit **herkese açık** olur.
- **Risk:** yüksek. Göndermeden önce sır, e-posta ve kişi adı taraması yapılır; bir şey çıkarsa gönderilmez, size sorulur.
- **Seçenek:** (a) yedekle, önerimiz · (b) başka yere kopyala · (c) bırak.
- **Söz:** «Ö-1a: evet. Deneme dalı `e604ddb08` GitHub'a yedeklensin; önce sır, e-posta ve kişi adı taraması yapılsın.»

### Ö-1b: iki belgenin alınması
- **Karar:** o işin paketi ve karar belgesi ana deponun yeni bir dalına alınsın mı? Örnek: Ayşe'nin ret gerekçesinin gizli kalma kuralı orada yazılı.
- **Yer:** MOD-0023; `MOD-0023-FU06-restricted-content.md` ve karar kaydı.
- **Risk:** düşük; yalnız belge, yalnız bu bilgisayardaki dal. 39 kod dosyası kapsamda değil: paketin yeni sürümüne «onayla» deyince taşınır.
- **Seçenek:** (a) al, önerimiz · (b) ayrı iş · (c) bırak; yeni sürüm yazılamaz, kod taşınamaz.
- **Söz:** «Ö-1b: evet. Paket ve karar belgesi yeni dala alınsın; yalnız yerel, GitHub'a gönderilmesin.»

### Ö-1c: FU06 numarası
- **Karar:** iki işe verilmiş FU06 numarası hangisinde kalsın? Önerimiz gizli içerik: kodu ve testleri bu adla yazılmış; öteki yalnız metin.
- **Risk:** düşük. Öteki iş sizin 9 Aralık kararınızda bu adla geçiyor; onun düzeltilmesi ayrı sözdür (Ö-1d).
- **Kapsamaz:** ön sipariş ekibinin belgelerini.
- **Söz:** «Ö-1c: evet. FU06 numarası gizli içerikte kalsın; ön sipariş ekibine haber verilsin.»

### O-12: izin kartı
- **Karar:** Ayşe'nin izin talebi Mehmet'in Görev Merkezi kartında yalnız "Onayla" ve sayfa bağlantısıyla mı görünsün? Bugün Mehmet kutuya "ameliyat olacakmış" yazabiliyor.
- **Yer:** MOD-0024; üç kod dosyası ve iki testi. Önce WC1 ve DCP-004 belgelerine ek yazılır, eke ayrıca «onayla» istenir.
- **Risk:** Mehmet birkaç gün yoksa ve tek yöneticiyse talep onu bekler.
- **Seçenek:** (a) kapat, 1–2 saat, önerimiz · (b) ayrı iş · (c) bırak; sağlık bilgisi yazılabileceğini yazılı kabul edersiniz.
- **Söz:** «O-12: evet. Yalnız izin kartında ret, bilgi iste, devret ve not kapansın. Tek yönetici yoksa talep onu bekler.»

## B. Sonra istenecekler

### Ö-1d: iptal kuralının yeni numarası (ön sipariş ekibi yanıt verince)
- **Karar:** "görevi yalnız başlatan iptal eder" işi yeni numara alsın ve o ekibin belgeleri düzeltilsin mi?
- **Örnek:** bugün iki ekip "FU06" deyince ayrı işleri anlıyor.
- **Yer:** `MOD-0168-FU01-pre-order-mobile-hardening.md`, kendi karar kaydı ve kayıt defteri. O paketin onayı yenilenir.
- **Söz:** «Ö-1d: evet. İptal kuralı yeni numara alsın; numarayı ön sipariş ekibi ayırsın ve kendi belgesini düzeltsin.»

### DL-4 izni (iş metninde Ö-1e): işe giriş onayını motora tanıtma (Ö-1'in kodu taşınınca, Çalışan DL-4'ün kabulünden önce)
- **Karar:** onay motoru "işe giriş" onayını tanısın mı? Örnek: tanımazsa Ayşe'nin isteği gönderilince motor reddeder.
- **Yer:** MOD-0023; `Seed/workflow-templates/product-identity-templates.json` içinde bir gizli şablon ve `TrustedWorkflowStartAuthorization` ayarında bir İK girdisi (depoda geliştirme ayar dosyası); testleri.
- **Risk:** orta. MDM'nin yedi şablonu ve girdileri değişmez. Canlı ortam ayarı ve sırlar kapsamda değildir, ayrıca sorulur.
- **Seçenek:** (a) DL-4 ile birlikte, önerimiz · (b) MOD-0023 sahibi yazsın · (c) bırak; işe giriş onaya gidemez.
- **Söz:** «DL-4 izni: evet. Onay motoruna yalnız bir işe giriş şablonu, bir İK girdisi ve testleri eklensin; canlı ayar ayrıca sorulsun.»

### Ö-8: işe giriş kartı (Çalışan DL-7'den önce)
- **Karar:** Ayşe'nin işe giriş kartında ret ve bilgi iste kapansın mı? Bugün onaylayan karta onun hakkında özel bir gerekçe yazabilir.
- **Yer:** O-12 ile aynı beş dosya, yeni başlık çözücüsü ve 7 dilde başlık. Kartta kişi adı görünmez.
- **Risk:** orta. Ret, onay sayfasında yapılır. Önce belge eki ve onun «onayla» sözü.
- **Seçenek:** (a) kapat, 1,5–3 saat, önerimiz · (b) ayrı iş · (c) bırak.
- **Söz:** «Ö-8: evet. Yalnız işe giriş kartında ret, bilgi iste ve not kapansın; Onayla ve notsuz Devret kalsın. Başlık kişi adı içermeden 7 dilde yazılsın.»

### E-5a: kayıtlı görünüm aranan adı saklamasın (ilk gerçek çalışandan önce)
- **Karar:** ortak listeye "aramayı saklama" seçeneği eklensin mi? Bugün "Ayşe" arayıp görünümü kaydeden uzmanın kaydında ad kalıyor.
- **Yer:** MOD-0286'nın standardı; `diten-datatable.js` ve iki testi. 68 sayfa betiği kullanıyor.
- **Risk:** orta. Seçeneği yazmayan sayfada hiçbir şey değişmez; bunu ölçen test vardır.
- **Seçenek:** (a) bu işte, 1–1,5 saat, önerimiz · (b) ayrı iş · (c) bırak; ad kayıtta kalır.
- **Söz:** «E-5a: evet. Ortak listeye isteğe bağlı "aramayı saklama" seçeneği ve testleri; yalnız Çalışan listesi kullansın.»

## C. Sözü olmayan işler

| İş | Ne zaman sorulur |
|---|---|
| Ö-1'in kodu, Ö-2, Ö-3, Ö-4, Ö-10 | Paketi ya da eki yazılıp incelenince tek tek «onayla». Ö-2'nin kural satırı ayrıca |
| E-5b, aynı seçeneğin kural metni (`.antigravity`, beş dosya) | Metni hazırlanınca sorulur |
| Ö-7, hesap–kişi bağı | Kod sözü istenmez; `o7-account-person-link.md` içindeki mesajı kimlik modülü sorumlusuna iletmeniz yeter |
