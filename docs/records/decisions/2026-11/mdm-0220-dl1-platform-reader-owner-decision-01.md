# MDM-0220-DL1 — Platform kısa kod okuyucusunun approvalStatus tepkisi için sahip kararı

tarih: 2026-11-19
karar veren: sahip, bu oturumda kendi tıklamasıyla (soru kartı)
kayıt eden: CT · Ürün ana verisi (mdm-ct-02)
dayanak: talimat incelemesi docs/records/reviews/MOD-0220/PROMPT-REVIEW-MDM-0220-DL1-v1.3.md, kritik bulgu

## Durum

MDM-0220-DL1 (MOD-0220 §22, sha256 1b1a0680…) şirket okuma yanıtına `approvalStatus` ekler. Ana daldan gelen MOD-0040-FU02 tüketicisi `services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/Mdm/MdmLegalEntityShortCodeReader.cs` bu alan varsa DRAFT / SUBMITTED / REJECTED için NotEligible döner; `AllocateRecordCodeHandler` 422 `LEGAL_ENTITY_NOT_ELIGIBLE` verir. Okuyucu birim ve pozisyon oluşturmada da kullanılır. `LegalEntity.ApprovalStatus` varsayılanı Draft. DL-1 canlıya çıkınca Active ama Approved olmayan şirketlerde bu işlemler reddedilir. Bu, sözleşmenin (RECORD-CODE-ALLOCATE §7, lookup-validation v1.1) istediği davranıştır; MOD-0040-FU02 paketi geçişi "MOD-0220 v1.1 ile aynı sürümde FU-RCS-15" diye bağlar. Okuyucu paket §22.4'ün okuma noktası envanterinde yoktu.

## Seçenekler

1. Aynı sürüm + önce ölç (önerilen)
2. Beste karar versin
3. İşi durdur

## Karar

"Aynı sürüm + önce ölç (Önerilen)".

## Sonuç

- Kod yazımı durmaz; işçi Platform'a dokunmaz (korunan yol).
- Canlıya çıkmadan önce her ortamda "Active ama Approved olmayan şirket" sayısı kiracı başına ölçülür; varsa önce onaylanır.
- MDM-0220-DL1, Beste'nin bu okuyucuyla ilgili işiyle (MOD-0040-FU02 FU-RCS-15) aynı sürümde canlıya çıkar.
- Talimat v1.4'te bu okuyucu AC-T4 "koşmadı — Platform sahibinin" listesine ve bu kayda bağlanır.
- Karar Beste'ye Destek üzerinden iletilir. Bu karar kod, commit, push ya da dağıtım izni değildir.
