# Test: Normal PowerShell SDK kontrolü ve DL-5 hazırlığı

7 Aralık2026 Asia/Baku. Kullanıcının açık talebiyle SDK özel ZIP/Source22 yöntemi durduruldu; standart masaüstü PowerShell kontrolü yapıldı. Bu kayıt normal kurulum ve derleme sonucudur; ürün veya test kabulü değildir.

| Aşama | Gerçek sonuç |
|---|---|
| Kurulum öncesi normal pencere | ConsoleHost,WindowsPowerShell5.1.26100.9818,repo kökü; dotnet C:/Program Files/dotnet/dotnet.exe. Bilgi0; runtime8.0.0 var,SDK dizini yok. Restore/build-2147450735. Dört Windows ortam değişkeni mevcut. |
| Resmî kurucu | Microsoft SDK8.0.428 win-x64 EXE,223456224B. SHA512 `467d78366e61261813e1842da88bcee4fde520b851e290abda1dd2adb9b18f619a32f9bacbd129b79cd80444c13500cdcd57109f33cb35873cfa6a9dc7bdfb33` yayımlanan değerle eşit; Authenticode Valid, signer .NET/Microsoft Corporation. İndirilen EXE Git'e eklenmedi. |
| İlk kurucu hatası | MSI log açmada0x80070057/exit87; uygun kısa native Windows log yolu ile düzeltildi. Arada açılan incomplete desktop helper kurucu başlatmadı ve yalnız kendi konsoluyla durduruldu. İki asıl UAC adımını kullanıcı tamamladı. |
| Son kurulum | Aynı doğrulanmış kurucu exit0; reboot gerekmedi/yapılmadı. |
| Yeni normal PowerShell | ConsoleHost5.1; C:/Program Files/dotnet SDK8.0.428/MSBuild17.11.71; info/listSDK0. Ortam temizlenmedi. |
| Kök `dotnet restore` | exit1/MSB1003: kökte çözüm/proje dosyası yok. SDK arızası olarak yorumlanmadı. |
| PVG hedefli restore | `dotnet restore services/Diten.PvgService/src/Diten.PvgService.Api/Diten.PvgService.Api.csproj` exit0. |
| PVG Release build | `dotnet build services/Diten.PvgService/src/Diten.PvgService.Api/Diten.PvgService.Api.csproj -c Release` exit0,0hata/0uyarı; actual9.83s. Test/host/HTTP/AC45 koşusu yapılmadı. |

Kontrolün ilk yanı normal SDK'nın da eksik olduğunu gösterdi; eski bütün sorunları sadece ortam temizlemeye indirgemiyoruz. 26Kasım restore kusuru ayrı: dört Windows değişkeni temizlenmişti. Tek satırlık kayıt ENVIRONMENT-NOTE.md'dedir. Bugünkü başarılı hedefli restore ve build, özel gömülü Python/loader/makbuz yöntemine ihtiyaç olmadan elde edildi. PowerShell'in bazı Türkçe native çıktı karakterleri özgün kayıtta mojibake biçiminde; ham baytlar düzeltilmeden korundu, exit ve ASCII kod/sürüm alanları değerlendirildi.

## Durdurma ve kayıt durumu

**ZIP yöntemi ve Source22: durduruldu, gerekçe: kendi koyduğumuz kural.** Sahip kararı `docs/records/decisions/2026-12/pvg-sdk-standard-install-and-source22-stop-2026-12-07.md`. SDK02 CANCELLED; SDK01'in eski başarısız REWORK kaydı, Source22 dosyaları ve eski kanıtlar korunur. Özel SDK yöntemi/kaynağı çalıştırılmadı. Normal Microsoft kurulum/build yetkisi, ürün geliştirme veya operasyonel veri açma yetkisine çevrilmedi. Yeni ürün kaynağı, push veya PR yok. DL12/AC45/E5/operasyonel kapı aynı;6eskiACCEPTED/S5borcu çözülmüş sayılmaz.

## Tek sonraki ürün önerisi

**Mevcut DL-5 denetim yazımı.** Gerekçe: DL10Mongo ve DL12BE/FE/L10N entegre; mutasyonların merkezi denetim yazımı ve tekil okuma izi hâlâ eksik. K4 EnlistAsync ambient recorder yoksa sessizce dönebilir; yalnız DI veya HTTP çağrısı K2 atomikliğini sağlamaz. Root tam DRAFT01'i ve DRAFT02 değişikliğini okudu;48kaynak pinini yeniden doğruladı ve K4 Enlist/Begin/kimlik örneklerini kaynakla karşılaştırdı. Bu,48dosyanın yeni tam semantik denetimi veya bağımsız paket kabulü değildir.

İlk beklenen karar **MOD-0021 Audit Trail sahibinden** AuditEventv1 alan/kimlik/redaksiyon, kesinti, aynı işlemde dayanıklı outbox kabulü ve tekil okuma/ret/hata davranışıdır; imzacı kişi **TBD**. PVG paket sahibi alan semantiğini, PVG/K4 sahipleri desteklenen adaptör veya onaylı MediatR yolunu netleştirir. Şirket politikası için kanıtlanmamış yeni bir Ali/onay engeli eklenmedi. Kod kapsamı bu kararlar sonrası ayrıca onaya sunulur.

SDK'sız hazırlık ayrı ajan `/root/pvg_dl5_scope_contract_draft_01` tarafından yapıldı. Roadmap `docs/roadmap/plans/pvg-mod0230-dl5-audit-write-2026-12-07/DRAFT-02.md` sentetikCreate üzerinden dörtkomut+tekilokuma sözleşme taslağı ve AC11/18/33/E5 ölçüm önerisini içerir. Root yalnız CT doğrulama/kayıtları yönetti. İstenen gpt-6.2-astra HIGH; fiilî model/efor unknown/unmeasured. İlk üç belgeye geçici merge notu eklenip orijinal baytlara dönülmesi REVALIDATION02'de açık; Source48pini merge sonrası eşittir. Taslak ortak API, şema, modül paketi, test veya izin değiştirmez.

## Saklanan kanıt

`docs/records/audits/2026-12/pvg-normal-sdk-reset-2026-12-07-01/RAW-EVIDENCE-01.zip` 391038B/SHA256 `13ecee831c5f456c061f190372f3fcd889e64dbeba682a2739066f7996fc3f3e`;37özgün gövde+MANIFEST. Normal pencere komutları/çıktıları/exit kayıtları, yayımlanan Microsoft metadata, imza/özet kontrolü, installer sonuçları ve logu, kuyruk guardları, onay tarihçesi ve7taslak dosyası korunur. EXE ve kurulum MSI paketleri arşive veya Git'e eklenmedi. Önceki eksik guard çağrısında queue kimliği yerine yol verilmişti; doğru `--queue pvg` actual0 ve beklenen58satır/hash yeniden bağlandı. Genel history45s'de timeout oldu; önceki bilinen main'den sonraki değişiklikler için `history --ref HEAD --base fa6b5d5175efa9bd3ef92c8d2b03fb5b69dc0895` actual0. Yerel main merge `e3f813de624aef7872e36f73c33e8b1fe85ff98e`, origin/main b30aa12b2ee6bbacf3041f6926826fb93cc73bfb; mevcut onay satırları append-only korundu. Eski main'in ham kanıt beyazlıkları değiştirilmedi.
