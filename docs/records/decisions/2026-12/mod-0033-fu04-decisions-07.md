# MOD-0033-FU04 — sahip kararları 07 (K-3 onaylayanı)

Bu bir ek kayıttır. 01…06 numaralı kayıtlar değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahip bu sözü bu sohbette doğrudan yazmadı. CT · Destek ve koordinasyon sohbeti sözü tırnak içinde aktardı (2026-12-10).
- **Kişi adı:** Sahip = MOD-0033 adına Auth sahibi (K-6, kayıt 02; onaylayıcı listesinde GMG-ERP). Adlar, sahibin sözünde geçtiği için
  yazılır: MVP-6 sahibi (Natig) ve merkez (Beste).
- **Paket sürümü:** rev 3.2, sha256 `b9612b355daa83d78192bc73206ed6fc0c430663e40cdb5538a16dd386a0e7a6` (main'de onaylı, approvals.tsv:157).

## Karar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| 5 | K-3 (SupplyChain'in ikinci kimliğinin istemci kodu; paket önerisi `svc-supplychain-supplier-eligibility`) için paketin istediği "MVP-6 sahibi" sözü yerine **Beste'nin sözü yeterlidir**. K-3'ü Auth sahibi ile Beste kapatır. | «Onay için Natig'i kaldır. Sadece Beste'nin onayıyla geçsin. Bu şu aşamada gerek yok.» · «FU04 istemci kodu» | CT · Destek sohbeti, aktarılan | 2026-12-10 |

## Soru nasıl soruldu

- **Soru:** "Natig Bey hangi onaydan çıksın?" — cevap «FU04 istemci kodu». Bu cevap, sahibin önceki sözünün kapsamını yalnız K-3'e
  sınırlar.

## Sınırlar

- Kapsam yalnız K-3'tür. K-9 (DL-2 zamanı, "Auth sahibi + MOD-0140 sahibi + MVP-6 sahibi") ve öteki onay kuralları değişmez.
- Bu kayıt K-3'ü kapatmaz: istemci kodu Beste'nin sözü (CT · Destek aktarır) ve Auth sahibinin sözüyle ayrı bir kayıtta kapanır.
- Paket metni donuktur; Open Decisions tablosundaki K-3 satırı ("Auth owner + MVP-6 owner") değişmez, bu kayıt onun yerine geçer.
- Bu kayıt işçi başlatma, push, PR ya da birleştirme izni değildir.

Bu kayıt commit'ten sonra değiştirilmez.
