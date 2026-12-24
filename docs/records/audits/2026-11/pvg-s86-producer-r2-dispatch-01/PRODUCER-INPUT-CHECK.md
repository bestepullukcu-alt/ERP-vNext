# Kesin R2 P — dört negatif girdisinin kaynak/arayüz bağı

**Sonuç: kaynak ve girdi önkoşulları uyumlu; çalıştırılmadı.** P c77ddc0b14eacbdc6e97379d0bcea039aa7743a0 / rawSHA83ad4614ee4f99fb9d825aa833441fae4a33a9310f83622e862a0a936b226345 tam final kaynağına karşı yeniden okundu. Bu rapor dört gerçek RED veya iki tarihsel RED sonucu değildir.

26 Kasım 2026, Asia/Baku. İnceleyen /root/pvg_s86_r2_review; istenen inherited/high, fiilî unknown. PHASE0-INPUTS-R2-20261126-01/MANIFEST.json SHA33c4bb6768d41f983161300a939645738257d155cf6917fd957ee4f2b0abde81 tekrar ölçüldü. INPUT-PROOF.json her dosyanın boy/hash ve standart JSON/Base64 tekil anahtar denetimlerini, final kaynak arayüz function-body SHA'larını ve P bağını kaydeder. Üretici fonksiyonu çağrılmadı veya kopyalanıp çalıştırılmadı.

| Case / ham SHA-256 | Kesin final kaynağa göre giriş ve beklenen hedef; henüz gözlem değil |
| --- | --- |
| missing /1f4e9f0d8a9f27b3a757aabad980e5230ac8cbb203a438ae60df176492e2f39b |20byte; samples boş nesne.1426–1432 yalnız samples sözlük türünden Required(samples,1d)'ye gider;1106–1108 hedef11/MISSING_CRITICAL_OBSERVATION. |
| pid /0542487ae4d9af6a08d98ffbc76d3233d88d4460e6f19c2e6589034f4a405c48 |2473byte; baseline/candidate yalnız listeners[0].owner15000→15001 pozitif tamsayı farkı. SDK/image/M DLL/argv/parent ve ISO saatler485–528 ile uyumlu; baseline geçerli karar yoluna, candidate12/LISTENER_OWNER_MISMATCH hedefine yönelik. |
| gateway /8ab121f78b771587d96fa59daab9cc0bf0b6693f67e30f400f9cae7181f09423 |191byte; iki numeric500, geçerli canonical inline Base64, çözülen UTF-8 gövdeler byte-eş.1435–1439 iki eşit500 hazırlık kararından ortak1127–1128 iki401 kararına götürür; hedef13/GATEWAY_TWO_401_EQUAL_BYTES. |
| options /f266c2f2628ff291067961728ea13088904306107fac795461cd30b2f07b0d27 |246byte; numeric200, geçerli canonical inline Base64/UTF-8 JSON, doğru üç üye ve türler. Canonical reportTypes dizisinden yalnız final iki öğe yer değiştirir; productRoles/unknownCountry doğru.1441–1447/1130–1143 hedef14/OPTIONS_MEMBERS_VALUES_ORDER; erken JSON/Base64/OPTIONS_SCHEMA hatası amaçlanmıyor. |

Bu yedi ilgili fonksiyonun final P gövdeleri eski P′ arayüzüyle aynı olarak ayrıca ölçüldü: Check-Listener,Check-PidNegative,Body64,Check-Gateway,Check-Options,Run-Negative,Red-Expectation. Veri önkontrolü böylece yalnız eski arayüz varsayımına bırakılmadı. Kesin P satırları tekrar okundu; identity.cwd kaynakta hedef negative için kullanılan ek bir kabul boolean'ı değildir ve gerçek süreç iddiası oluşturmaz.

Kontrol anında PHASE0-RECEIPTS-R2-20261126-01 dosya listesi boştu. Mevcut dosya, canlı gözlem veya başarı receipt'i eklenmedi. ACL/izolasyon ve gerçek çağrının tüm SourceRoot/ProducerRoot/path/pin önkoşulları Root'un ayrı yürütme kapısıdır. Bu veriler açıkça sentetik negatif girdi kalır; sonraki gerçek argv/hamexit/assertion/stdout/stderr/makbuz olmadan hedefe ulaşıldığı iddia edilemez. İki tarihsel completed record/input da ayrı ölçülmelidir. P veya girdi değişirse bu bağ yeniden kurulur.

Parser/üretici/RED/Evaluate/Collect/test/build/HTTP/port çalıştırılmadı; repo/Git/ref/kuyruk/M/worker kaynakları değiştirilmedi.
