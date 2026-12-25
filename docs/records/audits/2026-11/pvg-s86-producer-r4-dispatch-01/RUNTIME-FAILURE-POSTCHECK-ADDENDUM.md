# R4 başarısız koşu — doğrulama ve temizlik eki

Ana failure raporu b78021... ve proof ea0514... değişmeden korunur. Bu okunabilir ek, sonradan gelen Root ölçümlerini bağlar. İstenen model/çaba inherited/high; fiilî model/çaba unknown. Sonuç hâlâ NOT GREEN. Testin finally bloğunun önceki assertion'ı maskelemiş olabileceği belirsizliği kapanmamıştır.

Root, M'deki gerçek runner verify komutunu 12:41:18.706697–12:41:19.008541 UTC aralığında çalıştırmış ve exit 0 almıştır. Capture SHA256 99edb0abb5af75ad462c2fe6d544207c8eb6bb190550661c331ac790b171ade8. Ham stdout, commit 22d30cc75b75 ve child çıkışı 16 bilgisini açıkça korur. Verify 0, kayıt biçimi ve artifact bağlarının geçerliliğidir; child 16'yı başarılı çalışmaya dönüştürmez.

Root inspection kaydı d3dbf510..., aynı run-record 1ec64... ve attempt-index eb8a... pinlerini taşır. İçindeki 64 özel ham dosyanın her boyu ve SHA256 değeri, bağımsız failure proof ile tam eşleşir. Aynı ham TRX 7be1... içinde 209 sonuç vardır: 208 Passed, 1 Failed. İki known_failures kararı, Gateway ve Options şeritleri çalışmamıştır.

Root'un gerçek native post ölçümü 12:41:37.4733589Z tarihlidir; dosya SHA256 c5d2e6f60bea3fb2f073c8390c857ed0b8943f50cdf129d14ba19b8a5a7b91ab. CIM ve TCP sorguları başarılıdır. Kayıtlı 32 PID için eşleşme listesi, kapsamlı command-line adayları ve 5000/5011 listener listesi boştur. Process kill sayısı 0'dır. Beklenen 32 kimlik, 30 child ile collector ve runner'dan oluşur. Post JSON count 32 bilgisini ve boş sonuçları saklar; bireysel PID listesini yeniden yazmaz.

Aynı ölçüm, private run ACL'sinin korumalı olduğunu ve yalnız geçerli kullanıcıya ait, inherited olmayan FullControl kuralını gösterir. Bu, Root'un o andaki gerçek gözlemidir. İnceleyen yeni CIM/TCP/ACL sorgusu yapmamıştır; sürekli port yokluğu güvencesi çıkarılmaz.

R4'ün 2b/6b düzeltmesi bu koşuda gerçek ortak checker'ı geçmiştir. Tam 209 Passed, iki ledger ve sonraki Gateway/Options kanıtları olmadığı için VERIFIED, ACCEPTED veya WP Done sonucu çıkmaz. Frozen M Windows test arızası tek başına producer R5/REWORK sebebi değildir. Root uygulanabilir kuyruk geçişini kendi kayıtlı sürecinde kararlaştırır; bu ek durum değiştirmez.

Mevcut v3, sabit M ve tek PS1 sınırını korur. Ürün testini veya M kaynağını değiştirmek, önceki ACL iznini yeniden kullanmak değildir; ayrı bir değişiklik kapsamı ve yetki kararı gerekir. Henüz bulunmayan ACL follow-up önerisine bu ek onay vermez. Skip, filtre daraltma veya ledger muafiyeti önerilmemiştir. Otomatik onay reddi yaşanmamıştır.

Makine kanıtı: R4-RUNTIME-FAILURE-POSTCHECK-ADDENDUM.proof.json, SHA256 77c9c7c9786a471f632b35d87e75b984cd7deb94111b20c2a4826f626cc3163f. Önceki sıkışık metin 567560... tarihsel olarak korunur; bu dosya onun okunabilir sunumudur ve teknik sonucu değiştirmez.

İnceleyen yalnız dosya, hash ve JSON okumuş; dış rapor yazmıştır. Git, producer, Parser, native, SDK, test, HTTP, verify, gate veya runtime çalıştırmamış; repo, index, ref, kuyruk veya kaynak dosyası değiştirmemiştir. Bu dosya yayımlandıktan sonra değiştirilmeyecektir.
