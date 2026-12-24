# G4 sekiz çalışma alanının gerçek CT girdi ölçümü

**UYGUN. 0 kritik, 0 engelleyici, 0 diğer bulgu.** Bu hüküm 1 Aralık 2026 tarihinde tamamlanan sekiz çalışma alanının girdi ölçümü için geçerlidir. Launcher 8764 tek çocuk süreç 19360’ı başlattı. Başlangıç 14:24:46.737655 UTC, bitiş 14:34:28.093541 UTC, gerçek çıkış 0. Yeniden deneme yapılmadı. Terminal kaydında dış hata yok. R4 planlı durumda ve geçerli test çifti sayısı 0/8.

## Çalıştırma ve dosya bağı

Launch, started, result, stdout ve stderr dosyalarının tamamını okudum. Başlatılan dosya, sabit G4 ve helper özeti, çalışma dizini, PID ve zaman dizisi birbirini doğruluyor. Çalıştırılan araç önceki bağımsız incelemede onaylanan f2a53d34… kaynak baytlarına bağlı. Stdout dört dosyanın dört satırını içeriyor, stderr boş. Manifest, proof, köprü ve ata kayıtlarının tam gövdelerinden boyut ve SHA-256 hesapladım. Dördü de terminal ve stdout kayıtlarına, proof içindeki üç bağ da gerçek gövdelere eş. Önceki olumsuz 01 ve olumlu 02 kaynak incelemeleri ile Root’un başlatma kararını taşıyan arşivin 23 üyesini okudum. ZIP CRC, 22 manifest girdisi ve 21 haricî asıl dosyanın baytları eş. Arşivdeki karar o sırada süren işi kaydeder. Bitiş sonucu ayrı terminal makbuzundadır.

## Sekiz çalışma alanı

| Denetlenen öğe | Her vaka | Bağımsız karşılaştırma |
|---|---:|---|
| İzlenen dosya | 27.163 | G4 commit ve tree nesneleri, tam yol/mode/type/OID tablosu, 27.149 ortak yol ve delta |
| Fiziksel dosya ve kök dahil dizin | 27.164 ve 4.681 | Tüm adlar, tür, uzunluk, reparse özelliği, harf çakışması, metadata ve RAW harita özetleri |
| Etkin ve doğrudan girdi | 546 ve 67 | Birleşimdeki 597 fiziksel dosyanın tümü, canonical Git baytları, sekiz ayrı .git işaretçisi |
| Proje ve ata | 8 proje, 21 ata | XML’den 16 proje bağlantısı, 0 açık Import, 149 alt ağaç yolu ve fiilî yol üyeliği |

Gerçek G4 commit b50d3822bd747ba4e05deb93fd0aac71328e9547, tree e9c06a07ee36d1b7509afcc3d392fb90a4bbda09. Git’in gerçek ağaç sıralamasını ve index için iki ham vektörü bağımsız kurdum. Sekiz vaka için ilk ve son dal, commit, tree, index, temiz durum ve yok sayılan dosya alanları eş. Stage 0 ve H bayrağı her izlenen yolda doğrulanıyor. Sekiz farklı .git işaretçisinin gerçek dosya baytları ile bağlı HEAD’lerini okudum.

Sekiz tam metadata tablosunun 254.752 satırını denetledim. Her vaka kökünün kaydı ayrıca mevcut. Her tablonun üyeliği, dosya boyutları ve SHA-256 özeti beklenenle eş. Tarihli helper’ın tüm dosyalar için sakladığı RAW haritasına ilgili vakanın .git özeti konduğunda o vakanın tam harita özeti yeniden elde ediliyor. Metadata başlangıç ve bitiş özetleri eş. Yedi seçicinin gerçek G4 ağacından türetilen üyelikleri sırasıyla 59, 59, 302, 5, 10, 8 ve 6. Karar alt ağacındaki 321 işlenmiş yol, proje alt ağacı ve sabit girdilerle birlikte 546 etkin yolun tümünü açıklıyor.

Sekiz alandaki 4.776 ayrı girdi dosyasından 189.532.528 RAW bayt okudum. G4’te karşılık gelen 594 benzersiz canonical blobun Git nesne kimliğini gerçek içeriğinden hesapladım. 4.368 etkin köprü satırının sırası, mode, blob, uzunluklar ve SHA-256 özetleri eş. 536 doğrudan kaynak satırının tamamı da eş. Etkin girdileri tarihli F/RAW ve G4/RAW bağlarıyla karşılaştırdım. RAW ve canonical eşitliğinde metinler için izinli CRLF/LF dönüşümü yeterliydi. İkili dosyalar bayt eşliğiyle karşılaştırıldı.

Sekiz vakanın gerçek proje grafiğinden toplam 168 ata kaydının yol üyeliğini türettim. Kayıtlar dizin türünü, reparse yokluğunu ve adlandırılmış yapılandırma dosyası bulunmadığını gösteriyor. Sekizinci vaka 14:33:08.533822 UTC’de tamamlandı. Önceden incelenen araç, bütün vakaların ata, metadata, index ve kurulum girdilerini son kez okuduktan sonra 14:34:27.137655 UTC’de manifest bitişini kaydetti. Son geçişin başarısı manifest ve proof’a bağlı. Her bir son geçiş için ayrı zaman damgası veya ikinci tüm-dosya gövde kopyası kaydedilmemiştir.

Sekiz özgün setup ve düzeltme makbuzu dosyalardan yeniden doğrulandı. Altı tamamlanmış operasyon ayrı kimlik taşıyor. NEG02 için doğru attachment gözlemi 4008cf, NEG04 için fb952b. NEG04’ün ilk kaydındaki yanlış 4008cf referansı ve sonradan durumu alınamayan bekleyen işlemi ayrı korunuyor. Managed süreç çıkışı gözlenmedi, Git switch çıkışı 0.

## Hükmün sınırı

Ölçümün okuduğu tüm dosya gövdelerinin harita özetlerini doğruladım. Bağımsız fiziksel gövde okuması sekiz alanda 597 girdilik birleşim ve .git ile sınırlıdır. Kalan yollar için tarihli helper haritası, gerçek G4 nesne üyeliği ve sekiz ölçümün kayıtları kullanıldı. Son kontroller örnekleme anlarıyla sınırlıdır. Ölçüm işlerini kilitlemez, sonradan oluşan değişiklikleri kapsamaz.

Helper manifesti tarihli kanıttır. H’nin halen mevcut olduğu bu incelemede varsayılmadı. Normal üreticinin N ve digesti bekliyor. Bu sonuç kaynak hazırlama, SDK, test, gözlemci veya çalışma zamanı GO’su vermez. Adayı yeniden çalıştırmadım veya import etmedim. İstenen model/efor miras alındı, fiilî model/efor bağımsız ölçülmedi.
