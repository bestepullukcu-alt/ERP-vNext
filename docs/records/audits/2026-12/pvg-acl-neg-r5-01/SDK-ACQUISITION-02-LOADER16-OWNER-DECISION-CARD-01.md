# Karar: Koşul16 için sahibin önündeki tek karar — henüz onay yok

2026-12-05 Asia/Baku. Bu kart CT'nin iki bağımsız koşullu kapsam görüşünü ve açık koşullarını birlikte sunduğu karar özetidir. Yeni bir module pack veya kaynak kabulü değildir. İncelemelerin exact hedefi SDK-ACQUISITION-02-LOADER-ALTERNATIVE-CONDITION-16.md; sonuçlar SDK-ACQUISITION-02-LOADER16-SCOPE-RESULTS-CT-01.md ve iki özgün raporda bulunur. Bu kart ayrıca bağımsız incelenmiş yeni bir uygulama gibi gösterilemez.

## Onaylanması önerilen dar fark

Yalnız aynı kullanılmamış SDK02/attempt2 dosya edinimi için, üç sabit DLL'nin ilk kodu çalışmadan önceki gerçek köken kanıtı yerine, önce disk kimlikleri ve çift yokluk okuması; olağan Windows yükleyicisi/süreç güveni varsayımı altında doğal Python başlatma/importları; ardından DNS ve indirme öncesi çift tam yüklü-modül okuması ile her hedef için tek beklenen yol ve taze disk pini eşiği kabul edilebilir. Üç hedef libcrypto-3.dll, libssl-3.dll ve python3.dll'dir.

**Risk:** Yanlış dosyanın kodu kontrol öncesinde olağan kullanıcı yetkileriyle çalışabilir, kalıcı değişiklik veya ağ erişimi yapabilir, guardı ve makbuzu bozabilir. Sonraki STOP bunları geri almaz. Bu etkiler için işlem izni verilmez. Sonraki eş anlık gözlem ilk kod kökenini, aradaki değişmezliği, bellek=disk eşliğini veya bozulmuş süreç makbuzunun doğruluğunu kanıtlamaz. Kalıcı tam envanter tutulmadığından dış okuyucu tüm liste eşliğini yeniden hesaplayamaz.

Dar teknik kapsam, mevcut retained self handle üzerinde yalnız K32EnumProcessModules eklenerek18/10/8→18/10/9 ve mevcut PyRun_StringFlags'ın aynı thread/GIL/interpreter/__main__ içinde tam iki çağrıya ayrılmasıdır. İki çağrı, bir yerine **iki compile/exec audit olayı** oluşturur; ikinci olay ikinci gövdenin önkapılarından önce gelir. Seçili hook/host bu nedenle ek yetkisiz dış etki gerektirirse durulur ve kapsam yeniden sorulur.

Dört enum/1024HMODULE/8192B x64,4096yol/32768WCHAR sınırı ve yalnız üç hedefe ait sınırlı kalıcı kayıt korunur. Her gözlem, ait olduğu gerçek disk ölçümüyle ve aynı attempt/sıra/frame/terminal zinciriyle ayrı bağlanır; tek geç pin iki okuma sayılamaz. İlk initializer öncesi gerçek olağan-kullanıcı dispatch/parent bağı sonradan ölçülen tokenla karıştırılmaz; kurulamıyorsa durulur. İlk Python dönüşü tam başarı, finalize, restore veya247 açmaz. İzinli reader/guard çalışır; izinsiz asenkron Python/import işi yoktur. Ref/status/GIL/buffer/pending cleanup koşulları ve altı açık bulgu gelecek exact kaynakta karşılanır.

## Cevabın etkisi

**«hazırlık-onayla»** bu tek yeni risk/kapsam farkını, yukarıdaki tüm açık şartlarla kabul eder ve yalnız ayrı teknik ajanın yeni immutable kaynak taslağını hazırlamasına açık yetki verir. CT doğrulama, iki yeni exact-source incelemesi ve küçük kayıtları yönetir. SDK edinimini başlatmaz; SDK çalıştırma, ürün değişikliği, çalışma testi, yayın, push/PR veya kapı atlama izni vermez. 900/840/960/45/10/poll45/raw-wire16MiB/caller<25000/IOpeak8/normal247-strict958000/Root959000/O1/119 ve tek slot/no retry korunur. Yeni aile, helper, preload, PID açma/dup/hak yükseltme veya genel ayar etkisi yoktur. Gerçek dispatch için normal gate/DoR, fresh context, adoption, ayrı GO02 ve araç kabulü beklenir.

**«dursun»** yeni farkı ve yeni kaynak hazırlığını reddeder; Source21'in mevcut duruşu ve kullanılmamış tek slot korunur. Cevap yoksa aynı duruş sürer. İnceleyicilerin önerdiği sahip/tarihler insan taahhüdü değildir.

Yeni kararın nedeni: yürürlükteki PENDING-SOLUTION-02.md satır40 yeni API için ayrı scope kararı ister; SDK-PROTOCOL-SCOPE-OWNER-APPROVAL-06.md satır13 yalnız18/10/8'i onaylar. Bunlar önceki onayın tekrarı değildir. Risk eşiği de ayrıca değişmektedir. Bu kayıtta sahip onayı gözlenmedi.
