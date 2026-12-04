# MOD-0033-FU04 — sahip kararları 03

Bu bir ek kayıttır. Kayıt 01 ve 02 değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahip bu sözü bu sohbette doğrudan yazmadı. CT · Destek ve koordinasyon sohbeti sözü tırnak içinde aktardı
  (2026-12-03). Bu bir kapsam kararıdır, onay değildir. Paket bağımsız incelemeden geçer ve sahibin kendi «onayla» sözünü ister.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 / Auth sahibi.
- **Paket sürümü:** rev 2 taslağı, sha256 `d5cb0823…` (commit `1315b3fbe`), onaysız. K-2 ve K-5 pakette `:595` ve `:598`.

## Kararlar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| K-2 | `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` audience'ını isteyebilecek servislerin listesinde yalnız `Diten.SupplyChain` bulunur. **Kapandı.** | «Evet, öyle olsun» | CT · Destek sohbeti, aktarılan | 2026-12-03 |
| K-5 | Treasury bu paketin kapsamı dışındadır. Gerekirse sonra, ayrı bir satırla eklenir. Bunun için yeni bir sahip sözü ve yeni bir paket revizyonu gerekir. **Kapandı.** | «Evet, öyle olsun» | CT · Destek sohbeti, aktarılan | 2026-12-03 |

## Soru nasıl soruldu

- **Soru:** "Tedarikçi uygunluk izni şimdilik yalnız tedarik zinciri servisine verilsin, Treasury sonra mı?"
- **Not:** Soruda "izin" denen şey servis audience'ıdır, RBAC izin anahtarı değildir (kayıt 02, K-1 (ii)). İki K satırı tek
  soruyla soruldu; yanıt ikisini birlikte kapatır.

## Açık kalanlar

- **K-3 ve K-9:** sonra sorulur.
- **K-7:** CT işidir.
- **K-10:** DL-2'de sorulur.
- **Pakete yansıma:** K-2 ve K-5, kayıt 02'deki kapanışlarla birlikte rev 3'e işlenir.

Bu kayıt commit'ten sonra değiştirilmez.
