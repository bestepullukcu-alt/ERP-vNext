# MOD-0286-FU06 (onay penceresi ve Select2 boşlukları): sahip kararları

Tarih: 2026-12-29. Bu kayıt paket sürümünden bağımsızdır; paket bu kayda atıf verir. Paket onayı ayrı satırdadır (`execution/approvals/approvals.tsv`).

Sözler aynen alınmıştır. Soruları CT · Destek sordu; sözleri CT · Destek ya da CT · 4Modul aldı. Kaydı CT · Destek yazdı.

| Tarih | Soru ya da kapsam | Paket sahibinin sözü | Alan |
|---|---|---|---|
| 2026-12-28 | BL-695 ve BL-698 küçük paketi. Yalnız `_GlobalConfirmation.cshtml`, `backbone-custom.css` ve bunların testleri. Bağımsız inceleme UYGUN olunca, MOD-0286-FU04'ten sonra. Sürüm onayı, gönderme ve ana dala alma bu izne dahil değildir. | «Tamam, yapsın, sıkıntı yok. Onay veriyorum.» | CT · 4Modul |
| 2026-12-29 | «Pencere boşluğu. Başlıktan sonra 24px. Önerim: evet.» (21 maddelik listenin 18. maddesi; O-6) | «21 maddenin hepsine önerdiğin gibi evet.» | CT · Destek |
| 2026-12-29 | «FU06 O-6b: Düğmelerin üstü de 24 px olsun mu? Önerim evet. Neden: pencerenin içi dört kenardan aynı payla durur, tek ölçü olur.» | «6 sorunun hepsinde önerdiğin gibi olsun. FU04'ü GitHub'a gönder ve PR aç.» | CT · 4Modul |
| 2026-12-29 | «FU06 O-7: Kısayol penceresindeki fazladan boşluk da kalksın mı (1 satır)? Önerim evet. Neden: kalırsa o tek pencere farklı görünür.» | aynı söz | CT · 4Modul |
| 2026-12-29 | «FU06 O-8: Onay penceresine isteğe bağlı "işlem bitene kadar açık kal" seçeneği eklensin mi? Önerim evet. Neden: hata olunca kullanıcının yazdığı gerekçe kayboluyor; Toplantı ve Çalışan bunu istiyor. Seçeneği kullanmayan 52 çağrı değişmez.» | aynı söz | CT · 4Modul |
| 2026-12-29 | `diten-shortcuts.js` dosya izni (O-7): «Tek satırlık fazla boşluk kalkar.» | «Evet, beşine de» | CT · 4Modul |
| 2026-12-29 | `_GlobalConfirmation.cshtml` yeni kapsam için dosya izni (O-8, DL-3): «İsteyen ekranda, işlem bitene kadar açık kalabilir. Bugünkü 52 kullanım değişmez.» | aynı söz | CT · 4Modul |

**Sınır.** O-6, O-6b, O-7 ve O-8 için verilen "evet" sözleri görünüm ve davranış kararıdır. Dosya izinleri ayrıdır: 2026-12-28 izni ve 2026-12-29 tarihli iki dosya izni. Bu işlerin yeni testleri izinlerin içindedir. Paketin sürüm onayı, gönderilmesi ve ana dala alınması ayrıca sorulur.
