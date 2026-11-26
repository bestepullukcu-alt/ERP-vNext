# R2 sabit runtime talimatı v1.0 — bağımsız kaynak/yalıtım incelemesi

**Karar: UYGUN — belirtilen v1.0 talimatı onaylı v3 kapsamına ve kesin üretici sözleşmesine uygundur.** Somut açık engel saptanmadı. Bu görüş çalışma zamanı başarısı veya otomatik GO değildir; talimatın kendi hemen-önce kaynak/ortam/port/ACL önkoşulları gerçek koşudan önce sağlanmalıdır. Mevcut v3 içindeki bu ölçüm için rutin yeni insan onayı ihtiyacı saptanmadı.

26 Kasım 2026, Asia/Baku. İnceleyen /root/pvg_s86_r2_review; ayrı üretici yazarı değildir. İstenen inherited/high, fiilî model/çaba unknown. Bu incelemede producer/Parser/test/build/host/HTTP/port komutu çalıştırılmadı.

## İncelenen kesin belgeler

- RUNTIME-INSTRUCTIONS-v1.0.md ham SHA-256c15fa506177510b4f98db215955174b83af891f6e01bd01c962a8e6fafe3f86a.
- RUNTIME-INPUTS-v1.0.json ham SHA-2569e05f99d12e9c4f838e640de9e3e2c737608646751c29529696cb3171aa8f4ee.
- RootCT docs/records/audits/2026-11/pvg-s86-producer-r2-dispatch-01 altındaki iki eş kopyanın dış asıllarla byte-eşliği bağımsız doğrulandı.
- Kesin P c77ddc0b14eacbdc6e97379d0bcea039aa7743a0/raw83ad4614ee4f99fb9d825aa833441fae4a33a9310f83622e862a0a936b226345 tam statik incelemesi; gerçek altıRED02 anlam raporu683493a44954f36381a3703e5ca1bdd424a526a620a1248229aaaadfa55d332b ve proofdffcd25caefb1eade00011a795089c1abec31564fb924190aacfeb7e0c363978; çocuk-env yöntemi, CT-VERIFICATION-ROLE-REVIEW.md, onaylı v3 PLAN/SOURCES ve25Kasım doğrudan insan onayının rol/kapsam bağları okundu.

Talimat gerçek altı hedef RED'den sonra oluşturulmuş. JSON altı capture ve receipt'in gerçek path/SHA/exit/assertion'ını exact P/rawSHA'ya sabitliyor; altı gerçek dosya hash'i ve summary pin'i yeniden doğrulandı. İlk19/GIT_ENVIRONMENT setup denemesi korunuyor ve RED'e katılmıyor. Root P kodunu yazmamış operatördür; ayrı inceleyen kaynak ve sonraki ham ölçüm anlamını değerlendirir, Root kabul kararını ayrıca verir. Yeni uygulama WP'si veya eski altı terminal ürün işinin yeniden dağıtımı yapılmıyor.

## Tam çağrı, yollar ve replay

JSON'daki runner_argv'nin tamamı kesin P1192–1211 Canonical-CollectArgv/Check-RunnerInvocation ile karşılaştırıldı: mutlak pinned Python, -B, gerçek M scripts/run_record.py run, yeni --out, tek --, mutlak gerçek pwsh ve -NoProfile/-NonInteractive/-File, ayrı P dosyası, -Mode Collect ve bütün M/P/ProducerCommit/ProducerSha256/out/private/reference/cache/receipt parametreleri aynı sıra ve sayıdadır. Cwd M kökü; M/tree ve rev22/runner kimlikleri doğru. Kaynak veya üretici M diye yeniden etiketlenmez.

--out docs/records/audits/2026-11/pvg-s86-rev22-verification-01/run-r2-20261126-01, M kökünden çözülür; inceleme anında yoktu. Private parent NATIVE-PRIVATE-R2-20261126-01 mevcut/boş; türetilmiş s86-run-r2-20261126-01 yoktu ve kaynak696–698 hesabıyla aynı. M/P kökleri, private parent, reference TRX, cache ve receipt rolleri Windows canonical equality/descendant karşılaştırmasında ayrıdır; yerel mutlak yollar kullanılır. Cache dizini mevcut; reference TRX gerçek dosyadan SHAeb7947809ffda8d77a19305bc59d0f4fbc2e9c2e06bf8e660e51933eea964d6c verdi. Paket cache içeriğinin yeterliliği varsayılmıyor; gerçek restore başarısı gerekir.

Runner out/stream'i Collect'ten önce oluşturur.1501–1517 Collect böyle yeni runner alanını bekler; ortasında completed record istemez.1472–1499 Confirm-PhaseZero aynı gerçek altı receipt/girdi/P/SHA ve hedef assertion replay'ini kontrol eder. Talimat aynı sabit altı makbuzu kullanır; sahte JSON/PASS veya eski üretici makbuzu yoktur. İlk failed out/private alanı tekrar kullanılmaz.

Koşu sonrasında M runner verify ve sabit P Evaluate için gereken bütün beklenen yollar bu sabit JSON'dan tekil olarak çıkarılır. Proof.json tam türetilmiş argv'leri kaydeder: verify gerçek yeni out/run-record-v1.json; Evaluate aynı OutRelative/PrivateParent/ReferenceTrx/PackageCache/ReceiptDirectory ile yalnız Mode Evaluate ve gerçek completed Record ekidir. Source1384–1424 kaydın raw child exit0, exact argv/artefakt/hash/boy/zaman/receipt bağını ayrıca denetler. Runner exit0 yalnız kayıt yazımını bildirir; talimat bunu ürün başarısına çevirmiyor.

## Yalıtım ve gerçek native ön kontrolünün sınırı

Talimatın yalıtımı ayrı temiz M/P, yeni yalnız bu koşuya ait özel alan, temiz child environment, offline NuGet kaynakları ve atanmış loopback istekleriyle tanımlı. P310–338 çocuk ortamını temizler;674–695 boş feed/clear NuGet.Config ve kapatılmış ek kaynak/fallback ile offline restore ister. Gerçek sır/kimlik/Mongo27017/ortak servis/seed/grant/adapter kullanılmaz; yeni kurulum/download yoktur. P1501 ve sonrası HTTP handler proxy/redirect/cookie kullanımını kapatır ve sabit5000/5011 loopback adreslerine gider; gerçek host listener'ları CIM/TCP ile ölçülür. OS çapında dış ağ engeli ölçülmüş değildir; talimat ve bu rapor böyle bir garanti vermiyor. Onaylı v3 bu mevcut ölçülebilir izolasyon yolunu kapsar; ayrı bir firewall/OS değişikliği gerekliliği kaynaklarda bulunmadı.

Root'un R2-RUNTIME-NATIVE-PREFLIGHT.json09:26:22.7012208Z kaydı okundu: PowerShell7.6.9, gerçek own-process CIM kimliği, atanmış iki portta boş listener listesi, mevcut SDK8.0.428 ve exact exeSHAd20cc5cd62faf6a593a19149cb7b6ecd7d3ce7b06c19e6682767eb09e83ff6a2/listSDKexit0. Parent boş, out/derivedprivate yok. Bu geçmiş ölçüm sonraki anların port boşluğunu garanti etmez; talimat taze önkoşulu ve P'nin kendi mutex/örneklerini korur.

Parent ve receipt02 ACL'sinde sadece current-user/SYSTEM/Admin Allow kayıtları, unexpectedAllowCount0 var. AreAccessRulesProtected=false; kayıtlar inherited=true. Bu inceleme ACL'yi protected=true diye sunmuyor. P700–715 oluşturacağı özel run'a ayrıca mevcut kullanıcıyla dar korumalı ACL kurar. Mevcut parent/receipt efektif Allow kümesi talimatın erişim sınırını karşılıyor; hemen-önce tekrar doğrulanması halen gerekir.

İlk default sandbox CIM okuması host başlamadan access denied olmuş; Root bunun ardından dar yetkili native read bağlamında başarılı preflight almış. Bu bir guard veya otomatik inceleme reddi olarak yeniden adlandırılmaz. Gerçek runtime aynı yetkili CIM/TCP erişimine sahip bağlamda yürümeli; erişim yoksa setup STOP, test/ret başarısı değil. Global config/env değiştirilmeden aynı incelenmiş temiz environment kopyası Python runner ve producer'a aktarılır; başka yasak Git override varsa kaynak206–211 reddi aynen sürer.

## Kapsam, sıra, ilk hata ve mahremiyet

Talimat beşE3 ve yalnız sabit read-only OptionsE4 sınırını korur: DL3 host/ret/env-probe → üç seçili sınıf209kimlik/theory/outcome ve ham/arındırılmış iki gerçek known_failures pvg-api0 → exact dört route → iki anonim401/byte-eşitliği → sentetik JWT/iki tenant Options/controlled ret/rezervePUT404. M'nin eski456CI/Options6ad11örnek delili taze yerel başarı sayılmaz; yeni tam suite eklenmez. Ekran, kayıt yazma, triage/route, rol/tenant verisi veya operational runtime açılmaz.

P102–109/590–624 ve366–453 ilk assertion/kod/aşama, bağımsız cleanup, taze normal-stop proof'u ve eldeki handle güvenli temizliğini uygular; talimat bunları gevşetmiyor. Yabancı port/PID'ye istek/kill yok; Root dışarıdan süreç öldürüp sonucu başarılıya çeviremez. Gerçek port boşluğu/sahipli çocuk bitişi ve cleanup sonucu kapanışta ayrıca incelenir.1534–1598 başarısız deneme ve tamamlanmış gözlem doğrulama hatası indekslerini korur; ilk failed out silinmez veya yeniden kullanılmaz.

Geçici sentetik kimlik child ortamı/belleğindedir; ham değerler komut argümanına veya yayımlanabilir indekse taşınmaz. Gerekli tam stdout/stderr/gövde/TRX özel ACL alanında path/boy/SHA ile korunur; yayımlanabilir güvenli TRX ve evidence-index gerçek runner out artifacts listesine bağlanır.4c özel marker/tam stream ve dört auth sentinel kontrolleri aynı sabit P'de kalır. Sızıntı/cleanup/eksik AC/güvenilmez TRX veya yanlış exit'te kabul yoktur. Üretici düzeltmesi gerekirse eski P/RED sonuçları yeni P'ye taşınmaz; ayrı yazar/usul/fullstatic/altı yeniRED gerekir.

## Sonuç sınırı ve kanıt

Bu sabit talimat, gerçek RED anlam incelemesi sonrası mevcut insan onayındaki bounded ölçümü hazırlamak için yeterli ve uyumludur. Hemen-önce HEAD/tree/status/rawblob/runner/TRX/SDK/Python, temiz bin/obj/out/private, ACL ve yetkili CIM/TCP/port kontrolleri Root'un gerçek koşu kapısı olarak kalır. Bu rapor bunların gelecekte geçeceğini varsaymaz. Koşu sonra ayrı bağımsız ham ölçüm/AC incelemesi ve CT kararı gerekir. Altı tarihsel ACCEPTED, parentDL12 IN_PROGRESS ve operasyon kapalı durumu korunur; publish/push/PR/main merge veya genel kuyrukPASS açılmaz.

R2-RUNTIME-INSTRUCTIONS-REVIEW.proof.json; ham SHA-256c6e46d32e346e07bac1f18a8abd0c4e64618c7b8fec6bfb4a892a0f0be830be9. Bu proof bütünargv, yol/role/hash/RED pin kontrollerini, Root kopya byte-eşliğini, native önkontrol referansını ve salt-okunur inceleme sınırını taşır. İnceleyen yalnız kaynak/dosya okuma, standart metin/hash/path karşılaştırması ve bu dış rapor/proof yazımı yaptı; repo/Git/ref/kuyruk/M/P kodunu veya global ortam/config'i değiştirmedi.
