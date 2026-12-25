# R4 gerçek koşu — CT durdurma ve kanıt değerlendirmesi

26 Kasım 2026 (Asia/Baku). **WP-0230-S86-PRODUCER-01-R4: BLOCKED.** Doğrulama tamamlanmadı; ACCEPTED, VERIFIED veya WP Done kararı yoktur. Parent DL-12 IN_PROGRESS kalır. Altı tarihsel ACCEPTED kaydı değiştirilmedi.

## Gerçek sonuç

Sabit üretici P `edb7fc2cb3e9338e5f5e4d708249e9a3c4368a66`, ham SHA-256 `2ff1369e497f4ddd14afc8ba316365dd8df44c7c5ddcf598b619fdedc113fcba`; ürün M `22d30cc75b75215c6efc3094cebe0ef9c0c470b6`, tree `4065b3e81dc01e8db8c4be608ad0c9fd5888aeb5` korunmuştur. Tek Collect 12:36:07–12:37:16 UTC aralığında çalıştı. Dış runner 0 ile başarısızlık kaydını yazdı; gerçek alt süreç 16 / TOOL_EXIT_filtered_tests / tool-exit:filtered_tests ile durdu. Kayıt SHA `1ec64afd8a86026096611a9771deec6821ec12f3518b45791e0d8e37c54f69ee`, attempt-index SHA `eb8a2f5754287079a31e0b21818d9c0e61b299f732c0e2d49bf4abbb9899c580`.

Gerçek native Local/Roaming sonuçları HRESULT 0 ve 64 bit; her SDK işlemi native probe sonrasında başladı. SDK sürümü, üç restore ve üç build başarılı; üç yeni DLL kaydı mevcut. DL-3 host/readiness ve 15 ret vakası, özellikle R4'ün düzelttiği ortak 2b/6b karşılaştırması geçilip test aşamasına ulaşıldı. Bu, yalnız ulaşılan vakaların sonucudur; tüm doğrulama başarısı değildir.

Gerçek filtreli test komutu 1 döndürdü. Ham TRX 209 sonuç içeriyor: **208 Passed, 1 Failed, 0 atlanan**. Tek başarısız test Configuration_scan_fails_closed_on_inaccessible_directory. TRX SHA `7be1d86ccd58c1a67d468294ce70b4e89a75442bd97d92b584cdb298324ecf39`, boyut 380005 bayttır. İki known_failures kontrolü, sonraki Gateway çift-host/401 ve Options E4 ölçümü başlamadı. 209 Passed veya yeni altı kabul iddia edilmez.

## Kök neden ve bilgi sınırı

M içindeki PvgServiceApiHostTests.cs:1909, finally içinde geri yüklenen ACL'in SDDL metnini özgün metinle birebir karşılaştırır. Gerçek hata beklenen `D:(...` ile okunan `D:AI(...` farkını bildiriyor. Kayıt tam ACE eşitliğini veya erişim yetkilerinin eşdeğerliğini kanıtlamaz. Finally hatası önceki try assertion'ını maskeleyebileceği için deny/scanner UnauthorizedAccessException kontrollerinin geçtiği de varsayılmaz; 1910 sonrası erişilebilirlik kontrolüne ulaşıldığı iddia edilmez.

Bu, önceki R3 PowerShell Codes gölgelemesinden ve R2 SDK ortam hatasından farklı bir kaynak testi bulgusudur. Root, ayrı inceleyenin RUNTIME-FAILURE-INDEPENDENT-REVIEW.md dosyasının tamamını okudu ve kaynak/ham çıktıyla karşılaştırdı. Somut itiraz yoktur; hüküm benimsenir. Özgün dış rapor SHA `b78021a10938e8bc6d7bce257d57c545755bc8a27aebca64dab00ec560ef8767`; proof SHA `ea051499d02daa56213302236560935ee26baf948fdffc99fd28e0df63fb14b5`. Root büyük proof'un bütün yinelenen alanlarını ekranda okuduğunu iddia etmez; JSON bağlarını ve 64 gerçek özel ham dosyanın hash/boyutlarını ayrıca ölçtü. Yazar ve bağımsız inceleyen ayrı; istenen profil inherited/high, fiilî model/effort ölçülmedi.

## Ayrı kontrol ve güvenli durum

Root gerçek scripts/run_record.py verify komutunu 12:41:19 UTC'de çalıştırdı: biçim/kaynak/artifact denetimi 0, child exit 16 açıkça korunuyor. Bu GREEN değildir. 12:41:37 UTC gerçek CIM/TCP kontrolünde 32 kayıtlı PID bulunmadı; ilgili checkout/private komut satırı adayı ve 5000/5011 dinleyicisi yoktu. Sorgular başarılıydı; dışarıdan süreç öldürülmedi. Özel ham kanıt alanı protected ACL ile yalnız mevcut kullanıcıya açık. Bunlar anlık ölçümlerdir, sürekli ağ/süreç garantisi değildir.

İlk başarısız M1/M2/M3, out, private, DLL, log ve TRX değiştirilmeden korunur. Aynı out/private tekrar kullanılmaz. Root ürün veya üretici PS1 kodu yazmadı. Üretici P değiştirilmedi; producer R5 gerektiren yeni bir kusur henüz kanıtlanmadı.

## Adı konmuş durdurma koşulu ve sıradaki tek öneri

SOP §20.1: dependency unsatisfied. Sabit M'nin zorunlu Windows testi başarısız; v3 onayı ürün/test kaynağını değiştirmeyi yasaklıyor ve M'yi sabitliyor. Bu yüzden VERIFYING → BLOCKED geçişi kayda alınır. 20 Kasım'da aynı test metoduna verilmiş Windows ACL kapsam onayı tarihsel olarak geçerlidir; yeni onay ihtiyacı o izni tekrar almak değil, sonradan onaylanan sabit M/test-değişmez doğrulama sınırını değiştirmektir. Sessiz kaynak değişimi veya test atlama yapılmaz.

Ayrı yazar yalnız bu metot için dar, güvenliği koruyan bir kaynak düzeltmesi ve yeni kaynakla doğrulama önerisi hazırlıyor; uygulama başlamadı. Somut öneri bağımsız incelenip sahibin kararına sunulacaktır. Kabul güvencesi, exact deny/scanner fail-closed, tam ACL güvenliği/kalıtım ve erişilebilirlik/cleanup kontrolleri korunmalıdır. Yeni kaynak yetkisi, pack/prompt ve normal kapılar sağlanmadan ürün testi değiştirilmez veya Collect yeniden çalıştırılmaz. Mevcut governance ACCEPTED temsil boşluğu da ayrıca açıktır; bu hata giderilse bile kendiliğinden kapanmaz.

Yerel CT metadata kaydıdır; push, PR, main merge, yayın veya operasyonel kullanım kararı değildir.
