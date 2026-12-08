# Şablon — sahibe soru ve ortak kayıt mesajı

Kim kullanır: kule (T37), planlama sohbeti ve kişiye soru soran hat. Eski kartın soru ve mesaj biçimi kurallarının sadeleşmiş hâli; kart
satırı değil, biçim. Araç düğme kutusu sunuyorsa düğme; sunmuyorsa cevap sözcükleri.

1. Sormadan önce hâlâ beklediğini ve engelin ana dalda sürdüğünü ölç (Ç18).
2. Mesajın sonunda tek soru; en çok üç seçenek. İstisna: kulenin raporu sahibi bekleyen soruları, her birini kendi
   kutusunda, bir raporda en çok üçünü sorar (`ct-summary.md`). Onay soruları (push, PR, birleştirme, korunan yol, kapsam, başka modül)
   her zaman tek başına sorulur; onay olmayan 2–4 bağımsız küçük karar bir arada sorulabilir. İkinci istisna: paket
   yazarının soruları (en çok beş) tek mesajda, her biri kendi seçenekleriyle sorulur (takım komutu "Paket aşaması" 2). Üçüncü
   istisna: kule açılışının soruları (kim yazıyor; kod; ilk açılışta yerler; boş ad listesi; bekleyen geçerlilik) tek mesajdadır
   (kule komutu "Başlarken"); sorulacak tek şey "kim yazıyor" ise soru aracın soru kutusunda sorulur (kayıt şablonu §5,
   kısa biçim). Dördüncü istisna: takımın "ek" işinde kapsam sorusu ayrı durak değildir, yazarın sorularıyla
   aynı mesajda, en başta sorulur; cevabı yine kişinin açık sözüdür, söz gelmeden yazım başlamaz (takım komutu "İş türüne göre fark").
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
5. Mesaj düz metindir; kod bloğu yalnız kişinin kopyalayacağı metin içindir. Soru için HTML ya da görsel kart kullanılmaz;
   kulenin raporu da aracın kendi soru kutusunu kullanır (`ct-summary.md`).
6. Kritik çakışma ve engel hiçbir satır sınırına gizlenmez; mesajın başında yazılır.
7. Ortak kayda (hattın kaydına) yazılan girdi tek cümledir, en çok 200 karakter; sonucu ve isteği taşır, kural numarası
   yazmaz (biçimi kule komutunda; okuyan önce başı görür, çoğu zaman yalnız onu okur).
