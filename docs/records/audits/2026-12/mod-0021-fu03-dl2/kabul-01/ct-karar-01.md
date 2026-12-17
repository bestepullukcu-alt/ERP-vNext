# CT teknik kararları 01 — AUDIT-FU03-DL2 kabulü (2026-12-14)

Kaynak: `dogrulama-01.md` (commit `e393400f2`), iki "orta" bulgu. `dogrulama-01.md` commit edildiği için değiştirilmez; kararlar
bu ayrı kayda yazılır ve doğrulama kaydının eki sayılır. Karar veren: CT · Destek (CT teknik kararı, 2026-12-14), CT · Denetim
(MOD-0021 oturumu) tarafından kayda geçirildi. Bunlar sahip (audit-owner) kararı değildir.

## Karar 1 — DeclareNoChange + EnlistAsync aynı komutta: Failed satırı (DL-3)

- **Bulgu:** aynı komutta `DeclareNoChange` ve `EnlistAsync` çağrılınca iş işlemi commit olmuş olabilir. DL-2 koşucusu katılmış
  satırı `Abandoned` yapar ve `CentralAuditDeclarationInvalid` atar, red satırı yazmaz. Commit olmuş bir GxP değişikliğinin merkezde
  izi kalmaz. "Katılmadan başarı" yolu (AC-39 olgu 1) ise işlem dışı `Failed` (`not-enlisted`) satırı yazar; iki yol tutarsız.
- **Karar:** DL-3'te bu yol da işlem dışı, yeni EventId'li, `PendingV2` durumlu bir `Failed` satırı yazar. Neden kodu kütüphane
  kodudur, katalogdan muaftır. İstisna ve "başarı dönmez" davranışı aynı kalır.
- **Uygulama:** DL-3 prompt'unda açık bir AC olarak yazılır: adı verilen gerçek-Mongo testi, iş verisinin son hâline de bakar.
  Sabotaj: satır yazımı kaldırılır → kırmızı. DL-3 kabul listesinde ayrı satır olur. DL-2 testindeki zayıflık da orada kapanır:
  bugünkü olgu satır yokken de geçiyor.
- **DL-2 kabulüne etkisi:** engel değil. Paket bu durum için yalnız "başarı dönmez" der (§8 :244); DL-2 bunu sağlıyor.

## Karar 2 — AC-41 okuma olgusu DL-4'e bağlanır

- **Bulgu:** AC-41 (`Same_event_id_sent_twice_leaves_one_central_record`) okuma satırı (işlem `Read`) olgusunu da ister. Paketin
  Teslim dilimleri tablosunda AC-41 yalnız DL-2 satırında var, DL-4 satırında yok. `AuditOperation.Read` DL-4 ile gelir, bu yüzden
  olgu DL-2'de ölçülemez ve şu an hiçbir dilime bağlı değil.
- **Karar:** AC-41'in okuma olgusu DL-4'e bağlanır.
- **Uygulama:** DL-4 prompt'unda ve kabul listesinde AC-41 (okuma olgusu) açık satır olarak yazılır: Platform gerçek-Mongo testi,
  ardışık ve eşzamanlı. Sabotaj: tekilleştirme anahtarı her seferinde yeni değer → kırmızı. DL-2 kabul listesindeki AC-41 satırı
  yalnız red olgularını kapatır (LISTE-01, "geçti", okuma olgusu açık kalem).
- **Paket notu:** paketin Teslim dilimleri tablosu bu bağı göstermiyor. Paket değişikliği HIGH yeniden onay ister. Bu kayıt paketi
  değiştirmez; bağ prompt ve kabul kayıtlarıyla izlenir.

## Hâlâ açık (bu kayıt kapatmaz)

- **§18 çalıştırılmış kanıt (E4):** dev ortamında örnek host ile bir `Failed` kaydı. A/B seçimi audit-owner'da (CT · Destek
  soruyor). Cevap gelene kadar KABUL yazılmaz, örnek host koşusu yapılmaz.
- **Sahip sorusu:** kiracı kapsamı çözülmemiş düzenlenmiş komut bugünkü gibi çalışır ve yalnız loglanır (paket :372). Kapalı-başarısız
  olsun mu? Karar audit-owner'ın.

Bu kayıt commit'ten sonra değiştirilmez.
