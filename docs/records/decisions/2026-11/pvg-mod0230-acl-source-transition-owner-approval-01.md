---
module: MOD-0230
status: decided
decision_date: 2026-11-26
authorization_scope: reviewed-acl-method-source-transition-and-three-producer-literal-pins
operational_runtime_authorized: false
publication_authorized: false
---

# MOD-0230 — dar ACL düzeltmesi ve yeni kaynakla doğrulama onayı

Kullanıcı PVG CT sohbetinde, bağımsız incelenmiş dar karar paketini sunan son soruya kendi mesajıyla **“onaylıyorum”** yanıtını verdi. Tarih 26 Kasım 2026 (Asia/Baku), sohbet 01a1f7d8-bf54-7703-ae91-a8ba29312b0d; mesajın kesin saati ölçülmedi. Bu onay bir ek dosyanın, işçinin veya araç çıktısının talimatından türetilmedi. Kaynak CT commit'i d838a3e4ea0197669ff3a29c69096c642dd04797. GitHub hesap kimliği doğrulaması veya geçmiş test başarısı iddiası değildir.

## Kesin onay paketi

docs/roadmap/plans/pvg-mod0230-acl-restore-source-transition-2026-11-26/ altındaki README.md SHA256 92d3083bf11d46b17f396ac4f2979927c3e2c2a213bf2aca0102fe1b2377efd3; PROPOSAL.md SHA256 8efaf7ef5d0d1b5ff26e83abec181a3aef46398127e1c50abb4f1c1134eb608b; ADDENDUM-01.md SHA256 02cab0f2c366e513b23c44507c208e4c9a13a1f3acedc97a3d98ffd3027d4868 birlikte benimsenmiştir. İki açıklıkta ekin kesin ifadesi esas alınır. Bağımsız inceleme 1a82bada8051bee7f59b218ed5534bcf2c2f88d562e3f39316131362293c9eee yalnız sunuma UYGUN; Root'un beş bağlantı ve dört kopya sadakat denetimi 8d49a78d673a0e45b3d0135c7d26f118f885e2fa38b65b3656585b40d9e53862. Hazırlık belgelerinin “onay bekliyor” ifadeleri kendi yazıldıkları zamanı gösterir; dosyalar geriye dönük değiştirilmez, bu doğrudan sonraki karar ile bağlanır.

## Onaylanan dar kapsam

1. services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs içinde yalnız Configuration_scan_fails_closed_on_inaccessible_directory metodunun Windows snapshot/restore/doğrulama bölümü. Tam binary DACL/ACE içeriği ve sırası, diğer denetim bitleri, gerçek directory/scanner UnauthorizedAccessException, deny öncesi ve restore sonrası erişilebilirlik ve fixture temizliği korunur. Yalnız DiscretionaryAclAutoInherited bitinin 0→1 geçişi için açık yöntem istisnası vardır; başka ACE/bit farkında durulur. Diğer metotlar, using bloğu, ScanFixture, scanner, üretim hostu ve Unix dalı değişmez. Owner/group/SACL, shared veya üst dizin izinleri yazılmaz.
2. İlgili mevcut MOD-0230 pack/domain metadata'sı ve PLAN/SOURCES zinciri bu kesin yönteme, sekiz benzersiz negatif hedefe ve gerçek yeni M′/tree/pack kimliklerine uyarlanır. Ayrı module-pack-author hazırlar; son baytlar bağımsız formal/HIGH kayıtlarına ve normal araç kapılarına bağlanır. İnsan kapsam onayı burada verilmiştir; bu aynı dar kapsamın mekanik kayıt uyumları için tekrar insan sözü beklemek değildir. Bu karar, henüz oluşmamış baytların incelemesi veya dağıtım kapısı 0 iddiası değildir.
3. docs/records/audits/2026-11/pvg-s86-rev22-verification-01/scripts/measure-native.ps1 içinde yalnız mevcut Main/Tree/PackHash değerleri, oluşan kesin M′/tree/pack kimliklerine yeni normal P commit'inde mekanik uyarlanır. Başka fonksiyon, sabit, guard, helper, parametre, argv veya ilk hata/cleanup davranışı değişmez. Yeni domain-hash validator'u eklenmez. Bu dış test kaynağı düzeltmesi otomatik producer R5 kusuru sayılmaz.
4. Düzeltilmiş hedef Windows testi, tam PVG API Windows süiti, final aynı adayda sekiz ayrı derlenen benzersiz negatif ve gerçek son Unix CI koşulları korunur. Dört eski Mongo/argüman hedefi, deny/scanner ortak iki hedef ve iki yeni restore hedefi birlikte sekizdir; on hedef uydurulmaz. Her mutant gerçek isimli testte beklenen assertion ile RED vermelidir; derleme/eksik binary/kurulum/başlatma arızası ret kanıtı değildir. Final GREEN ile tam kaynak/argv/TRX/hash bağı ve bağımsız inceleme gerekir. Test sayısı, teori örnekleri veya skip sınırı gevşetilmez.

## Yürütme ve kayıt sınırı

25 Kasım v3 onayının sabit M/test-değişmez sınırı yalnız yukarıdaki kaynak geçişi için değiştirilir. Yeni M′/tree/pack, normal Git commitlerinden gerçekten ölçülür; döngüsel kendi-commit hash'i veya eski M'nin yeniden etiketi üretilmez. Donmuş M22d30cc75b75215c6efc3094cebe0ef9c0c470b6, P4 edb7fc2cb3e9338e5f5e4d708249e9a3c4368a66 ve başarısız M1/M2/M3/out/private/DLL/log/TRX korunur. Yeni P/M′ çifti için bağımsız tam kaynak korunumu, altı gerçek üretici RED'i, ayrı exact runtime talimatı ve taze out/private ile ön kontroller gerekir. Önceki başarılı sonuçlar yeni kaynağa aktarılmaz.

CT paketler ve yönetir; ürün/test ve üretici uygulaması ayrı işçilerdedir. Normal DoR, exact kaynak paketi, bağımsız HIGH prompt ve gerçek registered dağıtım kapısı 0 olmadan kod başlamaz. İşçi kendi izinli dalında yalnız açık izinli dosyayla normal yerel commit yapabilir; doğrulanmış biten işçi commitleri CT dalına merge commit ile alınır. Bitmiş managed worktree'ler gerekli ignored/özel ilk kanıtlar güvenle korunmadan kaldırılmaz. CT'nin S-99 kendi dalı yerel metadata commit yetkisi sürer.

Gerekli önceden mevcut offline binary/cache veya sahipli süreç/port/veri izolasyonu yoksa durulur. İndirme/kurulum, ortak 27017, yeni CI job/yetkisi, skip, ledger muafiyeti, gerçek hasta/veri, seed/grant veya operasyonel açılış bu karar kapsamında değildir. Yeni push, PR açma, main merge, yayın ve dağıtım yetkisi verilmez; mevcut ayrı kapılar sürer.

R4 henüz BLOCKED; onay tek başına 209 Passed/VERIFIED/ACCEPTED veya WP Done sağlamaz. Parent DL-12 IN_PROGRESS ve altı tarihsel ACCEPTED kaydı korunur. Ayrı producer ACCEPTED temsil boşluğu bu kararla çözülmüş sayılmaz. Normal kaynak ve doğrulama adımları aynı onaylı kapsamda otonom sürdürülür; yalnız somut yeni kapsam ihtiyacında tekrar karar istenir.
