# R4 ilk STOP — bağımsız E2 sonuç incelemesi

**STOP. R4 kabul koşulu karşılanmadı. Geçerli çift 0/8.** NEG01 RED beklenen assertion ile tamamlandı. Restore testinin TRX’i Passed, gözlemci çıkışı 98 ve restore classifier kaydı yok. İlk hata yeni çocuk PID 36856 için native süreç nesnesinin edinilememesidir. Açık kabul engeli 1. Kanıt bütünlüğü incelemesinde ek kritik/engelleyici/diğer bulgu 0/0/0.

## Karar, çalışma ve sayım

Root’un a48b5cb2 kararındaki yedi alan, gerçek d4831f9b… GO, 160bfc8a… prompt, a0c8a2b0… matris ve 65d3b25b… manifest ile bağlandı. Aynı manifest çalışma sırasındaki authority.json kaydına, dış argv’ye ve iki gözlemci çağrısına geçiyor. 43051ec3… kaynak ZIP’inin 27 üyesi CRC ve fiziksel kopyalarıyla eş, altı kaynak dosyasının pinleri doğru. Başlatıcı PID 17968, koşucu PID 4264. UTC 16:47:25.294516 başlatma, 16:47:25.307167 Popen dönüşü ve 16:49:04.054811 dış bitiş. Tek konu çalışması 98 ile bitti. Dış stdout/stderr sıfır bayt. Başlatıcı hata listeleri boş. Özel aşama akışları ayrı dosyalarda mevcut.

| Vaka ve aşama | Gerçek E2 kanıtı | Sonuç |
|---|---|---|
| NEG01 RED | Build PID 10392 çıkış 0. Gözlemci 31384 ve test ana çocuğu 2420 çıkış 1. Aynı TRX ile classifier PID 2140 çıkış 1, YENİ=1. | Tek hedef Failed, skip 0. Beklenen RED elde edildi. |
| NEG01 restore-green | Özgün RAW geri yüklendi. Build PID 4460 çıkış 0. Test ana çocuğu 33812 çıkış 0. Gözlemci 30624 çıkış 98. | Tek hedef Passed, skip 0. Restore classifier ve tamamlanmış aşama/çift kaydı yok. |
| NEG02–NEG08 | Her vaka kökünde yalnız 129 baytlık NuGet.Config bulundu. Komut veya vaka aşaması makbuzu yok. | Yedi vaka yürütülmedi. NEG05–08 özel fixture ve dört AI vektörü ölçülmedi. |

Sekiz çiftin tamamlanması için her iki aşamada da beklenen test ve classifier sonucu, tam gözlemci kapsamı ve temizleme kanıtı gereklidir. RED ve restore test çıkışlarını tek başlarına çift olarak saymadım. Tarihsel R2’nin 1/8 sonucu ve R3’ün 0/8 sonucu kendi koşularında kaldı.

## Değişmez ilk olay ve sonraki kayıtlar

1. Restore sırasında genel CIM sorgusu 8, test-observation/poll-snapshot bağlamında UTC 16:48:44.1902381–16:48:44.3482321 aralığında hatasız döndü. Yeni çocuk için bağlanmış tek ham adayın beş özgün alanı dolu. testhost.exe PID 36856, parent PID 352, case01 bin/Debug/net8.0/testhost.exe, CIM oluşum zamanı 16:48:43.6610360 ve ticks 639317405236610360. Parent 352, o aşamanın edinilmiş süreç kayıtlarında bulunuyor. Tek aday sayısı bu hedefe aittir.
2. İlk olay UTC 16:48:44.4732964. observe-case-r4-02b.ps1 satır 881 → Poll 764 → Acquire-Owned 353 zincirinde GetProcessById(36856) için “Process with an Id of 36856 is not running.” kaydedildi. Özgün first-observer-error.json 5.830 bayt/a5ed1157… ve events.jsonl içindeki ilk hata nesnesi eş. Aynı identityKey’in başarısız makbuzunda processCreated, handlePinned ve fullyValidatedAlive false, disposeAttempts 0. Bu aday Owned kümesine girmedi. Aynı poll içinde bu aday için listener/Count0 dalına ulaşılamadı.
3. UTC 16:48:45.4277047’deki actual-test-exit 0 PID **33812** adına kaydedildi. PID 36856’nın native çıkış zamanı, çıkış kodu, kesin ömrü veya işletim sistemi/sağlayıcı kök nedeni kanıtta yok. Genel CIM satırı ile sonradan başarısız olan native edinimi ayrı olgulardır. R3’teki listener hedef sorgusu sıfır-satır durumunu bu koşuya taşımadım.
4. UTC 16:48:46.9446096’da nihai kontrolde benzersiz canlı testhost kimliğinin eksikliği ayrıca kaydedildi. Gözlemci 98 verdi. UTC 16:48:47.213270’de koşucu 574. satırın observer coverage/cleanup kapısında CORE yazdı (2.374 bayt/ca1e3cee…). Temizleme ve tanılama hata listeleri boş. Bu ortak koşulu reddettiren veriler ilk gözlemci hatası ve kapsam boşluğuydu. CORE ve teknik teslimde tamamlanan çift listesi boş, tekrar/fix kaydı yok.

## Derleme, test ve kaynak

CASE-SPEC’in orijinal span’ı NEG01 harness dosyasında tam bir kez var. Bildirilen tek değişimi özgün RAW’a uygulayarak saklanmış mutantı ve 430 baytlık unified diff’i bağımsız olarak yeniden oluşturdum. Özgün 15.302 bayt/f8a91d03…, mutant 15.277 bayt/eae1208c…, diff 509468f5…. CORE yazılırken current_source_is_mutant alanı bilinmiyor olarak kaydedilmiş, son doğrulanmış değer original. CORE sonrasındaki bağımsız dosya gözlemi ve bu E2 incelemesindeki fiziksel dosya korunmuş özgün RAW ile tam eş. LF baytlarından çıkarılan Git blob 8a8c69ab0086dd5c0bb893422c5224d99fc7148c ve canonical SHA, kilitli G4 köprüsüyle eş.

İki derlemenin korunmuş DLL/PDB baytlarını ayrı inceledim. PE debug dizininden CodeView kimliğini ve damgasını, Portable PDB kimliğini, CLI Module MVID ve MethodDef adını, 0x06000150 token’ını ve 275 baytlık yöntem gövdesini okudum. MVID RED için 4d9e995a-f185-4df6-8337-57f251045297, restore için 62aeb3d1-72fe-4ea2-8113-8f6e0be4c05a. İki PDB’nin Document ve MethodDebugInformation tablolarını ayrı ayrı çözdüm. Üç kaynak belgesinin hash’i aşamasının source binding’i, mutant/özgün harness ve test kaynaklarıyla eşleşti. Her iki taze derlemede assertion satırı 207 için statik IL aralığı [45,57). Bu aralık bir çalışma zamanı instruction pointer ölçümü değildir.

Doğrudan ayrıştırdığım iki TRX aynı Pvg_mongo_launch_arguments_follow_the_host_platform_without_weakening_isolation hedefini ve case01 test DLL’ini gösteriyor. Tekil definition, executionId ve testId birbirine bağlı. RED SHA-256 b14531e5ee501e0b99cda210bb97ae06103e5e740ffadda92f2030365ee4594c. Gerçek hata çerçevesi PvgPersistenceBoundaryScanTests.cs:207; Assert.DoesNotContain("--nounixsocket", windowsArguments) Windows argümanlarında bayrağı bulmuş. Restore TRX ed279f027058e0c01b61529619de76e8249a08c3d46f722344442b9e1cc1d1ae, Passed ve hata çerçevesi yok.

## Gözlem, temizlik ve veri izolasyonu

RED’in 72 ve restore’un 51 ham olayının tamamı okundu. Test genel gözlemlerinde sırasıyla 12 ve 6 TCP-öncesi tam kimlik makbuzu bulunuyor. İki aşamada kabul edilmiş Count0 korelasyon olayı sayısı sıfır. Dolayısıyla bu koşu R4’ün dar Count0 kabul yoluna çalışma zamanı doğrulaması sağlamıyor. Gözlenen owned endpoint’ler RED’de PID 26972/127.0.0.1:53145 ve restore’da PID 352/127.0.0.1:53153.

RED’de edinilmiş altı, restore’da dört native association’ın her biri bir kez dispose edildi. Son süreç ve listener yoklukları bu edinilmiş kimlikler için kaydedildi. Restore’un beşinci makbuzu başarısız edinime ait. İki aşamada unresolved_native_count 0, cleanup/diagnostic errors boş, watcher disposal 2, kaldırılmış abonelik 8, kuyruk 0, stream flush tamam. NEG01 fixture kökü 0, edinilmiş süreçlerde Mongo 0. Nihai temizlik önceki eksik testhost kapsamını kapatmıyor.

Başlangıç çalışma alanındaki kaydedilmiş 27.164 dosya ve 4.681 dizin, G4 HEAD/tree/branch ve temiz başlangıç makbuzları eşleşti. Altı girdi anlık görüntüsünde 546’şar yolun özeti kilitli köprü ve izinli tek RED değişikliğiyle karşılaştırıldı. Mevcut ata listelerinde 21 yol ve adlandırılmış build metadata yokluğu kontrol edildi. Matrise göre gerçek restore/build/test/classifier argv/cwd, tek SDK version 8.0.428, çocuk ortamı ve 21 Git değişkeni için kayıtlar eşleşti. Koşucunun ön/son cache kaydında 7.578 dosya ve aynı c53a8769a8212c1b97fcc1d36380a8e81e5577b36cb193be709a3fb1873a3ad8 özeti var. E2 bu önbelleği sonradan yeniden taramadı.

## İnceleme sınırı

O4’teki 169 dosyanın fiziksel yolu, bayt uzunluğu ve SHA-256 özeti teknik teslim ile karşılaştırıldı. Runner indeksinin kendi dosyasını hariç tutan 168 satırının üyeliği, RAW ve LF özetleri doğrulandı. 16 komut makbuzunun çıktıları, beş dış makbuz, ölçüm raporu ve proof ayrı okundu. Bu inceleme dosya, JSON, XML ve statik binary okumalarından oluştu. Çalışma zamanı sorgusu, test, cleanup, sınıflandırıcı veya retry çalıştırılmadı. Kaynak incelemesinin önceki UYGUN hükmü kendi hazırlama kapsamındadır. İş paketi geçişi ve kabul kararı Root’a aittir. İstenen model/efor inherited, fiilî model/efor bilinmiyor.
