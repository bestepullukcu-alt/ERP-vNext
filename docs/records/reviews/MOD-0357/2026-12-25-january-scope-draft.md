model: Opus 5.6 (claude-opus-5-6) · oturum: CT · Toplantılar oturumunun inceleme alt ajanı (ayrı bağlam; taslağı yazmadı)

# MOD-0357 — 10 Ocak 2027 kapsam taslağı, bağımsız inceleme

- **Hedef:** `execution/domains/management-governance/work-packs/meetings/JANUARY-2027-SCOPE-DRAFT.md`
- **İncelenen sha256:** `6957a42453b897d88ab631185941cdb2f183f76e848505b4477160abdab58baa`
- **Kod:** HEAD `2b3a2c455`. `services` ve `frontend`, taslağın yazdığı `57c14db06` ve `e41ae110e` ile aynı (`git diff` boş).
- **Paket:** sha256 `ee542bf9…5d57`, taslaktakiyle aynı.

## Sonuç: KOŞULLU

A'daki hatalar kodda gerçekten var ve toplamlar doğru. Ama A bu hâliyle biterse tutanakta geri dönüşü olmayan bir tuzak ve
yanıltıcı bir düğme kalır (B-01, B-02). Saatlerde pay yok (B-07). Önce B-01, B-02, B-03 ve B-04 taslakta düzeltilmeli.

Yollar: `CH`, `J`, `V`, `P`, `Mailer` taslaktaki kısaltmalardır.

## Bulgular

### B-01 · YÜKSEK · OC-13 boş tutanağı tek onayla yayımlatır, geri dönüşü yok

- **Kanıt:** Bugün taslak yokken "Yayımla" hiçbir şey yapmıyor (`J/minutes-editor.js:303-305`). OC-13 önce kaydeder, "hiç taslak
  yokken de çalışır" (taslak 507). Sunucu boş yoklama ve boş karar listesini kabul edip taslak oluşturur
  (`CH/MinutesCommandHandlers.cs:140-184`); yayım yalnız taslak satırı var mı diye bakar (`:262-267`). Yayım toplantıyı
  "Tamamlandı" yapar (`:341-343`); sonra düzenleme ve iptal 409 alır (`CH/MeetingCommandHandlers.cs:285-292`).
- **Sonuç:** Başlamış bir toplantıda boş sayfada "Yayımla"ya basıp onaylayan kişi boş tutanak yayımlar. A'da düzeltme olmadığı için
  kalıcıdır. Taslaktaki `MEETING_MINUTES_EMPTY` ekrandan hiç tetiklenmez, çünkü ekran önce boş taslağı kaydeder.
- **Düzeltme:** OC-13'e ekleyin: karar ve yoklama birlikte boşsa yayım 400 `MEETING_MINUTES_EMPTY` döner (kural sunucuda) ve ekran
  kayıt isteği de göndermez. Karar vereni seçili ama metni boş satır sessizce düşmesin (`J/minutes-editor.js:286-288`), uyarı
  versin. Sabotajlı test ekleyin.

### B-02 · YÜKSEK · OC-14a A'dan inince canlıda yanıltıcı "Düzeltme" düğmesi kalır

- **Kanıt:** Yayımlı tutanakta düğme çizilir (`J/minutes-editor.js:92`), alanlar kilitlidir (`:102, 138, 147`). Pencere neden ister,
  **aynı içeriği** gönderir ve "düzeltildi" der (`:317-347`). Sunucu yeni sürüm yazar (`CH/MinutesCommandHandlers.cs:445-459`).
- **Sonuç:** Kişi kararı düzelttiğini sanır; kayıtta içeriği aynı, nedeni yazılı sahte bir sürüm kalır. Taslak bunu yalnız "ekrandan
  düzeltilemez" diye anlatıyor (40-41, 169-170). Kabul maddeleri (521-530) bu düğmeyi A için ele almıyor.
- **Düzeltme:** OC-14a'yı A'ya geri alın (6. soru). Alınmazsa OC-13 bu düğmeyi gizlemelidir.

### B-03 · ORTA · Listedeki "Düzenle" herkese görünmeye devam eder

- **Kanıt:** Liste düğmeyi koşulsuz çizer (`J/index.js:271-274`). OC-02 bunu açıkça dışarıda bırakıyor (taslak 350), OC-16 C'dedir.
  Ama §1 "başkası düğmeyi görmez" diyor (40-41). Paket §24.6 "A control the reader cannot use is not rendered" (UAS-001) diyor.
- **Sonuç:** §1'deki söz yanlış; paket kuralıyla çelişki §9'da yazmıyor. Bugün düğme çalışıyor, OC-01'den sonra reddedecek; yani
  sorunu A büyütüyor.
- **Düzeltme:** `MeetingListItemDto`'ya `CanManage` ekleyip liste düğmesini OC-02'ye alın (tahminim +0,5–1 saat). Olmazsa §1'i
  düzeltin ve sapmayı §9'a yazın.

### B-04 · ORTA · OC-01, düzenleyen olmayanın açtığı devam toplantısını yarım bırakır

- **Kanıt:** Devam toplantısının düzenleyeni kaynağın düzenleyenidir (`CH/MeetingFollowUpCommandHandlers.cs:80-90`); pencere kişi
  göndermez (`J/follow-up-dialog.js:85-95`). S28 açanı yalnız katılımcı yapar (Paket Q25, satır 1213). OC-01'den sonra katılımcı
  kişi ekleyemez (403).
- **Sonuç:** Sekreter devam toplantısını açar; toplantıda iki kişi kalır ve sekreter kimseyi ekleyemez. Bugün `update` ile
  ekleyebiliyor. Çözümü olan OC-11 B'nin dördüncü sırasında. Bağ taslakta yazmıyor.
- **Düzeltme:** OC-11'i OC-01'in şartı yapın ya da bilinen sınır olarak §1 ve §4.2'ye yazın. En azından OC-11'i B'nin başına alın.

### B-05 · ORTA · "A katmanı başka modülün koduna yazmaz" doğru değil

- **Kanıt:** Rol ekranı eylem adlarını kendi sözlüğünden okur; örnek `series-manage` satırı
  `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml:286`. `manage-all` için bu dosyaya ve o ekranın yedi dil
  dosyasına satır gerekir. Taslak "rol ekranı metni"ni OC-01'e koyuyor (329), ama §10 satır 3 bunu izin olarak istemiyor ve 901.
  satır tersini söylüyor.
- **Düzeltme:** §10 satır 3'e bu dosyalar için yazma izni ekleyin (XMC-001, `Governance` / MOD-0018); 901. satırı düzeltin.

### B-06 · ORTA · Aynı dosyaya yazan işler bağ sütununda görünmüyor

- **Kanıt (taslağın kendi dosya listeleri):** `CH/MeetingCommandHandlers.cs`: OC-01, 02, 04, 19, 06. `J/form.js`: OC-02, 10a, 04,
  06. `P/MeetingModels.cs`: OC-01, 02, 04, 13. `J/api.js`: OC-01, 02, 13. Toplantı dil dosyaları neredeyse hepsinde. OC-04, OC-19
  ve OC-13 için "Dayandığı" yalnız S28-P4 diyor; aynı dosya notu yalnız OC-10a'da var. OC-04 ile OC-19 aynı işleyicinin aynı
  bölümünü değiştirir.
- **Sonuç:** Tabloya bakıp üç işi paralel dağıtan kişi çakışma üretir.
- **Düzeltme:** S28'den sonra A'nın tek sıra yürüyeceğini yazın. Paralel gidebilecek tek iş OC-03'tür; S28'in izinli dosyalarında
  `Mailer` ve takvim dosyası üreticisi yok.

### B-07 · ORTA · Saatler toplam olarak doğru, içerik olarak iyimser

- **Toplama:** A 38–59, B 44–70, A+B 82–129. Üçü de tutuyor. S28 14–22 de tutuyor.
- **İyimser duranlar (benim tahminim, ölçüm değil):**

| İş | Taslak | Benim tahminim | Neden |
|---|---|---|---|
| S28 (dört iş) | 14–22 | 14–22 | Değiştirmedim |
| OC-03 | 3–4 | 4–6 | Rapor 1 yalnız saat için 3–5 (#2), Rapor 2 öneri kapatma için ayrıca 0,5–1 diyor; üstüne uyarı ve elle Outlook denemesi var |
| OC-01 | 4–7 | 5–8 | 9 komut × rol matrisi, rol ekranı sözlüğü (B-05) |
| OC-02 | 3–6 | 4–7 | Yanıt çubuğu tek başına 3–4 (Rapor 1 #4); düğmeler, düzenle sayfası, Görev Merkezi, liste düğmesi (B-03) |
| OC-10a | 2–3 | 2–4 | Yeni dosya, yedi dil, güvenlik testi |
| OC-04 | 4–6 | 6–8 | Yalnız ekleme daveti 3–5 (Rapor 1 #1); atlananlar, geçmiş kuralı, arama izni ve eşzamanlı ekleme de var |
| OC-19 | 2–3 | 3–5 | Gerçek Mongo yarış testi ve onaylı S28-10 testlerinin değişmesi |
| OC-06 | 3–4 | 4–6 | İşlem, yeni depo metodu, kişi başına takvim satırı, iki posta programında deneme |
| OC-13 | 3–4 | 3–5 | B-01 eklenir |
| **Toplam** | **38–59** | **45–71** | |

- **Hiç sayılmayan:** sekiz yeni dilimin pakete yazılması, bağımsız paket incelemesi ve onay (taslak 811). Bu paketin R1 bölümü
  dokuz düzeltme turu gördü (Paket §24.7). Elle Outlook ve Gmail denemelerini kimin yapacağı da yazmıyor (314, 489).
- **Düzeltme:** "Boşluk en çok 1 saat" yerine "pay yok" yazın. Paket işini ayrı satır yapın. Kesme sırasını şimdiden belirleyin.

### B-08 · ORTA · A'nın başlaması kararsız bir kurala bağlı

- **Kanıt:** Tür olmadan toplantı açılamaz (`CH/MeetingCommandHandlers.cs:108-113`; Rapor 1 satır 20: 27 Ekim'de canlıda tür sayısı
  0). Taslak 875 ve 979, "önce beş iş biter" kuralının elle girilen türleri kapsamadığını yalnız soru olarak soruyor.
- **Sonuç:** Cevap "kapsar" olursa A'nın hiçbiri canlıda kullanılamaz.
- **Düzeltme:** Bunu 3 numaralı sorudan çıkarıp A'nın başlama şartı yapın.

### B-09 · ORTA · §9 çelişki listesi eksik

1. **OC-10a:** §24.2 Google Meet işini kapsam dışı sayar (Paket 1343). Taslak bunu dilim içinde "yorumdur" diye yazıyor (395-397),
   ama §9'da satırı yok.
2. **OC-06, takvim dosyası:** `RSVP=TRUE` her zaman yazılır; kod bunu paket sözleşmesi diye anlatır ve test sabitler
   (`P/Services/MeetingIcsBuilder.cs:95-102`; `MeetingIcsBuilderTests.cs:85-88, 112-113`). Yalnız yer değişince "yeniden sormaz"
   deniyor, ama `RSVP` değerinin ne olacağı yazmıyor.
3. **OC-04:** kişi arama ucu bugün yalnız `create` ister (`MeetingsController.cs:253-257`). `update` sahibine açmak kişi rehberine
   erişimi genişletir; onay satırı yok.
4. **OC-02:** liste düğmesi sapması (B-03).

### B-10 · DÜŞÜK · OC-04 için hazır öznitelik var

`HasAnyPermission` Platform'da var (`services/Diten.Platform/src/Diten.Platform.API/Security/HasAnyPermissionAttribute.cs:16`) ve
kullanılıyor (`ESignatureSamplesController.cs:48`). Taslak "ayrıca yazılır" diyor (410). Hazır olanı adıyla yazın; elle denetim
yazılırsa "her eylem `[HasPermission]` ister" kuralı delinir.

### B-11 · DÜŞÜK · Olmayan yardım metni güncellenecek deniyor

Toplantı sayfalarının yedisi de yardım defterinde "metni yok" durumda (`docs/roadmap/backlog/page-help-ledger.md:134-140`); dil
dosyalarında `Help.MEETING…` anahtarı bulunmadı. Yardımı getiren S13 C'dedir. §5 madde 7 ve OC-10a'daki "yardım metni" A'da yalnız
form altındaki cümle demektir; böyle yazın.

### B-12 · DÜŞÜK · OC-13 var olan bir testi bozar

`MeetingReadVersionRaceMongoTests.cs:99` toplantıyı üç gün sonraya kuruyor ve dosya yayım işleyicisini kullanıyor. Başlangıç kuralı
gelince değişmesi beklenir. Dilimin dosya listesine ekleyin.

## Soruların cevapları

**1. Gerekli mi, kanıt doğru mu?** Evet. §3'teki hataların A ve OC-14 satırlarını kodda tek tek okudum; dosya ve satırlar tutuyor:
sonradan eklenene davet yok, UTC saat, kilitli düzeltme, kaydedilmemişi almayan yayım, duruma bakan düğmeler, yeniden açılamayan
toplantı, bitmişe yanıt, her değişiklikte "yanıt bekliyor", sessiz atlama. Bir düzeltme: OC-19 tam sessiz değil. Form eski kaydın
ayrıntısına gider (`J/form.js:193-198`) ve orada "İptal" rozeti ile nedeni görünür (`:235-241`).

**2. Saatler.** B-07.

**3. Sıra ve bağlar.** Sıra uygun. Gizli bağlar: OC-01 → OC-11 (B-04), OC-13 → OC-14a (B-01, B-02), OC-02 → OC-16'nın düğme parçası
(B-03), A'nın tamamı → tür kuralı (B-08). Aynı dosyalar: B-06. OC-06 → S25-A bağı taslakta dürüst yazılmış ve onay isteniyor.

**4. Yazılmamış çelişki ya da izin.** B-03, B-05, B-09.

**5. OC-10a.** Evet, denetim zemini olmadan yapılabilir. Oluşturma ve güncelleme "Yer"i bugün de yazıyor
(`CH/MeetingCommandHandlers.cs:143, 267`); yazılan veri değişmediği için R1-D12 tetiklenmez. "Yer" pakette zaten "yer ya da
bağlantı"dır (Paket 242). Kural metni değişmez, ama yeni dilim onayı ve §9 satırı gerekir (B-09).
Güvenlik kuralı yeterli: https, izinli sunucu, toplantı kodu, `textContent`, `noopener noreferrer`. Üç not:
- Koruma yalnız ayrıntı sayfasındadır. Postada "Yer" süzülmeden gider (HTML olarak kaçışlı, `EmailTemplateRenderer.cs:30-37`);
  posta programı sahte bir adresi de tıklanır yapabilir. Bu bugün de böyle; bilinen sınır olarak yazın.
- Yol denetimi yalnız Meet için var. Teams ve Zoom için de toplantı yolu aranması iyi olur.
- `https://` olmadan yapıştırılan `meet.google.com/…` tıklanmaz ve kişi uyarılmaz. Meet'in kopyaladığı biçim denenmedi; kabul
  maddesi ekleyin.

**6. OC-14a inmeli miydi? Hayır. Tek öneri: OC-14a A'ya dönsün, OC-19 B'nin ilk sırasına insin.**
- Yanlış yazılmış karar, aynı düzenleyen, tür, başlık, başlangıç ve bitişle yeniden açılan toplantıdan çok daha sık olur (yargı).
- OC-14a yoksa kalıcı kayıt yanlış kalır ve düğme "düzeltildi" der. OC-19 yoksa kişi iptal rozetli eski kayda düşer; başlığı
  değiştirip yeniden açabilir.
- OC-19 onaylı S28-10 kuralını da değiştirir; inince A'dan bir paket değişikliği eksilir. OC-14a sunucuya dokunmaz.
- Kalan sessizliği OC-04 kapatır: dönen kayıt iptal edilmişse ya da saati farklıysa form "kaydedildi" yerine "Bu bilgilerle eski bir
  toplantı var, davet gitmedi" der (yaklaşık yarım saat, tahmin).
- Taslağın saatleriyle A 38–60 olur; uyarı eklenince üst sınır yaklaşık yarım saat aşılır.

**7. A bitince yarım ya da yanıltıcı kalanlar.** Boş tutanak yayımı (B-01); içeriği değişmeyen "Düzeltme" (B-02); listede reddeden
"Düzenle" (B-03); katılımcının açtığı eksik kişili devam toplantısı (B-04). Taslağın kendisinin yazdığı ve kabul edilebilir olanlar:
postada iptal nedeni yok; etkisiz tür kutuları (yalnız boş bırakılırsa); raporda "Katılım oranı" aslında yanıt oranı.

## Okunan, denenmeyen, doğrulanamayan

- **Okundu (bütün):** taslak; toplantı ve tutanak komut işleyicileri (tutanakta 60-95 ve 480 sonrası hariç), `Mailer`, takvim dosyası
  üreticisi, `J/form.js` (560'a dek), `J/minutes-editor.js`, `V/Details.cshtml`, `V/Edit.cshtml`; Meet raporu (uzun satırlar kısaltılmış).
- **Okundu (yalnız ilgili bölümler):** paket (§4, §16, §23.3, §24.2–§24.7, S28-8, S28-10; tamamı değil), Rapor 1 ve 2, dört S28
  prompt'unun izinli dosya satırları ve anahtar kelime taraması, denetleyici, depo, dizin, yetki eşitleme, rol ekranı sözlüğü.
- **Denenmedi:** hiçbir ekran, servis, test, posta ya da canlı site. Outlook ve Gmail davranışı, Google Meet'in kopyaladığı adres.
- **Doğrulanamadı:** canlıdaki tür sayısı; "önce beş iş" kuralının aslı (`docs/roadmap/plans/post-closure-program-2026-10-12.md` bu
  dalda yok); `X-MICROSOFT-DISALLOW-COUNTER` etkisi; B ve C dilimlerinin satır kanıtlarının çoğu.
- **Not:** Beş uzun komut çıktısı `~/.claude` altına kaydedildi; o dosyalar açılmadı. Dördünün kaynağı parça parça yeniden okundu,
  beşincisi (S28 prompt taraması) yalnız izinli dosya satırlarıyla sınırlı kaldı.
