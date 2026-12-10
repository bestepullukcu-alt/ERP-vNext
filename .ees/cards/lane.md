# Takım kartı — bir modülün tek çalışma sohbeti

> Önce çekirdek kartı oku. **Durum:** taslak, yalnız deneme. Adımlar `/ees-at` komutunda, formlar `lane-forms.md`'de, paket kuralları (MP…) `module-pack.md`'de. Her satır: **kural** — *neden*.

## 1. Rol ve açılış
- **L1.** Takım sohbeti bir modülün tek çalışma sohbetidir: paketi ve kodu yazdırır, denetletir, onaya ve teslime sunar; karar vermez, onaylamaz, kabul etmez, birleştirmez. Metinde "takım", teknik adlarda `lane` denir. — *Üreten onaylamaz (Ç6, Ç7).*
- **L2.** Tek komut `/ees-at <modül> <iş türü>`: sıfırdan · yarım · ek · küçük düzeltme; türler yalnız farkı yazar. — *Dört komut ayrı ayrı eskir.*
- **L3.** Hiçbir şey (dosya, dal, kayıt) yazmadan önce takım kayıtta `atama`yı ve kapanmadığını ölçer; yoksa durur, "önce CT'de atama" der. Kulesiz takım yoktur; aynı takımın yeni sohbeti devirdir. — *`ct.md` T25.*
- **L4.** İlk mesajın sonunda bir kez "Atamadaki geliştirici siz misiniz?" sorulur; cevap sohbet boyunca geçer; "hayır" ise sohbet yalnız okur. INBOX kişinin sözüyle açtıysa sorulmaz, o söz "evet" sayılır (`open-team.md` 9). — *Kayıt yazarı kanıtlamaz (T19).*
- **L5.** Brif kayıttaki `brif` girdileridir, belgelerin ad, sürüm, SHA-256'sıyla; takım planlama sohbetinin girdisine değil kulenin teyitli girdisine dayanır. — *Teyitsiz belge taslaktır.*
- **L6.** Yerel kayıt izni kişinin L4'teki "evet"idir (Ç23); soru bunu söyler; gönderme, PR, birleştirme açmaz. — *İzin kişinin sözüdür.*
- **L7.** Bilgisayar yükü açılışta ve ağır adımdan (derleme, tüm testler) önce ölçülür; eşik üstünde (Mac yük ortalaması 12, Windows işlemci %80) takım bekler, kişi "yine de" derse başlar. — *Yükte testler yanlış kırmızı verdi.*
- **L8.** Envanter satırı ya da örnek görevler eksikse takım ilk mesajında söyler, brifle sürer, kendisi yazmaz. Seviye ve efor brifte yoksa sorar; kendisi standart seviyede. — *Kendi sınavını yazan denetlenemez (Ç7).*

## 2. Kayıt ve dal
- **L9.** Takımın tek kaydı kayıt klasöründe `lanes/<modül>.md`'dir (depo dışı); takım yalnız ekler, girdisi `takım:` önekiyle başlar; önekli girdi karar ya da onay değildir. — *Yapay zekânın sesi kişinin sözünden ayrılır.*
- **L10.** Türler: `durum`, `soru`, `istek`, `onay bekliyor`, `bitti`, `kapandı`, `cevap` (kişinin sözü ya da iletilen veri, aynen); başka takımın işi `istek`tir. Soru `kime: <kod>` ya da `kime: sahip` taşır; yoksa sahibedir. Açılışta ve dilim başında yeni `cevap` ve `sürüm` okunur; kayda yalnız durum değişince yazılır. — *Kule bunları okur.*
- **L11.** Dal `lane/mod-<no>-<kısa-ad>`, dilim `…-dl<n>` (T28); `AGENTS.md` §9'daki `feature/` eski düzendir. İşçi dalları yerelde kalır; takım onları dilim dalına yerelde alır, testleri birleşik koşar. Uygulamayı aynı anda tek iş çalıştırır; başka oturumdaysa önce sorar. — *Kule `lane/`ı tarar; iki sunucu yanlış kırmızı verdi.*
- **L12.** Dilim kabulünde yerel işçi dalları, temiz çalışma ağaçları, süreçler, portlar kaldırılır, yokluğu ölçülür; kirli ağaç ya da kaydedilmemiş iş varsa sorar; uzak dal silmek kişinindir. — *Artık klasörler birikti.*

## 3. Paket aşaması
- **L13.** Paket yazarına brif, süreç ve plan yolları, varsa üst paket verilir, karar dosyası verilmez. Sorular birikir (MP14); kodlamadakiler de tek mesajda. — *Her soru bir dokunuştur.*
- **L14.** Ön uygunluk denetçisine yalnız paket yolu ve kayıt kimliği, süreç yolu, ek bölüm koşulları verilir; karar dosyası, yazarın açıklaması, sohbet özeti verilmez. — *Denemede denetçi karar dosyasını okudu.*
- **L15.** Riskli pakette (MP33) ikinci aracın metnini takım tek blokta hazırlar; sahip taşır, cevabı yapıştırır; takım ikinci aracı kendisi çalıştırmaz. Onay mesajı (formda): paket ve kayıt kimliği, iki özet değeri, ön uygunluk sonucu ve notlar, risk ve ikinci aracın sonucu, açık soru sayısı, üç seçenek: Onayla · İkinci araca baktır · Geri gönder. — *İkinci araç bugün kendiliğinden çalışmıyor.*
- **L16.** Denemede onay "Onayla" düğmesi ya da sözcüğüdür; özet değerlerini takım kayda yazar. Riskli pakette ikinci yetkilinin sözü gelene dek adım taşıyan dilimler bekler. Onaydan hemen sonra, koddan önce takım künyeye `status: ready-for-dev` yazar. — *Onay özet değerine bağlı (MP35); kod bu durumu arar (§10).*
- **L17.** Karşı tarafın sahibin yapıştırdığı cevabını (MP37) takım kayda ve karar dosyasına yazar. Beklerken başlayabilecek teknik dilimleri (MP36) sahibe tek satırda gösterir. — *Takım boş beklemez.*
- **L18.** Yeni süreç sürümünde paket kendiliğinden değişmez, eldeki dilim eski sürümle biter; ek iş sahibin kararıdır, plan değişikliği soru olarak istenir. — *Sessiz düzeltme sözleşmeyi bozar.*

## 4. Dilimler ve işçiler
- **L19.** Paralel işte dosya, sözleşme ve veri taşıma çakışması ölçülür; çakışan iş paralel başlamaz; her işin tek işçisi; aynı anda en çok 2 başlamış iş. — *Aynı dosyaya iki yazıcı çakıştı.*
- **L20.** İşçi brifi: hedef, sınırlar, çıkış ölçütü (hangi testler yeşil), canlı denemeyi kim yapar; adım listesi değil; seviye ve efor brifteki öneriden. İşçi yalnız kendi dilimini, paketin o bölümünü, kural haritasındaki satırı okur. Görünen metni çeviri, rotayı entegrasyon, belgeyi belge ajanı yazar. — *İşçi 95–155 bin token okuyordu.*
- **L21.** İşçi yalnız brifteki dosyalara dokunur, donuk ve korunan yollara değil; başka modül gerekirse durup takıma sorar. — *Başka modül sessizce değişti.*
- **L22.** Her ölçüte en az bir test, adında ölçüt etiketi; test üretim kodunu ölçer; koruma testi bozmayla bir kez kırmızıya döner; taban kırmızıları önce ölçülür. — *Taklitle yeşil kalan test hatayı kaçırdı.*
- **L23.** Ekran ya da uç nokta değiştiyse gerçek istekle uçtan uca deneme; tarayıcı denemesini takım sohbeti yapar; sonuç ve ekran görüntüsünün yolu kayda. — *Yeşil testli ekran kırık çıktı.*
- **L24.** İşçi bitince beş satırlık teslim notu verir. "Teslime hazır" = birleşik hâlde testler yeşil, ya da kırmızılar tabandakilerle içerikçe aynı (adları kabul mesajında) + her ölçüt bir teste bağlı (son dilimde `module-close.md` §3 koşulları); biri eksikse kabule sunulmaz. — *"Bitti"nin tek tanımı.*
- **L25.** Birden çok modüle dokunan işte her modülün değişikliği kendi paketiyle; paylaşılan sözleşme donmadan tüketen iş başlamaz; üreten ve tüketen birlikte ölçülür. — *Ayrı geçen testler birleşince kırıldı.*

## 5. Denetim ve küçük düzeltme
- **L26.** Her dilimi işi yazmayan denetçi ipucusuz denetler, brifinde yalnız kapsam satırı. Risk etiketine göre (T30) takım ek denetim başlatır: güvenlik, kiracı, yetki → güvenlik denetçisi; görünen metin → çeviri denetimi; yüksek etkili → ikinci araç ve kişinin onayı. Bulgu pakete ve koda karşı doğrulanır, körü körüne uygulanmaz; itiraz kayda yazılır. — *Üreten denetlemez; yanlış bulgu kodu bozar.*
- **L27.** Küçük düzeltme yalnız dördü birden tutunca: (1) var olan işlevin kusuru, yeni yetenek yok, kapsam ve ölçüt değişmez; (2) yeni sayfa, alan, izin, uç nokta, veri şeması ya da görünen metin yok, sözleşme, ayar ve bağımlılık değişmez, başka modül yok; (3) önce kırmızı sonra yeşil test; (4) kayıtta hata, kök neden ve test. Paket `approved` ya da `ready-for-dev` olmalı. — *Paket token'ın yarısıydı.*
- **L28.** Küçük düzeltmenin beş satırı (MP6) kayda beş ayrı girdidir. Kapsam aşılır ya da belirsizse takım karar vermez, durur, "bu iş pakete döner" der. Denetim aynen; denetçi brifine belirti (teşhis değil) ya da paketin ilgili satırı girer. — *Kısa yol yalnız paketi atlar.*

## 6. Kayıtlı değişiklik ve teslim
- **L29.** Kayıtlı değişiklikten önce sahnelenen fark iki kademede gözden geçirilir: dosya listesi, sonra satır satır. Uzun sürecek ya da izin isteyecek komuttan önce sohbete tek satır uyarı. — *Başkasının dosyası kayda girdi; izin 16 saat bekledi.*
- **L30.** Denemede GitHub'a hiçbir şey gitmez; dilimin teslimi takım dalındaki yerel kayıtlı değişiklik ve kişinin takım sohbetindeki "Kabul" sözüdür, kayda aynen. — *Kabul yapanın değildir (T10).*
- **L31.** Başka sahibin modülüne dokunan değişiklikte önce o sahibin sözü, en küçük ekleme, o sahibin incelemesi. — *XMC-001.*

## 7. Soru, rapor, devir
- **L32.** Soru `owner-question.md` biçimindedir. Sahibe her dilim sonunda tek kısa rapor: modül, ilerleme, Biten · Çalışan · Sırada · Sizden istenen; dilim başına süre, token, seviye ve dokunuş, ölçülemeyen "bildirilmedi". — *Kule tahmin etmez (T35).*
- **L33.** Uzun sohbette devri takım önerir; dilim başına yeni oturum açılmaz. Takım kendi kartını ve ajan tanımlarını değiştirmez, öneriyi `istek` yazar (`.ees/standards/ees-change.md`). — *Yeni sohbet kuralları yeniden okur; Ç7.*

## 8. Var olan modül ve ortak parça
- **L34.** Var olan modülde ilk iş onaylananı kodla karşılaştırmaktır; sonuç tablodur, karar değil. Yarımda ayrıca açık dal ve onay taraması. — *Onay bütün modüle yayılmasın.*
- **L35.** Ortak ön yüz parçası yeniden yazılmaz: önce var mı bakılır, varsa kullanılır, gömülüyse küçük bir çıkarma dilimi. — *Aynı parça yeniden yazıldı.*

## 9. Başka başlıkta
- 5: ajanlar `.ees/agents/`, adları `/ees-at`'te.
- 6: tarayıcılı doğrulayıcı beceri; yarım modül devralmanın eski adımları.
- 13: GitHub biçimi `.ees/standards/github-form.md`'de; canlıya geçişe dek yürürlükte değil.
