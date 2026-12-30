# MOD-0360-FU02 — sahip kararları 05 (DL-6 dosya izni; r14'ün yazan ve onaylayan hesapları)

Bu bir ek kayıttır. Kayıt 01, 02, 03 ve 04 değiştirilmez.

- **Kaynak:** CT (koordinasyon sohbeti).
- **Söz:** Sahip kararı CT sohbetinde verdi; CT içeriğini aktardı (2026-12-29). Söz bu kayıtta aynen alıntılanmaz.
- **Kişi adı:** Yazılmaz; sahip = iş sahibi, Platform / MVP-1 ve Web kabuğu adına (hesap bestepullukcu-alt). Bu kayıtta "Auth sahibi" =
  MOD-0360 sahibi (paket künyesi `owner`, hesap GMG-ERP).
- **Paket sürümü (karar anında):** izin (5) için r12, sha256 `d26c84e252e14c31266fa8a4d76a6081c33fb046dec6907489fcbfa7428a5121`; yazan /
  onaylayan kararı (6, 7) için r13, sha256 `a2e644b8b1f19f29ea91d3fc29a042a5eb758fe1e7310cfe657f1cf13e6f1df7`.
- **Neden soruldu:** r12, DL-6'nın iki Web dosyasında sahip iznini açık kapı olarak bıraktı (SQ-33). r8 ve sonrasını yazan hesap, r7.3'ü
  onaylayan hesaptır; yeni sürümü kimin onaylayacağı belirlenmeliydi (SQ-21).

## Karar

| # | Karar | Nerede | Zaman |
|---|---|---|---|
| 5 | DL-6 için `frontend/Diten.Web/Controllers/ESignatureController.cs` ve `frontend/Diten.Web/Program.cs` değişikliğine XMC-001 izni verildi; yalnız SQ-33'te anlatılan değişiklik, sınır AC-78. | CT sohbeti (aktarılan) | 2026-12-29 |
| 6 | Bu sürümü Auth sahibi (GMG-ERP) onaylar; r8…r14 farkını yazan hesap bestepullukcu-alt'tır. | CT sohbeti (aktarılan) | 2026-12-29 |
| 7 | Yorum: `execution/approvals/POLICY-START.md:12-13`'teki "paketi yazan kişi olmayan biri" cümlesi bu pakette bölüm bölüm okunur (aşağıda). | CT sohbeti (aktarılan) | 2026-12-29 |

## Yazan ve onaylayan (olgu)

- r1…r7.3 metnini GMG-ERP yazdı, bestepullukcu-alt onayladı (r7.3 onay satırı 63abf0c2, `execution/approvals/approvals.tsv:197`).
- r8…r14 farkını bestepullukcu-alt yazdı; onayı GMG-ERP verir. Onay satırı bu kayıt yazılırken yoktur.
- Yorumun sonucu: her bölümü, onu yazmayan taraf onaylamış olur. Bu, iş sahibinin yorumudur; kuralın metni değişmez ve başka pakete
  taşınmaz.

## Sınırlar

- Bu karar paket onayı değildir; onay ayrı satırla (CT-APR-01) ve onaylayanın kendi sözüyle verilir.
- Birleştirme ve canlıya çıkış izni değildir.
- İzin iki dosyayla ve anlatılan değişiklikle sınırlıdır; genişleme yeni izin ister.
