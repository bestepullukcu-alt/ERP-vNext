# MOD-0033-FU04 — sahip kararları 06 (DL-1 kod başlangıcı)

Bu bir ek kayıttır. 01…05 numaralı kayıtlar değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahip bu sözü bu sohbette doğrudan yazmadı. CT · Destek ve koordinasyon sohbeti sözü tırnak içinde aktardı (2026-12-10).
- **Kişi adı:** Yazılmaz; sahip = MOD-0033 adına Auth sahibi (K-6, kayıt 02; onaylayıcı listesinde GMG-ERP).
- **Paket sürümü:** rev 3.2, sha256 `b9612b355daa83d78192bc73206ed6fc0c430663e40cdb5538a16dd386a0e7a6` (main'de onaylı, approvals.tsv:157).

## Karar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| 4 | MOD-0033-FU04 DL-1 (Auth kapalı çift tablosuna `Diten.SupplyChain` × `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`) kod işi başlar: CT · Auth ölçer, iş paketi prompt'unu hazırlar, dağıtım kapısından geçirir, işçi oturumunu açar ve kabul eder. | «Evet, başlasın» | CT · Destek sohbeti, aktarılan | 2026-12-10 |

## Soru nasıl soruldu

- **Soru:** "Tedarikçi uygunluk servis kimliği (MOD-0033-FU04) kodu şimdi başlasın mı?"
- **Neden (aktarılan):** MOD-0148 (tedarikçi portalı) DL-1 bu işi bekliyor.

## Sınırlar

- Bu kayıt işçi başlatma, push, PR ya da main'e birleştirme izni değildir. İşçi oturumu sahibin bu sohbetteki kendi sözüyle başlar
  (FU32 DL-0 ve DL-6 (a)'daki gibi); push, PR ve birleştirme ayrı sözle olur.
- **K-3 açık:** SupplyChain'in ikinci kimliğinin istemci kodu (paket önerisi `svc-supplychain-supplier-eligibility`) Auth sahibi ve
  MVP-6 sahibinin kararıdır ve paket onu DL-1 kodundan önce ister (Open Decisions K-3). 2026-12-10'da main'de ve bütün dallarda
  kapanış kaydı bulunmadı; MVP-6 sahibinin sözü CT · Destek'ten istendi.
- DL-2 (pilot etkinleştirme) bu kararın kapsamında değildir (K-9, K-10 açık).
- Kayıt 04'ün sekiz ve kayıt 05'in üç kabul koşulu DL-1 kabul kaydında ölçülür.

Bu kayıt commit'ten sonra değiştirilmez.
