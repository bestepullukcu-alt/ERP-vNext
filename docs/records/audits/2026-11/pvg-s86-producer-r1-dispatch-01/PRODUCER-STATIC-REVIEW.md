# R1 P′ · kesin commit için bağımsız statik inceleme

**Karar: UYGUN DEĞİL.** Yeni P′ ilk sürümdeki kaynak reddini, tek değişkenli PID negatifini ve dış yol/makbuz korumasını kaynak düzeyinde düzeltiyor. Host kapanışındaki zorunlu sahiplik gözlemi eksik. Hızlı ret port örnekleri ve host çalışma dizini için çevrimdışı doğrulama da tamamlanmamış. Bu sürümle Faz 0 veya Collect'e geçiş önerilmez.

## Kesin kaynak

P′ `b0d409fa7cc26e9606a326c3075ef05c7b03c015`, ebeveyn `1c55109e81349eff15031b9fe391997b95262501`, ağaç `caabdb570ac9303a1a5e3bb365454c396b411951`. Tek fark `docs/records/audits/2026-11/pvg-s86-rev22-verification-01/scripts/measure-native.ps1`. Git nesnesi `a97cac950b17a6f70b083dc13f838b3142bd71a2` ile dış yazar kopyası ve inceleme kopyası aynı 80.406 baytı taşıyor. SHA-256 `63378f0650f4e83eceda7e7ec9e65bdee213be4c149ce00a29117a40fa512acd`, 1.388 LF, BOM/CR yok. İnceleyen /root/pvg_r22_views_e2, yazardan bağımsız. İstenen GPT-6.2-astra/high, fiilî model ve çaba unknown.

R1 v1.0 promptu, v3 planı, özgün P ve erken geri bildirim, M'deki DL3/DL8/DL4D helper'ları, host/Options/Gateway kaynakları ve gerçek runner/known_failures sözleşmesiyle karşılaştırıldı. Yazarın kesin hashteki parse makbuzunda PowerShell 7.6.9 ve exit 0 kayıtlı. İnceleyen parser, üretici, ek test veya host çalıştırmadı.

## Yedi kapanış

| No. | Statik durum | P′ satırları ve sonuç |
|---|---|---|
| 1 · Tarihsel kaynak | Kapalı | 1146–1164, 1226–1232, 1234–1261 ve 1365–1375. Özgün kayıt hash'i başta doğrulanır. Ham exit ve sibling stream byte/size kontrollerinden sonra tarihsel ve güncel giriş aynı commit/tree karşılaştırmasına gelir. Makbuz dört kimliği, replayer aynı karşılaştırmayı kullanır. |
| 2 · İlk yetersizlik ve sıra | Kısmen açık | 492, 612–755, 759–798, 982–1009 ve 1304–1311. Sağlık, bind/ret, güvenli beş kod, 1d tam üye kümesi, test/iki ledger ve sıra gerçek sonraki isteklere bağlanmış. İki anonim 401+eşit gövde E4 öncesinde aranır. İlk hatanın kanıt kimliği cleanup içindeki bazı yollarda kayboluyor (B2). |
| 3 · İki host ve süreç | Kısmen açık | 384–434, 459–492, 1094–1122. Her Gateway örneğinde her iki port ve sahipli PID'nin tüm TCP dinleyicileri, gerçek handle/CIM ve DLL karşılaştırılır. Hazır olma ve hızlı ret döngüleri de sahipli PID'yi kapsar. Planın ayrıca istediği kapanış örneği ve son PID/start tekrarölçümü yok (B1). |
| 4 · Offline kanıt zinciri | Kısmen açık | 961–1047, 1056–1144, 1164–1186. Tam Collect argv, gerçek runner ve çocuk emirleri, canonical private/out, diskten DLL ve özel artefakt hash/size, iki gerçek ledger komutu/stream'i, iki TRX ve 209 kimlik, zaman/ebeveyn ve altı RED receipt replay denetleniyor. Host cwd ve hızlı ret port gözlemleri offline doğrulama dışında (B3). |
| 5 · Dış yollar | Kapalı | 106–164, 172–177, 531–549, 1242–1244, 1367–1375. Checkout eşitliği/alt yol, rollerin ayrılığı, yerel mutlak yol, ADS/ağ/reparse, dosya/dizin türleri ve normal M run istisnası tanımlı. Receipt CreateNew ile açılıyor. Yazım başarıyla bitmeden hedef RED koduna dönülmüyor. |
| 6 · AC çıktı gizliliği | Kısmen açık | 246–251, 562–575, 617–662, 941–960. Eski AC örüntüleri health/çıkarılmış exception'a sınırlı uygulanmış, Development tam logunda dört auth sentinel hash'i kontrol ediliyor. 4c'ye özel biçimsiz referansın bütün ham logta sızmadığı offline yeniden sınanamıyor (B4). |
| 7 · PID negatifinin anlamı | Kapalı | 407–451, 1196, 1215–1223. Gerçek rol/port için bilinen M DLL yolu, SDK/argv, örnek zamanı ve owner tipi kontrol edilir. Sağlam dayanak ortak kararı geçer. Adayda yalnız pozitif sayısal owner değişir. Dayanak hatası ayrı setup kodudur. Yalnız LISTENER_OWNER_MISMATCH istenen receipt'e dönüşür. |

Kapalı hükümleri kaynak hakkındadır. İki gerçek tarihsel kaynak reddi, eksik gözlem, owner farkı, eşit iki 500 ve hatalı Options için yeni ölçülen RED sayısı **0**.

## Açık bulgular

**B1 · HIGH · Başarı yolunda kapanış kimliği ölçülmüyor.** V3 PLAN.md:40, kapanışta LocalAddress/LocalPort/OwningProcess bağını ve temizlikten hemen önce PID/başlangıç tekrarölçümünü açıkça ister. P′ 356–364 çocuk hâlâ yaşıyorsa sahip olunan Process nesnesiyle Kill çağırıyor. 502–507 ve 1325 yalnız son boş portları kontrol ediyor. Son HTTP sonrası örnek, stop öncesi örnekten farklı zamanda yapılır. Aradaki sahiplik değişimi kayıtta görünmeyebilir. Gerçek tutamaçla kapatma güvenli ve kurulumu eksik çocuk için gerekli. Normal kapanışta beklenenle karşılaştırılacak taze PID/başlama ve TCP örneği saklanmalı. Kimlik ölçülemezse delil eksik olarak durulmalı, sahip olunan çocuğun temizliği yine yapılmalı.

**B2 · MEDIUM · İlk içerik hatası cleanup etiketi altında kayboluyor.** 369–376 exit ve ham stream'leri aldıktan sonra Check-Leak çalışır. Örneğin dev health geçer, fakat host logu geçici JWT'yi içerir. Stop-Live sırasında gelen SENSITIVE_OUTPUT, 502–507'de OWN_CHILD_OR_CAPTURE'a çevrilir. Önceden bir hata yoksa 1313–1316 bu genel kodu hem ilk hata hem cleanup olarak yazar. Ham dosya korunur ve sonraki şerit durur. Ancak ilk hedef assertion ile gerçek sonlandırma durumu ayrı tutulmaz. Hata kimliği, gizli değeri yazmadan korunmalı.

**B3 · HIGH · Offline doğrulayıcı iki kaynağı yeniden kuramıyor.** 348 ve 452–457 ile canlı API/Gateway cwd'si kaydedilir. 996–998, 1069–1072 test/ledger/build cwd'sini karşılaştırır, 1034–1046 ve 1094–1122 host cwd'sini beklenen API/Gateway diziniyle karşılaştırmaz. Gateway Program.cs:44 göreli ocelot.json yükler. Bir indeksin Gateway cwd alanı yanlış olduğunda 1123 yine M'de beklenen başka dosyayı açarak route kontrolüne devam eder. İkinci açıkta, 743–754 canlı ret döngüsündeki gerçek sıfır satırlı TCP örneklerinden yalnız portScans sayısı saklanır. 624–629 offline karar için sayının pozitif olması yeterlidir. Örnekleme zamanı, hangi child/port kümesine ait olduğu ve dönen listenin boşluğu tekrar incelenemez. Örneklere ait bu küçük gözlemler ve host cwd karşılaştırması eksikliktir. Hiçbir polling verisi örnekler arasında kesintisiz yokluğu kanıtlamaz.

**B4 · MEDIUM · DL3D/AC-10 biçimsiz referansın offline gizlilik denetimi eksik.** Eski dl3_host_smoke.sh:305, 4c'deki özel yanlış referansı bütün host logunda arar. P′ 568–571, 246–251 ve 376 ile canlı Collect aynı korumayı sağlar. 570'te yalnız dört JWT sentinel hash'i oluşturulur. Offline 1354'te yer tutucu atanır. 622–637 ve 946–959 gerçek biçimsiz referansı bütün özgün 4c loguna karşı yeniden ölçemez. Genel bağlantı/anahtar örüntülerine uymayan bu sentinelin doğrulanabilir özel bağı eklenmeli. Ham referans veya anahtar yayımlanmamalı.

## Erken geri bildirimler ve ölçüm sınırı

- Yinelenmiş Start-HostCase bildirimi 452'de düzelmiş. Başlatılmış çocuk için native metadata okuması başarısız olsa da 341–353 ve 356–368 eldeki tutamaç üzerinden durdurmaya izin verir. Başarı yolunda çıkarılmış kapanış tekrarölçümü B1'dir.
- Ön kopyada eksik DLL ve sampled dayanak doğrulamaları 409–424'te bulunuyor. 144, 172–176 ve 1368–1374 receipt türü, eşzamanlı üzerine yazma ve setup hatasının hedef RED görünmesi konularını düzeltiyor. Refusal ve readiness dinleyici sorgusu 463 ve 745'te PID'yi kapsıyor.
- M push TRX'teki 456 sonuç ve üç filtreli sınıfın 209 kimliği eski referanstır. R1 kaynakta ham/arındırılmış TRX için iki gerçek ledger çağrısı, vaka/skip ve console bağı içerir. Yeni Windows 209 koşusu, owned cleanup, yeni E3 veya E4 sonucu gözlenmedi. Yazarın teslim raporundaki DL3D satır açıklaması 6a–6e diyor. İlgili AC-10 senaryoları gerçekte 597–599'daki 4a–4c'dir.
- Karar CT'ye iletildi. İlk P ile aynı offline kanıt veya izlenebilirlik kök nedeninin yeniden işleme eşiğine ulaşıp ulaşmadığı kart Y3/SOP §28.2 uyarınca CT'nin işidir. Bu rapor yeni iş kimliği veya runtime izni vermez. Altı eski ACCEPTED ve parent DL12 IN_PROGRESS korunur.
