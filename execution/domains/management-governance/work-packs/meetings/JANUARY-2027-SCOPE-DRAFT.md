# Toplantılar (MOD-0357): 10 Ocak 2027 kapsamı

> **Taslak, onaysız, pakete sonra işlenecek.** Bu dosya module pack değildir. Kod, commit ya da dağıtım izni vermez.
> Yürürlükteki paket `execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md`
> değişmedi (sha256 `ee542bf99478a171661f8260b4ed56444c0b384354b714ba52ef703495ee3d57`). Çelişkide paket kazanır.

| Bilgi | Değer |
|---|---|
| Hazırlandığı gün | 2026-12-24 |
| Okunan kod | HEAD `c6d81b2650ca0bd6d6b3f0ad6ae7088b97a2422e`; `services` ve `frontend` raporun ölçtüğü `e41ae110e` ile aynı |
| Nasıl ölçüldü | Yalnız kod okundu. Ekran, servis ve test çalıştırılmadı; canlı bakılmadı |
| Kimlikler | `OC-nn` geçici etikettir. Kalıcı S numarası (S29 ve sonrası) taslak pakete işlenirken verilir |
| Saatler | Kaba tahmin: kod, test, 7 dil ve bağımsız inceleme dahil ajan saati |

**Yol kısaltmaları.** `P` = `services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings` ·
`CH` = `P/Handlers/CommandHandlers` · `QH` = `P/Handlers/QueryHandlers` ·
`API` = `services/Diten.Platform/src/Diten.Platform.API/Controllers/MeetingsController.cs` ·
`Mailer` = `services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/MeetingInviteMailer.cs` ·
`Seed` = `services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Configurations/NotificationTemplateSeed.cs` ·
`J` = `frontend/Diten.Web/wwwroot/assets/js/Meetings` · `V` = `frontend/Diten.Web/Views/Meetings` ·
`Paket` = yürürlükteki paket · `Rapor` = `docs/records/audits/2026-12/mod-0357-benchmark-01/REPORT.md`.

---

## 1. Ne çıkıyor

**Hedef:** Kullanıcı bir dakikada toplantı açar, herkese doğru saatle haber gider, toplantıda not ve karar yazılır, iş
sahibine düşer (`Rapor` §6).

| Ne zaman | Ne var |
|---|---|
| **10 Ocak'ta** | S28 güvenlik; değiştirme hakkı ve düğmeler; doğru saatli davet; sonradan eklenene davet; ayrıntıda yanıt; saat değişince yeniden sorma; geçmiş tarih uyarısı; süreli kısa form; çevrimiçi bağlantı; devam toplantısına kişilerin taşınması; formda gündem; tutanakta kaydet-yayımla ve gerçek düzeltme; madde notu ve sonucu; dürüst tür işaretleri; ayrıntı, liste ve raporda küçük görünürlük işleri; takvim dosyasında 15 dakika uyarısı |
| **Hemen sonra** | S16 zorunlu yoklama; S15 gizlilik; tutanak haberi (yalnız bağlantı); 1 gün önce e-posta ve 15 dakika önce uygulama hatırlatması; dış katılımcının adı; S13 yardım ve tur; S26 hazırlık işleri; S27 isteğe bağlı katılımcı, sunan ve süre; S18–S20 zorunlu madde, ana ve alt tür; S21–S23 tekrar ve türden doldurma; çakışma uyarısı; başlık değişince haber; ret notu; eski sürümün içeriği; pasif tür; ekler |
| **Sonra** | "Belki" yanıtı ve saat önerme; dış katılımcı kaydı; otomatik çevrimiçi bağlantı; tutanak PDF'i; kişi başına saat dilimi; S24 tür listesi yüklemesi (tarihi tür listesine ve MOD-0024'e bağlı) |

Prototip dosyasında "Parça" sözcüğü geçmiyor. Etiketleri "10 Ocak'ta var", "10 Ocak'tan hemen sonra" ve "daha ileride";
bu taslak ilkini 10 Ocak saydı.

**Kod dışı şartlar:** 4–6 türün elle girilmesi, pozisyonu olmayan kullanıcıların tamamlanması, kiracı saat diliminin
doğru girilmesi, posta ayarının canlıda denenmesi. Canlıda bugün kaç tür olduğu ölçülmedi.

---

## 2. Sahibin 13 kararı (hepsi karar bekliyor)

Taslak CT önerisiyle yazıldı. Hiçbiri verilmiş karar gibi okunmamalıdır.

| No | CT önerisi (taslağın varsayımı) | Durum | Dilim | Tersi seçilirse taslakta değişen |
|---|---|---|---|---|
| 1 | Toplantıyı yalnız düzenleyen ve "tüm toplantılar" yetkilisi değiştirir, iptal eder | karar bekliyor | OC-01, OC-02 | OC-01'in 403 kuralı düşer; yalnız yetenek alanları kalır ve düğme `update` anahtarı olan her katılımcıya görünür (S28 bugünkü hâliyle) |
| 2 | Saat değişince yanıtlar sıfırlanır, yeniden sorulur | karar bekliyor | OC-06 | OC-06 çıkar; eski yanıt yeni saat için de geçerli kalır, posta yalnız bilgi verir |
| 3 | Geçmiş tarihe uyarıyla açılır, davet gitmez | karar bekliyor | OC-08 | Uyarı yerine 400 `MEETING_START_IN_PAST` gelir; geçmiş toplantının tutanağı sonradan girilemez |
| 4 | Türler 4–6 tane, elle girilir | karar bekliyor | kod yok | Tür listesi beklenirse S19, S20 ve S24 10 Ocak'tan önceye gelir; takvime sığmaz |
| 5 | İK birebir görüşmesi, gizlilik (S15) bitene dek başlamaz | karar bekliyor | kod yok | S15 10 Ocak'a girer: +16–24 saat; önce Q26 ve Q27 cevaplanmalı |
| 6 | Tek toplantı gizlenemez; gizlilik türden gelir | karar bekliyor | S15 (sonra) | S15'e formda "gizli" kutusu, kimin açabileceği kuralı ve R1-D5 metni eklenir |
| 7 | Hatırlatma: 1 gün önce e-posta, 15 dakika önce uygulama | karar bekliyor | OC-03'te yalnız takvim uyarısı; kalanı sonra | Hiç istenmezse OC-03'ten uyarı satırı çıkar. 10 Ocak'a istenirse yeni dilim (6–10 saat) ve canlıda arka plan işlerinin açılması gerekir |
| 8 | Tutanak haberi yalnız bağlantı taşır | karar bekliyor | sonra | İçerik gönderilirse alıcı başına görme denetimi ve gizli tür kuralı eklenir |
| 9 | Çevrimiçi bağlantı elle girilir | karar bekliyor | OC-10 | OC-10 çıkar; bağlantı bugünkü gibi yer kutusuna yazılır. Otomatik bağlantı ayrı bir entegrasyon işidir |
| 10 | Dış katılımcının yalnız adı yazılır | karar bekliyor | sonra | Kayıt ve davet istenirse kişisel veri kuralı ve yeni varlık gerekir; "sonra" grubunda kalır |
| 11 | Yoklama, türde işaretliyse zorunlu | karar bekliyor | S14 (not), S16 (hemen sonra) | Hep zorunluysa S16 tür işaretine bakmaz; hiç değilse S16 çıkar, işaret türden kaldırılır |
| 12 | Tür değişince elle yazılan korunur | karar bekliyor | S25-C | Form her seferinde sormadan yeni türün gündemini yazar; kullanıcının satırları kaybolur |
| 13 | Başlamamış toplantının tutanağı yayımlanamaz | karar bekliyor | OC-13 | 409 kuralı çıkar; prototipteki gibi yalnız uyarı gösterilir |

### 2.1 Karar 1'in bugünkü S28 planıyla farkı

| Kişi (hepsinde ilgili anahtar var) | Bugünkü kod | S28 bitince (onaylı paket) | Karar 1 kabul edilirse |
|---|---|---|---|
| Düzenleyen | değiştirir | değiştirir | değiştirir |
| `read-all` sahibi, katılımcı değil | değiştirir | değiştirir | değiştirir |
| Katılımcı, `update` anahtarı var | değiştirir | **değiştirir** (`Paket` R1-D15 satır 1375, S28-8 satır 4176) | **403 `MEETING_MANAGE_NOT_ALLOWED`** |
| Ne katılımcı ne yetkili, `update` var | değiştirir (görme denetimi yok; `CH/MeetingCommandHandlers.cs:229-241`) | 404 | 404 |

S28 değişmez ve aynen yapılır. Karar 1 onun üstüne ayrı dilim olarak gelir.

---

## 3. Doğrulanan ürün hataları

Beşi de kod okunarak doğrulandı; hiçbiri ekranda denenmedi.

| Hata | Bugün kod şöyle | Dilim |
|---|---|---|
| Sonradan eklenen katılımcıya davet gitmiyor | `AddMeetingAttendeesHandler` satırı yazar ve döner; posta çağrısı yok (`CH/MeetingCommandHandlers.cs:475-502`). Oluşturma ise davet gönderir (`:198-200`) | OC-04 |
| Davet postasında saat UTC | `StartAt.ToString("yyyy-MM-dd HH:mm")`; çevrim ve dilim adı yok (`Mailer:304-305`). Form UTC gönderir (`J/form.js:156-157`). Takvim dosyası doğrudur (`P/Services/MeetingIcsBuilder.cs:65-66, 89-90`) | OC-03 |
| Yayımlanan tutanak düzeltilemiyor | Son sürüm yayımlıysa alanlar kilitlenir (`J/minutes-editor.js:48, 102-108, 138-152`); düzeltme penceresi yalnız neden sorar, içeriği aynen gönderir (`:317-340`). Sunucu değişik içeriği kabul eder (`CH/MinutesCommandHandlers.cs:436-459`) | OC-14 |
| "Yayımla" kaydedilmemişi almıyor | Yalnız sürüm numarası gider (`J/minutes-editor.js:303-307`). Hiç taslak yoksa düğme sessizce hiçbir şey yapmaz (`:305`) | OC-13 |
| Yetkisize Düzenle ve İptal görünüyor | Düğme yalnız toplantının durumuna bakar (`J/form.js:267-278`); sayfada `read` dışında yetki denetimi yok (`V/Details.cshtml:12, 33-43`) | OC-02 |

**Okurken bulunan ek hatalar:**

| Bulgu | Kanıt | Dilim |
|---|---|---|
| Rapordaki "katılım oranı" yoklamadan değil, davet yanıtından hesaplanıyor; reddeden de katılmış sayılıyor | `QH/MeetingReportQueryHandlers.cs:75, 85` | OC-17 |
| Kararlar sıraya göre eşleniyor; düzeltmede bir karar silinirse görev bağı yanlış karara kayar | `CH/MinutesCommandHandlers.cs:30-40` | OC-14 |
| Düzeltme beklenen sürümü taşımıyor; arka arkaya gelen iki düzeltmenin ikincisi ilkini sessizce geçer | `P/MeetingModels.cs:416-419`; `CH/MinutesCommandHandlers.cs:429-449` | OC-14 |
| Davet edilemeyen kişi oluştururken sessizce atlanıyor | `CH/MeetingCommandHandlers.cs:178-181` | OC-04 |
| Devam toplantısının başlığına sabit Türkçe "(devam)" ekleniyor | `CH/MeetingFollowUpCommandHandlers.cs:79` | OC-11 |
| Formdan seçilen "önceki toplantı" açık işleri taşımıyor; ayrıntıdaki düğme taşıyor | `J/form.js:172-177`; `CH/MeetingFollowUpCommandHandlers.cs:115-122` | OC-11 |

---

## 4. Dilim listesi

Sıra uygulanabilir sıradır: her dilim yalnız üstündekilere dayanır. "Çekirdek" çıkmaz; "ek" zaman daralırsa çıkar.

| Sıra | Dilim | Konu | Saat | Dayandığı | Sınıf |
|---|---|---|---|---|---|
| 1 | S28-P1 | Yazma erişimi (onaylı, aynen) | 4–6 | — | çekirdek |
| 2 | S28-P2 | Oluşturan kuralı ve tekrar gönderim (onaylı, aynen) | 4–6 | S28-P1 | çekirdek |
| 3 | S28-P3 | Devam toplantısı güvenliği (onaylı, aynen) | 3–5 | S28-P2 | çekirdek |
| 4 | S28-P4 | Rapor maskesi ve HTTP matrisi (onaylı, aynen) | 3–5 | S28-P3 | çekirdek |
| 5 | OC-03 | Postada doğru saat, takvimde uyarı | 3–5 | — | çekirdek |
| 6 | OC-01 | Değiştirme hakkı (sunucu) ve yetenek alanları | 4–6 | S28-P4 | çekirdek |
| 7 | OC-02 | Düğmeler hakka göre | 2–4 | OC-01 | çekirdek |
| 8 | OC-04 | Sonradan eklenene davet, atlananı söyleme | 4–6 | S28-P4 | çekirdek |
| 9 | OC-05 | Ayrıntıda yanıt çubuğu | 3–4 | S28-P4 | çekirdek |
| 10 | OC-13 | Yayımla kaydeder; başlamamış engeli | 3–5 | S28-P4 | çekirdek |
| 11 | OC-14 | Tutanakta gerçek düzeltme | 5–8 | OC-13 | çekirdek |
| 12 | S25-A | Denetim zemini: kategori, taşıyıcı, komut fabrikası | 5–7 | S28-P4; Q23, Q28 | çekirdek |
| 13 | OC-06 | Saat değişince yanıtları sıfırlama | 4–6 | OC-03, OC-05, S25-A | çekirdek |
| 14 | OC-08 | Geçmiş tarih: uyar, haber gönderme | 2–4 | OC-04 | çekirdek |
| 15 | OC-11 | Devam toplantısına kişi, yer ve seçili iş | 4–6 | S25-A | çekirdek |
| 16 | OC-09 | Kısa form ve süre | 3–4 | OC-08 | çekirdek |
| 17 | OC-10 | Çevrimiçi bağlantı alanı | 4–6 | OC-03, OC-06, OC-09 | ek |
| 18 | OC-07 | Posta metni: eski saat, iptal nedeni ve iptal eden | 4–6 | OC-06; paylaşılan dosya izni | ek |
| 19 | S14 | Dürüst tür işaretleri (onaylı, aynen) | 3–5 | — | ek |
| 20 | S25-B | Oluştururken gündem (sunucu) | 3–5 | S25-A, OC-11 | ek |
| 21 | S25-C | Formda gündem listesi | 3–5 | S25-B, OC-09 | ek |
| 22 | OC-12 | Ayrıntıda gündemi düzenle ve sırala | 2–4 | OC-02 | ek |
| 23 | S17-A | Madde notu ve sonucu (sunucu) | 4–6 | OC-14 | ek |
| 24 | S17-B | Madde notu ve sonucu (ekran) | 4–6 | S17-A | ek |
| 25 | OC-15 | Ayrıntıda yoklama, iş sahibi ve tarihi | 3–5 | OC-02 | ek |
| 26 | OC-16 | Liste sütunları ve süzgeçleri | 4–6 | OC-01, OC-05, OC-10 | ek |
| 27 | OC-17 | Raporda adlar ve katılım oranı | 3–4 | S28-P4 | ek |
| 28 | OC-18 | Ekran sözleri ve yardım, 7 dil | 2–4 | dokunduğu ekranların dilimleri | ek |

| Toplam (tahmin) | Dilim | Saat |
|---|---|---|
| Çekirdek (S28 dahil) | 16 | 56–87 |
| Ek | 12 | 39–62 |
| **Hepsi** | **28** | **95–149** |

**Sığma uyarısı.** `Rapor` §6, 76–119 saati iki ortak kod hattı için zaten üst sınıra yakın saymıştı. 28 dilimin hepsi
10 Ocak'a büyük olasılıkla sığmaz. Öneri: önce çekirdek, ardından ek dilimler tablodaki sırayla.

**Rapordan farkı.** Fark üç yerden geliyor: karar 1 ayrı bir sunucu kuralı istiyor
(OC-01); denetim zemini raporda ayrı sayılmamıştı (S25-A); posta metni paylaşılan dosyaya dokunduğu için ayrıldı (OC-07).

**Zaman daralırsa çıkış sırası:** OC-16, OC-12, OC-15, OC-17, S17-B ile S17-A (birlikte), S25-C ile S25-B (birlikte),
OC-07, OC-10. S14 ve OC-18'in dokunulan ekrana düşen kısmı kalır: çalışmayan işaret kullanıcıya çalışıyor görünmemeli.

---

## 5. Her dilim için geçerli kurallar

1. `Paket` §24.6 geçerlidir: yeni yetki anahtarı yok; dosya başına bir açık tip; yeni uç için ayrı vekil eylem;
   `Features/Tasks/**` değişmez.
2. **Hata kodu:** yeni kod `MeetingReasonCodes`'a ve `J/api.js:45-89` eşlemesine aynı dilimde girer
   (`frontend/Diten.Web/tests/meetings-reason-code-bridge.test.js` bunu ölçer).
3. **Dil:** her yeni metin en, tr, fr, es, zh, ar, ru. Biri eksikse dilim bitmemiştir. Ortak metinler §8'de.
4. **Kiracı:** başka kiracının toplantısı her uçta 404. Göremeyen kişi de 404 alır (S28).
5. **Denetim:** `Paket` R1-D12 (satır 1372). Yazdığı veri değişen komut yol `a`'ya geçer; yalnız ret ekleyen komut yerinde
   kalır. İlk toplantı denetim satırı S25-A'dan önce yazılamaz (`Paket` Q13, Q23). Bu yüzden OC-06, OC-07, OC-10 ve OC-11
   S25-A'yı bekler.
6. **Kanıt:** her dilimde bir korumanın kaldırılıp testin kırmızı olduğu gösterilir. Kural, üretim koduyla ölçülür.
7. **Veri:** yeni alanlar boş bırakılabilir; geriye dönük doldurma yoktur. Eski satır boş okunur.
8. **Yardım:** ekranı değiştiren dilim o ekranın yardım metnini de günceller.

---

## 6. Dilimler

### S28-P1 … S28-P4: erişim güvenliği (onaylı, değişmez)

- **Kapsam ve kabul:** `Paket` §24 S28 (satır 3890–4731) ve
  `execution/domains/management-governance/work-packs/meetings/prompts/MG-MEET-S28-P1-v0.2.md` … `P4-v0.2.md`. Bu taslak
  onlara satır eklemez.
- **Kodlar:** `MEETING_CREATE_CONFLICT`, `MEETING_CREATOR_CANNOT_VIEW`, `MEETING_FOLLOW_UP_CONFLICT`.
- **Teslim:** dört iş tek dal ve tek PR'dır (P1 v0.2). Sonraki dilimler bu yüzden P4'ün bitmesini bekler.
- **Saat:** 14–22. Paket yalnız "4 prompt" der; saat bu taslağın tahminidir.

### OC-01: Değiştirme hakkı ve yetenek alanları (karar 1, karar bekliyor)

- **Bugün:** değiştirme hakkı diye ayrı bir kural yok; `CanView` düzenleyen, katılımcı ya da `read-all` der
  (`CH/MeetingCommandHandlers.cs:63-64`). `MeetingDto` yetenek alanı taşımıyor (`P/MeetingModels.cs:167-196`).
- **Kapsam:** "Yönetebilir" = düzenleyen, ya da `platform.meetings.read-all` sahibi; ikisinde de ucun bugünkü anahtarı
  ayrıca aranır. Kural 9 komuta uygulanır: güncelle, iptal, düzenleyen değiştir, katılımcı ekle, katılımcı çıkar, gündem
  ekle, gündem güncelle, gündem sil, gündem sırala. `MeetingDto`'ya `CanManage`, `CanWriteMinutes`, `CanPublishMinutes`,
  `CanScheduleFollowUp` ve `CanCreateTask` eklenir.
- **Kapsam dışı:** tutanak, görev açma ve bağlama, devam toplantısı. Bunlar S28'deki hâliyle kalır (soru A1).
- **Dosyalar:** S28'in yazacağı `P/Services/MeetingWriteAccess.cs`; `CH/MeetingCommandHandlers.cs`;
  `CH/AgendaItemCommandHandlers.cs`; `QH/MeetingQueryHandlers.cs`; `P/MeetingModels.cs`; `J/api.js`; resx.
- **Kural ve kod:** önce S28 görme denetimi (404), sonra yönetme denetimi (403 `MEETING_MANAGE_NOT_ALLOWED`), sonra durum
  (409) ve alan (400) denetimleri.

| Kişi | Planlandı | İptal ya da tamamlandı |
|---|---|---|
| Göremeyen | 404 | 404 |
| Gören, yönetemeyen | 403 | 403 |
| Yöneten | işlem yapılır | bugünkü 409 |

- **Metin:** `errorManageNotAllowed` (§8).
- **Kabul:**
  1. 9 komutun her birinde, `update` anahtarı olan katılımcı 403 alır; veritabanında hiçbir satır ve sürüm değişmez.
  2. Düzenleyen ve `read-all` sahibi aynı 9 komutta başarılı olur.
  3. `read-all` olup `update` olmayan kişi uçtan 403 alır (bugünkü anahtar kuralı).
  4. `CanManage`, aynı kişinin güncelleme denemesinin sonucuyla her satırda aynıdır (HTTP, gerçek Mongo).
  5. S28-8'in katılımcı satırları bu 9 komut için yeni beklentiye geçer; değişen testler dilim raporunda adıyla yazılır.
  6. Sabotaj: `UpdateMeetingHandler`'dan yönetme denetimi kaldırılınca 1. madde kırmızı.
- **Denetim:** yalnız ret eklenir; 9 komut yerinde kalır. **Saat:** 4–6.

### OC-02: Düğmeler hakka göre

- **Bugün:** §3, 5. satır. "Devam toplantısı planla" herkese açılıyor (`J/form.js:264`). Düzenle sayfası yalnız `update`
  anahtarına bakıyor (`V/Edit.cshtml:11`).
- **Kapsam:** ayrıntı, düzenle ve tutanak sayfaları OC-01'in alanlarını okur. Yapılamayan işin düğmesi çizilmez. Yönetemeyen
  kişi düzenle adresini açarsa form yerine erişim yok bildirimi görür; yönlendirme yapılmaz (UAS-001).
- **Kapsam dışı:** listedeki satır düğmesi (OC-16).
- **Dosyalar:** `J/form.js`, `J/minutes-editor.js`, `V/Details.cshtml`, `V/Edit.cshtml`, `V/MinutesEditor/Index.cshtml`.
- **Kural:** alan gelmezse (eski servis) düğme çizilmez. Yeni kod yok. **Metin:** `noManageHint`.
- **Kabul:**
  1. Yalnız katılımcı olan kişide Düzenle, İptal, Düzenleyeni değiştir, katılımcı ekle/çıkar ve gündem düğmeleri DOM'da yok.
  2. Düzenleyende hepsi var; iptal edilmiş toplantıda hepsi yok.
  3. `CanManage` cevapta yoksa düğme yok (JS testi).
  4. Sabotaj: `CanManage` denetimi kaldırılınca 1. madde kırmızı.
- **Saat:** 2–4.

### OC-03: Postada doğru saat, takvimde uyarı (karar 7'nin 10 Ocak kısmı, karar bekliyor)

- **Bugün:** §3, 2. satır. Kiracı saat dilimi tek yerde çözülüyor (`Settings.Timezone`, yoksa `DefaultTimezone`;
  `services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/WorkingHoursProvider.cs:349-360`) ve sonucu
  dışarı veriyor (`IWorkingHoursProvider.cs`, `WorkingHoursResult.TimeZone`). Kişi başına dilim bulunamadı.
- **Kapsam:** postadaki başlangıç ve bitiş, kiracının diliminde, dilim adı ve o günün farkıyla yazılır. Örnek:
  `2027-01-12 14:00` ve `2027-01-12 15:00 (Europe/Istanbul, UTC+03:00)`. Değer değişkenin içinde gider; **ortak posta
  şablonu değişmez.** Davet ve değişiklik takvim dosyasına 15 dakika önce uyarı (`VALARM`) eklenir.
- **Kapsam dışı:** kişinin kendi dilimi, 1 gün önce e-posta, uygulama hatırlatması.
- **Dosyalar:** `Mailer` (yalnız `BuildVariables` ve yapıcısı), `P/Services/MeetingIcsBuilder.cs`, yeni
  `P/Services/MeetingMailTimeFormatter.cs`. `IWorkingHoursProvider` yalnız okunur.
- **Kural:** dilim çözülemezse saat UTC yazılır ve yanında "UTC" görünür. Dilim okuması hata verirse posta yine gider (K12).
- **Metin:** yeni metin yok; dilim adı veri olarak yazılır.
- **Kabul:**
  1. `Europe/Istanbul` kiracısında 11:00Z toplantının postasında 14:00 ve `UTC+03:00` geçer; 11:00 geçmez.
  2. Yaz saati olan bir dilimde ocak ve temmuz toplantıları farklı fark yazar.
  3. Gece yarısını aşan toplantıda bitiş ertesi günün tarihini taşır.
  4. Tanımsız dilimde "UTC" yazar; oluşturma yine 201.
  5. Davet ve değişiklik dosyasında tek `VALARM` (`-PT15M`) var; iptal dosyasında yok. `DTSTART` bugünküyle aynı.
  6. Yedi posta olayının hepsinde aynı biçim. Sabotaj: çevrim kaldırılınca 1. madde kırmızı.
- **Saat:** 3–5.

### OC-04: Sonradan eklenene davet, atlananı söyleme

- **Bugün:** §3, 1. satır. Sunucu atlananları döndürüyor (`CH/MeetingCommandHandlers.cs:473-487`), ekran göstermiyor
  (`J/form.js:461-468`). Katılımcı arama `create` anahtarı istiyor (`API:255-256`), ekleme ise `update` (`API:87-88`).
- **Kapsam:** yalnız **yeni eklenen** kişilere davet ve takvim dosyası gider. Sonuç, posta durumunu da taşır. Oluşturma cevabı
  atlananları (`SkippedAttendees`) söyler. Arama ucu `create` ya da `update` sahibine açılır; iki
  `HasPermission` özniteliği VE anlamına geldiği için (`API:206-215`) bu "ya da" kuralı ayrıca yazılır.
- **Kapsam dışı:** yeniden gönderme düğmesi; davetsiz ekleme.
- **Dosyalar:** `CH/MeetingCommandHandlers.cs` (ekleme ve oluşturma), `P/MeetingModels.cs`, `API`, `J/form.js`, resx, el ile
  kurulan testler.
- **Kural:** kendini ekleyen kişiye posta gitmez (bugünkü kural, `Mailer:131-135`). Posta hatası eklemeyi geri almaz. Zaten
  katılımcı olan kişi atlanır ve **ikinci davet almaz**; aynı isteğin tekrarı bu yüzden yeni posta üretmez.
- **Kod:** yeni yok (`MEETING_ATTENDEE_DUPLICATE`, `MEETING_ATTENDEE_NOT_ELIGIBLE`). **Metin:** `attendeesAddedInvited`,
  `attendeesSkipped`, `inviteMailFailed`.
- **Kabul:**
  1. İki yeni kişi eklenince tam iki davet çıkar; eski katılımcılara posta gitmez.
  2. Aynı istek ikinci kez gelince posta sayısı artmaz.
  3. Biri uygun değilse diğeri eklenir; ekran atlananı adıyla ve nedeniyle söyler.
  4. Posta kapısı hata verirse ekleme 200 kalır ve ekran postanın gitmediğini söyler.
  5. Oluştururken atlanan kişi cevapta ve ekranda görünür.
  6. Eşzamanlı iki ekleme aynı kişi için bir satır ve bir davet bırakır; kaybeden istek 500 değil "zaten katılımcı" alır
     (tekil dizin var: `PlatformSchemaManifest.Meetings.cs:101`).
  7. Sabotaj: posta çağrısı kaldırılınca 1. madde kırmızı.
- **Denetim:** yazılan satır değişmez; `AddMeetingAttendees` S16'ya kadar yerinde kalır (`Paket` §25). **Saat:** 4–6.

### OC-05: Ayrıntıda yanıt çubuğu

- **Bugün:** yanıt ucu var (`API:148-150`; `CH/MeetingCommandHandlers.cs:593-634`). Takvim görünümünde bekleyen davet
  yanıtlanabiliyor (`J/calendar.js:301-322`); ayrıntı yalnız rozet gösteriyor (`J/form.js:290`). Bitmiş toplantıya yanıt
  reddedilmiyor.
- **Kapsam:** davetli kişi ayrıntıda "Katılacağım" ve "Katılamayacağım" görür, bitişe dek değiştirebilir.
  `MeetingDto.MyInvitationResponse` eklenir. Bitmiş toplantıda yanıt kapanır.
- **Kapsam dışı:** "belki", ret notu, düzenleyene ret haberi.
- **Dosyalar:** `CH/MeetingCommandHandlers.cs` (yanıt), `QH/MeetingQueryHandlers.cs`, `P/MeetingModels.cs`,
  `P/Providers/MeetingWorkItemProvider.cs` (bitmiş toplantı kart çıkarmaz; bugün aynı günün kaydı çıkıyor, `:81`),
  `V/Details.cshtml`, `J/form.js`, `J/api.js`, resx.
- **Kod:** 409 `MEETING_RESPONSE_CLOSED` (planlı ama bitiş saati geçmiş). Sıra: S28 satır denetimi 404, durum 409, bitiş 409,
  geçersiz değer 400.
- **Metin:** `responseQuestion`, `responseAccept`, `responseDecline`, `responsePending`, `responseSaved`,
  `errorResponseClosed`.
- **Kabul:**
  1. Yanıt verilince rozet ve çubuk sayfa yenilenmeden değişir; aynı yanıt tekrarı 200.
  2. Bitmiş toplantıda çubuk yok; uç 409 döner ve satır değişmez.
  3. Katılımcı olmayan `read-all` sahibinde çubuk yok; düzenleyende de yok.
  4. Görev Merkezi ve takvimden verilen yanıt ayrıntıda aynı görünür.
  5. Sabotaj: bitiş denetimi kaldırılınca 2. madde kırmızı.
- **Denetim:** yalnız ret eklenir; komut yerinde kalır. **Saat:** 3–4.

### OC-13: Yayımla kaydeder; başlamamış engeli (karar 13, karar bekliyor)

- **Bugün:** §3, 4. satır. Yayında başlangıç saati denetimi yok (`CH/MinutesCommandHandlers.cs:245-277`); yayım toplantıyı
  tamamlandı yapıyor (`:341-343`). Yayımlanacak taslak yoksa 400 dönüyor ama hata kodu boş (`:263-267`).
- **Kapsam:** "Yayımla" önce ekrandakini kaydeder, sonra kaydın verdiği sürümü yayımlar. Kaydedilmemiş değişiklik rozeti,
  sayfadan çıkış uyarısı ve "Seçilmeyenlere Katıldı yaz" düğmesi (yalnız ekrandaki boş yoklamaları doldurur). Başlangıcı gelmemiş toplantıda yayımlama reddedilir; **taslak yazmak serbesttir.**
- **Kapsam dışı:** kaydı ve yayımı tek uçta birleştirmek; zorunlu yoklama (S16); taslağı kimin göreceği (soru A5).
- **Dosyalar:** `CH/MinutesCommandHandlers.cs` (yayımla; saat `TimeProvider`'dan), `P/MeetingModels.cs`,
  `J/minutes-editor.js`, `J/api.js`, `V/MinutesEditor/Index.cshtml`, resx.
- **Kod:** 409 `MEETING_MINUTES_NOT_STARTED`; 400 `MEETING_MINUTES_EMPTY` (bugünkü boş kodun yerine). Sıra: 404, iptal 409,
  başlamamış 409, taslak yok 400, yayımlanmış 409, sürüm 409.
- **Metin:** `errorMinutesNotStarted`, `errorMinutesEmpty`, `minutesUnsaved`, `minutesLeaveWarning`,
  `markRestPresent`.
- **Kabul:**
  1. Kaydetmeden yazılan karar, "Yayımla"dan sonra yayımlanan sürümde vardır.
  2. Hiç taslak yokken yazıp yayımlamak çalışır; düğme sessiz kalmaz.
  3. Kayıt olur, yayım 409 alırsa taslak kaydedilmiş kalır ve kullanıcı nedeni görür.
  4. Kayıt 409 alırsa yayım isteği hiç gitmez.
  5. Başlangıçtan bir dakika önce 409, başlangıç anında 200 (sabit saatle test). Toplantı planlı kalır.
  6. Yazma hakkı olmayıp yayım hakkı olan kişi kayıtlı taslağı yayımlar; kayıt isteği gitmez.
  7. Sabotaj: başlangıç denetimi kaldırılınca 5. madde kırmızı.
- **Yan etki:** gözden geçirme toplantısı isteyen görev, toplantı başlamadan açılamaz; beklenen davranıştır.
- **Denetim:** tutanak komutları bilinen borçta kalır (`Paket` Q14). **Saat:** 3–5.

### OC-14: Tutanakta gerçek düzeltme

- **Bugün:** §3, 3. satır ve ek hataların 2 ve 3. satırları. Ekran karar kodunu göndermiyor (`J/minutes-editor.js:286-288`).
- **Kapsam:** "Düzelt" düğmesi alanları açar; içerik ve neden birlikte gönderilir. Eski sürüm değişmez. Her karar, geldiği eski
  kararın kodunu taşır (`PreviousCode`); görev bağı koda göre taşınır. İstek, düzeltilen sürüm numarasını taşır.
- **Kapsam dışı:** eski sürümün içeriğini açıp okuma; sürüm karşılaştırma; yeni yetki anahtarı.
- **Dosyalar:** `CH/MinutesCommandHandlers.cs` (`MergeDecisions`, düzelt), `P/MeetingModels.cs`, tutanak doğrulayıcısı (bugün yok, yazılacak),
  `J/minutes-editor.js` ve dili, `V/MinutesEditor/*`, resx.
- **Kural:** neden zorunlu, en çok 500 karakter. `PreviousCode` boşsa karar yenidir ve bağ taşımaz. Taslak kaydı da aynı
  eşlemeyi kullanır. Eski istemci (`PreviousCode` hiç gelmez) bugünkü sıra kuralını görür.
- **Kod:** 400 `MEETING_MINUTES_DECISION_REFERENCE_INVALID` (olmayan ya da iki kez kullanılan kod); sürüm uymazsa bugünkü 409
  `MEETING_MINUTES_CONCURRENCY_CONFLICT`.
- **Metin:** `correctMode`, `correctCancel`, `errorDecisionReferenceInvalid`.
- **Kabul:**
  1. Yayımlı sürüm 1'de karar metni değişir, neden yazılır: sürüm 2 yeni metni taşır; sürüm 1 bayt bayt aynıdır.
  2. Üç karardan ortadaki silinince birinci ve üçüncünün görev bağı doğru kararda kalır; silinenin görevi silinmez.
  3. Kararların sırası değişince bağlar kararla birlikte gider.
  4. İki kişi aynı sürümü düzeltirse biri 200, diğeri 409 alır; sürüm 3 oluşmaz.
  5. Nedensiz istek 400; vazgeçince ekran yayımlı sürüme döner.
  6. Düzeltmede yoklama değişirse katılımcı satırı yeni değeri alır; rapor eski sürümü saymaz.
  7. Sabotaj: eşleme yeniden sıraya bağlanınca 2. madde kırmızı.
- **Denetim:** bilinen borçta kalır (Q14). **Saat:** 5–8.

### S25-A: Denetim zemini (S25'in 1. parçası)

- **Neden önce:** §5 kural 5. **Başlama şartı:** Q23 ve Q28 cevaplı olmalı.
- **Kapsam:** `Paket` S25-7'nin tamamı: `AuditCategory.Meetings = 18`, ortak kütüphanedeki eşi, `MeetingAuditFacts`,
  `MeetingCommandFactory`; `CreateMeetingCommand` ve `ScheduleFollowUpMeetingCommand` yol `a`'ya geçer.
- **Kapsam dışı:** gündem alanı (S25-B), form (S25-C), ekran.
- **Dosyalar:** `Paket` S25 "Files / areas" listesinin denetim satırları (satır 3413–3436).
- **Kod ve metin:** yeni yok; kategori adı kullanıcıya görünüyorsa 7 dil.
- **Kabul:** `Paket` S25-7 maddeleri aynen; ek olarak: ortak kütüphane uyum testi yeşil; oluşturma başına bir denetim satırı;
  tekrar istekte "tekrar" olayı; gündem davranışı bugünküyle aynı. Kullanıcısız çağrıda denetim davranışı çalışmıyorsa dilim
  durur ve bildirir.
- **Saat:** 5–7.

### OC-06: Saat değişince yanıtları sıfırlama (karar 2, karar bekliyor)

- **Bugün:** değişiklik postası gidiyor, yanıtlar duruyor (`CH/MeetingCommandHandlers.cs:259-280`).
- **Kapsam:** başlangıç ya da bitiş değişince diğer katılımcıların yanıtı "Yanıt bekliyor" olur ve davet Görev Merkezi'nde
  yeniden görünür. Düzenleyenin ve değişikliği yapanın yanıtı korunur. Form kaydetmeden önce kaç yanıtın sıfırlanacağını söyler.
- **Kapsam dışı:** yalnız yer ya da başlık değişikliği yanıtı sıfırlamaz; başlık değişince haber (sonra).
- **Dosyalar:** `CH/MeetingCommandHandlers.cs` (güncelle, yanıtla), `MeetingRepositories.cs` ve arayüzü (oturumlu toplu
  güncelleme, yazılacak), `P/MeetingModels.cs`, `UpdateMeetingCommand`, denetim defteri, `J/form.js`, resx.
- **Kural:** toplantı ve yanıtlar tek işlemde yazılır; posta işlemden sonra gider. Yanıt isteği gördüğü başlangıcı taşıyabilir
  (`SeenStartAt`); farklıysa 409 döner, eski saate verilen yanıt yeni saate yazılmaz.
- **Kod:** 409 `MEETING_TIME_CHANGED`. **Metin:** `errorTimeChanged`, `responsesWillReset`.
- **Kabul:**
  1. Saat değişince iki "Katılacak" ve bir "Katılmayacak" satırı "Yanıt bekliyor" olur; düzenleyeninki değişmez.
  2. Yalnız yer değişince yanıtlar kalır, bugünkü değişiklik postası gider.
  3. Sürüm çakışmasında (409) hiçbir yanıt sıfırlanmaz ve posta gitmez.
  4. Yanıt ile saat değişikliği yarışırsa sonuç ya sıfırlanmış satırdır ya da 409; eski saate verilen "Katılacak" kalmaz.
  5. `SeenStartAt` göndermeyen bugünkü çağıranlar çalışmaya devam eder.
  6. Sabotaj: sıfırlama kaldırılınca 1. madde kırmızı.
- **Denetim:** `UpdateMeetingCommand` yol `a`'ya burada geçer (pakette S15'te geçiyordu); satır sıfırlanan yanıt **sayısını**
  taşır. **Saat:** 4–6.

### OC-08: Geçmiş tarih (karar 3, karar bekliyor)

- **Bugün:** oluşturma ve güncellemede yalnız bitişin başlangıçtan sonra olması aranıyor
  (`CH/MeetingCommandHandlers.cs:102-106, 244-248`); geçmiş toplantı için de davet gidiyor (`:198-200`).
- **Kapsam:** başlangıcı geçmişte olan kayıt uyarıyla açılır; davet, değişiklik ve sonradan ekleme postası gitmez. Yeni ve eski
  saatin **ikisi de** geçmişteyse değişiklik postası gitmez; biri gelecekteyse gider (takvimindeki kayıt düzelsin).
- **Kapsam dışı:** geçmiş toplantının iptal postası bugünkü gibi gider (`Paket` K7); seri üretimi.
- **Dosyalar:** `CH/MeetingCommandHandlers.cs`, `P/MeetingModels.cs`, `V/_Form.cshtml`, `J/form.js`, resx.
- **Kural:** geçmişi sunucu saati belirler (`StartAt < şimdi`). Cevap `InviteDelivery.Reason = "PAST_MEETING"` taşır. Yeni hata
  kodu yok. **Metin:** `pastDateWarning`, `pastDateSavedNoInvite`.
- **Kabul:**
  1. Dün başlayan toplantı 201 alır; giden posta 0; ekran davetin gitmediğini söyler.
  2. Bir dakika sonra başlayan toplantıda davet gider (sabit saatle test).
  3. Gelecekten geçmişe taşıma değişiklik postası gönderir; geçmişten geçmişe taşıma göndermez.
  4. Geçmiş toplantıya kişi ekleyince posta gitmez. Uyarı kaydı engellemez.
  5. Sabotaj: geçmiş denetimi kaldırılınca 1. madde kırmızı.
- **Saat:** 2–4.

### OC-11: Devam toplantısına kişi, yer ve seçili iş

- **Bugün:** pencere kişileri, yeri ve açıklamayı boş gönderiyor (`J/follow-up-dialog.js:85-95`); sunucu kaynaktan almıyor
  (`CH/MeetingFollowUpCommandHandlers.cs:81-90`). Toplantı yalnız düzenleyenle açılıyor.
- **Kapsam:** pencere kaynağın katılımcılarını, yerini ve açıklamasını dolu getirir; kullanıcı değiştirebilir. Açık işler
  işaretli gelir; işareti kalkan taşınmaz. Başlık eki dile göre ekranda yazılır. Oluşturma formunda "Önceki toplantı" seçilirse
  aynı pencere açılır; bağı kurup işi taşımayan ikinci yol kalkar.
- **Kapsam dışı:** zincir görünümü; kapanmış işlerin taşınması.
- **Dosyalar:** `CH/MeetingFollowUpCommandHandlers.cs`, `P/MeetingModels.cs`, `J/follow-up-dialog.js`, `J/form.js`,
  `V/_Form.cshtml`, resx.
- **Kural:** `CarryTaskIds` boş gelirse (`null`) bugünkü gibi hepsi, `[]` ise hiçbiri, liste ise yalnız onlar taşınır.
  Uygunluğu bitmiş kişi atlanır ve söylenir. S28'in planlayan kişi kuralı (Q25) aynen çalışır.
- **Kod:** 400 `MEETING_FOLLOW_UP_TASK_INVALID` (kaynakta olmayan ya da kapanmış iş).
- **Metin:** `followUpTitleSuffix`, `followUpCarryTasks`, `errorFollowUpTaskInvalid`.
- **Kabul:**
  1. Beş kişilik toplantının devamı beş kişiyle açılır ve dördüne davet gider.
  2. Üç açık işten ikisi seçilince yalnız ikisi gündeme gelir; `null` üçünü getirir.
  3. Aynı anahtarla ikinci istek aynı toplantıyı döner; iş ve posta çoğalmaz.
  4. İngilizce kullanıcıda başlık "(devam)" taşımaz.
  5. Kaynağı göremeyen kişi 404 alır (S28).
  6. Sabotaj: seçim yok sayılınca 2. madde kırmızı.
- **Denetim:** `ScheduleFollowUpMeetingCommand` S25-A'da yol `a`'dadır; satır taşınan iş sayısını taşır. **Saat:** 4–6.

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

### OC-10: Çevrimiçi bağlantı (karar 9, karar bekliyor)

- **Bugün:** ayrı alan yok; toplantıda yalnız `Location` var (`Meeting.cs:27`). Yerin 500 karakter sınırı yalnız tarayıcıda
  (`V/_Form.cshtml:60`); sunucuda yok (`P/Validators/MeetingValidators.cs:12-32`).
- **Kapsam:** `Meeting.OnlineUrl`. Formda girilir. Ayrıntıda "Toplantıya katıl" düğmesi; postada yer satırında; takvim dosyasında
  `URL`. Yer ve bağlantı için sunucu sınırı gelir.
- **Kapsam dışı:** Teams ya da Meet'te otomatik toplantı açma.
- **Dosyalar:** `Meeting.cs`, `P/MeetingModels.cs`, `P/Validators/MeetingValidators.cs`, `CH/MeetingCommandHandlers.cs`,
  `QH/MeetingQueryHandlers.cs`, `Mailer`, `P/Services/MeetingIcsBuilder.cs`, `V/_Form.cshtml`, `V/Details.cshtml`, `J/form.js`,
  resx.
- **Kural:** yalnız `https://`, en çok 2000 karakter; kullanıcı adı ya da parola taşıyan adres reddedilir. Bağlantı değişince
  değişiklik postası gider, yanıtlar **sıfırlanmaz**. Şablon değişmez: bağlantı `Location` değerine eklenir. Güncelleme
  isteğinde alan hiç gelmezse eski değer korunur, boş metin siler.
- **Kod:** 400 `MEETING_ONLINE_URL_INVALID`. **Metin:** `onlineUrl`, `joinOnline`, `errorOnlineUrlInvalid`.
- **Kabul:**
  1. `http://`, `javascript:` ve 2001 karakter 400; `https://` 200.
  2. Bağlantı ayrıntıda, postada ve takvim dosyasında aynıdır; yeni sekmede güvenli açılır (`noopener`).
  3. Adres içindeki HTML çalışmaz (JS testi).
  4. Alanı göndermeyen eski istemci bağlantıyı silmez.
  5. İptal edilmiş toplantıda "Toplantıya katıl" yok. Sabotaj: şema denetimi kaldırılınca 1. madde kırmızı.
- **Denetim:** oluştur ve güncelle yol `a`'da; değerin yazılıp yazılmayacağı Q28'e uyar. **Saat:** 4–6.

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

### S14: Dürüst tür işaretleri (onaylı, değişmez; karar 11'in 10 Ocak kısmı)

- `Paket` §24.9 (satır 1653–1694) aynen. "Zorunlu yoklama", "kalite kaydı" ve "e-imza" işaretlerinin yanında bugün
  çalışmadığı yazar. Kodu yok; yaklaşık 8 metin. **Saat:** 3–5.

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
- **Tür değişince:** kullanıcının yazdığı ya da değiştirdiği satır **korunur**; dokunulmamış şablon satırlarının yerine yeni
  türünkiler gelir. Paket "değiştirmeden önce sorar" diyor (§9, 5. satır).
- **Kapsam dışı:** başlık, süre, yer ve kişinin türden gelmesi (S22).
- **Dosyalar:** `V/_Form.cshtml`, `V/Create.cshtml`, `J/form.js` (`?prefillAgenda=1` kalkar), resx.
- **Metin:** `agenda`, `agendaAdd`, `agendaKept`. **Kod:** yeni yok.
- **Kabul:**
  1. Üç satırlık türde bir satır değiştirilip tür değişince o satır kalır, dokunulmamış ikisi yenilenir.
  2. Aynı metin iki kez yazılmaz. Boş satır gönderilmez.
  3. Klavyeyle sıralama yapılır; ekran okuyucu yeni yeri söyler.
  4. Sabotaj: koruma kaldırılınca 1. madde kırmızı.
- **Saat:** 3–5.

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

### S17-A ve S17-B: Madde notu ve sonucu (onaylı kapsam, ikiye bölündü)

- **S17-A sunucu (4–6):** `Paket` S17-1 … S17-4, S17-6, S17-7 ve sunucu dönüşü. Kodlar: `MEETING_AGENDA_ITEM_NOT_FOUND`,
  `MEETING_MINUTES_AGENDA_NOTE_DUPLICATE`. OC-14'ün `PreviousCode` alanıyla aynı istek tipine eklenir.
- **S17-B ekran (4–6):** `Paket` S17-5: madde başına not (4000) ve sonuç (1000). OC-13'ün kaydet-yayımla yolu ve OC-14'ün
  düzeltme kipi notları da kapsar.
- **Ek kabul:** kaydedilmemiş not "Yayımla" ile kaybolmaz; düzeltmede not değişir, eski sürüm aynı kalır.
- **Metin:** `agendaNote`, `agendaOutcome`, `agendaLineRemoved`. **Kapsam dışı:** raporda sonuç; zorunlu sonuç (S18).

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

### OC-16: Liste sütunları ve süzgeçleri

- **Bugün:** durum, yanıt ve tutanak süzgeci yok (`J/index.js:67-79`; `V/_Filter.cshtml:12-51`); satırda yer, yanıt ve tutanak
  durumu yok (`P/MeetingModels.cs:203-219`). Düzenle düğmesi herkese çiziliyor (`J/index.js:271-274`).
- **Kapsam:** "yanıtım", tutanak durumu, süre, yer ya da çevrimiçi rozeti; durum, yanıtım ve tutanak süzgeçleri; düğmeler hakka
  göre. Süzgeç takvim görünümünde de aynı çalışır (tek kural `matchesFilters`).
- **Kapsam dışı:** sunucu taraflı sayfalama; toplu işlem.
- **Dosyalar:** `P/MeetingModels.cs`, `QH/MeetingQueryHandlers.cs`, `J/index.js`, `J/calendar.js`, `V/_Filter.cshtml`,
  `V/_DataTable.cshtml`, resx. **Kod:** yeni yok. **Metin:** `colMyResponse`, `colMinutes`, `filterStatus`, `minutesNone`.
- **Kabul:** (1) aynı süzgeç liste ve takvimde aynı toplantıları verir; (2) yönetemeyenin satırında düzenle yok; (3) 200 satırda
  sorgu sayısı satır başına artmaz; (4) liste standardı denetimindeki sapmalar sahibe listelenir, izinsiz düzeltilmez;
  (5) sabotaj: süzgeç kuralı takvimden çıkarılınca 1. madde kırmızı.
- **Saat:** 4–6.

### OC-17: Raporda adlar ve katılım oranı

- **Bugün:** oran yanıttan hesaplanıyor (§3 ek hatalar); iş ve karar satırları kişi kimliği taşıyor, ad taşımıyor
  (`P/MeetingReportModels.cs:79-84, 103-113`).
- **Kapsam (soru A3'ün önerisiyle):** "Katılım oranı" = yayımlı tutanakta "Katıldı" ÷ yoklaması yazılmış kişi. Bugünkü hesap
  "Yanıt oranı" adıyla ayrı kalır. İş sorumlusunun ve karar verenin adı ekranda ve dışa aktarmada görünür.
- **Kapsam dışı:** tutanağı eksik toplantılar ve iptal sayısı (sonra).
- **Dosyalar:** `QH/MeetingReportQueryHandlers.cs`, `P/MeetingReportModels.cs`, `V/Report/*`, `J/Report/*`, resx.
- **Kural:** yoklaması olmayan toplantı orana girmez; hiç yoksa oran boştur, sıfır değil. S28-P4'ün maskesi adlara da uygulanır.
- **Kod:** yeni yok. **Metin:** `attendanceRate`, `responseRate`, `assignee`, `decidedBy`.
- **Kabul:** (1) 4 kişiden 3'ü katıldı ise %75; reddeden katılmış sayılmaz; (2) maskeli satırda ad yok; (3) ekran ile dışa aktarma
  aynı; (4) sabotaj: hesap yanıta dönünce 1. madde kırmızı.
- **Saat:** 3–4.

### OC-18: Ekran sözleri ve yardım

- **Bugün:** aynı kişi için iki söz var: "Düzenleyen" ve "Organizatör" (`MeetingsIndex.tr.resx:92, 96, 115`; `Seed:884`);
  92. satırda "tenant" geçiyor.
- **Kapsam:** `Rapor` §10 sözleri 7 dilde: Düzenleyen; Yanıt bekliyor, Katılacak, Katılmayacak; Toplantıdan çıkan işler; Önceki
  toplantı. Yardım metinleri bu taslağın ekranlarına uyar.
- **Kapsam dışı:** S13'ün tanıtım turu; posta şablonundaki "Organizatör" (OC-07'nin dokunmadığı şablonlar sonraya kalır).
- **Dosyalar:** `frontend/Diten.Web/Resources/Views/Meetings/**`, yardım içerikleri. **Kod:** yok.
- **Kabul:** (1) toplantı resx'lerinde "Organizatör" ve "tenant" yok (tarama testi, tr); (2) 7 dilde anahtar sayısı eşit;
  (3) sabotaj: bir dilden anahtar silinince 2. madde kırmızı.
- **Saat:** 2–4.

---

## 7. Yürürlükteki dilimlerle ilişki

| Paket dilimi | 10 Ocak | İlişki |
|---|---|---|
| S28 | içinde | **Aynen**, ilk sırada. Karar 1 kabul edilirse S28-8'in katılımcı satırlarının beklentisini sonradan OC-01 değiştirir |
| S14 | içinde | **Aynen** |
| S25 | içinde | **Bölündü** (A, B, C). Kapsam aynı; yalnız tür değişince davranışı karar 12'ye göre değişir |
| S17 | içinde | **Bölündü** (A, B). Kapsam aynı; istek tipine OC-14'ün alanı da girer |
| S13 | hemen sonra | Aynen; pakette 2. sıradaydı, kaydı (yalnız dokunulan ekranın yardımı şimdi) |
| S16 | hemen sonra | Aynen; `AddMeetingAttendees` işleme alınırken OC-04'ün posta adımı işlemin **dışında** kalmalı |
| S15 | hemen sonra | Aynen; `UpdateMeeting`'in yol `a` geçişi artık OC-06'da yapılmış olur |
| S18, S19, S20, S21, S22, S23, S26, S27 | hemen sonra | Aynen. S22'nin süre hesabı OC-09'un süre alanını kullanır |
| S24 | sonra | Aynen |
| OC-01 … OC-18 | içinde | **Yeni**; pakete ayrı revizyon ve onayla girer |

---

## 8. Metinler (7 dil)

Hata kodu ve ortak metinlerin taslağı. Fransızca, İspanyolca, Çince, Arapça ve Rusça ana dil denetiminden geçmedi. Burada
olmayan düğme ve sütun adları kendi diliminde 7 dilde yazılır.

| Anahtar | tr | en | fr | es |
|---|---|---|---|---|
| errorManageNotAllowed | Bu toplantıyı yalnız düzenleyen ya da yetkili yönetici değiştirebilir. | Only the organizer or an authorized manager can change this meeting. | Seul l'organisateur ou un responsable autorisé peut modifier cette réunion. | Solo el organizador o un responsable autorizado puede cambiar esta reunión. |
| errorResponseClosed | Toplantı bitti; yanıt değiştirilemez. | The meeting has ended; responses are closed. | La réunion est terminée ; les réponses sont closes. | La reunión ha terminado; las respuestas están cerradas. |
| errorTimeChanged | Toplantının saati değişti. Yeni saati görüp yeniden yanıtlayın. | The meeting time changed. Check the new time and answer again. | L'horaire a changé. Vérifiez-le et répondez à nouveau. | El horario cambió. Compruébelo y responda de nuevo. |
| errorMinutesNotStarted | Toplantı başlamadan tutanak yayımlanamaz. Taslak kaydedildi. | Minutes cannot be published before the meeting starts. The draft is saved. | Le compte rendu ne peut pas être publié avant le début. Le brouillon est enregistré. | El acta no puede publicarse antes del inicio. El borrador está guardado. |
| errorMinutesEmpty | Yayımlanacak tutanak yok. | There are no minutes to publish. | Aucun compte rendu à publier. | No hay acta para publicar. |
| errorDecisionReferenceInvalid | Karar eşleşmedi. Sayfayı yenileyip tekrar deneyin. | A decision did not match. Reload and try again. | Une décision ne correspond pas. Rechargez et réessayez. | Una decisión no coincide. Recargue e inténtelo de nuevo. |
| errorOnlineUrlInvalid | Bağlantı https:// ile başlamalı. | The link must start with https://. | Le lien doit commencer par https://. | El enlace debe empezar por https://. |
| errorFollowUpTaskInvalid | Seçilen işlerden biri artık taşınamaz. | One of the selected tasks can no longer be carried over. | Une des tâches choisies ne peut plus être reportée. | Una de las tareas elegidas ya no puede trasladarse. |
| pastDateWarning | Bu tarih geçmişte. Toplantı kaydedilir ama davet gitmez. | This date is in the past. The meeting is saved but no invitation is sent. | Cette date est passée. La réunion est enregistrée sans invitation. | Esta fecha ya pasó. La reunión se guarda sin enviar invitación. |
| responsesWillReset | Saat değişti: {0} kişiye yeniden sorulacak. | Time changed: {0} people will be asked again. | Horaire modifié : {0} personnes seront à nouveau sollicitées. | Horario cambiado: se volverá a preguntar a {0} personas. |
| attendeesSkipped | Eklenemeyenler: {0} | Not added: {0} | Non ajoutés : {0} | No añadidos: {0} |
| inviteMailFailed | Kişi eklendi ama davet postası gönderilemedi. | The person was added but the invitation e-mail was not sent. | Personne ajoutée, mais l'invitation n'a pas été envoyée. | Persona añadida, pero no se envió la invitación. |
| minutesUnsaved | Kaydedilmemiş değişiklik var | Unsaved changes | Modifications non enregistrées | Cambios sin guardar |
| responseAccept | Katılacağım | I will attend | Je participerai | Asistiré |
| responseDecline | Katılamayacağım | I cannot attend | Je ne peux pas participer | No podré asistir |

| Anahtar | zh | ar | ru |
|---|---|---|---|
| errorManageNotAllowed | 只有组织者或获授权的管理者可以更改此会议。 | لا يمكن تغيير هذا الاجتماع إلا للمنظم أو لمدير مخوّل. | Изменить совещание может только организатор или уполномоченный руководитель. |
| errorResponseClosed | 会议已结束，无法再更改回复。 | انتهى الاجتماع؛ لم يعد بالإمكان تغيير الرد. | Совещание завершено; ответ изменить нельзя. |
| errorTimeChanged | 会议时间已更改。请查看新时间并重新回复。 | تغيّر وقت الاجتماع. راجع الوقت الجديد وأجب مرة أخرى. | Время совещания изменилось. Проверьте его и ответьте снова. |
| errorMinutesNotStarted | 会议开始前不能发布纪要。草稿已保存。 | لا يمكن نشر المحضر قبل بدء الاجتماع. حُفظت المسودة. | Протокол нельзя опубликовать до начала совещания. Черновик сохранён. |
| errorMinutesEmpty | 没有可发布的纪要。 | لا يوجد محضر للنشر. | Нет протокола для публикации. |
| errorDecisionReferenceInvalid | 决定不匹配。请刷新后重试。 | لم يتطابق أحد القرارات. أعد التحميل وحاول مجددًا. | Решение не найдено. Обновите страницу и повторите. |
| errorOnlineUrlInvalid | 链接必须以 https:// 开头。 | يجب أن يبدأ الرابط بـ https://. | Ссылка должна начинаться с https://. |
| errorFollowUpTaskInvalid | 所选任务之一已无法转入。 | لم يعد بالإمكان ترحيل إحدى المهام المختارة. | Одну из выбранных задач больше нельзя перенести. |
| pastDateWarning | 该日期已过。会议会保存，但不发送邀请。 | هذا التاريخ في الماضي. سيُحفظ الاجتماع دون إرسال دعوة. | Эта дата в прошлом. Совещание сохранится без приглашений. |
| responsesWillReset | 时间已更改：将重新询问 {0} 人。 | تغيّر الوقت: سيُطلب الرد مجددًا من {0}. | Время изменено: повторный запрос получат {0} чел. |
| attendeesSkipped | 未添加：{0} | لم تتم إضافتهم: {0} | Не добавлены: {0} |
| inviteMailFailed | 已添加人员，但邀请邮件未发送。 | أُضيف الشخص لكن لم تُرسل رسالة الدعوة. | Участник добавлен, но приглашение не отправлено. |
| minutesUnsaved | 有未保存的更改 | تغييرات غير محفوظة | Есть несохранённые изменения |
| responseAccept | 我会参加 | سأحضر | Я буду участвовать |
| responseDecline | 我无法参加 | لا أستطيع الحضور | Я не смогу участвовать |

`errorMinutesNotStarted` metnindeki "Taslak kaydedildi" yalnız kayıt gerçekten olduysa gösterilir.

---

## 9. Onaylı kurallarla çelişkiler

Hiçbiri kendiliğinden çözülmüş sayılmaz. Paket revizyonu ve sahip onayı olmadan uygulanmaz.

| No | Onaylı kural | Bu taslak | Ne gerekir |
|---|---|---|---|
| 1 | R1-D15 ve S28-8: gören ve anahtarı olan katılımcı değiştirebilir (`Paket` 1375, 4176) | Karar 1: katılımcı değiştiremez | R1-D15'e "yönetme" kuralı; S28-8 beklentilerinin 9 komutta değişmesi |
| 2 | §24.7 sırası: S28, S13, S14, S25, S15, S16, S17 | S13, S15 ve S16 10 Ocak sonrasına kayıyor; araya OC dilimleri giriyor | Sıra onayı |
| 3 | Yönetici kararı §5.7: tür listesi yüklenmeden önce beş yazılım işi biter (gizlilik ve zorunlu yoklama dahil) | Karar 4: 10 Ocak'ta 4–6 tür elle girilir; ikisi henüz yok | Bu kuralın elle girilen türleri kapsamadığının teyidi. Kapsıyorsa S15 ve S16 10 Ocak'tan önce ister |
| 4 | §24.2: tutanak e-postası, dış katılımcı ve posta metni kapsam dışı; posta şablonu ertelenmiş | Karar 8 ve 10 sonraya; OC-07 posta şablonunu değiştiriyor | §24.2 metninin güncellenmesi |
| 5 | S25-1: tür değişince form, listeyi değiştirmeden önce sorar | Karar 12: sormaz, elle yazılanı korur | S25-1 metni |
| 6 | §25: `UpdateMeeting` yol `a`'ya S15'te geçer; `CancelMeeting` bilinen borçta kalır | OC-06 ve OC-07 bunları öne alır | §25 satırları |
| 7 | §23.3: oran davet yanıtı ya da yoklamadan türetilir (`Paket` 878) | OC-17: oran yalnız yoklamadan; yanıt ayrı | Soru A3 |
| 8 | §4: `Location` fiziksel yer ya da bağlantıdır | OC-10: bağlantı ayrı alan | §4 alan listesi |
| 9 | S6 / K4: yayımda başlangıç kuralı yok | Karar 13: başlamadan yayımlanamaz | §13'e yeni ret satırı |
| 10 | S5 / K5: yanıt planlı toplantıda hep verilir; saat değişince sıfırlanmaz | OC-05 bitişte kapatır, OC-06 sıfırlar | K5 metni |
| 11 | S25 ancak Q23 cevaplanınca başlar; Q28 açık | S25-A çekirdekte | Q23 ve Q28 cevabı, 10 Ocak için şart |

**Prototiple farklar:** yönetici saati değiştirirse prototip düzenleyenin yanıtını da sıfırlıyor, bu taslak koruyor. Başlamamış
tutanakta prototip yalnız uyarıyor, karar 13 engelliyor.

---

## 10. Başka modüllerde gereken izinler (XMC-001)

| No | Yer | Neden | Dilim | Ne isteniyor |
|---|---|---|---|---|
| 1 | Ortak posta şablonları (`Seed`), bildirim modülü | Eski saat, iptal nedeni | OC-07 | Dosyaya toplantı şablonları için yazma izni |
| 2 | Ortak kütüphane `CentralAuditPlatformValues.cs` | Toplantı denetim kategorisi | S25-A | Tek satır (Q23) |
| 3 | Platform ortak `AuditEnums.cs` | Aynı kategori | S25-A | Q13 CT kararıyla verildi; ortak eşi Q23'ü bekler |
| 4 | Görevler (MOD-0024) | İş sahibini ve tarihini görme kuralı | OC-15 | Değişiklik yok, yalnız okuma |
| 5 | Çalışma saatleri (`IWorkingHoursProvider`) | Kiracı saat dilimi | OC-03 | Değişiklik yok, yalnız okuma |
| 6 | Yetki (MOD-0018) | `read-all` ve `update` hangi rollerde olacak | OC-01 | Rol ataması; kod yok |
| 7 | Canlı ortam | Hatırlatma için arka plan işleri (BL-536) | sonra | Ayar kararı |
| 8 | Kullanıcı kaydı | Kişinin kendi saat dilimi | sonra | Yeni alan |
| 9 | Görev Merkezi | Davet kartında yer ve bağlantı | sonra | Kart alanı; bugünkü sözleşme değişmez |

`ocelot.json` değişmez: yeni uç açılmıyor, var olan uçlar genişliyor.

---

## 11. Prototipteki alanlar: nerede girilir, nerede görünür

"Etiket": 1 = 10 Ocak'ta var, 2 = hemen sonra, 3 = daha ileride. "Bugün var" kodda bulunan demektir.

| Alan | Etiket | Nerede girilir | Nerede görünür | Dilim | Eksik ya da not |
|---|---|---|---|---|---|
| Tür | 1 | Form | Form, liste, ayrıntı, posta, rapor | bugün var | — |
| Başlık | 1 | Form | Her yerde | bugün var | Değişince haber gitmez (sonra) |
| Tarih ve başlangıç | 1 | Form | Liste, takvim, ayrıntı, posta, rapor | OC-03, OC-09 | — |
| Süre | 1 | Form | Form, liste, ayrıntı | OC-09, OC-15, OC-16 | Takvimde bitişle görünür |
| Saat dilimi | 1 | Kiracı ayarı | Form, ayrıntı, posta | OC-03, OC-09, OC-15 | **Eksik:** kişinin kendi dilimi hiçbir yerde girilmiyor; prototipteki "Londra'daki katılımcı" satırı yapılamaz |
| Katılımcılar | 1 | Form, ayrıntı | Ayrıntı, takvim dosyası, rapor sayısı | OC-04, OC-09 | Listede kişi sayısı görünmüyor |
| Davet edilemez nedeni | 1 | Sunucu üretir | Form, ayrıntı | OC-04 | — |
| Yer | 1 | Form | Ayrıntı, liste, posta | OC-10, OC-16 | — |
| Çevrimiçi bağlantı | 1 | Form | Ayrıntı, liste rozeti, posta, takvim dosyası | OC-10 | Görev Merkezi davet kartında yok |
| Gündem satırı | 1 | Form, ayrıntı | Form, ayrıntı, tutanak | S25-C, OC-12, S17-B | Postada yok (sonra) |
| Açıklama | 1 | Form | Ayrıntı | bugün var | Postada yok (sonra) |
| Önceki toplantı | 1 | Form, devam penceresi | Ayrıntı | OC-11 | — |
| Taşınacak açık işler | 1 | Devam penceresi | Gündem, bağlı işler | OC-11 | — |
| Geçmiş tarih uyarısı | 1 | — | Form, kayıt bildirimi | OC-08 | — |
| Kime haber gidecek özeti | 1 | — | Form | OC-06, OC-09 | — |
| Yanıtım | 1 | Ayrıntı, takvim, Görev Merkezi | Ayrıntı, liste, takvim | OC-05, OC-16 | Yanıtın ne zaman verildiği saklanmıyor |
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
| Seçilmeyenlere "Katıldı" yaz | 1 | Tutanak | Tutanak | OC-13 | Seçilmiş olanları değiştirmez |
| Düzeltme nedeni | 1 | Düzeltme kipi | Sürüm geçmişi | OC-14 | — |
| Sürüm listesi | 1 | — | Tutanak | bugün var | Eski sürümün içeriği açılmıyor (2) |
| Tür: ad, gündem satırları, iş türü | 1 | Tür ekranı | Tür ekranı, form | bugün var | — |
| Tür: zorunlu yoklama | 1 | Tür ekranı | Tür ekranı, tutanak | S14, S16 | 10 Ocak'ta etkisiz; öyle yazar |
| Tür: kalite kaydı, e-imza | 1 | Tür ekranı | Tür, ayrıntı, tutanak | S14 | Etkisiz; öyle yazar |
| Rapor: sayılar, oran, geciken iş | 1 | Dönem süzgeci | Rapor, dışa aktarma | OC-17 | — |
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
| Çakışma ve izin uyarısı | 2 | — | Form | dilimi yok | §5.7: yalnız uyarı |
| Tutanak yayımlandı haberi | 2 | Yayım | Posta | dilimi yok | Karar 8 |
| Belki, saat önerme, dış kişi kaydı, PDF | 3 | — | — | dilimi yok | — |

**Prototipte olmayan ama eksik olan:** toplantının görünen numarası (RCS-001) hiçbir yerde yok; paket ön eki sonraya bıraktı
(`Paket` Q12). Taslak tutanak bugün toplantıyı gören herkese açık (`QH/MeetingQueryHandlers.cs:361-383`); prototip yalnız
düzenleyene ve yöneticiye gösteriyor.

---

## 12. Açık sorular

**Sahibe yeni sorular (13 kararın dışında):**

| No | Soru | Öneri |
|---|---|---|
| A1 | Karar 1 tutanak yazmayı da kapsasın mı? Toplantıya katılan sekreter tutanak yazabilsin mi? | Evet, yazabilsin: tutanak ayrı yetkidir, karar 1'in dışında kalsın |
| A2 | "Tüm toplantılar yetkilisi" kim? Bugünkü `read-all` + `update` birlikte sayılsın mı? | Evet; yeni yetki açılmasın |
| A3 | Katılım oranı davete yanıt verenleri mi, gerçekten katılanları mı saysın? | Gerçekten katılanları; yanıt oranı ayrı satır olsun |
| A4 | Farklı ülkedeki katılımcıya posta 10 Ocak'ta şirket saatiyle, dilim adı yazılı gitsin mi? | Evet; kişisel dilim sonra |
| A5 | Taslak tutanağı kimler görsün? | Yazma ya da yayımlama hakkı olanlar; 10 Ocak'a alınırsa OC-13'e +1–2 saat |
| A6 | §5.7'deki "önce beş iş" kuralı elle girilen 4–6 türü de kapsıyor mu? | Kapsamasın; gizlilik ya da zorunlu yoklama isteyen tür girilmesin |

**Paketten kalan, 10 Ocak için cevap isteyen:** Q23 (ortak kategori satırı) ve Q28 (denetim kaydında başlık ve açıklamanın değeri
mi, yalnız adı mı). İkisi cevaplanmazsa S25-A ve ona dayanan dilimler başlamaz.

**Doğrulanmayanlar:** hiçbir hata ekranda denenmedi; canlıdaki tür sayısı, posta ayarı, arka plan işleri ve kiracı saat dilimi
ölçülmedi; saatler ölçüm değildir; çeviriler ana dil denetiminden geçmedi.
