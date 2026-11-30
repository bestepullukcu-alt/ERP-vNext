---
status: reviewed
work_package: WP-0230-DL12-ACL-NEG-01-R2
phase: preparation-only
---

# R2 G2 SOURCE-01 — tam kaynak kapanışı ve dosya hazırlığı

30 Kasım 2026 Asia/Baku. Kaynak CT ea68c876e232d3c2a870054c375317d5274408d5. Ayrı yazar SOURCE04 temelinden dış kaynak hazırlığını dondurdu. Ayrı inceleyen /root/pvg_acl_neg_r1_source_recovery_review_01 tam kaynak incelemesini UYGUN, açık kritik/engelleyici/diğer0/0/0 buldu. İstenen gpt-6.2-astra/high, fiilî unknown. Root tam ham sonucu gerçek kaynak ve kendi bağımsız denetimiyle karşılaştırıp benimsedi; itiraz veya ek kaynak engeli yok. Bu sonuç ölçüm veya ürün kabulü değildir.

## Sabit kaynak

G2-PREPARED-SOURCE-01.zip 120377B/SHA03d3ea353af508a35ef1a22913ed2388fee078cafcaf1c2069d08645ed6fd721 özgün frozenZIP'in aynısıdır.10 üye yeniden açılıp disk ve CRC ile karşılaştırıldı. İç manifest PREPARED-SOURCE-MANIFEST-R2-01.json17183B/SHA bcf2a7c78fd0e43a543b40ddc1f3493d2726344da15f15b514d4159dbf45f32e, altı dosyayı bağlar. Runner47988B/6069cfee900680f4e1709187de5a83eb74a0743b7b21cf7810b0899b0ef19157; observer51486B/c3e54204d7cf1ee43985725286f5ce1fd8e689d35e7b151961d4d5bc7e2c1509; parser13339B/f08ac450cd5986f44d67fe269b80e61104739d2a7cd7408767353dff8aa35634. Parser ile iki tarihsel JSON SOURCE04 ile byte eş.

Root bütün runner ve observer'ı numaralı okudu; ilk observer çıktısının kesilen orta261–485 kısmını ayrı tamamladı. Parser'ın tamamı okunmuş SOURCE04 ile birebir eşliği denetlendi. Altı dosyanın79702B/c2ffa933db65ccc65d247a9a2871246729ceebe1b2a2713af3cfa01bf93030fc tamdiff'i hem Root hem bağımsız inceleyen tarafından yeniden üretildi. Tüm import/AST/fonksiyon kapsamları,110 tarihsel dış girdi,16 faz pini ve özgünilkSTOP,62 gerçek RAW/kanonik/blob bağı karşılaştırıldı. İlk AST kontrolündeki text anahtarı varsayımı yanlış çıktı; gerçek extent_text_sha256 alanı ve dosya kapsamı yeniden ölçülerek düzeltildi, kaynak değiştirilmedi.

İndeks helper'ı script düzeyinde tanımlıdır; her çağrı yalnız yeni yerel Hashtable/List üretir. İndeks Poll'a aittir ve yalnız433/458'de kurulur. İlk kurulum primary ve tüm refresh sonrasında, diğeri edinim455 ve özgün456/457 Gap'lerinden sonra.440/443'te ToArray üyeliği kopyalayıp aynı tuple referanslarını korur; absent durumda gerçek boş dizi kalır. Eski32fonksiyonda yalnız Poll değişmiştir; yenihelper sadece onaylı indeksin kurulmasıdır, yeni harici/native API veya kalıcı global indeks değildir.343 native registry/Owned/accepted,345 Emit, parent/listener/cleanup yetkileri ve ilk hata/ikincil hata ayrımı korunur. Helper hatası stale/kısmi indeksle devam ettirmez. Hız veya kısa ömürlü testhost edinimi henüz ölçülmedi.

Bağımsız rapor5119B/SHA b81c8e6f7918abbe4b3ad51ced3535246178fe35de49aed4a679a22d27f3c368; tamproof150486B/SHA9a8304c7559d067f64e18e68bdc49641bdc3f93285b2395e2d7ddec77edbc5a2. Root proof ve okuma sınırları raw arşivde özgün baytlarla durur. Eski HIGH risk etiketi other1 ayrı kayıt kapsamında açık; kaynak incelemesinin0bulgusu bunu kapatmaz.

## Gerçek dosya ve ortam gözlemi

İlk sandbox LOCALAPPDATA farkı ayrı1733B/0d2a6c7ede4fa571254f31f459d88a2e2e535a3d651591c0a572f725ee05c60e kayıttadır; ordinary hedef veya runtime arızası değildir. Onaylı ordinary host shell'inde profil override olmadan yapılan ayrı14:06:29–14:06:59UTC dosya kontrolü228521B/eeffaa3ef8eda9c94bdda2a7ae818c66e0c594e3a00e104444104f8e88fcca83 errors0'dır. Beş profil(HOME null),üçbinary/frozen6/manifest,8temizG2dal/head/tree,4368etkinRAW/kanonik,496doğrudankaynak ve168ata bağı eşleşti.7578NuGetdosyası1325445325B tamSHA c53a8769a8212c1b97fcc1d36380a8e81e5577b36cb193be709a3fb1873a3ad8; ön/sonmetadata aynı. Root9tool/source dosyasını kendi tekrar hashledi; bütün1.3GBcache'i kendi tekrar ölçtüğü iddiası yok.8tamworktreeenvanteri yeniden yürünmedi. Runner koşu öncesinde kendi taze kontrollerini yine yapar.

G2-SOURCE-CLOSURE-RAW-01.zip 101272B/SHAf191c21dde63987e286404b2a215c3817cd9818cfe6e1344a25da4072b18fbb9,8 özgün inceleme/Root/sandbox/host/freeze üyesi yeniden açılıp birebir doğrulandı. SDK/native ölçüm/test/classifier/scratch mutasyonu henüz yok; parser-only AST kaynak metnini çalıştırmadan yapılmıştır. Yalnız R2 record bu kayda taşınır, state IN_PROGRESS ve diğer52satır korunur. Ayrı Root MEASUREMENT GO henüz verilmedi; R2 geçerli çift0/8, E2/E4/ACCEPTED/Done/F-G2ürünmerge/producer/Unix/yayın/PR/merge/cleanup ayrı kalır.
