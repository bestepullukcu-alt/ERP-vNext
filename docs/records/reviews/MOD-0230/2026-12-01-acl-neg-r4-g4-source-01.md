# R4 hazırlama kaynağı 01 — bağımsız inceleme

**UYGUN DEĞİL. 0 kritik, 1 engelleyici, 1 diğer bulgu.** Gözlemci üç JSON girdisini iki kez açıyor. Hash kontrolünden geçen baytlarla daha sonra kullanılan baytlar aynı olmayabilir. Aday 01 için MEASUREMENT_GO verilmemeli. Düzeltme sonrası yeni mührün altı dosyası ve tam farkı yeniden incelenmeli. R4 geçerli çift sayısı 0/8.

## Bulgular

**B1 — Doğrulanan JSON baytları ile kullanılan JSON baytlarının bağı eksik.** observe-case.ps1:16 içindeki Read-Pinned önce Get-FileHash aracılığıyla yolu açar. Ardından aynı yolu Get-Content ile yeniden açıp ikinci okumayı ConvertFrom-Json’a verir. Satır 65 matris, 70 derleme bağlama dosyası ve 854 Git ortam politikası için bu işlevi kullanır. SOURCE02’de de bulunan bu davranış, R4’ün kesin matris ve bağımsız gözlemci sözleşmesini karşılamıyor.

Kaynak karşı örneği iki okuma arasındaki değişimdir. İlk okumadaki matris A’nın hash’i geçer. İkinci okuma aynı WP/G4/tree/case kimliğini taşıyan B’nin aşama argümanlarını getirirse satır 66–69 bu farkı yakalamaz. B’deki argümanlar test çocuğuna ulaşabilir. Python 596 gerçek argv/cwd karşılaştırmasını gözlemcinin dönüşünden sonra yapar. Bu son kontrol hatayı teşhis edebilir, önceden yetkilendirilmemiş girdinin kullanılmasını engelleyemez. Aynı iki-açma sorunu policy ve build binding için geçerlidir. Çalışma sırasında böyle bir değişim gözlenmedi. Dar düzeltme, ortak okuyucunun dosyayı bir kez bayt dizisine alması, SHA-256’yı o diziden hesaplaması ve yalnız aynı diziyi katı UTF-8 ile çözerek JSON ayrıştırmasıdır. Yeni sorgu veya izleme gerekmez. Ayrı karar okuyucuları bu kusurdan etkilenmez.

**D1 — Güncel kontrolün hata kaydı eski çalışma paketini adlandırıyor.** Python 357, 361, 379, 399, 402 ve 417–418 gerçek R4/G4 uyuşmazlığı için R3/G3 yazar. PowerShell 19 ve 66 da aynı sorunu taşır. Örneğin yanlış O4 dizini reddedilse bile hata R3 kökünü bildirir. Python 681’de teknik teslim kaydı common GREEN için F’yi doğru verirken yalnız önceki G3 koşumunu adlandırır. Bu durum karar sonucunu değiştirmez, ilk hata veya teslim kaydının sürümünü belirsizleştirir. Güncel kontrol ve teslim metninde R4/G4 açıkça belirtilmeli. Tarihli STOP, kaynak ve önceki çift kayıtları kendi adlarını korumalı.

## Mühür, veri ve okuma kapsamı

G4’ün gerçek taşıyıcısından R3 STOP ve SOURCE02 arşivini çıkardım. Başlangıç arşivi 115.131 bayt/69b7550e…, manifest 19.936 bayt/d4056843…. Yeni arşiv 589.068 bayt/20a813b9…, yeni manifest 8.367 bayt/3e26bc9d…. 22 üyenin CRC, uzunluk, SHA-256 ve O4 dosyalarıyla tam bayt eşliğini doğruladım. Altı aday gövdesini ve altı özgün gövdeyi karşılaştırdım. Tam 251.626 baytlık fark özgünlerden aynı sırada yeniden üretildi. Dış seal proof 9.730 bayt/4c5d1b77… ve üye kayıtları gerçek arşivle eşleşti.

| Dosya | Aday baytı | SOURCE02 karşılaştırması |
|---|---:|---|
| run_matrix.py | 53.226 | preparation_decision eklendi. ancestors ve main değişti, 15 tanım aynı. |
| observe-case.ps1 | 74.621 | 35 işlev gövdesi aynı. Listener-Pins, Observe-TestListener ve Poll değişti. New-ListenerPollReceipt ile Record-ZeroListener eklendi. |
| portable_metadata.py | 13.339 | Tam bayt eş, f08ac450… |
| INPUT-READ-MANIFEST-01.json | 73.350 | Tarihsel gövde tam bayt eş, c7698113… |
| LINKED-EVIDENCE-READ-01.json | 188.068 | Tarihsel gövde tam bayt eş, 85dcfdb0… |
| R4-PREPARATION-INPUTS-01.json | 192.453 | Yeni G4 girdisi. 67 normal satır, 24 güncel ve 33 tarihsel faz girdisi. |

Gerçek normal stdout sırası ve path/blob digesti 3ef6d92b… doğrulandı. 67 yolun G4 Git ağaç ve bloblarıyla mode/type/OID/canonical kimliği karşılaştırıldı. Sekiz çalışma alanında 536 doğrudan fiziksel okuma 170.528.736 RAW bayt verdi. 57 faz girdisi, dört tarihsel STOP ve kaynak okuyucularının fiilen eriştiği 110 tarihsel gövde özgün hash’lerle eşleşti. Tarihsel içeriklerin tümü için yeni semantik denetim iddiası yoktur. Başlangıç dosya kontrolü kanıtındaki 32883 araç oturumu ve çıkış 0 görüldü. PID ile ayrı ham stdout/stderr yakalaması mevcut değil.

Her iki Python kaynağının konumlu tam AST’sini bağımsız yeniden oluşturdum. Önceki ve yeni import listeleri eş. PowerShell için üreticinin ayrıştırma kaydını özgün kaynak metniyle karşılaştırdım. 40 işlev ve 346 komutun kaynak yerleri, 1.296 üye erişimi ve 12.915 AST düğümünün konumları denetlendi. Altı sentetik boş blok 0/0 konumludur. PowerShell’i veya paketli kodu çalıştırmadım. AST kaydı tek başına çalışma zamanı kanıtı değildir.

## Yedi yöntem koşulu ve S1–S4

1. Poll 705–708 tek genel sorgu ve tek snapshot alır. Index-Snapshot 240–264 ilgili mükerrer PID’yi reddeder. Owned için 723–728 başarılı Identity/Same, yeni child için 740–761 aynı snapshot içinden Identity ve Acquire-Owned gerekir. again döngüsü aynı listeyi dolaşır. Eksik, geçmiş veya mükerrer satırdan geçerli pre-TCP makbuzu çıkmaz.
2. 425–430 ve 433–458 genel sorgu ve tam kimlik ile sahiplik bağını TCP’den önce kaydeder. 554–631 aynı Owned satırı, kayıt, Process, SafeHandle, makbuz referansları, association, gerçek launcher borrow veya registry owner, yaşam/durum ve tekillik koşullarını kontrol eder. Native-LiveProof ve Acquire-Owned ön/son canlılık aralığı ile tam CIM ticks/altı kesir native eşlemesi önceki kaynaktakiyle aynı. Sırf PID, eski acquisition saati, son disposal veya ref eşliği yeterli olmaz.
3. 654–676 özgün TCP sahibinin tipini, tek owned adayını, ordinal loopback adresini ve integral/izinli portu target kimliği ve dedup öncesinde sınar. Yabancı PID’ye sahiplik atanmaz. Bozuk PID, çoğul sahip veya ikinci güvensiz endpoint önceki iyi örnekle geçemez. Dört yasak port korunmuş.
4. Read-CimRows 182–206 özgün çıktıları toplar. Kısmi hata yolunda ilk hatayı kaydedip fırlatır. Hatasız ham sıfır ve tek satır 676–695’te ayrı dallardadır. Birden çok satır STOP. Tek satırda yalnız mevcut dar present-null veya tam Identity uygulanır. Kimlik istisnası Count0’a çevrilmez.
5. 586–631 genel sorgu, ön kayıt, TCP ve tek hedef sorgusunun sıra/zaman/key bağlarını denetler. 632–651 her kabulde boş adaylar, currentIdentity unavailable, ayrı prior kimlik, endpoint tipi/kararı ve association değerlerini skaler olarak yazdırır. Yazıcı yokluğu veya yazma/serileştirme hatası geri dönen başarıya dönüşmez. 679–698’te bu olay, endpoint dedup’tan önce gelir. Aynı endpointin ikinci sıfır örneğinin de ayrı olayı vardır.
6. Count0 yalnız 875’teki Poll -TestListener yolundan erişilir. Cleanup 891/903/907 varsayılan Poll’u çağırır; 779–785 tek tam güncel satır ister. Final 911 sonrası kendi TCP/CIM yokluk yolundadır. Count0 yaşam/exit/yokluk flag’i değiştirmez ve termination/disposal yetkisi üretmez. Primary, parent, again, STOP, FSW/fixture, deepest-first cleanup ve ilk hata korunur.
7. Native komut ve Process/SafeHandle erişimlerini doğrudan ve çağrı zincirlerinden karşılaştırdım. Get-CimInstance ve Get-NetTCPConnection birer kaynak noktası; Read-CimRows 6, Read-Listeners 3, New-Query 9, Acquire-Owned 2, Native-Entry 3’tür. Yeni Count0 yolunda native getter, handle yeniden edinme, IsClosed sondası, retry veya subscription eklenmemiştir. 300/420 saniye, 30+10 saniye, 5.000/3.000 ms, 5 dakika/10 saniye ve 10.000 ms sınırları ile RED/restore/PE-PDB/TRX/ilk STOP ölçütleri korunmuştur. Bu yalnız kaynak yapısı ve sabitlerin incelemesidir.

## Yedi mekanik tüketici

| Tüketici | Sonuç |
|---|---|
| İki bağımsız faz okuyucusu | Python 317–375 ve PS 17–65 sabit R4/O4/audit/karar yolu, 64 küçük hex, tek okumadan strict UTF-8, baştaki karar bölümü ve 6 hazırlama/7 ölçüm alanını doğrular. Python altı manifest üyesini yeniden hash’ler. PS manifest pinini bağımsız okur. Gelecek ölçüm kararının hash’i uydurulmamış. Sonraki PS matris okuması B1 kapsamındadır. |
| Faz verisi, iki normal okuma | Python 376–412 gerçek 67 sıralı satır/tekillik, producer stdout/footer ve ayrıca sıralanmış digest ister. 489–490 her vaka için normal girdilerin gerçek RAW’ını okur. 24/33 ve 110 harici bağ korunur. |
| Git child sanitizasyonu | Python 413–415/434 ve PS 854 sonrası aynı 3.433 bayt/3ec2f524… kimliğine bağlıdır. 21 alan child kopyasında silinir; KEY ve profil kontrolleri korunur. PS’nin parse ettiği aynı bayt güvencesi B1’de eksiktir. |
| Helper ve iki gerçek okuyucu | Python 416–433 eski hayalî matrix_SHA256 alanını kullanmaz. Ayrı kilitli matris, iki gövdenin boyut/SHA’sı, G4/tree/helper ve sıralı sekiz case/worktree doğrulanır. 75d6428b… köprü ve 5da5d57b… üst dizin gövdeleri kilitli tariflerle eş. F/G4 complement 27.149’dur. |
| 546 yol ve 21 ata | Python 241–272 ile 489–495 ve aşama kontrolleri gerçek kaynak/restore, proje köklerinden türetilen sıralı 21 ata, dizin türü/özellik/reparse ve adlandırılmış metadata yokluğuna bağlıdır. İlk sayım .git dahil 27.164 fiziksel dosya; izlenen 27.163; kök dahil 4.681 dizindir. |
| Aşama çağrıları | Python 463 sonrası tool pinleri, özel O4, offline NuGet, bir kez version_argv_once_only, restore/build/test/classifier argv, cwd, TRX, PE/PDB ve özgün dosyayı RAW geri yükleme akışı korunur. |
| Gözlemci girişi | PS 65–74 tekil case/stage/argv, TEMP/worktree/private_output ve binding; 757 dotnet image ve 854 sonrası gerçek policy/çocuk ortamı tüketir. Kesin matris, stage binding ve policy kullanılmadan önce B1 kapanmalıdır. |

Fiilî model/efor ölçülmedi, istenen seçim miras alındı. Bu denetimde SDK, ürün, native observer veya sınıflandırıcı çalıştırılmadı. Root’un bağımsız benimseme ve ayrı ölçüm kararı beklenir.
