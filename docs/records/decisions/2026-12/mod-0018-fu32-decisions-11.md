# MOD-0018-FU32 — sahip kararları 11

Bu bir ek kayıttır. 01…10 numaralı kayıtlar değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahip sözünü bu sohbette doğrudan yazmadı. CT · Destek ve koordinasyon sohbeti sözü tırnak içinde aktardı (2026-12-03).
  Bu bir yayın sırası kararıdır; onay değildir.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi.

## Kararlar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| 13 | #476 (CRM `crm.account-ship-to.read`, `170cc09a2`) canlıya çıkmadan önce FU32 rev 4'ün Viewer dışlaması beklenir. #476, bu dışlama main'e girene kadar canlıya çıkmaz. Viewer dışlaması rev 4'ün ilk dilimi olarak kalır. | «Evet, beklesin» | CT · Destek sohbeti, aktarılan | 2026-12-03 |

## Soru nasıl soruldu

Soru şuydu: "#476 canlıya çıkmadan önce Viewer dışlaması beklensin mi?" Neden sorulduğu kayıt 10'un ölçüm bölümündedir:
bugünkü kodla anahtar, CRM hak eşitlemesi ve yeni kiracı şablonu yoluyla Viewer'a gider.

## Sonuç

- Canlıda #476'dan kaynaklanan Viewer satırı beklenmez. Bu, yayın bu karara uyduğu sürece geçerlidir.
- Var olan Viewer satırlarının geri alınması sorusu bu yüzden canlı için boş kalır. Dev ve test ortamları için ayrıca ölçülür.
- Yayını MVP-1 sahibi yapar. Bu kararı ona CT · Destek iletir.

Bu kayıt commit'ten sonra değiştirilmez.
