---
module: MOD-0230
work_packages: WP-0230-S86-PRODUCER-01-R1
status: decided
decision_date: 2026-11-25
decision_owner: PVG Control Tower
authorization_reference: docs/records/decisions/2026-11/pvg-mod0230-s86-verification-approval-01.md
authorization_scope: same-approved-v3-single-producer-correction
operational_runtime_authorized: false
publication_authorized: false
---

# S-86 üreticisi — aynı onaylı kapsamda R1 yönlendirme kararı

Bu, yeni insan onayı veya paket revizyonu değildir. Kullanıcının 25 Kasım'daki **“onaylıyorum devam et”** kararı, bağımsız incelenmiş v3 planını, ayrı kanıt yazarı ve tek dosyalık üreticiyi kapsadı. Kaynak onay kaydı yukarıdadır; v3 planı SHA-256 `b4a03299147b5d10124748823347ea420ed1540d3f5deb330a5b5603136db9be`. CT bu mevcut ölçütleri yerine getirmeyen ilk teslimin dar düzeltmesini Y1 ve SOP §19.2 uyarınca ayrı R1 işine yönlendiriyor. Yeni ürün davranışı, AC, MOD/FU veya teslim dilimi eklenmiyor.

## Ölçülen hata ve yeni iş

İlk P `f916846ffc897187b02e995588ba699e0dde62a3`, raw SHA-256 `0fb9ac16e1c05e7dbb43e679f9e247f082e3a18fc2f5d28580cd4141c7b5eafb`. Yazar yalnız parse kontrolü yaptı. Bağımsız statik inceleme `docs/records/audits/2026-11/pvg-s86-dispatch-01/PRODUCER-STATIC-REVIEW.md` UYGUN DEĞİL (4 HIGH, 3 MEDIUM); CT'nin tekil kaynak karşılaştırması `PRODUCER-CT-DISPOSITION.md` yedi bulguyu kabul etti. P çalıştırılmadı ve CT dalına entegre edilmedi. Orijinal WP REWORK olarak korunur.

`WP-0230-S86-PRODUCER-01-R1` asıl işe bağımlı, **neden: kod** düzeltmesidir. Tek yazma yolu yine `docs/records/audits/2026-11/pvg-s86-rev22-verification-01/scripts/measure-native.ps1`. Başlangıç P kodunu ve onaylı v3'ü taşır. Önceki dosya ve commit korunur; amend, force veya geçmiş silme yok. İlk teslimin kaynak karşılaştırmasını sınamayan özel ret yolu, geç güvenlik kararları, eksik iki-host bağı, tamamlanmış kayıt bağları ve üç orta kusur yalnız mevcut sözleşme ile uyumlu hale getirilir.

## Yedi kapanış koşulu

1. İki gerçek eski girişin hash/byte pini ayrı doğrulanır; gerçek M/tree kaynak karşılaştırması ortak yoldan çalışır. Tanınan eski commit'e koşulsuz ret koyarak test yeşil tutulamaz. Beklenen/ölçülen kimlik ve fiilî ret bağlanır.
2. Health ve hızlı ret gözlemleri, route sınırları ve iki gerçek 401+eşit gövde, ilgili sonraki istek/şerit öncesinde doğrulanır. İlk yetersizlikte STOP ve sahip olunan süreçlerin güvenli temizliği; ilk ham başarısızlık korunur. Eksik gözlem veya setup arızası kabul edilebilir ret değildir.
3. Her Gateway örneği önce/sonra hem Gateway hem gerçek atanmış PVG host tutamacına, PID/parent/CIM/başlama ve OwningProcess'e bağlanır. Sahip olunan API/Gateway PID'lerinin tüm TCP listener adres/portları ölçülür. Yabancı süreç durdurulmaz veya ona istek gönderilmez; loopback ve atanmış port sınırları korunur.
4. Offline tamamlanmış kayıt tam kanonik PowerShell/Collect argv'si, doğru source/producer/private/reference/cache/receipt parametreleri, gerçek DLL byte/hash/size, güncel run içindeki child zamanları/collector ebeveyni, tam gerçek test/ledger komutları ve ham/arındırılmış TRX/çıktı bağı, altı gerçek Faz 0 makbuzu/ham girdisi ile doğrulanır. Bu tutarlılık kontrolü yeni canlı GREEN veya kriptografik attestation iddiası değildir. Runner'ın belgelenmiş sınırları sürer.
5. Dış girdi/çıktı kapsamlarında iki Git köküne eşitlik ve alt yol birlikte reddedilir; mevcut reparse/network/ADS kontrolleri korunur. Yanlış dizinde bir receipt dahi yazılmaz.
6. Eski DL3 helper'ının health/ret çıktı gizliliği kapsamı korunur. Bağlantı/parola/anahtar örüntüleri ve gerçek sentinel kontrolleri ilgili AC yüzeylerinde ölçülür; genel SDK/test metnine gelişigüzel sözcük filtresi eklenmez. Hassas değerin kendisi rapora basılmaz.
7. PID negatifinde yalnız hedef PID/başlama veya listener owner farkı, diğer alanların geçerliliğiyle ayrılır. Yanlış image/DLL/parent/port/adres tek başına istenen RED sayılmaz. Parse/kaynak/setup erken hatası hedef RED değildir.

## Yetki sınırı

Aynı v3 M kaynağı `22d30cc75b75215c6efc3094cebe0ef9c0c470b6` ve rev22 pack SHA-256 `d20813b2a4290bc299d29c4c72fbb7c64c095908294213b820533e6fafeafd0b` korunur. Root CT kendi başına ürün veya üretici kodu yazmaz; ayrı yazar düzeltir, ayrı inceleyen kaynakları denetler. Yazar yine yalnız `Parser.ParseFile` ve izinli diff/ham bayt kapsamını ölçer; Evaluate/Collect, test, build, HTTP, host/port çalıştırmaz. Normal HIGH prompt/DoR/require kararı 0'dan önce kod düzeltmesi başlamaz.

Yazara kendi R1 dalında yalnız aynı tek dosyayı açık yoluyla stage ederek bir normal yerel commit oluşturma izni verilir. Kaynak işçi ağacı yeniden kullanılabilir; eski P dal/ref'i ve temiz kaynak korunur. CT ancak gerekli bağımsız doğrulama sonrasında işçi teslimini kendi dalına merge commit ile alır. Push, yeni PR, main merge, yayın ve operasyonel kullanım yetkisi verilmez. Yeni P/SHA, bağımsız statik inceleme ve altı gerçek Faz 0 sonucu oluşmadan Collect'e geçilmez. Altı tarihsel ACCEPTED ve parent DL12 IN_PROGRESS korunur.
