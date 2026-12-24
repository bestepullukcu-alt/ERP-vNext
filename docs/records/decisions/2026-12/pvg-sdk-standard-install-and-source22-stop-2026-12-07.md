---
status: decided
date: 2026-12-07
work_packages: WP-0230-DL12-SDK-ACQUIRE-01, WP-0230-DL12-SDK-ACQUIRE-02
---
# Karar: Standart SDK kurulumu; ZIP ve Source22 durduruldu

Kullanıcı bu CT sohbetinde doğrudan normal PowerShell'de SDK/restore/Release build kontrolü yapılmasını, yalnız gerçek SDK yokluğu veya bozukluğu varsa Microsoft'un resmî kurucusunu kullanmayı ve SHA-512 ile Authenticode doğrulamasını istedi. Açık talimatı: “ZIP yöntemi ve Source22 kapatılsın; kayıtlarına ‘durduruldu, gerekçe: kendi koyduğumuz kural’ yaz.” Ayrıca ortam temizleme kusurunun tek satır kaydı ve DL-12 sonrası tek öneri istedi. Kurulum dışında ürün kodu, push ve PR ayrı izin olmadan yoktur.

**ZIP yöntemi ve Source22: durduruldu, gerekçe: kendi koyduğumuz kural.** CT'nin önerdiği yalnız ZIP/tek slot/özel embedded-host yönteminin teknik koşulları şirket çapında SDK kurulum yasağı değildi. Resmî kurucu veya winget'in bu bilgisayarda yasaklandığını gösteren şirket politikası saptanmadı. Owner07 ve önceki SDK yöntem kayıtları tarihsel kalır; özel yöntemin yeni hazırlığı veya yürütümü başlatılmaz. Source22'deki koşullar çözülmüş veya yöntem kabul edilmiş sayılmaz.

Normal PowerShell'de global dotnet host vardı fakat SDK yoktu. Bunun üzerine kullanıcı izniyle resmî SDK8.0.428 EXE indirildi, Microsoft'un yayımladığı SHA-512 ile eşleşti ve Get-AuthenticodeSignature Valid/Microsoft Corporation doğrulandı. İlk installer log açma hatasıyla87 döndü; kısa native Windows log yolu ile aynı doğrulanmış installer0 döndü. Windows UAC adımlarını kullanıcı tamamladı. Yeniden başlatma yapılmadı. Yeni normal PowerShell'de SDK bilgi/listesi0, PVG hedefli restore0 ve Release build0/0hata/0uyarı gözlendi. Kök restore1/MSB1003, kökte sln/csproj olmamasıdır. Detay ve özgün kanıt pvg-normal-sdk-reset-2026-12-07-01/RECORD.md'dedir.

SDK edinim02 kuyruk kaydı PLANNED'dan CANCELLED'a alınır. Eski edinim01'in REWORK başarısız sonucu korunur; yeniden açılmaz. Ürün DL-12/AC45, operasyonel kapı ve eski kabul borçları bu kararla kapanmaz. Bundan sonraki onaylı build/test işleri normal kullanıcı ortamında, ortamı topluca temizlemeden yürütülür; gerekli izole test verisi/servis/port kapsamları yine kendi kararlarına tabidir. Ürün uygulaması, test/ölçüm genişletmesi, push veya PR bu kayıttan doğmaz.

SDK gerektirmeyen sonraki hazırlık önerisi yalnız mevcut DL-5 denetim yazımıdır. Sözleşme/kapsam taslağı Roadmap'te hazırlanmıştır; audit sözleşmesini MOD-0021 sahibi, PVG alan semantiğini PVG sahibi, ortak entegrasyon biçimini PVG/K4 sahipleri netleştirir. İmzacı kişinin adı TBD'dir; Ali'ye audit sahipliği atanmamıştır. Taslak onay veya kod geliştirme başlangıcı değildir.
