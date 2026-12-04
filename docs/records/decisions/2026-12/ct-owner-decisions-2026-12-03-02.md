# CT sahip kararları — 2026-12-03 (02) (Beste) — MOD-0192 r2 açık kararları (D-18, D-19)

- **Tarih:** 2026-12-03. **Karar veren:** Beste, sohbette: "Evet" (13 karar için CT önerileri, "önerin gibi"). Bu kayıt kod izni değildir.
- **Kaynak:** `execution/domains/supply-chain-execution/module-packs/MOD-0192-capacity-planning.md` r2 (commit `c4faf5957`, LF sha256 `daea869d…`), §25 (D-18), §26 (D-19).

| # | Konu | Karar |
|---|---|---|
| JJ-1 (D18-1) | Talep planına bağlanma biçimi | S&OP ile aynı: `demandPlanId` = `revisionId`, `demandPlanVersion` = `contentVersion`, özet önekli metin. |
| JJ-2 (D18-2) | `demand.plans.consume` kime | `.create` ve `.evaluate` tutan rollere; yalnız `.read` tutana verilmez. Rol ataması Auth'ta (Ali, XMC-001). |
| JJ-3 (D18-3) | Talep revizyonu `Superseded` | Eski değerlendirmeler geçerli kalır; yeni değerlendirme açık bir kodla reddedilir; planlamacı yeni plan açar. Ret kodu ortak sözleşme sürümü ister. |
| JJ-4 (D18-4) | Talep revizyonu `Invalidated` | Plan "kaynağı geçersiz" işaretlenir, hiçbir şey silinmez, yeni değerlendirme reddedilir (MOD-0190 O-1'in bu paketteki cevabı). |
| JJ-5 (D18-5) | DL-3 tek başına yayına | Hayır; DL-3 ve DL-4 birlikte yayına çıkar. |
| JJ-6 (D19-1) | Talep miktarlarının okunması | Değerlendirmeyi gönderen kullanıcının yetkisiyle gönderim anında; yalnız türetilmiş yük saklanır. |
| JJ-7 (D19-2) | Kapasite dönemi | Demand v2'nin haftası. |
| JJ-8 (D19-3) | Katsayı birimi | SKU başına. |
| JJ-9 (D19-4) | Depolar arası toplama | Evet, aynı kaynakta toplanır. |
| JJ-10 (D19-5) | `Missing` / `Unknown` talep satırı | Sıfır sayılmaz; değerlendirme açılmaz ya da `Failed` biter. Katsayısı olmayan SKU o kaynağı yüklemez. |
| JJ-11 (D19-6) | DL-4'te `Finite` isteği | Açık bir kodla reddedilir. |
| JJ-12 (D19-7) | Kaynak / kapasite / katsayı uçlarının sözleşmesi | Ayrı, MOD-0192'ye ait sözleşme; SANDOP-CAPACITY'ye eklenmez. |
| JJ-13 (D19-8) | Senaryo düzeltmesi kapasiteye | Evet, uygulanır. Bağlı soru (`constraintRefs` kullanılmazsa §22 Q292 kapısının SUPPLY-CONSTRAINTS koşulu düşer mi) paket revizyonunda CT ölçümüyle yazılır; sahip kararı gerekirse ayrıca sorulur. |
