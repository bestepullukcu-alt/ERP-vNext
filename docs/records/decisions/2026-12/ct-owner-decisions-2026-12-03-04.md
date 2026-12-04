# CT sahip kararları — 2026-12-03 (04) (Beste) — MOD-0192 r4 incelemesi F-2

- **Tarih:** 2026-12-03. **Karar veren:** Beste, sohbette: "Kaldırılsın". Bu kayıt kod izni değildir.
- **Kaynak:** `execution/domains/supply-chain-execution/module-packs/MOD-0192-capacity-planning.md` r4 (commit `c7d491304`, LF sha256 `f17bf6b1…`); bağımsız inceleme `docs/records/reviews/MOD-0192/2026-12-03-f17bf6b1.md` (UYGUN) F-2.
- **Soru:** KK-4 (a) sonrası DL-2 senaryo formundaki kısıt başvurusu alanı ne olsun? (a) ekrandan kaldırılsın; (b) kalsın, dolu satırda 422 gösterilsin. CT önerisi (a).

| # | Konu | Karar |
|---|---|---|
| KK-7 (r4 F-2) | DL-2 senaryo formundaki kısıt başvurusu tekrarlayıcısı | **(a) Kaldırılır.** Senaryo formu kısıt başvurusu girdisi göstermez; gönderilen gövdede `constraintRefs` her zaman boş dizidir. Kısıt sözleşmesi geldiğinde alan ayrı bir ekran revizyonuyla geri döner. Sahip: CT (paket revizyonu). |
