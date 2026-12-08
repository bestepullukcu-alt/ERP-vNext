# CT sahip kararları — 2026-12-02 (10) (Beste) — MOD-0190 r7 incelemesi

- **Tarih:** 2026-12-02. **Karar veren:** Beste, sohbette: "önerin gibi" (AK-1, AK-5, AK-6 için CT önerileri). Bu kayıt kod izni değildir.
- **Kaynak:** inceleme `docs/records/reviews/MOD-0190/2026-12-02-c1fe1870.md` (KOŞULLU).

| # | Konu | Karar |
|---|---|---|
| GG-1 (AK-1) | Sözleşme sürümü | İmzalardan plan durumunun otomatik `Approved` / `Rejected` olması ek `sandop-capacity-semantics-v3.0.0.md:54`'ü değiştirir: **küçük sözleşme sürümü çıkar** (C-1), `SIGN_OFF_SAME_ACTOR` kodu bu sürüme girer. Pakette "sözleşme sürümü gerekmez" atfı kaldırılır (AA-11 bunu söylemiyordu). |
| GG-2 (AK-5) | Reddedilen planın tekillik anahtarı | `Rejected` plan, aynı ufuk ve aynı talep revizyonuyla yeni plan açılmasını **engellemez**; dizin değişikliği (göç) bu kararla onaylı. |
| GG-3 (AK-6) | Onayı tamamlayan anlık görüntü | Yalnız **güncel anlık görüntüdeki** beş imza sayılır; yeni anlık görüntü yakalanınca imzalar baştan toplanır. Ret de yalnız güncel anlık görüntüde planı reddeder. |
