# MOD-0220 §22.3.1 G.1 — aktarım kapısının kapsamı (sahip kararı)

tarih: 2026-12-02
karar veren: sahip, CT · Ürün ana verisi sohbetinde, kendi düğmesiyle: "Evet, hepsi beklesin"
kayıt eden: CT · Ürün ana verisi (mdm-ct-02)
kapsam: paket içeriği yönü; karar 04'ü genişletir. Paket onayı, push, PR ya da kod izni değildir.

## Soru

"Aktarım sürerken şirket ekleme ve silme de beklesin mi?" (seçenekler: evet, hepsi beklesin · ekleme/silme açık)

## Dayanak

- Karar 04 (mdm-0220-startup-backfill-owner-decision-04.md) "yalnız şirket arama / doğrulama uçları" diyordu.
- Paket yazarı on Legal Entity ucunun tamamını kapıya aldı. Bağımsız kör inceleme (2026-12-02, MOD-0220 rev 2026-12-02b) tek tek yargıladı:
  - liste, ayrıntı, arama ve doğrulama (G.1 satır 1–4) güvenlik için gerekli, çünkü `approvalStatus` döndürüyorlar;
  - onaylama, askıya alma ve arşivleme (7–9) gerekli, çünkü bütün belgeyi sürüm koşulsuz yeniden yazıyorlar ve aktarılmış değerin üstüne eskisini geri yazıyorlar;
  - güncelleme (6) yalnız Development'ın sıralı kipinde gerekli;
  - ekleme (5) ve silme (10) karar 04'ün güvenlik maddesi için gerekli değil; yalnız tek sınıf özniteliği ve tek biçimli yüzey için kapalı.
- Destek oturumunun görüşü: SAP'de veri taşıma sürerken nesneye bütün erişim kilitlenir.

## Karar

Aktarım bu kopyada tamamlanana kadar on Legal Entity ucunun tamamı kodlu 503 verir (G.1 satır 1–10): arama, doğrulama, liste, ayrıntı, ekleme, güncelleme, onaylama, askıya alma, arşivleme, silme. Diğer uçlar etkilenmez. Karar 04'ün "yalnız arama / doğrulama" ifadesi bu kapsamla değişir.
