# MOD-0033-FU03 — sahip kararları 02

Bu bir ek kayıttır. 01 numaralı kayıt değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahibin bu sohbette doğrudan yazdığı sözdür.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi (Auth sahibi).

## Kararlar

| # | Karar | Söz | Nerede | Zaman |
|---|---|---|---|---|
| 3 | Paketin içeriği onaylandı. Sürüm `a97532d6f`, sha256 `db23d32bbcf3d1b77880316026ac2fe288fe7d72bc8b993884e51d34c3d4b686`. İkinci tur son bakışın sonucu UYGUN, engel yok (`reviews.tsv` satırı `7f22f553e`). İki DÜŞÜK bulgu kabulde kapanır. | «onayla» | CT · Auth sohbeti, doğrudan | 2026-11-30, 15:29 ölçümünden hemen önce |
| 4 | D-2 kapandı: sahip bu paketi MOD-0033 adına onaylar. Soru açıkça "MOD-0033 adına onaylıyor musunuz" diye soruldu. | Aynı söz | Aynı | Aynı |
| 5 | D-1 ve D-3 kapandı. Audience adı `TRUSTED_MDM_REFERENCE_CONSUMER`. İstemciler: `svc-manufacturing` / `Diten.Manufacturing`, `svc-supplychain` / `Diten.SupplyChain`, `svc-goal` / `Diten.GOAL`. MDM sahibinin FU08 onayı ayrıca gerekir; bu kayıt yalnız Auth tarafıdır. | Aynı söz | Aynı | Aynı |
| 6 | D-9 kapandı: hedef tarih 2026-12-03. | Aynı söz | Aynı | Aynı |

Soru metninde 4, 5 ve 6 numaralı maddeler onayın sonuçları olarak yazılmıştı. Sahip bunları görerek «onayla» dedi.

## Onay satırı neden bu sürüme yazılmıyor (ölçüm)

`python3 scripts/pack_approval.py check` bu sürüm için şu uyarıyı verdi (2026-11-30 15:29):

> UYARI (S-49): paket künyesi `status: draft` — onay satırı kodu yetkilendirmez; prompt kapısı `ready-for-dev` ister.

`prompt_gate.py` ve `ct_queue.py` onay durumunu `approvals.tsv`'den değil, paketin kendi künyesinden okur. Künyedeki `status` değişikliği de muafiyet listesinde değildir. Bu yüzden `draft` künyeli sürüme yazılan bir onay satırı, kodu hiçbir zaman yetkilendirmeyen ve silinemeyen bir satır olarak kalırdı. Aynı tuzak 2026-10-23'te MOD-0286'da ölçüldü.

## Sonraki adım

Üçüncü sürüm hazırlanır. Yalnız şu değişiklikler yapılır:
- künye `status: ready-for-dev`, `target: 2026-12-03`;
- başlıktaki taslak notu;
- D-1, D-2, D-3 ve D-9'un bu kayıtla kapandığı;
- hazırlık listesindeki ilgili kutular.

İçerik, kapsam, AC'ler ve dilimler değişmez. Yazmayan bir alt ajan iki sürüm arasındaki farka son bakış yapar. Onay satırı yalnız sahibin üçüncü sürüme verdiği «onayla» sözüyle yazılır.

Bu kayıt commit'ten sonra değiştirilmez.
