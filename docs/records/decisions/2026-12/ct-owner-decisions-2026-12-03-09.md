# CT sahip kararları — 2026-12-03 (09) (Beste) — D-15, D-17, MOD-0140 sahipliği, hat birleştirmesi

- **Tarih:** 2026-12-03. **Karar veren:** Beste, sohbette: "D-15 b 2 istesin 3 geçmiş tarihi girilebilsin 4 evet Dl-3 biz geliştireceğiz MOD-0140 DL-4 … Bu da bizim Cihanın değil B olsun … Mockup ı sen oluştur Ali ve onaylasın hat birleştirme başla". Bu kayıt kod izni değildir; kod yalnız onaylı paket revizyonuyla ve LL-4 sırasıyla başlar.
- **Kaynak:** `mod0185-d15-load-plan-transition-ui-owner-decision-01-DRAFT.md` (S-1…S-8), `mod0147-d17-supplier-scorecard-ui-owner-decision-01-DRAFT.md` (Q-1…Q-9), `ct-owner-decisions-2026-12-03-07.md` (LL-3, LL-4), `-08.md` (MM-1).

| # | Konu | Karar |
|---|---|---|
| NN-1 (D-15 S-2) | MOD-0185 yük planı geçiş ekranı seçeneği | **B:** DL-2'den sonra ayrı DL-3, liste satır eylemi. Paket r3 bu kapsamla yazılır. |
| NN-2 (D-15 S-3) | İptal geçişi | **Ek onay penceresi ve zorunlu not istenir.** (Sözleşmede not isteğe bağlı; zorunluluk ekran + servis doğrulamasıyla r3'te tanımlanır — sözleşme etkisi r3'te ölçülür.) |
| NN-3 (D-15 S-4) | `occurredAt` | **Geçmiş tarih girilebilir.** Varsayılan "şimdi"; gelecek tarih ve alt sınır kuralı r3'te paket/sözleşme ile hizalanır. |
| NN-4 (D-15 S-5) | Geçiş yapan rolün referans okuma izinleri | **Evet:** rol `supplychain.carriers.read` ve `supplychain.shipments.read` alır (LIVE-185 referans okuması). Yeni anahtar uydurulmaz. |
| NN-5 (D-15 S-7) | DL-3'ü kim geliştirir | **Merkez (biz).** |
| NN-6 (D-17 Q-4, MOD-0140) | MOD-0140 sahipliği | **Bizde** (Cihan'ın değil). MOD-0140 DL-4 için XMC-001 sorusu gerekmez; DL-4 Ali'nin S-3 şablonunu bekler. |
| NN-7 (D-17 Q-2) | D-17 seçeneği | **B:** revizyon şimdi; kod enabling kapıları kapanınca (DL-3 etkinleştirme → DL-4 tam v1 ekranı). |
| NN-8 (D-17 Q-8) | Mockup ve BRIEF | **Evet; mockup'ı CT hazırlar**, mevcut BRIEF biçimiyle, revizyondan önce. |
| NN-9 (D-17 Q-7) | Yeni onay satırı | Yazan `bestepullukcu-alt`, **onaylayan Ali (GMG-ERP)**. |
| NN-10 | Hat birleştirmesi (MOD-0182 DL-4 `4b4704dd0`, MOD-0178-FU01 DL-3 B `d9d2f9494`, origin/main) | **Başla.** `dotnet watch` filosu kısa süre durdurulur; CT kontrolleri (tam takım, sabotaj kalıntısı yok) sonra `--no-ff` merge. |
