# ACL NEG R1 — kaynak incelemesi 01 Root değerlendirmesi

30 Kasım 2026 Asia/Baku; kayıt UTC 2026-11-30T10:33:15.221064+00:00. Aynı WP-0230-DL12-ACL-NEG-01-R1 hazırlığı sürüyor. Bu kayıt ölçüm izni değildir.

Bağımsız inceleyen /root/pvg_acl_neg_r1_source_recovery_review_01, yazar /root/pvg_acl_neg_r1_preparation_recovery_01 kişisinden ayrıdır. İstenen gpt-6.2-astra/high, fiilî ayar unknown. Ham karar UYGUN DEĞİL: 2 kritik ve 3 diğer engelleyici, toplam5 açık. Ham MD12502B SHA5888c07c3ebec16c2b6ae277d7bccc047ed796119ac436e86f9f669068659b90 ve proof21108B SHAa087b566c06ad6f881be6bf43b617fd2a46ad93498681fc2023c8b5cc4ae299c değiştirilmeden kardeş dosyalarda korunur.

Root ham MD ve proofun tamamını, observer489/runner541/parser283 satırlarının tamamını, tam564satır51689B diffi, 20217B AST/import envanterini ve manifesti okudu. 187107B donmuş ZIP3747eb5fe61b9a8e0ef04651f34d46d45df22563f001ac4045f956a7aaa5460e içindeki15 üyenin diskle bayt eşliği ayrıca doğrulandı; özgün parserf08 değişmemiştir. Aynı arşiv PREPARED-SOURCE-01.zip olarak bu dalda korunur. Aktif kopyanın sonraki düzeltmesi bu eski sürümü değiştirmez.

## Bulgulara karar

- F1 kabul: run_matrix.py:325 boş manifest özetini alt dize koşulundan geçiriyor; :326/:51 dolu olmayan özette pin kontrolünü atlıyor. SDK:410 ve scratch:423 gözlemciden önce. Sağlanan SHA için zorunlu64küçükhex ve gerçek manifest/karar eşliği yürütme öncesinde zorlanmalıdır.
- F2 kabul: runner:323–325 ve observer:18–24 olumlu karar alanını ayrıştırmıyor. Gövdedeki ret veya eski pinler aynı tokenları sağlayabilir; gerçek ret kararı gözlemlenmedi. Observer hash ve içeriği ayrı okuyor. Tek bayt görüntüsünden hash+UTF8decode ve tekil, baştaki sınırlı frontmatter içinde açık olumlu decision/faz/statü/WP/pin alanları gerekir. Boş, çifte, çelişkili, eksik veya yalnız gövdede olan bağlar reddedilmelidir. Bu uygulama mevcut ayrı RootGO koşulunu somutlar; yeni sahip onayı veya scope değildir.
- F3 kabul: observer:436 aynı tuple hâlâ mevcutken eldeki satırı bağlamsız Gap'e veriyor; :288/:291 ve hedefli sorgu hataları aynı tanı boşluğunu taşıyor. Listener:303 ve STOP:332 kendi sorgusunu önceki Poll zamanıyla etiketliyor. İlk kalıcı hata mevcut ham adayları/beklenen tuple'ı/callsite/faz/gerçek edinim sıra-zamanını taşımalıdır; edinilemeyen aday açık null olarak kalır. Yeni bir sorgu yapıldığı iddia edilmez. Temizlik yine güvenli tuple ile sınırlıdır.
- F4 kabul, kaynak karşı örneği sınırıyla: observer:252 aynı PID satırını sessizce eziyor. Çelişen tam oluşturma zamanları içeren bir girişte önceki satır kaybolabilir. Böyle bir sağlayıcı çıktısı ölçülmedi. Çifte/çelişen ilgili kimlik satırları saklanmalı ve aday kabulünden önce fail-closed durmalıdır; önceden bilinen PID satırlarını atlamak çelişkiyi gizlememelidir.
- F5 kabul: runner:508–513 ilk üst hata metnini stat/hash okumasından önce kalıcılaştırmıyor. Olağan hash exception'ı yakalanır; asıl boşluk o okuma sırasında kesintidir. İlk traceback ve o ana ait mutation-state create-new/flush/fsync ile kaynak okumasından önce korunmalı; sonraki kaynak metadata/temizlik/hash hataları ilk nedeni ezmeden ayrı tutulmalıdır. SOURCE02'den devralınmış olması mevcut R1 tanı yükümlülüğünü kaldırmaz.

İtiraz yok. Bu beşinin gerçekleştiği veya gerçek bir yanlış yetkilendirme olduğu iddia edilmez; kaynak kabulünü durduran doğrulanmış akışlardır. Ham incelemenin ele almadığı başka kesin bir blocker Root okumasında saptanmadı. Çalışma zamanı davranışı ve Windows API erişimi ölçülmedi; kaynak kapanışı runtime kanıtı değildir.

## Aynı hazırlıkta düzeltme

Yazar mevcut PREPARATION-GO-01.md@84bb487053ce81b27f3f692231d9593682340806/c1a659 kapsamında yalnız dış O/acl-neg-01-r1 kaynak/kanıt dosyalarını düzeltir. Beş bulgu ve bu değerlendirme yeniden inceleme isteğine eklenir; olası itiraz ayrıca kayda döner. Paket01/haminceleme korunur, yeni02freeze ayrı oluşturulur. Sekiz vaka, mutation/restore, parser, üretim classifier, ledger, repo ve ürün kodu değişmez. Root kod yazmaz; tam yeni kaynak ve ayrı bağımsız kapanış sonrası ancak ayrı MEASUREMENTGO değerlendirilebilir. SDK/native/test/classifier/mutasyon şimdi açılmaz.

30Kasım salt-okunur dosya ölçümleri ayrıca dış E'de: ACL-NEG-R1-FILE-ENVIRONMENT-20261130-01.json SHA0d2e7a874c56f9c04adbb4149a59f5d6fdb894d6dfe95668e5b8cbdae83e5634;7578cache dosyası ve3araç pini eş. ACL-NEG-R1-CASE-INPUTS-20261130-01.json SHA7ce9c7d12bb031ff2441313b93e992ea3b574927740d8a64a811023f6d277de5;8scratch her546girdi/44kaynak/21ancestor temizG ile eş, runtimeyok. Bunlar test sonucu veya GO değildir.

Durum IN_PROGRESS/since2026-11-28 değişmez; kuyruk yalnız record alanını bu değerlendirmeye taşır, diğer51satır aynıdır. Eski STOP0/8/SUPERSEDED ve R4BLOCKED korunur. Yeni ölçümçifti0/8, E2/E4/kabul/entegrasyon/yayın/PR/cleanup yok. Exactv1.3prompt39126/matrix0be/source44/normalCHECK02 tarihli bağı ve owner3af kapalı operational/publication koşulları aynıdır.
