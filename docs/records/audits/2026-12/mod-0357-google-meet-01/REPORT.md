# MOD-0357 Toplantılar: Google Meet bağlantısı nasıl üretilir (01)

Tarih: 2026-12-25 · Ölçülen sürüm: `3d74e24fa` (dal `chore/ct/mg-ct-02`)
Alt ajan araştırmasıdır. Öneridir; sahip kararı, paket onayı ya da kod izni değildir.

## 1. Sonuç

**Öneri: 10 Ocak'ta A yolu.** Toplantıya ayrı bir "Çevrimiçi bağlantı" alanı, yanına "Google Meet'i aç" düğmesi konur. Düzenleyen Meet'te bağlantıyı oluşturur, kopyalar, yapıştırır. Davette ve ayrıntı sayfasında tıklanır.

- **Neden A:** Dış hesap, anahtar ve yönetici izni istemez. Google, Teams ve Zoom bağlantısıyla aynı biçimde çalışır; kurumun hangisini kullandığını bilmeden yapılabilen tek yoldur.
- **A'nın eksiği:** Bağlantıyı sistem üretmez, kişi üretir. "Bağlantı oluşturma olsun" isteğini yarım karşılar.
- **Sonraki adım:** Kurum Google Workspace kullanıyorsa B yolu, ama ortak bir hesap adına değil **düzenleyen adına** üretim. Microsoft 365 kullanıyorsa aynı tasarımın Teams karşılığı.
- **C önerilmiyor:** Her kullanıcı hesabını bağlar, her kişi için ayrı anahtar saklanır, bağ koptukça destek gerekir.
- **B 10 Ocak'a yetişmez.** Kod 24–36 saat (tahmin), ayrıca kurum yöneticisinin işlemi ve paket onayı gerekir.

**Sahibe tek soru:** *Şirket e-postası ve takvimi Google Workspace'te mi, Microsoft 365'te mi?* A yolu bu yanıtı beklemez; sonraki adım bekler.

## 2. Nasıl ölçüldü, sınırı ne

- **Yalnız okuma yapıldı.** Servis, test ve depo betiği çalıştırılmadı. Hiçbir hesaba girilmedi, hiçbir API çağrılmadı. "Bugün şöyle davranır" cümleleri koddan çıkarımdır.
- Web sayfaları özetleyen bir araçla okundu. **[O]** = sayfa açıldı. **[A]** = yalnız arama özeti görüldü; daha zayıf kanıttır.
- **(çıkarım)** = belgede açık yazmıyor, benim yorumum.
- Saatler kaba **tahmindir**: kod, test ve 7 dil dahil; sahibin ve yöneticinin bekleme süresi hariç.

## 3. Bugün depoda ne var

Kısaltmalar: `App` = `services/Diten.Platform/src/Diten.Platform.Application` · `Inf` = `services/Diten.Platform/src/Diten.Platform.Infrastructure` · `Web` = `frontend/Diten.Web` · `Paket` = `execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md`

| Konu | Bugün | Kanıt |
|---|---|---|
| Bağlantı alanı | Ayrı alan yok. "Yer" serbest metin; oda ya da bağlantı yazılıyor, biçim denetimi yok | `services/Diten.Platform/src/Diten.Platform.Domain/Entities/Meetings/Meeting.cs:26-27`; ipucu metni `Web/Resources/Views/Meetings/MeetingsIndex.tr.resx:32` |
| Uzunluk sınırı | Yalnız ekranda 500 karakter; sunucuda "Yer" için sınır yok | `Web/Views/Meetings/_Form.cshtml:60`; `App/Features/Meetings/MeetingModels.cs:131-139`; `App/Features/Meetings/Validators/MeetingValidators.cs:12-33` |
| Ayrıntı sayfası | "Yer" düz yazı; bağlantı tıklanmaz | `Web/wwwroot/assets/js/Meetings/form.js:230` |
| Davet postası | "Yer" metin olarak gider. Postadaki `MeetingUrl` görüşme bağlantısı **değil**, bizim toplantı sayfamızdır | `Inf/Services/MeetingInviteMailer.cs:300-309`, `:297-298` |
| Takvim dosyası (`.ics`) | `LOCATION` var. `DESCRIPTION` ve `URL` satırı yok | `App/Features/Meetings/Services/MeetingIcsBuilder.cs:52-80` |
| Aynı toplantının güncellenmesi | Kimlik sabit (`{toplantı}@diten`), sıra numarası artar; takvimde ikinci kayıt oluşmaz | `MeetingIcsBuilder.cs:62-63` |
| Değişiklik postası | Yalnız başlangıç, bitiş ya da "Yer" değişince gider. Yeni alan buraya **eklenmezse bağlantı değişikliği kimseye bildirilmez** | `App/Features/Meetings/Handlers/CommandHandlers/MeetingCommandHandlers.cs:259-261`, `:276-279` |
| Posta hatası | Toplantı önce kaydedilir; posta hatası kaydı geri almaz | `MeetingCommandHandlers.cs:196-200`; `MeetingInviteMailer.cs:198-203` |
| Şablon güncellemesi | Koddaki yeni metin, dokunulmamış varsayılan şablonlara taşınır. Yöneticinin değiştirdiği şablon olduğu gibi kalır | `Inf/Persistence/Configurations/NotificationTemplateSeed.cs:13-58`, `:205` |
| Seri ve devam toplantısı | "Yer" seriden her toplantıya kopyalanır | `App/Features/Meetings/Handlers/CommandHandlers/GenerateDueMeetingSeriesHandler.cs:154`, `:171` |
| Dış katılımcı | Yok. Katılımcı sistem kullanıcısıdır | `Paket:796`, `Paket:1345` |
| Google / Microsoft bağlantısı | Yok. Platform kodunda Google kitaplığı ya da kullanıcı hesabı bağlama akışı bulamadım | `Paket:391`; `MeetingInviteMailer.cs:34` |
| Dış servis örneği | Resmî tatil sağlayıcısı: seçilebilir sağlayıcı, izinli sunucu listesi, zaman aşımı, yönlendirme kapalı. Meet için iyi bir kalıp | `Inf/DependencyInjection.cs:238-250`; `Inf/Settings/WorkingCalendarImportOptionsValidator.cs:10-13` |
| Sır saklama | Koda ya da loga sır yazılmaz; kayıtta yalnız sırrın **adı** durur, değer ortamdan okunur | `.antigravity/rules/security-jwt.md:14`, `:33-34`; `Inf/Services/Notifications/SecretReferenceResolver.cs:22-34`; `App/Features/Notifications/Validators/TenantMessagingSettingsUpsertValidator.cs:57-60` |
| Kiracı sır kasası | MOD-0012-FU01 bunun için tanımlı. Bu dalda ve `origin/main`'de kodunu bulamadım; başka dallara bakmadım | `execution/registries/module-id-registry.md:70` |

**Kimlik ve sahip.** Toplantılar = MOD-0357, alan `management-governance`, sahip `ali.tufanoglu`, kod `Diten.Platform`'da durur (`Paket:1-15`; `execution/domains/management-governance/domain-config.md:13`; ADR-003). Google Meet pakette "Aşama 2"ye bırakılmış (`Paket:106`, `:391`, `:773`; ADR-003 `:45`). İş listesinde satırı var: 10.1 (`docs/roadmap/plans/meetings-mod0357-work-list-2026-10-27.md:299`). Yeni modül kimliği gerekmez; pakete dilim eklemek ve onay gerekir.

## 4. Dış kanıt

### 4.1 Google Meet API (`spaces.create`)

| Soru | Bulgu |
|---|---|
| Kim çağırabilir | Yalnız bir **kullanıcı adına**. Uygulama tek başına çağıramaz. Servis hesabı ancak "alan genelinde yetki devri" ile, yani bir kullanıcının yerine geçerek kullanılır [G1] |
| İzin kapsamı | `meetings.space.created`; sınıfı **hassas**, kısıtlı değil [G1, G2] |
| Doğrulama | Dışa açık uygulamada Google incelemesi: gizlilik sayfası, alan adı kanıtı, tanıtım videosu; "10 güne kadar" yazıyor [G8]. Uygulama yalnız kendi Workspace kurumunun içindeyse gerekmez; doğrulanmamış uygulamada sınır 100 kullanıcı [G8, G9] |
| Hesap türü | Meet API sayfalarında Workspace sürümü şartı **görmedim**. Yetki devri ise Workspace yöneticisi ister. Kişisel hesapla API denenmeli |
| Erişim türü | Herkese açık (OPEN), kurum + davetliler (TRUSTED), yalnız davetliler (RESTRICTED). Seçilmezse kişinin varsayılanı geçerli; kurumda bunu yönetici belirler [G3, G4] |
| Kota ve ücret | Oda açma: proje başına dakikada 100, kişi başına 10. Ek ücret yok [G5] |
| Bağlantının ömrü | Son kullanımdan sonra genellikle 365 gün; kod sonradan başka oda için kullanılabilir, uzun süre saklanmaması öneriliyor [G6] |
| Silme | Odayı silme yöntemi yok. Süren görüşme bitirilebilir, ayar değiştirilebilir [G3] |
| Toplantı sahibi | Belgede açık cümle bulamadım. Oda, yerine geçilen kullanıcı adına açıldığı için sahibi odur (çıkarım). Ortak ev sahibi (COHOST) eklenebiliyor [G7]; sürüm ve abonelik şartını doğrulamadım |

### 4.2 Google Takvim API (`conferenceData.createRequest`)

| Soru | Bulgu |
|---|---|
| Nasıl | Takvim olayı açılırken `conferenceDataVersion=1` ve her istekte yeni bir `requestId` verilir. Bağlantı **hemen gelmeyebilir** (`pending`), sonra okunur [C1] |
| İzin kapsamı | En az biri: `calendar.events`, `calendar.events.owned`, `calendar.app.created`, `calendar` [C2]. Takvim olayı okumak hassas kapsam örneği sayılıyor [G8]; yazma kapsamlarının sınıfını tek tek doğrulamadım |
| Servis hesabı | Katılımcı eklemek için yetki devri şart [C2] |
| Kota ve ücret | Dakikada proje 10.000, kişi 600. Standart katman ücretsiz; büyük katmanda 1 Nisan 2027'den sonra günlük 1 milyon istek üstü ücretli [C3] |
| Bağlantının ömrü | 60 gün kullanılmaz **ve** ileri tarihli olaya bağlı değilse biter [G10] |
| Sahibi | Olayın açıldığı takvimin kişisi (çıkarım) |
| **Çifte davet** | Olaya katılımcı eklenirse Google da davet gönderebilir; varsayılan, Google Takvim kullanmayanlara posta atar [C2]. Biz de gönderdiğimiz için kişi iki davet alır (çıkarım) |
| **Çifte takvim kaydı** | Google olayının kimliği bizim `.ics` kimliğimizden farklı olur; düzenleyenin takviminde iki kayıt görünür (çıkarım) |

**Sonuç:** Yalnız bağlantı isteniyorsa Meet API daha temizdir; takvime dokunmaz. Takvim API'si ancak iki yönlü takvim eşitlemesiyle birlikte düşünülmeli.

### 4.3 Kodsuz yol

- Meet ana sayfasında "Yeni toplantı → İleri bir tarih için toplantı oluştur" bağlantıyı verir ve kişiyi görüşmeye sokmaz [G11]. Bizim için doğru yol budur.
- `meet.new` görüşmeyi **hemen başlatır**. Güncel resmî belge bulamadım; bilgi 2020 tarihli basın kaynağından [A, D1]. Bu yüzden düğme `https://meet.google.com/` adresini açmalı.
- **Kişisel sabit oda:** Google'da Zoom'daki gibi bir kişisel oda belgesi görmedim. Aynı bağlantı tekrar kullanılabilir; her kullanım 365 gün ekler. Workspace'teki "takma ad" odasının kodu herkes çıkınca hemen biter [G10]. Sabit bağlantının riski: önceki toplantının katılımcısı sonrakine girebilir. Her toplantıya yeni bağlantı önerilir.
- **Ücretsiz hesap sınırı:** 3 ve daha çok kişide 60 dakika, 100 kişi [G12].
- **Hesapsız katılan:** Ürün sayfasına göre ücretsiz sürümde Google hesabıyla girer ya da düzenleyen onaylar; Workspace'te hesabı olmayan da davet edilebilir [A, G13]. Kapıda bekleyeni toplantı sahibi içeri alır [G14].

### 4.4 Teams ve Zoom

| | Microsoft Teams (Graph `onlineMeetings`) | Zoom |
|---|---|---|
| Kim adına | Kullanıcının kendisi ya da yöneticinin izin verdiği uygulama, bir kullanıcı adına [M1] | Bir Zoom kullanıcısı adına [Z1] |
| İzin | Kullanıcıyla `OnlineMeetings.ReadWrite`; uygulamayla `OnlineMeetings.ReadWrite.All` **ve** yöneticinin erişim ilkesi [M1, M2] | `meeting:write:meeting` ya da yönetici türü [Z1] |
| Kişisel hesap | Desteklenmiyor [M1] | Ücretsiz hesap var; sınır günde 100 açma/değiştirme, ücretlide 300 [Z2] |
| Takvim | Takvim olayı **oluşturmaz** [M1]. Takvimli yol ayrı: olayda `isOnlineMeeting` [A, M3] | Doğrulanmadı |

**Ortak nokta.** Üçünde de bir kişi adına istek gider, katılma adresi ve dış kimlik döner. Tasarım bunun üstüne kurulur:
- Kayıtta: `Bağlantı`, `Sağlayıcı` (elle / Meet / Teams / Zoom), ileride `Dış kimlik` ve `Üretim durumu`.
- Tek arayüz: "bağlantı üret", "bağlantıyı kapat". Elle yapıştırma da bir sağlayıcıdır.
- Davet, takvim dosyası ve ekran sağlayıcıyı bilmez; yalnız adresi gösterir.

### 4.5 Başka ürünler

| Ürün | Nasıl |
|---|---|
| Odoo 18 | Adresi yapıştırırsınız ya da kendi görüntülü görüşmesinin bağlantısını üretirsiniz. Randevuda Google Meet seçeneği var [E1]. Odoo 20'de Google eşitlemesi kişi bazında; davet postasını Google gönderiyor [E2] |
| Frappe / ERPNext | Google Takvim bağlantısıyla, isteğe bağlı Meet bağlantısı. Kurum bir kez uygulama tanımlar, **her kullanıcı ayrıca izin verir** [E3] |
| Google Takvim | Olaya elle ya da ayarla otomatik Meet eklenir [E4] |
| Outlook | Ayarla her toplantıya çevrimiçi bağlantı eklenir; sağlayıcı seçilir [A, E5] |

Odoo'nun "yapıştır ya da üret" düzeni bizim A → B yolumuzun aynısıdır.

## 5. Karşılaştırma

B satırında iki biçim ayrılmalı. **B1:** hep aynı ortak hesap adına. **B2:** servis hesabı, düzenleyenin adına.

| | A. Elle yapıştır + "Meet'i aç" | B. Kurumun tek servis hesabı | C. Herkes kendi hesabını bağlar |
|---|---|---|---|
| Kullanıcı ne görür | Düğmeye basar, Meet'te oluşturur, kopyalar, yapıştırır | "Bağlantı üret" kutusu; adres kendiliğinden gelir | Önce "Google hesabımı bağla", sonra B gibi |
| Sahibin yapacağı | Hiçbir şey | §6'daki tek seferlik kurulum | Uygulama tanımı + izin ekranı; sonra her kullanıcı izin verir |
| Workspace şart mı | Hayır | Evet (yetki devri için) | Belgede şart görmedim; kurum dışı hesapta 100 kişi sınırı ya da Google incelemesi |
| Güvenlik | En düşük risk; anahtar yok. Risk: sahte adres (§7) | Tek anahtar çok güçlü: izin verilen kapsamda **tüm kullanıcılar** adına işlem yapar [G15]. Kapsam yalnız `meetings.space.created` olmalı | Kişi başına yenileme anahtarı saklanır; sır kasası gerekir |
| Kişisel veri | Google'a bizden veri gitmez | Meet API: düzenleyenin e-postası. Başlık ve katılımcı gönderilmez | Aynı + kişinin Google izni |
| Toplantı sahibi | Bağlantıyı açan kişi | B1: ortak hesap; dışarıdan geleni içeri alacak sahip görüşmede olmayabilir. B2: düzenleyen | Düzenleyen |
| Saat değişince | Bağlantı aynı kalır | Aynı kalır | Aynı kalır |
| İptal olunca | Bizde gizlenir; Google'da açık kalabilir | Aynı. Oda silinemez, erişim daraltılabilir | Aynı |
| Düzenleyen değişince | Bağlantı çalışır, sahibi eski kişidir; yeni bağlantı önerilir | B2'de yeni bağlantı üretilir | Aynı; yeni kişi bağlı değilse elle |
| Dışarıdan katılan | Bağlantı elle iletilir (dış katılımcı kaydı yok); kapıda onay gerekebilir | Aynı; B1'de sorun büyür | A ile aynı |
| Bağlantı üretilemezse | Alan boş kalabilir; toplantı kaydedilir | **Toplantı yine kaydedilir.** Uyarı + "Yeniden dene" + elle yapıştırma | Aynı; ayrıca "hesabını yeniden bağla" |
| Bağın kopması | Yok | Anahtar ya da yetki kaldırılırsa herkes için durur | İzin geri alınırsa ya da 6 ay kullanılmazsa; dışa açık uygulama "test" durumundaysa 7 günde [G16] |
| İş büyüklüğü (tahmin) | 8–12 saat | 24–36 saat | 40–60 saat + sır kasası |
| 10 Ocak | **Evet**, onay hızlı gelirse | Hayır | Hayır |

Önceki karşılaştırma raporu A için 3–5 saat demişti. Benim sayım daha yüksek; posta şablonları, takvim dosyası, seri/devam ve adres denetimi dahil. Aynı rapor elle yapıştırmayı Ocak, otomatik üretimi sonrası için önermişti (`docs/records/audits/2026-12/mod-0357-benchmark-01/REPORT.md:71`, `:230`); bu araştırma o yönü doğruluyor.

## 6. Sahibin Google panelinde yapacağı (yalnız B için, şimdi değil)

Kurumun **süper yöneticisi** yapar [G15]. Anahtar sohbete ya da depoya yazılmaz.

1. Google Cloud'da kurumun adına bir proje açar.
2. Projede Google Meet API'yi etkinleştirir.
3. Bir servis hesabı oluşturur; anahtarını yalnız sunucu yöneticisine verir.
4. Google Yönetici panelinde Güvenlik → Erişim ve veri denetimi → API denetimleri → Alan genelinde yetki devri sayfasını açar.
5. Servis hesabının numarasını ve yalnız `meetings.space.created` kapsamını ekler, onaylar.
6. Etki için 24 saate kadar bekler.
7. Meet'in kullanıcılar için açık olduğunu denetler.

Microsoft 365'te karşılığı: uygulama kaydı, `OnlineMeetings.ReadWrite.All` onayı ve PowerShell ile erişim ilkesi; etkisi 30 dakikayı bulabilir [M2].

## 7. 10 Ocak için en küçük güvenli adım (A)

**Kapsam:** ayrı alan, "Google Meet'i aç" düğmesi, "Katıl" düğmesi, davet ve takvim dosyasında bağlantı.
**Kapsam dışı:** Google'a istek atmak, hesap bağlamak, dış katılımcı, takvim eşitleme.

**İzinli adres listesi gerekir mi? Evet.** Kullanıcının yazdığı adres, kurum adına giden postada tıklanır olacak. Bu, sahte adres için uygun bir yoldur. Posta motorundaki kodlama kuralı da aynı kaygıyla yazılmış (`App/Features/Notifications/Services/EmailTemplateRenderer.cs:29-34`). Listede olmayan adres "Yer" alanına düz metin yazılabilir; böylece kimse tıkanmaz.
Başlangıç listesi: `meet.google.com`, `teams.microsoft.com`, `teams.live.com`, `zoom.us` ve alt alanları. Teams'in güncel adresleri kodlamadan önce doğrulanmalı.

### Kabul maddeleri

1. **Alan:** "Çevrimiçi bağlantı" isteğe bağlıdır; "Yer"den ayrıdır. İkisi birlikte doldurulabilir. Boşken toplantı kaydedilir.
2. **Adres denetimi sunucuda da yapılır:** yalnız `https`; kullanıcı adı/parola ya da özel port içeren adres reddedilir; sunucu adı listeyle tam ya da gerçek alt alan olarak eşleşir (`zoom.us.ornek.com` reddedilir); en çok 2048 karakter.
3. **Yanlış Meet adresi:** `meet.new`, `meet.google.com/new` ve yalnız ana sayfa reddedilir; Meet adresinde toplantı kodu aranır. Yoksa her davetli ayrı görüşme açabilir.
4. **Hata** anlaşılır bir cümleyle ve sabit neden koduyla döner; formdaki öteki bilgiler silinmez.
5. **"Google Meet'i aç"** yeni sekmede `https://meet.google.com/` açar; altında tek cümle yardım vardır. Form kapanmaz.
6. **Ayrıntı:** "Katıl" düğmesi yeni sekmede açılır (`noopener noreferrer`); yanında sunucu adı görünür. Adres HTML olarak basılmaz.
7. **İptal ve tamamlanmış toplantıda** "Katıl" yoktur. İptal postasında bağlantı yoktur.
8. **Davet ve değişiklik postası:** bağlantı 7 dilde tıklanır; düzenleyene giden iki şablon da dahil. Bağlantı boşsa satır hiç görünmez. Şablon motoru koşul bilmediği için bunun yolu kodlamadan önce seçilir.
9. **Takvim dosyası:** bağlantı `DESCRIPTION` içinde; "Yer" boşsa `LOCATION`'da da yazar. Toplantının kimliği değişmez.
10. **Yalnız bağlantı değişirse** değişiklik postası gider ve takvim kaydı güncellenir, ikinci kayıt oluşmaz.
11. **Seri ve devam:** bağlantı kendiliğinden kopyalanmaz. Seride sabit bağlantı ayrı karardır; ilk adımda seri "Yer"i kullanmaya devam eder.
12. **Eski kayıtlar:** "Yer"deki bağlantılar taşınmaz ve bozulmaz.
13. **7 dil** (en, tr, fr, es, zh, ar, ru): etiket, düğme, yardım, hata ve posta metinleri. Arapçada adres soldan sağa görünür.
14. **Yetki ve kiracı:** yeni izin anahtarı yok; toplantıyı göremeyen bağlantıyı da göremez, başka kiracı 404 alır. Bağlantı loga yazılmaz.
15. **Canlı deneme:** iki kişiyle davet, bağlantı değişikliği ve iptal; Gmail ile Outlook'ta bakılır.

### Başlamadan önce

- MOD-0357 paketine dilim, bağımsız inceleme ve sahip onayı gerekir.
- **Denetim kaydı kuralı:** Paketin taslak R1 kuralına göre yazdığı veri değişen komut, denetim kaydı yoluna geçer (`Paket:1372`, `:4778-4779`). Kural bu dilime uygulanırsa toplantı açma ve değiştirme komutlarını etkiler. 8–12 saate bu dahil değildir; S25 ile birleştirmek ya da +4–8 saat ayırmak gerekir (tahmin).
- Sahibin ilk sırası S28 yazma güvenliğidir; bu iş onun arkasına girer.
- Canlıda değiştirilmiş posta şablonu varsa bağlantı orada görünmez; elle eklenir.

## 8. Sonraki adım (Ocak sonrası): düzenleyen adına üretim

Başlama şartı: sahibin yanıtı, kurum yöneticisinin kurulumu, paket onayı. Birden çok kiracı kendi hesabını kullanacaksa MOD-0012-FU01 sır kasası da şarttır. Tek kurumda anahtar sunucu ortamında, kayıtta yalnız adıyla durabilir.

1. "Bağlantı üret" yalnız kurulum tamamsa görünür; elle yapıştırma hep kalır.
2. Bağlantı **düzenleyenin** adına üretilir. Düzenleyenin e-postası kurumun Google hesabı değilse elle yapıştırma önerilir.
3. Google yanıt vermezse toplantı kaydedilir, davet gider, ekranda uyarı ve "Yeniden dene" çıkar. Bağlantı sonradan gelirse değişiklik postası gider.
4. Aynı toplantı için iki kez basmak ikinci oda açmaz.
5. Yalnız Meet API kullanılır; Google Takvim'de olay açılmaz, ikinci davet gitmez.
6. Google'a başlık, gündem ve katılımcı gönderilmez.
7. Yalnız `meetings.space.created` kapsamı istenir. Anahtar loga, yanıta ve veritabanına düşmez.
8. İptalde adres bizde gizlenir. Google'daki odanın silinemediği kullanıcı yardımında yazar.
9. Her üretim denetim kaydına yazılır: kim, hangi toplantı, sonuç.
10. Dış çağrıda sabit sunucu, kısa zaman aşımı, kapalı yönlendirme (tatil sağlayıcısı kalıbı).
11. Teams ikinci sağlayıcı olarak eklenince davet ve ekran kodu değişmez.

## 9. Kesin olmayanlar

- Kurumun Google mı Microsoft mu kullandığı.
- Meet API'nin kişisel hesapta ve her Workspace sürümünde çalıştığı. Belgede şart görmedim; denenmedi.
- Odayı açan hesabın sahip olduğu belgede açık yazmıyor. B2'den önce deneme hesabıyla ölçülmeli.
- Yetki devriyle kurulan uygulamada inceleme şartı: iki Google sayfası farklı anlatıyor [G8, G9]. Kurum içi uygulamada gerekmediği konusunda ikisi de aynı.
- Meet yardım sayfası toplantı açmak için Workspace hesabı ister gibi yazıyor [G12]; ürün sayfası her Google hesabı yeter diyor [G13]. Kullanıcının hesabında denenmeli.
- Teams bağlantısının ömrü ve Zoom'un ayrıntılı oluşturma belgesi okunamadı.
- MOD-0012-FU01 kodunun başka bir dalda olup olmadığı.
- Saatlerin tamamı tahmindir.

## 10. Kaynaklar

Hepsine 2026-12-24/25'te erişildi. Parantezdeki tarih sayfanın kendi güncelleme tarihidir; yoksa "tarih görünmedi".

**Google Meet ve hesap**
- G1 [O] https://developers.google.com/workspace/meet/api/guides/authenticate-authorize (2026-09-16)
- G2 [O] https://developers.google.com/workspace/meet/api/reference/rest/v2/spaces/create (tarih görünmedi)
- G3 [O] https://developers.google.com/workspace/meet/api/reference/rest/v2/spaces (2026-04-16)
- G4 [O] https://developers.google.com/workspace/meet/api/guides/meeting-spaces-configuration (2026-09-16)
- G5 [O] https://developers.google.com/workspace/meet/api/guides/limits (2026-11-24)
- G6 [O] https://developers.google.com/workspace/meet/api/guides/overview (2026-09-16)
- G7 [O] https://developers.google.com/workspace/meet/api/guides/meeting-space-members ve https://developers.google.com/workspace/meet/api/reference/rest/v2/spaces.members (tarih görünmedi)
- G8 [O] https://developers.google.com/identity/protocols/oauth2/production-readiness/sensitive-scope-verification (tarih görünmedi)
- G9 [O] https://support.google.com/cloud/answer/13464323 (tarih görünmedi)
- G10 [O] https://support.google.com/meet/answer/10710509?hl=en (tarih görünmedi)
- G11 [O] https://support.google.com/meet/answer/9302870 (tarih görünmedi)
- G12 [O] https://support.google.com/meet/answer/7317473?hl=en (tarih görünmedi)
- G13 [A] https://workspace.google.com/products/meet/
- G14 [O] https://support.google.com/meet/answer/9303164?hl=en&co=GENIE.Platform%3DDesktop (tarih görünmedi)
- G15 [O] https://knowledge.workspace.google.com/admin/apps/control-api-access-with-domain-wide-delegation (2026-12-17)
- G16 [O] https://developers.google.com/identity/protocols/oauth2 (2026-11-19)

**Google Takvim**
- C1 [O] https://developers.google.com/workspace/calendar/api/guides/create-events (2026-12-04)
- C2 [O] https://developers.google.com/workspace/calendar/api/v3/reference/events/insert (2026-12-04)
- C3 [O] https://developers.google.com/workspace/calendar/api/guides/quota (2026-12-12)

**Microsoft ve Zoom**
- M1 [O] https://learn.microsoft.com/en-us/graph/api/application-post-onlinemeetings?view=graph-rest-1.0 (2026-10-28)
- M2 [O] https://learn.microsoft.com/en-us/graph/cloud-communication-online-meeting-application-access-policy (2026-12-09)
- M3 [A] https://learn.microsoft.com/en-us/graph/outlook-calendar-online-meetings
- Z1 [O, sayfanın ilk bölümü] https://developers.zoom.us/docs/integrations/oauth-scopes-granular/ (tarih görünmedi)
- Z2 [O] https://developers.zoom.us/docs/api/rate-limits/ (tarih görünmedi)

**Başka ürünler**
- E1 [O] https://www.odoo.com/documentation/18.0/applications/productivity/calendar.html (tarih görünmedi)
- E2 [O] https://www.odoo.com/documentation/20.0/applications/productivity/calendar/google.html (tarih görünmedi)
- E3 [O] https://docs.frappe.io/framework/user/en/guides/integration/google_calendar (tarih görünmedi)
- E4 [O] https://support.google.com/calendar/answer/10732502?hl=en (tarih görünmedi)
- E5 [A] https://support.microsoft.com/en-us/outlook/make-every-meeting-online
- D1 [A, basın] https://9to5google.com/2020/06/18/start-google-meet-shortcut/ (2020-06-18)
