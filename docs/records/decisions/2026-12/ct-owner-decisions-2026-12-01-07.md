# CT sahip kararları — 2026-12-01 (7) (Beste)

- **Tarih:** 2026-12-01. **Karar veren:** Beste, sohbette: "Önerin gibi" (yedi soru birlikte). Bu kayıt kod izni değildir.
- **Kaynak:** MOD-0141 Rev 4, MOD-0142 Rev 6, MOD-0143 Rev 5, MOD-0144 Rev 6, MOD-0145 Rev 6 taslaklarının açık soruları (`4ad0af9e1`) ve bağımsız incelemeleri (`docs/records/reviews/MOD-014x/2026-12-01-{5cf0b22b,25af13a5,eaaf568b,73de80d2,d2679bd9}.md`).

| # | Paket | Konu | Karar |
|---|---|---|---|
| H-1 | MOD-0141 | Sipariş kapatma / iptal / ret izinleri (`close`, `cancel`, `reject`) | **Satın Alma Yöneticisi** rolü (`approve` izni taşıyan rol); Auth rol şablonu Ali'nin işi, bilgi verilir. |
| H-2 | MOD-0141 | Reddedilen siparişin durumu | Ayrı `Rejected` durumu açılmaz; **`Cancelled`** + ret gerekçesi ve karar izi. |
| H-3 | MOD-0143, MOD-0141 | Kimin kaydettiği bilinmeyen eski kayıtlar | Eski faturalar (`CapturedBy` boş): istisna **serbestçe çözülebilir**, sayısı DL-7 başında raporlanır. Eski taslak siparişler (`CreatedBy` boş): onay ve ret **409**; taslak silinip yeniden açılır. |
| H-4 | MOD-0141 | K-160 kapısı ("Revizyon 3 onaylanana kadar açılmaz", 2026-12-01 (1) §1) | Kapı kalkar: **Revizyon 4, Revizyon 3'ün yerine geçer**; D-01 ve K-160 dahil tek onayla gider. |
| H-5 | MOD-0143 (MOD-0141) | Kapatılmış, iptal ya da reddedilmiş siparişe fatura | Fatura yakalama ve eşleştirme **reddedilir (422)**; mal kabulle tutarlı. |
| H-6 | MOD-0141 (MOD-0142) | Siparişin iptali ile süren mal kabul yarışı | Siparişte süren (taslak / InProgress) ya da tamamlanmış mal kabul varsa **iptal reddedilir (409)**. |
| H-7 | MOD-0145 | Teklif puanının eşzamanlı ya da eski anahtarla üstüne yazılması | Teklife **sürüm koşulu** eklenir; ikinci yazan "kayıt değişti, yenileyin" (409) alır. |

Revizyon 3 incelemelerinin (MOD-0141 f4274982 F-1…F-8, MOD-0145 61c3af98 F-2…F-7) açık bulguları bir sonraki turda en az inceleme önerisi kadar kapatılır (CT uygulaması).
