# Windows ACL testi — yeni kaynakla doğrulama için karar paketi

26 Kasım 2026 (Asia/Baku). **ÖNERİ: insan onayı henüz verilmedi.** CT paketler ve yönetir; uygulamayı ayrı işçiler yapar. Asıl öneri ve açıklama eki bağımsız incelenmiştir. Bu dosya sahibin kararını kolaylaştıran CT özetidir; module pack veya dağıtım izni değildir.

## Sonuç ve neden yeni karar gerekiyor

Tek gerçek R4 ölçümünde 209 testten 208'i geçti, biri başarısız oldu; atlanan test yok. Hata, mevcut Windows testinin erişim izinlerini geri yükledikten sonra SDDL metnini birebir karşılaştırmasında. Önceki try kontrollerinin geçtiği varsayılmıyor. Üreticinin 2b/6b düzeltmesi bu koşuda geçti; bütün ölçüm tamamlanmadı. R4 BLOCKED, parent DL-12 IN_PROGRESS kalır. Başarısız ilk kanıtlar ve eski altı kabul kaydı korunur.

20 Kasım'daki aynı metot için Windows ACL izni tekrar istenmiyor. 25 Kasım'da ayrıca onaylanan doğrulama planı M=22d30cc75b75215c6efc3094cebe0ef9c0c470b6 kaynağını sabitlemiş ve test kaynağı değişikliğini yasaklamıştır. Bu paket o son sınırdan aşağıdaki kesin yeni kaynağa geçiş önerisidir. Kaynak onay kaydı: [S-86 doğrulama onayı](../../../records/decisions/2026-11/pvg-mod0230-s86-verification-approval-01.md).

## Tek kararla onaylanması önerilen kapsam

1. PvgServiceApiHostTests.cs dosyasında yalnız Configuration_scan_fails_closed_on_inaccessible_directory metodunun Windows snapshot/restore/doğrulama bölümünü düzeltmek. Gerçek erişim reddi ve scanner exception'ı, DACL/ACE içeriği ve sırası, diğer güvenlik bayrakları, yeniden erişilebilirlik ve fixture temizliği korunur. Yalnız auto-inherited kontrol bitinin 0→1 geçişine açık istisna önerilir; başka farkta durulur. Diğer metotlar, scanner ve Unix dalı değişmez.
2. İlgili pack/domain metadata'sı ve PLAN/SOURCES zincirini bu dar yönteme uyarlamak. Normal commit ile oluşacak yeni M′/tree/pack kimlikleri gerçek kaynaklardan ölçülür; eski başarılı sonuçlar yeni kaynağa taşınmaz.
3. Mevcut audit PS1'in yalnız Main/Tree/PackHash değerlerini yeni M′ kimliklerine yeni normal P commit'inde mekanik olarak bağlamak. Başka fonksiyon, guard, helper, argv veya ilk hata/cleanup davranışı değişmez; yeni domain-hash validator'u eklenmez. Donmuş R4 P ve M kanıtlarına dokunulmaz.
4. Ayrı yazar, bağımsız inceleyen ve ölçücüyle normal formal/HIGH, DoR, kaynak paketi ve dağıtım kapılarından geçerek sınırlı doğrulamayı yürütmek. Yeni P/M′ çiftinin kendi altı gerçek RED'i, taze runtime talimatı ve yeni out/private alanı gerekir.

## Doğrulama sınırı

Düzeltilmiş Windows hedef testi, tam PVG API Windows süiti ve gerçek son Unix CI zorunludur. Eski altı ile yeni dört negatifin iki ortak hedefi vardır: toplam **sekiz benzersiz, ayrı derlenen mutasyon**. Aynı değişmeyen son adayın GREEN kaydıyla bağlanırlar. Mevcut dört Mongo/argüman koruması ve dört ACL hedefi [ek tablosunda](ADDENDUM-01.md) açıklanmıştır.

İnceleyenin küçük bağlama açıklaması burada açıkça benimsenir: platform argümanı negatifleri mevcut isimli platform-argüman testinin beklenen assertion'ında kırılmalıdır. Eksik binary, derleme veya kurulum/başlatma hatası mutant RED sayılmaz. Her hedefte gerçek isimli test, beklenen assertion, kaynak hash'i, argv ve ham exit/TRX bağı aranır. İki ortak hedef aynı kanıtı iki sözleşmeye eşleyebilir; on farklı koşu uydurulmaz. Test atlama, filtre daraltma, ledger muafiyeti veya hata yutma yapılmaz.

Gerekli mevcut offline binary/cache veya sahipli süreç/port/veri yalıtımı yoksa ilgili iş durur. İndirme/kurulum, ortak 27017 kullanımı, yeni CI yetkisi/job'u veya operasyonel veri kullanımı bu öneriyle açılmaz. Push, PR, main merge ve yayın için mevcut ayrı kapılar sürer; bu karar onları kapsamaz.

## Okuma sırası ve CT değerlendirmesi

Tam kapsam [PROPOSAL.md](PROPOSAL.md), onun iki açıklığını düzelten [ADDENDUM-01.md](ADDENDUM-01.md) ve [bağımsız inceleme](INDEPENDENT-REVIEW.md) birlikte okunur. Asıl öneri değiştirilmedi; iki konuda ekin kesin ifadesi esas alınır. Sekiz hedefte beklenen isimli assertion şartı yukarıda açıklanmıştır. SHA/boyut kimlikleri SOURCE-MANIFEST.json içindedir.

Root bu iki metnin ve bağımsız incelemenin tamamını okudu. Zorunlu üç literal kaynak bağı ve sekiz benzersiz negatif eşlemesi hakkındaki iki bulgu kabul edilip ekte kapatıldı; ayrıca isimli assertion açıklaması benimsendi. Somut teknik itiraz yoktur. İnceleme yalnız sahibin kararına sunuma uygundur; kodun doğru çalıştığı veya yeni kaynakta test geçtiği sonucu değildir. Büyük makine proof'unun hash/JSON bağları kontrol edilir; bütün yinelenen alanları görünür tam okuma iddiası yoktur.

**Karar bekleyen tek nokta:** Bu dar test düzeltmesi, gerekli metadata/üç literal kaynak bağları ve belirtilen doğrulamalarla sabit M sınırından yeni kesin M′ kaynağına geçiş. Karar gelene kadar ürün/test/PS1 değişikliği ve yeni Collect yapılmaz.
