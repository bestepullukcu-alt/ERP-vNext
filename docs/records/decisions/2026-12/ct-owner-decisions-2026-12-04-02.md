# CT sahip kararları — 2026-12-04 (02) (Beste) — MOD-0185 r3 açık soruları; MOD-0184 DL-3; filo taşıması

- **Tarih:** 2026-12-04. **Karar veren:** Beste, sohbette, CT'nin sorularına seçenekli yanıtlarla (AskUserQuestion). Bu kayıt kod izni değildir.
- **Kaynak:** `execution/domains/supply-chain-execution/module-packs/MOD-0185-routing-load-planning.md` r3 (LF sha256 `1feda2ad…`) §32.9 O-185-6…O-185-12; bağımsız inceleme `docs/records/reviews/MOD-0185/2026-12-04-1feda2ad.md` (KOŞULLU, F-1…F-8); `execution/domains/supply-chain-execution/module-packs/MOD-0184-carrier-management.md` §33 (DL-3, yalnız test).

| # | Konu | Karar |
|---|---|---|
| SS-1 (MOD-0185 O-185-7, inceleme F-1) | K-043 kapsamı | **Geçmiş de kapsamda.** DL-3 yalnız durum düğmeleri değil; bir yük planının durum geçmişi (kim, ne zaman, hangi durumdan hangisine) ve iptal notları ekranda görülür. Paketin varsayılanı ("yalnız düğmeler") değişti: **r4 gerekir.** |
| SS-2 (O-185-9, F-1) | `occurredAt` gelecek tarih | **Gelecek tarih yasak.** Geçmiş tarih serbest kalır (NN-3). Yayımlı Loads annex'i (`loads-semantics-v3.1.0.md:151`) gelecek tarihi yasaklamıyor: bu bir sözleşme / annex değişikliğidir ve P-5'e girer; sürüm sınıfı ve numarası MVP-6 CT'de (sözleşme tek yazarı, O-185-4 / O-185-5). r4'te yazılır. |
| SS-3 (O-185-10, F-1) | Zorunlu not tanımı | **Paket varsayılanı teyit edildi:** yalnız boşluktan oluşan not boş sayılır; ekran kaydetmez, servis 400 `INVALID_REQUEST` döner. |
| SS-4 (O-185-12, F-1) | Geçiş yapan rolün okuma izinleri | **İkisi birden.** Kiracı yöneticisinin iki okuma iznini (`supplychain.carriers.read`, `supplychain.shipments.read`) kendi rolüne elle ataması geçerli kalır; ayrıca modül için hazır bir **rol şablonu** eklenir. Şablon Auth değişikliğidir: XMC-001 gereği Auth sahibinin onayı alınmadan dokunulmaz (TBD: onaylayan). r4'te yazılır. |
| SS-5 (O-185-6, F-2) | r2 / r4 onay satırı ilişkisi | **Seçenek A:** tek onay. Ali'nin (GMG-ERP) onay satırı r4 baytlarına bağlanır ve DL-2 + DL-3'ü birlikte kapsar; satırın notu bunu açıkça yazar. r2'nin bekleyen satırı (`approvals.tsv:121`, `02ac2e24…`) bırakılır (append-only; silinmez). DL-2 de r4 onayını bekler. |
| SS-6 (O-185-8) | Bağımsız UI doğrulaması (§30.5, ROOT-UI-01) | **DL-3 kabulüyle kapanır**; ekran son haliyle bir kez doğrulanır. |
| SS-7 (O-185-11, F-3) | Yük planları listesinin veri modu | **Şimdi sayfalı (`data_mode: server`).** Liste sunucudan sayfa sayfa gelir. `queryLoads` bugün sayfalama taşımıyor: sözleşme ve servis değişir (P-5, MVP-6 CT), DL-3 büyür. r4'te kapsam ve dilim yeri yazılır. |
| SS-8 (MOD-0184 DL-3) | Test yeri ve iş notu | DL-3 testleri var olan `Carriers/` test klasörüne yazılır. CT, DL-3 iş notunu (WP) ve kuyruk satırını yazar; kod sırası değişmez (önce MOD-0186 DL-6). |
| SS-10 (SS-2, SS-7; O-185-4 / O-185-5) | Sözleşme değişikliğinin onayı | Beste: MVP-6 hattını merkez devraldı; sözleşme (`SHIPMENT-BUNDLE`, Loads annex) değişikliği ayrı bir MVP-6 CT onayına gitmez. P-5'in sürüm sınıfı, numarası ve yaması bu CT oturumunda belirlenir ve r4'e yazılır. |
| SS-11 (SS-4; XMC-001) | Rol şablonu için Auth onayı | Beste: Auth değişikliği için onay Ali'ye (GMG-ERP) yazılı metinle sorulur. Ali'nin yanıtı gelene kadar rol şablonu r4'te açık kapı olarak kalır; Auth'a dokunulmaz. |
| SS-9 (filo) | Ana checkout | Beste: "Şimdi taşı". Ana checkout hat dalı `9b57823f9` → **`ddf17b87a`** (MOD-0182 DL-4 FIX-01 birleştirmesi), 2026-12-04 09:40 ff-only; 12 pencere ayakta, `/platform/login` 200, `5067/health` 200. |

**Sonuç (MOD-0185):** SS-1, SS-2, SS-4 ve SS-7 paketin varsayılanlarını değiştirdiği için r3 onaylanmaz; **r4** yazılır ve dar bir bağımsız inceleme (CT-APR-02) yapılır. r3'ün onay satırı yazılmaz. SS-2 ve SS-7 sözleşme değişikliğidir; P-5'i bu CT yazar (SS-10). SS-4 için Auth onayı Ali'ye sorulur (SS-11).
