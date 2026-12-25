# Dört modül (Çalışan, İzin, Toplantı, Zaman Çizelgesi) — takılınan yerler ve çözümleri (EES'e verilecek)

> **Durum: AÇIK KAYIT, iş sürdükçe eklenir.** İstek: ürün sahibi, 2026-12-24. Çalışan modülü bitince EES'e verilir;
> **Amaç (sahip, 2026-12-24):** "Biz bunlara takıldık" diye bilgi vermek. EES bunları kullanmak zorunda değildir; dosya
> modül bitince verilir, sonra birlikte tartışılır. Modül bitmeden gönderilmez.
> EES her satır için "bizde düzeltilmiş mi, açık mı" diye kendi düzenine göre cevaplar. Kural, onay ya da izin değildir.
> Tutan: CT · Toplantılar ve Zaman Çizelgesi. Yalnız yaşanmış olay yazılır; tahmin "(çıkarım)" diye işaretlenir.

| # | Tarih | Takıldığımız yer | Neden | Ne yaptık | Durum | EES'in cevabı |
|---|---|---|---|---|---|---|
| 1 | 2026-12-24 | Çalışan onayının beklediği onay motoru eki (MOD-0023-FU06, DL-1…DL-3) yalnız deneme deposunda; asıl depoda dalı da yok | İş ayrı bir depoda yapıldı, ana dala taşınmadı | İş yeri defterine yazıldı; yeniden yazılmayacak, taşınacak | Açık | |
| 2 | 2026-12-24 | Zaman Çizelgesi'nin üç inceleme kaydı eski bir çalışma klasöründe, git'e girmemiş | Klasör bırakılırken kayıtsız dosya denetlenmemiş (çıkarım) | Deftere yazıldı, silinmeyecek | Açık | |
| 3 | 2026-12-24 | Ürün sahibi pakette ne olduğunu ancak kod yazılınca görüyor | Paket metin olarak onaya geliyor; ekran gösterilmiyor | Paketten önce tıklanabilir ekran örneği denendi | Deneniyor | |
| 4 | 2026-12-21 | Var olan Çalışan paketi resmî kontrolde "onaylı", ama iş süreciyle uyumlu değil | Paket 29 Ekim'den, süreç 27 Kasım'dan | Paket sürece göre yenilenecek | Sahip kararı bekliyor | |
| 5 | 2026-12-21 | Çalışan modülünün yolu üç gün karar bekledi | Soru başka bir sohbette kaldı | Soru bu sohbette yeniden soruldu | Sahip kararı bekliyor | |
| 6 | 2026-12-24 | Çalışan formunda sistem kullanıcısı seçilemiyor; ürün sahibi prototipe bakınca fark etti | Kullanıcı–kişi bağı süreç sürüm 1'de kapsam dışı bırakılmış; oysa İzin bu bağ olmadan çalışmaz | Prototip v2'ye eklendi; sürece alınması sahip kararı | Sahip kararı bekliyor | |
| 7 | 2026-12-24 | Tam çalışan profili (adres, acil durum kişisi, eğitim, çıkış, hassas bilgiler) prototipte yoktu; ürün sahibi başka bir üründe görüp sordu | CT karşılaştırmayı yalnız işe giriş formu ve süreç sürüm 1 ile sınırladı; dışarıda bırakılanları sahibe liste olarak göstermedi | Ürünlerin tam profili tarandı; prototip v3'e bölümler ve "ne zaman" etiketi kondu | Sürüyor | |
| 8 | 2026-12-24 | Konuşulan alanlar profilde yalnız başlık olarak vardı, yeni çalışan formunda girilemiyordu; ürün sahibi fark etti | CT tarayıcıda yalnız var olan düğmeleri denedi; konuşulan alanların listesini ekranla karşılaştırmadı | Form adım adım (wizard) yapıldı. Yöntem: ekran gösterilmeden önce konuşulan her alan için "nerede giriliyor, nerede görünüyor" tek tek denetlenir, eksik kalan sahibe açıkça yazılır | Sürüyor | |
| 9 | 2026-12-24 | Yönetici, adım adım formda ilk adım bitmeden sonrakileri de görmek istiyor; Tüzel Kişi oluşturma ekranı sonraki adımı kilitliyor | Adım formu için ortak parça yok: dört ekran kendi düzenini ayrı çiziyor; davranış kuralı yazılı değil | Çalışan prototipinde adımlar serbest; eksik zorunlu alan sayısı adımda ve üstte yazıyor; taslak açık, onaya gönderme kapalı | Prototipte yapıldı; öbür ekranlar için sahip kararı bekliyor | |
| 10 | 2026-12-24 | Sahip Çalışan paketini onayladı, sonra pakette düzeltme yapıldı; onay geçersiz kaldı ve yeniden istendi | Onay dosyanın o anki hâline bağlı; tek harf değişse bayatlar. Paket, düzeltmeler bitmeden onaya sunuldu | Onay artık bağımsız inceleme bitip dosya donunca isteniyor | Sürüm 6'yı sahip onayladı; ikinci onay bekleniyor | |
| 11 | 2026-12-24 | İkinci onaylayan paketi göremedi, onay veremedi | Paket yalnız bir bilgisayardaki yerel daldaydı | Yalnız paket için ayrı dal ve taslak PR açıldı | Çözüldü | |
| 12 | 2026-12-24 | İK sorumlusu, kimin kaç gün izni kaldığını prototipte bulamadı; bazı sekmelerin kaybolduğunu da sahip fark etti | Ekran rol rol denenmemişti | Bakiyeler ayrı sekmeye, "Kalan" sütunu öne alındı | Çözüldü | |
| 13 | 2026-12-24 | Sahip bir öneriyi onayladıktan sonra "benchmark yaptın mı" diye sordu | Öneri, benzer ürünlerle karşılaştırılmadan sunulmuştu | Karşılaştırma öneriden önceye alındı | Sürüyor | |
| 14 | 2026-12-24 | Toplantıda karşı tarafın dolu saatini ve o saate konmuş görevi görmek gerektiğini sahip buldu | Karşılaştırma var olan ekranın alanlarıyla sınırlı kaldı; kullanıcının işi baştan sona yürünmedi | Benzer ürünler yeniden tarandı, eksikler iş listesine kondu | Sürüyor | |
| 15 | 2026-12-25 | Başka modülün bitmesi gereken bir işi (MOD-0033-FU05) takvimde ayrı satır değildi; gece fark edildi | Onayı ana dalda olmayan bir dalda; takvim yalnız bizim işleri satır yapmıştı | Takvime satır ve karar günü eklendi, sahibine mesaj hazırlandı | Açık | |
| 16 | 2026-12-25 | Gece çalışan bir ajan, izin penceresi yüzünden durmuş göründü; sahip uyuyordu | İzin isteyen komut gözetimsiz işte kullanıldı (çıkarım) | Sonraki iş metnine "izin gerekiyorsa onsuz ilerle, eksiği yaz" kuralı kondu | Açık | |
| 17 | 2026-12-25 | CT, takvimde kalan payı ve bir gecikmenin neyi etkilediğini önce yanlış söyledi | Sayılar bağımsız incelemeden önce sahibe söylendi | Düzeltildi ve sahibe yazıldı | Çözüldü | |
