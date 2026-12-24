# R4 hazırlama kaynağı 02b — bağımsız inceleme

**UYGUN. Açık 0 kritik, 0 engelleyici, 0 diğer bulgu.** Önceki B1 ve D1 kapandı. Bu hüküm yalnız mühürlü altı dosyanın kaynak incelemesi içindir. R4 geçerli çift sayısı 0/8. Ölçüm için Root’un bu sürümü benimsemesi ve aynı manifesti adlandıran ayrı karar gerekir.

## Önceki iki bulgunun kapanışı

Gözlemcinin Read-Pinned işlevi 16–22’de yolu bir defa ReadAllBytes ile açıyor. SHA-256 hesabı, eşitlik kontrolü, katı UTF-8 çözme ve JSON ayrıştırma sırasıyla aynı yerel bayt dizisine uygulanıyor. 71’de matris, 76’da aşama derleme bağı ve 860’ta Git çocuk ortam politikası bu tek işlevi kullanıyor. Eski karşı örnekte doğrulanmış A’nın ardından yol B’ye döndüğünde B kullanılabiliyordu. Artık yol değişse bile ayrıştırıcı A’yı alır. İlk okuma B’yi döndürür ve özeti farklı çıkarsa ayrıştırmaya geçilmez. Geçersiz UTF-8 de ayrıştırmadan önce hata verir. Çalışma zamanı dosya değişimi uygulanmadı.

Python’un etkin O4, faz, G4 kaynak kümesi, hazırlama yetkisi, F/G4 ve kapanış metinleri ile PowerShell’in kök/matris ret metinlerinde R4/G4 doğru. Tarihli R3 kanıt başvuruları ve F üzerinde alınmış ortak GREEN kendi kimliğini taşıyor. Önceki 0/1/1 hükmü aday 01’in kaydında korunuyor.

## Fiziksel kaynak ve karşılaştırma

Normal G4 taşıyıcısından R3 STOP içindeki SOURCE02 arşivini açtım. Başlangıç ZIP 115.131 bayt/69b7550e…, manifest 19.936 bayt/d4056843…. R4 01 ve 02b için arşivlerdeki 22 ve 27 üyenin tamamını açıp CRC, uzunluk ve SHA-256’yı kontrol ettim. Her üyeyi kendi O4 kopyasıyla bayt bayt karşılaştırdım. 02b ZIP 1.052.243 bayt/43051ec3…, manifest 13.305/65d3b25b…, dış mühür kanıtı 14.245/0dd3337d…. Üç sürümün altışar gövdesinden iki tam farkı bağımsız ürettim. SOURCE02→02b 255.916 bayt/46a91a38…, 01→02b 11.972 bayt/b1b0f51c…. İkisi de paket içindeki farkla tam eşleşti.

| 02b manifest üyesi | Bayt | Kaynak karşılaştırması |
|---|---:|---|
| run_matrix-r4-02b.py | 53.247 | 01’den yalnız main gövdesi değişti. R3’ten preparation_decision eklendi, ancestors ve main değişti. |
| observe-case-r4-02b.ps1 | 74.809 | 01’deki 40 işlevden yalnız Read-Pinned gövdesi değişti. En üst kapsamın sürümlü manifest adı ve etkin hata metinleri incelendi. |
| portable_metadata.py | 13.339 | Üç sürüm arasında birebir. |
| INPUT-READ-MANIFEST-01.json | 73.350 | Üç sürüm arasında birebir. |
| LINKED-EVIDENCE-READ-01.json | 188.068 | Üç sürüm arasında birebir. |
| R4-PREPARATION-INPUTS-01.json | 192.453 | Aday 01 ile birebir. Gerçek G4 faz gövdeleri ve normal sırası doğrulandı. |

Python required_files kümesi altı adla tam eş. Python 365–371 sürümlü manifesti ve üyeleri doğruluyor. 565–568 sürümlü PowerShell dosyasını gerçek ölçüm kararı yolu/özeti ve hazırlanan manifest özetiyle çağırıyor. PowerShell 33 aynı manifesti açıyor. Teslim kaydındaki sürümlü Python giriş adı ve üç zorunlu CLI alanı kaynakla eş. İlk 02 taslağının dokuz ZIP üyesini ve kendi kanıt bağını denetledim. Önceki negatif rapor ve kanıtının iç ve dış kopyaları özdeş. Mühürleme aracındaki ad çakışmasından sonra eski aracın 16.646 baytı dondurulmuş 01 aracıyla aynı, yeni aracın ayrı fiziksel yolu ve e5c934cc… özeti doğrulandı. Bu kontrol son dosya durumunu gösteriyor. Bildirilen ara işlem bir ölçüm girişimi olarak sayılmadı.

## Dinleyici yöntemi ve hata yolları

1. PowerShell 711–714 tek genel CIM sonucundan snapshot ile PID dizinini oluşturuyor. İlgili mükerrer PID’yi Index-Snapshot reddeder. 729–734 başarılı tam Identity/Same, 746–767 aynı snapshot içindeki yeni child için tam Identity, eşleşen parent ve başarılı Acquire-Owned gerekir. again aynı listeyi yeniden dolaşır. Eski alım zamanı veya eksik ilk satır bu poll için makbuz sağlayamaz.
2. 431–436 tam kimliği ve özgün genel satırı bağlar. 439–467, TCP’den önce sahiplik kaydı, Process, SafeHandle, receipt, association ve zamanlarla skaler kanıt yazar. 560–638 mevcut ve önceki tekil referansları, registry PID/nesne çakışmalarını, launcher borrow veya registry sahipliğini ve önceki başarılı native bracket’ı sınar. Eski polldan satır, değişen receiver, önceki STOP/gap, disposal, PID reuse veya yaşam bayrağı değişimi reddedilir.
3. 665–679 ham TCP PID tipini, tek owned adayı ve özgün endpoint’i her seferinde kimlikten önce sınar. Ordinal adresler 127.0.0.1 ve ::1, port pozitif integral ve en çok 65535 olmalıdır. 27017, 5000, 5001 ve 5011 reddedilir. Tanınmayan PID’ye sahiplik verilmez. Aynı endpoint’in önceki iyi gözlemi bozuk PID, çoğul sahip veya güvensiz yeni endpoint’i örtemez.
4. Read-CimRows 188–212 ham sağlayıcı çıktılarını toplar. Kısmi dönüşle hata olursa özgün hata kaydedilip yukarı iletilir. 680–700’de tek hedef sorgusunun başarılı sıfır sonucu ayrı ele alınır. Birden fazla satır reddedilir. Tek satırda önceki present-null özel yolu veya tam Identity uygulanır. Yanlış/dolu ya da bozuk tek satır Count0’a çevrilmez.
5. Genel sorgu, pre-TCP kayıt, TCP ve tek hedef CIM’in sıra/zaman koşulları 592–631’de bağlanır. 638–657 her kabulde boş ham listeyi, mevcut kimliğin elde edilemediğini, önceki tam kimliği, endpoint’in özgün değer/tiplerini ve association’ı aynı gözleme yazar. Skaler kanıt hemen serileştirilir. Yazıcı yoksa ya da yazma hatası oluşursa işlem kesilir. 702–704’teki dedup daha sonradır. Tekrarlanan endpoint için ikinci sıfır örneği ayrı kanıt ister.
6. 881’deki Poll -TestListener bu kabul yolunu açar. Cleanup 897/909/913’teki Poll’lar varsayılan yoldadır. 779–790’ın tek tam güncel satır şartı ile 917 sonrası nihai TCP/CIM yokluk denetimi ayrı kalır. Count0 yalnız geçmişe dönük provider PID korelasyonu sağlar. Çalışır durumda olma, güncel tam kimlik, exit zamanı, socket sürekliliği, münhasır sahiplik veya temizleme yetkisi üretmez. First-error, parent, primary, deepest-first stop, tek disposal, FSW/fixture ve finalabsence akışları kaynakta korundu.
7. Üç sürümde komutları ve üye erişimlerini çağıran işlev ve satırlarına göre karşılaştırdım. Get-CimInstance ve Get-NetTCPConnection birer kaynak noktasıdır. Read-CimRows 6, Read-Listeners 3, New-Query 9, Acquire-Owned 2, Native-Entry 3 ve Native-LiveProof 2’dir. HasExited 8, SafeHandle 1, IsClosed 7, Kill 1, WaitForExit 1 ve Dispose 6’dır. Count0 yoluna native sorgu, getter, yeniden handle alma, retry veya zaman bütçesi eklenmedi. 01→02b değişikliği dosya okuma, kriptografik özet ve UTF-8 çözme ile sınırlıdır. Sabit 300/420 saniye, 30+10 saniye, 5.000/3.000/10.000 ms ve gözlemci süre sınırları aynı.

## Yedi mekanik tüketici

| Tüketici | Kaynak ve özgün veri karşılaştırması |
|---|---|
| Faz kararları | Python 317–375/394–402 ve PowerShell 23–69 bağımsız okuyucular. Sabit yol, 64 küçük hex, katı UTF-8, baştaki ve kapalı karar bloğu, tekil alanlar ve altı hazırlama/yedi ölçüm alanı. Hazırlama kararı 5daaab49… ve prompt/matris bağları gerçek. Gelecek ölçüm özet alanı null. |
| İki normal okuma | Python 376–412 ile 489–490. Normal üretici stdout sırasındaki 67 path/blob, tekillik, footer ve sıralanmış digest 3ef6d92b… ile karşılaştırıldı. G4 Git ağacının 67 mode/type/OID ve canonical özeti, sekiz vakada 536 fiziksel RAW okuması ve toplam 170.528.736 bayt eş. Faz okumalarında 24 güncel + 33 tarihsel + iki ayrı STOP girdisi görülür. R1/R2 tarihsel 33’te. 110 seçili harici gövdenin fiziksel uzunluğu ve hash’i doğrulandı. |
| Git child politikası | Python 413–415/434 ve PowerShell 860 aynı policy yoluna ve aynı 3.433 bayt/3ec2f524… pinine bağlı. 21 değişkenin yalnız child kopyasından çıkarılması ve KEY/profil denetimleri korunuyor. |
| Helper, köprü ve ata okuyucuları | Python 416–433, tarihli helper e2b26804…, özgün proof ve F/G4 complement 27.149. Gerçek köprü 2.362.290/75d6428b… ve ata 41.267/5da5d57b…. Matrisin beklediği boyut/SHA, G4/tree/helper, sekiz sıralı case/worktree gerçek gövdelerle aynı. Sonradan eklenmiş bir matrix_SHA256 alanına bağımlılık yok. |
| Fiziksel girdiler | Python 241–272, 489–495 ve aşama kontrolleri. Sekiz vaka için okuyucularda 546 girdi ve 21 ata bulunuyor. Sıralı proje kökleri, dizin öznitelikleri, reparse ve adlandırılmış metadata yokluğu kontrolleri korundu. Matris 27.163 tracked, .git dahil 27.164 fiziksel dosya ve 4.681 dizinle eş. Bu inceleme tüm dosyaların yeni fiziksel envanterini almadı. |
| Çalıştırıcı | Gerçek matrisin sekiz vakası ve 16 RED/restore-green aşaması kilitli. Çocuk ortamı ve özel O4, bir kez version_argv_once_only, literal restore/build/test/classifier argv/cwd/TRX, orijinal RAW geri yükleme, sekiz tek-fault ve dört AI yükümlülüğü korundu. 548–575 derleme girdileri, taze PE/PDB, checksum/IL ve observer STOP koşulları; 596 sonrası TRX/assertion, sınıflandırıcı, ilk hata ve çift kaydı değişmemiştir. |
| Gözlemci | 71–82 tekil matris vakası ve stage argv, binding, TEMP/worktree/private_output. 763 itibarıyla izinli child image, 860 sonrası aynı policy ve native çağrı. İlk dört vakada fixture sıfır, geri kalanlarda pozitif fixture koşulu ve Mongo yokluğu, nihai süreç/listener/dizin temizliği kaynakta korunuyor. |

## Kanıt sınırı

İki Python dosyasının konumlu tam AST ve import listelerini bağımsız yeniden ürettim. PowerShell ayrıştırıcı çıktısını üç sürümde gerçek kaynak dilimleriyle eşledim. 02b için 40 işlev, 344 komut, 1.302 üye erişimi ve 12.938 düğümün konumu denetlendi. Sentetik boş bloklar 0/0 konumlu. Çağrı grafiği ve değişmeyen gövdeler eşlik eden kanıtta listelendi. PowerShell ayrıştırıcısını yeniden çalıştırmadım.

Hazırlama başlangıcı dosya kontrolü, 32883 oturumunda çıkış 0 olarak kaydedilmiş. Ayrı PID ile ham stdout/stderr yakalaması bulunmuyor. Bu tarihli kontrol 8×597 seçili girdiyi kapsar. Güncel canlı helper veya eksiksiz tüm çalışma alanı okuması olarak kullanılmadı. Denetimde SDK, ürün, gözlemci ve classifier çalıştırılmadı. O4 runtime ve sekiz vaka çıktı kökü dosya mevcudiyet kontrolünde yoktu. Çalışma zamanı satırları, çiftler, ölçüm başarısı ve yeni faz yetkisi üretilmedi. İstenen model/efor miras alındı, fiilî model/efor ölçülmedi.
