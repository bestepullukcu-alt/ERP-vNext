# Şablon — gelen kutusu (kişinin tek sohbeti)

Kim kullanır: kule ve takım sohbeti. Amaç: kişi takımların sorularını tek sohbetten cevaplasın, takım sohbetine yalnız
isterse baksın (sahibin 8 Aralık isteği). Bu şablon ilk adımdır: kule ile takımlar aynı bilgisayardadır. Başka
bilgisayardaki takım (iş istasyonu) ortak kayıt kurulunca eklenir; o güne dek o takımın soruları kendi
sohbetinde kalır (kule o bilgisayardaki kaydı göremez).

1. **Nasıl çalışır.** Kulenin açtığı takım sohbeti (`open-team.md`) kulenin altındadır. Uygulama, alt sohbetin soru
   kutusunu kule sohbetinde "İstek kaynağı: <sohbetin adı>" başlığıyla gösterir; kişinin oradaki seçimi takım sohbetine
   kendi cevabı olarak gider (8 Aralık'ta Claude masaüstünde ölçüldü, tek çağrıda iki soru; telefonda ölçülmedi). Kule
   sohbeti bu yüzden kişinin gelen kutusudur. Kutuyu uygulama taşır: kule taşımaz, görmez, cevaplamaz.
2. **Takım: her soru kutuyla.** Kişiden cevap gereken her şey aracın soru kutusuyla sorulur (Claude Code'da
   `AskUserQuestion`): kapsam, yazarın soruları, iş sırasında doğan soru; onay ve kabul için madde 4. Yalnız yazıyla
   sorulan soru kuleye düşmez. Takımın mesajı kendi sohbetinde yine yazılır (`owner-question.md` 8, 9), kutu ondan sonra
   çağrılır. Kutuyla sorulan sorunun `soru` girdisi ` · kutuda` ile biter (kule buna bakar, madde 5) ve kutunun
   çağrıldığı turda yazılır: yazarın soruları için bu, kapsam cevabının geldiği turdur (daha önce yazılırsa kule aynı
   soruları kendi raporunda da sorar).
   **Kutuya sığmayan iş** (riskli pakette ve yüksek etkili dilimde ikinci aracın metni, takım komutu "Paket aşaması" 4;
   teslimde süreç mühendisliğinin cevabı, "Paket aşaması" 7):
   kişinin kopyalayacağı metin kutuya girmez; takım sohbetinde kopyalanacak blokta durur, kişi cevabı o sohbete
   yapıştırır. Takım bunu kayda `soru` girdisiyle yazar; girdi işi adıyla söyler ve ` · takım sohbetinde` ile biter
   (`soru · … · ikinci aracın cevabı bekleniyor · takım sohbetinde`). Kule bunu raporunda bilgi satırı yapar (madde 5).
   Bu adım tek sohbete henüz taşınmadı.
3. **Kutu tek başına anlaşılır.** Kutu kulede, takımın yazısı OLMADAN görünür. Bu yüzden:
   - Başlık modülün numarasını ve konuyu taşır, en çok 12 karakter: "0023 Kapsam", "0023 S1", "0023 Onay".
   - Bir çağrıdaki ilk sorunun cümlesi önce işi söyler, sonra sorar: "<Modülün adı> (MOD-<nnnn>), <işin kısa adı, ör.
     'onay akışına ek'>: <ne yapılacak, en çok iki kısa cümle>. <Soru>?" Aynı çağrıdaki sonraki sorular yalnız sorudur.
   - Bu kutunun cevabından sonraki turda başka kutu gelecekse ilk kutunun sorusu bunu söyler ("Ardından dört kısa soru gelecek."). Mesajın
     yazısında kişinin görmesi gereken bir liste varsa (yazarın önerileri) son kutunun ilk sorusu yerini söyler:
     "<N> öneri pakete karar olarak değil öneri olarak girer; listesi AT sohbetinde."
   - Serbest cevap için ayrı seçenek yazılmaz ("Kapsamı değiştir" gibi): aracın "Diğer" alanı bunun içindir; gerekiyorsa
     soru cümlesi söyler ("Başka bir kapsam isterseniz 'Diğer'e yazın.").
   - Seçeneğin yazısı en çok beş sözcük ("(Önerilen)" sayılmaz); açıklaması en çok iki cümle: seçilince ne olur, neyi
     yasaklar.
   - Dosya, sınıf, dal ve servis kodu, belge eki ve paket ya da dilim kısaltması ("Ek-7", "FU06", "DL-1") yazılmaz;
     gereken ad ne olduğuyla söylenir (`owner-question.md` 9). Modül adı ve tam numarasıyla yazılır ("Workflow Designer
     (MOD-0023)"); kısa numara ("0023") yalnız başlıktadır.
4. **Onay ve kabul** (sahibin 8 Aralık sözü: "Evet, gelsin"). Kulenin açtığı takım sohbetinde paket onayı ve dilim
   kabulü de kutuyla sorulur; kutu kule sohbetine düşer. Koşul: kişi sahiptir (kulenin girdisinde ` (sahip)` var ya da
   kişi bu sohbette "sahip de benim" dedi); değilse kutu çizilmez, formun son satırı geçerlidir (`onay bekliyor`, sahip
   takım sohbetine gelir). Formun yazısı (`lane-forms.md` 4, 5) takım sohbetinde yine yazılır; kutu ondan sonra, aynı
   turda çağrılır. Kişi yalnız kutuyu görür; bu yüzden kutu formun dediğini kendi içinde taşır:
   - Başlık "<nnnn> Onay" ya da "<nnnn> Kabul" ("0023 Onay").
   - Onay sorusu: "<Modülün adı> (MOD-<nnnn>), <işin kısa adı>: <paketin yapacağı iş, en çok iki kısa cümle>. Modül planı
     hazır (<paket kimliği> @ <kayıt kimliği>): paketi yazmamış denetçi <N> engel, <M> not buldu; <riskli: <neden>,
     ikinci aracın sonucu <…> | riskli değil>; açık soru <n>. Onaylansın mı?" Paket kimliği ve kayıt kimliği yazılır
     (madde 3'ün kod yasağının tek istisnası): söz o sürüme bağlanır.
   - Kabul sorusu: "<Modülün adı> (MOD-<nnnn>), parça <n> / <N> '<kısa ad>': <parçanın yaptığı iş, tek cümle>. Testler:
     <sonuç>; canlı deneme: <sonuç | yapılmadı (<neden>)>; bağımsız denetim: <sonuç>. Kabul edilsin mi?"
   - Seçenekler formun seçenekleridir, aynı sırayla. Birincisi "Sahibim, onaylıyorum" / "Sahibim, kabul ediyorum"
     (`open-team.md` 9). "(Önerilen)" yazılmaz: onay kişinin kendi kararıdır; takımın önerisi ve nedeni birinci
     seçeneğin açıklamasında durur ("AT'nin önerisi: …"), ardından seçilince ne olacağı ("Paket geliştirmeye hazır
     olur, AT ilk parçanın kodunu yazmaya başlar; GitHub'a bir şey gitmez."). Öteki seçenekler: "İkinci araca
     baktır", "Geri gönder" (kabulde yalnız "Geri gönder"); açıklamaları formdaki gibidir.
   - Kayıt: `onay bekliyor` girdisi ve kabul bekleyen `bitti` girdisi ` · kutuda` ile biter (kutunun çağrıldığı turda).
   - Kutudan seçilen söz kişinin kendi sözüdür ve bu sohbette söylenmiş sayılır: uygulama onu takım sohbetine kişinin
     cevabı olarak verir. Kule kutuyu görmez, taşımaz, cevabını yazmaz; aktarılan onay yine geçmez (kule kartı T11).
5. **Kule: kutu nereye düşer.** Kutu yalnız takımın sohbetini BU kule sohbeti açtıysa buraya düşer. Ölçü kayıttır:
   kule kaydında o modülün son `sohbetini kule açıyor` ya da `sohbetini kule yeniden açıyor` girdisi, son `yeni kule
   sohbeti açıldı` girdisinden sonraysa sohbet bu kule sohbetinindir. Kule sohbeti yenilenince eski takım sohbetleri
   öncekinin altında kalır: kutuları buraya düşmez. Yazan kişiye atanmış, kişiyi bekleyen takımda (kaydında cevapsız
   `soru`, `onay bekliyor` ya da kabul bekleyen `bitti` girdisi var):
   - **Sohbet bu kulenin, girdi ` · kutuda` ile bitiyor:** kule soruyu raporunda yeniden sormaz (cevap iki yerde
     verilmesin), kutu çizmez, cevabı kayda yazmaz (cevabı takım kendi kaydına yazar). Takımın satırı durumunu korur
     ("🟡 sizi bekliyor", "🟡 onay bekliyor", "✅ bitti, kabule hazır"), "Sıradaki iş" hücresi "kutusu bu sohbette"
     olur; iş "Sizden istenen" sayısına girer.
   - **Girdi ` · takım sohbetinde` ile bitiyor** (madde 2, kutuya sığmayan iş): kule soru kurmaz, kutu çizmez, cevap
     yazmaz. Takımın satırı "🟡 sizi bekliyor", "Sıradaki iş" hücresi "AT sohbetinde: <girdideki iş>"; iş "Sizden
     istenen" sayısına girer.
   - **Sohbet bu kulenin değil** (önceki kule sohbeti açtı ya da kişi elle açtı): soruları buraya düşmez, girdi
     ` · kutuda` taşısa da taşımasa da. Kule o takımın sorularını kayıttan sormaz; "Yeniden aç" başlıklı tek soru sorar
     (`ct-summary.md`). "Evet, yeniden aç" kişinin o turdaki açık sözüdür: kule eski sohbeti arşive alır, yenisini
     açar (`open-team.md` 10); takım kayıttan sürer, sorularını buraya kutuyla sorar.
   - **Yeniden açılan takım:** kulenin `yeniden açıyor` girdisinden önceki `soru` girdilerine bakılmaz (yeni sohbet
     onları yeniden, kutuyla sorar). O girdiden sonra takımın girdisi yoksa takım açılış kutusunun cevabını bekliyordur:
     satırı "🟡 sizi bekliyor", "Sıradaki iş" hücresi "açılış kutusu bu sohbette".
6. **Kutusuz soru.** Sohbet bu kulenin, ama girdi ` · kutuda` taşımıyorsa (araç kutu sunmuyor; takım yazıyla sordu)
   eski yol geçerlidir: kule kayıttaki soruyu raporunda sorar, cevabı kayda yazar (kule
   komutu "Cevaplar"); onay ve kabul takım sohbetinde verilir. Girdi sorunun kendisini taşımıyorsa ("paket yazarının
   4 sorusu soruldu" gibi) kule soru kurmaz, uydurmaz: bilgi satırı yazar (`ct-summary.md`).
7. **Kutu cevapsız kapanırsa.** Kişi kutuyu atlar ya da kapatırsa takım durur. Kule, takımın turu bitince gelen
   haberde tek cümle söyler (`open-team.md` 8); kişi o takım sohbetine herhangi bir şey yazınca takım aynı kutuyu
   yeniden açar. Kutuyu kuleden yeniden açtırmanın yolu yoktur (kule açtığı sohbete mesaj göndermez); kişi takım
   sohbetine girmek istemezse kulede "<modül> AT'sini yeniden aç" der (`open-team.md` 10).
8. **Ölçülmeyenler** (kural değil, not): telefonda görünüm; iki takımın kutusunun aynı anda beklemesi; eski kule
   sohbeti arşive alınınca altındaki takımın kutusunun nereye düştüğü.
