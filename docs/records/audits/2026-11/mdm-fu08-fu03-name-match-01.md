# MOD-0290-FU08 ↔ MOD-0033-FU03 ad eşleşmesi (kule ölçümü)

tarih: 2026-11-30
ölçen: CT · Ürün ana verisi (mdm-ct-02)
dayanak: FU08 §7 D-1 "Ad sözleşmesi" ve §20 koşulu — FU03'ün onaylı sürümündeki adlarla alt küme tanımına göre eşleşme doğrulanmadan onay satırı yazılmaz.

## Ölçülen sürümler

- FU08: execution/domains/master-data-management/module-packs/MOD-0290-FU08-product-master-service-consumer-access.md, sha256 910a0f921328cdc22467f5e43c0051bc88221e16ca855720eb8774a09f05c491 (inceleme UYGUN, docs/records/reviews/MOD-0290-FU08/2026-11-30-910a0f92-son-bakis.md).
- FU03: execution/domains/platform-shared-services/module-packs/MOD-0033-FU03-service-identity-reference-read-audience.md @ commit 598c6e7fc (dal chore/ct/auth-ct-01), sha256 ad07e8202014b882fe32bbd339901b716e138bb946da818a722faa1198e71fb4 (`git show 598c6e7fc:<yol> | shasum -a 256` ile ölçüldü). Auth kulesinin bildirimi: onay satırı ebe0a7792 (dal onayı, --deferred; main'de değil), sahip «onayla» 2026-11-30 16:44, inceleme UYGUN.

## Sonuç

| Ad | FU08 §7 D-1 | FU03 onaylı sürüm | Eşleşme |
|---|---|---|---|
| Hedef kitle | `TRUSTED_MDM_REFERENCE_CONSUMER` | `TRUSTED_MDM_REFERENCE_CONSUMER` (23 geçiş) | birebir |
| İstemci 1 | `svc-manufacturing` → `Diten.Manufacturing` | aynı | birebir |
| İstemci 2 | `svc-supplychain` → `Diten.SupplyChain` | aynı | birebir |
| İstemci 3 | `svc-goal` → `Diten.GOAL` | aynı | birebir |
| Açık | `svc-procurement` → `Diten.Procurement` (AK-11, açık karar) | aynı ad, D-5 açık | iki tarafta da açık; izin listesine girmez |

FU08 izin listesi FU03 onaylı çiftlerinin birebir yazılmış alt kümesidir. Koşul karşılandı. Not: FU03'ün onay satırı henüz main'de değil (dal onayı); FU08 DL-1'in canlıya çıkışı FU03 DL-1'in Auth'ta dağıtılmasından sonradır (FU08 §23).
