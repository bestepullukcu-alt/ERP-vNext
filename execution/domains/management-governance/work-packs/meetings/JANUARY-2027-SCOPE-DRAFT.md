# Toplantılar (MOD-0357): 10 Ocak 2027 kapsamı

> **Taslak, onaysız, pakete sonra işlenecek.** Bu dosya module pack değildir. Kod, commit ya da dağıtım izni vermez.
> Yürürlükteki paket `execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md`
> değişmedi (sha256 `ee542bf99478a171661f8260b4ed56444c0b384354b714ba52ef703495ee3d57`). Çelişkide paket kazanır.

| Bilgi | Değer |
|---|---|
| Sürüm | 6 (2026-12-25). Fark incelemesinin dört bulgusu işlendi (§13.3): "açıldı" ile "davet gitti" ayrıldı, adresi bulunamayan kişi adıyla söylenir. Sürüm 5: ikinci incelemenin yedi bulgusu işlendi (§13.2): tek "davet sonucu" kuralı (§5.3), kırılan testlerin tam listesi, paket işi dahil toplam. Sürüm 4: OC-14a A'ya döndü, OC-19 B'nin başına indi, OC-11a eklendi. Sürüm 3: OC-10a. Sürüm 2: üç katman |
| İnceleme | Sürüm 3, 4 ve 5 için KOŞULLU: `docs/records/reviews/MOD-0357/2026-12-25-january-scope-draft.md`, `…-v4.md` ve `…-v5.md`. **Sürüm 6 henüz incelenmedi** |
| Okunan kod | HEAD `57c14db0644088a9f19da7e7a84d83594527a1b2`; `services` ve `frontend` ilk raporun ölçtüğü `e41ae110e` ile aynı |
| Nasıl ölçüldü | Yalnız kod okundu. Ekran, servis ve test çalıştırılmadı; canlı bakılmadı |
| Kimlikler | `OC-nn` geçici etikettir. Kalıcı S numarası (S29 ve sonrası) taslak pakete işlenirken verilir |
| Saatler | Kaba tahmin: kod, test, 7 dil ve bağımsız inceleme dahil ajan saati |

**Yol kısaltmaları.** `P` = `services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings` ·
`CH` = `P/Handlers/CommandHandlers` · `QH` = `P/Handlers/QueryHandlers` ·
`API` = `services/Diten.Platform/src/Diten.Platform.API/Controllers/MeetingsController.cs` ·
`Mailer` = `services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/MeetingInviteMailer.cs` ·
`Seed` = `services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Configurations/NotificationTemplateSeed.cs` ·
`Repo` = `services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Repositories/MeetingRepositories.cs` ·
`J` = `frontend/Diten.Web/wwwroot/assets/js/Meetings` · `V` = `frontend/Diten.Web/Views/Meetings` ·
`Paket` = yürürlükteki paket · `Rapor 1`, `Rapor 2` = `docs/records/audits/2026-12/mod-0357-benchmark-01/REPORT.md` ve
`…/mod-0357-benchmark-02/REPORT.md` · `Meet raporu` = `docs/records/audits/2026-12/mod-0357-google-meet-01/REPORT.md`.

---

## 1. Üç katman

10 Ocak'a 16 gün var ve üç modül daha yazılıyor. Bu yüzden kapsam üçe bölündü.

| Katman | Ne demek | İş | Saat, bu taslak | Saat, inceleyen |
|---|---|---|---|---|
| **A. Kesin çıkış** | 10 Ocak'ta mutlaka var. Tek başına kullanılır ve gösterilir | 13 dilim | **43,5–70** | **47–74,5** |
| **B. Yetişirse** | A bitince, tablodaki sırayla. Yarım kalan dilim çıkmaz | 14 dilim | 44–69 | 44–70 |
| **C. Hemen sonra** | 10 Ocak'tan sonra, sırayla | §4.3 | ayrı | ayrı |
| Paket işi | A'nın dokuz yeni diliminin pakete yazılması, bağımsız inceleme, düzeltme, onaya hazırlık. A'dan **önce** gelir | — | 6–12, ayrıca | saat vermedi, "sayılmamış" dedi |

**60 saate sığmıyor.** 60 saat bir hedefti; paket işini kapsayıp kapsamadığı hiç yazılmamıştı. Bu sürüm kapsadığını varsayar.

| | Alt uç | Üst uç | Orta nokta |
|---|---|---|---|
| A + paket işi, bu taslak | 49,5 | **82** | 66 |
| A + paket işi, inceleyen | 53 | **86,5** | 70 |
| İnebilecek her şey indikten sonra (§4.1), üst uç | — | 66 / 68,5 | — |

Yani 60'ın altında kalmak ancak işler alt uca yakın giderse olur; üst uçta **hiçbir** iniş yetmez. Orta nokta yalnız ortalamadır,
ölçüm değildir. Pay yok; elle posta denemeleri ve sahibin onay bekleme süresi bu sayılarda yok.

**A ile kullanıcı ne yapar?** Toplantı açar; herkese şirket saatiyle doğru davet gider. Sonradan eklediği kişiye de davet
gider. Davetli ayrıntı sayfasında yanıt verir. Saat değişince herkese yeniden sorulur. Devam toplantısı
öncekinin katılımcılarıyla açılır. Formdaki düğme Google Meet'i açar; "Yer"e yapıştırılan bağlantıya ayrıntı sayfasından tıklanır. Toplantı
başlayınca tutanak yazılır; "Yayımla" ekrandakini alır, boş tutanak yayımlanmaz; yanlış karar düzeltilir. Değiştirme ve iptal
yalnız düzenleyende ve yetkilidedir; başkası düğmeyi ne ayrıntıda ne listede görür.

**A'da kalan bilinen sınırlar:** iptal edilen toplantı, devam toplantısı dahil, birebir aynı bilgilerle yeniden açılamaz; sistem
bunu söyler, kişi başlığı ya da saati değiştirir (OC-19, B'nin ilk işi; devam toplantısını o da açmaz). Değişiklik ya da iptal
postası ile düzenleyen değişince yeni düzenleyene giden posta (`CH/MeetingCommandHandlers.cs:422-425`) gönderilemezse ekran bunu
söylemez (bugün de böyle). Görev Merkezi'nden planlanan gözden geçirme toplantısı, aynı başlık ve saatte eski bir toplantı varsa ona
bağlanabilir ve ekran yine "planlandı" der; nadirdir (`CH/MeetingTaskBridgeCommandHandlers.cs:470-490`). Devam toplantısını açan ama düzenlemeyen kişi sonradan başka kişi ekleyemez;
düzenleyen ekler. İptal postasında neden yazmaz. Rapordaki "Katılım oranı" aslında yanıt oranıdır. Postada "Yer" süzülmeden
gider; posta programı sahte bir adresi de tıklanır yapabilir (bugün de böyle).

**A'nın gösterim sırası:** (1) toplantı aç, Meet bağlantısını yapıştır, ayrıntıda tıkla; (2) postada saati göster; (3) kişi ekle; (4) davetli olarak yanıtla; (5) saati
değiştir, yanıtların "Yanıt bekliyor" olduğunu göster; (6) katılımcı olarak İptal'in görünmediğini göster; (7) kaydetmeden
yayımla; (8) kararı düzelt.

**A'nın başlama şartları (biri eksikse A başlamaz):**

1. **Tür kuralı:** sahip, 4–6 toplantı türünün elle girilebileceğini onaylar (soru 1). Tür yoksa toplantı açılamaz
   (`CH/MeetingCommandHandlers.cs:108-113`). Cevap "hayır" olursa A'nın hiçbiri canlıda kullanılamaz ve plan yeniden yapılır.
2. **Paket:** A'nın yeni dilimleri pakete yazılmış, bağımsız incelenmiş ve sahip onaylamış olmalı. S28 zaten onaylıdır.
3. **İzin:** rol ekranı dosyalarına ve zaman çizelgesinin tek testine yazma izni (§10, 3. ve 9. satır).

**Canlıdan önce, kod dışı:** "Genel toplantı" dahil 4–6 türün girilmesi; türlerde "zorunlu yoklama", "kalite kaydı" ve "e-imza"
kutularının **işaretlenmemesi** (S14 ve S16 gelene dek etkisizdir); Outlook ve Gmail denemesini yapacak kişinin belli olması; pozisyonu olmayan kullanıcıların tamamlanması; kiracı saat
diliminin doğru girilmesi; posta ayarının canlıda denenmesi. Canlıda kaç tür olduğu ölçülmedi.

Prototipte "Parça" etiketi yok; "10 Ocak'ta var", "10 Ocak'tan hemen sonra" ve "daha ileride" var. Prototipin birinci etiketi
artık A'dan geniştir: B ve C'ye kalan alanlar §11'de yazılıdır.

---

## 2. Sahibin kararları (hepsi karar bekliyor)

Taslak CT önerisiyle yazıldı. Hiçbiri verilmiş karar gibi okunmamalıdır. 14, 15 ve 16 yenidir.

| No | CT önerisi (taslağın varsayımı) | Durum | Dilim | Tersi seçilirse taslakta değişen |
|---|---|---|---|---|
| 1 | Toplantıyı düzenleyen ile yeni "tüm toplantıları yönet" yetkisi olan değiştirir ve iptal eder. "Tüm toplantıları gör" yetkisi yetmez | karar bekliyor | OC-01, OC-02 | Yetki açılmazsa §2.1'deki seçeneklerden biri uygulanır; kural hiç istenmezse OC-01'den yalnız düğme bilgisi kalır |
| 2 | Yalnız başlangıç ya da bitiş değişince yanıtlar sıfırlanır. Yer değişince ne sistem ne takvim dosyası yeniden sorar | karar bekliyor | OC-06 | OC-06 çıkar; eski "evet" yeni saat için de geçerli görünür |
| 3 | "Geçmiş", toplantının **bitişine** göre ölçülür. Bitmişse uyarıyla açılır, davet gitmez; sürüyorsa davet gider | karar bekliyor | OC-04 | Yasaklanırsa uyarı yerine 400 gelir ve geçmiş toplantının tutanağı girilemez |
| 4 | Türler 4–6 tane, elle girilir; biri "Genel toplantı" | karar bekliyor | kod yok | Tür listesi beklenirse S19, S20 ve S24 öne gelir; takvime sığmaz |
| 5 | İK birebir görüşmesi, gizlilik (S15) bitene dek başlamaz | karar bekliyor | kod yok | S15 öne gelir: +16–24 saat; önce Q26 ve Q27 cevaplanmalı |
| 6 | 10 Ocak'ta gizlilik yalnız türden gelir. S15 bitince tek toplantı da, açılırken gizli işaretlenebilir | karar bekliyor | S15, ardından 3–5 saat (C) | Tek toplantıda gizlilik hiç istenmezse C'deki 3–5 saat düşer |
| 7 | 10 Ocak'ta takvim dosyasında 15 dakika uyarısı. Sonra toplantı başına posta yerine **önceki iş günü tek özet** | karar bekliyor | OC-03; özet C'de | Toplantı başına posta istenirse C'deki iş aynı kalır, günde altı toplantısı olan altı posta alır |
| 8 | Tutanak haberi yalnız bağlantı taşır | karar bekliyor | C | İçerik gönderilirse alıcı başına görme denetimi eklenir |
| 9 | Ayrı bağlantı alanı ve "Google Meet'i aç" düğmesi; yalnız https ve izinli adresler; bağlantı değişince haber gider. Bağlantıyı sistemin üretmesi hemen sonra | karar bekliyor | OC-10a (A, "Yer" alanıyla); OC-10 (B); üretim C'de | İzinli liste istenmezse her https adresi postada tıklanır; sahte adres riski kalır |
| 10 | Dış katılımcının yalnız adı (ve kurumu) tutanağa yazılır | karar bekliyor | C | Kayıt ve davet istenirse kişisel veri kuralı ve yeni varlık gerekir |
| 11 | Yoklama, türde işaretliyse zorunlu | karar bekliyor | S16 (C) | Hep zorunluysa S16 tür işaretine bakmaz |
| 12 | Tür değişince elle yazılan korunur, soru penceresi açılmaz. Küçük "Türünkini kullan" bağlantısı görünür | karar bekliyor | S25-C (B) | Form her seferinde yeni türün gündemini yazar; kullanıcının satırları kaybolur |
| 13 | Başlamamış toplantının tutanağı yayımlanamaz; taslak yazılabilir | karar bekliyor | OC-13 | 409 kuralı çıkar; yarınki toplantı yanlışlıkla "Tamamlandı" olabilir |
| 14 | Davetli yeni saat **önerebilir**; saati yalnız düzenleyen değiştirir | karar bekliyor | OC-22 (C) | OC-22 çıkar; kişi reddeder ve telefonla konuşur |
| 15 | Kişi seçilince "Dolu / Müsait değil / Belki dolu" görünür; "Uygun saat bul" üç öneri verir. Başlık ve neden görünmez | karar bekliyor | OC-20, OC-21 (C, ilk iş) | Çıkarsa çakışma ancak ret gelince anlaşılır |
| 16 | Saat ayrılmış görev karşı tarafa **"Belki dolu"**, başlıksız görünür. Yalnız son tarihi olan görev görünmez | karar bekliyor | OC-20 (C) | Kesin dolu sayılırsa gününü görevle dolduran toplantıya çağrılamaz; hiç sayılmazsa kişinin planı görünmez |

### 2.1 Karar 1: yeni yetkinin bedeli ve daha ucuz yollar

**Sorun.** `platform.meetings.read-all` okuma için tanımlı (`P/MeetingModels.cs:22-25`). S28 bitince bu yetki ile `update`
birlikte olan herkes, katılmadığı toplantıyı da değiştirebilir. `update`, kendi toplantısını değiştirmek isteyen herkese gerekir.
Örnek: denetçiye "hepsini gör" verilir; kendi toplantısı için `update` de vardır; artık müdürün toplantısını iptal edebilir.

**Yeni anahtarın bedeli** (`platform.meetings.manage-all`, örnek ad):

| Yer | İş | Ölçüm |
|---|---|---|
| Kod | Bir sabit, modül bildiriminde bir satır, test sayısı 10'dan 11'e | `P/MeetingModels.cs:11-30`; `MeetingManifestProvider.cs:86`; `MeetingManifestProviderTests.cs:32-42` |
| Yetki kataloğu | Bildirimden kendiliğinden gelir; yeni ad alanı açılmaz | `Paket` §14 |
| Yönetici rolü | Toplantılar modülünü alan kiracının Admin rolü anahtarı **kendiliğinden** alır; Viewer almaz. `read-all` için de bugün böyle | `EntitlementPermissionSyncService.cs:350, 666-670` |
| Admin'e de elle verilsin istenirse | Yetki servisinde "yalnız açık atama" listesine bir satır; **başka modül**, +1 saat | `ExplicitGrantOnlyPermissions.cs:29` (`tasks.read-all` örneği) |
| Diğer roller | Sahip ya da yönetici rol ekranından verir; kişi yeniden giriş yapar | kod yok |
| Kural metni | `Paket` R1-D11 "yeni anahtar yok" ve §14 değişir; PKS-001 yeni eylemin pakette yazılmasını ister | `permission-key-standard.md` §5 |
| Rol ekranı metni | Anahtarın adı 7 dilde | yazılacak |

**Toplam ek: 1–2 saat.** OC-01'in saatine dahildir.

| Yol | Ek saat | Sorunu çözer mi | Eksiği |
|---|---|---|---|
| **Yeni anahtar (öneri)** | 1–2 | Evet | Paket metni ve rol ataması |
| Yalnız düzenleyen değiştirir, yetkili yok | 0 | Evet | Düzenleyen hasta ise kimse iptal edemez, devredemez |
| `read-all` + `update` yeter; denetçiye `update` verilmez | 0 | Kısmen | Kural rol dağıtımına kalır; denetçi kendi toplantısını da değiştiremez |
| Kullanılmayan `platform.meetings.delete` anahtarını bu iş için kullanmak | 0 | Evet | **Yasak:** yayımlanmış anahtarın anlamı değiştirilemez (PKS-001 §2) |

En ucuz ve güvenli geçici yol ikinci satırdır. Yine de öneri yeni anahtardır: hasta düzenleyen ilk ayda olacak bir durumdur.

### 2.2 Karar 1'in S28 planıyla farkı

| Kişi (hepsinde `update` var) | Bugünkü kod | S28 bitince (onaylı) | Karar 1 ile |
|---|---|---|---|
| Düzenleyen | değiştirir | değiştirir | değiştirir |
| `manage-all` sahibi | — | — | değiştirir |
| `read-all` sahibi, katılımcı değil | değiştirir | **değiştirir** | **403** |
| Katılımcı | değiştirir | **değiştirir** (`Paket` 1375, 4176) | **403 `MEETING_MANAGE_NOT_ALLOWED`** |
| Ne katılımcı ne yetkili | değiştirir (`CH/MeetingCommandHandlers.cs:229-241`) | 404 | 404 |

`manage-all`, görme hakkını da taşır mı? Hayır: sahibi toplantıyı göremiyorsa 404 alır. Bu yüzden role `read-all` ile birlikte
verilir. S28 aynen yapılır; karar 1 onun üstüne gelir.

---

## 3. Doğrulanan ürün hataları

Hepsi kod okunarak doğrulandı; hiçbiri ekranda denenmedi.

| Hata | Bugün kod şöyle | Dilim |
|---|---|---|
| Sonradan eklenen katılımcıya davet gitmiyor | `AddMeetingAttendeesHandler` satırı yazar ve döner; posta çağrısı yok (`CH/MeetingCommandHandlers.cs:475-502`) | OC-04 (A) |
| Davet postasında saat UTC | `StartAt.ToString("yyyy-MM-dd HH:mm")`; çevrim yok (`Mailer:304-305`). Form UTC gönderir (`J/form.js:156-157`) | OC-03 (A) |
| Yayımlanan tutanak düzeltilemiyor | Alanlar kilitli (`J/minutes-editor.js:48, 102-108, 138-152`); pencere yalnız neden sorar (`:317-340`). Sunucu değişik içeriği kabul eder (`CH/MinutesCommandHandlers.cs:436-459`). **Düğme yanıltıyor:** aynı içerik yeni sürüm olur, ekran "düzeltildi" der | OC-14a (A) |
| Boş tutanak yayımlanabiliyor, toplantı geri dönüşsüz "Tamamlandı" oluyor | Boş taslak kaydedilir (`CH/MinutesCommandHandlers.cs:140-184`); yayım yalnız taslak var mı diye bakar (`:262-267`). Bugün iki tıkla olur: boş kaydet, yayımla | OC-13 (A) |
| "Yayımla" kaydedilmemişi almıyor | Yalnız sürüm numarası gider; taslak yoksa düğme sessiz kalır (`J/minutes-editor.js:303-307`) | OC-13 (A) |
| Yetkisize Düzenle ve İptal görünüyor | Ayrıntıda düğme yalnız toplantının durumuna bakar (`J/form.js:267-278`; `V/Details.cshtml:12, 33-43`); listede hiçbir şeye bakmaz (`J/index.js:271-274`) | OC-02 (A) |
| **İptal edilen ya da saati değişen toplantı aynı bilgilerle yeniden açılamıyor.** "Kaydedildi" denir, eski kaydın sayfası açılır, davet gitmez. İptal edilmişse sayfada rozeti ve nedeni görünür (`J/form.js:235-241`); saati değişmişse hiçbir işaret yok | Anahtar beş değerden üretilir (`P/Services/MeetingIdempotencyKeyResolver.cs:9-26`); arama iptale bakmaz (`Repo:150-164`); anahtar güncellemede yenilenmez (`CH/MeetingCommandHandlers.cs:263-268`); eski kayıt bulununca davet yok (`:151-200`) | uyarı OC-04 ve OC-11a (A), çözüm OC-19 (B) |
| Bitmiş toplantıya yanıt verilebiliyor | Yalnız durum denetlenir, bitiş saati denetlenmez (`CH/MeetingCommandHandlers.cs:593-634`) | OC-02 (A) |
| Yer değişince iki yerde iki yanıt | Takvim dosyası her değişiklikte herkese "yanıt bekliyor" yazar (`P/Services/MeetingIcsBuilder.cs:95-102`); sistemde yanıt durur | OC-06 (A) |
| Outlook'tan saat önerilebilir, sistem bilmez | Takvim dosyasında karşı öneriyi kapatan satır yok (`P/Services/MeetingIcsBuilder.cs:52-80`). **Outlook davranışı denenmedi** | OC-03 (A) |
| Oluşturma postası gönderilemezse ekran yine "kaydedildi" diyor | Sunucu `InviteDelivery.Failed` döndürüyor (`CH/MeetingCommandHandlers.cs:55-57, 198-202`); hiçbir ekran dosyası bu alanı okumuyor | OC-04 (A) |
| Davet edilemeyen kişi oluştururken sessizce atlanıyor | `CH/MeetingCommandHandlers.cs:178-181` | OC-04 (A) |
| Düzeltmede karar silinirse görev bağı yanlış karara kayar | Kararlar sıraya göre eşlenir (`CH/MinutesCommandHandlers.cs:30-40`) | OC-14a engeller, OC-14b çözer |
| İki kişi düzeltirse ikincisi ilkini sessizce geçer | İstek beklenen sürümü taşımıyor (`P/MeetingModels.cs:416-419`) | OC-14b (B) |
| Devam toplantısı yalnız düzenleyenle açılıyor, başlığa sabit "(devam)" ekleniyor | `J/follow-up-dialog.js:85-95`; `CH/MeetingFollowUpCommandHandlers.cs:79-90` | kişiler OC-11a (A), başlık ve yer OC-11 (B) |
| "Katılım oranı" gerçekte yanıt oranı | `QH/MeetingReportQueryHandlers.cs:75, 85` | adı OC-18 (B), hesabı OC-17 (C) |

---

## 4. Dilimler

Her dilim yalnız üstündekilere dayanır.

### 4.1 Katman A: kesin çıkış

| Sıra | Dilim | Konu | Saat, bu taslak | Saat, inceleyen | Dayandığı |
|---|---|---|---|---|---|
| 1 | S28-P1 | Yazma erişimi (onaylı, aynen) | 4–6 | 4–6 | — |
| 2 | S28-P2 | Oluşturan kuralı ve tekrar gönderim (onaylı, aynen) | 4–6 | 4–6 | S28-P1 |
| 3 | S28-P3 | Devam toplantısı güvenliği (onaylı, aynen) | 3–5 | 3–5 | S28-P2 |
| 4 | S28-P4 | Rapor maskesi ve HTTP matrisi (onaylı, aynen) | 3–5 | 3–5 | S28-P3 |
| 5 | OC-03 | Postada doğru saat; takvim dosyasında uyarı ve öneri kapatma | 3–5 | 4–6 | — (paralel gidebilir) |
| 6 | OC-01 | Değiştirme hakkı (sunucu), yeni yetki, yetenek alanı | 5–7 | 5–8 | S28-P4; §10 izin 3 |
| 7 | OC-02 | Ayrıntı ve listede hakka göre düğme; yanıt çubuğu | 4–7 | 4–7 | OC-01 |
| 8 | OC-10a | "Google Meet'i aç" düğmesi; "Yer"deki bağlantı ayrıntıda tıklanır | 2–3 | 2–4 | OC-02 |
| 9 | OC-04 | Davet doğru kişiye; bitmiş toplantı; tek "davet sonucu" kuralı | 5,5–9 | 7–9,5 | OC-02, OC-03, S28-P2 |
| 10 | OC-11a | Devam toplantısı öncekinin kişileriyle açılır; aynı kural | 2–3 | 2–3 * | OC-04, S28-P3 |
| 11 | OC-06 | Saat değişince yeniden sorma | 3–5 | 4–6 | OC-02, OC-03, OC-04 |
| 12 | OC-13 | Yayımla kaydeder; boş ve başlamamış engeli | 3–5 | 3–5 | OC-01 (`J/api.js`) |
| 13 | OC-14a | Yayımlı tutanağı düzeltme (küçük hâli) | 2–4 | 2–4 * | OC-13 |
| | **Toplam** | | **43,5–70** | **47–74,5** | |
| 0 | Paket işi | Dokuz yeni dilimin yazılması, incelenmesi, düzeltilmesi | 6–12 | saat vermedi; 6–12 yazıldı | A'dan önce |
| | **Paket işi dahil** | | **49,5–82** | **53–86,5** | |

`*` İnceleyen bu iki işe saat vermedi; bu taslağın saati yazıldı. OC-04'ün inceleyen sütunu, onun 6–8 saatine uyarı için verdiği
yarım saatin ve Z-01 için verdiği yarım ile bir saatin eklenmiş hâlidir. OC-11a'nın bir saat artışı, ikinci incelemenin Y-01 ve Y-02 için "yaklaşık bir saat" sözüyle uyumludur.
Elle posta denemeleri bu toplamda **yoktur**.

**A tek sıra yürür.** S28'den sonra bu işler aynı dosyalara yazar: `CH/MeetingCommandHandlers.cs` (OC-01, 02, 04, 06), `J/form.js`
(OC-02, 10a, 04, 06), `Mailer` (OC-03, 04, 06), `P/MeetingModels.cs` (OC-01, 02, 04, 13), `J/api.js` (OC-01, 02, 13), dil dosyaları (hepsi). Paralel
gidebilecek tek iş OC-03'tür, OC-04 başlamadan bitmelidir: S28 iş emirlerinde `Mailer` ve `MeetingIcsBuilder.cs` geçmiyor.

**Süre yetmezse iniş sırası** (her satır bir öncekine eklenir; bütün saatler üst uçtur, "taslak / inceleyen"):

| Sıra | İnen | Kazanç | Kalan A | Kalan, paket işi dahil | Kullanıcı ne yaşar |
|---|---|---|---|---|---|
| — | Hiçbiri | — | 70 / 74,5 | 82 / 86,5 | — |
| 1 | OC-06 | 5 / 6 | 65 / 68,5 | 77 / 80,5 | **İki yerde iki yanıt:** saat değişince kişinin takvimi yeniden sorar, sistemde eski "Katılacağım" durur; düzenleyen eski yanıta güvenmemelidir. Yalnız yer (ya da Meet bağlantısı) değişince de takvim yeniden sorar. §1'deki "Saat değişince herkese yeniden sorulur" sözü ve gösterimin 5. adımı düşer |
| 2 | OC-02'nin yanıt çubuğu | 3 / 3 | 62 / 65,5 | 74 / 77,5 | İlk yanıtını takvim görünümünden ya da Görev Merkezi'nden verir. **Verdiği yanıtı değiştiremez:** iki yer de yalnız bekleyen daveti gösterir (`P/Providers/MeetingWorkItemProvider.cs:61`; `J/calendar.js:198-202`). OC-06 da indiği için saat değişse bile davet geri gelmez. **Kalan:** hakka göre düğmeler ve bitmiş toplantıda yanıtın kapanması (`MEETING_RESPONSE_CLOSED`) |
| 3 | OC-11a'nın kişi taşıması | 2 / 2 | 60 / 63,5 | 72 / 75,5 | Devam toplantısı kişisiz açılır; açan düzenleyen değilse kişileri düzenleyen ekler. **Kalan (1 saat):** pencerede davet sonucu kuralı |
| 4 | OC-13'ün "Yayımla önce kaydeder" parçası | 2 / 2 | 58 / 61,5 | 70 / 73,5 | Kaydetmeden yayımlayanın son yazdığı yayına girmez; sonra "Düzelt" ile ekler |
| 5 | OC-13'ün "başlamamış" denetimi | 1 / 1 | 57 / 60,5 | 69 / 72,5 | Yarınki toplantı yanlışlıkla yayımlanırsa kalıcı olarak "Tamamlandı" olur; düzenlenemez, iptal edilemez |
| 6, en son | OC-10a (sahibin isteği) | 3 / 4 | 54 / 56,5 | 66 / 68,5 | Bağlantı "Yer"e yapıştırılır ve postayla gider, ama ayrıntıda tıklanmaz; Meet'i kendisi açar |

OC-13'ün boş tutanak ve metinsiz karar kuralları **inmez** (2 saat kalır); inerse karar sessizce kaybolur. İnen iş, B'de OC-19'dan
sonraya eklenir; OC-10 ve OC-07 yine OC-06'yı bekler.

**İnmeyenler:** S28 ve OC-01 (güvenlik), OC-02'nin düğme parçası (inerse sistem reddedeceği düğmeyi gösterir), OC-04 ve
davet sonucu kuralı (davet gitmemesi), OC-14a (yanıltan düğme, kalıcı yanlış kayıt), OC-03 (davette saat Türkiye'ye göre üç saat yanlış okunur).

### 4.2 Katman B: yetişirse, bu sırayla

| Sıra | Dilim | Konu | Saat | Dayandığı | 10 Ocak'ta yoksa kullanıcı ne yaşar |
|---|---|---|---|---|---|
| 1 | OC-19 | Aynı bilgilerle yeniden açma | 3–4 | A (davet sonucu kuralı) | İptal ettiği toplantıyı birebir aynı bilgilerle açamaz; uyarıyı görür, başlığı ya da saati değiştirir |
| 2 | S25-A | Denetim zemini | 5–7 | A; Q23, Q28 | Fark etmez; ama OC-10, OC-07 ve S25-B başlayamaz |
| 3 | OC-10 | Ayrı bağlantı alanı, sunucuda adres denetimi, posta ve takvim dosyası | 4–7 | S25-A, OC-06, OC-10a | Bağlantı "Yer"i doldurur: oda ile bağlantı aynı kutuya yazılır; yanlış adres kaydedilirken uyarı çıkmaz |
| 4 | OC-11 | Devam toplantısında kişi seçimi, yer, açıklama ve başlık | 1–2 | OC-11a | Herkes çağrılır, pencerede kişi çıkarılamaz; yer ve açıklama elle yazılır |
| 5 | OC-09 | Kısa form ve süre | 3–4 | OC-04 | Bitiş saatini elle yazar |
| 6 | S14 | Dürüst tür işaretleri (onaylı, aynen) | 3–5 | — | İşaretlenen "e-imza" çalışıyor sanılır; bu yüzden kutular boş bırakılmalı |
| 7 | OC-18 | Ekran sözleri, yardım, "Yanıt oranı" adı | 2–4 | — | "Düzenleyen" ile "Organizatör" karışır; rapordaki oran yanlış anlaşılır |
| 8 | S25-B | Oluştururken gündem (sunucu) | 3–5 | S25-A | S25-C ile birlikte sayılır |
| 9 | S25-C | Formda gündem listesi | 3–5 | S25-B | Gündemi kayıttan sonra yazar; davet gündemsiz gider |
| 10 | S17-A | Madde notu ve sonucu (sunucu) | 4–6 | OC-14a | S17-B ile birlikte sayılır |
| 11 | S17-B | Madde notu ve sonucu (ekran) | 4–6 | S17-A | Tutanağa yalnız karar yazabilir; "konuşuldu, karar çıkmadı" yazamaz |
| 12 | OC-14b | Düzeltmede karar silme, sıralama ve sürüm denetimi | 3–4 | OC-14a | Düzeltmede karar silemez; iki kişi aynı anda düzeltirse sonuncu geçer |
| 13 | OC-07 | Posta metni: eski saat, iptal nedeni, iptal eden | 4–6 | S25-A, OC-06; §10 izin 1 | İptal postasında nedeni göremez; sayfayı açar |
| 14 | OC-12 | Ayrıntıda gündemi düzenle ve sırala | 2–4 | OC-02 | Yazım hatasında maddeyi silip yeniden ekler |
| | **Toplam** | | **44–69** | | |

İnceleyen B'den yalnız OC-19'a saat verdi: 3–5; onunla B 44–70 olur. OC-11a A'dan inerse OC-11 ile birleşir (2–3 saat)
ve OC-19'dan hemen sonraya çıkar.

S25-B ile S25-C ve S17-A ile S17-B çift hâlinde çıkar. Çiftin yalnız sunucu yarısı bitmişse yayına alınmaz.

### 4.3 Katman C: hemen sonra, bu sırayla

| Sıra | İş | Saat | O güne dek kullanıcı ne yaşar |
|---|---|---|---|
| 1 | OC-20 Kişi başına "Dolu / Müsait değil / Belki dolu" (kararlar 15, 16) | 8–12 | Karşı tarafın dolu olduğunu ret gelince öğrenir |
| 2 | OC-21 "Uygun saat bul": üç öneri (karar 15) | 6–10 | Ortak saati tek tek sorarak bulur |
| 3 | OC-22 Yeni saat önerme (karar 14) | 10–16 | Gelemeyecekse reddeder, saati telefonla konuşur |
| 4 | Ret notu ve düzenleyene ret haberi | 3–5 | Düzenleyen reddi ancak sayfayı açınca görür |
| 5 | Tutanak yayımlandı haberi, yalnız bağlantı (karar 8) | 4–6 | Katılımcı tutanağa kendi bakar |
| 6 | Önceki iş günü tek özet posta ve uygulama hatırlatması (karar 7); canlıda arka plan işleri açılmalı | 6–10 | Yalnız takviminin 15 dakika uyarısını alır |
| 7 | S16 Zorunlu yoklama (karar 11) | paket: 1–2 prompt | Yoklama eksikken de tutanak yayımlanır |
| 8 | OC-16 Liste sütunları ve süzgeçleri (Rapor 1 #40) | 4–6 | Tutanağı yazılmamış toplantıyı listede bulamaz |
| 9 | OC-15 Ayrıntıda yoklama, iş sahibi, tarih (#37, #39) | 3–5 | İşin kimde olduğunu görmek için işi açar |
| 10 | OC-17 Raporda adlar (#38) ve gerçek katılım oranı | 3–4 | Geciken iş sayısını görür, sahibini görmez |
| 11 | "Yapılmadı" sonucu | 3–5 | Kimsenin gelmediği toplantı "Planlandı" kalır |
| 12 | Çağrılmadan geleni yoklamaya yazma; dış katılımcının adı ve kurumu (karar 10) | 2–4 (yalnız ilki) | Listede olmayan kişi yoklamaya yazılamaz |
| 13 | Ayrılan düzenleyenin toplantıları: süzgeç ve toplu devir | 4–6 | Yetkili, toplantıları tek tek devreder |
| 14 | S15 Gizlilik, ardından tek toplantıda gizlilik (karar 6: 3–5) | 16–24 + 3–5 | İK birebir görüşmesi sistemde açılmamalı |
| 15 | Meet bağlantısını sistemin üretmesi (kurum Google kullanıyorsa) | 24–36 | Bağlantıyı Meet'te oluşturur, kopyalar, yapıştırır |
| 16 | S13, S26, S27, S18–S23; kaydedilmemiş değişiklik uyarısı; seçilen işi taşıma; ekler; eski sürüm içeriği; pasif tür | pakette ya da sonra | Yardım turu, hazırlık işi, isteğe bağlı kişi, tekrar kısayolu yoktur; bugünkü ayrı seri ekranı çalışır |

**Daha ileride:** "Belki" yanıtı; dış katılımcı kaydı; tutanak PDF'i; kişi başına saat dilimi; Outlook ve Google'ın dolu/boş
bilgisi; kişi–gün tablosu; S24 tür listesi yüklemesi.

---

## 5. Her dilim için geçerli kurallar

1. `Paket` §24.6 geçerlidir: dosya başına bir açık tip; yeni uç için ayrı vekil eylem; `Features/Tasks/**` değişmez. "Yeni
   yetki anahtarı yok" kuralının tek istisnası karar 1'dir (§9, 2. satır).
2. **Hata kodu:** yeni kod `MeetingReasonCodes`'a ve `J/api.js:45-89` eşlemesine aynı dilimde girer
   (`frontend/Diten.Web/tests/meetings-reason-code-bridge.test.js` bunu ölçer).
3. **Dil:** her yeni metin en, tr, fr, es, zh, ar, ru. Biri eksikse dilim bitmemiştir. Ortak metinler §8'de.
4. **Kiracı:** başka kiracının toplantısı her uçta 404. Göremeyen kişi de 404 alır (S28).
5. **Kanıt:** her dilimde bir korumanın kaldırılıp testin kırmızı olduğu gösterilir. Kural, üretim koduyla ölçülür.
6. **Veri:** yeni alanlar boş bırakılabilir; geriye dönük doldurma yoktur.
7. **Yardım:** toplantı sayfalarının yedisinin de yardım metni yok (`docs/roadmap/backlog/page-help-ledger.md:134-140`); metni
   getiren S13 C'dedir. A'da "yardım" yalnız alanın altındaki cümledir. S13'ten sonra ekranı değiştiren dilim metni de günceller.
8. **Denetim:** aşağıdaki §5.1.

### 5.1 Denetim zemini (S25-A) A katmanından çıkar mı?

**Evet, çıkar.** Kodda A'nın hiçbir dilimi S25-A'nın yazacağı bir parçayı çağırmaz. Bağ kuraldan gelir: `Paket` R1-D12
(satır 1372), yazdığı veri değişen komutun aynı dilimde denetim yoluna geçmesini ister; ilk toplantı denetim satırı da Q23'ü
bekler. Aynı kural üç şartla ertelemeye izin veriyor: denetim satırı henüz yazılamıyor; sonraki bir dilim adıyla üstleniyor;
yeni türde veri yazılmıyor. S28 bunu üç komut için kullandı.

| Dilim | Komutun yazdığı değişiyor mu | S25-A'ya bağı |
|---|---|---|
| OC-01, OC-02 | Hayır, yalnız ret eklenir | Yok |
| OC-03, OC-04 | Hayır, yalnız posta | Yok |
| OC-13, OC-14a, OC-14b, S17-A | Tutanak komutları; `Paket` Q14 ile bilinen borçta kalır | Yok |
| OC-19 | Aynı türde satır yazar; yalnız iç anahtar farklı | Yok (üç şart sağlanır; `CreateMeeting` S25-A'da geçer) |
| OC-11a, OC-11 | Hayır; bugünkü istek alanları doldurulur | Yok |
| **OC-06** | **Evet:** güncelleme komutu yanıt satırlarını da yazar | **Kural bağı.** Üçüncü şart tartışmalıdır: yanıt değeri bugün de yazılıyor, ama başka komutla |
| OC-10a | Hayır; sunucu hiç değişmez | Yok |
| **OC-10** | **Evet:** yeni alan | **Var** |
| **OC-07** | **Evet:** iptal eden ve zamanı | **Var** |
| **S25-B** | **Evet:** gündem satırları | **Var** |

**Gereken tek onay:** OC-06 için R1-D12'ye bir erteleme cümlesi: "`UpdateMeetingCommand` denetim yoluna S25-A bitince geçer."
Onay verilmezse OC-06 S25-A'nın arkasına, B'ye iner ve A 40,5–65 saat olur (inceleyenle 43–68,5); saat değişince eski "evet" kalır. AUD-001 borç
listesinin büyümesini yasaklar; `UpdateMeetingCommand` zaten listededir, liste büyümez.

### 5.2 Q23 ve Q28: sahibe iki kısa soru

İkisi yalnız B katmanını bekletir. A için cevap gerekmez.

**Q23. Toplantı kayıtları denetim günlüğünde kendi başlığı altında mı dursun?** Bunun için başka uygulamaların da kullandığı
ortak bir dosyaya bir satır eklenir; o dosya bu modülün değildir.

| Seçenek | Örnek | Sonuç |
|---|---|---|
| **Evet (öneri)** | Denetçi günlükte "Toplantılar"ı seçer, "Yönetim toplantısının saatini kim değiştirdi?" sorusunu görür | Bir satır; ortak dosyanın sahibi de inceler |
| Hayır | Aynı kayıt "Platform ayarları" başlığına düşer; denetçi onu ayar değişiklikleri arasında arar | Ortak dosyaya dokunulmaz; Q13 yeniden açılır |

**Q28. Bir toplantı değişince günlüğe yazının kendisi mi, yalnız "değişti" bilgisi mi yazılsın?** (Gizli toplantıda zaten yalnız
"değişti" yazılır.)

| Seçenek | Örnek: başlık "Bütçe" → "Bütçe 2027", açıklamaya bir çalışanın hastalığı yazıldı | Sonuç |
|---|---|---|
| A. Her şeyin kendisi | Günlükte iki başlık ve hastalık cümlesi de durur | Kişisel bilgi günlüğe sızar |
| B. Yalnız "değişti" | "Başlık değişti, açıklama değişti" | Denetçi neyin neye döndüğünü göremez |
| **C. Başlık, yer ve gündemin kendisi; açıklama için yalnız "değişti" (öneri)** | "Başlık: Bütçe → Bütçe 2027; açıklama değişti" | Denetçi değişikliği görür, hastalık bilgisi günlüğe girmez |

### 5.3 Davet sonucu kuralı: davet gitmediyse "oldu" denmez

**Tek kural, iki ayrı söz.**

- **"Açıldı" ya da "planlandı"** ancak cevap **201** ise denir. 200 ise yeni toplantı açılmamış, davet gitmemiştir: form ya da pencere
  dolu kalır, uyarı ve "Var olan toplantıyı aç" düğmesi çıkar. Kişi ekleme yeni toplantı açmadığı için bu şarta girmez.
- **"Davet gitti"** ancak dördü birlikte doğruysa denir: `Sent` doğru; `Failed` yanlış; atlanan kişi yok; **adresi bulunamayan kişi
  yok.**

"Davet gitti" denemiyorsa ekran nedenini yazar:

| Durum | Ekran ne der |
|---|---|
| Adresi bulunamayan kişi var | Adlarıyla: "E-posta adresi bulunamadı, davet gitmedi: …". Ötekilere gittiyse o da söylenir |
| Atlanan kişi var | Adlarıyla: "Eklenemeyenler: …" |
| `Failed` | "Kaydedildi ama davet postası gönderilemedi" |
| Toplantı bitmiş (`PAST_MEETING`) | "Davet gönderilmedi (toplantı bitmiş)" |
| Gidecek kimse yok (`Sent` ve `Failed` ikisi de yanlış, `Mailer:137-140`) | Yalnız "kaydedildi"; davetten söz edilmez |

**Adres eksiği bugün görünmüyor:** `Mailer` yalnız **hiç** adres bulunamazsa `Failed` döner (`Mailer:142-149`). Beş kişiden birinin
adresi yoksa sonuç başarılıdır; eksik kişi ne `Failed`'da ne atlananlardadır. Küçük ek: `Mailer`, istenen kişilerle adresi bulunanların
farkını sonuca yazar (`MeetingInviteDeliveryResult`, `MeetingInviteDeliveryDto`); üç ekran da adını gösterir. Kişinin satırı toplantıda
kalır.

**Neden alan karşılaştırması değil?** Sürüm 4, dönen kaydın saatini, başlığını ve durumunu gönderilenle karşılaştırıyordu. İkinci
inceleme iki delik buldu (devam toplantısı; aynı bilgiler, farklı kişiler) ve kırpılmış başlık ile saat yazımı için ek kural istedi.
HTTP durumu dördünü birden kapatır. S28-P2'den sonra yeni kayıt 201, var olan kayıt 200 döner (`Paket` 4362-4367); devam toplantısı
da öyle (`Paket` 4387-4405). 200'ün **her** durumunda oluşturma postası yoktur: `isNew` değilse posta çağrılmaz
(`CH/MeetingCommandHandlers.cs:198-200`). Durum ekrana değişmeden ulaşır (`MeetingsController.cs:310-317`, web; `J/api.js:32`).

| Yol | Bugün | Kuralla | Dilim |
|---|---|---|---|
| Form: iptal edilmiş ya da saati değişmiş eski kayıt | "Kaydedildi" | 200: uyarı | OC-04 |
| Form: aynı başlık ve saat, farklı kişi, yer ya da açıklama | "Kaydedildi"; yeni kişi eklenmez, davet almaz | 200: uyarı | OC-04 |
| Form: posta gönderilemedi | "Kaydedildi" | 201 ve `Failed`: söylenir | OC-04 |
| Form, kişi ekleme, devam penceresi: birinin adresi yok | sessiz | adıyla söylenir | OC-04, OC-11a |
| Form: uygun olmayan kişi atlandı | sessiz | adıyla söylenir | OC-04 |
| Form: bitmiş toplantı | davet gider | 201; "davet gönderilmedi (toplantı bitmiş)" der | OC-04 |
| Ayrıntı: kişi ekleme | davet hiç gitmez | gider; hata ve atlanan söylenir | OC-04 |
| Devam penceresi: aynı durumların hepsi | "Planlandı", iptal edilmiş toplantının sayfasına gider | 200: uyarı; 201'de hata ve atlanan söylenir | OC-11a |
| Görev Merkezi: gözden geçirme toplantısı | kişi göndermez, davet yok (`CH/MeetingTaskBridgeCommandHandlers.cs:457-468`); ama 200'e de "planlandı" der (`:470-490`) | kapsam dışı; §1'de bilinen sınır | — |
| Düzenleyeni değiştirme | yeni düzenleyene posta gider, sonucu okunmaz (`CH/MeetingCommandHandlers.cs:422-425`) | kapsam dışı; §1'de bilinen sınır | — |
| Seri üretimi | ekranı yok | kapsam dışı | — |

**Çift tıklama:** form ve pencere, cevap gelene dek ikinci kaydı göndermez (`J/calendar.js`'in yanıt kilidiyle aynı kalıp). Ağ
koptuğu için yeniden kaydeden kişi 200 alır; uyarı doğrudur, toplantı ilk denemede açılmıştır.
**Kabul edilen sınır:** `Failed` olmaması postanın kuyruğa girdiğini gösterir. Sonradan kalıcı olarak ulaşmayan posta ayrıntıdaki
"E-posta ulaşmadı" rozetiyle görünür (`J/form.js:286-288`; bugün var).

**Bedel ve OC-19 karşılaştırması (tahmin):**

| Yol | Saat | Ne çözer | Ne kalır |
|---|---|---|---|
| Üç ayrı yama (form karşılaştırması, kişi/yer karşılaştırması, pencerede ikinci okuma) | 1,5–2 | Üç bilinen durum | Yeni bir alan eklenince yeniden delinir; posta hatası kalır |
| **Tek kural (öneri)** | **1,5–3** (adres eki yarım ile bir saat) | Tablodaki OC-04 ve OC-11a yolları | Kişi başlığı ya da saati değiştirmek zorunda |
| OC-19'u A'ya almak | 3–5, devam yolu için + 2–3 | İptal edilmiş ve saati değişmiş kayıt | Farklı kişiler ve posta hatası için tek kural **yine** gerekir; onaylı S28-10 ve devam kuralları değişir |

**Tek öneri:** tek kural A'da, OC-19 B'nin ilk sırasında. OC-19'u A'ya almak ucuz da temiz de değildir: 5–8 saat ekler ve tek kuralı
gereksiz kılmaz. OC-19 sonradan gelince tek kural değişmeden kalır; yalnız 200 daha seyrek döner.

---

## 6. Dilim ayrıntıları

### Katman A

### S28-P1 … S28-P4: erişim güvenliği (onaylı, değişmez)

- **Kapsam ve kabul:** `Paket` §24 S28 (satır 3890–4731) ve
  `execution/domains/management-governance/work-packs/meetings/prompts/MG-MEET-S28-P1-v0.2.md` … `P4-v0.2.md`. Bu taslak
  onlara satır eklemez.
- **Kodlar:** `MEETING_CREATE_CONFLICT`, `MEETING_CREATOR_CANNOT_VIEW`, `MEETING_FOLLOW_UP_CONFLICT`.
- **Teslim:** dört iş tek dal ve tek PR'dır (P1 v0.2). A'nın öteki dilimleri P4'ün bitmesini bekler ve sırayla yürür; yalnız OC-03
  beklemez.
- **Saat:** 14–22. Paket yalnız "4 prompt" der; saat bu taslağın tahminidir.

### OC-03: Postada doğru saat; takvim dosyasında uyarı ve öneri kapatma (karar 7'nin 10 Ocak kısmı)

- **Bugün:** §3. Kiracı saat dilimi tek yerde çözülür
  (`services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/WorkingHoursProvider.cs:349-360`) ve
  `WorkingHoursResult.TimeZone` ile dışarı verilir. Kişi başına dilim bulunamadı.
- **Kapsam:** postadaki saatler kiracının diliminde, dilim adı ve o günün farkıyla yazılır:
  `2027-01-12 14:00`, `2027-01-12 15:00 (Europe/Istanbul, UTC+03:00)`. Değer değişkenin içinde gider; **ortak posta şablonu
  değişmez.** Davet ve değişiklik dosyasına 15 dakika uyarısı (`VALARM`) ve Outlook'un "yeni saat öner" düğmesini kapatan satır
  (`X-MICROSOFT-DISALLOW-COUNTER:TRUE`) eklenir.
- **Kapsam dışı:** kişinin kendi dilimi; özet posta; Google Takvim'in öneri düğmesi (kapatma ayarı bulunamadı).
- **Dosyalar:** `Mailer` (`BuildVariables` ve yapıcı), `P/Services/MeetingIcsBuilder.cs`, yeni
  `P/Services/MeetingMailTimeFormatter.cs`; `Mailer`'ı elle kuran iki test (`MeetingInviteMailerNeverThrowsTests.cs`,
  `MeetingSeriesSweepEndToEndMongoTests.cs`). `IWorkingHoursProvider` yalnız okunur.
- **Kural:** dilim çözülemezse saat UTC yazılır ve yanında "UTC" görünür. Dilim okuması hata verirse posta yine gider (K12).
- **Kod ve metin:** yeni yok.
- **Kabul:**
  1. `Europe/Istanbul` kiracısında 11:00Z toplantının postasında 14:00 ve `UTC+03:00` geçer; 11:00 geçmez.
  2. Yaz saati olan dilimde ocak ve temmuz farklı fark yazar; gece yarısını aşan toplantıda bitiş ertesi günün tarihini taşır.
  3. Tanımsız dilimde "UTC" yazar; oluşturma yine 201.
  4. Davet ve değişiklik dosyasında tek `VALARM` (`-PT15M`) ve tek kapatma satırı var; iptalde uyarı yok; `DTSTART` aynı.
  5. **Elle deneme şart:** klasik ve yeni Outlook'ta "yeni saat öner" görünmüyor. Görünüyorsa satır çıkarılır ve bilinen sınır
     olarak yazılır. Satırın çalıştığına dair elimizde yalnız arama özeti var (`Rapor 2` K16).
  6. Sabotaj: çevrim kaldırılınca 1. madde kırmızı.
- **Saat:** 3–5; inceleyen 4–6.

### OC-01: Değiştirme hakkı, yeni yetki ve yetenek alanı (karar 1, karar bekliyor)

- **Bugün:** değiştirme hakkı diye ayrı kural yok; `CanView` düzenleyen, katılımcı ya da `read-all` der
  (`CH/MeetingCommandHandlers.cs:63-64`). `MeetingDto` yetenek alanı taşımıyor (`P/MeetingModels.cs:167-196`).
- **Kapsam:** "Yönetebilir" = düzenleyen ya da `manage-all` sahibi; ucun bugünkü `update` anahtarı ayrıca aranır. Kural 9 komuta
  uygulanır: güncelle, iptal, düzenleyen değiştir, katılımcı ekle, katılımcı çıkar, gündem ekle, güncelle, sil, sırala.
  `MeetingDto.CanManage` eklenir.
- **Kapsam dışı:** tutanak yazma ve yayımlama (ayrı izinlidir; sekreter yazabilir), görev açma ve bağlama, devam toplantısı.
- **Dosyalar:** S28'in yazacağı `P/Services/MeetingWriteAccess.cs`; `P/MeetingModels.cs`;
  `P/SelfRegistration/MeetingManifestProvider.cs`; `CH/MeetingCommandHandlers.cs`; `CH/AgendaItemCommandHandlers.cs`;
  `QH/MeetingQueryHandlers.cs`; `J/api.js`; resx. **Başka modülün dosyaları** (§10 izin 3):
  `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml` ("series-manage" satırı `:286` örnektir) ve
  `RoleAssignmentsIndex` resx (7 dil). `role-assignments-label-ledger.test.js` her yeni yetki fiilini 7 dilde arar; atlanırsa kırmızı.
- **Sıra:** görme (404), yönetme (403 `MEETING_MANAGE_NOT_ALLOWED`), durum (409), alan (400). Göremeyen her durumda 404; gören ama
  yönetemeyen her durumda 403.
- **Metin:** `errorManageNotAllowed`; `ActionVerb_ManageAll`.
- **Kabul:**
  1. 9 komutun her birinde `update` sahibi katılımcı ve `read-all` + `update` sahibi 403 alır; veritabanı değişmez.
  2. Düzenleyen ve `manage-all` + `read-all` + `update` sahibi başarılı olur; `manage-all` tek başına uçtan 403 alır.
  3. `CanManage`, aynı kişinin güncelleme denemesinin sonucuyla her satırda aynıdır (HTTP, gerçek Mongo).
  4. S28-8'in katılımcı ve `read-all` satırları bu 9 komut için yeni beklentiye geçer; değişen testler adıyla yazılır.
  5. Seri üretimi etkilenmez (S28'in sistem işaretiyle çalışır).
  6. Sabotaj: `UpdateMeetingHandler`'dan yönetme denetimi kaldırılınca 1. madde kırmızı.
- **Saat:** 5–7 (1–2'si yeni anahtar); inceleyen 5–8.

### OC-02: Ayrıntı ve listede hakka göre düğme; yanıt çubuğu

- **Bugün:** §3. Düzenle sayfası yalnız `update` anahtarına bakıyor (`V/Edit.cshtml:11`). Yanıt ucu var (`API:148-150`) ve takvim
  görünümü kullanıyor (`J/calendar.js:301-322`); ayrıntı yalnız rozet gösteriyor (`J/form.js:290`). Postadaki bağlantı ayrıntıya
  gittiği için davetli orada yanıt veremiyor.
- **Kapsam:** yönetemeyene Düzenle, İptal, Düzenleyeni değiştir, katılımcı ve gündem düğmeleri çizilmez; düzenle adresini açan
  yönetemeyen kişi form yerine erişim yok bildirimi görür (UAS-001, yönlendirme yok). Davetliye "Katılacağım" ve "Katılamayacağım"
  çubuğu; toplantı bitene dek değiştirilebilir. Bitmiş toplantıda yanıt kapanır. **Listede** "Düzenle" yalnız `CanManage`
  doğruysa çizilir (`Paket` §24.6: kullanılamayan düğme çizilmez). Değer, listenin zaten bildiği düzenleyenden ve anahtarlardan
  çıkar; satır başına sorgu gerekmez.
- **Kapsam dışı:** listeye yeni sütun ve süzgeç (OC-16); "belki"; ret notu.
- **Liste kuralı (BL-440):** `J/index.js`'e dokunulduğu için `verify_datatable_page.py` farkları numarayla sahibe sorulur; izinsiz
  düzeltilmez.
- **Dosyalar:** `J/form.js`, `J/index.js`, `V/Details.cshtml`, `V/Edit.cshtml`, `CH/MeetingCommandHandlers.cs` (yanıtla),
  `QH/MeetingQueryHandlers.cs`, `P/MeetingModels.cs` (`MyInvitationResponse`; `MeetingListItemDto.CanManage`), `P/Providers/MeetingWorkItemProvider.cs`
  (bugün aynı günün bitmiş toplantısı da kart çıkarıyor, `:81`), `J/api.js`, resx.
- **Kod:** 409 `MEETING_RESPONSE_CLOSED`. Sıra: davet satırı 404, iptal ya da tamamlandı 409, bitmiş 409, geçersiz değer 400.
- **Metin:** `responseQuestion`, `responseAccept`, `responseDecline`, `responsePending`, `responseSaved`, `errorResponseClosed`.
- **Kabul:**
  1. Yalnız katılımcı olan kişide yönetme düğmeleri DOM'da yok; düzenleyende var; iptal edilmiş toplantıda yok.
  2. `CanManage` cevapta yoksa düğme yok.
  3. Yanıt verilince rozet yenilemeden değişir; aynı yanıt tekrarı 200.
  4. Bitmiş toplantıda çubuk ve Görev Merkezi kartı yok; uç 409 döner, satır değişmez.
  5. Katılımcı olmayan yetkilide ve düzenleyende çubuk yok.
  6. Listede katılımcının satırında "Düzenle" DOM'da yok, düzenleyeninkinde var; `CanManage` ayrıntıdakiyle aynı.
  7. Sabotaj: `CanManage` denetimi kaldırılınca 1. ve 6., bitiş denetimi kaldırılınca 4. madde kırmızı.
- **Saat:** 4–7 (2–3'ü yanıt çubuğu); inceleyen de 4–7.

### OC-10a: "Google Meet'i aç" ve tıklanır "Yer" (karar 9'un en küçük hâli, karar bekliyor)

- **Bugün (kodda ölçüldü):**
  - "Yer" değişince değişiklik postası **zaten gidiyor** (`CH/MeetingCommandHandlers.cs:259-261, 276-280`).
  - "Yer" postada düz metin (`Mailer:307`; davet, değişiklik ve iptal şablonları, 7 dil) ve takvim dosyasında `LOCATION`
    satırı (`P/Services/MeetingIcsBuilder.cs:70-73`). Posta programının adresi kendiliğinden tıklanır yapması beklenir; denenmedi.
  - "Yer" toplantılar modülünde yalnız ayrıntı sayfasında görünüyor, düz yazıyla (`J/form.js:230`). Liste ve takvimde yok.
  - Sınır yalnız tarayıcıda, 500 karakter (`V/_Form.cshtml:60`); sunucuda uzunluk ve biçim denetimi yok
    (`P/Validators/MeetingValidators.cs:12-31`). Meet adresi yaklaşık 36 karakterdir, sığar. 500'ü aşan adresi tarayıcı
    **uyarısız keser**; uzun Teams adresleri ölçülmedi.
  - Kutunun ipucu 7 dilde zaten "Oda, bina veya görüntülü görüşme bağlantısı" diyor.
- **Kapsam:** oluştur ve düzenle formunda (`V/_Form.cshtml` ortaktır) "Yer"in altında "Google Meet'i aç" bağlantısı ve bir cümle
  yardım. Yeni sekmede sabit `https://meet.google.com/` açılır; bağlantıyı kişi kendi hesabında oluşturur ve "Yer"e yapıştırır.
  Ayrıntıda "Yer" içindeki ilk izinli adres tıklanır; kalan yazı ("Oda 3, …") düz durur.
- **Kapsam dışı:** yeni alan, sunucu denetimi, "Toplantıya katıl" düğmesi, posta ve takvim dosyası, seri formu, Google'a istek.
- **Dosyalar:** `V/_Form.cshtml`, `V/Details.cshtml`, `J/form.js`, yeni `J/online-link.js` (adres kuralı tek yerde),
  `MeetingsIndex` resx (7 dil), `frontend/Diten.Web/tests` altında bir test. Sunucu, `ocelot.json` ve başka modül yok.
- **Güvenlik kuralı:** adres tarayıcının `URL` ayrıştırıcısıyla okunur. Yalnız `https`; kullanıcı adı, parola ve özel port yok;
  sunucu adı listeyle tam ya da gerçek alt alan olarak eşleşir (OC-10'daki liste). Meet'te toplantı kodu aranır; ana sayfa ve
  `/new` bağlantı olmaz. Teams ve Zoom'da da toplantı yolu aranır (yollar kodlamadan önce resmî sayfadan doğrulanır).
  `https://` olmadan yapıştırılan ama izinli sunucuyla başlayıp toplantı kodu taşıyan adres, başına `https://` eklenerek tıklanır. Bağlantı `textContent` ile yazılır, `innerHTML` kullanılmaz; `target="_blank"` ve
  `rel="noopener noreferrer"`. Görünen yazı adresin kendisidir. Uymayan her şey bugünkü gibi düz yazı kalır, kayıt engellenmez.
- **Kod:** yeni yok. **Metin:** `openMeet`, `openMeetHelp` (§8).
- **Kabul:**
  1. Düğme yeni sekme açar; formda yazılanlar durur.
  2. "Oda 3, https://meet.google.com/abc-defg-hij" değerinde yalnız adres tıklanır, "Oda 3," düz yazıdır.
  3. `http://`, `javascript:`, `https://zoom.us.ornek.com/j/1`, parolalı adres, özel port, `https://meet.google.com/` ve
     `<img onerror=…>` düz yazı kalır.
  4. İptal edilmiş ve tamamlanmış toplantıda adres düz yazıdır.
  5. Arapça ekranda adres soldan sağa okunur; iki metin 7 dilde vardır.
  6. `meet.google.com/abc-defg-hij` (başında `https://` yok) `https://` ile açılır. Meet'in "kopyala"sının verdiği biçim **elle
     denenir**.
  7. Sabotaj: izinli liste kaldırılınca 3. madde kırmızı.
- **S25-A gerekir mi? Hayır.** Komutların yazdığı değişmez; R1-D12 tetiklenmez. **Paket kuralı değişir mi? Hayır.** §4 "Yer"i
  "yer ya da bağlantı" diye tanımlıyor (`Paket` 242). §24.2 Google Meet bütünleştirmesini kapsam dışı sayıyor (`Paket` 1343);
  sabit bir bağlantı bütünleştirme değildir, ama bu bir yorumdur; onayı §9'un 14. satırında istenir.
- **Bilinen sınır:** koruma yalnız ayrıntı sayfasındadır. Postada "Yer" süzülmeden, HTML kaçışlı gider; posta programı sahte bir
  adresi de tıklanır yapabilir. Bugün de böyledir; OC-10'un sunucu denetimi yeni alan için kapatır, "Yer" için kapatmaz.
- **OC-06 ile ilişki:** bağlantı sonradan eklenirse posta gider; OC-06 çıkmazsa takvim dosyası herkese yeniden sorar.
- **OC-10'a geçişte israf:** en çok yarım saat (düğmenin yeri ve yardım cümlesi). Adres kuralı ve tıklanır gösterim kalır, çünkü
  "Yer"e yazılmış eski bağlantılar taşınmaz. OC-10 bu yüzden 5–8'den 4–7 saate indi.
- **Not:** Q28'de C seçilirse "Yer"in değeri denetim günlüğüne yazılır; o güne dek "Yer"e konan Meet adresi de yazılmış olur.
- **Saat:** 2–3; inceleyen 2–4.

### OC-04: Davet doğru kişiye gitsin (karar 3, karar bekliyor)

- **Bugün:** §3. Sunucu atlananları döndürüyor (`CH/MeetingCommandHandlers.cs:473-487`), ekran göstermiyor (`J/form.js:461-468`).
  Katılımcı arama `create` anahtarı istiyor (`API:255-256`), ekleme `update` (`API:87-88`). Geçmiş toplantı için de davet gidiyor
  (`:198-200`).
- **Kapsam:** yalnız **yeni eklenen** kişilere davet gider. Oluşturma ve ekleme, atlananları adıyla söyler. Arama ucu `create` ya da
  `update` sahibine **hazır** `[HasAnyPermission]` ile açılır
  (`services/Diten.Platform/src/Diten.Platform.API/Security/HasAnyPermissionAttribute.cs:16`); elle denetim yazılmaz. Bu, kişi
  aramasını yeni bir gruba açar; onayı §9'un 16. satırındadır. **Bitmiş** toplantıya
  (`EndAt < şimdi`) davet, değişiklik ve ekleme postası gitmez; form uyarır. Süren toplantının daveti gider.
- **Değişiklikte:** eski ve yeni bitişin **ikisi de** geçmişteyse posta gitmez; biri gelecekteyse gider.
- **Davet sonucu kuralı (§5.3):** form ve kişi ekleme bu kurala uyar. Kural tek dosyadadır (`J/invite-outcome.js`, yeni); devam
  penceresi de onu kullanır (OC-11a). Sunucuda iki küçük ek: oluşturma cevabı atlanan kişileri, `InviteDelivery` de adresi
  bulunamayan kişileri taşır. Göremeyen kişi bugünkü S28 kuralıyla 409 `MEETING_CREATE_CONFLICT` alır.
- **Kapsam dışı:** iptal postası bugünkü gibi hep gider (`Paket` K7); yeniden gönderme düğmesi; seri üretimi.
- **Dosyalar:** `CH/MeetingCommandHandlers.cs`, `P/MeetingModels.cs`, `Mailer`, `P/Services/IMeetingInviteMailer.cs`, `API`,
  `V/_Form.cshtml`, `V/Create.cshtml`, `V/Edit.cshtml` ve `V/Details.cshtml` (üçü de `J/form.js`'i yüklüyor; yeni dosya ondan önce), `J/form.js`, `J/invite-outcome.js`, resx, el ile kurulan testler.
- **Kural:** posta hatası eklemeyi geri almaz. Zaten katılımcı olan atlanır ve ikinci davet almaz. Kendini ekleyene posta gitmez
  (`Mailer:131-135`). Zamanı sunucu saati belirler.
- **Kod:** yeni yok. Cevapta `InviteDelivery.Reason = "PAST_MEETING"`. **Metin:** `attendeesAddedInvited`, `attendeesSkipped`,
  `inviteMailFailed`, `pastDateWarning`, `pastDateSavedNoInvite`, `meetingAlreadyExists`, `openExistingMeeting`, `inviteNoAddress`.
- **Kabul:**
  1. İki yeni kişi eklenince tam iki davet; eskilere posta yok; aynı istek tekrar gelince posta artmaz.
  2. Uygun olmayan kişi atlanır, diğeri eklenir; ekran adını ve nedenini söyler (ekleme ve oluşturma).
  3. Posta kapısı hata verirse ekleme 200 kalır ve ekran söyler.
  4. 14:00–15:00 toplantısı 14:05'te açılınca davet gider; 15:01'de açılınca gitmez, kayıt 201 (sabit saatle test).
  5. Gelecekten geçmişe taşıma haber verir; geçmişten geçmişe taşıma vermez.
  6. Eşzamanlı iki ekleme aynı kişi için bir satır ve bir davet bırakır; kaybeden 500 değil "zaten katılımcı" alır (tekil dizin:
     `PlatformSchemaManifest.Meetings.cs:101`).
  7. Yalnız `update` anahtarı olan kişi katılımcı arayabilir.
  8. Dört durumun her biri 200 alır, uyarı çıkar, "kaydedildi" çıkmaz, sayfa değişmez, form dolu kalır: iptal edilmiş eski kayıt;
     saati değişmiş eski kayıt; aynı bilgiler ve bir fazla kişi; aynı bilgiler ve farklı yer. Uyarıdaki düğme eski kaydı açar.
  9. Posta kapısı hata verirse oluşturma 201 kalır ve ekran "davet gönderilemedi" der.
  10. Kaydet'e iki kez basılınca tek istek gider.
  11. İki kişiden birinin adresi yoksa ötekine posta gider; ekran eksik kişinin **adını** söyler ve "davet gitti" demez (oluşturma ve
      ekleme). Bitmiş toplantıda "davet gönderilmedi (toplantı bitmiş)" yazar. Katılımcısız toplantıda davet sözü geçmez.
  12. Düzenle sayfası yeni dosyayla açılır ve kaydeder.
  13. Sabotaj: posta çağrısı kaldırılınca 1., bitiş denetimi kaldırılınca 4., 201 şartı kaldırılınca 8., `Failed` şartı
      kaldırılınca 9., adres farkı kaldırılınca 11. madde kırmızı.
- **Saat:** 5,5–9; inceleyen 7–9,5 (6–8, uyarı için yarım, adres eki için yarım ile bir saat).

### OC-11a: Devam toplantısı öncekinin kişileriyle açılır; davet sonucu kuralı

- **Neden A'da:** OC-01'den sonra yalnız katılımcı olan kişi (sekreter) kişi ekleyemez. Devam toplantısını açarsa toplantıda yalnız
  düzenleyen ve kendisi kalır (`J/follow-up-dialog.js:91-93`; `Paket` 1213). Sorunu A büyütüyor.
- **Bakılan yollar:** (a) açana kişi ekleme hakkı vermek; karar 1'i deler, seçilmedi. (b) Sunucunun kişileri kopyalaması; S28-P3'ün
  yazdığı işleyiciyi değiştirir, seçilmedi. (c) **Pencerenin kaynak toplantının kişilerini göndermesi; seçildi.** Kaynak kayıt
  pencerede zaten var (`J/form.js:481-482`), sunucu alanı bugün de kabul ediyor
  (`CH/MeetingFollowUpCommandHandlers.cs:81-90`) ve aynı kişiyi iki kez yazmıyor (`CH/MeetingCommandHandlers.cs:172`).
- **Kapsam:** pencere kaynağın bütün katılımcılarını `attendeeUserIds` ile gönderir ve bunu bir cümleyle söyler. "Katılmayacak"
  demiş kişi de çağrılır; bu bilinçlidir, çünkü bir önceki toplantıya gelememek sonrakini kapatmaz. Uygun olmayan kişiyi sunucu
  atlar. Açan, S28-P3 kuralıyla "Katılacak" yazılır.
- **Davet sonucu kuralı (§5.3):** bugün pencere her başarılı cevapta "planlandı" der ve dönen kimliğe gider
  (`J/follow-up-dialog.js:95-109`). İptal edilmiş devam aynı başlık ve saatle yeniden açılınca sunucu, bağlantı zaten yazılı olduğu
  için **200** döner, 409 değil (`Paket` 4404-4405, testi 4303-4306). Artık 201 değilse "planlandı" denmez, uyarı çıkar.
- **Sunucuda tek ek:** devam cevabı yalnız kimlik ve sayı taşıyor (`P/MeetingModels.cs:469`). `InviteDelivery` ve atlanan kişiler,
  oluşturma cevabından olduğu gibi aktarılır (`CH/MeetingFollowUpCommandHandlers.cs:92`). Kural değişmez.
- **Kapsam dışı:** pencerede kişi seçmek ya da çıkarmak, yer, açıklama, başlık eki (OC-11); iptal edilmiş devamı aynı bilgilerle
  açmak (OC-19 da açmaz).
- **Dosyalar:** `J/follow-up-dialog.js`, `P/MeetingModels.cs`, `CH/MeetingFollowUpCommandHandlers.cs`, resx,
  `frontend/Diten.Web/tests/meetings-follow-up.test.js`. Bu testin sahte cevabında `status` yok (`:34-37`); iki testi (`:85`, `:109`)
  kural gelince kırılır, `status: 201` eklenir. **Kod:** yeni yok. **Metin:** `followUpAttendeesCarried`, `meetingAlreadyExists`.
- **Kabul:**
  1. Beş kişisi de uygun olan toplantının devamını bir katılımcı açar: beş satır vardır; açanınki ve düzenleyeninki "Katılacak",
     öteki üçü "Yanıt bekliyor"; açan dışındaki dört kişiye posta gider.
  2. Pasif kişi atlanır, toplantı açılır, ekran adını söyler.
  3. İptal edilmiş devam aynı başlık ve saatle yeniden açılınca uyarı çıkar, "planlandı" çıkmaz, sayfa değişmez. Saati değişmiş
     devamda da aynı.
  4. Posta kapısı hata verirse ya da birinin adresi yoksa ekran söyler (adıyla). Cümleler 7 dildedir.
  5. Sabotaj: liste boş gönderilince 1., 201 şartı kaldırılınca 3. madde kırmızı.
- **Bilinen sınır:** açan kişi sonradan başka birini ekleyemez ve kimseyi çıkaramaz; düzenleyen yapar.
- **Saat:** 2–3 (1'i davet sonucu kuralı). İkinci inceleme yalnız Y-01 için yarım ile bir saat verdi.

### OC-06: Saat değişince yeniden sorma (karar 2, karar bekliyor)

- **Bugün:** değişiklik postası gidiyor, yanıtlar duruyor (`CH/MeetingCommandHandlers.cs:259-280`). Takvim dosyası ise her
  değişiklikte "yanıt bekliyor" yazıyor.
- **Kapsam (iki yerde tek kural):**

| Ne değişti | Sistemdeki yanıt | Takvim dosyası | Posta |
|---|---|---|---|
| Başlangıç ya da bitiş | Düzenleyen dışındakiler "Yanıt bekliyor" | herkese yeniden sorar: `NEEDS-ACTION`, `RSVP=TRUE` | gider |
| Yalnız yer | kalır | yanıt vermiş kişide **kayıtlı yanıt** ve `RSVP=FALSE`; vermemişte `NEEDS-ACTION` ve `RSVP=TRUE` | gider |
| Yalnız başlık, açıklama ya da tür | kalır | — | gitmez (bugünkü gibi) |

- **`RSVP`:** kod bugün her durumda `TRUE` yazıyor ve bunu paket sözleşmesi diye anlatıyor (`P/Services/MeetingIcsBuilder.cs:95-102`).
  Testler yalnız davet ve iptali sabitliyor (`MeetingIcsBuilderTests.cs:80-89, 101-113`); ikisi de `TRUE` kalır (§9, 15. satır).
- **Kapsam dışı:** eski posta ya da eski sayfadan yeni saate verilen yanıtı ayırt etmek (C); başlık değişince haber (C).
- **Dosyalar:** `CH/MeetingCommandHandlers.cs` (güncelle), `Repo` ve arayüzü (oturumlu toplu sıfırlama, yazılacak),
  `P/Services/MeetingIcsBuilder.cs`, `Mailer`, `J/form.js`, resx.
- **Kural:** toplantı ve yanıtlar tek işlemde yazılır (yayımlamanın bugün kullandığı işlem altyapısı); posta sonra gider.
  Değişikliği başka yetkili yaptıysa onun kendi yanıtı da sıfırlanmaz. Form kaç kişiye yeniden sorulacağını söyler.
- **Kod:** yeni yok. **Metin:** `responsesWillReset`.
- **Kabul:**
  1. Saat değişince iki "Katılacak" ve bir "Katılmayacak" satırı "Yanıt bekliyor" olur, Görev Merkezi'nde yeniden görünür;
     düzenleyeninki değişmez.
  2. Yalnız yer değişince yanıtlar kalır; dosyada kabul eden kişi `PARTSTAT=ACCEPTED` ve `RSVP=FALSE` taşır.
  3. Sürüm çakışmasında (409) hiçbir yanıt sıfırlanmaz, posta gitmez.
  4. **Elle deneme şart:** yer değişikliğinde Outlook ve Gmail yeniden sormuyor. Sıra numarası arttığı için yine de sorabilirler;
     sonuç rapora yazılır.
  5. Sabotaj: sıfırlama kaldırılınca 1., yanıtı taşıma kaldırılınca 2. madde kırmızı.
- **Denetim:** §5.1'deki erteleme onayı gerekir. **Saat:** 3–5; inceleyen 4–6.

### OC-13: Yayımla kaydeder; boş ve başlamamış engeli (karar 13, karar bekliyor)

- **Bugün:** §3. Yayında başlangıç denetimi yok (`CH/MinutesCommandHandlers.cs:245-277`); yayım toplantıyı tamamlandı yapıyor
  (`:341-343`). Yayımlanacak taslak yoksa 400 dönüyor ama hata kodu boş (`:263-267`).
- **Kapsam:** "Yayımla" önce ekrandakini kaydeder, sonra kaydın verdiği sürümü yayımlar. Başlangıcı gelmemiş toplantıda yayım
  reddedilir; **taslak yazmak serbesttir.**
- **Boş tutanak kuralı (sunucuda):** karar ve yoklama **birlikte** boşsa yayım 400 `MEETING_MINUTES_EMPTY` döner. Düzeltme ucu da aynı
  kurala uyar. Yalnız yoklaması ya da yalnız kararı olan tutanak yayımlanır. Ekran da boşken ne taslak ne yayım isteği gönderir;
  hiç taslak yokken "Taslağı kaydet" de boş kayıt açmaz. **Var olan taslağı boşaltıp kaydetmek serbesttir** (bugünkü gibi); boşken
  "Yayımla"ya basan uyarı alır, kayıtlı taslak değişmez.
- **Metinsiz karar:** karar vereni seçili ama metni boş satır bugün sessizce düşüyor (`J/minutes-editor.js:286-288`); artık kayıt
  durur ve satır gösterilir. Tamamen boş satır sessizce düşmeye devam eder.
- **Kapsam dışı:** kaydedilmemiş değişiklik rozeti, "seçilmeyenlere Katıldı yaz" (C); zorunlu yoklama (S16).
- **Dosyalar:** `CH/MinutesCommandHandlers.cs` (saat `TimeProvider`'dan), `P/MeetingModels.cs`, `J/minutes-editor.js`,
  `J/api.js`, resx ve aşağıdaki üç test dosyası.
- **Kırılacak var olan testler (kodda yayım ve düzeltme çağrılarının tamamı arandı):**

| Dosya (`services/Diten.Platform/tests/Diten.Platform.Application.Tests/` altında) | Test | Neden kırılır |
|---|---|---|
| `Meetings/MinutesCommandHandlerTests.cs` | `Saving_a_draft_against_a_PUBLISHED_version_is_409` (`:170`) | Boş taslak yayımlıyor; yayım 400 alır, taslak kalır, kayıt 409 yerine başarılı olur. **İki inceleme de görmedi** |
| aynı | `Publishing_locks_the_row_and_stamps_who_and_when` (`:223`), `Publishing_sets_the_meetings_lifecycle_to_Completed` (`:239`), `A_second_publish_is_409` (`:282`) | Boş taslak yayımlıyor |
| aynı | `A_stale_ExpectedVersion_on_publish_is_409_concurrency` (`:312`) | Boş 400, sürüm 409'dan önce gelir |
| `Meetings/MeetingReadVersionRaceMongoTests.cs` | yayım çağıran altı test (`:149, 171, 221, 249, 276, 304`) | Toplantı üç gün sonra başlıyor (`:99-100`); dördü ayrıca boş taslak yayımlıyor (`:149, 171, 221, 304`) |
| `TimeEntry/TimesheetNotificationHttpMongoTests.cs` | `T3_06_every_events_required_variables_are_exactly_the_keys_its_dispatch_really_sent` (yayım `:311`) | Toplantı 13 Ekim'e alınıyor (`:455-457`), test saati 7 Ekim'e döndürülüp (`:467`) yayımlanıyor: "başlamamış" 409. **Başka modülün testi** (§10 izin 9) |

  **Kırılmayan, bakıldı:** `TimesheetNotificationHttpMongoTests.cs`'in öteki yayımları (toplantı 6 Ekim, saat 7 Ekim; yalnız yoklama
  var); `Correcting_when_nothing_is_published_yet_is_409` (`:403`), boş denetimi "yayımlanmamış 409"dan sonra gelirse; tutanağı
  doğrudan depoya yazan testler; `minutes-editor-lock.test.js` (yayım düğmesine basmıyor).
  **Düzeltme:** testlere bir karar eklenir ve yalnız kurulumdaki saat değişir; beklenen kodlar değişmez. `PublishMinutesHandler`'a saat
  parametresi gelince onu elle kuran iki yer de değişir (`MinutesCommandHandlerTests.cs:80-81`,
  `MeetingReadVersionRaceMongoTests.cs:120-122`).
- **Kod:** 409 `MEETING_MINUTES_NOT_STARTED`; 400 `MEETING_MINUTES_EMPTY` (bugünkü boş kodun yerine). Sıra: 404, iptal 409,
  başlamamış 409, taslak yok 400, yayımlanmış 409, boş 400, sürüm 409. Düzeltme ucunda: neden 400, yabancı kişi 400, metinsiz
  karar 400, yayımlanmamış 409, **sonra** boş 400.
- **Metin:** `errorMinutesNotStarted`, `errorMinutesEmpty`, `errorDecisionTextMissing`.
- **Kabul:**
  1. Kaydetmeden yazılan karar yayımlanan sürümde vardır; hiç taslak yokken de, ekranda karar ya da yoklama varsa çalışır.
  2. Kayıt olur, yayım 409 alırsa taslak kalır ve kullanıcı nedeni görür. Kayıt 409 alırsa yayım isteği gitmez.
  3. Başlangıçtan bir dakika önce 409, başlangıç anında 200; reddedilen toplantı "Planlandı" kalır.
  4. Yazma hakkı olmayan yayımcı kayıtlı taslağı yayımlar; kayıt isteği gitmez.
  5. Boş ekranda "Yayımla" hiçbir istek göndermez ve uyarır. Uca doğrudan gelen boş taslak yayımı 400 alır; toplantı "Planlandı"
     kalır, düzenleme ve iptal çalışır. Yalnız yoklamalı tutanak yayımlanır.
  6. Karar vereni seçili, metni boş satır kaydı durdurur. Var olan taslak boşaltılıp kaydedilebilir.
  7. Sabotaj: başlangıç denetimi kaldırılınca 3., sunucudaki boşluk denetimi kaldırılınca 5. madde kırmızı.
- **Yan etki:** gözden geçirme toplantısı isteyen görev, toplantı başlamadan açılamaz; beklenen davranıştır.
- **Saat:** 3–5; inceleyen de 3–5.

### OC-14a: Yayımlı tutanağı düzeltme (küçük hâli)

- **Kapsam:** "Düzelt" düğmesi alanları açar: karar metni, karar veren ve yoklama değişir; **sona** yeni karar eklenir. Neden
  zorunludur. Var olan karar silinemez ve sırası değişmez; böylece görev bağı kaymaz. Sunucuda
  yeni iş yoktur; boş tutanak kuralı OC-13'le gelir.
- **Neden A'da:** bugün düğme aynı içeriği yeni sürüm yapıp "düzeltildi" diyor (`J/minutes-editor.js:317-347`); kişi düzelttiğini
  sanır. Bu dilim olmadan A yanıltıcı kalır.
- **Kapsam dışı:** karar silme, sıralama ve sürüm denetimi (OC-14b).
- **Dosyalar:** `J/minutes-editor.js` ve dili, `V/MinutesEditor/*`, resx.
- **Kural:** boş bırakılan karar metni kaydı durdurur (bugün boş karar istekten sessizce düşüyor, `J/minutes-editor.js:286-288`).
  Koruma ekrandadır; doğrudan uca istek atan için kural OC-14b ile gelir.
- **Kod:** yeni yok. **Metin:** `correctMode`, `correctCancel`, `correctDecisionRequired`,
  `correctNothingChanged`.
- **Kabul:**
  1. Metni değişen karar sürüm 2'de yeni metinle; sürüm 1 bayt bayt aynı; karara bağlı görev aynı kararda.
  2. Düzeltme kipinde silme düğmesi yok; boş metinle, nedensiz ya da **hiçbir şey değişmeden** istek gitmez;
     değişmeyen içerik yeni sürüm yaratmaz.
  3. Vazgeçince ekran yayımlı sürüme döner. Yayım hakkı olmayan kişide düğme yok.
  4. Sabotaj: boş metin ya da değişiklik denetimi kaldırılınca 2. madde kırmızı.
- **Saat:** 2–4.

### Katman B

### OC-19: Aynı bilgilerle yeniden açma

- **Bugün:** §3. Örnek: Pazartesi 10:00 toplantısı iptal edilir, aynısı yeniden açılır; sistem iptal edilmiş kaydı açar ve davet
  göndermez. Cuma'ya alınan toplantının eski saatine yenisi açılınca Cuma'daki kayıt döner.
- **Kapsam:** anahtarla bulunan kayıt **artık geçerli değilse** (iptal edilmiş ya da beş değerden biri değişmiş) aynı değerlerden
  bir sonraki sıra anahtarı üretilir (`… + 1`, `… + 2`) ve onunla bulunur ya da oluşturulur. Eski kayda yazılmaz; dizin
  değişmez; veri taşınmaz; eski iptaller de kendiliğinden düzelir.
- **Çift tıklama koruması kalır:** iki istek de aynı sıra anahtarını üretir; tekil dizin (`PlatformSchemaManifest.Meetings.cs:80-84`)
  tek kayıt bırakır.
- **Kapsam dışı:** devam toplantısı ve seri yolu bugünkü (S28) davranışında kalır.
- **Dosyalar:** `P/Services/MeetingIdempotencyKeyResolver.cs` ve arayüzü, `CH/MeetingCommandHandlers.cs` (oluştur),
  `CreateMeetingCommand` (yalnız komutta, istekte olmayan bir seçenek), `CH/MeetingFollowUpCommandHandlers.cs` (seçeneği kapatır).
- **Kural:** en çok 20 sıra; aşılırsa 409 `MEETING_CREATE_CONFLICT`. Tamamlanmış ve değerleri aynı kayıt geçerlidir, o döner.
- **S28-10 ile ölçülen çelişki:**

| S28-10 kuralı | Etki |
|---|---|
| Göremeyen kişi tekrar gönderirse sabit 409; "iptal edilmiş olsun olmasın" (`Paket` 4374) | **Değişir:** iptal edilmiş ya da değeri değişmiş kayıtta artık yeni toplantı açılır (201). Eski kayıt hakkında bilgi çıkmaz |
| Görebilen kişiye geçerli kaydın tekrarı 200 | Aynı |
| Devam toplantısı: bağlantısı yazılmış devam, iptal edilmiş olsa da 200 (`Paket` 4404-4405); yalnız yarıda kesilmiş açılışta 409 (`Paket` 4397-4403) | Aynı; yol kapsam dışı. Sessiz kalmaz: pencere 200'ü "yeni toplantı açılmadı" diye söyler (OC-11a) |
| Seri: iptal edilen tekrar yeniden üretilmez | Aynı; sistem işaretli çağrıda yeni kural kapalı |
| S25-A komuttan önce tekrar arar (`MeetingCommandFactory`) | S25-A aynı kuralı kullanmalı; oraya şart olarak yazıldı |

- **Metin:** yeni yok.
- **Kabul:**
  1. İptal edilen toplantı aynı değerlerle açılınca **yeni** kimlik, 201 ve davet; eski kayıt iptal kalır.
  2. Pazartesi'den Cuma'ya alınan toplantının eski saatine aynı başlıkla yenisi açılır.
  3. Aynı anda iki istek tek toplantı ve tek davet takımı bırakır; hem ilk açılışta hem iptal sonrası (gerçek Mongo).
  4. İkinci kez iptal edilip üçüncü kez açılabilir.
  5. Seri üretimi iptal edilmiş tekrarı yeniden açmaz. S28-8'in devam toplantısı satırları değişmeden yeşil.
  6. Sabotaj: geçerlilik denetimi kaldırılınca 1., tekil dizine dayanan yol kaldırılınca 3. madde kırmızı.
- **Bilinen sınır:** toplantı iptal edildikten sonra gelen gecikmiş tekrar istek yeni toplantı açar; nadirdir ve görünürdür.
- **A'daki hâli:** davet sonucu kuralı (§5.3). OC-19 gelince kural değişmez; aynı bilgiler ve farklı kişiler durumunda uyarı yine
  çıkar. Devam toplantısı yolu istenirse + 2–3 saat ve S28'in onaylı devam kurallarında değişiklik gerekir.
- **Saat:** 3–4; inceleyen 3–5 (gerçek Mongo yarış testi ve onaylı S28-10 testlerinin değişmesi).

### S25-A: Denetim zemini (S25'in 1. parçası)

- **Neden önce:** §5.1. **Başlama şartı:** Q23 ve Q28 cevaplı olmalı.
- **Kapsam:** `Paket` S25-7'nin tamamı: `AuditCategory.Meetings = 18`, ortak kütüphanedeki eşi, `MeetingAuditFacts`,
  `MeetingCommandFactory`; `CreateMeetingCommand` ve `ScheduleFollowUpMeetingCommand` yol `a`'ya geçer.
- **Kapsam dışı:** gündem alanı (S25-B), form (S25-C), ekran.
- **Dosyalar:** `Paket` S25 "Files / areas" listesinin denetim satırları (satır 3413–3436).
- **Ek şart:** komuttan önce tekrar arayan `MeetingCommandFactory`, OC-19'un "geçerli kayıt" kuralını kullanır.
- **OC-06 borcu:** `UpdateMeetingCommand` da burada yol `a`'ya geçer; satır sıfırlanan yanıt **sayısını** taşır.
- **Kod ve metin:** yeni yok; kategori adı kullanıcıya görünüyorsa 7 dil.
- **Kabul:** `Paket` S25-7 maddeleri aynen; ek olarak: ortak kütüphane uyum testi yeşil; oluşturma başına bir denetim satırı;
  tekrar istekte "tekrar" olayı; gündem davranışı bugünküyle aynı. Kullanıcısız çağrıda denetim davranışı çalışmıyorsa dilim
  durur ve bildirir.
- **Saat:** 5–7.

### OC-10: Ayrı bağlantı alanı (karar 9, karar bekliyor)

- **Bugün:** ayrı alan yok; "Yer"e yazılıyor (`Meeting.cs:27`), ayrıntıda düz yazı (`J/form.js:230`). Yerin 500 karakter sınırı
  yalnız tarayıcıda (`V/_Form.cshtml:60`). Değişiklik postası yalnız saat ve yere bakıyor (`CH/MeetingCommandHandlers.cs:259-261`).
- **Kapsam:** isteğe bağlı `Meeting.OnlineUrl`, yerden ayrı. OC-10a'nın düğmesi yeni alanın yanına taşınır. Ayrıntıda
  "Toplantıya katıl" düğmesi ve yanında sunucu adı. Postada yer satırında; takvim dosyasında `DESCRIPTION` içinde, yer boşsa
  `LOCATION`'da da.
- **Kapsam dışı:** sistemin bağlantı üretmesi (C, 24–36 saat; önce kurumun Google mı Microsoft mu kullandığı); seriye sabit
  bağlantı; posta şablonunda ayrı düğme (OC-07 ile).
- **Dosyalar:** `Meeting.cs`, `P/MeetingModels.cs`, yeni `P/Services/MeetingOnlineUrlRule.cs`, `P/Validators/MeetingValidators.cs`,
  `CH/MeetingCommandHandlers.cs`, `QH/MeetingQueryHandlers.cs`, `Mailer`, `P/Services/MeetingIcsBuilder.cs`, `V/_Form.cshtml`,
  `V/Details.cshtml`, `J/form.js`, resx.
- **Kural (sunucuda da):** yalnız `https`; kullanıcı adı, parola ve özel port yok; en çok 2048 karakter; sunucu adı izinli listede
  tam ya da gerçek alt alan: `meet.google.com`, `teams.microsoft.com`, `teams.live.com`, `zoom.us` (Teams adresleri kodlamadan
  önce doğrulanır). Meet adresinde toplantı kodu aranır; `meet.new` ve ana sayfa reddedilir, yoksa herkes ayrı görüşme açar.
  Listede olmayan adres "Yer"e düz yazı yazılabilir.
- **Değişince:** haber gider, yanıtlar sıfırlanmaz. Alan istekte hiç yoksa eski değer kalır, boş metin siler.
- **Kod:** 400 `MEETING_ONLINE_URL_INVALID`. **Metin:** `onlineUrl`, `openMeet`, `openMeetHelp`, `joinOnline`,
  `errorOnlineUrlInvalid`.
- **Kabul:**
  1. `http://`, `zoom.us.ornek.com`, `meet.new`, parolalı adres ve 2049 karakter 400; geçerli Meet, Teams ve Zoom adresi 200.
     Hatada formdaki diğer bilgiler durur.
  2. Bağlantı ayrıntıda, postada ve dosyada aynıdır; yeni sekmede `noopener noreferrer` ile açılır; HTML olarak basılmaz.
  3. Yalnız bağlantı değişince değişiklik postası gider, takvimde ikinci kayıt oluşmaz, yanıtlar kalır.
  4. İptal ve tamamlanmış toplantıda "Toplantıya katıl" yok; iptal postasında bağlantı yok.
  5. Seri ve devam toplantısı bağlantıyı kopyalamaz. "Yer"e yazılmış eski bağlantı bozulmaz.
  6. Bağlantı günlüğe yazılmaz; toplantıyı göremeyen bağlantıyı da göremez. Arapça ekranda adres soldan sağa okunur.
  7. Sabotaj: izinli liste kaldırılınca 1. madde kırmızı.
- **Denetim:** oluştur ve güncelle S25-A'dan sonra yol `a`'da; adresin değeri yazılmaz, yalnız "değişti". **Saat:** 4–7.
  `Meet raporu` 8–12 demişti; fark, OC-10a'da yapılan iş ve yedi dilde posta şablonunun OC-07'ye bırakılmasıdır.

### OC-11: Devam toplantısında kişi seçimi, yer, açıklama ve başlık

- **OC-11a'dan sonra kalan:** kişiler taşınır ama pencerede görünmez. Sunucu bu alanları zaten kabul ediyor (`CH/MeetingFollowUpCommandHandlers.cs:81-90`); pencere boş gönderiyor
  (`J/follow-up-dialog.js:90-93`).
- **Kapsam:** pencere kaynağın kişilerini, yerini ve açıklamasını dolu gösterir; kullanıcı değiştirebilir. Başlık, dile uygun ekle
  dolu gelir ve hep gönderilir; sunucunun Türkçe eki devreye girmez. Açık işlerin hepsi bugünkü gibi taşınır.
- **Kapsam dışı:** taşınacak işi seçmek (C); formdaki "Önceki toplantı" seçiminin işi de taşıması (C); çevrimiçi bağlantı.
- **Dosyalar:** `J/follow-up-dialog.js`, `J/form.js`, resx. **Sunucu değişmez.** **Kod:** yeni yok.
- **Metin:** `followUpTitleSuffix`.
- **Kabul:** (1) beş kişilik toplantının devamı beş kişiyle açılır ve düzenleyen dışındaki dördüne davet gider; (2) çıkarılan
  kişiye davet gitmez; (3) İngilizce kullanıcıda başlık "(devam)" taşımaz; (4) aynı anahtarla ikinci istek aynı toplantıyı döner;
  (5) sabotaj: kişi listesi boş gönderilince 1. madde kırmızı.
- **Saat:** 1–2.

### OC-09: Kısa form ve süre

- **Bugün:** form başlangıç ve bitişi ayrı istiyor; düzenlemede kişiler gizleniyor (`V/_Form.cshtml:38-117`; `J/form.js:86-87`).
- **Kapsam:** tek sayfa. Hep açık: başlık, tür, tarih, başlangıç, süre, katılımcılar, yer. Kapalı bölüm: açıklama, önceki
  toplantı. Süre: 15, 30, 45, 60, 90, 120 dakika ya da özel (5–1440). Bitiş hesaplanır ve yazılı görünür. Altta kaç kişiye davet
  gideceği yazar. Düzenlemede kişiler de değiştirilebilir (bugünkü ekle/çıkar uçlarıyla).
- **Kapsam dışı:** türden gelen süre (S22); taslak saklama.
- **Dosyalar:** `V/_Form.cshtml`, `V/Create.cshtml`, `V/Edit.cshtml`, `J/form.js`, resx. **Sunucu değişmez:** istek yine
  başlangıç ve bitiş taşır.
- **Kural:** saat kullanıcının tarayıcı diliminde girilir ve dilim adı yazılır. Listede olmayan süreyle açılmış kayıt "özel"
  olarak dolar. Düzenlemede önce toplantı, sonra kişiler kaydedilir; kişiler başarısızsa hangisi olmadığı söylenir.
- **Metin:** `duration`, `durationCustom`, `endsAt`, `inviteCount`, `moreFields`.
- **Kabul:**
  1. 14:00 ve 45 dakika, bitişi 14:45 yapar; 23:30 ve 60 dakika ertesi güne geçer.
  2. Süre 4 ya da 1441 iken kayıt gitmez.
  3. 100 dakikalık eski kayıt düzenlemede özel 100 gelir; dokunmadan kaydedince saat değişmez, yanıtlar sıfırlanmaz.
  4. Tek tür varsa seçili gelir. Zorunlu alanlar klavyeyle doldurulup kaydedilir.
  5. Kaydet düğmesine çift basma tek toplantı üretir. Sabotaj: 1. maddenin gün geçişi kaldırılınca kırmızı.
- **Saat:** 3–4.

### S14: Dürüst tür işaretleri (onaylı, değişmez)

- `Paket` §24.9 (satır 1653–1694) aynen. "Zorunlu yoklama", "kalite kaydı" ve "e-imza" işaretlerinin yanında bugün
  çalışmadığı yazar. Kodu yok; yaklaşık 8 metin. **Saat:** 3–5.

### OC-18: Ekran sözleri ve yardım

- **Bugün:** aynı kişi için iki söz var: "Düzenleyen" ve "Organizatör" (`MeetingsIndex.tr.resx:92, 96, 115`; `Seed:884`);
  92. satırda "tenant" geçiyor.
- **Kapsam:** `Rapor` §10 sözleri 7 dilde: Düzenleyen; Yanıt bekliyor, Katılacak, Katılmayacak; Toplantıdan çıkan işler; Önceki
  toplantı. Yardım metinleri bu taslağın ekranlarına uyar.
  Rapordaki "Katılım oranı" (`MeetingReportIndex.tr.resx:66`) yanıttan hesaplandığı için adı "Yanıt oranı" olur; hesap değişmez.
- **Kapsam dışı:** S13'ün tanıtım turu; posta şablonundaki "Organizatör" (OC-07'nin dokunmadığı şablonlar sonraya kalır).
- **Dosyalar:** `frontend/Diten.Web/Resources/Views/Meetings/**`, yardım içerikleri. **Kod:** yok.
- **Kabul:** (1) toplantı resx'lerinde "Organizatör" ve "tenant" yok (tarama testi, tr); (2) 7 dilde anahtar sayısı eşit;
  (3) sabotaj: bir dilden anahtar silinince 2. madde kırmızı.
- **Saat:** 2–4.

### S25-B: Oluştururken gündem, sunucu (S25'in 2. parçası)

- **Kapsam:** `Paket` S25-2, S25-3, S25-5, S25-6 ve S25-8 aynen: istek gündemi taşır, satırlar davetten **önce** yazılır.
- **Kapsam dışı:** ekran. Formdaki eski yol S25-C'ye kadar durduğu için bu dilimde ekran `[]` gönderir; gündem iki kez yazılmaz.
- **Dosyalar:** `P/MeetingModels.cs`, `CH/MeetingCommandHandlers.cs`, `CH/MeetingFollowUpCommandHandlers.cs`,
  `P/Validators/MeetingValidators.cs`, `J/form.js` (yalnız `[]`).
- **Kural:** en çok 50 satır, satır başına 500 karakter (400). **Kod ve metin:** yeni yok.
- **Kabul:** paketteki maddeler; ek olarak bu dilimden sonra ekrandan açılan toplantıda gündem satırları tek kopyadır.
- **Açık nokta:** Görev Merkezi'nden açılan toplantıya şablon gelmesi ayrıca sahip onayı ister (`Paket` S25-5). **Saat:** 3–5.

### S25-C: Formda gündem listesi (S25'in 3. parçası; karar 12, karar bekliyor)

- **Kapsam:** `Paket` S25-1 ve S25-4. Tür seçilince gündem dolar; ekle, düzenle, sil, sırala.
- **Tür değişince:** soru penceresi açılmaz. Kullanıcının yazdığı ya da değiştirdiği satır **korunur**; dokunulmamış şablon
  satırlarının yerine yeni türünkiler gelir. Listenin altında küçük "Türünkini kullan" bağlantısı bütün listeyi türün gündemine
  çevirir; ardından "Geri al" görünür. Paket "değiştirmeden önce sorar" diyor (§9).
- **Kapsam dışı:** başlık, süre, yer ve kişinin türden gelmesi (S22).
- **Dosyalar:** `V/_Form.cshtml`, `V/Create.cshtml`, `J/form.js` (`?prefillAgenda=1` kalkar), resx.
- **Metin:** `agenda`, `agendaAdd`, `agendaUseTypes`, `agendaUndo`. **Kod:** yeni yok.
- **Kabul:**
  1. Üç satırlık türde bir satır değiştirilip tür değişince o satır kalır, dokunulmamış ikisi yenilenir.
  2. "Türünkini kullan" listeyi değiştirir, "Geri al" eskisini getirir. Aynı metin iki kez yazılmaz. Boş satır gönderilmez.
  3. Klavyeyle sıralama yapılır; ekran okuyucu yeni yeri söyler.
  4. Sabotaj: koruma kaldırılınca 1. madde kırmızı.
- **Saat:** 3–5.

### S17-A ve S17-B: Madde notu ve sonucu (onaylı kapsam, ikiye bölündü)

- **S17-A sunucu (4–6):** `Paket` S17-1 … S17-4, S17-6, S17-7 ve sunucu dönüşü. Kodlar: `MEETING_AGENDA_ITEM_NOT_FOUND`,
  `MEETING_MINUTES_AGENDA_NOTE_DUPLICATE`. OC-14b aynı istek tipine sonradan alan ekler.
- **S17-B ekran (4–6):** `Paket` S17-5: madde başına not (4000) ve sonuç (1000). OC-13'ün kaydet-yayımla yolu ve OC-14a'nın
  düzeltme kipi notları da kapsar.
- **Ek kabul:** kaydedilmemiş not "Yayımla" ile kaybolmaz; düzeltmede not değişir, eski sürüm aynı kalır.
- **Metin:** `agendaNote`, `agendaOutcome`, `agendaLineRemoved`. **Kapsam dışı:** raporda sonuç; zorunlu sonuç (S18).

### OC-14b: Düzeltmede karar silme, sıralama ve sürüm denetimi

- **Bugün:** kararlar sıraya göre eşleniyor (`CH/MinutesCommandHandlers.cs:30-40`); düzeltme beklenen sürümü taşımıyor
  (`P/MeetingModels.cs:416-419`).
- **Kapsam:** her karar geldiği eski kararın kodunu taşır (`PreviousCode`); görev bağı koda göre taşınır. Düzeltme isteği, düzeltilen
  sürüm numarasını taşır. Düzeltme kipinde silme ve sıralama açılır. Neden en çok 500 karakter.
- **Kapsam dışı:** eski sürümün içeriğini açma; karşılaştırma.
- **Dosyalar:** `CH/MinutesCommandHandlers.cs`, `P/MeetingModels.cs`, tutanak doğrulayıcısı (bugün yok, yazılacak),
  `J/minutes-editor.js`, resx.
- **Kural:** `PreviousCode` boşsa karar yenidir. Hiç gelmezse (eski istemci) bugünkü sıra kuralı işler. Taslak kaydı da aynı
  eşlemeyi kullanır. Silinen kararın görevi silinmez.
- **Kod:** 400 `MEETING_MINUTES_DECISION_REFERENCE_INVALID`; sürüm uymazsa bugünkü 409 `MEETING_MINUTES_CONCURRENCY_CONFLICT`.
  **Metin:** `errorDecisionReferenceInvalid`.
- **Kabul:** (1) üç karardan ortadaki silinince birinci ve üçüncünün görevi doğru kararda kalır; (2) sıra değişince bağ kararla
  gider; (3) iki kişi aynı sürümü düzeltirse biri 200, diğeri 409; (4) sabotaj: eşleme sıraya dönünce 1. madde kırmızı.
- **Saat:** 3–4.

### OC-07: Posta metni: eski saat, iptal nedeni ve iptal eden

- **Bugün:** iptal nedeni zorunlu ve saklanıyor (`CH/MeetingCommandHandlers.cs:335-342`), postada yok (`Mailer:300-309`).
  Toplantı iptal edeni ve zamanını saklamıyor (`Meeting.cs:12-52`). Değişiklik postası eski saati söylemiyor (`Seed:899-915`).
- **Kapsam:** değişiklik postasına eski ve yeni saat; iptal postasına neden ve iptal eden; `Meeting.CancelledByUserId` ve
  `CancelledAtUtc`; ayrıntıda iptal bilgisi.
- **Kapsam dışı:** gündem ve açıklama postada; tutanak postası.
- **Dosyalar:** `Seed` (**paylaşılan dosya, §10 izin 1**), `P/SelfRegistration/MeetingManifestProvider.cs`, `Mailer`,
  `Meeting.cs`, `CH/MeetingCommandHandlers.cs`, `QH/MeetingQueryHandlers.cs`, `V/Details.cshtml`, `J/form.js`, resx.
- **Kural:** yeni değişkenler isteğe bağlıdır; şablon motorunda koşul yok (`Mailer:175-177`), boş değer çirkin satır
  bırakmayacak biçimde yazılır. Canlıdaki şablon ancak `SeedUpgrades` satırıyla yenilenir (`Seed:18-19, 49-66`); elle
  değiştirilmiş şablon olduğu gibi kalır. Neden, HTML postada kaçışlı yazılır.
- **Kod:** yeni yok. **Metin:** 4 şablon (değişiklik, iptal ve ikisinin düzenleyen hâli) × 7 dil; `cancelledBy`.
- **Kabul:**
  1. 14:00'ten 16:00'ya taşınan toplantının postasında ikisi de var. Yalnız yer değişince eski saat satırı boş kalmaz.
  2. İptal postasında neden ve iptal eden adı var; ayrıntıda da aynı.
  3. Önceki sürüm şablonlu veritabanı yeni metni alır; elle değiştirilmiş şablon değişmez (gerçek Mongo).
  4. Eski iptal kayıtlarında iptal eden boş görünür, hata vermez.
  5. Sabotaj: `SeedUpgrades` satırı çıkarılınca 3. madde kırmızı.
- **Denetim:** `CancelMeetingCommand` artık yeni veri yazar, yol `a`'ya geçer (pakette bilinen borçta kalıyordu). **Saat:** 4–6.

### OC-12: Ayrıntıda gündemi düzenle ve sırala

- **Bugün:** uçlar var (`API:112-126`; `CH/AgendaItemCommandHandlers.cs:64-105, 143-204`), ekranda yalnız ekle ve sil var
  (`J/form.js:303-342`).
- **Kapsam:** satırda düzenle, yukarı ve aşağı düğmesi. Yeni uç yok. Önceki toplantıdan gelen iş satırının metni değişmez.
- **Kapsam dışı:** sunan ve süre (S27). **Dosyalar:** `J/form.js`, `J/api.js`, `V/Details.cshtml`, resx.
- **Kod:** yeni yok (`MEETING_AGENDA_REORDER_MISMATCH`, `MEETING_CONCURRENCY_CONFLICT`). **Metin:** `agendaEdit`, `agendaMoveUp`,
  `agendaMoveDown`.
- **Kabul:** (1) düzenlenen ve taşınan satır yenileyince aynı; (2) başkası araya satır eklediyse 409 metni görünür ve liste
  yenilenir; (3) yönetemeyen kişide düğme yok; (4) sabotaj: 409 işlenmeyince 2. madde kırmızı.
- **Saat:** 2–4.

### Katman C: kararı istenen ilk üç iş

Bunlar kısa taslaktır; başlamadan önce ayrı dilim metni yazılır. 14, 15 ve 16 numaralı kararlar bunlar içindir.

### OC-20: Kişi başına uygunluk (kararlar 15 ve 16)

- **Kullanıcı ne görür:** tarih, saat ve kişi seçince her adın yanında tek satır: "Dolu", "Müsait değil", "Belki dolu" ya da
  "Sistemde çakışma görünmüyor". Altta bir kez: "Outlook ve Google takvimleri dahil değildir." Kaydetmeyi engellemez (§5.7).

| Kişinin durumu | Görünen |
|---|---|
| Kabul ettiği ya da düzenlediği toplantı; gizli toplantı (gizli olduğu söylenmez) | Dolu |
| Onaylı izin ("izinli" yazılmaz; veri izin modülüyle gelir) | Müsait değil |
| **Saat ayrılmış görev**, yanıtlanmamış davet (hangisi olduğu söylenmez) | Belki dolu |
| Yalnız son tarihi ya da yalnız günü olan görev; reddedilmiş ya da iptal toplantı; bitmiş görev | hiçbir şey |
| Çalışma saati dışı, hafta sonu, tatil | Çalışma saati dışı |

- **Veri hazır:** gerçek saat bloğu yalnız `PlannedStartAt` ve `PlannedDurationMinutes` (`TaskItem.cs:173-182`;
  `GetMyWorkCalendarHandler.cs:71-75`); toplantılar `CalendarMeetingReader.cs:41-63` (reddedilen ve iptal sayılmaz).
- **Yeni gereken:** başkası için yalnız kişi, durum ve zaman aralığı dönen ayrı bir okuma. Bugünkü takvim ucu yalnız kişinin
  kendisini verir (`GetMyWorkCalendarHandler.cs:17-19`) ve **genişletilmez.** Başlık, tür, düzenleyen ve neden sunucudan çıkmaz.
- **Sınır:** yalnız toplantı açabilen, yalnız forma eklediği kişiler, en çok 50 kişi ve 10 iş günü. Kademeye göre kural yok.
- **İzin:** okuma başka modülün klasöründe (§10, 4. satır). **Saat:** 8–12.

### OC-21: Uygun saat bul (karar 15)

Önümüzdeki 10 iş gününden 15 dakikalık adımla üç öneri; seçilince form dolar. "Dolu" ve "Müsait değil" atlanır; "Belki dolu" ancak
başka saat yoksa ve işaretli önerilir. Ortak saat yoksa en az çakışanı söyler. Büyük tablo yok. **Saat:** 6–10.

### OC-22: Yeni saat önerme (karar 14)

- **Kural:** davetli gün, saat ve en çok 200 karakter not yazar; süre aynı kalır. Bu bir **istektir**: saati yalnız düzenleyen
  değiştirir. "Bu saate al" düzenleme ekranını dolu açar; kaydedince OC-06 işler ve öneren "Katılacak" sayılır. Ret olursa kişiye
  haber gider.
- **Kim görür:** öneren ve düzenleyen. Kişi başına bir açık öneri. Bitmiş, iptal ve seri toplantıda kapalı; türde açılıp kapanır.
- **Kademe:** ast yalnız sorar, üst karar verir. Okunan ürünlerde kademe kısıtı bulunamadı (`Rapor 2` §3.2).
- **Saat:** 10–16.

### OC-16: Liste sütunları ve süzgeçleri

- **Bugün:** durum, yanıt ve tutanak süzgeci yok (`J/index.js:67-79`; `V/_Filter.cshtml:12-51`); satırda yer, yanıt ve tutanak
  durumu yok (`P/MeetingModels.cs:203-219`). Düzenle düğmesi OC-02'de çözüldü.
- **Kapsam:** "yanıtım", tutanak durumu, süre, yer ya da çevrimiçi rozeti; durum, yanıtım ve tutanak süzgeçleri.
  Süzgeç takvim görünümünde de aynı çalışır (tek kural `matchesFilters`).
- **Kapsam dışı:** sunucu taraflı sayfalama; toplu işlem.
- **Dosyalar:** `P/MeetingModels.cs`, `QH/MeetingQueryHandlers.cs`, `J/index.js`, `J/calendar.js`, `V/_Filter.cshtml`,
  `V/_DataTable.cshtml`, resx. **Kod:** yeni yok. **Metin:** `colMyResponse`, `colMinutes`, `filterStatus`, `minutesNone`.
- **Kabul:** (1) aynı süzgeç liste ve takvimde aynı toplantıları verir; (2) OC-02'nin liste düğmesi testi yeşil kalır; (3) 200 satırda
  sorgu sayısı satır başına artmaz; (4) liste standardı denetimindeki sapmalar sahibe listelenir, izinsiz düzeltilmez;
  (5) sabotaj: süzgeç kuralı takvimden çıkarılınca 1. madde kırmızı.
- **Saat:** 4–6.

### OC-15: Ayrıntıda yoklama, iş sahibi ve tarihi

- **Bugün:** yoklama sunucudan geliyor (`P/MeetingModels.cs:247-256`), ayrıntıda gösterilmiyor (`J/form.js:282-301`). Bağlı iş
  yalnız başlık ve bağlantı taşıyor (`P/MeetingModels.cs:283-287`; `QH/MeetingQueryHandlers.cs:270-279`).
- **Kapsam:** katılımcı satırında yoklama; bağlı işte sorumlu, bitiş tarihi, durum, gecikme ve hangi karardan geldiği. Ayrıntıda
  süre ve saat dilimi adı.
- **Kapsam dışı:** işin buradan güncellenmesi; geçmiş kartı.
- **Dosyalar:** `QH/MeetingQueryHandlers.cs`, `P/MeetingModels.cs`, `V/Details.cshtml`, `J/form.js`, resx.
- **Kural:** iş alanları yalnız işi görebilene verilir; karar MOD-0024'ün `ITaskReadAccessPolicy.ReadableTaskIdsAsync` kuralından
  alınır. Göremeyene bugünkü davranış sürer. **Kod:** yeni yok. **Metin:** `taskAssignee`, `taskDue`, `taskOverdue`,
  `taskSourceDecision`.
- **Kabul:** (1) yayımdan sonra herkesin yoklaması ayrıntıda; (2) işi göremeyen kişinin **cevabında** sorumlu ve tarih yok;
  (3) 50 işte sorgu sayısı iş başına artmaz; (4) sabotaj: görme kuralı kaldırılınca 2. madde kırmızı.
- **Saat:** 3–5.

### OC-17: Raporda adlar ve katılım oranı

- **Bugün:** oran yanıttan hesaplanıyor (§3 ek hatalar); iş ve karar satırları kişi kimliği taşıyor, ad taşımıyor
  (`P/MeetingReportModels.cs:79-84, 103-113`).
- **Kapsam (öneri):** "Katılım oranı" = yayımlı tutanakta "Katıldı" ÷ yoklaması yazılmış kişi. Bugünkü hesap
  "Yanıt oranı" adıyla ayrı kalır. İş sorumlusunun ve karar verenin adı ekranda ve dışa aktarmada görünür.
- **Kapsam dışı:** tutanağı eksik toplantılar ve iptal sayısı (sonra).
- **Dosyalar:** `QH/MeetingReportQueryHandlers.cs`, `P/MeetingReportModels.cs`, `V/Report/*`, `J/Report/*`, resx.
- **Kural:** yoklaması olmayan toplantı orana girmez; hiç yoksa oran boştur, sıfır değil. S28-P4'ün maskesi adlara da uygulanır.
- **Kod:** yeni yok. **Metin:** `attendanceRate`, `responseRate`, `assignee`, `decidedBy`.
- **Kabul:** (1) 4 kişiden 3'ü katıldı ise %75; reddeden katılmış sayılmaz; (2) maskeli satırda ad yok; (3) ekran ile dışa aktarma
  aynı; (4) sabotaj: hesap yanıta dönünce 1. madde kırmızı.
- **Saat:** 3–4.

---

## 7. Yürürlükteki dilimlerle ilişki

| Paket dilimi | Katman | İlişki |
|---|---|---|
| S28 | A | **Aynen**, ilk sırada. Üstüne OC-01 (katılımcı ve `read-all` satırları) ve B'de OC-19 (iptal edilmiş kaydın tekrarı) gelir |
| S14 | B | **Aynen** |
| S25 | B | **Bölündü** (A, B, C). Kapsam aynı; tür değişince davranışı karar 12'ye uyar |
| S17 | B | **Bölündü** (A, B). Kapsam aynı |
| S16 | C | Aynen; `AddMeetingAttendees` işleme alınırken OC-04'ün posta adımı işlemin **dışında** kalır |
| S15 | C | Aynen; ardından tek toplantıda gizlilik (karar 6) yeni ek. `UpdateMeeting`'in yol `a` geçişi S25-A'da yapılmış olur |
| S13, S26, S27, S18–S23 | C | Aynen. S22'nin süre hesabı OC-09'un süre alanını kullanır |
| S24 | daha ileride | Aynen |
| OC-01, 02, 03, 04, 06, 10a, 11a, 13, 14a | A | **Yeni**; paket revizyonu ve onay ister |
| OC-07, 09, 10, 11, 12, 14b, 18, 19 | B | **Yeni** |
| OC-15, 16, 17, 20, 21, 22 | C | **Yeni** |

İlk sürümdeki OC-05 artık OC-02'nin, OC-08 artık OC-04'ün içindedir.

## 8. Metinler (7 dil)

Hata kodu ve ortak metinlerin taslağı. Fransızca, İspanyolca, Çince, Arapça ve Rusça ana dil denetiminden geçmedi. Burada
olmayan düğme ve sütun adları kendi diliminde 7 dilde yazılır.

| Anahtar | tr | en | fr | es |
|---|---|---|---|---|
| errorManageNotAllowed | Bu toplantıyı yalnız düzenleyen ya da yetkili yönetici değiştirebilir. | Only the organizer or an authorized manager can change this meeting. | Seul l'organisateur ou un responsable autorisé peut modifier cette réunion. | Solo el organizador o un responsable autorizado puede cambiar esta reunión. |
| errorResponseClosed | Toplantı bitti; yanıt değiştirilemez. | The meeting has ended; responses are closed. | La réunion est terminée ; les réponses sont closes. | La reunión ha terminado; las respuestas están cerradas. |
| errorMinutesNotStarted | Toplantı başlamadan tutanak yayımlanamaz. Taslak kaydedildi. | Minutes cannot be published before the meeting starts. The draft is saved. | Le compte rendu ne peut pas être publié avant le début. Le brouillon est enregistré. | El acta no puede publicarse antes del inicio. El borrador está guardado. |
| errorMinutesEmpty | Tutanak boş: en az bir karar ya da yoklama girin. | The minutes are empty: enter at least one decision or attendance mark. | Le compte rendu est vide : saisissez au moins une décision ou une présence. | El acta está vacía: indique al menos una decisión o una asistencia. |
| errorDecisionReferenceInvalid | Karar eşleşmedi. Sayfayı yenileyip tekrar deneyin. | A decision did not match. Reload and try again. | Une décision ne correspond pas. Rechargez et réessayez. | Una decisión no coincide. Recargue e inténtelo de nuevo. |
| errorOnlineUrlInvalid | Bağlantı https ile başlamalı ve Google Meet, Teams ya da Zoom adresi olmalı. | The link must start with https and be a Google Meet, Teams or Zoom address. | Le lien doit commencer par https et être une adresse Google Meet, Teams ou Zoom. | El enlace debe empezar por https y ser una dirección de Google Meet, Teams o Zoom. |
| pastDateWarning | Bu toplantı bitmiş görünüyor. Kaydedilir ama kimseye davet gitmez. | This meeting has already ended. It is saved but no invitation is sent. | Cette réunion est déjà terminée. Elle est enregistrée sans invitation. | Esta reunión ya terminó. Se guarda sin enviar invitación. |
| correctDecisionRequired | Karar boş bırakılamaz ve düzeltmede silinemez. | A decision cannot be left empty or removed in a correction. | Une décision ne peut être ni vide ni supprimée lors d'une correction. | Una decisión no puede quedar vacía ni eliminarse en una corrección. |
| responsesWillReset | Saat değişti: {0} kişiye yeniden sorulacak. | Time changed: {0} people will be asked again. | Horaire modifié : {0} personnes seront à nouveau sollicitées. | Horario cambiado: se volverá a preguntar a {0} personas. |
| attendeesSkipped | Eklenemeyenler: {0} | Not added: {0} | Non ajoutés : {0} | No añadidos: {0} |
| inviteMailFailed | Kaydedildi ama davet postası gönderilemedi. | Saved, but the invitation e-mail was not sent. | Enregistré, mais l'invitation n'a pas été envoyée. | Guardado, pero no se envió la invitación. |
| inviteNoAddress | E-posta adresi bulunamadı, davet gitmedi: {0} | No e-mail address found, invitation not sent: {0} | Adresse e-mail introuvable, invitation non envoyée : {0} | No se encontró la dirección de correo; invitación no enviada: {0} |
| pastDateSavedNoInvite | Kaydedildi. Davet gönderilmedi (toplantı bitmiş). | Saved. No invitation was sent (the meeting has ended). | Enregistré. Aucune invitation envoyée (la réunion est terminée). | Guardado. No se envió invitación (la reunión ha terminado). |
| responseAccept | Katılacağım | I will attend | Je participerai | Asistiré |
| responseDecline | Katılamayacağım | I cannot attend | Je ne peux pas participer | No podré asistir |
| openMeet | Google Meet'i aç | Open Google Meet | Ouvrir Google Meet | Abrir Google Meet |
| openMeetHelp | Meet'te ileri bir tarih için toplantı oluşturun, bağlantıyı kopyalayıp Yer kutusuna yapıştırın. | In Meet, create a meeting for later, then copy the link and paste it into Location. | Dans Meet, créez une réunion pour plus tard, puis copiez le lien et collez-le dans Lieu. | En Meet, cree una reunión para más tarde, copie el enlace y péguelo en Ubicación. |
| meetingAlreadyExists | Aynı başlık ve saatle bir toplantı zaten var. Yeni toplantı açılmadı, yeni davet gitmedi. Kişi eklemek için onu açın; yenisi için başlığı ya da saati değiştirin. | A meeting with the same title and time already exists. No new meeting was created and no new invitation was sent. Open it to add people, or change the title or time for a new one. | Une réunion avec le même titre et le même horaire existe déjà. Aucune nouvelle réunion ni invitation. Ouvrez-la pour ajouter des personnes, ou modifiez le titre ou l'horaire. | Ya existe una reunión con el mismo título y hora. No se creó otra ni se envió una nueva invitación. Ábrala para añadir personas o cambie el título o la hora. |
| openExistingMeeting | Var olan toplantıyı aç | Open the existing meeting | Ouvrir la réunion existante | Abrir la reunión existente |
| followUpAttendeesCarried | Bu toplantının katılımcıları devam toplantısına da davet edilir. | This meeting's attendees are also invited to the follow-up. | Les participants de cette réunion sont aussi invités à la réunion de suivi. | Los asistentes de esta reunión también son invitados a la de seguimiento. |
| errorDecisionTextMissing | Karar vereni seçili ama metni boş bir karar var. Metni yazın ya da satırı silin. | A decision has a decider but no text. Write the text or remove the row. | Une décision a un décideur mais pas de texte. Saisissez le texte ou supprimez la ligne. | Una decisión tiene responsable pero no texto. Escriba el texto o elimine la fila. |
| correctNothingChanged | Hiçbir şey değişmedi; yeni sürüm oluşturulmadı. | Nothing changed; no new version was created. | Aucun changement ; aucune nouvelle version créée. | No hubo cambios; no se creó una nueva versión. |
| ActionVerb_ManageAll | Tümünü yönet | Manage all | Tout gérer | Gestionar todo |

| Anahtar | zh | ar | ru |
|---|---|---|---|
| errorManageNotAllowed | 只有组织者或获授权的管理者可以更改此会议。 | لا يمكن تغيير هذا الاجتماع إلا للمنظم أو لمدير مخوّل. | Изменить совещание может только организатор или уполномоченный руководитель. |
| errorResponseClosed | 会议已结束，无法再更改回复。 | انتهى الاجتماع؛ لم يعد بالإمكان تغيير الرد. | Совещание завершено; ответ изменить нельзя. |
| errorMinutesNotStarted | 会议开始前不能发布纪要。草稿已保存。 | لا يمكن نشر المحضر قبل بدء الاجتماع. حُفظت المسودة. | Протокол нельзя опубликовать до начала совещания. Черновик сохранён. |
| errorMinutesEmpty | 纪要为空：请至少填写一项决定或出席情况。 | المحضر فارغ: أدخل قرارًا واحدًا أو حضورًا واحدًا على الأقل. | Протокол пуст: укажите хотя бы одно решение или отметку о присутствии. |
| errorDecisionReferenceInvalid | 决定不匹配。请刷新后重试。 | لم يتطابق أحد القرارات. أعد التحميل وحاول مجددًا. | Решение не найдено. Обновите страницу и повторите. |
| errorOnlineUrlInvalid | 链接必须以 https 开头，并且是 Google Meet、Teams 或 Zoom 地址。 | يجب أن يبدأ الرابط بـ https وأن يكون عنوان Google Meet أو Teams أو Zoom. | Ссылка должна начинаться с https и вести на Google Meet, Teams или Zoom. |
| pastDateWarning | 该会议已结束。会保存，但不发送邀请。 | انتهى هذا الاجتماع بالفعل. سيُحفظ دون إرسال دعوة. | Это совещание уже завершилось. Оно сохранится без приглашений. |
| correctDecisionRequired | 更正时决定不能留空或删除。 | لا يمكن ترك القرار فارغًا أو حذفه عند التصحيح. | При исправлении решение нельзя оставить пустым или удалить. |
| responsesWillReset | 时间已更改：将重新询问 {0} 人。 | تغيّر الوقت: سيُطلب الرد مجددًا من {0}. | Время изменено: повторный запрос получат {0} чел. |
| attendeesSkipped | 未添加：{0} | لم تتم إضافتهم: {0} | Не добавлены: {0} |
| inviteMailFailed | 已保存，但邀请邮件未发送。 | تم الحفظ، لكن لم تُرسل رسالة الدعوة. | Сохранено, но приглашение не отправлено. |
| inviteNoAddress | 未找到电子邮件地址，未发送邀请：{0} | لم يُعثر على عنوان بريد إلكتروني ولم تُرسل الدعوة: {0} | Адрес эл. почты не найден, приглашение не отправлено: {0} |
| pastDateSavedNoInvite | 已保存。未发送邀请（会议已结束）。 | تم الحفظ. لم تُرسل دعوة (انتهى الاجتماع). | Сохранено. Приглашение не отправлено (совещание завершилось). |
| responseAccept | 我会参加 | سأحضر | Я буду участвовать |
| responseDecline | 我无法参加 | لا أستطيع الحضور | Я не смогу участвовать |
| openMeet | 打开 Google Meet | فتح Google Meet | Открыть Google Meet |
| openMeetHelp | 在 Meet 中创建稍后使用的会议，然后复制链接并粘贴到“地点”。 | أنشئ في Meet اجتماعًا لوقت لاحق، ثم انسخ الرابط والصقه في خانة الموقع. | Создайте в Meet встречу на будущее, скопируйте ссылку и вставьте её в поле «Место». |
| meetingAlreadyExists | 已存在标题和时间相同的会议。未创建新会议，也未发送新邀请。要添加人员请打开该会议；要新建请更改标题或时间。 | يوجد بالفعل اجتماع بالعنوان والوقت نفسيهما. لم يُنشأ اجتماع جديد ولم تُرسل دعوة جديدة. افتحه لإضافة أشخاص، أو غيّر العنوان أو الوقت لاجتماع جديد. | Совещание с таким же названием и временем уже есть. Новое не создано, новые приглашения не отправлены. Откройте его, чтобы добавить людей, или измените название либо время. |
| openExistingMeeting | 打开已有会议 | فتح الاجتماع الموجود | Открыть существующее совещание |
| followUpAttendeesCarried | 本次会议的参与者也会被邀请参加后续会议。 | يُدعى المشاركون في هذا الاجتماع إلى اجتماع المتابعة أيضًا. | Участники этого совещания также приглашаются на следующее. |
| errorDecisionTextMissing | 有一项决定已选择决策人但没有内容。请填写内容或删除该行。 | يوجد قرار له متخذ قرار دون نص. اكتب النص أو احذف السطر. | У решения указан ответственный, но нет текста. Введите текст или удалите строку. |
| correctNothingChanged | 没有任何更改；未创建新版本。 | لم يتغير شيء؛ لم يُنشأ إصدار جديد. | Ничего не изменено; новая версия не создана. |
| ActionVerb_ManageAll | 管理全部 | إدارة الكل | Управлять всеми |

`errorMinutesNotStarted` metnindeki "Taslak kaydedildi" yalnız kayıt gerçekten olduysa gösterilir.

---

## 9. Onaylı kurallarla çelişkiler

Hiçbiri kendiliğinden çözülmüş sayılmaz. Paket revizyonu ve sahip onayı olmadan uygulanmaz.

| No | Onaylı kural | Bu taslak | Katman | Ne gerekir |
|---|---|---|---|---|
| 1 | R1-D15 ve S28-8: gören ve anahtarı olan katılımcı ve `read-all` sahibi değiştirebilir (`Paket` 1375, 4176) | Karar 1: değiştiremez | A | R1-D15'e "yönetme" kuralı; S28-8 beklentileri |
| 2 | R1-D11: yeni yetki anahtarı yok (`Paket` 1371) | Karar 1: bir yeni anahtar | A | R1-D11 ve §14 |
| 3 | R1-D12: yazdığı değişen komut aynı dilimde denetim yoluna geçer | OC-06 bunu S25-A'ya erteler | A | Bir erteleme cümlesi (§5.1) |
| 4 | S28-10: tekrar gönderimde aynı cevap, kayıt iptal edilmiş olsa da | OC-19: iptal edilmiş ya da değişmiş kayıt yerine yenisi açılır | B | S28-10'un o cümlesi |
| 5 | S5 / K5: yanıt planlı toplantıda hep verilir, saat değişince kalır | OC-02 bitişte kapatır, OC-06 sıfırlar | A | K5 metni |
| 6 | S6 / K4: yayımda başlangıç ve boşluk kuralı yok | Karar 13; OC-13 boş tutanağı reddeder | A | §13'e yeni ret satırı |
| 7 | §24.7 sırası: S28, S13, S14, S25, S15, S16, S17 | S13, S15 ve S16 10 Ocak sonrasına kayar | hepsi | Sıra onayı |
| 8 | Yönetici kararı §5.7: "five software items before the list loads" (`Paket` 1292) | Karar 4: A'da 4–6 tür elle girilir, beşi de henüz yok. Metin listenin yüklenmesinden söz ediyor, elle girişi anmıyor | A | **A'nın başlama şartı:** kuralın elle girilen türleri kapsamadığının teyidi (soru 1) |
| 9 | S25-1: tür değişince form önce sorar | Karar 12: sormaz | B | S25-1 metni |
| 10 | §24.2: posta metni kapsam dışı; §4: `Location` yer ya da bağlantıdır | OC-07, OC-10 | B | §24.2 ve §4 |
| 11 | §25: `UpdateMeeting` yol `a`'ya S15'te geçer; `CancelMeeting` borçta kalır | S25-A ve OC-07 öne alır | B | §25 satırları |
| 12 | §24.2 ve §16 K5: tutanak e-postası yok; "belki" ve saat önerme yok | Karar 8, 14 | C | Yeni kapsam onayı |
| 13 | §23.3: oran yanıt ya da yoklamadan türetilir (`Paket` 878) | OC-17: yalnız yoklamadan | C | §23.3 |
| 14 | §24.2: Google Meet bütünleştirmesi kapsam dışı (`Paket` 1343) | OC-10a: Meet'i açan sabit bağlantı ve tıklanır "Yer" | A | §24.2'ye "sabit bağlantı bütünleştirme sayılmaz" cümlesi |
| 15 | Kodun yorumu: `RSVP=TRUE` her zaman, "pack's own contract" (`P/Services/MeetingIcsBuilder.cs:95-97`). Pakette böyle bir kural bulunamadı; yalnız bugünkü satırı anlatan 3768 var | OC-06: yalnız yer değişince yanıt vermiş kişide `FALSE` | A | Kuralın pakete yazılması |
| 16 | Kişi arama ucu yalnız `create` ister (`API:253-257`) | OC-04: `update` sahibi de arar | A | Kişi rehberine erişimin genişlemesine onay |
| 17 | S28-8: "no screen sends this request (the dialog sends no attendees)" gerekçesi (`Paket` 4299-4301) | OC-11a: pencere kişi gönderir. Davranış değişmez: gönderilen herkes kaynağın katılımcısıdır, o satırın anlattığı kişi (taraf olmayan) listede olmaz | A | Gerekçe cümlesinin düzeltilmesi |

**Prototiple farklar:** prototip geçmişi başlangıca göre ölçüyor, karar 3 bitişe göre. Yetkili saati değiştirince prototip
düzenleyenin yanıtını da sıfırlıyor, bu taslak koruyor. Başlamamış tutanakta prototip yalnız uyarıyor, karar 13 engelliyor.
Prototip "O gün izinli" yazıyor, karar 15 "Müsait değil" diyor.

---

## 10. Başka modüllerde gereken izinler (XMC-001)

| No | Yer | Neden | Dilim | Katman | Ne isteniyor |
|---|---|---|---|---|---|
| 1 | Ortak posta şablonları (`Seed`), bildirim modülü | Eski saat, iptal nedeni | OC-07 | B | Toplantı şablonlarına yazma izni |
| 2 | Ortak kütüphane `CentralAuditPlatformValues.cs` | Denetim başlığı | S25-A | B | Bir satır (Q23) |
| 3 | Yetki (MOD-0018), rol ekranı: `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml` ve `RoleAssignmentsIndex` resx (7 dil) | Yeni `manage-all` yetkisinin adı; hangi rollerde olacağı | OC-01 | A | **Yazma izni:** sözlüğe bir satır, 7 dilde birer metin. Ayrıca rol ataması; Admin'in de elle alması istenirse bir satır kod |
| 4 | Görev takvimi ve çalışma saatleri | Başkasının uygunluğu | OC-20 | C | Yeni, yalnız durum dönen okuma |
| 5 | Çalışma saatleri (`IWorkingHoursProvider`) | Kiracı saat dilimi | OC-03 | A | Değişiklik yok, yalnız okuma |
| 6 | Görevler (MOD-0024) | İş sahibini görme kuralı | OC-15 | C | Değişiklik yok, yalnız okuma |
| 7 | Canlı ortam | Özet posta için arka plan işleri (BL-536) | C | C | Ayar kararı |
| 8 | Google ya da Microsoft yönetici hesabı | Bağlantı üretimi | C | C | Yöneticinin tek seferlik kurulumu |
| 9 | Zaman çizelgesi (MOD-0280): `TimeEntry/TimesheetNotificationHttpMongoTests.cs` | "Başlamamış" kuralı bir testini kırar | OC-13 | A | **Test dosyasına yazma izni:** yayımdan önce test saatini toplantı gününe almak; ürün kodu değişmez |

**A katmanı başka modülde yalnız 3. satırdaki rol ekranı sözlüğüne ve 9. satırdaki tek teste yazar;** izinler gelmeden OC-01 ve
OC-13 bitmez. Başka modülün servis koduna
yazmaz. `ocelot.json` değişmez.

---

## 11. Prototipteki alanlar: nerede girilir, nerede görünür

Dilimin katmanı §4'tedir. "Etiket": 1 = 10 Ocak'ta var, 2 = hemen sonra, 3 = daha ileride. "Bugün var" kodda bulunan demektir.

| Alan | Etiket | Nerede girilir | Nerede görünür | Dilim | Eksik ya da not |
|---|---|---|---|---|---|
| Tür | 1 | Form | Form, liste, ayrıntı, posta, rapor | bugün var | — |
| Başlık | 1 | Form | Her yerde | bugün var | Değişince haber gitmez (sonra) |
| Tarih ve başlangıç | 1 | Form | Liste, takvim, ayrıntı, posta, rapor | OC-03, OC-09 | Süre B'de; o güne dek bitiş elle girilir |
| Süre | 1 | Form | Form, liste, ayrıntı | OC-09, OC-15, OC-16 | Takvimde bitişle görünür |
| Saat dilimi | 1 | Kiracı ayarı | Form, ayrıntı, posta | OC-03, OC-09, OC-15 | **Eksik:** kişinin kendi dilimi hiçbir yerde girilmiyor; prototipteki "Londra'daki katılımcı" satırı yapılamaz |
| Katılımcılar | 1 | Form, ayrıntı | Ayrıntı, takvim dosyası, rapor sayısı | OC-04, OC-09 | Listede kişi sayısı görünmüyor |
| Davet edilemez nedeni | 1 | Sunucu üretir | Form, ayrıntı | OC-04 | — |
| Yer | 1 | Form | Ayrıntı, posta, takvim dosyası; liste C'de | OC-10a, OC-16 | A'da içindeki izinli bağlantı ayrıntıda tıklanır |
| Çevrimiçi bağlantı | 1 | Form | Ayrıntı, liste rozeti, posta, takvim dosyası | OC-10 | Ayrı alan B'de; A'da "Yer"e yazılır. Prototipteki kendiliğinden üretim C'de. Görev Merkezi davet kartında yok |
| Gündem satırı | 1 | Form, ayrıntı | Form, ayrıntı, tutanak | S25-C, OC-12, S17-B | Postada yok (sonra) |
| Açıklama | 1 | Form | Ayrıntı | bugün var | Postada yok (sonra) |
| Önceki toplantı | 1 | Form, devam penceresi | Ayrıntı | OC-11a, OC-11 | A'da kişiler taşınır; yer ve açıklama B'de |
| Taşınacak açık işler | 1 | — | Gündem, bağlı işler | bugün var | Hepsi taşınır; seçim C'de |
| Geçmiş tarih uyarısı | 1 | — | Form, kayıt bildirimi | OC-04 | — |
| Kime haber gidecek özeti | 1 | — | Form | OC-06, OC-09 | — |
| Yanıtım | 1 | Ayrıntı, takvim, Görev Merkezi | Ayrıntı, liste, takvim | OC-02, OC-16 | Yanıtın ne zaman verildiği saklanmıyor |
| Durum | 1 | İşlemler üretir | Liste, ayrıntı | bugün var; süzgeç OC-16 | — |
| Düzenleyen | 1 | Oluşturan; devir penceresi | Liste, ayrıntı, posta, rapor | bugün var | — |
| İptal nedeni | 1 | İptal penceresi | Ayrıntı, posta | OC-07 | OC-07 çıkarsa postada yok |
| İptal eden ve zamanı | 1 | Sunucu yazar | Ayrıntı, posta | OC-07 | Eski kayıtlarda boş |
| Eski ve yeni saat | 1 | — | Değişiklik postası | OC-07 | OC-07 çıkarsa yalnız yeni saat |
| E-posta ulaşmadı | 1 | Sunucu yazar | Ayrıntı | bugün var | — |
| Bağlı iş: başlık | 1 | İş penceresi | Ayrıntı, rapor | bugün var | — |
| Bağlı iş: sorumlu, tarih, durum | 1 | İş penceresi, Görevler | Ayrıntı, rapor | OC-15, OC-17 | — |
| Madde notu ve sonucu | 1 | Tutanak | Tutanak, sürümler | S17-A, S17-B | **Eksik:** ayrıntı ve raporda görünmüyor |
| Karar metni | 1 | Tutanak | Tutanak, rapor | bugün var | Ayrıntıdaki tutanak kartı yalnız duruma ve bağlantıya gider |
| Karar veren | 1 | Tutanak | Tutanak, rapor | OC-17 | — |
| Yoklama | 1 | Tutanak | Tutanak, ayrıntı, rapor oranı | OC-15, OC-17 | — |
| Seçilmeyenlere "Katıldı" yaz | 1 | Tutanak | Tutanak | dilimi yok | C'ye kaldı |
| Düzeltme nedeni | 1 | Düzeltme kipi | Sürüm geçmişi | OC-14a | — |
| Sürüm listesi | 1 | — | Tutanak | bugün var | Eski sürümün içeriği açılmıyor (2) |
| Tür: ad, gündem satırları, iş türü | 1 | Tür ekranı | Tür ekranı, form | bugün var | — |
| Tür: zorunlu yoklama | 1 | Tür ekranı | Tür ekranı, tutanak | S14, S16 | 10 Ocak'ta etkisiz; öyle yazar |
| Tür: kalite kaydı, e-imza | 1 | Tür ekranı | Tür, ayrıntı, tutanak | S14 | Etkisiz; öyle yazar |
| Rapor: sayılar, oran, geciken iş | 1 | Dönem süzgeci | Rapor, dışa aktarma | OC-17 | — |
| Toplantıya özel gizlilik | 2 | Form (S15'ten sonra) | Ayrıntı | S15 eki | Karar 6 |
| Tüm toplantıları yönet yetkisi | — | Rol ekranı | Düğmeler | OC-01 | Prototipte tek "tüm toplantılar" yetkisi var |
| 15 dakika uyarısı | 1 | — | Kişinin takvimi | OC-03 | Takvim dosyasını almayan görmez |
| Ana ve alt tür, gizli, pasif, açıklama | 2 | Tür ekranı | Form, liste | S15, S19, S20 | Pasif tür hiçbir dilimde yok; eklenmeli |
| Türden başlık, süre, yer, kişi | 2 | Tür ekranı | Form | S19, S22 | — |
| İsteğe bağlı katılımcı, sunan, madde süresi | 2 | Form | Ayrıntı, tutanak | S27 | — |
| Tekrar | 2 | Form | Liste, ayrıntı | S21, S23 | — |
| Hazırlık işleri | 2 | Form | Ayrıntı | S26 | — |
| Zorunlu gündem maddesi | 2 | Tür ekranı | Form, tutanak | S18 | — |
| Dışarıdan katılanlar (yalnız ad) | 2 | Tutanak | Tutanak, sürüm | dilimi yok | Karar 10; yeni dilim ister |
| Ekler | 2 | Form, ayrıntı | Ayrıntı | dilimi yok | Yeni dilim ister |
| Başkası adına açma | 2 | Form | Ayrıntı | dilimi yok | — |
| Devir notu, önceki düzenleyen, geçmiş kartı | 2 | Devir penceresi | Ayrıntı | dilimi yok | Önceki düzenleyen saklanıyor (`Meeting.cs:52`), gösterilmiyor |
| Ret notu ve düzenleyene ret haberi | 2 | Yanıt çubuğu | Ayrıntı, posta | dilimi yok | — |
| Çakışma ve izin uyarısı | 2 | — | Form | OC-20, OC-21 | §5.7: yalnız uyarı |
| Başka saat önerisi | 3 | Yanıt çubuğu | Düzenleyenin ayrıntısı | OC-22 | Prototipte "daha ileride"; karar 14 ile öne geldi |
| Tutanak yayımlandı haberi | 2 | Yayım | Posta | dilimi yok | Karar 8 |
| Belki, dış kişi kaydı, PDF | 3 | — | — | dilimi yok | — |

**Prototipte olmayan ama eksik olan:** toplantının görünen numarası (RCS-001) hiçbir yerde yok; paket ön eki sonraya bıraktı
(`Paket` Q12). Taslak tutanak bugün toplantıyı gören herkese açık (`QH/MeetingQueryHandlers.cs:361-383`); prototip yalnız
düzenleyene ve yöneticiye gösteriyor.

---

## 12. Açık sorular

**Sahibe kalan sorular (16 kararın dışında, en çok beş):**

| No | Soru | Öneri |
|---|---|---|
| 1 | **Başlama şartı.** Canlıya 4–6 toplantı türünü elle girebilir miyiz? "Önce beş iş biter" kuralı yalnız hazır tür listesinin yüklenmesi için miydi? | Evet, girelim. Gizlilik ya da zorunlu yoklama isteyen tür girilmez. Cevap gelmeden A başlamaz |
| 2 | Kesin kapsam, hazırlığıyla 49,5–82 saat (inceleyenle 53–86,5); 60'a sığacağı kesin değil. Süre yetmezse işler §4.1'deki sırayla insin mi? İlk inen: saat değişince yeniden sorma. En son inen: Google Meet düğmesi | Evet. Hepsi inse bile en kötü durumda 66–68,5 saat kalır. Güvenlik, davetin gitmesi ve tutanak düzeltme inmez |
| 3 | "Tüm toplantıları yönet" yetkisi kimde olsun; şirket yöneticisi rolü kendiliğinden alsın mı? | Alsın; başkasına elle verilsin. "Hepsini gör" ile birlikte verilir |
| 4 | Saat değişikliğinin denetim günlüğüne yazılması 10 Ocak'tan sonraya kalabilir mi? | Evet; bugün de yazılmıyor. "Hayır" denirse yeniden sorma (OC-06) A'dan iner |
| 5 | Şirket e-postası Google'da mı, Microsoft'ta mı; davet denemesini kim yapar? | İki kişi, biri Outlook'ta biri Gmail'de. Sistemin Meet bağlantısı üretmesi de bu cevabı bekler |

**B başlarken sorulacak:** Q23 ve Q28 (§5.2). Öneri: Q23 evet, Q28 seçenek C. A beklemez. §9'daki paket cümleleri de tek onayda,
paket revizyonuyla birlikte sunulur.

**Önerisiyle ilerlenenler:** ilk sürümdeki A1 (sekreter tutanak yazabilir) ve A4 (posta şirket saatiyle gider) taslağa işlendi. A2,
karar 1'in içine girdi. A3 (gerçek katılım oranı) OC-17 ile C'dedir. A5 (taslak tutanağı bugün toplantıyı gören herkes görüyor,
`QH/MeetingQueryHandlers.cs:361-383`) C'ye bırakıldı; öneri yazma ve yayımlama hakkı olanlarla sınırlamak, 1–2 saat.

**Rapor 1 ve 2'den ayrılan yerler:** iki rapor da kısa form, gündem ve madde notunu 10 Ocak'a koyuyordu; 60 saat sınırı yüzünden
B'dedir. Çıkarılan #38, #39 ve #40 C'dedir. Rapor 1 toplamı 76–119 saatti; A ile B birlikte 87,5–139 saattir (paket işi hariç).

**Doğrulanmayanlar:** hiçbir hata ekranda denenmedi. Outlook'un öneri kapatma satırına ve yer değişikliğine tepkisi denenmedi.
Canlıdaki tür sayısı, posta ayarı, arka plan işleri ve kiracı saat dilimi ölçülmedi. Dış ürün bilgileri iki rapordan alındı, yeniden
açılmadı. Saatler ölçüm değildir. Çeviriler ana dil denetiminden geçmedi.

---

## 13. Bağımsız incelemelerin bulguları ve cevabı

Her bulgu kodda yeniden okundu; hiçbiri ekranda denenmedi.

### 13.1 Birinci inceleme (sürüm 3)

| Bulgu | Sonuç | Yapılan ya da farkı |
|---|---|---|
| B-01 boş tutanak | **Doğru** | OC-13'e sunucu ve ekran kuralı, sabotaj. Ek ölçüm: bugün de iki tıkla oluyor (boş kaydet, yayımla); OC-13 bunu tek tıka indirecekti. Kural düzeltme ucuna da kondu |
| B-02 yanıltan "Düzeltme" | **Doğru** | OC-14a A'ya döndü; değişmeyen içerik gönderilmez |
| B-03 listede "Düzenle" | **Doğru** | OC-02'ye alındı. Küçük fark: "bugün düğme çalışıyor" yalnız `update` anahtarı olan için doğru; olmayan bugün de erişim yok sayfası görür (`V/Edit.cshtml:11`) |
| B-04 yarım devam toplantısı | **Doğru** | En küçük çözüm OC-11a; yalnız ekran değişir. Kalan sınır §1'de |
| B-05 başka modülün dosyası | **Doğru** | §10 düzeltildi. Ek ölçüm: rol ekranının testi eksik adı zaten kırmızı yapar |
| B-06 aynı dosyalar | **Doğru** | "A tek sıra yürür" yazıldı; bağ sütunu düzeltildi |
| B-07 saatler | **Kısmen katılıyorum** | "Pay yok", paket işi ayrı satır ve iniş sırası yazıldı. OC-03, OC-01, OC-10a, OC-04, OC-06 ve OC-19 üst uçlarında inceleyen yarım ile bir saat yüksek; ikisi de tahmin olduğundan yan yana duruyor |
| B-08 tür kuralı | **Doğru, bir farkla** | Başlama şartı oldu. İnceleyen kuralın aslını bulamadı; özeti `Paket` 1292'de ve "before the list loads" diyor. Metin elle girişi yasaklamıyor, ama kural bağlayıcı olduğu için teyit isteniyor |
| B-09 eksik çelişkiler | **Üçü doğru, biri kısmen** | §9'a 14, 15, 16. satırlar; liste sapması B-03'le kalktı. `RSVP` için fark: testler yalnız davet ve iptali sabitliyor, pakette yazılı kural bulunamadı; onay yine isteniyor |
| B-10 hazır öznitelik | **Doğru** | OC-04'te adıyla yazıldı |
| B-11 yardım metni | **Doğru** | §5 madde 7 ve OC-10a düzeltildi |
| B-12 bozulan test | **Doğru, daha geniş** | Aynı test boş taslak da yayımlıyor. Sürüm 4'ün listesi de eksikti; tam liste OC-13'te (Y-03) |
| OC-19 "tam sessiz değil" | **Doğru, bir farkla** | §3 düzeltildi. İptal rozeti görünür; saati değişmiş kayıtta işaret yoktur. Sürüm 4'ün uyarısı bunu yalnız formda kapatıyordu; §5.3 devam penceresini de kapatır |

### 13.2 İkinci inceleme (sürüm 4)

| Bulgu | Sonuç | Yapılan ya da farkı |
|---|---|---|
| Y-01 iptal edilmiş devam "planlandı" denir | **Doğru; sürüm 4 yanlıştı** | `Paket` 4397-4405 yeniden okundu. Pencere 201 dışında "planlandı" demez (OC-11a, §5.3); OC-19 tablosu düzeltildi |
| Y-02 aynı bilgiler, farklı kişiler | **Doğru** | Karşılaştırma bırakıldı; 200 yeter. Kırpılmış başlık ve saat yazımı sorunu da kalkar. Ek bulgu: posta hatasını da hiçbir ekran söylemiyordu, kurala girdi |
| Y-03 kırılan testler | **Doğru, liste yine eksikti** | Dört değil **beş** test (`:170` de kırılır). İncelemenin doğrulayamadığı zaman çizelgesi dosyasında bir test (`T3_06`) kırılır; başka modülün dosyası, izin istendi. Üç dosyada toplam **12 test** |
| Y-04 iniş etkileri | **Doğru** | 1., 2. ve 4. satır tamamlandı. "Başlamamış" ayrı ve daha geç iner; metinsiz karar kuralı hiç inmez |
| Y-05 paket işi | **Doğru** | Paket işi dahil toplam yazıldı (bu sürümde 49,5–82 / 53–86,5); "sığmıyor" dendi; soru 2 bu sayılarla soruluyor |
| Y-06 OC-11a ekleri | **Doğru** | §9'a 17. satır; 1. kabul maddesi yanıtları ve posta sayısını ölçüyor; "Katılmayacak" diyenin çağrılması yazıldı |
| Y-07 boş taslağı kaydetmek | **Doğru** | Var olan taslak boşaltılabilir; engel yalnız hiç taslak yokken ve yayımda |

### 13.3 Fark incelemesi (sürüm 5)

| Bulgu | Sonuç | Yapılan |
|---|---|---|
| Z-01 üç şart tutarken davet gitmemiş olabilir | **Doğru** | "Açıldı" ve "davet gitti" ayrıldı; adresi bulunamayan adıyla, bitmiş toplantı kendi cümlesiyle söylenir (§5.3). `Mailer` OC-04'e girdi; OC-04 yarım ile bir saat arttı |
| Z-02 iki eksik yol | **Doğru** | Görev Merkezi ve düzenleyeni değiştirme §5.3 tablosunda ve §1'in bilinen sınırlarında |
| Z-03 Düzenle sayfası | **Doğru** | `V/Edit.cshtml` listede; 12. kabul maddesi |
| Z-04 soru 2'nin sayısı | **Doğru** | İki tahmin birlikte yazıldı; yeni toplamlarla 66–68,5 |
