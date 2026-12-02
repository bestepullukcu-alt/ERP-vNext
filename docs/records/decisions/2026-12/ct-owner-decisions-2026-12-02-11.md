# CT sahip kararları — 2026-12-02 (11) (Beste) — MOD-0190 r8 açık konuları

- **Tarih:** 2026-12-02. **Karar veren:** Beste, sohbette: "3 4 5 1 için biz belirleyip Aliye bilgi verelim 2 için de aynı şekilde". Beş konunun hepsini merkez belirler; Ali'ye soru değil bilgi gider. HH-1 ve HH-2'nin içeriği CT önerisidir; Beste kararı merkeze bıraktı. Bu kayıt kod izni değildir.
- **Kaynak:** `execution/domains/supply-chain-execution/module-packs/MOD-0190-sop-workflow-signoffs.md` r8 (404b82ff), §27.13 H-3, H-4, H-5, AK-4, AUD-R.
- **Sahiplik notu:** Platform ve ortak Web 2026-12-01'den beri merkezindir. Auth dosyaları (`DefaultRolePermissionTemplate.cs`, `BaselineGrantRetraction.cs`) Ali'nin servisindedir; HH-1 ve HH-2'yi uygulayan kod değişikliği XMC-001 kapsamındadır ve Ali'ye bilgi verilerek yapılır.

| # | Konu | Karar |
|---|---|---|
| HH-1 (H-3) | Hangi rol hangi imza iznini alır | Varsayılan rol şablonuna yeni platform rolü eklenmez. `SuperAdmin` hepsini alır (bugünkü gibi). Kiracı `Admin`'i beş rol anahtarını ve `.sign-off.record`'u modül yetkilendirmesiyle (entitlement) alır, bugünkü dört anahtarla aynı yol. `Viewer` hiçbir imza anahtarı almaz, yalnız `.read`. Rol başına imza (S-D1), kiracı yöneticisinin açtığı kiracı rollerine (ör. "Talep Planlama") yalnız o rolün anahtarı verilerek kurulur; bu rollere `.sign-off.record` verilmez. S-D2 (aynı kişi aynı anlık görüntüde tek rol) yönetici için de geçerlidir. |
| HH-2 (H-5) | Beş yeni anahtar G7 geri çekme listesine girsin mi | **Evet.** Beş rol anahtarı `BaselineGrantRetraction.cs` G7 listesine modülün öteki dört anahtarı gibi eklenir: varsayılan yönetici tabanıyla kendiliğinden gelmez, yalnız yetkilendirme ya da elle atama ile gelir. |
| HH-3 (H-4) | S&OP sağlık kontrolü | S&OP şema denetimi ayrı bir sağlık etiketiyle görünür; bugünkü `/health/central-audit` denetimine karışmaz. Tedarik zinciri servisinin `Program.cs` dosyası; merkez yapar. |
| HH-4 (AK-4) | Yedi dilde izin etiketleri | Beş `Perm.Entity.SANDOPPLANSSIGNOFF*` satırı `SharedResource.{en,tr,fr,es,zh,ar,ru}.resx`'e eklenir (yalnız ekleme); Governance köprüsü değişmez. |
| HH-5 (AUD-R) | Reddedilen imza denemelerinin merkezi kaydı | **Ertelendi.** Bütün modülleri etkileyen ayrı altyapı işi olarak düzeltme planına madde girer; DL-4'ü bekletmez. |
