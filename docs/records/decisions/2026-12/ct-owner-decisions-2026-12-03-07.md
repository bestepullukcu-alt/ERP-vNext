# CT sahip kararları — 2026-12-03 (07) (Beste) — MVP-6/MVP-4 sıradaki işler, WP-0186-DL6 §2, D-15 / D-17 taslakları

- **Tarih:** 2026-12-03. **Karar veren:** Beste, sohbette: "1 önerin gibi 2 evet mod 147 ne D-15 ve D-17 uygun 5 arkasına". Bu kayıt kod izni değildir; kod yalnız onaylı paket ve iş notu kapsamında, kod kuyruğunda sırası gelince başlar.
- **Kaynak:** CT salt-okunur keşfi 2026-12-03 (origin/main `9ecce653c`): MOD-0186 r12 (`approvals.tsv:114`), MOD-0191 r7 (`:116`), MOD-0188 r4 (`:123`), MOD-0185 r2 (`:121`), MOD-0147 (`:25`), MOD-0023-FU05 r6c (`:149`); `docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md` (D-15 = K-043 MOD-0185, D-17 = K-168…K-170 MOD-0147, D-27 = MOD-0023-FU05).

| # | Konu | Karar |
|---|---|---|
| LL-1 (WP-0186-DL6 §2 madde 1) | SHIPMENT-BUNDLE 3.6.0 yamasının uygulanma zamanı | **CT önerisi kabul:** yama DL-6'nın servis değişikliğiyle **aynı commit'te** uygulanır (MOD-0183 DL-8 deseni). |
| LL-2 (WP-0186-DL6 §2 madde 2) | DocsPathGuard 3.6.0 yeniden sabitlemesi | **Evet:** geliştirici `docs-path-authority.json`'a dokunmaz; DL-6 commit'inden sonra 1 beklenen kırmızı (`DocsPathGuardTests`, adıyla rapora); CT hemen ardından aynı hatta ayrı commit'le sahip kaydını ve authority satırını yazar. Taslak `docs/records/decisions/2026-11/mod0186-docs-path-shipment-bundle-360-repin-owner-decision-01-DRAFT.md` bu kararla kesinleşir. Kırmızı pencere `main`'e çıkmaz. |
| LL-3 | D-15 (MOD-0185 yük planı geçiş ekranı) ve D-17 (MOD-0147 tedarikçi karnesi ekranı) | **Uygun:** CT sahip kararı taslaklarını hazırlar; Beste onaylar. Paket revizyonu (MOD-0185 r3, MOD-0147 yeni revizyon) karar onaylandıktan sonra; her biri bağımsız inceleme ve Ali (GMG-ERP) onay satırı ister. |
| LL-4 | Yeni kod işlerinin sırası | **Arkasına:** MOD-0186 DL-6 → MOD-0191 DL-2 → MOD-0188 DL-3 → MOD-0189 DL-2 → MOD-0023-FU05 DL-1 → MOD-0187 + MOD-0185 DL-2 (tek PR, §31.2), bekleyen **hat birleştirmesi** ve **MOD-0182 DL-4 FIX-01**'den sonra gelir. Belge işleri paralel ilerler. |
| LL-5 | MOD-0147 sahipliği | **Açık:** künyede modül sahibi Natig (ready-for-dev 2026-10-27); MOD-0148 gibi merkeze alındığına dair kayıt yok. Beste'ye soruldu; cevap gelene kadar D-17 yalnız taslak. |
| LL-6 | Strix (açık kaynak YZ sızma testi aracı) | **Kural:** yalnız ayrık test ortamında ve yönetim kararıyla kullanılır; canlı sisteme ve paylaşılan dev veritabanına (Mongo) karşı çalıştırılmaz. Kurulum ayrı onayla; bu makinede ön koşullar (Docker, pipx, YZ sağlayıcı anahtarı) yok. |
