# MOD-0357 Ocak kapsam taslağı, 5. sürüm: fark incelemesi

| Alan | Değer |
|---|---|
| İncelenen | `execution/domains/management-governance/work-packs/meetings/JANUARY-2027-SCOPE-DRAFT.md` |
| sha256 | `0f71e4724754dd80851759a10eb00be4bfb2bd6826311133d9681019335b5e13` (yeniden ölçüldü) |
| Kapsam | Yalnız 4. sürümden 5. sürüme fark (`3d99512d9` → `90b634e73`) ve onun dayandığı kod |
| Yöntem | Salt okunur; servis, test, tarayıcı çalıştırılmadı |
| **Sonuç** | **KOŞULLU**: tek koşul Z-01. Z-02…Z-04 düşük önemli |

Kısaltmalar taslaktakiyle aynıdır. `Mailer` = `services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/MeetingInviteMailer.cs`.

## 1. Y-01…Y-07

| Bulgu | Durum | Not |
|---|---|---|
| Y-01 iptal edilmiş devam | Kapandı | Pencere 201 dışında "planlandı" demez; `Paket` 4387-4405 ile uyumlu |
| Y-02 aynı bilgiler, farklı kişiler | Kapandı | 200 yeter. Alan karşılaştırmasından daha sade ve daha sağlam; önceki önerimden iyidir |
| Y-03 kırılan testler | Kapandı | Aşağıda §3 |
| Y-04 iniş etkileri | Kapandı | Üç satır da tamamlandı, "başlamamış" ayrıldı |
| Y-05 paket işi | Kapandı | Toplamlara girdi |
| Y-06 OC-11a ekleri | Kapandı | §9'un 17. satırı ve yeni 1. kabul maddesi |
| Y-07 boş taslağı kaydetmek | Kapandı | — |

## 2. Kural bütün davet yollarını kapsıyor mu

**201 şartı** iki ekranda da çalışır: form ve devam penceresi. HTTP durumu web katmanından değişmeden geçiyor ve `J/api.js:32` onu
veriyor. Kişi ekleme bu şarttan doğru biçimde muaf. **Öteki iki şart ise bütün "davet gitmedi" durumlarını yakalamıyor:**

### Z-01 (ORTA): Üç şart da tutarken davet gitmemiş olabilir

1. **Bir kısım kişinin adresi çözülemezse.** `Mailer` yalnız **hiç** adres bulunamazsa `Failed` döner (`Mailer:143-149`). Beş
   kişiden dördünün adresi bulunursa posta dördüne gider, sonuç başarılıdır; beşinci kişi ne `Failed`'da ne atlananlardadır.
   Satırı toplantıda durur, kendisine posta gitmez, ekran susar. "E-posta ulaşmadı" rozetinin bu kişide çıkacağına dair bir şey
   görülmedi.
2. **Bitmiş toplantı.** 201 döner, `Failed` değildir, atlanan yoktur. §5.3'ün yazılı üç şartına göre "davet edildi" denebilir;
   aynı bölümün tablosu ise tersini söyler (`PAST_MEETING`).
3. **Gidecek kimse yoksa** `Sent` de `Failed` de yanlıştır (`Mailer:137-140`). "Kaydedildi" doğru, "davet gitti" yanlıştır.

**Öneri:** kural ikiye ayrılsın. "Açıldı" için 201 yeter. "Davet gitti" için `Sent` doğru, `Failed` yanlış, atlanan ve
**adresi bulunamayan** kişi yok olmalı. Adresi bulunamayanlar için `Mailer` sonucuna küçük bir ek gerekir; `Mailer` OC-04'ün dosya
listesinde yok, eklenmeli. Bir kabul maddesi: iki kişiden birinin adresi yoksa ekran adını söyler. Kaba tahmin yarım ile bir saat. Ek
yapılmayacaksa §1'deki bilinen sınırlara yazılmalı.

### Z-02 (DÜŞÜK): Kapsam tablosunda iki yol eksik ya da gerekçesi yanlış

- **Görev Merkezi:** "davet yok, kural gerekmez" denmiş. Kural "planlandı" sözünü de yasaklıyor. Köprü, oluşturma cevabının
  200 ya da 201 olduğuna bakmadan hep 201 döndürüyor (`CH/MeetingTaskBridgeCommandHandlers.cs:470-490`). Aynı başlıklı ikinci bir
  görev aynı saatle planlanırsa iptal edilmiş eski toplantıya bağlanabilir ve ekran "planlandı" der. Nadirdir. Bilinen sınır
  olarak yazılması yeterli.
- **Düzenleyeni değiştirme:** yeni düzenleyene posta gider, sonucu okunmaz (`CH/MeetingCommandHandlers.cs:422-425`). §1'deki sınır
  yalnız "değişiklik ya da iptal postası" diyor; bu da eklenmeli.

### Z-03 (DÜŞÜK): Düzenle sayfası yeni dosyayı yüklemiyor

`J/form.js` üç sayfada yüklenir: Create (`:27`), Details (`:145`) ve **Edit** (`:26`). OC-04, `J/invite-outcome.js` için yalnız ilk
ikisini sayıyor. `form.js` dosyayı yalnız oluşturma ve kişi eklemede çağırırsa sorun çıkmaz; yüklenirken okursa Düzenle sayfası
kırılır. `V/Edit.cshtml` listeye eklenmeli.

## 3. On iki testlik liste

**Tam.** `services`, `tests` ve `frontend` altında yayım ve düzeltme çağrıları yeniden arandı; çağıran test dosyası yalnız üçtür.

| Dosya | Sayı | Kontrol |
|---|---|---|
| `MinutesCommandHandlerTests.cs` | 5 | `:170` doğru: benim listemde eksikti. Kalan yayımlarda karar ya da yoklama var, ya da taslak hiç yok |
| `MeetingReadVersionRaceMongoTests.cs` | 6 | Hepsi üç gün sonraki toplantıyı yayımlıyor; dördü ayrıca boş |
| `TimesheetNotificationHttpMongoTests.cs` | 1 | `T3_06`: toplantı 13 Ekim'e alınıyor, saat geri döndürülüp yayımlanıyor. Test saati servise `TimeProvider` olarak veriliyor (`TimeEntryTestHost.cs:453`), yani yeni denetim onu görür |

Bu sayı OC-13 içindir. OC-11a'nın kıracağı iki ekran testi (`meetings-follow-up.test.js:85, 109`) taslakta ayrıca ve doğru yazılmış.
Çalıştırılmadı; liste okumayla doğrulandı.

## 4. Toplamlar

| Toplam | Taslakta | Sonuç |
|---|---|---|
| A | 43–69 / 46,5–73,5 | Doğru (betikle) |
| Paket işi dahil | 49–81 / 52,5–85,5 | Doğru |
| B | 44–69 | Doğru (betikle) |
| A ile B | 87–138 | Doğru |
| OC-06'sız A | 40–64 / 42,5–67,5 | Doğru |
| İniş, A | 64/67,5 · 61/64,5 · 59/62,5 · 57/60,5 · 56/59,5 · 53/55,5 | Doğru |
| İniş, paket dahil | 76/79,5 · 73/76,5 · 71/74,5 · 69/72,5 · 68/71,5 · 65/67,5 | Doğru |

**Z-04 (DÜŞÜK):** Soru 2 "en kötü durumda 65 saat kalır" diyor; inceleyenin tahmininde bu 67,5'tir. "65–67,5" yazılmalı.

## 5. Denenmedi, doğrulanamadı

Hiçbir ekran, test ya da posta denenmedi. Saatler tahmindir. Yeni çevirilerin dil doğruluğu denetlenmedi. Z-01'in 1. maddesindeki
kişinin canlıda ne sıklıkta olduğu ölçülmedi.
