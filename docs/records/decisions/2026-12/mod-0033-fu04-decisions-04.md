# MOD-0033-FU04 — sahip kararları 04 (onay)

Bu bir ek kayıttır. Kayıt 01, 02 ve 03 değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahip bu sözü bu sohbette doğrudan yazmadı. CT · Destek ve koordinasyon sohbeti sözü tırnak içinde aktardı (2026-12-03).
- **Kişi adı:** Yazılmaz. Onaylayan, MOD-0033 adına Auth sahibidir (K-6, kayıt 02); onaylayıcı listesinde GMG-ERP.
- **Paket sürümü:** rev 3.1, sha256 `d04048dc39270f47c54777eb5e532f57d1525f5b209e6ac2d914fe37df319758` (commit `0ab8b38dc`).
- **Son inceleme:** `docs/records/reviews/MOD-0033-FU04/2026-12-03-d04048dc.md`, sonuç UYGUN.

## Karar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| 2 | MOD-0033-FU04 rev 3.1 (sha256 `d04048dc…`) aşağıdaki sekiz kabul koşuluyla onaylanır. Paket donuktur. | «Onayla» | CT · Destek sohbeti, aktarılan | 2026-12-03 |

## Soru nasıl soruldu

- **Soru:** "Tedarikçi uygunluk paketi (MOD-0033-FU04, sha d04048dc) onaylansın mı?"

## Kabul koşulları (DL-1 kabul kaydında ölçülür; paket metni değişmez)

| # | Kaynak | Koşul |
|---|---|---|
| 1 | d5cb0823 F-3 | "Receiver side, measured" paragrafındaki "every scheme / twice" ifadesi `TrustedWorkflowDelegatedUser` için doğru değildir. Bu şemada red, `service_name` yüzünden değil, audience ya da imza yüzünden olur. |
| 2 | d5cb0823 F-4 | AC-1'de audience listesi de "+1, −0" ölçülür: hiçbir audience silinmez. |
| 3 | d5cb0823 F-5 | K-4 sıra kuralı yalnız FU04'ü bağlar; öteki altı paket için bildirimdir. MOD-0262-FU01'in Platform yarısı kodda ve AC-29'u bekliyor. |
| 4 | d5cb0823 F-6 | 403 istisnasının dayanağı `multi-tenancy.md:54` ve FU02 `:141` emsalidir. |
| 5 | d17ed3ed F-2 | K-1 kapanışının asıl gerekçesi kayıt 02 `:26`'dır. FU02 `:115` ve MOD-0140 `:463` destekleyici atıftır. |
| 6 | d17ed3ed F-3 | `pack_approval.py card` çıktısındaki "Repo Scope: (bölüm yok)" ve geçmiş satırı aracın davranışından gelir. Repo Scope `### DL-1` alt başlığındadır. |
| 7 | d04048dc F-1 | AC-15 (2) için ek olumsuz grep: SupplyChain'de `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`, `ValidAudience` ya da `JwtSettings:Audience` ile aynı satırda geçmez. |
| 8 | d04048dc F-2 | Rev 3 kapanış tablosundaki "SupplyChain `appsettings*.json`" geçmiştir. Geçerli küme `services/Diten.SupplyChainService/**`'dır. |

## K-7 ve künye durumu (CT ölçümü)

- **K-7:** Registry satırı `execution/registries/module-id-registry.md` dosyasına eklendi. Onay satırından önceki bir commit'tedir ve aynı PR ile main'e girer.
- **Künye:** Paketin künyesi `status: draft`. `pack_approval.py` (S-49, `:1511-1512`) bu sürüme yazılan onay satırı için uyarı verir: onay satırı kodu yetkilendirmez, prompt kapısı `ready-for-dev` ister. `status` değişikliği muaf değildir (`review_exempt`, `:1169-1172`); değişiklik yeni bir hash, dar bir inceleme ve yeni bir «onayla» ister. Nasıl ilerleneceği CT · Destek üzerinden sahibe soruldu. Bu kayıt yalnız verilen sözü ve kabul koşullarını tutar.

Bu kayıt commit'ten sonra değiştirilmez.
