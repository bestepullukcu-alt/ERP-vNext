# Kesin R2 üreticisi — altı gerçek Faz0 reddinin bağımsız anlam incelemesi

**Karar: UYGUN — aynı kesin üreticide altı hedef RED gerçekleşmiş ve anlamca doğrulanmıştır.** İki özgün tarihsel başarılı kayıt ortak M/tree kaynak-tazelik kararından, dört ayrı sentetik yanlış gözlem kendi hedef assertion'ından reddedildi. Önceki19/GIT_ENVIRONMENT setup reddi bu altıya katılmadı. Bu karar canlı GREEN, beşE3/birOptionsE4, altı ardıl kabul, CT ACCEPTED veya modül/operasyon kapanışı değildir.

26 Kasım 2026, Asia/Baku. İnceleyen /root/pvg_s86_r2_review, üretici yazarından ayrıdır. İstenen inherited/high; fiilî model/çaba unknown. Gerçek Faz0 çağrılarını Root yürüttü; bu inceleyen üreticiyi veya parser'ı çalıştırmadı. İnceleme ham kayıt okuma, kaynakta hedef yolu izleme, standart JSON/Base64/hash/zaman karşılaştırması ve salt-okunur Git nesnesi/HEAD/tree/status denetimidir.

## Sabit kaynak, çağrı ve ham dosya zinciri

P c77ddc0b14eacbdc6e97379d0bcea039aa7743a0; rawSHA83ad4614ee4f99fb9d825aa833441fae4a33a9310f83622e862a0a936b226345; blobff5be167b4ea94c8e0d73538082d5de92cab598e. Ölçülen dosya yolu docs/records/audits/2026-11/pvg-s86-rev22-verification-01/scripts/measure-native.ps1. Ürün M22d30cc75b75215c6efc3094cebe0ef9c0c470b6/tree4065b3e81dc01e8db8c4be608ad0c9fd5888aeb5; P bunun yerine etiketlenmedi.

PHASE0-OBSERVATIONS-R2-20261126-02 altındaki altı ayrı capture.json ile altı stdout/stderr dosyası ve SUMMARY.json; PHASE0-RECEIPTS-R2-20261126-02 altındaki altı gerçek üretici makbuzu ayrı ayrı okundu. Her capture'ın summary içindeki karşılığı, gerçek receipt dosyası ile içe alınmış receipt nesnesi, raw stdout/stderr SHA'ları, receipt SHA'sı, girdi path/boy/SHA'sı ve zaman zinciri birebir doğrulandı. Receipt dizininde tam altı beklenen dosya var; bütün stdout dosyaları boş, stderr tam hedef S86 assertion/exit satırını taşıyor. stderr'deki line109 ortak Stop-Proof throw satırıdır; hedef kararın hangi kaynak yolundan geldiği aşağıda ayrıca izlenmiştir.

Gerçek argv'lerin tamamı mutlak pwsh.exe, -NoProfile/-NonInteractive/-File ve sabit gerçek P scripti, -Mode Evaluate, M SourceRoot, P ProducerRoot, exact ProducerCommit/ProducerSha256, tek doğru RedCase, doğru Record veya NegativeObservation ve yeni ReceiptDirectory02 dizisini taşır. Altı çağrının cwd'si gerçek M köküdür. Ek/eksik/karışık parametre veya eski receipt dizini yoktur. Her makbuz timestamp'i kendi capture başlangıç/bitiş aralığında; altı çağrı sıralıdır.

| Gerçek case | Gerçek UTC başlangıç–bitiş | Ham exit / gerçek assertion | Anlam ve erken hata ayrımı |
| --- | --- | --- | --- |
| source-e3 |09:22:09.224688–09:22:10.469915|10 / SOURCE_FRESHNESS|Özgün DL8-01 completed record gerçek exit0; byte pini ve iki sibling stream/artifact kontrolünden sonra ortak kaynak kararına ulaşır. Eski commit2398a90760bebbaeec8ae61fc19015c2eb9f0612/tree29161331602025f3367cbb949ff2d5a576e058b4; beklenen M/tree'den farklıdır. Receipt bu dört kimliği aynen taşır. |
| source-e4 |09:22:10.749144–09:22:11.955111|10 / SOURCE_FRESHNESS|Özgün DL4D-01 completed record gerçek exit0; aynı ortak karar yolu. Eski commit2a1185fd5f64e8131e025911b194a3c85f85e18c/treea1112ae03076730874a8d76d6d4ba0075ef87b63; beklenen M/tree'den farklıdır. Receipt gerçek gözlenen/beklenen çiftle eşleşir. |
| missing |09:22:12.153389–09:22:13.288143|11 / MISSING_CRITICAL_OBSERVATION|samples gerçek JSON nesnesi ve boş.1426–1432 giriş türünden sonra ortak Required(samples,1d)'ye gider. ErkenNEGATIVE_SHAPE16 veya parse/source/setup hatası değildir. |
| pid |09:22:13.481853–09:22:14.752839|12 / LISTENER_OWNER_MISMATCH|Geçerli baseline/candidate/identity girdisi yalnız listeners[0].owner15000→15001 farkını taşır.485–528'de baseline ortak kararını geçmeden bu hedefe ulaşamaz; baseline/tür/ikinci fark hataları16 olurdu. Gerçek12/owner hedefi bu olumsuzun amaçlanan iddiayı ölçtüğünü gösterir. Sentetik baseline geçişi canlı GREEN değildir. |
| gateway |09:22:15.112120–09:22:16.187925|13 / GATEWAY_TWO_401_EQUAL_BYTES|İki numeric500, geçerli inline Base64/UTF-8, byte-eşit gövde.1435–1439 hazırlıkta iki eşit500 ve çözüm kontrolünü geçip ortak1127–1128 iki401 kararında reddedilir. İki eşit yanlış cevap kabul edilmemiştir. |
| options |09:22:16.385774–09:22:17.488588|14 / OPTIONS_MEMBERS_VALUES_ORDER|HTTP200, geçerli JSON nesnesi/üç doğru üye ve türler; yalnız reportTypes son iki öğesi yer değişmiştir.1441–1447'den ortak1130–1143 kararına varmış; actual assertion OPTIONS_SCHEMA değildir. Doğru envelope/diğer değerler erken giriş hatasını dışlar, sıralama kusuru özel hedefte reddedilir. |

İki kaynak örneğinin1384–1401 ortak karşılaştırma yolu ve1464–1470 ayrı giriş pini kesin P'nin bağımsız tam statik incelemesinde kapatılmıştı; bu gerçek çıktı ve receipt bağları aynı yolu şimdi fiilen ölçüyor. Dört özel örnekler açıkça sentetik negatif girdilerdir; hazır bir başarılı observation/PASS dosyası veya canlı sonuç olarak değerlendirilmemiştir.

## Girdi özgünlüğü ve bağımsız byte ölçümü

HISTORICAL-INPUTS/MANIFEST.json'daki altı dosya (iki completed record ile her birinin stdout/stderr'i), özgün Git ref/path nesneleriyle yeniden byte-byte karşılaştırıldı: DL8-01 kaydı ve stream'leri2a1185fd5f64e8131e025911b194a3c85f85e18c; DL4D-01 kaydı ve stream'leridc74fe66cca0673d9b3bd6aaaf165a2de9adfdd0. Altısı da aynı; eski record'ların kendi artifacts hash/boyları da mevcut sibling dosyalarla eşit. Kaynak commit/tree veya eski başarılı exit yeniden etiketlenmemiştir.

Gerçek input SHA'ları source-e3de987a75a9b5281a43dd052a42b410106bff99ee6b973a57f4ec6fb88d4bb87b/923byte; source-e435a87c87c05fe997d2c36a92a6f0bd6e1194404a647ffd313055b6db8d722f70/927byte. Dört sentetik dosyanın receipt/capture/gerçek disk hashleri, kesin finalP INPUT-PROOF.json ve manifest33c4bb6768d41f983161300a939645738257d155cf6917fd957ee4f2b0abde81 ile aynı:

- missing1f4e9f0d8a9f27b3a757aabad980e5230ac8cbb203a438ae60df176492e2f39b/20byte.
- pid0542487ae4d9af6a08d98ffbc76d3233d88d4460e6f19c2e6589034f4a405c48/2473byte.
- gateway8ab121f78b771587d96fa59daab9cc0bf0b6693f67e30f400f9cae7181f09423/191byte.
- optionsf266c2f2628ff291067961728ea13088904306107fac795461cd30b2f07b0d27/246byte.

## İlk setup reddi, ortam ve son kaynak durumu

İlk PHASE0-OBSERVATIONS-R2-20261126-01/source-e3.capture.json SHA6bf06aaeed4071337699be79ef22f39406a7c5fd237c87cdaa318556c738acce korunmuş; actual19/GIT_ENVIRONMENT,targetfalse,receipt=null. Receipt01 dizini hâlâ boş. Bu deneme altı hedef RED sayısına girmiyor. Sonraki çocuk-env yalıtımı R2-PHASE0-CHILD-ENV-ISOLATION-REVIEW.md'de kaynakla karşılaştırılmıştı; preflight3ec2f524fd5e8d293d5751ad56f78d5b9041dfa794e3d18932e72f4e5fcf4d58 ve actual02summary aynı21COUNT/KEY/VALUE adının yalnız childcopy'den çıkarıldığını, global config/env değişmediğini kaydeder. Hassas VALUE içeriği yayımlanmadı; guard aynen kaldı ve gerçek hedefe ulaşan çağrılarda çalıştı.

Bu incelemenin sonunda salt-okunur Git ile MHEAD/tree, PHEAD/tree ve her iki status tekrar ölçüldü: M ve P yukarıdaki exact kimliklerde, iki status da boş. P Git blobu, writer disk dosyası ve bağımsız final aday kopyası ham byte-eş; rawSHA83ad... değişmedi. Bu işlem Git mutasyonu veya producer replay'i yapmadı.

Tüm ayrıntılı argv/dosya SHA'ları, altı receipt timestamp'i, geçmiş Git byte tanıkları ve son kaynak kimlikleri R2-PHASE0-INDEPENDENT-PROOF.json içindedir; ham SHA-256dffcd25caefb1eade00011a795089c1abec31564fb924190aacfeb7e0c363978.

## Sonraki aşama sınırı

V3 Faz0'ın altı hedef reddi aynı sabit üreticide tamamlanmış olarak anlamca uygun bulunur. Ayrı kesin runtime talimatı, kaynak/yalıtım/cache/SDK/tek port sahibi önkoşulları ve CT yönetimi bundan sonra hazırlanabilir. Bu rapor henüz yazılmamış runtime talimatını incelemiş saymaz; host/HTTP/test başlatmaz. Gerçek taze M Collect, aynı üreticide GREEN ve yeterli beşE3/yalnızOptionsE4 kanıtı ayrıca gerekir. Altı tarihsel ACCEPTED ve parentDL12 IN_PROGRESS korunur; genel kuyruk PASS, ürün/operasyon kapanışı veya yeni insan onayı iddiası yoktur.

İnceleyen yalnız kaynak/ham dosya/Git okuması ve bu dış rapor/proof yazımını yaptı. Parser/üretici/RED/Evaluate/Collect/test/build/host/HTTP/port veya normal gate/require çalıştırmadı; repo/ref/kuyruk/M/P kodunu değiştirmedi.
