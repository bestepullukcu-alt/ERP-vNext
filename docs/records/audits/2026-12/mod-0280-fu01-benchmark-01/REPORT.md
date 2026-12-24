# Zaman Çizelgesi (MOD-0280-FU01): bugünkü durum, benzer ürünler ve 10 Ocak 2027 eksikleri

Tarih: 2026-12-25 · Ölçülen sürüm: `chore/ct/mg-ct-02` @ `0ead6fb49` · Paket sha256: `6e95726d…31472`

**Yöntem:** Kod ve paketler okundu; hiçbir şey çalıştırılmadı. "Doğrulandı" sözü bu raporda "kodda okundu" demektir. Ekranda denenmesi
gerekenler ayrıca yazıldı. Saatler kaba tahmindir (kod + test; inceleme ve onay beklemesi hariç). Rapor kod ya da paket onayı değildir.

## 1. Sonuç

1. **Modül kullanılabilir durumda.** Haftalık giriş, gönderme, onay, ret, düzeltme, toplantı önerisi ve sayaç kodda var. DL-1…DL-5
   yazılmış; DL-6 (ekip toplamları) ve DL-7 (kişi raporu) yok.
2. **10 Ocak için öneri: yaklaşık 21 saat kod ve test, 6 saat kurulum ve deneme; toplam 27 saat.** Yeni özellik yok; onaylayanın
   gördüğü, eksik hafta uyarısı, telefon ve yardım düzeltilir (§6).
3. **En önemli hatalar:** onaylayan kategori adı yerine kod görüyor; notlar telefonda onaylayana görünmüyor; yarım hafta uyarısız gönderilip
   kilitleniyor; biten görev listede çıkmıyor; eski haftayı açmanın ekranı yok.
4. **İzin günü çizelgede hiç görünmüyor.** İki paketin kuralları birbirini yasaklamıyor, ama boşluk var: izin günündeki saatin ne olacağını
   hiçbiri yazmıyor. Çalışma defteri izin gününü plana koymuş (satır 184), İzin paketi ise "sonra" listesine yazmış. Öneri: İzin canlıya
   çıkınca hemen sonra; o zamana kadar haftalık hatırlatma kapalı kalır.
5. **Koddan önce kurulum şart:** kategoriler, yedek onaylayan pozisyonu, rol yetkileri ve arka plan işleri ayarlanmazsa modül ilk gün takılır (§6.2).

## 2. Ürünün bugünkü hâli

Kısaltmalar: `TE` = `services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry` · `JS` = `frontend/Diten.Web/wwwroot/assets/js/TimeEntry` ·
`WH` = aynı Application altında `Features/WorkingHours/WorkingHoursProvider.cs` · `resx` = `frontend/Diten.Web/Resources/Views/TimeEntry/TimeEntryIndex.tr.resx`.
Dosya adı tek başına yazılmışsa `TE` altındadır.

### 2.1 Teslim dilimleri

| Dilim | İçerik | Kodda |
|---|---|---|
| DL-1 | Kayıt, hafta, gönderme, onay sonucu | Var |
| DL-2 | Sayaç ve toplantı önerileri | Var |
| DL-3 | "Zaman Çizelgem" sayfası | Var |
| DL-4 | Onay, kategori ve ayar sayfaları | Var |
| DL-5 | Hatırlatma ve bildirimler | Var; temel ayarda işler kapalı |
| DL-6 | Ekip toplamları | **Yok.** Kodlama onayı kayıtlı (`execution/approvals/approvals.tsv:77`), paketin §27'si hâlâ onay bekliyor yazıyor. Yalnız iki yetki adı tanımlı (AuthService `ExplicitGrantOnlyPermissions.cs:51,57`) |
| DL-7 | Kişi bazında rapor | **Yok**, planlanmadı; hukuk cevabını bekler (paket §22) |

### 2.2 Ekranlar ve alanlar

| Ekran | Kim | Girilen alan | Nerede görünür |
|---|---|---|---|
| Zaman Çizelgem (`/TimeEntry`) | Çalışan | Görev ya da kategori satırı; gün başına süre; gün notu (500 harf); düzeltme nedeni (1000 harf); toplantı için Katıldım / Katılmadım | Kendi haftası; gönderilince onaylayan. Onaylanan görev süresi, görevin harcanan süresine eklenir |
| Onaylar (`/TimeEntry/Approvals`) | Yönetici | Onay; işaretsiz haftalara toplu onay | Çalışanın haftası ve durum geçmişi |
| Onay ayrıntısı | Yönetici | Onay ya da ret; rette neden zorunlu | Neden çalışanın sayfasında görünür |
| Kategoriler | Yetkili kişi | Kod, ad, açıklama, çalışma sayılır mı, sıra | Çalışanın kategori listesi. Onaylayan yalnız **kodu** görür (hata B1) |
| Ayarlar | Yetkili kişi | Yedek onaylayan pozisyonu, haftalık hatırlatma, şirket başına sayaç ve nedeni | Onay yolu, hatırlatma e-postası, sayaç düğmesi |
| Sayaç | Çalışan | Görev Merkezi kartında başlat / durdur; üst çubukta durdur | Çizelgede ayrı sayaç satırı |

### 2.3 İşlev işlev durum

| İşlev | Durum | Not ve kanıt |
|---|---|---|
| Haftalık giriş | Çalışıyor | `1:30`, `1,5`, `90dk` yazılabilir, 15 dakikaya yuvarlanır (`JS/core.js:37-67`). 11 saat üstü işaretlenir, 16 saat üstü reddedilir |
| Sayaç | Çalışıyor, **başlangıçta kapalı** | Şirket ayarı yoksa kapalı (paket `:315`). Kişi başına tek sayaç; ikincisi birinciyi durdurur, geri alma düğmesi var (`TimerService.cs:119-196`; `WorkCenterNext/app.js:8140-8163`). Kategori için başlatma düğmesi yok |
| Toplu giriş | Yarım | Plandan doldurma var; her öneri tek tek kabul edilir. "Bütün haftaya aynı süre" yok |
| Kopyalama | Yarım | Geçen haftanın yalnız satırları gelir; süre ve not gelmez (`JS/core.js:308-327`). Ekranda satır kaldırma düğmesi yok |
| Gönderme, geri çekme | Çalışıyor, uyarı eksik | Onaylayan yoksa durur, kendiliğinden onaylanmaz (`SubmitTimesheetWeekHandler.cs:135-139`) |
| Onay, ret | Çalışıyor, görüntü hatalı | Kişi kendini onaylayamaz (`ApproverResolver.cs:58-88`) |
| Düzeltme | Çalışıyor | Yeni sürüm onaylanana dek eski onaylı hafta geçerli kalır |
| Kilit | Yarım | Bu hafta + önceki 4 hafta açık (`TimeEntryModels.cs:116`). Eski haftayı açma sunucuda var, **ekranda yok** |
| Rapor, dışa aktarma | Yok | DL-6 ve DL-7 |
| Telefon | Yarım | Gün görünümü var; not düğmesi ve tatil adı yok (`JS/index.js:996-1077`) |
| 7 dil | Anahtarlar tam | Dört metin takımında eksik anahtar bulunmadı. Çeviri niteliği denetlenmedi |
| Yardım | Yarım | İki sayfada kısa tur var; dört sayfanın hiçbirinde yazılı yardım metni bulunmadı (`PageHelpResource.*.resx` içinde yalnız `Tour.*` anahtarları) |

### 2.4 Kodda doğrulanan hatalar

| No | Hata | Kanıt | Kullanıcı ne yaşar |
|---|---|---|---|
| B1 | Onaylayan kategori adı yerine kod görür | `JS/Approvals/details.js:48-51` | "İç toplantı" yerine `INTERNAL_MEETING` |
| B2 | Not yalnız fare üstüne gelince çıkar | `JS/Approvals/details.js:122` | Telefondaki yönetici notu göremez |
| B3 | Eksik ya da bitmemiş hafta uyarısız gönderilir | `JS/index.js:330-342`; sunucuda hafta sonu denetimi yok | Çarşamba gönderen kişi perşembeyi yazamaz; geri çekmesi gerekir |
| B4 | Biten görev seçicide çıkmaz | `TaskGatewayAdapter.cs:78-86` | Görevi kapatan kişi saatini o göreve yazamaz; sunucu kaydı ise kabul ediyor |
| B5 | Aynı görev için plan satırı ve elle satır birlikte açılabilir; aynı güne ikisi de yazılırsa kayıt reddedilir | `JS/index.js:500-520`; `SaveTimeEntriesValidator.cs:56-70` | Bütün kayıt durur |
| B6 | Eski haftayı açmanın ekranı yok | API `admin/weeks/reopen` var; web'de çağıran bulunmadı; mesaj "zaman yöneticisine başvurun" diyor (`resx:176`) | Kimse açamaz |
| B7 | Geç reddedilen eski hafta kilitlenir | `TimesheetFinalizer.cs:253-263` ve `TimesheetWeekReader.cs:91-94` | Kişi reddedilen haftayı düzeltemez; B6 yüzünden çıkış yok |
| B8 | Toplantıyı kabul etme üç ayrı yazmadır, tek işlem değil | `AcceptTimeSuggestionHandler.cs:152-208` | Arada kesilirse toplantı "kabul edildi" görünür, satırı olmaz |
| B9 | Kategoriler kurulmadıysa "Katıldım" yanıltıcı mesaj verir | `AcceptTimeSuggestionHandler.cs:112-119`; `resx:168` | "Bu görev kullanılamaz" yazar, asıl neden eksik kategoridir |
| B10 | Sürüm çakışmasında yazılanlar kaybolur | `SaveTimeEntriesHandler.cs:287-290`; `JS/index.js:314-323` | İki sekme açıksa ya da sayaç arada durduysa sayfa yenilenir, girilenler gider |
| B11 | Geri çekmede dar bir boşluk: onay açık ama görevi yoksa iptal başarılı sayılır | `TimesheetApprovalService.cs:230-275`; kayıt: `docs/records/audits/2026-10/mod0023-s17-inspection-01/TIMESHEET-CANCEL-GAP.md` | Nadir: geri çekilen haftanın onayı açık kalabilir |

**Şüpheli, denenmeli:** Süre yazıp hemen Kaydet'e basınca ilk tıklama kaybolabilir; hücre değişince düğme yeniden çiziliyor
(`JS/index.js:643-652`, `:1199-1201`).

**Bilerek böyle, ama tuzak:** Toplantı ve sayaç satırı silinemez, en az 15 dakika kalır (`SaveTimeEntriesHandler.cs:219-223`). "Katıldım" ve
"Katılmadım" geri alınamaz (`DismissTimeSuggestionHandler.cs:59-77`).

## 3. Bağlı modüller

- **Görev Merkezi:** Kişinin açık görevleri listeye gelir. Onaylanan süre göreve işlenir; taslak süre işlenmez.
- **Planlı görev saatleri:** Öneri olarak gelir, kendiliğinden yazılmaz. Planın bütün süresi başlangıç gününe konur
  (`GetPlanFillInHandler.cs:51-59`); üç güne yayılan 12 saatlik iş ilk güne 12 saat önerir.
- **Toplantı:** Kişi "Katıldım" deyince ayrı satır olur. Aynı saatte çalışan sayaç ya da elle girişle çakışma denetlenmez.
- **Tatil:** Tam gün tatilde hedef 0, yarım günde yarıdır (`WH:150`). Tatil adı masaüstünde görünür, telefonda görünmez.

### 3.1 İzin ile ilişki

**Bugün:** İzin kodu henüz yok. İzinli günde hedef tam kalır, gün "eksik" görünür (`JS/core.js:245-249`), hatırlatma da gider
(`BackgroundJobs/TimesheetReminderJob.cs:249-266`). Çizelgede izin kategorisi açmak bilerek yasaktır (`CreateWorkCategoryValidator.cs:17-36`).

**İki paket çelişiyor mu?** Doğrudan çelişen kural bulunmadı. Dört fark kapatılmalı:

| Konu | Zaman Çizelgesi (FU01) | İzin (FU02, revizyon 14) | Sonuç |
|---|---|---|---|
| İzin gününü kim gösterecek | İzin kapsam dışı (§20) | "Sonra" listesinde; `Features/TimeEntry` korunan yol | **Sahipsiz.** Çalışma defteri ise plana koymuş |
| Takvimden cevap gelmezse | Gün çalışma günü sayılır (`WH:304-306`) | Talep durur | Çizelge hedef gösterirken izin istenemeyebilir |
| Hafta sonuna gelen yarım tatil | Takvim "çalışma günü" derse yarım hedef verir (`WH:309-315`) | 0 gün sayar | Örnek: 15 Mayıs 2027 Cumartesi. Çizelgede yarım gün hedef çıkabilir; denenmeli |
| Üstünde kimse olmayanın onayı | Tek yedek pozisyon | Şirkete göre pozisyon, sonra grup yedeği | Bilinen fark; sahip kararı 28 ile sonra birleşecek |

**Önerilen kural** (izin çizelgeye saat olarak kopyalanmaz, İzin modülünden okunup gösterilir):

| Durum | Öneri |
|---|---|
| Tam gün izin | Günde "İzinli" etiketi, hedef 0, eksik sayılmaz, hatırlatma gitmez |
| Yarım gün izin | "Yarım gün izinli", hedef yarıya iner |
| Tatil ile izin aynı gün | Tatil adı önde; hedef 0 |
| İzin türü | Çizelgede gösterilmez, yalnız "İzinli". Tür sağlık bilgisi sezdirebilir |
| İzin günü saat girilirse | Engellenmez; kişi uyarılır, onaylayan işareti görür |
| İzin sonradan onaylanırsa | Girilen saat silinmez. Taslakta kişi uyarılır; onaylı haftada işaret çıkar, gerekirse kişi düzeltme ister |
| Onaylı haftada izin iptal edilirse | Hafta onaylı kalır, etiket kalkar, eksik saat görünür; kişi düzeltme açar. Hafta kendiliğinden açılmaz |
| Bekleyen izin | Hedefi değiştirmez; istenirse "izin bekliyor" yazılır |

## 4. Benzer ürünler

Bütün sayfalara 2026-12-25'te bakıldı. **[A]** sayfa açılıp okundu, **[Ö]** yalnız arama özeti görüldü (zayıf kanıt). Adresler §9'da.
Bir belgede yazmaması, ürünün o işi yapmadığı anlamına gelmez.

| Konu | Biz | ERPNext | SAP | Oracle | Microsoft | Odoo | Clockify / Harvest |
|---|---|---|---|---|---|---|---|
| Hızlı giriş | Haftalık tablo | Satır satır başlangıç ve süre [A1] | CATS iş listesinden kopya [Ö] | Önceki ve sık kullanılan karttan kopya [A9] | Haftalık tablo, plandan alma [A4] | Tablo; önerilen projeler italik [A2] | Haftalık tablo, şablon [A12] |
| Geçen haftayı kopyalama | Yalnız satır | Bulunamadı | Bulunamadı | Var; tatil ve izin kopyalanmaz [Ö] | Süreyle birlikte [A4]; Finance mobilde yalnız satır [A7] | Bulunamadı | İkisi de seçilebilir [A12] |
| Sayaç gece yarısı | 00:00'da kapanır | Bulunamadı | Bulunamadı | Bulunamadı | Bulunamadı | Çıkış yapılmazsa gece sıfırlanır [A2] | Harvest'te durdurulana dek sürer [Ö] |
| Çakışan saat | Denetlenmez | Aynı kişide çakışma olmaz [A1b] | İzinle çakışmada hata notu [Ö] | Bulunamadı | Bulunamadı | Bulunamadı | Bulunamadı |
| İzin çizelgede | Yok | Çizelge sayfasında yok; devam kaydına yazılır [A14] | Takvimde izin ve tatil görünür [Ö] | Onaylı izin karta kendiliğinden gelir [Ö] | İzin satırı elle girilir [A6][A8] | Onaylı izin ve tatil kendiliğinden kayıt olur [A3] | İzinde hedef düşer; yarım gün yarıya iner [A13] |
| Onaylı haftaya sonradan izin | Tanımsız | Bulunamadı | Hafta yeniden hesaplanır, onaylı kalır [A11] | Bulunamadı | Bulunamadı | Bulunamadı | Bulunamadı |
| Onaydan sonra düzeltme | Yeni sürüm + onay | Bulunamadı | Düzeltme sürümü [A11] | Kurala göre düzenleme ya da değişiklik isteği [A9][Ö] | Geri alma isteği, neden ve onay [A5] | Bulunamadı | Yönetici onayı geri çeker [A10] |
| Eksik haftayı gönderme | Uyarısız, bütün hafta | Bulunamadı | Bulunamadı | Bulunamadı | Seçilen satır ya da hücre gönderilebilir [A4][A8] | Eksik gün kırmızı [A2] | Bulunamadı |
| Başkası adına giriş | Yok | Bulunamadı | İK düzeltebilir [Ö] | Yönetici girebilir [A9] | Vekil girebilir [A7] | Yetkili düzenleyebilir [A2] | Yönetici adına gönderebilir [A10] |
| Telefonda not | Yok | Bulunamadı | Bulunamadı | Bulunamadı | Var [A7b] | Bulunamadı | Bulunamadı |
| Ayrılan çalışan | Tarih bilinmez | Bulunamadı | Bulunamadı | Kart uyarmaz, aktarım reddeder [A15] | Bulunamadı | Bulunamadı | Bulunamadı |

**Çıkan dersler**

- Tek kişilik sayaç, düzeltmede eski onayın korunması ve kişinin kendini onaylayamaması sağlam; değiştirmeye gerek yok.
- En açık fark izin günüdür. Yöntemler ikiye ayrılıyor: Odoo izni saat kaydına çevirir, Clockify hedefi düşürür. Bize ikincisi uygun; izin
  saati çalışma toplamına karışmaz.
- SAP'nin onaylı haftayı izin yüzünden yeniden yazması bize gerekmez. Haftayı dokunulmaz bırakıp işaret göstermek daha küçük iştir.
- Süreyi de kopyalamak yaygın bir kolaylık, ama ilk gün şart değil.

## 5. Sorulmadan bulunan durumlar

| # | Durum ve örnek | Bugün | Öneri | Ne zaman |
|---|---|---|---|---|
| 1 | Hafta ortasında gönderme: Ayşe çarşamba gönderdi | Hafta kilitlenir, uyarı yok (B3) | "Perşembe ve cuma boş, yine de gönderilsin mi?" | 10 Ocak |
| 2 | Biten görev: salı kapattı, cuma saat yazacak | Listede yok (B4) | Son 4 haftada bitenler de listelensin | 10 Ocak |
| 3 | Yönetici telefondan onaylıyor | Not görünmez (B2) | Not hücrenin altında yazsın | 10 Ocak |
| 4 | Çalışan telefondan not yazacak | Düğme yok | Gün görünümüne not ve tatil adı | 10 Ocak |
| 5 | Yöneticisi olmayan: genel müdür haftasını gönderiyor | Yedek pozisyon boşsa gönderemez (`SubmitTimesheetWeekHandler.cs:135-139`) | Kurulumda yedek pozisyon seçilsin | 10 Ocak, kurulum |
| 6 | Kategori kurulmadan "Katıldım" | Yanlış neden yazar (B9) | Kurulum + doğru mesaj | 10 Ocak |
| 7 | İzinli gün: 11–15 Ocak izinli | Beş gün eksik görünür | Haftalık hatırlatma kapalı kalsın; sonra §3.1 | Şimdi ayar, etiket hemen sonra |
| 8 | Geç ret: 4 haftadan eski hafta reddedildi | Kilitli kalır (B7) | Reddedilen hafta düzeltmeye açık olsun | Hemen sonra; 11–17 Ocak haftası 15 Şubat'ta kapanır |
| 9 | Geçmiş hafta: 8 Şubat'ta 4–10 Ocak haftasını girmek | Reddedilir, açacak ekran yok (B6) | Onaylar sayfasına "Haftayı aç" | Hemen sonra, 8 Şubat'tan önce |
| 10 | Yanlış "Katıldım": toplantıya girmemişti | Satır silinmez, en az 15 dk kalır | İz bırakarak 0'a indirme (karar 3) | Hemen sonra; 10 Ocak'ta yardımda yazsın |
| 11 | Toplantının iki kez sayılması: göreve 10–12 yazdı, 11–12 toplantısını kabul etti | 3 saat sayılır; yalnız 16 saat sınırı var (`AcceptTimeSuggestionHandler.cs:127-133`) | Aynı günde toplantı varsa hatırlatma; engel yok | Hemen sonra |
| 12 | Unutulan sayaç: 17:00'de çıktı, durdurmadı | 24:00'te kapanır, 7 saat taslak olur, işaret çıkar | Sayaç kapalı başlasın; açılınca e-posta işi de açılsın | Sayaç açılmadan önce |
| 13 | Gece yarısını geçen iş: 22:00–02:00 sayaç | İlk 2 saat yazılır, kalan 2 saat yazılmaz (`TimerRules.cs:89-95`) | Kişiye "devamını elle gir" uyarısı | Sayaç açılmadan önce |
| 14 | Gece yarısını geçen toplantı: 23:00–01:00 | 2 saatin hepsi ilk güne yazılır (`TimeSuggestionReader.cs:81`) | Nadir; bırak | Gerek yok |
| 15 | İki yerde sayaç: telefon ve bilgisayar | İkincisi birinciyi durdurur; geri alınabilir | Doğru | Gerek yok |
| 16 | İki sekmede giriş | Sonra kaydeden, yazdıklarını kaybeder (B10) | Yenilemeden önce yazılanları koru | Hemen sonra; sayaç açılacaksa önce |
| 17 | 24 saatten fazla giriş | 16 saat üstü reddedilir | Yeterli | Gerek yok |
| 18 | Hafta ortasında işe başlayan: 13 Ocak çarşamba | Pazartesi ve salı eksik görünür; işe giriş tarihi okunmuyor | Çalışan kaydındaki tarih kullanılsın; o zamana dek göndermeyi engellemeyen uyarı yeter | Çalışan modülü bağlanınca |
| 19 | Ayrılan çalışan: son haftası taslak kaldı | Kimse onun adına gönderemez; pozisyonu yoksa hafta açılamaz (`ReopenTimesheetWeekHandler.cs:66-69`) | Ayrılmadan önce gönderme, çıkış kontrol listesine yazılsın | Şimdi süreç; ekran sonra |
| 20 | Yönetici izinde: bekleyen haftalar | Onay motorunda vekâlet varsa o yürür; e-posta eski kişiye gidebilir (`TimeEntryNotifier.cs:107,121`) | Alıcıyı güncel onaylayandan oku | Hemen sonra |
| 21 | Başka ülkedeki şirket: Dubai çalışanı | Bütün gruba tek saat dilimi (`WH:67`) | Şirket başına saat dilimi | Yurt dışı şirket kullanacaksa önce |
| 22 | Tatilde çalışan: 1 Ocak'ta 3 saat | Yazılabilir, hedef 0 | Doğru; fazla mesai hesabı değildir, yardımda yazsın | Gerek yok |
| 23 | Onaydan sonra düzeltme | Neden yazar, yeni sürüm açılır; eski onay sürer | Doğru; yardıma eklensin | 10 Ocak (yardım) |
| 24 | Bitmeden onay: yönetici haftayı çarşamba onayladı | Kalan günler için düzeltme gerekir | 1. satırdaki uyarı azaltır | 10 Ocak |

## 6. Eksik listesi ve 10 Ocak kapsamı

### 6.1 10 Ocak'a: kod

| No | İş | Önem | Saat |
|---|---|---|---|
| K1 | Onaylayana kategori adı, görünür not ve günlük hedef | Yüksek | 4 |
| K2 | Göndermeden önce boş iş günü ve bitmemiş hafta uyarısı (engellemez) | Yüksek | 3 |
| K3 | Son 4 haftada biten görevler seçicide | Yüksek | 3 |
| K4 | Telefonda not ve tatil adı | Orta | 3 |
| K5 | Dört sayfaya kısa yazılı yardım, 7 dil | Orta | 4 |
| K6 | Plan satırı ile elle satırın çakışması (B5) | Orta | 1 |
| K7 | Kategori yoksa doğru mesaj (B9) | Orta | 1 |
| K8 | Kaydet düğmesinin ilk tıklaması: tarayıcıda dene, hata çıkarsa düzelt | Orta | 2 |
| | **Kod toplamı** | | **21** |

Süre yetmezse K1, K2 ve K3 yeter: **10 saat**. K1–K8 için pakete ek ve sahibin «onayla» sözü gerekir.

### 6.2 10 Ocak'a: kurulum ve deneme (6 saat, kod yok)

1. "Önerilen kategorileri kur" düğmesine basılır.
2. Yedek onaylayan pozisyonu seçilir; boş pozisyon olmamalı.
3. `time-entry.*` yetkileri rollere elle verilir; hazır rol şablonunda bulunmadı (`DefaultRolePermissionTemplate.cs`).
4. Canlıda onay sonucunu işleyen arka plan işi açılır. Temel ayarda kapalıdır; o zaman onay ancak biri sayfayı açınca işlenir
   (`docs/guides/operations/dev-environment.md`, iş tablosu).
5. Haftalık hatırlatma ve sayaç kapalı bırakılır.
6. Bir çalışan ve bir yöneticiyle uçtan uca deneme: giriş, telefon, gönderme, ret, düzeltme, onay.

### 6.3 Hemen sonra

| İş | Önem | Saat | Not |
|---|---|---|---|
| İzin gününün gösterilmesi (§3.1) | Yüksek | 10 | İzin canlı olmalı; iki pakete ek ister |
| Reddedilen eski haftanın açık kalması ve "Haftayı aç" ekranı (B6, B7) | Yüksek | 5 | 8 Şubat'tan önce |
| Yanlış toplantı / sayaç satırını 0'a indirme | Orta | 4 | Karar 3 |
| Yazılanları çakışmada koruma (B10) | Orta | 4 | Sayaç açılacaksa önce |
| Toplantı kabulünü tek işlem yapma (B8) | Orta | 3 | |
| Geri çekme boşluğu (B11) | Orta | 4 | |
| Süreyle birlikte kopyalama, satır kaldırma | Orta | 4 | |
| Aynı gün toplantı + elle giriş hatırlatması | Düşük | 3 | |
| Gece yarısı uyarısı, bildirim alıcısı | Düşük | 4 | |
| **Ara toplam** | | **41** | |
| DL-6 ekip toplamları | Orta | 24–32 | Paketteki gizlilik kuralı ve testler büyük; saat zayıf tahmin |
| İşe giriş / çıkış tarihi, şirket başına saat dilimi | Orta | tahmin edilmedi | Başka modüllere bağlı |

### 6.4 Gerek yok

Boşta kalma algılama, saat basma cihazı, bordro, fazla mesai hesabı, müşteriye fatura, saatlik maliyet, telefon uygulaması, gece yarısını geçen
toplantıyı bölme. Kişi bazında rapor hukuk cevabına kadar yazılmaz. Gerekçe: ilk kullanım için gerekmiyor; bir kısmı başka modülün işi.

## 7. Sahibin vermesi gereken kararlar

1. **İzin günü çizelgede ne zaman görünsün?** Öneri: İzin canlıya çıkınca hemen sonra. O zamana kadar hatırlatma kapalı.
2. **İzinli güne saat girilirse?** Öneri: izin ver, uyar, yöneticiye işaretle. Engelleme.
3. **Yanlış "Katıldım" ya da yanlış sayaç satırı sıfırlanabilsin mi?** Öneri: evet; eski değer iz olarak kalsın. 10 Ocak'tan hemen sonra.
4. **Reddedilen eski hafta kendiliğinden düzeltmeye açık kalsın mı, diğer eski haftayı kim açsın?** Öneri: reddedilen açık kalsın; diğerini yetkili kişi
   nedenini yazarak açsın.
5. **Eksik hafta gönderilebilsin mi?** Öneri: evet, ama boş günleri gösteren uyarıyla.
6. **Sayaç 10 Ocak'ta kapalı mı kalsın?** Öneri: evet. Hukuk cevabı, gece yarısı ve çakışma işleri bitince şirket şirket açılsın.
7. **10 Ocak kapsamı 27 saat (21 kod + 6 kurulum ve deneme) olsun mu; ekip toplamları sonraya kalsın mı?** Öneri: ikisine de evet.

## 8. Doğrulanamayanlar

- Hiçbir ekran çalıştırılmadı; telefon görünümü ve Kaydet tıklaması tarayıcıda denenmeli.
- Canlı ortamın rolleri, arka plan işleri ve ayarları bilinmiyor. Yöneticiye onay yetkisi kodda düzelmiş görünüyor
  (`SeedOwnedTenantScopeKeys.cs:64`), gerçek rollerde bakılmadı.
- Hafta sonuna gelen yarım tatilde takvimin gerçek cevabı ölçülmedi.
- Çevirilerin doğruluğu okunmadı.
- SAP SuccessFactors yardım sayfaları boş geldi, Oracle'ın ana belgesi PDF olduğundan okunamadı, Harvest sayfaları 403 verdi. Bu hücreler arama özetine dayanır.
- Microsoft Project'in (Project Online) kendi zaman çizelgesi ayrıca incelenmedi; Dynamics ve Business Central sayfaları okundu.
- Odoo'da onay ve hatırlatma ayrıntısı okunan sayfalarda yoktu.

## 9. Kaynaklar (erişim: 2026-12-25)

**Açılıp okunan**

| Kod | Sayfa | Sayfanın kendi tarihi |
|---|---|---|
| A1 | https://docs.frappe.io/erpnext/timesheets.md | görülmedi |
| A1b | https://docs.frappe.io/erpnext/timer-in-timesheets.md | görülmedi |
| A2 | https://www.odoo.com/documentation/20.0/applications/services/timesheets.html (19.0 sürümü de okundu) | sürüm 20.0 |
| A3 | https://www.odoo.com/documentation/19.0/applications/services/timesheets/time_off.html | sürüm 19.0 |
| A4 | https://learn.microsoft.com/en-us/dynamics365/project-operations/time/ui-behavior-time | 2026-11-02 |
| A5 | https://learn.microsoft.com/en-us/dynamics365/project-operations/psa/recall-approved (eski ürün, sürüm 3.x) | 2026-07-14 |
| A6 | https://learn.microsoft.com/en-us/dynamics365/project-operations/psa/schedule-time-off (eski ürün, sürüm 1.x–2.x) | 2026-07-14 |
| A7 | https://learn.microsoft.com/en-us/dynamics365/project-operations/prod-pma/project-timesheet (uygulamanın desteği 2025 sonunda bitti) | 2026-07-14 |
| A7b | https://learn.microsoft.com/en-us/dynamics365/project-operations/prod-pma/mobile-timesheets | 2026-07-14 |
| A8 | https://learn.microsoft.com/en-us/dynamics365/business-central/projects-how-use-time-sheets | 2025-11-10 |
| A9 | https://docs.oracle.com/en/cloud/saas/human-resources/fautl/options-for-line-managers-to-manage-time.html | görülmedi |
| A10 | https://clockify.me/help/track-time-and-expenses/submit-time-expenses-for-approval | görülmedi |
| A11 | https://userapps.support.sap.com/sap/support/knowledge/en/3492095 (herkese açık önizleme) | görülmedi |
| A12 | https://clockify.me/help/track-time-and-expenses/timesheet-view | görülmedi |
| A13 | https://clockify.me/help/administration/targets-reminders | görülmedi |
| A14 | https://docs.frappe.io/hr/leave-application | görülmedi |
| A15 | https://docs.oracle.com/en/cloud/saas/human-resources/fautl/what-happens-if-time-is-reported-beyond-a-termination-date.html | görülmedi |

SAP CATS onay sayfası da açıldı; toplu onayı anlatıyor, izin ve hedef saatten söz etmiyor:
https://help.sap.com/doc/3394c1536ca9b54ce10000000a174cb4/3.6/en-US/7ddad7537c98424de10000000a174cb4.html

**Yalnız arama özeti görülen [Ö]**

- SAP: https://help.sap.com/docs/successfactors-employee-central/implementing-time-management-in-sap-successfactors/employee-time-sheet ·
  https://help.sap.com/docs/successfactors-employee-central/using-time-management-in-sap-successfactors/amending-time-sheets-for-employees ·
  https://userapps.support.sap.com/sap/support/knowledge/en/3362466 · CATS iş listesi: tek bir sayfaya bağlanamadı
- Oracle: https://docs.oracle.com/en/cloud/saas/human-resources/24d/fautl/using-time-and-labor.pdf
- Harvest: https://support.getharvest.com/hc/en-us/articles/47201092522509-Stopping-a-stuck-or-runaway-timer
