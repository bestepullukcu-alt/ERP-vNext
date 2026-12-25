# Bağımsız doğrulama 02 — AUDIT-FU03-DL3 düzeltme c08a8b851

doğrulayan: bağımsız alt ajan (claude-opus-5-5); bulgu metni dışında ipucu verilmedi; salt-okunur çalıştım: dosya değiştirmedim, stage ya da commit yapmadım, dotnet ve test koşmadım. Okuduklarım: `git show c08a8b851`, `git diff --name-only 1d284cb4d c08a8b851`, HEAD'deki CentralAuditCommandRunner.cs (258 satırın tamamı), CentralAuditRecorder.cs 150–410 ve CentralAuditChangedFieldsTests.cs (98–192 ile 600–720).

kontrol düzeltmenin yeri: tamam — Ad denetimi artık `EnsureEnlistedAsync`'ten sonra çalışıyor (CentralAuditCommandRunner.cs:140–149). Yalnız `!pending.Enlisted` olduğunda koşuyor (:154–165). Yalnız ad hatası `AbandonAsync` + throw'a gidiyor (:160–164). Ardından `CompleteAsync` geliyor (:167).

kontrol yol: kaydedilmiş + işlem tamamlanmış (regulated ya da değil): tamam — :154 atlanıyor. `CompleteAsync`'in enlisted dalı (Recorder.cs:296–313) adları yazmıyor, "ending names are not recorded" hatasını logluyor, `ConfirmAsync` çalışıyor. Satır Abandoned olmuyor. Unregulated + kaydedilmiş olay da (eskiden Abandoned oluyordu) aynı yoldan düzeliyor.

kontrol yol: regulated ama kaydedilmemiş: tamam — `EnsureEnlistedAsync` :223–235 Failed / not-enlisted reddetme satırını yazıyor: `ChangedFields = null` (Recorder.cs:270), PendingV2. Ardından `CentralAuditNotEnlistedException` fırlatılıyor. Ad denetimine hiç ulaşılmıyor.

kontrol yol: kaydedilmiş + DeclareNoChange: tamam — :195–209 abandon + CT karar 1 Failed satırı + `DeclarationInvalid` throw. Ad denetimine ulaşılmıyor.

kontrol yol: regulated, işlem içinde "değişiklik yok", kaydedilmemiş: tamam — :143–148 abandon + return. Ad denetimi gerekmiyor; satır yazılmıyor.

kontrol yol: unregulated, işlem dışı: tamam — :154 denetim koşuyor. Katalog dışı ad gelirse önce abandon (kaydedilmediği için hiçbir şey yazılmıyor, Recorder.cs:346), sonra ArgumentException. Katalogdaki ad `CompleteAsync` :325–334 ile V2 satırına yazılıyor. Bu yolu mevcut `Changed_names_on_the_ending_are_catalogued_before_the_row_outside_the_transaction` testi (Tests.cs:105–125) hâlâ ölçüyor.

kontrol yol: gövde hatası ve sınıflayıcı hatası: tamam — :100–131 değişmedi; bitişteki adlar bu yollarda hiç okunmuyor.

kontrol yeni açık: kayıtsız kalan işlenmiş değişiklik: tamam — Kaydedilmiş bir olay ancak `EnsureEnlistedAsync` içindeki kendi kurallarıyla (CT karar 1) abandon ediliyor; ad yüzünden abandon edilen kaydedilmiş olay kalmadı. Abandon olan tek ad yolu kaydedilmemiş olaylar; onların da işlem içi satırı yok.

kontrol yeni açık: işlem dışı satıra katalog dışı ad yazılması: tamam — :154'teki `!pending.Enlisted` koşulu, `CompleteAsync`'in ad yazdığı dalın (Recorder.cs:296'da `pending.Enlisted` değilse) koşuluyla aynı. İkisi arasında gövde ya da ambient yok (:84–97'de geri alınıyor), bu yüzden durum değişemez. Reddetme satırları adı her zaman null yazıyor (Recorder.cs:270).

kontrol test üretim kodundan mı geçiyor: tamam — `FieldsHost` (Tests.cs:608–653) `AddCentralAuditCore` ile DI'dan gerçek `ICentralAuditCommandRunner`'ı ve gerçek `MongoCentralAuditOutboxStore`'u kullanıyor; MongoDB gerçek, `CentralAuditTestMongo`. "SecretNote" Widget kataloğunda yok (yalnız Gadget'ta var, :657–667).
- EnlistedAndCommitted: dönüş değeri, tek satır, Abandoned değil, WrittenInCommandTransaction, hata logu ve 1 işlenmiş yazma doğrulanıyor.
- RegulatedNotEnlisted: tam tip `CentralAuditNotEnlistedException`, FailedOutcome, reason kodu, PendingV2 ve `ChangedFields == null` doğrulanıyor.
- Eski sırada iki durum da ArgumentException verirdi; `Assert.ThrowsAsync` tam tip aradığı ve `Act()` istisna fırlatacağı için ikisi de kırmızı olurdu. Bu, kodu okuyarak vardığım sonuç; testi koşmadım.

kontrol değişiklik kapsamı: tamam — c08a8b851 yalnız iki dosyaya dokunuyor: CentralAuditCommandRunner.cs (+15/−12) ve CentralAuditChangedFieldsTests.cs (+67). Kod tabanından (1d284cb4d) bu yana ek fark yalnız d17112bf4'te ve iki docs/records dosyası: `kabul-01/audit-fu03-dl3-kanit-01.py` ve `izinli-yollar-01.txt`. Başka üretim ya da test dosyası değişmedi.

bulgu: DÜŞÜK — Belge yorumları yeni davranışı yarım anlatıyor:
- CentralAuditCommandRunner.cs:25–27 adların "satır yazılmadan önce denetlendiğini, katalog dışı adın komutu düşürdüğünü" söylüyor ama kaydedilmiş olayda adların yok sayıldığını (yalnız log) söylemiyor.
- CentralAuditRecorder.cs:287–290'daki `CompleteAsync` özeti "already checked against the catalog by the runner" diyor; kaydedilmiş yolda bu artık doğru değil. Davranış doğru, yalnız yorum güncel değil.

bulgu: DÜŞÜK — Yeni Theory iki durumu ölçüyor. Bulgu metninde adı geçen iki yolun da katalog dışı bitiş adıyla testi yok:
- kaydedilmiş + DeclareNoChange (CT karar 1 satırı),
- unregulated + kaydedilmiş (eskiden Abandoned oluyordu).
Kod okumasına göre ikisi de doğru, ama sabotaj kanıtı yok.

sonuç: UYGUN
