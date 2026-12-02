# MOD-0220 §22.3.1 — başlangıç aktarımı Mongo'suz başlangıçta (sahip kararı)

tarih: 2026-12-02
karar veren: sahip, CT · Ürün ana verisi sohbetinde, kendi düğmesiyle: "Açılsın, yalnız şirket araması beklesin"
kayıt eden: CT · Ürün ana verisi (mdm-ct-02)
kapsam: paket içeriği yönü. Paket onayı, push, PR ya da kod izni değildir; paketin yeni sürümü Beste'nin onayına gider.

## Soru

"Veritabanı yokken servis ne yapsın?" (seçenekler: açılsın, yalnız şirket araması beklesin · açılmasın, dursun)

## Dayanak

- MDM-0220-DL1 tam süit koşusu (docs/records/audits/2026-11/mdm-0220-dl1/full-suite-1 @44bcf9038): Bl598IndexReadinessTests.cs:254 ve :313 kırmızı. İkisi de Mongo'ya erişemeyen host kurar ve host'un açılıp kodlu 503 vermesini bekler (BL-598).
- Neden (işçi yığın izi, kule kod okuması): Program.cs:623-629 (dal feature/mdm/mdm-0220-dl1-r2 @a9735d9df) `LegalEntityApprovalStatusBackfillRunner.RunAsync`'i servis istek almadan önce eşzamanlı koşar; Mongo yoksa TimeoutException başlangıcı durdurur. Paket §22.3.1 B.1 bunu istiyor ("any exception stops the process (fail closed)").
- Kabul kaydı 01 (docs/records/audits/2026-12/mdm-0220-dl1-acceptance-01, koşullu) bu kırmızıyı görmedi: kabul koşusunun süzgeci Bl598'i seçmiyordu.

## Karar

1. Servis Mongo'suz da açılır (BL-598 davranışı korunur).
2. Eski kayıt aktarımı başlangıçta servisi durdurmaz; tamamlanana kadar yalnız şirket arama / doğrulama uçları kodlu 503 verir; aktarılmamış veriyle hiçbir şirket arama yanıtı verilmez. Diğer uçlar etkilenmez.
3. Aktarım başarısız olursa yeniden dener; başarı ve başarısızlık günlüğe ve sayaca yazılır.
4. Paket §22.3.1 B.1, ilgili AC'ler ve sabotajlar buna göre değişir; Bl598 testleri değiştirilmeden geçer. 2026-12-02 biçim düzeltmesi (b827c47a) ile birlikte tek revizyon olarak Beste'nin onayına gider.

Ayrıntılı tasarım (kapının hangi uçları kapsadığı, yeniden deneme aralığı, kod adı, çoklu kopya) paket yazarının ve bağımsız incelemenin işidir; sahibin kararı yön kararıdır.
