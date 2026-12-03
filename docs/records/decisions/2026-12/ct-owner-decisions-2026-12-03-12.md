# CT sahip kararları — 2026-12-03 (12) (Beste) — MOD-0188 DL-3 iş notu §4 kararları

- **Tarih:** 2026-12-03. **Karar veren:** Beste, sohbette: "1 Öneri gibi 2 öneri gibi 3 öneri gibi 4 öneri gibi". Bu kayıt kod izni değildir; kod LL-4 sırasıyla başlar.
- **Kaynak:** `execution/domains/supply-chain-execution/work-packs/WP-MOD0188-DL3-BOUND-RUN-PRODUCER-EVIDENCE.md` §4 (commit `d8b0e0ee2`); paket r4 (origin/main, LF sha `5619413d…`, `approvals.tsv:123`); r5e (CT dalı, `c72ac6e0…`, onay satırı yok); BB-7, DD-6, AA-12.

| # | Konu | Karar |
|---|---|---|
| QQ-1 (§4 Karar 1) | Bağlayıcı paket sürümü | **Kod r4 ile başlar** (başlama kapısı r4 sha + `approvals.tsv:123`); r5e'nin CT-APR-01 satırı DL-3'ün kabul / PR turunda alınır (BB-7 ile uyumlu). r5e onay satırı olmadan main'e girmez. |
| QQ-2 (§4 Karar 2) | Dal | **origin/main'den kısa dal** (AA-12 / P-5 deseni MVP-4'e uygulanır). Dal adı ve taban CT brifinde. |
| QQ-3 (§4 Karar 3) | Q-6 sayım ortamı | Geliştirici sayımı **kendi test veritabanında** yapar (27017 yasak); paylaşılan geliştirme verisiyle sayım **canlı tura** kalır. |
| QQ-4 (§4 Karar 4) | AC-D38 kanıt yolu | **Süreç içi HTTP host testiyle** kanıtlanır; Gateway kolu canlı tura kalır. Gerçek okuma yetki kaynağı (bugün üretimde "Unconfigured" → 503) **ayrı paket revizyonuyla** gelir; r4 inceleme F-1 bu kayda bağlanır. |
