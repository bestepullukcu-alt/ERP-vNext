# WP-0190-SIGNOFF-SOD-01 — S&OP imzalarında rol yetkisi, görev ayrılığı ve plan durumu

> **TASLAK — başlama kapısı KAPALI.** Önce MOD-0190 paket revizyonu (r7), bağımsız inceleme ve onay satırı gerekir.
> Kod, commit ya da dağıtım izni değildir. Yeni MOD kimliği açılmadı.

## 1. Künye

| Alan | Değer |
|---|---|
| Modül | MOD-0190 S&OP Workflow & Sign-offs (MVP-6), `Diten.SupplyChainService` |
| Kaynak | Süreç fark analizi K-217, K-218, K-219 (BLK-07 P-11); sahip kararı `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-01.md` §5 |
| Ölçüm tabanı | hat dalı `352369f35`; kod okundu, build ve test koşulmadı |
| Durum | **draft** |

## 2. Ölçüm (koddan)

1. İmza rolü istek gövdesindeki `role` alanından gelir; kişinin o role sahip olduğu denetlenmez. Tek izin `supplychain.sandop-plans.sign-off.record` (paket satır 80).
2. Mükerrer kontrolü `(TenantId, LegalEntityId, SnapshotId, Role)` üzerinedir (paket satır 110; `SandopRepository.cs:72-74`); kişiye bakılmaz. İzni olan tek kişi beş rolün hepsini imzalayabilir.
3. İmza yalnız kayıt ekler (`SandopRepository.cs:75-76`); plan `InReview` kalır. Pakette `Approved` / `Rejected` durumları var (satır 93) ama bunlara geçiren kural yok.

Bu bir kod hatası değil, paket boşluğudur: kod paketi izliyor.

## 3. Revizyon r7 taslak kuralları

| # | Kural | Not |
|---|---|---|
| R-1 | Rol başına izin anahtarı: `supplychain.sandop-plans.sign-off.{demand-planning,supply-planning,finance,operations,executive}` (CT önerisi; ad `permission-key-standard` ile teyit edilir) | Mevcut `.sign-off.record` ya kaldırılır ya da beşini kapsayan geçiş anahtarı olur — r7'de karar |
| R-2 | İzni olmayan rol adına imza → **403**; hata sırası 403 → 404 → 409 → 422 | |
| R-3 | Aynı kişi aynı anlık görüntüde ikinci bir rol imzalarsa → **409** `SIGN_OFF_SAME_ACTOR` (CT önerisi); dizin `(TenantId, LegalEntityId, SnapshotId, DecidedBy)` | Kiracı yöneticisi için istisna yok (V-4 ilkesi) |
| R-4 | Plan durumu (S-D3, **açık**): beş rol Approved → `Approved`; ilk Rejected → `Rejected`; aynı işlemde durum + denetim + olay | Beste onayı bekliyor |
| R-5 | Yeni izin fiilleri rol köprüsünü ister (`_IndexL10n`, RoleAssignmentsIndex 7 resx, `perm-label.js`) | Auth / Platform dosyası değişirse XMC-001: önce sor |
| R-6 | 7 dilde kullanıcı metni (403, 409 `SIGN_OFF_SAME_ACTOR`) | |

## 4. Kabul (taslak)

- Sabotaj: rol izni denetimi kaldırılırsa R-2 testi kırmızı; kişi dizini kaldırılırsa R-3 testi kırmızı.
- Gerçek Mongo; kiracılar arası 404; idempotent tekrar ikinci imza yazmaz.
- SANDOP-CAPACITY sözleşmesine dokunuluyorsa eklemeli sürüm, sözleşme sahibi onayı.

## 5. Açık

- S-D3 (Beste).
- R-1 anahtar adları ve rol köprüsü dosyaları Ali'nin alanına giriyor mu (XMC-001).
