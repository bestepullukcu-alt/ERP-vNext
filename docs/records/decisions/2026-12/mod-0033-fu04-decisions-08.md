# MOD-0033-FU04 — sahip kararları 08 (K-3 kapanışı ve DL-1 işçi başlangıcı)

Bu bir ek kayıttır. 01…07 numaralı kayıtlar değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:**
  - Auth sahibinin sözü bu sohbette sahip tarafından doğrudan yazıldı (2026-12-14).
  - Beste'nin sözünü CT · Destek ve koordinasyon sohbeti tırnak içinde aktardı (2026-12-10).
- **Onay kuralı:** Kayıt 07'ye göre K-3'ü Auth sahibi ile Beste kapatır; MVP-6 sahibinin sözü gerekmez.
- **Paket sürümü:** rev 3.2, sha256 `b9612b355daa83d78192bc73206ed6fc0c430663e40cdb5538a16dd386a0e7a6` (main'de onaylı, approvals.tsv:157).

## Karar

| # | Karar | Söz | Nerede | Zaman |
|---|---|---|---|---|
| 6 | **K-3 kapandı:** SupplyChain'in ikinci servis kimliğinin istemci kodu `svc-supplychain-supplier-eligibility`'dir. DL-1'de bu kod yalnız testlerde kullanılır. | Beste: «Evet; "svc-supplychain-supplier-eligibility" olsun.» | CT · Destek sohbeti, aktarılan | 2026-12-10 |
| 6 | (aynı karar, Auth sahibi) | Auth sahibi: «Evet, başlasın» | bu sohbet, doğrudan | 2026-12-14 |
| 7 | DL-1 kod işçisi, prompt kapısı temiz çıkınca ve makine yükü eşiğin (12) altındayken başlar. | «Evet, başlasın» | bu sohbet, doğrudan | 2026-12-14 |

## Soru nasıl soruldu

- **Beste'ye (CT · Destek üzerinden):** "Tedarik Zinciri servisinin bu okumada kullanacağı istemci kodu
  "svc-supplychain-supplier-eligibility" olsun mu?"
- **Auth sahibine (bu sohbette):** "İstemci kodu svc-supplychain-supplier-eligibility olsun ve FU04 işçisi kapıdan sonra
  başlasın mı?"
  - Seçenekler: "Evet, başlasın" / "Yalnız kodu onayla".
  - Seçilen: "Evet, başlasın".
  - Bu cevap hem K-3'ü hem 7 numaralı kararı kapsar.

## Sınırlar

- Paket metni donuktur. Open Decisions tablosundaki K-3 satırı açık görünür; bu kayıt onun yerine geçer.
- K-9 (DL-2 zamanı) ve öteki açık kararlar değişmez.
- Bu kayıt push, PR, birleştirme ya da onay satırı izni değildir. Bunlar ayrıca sorulur.

Bu kayıt commit'ten sonra değiştirilmez.
