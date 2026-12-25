# 7–10 Ocak 2027: canlıya çıkış ve veri girişi, adım adım

> **Taslak, 2026-12-25. Onay ya da izin değildir.** Birleştirme, canlıya çıkış, canlıda ölçüm ve canlı ayar **ayrı ayrı** izin ister; her canlı müdahale o an sorulur.
> Kapsam, sahibin 25 Aralık'ta seçtiği B2'dir: Çalışan, Toplantı ve Zaman Çizelgesi canlıya çıkar. **İzin çıkmaz;** sunumda prototipi gösterilir.
> Kod, paket ve depo belgeleri okundu. **Canlı ortama bakılmadı, hiçbir adım denenmedi.** Dakikalar tahmindir. "Bilinmiyor" yazan yer gerçekten bilinmiyor.

## Kısa cevap

- **7 Ocak Perşembe** birleştirme · **8 Ocak Cuma** yedek ve canlıya çıkış · **9 Ocak Cumartesi** veri girişi · **10 Ocak Pazar** açılış denemesi ve sunum.
- **Kod 6 Ocak'ta bitmezse** bütün günler aynı kadar kayar. Takvim: `four-modules-prerequisites-and-schedule-2026-12-25.md`.
- **Canlı yedeği geri yükleme adımı ve canlıya kurma adımı depoda yazılı değil.** Yayın sorumlusu ikisini en geç 4 Ocak'ta yazmalı; yazılmadan 8 Ocak'ta çıkılmaz.
- **En çok zaman alan iş çalışan girişidir:** toplu yükleme yoktur; herkes tek tek girilir ve başka biri onaylar.
- **Bir kapı kapalıysa** o modül çıkmaz; ötekiler çıkabilir. Hepsini durduran üç kapı aşağıda işaretlidir.

**Roller:** *Sahip* söz verir. *İkinci kişi* birleştirmeyi onaylar; yazan kişi olamaz. *Yayın sorumlusu* canlıya kurar ve yedek alır. *Teknik kişi* ölçer ve ayarı hazırlar.
*Platform yöneticisi* bütün kiracıların ayarını, *kiracı yöneticisi* şirketinizin rollerini, *organizasyon yöneticisi* birim ve pozisyonları girer. Bir kişi birden çok rol alabilir; "yazan ≠ onaylayan" dışında.

## Önce kapılar: 4–7 Ocak'ta sorulur

| No | Soru | Kim ölçer | İyi yanıt | Kötüyse |
|---|---|---|---|---|
| 1 | **Hepsini durdurur.** Viewer rolünün fazladan yetki almasını engelleyen kimlik düzeltmesi canlıda mı? | Yayın sorumlusu | Canlıda ya da Platform'dan önce çıkıyor | Hiçbir Platform yayını yapılmaz (karar 17, `mod-0018-fu32-decisions-15.md`). Kod ana dalda; canlıda olduğu **bilinmiyor** |
| 2 | **Hepsini durdurur.** Yedek alma ve geri yükleme yazıldı ve denendi mi? | Yayın sorumlusu | Deneme yerinde geri yüklendi | Çıkılmaz |
| 3 | **Hepsini durdurur.** Önceki yayından kalan elle yapılacak adımlar bitti mi? (`post-deploy-steps.md`) | Yayın sorumlusu | "Tamamlananlar"a yazıldı | Eksik olan önce yapılır. Bugün o bölüm boş |
| 4 | Canlı veritabanı "çoğaltma kümesi" mi? | Teknik kişi | Evet | **Çalışan çıkmaz.** Çıkarsa İK servisi açılmaz, bugün çalışan liste de durur |
| 5 | Veritabanının ve yedeğin diski şifreli mi? | Yayın sorumlusu | İkisi de evet | Gerçek çalışan girilmez |
| 6 | Canlıda eski taslak, eski çalışan ve aynı numarayı taşıyan kaç kayıt var? | Teknik kişi | Yinelenen numara 0 | Yinelenen numara varsa Çalışan çıkmaz |
| 7 | Canlıda mükerrer gündem satırı var mı? | Teknik kişi | 0 | Toplantı'nın S28-P3 ve P4 işi çıkmaz. Kendiliğinden temizlenmez; onarım ayrı karardır |
| 8 | Etkin ama onaysız şirket var mı? | Teknik kişi | 0 | Önce şirket onaylanır |
| 9 | Hangi arka plan işleri açılacak? | Teknik kişi, sahip | Listede yalnız istenen işler var | Açılmaz: listedeki eski işler de birikmişleriyle başlar |
| 10 | Servis kimliklerinin canlı şartları tamam mı (iptal yolu, veriliş izi, yalnız iç ağ)? | Kimlik sorumlusu | Evet | O kimliği kullanan bağ canlıda açılmaz. Çalışan'da kişi arama, onay ve numara bu bağlara dayanır |
| 11 | E-5 ve Ö-4c bitti mi, Ç DL-6 kabul edildi mi? | CT | Üçü de evet | E-5 yoksa gerçek çalışan girilmez. Ö-4c yoksa çalışan **taslakta kalır, onaya gönderilmez** |
| 12 | Hukukun Zaman Çizelgesi soruları yanıtlandı mı? | Sahip | Yanıt yazılı | Çizelge yalnız uydurma veriyle gösterilir |

Ölçümler yalnız okur, kaydı değiştirmez; yine de sahibin ayrı iznini ister. Rapora yalnız sayı yazılır.

## 7 Ocak Perşembe: birleştirme

| Sıra | Ne yapılır | Kim | Ne görmeli | Kötüyse |
|---|---|---|---|---|
| 1 | Sahip "birleştirilebilir" der | Sahip | Söz defterde yazılı | Beklenir |
| 2 | Bütün işlerin bittiği ve sınandığı listelenir | CT | Her iş "kabul edildi"; denetimler yeşil (`phase1-gates`) | Kırmızı olan iş birleşmez |
| 3 | Kimlik işleri ana dala girer | İkinci kişi | Yeşil denetim | Bir sonrakine geçilmez |
| 4 | Platform işleri: onay motoru, kişi rehberi, Toplantı, Zaman'ın sunucu kısmı | İkinci kişi | Aynı | Aynı |
| 5 | Şirket bilgisi (MDM), sonra Çalışan servisi | İkinci kişi | Aynı | Aynı |
| 6 | Ekranlar (Web) | İkinci kişi | Aynı | Aynı |
| 7 | Ana dalın son hâli bir kez daha baştan sınanır | CT | `release-checklist.md` maddeleri işaretli | 8 Ocak'ta çıkılmaz; hata düzeltilir, gün kayar |
| 8 | Sürüm notu ve canlıya gidecek sürümün numarası yazılır | CT | Tek numara; herkes aynı numarayı söyler | Numara yoksa çıkılmaz |

- 3–6. satırlardaki sıra **önerimizdir**; bağımlılıklardan çıkarıldı. Birçok ön koşul işi 7 Ocak'tan önce zaten ana dalda olabilir.
- **Birleştirme "merge commit" ile yapılır, "squash" ile değil** (`go-live-2026-09-meetings-task-engine.md` §1).
- **Çalışan'ın ilk üç parçası aynı yayında çıkar,** yoksa menü boş sayfaya gider. 4. ve 5. parçalar olmadan modül kullanıma açılmaz.

## 8 Ocak Cuma: yedek ve canlıya çıkış

Sabah başlanması önerilir; sorun çıkarsa aynı gün bakılabilsin. Süre bilinmiyor.

| Sıra | Ne yapılır | Kim | Ne görmeli | Kötüyse |
|---|---|---|---|---|
| 1 | Sahip "canlıya çıkılsın" der | Sahip | Yukarıdaki kapıların yanıtı yazılı | Kapalı kapı varsa çıkılmaz ya da o modül çıkarılmaz |
| 2 | Kullanıcılara haber verilir: ne zaman kapalı, herkesin yeniden giriş yapması gerekebilir | Sahip | Duyuru gitti | Çıkış bekler |
| 3 | **Yedek alınır:** Platform, kimlik, MDM ve İK veritabanları, arka plan işlerinin deposu | Yayın sorumlusu | Dosyaların tarihi ve boyutu yazıldı; şifreli yerde | **Çıkılmaz** |
| 4 | Bugün canlıda çalışan sürümün numarası yazılır | Yayın sorumlusu | Numara defterde | Geri dönülecek yer belli değildir; çıkılmaz |
| 5 | Ayarlar hazırlanır: servis kimlikleri, onay motorunun İK girdisi, e-posta | Teknik kişi | Liste tamam; **sır hiçbir belgeye yazılmaz** (`service-trust-chain-runbook.md`) | O bağ kapalı bırakılır |
| 6 | Kurulur: **kimlik → Platform → MDM → Çalışan servisi → ekranlar** | Yayın sorumlusu | Her servis açılır, sağlık denetimi yanıt verir | Sıradaki kurulmaz; "Sorun olursa" bölümü |
| 7 | Arka plan işleri açılır: e-posta yineleme, çizelge kararını işleme, Çalışan'ın günlük işi. Hatırlatma ve sayaç kapalı kalır | Yayın sorumlusu | Yalnız seçilen işler çalışır | İşler kapatılır |
| 8 | 20 dakikalık kontrol (`go-live-2026-09-meetings-task-engine.md` §7) | CT, sahip | Giriş, eski toplantı, eski görev ve eski çalışan listesi açılır | "Sorun olursa" bölümü |
| 9 | Modüller şirketiniz için açılır | Platform yöneticisi | Yetkisi olan kişi menüde Çalışan, Toplantı ve Zaman'ı görür; İzin görünmez | Modül kapatılır, neden aranır |

- **Kurulum sırası önerimizdir.** Kesin kural: Platform ekranlardan önce; kimlik servisinin kodu, yeni kimlik kayıtlarından önce ya da onlarla birlikte. Yoksa kimlik servisi açılmaz ve **kimse giremez**.
- **Sağlık denetimi yanıltabilir:** `/health` ve `/health/ready` sağlam sistemde de 503 verebilir (BL-404). `/health/live` ve gerçek giriş denemesine bakılır. Trafiği yöneten araç `/health`'e bakıyorsa sağlam sistemi kapalı sayabilir; çıkıştan önce sorulur.
- **Kurulum komutu:** bilinmiyor; depoda canlıya kurma betiği bulunmadı. Yayın sorumlusu kendi yolunu yazar.

## Sorun olursa

**Temel kural: geri almak yerine ileri düzeltmek.** Eski sürüm, yeni sürümün yazdığı kaydı okurken çökebilir (BL-384; `go-live-2026-09-meetings-task-engine.md` §2).

| Ne görülüyor | İlk yapılacak | Kim karar verir |
|---|---|---|
| Yalnız bir modül bozuk | O modül şirket için kapatılır; ötekiler çalışır. Düzeltme ayrı yayınla gelir | Sahip |
| E-posta ya da arka plan işi yanlış çalışıyor | Yalnız o iş kapatılır. Çizelge kararı, biri sayfayı açınca yine işlenir | Yayın sorumlusu |
| Yalnız ekran bozuk | Ekranlar eski sürüme döner. **Geri dönüş sırası: önce ekranlar, sonra Platform** | Sahip, yayın sorumlusu |
| Kimse giriş yapamıyor | Önce kimlik ayarına bakılır. Yeni kimlik kayıtları ve kodu **birlikte** geri alınır | Yayın sorumlusu |
| Çalışan servisi açılmıyor | 4 ve 6. kapılara bakılır. Çalışan geri alınır; eski liste açılıyor mu denenir | Sahip |
| Kayıtlar bozuldu ya da kayboldu | **Yazma durdurulur, sonra** yedeğe dönmek konuşulur. Yedekten sonra girilen her şey silinir | **Yalnız sahip** |

- **Geri alınamayan iki şey:** gizli içerikli işe giriş şablonu kurulduktan sonra onay motoru eski koda dönmez; onaylanmış çalışan ve onaylanmış çizelge silinmez, kendi düzeltme yoluyla düzeltilir.
- **Yedeğe dönme adımı ve süresi: bilinmiyor.** Depoda canlı için yazılı adım yok. `organization-chain-walkthrough.md` içindeki yedek ve silme komutları **yalnız geliştirme bilgisayarı içindir; canlıda kullanılmaz**.
- `.antigravity/rules/git-backup-policy.md` yalnız kod yedeğini anlatır, veriyi değil.
- **Durma kuralı [öneri]:** 8. adım iki saatte düzelmiyorsa o modül kapatılır; hafta sonu denenerek düzeltilmez.

## 9 Ocak Cumartesi: veri girişi

**Sıra önemlidir;** her satır üstündekini bekler. Yeni yetki alan kişi çıkıp yeniden girer. Ekran adresleri uygulama içindeki yoldur.

| Sıra | Ne girilir | Nerede | Kim | Bekler | Doğruysa ne görülür | Dakika (tahmin) |
|---|---|---|---|---|---|---|
| 1 | **Ülke ve saat dilimi.** Şirkette değil, **kiracıda** durur; kiracı başına tek saat dilimi | Kiracılar `/Platform/Tenants`, düzenle | Platform yöneticisi | — | Saat dilimi dolu. Boşsa sistem Londra'ya yakın saat (UTC) kullanır, "bugün" yanlış olur | 5 |
| 2 | **2026 ve 2027 çalışma takvimi:** hafta sonu günleri, resmî tatiller, sonra "etkinleştir" | Çalışma Takvimleri `/Platform/WorkingCalendars`; dosyayla `/Platform/WorkingCalendarImports` | Platform yöneticisi | 1 | 1 Ocak adıyla görünür; hafta sonunda hedef yoktur | 60 |
| 3 | Şirkete özel tatil, varsa | Çalışma Takvimi İstisnaları `/WorkingCalendar/Overrides` | Kiracı yöneticisi | 2 | O gün hedef görünmez | 10 |
| 4 | **Şirketler:** ad, kod; etkin ve onaylı | Tüzel Kişilikler `/LegalEntities` | Organizasyon yöneticisi | — | "Etkin" görünür | Şirket başına 5 |
| 5 | **Birimler ve bağlı oldukları şirket** (zorunlu) | Organizasyon Birimleri `/OrganizationUnits` | Organizasyon yöneticisi | 4 | Her birimin şirketi dolu | Birim başına 2; 39 birimde yaklaşık 80 |
| 6 | **Pozisyonlar ve üst pozisyonları;** durum "Aktif" | Pozisyonlar `/Positions` | Organizasyon yöneticisi | 5 | En üst yönetici dışında üst pozisyonu boş kimse yok. Taslak pozisyon atamada görünmez | Pozisyon başına 3 |
| 7 | **Kişilerin pozisyonu:** herkese bir "birincil" atama | Pozisyon Atamaları `/PositionAssignments` | Organizasyon yöneticisi | 6; kullanıcı hesabı açık | Her kullanıcının tek birincil pozisyonu var | Kişi başına 2 |
| 8 | **Havuz pozisyonu:** yöneticisi olmayanın çizelgesini onaylar. İçinde en üst yönetici **dışında** en az bir kişi | 6 ve 7 ile aynı ekranlar | Organizasyon yöneticisi | 6 | En az bir kişi atanmış | 10 |
| 9 | **Çalışan numarası öneki.** Yoksa işe giriş isteği gönderilince taslağa döner | Ekranı bulunamadı; servis ucuyla girilir | Teknik kişi, ayrı izinle | 1 | Deneme çalışanı numara alır | 15 |
| 10 | **Roller ve yetkiler** (aşağıdaki tablo) | Roller, Rol İzinleri `/RoleAssignments`, Kullanıcı Rolleri `/UserRoleAssignments` | Kiracı yöneticisi | 7 | Kişi yalnız kendi menüsünü görür | 60 |
| 11 | **Toplantı türleri:** 4–6 tür, biri "Genel toplantı". "Zorunlu yoklama", "kalite kaydı" ve "e-imza" kutuları **işaretlenmez** | Toplantı Türleri `/Meetings/MeetingTypes` | Toplantı yetkilisi | 10 | Yeni toplantıda türler listelenir | 15 |
| 12 | **Zaman kategorileri:** "Önerilenleri kur" düğmesi beş kategori ekler: İdari işler, İç toplantı, Eğitim, Destek, Seyahat. "İç toplantı" etkin kalır | İş Kategorileri | Kategori yöneticisi | 10 | Beş satır | 5 |
| 13 | **Zaman Kaydı Ayarları:** havuz pozisyonu seçilir; hatırlatma ve sayaç kapalı | Zaman Kaydı Ayarları | Zaman yöneticisi | 8, 10 | Sayfa yenilenince seçim durur | 5 |
| 14 | **Çalışanlar:** önce **bir** kişi baştan sona, sonra ötekiler | Çalışan Ana Verisi | İK uzmanı girer, **başka** bir İK yetkilisi onaylar | 1, 4–7, 9, 10; 4, 5, 6, 10 ve 11. kapılar | Onaydan sonra numara gelir; işe başlama günü gelmişse "aktif" olur | Kişi başına 10 giriş, 5 onay |

**Toplam:** çalışanlar ve pozisyonlar hariç yaklaşık 4–5 saat. 20 çalışan yaklaşık 5 saat daha ister (3 saat 20 dakika giriş, 1 saat 40 dakika onay).

- **Önceden hazırlanabilir:** 2–7. satırlar bugünkü sürümde de var. Sahip izin verirse 9 Ocak'ı beklemeden girilebilir ve o gün rahatlar. Hafta içi hazırlanacak listeler: tatil günleri, birim–şirket, pozisyon–üst pozisyon, kişi–pozisyon.
- **Canlıda en son görülen (27 Ekim, belge):** 39 birim, 22 etkin kullanıcı, 5'inin pozisyonu yok, 8 kişi daveti kabul etmemiş, toplantı türü 0. Bugünkü sayılar bilinmiyor.
- **Pozisyon ataması tek ekrandan girilir:** `/PositionAssignments`. İnsan Kaynakları menüsündeki benzer ekranla birlikte kullanılmaz.
- **Günlük hedef 8 saattir ve ekrandan değişmez.** Şirketin günü farklıysa önce söylenmeli; ayrı iştir.
- **İzin için hiçbir şey girilmez:** tür, hak, bakiye ve İzin yetkisi yoktur. İzinler bugünkü yolla tutulur.

### Roller ve yetkiler

**En az iki İK yetkilisi gerekir:** kimse kendi girdiği çalışanı onaylayamaz. Hazır rol yoktur; aşağıdaki adlar koddan ve paketlerden alındı. "Yeni" yazan yetki yayınla gelir.

| Rol (ad önerisi) | En az kaç kişi | Yetkiler |
|---|---|---|
| **Üç İK rolünün ortak yetkileri** | — | `mod0251.employee.search`, `.view`, `.view_status_history`, **yeni** `.read-tenant-wide` · `platform.organization-units.read`, `platform.positions.read`, `platform.position-assignments.read`, `mdm.legal-entities.read` |
| İK uzmanı | 1 | Ortaklar artı `mod0251.employee.create_draft`, `.submit`, `.change_status`, `.view_sensitive` |
| İK onaylayıcısı | 1, uzmandan **ayrı** | Ortaklar artı `mod0251.employee.approve`, `platform.workflow.tasks.approve`, `platform.workflow.tasks.reject` |
| İK süreç sahibi | 1 | Ortaklar artı **yeni** `mod0251.employee.cancel-any-draft` |
| Toplantı kullanıcısı | Herkes | `platform.meetings.read`, `.create`, `.update`, `.minutes-write`, `.minutes-publish` · `platform.tasks.create`, `platform.work-aggregation.inbox.view` |
| Toplantı yetkilisi | 1 | Üsttekiler artı `platform.meetings.types-manage`, `.series-manage`, `.read-all` ve **yeni** "tüm toplantıları yönet" (adı kodda henüz yok) |
| Çizelge kullanıcısı | Herkes | `time-entry.timesheets.read`, `time-entry.timesheets.update` |
| Çizelge onaylayanı | Her yönetici ve havuz üyesi | Üsttekiler artı `time-entry.approvals.read`, `platform.workflow.tasks.approve`, `platform.workflow.tasks.reject` |
| Zaman yöneticisi | 2 | `time-entry.settings.manage`, `time-entry.weeks.reopen`, `platform.positions.read`, `mdm.legal-entities.read` |
| Kategori yöneticisi | 1 | `time-entry.categories.manage` |

- Yazımdaki kısaltma: `.view` = aynı ön ekle `mod0251.employee.view`.
- **Yeni İK yetkilerini kimse kendiliğinden almaz,** yönetici (Admin) de almaz; elle verilir. Admin, işe giriş onaylayıcısı yapılmaz.
- `mod0251.employee.link-account` da yayınla gelir ama bu sürümde iş görmez; verilmez. `platform.workflow.instances.start` kimseye verilmez.
- Rolü veren kişide `auth.roles.assign-permission` ve `auth.users.assign-role` gerekir. Takvim yetkisi (`platform.working-calendar.manage`, `.activate`) şirket rolüne verilemez.
- Toplantı kullanıcısının hangi yetkileri alacağı önerimizdir; herkes tutanak yayımlamasın isteniyorsa `.minutes-publish` ayrılır.

## 10 Ocak Pazar: açılış denemesi ve sunum

İki kişi, bir bilgisayar ve bir gerçek telefon. Deneme **ayrı bir deneme kiracısında uydurma verilerle** yapılır; yoksa hangi kaydın deneme olduğu yazılır, çünkü onaylı kayıt silinmez.

| Sıra | Ne yapılır | Kim | Ne görmeli | Kötüyse |
|---|---|---|---|---|
| 1 | Her rol giriş yapar; yetkisi olmayan biri Çalışan'ın adresini açar | Dört rol | Herkes kendi menüsünü; yetkisiz kişi yalnız "yetkiniz yok" görür | Yetkisiz kişi bilgi görüyorsa **modül hemen kapatılır** |
| 2 | Uydurma "Ayşe" girilir, onaya gönderilir | İK uzmanı | İstek "onay bekliyor" | Taslağa döndüyse numara önekine bakılır (9. satır) |
| 3 | Onaylanır | İK onaylayıcısı | Numara gelir; işe başlama günü bugünse kayıt aktifleşir | Kendi isteğini onaylayabiliyorsa **modül kapatılır** |
| 4 | Ayşe'nin pozisyonu silinmek istenir | Organizasyon yöneticisi | Sistem reddeder | Gerçek çalışan onaya gönderilmez |
| 5 | Toplantı açılır, Meet düğmesiyle bağlantı "Yer"e yapıştırılır, kişi çağrılır | Düzenleyen | Davet postasında saat doğru | Saat kaymışsa saat dilimine bakılır (1. satır) |
| 6 | Davetli yanıtlar; toplantının saati değişir | Davetli, düzenleyen | Yanıt "bekliyor"a döner; davetli "İptal" düğmesini görmez | Not edilir; toplantı kullanımı sürebilir |
| 7 | Tutanak yayımlanır, karardan görev doğar, karar düzeltilir | Düzenleyen | Görev sorumlusunda görünür | Tutanak bozuksa Toplantı kapatılmaz, tutanak elle tutulur |
| 8 | Bir hafta doldurulur, bir gün boş bırakılıp gönderilir | Çalışan | Boş gün söylenir; "yine de gönder" çalışır | Yazılan süre kayboluyorsa **çizelge kapatılır** |
| 9 | Telefonda nedenle geri gönderilir; düzeltilir; yeniden gönderilip Görev Merkezi'nden onaylanır | Yönetici, çalışan | Neden okunur; onay postası 15 dakika içinde gelir | Gelmezse arka plan işine bakılır |
| 10 | En üst yönetici haftasını gönderir | En üst yönetici | Havuzdaki kişiye gider | Havuz pozisyonuna bakılır (8 ve 13. satır) |
| 11 | **İzin prototipi gösterilir** | CT hazırlar, sahip gösterir | Üstte "Örnek prototip" yazısı görünür; sahip "bu henüz uygulamada yok, kodu 11 Ocak'tan sonra yazılacak" der | Etiket görünmüyorsa gösterilmez |

- Prototip uygulamada ya da canlıda değil, sunum bilgisayarında açılır; gerçek ad ve bilgi yazılmaz. Kaynağı: `leave-prototype-v2/`. 9 Ocak'ta bir kez açılıp denenir.
- Sunumda açık söylenir: toplu çalışan yükleme, hesap–çalışan bağı ve gerçek izin yoktur. Tam liste takvimin §3.1'indedir.
- Deneme bitince sahip tek söz söyler: "Pazartesi kullanıma açılsın" ya da "şu modül beklesin".

## Bilinmeyenler

| Bilinmiyor | Kim yanıtlar | En geç |
|---|---|---|
| Canlının nerede barındığı, kurma adımı ve kesinti süresi | Yayın sorumlusu | 4 Ocak |
| Yedek alma ve geri yükleme adımı, süresi, kimin yetkisi olduğu | Yayın sorumlusu | 4 Ocak |
| Canlıda bugün hangi sürüm çalışıyor; Viewer düzeltmesi içinde mi | Yayın sorumlusu | 4 Ocak |
| 4–10. kapıların ölçümleri | Teknik kişi, kimlik sorumlusu | 6 Ocak |
| Kaç çalışan ve pozisyon girilecek; kaçı ilk güne yetişsin | Sahip, İK | 4 Ocak |
| Canlıda e-posta gönderiminin açık olup olmadığı | Yayın sorumlusu | 6 Ocak |
| Ayrı bir deneme kiracısı var mı | Platform yöneticisi | 6 Ocak |
| "Tüm toplantıları yönet" yetkisinin kesin adı | CT, kod yazılınca | 6 Ocak |

## Dayanak

`docs/guides/operations/`: `go-live-2026-09-meetings-task-engine.md`, `post-deploy-steps.md`, `meetings-live-use-readiness.md`, `organization-chain-walkthrough.md`, `service-trust-chain-runbook.md` ·
`.antigravity/workflows/release-checklist.md` · `four-modules-2027-01-10-delivery-checklist.md` (§1, §4, §6; İzin satırları B2'de geçersizdir) · `four-modules-2027-01-10-work-ledger.md` ("Sahip kararları") ·
Zaman Çizelgesi `PACK-ADDENDUM-DRAFT.md` §19.5–19.6 · `MOD-0251-REV7-FULL-DRAFT.md` · `four-modules-prereq-drafts/` · `mod-0018-fu32-decisions-15.md` · `InstallRecommendedWorkCategoriesHandler.cs`.
