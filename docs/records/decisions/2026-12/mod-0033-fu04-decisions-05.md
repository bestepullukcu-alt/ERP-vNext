# MOD-0033-FU04 — sahip kararları 05 (rev 3.2 onayı)

Bu bir ek kayıttır. Kayıt 01…04 değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahip bu sözü bu sohbette doğrudan yazmadı. CT · Destek ve koordinasyon sohbeti sözü tırnak içinde aktardı (2026-12-03).
- **Kişi adı:** Yazılmaz. Onaylayan, MOD-0033 adına Auth sahibidir (K-6, kayıt 02); onaylayıcı listesinde GMG-ERP olarak geçer.
- **Paket sürümü:** rev 3.2, sha256 `b9612b355daa83d78192bc73206ed6fc0c430663e40cdb5538a16dd386a0e7a6` (commit `0738781f4`).
- **Son inceleme:** `docs/records/reviews/MOD-0033-FU04/2026-12-03-b9612b35.md`. Sonuç KOŞULLU; tek ÖNEMLİ bulgu (F-1) bu sözle kapanır.

## Karar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| 3 | MOD-0033-FU04 rev 3.2 (sha256 `b9612b35…`) onaylanır. Kayıt 04'teki sekiz kabul koşulu aynen geçerlidir. Bu sürümün bir onay satırı main'e girdikten sonra rev 3.1'e (sha `d04048dc…`) onay satırı yazılmaz. | «Onayla» | CT · Destek sohbeti, aktarılan | 2026-12-03 |

## Soru nasıl soruldu

- **Soru:** "Tedarikçi uygunluk paketinin düzeltilmiş sürümü (sha b9612b35) onaylansın mı?"
- **Sahibe söylenen:** İçerik ve sekiz kabul koşulu rev 3.1 ile aynıdır. Değişen tek alan durumdur; "koda hazır" olur.

## Onay notuna eklenenler (b9612b35 incelemesinin DÜŞÜK bulguları)

| # | Kaynak | Koşul |
|---|---|---|
| 9 | b9612b35 F-2 | Rev 3.2 notu, değişen yerleri eksik anlatıyor. Rev 3.2'de değişenler: H1 başlığı, banner'ın ilk üç cümlesi ve geçmiş satırları. İçerik değişmedi. |
| 10 | b9612b35 F-3 | Banner'daki "before that" ifadesi yalnız onay satırına bağlanıyor. Kodun öteki koşulları da geçerlidir: K-7 registry satırı ve FU03 DL-1'in main'de olması (K-4). |
| 11 | b9612b35 F-4 | Künyedeki `ready-for-dev` tek başına yetki değildir. Kod, bu sürümün CT-APR-01 satırı main'de olduğunda ve FU03 DL-1 main'e girdikten sonra yazılır. |

## Onay yolu

- **Satır:** `execution/approvals/approvals.tsv` dosyasına tek bir CT-APR-01 satırı eklenir. Satırı `pack_approval.py row` üretir. Yazan `bestepullukcu-alt`, onaylayan `GMG-ERP`.
- **Commit ve PR:** Satır commit'inin git yazarı Beste'dir; PR'ı da Beste açar. PR'ı GMG-ERP "Create a merge commit" ile birleştirir.
- **Önkoşul:** PR, bu sürümün paket dosyası, inceleme kaydı, bu kayıt ve K-7 registry satırı main'de olduktan sonra açılır. Bunlar CT dalının push'uyla gelir.

Bu kayıt commit'ten sonra değiştirilmez.
