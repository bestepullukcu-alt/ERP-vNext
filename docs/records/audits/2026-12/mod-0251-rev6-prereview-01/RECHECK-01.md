# MOD-0251 Revision 6 — geri kontrol 01 (2026-12-24)

> Alt ajan kontrolüdür; resmî onay incelemesi değildir. Bakılan: commit `6abb5a181`, sha256
> `e0d2eab89792f8333cf820bc587ce2f837ca1cfd7e67892ed52d24c9bb4469d3`. Rapor aynen aktarılmıştır; "P" = paket satırı.

**SONUÇ: KOŞULLU.** ENGEL yok. Paket onayı, A-8 ve A-13 dışında DL-1'i bekleten bulgum yok. Aşağıdaki dört madde kendi dilimlerinden önce düzeltilmeli. Commit ve sha256 doğrulandı; hiçbir şey koşulmadı. "P" = paket satırı.

## 1. Geri kontrol
- **Kapandı:** E-1, E-2, Ö-A…Ö-I. **E-3**, A-13'e bağlandı. Ö-4a/b → DL-5 → DL-6 → Ö-4c sırası döngüsüz.
- **Kısmen:** E-4 (N-1).

## 2. ÖNEMLİ
- **N-1, DL-4 öncesi: gönderme kurtarması motorla uyuşmuyor.** P790 yalnız "iş var" ve "beş dakika sonra yok"u tanımlıyor.
  - Motor üçüncü yanıtı da veriyor: 409 "başlatma tamamlanmadı" (`GetTrustedWorkflowStartResultHandler.cs`). Yarım başlatmayı varsayılan 30, en az 15 dakikada kapatıyor (`WorkflowStartRecoveryOptions.cs:10,15`).
  - Sonuç (çıkarım): istek `Submitting`'de asılı kalabilir. Geç açılan işi yalnız sonraki gönderim kapatıyor; taslak iptal edilir ya da gönderilmezse onaylayıcıda sahipsiz iş kalır.
  - Düzeltme: 409'da bekle, süre aşımında uyar; taslak iptali de geç işi kapatsın; AC-31'e eklensin.
- **N-2, DL-5 öncesi: telafi, canlı çalışanın kişisini pasifleştirebilir** (çıkarım). "Kişinin tek açık isteği" (P357) için tekil dizin yok (P155).
  - Aynı pasif kişiye iki istekte A kişiyi etkinleştirir, B işlenir, A reddedilip kişiyi pasifleştirir.
  - Düzeltme: açık istekte kişi için tekil kısmi dizin; telafiden önce, kiracı kilidi altında, açık istihdam denetimi. AC-54 ve AC-55 bunu ölçmüyor.
  - Kilit yaklaşımı doğru; yazma çakışması "kalıcı ret" sayılmamalı, yeniden denenmeli.
- **N-3, DL-9 öncesi: servis uçları dış yolda.** İki servis ucu `/api/v1/hcm/employees` altında; Gateway `{everything}` ile dışa açıyor (`ocelot.json:2906-2914`). DL-6 ise servis belirtecini "yalnız iç uçlarda" kabul ediyor (P631). `/api/internal/hcm/` altına alınsın.
- **N-4, DL-9 öncesi: `/me` izinsiz.** AC-9 "her iş ucu izin ister" diyor (P451). Ya izin anahtarı ya da yazılı istisna gerekir; emsal: Platform'daki `[LoginOnly("gerekçe")]`.

## 3. A-13
Açık aykırılık bulmadım; karar sahibindir.
- **Şifreleme:** `security-jwt` alan şifrelemesi istemiyor. Ayrı kişisel veri kuralı görmedim.
- **Okuma izi:** AUD-001 §7, İK için "ücret, disiplin, sağlık" sayıyor; doğum tarihi ve iletişim yok. Parantezin örnek mi kapalı liste mi olduğu yazılı değil.
- **Okuma reddi:** `domain-config.md:60` maskeleme politikasını MOD-0314'e veriyor. `view_sensitive` geçici kural olarak yazılsın.
- **Ayrı sapma:** AUD-001 §3 değişen alan adını istiyor; Patch satırı (P684) yazmıyor. Gerekçeli istisna gerekir.
- **Emsal:** HEAD'de hazır kod bulunmadı. Tasarım var: MOD-0289 (AES-256-GCM, anahtarlı özet; satır 906-926) ve MOD-0012-FU01 (onayı bekliyor). A-13 "ortak parça yok" derken bunları ansın.

## 4. DL-1 ile aynı anda
DL-1, HCM servisine, web'in HCM ekranına ve HCM denetim defterine dokunuyor. Kendi paket izinleriyle üç hat başlayabilir:
- **Platform:** önce Ö-1. Ö-5 yanında gidebilir; ortak kayıt dosyaları tek elde. Ö-4a/4b, Ö-1 taşındıktan **sonra**: Ö-1 `TrustedServiceTokenValidationExtensions.cs`'yi değiştiriyor, servis kimliğiyle okuma da büyük olasılıkla ona dokunur. Ö-2 A-5'i, Ö-9 A-4'ü, Ö-8 Ö-1'i bekler.
- **Kimlik:** Ö-3; ardından Ö-6 (A-4), Ö-7 (A-1).
- **MDM:** Ö-10; alıcı kitle adı Ö-3 ile baştan sabitlensin.

**Tek ortak dosya riski:** `AuditTrailStandardTests.cs` bütün servislerin borç sayılarını tutuyor; DL-1 HCM'i 8'den düşürecek. Başka hat sayı değiştirirse çakışır.

## Ölçemediklerim
Canlı veri, disk şifrelemesi, derleme ve testler, Ö işlerinin gerçek dosya listeleri (Ö-1 hariç), uzak dallardaki şifreleme kodu (kısmi tarama).
