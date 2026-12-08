# CT sahip kararları — 2026-12-03 (03) (Beste) — MOD-0192 r3 açık kararları, MOD-0143 F-1, MOD-0180 canlı deneme

- **Tarih:** 2026-12-03. **Karar veren:** Beste, sohbette: "1. Onaylıyorum 2. Aç 3. Canlı denemeyi şuan için erteleyelim D19-9 a diğerleri öneri gibi". Bu kayıt kod izni değildir; KK-1 kod düzeltmesi onaylı paket MOD-0143 r8 DL-6 kapsamında yapılır.
- **Kaynaklar:** `execution/domains/supply-chain-execution/module-packs/MOD-0192-capacity-planning.md` r3 (commit `d37fbcc01`, LF sha256 `8adcc36e…`), §26.10; bağımsız inceleme `docs/records/reviews/MOD-0192/2026-12-03-8adcc36e.md` (UYGUN). MOD-0143 DL-6 dalı `feature/procurement/mod-0143-dl6-rematch` (`27d13f295`).

| # | Konu | Karar |
|---|---|---|
| KK-1 (MOD-0143 DL-6 F-1) | `ux_tenant_le_resolvekey` ve `ux_tenant_le_idempotencykey` açık `null` değerleri de dizinliyor; şirket başına anahtarsız yalnız bir istisna kalabiliyor | **Onaylandı.** İki benzersiz dizin `partialFilterExpression {$type:"string"}` ile yeniden kurulur; DL-6 PR'ına ayrı commit olarak eklenir. Host testlerindeki dizin düşürme kaldırılır; MongoWriteException → 409 eşlemesi bu hatayı gizlememelidir. |
| KK-2 (MOD-0143 DL-6) | Push ve PR | **Evet.** DL-6 dalı push edilir, PR açılır. |
| KK-3 (MOD-0180) | Yetkisiz kullanıcı canlı denemesi | **Şimdilik ertelendi.** Yeni tarih Beste verir. |
| KK-4 (MOD-0192 D19-9) | Kısıt sözleşmesi yokken senaryodaki `constraintRefs` | **(a).** Yalnız boş dizi kabul edilir; boş olmayan başvuru yayımlı 422 `INVALID_CONSTRAINT_REFERENCE` ile reddedilir. SUPPLY-CONSTRAINTS koşulu DL-3 / DL-4 alımından çıkar. Q292 kapı metninin ve ekteki "fixture tuple" ifadesinin güncellenmesi C-1 ortak sözleşme ek sürümüne girer (CT). |
| KK-5 (MOD-0192 D19-10) | Senaryo düzeltmesi bir haftanın kapasitesini eksiye düşürürse | **CT önerisi gibi:** değer olduğu gibi kullanılır. |
| KK-6 (MOD-0192 D19-11) | Bir kaynağın bir haftası için kapasite hiç girilmemişse | **CT önerisi gibi:** değerlendirme açılmaz; girilmemiş kapasite sıfır sayılmaz. Ret kodu C-1 ek sürümüne girer. |
