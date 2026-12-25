# Ali referansları — bağımsız salt okunur inceleme

## Kaynak ve sınır

İki exact-main gövde tam okundu; SHA256 değerleri CURRENT-MAIN-SOURCES manifestiyle eş. Manifest ref'i 8dd65d74eb5e505dd2d6109acc17183c2dfd5d69; CT HEAD937926c ve temiz durum burada yeniden Git ile ölçülmedi, sağlanan kayıttır. Root README, DESIGN-01 ve doğum-HANDLE bağımsız incelemesi tam okundu. Sonuncunun gerçek yolu docs/records/reviews/MOD-0230 altındadır. İstenen model/efor inherited; fiilî model/efor unknown.

## İddiaların destek düzeyi

PVG harness169 kendi mongod'unu Process.Start ile yaratıp aynı receiver'ın StartTime/Id bilgisini saklar;296–303 saklanan receiver ve başlangıç zamanını kontrol ederek kill/wait yapar. Bu, başlatılan sürecin sahiplik kontrolüne örnektir; CIM'de sonradan görülen kısa ömürlü testhost'a ilk erişim örneği değildir. Kernel HANDLE sürekliliği ve tek başarılı kernel close makbuzu da bu gövdede ölçülmüş değildir.

Inventory probe kendi Start-Process sonuçlarını takip eder; sağlık yanıtından sonra PID'den Get-Process ile zaman okur; iki başlatmanın PID/zamanını ve binary hash'ini raporlar. Child doğum edinimi, native HANDLE zinciri veya debugger/CLR şeffaflığı göstermez. Uzun süre hizmet veren süreç akışıdır; tüm olası yaşam süreleri için garanti çıkarılamaz. Başka modül yalnız okundu; uyarlama yetkisi yoktur.

Böylece Ali'nin “bu iki örnek ihtiyacı karşılamıyor” açıklaması desteklenir. “origin/main'in tamamında doğrulanmış örnek yok” önermesi iki dosyayla kanıtlanmaz: manifest repo çapında yokluk araması yapılmadığını açıklar. ZIP'i görmedikleri açıklaması verilen yanıtın sınırıdır; bu dosyalar ZIP incelemesi veya çalıştırma kanıtı sağlamaz. Daha önceki sınırlı Root araması da evrensel yokluk kanıtı değildir.

## R4 ve üç engele etkisi

R4 için yeni kabul kanıtı yok: 0/8 REWORK korunur. CIM#8 testhost36856 satırından sonraki ilk edinim başarısızlığı ile primary33812 exit0 ayrı kalır; kesin testhost çıkış anı çıkarılmaz.

E1 için native adapter'ın kimlik/image/zaman ve tek sahip/close eşdeğerliği; E2 için bu CLR/testhost'ta debugger exception, breakpoint ve stdin/pipe davranışı; E3 için pending event, owner-thread/observer kaybı ve henüz kabul edilmemiş child'ın gerçek süre içinde doğrulanmış temizliği hâlâ açıktır. Kendi sürecini başlatmak bu üçüne cevap değildir. AC45 literal Process sınıfı istemez; bu şart R4 alt yöntemine aittir. Bu ayrım aktif debug launch'ı kendiliğinden yetkilendirmez.

## Tek somut öneri

Root bu incelemeyi, “sunulan iki referans dış gözlemci ediniminin yerine geçmiyor” sonucu olarak benimseyip bu referans araştırma kolunu kapatsın. Aynı dış soruyu veya aynı genel tasarımı tekrarlamak ilerleme sağlamaz. Yeni feasibility izni isteyen paket şu aşamada hazırlanmasın.

Gerçek eksik girdi, çalıştırılacak exact aday programın child'ı çıkıştan önce hangi erişim ve sahiplik zinciriyle bağlayacağı; bunun test davranışına etkisinin nasıl ayrılacağı; pending olay/owner kaybında hangi ölçülebilir son kayıtla ve mevcut süre bütçesinde temizlik kanıtlayacağıdır. Genel API adı veya kapsam onayı bu kararları doldurmaz. Somut aday ve bu karşı örnekler için kanıt sözleşmesi gelirse Root önce statik uygunluğu değerlendirir; bu rapor aday seçimi, kod/native/SDK/query/runtime veya yeni ölçüm yetkisi değildir. READY/GO/ACCEPTED hükmü verilmedi.

Rapor/proof dışında yazım, Git işlemi, dış mesaj, ürün/test/runner/observer değişikliği veya yeniden koşu yapılmadı.