# Gelecekteki tek PR için açıklama taslağı

Henüz PR açılmadı. Bu metin, PR #568'in birleştiği ayrıca doğrulandıktan ve yetkilendirilmiş işler tamamlandıktan sonra gerçek birleşik diff'e göre son kez düzenlenecek; şimdiki durumun yayın veya kod izni değildir.

Önerilen başlık: PVG dar test hazırlığını ve bağımlılık kayıtlarını güncelle

MOD-0231'in Ali tarafından seçilmiş tek yeni producer test dosyası/sıfır yeni ürün tipi kapsamını ve MOD-0232'nin mevcut T2 dosyasında ilk19 durumla sınırlı hazırlığını aynı belgelerde hizalar. Güncel normal paket onay kontrollerini tarihî CLI erişim hatalarından ayırır. MOD-0230 DL-5 için merkezi denetim bağımlılık ölçümünü kaydeder.

Mevcut hazırlıkta ürün veya test uygulaması yoktur. Belgeler ayrı ajanlarca hazırlanıp bağımsız belge kontrolünden geçirilir. Gerçek GitHub CLI erişim çağrısı başarılıdır; iki normal paket kontrolü de onay satırı bulunmadığı için çıkış1 vermiştir. Bu sonuçlar test PASS veya insan HIGH onayı olarak sunulmaz.

PR açılırken doldurulacak doğrulama: gerçek dosya listesi ve ürün/test kodu durumu, son birleşmiş dalın HEAD'i, kaynak tazeliği, uygulanabilir normal kapıların ham sonuçları ve yeni diff'e uygun bağımsız inceleme. Bugünkü belge incelemesi gelecekte değişecek diff'in kabulü değildir. EXE/ZIP, özel kimlik/CLI ayarları ve dış çalıştırma yardımcıları PR'a alınmaz. Merge insan inceleyicide kalır.
