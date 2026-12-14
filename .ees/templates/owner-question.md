# Şablon — sahibe soru, mesajın düzeni ve ortak kayıt mesajı

Kim kullanır: kule (T37), planlama sohbeti ve kişiye yazan ya da soru soran hat. Eski kartın soru ve mesaj biçimi kurallarının sadeleşmiş hâli; kart
satırı değil, biçim. Araç düğme kutusu sunuyorsa düğme; sunmuyorsa cevap sözcükleri.

1. Sormadan önce hâlâ beklediğini ve engelin ana dalda sürdüğünü ölç (Ç18).
2. Mesajın sonunda tek soru; en çok üç seçenek. İstisna: kulenin raporu sahibi bekleyen soruları, her birini kendi
   kutusunda, bir raporda en çok üçünü sorar (`ct-summary.md`). Onay soruları (push, PR, birleştirme, korunan yol, kapsam, başka modül)
   her zaman tek başına sorulur; onay olmayan 2–4 bağımsız küçük karar bir arada sorulabilir. İkinci istisna: paket
   yazarının soruları (en çok beş) tek mesajda sorulur; biçimi madde 9 (takım komutu "Paket aşaması" 2). Üçüncü
   istisna: kule açılışının soruları (kim yazıyor; kod; ilk açılışta yerler; boş ad listesi; bekleyen geçerlilik) tek mesajdadır
   (kule komutu "Başlarken"); sorulacak tek şey "kim yazıyor" ise soru aracın soru kutusunda sorulur (kayıt şablonu §5,
   kısa biçim). Dördüncü istisna: takımın "ek" işinde kapsam sorusu ayrı mesaj değildir, yazarın sorularıyla
   aynı mesajda, en başta yazılır (kutusu ise önce ve tek başına gelir, madde 9); cevabı yine kişinin açık sözüdür, söz gelmeden yazım başlamaz (takım komutu "İş türüne göre fark").
   Beşinci istisna: planlama sohbetinin açılış soruları (açık iş sürsün mü; kim yazıyor; belgenin yeri) tek mesajdadır, her biri
   kendi seçenekleriyle ve önerisiz (olgu ve sahibin kararı sorulur; madde 3'teki "(Önerilen)" bu sorularda kullanılmaz);
   cevapsız kalan yeniden sorulur, cevabı kayıttan varsayılmaz. Açık işi kapatmak ile belgenin yerini seçmek ayrı sorulardır,
   cevapları çelişki sayılmaz: kapatılan işin cevapsız sorusu `cevap` girdisiyle kapanır, seçilen yol yeni iştir (planlama komutu
   "İlk mesaj").
3. Önerilen seçenek ilk sırada, "(Önerilen)" ve tek cümlelik nedenle; her seçenek neye izin verdiğini ve neyi yasakladığını
   söyler. Bir olgu soruluyorsa seçenekler olguyu ve izni birlikte adlandırır; izin dolaylı değil, doğrudan istenir.
4. Düğme yoksa her seçeneğin kısa bir cevap sözcüğü olur, her sözcük ayrı kod bloğunda; kulenin raporunda ise cevap
   sözcüğü seçeneğin tam metnidir, buton yazısıyla birebir (`ct-summary.md`). Önerilmeyen ya da geri alınamaz
   seçenek yalnız numarayla seçilirse tek satırlık teyit istenir; geri alınamaz adımdan önce seçilen etiket aynen tekrar
   edilir ("Seçiminiz: …").
5. Mesaj düz yazı ve, durum için, Markdown tablosudur (madde 8); kod bloğu yalnız kişinin kopyalayacağı metin içindir.
   Soru için HTML ya da görsel kart kullanılmaz; kulenin raporu da aracın kendi soru kutusunu kullanır (`ct-summary.md`).
6. Kritik çakışma ve engel hiçbir satır sınırına gizlenmez; mesajın başında yazılır.
7. Ortak kayda (hattın kaydına) yazılan girdi tek cümledir, en çok 200 karakter; sonucu ve isteği taşır, kural numarası
   yazmaz (biçimi kule komutunda; okuyan önce başı görür, çoğu zaman yalnız onu okur).
8. **Mesajın düzeni** (kule ve takım; kişiye yazılan her mesaj. Sahibin 8 Aralık seçimi: tablo). Formu olan mesajda
   satırlar o formdan gelir (kulenin raporu `ct-summary.md`; takımın onay, kabul ve dilim raporu `lane-forms.md` 4, 5, 7);
   kulenin açılış mesajı kendi biçimindedir (`ct-record.md` §5). Onlarda da (e)–(h) geçerlidir. Sıra:
   - (a) **Baş satır,** kalın, tek satır: kim · nerede · kişiden istenen. CT: "**CT raporu · 12:59 · sizden 1
     karar**". AT: "**Kurullar ve komiteler (MOD-0359) · adım 2 / 5: karşılaştırma · sizden istenen yok**". Modül
     kayıttaki adıyla, numarası parantezde; addaki parantezli ek yazılmaz ("Workflow Designer (Approvals/SLAs/Escalations)"
     → "Workflow Designer (MOD-0023)"). Takımın adımları: 1 açılış · 2 karşılaştırma · 3 sorular · 4 paket ve
     denetim · 5 onay (sıfırdan modülde karşılaştırma yoktur, adım dörttür); onaydan sonra "parça n / N"; küçük
     düzeltmede adım yazılmaz. Kişiden istenen: "sizden N karar", "sizden N cevap", "sizden onay" ya da "sizden
     istenen yok".
   - (b) **Sonuç,** tek cümle: ne oldu ("Karşılaştırma bitti."). Takım komutunun "ilk cümle sonuç" kuralı bu cümledir.
   - (c) **Durum tablosu,** Markdown tablosu: iki ya da üç sütun, en çok yedi satır, hücre en çok on sözcük. Takımda
     sütunlar "Konu | Durum"; satır bir bulgu, bir iş ya da bir eksiktir. Eksik envanter satırı ve örnek görevler de
     bir satırdır ("Örnek görevler | yazılmamış; AT'yi kurmayan biri yazar"); yalnız ilk mesajda yazılır. Söylenecek
     tek şey varsa tablo yazılmaz, sonuç cümlesi yeter. Tablonun başlık ve çizgi satırı satır sınırına sayılmaz.
   - (d) Tablonun altında en çok iki satır: "Çalışan: <şu an süren iş>" (yoksa "Çalışan: yok") ve "Sizden istenen: <tek
     iş>" (yoksa "Sizden istenen: yok, bekleyin."). "Sizden istenen"e yalnız kişinin yapacağı iş yazılır; bilgi ve
     bildirim tabloya girer. Takımın elle açılmış sohbetindeki ilk mesajda bu iki satırın yerine kimlik soruları
     yazılır (takım komutu "Açılış" 6); INBOX'un açtığı sohbetin ilk mesajında `open-team.md` 9'daki satırlar yazılır.
     Yardımcı ajan beklenirken biten turun yazısı yalnız bu iki satırdır, sade
     sözle ("Çalışan: karşılaştırma tablosu çıkarılıyor." · "Sizden istenen: yok, bekleyin."); kimlik ve kod yazılmaz.
   - (e) **Önce yazı, sonra kutu.** Soru aracın soru kutusunda sorulur (madde 2–4); kutu, mesajın yazısı aynı turda
     yazıldıktan SONRA çağrılır. Yazı yazılmadan kutu çağrılmaz; yazı kutunun içine sığdırılmaz. Kutuyu çağırmadan
     hemen önce bak: bu turda mesajın yazısı yazıldı mı? Yazılmadıysa önce yaz. Kutu yine de tek başına anlaşılır
     olmalıdır: INBOX'un açtığı takım sohbetinin kutusu gelen kutusu sohbetinde, bu yazı OLMADAN görünür
     (`owner-inbox.md` 3).
   - (f) Hazır örnek cevap satırı yazılmaz ("Örnek cevap: …" gibi): kişi kutudan seçer ya da kendi sözüyle yazar.
   - (g) Kişinin açamayacağı yer gösterilmez: aracın sohbetler arası not klasöründeki ya da geçici klasördeki dosyanın
     adı mesaja yazılmaz. Kişinin görmesi gereken içerik tabloya girer; gerisi, kişi "ayrıntı" deyince sohbette gösterilir.
   - (h) Araç tur sonunda özet ya da "sonraki adım" kutusu dolduruyorsa (Claude masaüstünde `wrap_up`) özeti, sorusu
     ve düğmeleri de Türkçe yazılır. Özet kutusunun sorusu yalnız bu sohbetin kendi sorusu varsa ve o soru aracın
     soru kutusuyla sorulmadıysa doldurulur; soru kutuyla sorulduysa ya da başka sohbetin kutusuyla gelecekse
     (INBOX'ta: açılan AT'nin kutusu) boş bırakılır: yapılacak iş özete yazılır, soru diye yinelenmez.
   - (i) **Adlar.** Kişiye yazılan her yazıda, kutuda ve özet kutusunda "kule" yerine "CT", "takım" yerine "AT",
     "INBOX" yerine "gelen kutusu sohbeti" yazılır ("CT raporu", "AT sohbeti", "iki AT çalışıyor", "gelen kutusu
     sohbetinizde"); bir modülün takımı "<modülün adı> (<numara>) AT'si" diye anılır. "Hat" yazılmaz. Kural
     dosyalarındaki "kule", "takım" ve "INBOX" iç addır (sahibin 8 Aralık sözü: yöneticinin adları CT ve AT; 9 Aralık:
     gelen kutusu sohbeti). "Gelen kutusu sohbeti" hep "sohbeti" sözüyle yazılır: yalın "gelen kutusu" belgelerin
     geldiği klasördür (`.ees/standards/inbox.md`). Sohbetin adı yazılabilir: DTN-EES-INBOX. Kayıt girdilerinin sözü
     değişmez (`kule:`, `takım:`, `inbox:`, `sohbetini INBOX açıyor`, ` · takım sohbetinde`, ` · gelen kutusu sohbetinde`): onları kişi değil
     sohbetler okur.
   - (j) **Dil.** Kişiye yazılan her yazı, kutu ve özet Türkçedir; tur kişinin sözüyle, başka sohbetin iletisiyle,
     yardımcının haberiyle ya da İngilizce bir metinle başlasa da. Aynen aktarılan alıntı ve taşınacak metin bloğu hariç.
9. **Paket yazarının soruları** (madde 2'nin ikinci ve dördüncü istisnası). Tek mesaj, madde 8 düzeninde:
   - Baş satır: "**<modül> (<numara>) · adım 3 / 5: sorular · sizden N cevap**"; sonuç cümlesi.
   - **Ne yapılacak,** en çok üç satır, sade sözle: bu işin ne yapacağı, gerekiyorsa bir örnekle ("Bu ek iki iş yapar:
     (1) hassas onayda onaylayan serbest yazı yazamaz, nedeni listeden seçer; (2) İK servisi onay başlatıp iptal
     edebilir."). Sorulan şeyin ne olduğu söylenmeden soru sorulmaz (8 Aralık: sahip soruyu anlamadı).
   - Takımın bu sorular için ölçtüğü varsa, en çok üç satırlık "Konu | Durum" tablosu. "Ek" işinde karşılaştırma
     tablosunun özeti de bu üç satırdır; tablonun tamamı kişi "ayrıntı" deyince gösterilir (takım komutundaki "Tablo
     sohbette durur" sözü tablonun dosyaya yazılmadığını söyler; kişiye özeti gider).
   - Soru tablosu, soru başına bir satır, sütunlar "Soru | Önerilen | Neden". Soru hücresi kısa adı ve soruyu taşır
     ("K · Ek yalnız bu iki işi mi yapsın?", "S1 · …"). Soru, kişi brifi hatırlamıyormuş gibi yazılır ("Kapsam
     brifteki gibi mi kalsın?" değil); dosya, sınıf ve servis kodu yazılmaz, gereken ad ne olduğuyla söylenir ("kimlik
     servisi (girişleri yöneten servis)"). Kutudaki soru da aynı sade cümledir. Kapsam sorusu ilk satırdır; ilk dilimi
     durduran sorunun hücresi "(ilk parçayı durdurur)" ile biter. Önerilen: seçeneğin kısa adı, en çok beş sözcük. Neden: en çok on iki
     sözcük; yazar neden vermediyse takımın ölçtüğü neden yazılır, ölçülmediyse "—" ("yazar yazmadı" gibi iç söz
     yazılmaz). Seçeneklerin uzun anlatımı tabloya değil kutunun açıklamalarına girer.
   - "Kodlamada doğabilecekler": en çok dört satır; başında "itirazınız yoksa öneri olarak yazılır". Yazarın listesi
     dörtten uzunsa en önemli üçü yazılır, dördüncü satır sayıyı ve yolu söyler: "Listede <N> madde var; hepsi pakete
     karar olarak değil öneri olarak girer. Tamamı için 'ayrıntı' yazın."
   - Son satır: "Sizden istenen: kutulardan seçin; önerilen, her soruda ilk seçenektir." (Kutu sunmayan araçta:
     "…'öneri' yazarsanız önerilenlerin hepsi geçer.")
   - Kutular yazıdan sonra gelir (madde 8 e). Yazıyla aynı turda yalnız kapsam sorusu, "<nnnn> Kapsam" başlıklı kutuda
     ("0023 Kapsam"); tur orada durur. Cevap brifteki kapsamı değiştiriyorsa öbür kutu açılmaz, yazara bir kez yeniden
     sorulur. Değiştirmiyorsa, cevabın geldiği turda, tek satırlık yazıdan sonra ("Kapsam kayda geçti: <seçilen>. Şimdi
     yazarın <N> sorusu.") yazarın soruları tek kutu çağrısında sorulur (araç bir çağrıda en çok dört soru alır, Claude
     Code'da `AskUserQuestion`; fazlası, cevaplardan sonra ikinci çağrıda). Kutu tek başına anlaşılır olmalıdır
     (`owner-inbox.md` 3): başlık modülün numarasını taşır, en çok 12 karakter ("0023 S1"); her çağrının ilk sorusu önce
     işi bir cümleyle söyler, sonra sorar; önerilen seçenek ilk sırada ve "(Önerilen)" ile; seçeneğin yazısı en çok beş
     sözcük ("(Önerilen)" sayılmaz); açıklaması en çok iki cümle, seçilince ne olacağını ve neyi yasakladığını söyler
     (madde 3). Seçeneği dörtten çok olan soru ve kutu sunmayan araçta bütün sorular madde 4'e göre yazıyla sorulur.
   - Kutudan seçilen seçenek kişinin sözüdür; kayda takım komutundaki biçimle girer (`S<n>: A (<seçeneğin adı>)`).
