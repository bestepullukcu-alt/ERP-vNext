# R4 ACL takip önerisine açıklama eki 01

26 Kasım 2026. Hazırlayan /root/pvg_s86_r2_writer; istenen profil inherited/high, fiilî model ve effort unknown. Bu ek, R4-ACL-FOLLOWUP-PROPOSAL.md dosyasındaki iki belirsizliği düzeltir. Asıl dosya ve SHA-256 8efaf7ef5d0d1b5ff26e83abec181a3aef46398127e1c50abb4f1c1134eb608b aynen korunmuştur. Aşağıdaki iki konuda bu ekin açık ifadesi esas alınmalıdır. Diğer güvenlik, kaynak, kanıt koruma ve normal kapı sınırları sürer. Bu belge henüz sahip kararı veya uygulama izni değildir.

## Tek sahip kararının kesin kaynak ve pin kapsamı

Yeni kaynak M′ yalnız test düzeltmesiyle oluşmuş gibi ele alınmamalıdır. Önerilen tek sahip kararı, şu bağlı adımları açıkça birlikte kapsamalıdır:

1. Mevcut MOD-0230 test dosyasında yalnız Configuration_scan_fails_closed_on_inaccessible_directory metodunun Windows DACL snapshot, restore ve doğrulama bölümünü, asıl önerideki dar koşullarla düzeltmek. Gerçek erişim reddi ve scanner kontrolü, tüm DACL/ACE içeriği ile sırası, diğer denetim bitleri, yeniden erişim ve özel fixture temizliği korunur. Yalnız DiscretionaryAclAutoInherited bitinin özgünde olmayan 0→1 geçişi için açık yöntem istisnası tanımlanır. Başka bayrak değişimi veya daha geniş eşdeğerlik sessizce kabul edilmez.
2. PLAN ve SOURCES ile ilgili module pack ve domain metadata'sını bu kesin dar yöntem, test bütçesi ve yeni doğrulama kaynağına uyarlamak. Eski plan, onay ve hashler yeni sürümmüş gibi kullanılmaz. Normal biçimde oluşacak son ürün kaynağı M′, onun gerçek tree kimliği ve o ağaçtaki pack hash'i ayrı kaydedilir. PLAN/SOURCES sürüm zinciri bu ölçülmüş kimlikleri göstermeli; belgenin kendi commit'ine ilişkin döngüsel veya uydurma hash üretilmemelidir.
3. Mevcut audit PS1 içindeki yalnız Main, Tree ve PackHash sabitlerini, şu anki 60, 61 ve 64. satırlarda, kesin M′ commit'i, onun tree'si ve o kaynakta bulunan kesin pack hash'ine mekanik olarak uyarlamak. Bu adım belirsiz bir “gerekirse pin değişikliği” değildir; yeni M′ için gerekli ve önerilen aynı kararın açık parçasıdır. Uyarlanmış kaynak yeni normal yerel P commit'inde sabitlenir. Bu kapsam mevcut üç sabitin değerleriyle sınırlıdır; yeni parametre veya guard eklenmez. Domain hash'i PLAN/SOURCES ve metadata zincirinde yer alır; mevcut PS1 doğrulayıcısı domain hash'ini ayrıca denetlemiyor. Bu eksiği gizlemek veya yeni bir domain-hash guard'ı icat etmek bu işin kapsamında değildir.
4. Ayrı test yazarı, ayrı audit pin yazarı gerekiyorsa o rol ve tek dosya sınırı, bağımsız inceleyen ve ölçücü ayrımı korunarak normal iş paketleri, son sürüm formal kayıtları, exact kaynak paketleri, HIGH prompt incelemeleri ve gerçek registered normal kapı 0 sonrasında ilerlemek. Kaynak pinlerinin mekanik olması bu kapıları kaldırmaz. Yeni P üzerinde de tam kaynak korunumu bağımsız incelenir; aynı yeni P/M′ çifti için gerekli gerçek altı üretici RED ve sonraki ayrı runtime talimatı, taze ortam ve ölçüm bağları kurulur. Yeni P, eski P'nin sonuçlarıyla başarılı sayılmaz.

Bu tek kararın onaya sunulabilecek somut metni şöyledir:

> Mevcut MOD-0230 ACL test metodunun yalnız Windows geri yükleme doğrulamasını, tanımlanan tam DACL ve diğer denetim bitleri eşliği ile dar auto-inherited 0→1 istisnasına göre düzeltmeyi; gerçek denial, scanner, erişim ve cleanup kontrollerini korumayı; PLAN/SOURCES ile ilgili pack/domain metadata'sını uyarlamayı; kesin yeni M′ kaynağı, tree'si ve pack hash'i belli olduğunda audit PS1'in yalnız mevcut Main/Tree/PackHash değerlerini yeni normal P'de bu kimliklere mekanik olarak bağlamayı; aşağıdaki sekiz benzersiz hedef ile Windows ve Unix doğrulamalarını normal bağımsız inceleme ve dağıtım kapılarından sonra yürütmeyi onaylıyorum. S-86'nın eski sabit M ve test-değişmez sınırından bu kesin yeni kaynak ölçümüne geçişi bu dar kapsamda kabul ediyorum.

Bu bir kullanıcı yanıtı değildir; ileride değerlendirilebilecek tek öneri metnidir. Aynı eski metot istisnasını ikinci kez istemenin yerine, yeni M′ ve bağlı kaynak güncellemeleri açıkça sunulmaktadır. İş kimlikleri, Expected HEAD ve kesin hashler CT tarafından normal hazırlıkta gerçek kaynaklardan bağlanmalıdır. Bu ek push, PR açma, main merge, yayın veya operasyon izni vermez.

Yeni P'de üç literal dışında bütün fonksiyonlar, diğer sabitler, guard, helper, argv sözleşmesi, ilk hata ve cleanup davranışı byte düzeyinde korunmalıdır. Test düzeltmesinde de tek mevcut metot gövdesi dışında kod kaynağı değişmez. Genişletme gerekirse durulur. Donmuş R4 üretici P'si, eski M ve başarısız çıktı/özel ham dizinleri düzenlenmez veya yeniden etiketlenmez. Üreticiye otomatik R5 etiketi verilmez; dış test kaynağı kusurunun ayrı düzeltmesi ve yeni kaynağa mekanik bağlama olarak kaydedilir.

## Sekiz benzersiz negatif hedef ve ortak kanıtın eşlenmesi

Eski AC-45 sözleşmesindeki altı hedef ile asıl önerideki dört ACL hedefinin iki ortak üyesi vardır: Windows deny uygulamasını kaldırma ve gerçek denial yerindeyken scanner'ı fail-open yapma. Aynı kesin son aday ve hash üzerinde, her biri ayrı uygulanıp derlenmiş bu iki gerçek RED, iki kaynak sözleşmeye birden açıkça eşlenebilir. Böylece bütçe on bağımsız hedef değildir; aşağıdaki sekiz benzersiz hedeftir.

| No | Ayrı dış scratch'ta tek mutasyon | Kırılması gereken anlam | Kaynak eşlemesi |
|---|---|---|---|
| 1 | Windows'ta --nounixsocket bayrağını koşulsuz eklemek | Mevcut Windows platform argümanı veya gerçek başlatma koruması reddeder | Eski AC-45 hedef 1 |
| 2 | Unix argüman dalından --nounixsocket bayrağını düşürmek | Mevcut Unix argüman assertion'ı reddeder; bu tek başına Unix runtime sonucu değildir | Eski AC-45 hedef 2 |
| 3 | ResolveBinary missing/relative korumalarını kaldırmak | Mevcut eksik ve göreli binary ret assertion'ları reddeder | Eski AC-45 hedef 3 |
| 4 | 27017/default-port ret korumasını kaldırmak | Mevcut güvenli port assertion'ı reddeder; gerçek development Mongo'ya bağlanılmaz | Eski AC-45 hedef 4 |
| 5 | Windows ACL deny uygulamasını kaldırmak | Gerçek UnauthorizedAccessException erişilemezlik önkoşulu kırılır | Eski AC-45 hedef 5 ve yeni ACL hedefi |
| 6 | Deny gerçekten uygulanmışken scanner'ı fail-open yapmak | Önkoşul hâlâ gerçek UnauthorizedAccessException iken scanner'ın aynı dizin için exact exception assertion'ı kırılır | Eski AC-45 hedef 6 ve yeni ACL hedefi |
| 7 | Restore sonrasında özgün olmayan ACE veya access-mask farkı bırakmak | Bütün DACL/ACE içeriğini karşılaştıran yeni restore doğrulaması reddeder | Yeni ACL restore bütünlüğü hedefi |
| 8 | DACL protected bitini yanlış geri yüklemek | AI dışındaki denetim bitlerini koruyan yeni restore doğrulaması reddeder | Yeni ACL inheritance/protection hedefi |

Sekizinin her biri aynı son adayın kaynak kimliğiyle, ayrı derlenen tek mutasyonun gerçek RED sonucu ve değiştirilmemiş aynı adayın GREEN sonucu ile bağlanır. Tam argv, mutasyonsuz ve mutasyonlu kaynak hashleri, test kimliği, beklenen assertion ve gerçek ham exit/TRX saklanır. Son aday hash'i değişirse eski sonuç yeni aday sonucu diye taşınmaz. Eski dört Mongo/argüman hedefi otomatik N/A değildir; final kaynakta bu sekizli planın içindedir. Ortak iki hedefin çift kaynak eşlemesi, tek negatifte iki farklı mutasyonu birleştirme veya tek toplu RED ile bütün hedefleri geçti sayma izni değildir.

Scratch mutasyonları yalnız güvenlik assertion'larının anlamını ölçmek içindir. Scanner, harness veya guard mutasyonu gerçek işçi kaynağına veya ürün commit'ine taşınmaz. Asıl düzeltmede bu kaynakların değişmemesi şartı sürer. Gerçek çalışma alanı ve başarısız M3 kanıtı negatif deney alanı yapılmaz.

Test bütçesi, mevcut gerçek kırmızıyı yeniden koşmadan, düzeltilmiş kesin adayda hedef Windows testi ve tam PVG API Windows süiti, bu sekiz benzersiz derlenen negatif/aynı GREEN bağları ve gerekli gerçek Unix CI olarak tanımlanır. Test sayıları veya teori örnekleri düşürülemez; skip, özel filtreyle hatayı saklama veya bütün koşuları belirsiz bir toplu komuta genelleme yapılamaz. Tam süitin zaten içerdiği testler için gerekçesiz tekrar süitleri açılmaz. Mevcut son kaynak eşliği, TRX, cleanup ve bağımsız E2/entegrasyon kapıları korunur.

Her gerekli ortam, önceden mevcut uygun binary ve offline cache, özel sahipli süreç/port/veri izolasyonu ve sahibin onayladığı bounded kapsam içinde bulunmalıdır. Bunlardan biri yoksa ilgili adım STOP olur; indirme/kurulum, ortak 27017 kullanımı, izinleri gevşetme, yeni CI job/yetki, skip veya başarı varsayımı ile devam edilmez. Gerçek Unix CI için önceden tanımlanmış normal kaynak/checkout/run-attempt bağı gerekir; Windows kaynak incelemesi Unix runtime PASS yerine geçmez.

Bu ek yalnız iki açıklığı kapatan öneri metnidir. Kod, PS1 pinleri, PLAN/SOURCES, pack/domain, queue veya eski kanıt bu hazırlıkta değiştirilmedi. Test, Parser, SDK, native ACL işlemi veya runtime yürütülmedi. Asıl rapor değişmedi; bu ek de final bildirimden sonra değiştirilmeyecek. Root ve ayrı inceleyen okumadan ve gerekli karar/normal kapılar gelmeden yazar STOP.
