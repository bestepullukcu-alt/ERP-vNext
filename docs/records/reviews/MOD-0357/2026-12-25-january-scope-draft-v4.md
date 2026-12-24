# MOD-0357 Ocak kapsam taslağı, 4. sürüm: bağımsız inceleme

| Alan | Değer |
|---|---|
| İncelenen | `execution/domains/management-governance/work-packs/meetings/JANUARY-2027-SCOPE-DRAFT.md` |
| sha256 | `861316b16cbe736d59aecc229541ef44fc6ca157e54f1257260773cd9edcb449` (dosyada yeniden ölçüldü) |
| Önceki inceleme | `docs/records/reviews/MOD-0357/2026-12-25-january-scope-draft.md` (3. sürüm, B-01…B-12) |
| Yöntem | Salt okunur. Kod, testler, paket ve taslak okundu; hiçbir şey çalıştırılmadı |
| **Sonuç** | **KOŞULLU** |

**Koşullar:** Y-01, Y-02 ve Y-03 taslakta düzeltilmeli. Üçü de metin ve küçük kapsam düzeltmesidir; plan yeniden yapılmaz.
Y-04 ve Y-05 sahibe soru gitmeden önce yazılmalı. Kalanlar düşük önemlidir.

Kısaltmalar taslaktakilerle aynıdır (`CH`, `P`, `J`, `V`, `Paket`). `T` = `services/Diten.Platform/tests/Diten.Platform.Application.Tests`.

## 1. B-01…B-12 kapandı mı

"Kapandı", taslak metninin bulguyu karşıladığı anlamına gelir; kod henüz yazılmadı.

| Bulgu | Durum | Not |
|---|---|---|
| B-01 boş tutanak | Kapandı | Sunucu ve ekran kuralı, sabotaj var. Yan etkisi Y-03 |
| B-02 yanıltan "Düzeltme" | Kapandı | OC-14a A'da; değişmeyen içerik gönderilmez |
| B-03 listede "Düzenle" | Kapandı | OC-02 kapsamı ve 6. kabul maddesi |
| B-04 yarım devam toplantısı | Kapandı | OC-11a kişileri taşır. Tekrar açma tarafı ayrı sorundur: Y-01 |
| B-05 başka modülün dosyası | Kapandı | §10 izin 3, OC-01 dosya listesi |
| B-06 aynı dosyalar | Kapandı | "A tek sıra yürür" |
| B-07 saatler | Kapandı | "Pay yok", iki tahmin, iniş sırası. Paket işiyle toplamı eksik: Y-05 |
| B-08 tür kuralı | Kapandı | Başlama şartı ve soru 1 |
| B-09 eksik çelişkiler | Kapandı | §9, 14–16. satırlar |
| B-10 hazır öznitelik | Kapandı | OC-04'te adıyla |
| B-11 yardım metni | Kapandı | — |
| B-12 bozulan test | **Kısmen** | Yarış testi yazıldı; ikinci test dosyası eksik: Y-03. 3. sürüm incelemesi de bunu görmemişti |

## 2. §13'teki itirazlar haklı mı

| İtiraz | Karar | Dayanak (okundu) |
|---|---|---|
| B-03: düğme yalnız `update` anahtarı olanda çalışır | Haklı | `V/Edit.cshtml:11` |
| B-07: saatler tahmindir, iki sütun yan yana durur | Haklı | "1–1,5 saat" farkı altı işte de tutuyor. Fark ölçümle kapanmadı, iki sütun doğru çözüm |
| B-08: kural `Paket` 1292'de, "before the list loads" | Haklı | Cümle orada ve listenin yüklenmesinden söz ediyor; elle girişi anmıyor. Teyit istemek doğru |
| B-09: `RSVP` değişiklikte teste bağlı değil, pakette kural yok | Haklı | `RSVP` yalnız `T/Meetings/MeetingIcsBuilderTests.cs:88, 112-113, 244`'te sınanıyor: yalnız davet ve iptal. Pakette tek geçiş 3768, o da bugünkü satırı anlatıyor |
| B-12: aynı test boş taslak da yayımlıyor | Haklı, ama eksik | `T/Meetings/MeetingReadVersionRaceMongoTests.cs:104-115`. Y-03'e bakın |
| OC-19: saati değişmiş kayıtta işaret yoktur | Haklı | İptal rozeti `J/form.js:235-241`; saat değişikliği için işaret görülmedi |
| OC-19: "ikisini de OC-04'ün uyarısı kapatır" | **Yalnız oluşturma formunda** | Devam toplantısı penceresinde kapanmıyor: Y-01 |

## 3. Yeni bulgular

### Y-01 (YÜKSEK): İptal edilmiş devam toplantısı yine sessizce "açıldı" denir

- **Taslak:** OC-04 "Sınır" cümlesi (satır 472-473) ve OC-19'un çelişki tablosu, iptal edilmiş devamın S28'in 409 mesajıyla
  söyleneceğini yazıyor ("Kişi sessiz hata değil, açık mesaj görür").
- **Paket başka diyor:** 409 yalnız devam bağlantısı **henüz yazılmamışsa** döner (`Paket` 4397-4403). Bağlantı varsa cevap
  "200 … whatever the meeting's lifecycle"dır (`Paket` 4404-4405; testi 4303-4306; iş emri `MG-MEET-S28-P3-v0.2.md:158`).
  Normal açılan her devam toplantısında bağlantı vardır. 409, yarıda kesilmiş açılışa özgüdür.
- **Kullanıcı ne yaşar:** devam toplantısını iptal eder, aynı başlık ve saatle yeniden açar. Pencere "planlandı" der ve iptal
  edilmiş toplantının sayfasına götürür; davet gitmez (`J/follow-up-dialog.js:95-109`). Saati sonradan değişmiş devamda da aynı.
  OC-19 bu yolu kapsam dışı bıraktığı için B'de de düzelmez.
- **Öneri:** iki cümle düzeltilsin. Küçük çözüm OC-11a'ya eklenebilir (aynı dosya): cevap 201 değilse pencere dönen kimliği okur,
  OC-04'ün karşılaştırmasını yapar ve aynı uyarıyı gösterir. `MeetingsApi` HTTP durumunu zaten döndürüyor (`J/api.js:32`). Kabul
  maddesi ve sabotajı eklenmeli. Kaba tahmin: yarım ile bir saat. Yapılmayacaksa §1'deki bilinen sınırlara yazılmalı.

### Y-02 (ORTA): Aynı beş değer, farklı kişiler: uyarı çıkmaz, yeni kişilere davet gitmez

- **Kanıt:** OC-04 uyarısı durum, başlangıç, bitiş, başlık ve türe bakıyor. Var olan kayıtta sunucu istekteki katılımcıları,
  yeri ve açıklamayı yazmıyor, posta göndermiyor (`CH/MeetingCommandHandlers.cs:152-155, 171-189, 198-200`).
- **Kullanıcı ne yaşar:** aynı başlık ve saatle, başka kişilerle ikinci kez kaydeder. "Kaydedildi" denir; yeni kişiler ne
  toplantıdadır ne davet almıştır. OC-04'ün başlığı "Davet doğru kişiye gitsin" olduğu için bu boşluk A'ya aittir.
- **Öneri:** karşılaştırmaya "seçilen kişilerden cevapta olmayan var" ve "yer ya da açıklama farklı" eklensin. Cevap bu alanları
  taşıyor (`:28-59`). Uygun olmadığı için atlanan kişi aynı uyarıya düşmemeli; OC-04 atlananları zaten ayrı döndürecek. Gerçek çift
  tıklamada bütün alanlar aynıdır, uyarı çıkmaz.
- **Yazılmalı:** başlık kırpılarak kaydediliyor (`:139`); karşılaştırma kırpılmış başlıkla ve saatler **an** olarak yapılmalı.
  Yoksa sonunda boşluk olan başlık ya da farklı saat yazımı yanlış uyarı verir.

### Y-03 (ORTA): Boş tutanak kuralı ikinci bir test dosyasını da kırar

- **Kanıt:** `T/Meetings/MinutesCommandHandlerTests.cs` içinde `DraftRequest()` boş karar ve boş yoklama üretir (`:102-106`). Dört
  test bu boş taslağı yayımlıyor: yayım (`:222-236`), "Tamamlandı" (`:238-250`), ikinci yayım (`:281-296`) ve eski sürüm
  (`:311-325`). Yeni sıra "boş 400, sürüm 409" olduğu için sonuncusu 409 yerine 400 alır. Dosya, OC-13'ün listesinde yok.
- **Kırılmayan:** aynı dosyanın toplantısı dün başlamış (`:91`), "başlamamış" kuralı onu etkilemez. Yalnız yoklamalı yayım yapan
  `T/TimeEntry/TimesheetNotificationHttpMongoTests.cs:473-480` boşluk kuralına takılmaz; oradaki sabit tarihin yeni saat
  denetimiyle sonucu **doğrulanmadı**.
- **Öneri:** iki dosya OC-13'ün listesine yazılsın; dört teste bir karar eklensin, beklenen kodlar değişmesin.
- **Düzeltme ucunun sırası da yazılmalı:** `:402-417` yayımlanmamış tutanağı boş içerikle düzeltip 409 bekliyor. Boşluk denetimi
  "yayımlanmamış 409"dan sonra gelmeli.

### Y-04 (ORTA): İniş sırasının 1. ve 4. satırı kullanıcı etkisini eksik söylüyor

- **1. satır (OC-06 iner):** "eski Katılacağım durur" doğru ama yarım. Takvim dosyası bugünkü gibi her değişiklikte yanıtı
  sıfırlar; yani kişinin takvimi yeniden sorar, sistem ise eski yanıtı gösterir. Yalnız yer değişince de sorar. Ayrıca §1'deki "Saat
  değişince herkese yeniden sorulur" cümlesi ve gösterimin 5. adımı birlikte düşer; satıra yazılmalı.
- **2. satır (yanıt çubuğu iner):** takvim ve Görev Merkezi yalnız **bekleyen** davet kartını gösteriyor (`J/calendar.js:23-26,
  198-202`). Yanıtını değiştirmek isteyen için yol kalmaz; OC-06 da inmişse saat değişse bile kart geri gelmez. "Oradan verir"
  cümlesi yalnız ilk yanıt için doğrudur. Bitmiş toplantıda yanıtın kapanması (`MEETING_RESPONSE_CLOSED`) çubukla mı iniyor,
  kalıyor mu, yazılmamış.
- **4. satır (OC-13'ün iki parçası iner):** "metinsiz karar kaydı durdurur" kuralının ne olacağı yazılmamış. Düşerse karar sessizce
  kaybolmaya devam eder (`J/minutes-editor.js:286-288`). Kuralın OC-14a'ya geçmesi önerilir. "Başlamamış" denetimi ucuzdur ve
  yanlış yayım toplantıyı kalıcı olarak "Tamamlandı" yapar; "kaydeder"den ayrı ve daha geç inmesi önerilir.

### Y-05 (ORTA): İniş sırası paket işini hesaba katmıyor

- Paket işi 6–12 saattir ve A'dan önce gelir; iniş tablosu onu saymaz. Hesap: her şey indiğinde üst uç 50 / 53,5'tir; paket işiyle
  **62 / 65,5** olur. Yani 60 saat, paket işini de kapsıyorsa üst uçta **hiçbir** iniş yeterli değildir.
- Paket işi sayılmazsa 60'ın altına bu taslağın tahmininde 2. satırda (59), inceleyenin tahmininde 4. satırda (57,5) inilir.
- **Öneri:** 60 saatin paket işini kapsayıp kapsamadığı tek cümleyle yazılsın; soru 2 bu sayılarla sorulsun.

### Y-06 (DÜŞÜK): OC-11a doğru kurulmuş, iki ek gerekir

- Yol doğru: açan kişi hem listede hem S28 kuralında yer alsa da tek satır yazılır ve "Katılacak" olur (`Paket` 4470-4498;
  `CH/MeetingCommandHandlers.cs:172-181`). Düzenleyen ikinci kez yazılmaz.
- `Paket` 4299-4301, "hiçbir ekran bu isteği göndermez, pencere kişi göndermez" gerekçesine dayanıyor. OC-11a bunu değiştirir.
  Davranış bozulmaz: pencerenin gönderdiği listede adı olan herkes kaynağın katılımcısıdır. Yine de §9'a bir satır gerekir.
- 1. kabul maddesi "açan dışındakilere davet gider" diyor; beş kişinin hepsinin uygun olduğu koşulu ve açanın satırının
  "Katılacak", ötekilerin "Yanıt bekliyor" olduğu ölçülmeli. Pencere, "Katılmayacak" demiş kişiyi de çağırır; bu bilinçli seçimse
  yazılmalı.

### Y-07 (DÜŞÜK): Boş ekranda "Taslağı kaydet" de engelleniyor

Kaydedilmiş taslağını tamamen silmek isteyen kişi bunu artık yapamaz. Bugün sunucu boş taslağı kabul ediyor
(`MinutesCommandHandlerTests.cs:110-123`). Yayım engeli yeterlidir. Öneri: hiç taslak yokken kaydı engelle, var olan taslağın
boşaltılmasına izin ver.

## 4. Toplamlar

Dilim satırları betikle toplandı.

| Toplam | Taslakta | Hesap | Sonuç |
|---|---|---|---|
| A, bu taslak (13 dilim) | 42–67 | 42–67 | Doğru |
| A, inceleyen | 45,5–72,5 | 45,5–72,5 | Doğru |
| B (14 dilim) | 44–69 | 44–69 | Doğru |
| B, OC-19 inceleyen saatiyle | 44–70 | 44–70 | Doğru |
| A ile B | 86–136 | 86–136 | Doğru |
| İniş üst uçları | 62/66,5 · 59/63,5 · 57/61,5 · 53/57,5 · 50/53,5 | aynı | Doğru; paket işi hariç (Y-05) |

Dokuz yeni A dilimi sayısı da tutuyor (OC-01, 02, 03, 04, 06, 10a, 11a, 13, 14a). Y-01 ve Y-02 eklenirse A yaklaşık bir saat artar;
bu bir tahmindir.

## 5. Okundu, denenmedi, doğrulanamadı

- **Okundu:** taslağın 3. ve 4. sürüm farkı (çok uzun birkaç satır kısaltılmış hâliyle), yukarıda satırı verilen kod, test ve paket yerleri.
- **Denenmedi:** hiçbir ekran, test, servis, posta ya da takvim programı. Y-01 ve Y-02 kod ve paket okumasından çıkarımdır.
- **Doğrulanamadı:** saatlerin gerçekçiliği; Outlook ve Gmail davranışı; Zoom ve Teams adres yolları; çevirilerin doğruluğu; canlıdaki
  tür sayısı ve posta ayarı; zaman çizelgesi testindeki sabit tarihin "başlamamış" kuralıyla sonucu.
