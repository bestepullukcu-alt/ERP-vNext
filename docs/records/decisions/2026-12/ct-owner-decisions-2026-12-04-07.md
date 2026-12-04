# CT sahip kararları — 2026-12-04 (07) (Beste + CT) — MOD-0147 O-147-16 / O-147-17; MOD-0191 DL-1 test boşlukları

- **Tarih:** 2026-12-04. **Karar veren:** XX-1 ve XX-3 Beste, sohbette seçenekli yanıtla (AskUserQuestion); XX-2 CT (WW-8: satın alma sözleşmesinin tek yazıcısı merkez CT). Bu kayıt kod izni değildir.
- **Kaynak:** `execution/domains/supply-chain-execution/module-packs/MOD-0147-supplier-performance-risk.md` D-17b (LF sha256 `53e0cfdc…`, commit `f565cb5fa`) §22.5, §22.11; MOD-0191 DL-2 teslim raporu (dal `feature/scp/mod-0191-dl2-activation-migration`, `8c3717457`, `4eb67cd8d`); `ct-owner-decisions-2026-12-03-11.md` PP-1.

| # | Konu | Karar |
|---|---|---|
| XX-1 (O-147-17; WW-5'i daraltır) | `mdm.legal-entities.read` olmayan okuyucu | **Tek açıklama, liste boş.** Kullanıcı sayfada bir kez "şirket bilgisi için izniniz yok" açıklamasını görür; liste gösterilmez. DL-1'in §0.5 3b güvenlik kuralı (kullanıcı kimliğiyle şirket doğrulaması, `SupplierPerformanceContextMiddleware.cs:94-97`) değişmez. WW-5'in "liste çalışır" kısmı bu kararla düşer. |
| XX-2 (O-147-16, CT) | Sözleşme halefi ve E-6 ret kodu | `supplier-performance.openapi.yaml` halefi **1.1.0**, **küçük sürüm, gerekçeli istisna** (üretim istemcisi yok — `origin/main`'de Gateway rotası yok; TT-4 emsali). MOD-0148'in halefi önce `main`'e girerse bir sonraki boş küçük numara (TT-5 kuralı). Gelecek `submittedAt` reddi **422 `SUBMITTED_AT_IN_FUTURE`** kalır (servisin aşama düzeni ve 1.0.0'ın submit 422 bildirimi; ekran `details.code`'a göre dallanır). CT halefi dondururken tüketici yokluğunu yeniden ölçer. |
| XX-3 (MOD-0191 PP-1) | DL-1'in test boşlukları AC-S01, S02, S05, S06, S11 | **Ayrı küçük test işi** (yalnız test); DL-2 bu haliyle CT kabulüne gider. İş notunu CT yazar. |
