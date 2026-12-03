---
id: MOD-0181
name: Cycle Counting
domain: supply-chain-execution
service: Diten.InventoryService
shell: tenant
golden_reference: slim
data_mode: server
screens:
  - module: CycleCounts
    data_mode: server
  - module: CountVariances
    data_mode: server
  - module: CountEvidenceExports
    data_mode: server
entity_base: EntityBase
status: ready-for-dev
approval_status: pending
revision: "r9 / Revizyon 9b (2026-12-02) — r9 içi düzeltme: bağımsız inceleme docs/records/reviews/MOD-0181/2026-12-02-12c98829.md (CT-APR-02, KOŞULLU) bulguları F-1…F-4 CT kararlarıyla kapatıldı — (F-1) AC-56 (iv) güncel `If-Match` ile 409 `COUNT_INVALID_STATE`, eski `If-Match` ayrı vaka (v) 409 `COUNT_CONFLICT`; dört göz `CanReject`ten sonra, ölçülen kod sırası §8.5; (F-2) WMS-COUNT-BUNDLE 1.3.0 CT adımı DL-7 testlerinden önce (§24); CT tek yazıcı: YAML, 1.2.0 byte-byte fikstürü, `x-changelog`, `x-source-pack`, `WmsCountBundleContractTests.cs` sabitleri; `x-source-pack` pin = onay satırındaki r9 LF sha; onay sonrası künye düzeltmesi pin'i değiştirmez (§18); (F-3) §11 fr, es, zh, ar, ru tam metinleri, AC-58 yedi dil sabit dizge + eski metin bekçisi + `SelfApprovalNote` sabotajı; (F-4) AC-55 `resolve-integrity` `Reject` kapsam bekçisi + sabotaj. Davranış değişikliği yok (AA-7 kapsamı aynı). 12c98829 incelemesi bu metni kapsamaz: 9b son bakış (CT-APR-02) ve onay satırı (CT-APR-01) ister. Önceki: r9 (2026-12-02, sha256 12c98829…) — sahip kararı AA-7 / D-26 (docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-04.md; Beste): ret kararına dört göz. Kapsam yalnız `reject` (AwaitingApproval ve Approved + Refused); `recount` ve `resolve-integrity` (Reject kararı dahil) kapsam dışı; mevcut 403 `COUNT_SELF_APPROVAL_FORBIDDEN` «onay ya da ret kararı» anlamına genişler (yeni hata kodu yok); 7 dil metni dört resx ailesinde; Fark İzi ret seçeneği selfApproval satırında gizlenir; WMS-COUNT-BUNDLE 1.3.0 yalnız ekleme (rejectCountVariance x-error-codes; CT tek yazıcı adımı, bu paket YAML yazmaz). Yeni dilim DL-7 + AC-53…AC-58. Başka AC'nin anlamı değişmedi. r8 onaylıdır (approvals.tsv:83, Ali / GMG-ERP, 2026-11-12); r9 yeni bağımsız inceleme (CT-APR-02) ve yeni onay satırı (CT-APR-01) ister. Önceki: r8 (2026-11-11) — EES 2.14 altında yeniden onay sürümü + DL-3 / DL-4 sahip kararları. (1) r7'nin onayı main'de geçersiz okunur: `scripts/pack_approval.py check` (EES 2.14, PR #403) r7'nin inceleme satırını ve onay satırını PR #397'nin iç içe merge'üne (7e8aa77d87) bağlar → yeni sürüm + yeni bağımsız inceleme + yeni onay satırı; onaylayan Ali (GitHub GMG-ERP), satırları yazan hesap Beste'nin (sahip kararı 2026-11-11; emsal MOD-0178 D-6, MOD-0262-FU01 D-3). (2) ORTA-2 sahip kararı (Beste «Ekle», 2026-11-10; DL-3 CT kabul kaydı): `resolve-integrity` `AcceptHolder` aynılığı tutucu hareketin SkuId ve ItemId'sini de karşılaştırır (§8.3, §12, AC-26) — DL-4'te uygulandı ve testli (e9946f076). (3) Dilim durumu kaydedildi (§19.5): DL-1…DL-4 CT VERIFIED (DL-4 ACCEPTED değil), DL-5 / DL-6 başlamadı, WMS-COUNT-BUNDLE taslak. (4) DL-4 kayıt kararları: AC-35 / §9 Layout 'her sayfa görünümünde' (partial hariç); §15 0178 rota testi sayısı; diğerleri §19.5 tablosunda; son bakış 04 DÜŞÜK F-1…F-3 (künye / bant / §18) kapatıldı. Başka AC'nin anlamı değişmedi; davranış değişikliği yalnız AC-26 (uygulanmış). Önceki: r7 (2026-11-06) — yalnız künye: status draft → ready-for-dev (S-49; sahip «onayla» Beste 2026-11-06, onay satırı bu sürüme yazılır); gövde r6 (3fdc88a8) ile aynı. Son bakış 03 (3fdc88a8, KOŞULLU, 0 ENGEL, 0 ORTA, 2 DÜŞÜK) DÜŞÜK bulguları DL-1 talimatına (S-101). Önceki: r6 (2026-11-06) — bağımsız son bakış 02 (CT-APR-02, KOŞULLU, docs/records/reviews/MOD-0181/2026-11-06-b4e3f879-son-bakis-02.md) bulguları SB2/F-1…F-3 kapatıldı (submit koşulu Recount satırlarını kapsar, yeniden sayımda seçilmemiş anahtar için bulunan satır yasağı, Evidence dili taşıma + paylaşılan anahtar paritesi). Önceki: r5 (2026-11-06) — bağımsız son bakış 01 (CT-APR-02, KOŞULLU, docs/records/reviews/MOD-0181/2026-11-06-334b07df-son-bakis-01.md) bulguları SB1/F-1…F-9 kapatıldı (yeniden sayım sözleşmesi, Evidence Pack dili, test kancası ve saatler, ilk posting anahtar çakışması, olay izdüşümü, bulunan satır kuralları, ortak resx ve Web rotaları, sabotaj satırları). Önceki: r4 (2026-11-06) — bağımsız inceleme 02 (CT-APR-02, KOŞULLU, docs/records/reviews/MOD-0181/2026-11-06-170e4d66.md) yeni bulguları F-1…F-7 kapatıldı (SnapshotDrift kapalı-başarısız, iki yönlü Sayım eşleşmesi, dilim atamaları, tek olay türü, controller tabanı, G-0181-01 izin tarafı, .antigravity kapısı). Önceki: r3 (2026-11-06) — bağımsız inceleme 01 (CT-APR-02, KOŞULLU, docs/records/reviews/MOD-0181/2026-11-06-108cbf41.md) bulguları F-1…F-18 kapatıldı; F-1 sahip kararı A (Beste, 2026-11-06): PUT/DELETE yerine komut uçları, tek adlı istisna PUT /count-settings. Önceki: r2 (2026-11-06) — iki sahip teyidi işlendi (Beste, 2026-11-06): Q-21 = A (elle COUNT_* bugünkü izinle kalır, yeni izin yok, MOD-0173'e dokunulmaz; 0181 yalnız okuma tarafında \"elle\" ayrıştırır) ve Q-22 kapsamı (yalnız görev modeli; Q-7 = B geçerli). Önceki: r1 (2026-11-06) — sahip kararları işlendi, Q-1…Q-24 kapandı, Slim/Compact yeniden sayıldı (8 alan → slim). Önceki: r0 (2026-11-05) — ilk taslak, sahip kararı Beste 2026-11-05 \"başlatalım\" (MVP-5, merkez). Bağımsız inceleme (CT-APR-02) ve onay satırı (CT-APR-01) ayrı adımdır; r0 itibarıyla onay satırı yoktu (ilk onay satırı r7'ye yazıldı, approvals.tsv:67)."
status_note: "ready-for-dev r9 / Revizyon 9b (2026-12-02) — approval_status pending: 12c98829 metninin bağımsız incelemesi (2026-12-02-12c98829, KOŞULLU, F-1…F-4) 9b'de kapatıldı; 9b metni son bakış (CT-APR-02) ve yeni onay satırı (CT-APR-01, yazan ≠ onaylayan) bekler; onay satırındaki LF sha WMS-COUNT-BUNDLE 1.3.0 `x-source-pack` pin'idir ve 1.3.0 CT adımı DL-7 testlerinden önce gelir (§18, §24); DL-7 kodu bunlardan sonra yazılır. r8'in onay satırı approvals.tsv:83'tedir (origin/main; onaylayan Ali / GMG-ERP, 2026-11-12); r9 main'e girince r8 onayı bu dosyanın sha256'sına uymaz, bütün dilimler r9 onayına bağlanır. WMS-COUNT-BUNDLE ölçümü: origin/main 1.1.0, MVP-1 hattı 1.2.0 (MOD-0181-FU01), r9 eki 1.3.0 (CT adımı). target: TBD. Önceki not (r8 yazımında): ready-for-dev r8 (2026-11-11) — approval_status pending: r8 yeni bağımsız inceleme (CT-APR-02) ve yeni onay satırı (CT-APR-01, onaylayan Ali / GMG-ERP) bekler; r7'nin onay satırı (approvals.tsv:67) EES 2.14 ile main'de geçersiz okunur (pack_approval.py check: 'iç içe ya da ters merge', 7e8aa77d87, PR #397). Kod durumu (§19.5): DL-1 CT VERIFIED ve main'de (PR #397); DL-2, DL-3, DL-4 CT VERIFIED yalnız MVP-1 hattında (ct/line-ff-2026-11-11b); DL-4 ACCEPTED değil (canlı ölçüm AC-39 / AC-38 / ar ve §24 AuthService rol şablonu kapısı, Q-4 = A, MOD-0018-FU31); DL-5, DL-6 başlamadı; WMS-COUNT-BUNDLE taslak (dondurma ayrı CT adımı). r8 davranış farkı yalnız AC-26 (SKU + kalem aynılığı, ORTA-2, uygulanmış). target: TBD — plan satırı verilmedi (§19.4 Plan hizalaması), sahip tarihi yok. Önceki not: ready-for-dev r7 (2026-11-06) — künye S-49 gereği ready-for-dev (onay satırı ready-for-dev künyeli sürüme yazılır); approval_status pending: kod CT-APR-02 künye farkı incelemesi ve CT-APR-01 onay satırından sonra yazılır. ready-for-dev geliştirme başlangıcı ya da kabul değildir. Bağımsız inceleme 01 (F-1…F-18), 02 (F-1…F-7), son bakış 01 (SB1/F-1…F-9), 02 (SB2/F-1…F-3) r3–r6'da kapandı; son bakış 03 (r6, 3fdc88a8) 0 ENGEL / 0 ORTA, iki DÜŞÜK bulgu (numara alma sırası ve boşluk kuralı §8.12; durum öneki parite bekçisi) DL-1 talimatına (S-101). İzlenen kapı: .antigravity/** satırları (PKS-001 §4 cycle-count.*, RCS-001 §3 CNT) — onaylayan Beste, ayrı WP, modül PR'ından önce."
owner: supply-chain-execution / merkez (Beste) — MVP-5
branch: feature/sce/mod-0173-inventory-ledger-valuation
started: 2026-11-05
target: TBD
form_field_count: 8
dependencies: [MOD-0173, MOD-0173-FU02, MOD-0173-FU03, MOD-0174, MOD-0175, MOD-0175-FU01, MOD-0176, MOD-0177, MOD-0178 (S1 — lokasyon rolleri okuması, /api/warehouse rota ailesi onayı, kayıt kodu kurallarına (WarehouseRecordCodeRules.TypePrefixes) CNT türü; Q-7 = B, Q-15 = A; görev modeli kullanılmaz — Q-22), MOD-0040-FU02 (RCS-001 kayıt kodu servisi; Q-7 = B geçişi), MOD-0018 (RBAC), BL-501 (merkezi denetim), MOD-0290 (PRODUCT-MASTER), INVENTORY-BUNDLE, LOCATION, TRACE, WMS-COUNT-BUNDLE (taslak yok — bu paketin sözleşmesi), DEV-0000]
---

# MOD-0181 — Cycle Counting (Sayım)

> **Revizyon 9b (2026-12-02) — r9 içi düzeltme.** Girdi: bağımsız inceleme `docs/records/reviews/MOD-0181/2026-12-02-12c98829.md` (CT-APR-02,
> hedef r9 sha256 `12c98829…`, KOŞULLU, F-1…F-4). Bulgular CT kararlarıyla (CT oturumu, 2026-12-02) kapatıldı. Sürüm r9 kalır; AA-7 kararı, kapsam,
> DL-7 ve AC numaraları aynıdır, yeni davranış yoktur — 9b yalnız sıra, test ve metin belirsizliklerini kapatır. 12c98829'un incelemesi bu metni
> kapsamaz: 9b son bakış (CT-APR-02) ve onay satırı (CT-APR-01) ister; DL-7 kodu onlardan ve WMS-COUNT-BUNDLE 1.3.0 CT adımından sonra yazılır.
> Kod sırası bu çalışma ağacında okundu (`RejectCountVarianceHandler.cs:25-55`, `CountVarianceLineHandler.cs:36-46`, `ApproveCountVarianceHandler.cs:30-56`,
> `ResolveCountAdjustmentIntegrityHandler.cs:36-80`, `WmsCountBundleContractTests.cs:20-125`, `:176-229`); bu düzeltmede build ve test koşulmadı.
>
> | Bulgu | Önem | Kapanış (CT kararı) | Yer |
> |---|---|---|---|
> | F-1 | ORTA | AC-56 (iv) sayanın isteğini **güncel** `If-Match` ile tanımlar → 409 `COUNT_INVALID_STATE` (satır `Rejected`); eski `If-Match` ayrı vaka (v) → 409 `COUNT_CONFLICT`. Dört göz `CanReject`'ten **sonra**dır: `Rejected` satırda sayana 409 döner, 403 değil. Ölçülen sıra: anahtar tekrarı (`CountVarianceLineHandler.cs:40`, kullanıcıya bağlı) → sürüm (`RejectCountVarianceHandler.cs:33`) → işlem içinde sayım durumu (`:38`) → sürüm (`:39`) → `CanReject` (`:40`) → dört göz (DL-7). Sıra sabotajı eklendi. | §8.5, §13, AC-56 |
> | F-2 | ORTA | WMS-COUNT-BUNDLE 1.3.0 CT adımı DL-7 testlerinden **önce** (§24 kapı sırası). CT tek yazıcı: YAML, 1.2.0 byte-byte fikstürü, `x-changelog`, `x-source-pack`, `WmsCountBundleContractTests.cs` sabitleri (`:93-102`, `:229`); AC-58'in "sözleşme testi" bunlardır. `x-source-pack` pin'i = onay satırındaki onaylanan r9'un LF sha'sı; onay sonrası künye düzeltmesi pin'i değiştirmez, pin değişecekse yeni sözleşme sürümü adımıdır. | §17, §18, §24, AC-58 |
> | F-3 | ORTA | §11'de fr, es, zh, ar, ru tam metinleri (hata kodu ve `SelfApprovalNote`; ar RTL notu) ve r8 eski metinleri; AC-58 yedi dilin sabit dizgesini ve "eski metinden farklı" bekçisini ölçer; `SelfApprovalNote` için ayrı sabotaj. | §11, §17, AC-58 |
> | F-4 | DÜŞÜK | AC-55 kapsam bekçisine `resolve-integrity` `decision = Reject` (ekranda "Düzeltmeyi Reddet") isteğinde sayanın 200 aldığı vaka ve sabotajı (dört göz o işleyiciye bağlanırsa kırmızı) eklendi. | AC-55 |

> **Revizyon 9 (2026-12-02) — karar notu (AA-7, D-26).** Sahip kararı: `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-04.md` AA-7
> (Beste, 2026-12-02). Kayıt kod izni değildir: DL-7 kodu r9'un bağımsız incelemesi (CT-APR-02) ve onay satırından (CT-APR-01) sonra yazılır.
> - **Karar:** dört göz kuralı (Q-5 = A) ret kararını da kapsar. Satırı sayan (`CountedBy`) ya da sayımı gönderen (`SubmittedBy`) kullanıcı o
>   satırın farkını **reddedemez** → 403 `COUNT_SELF_APPROVAL_FORBIDDEN`. Kapsam yalnız `POST /api/warehouse/count-variances/{lineId}/reject`
>   (`rejectCountVariance`), satırın iki ret durumunda da: `AwaitingApproval` ve (`Approved` + `Adjustment.Refused`). **Kapsam dışı:** `recount`
>   (yeniden sayım) ve `resolve-integrity` (`AcceptHolder` / `Reject` kararları dahil); bunların bugünkü davranışı değişmez.
> - **Hata kodu:** yeni kod yok. Mevcut `COUNT_SELF_APPROVAL_FORBIDDEN` (403) "onay ya da ret kararı" anlamına genişler (§8.5, §8.14); kullanıcı
>   metni 7 dilde buna göre güncellenir (§11 r9).
> - **Ölçülen kod yeri** (origin/main `7eb4c8354`; MVP-1 hattı `dcb3685a1` ve bu çalışma ağacında aynı blob): ret işleyicisinin yazım adımı
>   `INV/Application/Features/CountVariances/Handlers/CommandHandlers/RejectCountVarianceHandler.cs:36-49` dört göz denetimi içermez — durum (`:38`),
>   sürüm (`:39`), `CanReject` (`:40`), ardından doğrudan `Rejected` yazımı (`:43-44`). Kural `CycleCountDecisionRules.IsSelfApproval`
>   (`INV/Domain/CycleCount/Rules/CycleCountDecisionRules.cs:63-64`: `approver == line.CountedBy || approver == count.SubmittedBy`) yalnız onayda
>   çağrılır: emsal `ApproveCountVarianceHandler.cs:45-47`. Ekran: `frontend/Diten.Web/wwwroot/assets/js/Warehouse/CountVariances/index.js:103` onayı
>   `!row.selfApproval` ile gizler, `:104` reddi gizlemez; `:154` `SelfApprovalNote` yalnız `AwaitingApproval`'da gösterilir. `selfApproval`
>   bayrağını Web proxy hesaplar (`frontend/Diten.Web/Controllers/CountVariancesController.cs:298-299`). Ekran (`Approved` + `Refused`) satırda ret
>   seçeneğini bugün hiç sunmaz (`index.js:107` yalnız `retry`); sunucu kuralı iki durumu da kapsar, ekran değişikliği `AwaitingApproval`'dadır.
> - **Ölçülen metin yeri (CT talimatından fark):** `CycleCount.Error.COUNT_SELF_APPROVAL_FORBIDDEN` anahtarı **dört** resx ailesinde × 7 dil = 28
>   dosyadadır: `Resources/Views/Warehouse/CountVariances/CountVariancesIndex`, `CountEvidenceExports/CountEvidenceExportsIndex`,
>   `CycleCounts/CountSheet`, `CycleCounts/CycleCountsIndex` (origin/main'de `git grep -c` 28 dosya; kodları `Models/Warehouse/CycleCountProxy.cs:262`
>   `CycleCount.Error.{kod}` anahtarına çevirir). `SelfApprovalNote` yalnız `CountVariancesIndex` × 7. Talimat iki aileyi saymıştı; r9 dört ailenin
>   hepsini aynı metne bağlar (aynı anahtar, her dilde dört ailede aynı metin).
> - **Sözleşme:** WMS-COUNT-BUNDLE sürümü ölçüldü — origin/main **1.1.0** (`docs/analysis/contracts/wms-count-bundle.openapi.yaml:74`), MVP-1 hattı
>   ve bu çalışma ağacı **1.2.0** (`:91`, MOD-0181-FU01). r9 eki **1.3.0, yalnız ekleme**: `rejectCountVariance` `x-error-codes` listesine
>   `COUNT_SELF_APPROVAL_FORBIDDEN` (bugünkü liste `:443`). Yazan CT'nin tek yazıcı adımıdır; bu paket YAML'a dokunmaz. (9b: adımın içeriği,
>   pin kuralı ve DL-7 testlerinden önceki yeri §18 ve §24'tedir.)
> - **Geriye dönük etki yok:** r9'dan önce sayan ya da gönderen tarafından verilmiş ret kararları geçerli kalır; düzeltme ya da yeniden açma yok.
> - **Dal:** MVP-1 hattı `feature/sce/mod-0173-inventory-ledger-valuation` (künye `branch:`; Q-23 = A).
> Etkiler: künye (revision, status_note), bu not, §8.5, §8.14, §11, §13, §14, §16 (yeni DL-7: AC-53…AC-58), §17, §18, §19.6 (yeni), §23 (DL-7),
> §24 (DL-7). §21 değişmez: başarısız komut merkezi denetime 0 kayıt yazar (§8.11), `RejectCountVarianceCommand` satırı aynı kalır. §5 Repo Scope
> değişmez — dokunulacak dosyaların hepsi 0181'indir. Aşağıdaki r8 bandı r8 anının durumudur; r8 sonradan onaylandı (`approvals.tsv:83`).

> **ready-for-dev (r8, 2026-11-11).** Bu paket `status: ready-for-dev`, `approval_status: pending`'dir. **Paket onaylanmadan geliştirme
> başlamaz:** kod yalnız `ready-for-dev` künye + bağımsız inceleme kaydı (CT-APR-02) + onay satırı (CT-APR-01) ile yazılır (AGENTS.md Çekirdek
> madde 7). Onay satırları bu dosyada değil, `execution/approvals/approvals.tsv`'ye yazılır. r7'nin onay satırı (`approvals.tsv:67`, sahip «onayla»
> Beste 2026-11-06) orada durur ama EES 2.14 ile main'de geçersiz okunur (r8 notu); **r8'in onay satırı henüz yoktur** — yeni bağımsız incelemeden
> sonra yazılacaktır, onaylayan Ali (GitHub `GMG-ERP`). DL-1…DL-4 kodu r7'ye göre yazıldı ve CT doğrulandı (§19.5); r8 yalnız AC-26'nın
> uygulanmış SKU + kalem aynılığını ve kayıt kararlarını pakete yazar.
>
> **Revizyon notu (r8, 2026-11-11).** Yeniden onay sürümü (EES 2.14) + DL-3 / DL-4 CT kabul kayıtlarındaki sahip kararları. Kaynaklar MVP-1 hat
> etiketi **`ct/line-ff-2026-11-11b`** (`9cfe694d4`) üzerinde okundu (`git show`; DL-2…DL-4 kodu ve kayıtları yalnız orada) — bu notta
> `LINE:` = o etiket. Kod atıfları `LINE:INV/...:satır` biçimindedir; r0–r7 atıfları `c101e22fa`'da kalır.
> - **Yeniden onay (EES 2.14, PR #403):** `PYTHONUTF8=1 python scripts/pack_approval.py check <bu paket>` (main `3b42f0005`, 2026-11-11, çıkış 1,
>   "sonuç: onay geçersiz") şu ENGEL satırlarını verir: «ENGEL: inceleme satır 243: main'e insan adımıyla gelmedi — onay satırı ana çizgiye
>   7e8aa77d87ff ile geldi ama o merge'ün dalının kendi çizgisinde değil (iç içe ya da ters merge) — satırın PR'ı main'e başka bir kişi tarafından
>   doğrudan merge edilmeli (dal üzerindeki inceleme satırı sayılmaz)» ve «ENGEL: insan adımı yok: onay satırı ana çizgiye 7e8aa77d87ff ile geldi ama
>   o merge'ün dalının kendi çizgisinde değil (iç içe ya da ters merge) — satırın PR'ı main'e başka bir kişi tarafından doğrudan merge edilmeli».
>   (Aynı koşuda `reviews.tsv` `568e8905877b` yalnız-ekleme ENGEL'i — `568e89058` bir dal merge'üdür, "Merge origin/main (#406) into
>   chore/ct/approval-mod0262-fu01-r8-01" — ve ardından gelen "inceleme dosyası güvenilmez" satırı, aracın GitHub'a soramamasından doğar: bu makinede
>   `gh` yok. Bu iki satır r7'nin geçersizlik gerekçesi sayılmadı; r8 onay satırı yazılmadan önce `check` `gh`'li bir makinede yeniden koşulmalıdır.)
>   `7e8aa77d87` = PR #397 merge'ü
>   (`feature/sce/mod-0173-inventory-ledger-valuation`, 2026-11-09). Sonuç: r8 = yeni sürüm → yeni bağımsız inceleme (CT-APR-02) → yeni onay satırı
>   (CT-APR-01). **Onaylayan Ali (GitHub `GMG-ERP`)**: satırları yazan hesap Beste'nindir (`bestepullukcu-alt`), EES 2.14'te yazan ≠ onaylayan — sahip
>   kararı 2026-11-11 (çağıran CT'nin bildirimi; MOD-0181 için ayrı karar kaydı yok), emsal `docs/records/decisions/2026-11/mod0178-owner-decisions-2026-11-11.md`
>   D-6 ve `mod0262-fu01-owner-decisions-2026-11-11.md` D-3.
> - **ORTA-2 — `AcceptHolder` aynılığına SKU + kalem (sahip kararı Beste «Ekle», 2026-11-10;** `LINE:docs/records/audits/2026-11/mod-0181-dl3-ct-acceptance-2026-11-10.md:34-37`**):**
>   r7 aynılığı tür / miktar / bin / lot / statü / `SourceLineId` sayıyordu; aynı anahtarla, aynı bin ve miktarla başka SKU'lu bir tutucu `Posted`
>   kabul edilebiliyor, sayılan SKU'nun stoğu hiç düzelmiyordu. r8: tutucu hareketin `SkuId` ve `ItemId`'si de satırınkiyle aynı olmalı (§8.3, §12,
>   AC-26). **Uygulandı** (DL-4): `LINE:INV/Application/Features/CountVariances/Handlers/CommandHandlers/ResolveCountAdjustmentIntegrityHandler.cs:108-122`
>   (`IsThisCorrection`; SKU `:112`, kalem `:113`); testler `LINE:INVT/CycleCount/CycleCountRecoveryTests.cs:189`, `:211`, `:232`; commit'ler
>   `88054ac8a`, `e9946f076`. CT sabotajı (kalem karşılaştırması silindi) kırmızı (`LINE:docs/records/audits/2026-11/mod-0181-dl4-ct-acceptance-2026-11-11.md:26`).
> - **Dilim durumu** kaydedildi (§19.5): DL-1…DL-4 CT VERIFIED; DL-4 ACCEPTED değil; DL-5 / DL-6 başlamadı; WMS-COUNT-BUNDLE taslak.
> - **DL-4 kayıt kararları ve paket metni:** AC-35 ve §9 "her bir dosyada" → **"her sayfa görünümünde"** (partial `_*.cshtml` hariç — DL-4 kaydı
>   `:36`, `.antigravity/rules/views-organization.md:39` "her Razor sayfasında"); §15'teki "0178 rota testinin sabit listesine dokunulmaz" cümlesi
>   olanla çelişiyordu → sahip onaylı sayı değişiklikleri yazıldı. Metni değiştirmeyen kararlar (ORTA-1, DÜŞÜK-1 / DÜŞÜK-2 testleri, "Toplu Sil",
>   `scanRef`, `Note.ManualCount`) ve açık sahip kararları (brief'ten eksik üç nokta) §19.5 tablolarında; **kapsam eklenmedi**.
> - **Son bakış 04 (r7, `docs/records/reviews/MOD-0181/2026-11-06-acf91c85-son-bakis-04.md`) DÜŞÜK bulguları:** F-1 §18 ölçülen maddeler
>   işaretlendi, ready-for-dev sonrası kapılar ayrıldı; F-2 `target: TBD` nedeni status_note'ta; F-3 bant ve revision ifadeleri düzeltildi.
> Etkiler: künye (revision, status_note), bant, §8.3, §9, §12, §15, §16 (AC-26 — anlam genişledi, uygulanmış; AC-35 — lafız sayfa görünümüne
> daraltıldı), §18, §19.4 (kalan açık noktalara r8 durumu), §19.5 (yeni), atıf kısaltmaları (`LINE:`). Dilim tablosu (§23) ve diğer AC'ler
> değişmedi.
>
> **Revizyon notu (r6, 2026-11-06).** Bağımsız son bakış 02 (CT-APR-02, r5 @ `b4e3f879…3ad14198`, KOŞULLU, 0 ENGEL / 1 ORTA / 2 DÜŞÜK;
> `docs/records/reviews/MOD-0181/2026-11-06-b4e3f879-son-bakis-02.md`; SB1'in dokuz bulgusu orada kapandı sayıldı) bulguları kapatıldı. Kimlikler
> **SB2/F-n**. Kanıtlar `c101e22fa`'da ölçüldü.
> - **SB2/F-1 (ORTA):** submit koşulu "her `Snapshot` **ve** `Recount` satırı sayılmış" oldu (`Found` satırı sayılı doğar) (§8.3, AC-17); AC-17'ye
>   yeniden sayım vakası + sabotaj (koşulu yalnız `Snapshot`'a geri çevir → kırmızı).
> - **SB2/F-2:** yeniden sayım sayımında, anlık görüntüde bakiyesi olan ama seçilmemiş bir anahtar (aynı bin + SKU, farklı lot / seviye / statü) için
>   bulunan satır 422 `COUNT_LINE_OUT_OF_SCOPE`; release bu anahtarları `RecountExcludedKeys` olarak saklar (§4.1, §8.5, §12, §8.14, AC-32).
> - **SB2/F-3:** Web proxy her istekte sayfa dilini `Accept-Language` olarak iletir (emsal `c101e22fa:frontend/Diten.Web/Controllers/CRM/CrmGatewayProxy.cs:121-122`;
>   servis tarafı emsali `ExpiryController.cs:254-256`) (§11, §15); `CycleCountEvidenceText` sınıfı ve 7 resx'inin yeri §5'te; Web ile servis
>   arasında paylaşılan anahtar parite bekçisi 0181'in kendi Web testinde (emsal `frontend/Diten.Web.Tests/Recall/EvidenceTextParityTests.cs:9-11`, `:36`,
>   `:62`, `:86`; o dosya değişmez) ve AC-43'te + sabotaj.
> Etkiler: künye, §4.1, §5, §8.3, §8.5, §8.14, §11, §12, §15, §16 (AC-17, AC-32, AC-43), §19.4.
>
> **Revizyon notu (r5, 2026-11-06).** Bağımsız son bakış 01 (CT-APR-02, r4 @ `334b07df…682f5fcd`, KOŞULLU, 0 ENGEL / 2 ORTA / 7 DÜŞÜK;
> `docs/records/reviews/MOD-0181/2026-11-06-334b07df-son-bakis-01.md`; inceleme 02'nin yedi bulgusu orada kapandı sayıldı) bulguları kapatıldı.
> Kimlikler **SB1/F-n** biçimindedir. Kanıt satırları `c101e22fa`'da ölçüldü.
> - **SB1/F-1 (ORTA):** yeniden sayım sözleşmesi tam yazıldı: uç `POST /cycle-counts/{countId}/recount` (r4'teki satır başına
>   `POST /count-variances/{lineId}/recount` yerine; seçili satırlar tek istekte), istek gövdesi, yeni sayımın sekiz alanının her birinin kaynağı
>   (kopya / türetilen / istek), satır kapsamı = **yalnız seçili anahtarlar** (bakiye 0 olsa da; Found kökenli satır dahil), zincir derinliği,
>   bin talebi devri (aynı bin'deki seçilmemiş satırlar kaynakta kalır) (§3, §4.1, §4.2, §4.7, §8.5, §12, §21). AC-32 ve AC-13 (e)'ye sabotaj.
> - **SB1/F-2 (ORTA):** Evidence Pack dili: `Language` / `RequestedLanguage` alanları, dil isteğin `Accept-Language`'ından (7 dil, aksi `en`),
>   metin `CycleCountEvidenceText_{lang}.resx` anahtarlarından; PDF zh / ar'yi çizemezse İngilizceye düşer ve bunu belgede yazar — emsal
>   `c101e22fa:INV/Api/Expiry/ExpiryEvidencePdfRenderer.cs:35-39`, `:69-75`, `INV/Application/Features/Expiry/ExpiryEvidenceText.cs:17`, `:20`,
>   `:24-31`, `INV/Api/Controllers/Expiry/ExpiryController.cs:256`. "Sistem (tolerans)" saklanan metin değil: `Decision.Source = Tolerance` kodu +
>   yerelleştirme anahtarı (§4.2, §4.5, §8.5, AC-43 + sabotaj).
> - **SB1/F-3:** AC-52 (a) test kancası adlandırıldı ve yeri sabitlendi: `ICycleCountReleaseProbe.AfterBalanceReadAsync` — bakiye okumasından
>   **sonra**, hareket kimliği okumasından **önce** (üretimde no-op). İki saat ayrı yazıldı: `SnapshotAt` 0181'in `TimeProvider`'ından, defter
>   `CreatedAt`'i `DateTimeOffset.UtcNow`'dan (`InternalMovementPostingService.cs:408`); (b) / (c) yalnız 0181 `TimeProvider`'ını kaydırır (§4.1,
>   §8.2, AC-52).
> - **SB1/F-4:** ilk posting'te defterin 400 `IDEMPOTENCY_KEY_REUSED`'ı (`InternalMovementPostingService.cs:28`, `:343`) `Refused` değil, lookup +
>   `IntegrityError` yoludur — emsal `PutawayPostingEngine.cs:139-143`; §8.6, §8.14 istisna satırı, AC-26 / AC-47 (e) tutarlı.
> - **SB1/F-5:** §20 MOD-0173 notu §2.4'teki iki yönlü kurala göre yeniden yazıldı.
> - **SB1/F-6:** kör sayımda olay `Data`'sının `cycle-count.counts.read` izdüşümü submit **sonrasında** da beklenen / fark taşımaz (yalnız
>   `variances.read` görür); AC-15'e submit sonrası vaka + sabotaj (§4.3, §8.2).
> - **SB1/F-7:** `ScopeSkuIds` doluyken süzgeç dışı SKU için bulunan satır 422 `COUNT_LINE_OUT_OF_SCOPE` (kalıcı drift önlenir); AC-16'daki üç
>   durum kod adıyla: `COUNT_LINE_OUT_OF_SCOPE` (422), `COUNT_LINE_DUPLICATE` (409), `COUNT_LOT_REQUIRED` (400) (§8.14, §12, AC-16).
> - **SB1/F-8:** ortak resx aileleri `frontend/Diten.Web/Resources/SharedResource.{7}.resx` (nav) ve `PageHelpResource.{7}.resx` (yardım), 0181'in kendi
>   L10n / yardım testi (emsal `frontend/Diten.Web.Tests/Warehouse/WarehouseL10nAndHelpTests.cs:88`, `:93-95`; 0178 testi değişmez) ve Web
>   controller rota tabanları (emsal `frontend/Diten.Web/Controllers/PutawayTasksController.cs:20-23`) §5 / §11'e yazıldı.
> - **SB1/F-9:** AC-6, AC-8, AC-9, AC-20, AC-31, AC-32, AC-33, AC-44'e tek satırlık sabotaj eklendi.
> Etkiler: künye, §3, §4.1, §4.2, §4.3, §4.5, §4.7, §5, §8.2, §8.5, §8.6, §8.14, §11, §12, §14, §16 (AC-6, 8, 9, 13, 15, 16, 20, 26, 31, 32, 33, 43,
> 44, 47, 52), §19.4, §20, §21, §25.
>
> **Revizyon notu (r4, 2026-11-06).** Bağımsız inceleme 02 (CT-APR-02, r3 @ `170e4d66…96e7fdef`, KOŞULLU, 0 ENGEL / 1 ORTA / 6 DÜŞÜK;
> `docs/records/reviews/MOD-0181/2026-11-06-170e4d66.md`; inceleme 01'in 18 bulgusu orada kapandı sayıldı) yeni bulguları kapatıldı. Bulgu
> kimlikleri bu notta **02/F-n** biçimindedir (inceleme 01'inkiler r3 notunda F-n).
> - **02/F-1 (ORTA):** `SnapshotDrift = true` satır farkı ne olursa olsun (0 dahil) `AwaitingApproval`'a gider, onaysız kapanmaz; §8.3
>   `NoVariance` = "fark 0 **ve** `MovementDuringCount = false` **ve** `SnapshotDrift = false`" (§4.2, §8.3, §8.4). AC-52'ye (c) fark-0 drift
>   vakası + sabotaj (drift koşulunu `NoVariance` kararından çıkar → kırmızı).
> - **02/F-2:** "Sayım" eşleşmesi iki yönlü: hareketten satıra (anahtar + `SourceModule` + `SourceLineId` + `SourceDocumentId`) **ve** satırın kendi
>   kaydından harekete (`Adjustment.Status` `Posted` ise `TransactionId` = hareket `Id`'si; `Pending` ise hareket `CreatedAt ≥
>   Adjustment.FirstAttemptAt`; `IntegrityError` / `Refused` ise eşleşme yok). Elle POST'un üç alanı beyan etmesi "Sayım" yapmaz
>   (`c101e22fa:INV/Api/Contract/MovementRequestReader.cs:111-114`). Çift olumsuz cümle düzeltildi; `Adjustment.FirstAttemptAt` alanı
>   eklendi; AC-47'ye (e) vakası + sabotaj (§2.4, §4.2, AC-47).
> - **02/F-3:** AC-51 DL-1 **ve** DL-3'te listelendi (DL-1: GET/POST-only; DL-3: ayar istisnasıyla kapanır); AC-52 (a) DL-1'de, (b) / (c)
>   DL-2'de kapanır; AC-2'ye snapshot sabotajı (§16, §24).
> - **02/F-4:** toplu silme de her kayıt için `Cancelled` + `Data.SoftDeleted = true` (+ `Data.Bulk = true`) olayı yazar; `Deleted` olay türü
>   kalktı (§4.3, §8.3, §21, AC-10). AC-41 metni gerçekten güncellendi (r3 notu AC-41'i yanlışlıkla "düzeltildi" saymıştı).
> - **02/F-5:** üç controller'ın tabanı `[Route("api/warehouse")]`, eylem şablonları tam yol parçası (`cycle-counts…`, `count-variances…`,
>   `count-settings`); bekçi rota adı `{Controller}:{şablon}` (`LedgerImmutabilityArchitectureTests.cs:143`) → `CountVariancesController:count-settings`.
>   Emsal `c101e22fa:INV/Api/Controllers/Warehouse/PutawayTasksController.cs:23` `[Route("api/warehouse")]`, `:75` `[HttpPut("putaway-tasks/{taskId}")]`
>   (§3, §5, AC-51).
> - **02/F-6:** DEV-0000'ın tamamı (242 satır) okundu; G-0181-01'e izin tarafı eklendi (DEV-0000 `:195` standart eylemler Read / Create / Update /
>   Delete / BulkDelete; 0181'de `delete` anahtarı yok, tekli silme `cancel` ile), smoke "delete" (`:218`) yerine "iptal"; DEV-0000 `:194` izin
>   biçimi `Modules.{ModuleName}.{Action}` PKS-001 ile geçersizdir (`permission-key-standard.md:11`) (§10, §17, §18, §19.1).
> - **02/F-7:** `.antigravity/**` satırları (PKS-001 §4 `cycle-count.*`, RCS-001 §3 `CNT`) izlenen kapı olarak yazıldı: onaylayan Beste
>   (kullanıcı onayı, Çekirdek md. 6), yazan ayrı WP, kapanış modül PR'ı açılmadan önce; §18'e işaretsiz madde (§6, §18, §19.4).
> Etkiler: künye, §2.4, §3, §4.2, §4.3, §5, §6, §8.3, §8.4, §10, §16 (AC-2, AC-10, AC-41, AC-47, AC-51, AC-52), §17, §18, §19.1, §19.4, §21, §24.
>
> **Revizyon notu (r3, 2026-11-06).** Bağımsız inceleme 01 (CT-APR-02, r2 @ `108cbf41…87c7a9c5`, KOŞULLU, 0 ENGEL / 6 ORTA / 12 DÜŞÜK;
> `docs/records/reviews/MOD-0181/2026-11-06-108cbf41.md`) bulgularının hepsi kapatıldı. Kanıt satırları `c101e22fa`'da ölçüldü.
> - **F-1 (ORTA) — sahip kararı A (Beste, 2026-11-06):** PUT / DELETE yerine komut uçları: `POST …/cycle-counts/{countId}/update`,
>   `POST …/cycle-counts/{countId}/lines/{lineId}/count`, DELETE yerine `POST …/cycle-counts/{countId}/cancel` (Draft'ta soft delete, sonrasında
>   iptal durumu; `DeleteCycleCountCommand` kalktı, yazma komutu 17 → 16 — Golden Slim sapması G-0181-01, §10). Tek adlı istisna
>   `PUT /count-settings` (şirket ayarı, ana veri benzeri): `LedgerImmutabilityArchitectureTests` (`:137-171`) `:167`'den sonra tek eklemeli
>   `Assert.Single` + `RemoveAll` satırı (XMC-001, sahip MVP-1 CT Beste), ilke korunur (§3, §5, AC-51).
> - **F-2 (ORTA):** `SingleSystemOfRecordArchitectureTests` seam'i tam yazıldı: `:68-80` bildirim, `:87-99` `declared`, `:115-119`
>   `GetCollection` önek listesine `CycleCountCollections.` (§5, AC-3 sabotajı).
> - **F-3 (ORTA):** `CNT` hedefi `Domain/Warehouse/Rules/WarehouseRecordCodeRules.cs:14-25` `TypePrefixes` (+ port belge yorumu
>   `IWarehouseRecordCodeAllocator.cs:10-17`); bilinmeyen önek `:30`, `:36` ve `WarehouseRecordCodeAllocator.cs:38`'de reddedilir (§5, §6, §7,
>   §8.12, §24, AC-12 sabotajı).
> - **F-4 (ORTA):** "Sayım" eşleşmesi işlem 1'de yazılan `Adjustment.IdempotencyKey` ile (`InventoryTransaction.cs:77`; tekil
>   `InventoryIndexConfiguration.cs:34-35`) + `SourceModule` / `SourceLineId` (§2.4); AC-47'ye (d) Pending vakası + sabotaj.
> - **F-5 (ORTA):** anlık görüntü tutarlılığı sabitlendi: release ve submit `ReadConcern.Snapshot` işleminde okunur (desen
>   `WarehouseTaskRepository.cs:127`; defter bakiye + hareketi tek işlemde yazar, `InventoryLedgerRepository.cs:175-178`, `:612-631`);
>   `SnapshotTransactionIds` penceresi W = 10 dk; submit'te bakiye denklemi denetlenir, tutmazsa `SnapshotDrift` → kapalı-başarısız (§8.2, §8.4,
>   AC-52).
> - **F-6 (ORTA):** çakışma yasağı bin talebi kaydıyla zorlanır (`wms_count_bin_claims`, tekil kısmi `(TenantId, LegalEntityId, BinId)` /
>   `Open = true`), boş bin dahil; eşzamanlı iki release'ten biri 409 (§3, §4.7, §4.6, §8.2, AC-13).
> - **F-7:** stok kapısı çağrı yeri `_poster` alanıyla tektir; değişen assert satırları `ExpiryQuarantineTypeExemptionTests.cs:124`, `:133-134`;
>   ad bağımsız 0181 mimari testi (§5, §8.6, AC-29). **F-8:** AC-25 sabotajının beklenen sonucu `IntegrityError` + 409
>   (`IPostingKeyLookup.cs:14-15`). **F-9:** DL-6 adı "yalnız kapsama testi". **F-10:** DL-4 kabulü DL-3 kabulünden sonra (§24).
>   **F-11:** ayarlar API-only, manifest `ApiPermissions` (emsal `WarehouseRegistrationTests.cs:98-100`), AC-49. **F-12:** `SnapshotTransactionIds`,
>   `SnapshotDrift`, bin talebi alanları tanımlandı, `CountOpen` kalktı; `resolve-integrity` sonucu (`AcceptHolder` → `Posted` \| `Reject` →
>   `Rejected`) §8.3 ve AC-26'da. **F-13:** olay listesi kör sayım kapsamında (§4.3, AC-15). **F-14:** AC-38'e `COUNTSHEET`, yeni AC-50
>   (`COUNTEVIDENCE`). **F-15:** r1 notu kalıntısı ve HEAD notu düzeltildi (atıf yapılan paketler `c101e22fa` ile `ecf085a0c` arasında aynı,
>   `git diff --stat` boş). **F-16:** DEV-0000 pack metni okundu (`:1-175`), Golden Slim kod ağacı `c101e22fa`'da listelendi (§10, §18, §19.1).
>   **F-17:** PKS-001 §4 `cycle-count.*` satırı ayrı sahip onayı (§6, §19.4). **F-18:** sweeper yalnız komut gönderir, kendi işlemi yok
>   (emsal `PendingConfirmationReconcilerHostedService.cs:62`; `CentralAuditDeclarationTests.cs:83-86` listesi değişmez) (§5, §8.6).
> Etkiler: künye, §2.4, §3, §4.1–§4.3, §4.6, §4.7 (yeni), §5, §6, §7, §8.1–§8.4, §8.6, §8.12–§8.14, §10, §11, §12, §13, §14, §16 (AC-2, AC-3, AC-5,
> AC-8, AC-10, AC-12–AC-15, AC-18, AC-25, AC-26, AC-29, AC-38, AC-47 düzeltildi — AC-41 burada yanlışlıkla sayılmıştı, r4'te güncellendi; AC-49…AC-52 eklendi), §17, §18, §19.1, §19.2, §19.4,
> §21, §23, §24.
>
> **Revizyon notu (r2, 2026-11-06).** Yalnız iki sahip teyidi işlendi (Beste, 2026-11-06). **Q-21 = A:** MOD-0173'teki elle `COUNT_GAIN` /
> `COUNT_LOSS` bugünkü izinle (`inventory.movements.create`) aynen kalır; PKS-001 §2 gereği yayımlanmış anahtar daraltılmaz — **yeni izin yok,
> r1'in önerdiği ek izin anahtarı paketten çıktı, MOD-0173'e dokunulmaz, XMC yok**. Yerine 0181, elle `COUNT_*` hareketlerini yalnız okuma
> tarafında "Elle" olarak ayrıştırır (kaynak alanları `c101e22fa`'da ölçüldü, §2.4). **Q-22 kapsamı:** "MOD-0178'e dokunulmaz" yalnız görev
> modelini kapsar; Q-7 = B geçerlidir — `CNT` türü MOD-0178 kayıt kodu portuna XMC-001 ile eklenir (sahip Beste). Etkiler: künye, §2.2, §2.4
> (yeniden yazıldı), §3, §5, §6, §7, §8.4, §8.12, §8.13, §12, §13, §14, §15, §16 (AC-40, AC-43 genişledi; AC-47 yeniden yazıldı), §17, §18,
> §19.4 (Q-7 / Q-21 / Q-22 kararı, kalan açık nokta), §20, §23, §24, §25.
>
> **Revizyon notu (r1, 2026-11-06).** Yalnız sahip kararları işlendi (Beste, 2026-11-06); yeni ölçüm yapılmadı, r0 atıfları değişmedi.
> Kapanan kararlar (§19.4): **Q-13** Build (Blueprint `Buy/Partner` sapması W-0181-01, §0); **Q-22** sayım görevi 0181'in kendi kaydı,
> MOD-0178 görev modeli kullanılmaz, MOD-0178 görev koduna dokunulmaz; **Q-6** lokasyon kilidi yok — anlık görüntü + sonraki hareketler
> farka eklenir, depo durmaz; **Q-21** MOD-0173'teki elle `COUNT_GAIN` / `COUNT_LOSS` kalır, izinle sınırlanır (r1'in ek izin ve MOD-0173 XMC önerisi r2'de geri alındı;
> bkz. r2 notu ve §2.4); **Q-23** dal `feature/sce/mod-0173-inventory-ledger-valuation`; **Q-1…Q-5, Q-7…Q-12, Q-14…Q-20, Q-24** öneri kabul.
> Etkiler: künye (revision, status_note, branch, dependencies — MOD-0023 / MOD-0022 / MOD-0048 v1 bağımlılığı değil), §0 (W-0181-01),
> §1, §2.2, §2.4 (yeni — Q-21), §3, §4.1 (Slim yeniden sayıldı: 8 → slim), §4.2 (`SerialControlled`), §4.4–§4.6, §5, §6, §7, §8.2, §8.4–§8.9,
> §8.11–§8.15 (`COUNT_LOT_UNKNOWN`, `COUNT_SERIAL_NOT_POSTABLE` öneri kodları), §12, §13, §14, §15, §16 (AC-1, AC-12, AC-13, AC-15, AC-16,
> AC-19, AC-21, AC-22, AC-27, AC-30, AC-32, AC-39, AC-43, AC-45, AC-46 düzeltildi; AC-47, AC-48 eklendi), §17, §18, §19.3, §19.4 (karar sütunu +
> kalan açık nokta), §20 (FU-0181-LOCK düştü, FU-0181-REASON eklendi), §21, §22, §23, §24.
>
> **Yetki:** bu paket > `execution/domains/supply-chain-execution/domain-config.md` > `AGENTS.md` > `.antigravity/`.
>
> **Atıf kısaltmaları.** `INV/` = `services/Diten.InventoryService/src/Diten.InventoryService.`; `INVT/` =
> `services/Diten.InventoryService/tests/Diten.InventoryService.Tests/`; `SCE/` = `execution/domains/supply-chain-execution/module-packs/`.
> Kod atıfları **`c101e22fa`** (MVP-1 kod hattı ucu, `feature/sce/mod-0173-inventory-ledger-valuation`; MOD-0178 DL-4 ve MOD-0173-FU03
> kodu yalnız orada) üzerinde ölçüldü ve `c101e22fa:INV/...:satır` biçiminde yazıldı. Paket atıfları `ecf085a0c` üzerindedir;
> atıf yapılan SCE paketleri ve `domain-config.md` `c101e22fa` ile `ecf085a0c` arasında aynıdır (`git diff --stat` boş — r3 ölçümü, F-15).
> **r8:** `LINE:` = MVP-1 hat etiketi `ct/line-ff-2026-11-11b` (`9cfe694d4`); r8'de eklenen kod / kayıt atıfları orada ölçüldü (`LINE:INV/...:satır`,
`LINE:docs/...:satır`).
**Çıkarım** ve **öneri** olarak işaretlenmeyen her cümle bir kaynağa dayanır; kaynaksız değer yazılmadı (bilinmeyen = TBD + Q-).

## 0. Kimlik ön kontrolü ve keşif

**DCP-002 ön kontrolü (fail-closed) — çağıran oturumda koşuldu, bu oturumda yeniden koşulmadı:**

| Komut | Sonuç |
|---|---|
| `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0181 --name "Cycle Counting"` | `OK MOD-0181: proven against Blueprint/registry.` — çıkış 0 |
| `python3 .antigravity/scripts/verify_module_id.py . --discover "Cycle Counting"` | çıkış 3 ("inceleme gerekli"); rapor sha256 `232badb9796e014374bd3ef28eea9e78c9ccadde968a3d1136cb9d1a5d0250cc`; araç sha256 `ae87a566…`; HEAD `dbfc44b69` |

**Keşif bulgularının her birine karar:**

| Bulgu | Karar |
|---|---|
| Blueprint 1 — `MOD-0181 'Cycle Counting'`, veri nesnesi count events | **Bu paketin kaynağı.** Blueprint 8.8 `Blueprint_Data` satır 182 (aşağıda) |
| Registry 1 — `MOD-0181` reserved / planned | **Bu paketin kaynağı.** `execution/registries/module-id-registry.md:315` |
| Paket 1 — `execution/domains/master-data-management/module-packs/MDM-060-cycle-counting.md` | MDM-060 — eski taslak, yanlış domain, onaysız — devralınmadı. |
| Gateway 0, görev 0 | Karar gerekmez; Gateway kararı §15 (Q-15) |

**Blueprint 8.8 satır 182 (bu oturumda xlsx'ten okundu, sütun = başlık):** A Module ID `MOD-0181` · C Suite `Supply Chain Execution Suite` ·
D Capability Group `Warehouse (WMS)` · E Aim "Optimize warehouse operations via standardized events/contracts and exception-centric
execution." · F Module Name `Cycle Counting` · G Wave `W-4` · H Dependency Gate `Inventory Ledger & Valuation` · I Outcome `Accuracy uplift` ·
J Soft Pages `Cycle Count Dashboard; Variance Trace; Evidence Pack` · K Placement `Domain App (WMS)` · L / AC / AD Min Integration Contract
`WMS-COUNT-BUNDLE (count tasks, variance schema, approvals optional, evidence export)` · M SoR `count events, variances, adjustments proposals` ·
O `DOMAIN-APP-BASE` · Q Build/Buy `Buy/Partner` · R SLO `Tier 2` · V SoR Primary Object `count events` · Y AI Tier `Assist` ·
Z AI Use Cases `Summarize; Extract; Recommend; Route` · AA AI Gate `Prompt Registry; HITL; Model Registry; Eval/Drift; Logging` · AB AI Risk `Medium`.

**Fark notu (uydurma yok):** görev metnindeki "Core / Physical count and governed adjustment" ifadesi Blueprint 8.8 satır 182'nin hiçbir
hücresinde yoktur (A…AG okundu). "Core" yalnız `docs/analysis/inventory-capability-scope-and-dependency-report.md:102`'deki
"Core/Cond." sütunundadır (tablo başlığı `:98`); "Physical count and governed adjustment" depoda 0 eşleşme (`git grep`, docs + execution).
Bu paket kapsamı Blueprint hücrelerinden (SoR: count events, variances, adjustments proposals) türetir.

**Blueprint sapması (W-0181-01) — Build/Buy:** Blueprint 8.8 satır 182 Q sütunu MOD-0181'i `Buy/Partner` işaretler. **Sahip kararı
(Beste, 2026-11-06, Q-13): Build — içeride yazılır.** Gerekçe: stok defteri (MOD-0173) bizde; dış bir ürün bu defterle konuşamaz
(0181'in tek stok kapısı süreç içi `InternalMovementPostingService`'tir, §2.3 kural 2). Bu paket Build'dir ve Blueprint'i değiştirmez;
Blueprint düzeltmesi EA'ya açık iştir (FU-0181-EA). Emsal: MOD-0178 de Blueprint'te `Buy/Partner`'dır ve sahip kararı Build'dir
(`SCE/MOD-0178-putaway-picking-packing.md:96-97`, W-1).

**Diğer kimlik kaynakları:** `execution/portfolio/delivery-capability-packs/DCP-009-supply-chain-inventory.md:16` (`canonical_modules`
MOD-0181'i içerir); `execution/domains/supply-chain-execution/domain-config.md:27` (WMS listesi); plan
`docs/roadmap/plans/integration-phase-and-mvp5-start-plan-2026-10-21.md:78` ("MOD-0181 Sayım (W-4, yalnız 0173'e bağlı)") ve `:124`
("MOD-0181 sayım (0178 ile paralel)"); `SCE/MOD-0178-putaway-picking-packing.md:136` (0181 0178 ile paralel yürüyebilir).

## 1. Module Summary

MOD-0181, depodaki **fiziksel sayımı** ve sayımın ortaya çıkardığı **farkın yönetişimli düzeltmesini** tutar: sayım planı (kapsam:
depo + lokasyon düğümleri + isteğe bağlı SKU süzgeci), kapsamın **beklenen miktar anlık görüntüsü** (defterden okunur, saklanan kopya
yalnız kanıttır), sayım girişi, fark hesabı, fark onayı ve onaylanan farkın **MOD-0173 defterine** `COUNT_GAIN` / `COUNT_LOSS` hareketi
olarak idempotent anahtarla yazılması. Blueprint SoR nesneleri: **count events** (sayım kaydı ve zaman çizelgesi), **variances** (satır
farkları), **adjustment proposals** (satırın düzeltme önerisi ve posting durumu) — Blueprint 8.8 satır 182 M / V.

**Temel sınır:** sayım **ikinci bakiye tutmaz** (MOD-0178 AC-6 deseni, `SCE/MOD-0178-putaway-picking-packing.md:2171`). Stok gerçeği
MOD-0173'tedir (`domain-config.md` "Stok gerçeği tek SoR = MOD-0173"); 0181 stoğu yalnız defterin olağan kayıt yolundan
(`InternalMovementPostingService`, `c101e22fa:INV/Application/Features/Inventory/Services/InternalMovementPostingService.cs:35,82`) değiştirir.

**Sayım sırasında depo durmaz (Q-6, sahip kararı 2026-11-06):** lokasyon kilidi yoktur; `release` anında beklenen miktarın anlık görüntüsü
alınır, anlık görüntüden sonra kapsamda olan hareketler farka eklenir (§8.4), mal kabul / sevk / transfer sürer.

Hedef kullanıcı: **sayan** (depo operatörü — sayım formunu doldurur, 375 px; Q-12), **sayım planlayıcı / depo sorumlusu** (sayım açar,
anlık görüntü alır, atar, iptal eder), **fark onaylayıcı** (modül içi onay, dört göz; onaylar, reddeder, yeniden sayım ister; Q-4 / Q-5),
**denetçi / kalite** (Variance Trace, Evidence Pack). Kiracı modülüdür (`_LayoutTenantShell`, 7 dil).

## 2. Ownership and Boundaries

### 2.1 Kapsam
- `CycleCount` sayım kaydı (plan + durum), `CycleCountLine` satırları (beklenen anlık görüntü, sayılan miktar, fark, düzeltme önerisi ve
  posting durumu), `CycleCountEvent` (yalnız ekleme yapılan zaman çizelgesi), şirket ayarları `CycleCountSettings` (eşik — Q-3),
  `CountEvidenceExport` (DL-5).
- Fark onayı, ret, yeniden sayım; onaylanan farkın defter hareketi (`COUNT_GAIN` / `COUNT_LOSS`) ve kurtarma (Pending → Posted / Refused /
  IntegrityError).
- Ekranlar: Cycle Count Dashboard, sayım formu, Variance Trace, Evidence Pack (Blueprint soft pages — §8.13).
- `WMS-COUNT-BUNDLE` sözleşmesi (taslak bu paketin işi; bugün yok — `git grep WMS-COUNT` docs + execution: 0 eşleşme).

### 2.2 Kapsam dışı
| Şey | Sahibi | 0181 nasıl dokunur |
|---|---|---|
| Stok bakiyesi, hareket, rezervasyon | MOD-0173 / MOD-0173-FU03 | bakiyeyi ve hareketleri süreç içi **okur**; hareketi yalnız kendi poster'ı → `InternalMovementPostingService` ile yazar; rezervasyon yaratmaz / bırakmaz |
| Lokasyon ağacı | MOD-0173-FU02 | okur; düğüm yaratmaz |
| Lot / seri kaydı | MOD-0174 | okur; lot / seri yaratmaz (Q-10) |
| Karantina / bloke kararı | MOD-0175 | karar vermez; tutulan kovaların farkını v1'de post etmez (Q-8, karar 2026-11-06) |
| FEFO / son kullanma, recall | MOD-0176 / MOD-0177 | kural eklemez; `COUNT_*` tür olarak muaftır (§8.10) |
| Depo görevleri (putaway / pick), lokasyon rolleri | MOD-0178 | sayım görevi 0181'in kendi kaydıdır (`wms_count_*`); MOD-0178 görevi (`WarehouseTask` / `wms_tasks`) **kullanılmaz**, `Count` türü eklenmez, MOD-0178 görev koduna dokunulmaz (Q-22, karar 2026-11-06; kapsam yalnız görev modeli — r2, sahip teyidi 2026-11-06); lokasyon rolleri yalnız okunur; kayıt kodu kurallarına (`WarehouseRecordCodeRules.TypePrefixes`) eklemeli `CNT` (Q-7 = B, XMC-001) |
| Lokasyon kilidi | — | **yok** (Q-6, karar 2026-11-06): 0181 defter posting'ini bin bazında durdurmaz, MOD-0173'e kilit seam'i eklenmez |
| Barkod / tarama | MOD-0182 (MOD-0365'e bağlı — plan `:78`) | v1'de yok; opak `scanRef` kapısı (Q-12, karar 2026-11-06) |
| Dalga planlama | MOD-0180 | yok |
| Değerleme / maliyet etkisi | MOD-0173 (değerleme) | v1'de yok (Q-19, karar 2026-11-06) |
| AI Assist (Summarize / Extract / Recommend / Route) | Blueprint AI kapıları | v1'de yok (Q-14, karar 2026-11-06); FU-0181-AI |
| ABC sınıfı ve otomatik döngü üretimi | TBD (ABC verisinin sahibi ölçülmedi) | v1'de elle planlama (Q-2, karar 2026-11-06); FU-0181-ABC |
| Onay iş akışı / e-imza | MOD-0023 / MOD-0022 | v1'de kullanılmaz: onay modül içidir (Q-4), e-imza yok (Q-5) |
| MOD-0173 elle `COUNT_GAIN` / `COUNT_LOSS` girişi | MOD-0173 | bugünkü izinle aynen kalır; 0181 yeni izin eklemez, MOD-0173'e dokunmaz; elle hareketleri yalnız okuma tarafında "Elle" olarak ayrıştırır (Q-21 = A, §2.4) |

### 2.3 Sınır kuralları
1. **İkinci bakiye yok.** 0181'in hiçbir varlığı `OnHand` / `Available` / `Reserved` adlı alan taşımaz; servis genelindeki mimari test
   bu adları yalnız defter projeksiyonlarına izin verir (`c101e22fa:INVT/Architecture/SingleSystemOfRecordArchitectureTests.cs:124-142`).
   Satırdaki `ExpectedQuantity` bir **sayım kanıtıdır**: anlık görüntü anında bir kez yazılır, sonra hiçbir hareketle güncellenmez,
   başka modül tarafından okunmaz, stok kararı vermez (AC-3, AC-4).
2. **Stok yalnız defterin olağan yolundan değişir.** 0181 kodu `IInventoryLedgerRepository`'ye, `inventory_transactions` /
   `inventory_balances` adlarına referans vermez; okumalar Persistence katmanında `InventoryCollections.*` sabitleriyle **yalnız `Find`**
   yapar (emsal `c101e22fa:INV/Persistence/Warehouse/WarehouseStockReads.cs:14-44`, `c101e22fa:INV/Persistence/Quarantine/QuarantineLedgerReads.cs:126-136`);
   tek yazma kapısı `CycleCountMovementPoster` → `InternalMovementPostingService` (emsal `c101e22fa:INV/Application/Features/Warehouse/Services/WarehouseMovementPoster.cs:14-21`).
3. **Fark mutlak değil, delta olarak** post edilir: hareket miktarı = |fark|; bakiye "sayılana eşitlenmez". Böylece onay ile posting
   arasındaki sonraki hareketler düzeltmeyi bozmaz (§8.4).
4. **Aynı doğrulamalar defterindir:** negatif stok, rezervasyon kapsamı (FU03), lot durumu, seri sayısı, idempotency kuralları
   INVENTORY'nindir; 0181 onları yeniden yazmaz, ret kodunu olduğu gibi iletir (AC-28).
5. Her okuma ve yazma kiracı + şirket (`TenantId` + `LegalEntityId`, sunucuda çözülür) kapsamındadır (`domain-config.md` DEC-INV-18).
6. 0181 yalnız `COUNT_GAIN` ve `COUNT_LOSS` yazar; başka hareket türü yazmaz (AC-29).

### 2.4 MOD-0173 elle `COUNT_*` hareketlerinin 0181 görünümünde ayrışması (Q-21 = A)
**Karar (sahip, Beste, 2026-11-06; r2 teyidi):** MOD-0173'ün elle hareket türleri arasındaki `COUNT_GAIN` / `COUNT_LOSS`
(`SCE/MOD-0173-inventory-ledger-valuation.md:714-717`, "Manual movement types (7)") **bugünkü izinle aynen kalır**: `POST /api/inventory/movements`,
`[HasPermission(InventoryPermissions.CreateMovements)]` = `inventory.movements.create` (`c101e22fa:INV/Api/Controllers/InventoryController.cs:27-28`;
sabit `c101e22fa:INV/Infrastructure/Authorization/InventoryPermissions.cs:14`). **Yeni izin eklenmez, MOD-0173'e dokunulmaz, XMC yok.**
Gerekçe: `inventory.movements.create` yayımlanmış bir anahtardır; PKS-001 §2 yayımlanmış anahtarın verdiği erişimin yeniden adlandırmadan
daraltılmasını yasaklar (`.antigravity/rules/permission-key-standard.md` §2). **Sayım ekranı asıl yoldur**; elle `COUNT_*` onay / dört göz /
anlık görüntü yönetişiminin dışındadır ve 0181 bunu yalnız **görünür kılar**.

- **Ölçüm (`c101e22fa`, salt okuma):** defter hareketi kaynak alanlarını taşır — `SourceModule`, `SourceType`, `SourceDocumentId`,
  `SourceLineId` (`c101e22fa:INV/Domain/Entities/InventoryTransaction.cs:56-62`). Değer HTTP gövdesinden okunur
  (`c101e22fa:INV/Api/Contract/MovementRequestReader.cs:111`); `Features/Inventory/**` ve `Domain/Rules/**` altında `SourceModule` için bir
  izin listesi / doğrulama bulunmadı (`git grep SourceModule`; çıkarım: alan çağıranın beyanıdır). Web'in elle hareket ekranı
  `sourceModule = "MOD-0173"`, `sourceType = "MANUAL_MOVEMENT"` yazar (`c101e22fa:frontend/Diten.Web/Models/Inventory/InventoryListAdapter.cs:22`,
  `c101e22fa:frontend/Diten.Web/Models/Inventory/MovementRules.cs:15`, `:286-287`); MOD-0173-FU01 hareket geçmişi "Automatic"i
  `SourceModule != "MOD-0173"` ile ayırır (`InventoryListAdapter.cs:185`, `:230`).
- **0181 sınıflandırma kuralı (yalnız okuma tarafı farkı; yazma yok; r4 — iki yönlü, 02/F-2):** aynı kiracı + şirketteki bir `COUNT_GAIN` /
  `COUNT_LOSS` defter hareketi H, 0181 görünümünde **"Sayım"** sayılır ⇔ bir 0181 satırı L için **iki yön de** tutar:
  1. *Hareketten satıra:* `H.IdempotencyKey` = `L.Adjustment.IdempotencyKey` (`cycle-count:{L.Id:D}`, işlem 1'de yazılır) **ve**
     `H.SourceModule = "MOD-0181"`, `H.SourceLineId` = `L.Id`, `H.SourceDocumentId` = `L.CountId`. Anahtar hareket üstünde saklanır
     (`c101e22fa:INV/Domain/Entities/InventoryTransaction.cs:77`) ve kiracı + şirkette tekildir (`c101e22fa:INV/Persistence/InventoryIndexConfiguration.cs:34-35`).
  2. *Satırın kendi kaydından harekete:* `L.Adjustment.Status = Posted` ise `L.Adjustment.TransactionId` = `H.Id` (resolve `AcceptHolder`'la
     `Posted` olan satır dahil — tutucunun kimliği yazılır); `L.Adjustment.Status = Pending` ise `H.CreatedAt ≥ L.Adjustment.FirstAttemptAt`
     (işlem 1'de, posting'ten önce yazılır — böylece `Pending` satırın commit olmuş kendi hareketi "Sayım" görünür, F-4, ama satırdan önce
     yazılmış bir hareket görünmez); `L.Adjustment.Status` `IntegrityError` ya da `Refused` ise ya da `Adjustment` yoksa **eşleşme yoktur**.
  Neden iki yön: `POST /api/inventory/movements` `sourceModule`, `sourceLineId`, `sourceDocumentId` ve `Idempotency-Key`'i çağıran olarak
  beyan edebilir (kaynak alanları `c101e22fa:INV/Api/Contract/MovementRequestReader.cs:111-114`; anahtar başlıktan,
  `c101e22fa:INV/Api/Controllers/InventoryController.cs:33`). Böyle bir hareket 0181 posting'inden önce yazılmışsa 0181'in
  posting'i `KeyReusedDifferentPayload` → `IntegrityError` olur (AC-26) ve hareket **eşleşmiş sayılmaz**: görünümde "Elle" + "kaynak beyanı
  uyuşmuyor" kalır; yalnız yetkili `resolve-integrity` `AcceptHolder` kararı onu satırın düzeltmesi olarak kabul ederse (`Posted`,
  `TransactionId` = H) "Sayım" olur. Diğer her
  `COUNT_*` hareketi **"Elle"**dir ve `SourceModule` / `SourceType` / `CreatedBy` olduğu gibi gösterilir. `SourceModule = "MOD-0181"` beyanı tek
  başına "Sayım" yapmaz (alan çağırandan gelir): 0181 kaydıyla eşleşmeyen böyle bir hareket "Elle" + **"kaynak beyanı uyuşmuyor"** işaretiyle
  görünür.
- **Nerede görünür:** Variance Trace listesi kaynak süzgeci taşır — `GET /count-variances?source=count|manual|all` (varsayılan `count`); `manual`
  satırları salt okunur defter hareketleridir (tarih, depo / bin, SKU, lot, tür, miktar, `TransactionNumber`, `SourceModule` / `SourceType`,
  kullanıcı), eylem düğmesi yoktur. Cycle Count Dashboard'da seçili depoda son 31 günün elle `COUNT_*` hareket sayısı KPI'ı (AC-40). Evidence Pack'te sayım
  kapsamındaki bin'lerde `SnapshotAt` → kapanış arası elle `COUNT_*` hareketleri ayrı bölüm (AC-43). İzin `cycle-count.variances.read`
  (dashboard KPI'ı `cycle-count.counts.read`, Evidence `cycle-count.evidence.*`); yeni anahtar yok.
- **Okuma yolu:** 0181 Persistence'ta defter koleksiyonu üzerinde yalnız `Find` (§2.3 kural 2 — `InventoryCollections.*` sabitleri,
  `IInventoryLedgerRepository` yok); kiracı + şirket yüklemi zorunlu. **Index ölçümü (`c101e22fa:INV/Persistence/InventoryIndexConfiguration.cs:29-58`):**
  hareket koleksiyonunda `MovementType` üzerinde index **yok**; var olanlar arasında `ix_tenant_le_tolocation` (`:45`),
  `ix_tenant_le_fromlocation` (`:48`), `ix_tenant_le_item_postingdate` (`:38`), `ix_tenant_le_source_document` (`:43`). Bu yüzden
  `source=manual|all` sorgusu **depo (`warehouseId`) + tarih aralığı (≤ 31 gün) zorunlu** çalışır ve deponun bin'leri üzerinden bin index'lerini
  kullanır (`COUNT_GAIN` → `ToLocationId`, `COUNT_LOSS` → `FromLocationId`); Evidence Pack ve satır okumaları zaten bin kapsamlıdır. Büyük
  depoda bu sorgunun süresi ölçülmedi (DL-3 ilk ölçümü). 0181 kendi başına defter index'i eklemez; MOD-0173'e index talebi Q-21 = A
  ("MOD-0173'e dokunulmaz") ile çeliştiği için ancak sahip kararıyla açılır.
- **Fark hesabına etkisi:** elle `COUNT_*` hareketi de olağan bir defter hareketidir; anlık görüntü ile giriş arasında olursa
  `MovementsSinceSnapshot`'a girer (§8.4) ve `MovementDuringCount` bayrağını yakar. Böylece aynı farkın elle ve sayımla iki kez düzeltilmesi
  onaylayıcıya görünür.

## 3. Owned Objects

| Nesne | Dilim | Koleksiyon (öneri) | Not |
|---|---|---|---|
| `CycleCount` | DL-1 | `wms_count_counts` | Değişebilir baş kayıt, `Version` (If-Match); durum makinesi §8.3 |
| `CycleCountLine` | DL-1 (anlık görüntü), DL-2 (giriş, fark), DL-3 (düzeltme) | `wms_count_lines` | Satır başına bir anahtar: (lokasyon, SKU, seviye, lot, stok statüsü); gömülü `Adjustment` |
| `CycleCountEvent` | DL-1 | `wms_count_events` | Insert-only zaman çizelgesi; yerel GxP izi (§8.11) |
| `CycleCountBinClaim` | DL-1 | `wms_count_bin_claims` | Açık sayımın bin talebi (F-6): release'te kapsamdaki **her** bin için (boş bin dahil) yazılır, `Closed` / `Cancelled`'da `Open = false`; §4.7 |
| `CycleCountSettings` | DL-3 (Q-3) | `wms_count_settings` | Şirket başına tek kayıt: tolerans, yeniden sayım sınırı, satır sınırı |
| `CountEvidenceExport` | DL-5 | `wms_count_evidence_exports` + `wms_count_evidence_files` | Insert-only; expiry / recall kanıt dışa aktarımı emsali |
| Koleksiyon sabitleri | DL-1 | `CycleCountCollections` (0181 Persistence) | `wms_` öneki MOD-0178'in `WarehouseCollections`'ıyla **paylaşılmaz**; ayrı sınıf (Q-22: sayım 0181'in kendi kaydı, `wms_tasks` kullanılmaz) |

Koleksiyon öneki `wms_count_*` önerisidir (Blueprint Placement "Domain App (WMS)"); `wms_` adları mimari testin süzgecinde zaten
tanınır (`c101e22fa:INVT/Architecture/SingleSystemOfRecordArchitectureTests.cs:104`). Kesin ad DL-1'in ilk ölçümüyle sabitlenir.

**Komutlar (yazma, 16 — r3: `DeleteCycleCountCommand` kalktı, Draft iptali soft delete'tir, F-1):** `CreateCycleCountCommand`,
`UpdateCycleCountCommand`, `BulkDeleteCycleCountCommand`, `ReleaseCycleCountCommand` (anlık görüntü + bin talebi), `CancelCycleCountCommand`
(Draft'ta soft delete, sonrasında iptal durumu), `RecordCountLineCommand`, `AddCountLineCommand` (bulunan stok),
`SubmitCycleCountCommand`, `ApproveCountVarianceCommand`, `RejectCountVarianceCommand`, `RequestCountRecountCommand`,
`RetryCountAdjustmentCommand`, `ResolveCountAdjustmentIntegrityCommand`, `ReconcilePendingCountAdjustmentCommand` (yalnız sweeper),
`UpdateCycleCountSettingsCommand` (Q-3), `CreateCountEvidenceExportCommand` (DL-5).

**Sorgular:** `GetCycleCountListQuery`, `GetCycleCountByIdQuery`, `GetCycleCountLineListQuery`, `GetCycleCountEventListQuery`,
`GetCycleCountDashboardQuery`, `GetCountVarianceListQuery` (`Source` = `count` \| `manual` \| `all` — §2.4), `GetCountVarianceByIdQuery`, `GetCycleCountSettingsQuery`,
`GetCountEvidenceExportListQuery`, `GetCountEvidenceExportFileQuery`.

**API (taban `/api/warehouse` — Q-15 = A, karar 2026-11-06; yol adları sözleşme taslağında kesinleşir). r3, F-1 sahip kararı A (Beste,
2026-11-06): PUT / DELETE yok, komut uçları; tek adlı istisna `PUT /count-settings`:**
`GET/POST /cycle-counts` · `GET /cycle-counts/{countId}` · `POST /cycle-counts/{countId}/update` · `POST /cycle-counts/bulk-delete` ·
`POST /cycle-counts/{countId}/release` · `POST /cycle-counts/{countId}/cancel` (Draft'ta soft delete) · `GET /cycle-counts/{countId}/lines` ·
`POST /cycle-counts/{countId}/lines` · `POST /cycle-counts/{countId}/lines/{lineId}/count` · `POST /cycle-counts/{countId}/submit` · `GET /cycle-counts/{countId}/events` ·
`GET /cycle-counts/dashboard` · `GET /count-variances` (`?source=count|manual|all`, §2.4) · `GET /count-variances/{lineId}` · `POST /count-variances/{lineId}/approve` ·
`POST /count-variances/{lineId}/reject` · `POST /cycle-counts/{countId}/recount` (seçili satırlar, §8.5 — r5, SB1/F-1) · `POST /count-variances/{lineId}/retry` ·
`POST /count-variances/{lineId}/resolve-integrity` · `GET /count-settings` · `PUT /count-settings` (**tek PUT istisnası**, AC-51) · DL-5: `POST /cycle-counts/{countId}/evidence-exports` ·
`GET /count-evidence-exports` · `GET /count-evidence-exports/{exportId}/file`.

**Controller tabanı (r4, 02/F-5):** `CycleCountsController`, `CountVariancesController`, `CountEvidenceExportsController` üçü de
`[Route("api/warehouse")]` taşır; eylem şablonları yol parçasını tam yazar (`[HttpPost("cycle-counts/{countId}/update")]`,
`[HttpPost("cycle-counts/{countId}/lines/{lineId}/count")]`, `[HttpGet("count-variances")]`, `[HttpPut("count-settings")]` …). Emsal
`c101e22fa:INV/Api/Controllers/Warehouse/PutawayTasksController.cs:23` (`[Route("api/warehouse")]`), `:75`
(`[HttpPut("putaway-tasks/{taskId}")]`). Bekçi rota adını `{Controller}:{şablon}` olarak kurar
(`c101e22fa:INVT/Architecture/LedgerImmutabilityArchitectureTests.cs:143`); tek PUT istisnasının adı bu yüzden tam olarak
`CountVariancesController:count-settings`'tir — ayar eylemi başka controller'a ya da başka tabana taşınırsa istisna satırı da paket
revizyonuyla değişir.

**Frontend rotaları:** `/Warehouse/CycleCounts` (Cycle Count Dashboard), `/Warehouse/CycleCounts/Sheet/{countId}` (sayım formu, nav değil),
`/Warehouse/CountVariances` (Variance Trace), `/Warehouse/CountEvidenceExports` (Evidence Pack, DL-5).

**İzinler:** §14.

## 4. Entity Fields

Tüm varlıklar InventoryService `EntityBase`'inden türer: `Id`, `TenantId`, `LegalEntityId`, `CreatedAt`, `UpdatedAt`, `Version` (int),
`IsDeleted`, `DeletedAt` (`c101e22fa:INV/Domain/Entities/EntityBase.cs:9-27`). `TenantId` / `LegalEntityId` sunucuda çözülür; gövde ya da
sorguda gelirse 400 (MOD-0178 §4 deseni). Kullanıcı alanı `EntityBase`'de yoktur; gereken varlık kendi alanını taşır (`CreatedBy`).
Miktarlar SKU'nun **baz biriminde** decimal string (float yok, en çok 6 ondalık). Zamanlar UTC.
**Alan adı yasağı:** hiçbir 0181 varlığında `OnHand`, `Available`, `Reserved` adlı özellik yok (§2.3 kural 1).

### 4.1 CycleCount
| Alan | Tip | Kural |
|---|---|---|
| `Number` | string | Görünen kod `{ŞİRKET}-CNT-{000001}` (RCS-001, OTOMATİK; üretici MOD-0178 geçici portu → MOD-0040-FU02, Q-7 = B); kiracı genelinde tekil `(TenantId, Number)`; değiştirilemez |
| `WarehouseId` | uuid | LOCATION `Warehouse`, `Active`, şirket kapsamında — **form alanı 1** |
| `CountType` | enum | `Cycle` (seçili kapsam) \| `Full` (deponun bütün stoklanabilir düğümleri); `Spot` türü yok — Q-1 = A — **form alanı 2** |
| `Blind` | bool | kör sayım: beklenen miktar submit'e kadar hiçbir cevapta yok (§8.2); `CountType`'tan ayrı bayrak — Q-1 = A — **form alanı 3** |
| `ScopeLocationIds` | uuid[] | `Cycle`'da 1..200 düğüm (`StorageLocation` \| `Zone` \| `Bin`), her biri `WarehouseId`'nin yolunda; `Full`'da boş — **form alanı 4** |
| `ScopeSkuIds` | uuid[] | 0..200; boş = kapsamdaki bütün SKU'lar — **form alanı 5** |
| `PlannedDate` | date | ≥ bugün (UTC) — **form alanı 6** |
| `AssignedTo` | uuid \| null | sayan kullanıcı; kullanıcı dizini okuması (MOD-0178 `IWarehouseAssigneeDirectory` emsali; 0181 kendi portunu açar) — **form alanı 7** |
| `Note` | string \| null | ≤ 500 — **form alanı 8** |
| `Status` | enum | §8.3 |
| `SnapshotAt` | datetime \| null | `Release` işleminin başladığı UTC an, **0181'in `TimeProvider`'ından** (DI `TimeProvider.System`, emsal `c101e22fa:INV/Api/Warehouse/WarehouseServiceCollectionExtensions.cs:29`). Defter `CreatedAt`'i **ayrı saattir** — `DateTimeOffset.UtcNow` (`c101e22fa:INV/Application/Features/Inventory/Services/InternalMovementPostingService.cs:408`); üretimde ikisi aynı sistem saatini okur, testte yalnız 0181 saati kaydırılabilir (r5, SB1/F-3). Sonra değişmez (§8.2) |
| `SnapshotTransactionIds` | uuid[] | `Release`'in snapshot okumasında görülen, kapsam bin'lerine dokunan ve `CreatedAt ≥ SnapshotAt − W` (W = 10 dk) olan defter hareketleri; anlık görüntüye **dahil** oldukları için §8.4 farkı onları dışlar; sonra değişmez (F-5, F-12) |
| `ScopeBinIds` | uuid[] | `Release`'te kapsam düğümlerinin stoklanabilir alt ağacından hesaplanır, sonra değişmez |
| `RecountOfId` | uuid \| null | yeniden sayımda kaynak sayım (§8.5); yeniden sayımın sekiz alanının kaynağı §8.5 tablosundadır (r5, SB1/F-1) |
| `RecountExcludedKeys` | anahtar[] | yalnız yeniden sayım sayımında: release'in snapshot okumasında kapsam bin'leri × kapsam SKU'larında `OnHand ≠ 0` olan ama **seçilmemiş** anahtarlar (bin, SKU, seviye, lot, statü); bu anahtarlar için bulunan satır 422 `COUNT_LINE_OUT_OF_SCOPE` (r6, SB2/F-2); sonra değişmez |
| `CreatedBy`, `SubmittedBy`, `SubmittedAt`, `CancelledBy`, `CancelledAt`, `CancelReason` | — | sunucu yazar |
| `IdempotencyKey`, `RequestFingerprint` | string | yaratma isteğinin anahtarı (8–100) — tekil `(TenantId, LegalEntityId, CreatedBy, IdempotencyKey)` (MOD-0178 §4.4 deseni) |

**form_field_count = 8** (yukarıdaki kalın sekiz alan) → `golden_reference: slim` (≤ 8; `module-pack-standard.md` §3).
**Slim / Compact kararı (r1, yeniden sayıldı):** Q-1 = A (`Cycle` + `Full`, `Blind` ayrı bayrak) `Blind`'ı ayrı alan olarak tutar; Q-8 = A
(yalnız `AVAILABLE`) "tutulan stoğu da say" alanı eklemez. Kalan kararların hiçbiri yaratma formuna alan eklemez (Q-3 / Q-11 / Q-24
şirket ayarıdır, form değil; Q-6 kilit alanı yok). Sonuç: **8 alan → slim, değişmedi.** Sayı sınırdadır: yaratma formuna eklenecek her yeni
alan compact'a geçiş ve paket revizyonu demektir (§19.3).

### 4.2 CycleCountLine
| Alan | Tip | Kural |
|---|---|---|
| `CountId` | uuid | baş kayıt |
| `LocationId`, `WarehouseId` | uuid | bin düzeyi |
| `ItemId`, `SkuId`, `SkuLevel` | — | PRODUCT-MASTER kimliği |
| `LotId` | string \| null | lot kontrollü SKU'da zorunlu; `Found` satırda MOD-0174'te kayıtlı lot olmalı (Q-10 = A) |
| `StockStatus` | enum | v1'de yalnız `AVAILABLE` satır olur ve post edilir (Q-8 = A) |
| `BaseUomId` | string | baz birim |
| `Origin` | enum | `Snapshot` (anlık görüntüden) \| `Found` (sayımda bulunan; beklenen 0) \| `Recount` (yeniden sayımın seçili anahtarı; beklenen = anlık görüntüdeki bakiye, 0 olabilir — §8.5) |
| `RecountOfLineId`, `RecountDepth` | uuid \| null, int | yeniden sayımda kaynak satır ve zincir derinliği (ilk sayım 0; yeni satır = kaynak + 1); `RecountDepth ≥ MaxRecounts` olan satır yeniden sayılamaz (409 `COUNT_RECOUNT_LIMIT`) (r5, SB1/F-1) |
| `ExpectedQuantity` | decimal string | anlık görüntüde bir kez yazılır; `Found` satırda `0`; **güncellenmez** |
| `CountedQuantity` | decimal string \| null | ≥ 0; `Counted` ile yazılır |
| `CountedBy`, `CountedAt` | — | sunucu yazar; `CountedAt` = girişin sunucu zamanı |
| `MovementsSinceSnapshot` | decimal string \| null | `Submit`'te hesaplanır: aynı anahtarda `SnapshotAt` → `CountedAt` arası net defter hareketi (§8.4) |
| `ExpectedAtCount` | decimal string \| null | `ExpectedQuantity + MovementsSinceSnapshot` |
| `VarianceQuantity` | decimal string \| null | `CountedQuantity − ExpectedAtCount` |
| `MovementDuringCount` | bool | §8.4 bayrağı (Q-6 = B) |
| `SnapshotDrift` | bool | `Submit`'te §8.4 bakiye denklemi tutmazsa `true`: satır **farkı ne olursa olsun (0 dahil)** `AwaitingApproval`'a gider, `NoVariance` olamaz, tolerans almaz, `approve` 409 `COUNT_SNAPSHOT_DRIFT`, yalnız `recount` / `reject` (F-5, F-12; r4 02/F-1) |
| `SerialControlled` | bool | `Release` / `Add`'de PRODUCT-MASTER'dan yazılır; `true` ise fark v1'de post edilmez (Q-10 = A, §8.9) |
| `Status` | enum | §8.3 satır durumları |
| `Decision` | gömülü \| null | `{ Kind: Approved \| Rejected \| Recount, Source: User \| Tolerance, By?, At, Reason }` — tolerans onayında `Source = Tolerance`, `By = null`; ekranda ve kanıtta etiket saklanan metin değil, `CycleCount.Decision.Source.{Source}` yerelleştirme anahtarıdır (7 dil; r5, SB1/F-2); `resolve-integrity` kararı `{ Kind: AcceptHolder \| Reject, By, At, Reason, HolderTransactionId }` olarak ayrıca yazılır (F-12) |
| `Adjustment` | gömülü \| null | `{ MovementType: COUNT_GAIN \| COUNT_LOSS, Quantity, IdempotencyKey, Status: Pending \| Posted \| Refused \| IntegrityError, TransactionId?, TransactionNumber?, RefusalCode?, RefusalDetails?, TransactionDate, PostingDate, Attempts, FirstAttemptAt, LastAttemptAt }`; `FirstAttemptAt` işlem 1'de (posting'ten önce) bir kez yazılır, değişmez — §2.4 eşleşmesinin `Pending` yönü (r4, 02/F-2) |
| `ScanRef` | string \| null | opak; MOD-0182 doldurur, v1 doğrulamaz (Q-12 = A) |
| `Version` | int | If-Match |

### 4.3 CycleCountEvent
Insert-only (`wms_count_events`). Alanlar: `CountId`, `LineId?`, `Seq` (sayım içinde artan), `Kind` (`Created`, `Updated`,
`Released`, `Cancelled` (`Data.SoftDeleted` Draft iptalinde ve toplu silmede `true`; toplu silmede ayrıca `Data.Bulk = true` — r4 02/F-4:
ayrı `Deleted` türü yok, aynı etki tek türle izlenir), `LineCounted`, `LineAdded`, `Submitted`, `VarianceComputed`, `Approved`, `Rejected`, `RecountRequested`,
`AdjustmentPending`, `AdjustmentPosted`, `AdjustmentRefused`, `AdjustmentIntegrityError`, `IntegrityResolved`, `Closed`), `ActorUserId`,
`At`, `RequestOp`, `IdempotencyKey?`, `RequestFingerprint?`, `Data` (önceki / sonraki değerler, ret kodu, `TransactionNumber`).
İlgili iş yazımıyla **aynı Mongo işleminde** yazılır; yazılamazsa iş yazımı geri alınır; silinmez (MOD-0178 §8.8 "Yerel GxP izi" deseni).
**Kör sayım ve olay verisi (F-13):** `Released` olayının `Data`'sı yalnız sayıları taşır (bin sayısı, satır sayısı, `SnapshotAt`), satır başına
beklenen miktar **hiçbir sayımda** yazılmaz; `LineCounted` / `LineAdded` yalnız sayılan miktarı taşır. `Blind = true` sayımda `Submit`'ten önce
`GET …/events` cevabında beklenen miktar, hareket farkı ya da fark alanı yoktur (AC-15). `VarianceComputed` olayı `Submit`'te yazılır.
**Olay izdüşümü (r5, SB1/F-6):** `Blind = true` sayımda `Submitted` / `VarianceComputed` / karar olaylarının `Data`'sındaki beklenen, hareket farkı ve
fark alanları **submit sonrasında da** yalnız `cycle-count.variances.read` sahibine döner; yalnız `cycle-count.counts.read` taşıyan çağırana
(Sayan rolü: `counts.read` + `counts.record`) bu alanlar JSON'da yazılmaz — satır sayısı ve durumlar görünür. Saklanan olay değişmez; süzme
okuma izdüşümündedir.

### 4.4 CycleCountSettings
Şirket başına tek kayıt (Q-3 = A): `ToleranceAbsolute` (decimal string, varsayılan `0`), `TolerancePercent` (0–100, varsayılan `0`),
`MaxRecounts` (varsayılan 2, Q-11 = A), `MaxLinesPerCount` (varsayılan 2000, ayarlanabilir, Q-24 = A), `Version`. Kayıt yoksa varsayılanlar
geçerlidir (her fark onay ister). Değer eşiği alanı yok (Q-3 = A, Q-19 = A).

### 4.5 CountEvidenceExport
DL-5. `CountId`, `Format` (`Pdf` \| `Csv` — Q-18 = A), `Language` (dosyanın çizildiği dil), `RequestedLanguage` (istenen dil; PDF İngilizceye
düştüyse farklıdır), `RequestedBy`, `RequestedAt`, `FileId`, `Sha256`, `Status` (`Ready` \| `Failed`). Insert-only; dosya
baytları ayrı koleksiyonda (emsal `expiry_evidence_exports` / `expiry_evidence_files`, `c101e22fa:INVT/Architecture/SingleSystemOfRecordArchitectureTests.cs:47-50`).

**Dil kuralı (r5, SB1/F-2):** dil, dışa aktarma isteğinin `Accept-Language` başlığının birincil alt etiketidir; 7 dilden (en, tr, fr, es, zh, ar,
ru) biri değilse `en` (emsal `c101e22fa:INV/Api/Controllers/Expiry/ExpiryController.cs:256`, `INV/Application/Features/Expiry/ExpiryEvidenceText.cs:17`,
`:24-28`). Metin tek kaynaktan: `CycleCountEvidenceText_{lang}.resx` (7 dil, sınıfın yanında gömülü; anahtarlar `CountPdf.*` dosyaya özgü,
`CycleCount.Status.*`, `CycleCount.Decision.*`, `CycleCount.Decision.Source.*` Web resx'iyle aynı ad ve değer; eksik anahtar anahtarın kendisini
döner — emsal `ExpiryEvidenceText.cs:8-13`, `:37`). Durum, karar ve kaynak değerleri dosyaya **kod olarak** girer ve anahtarla çevrilir;
saklanan serbest metin yalnız kullanıcı gerekçeleridir. PDF yalnız gömülü yazı tipinin çizdiği dillerde çizilir (emsal `PdfLanguages` = en, tr, fr,
es, ru — `ExpiryEvidenceText.cs:20`, `:31`); zh / ar istenirse PDF İngilizce üretilir ve başına İngilizce bir not + istenen dil kodu yazılır
(emsal `ExpiryEvidencePdfRenderer.cs:35-39`, `:69-75`); `Language = en`, `RequestedLanguage = zh|ar` kaydedilir. CSV yazı tipi sınırı taşımaz,
istenen dilde üretilir. Dil dosyanın parçasıdır: başka dil yeni bir dışa aktarma isteğidir (yeni kayıt, yeni `Sha256`).

### 4.6 Indexes
Kiracı + şirket önce (MOD-0178 §4.6 deseni):
- `wms_count_counts`: tekil `(TenantId, Number)`; tekil `(TenantId, LegalEntityId, CreatedBy, IdempotencyKey)` (kısmi, anahtar varsa);
  `(TenantId, LegalEntityId, Status, PlannedDate)`; `(TenantId, LegalEntityId, WarehouseId, Status)`.
- `wms_count_lines`: `(TenantId, LegalEntityId, CountId)`; tekil `(TenantId, LegalEntityId, CountId, LocationId, SkuId, SkuLevel, LotId, StockStatus)`;
  tekil kısmi `(TenantId, LegalEntityId, Adjustment.IdempotencyKey)`; `(TenantId, LegalEntityId, Status, Adjustment.Status)` (Variance Trace,
  sweeper). (r2'deki `CountOpen` index'i kalktı — çakışma bin talebiyle zorlanır, F-6.)
- `wms_count_bin_claims`: **tekil kısmi** `(TenantId, LegalEntityId, BinId)`, `PartialFilterExpression { Open: true }`; `(TenantId, LegalEntityId, CountId)`.
- `wms_count_events`: `(TenantId, LegalEntityId, CountId, Seq)` tekil.
- `wms_count_settings`: tekil `(TenantId, LegalEntityId)`.

### 4.7 CycleCountBinClaim (F-6)
`wms_count_bin_claims`. Alanlar: `BinId`, `CountId`, `Open` (bool), `ClaimedAt`, `ReleasedAt?`, `TransferredFromCountId?`. Kurallar:
- `Release` işleminde kapsamdaki **her** `ScopeBinIds` bin'i için bir talep yazılır — stoksuz (satırsız) bin dahil. Tekil kısmi index iki açık
  talebe izin vermez; eşzamanlı iki release'te ikincisinin yazımı tekil index ihlaliyle düşer → 409 `COUNT_SCOPE_OVERLAP`, kaybedenin hiçbir
  talebi / satırı / olayı kalmaz (aynı işlem; ihlal eşlemesi emsali `c101e22fa:INV/Persistence/Warehouse/WarehouseTaskRepository.cs:130`).
- Sayım `Closed` ya da `Cancelled` olduğunda kendi (`CountId` = kendisi) açık talepleri aynı işlemde `Open = false`, `ReleasedAt` olur
  (soft — kayıt silinmez).
- `RequestCountRecountCommand`, seçili satırların bin'lerindeki talepleri aynı işlemde yeni sayıma **devreder** (`CountId` değişir,
  `TransferredFromCountId` yazılır, `Open` kalır); böylece yeniden sayım kendi kaynağıyla çakışmaz ve üçüncü bir sayım araya giremez.
  Devir **bin bazındadır** (r5, SB1/F-1): seçili satırların bin'lerinin hepsi devredilir — Found kökenli seçili satırın bin'i de (o bin kaynağın
  `ScopeBinIds`'inde olduğu için talebi vardır). Aynı bin'de **seçilmemiş** kaynak satırları kaynak sayımda kalır ve kararları (onay / ret /
  retry) talep gerektirmeden sürer; kaynak `Closed` olduğunda yalnız hâlâ kendinde olan talepleri bırakır. Kaynak satırın bu sırada post
  edilen düzeltmesi yeni sayımın anlık görüntüsünden sonraysa onun farkına olağan hareket olarak girer (§8.4).
- Talep bir stok kaydı değildir (miktar taşımaz) ve hareketi engellemez (Q-6).

## 5. Repo Scope

| Yol | Ne | Dilim |
|---|---|---|
| `services/Diten.InventoryService/src/Diten.InventoryService.Domain/CycleCount/{Entities,Enums,Rules,Repositories}/` | varlıklar, durum / fark / tolerans kuralları (saf) | DL-1, DL-2, DL-3 |
| `services/Diten.InventoryService/src/Diten.InventoryService.Application/Features/CycleCount/` | ortak: `CycleCountContract.cs`, `CycleCountErrorCodes.cs`, `CycleCountCentralAudit.cs`, `Ports/`, `Services/` (poster, anlık görüntü, fark hesabı, posting motoru) | DL-1…DL-3 |
| `…/Application/Features/CycleCounts/` | Golden Slim: Commands, Queries, Handlers/CommandHandlers, Handlers/QueryHandlers, Validators, `CycleCountModels.cs` | DL-1, DL-2 |
| `…/Application/Features/CountVariances/` | aynı yapı (onay / ret / yeniden sayım / retry / resolve / ayarlar) | DL-3 |
| `…/Application/Features/CountEvidenceExports/` | aynı yapı | DL-5 |
| `services/Diten.InventoryService/src/Diten.InventoryService.Persistence/CycleCount/` | depolar, `CycleCountCollections`, index yapılandırması, defter okumaları (`Find`), sweeper hosted service `PendingCountAdjustmentReconcilerHostedService` — **yalnız** `ReconcilePendingCountAdjustmentCommand`'ı `IMediator` ile gönderir, kendi `WithTransactionAsync` / `EnlistAsync`'i yoktur (emsal `c101e22fa:INV/Persistence/Warehouse/PendingConfirmationReconcilerHostedService.cs:62`); bu yüzden `CentralAuditDeclarationTests.cs:83-86` sweeper listesi değişmez (F-18) | DL-1…DL-3 |
| `services/Diten.InventoryService/src/Diten.InventoryService.Api/Controllers/CycleCount/` | `CycleCountsController`, `CountVariancesController`, `CountEvidenceExportsController` — üçü de `[Route("api/warehouse")]`, şablon tam yol parçası (§3, 02/F-5) | DL-1…DL-3, DL-5 |
| `services/Diten.InventoryService/src/Diten.InventoryService.Api/CycleCount/` | `CycleCountingManifestProvider`, `CycleCountServiceCollectionExtensions` | DL-1 |
| `services/Diten.InventoryService/src/Diten.InventoryService.Infrastructure/Authorization/CycleCountPermissions.cs` | izin sabitleri | DL-1 |
| `services/Diten.InventoryService/tests/Diten.InventoryService.Tests/CycleCount/` | birim, entegrasyon, mimari testler | her dilim |
| `frontend/Diten.Web/Views/Warehouse/{CycleCounts,CountVariances,CountEvidenceExports}/`, `frontend/Diten.Web/Controllers/`, `frontend/Diten.Web/wwwroot/assets/js/Warehouse/…`, `frontend/Diten.Web/Resources/Views/Warehouse/…` | ekranlar, proxy controller'lar, JS, resx (7 dil) | DL-4, DL-5 |
| `frontend/Diten.Web/Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx`, `frontend/Diten.Web/Resources/PageHelpResource.{en,tr,fr,es,zh,ar,ru}.resx` | ortak Web kaynakları — **yalnız eklemeli anahtar**: nav (`Nav.Module.CYCLECOUNTING`, `Nav.Page.CYCLECOUNTS`, `Nav.Page.COUNTVARIANCES`, `Nav.Page.COUNTEVIDENCE`) ve sayfa yardımı (`Help.{KOD}.*`, §25); mevcut anahtar değişmez (r5, SB1/F-8) | DL-4, DL-5 |
| `services/Diten.InventoryService/src/Diten.InventoryService.Application/Features/CycleCount/CycleCountEvidenceText.cs` + `CycleCountEvidenceText_{en,tr,fr,es,zh,ar,ru}.resx` (aynı klasör, ana derlemeye gömülü kaynak; uydu derleme yok) | Evidence Pack metninin tek kaynağı (§4.5) — emsal `c101e22fa:INV/Application/Features/Expiry/ExpiryEvidenceText.cs:8-13`, `:17`, `:20`, `:24-37` ve `Features/Expiry/ExpiryEvidenceText_{lang}.resx` (r6, SB2/F-3) | DL-5 |
| `frontend/Diten.Web.Tests/Warehouse/CycleCountEvidenceTextParityTests.cs` (yeni) | Web ile servis arasında paylaşılan anahtar parite bekçisi: servis ailesi 7 dosya ve aynı anahtar seti; paylaşılan anahtarlar (`CycleCount.Status.*`, `CycleCount.Decision.*`, `CycleCount.Decision.Source.*`) Web'in `Resources/Views/Warehouse/CountVariances/CountVariancesIndex.{lang}.resx` ailesiyle iki yönde aynı ad ve değer, 7 dilde — emsal `c101e22fa:frontend/Diten.Web.Tests/Recall/EvidenceTextParityTests.cs:9-11`, `:36`, `:62`, `:86`; o dosya **değişmez** (XMC gerekmez) (r6, SB2/F-3) | DL-5 |
| `frontend/Diten.Web.Tests/Warehouse/CycleCountL10nAndHelpTests.cs` (yeni) | 0181'in kendi L10n / yardım testi: nav anahtarları 7 dilde, sayfa listesi (`CYCLECOUNTS`, `COUNTSHEET`, `COUNTVARIANCES`, `COUNTEVIDENCE`) yardım adımlarıyla — emsal `c101e22fa:frontend/Diten.Web.Tests/Warehouse/WarehouseL10nAndHelpTests.cs:88`, `:93-95`; 0178 testi **değişmez** (XMC gerekmez) | DL-4, DL-5 |
| `docs/analysis/contracts/drafts/wms-count-bundle-v1-proposal.md` | WMS-COUNT-BUNDLE taslağı (contract-first; dondurma ayrı CT adımı) | DL-1 öncesi / ilk adım |

**Başka modülün dosyalarına yalnız eklemeli seam'ler (XMC-001 — her biri dokunmadan önce sahibine sorulur):**

| Dosya (ölçüm `c101e22fa`) | Bugün | Gereken ekleme | Sahip | Dilim |
|---|---|---|---|---|
| `INVT/Architecture/SingleSystemOfRecordArchitectureTests.cs` | `:68-80` koleksiyon bildirimleri; `:87-99` `declared` listesi; `:104` `wms_` öneki zaten tanınır; `:115-119` `GetCollection` argüman önek listesi (Inventory / Trace / Recall / Warehouse / Quarantine / Expiry) | (1) `:68-80`'e `CycleCountCollections.All` için `Assert.Equal` (bin talepleri dahil, DL-5'te kanıt koleksiyonları ayrı liste); (2) `:87-99` `declared`'a `.Concat(CycleCountCollections.All)`; (3) **`:115-119` önek listesine `arg.StartsWith("CycleCountCollections.")`** (F-2); `Only_the_ledger…` listesi (`:138-141`) **değişmez** | MOD-0173 (MVP-1 CT, Beste) | DL-1, DL-5 |
| `INVT/CentralAudit/CentralAuditDeclarationTests.cs` | `:41` `Assert.Equal(87, …)`; `:48-56` manifest sağlayıcı listesi; `:83-86` sweeper istisnaları; `:116` `Assert.Equal(13, seen)` | sayı 87 + dilimin 0181 yazma komutları (toplam 16); listeye `CycleCountingManifestProvider`; `:116` 0181 depolarının `WithTransactionAsync` callback'leri kadar; `:83-86` **değişmez** (sweeper işlem açmaz, F-18) | MOD-0173 (MVP-1 CT, Beste) | DL-1, DL-2, DL-3, DL-5 |
| `INVT/Expiry/ExpiryQuarantineTypeExemptionTests.cs` | `:25-39` poster çağrı yerleri satırla sabit; `:117`, `:120` çağrı yeri yalnız `_poster.PostAsync(` dizgesiyle bulunur; `:124` çağrı listesi assert'i; `:127-134` `InternalMovementPostingService` adını taşıyan dosyalar (0175 + 0178) | `Mod0181StockDoor` ikilisi (`:37-39` deseni: çağrı yeri `…/Features/CycleCount/Services/CycleCountPostingEngine.cs:{satır}` + poster `…/Features/CycleCount/Services/CycleCountMovementPoster.cs`); **değişen assert satırları** `:124` (`.Append(Mod0181StockDoor.PosterCall)`) ve `:133-134` (beklenen listeye `Mod0181StockDoor.InternalPostingUser`); 0175 / 0178 girdileri değişmez (F-7) | MOD-0176 (MVP-1 CT, Beste) | DL-3 |
| `INV/Api/Program.cs` | `:46-59` manifest kayıtları | `CycleCountingManifestProvider` + `AddCycleCount()` (kompozisyon kökü; SHA ile sabitlenmez — standard §13) | MOD-0173 (MVP-1 CT, Beste) | DL-1 |
| `INV/Infrastructure/Middleware/InventoryScopeResolutionMiddleware.cs` | `:57-61` `ScopedBasePaths` (`/api/warehouse` dahil) | **değişmez** — Q-15 = A (karar 2026-11-06): uçlar `/api/warehouse` altında, mevcut taban kapsar | MOD-0173 (MVP-1 CT, Beste) | — |
| `INV/Domain/Warehouse/Rules/WarehouseRecordCodeRules.cs` (+ belge yorumu `INV/Application/Features/Warehouse/Ports/IWarehouseRecordCodeAllocator.cs:10-17`) | `:14-25` `TypePrefixes` = PUT / PCK / OUT / PKG; `IsKnownTypePrefix` `:30`, `Format` `:36` ve sayaç `INV/Persistence/Warehouse/WarehouseRecordCodeAllocator.cs:38` bilinmeyen öneki `ArgumentException` ile reddeder; port dosyası türleri yalnız yorumda sayar (F-3) | `CycleCount = "CNT"` sabiti + `TypePrefixes` listesine `CNT`; port belge yorumuna `CNT` — **Q-7 = B geçerli** (karar 2026-11-06, r2 teyidi): eklemeli, XMC-001 ile, sahip Beste. Q-22'nin "MOD-0178'e dokunulmaz" kapsamı **yalnız görev modelidir** (`WarehouseTask*`, `wms_tasks`) — bu kayıt kodu portu o kapsamda değildir | MOD-0178 (MVP-1 CT, Beste) | DL-1 |
| `services/Diten.AuthService/**` rol şablonu (`DefaultRolePermissionTemplate`, `EntitlementPermissionSyncService` — MOD-0178 §14.2 ölçümü) | — | sayan / sayım sorumlusu / onaylayıcı rol önerisi (Q-4 = A) | AuthService — Ali (Auth) (`SCE/MOD-0178-putaway-picking-packing.md:2108`, `:2915`) | ayrı WP |
| `INVT/Architecture/LedgerImmutabilityArchitectureTests.cs` | `:137-171` `No_controller_in_the_service_exposes_put_or_delete`: her PUT / DELETE controller + şablonla sabit; `:160` başka DELETE yasak; `:168-170` kalan PUT listesi donmuş; ilke "PUT yalnız ana veri, asla stok kaydı" (`:130-135`) | **tek eklemeli istisna** (F-1 sahip kararı A): `:167`'den sonra `Assert.Single(routes, r => r.Verb == "PUT" && r.Route == "CountVariancesController:count-settings")` + `routes.RemoveAll(…)` (emsal `:147-159`); yorum: "WMS-COUNT-BUNDLE updateCycleCountSettings — şirket sayım ayarı, ana veri benzeri, asla stok"; başka 0181 PUT / DELETE eklenmez — ilke ve `:160`, `:168-170` değişmez | MOD-0173 (MVP-1 CT, Beste) | DL-3 (uç DL-3'te doğar) |
| `gateway/**` | `/api/warehouse/{everything}` → 5067 (`c101e22fa:gateway/Diten.ApiGateway/ocelot.json:1153-1161`) | yalnız 0181 uç kapsama testi; `ocelot.json` değişmez (Q-15 = A) | integration-agent | DL-6 |

## 6. Protected Paths
- `.antigravity/**` (kullanıcı onayı; RCS-001 §3 tablosuna `CNT` satırı bu yüzden ayrı sahip onayıdır — Q-7 = B kararı bu satırı yazmaz, ayrı adım).
- PKS-001 §4 sahiplik tablosuna (`.antigravity/rules/permission-key-standard.md:94-103`) `cycle-count.*` satırının yazılması da korunan yol
  değişikliğidir — ayrı sahip onayı (F-17), RCS-001 §3 `CNT` satırı gibi; `inventory.*` ve `warehouse.*` de tabloda yok, bu yüzden geliştirme
  engeli değildir.
- **İzlenen `.antigravity/**` kapısı (r4, 02/F-7):** iki satır — PKS-001 §4 `cycle-count.*` ve RCS-001 §3 `CNT`. **Onaylayan:** Beste
  (kullanıcı onayı — AGENTS.md Çekirdek madde 6, `.antigravity/**` değişikliği kullanıcı onayı ister). **Yazan:** ayrı bir WP, bu onayla; geliştirme
  dilimleri `.antigravity/**`'a yazmaz. **Kapanış adımı:** modül PR'ı (Q-23 tek çalışma dalının 0181 PR'ı) açılmadan önce; paket onayını ve
  dilim başlangıcını engellemez. İzleme: §18 hazırlık listesindeki işaretsiz madde.
- `gateway/Diten.ApiGateway/**/ocelot.json` (yalnız integration-agent).
- `services/Diten.Building.Blocks/**` (BL-501 olduğu gibi — MOD-0178 §8.8).
- MOD-0173 defter kodu (`INV/Application/Features/Inventory/**`, `INV/Persistence/Repositories/InventoryLedgerRepository.cs`, `INV/Domain/Rules/**`) —
  0181 **çağırır**, değiştirmez; §5 tablosundaki seam'ler (test / kompozisyon; Q-7 = B için MOD-0178 Domain dosyası `WarehouseRecordCodeRules.cs` + port belge yorumu — F-3) dışında MOD-0173 / 0174 / 0175 /
  0176 / 0177 / 0178 dosyası yok. MOD-0178 görev kodu (`WarehouseTask*`, `wms_tasks`) değişmez (Q-22). MOD-0173 izin / hareket uç kodu
  (`InventoryPermissions.cs`, `InventoryController.cs`, `InventoryLedgerManifestProvider.cs`) ve MOD-0173-FU01 ekranları değişmez (Q-21 = A, r2).
- Donmuş sözleşmeler (`docs/analysis/contracts/*.openapi.yaml`, `record-code-allocate.md`).
- Başka domain servisleri; `services/Diten.AuthService/**` (ayrı WP); Archive; `_Layout.cshtml`.

## 7. Dependencies

| Bağımlılık | Tür | Durum (ölçüm) | Kullanım | Değişiklik | Sahip |
|---|---|---|---|---|---|
| MOD-0173 defter + `InternalMovementPostingService` | HARD (süreç içi) | var — `c101e22fa:INV/Application/Features/Inventory/Services/InternalMovementPostingService.cs:35,82`; idempotency önce (`:96-102`) | `COUNT_GAIN` / `COUNT_LOSS` posting; kilit yok (Q-6) | yok (çağırma); elle `COUNT_*` bugünkü izinle kalır, 0181 dokunmaz (Q-21 = A, §2.4) | MVP-1 CT (Beste) |
| MOD-0173 `IPostingKeyLookup` | HARD | var — `c101e22fa:INV/Application/Features/Inventory/Ports/IPostingKeyLookup.cs:6-58` | Pending kurtarma (NotCommitted / Committed / KeyReused) | yok | MVP-1 CT (Beste) |
| MOD-0173 bakiye ve hareket okuması | HARD (okuma) | bakiye `Find` emsali `WarehouseStockReads.cs:14-44`; hareket `Find` emsali `QuarantineLedgerReads.cs:126-136`; konum index'leri `c101e22fa:INV/Persistence/InventoryIndexConfiguration.cs:45,48,74` | anlık görüntü, `MovementsSinceSnapshot`, elle `COUNT_*` ayrışması (kaynak alanları `InventoryTransaction.cs:56-62`, §2.4) | yok (0181 Persistence'ta yeni okuma) | MVP-1 CT (Beste) |
| MOD-0173 mimari / denetim testleri | test seam | §5 tablosu | koleksiyon bildirimi, denetim sayısı | **yalnız eklemeli, XMC-001** | MVP-1 CT (Beste) |
| MOD-0173-FU02 LOCATION | HARD | canlı (MOD-0178 §7 `:590`) | kapsamı stoklanabilir bin'lere açma | yok | MVP-1 CT (Beste) |
| MOD-0173-FU03 rezervasyon | HARD (davranış) | `COUNT_LOSS` AVAILABLE azalışıdır, ayrılmış stoğu açıkta bırakamaz → 422 `INSUFFICIENT_STOCK` (`SCE/MOD-0173-FU03-inventory-lot-location-reservation.md:385-386`; kod `c101e22fa:INV/Persistence/Repositories/InventoryLedgerRepository.cs:306-330`, `InternalMovementPostingService.cs:198-212`) | ret iletimi; uzlaştırma §8.7 | yok; FU-03-COUNT kararı Q-9 = A — 0181 rezervasyona dokunmaz (`FU03 :1262`) | MVP-1 CT (Beste) |
| MOD-0174 TRACE | HARD | lot seçici yalnız inbound (`SCE/MOD-0174-lot-serial-tracking.md:396`) | lot / seri satırları | yok (Q-10 = A) | MVP-1 CT (Beste) |
| MOD-0175 karantina | davranış | inbound → QUARANTINE / QI hareketi bir hold açar (`c101e22fa:INV/Application/Features/Quarantine/Services/QuarantineIntake.cs:45-61`; `QuarantineLedgerReads.cs:128-131` `COUNT_GAIN` dahil); REVERSAL hold'u `Voided` yapar (`SCE/MOD-0175-FU01-quarantine-hold-source-reversal.md:791`); tutulan kovadan MOD-0175 dışı çıkış hayalet kayıt (`…FU01…:1120-1124`) | Q-8 = A: tutulan kovalar sayılmaz / post edilmez | yok | MVP-1 CT (Beste) |
| MOD-0176 FEFO / expiry | muafiyet | `COUNT_GAIN` / `COUNT_LOSS` muaf (`c101e22fa:INV/Domain/Expiry/Rules/FefoRules.cs:177-183`; `SCE/MOD-0176-expiry-fefo-management.md:347-349`) | — | test seam (§5) | MVP-1 CT (Beste) |
| MOD-0177 recall | muafiyet | `COUNT_*` muaf, "count truth" (`c101e22fa:INV/Domain/Recall/Rules/RecallExitRule.cs:9-10`; `SCE/MOD-0177-recall-readiness.md:547`) | — | yok | MVP-1 CT (Beste) |
| MOD-0178 S1 | okuma / XMC | lokasyon rolleri `Receiving` / `Staging` (`c101e22fa:INV/Domain/Warehouse/Enums/WarehouseEnums.cs:7-11`); görev türleri yalnız `Putaway` / `Pick` (`…/WarehouseTaskEnums.cs:5-9`); Staging farkı için çıkış yolu "sayım (MOD-0181)" (`SCE/MOD-0178-putaway-picking-packing.md:1580-1582`); 0181 kendi namespace'ini açar (`:2062-2064`) | rota ailesi onayı (Q-15 = A, dosya değişmez), geçici sayaca `CNT` (Q-7 = B); görev modeli **kullanılmaz** (Q-22 — kapsamı yalnız görev modeli, r2) | yalnız `WarehouseRecordCodeRules.TypePrefixes`'e (+ port belge yorumu) eklemeli `CNT` (XMC-001, sahip Beste; F-3) | MVP-1 CT (Beste) |
| MOD-0040-FU02 RCS-001 | SOFT (Q-7 = B — geçiş hedefi) | paket `ready-for-dev`, `approval_status: pending`, `code_start: yok` (`execution/domains/platform-shared-services/module-packs/MOD-0040-FU02-record-code-service.md:1-25`); sözleşme `RECORD-CODE-ALLOCATE 1.0.0 FROZEN` (`docs/analysis/contracts/record-code-allocate.md:1-5`); WMS türleri onun DL-8'i (`…FU02…:1639`, `:1848`) | `CNT` kodu | `CNT` türünün DL-8'e eklenmesi (öneri) | Beste (K2) |
| MOD-0018 RBAC + AuthService rol şablonu | HARD | `[HasPermission]` + manifest; rol şablonu ölçümü MOD-0178 §14.2 | izinler, roller | rol şablonu ayrı WP (XMC) | Ali (Auth) |
| BL-501 merkezi denetim | HARD | InventoryService'te var — `c101e22fa:INV/Api/Program.cs:66` (`RequireEnlistment`); defter izi `tests/architecture/audit-ledger/Diten.InventoryService.md:12` (`inventory-merkezi-iletim`, yol b) | §21 | yok | Building.Blocks korunan yol; sahip TBD |
| MOD-0023 onay iş akışı | bağımlılık DEĞİL (v1) | emsal `WorkflowApprovalPort` (`c101e22fa:INV/Application/Features/Quarantine/Services/QuarantineWorkflow.cs:21`, port `QuarantinePorts.cs:15-24`) | kullanılmaz — Q-4 = A (karar 2026-11-06), onay modül içi | — | — |
| MOD-0022 e-imza | bağımlılık DEĞİL (v1) | emsal `IRecallSignature` (`…/Features/Recall/Ports/IRecallSignature.cs:24`) | kullanılmaz — Q-5 = A (karar 2026-11-06), e-imza yok | — | — |
| MOD-0048 gerekçe kodu | bağımlılık DEĞİL (v1) | defter `MovementReason`'ı opak tutar, doğrulamaz (`c101e22fa:INV/Domain/Entities/InventoryTransaction.cs:21-22`) | v1 sabit opak kod `CYCLE_COUNT_VARIANCE` (Q-17 = A); MOD-0048 listesi gelince bağlanır (FU-0181-REASON) | yok | TBD (MOD-0048 sahibi) |
| MDM tüzel kişilik `Code` | HARD (numara öneki) | MOD-0178 M-2 yolu (`SCE/MOD-0178-putaway-picking-packing.md:598`) | `{ŞİRKET}` | yok | MDM |
| PRODUCT-MASTER (MOD-0290) | HARD | posting doğrulaması `MovementMasterDataValidator` (`InternalMovementPostingService.cs:41`) | baz birim, lot / seri kontrolü | yok | MDM |
| WMS-COUNT-BUNDLE | HARD (contract-first) | yok (0 eşleşme) | sözleşme taslağı | bu paket | supply-chain-execution (Beste) |
| MOD-0182 / MOD-0365 barkod | bağımlılık DEĞİL (v1) | plan `:78` | Q-12 = A: yalnız opak `scanRef` | — | TBD |
| Gateway | Q-15 = A | `ocelot.json:1134-1161` (`c101e22fa`) | §15 — mevcut `/api/warehouse/{everything}` | `ocelot.json` değişmez; yalnız kapsama testi | integration-agent |

**XMC-001 özeti:** 0181 yukarıdaki başka-modül dosyalarına **yalnız eklemeli** dokunur; her biri dokunmadan önce sahibine sorulur ve kabul
kaydına yazılır. Sahip: MOD-0173 / FU02 / FU03 / 0174–0178 → MVP-1 CT (Beste) — Q-7 `CNT` portu dahil; Q-21 = A ile MOD-0173'e seam yok (r2);
AuthService → Ali (Auth); RCS → Beste (K2). MOD-0023 / 0022 v1'de kullanılmaz (Q-4 / Q-5 = A); MOD-0048 v1'de bağlanmaz (Q-17 = A),
sahibi TBD (yalnız FU-0181-REASON için).

## 8. Runtime Constraints

### 8.1 Servis ve kapsam
- Servis `Diten.InventoryService`, port **5067** (`AGENTS.md:81`; `domain-config.md` OD-5 satırı). Web (5001) yalnız Gateway (5000) üzerinden
  çağırır; tarayıcı servis portuna gitmez.
- MongoDB (repo deseni); her yazım `WithTransactionAsync` içinde; olay + iş yazımı + merkezi denetim enlist'i aynı işlemde (§8.11).
- Kiracı + şirket: `TenantId` token'dan, `LegalEntityId` `X-Legal-Entity-Id`'den sunucuda çözülür (scope middleware,
  `c101e22fa:INV/Infrastructure/Middleware/InventoryScopeResolutionMiddleware.cs:57-61`); başka kiracının / şirketin kaydı **404**
  (`.antigravity/rules/multi-tenancy.md:54`).
- Silme: DELETE ucu yok (F-1). `Draft` sayımın `POST …/cancel`'ı (ya da `bulk-delete`) soft delete'tir (`IsDeleted`, `DeletedAt`, durum
  `Cancelled`); `Release` sonrası `cancel` yalnız iptal durumudur (silinmez). Olaylar, bin talepleri ve kanıt dışa aktarımları silinmez.
- Ayar yazımı `PUT /count-settings` servisin tek 0181 PUT'udur (ana veri benzeri şirket ayarı; AC-51); başka 0181 PUT / DELETE yoktur.

### 8.2 Beklenen miktar anlık görüntüsü
1. `Release` (yalnız `Draft`'tan): kapsam düğümleri LOCATION'dan stoklanabilir, `Active` bin'lere açılır → `ScopeBinIds`. Bin sayısı ya da
   satır sayısı `MaxLinesPerCount`'u (varsayılan 2000) aşarsa 422 `COUNT_SCOPE_TOO_LARGE` (Q-24 = A); hiç bin yoksa 422 `COUNT_SCOPE_EMPTY`.
2. Aynı bin başka **açık** sayımın (`Released` \| `Counting` \| `Submitted`) kapsamındaysa 409 `COUNT_SCOPE_OVERLAP` (Q-6 = B). **Zorlama
   (F-6):** bin talebi kaydı (§4.7) — release kapsamdaki her bin için (stoksuz bin dahil) talep yazar, tekil kısmi index ikinci açık talebi
   reddeder; eşzamanlı iki release'ten yalnız biri başarılı olur. Bu yasak yalnız iki sayımın aynı bin'i sayımını engeller; defter hareketini **engellemez** — lokasyon kilidi yoktur, depo durmaz (Q-6).
3. Bakiye okuması: şirketin kapsam bin'lerindeki `OnHand > 0` satırları, `ScopeSkuIds` süzgeciyle; v1'de stok statüsü `AVAILABLE`
   (Q-8 = A). Her satır için bir `CycleCountLine` (`Origin = Snapshot`, `ExpectedQuantity` = satırın `OnHand`'i). Okuma yalnız `Find`
   (emsal `WarehouseStockReads.cs:27-38`).
4. **Tutarlılık mekanizması (r3, sabit — F-5):**
   - **Ölçüm (`c101e22fa`):** defter bir posting'in bakiye satırını ve hareket kaydını **tek Mongo işleminde** yazar
     (`INV/Persistence/Repositories/InventoryLedgerRepository.cs:175-178` `WithTransactionAsync`; bakiye güncellemesi `:612-631` — `OnHand`,
     `Version` +1, `LastMovementId`); servisteki depolar `TransactionOptions(ReadConcern.Snapshot, WriteConcern.WMajority)` desenini kullanır
     (`INV/Persistence/Warehouse/WarehouseTaskRepository.cs:127`, `QuarantineRepository.cs:233`). Hareketin `CreatedAt`'i uygulamada, commit'ten
     önce yazılır (bakiye `UpdatedAt = transaction.CreatedAt`, `:629`).
   - **Kural:** `Release` tek bir `ReadConcern.Snapshot` işleminde (a) kapsam bakiyelerini, (b) kapsam bin'lerine dokunan ve
     `CreatedAt ≥ SnapshotAt − W` olan hareketlerin kimliklerini okur, (c) satırları, bin taleplerini ve olayı yazar. Snapshot okuması nedeniyle
     her defter işlemi ya **tamamen** görünür (bakiyede + kimlik listesinde) ya hiç görünmez; görünenler `SnapshotTransactionIds`'e yazılır.
     W = **10 dakika** (sabit; çıkarım: sürücünün `WithTransactionAsync` yeniden deneme süresi 120 sn civarıdır, ölçülmedi — W bunun üstünde
     seçildi; pencereyi aşan geç commit'i aşağıdaki denklem yakalar).
   - **Kapalı-başarısız:** snapshot işlemi açılamaz / okunamazsa 503 `COUNT_INVENTORY_UNAVAILABLE`, release yazılmaz.
   - **Test kancası (r5, SB1/F-3):** release okuması Persistence'ta (a) bakiye okumasından **sonra**, (b) hareket kimliği okumasından **önce**
     `ICycleCountReleaseProbe.AfterBalanceReadAsync(CancellationToken)`'ı çağırır; üretim kaydı `NoopCycleCountReleaseProbe` (hiçbir şey yapmaz),
     testler bu noktada posting enjekte eder (AC-52 (a)). Kanca iki okumanın arasında olduğu için "ayrı `Find`'ler" sabotajında hareket bakiyede
     görünmez ama kimlik listesinde görünür ve test kırmızıya döner.
5. **Kör sayım (`Blind = true`):** `ExpectedQuantity`, `ExpectedAtCount`, `VarianceQuantity` alanları `Submit`'ten önce **hiçbir** cevapta
   (satır listesi, sayım formu, sayım detayı, dashboard, olay listesi `GET …/events` — F-13, §4.3) yoktur — JSON'da alan yazılmaz; yetkiye göre değişmez. `Submit`'ten sonra yalnız
   `cycle-count.variances.read` sahibi görür (Q-1 = A).
6. Anlık görüntü sayım kanıtıdır, bakiye değildir (§2.3 kural 1). `Release`'ten sonra hiçbir yol `ExpectedQuantity`'yi yazmaz (AC-4).

### 8.3 Durum makinesi
**Sayım (`CycleCount.Status`):**

| Durum | Geçiş | Komut | Koşul |
|---|---|---|---|
| `Draft` | → `Released` | `ReleaseCycleCountCommand` | §8.2 |
| `Draft` | → `Cancelled` + soft delete (`IsDeleted`, `DeletedAt`) | `CancelCycleCountCommand` (`POST …/cancel`) / `BulkDeleteCycleCountCommand` | gerekçe zorunlu (toplu silmede de); bin talebi yoktur; ikisi de aynı `Cancelled` + `SoftDeleted` olayını yazar (02/F-4) |
| `Released` | → `Counting` | ilk `RecordCountLineCommand` / `AddCountLineCommand` | — |
| `Released` \| `Counting` | → `Submitted` | `SubmitCycleCountCommand` | her `Snapshot` **ve** `Recount` satırı sayılmış (422 `COUNT_LINES_UNCOUNTED`); `Found` satırı sayılı doğar (r6, SB2/F-1) |
| `Released` \| `Counting` | → `Cancelled` (silinmez) | `CancelCycleCountCommand` | gerekçe zorunlu; hiçbir satırda posting yok; bin talepleri `Open = false` |
| `Submitted` | → `Closed` | sistem (son satır son durumuna gelince) | her satır `NoVariance` \| `Rejected` \| `Recounted` \| (`Approved` + `Adjustment.Posted`); bin talepleri `Open = false` |
| `Closed` \| `Cancelled` | son durum | — | her yazma 409 `COUNT_INVALID_STATE` |

**Satır (`CycleCountLine.Status`):** `Open` → `Counted` (giriş; `Submit`'e kadar yeniden girilebilir, If-Match) → `Submit`'te:
`NoVariance` (fark 0 **ve** `MovementDuringCount = false` **ve** `SnapshotDrift = false` — r4, 02/F-1) \| `AwaitingApproval` (fark ≠ 0 **ya da**
`MovementDuringCount = true` **ya da** `SnapshotDrift = true`; drift'li satır farkı 0 olsa da onaysız kapanmaz) → `Approved` (onay ya da tolerans içi — §8.5) \| `Rejected` \|
`Recounted`. `Approved` satırın `Adjustment.Status`'u: `Pending` → `Posted` \| `Refused` \| `IntegrityError`. `Refused` satır için yalnız
`Reject` ya da `Recount` (rezervasyon engelinde ayrıca `Retry` — §8.7); `IntegrityError` için yalnız `resolve-integrity` (F-12):
`AcceptHolder` — anahtarı tutan hareket bu satırın düzeltmesiyle **aynı** (tür, **SKU (`SkuId`)**, **kalem (`ItemId`)**, miktar, bin, lot, statü,
`SourceLineId` — SKU ve kalem r8'de eklendi, ORTA-2 sahip kararı Beste «Ekle» 2026-11-10; uygulama
`LINE:INV/Application/Features/CountVariances/Handlers/CommandHandlers/ResolveCountAdjustmentIntegrityHandler.cs:108-122`) ve ters
kaydedilmemişse `Adjustment.Posted` (tutucunun `TransactionId` / `TransactionNumber`'ı; yeni hareket yok); aynı değilse 409
`COUNT_ADJUSTMENT_INTEGRITY`. `Reject` — satır `Rejected` + gerekçe, `Adjustment.Status` `IntegrityError` olarak kalır (tarihçe), hareket
yok. Her iki sonuç da satırı son duruma getirir; `Closed` koşulu böylece ulaşılabilir. `SnapshotDrift` satırda yalnız `Reject` / `Recount`.

### 8.4 Fark hesabı
`Submit`'te her sayılmış satır için:
- Okuma `ReadConcern.Snapshot` işleminde yapılır (§8.2 madde 4). **Anlık görüntü sonrası hareket** = aynı anahtarın (bin, SKU, seviye, lot,
  statü) `CreatedAt ≥ SnapshotAt − W` olan ve `SnapshotTransactionIds`'te **olmayan** hareketleri. Zaman ölçütü `CreatedAt`'tir, `PostingDate`
  değil (posting tarihi geriye atılabilir).
- `MovementsSinceSnapshot` = anlık görüntü sonrası hareketlerden `CreatedAt ≤ CountedAt` olanların net etkisi (gelen +, giden −).
- **Bakiye denklemi (F-5):** `ExpectedQuantity + Σ(anlık görüntü sonrası hareketlerin tümü, üst sınır yok) = bugünkü bakiye OnHand` aynı
  snapshot okumasında denetlenir. Tutmazsa (pencereyi aşan geç commit, projeksiyon yeniden anahtarlama, saat kayması) satır
  `SnapshotDrift = true` olur: satır **farkı ne olursa olsun (0 dahil)** `AwaitingApproval`'a gider, `NoVariance` olamaz, tolerans uygulanmaz,
  `approve` 409 `COUNT_SNAPSHOT_DRIFT`, yalnız `recount` / `reject` — fark sessizce yanlış post edilmez, drift'li satır da onaysız kapanmaz
  (AC-52; r4, 02/F-1).
- `ExpectedAtCount = ExpectedQuantity + MovementsSinceSnapshot`; `VarianceQuantity = CountedQuantity − ExpectedAtCount`.
- `MovementDuringCount = true`: anahtara `SnapshotAt`–`CountedAt` arasında en az bir hareket dokunduysa (Q-6 = B, karar 2026-11-06). Bayraklı
  satır fark 0 olsa bile `AwaitingApproval`'a gider (tolerans uygulanmaz); onaylayıcı yeniden sayım isteyebilir.
- `Found` satırda beklenen 0'dır; `MovementsSinceSnapshot` aynı kuralla hesaplanır.
- Elle `COUNT_*` hareketleri (MOD-0173 elle giriş, §2.4) olağan hareket gibi `MovementsSinceSnapshot`'a girer ve `MovementDuringCount`'u yakar;
  0181 onları dışlamaz, yalnız görünümde "Elle" olarak etiketler (Q-21 = A).
- Hareket okuması 0181 Persistence'ta `Find` ile yapılır (emsal `QuarantineLedgerReads.cs:126-136`; konum index'leri
  `InventoryIndexConfiguration.cs:45,48`); okunamazsa ya da snapshot işlemi açılamazsa 503 `COUNT_INVENTORY_UNAVAILABLE`, `Submit` yazılmaz.

### 8.5 Onay ve eşik
- **Eşik (Q-3 = A, karar 2026-11-06):** `|VarianceQuantity| ≤ ToleranceAbsolute` **ve** `|VarianceQuantity| / ExpectedAtCount × 100 ≤ TolerancePercent` (beklenen 0
  ise yüzde koşulu sağlanmaz) ve `MovementDuringCount = false` ve `SnapshotDrift = false` ve satır seri kontrollü değil (Q-10 = A, §8.9) → satır `Submit`'te `Approved` (`Decision.Source = Tolerance`, `By = null`; etiket yerelleştirme anahtarı `CycleCount.Decision.Source.Tolerance`, saklanan metin değil — r5, SB1/F-2) ve posting
  başlar. **Varsayılan tolerans 0'dır: ayar yazılmadıkça her fark onay ister.** Değer eşiği v1'de yok — InventoryService Domain'inde
  değerleme alanı yok (`git grep -i "unitcost|movingaverage|valuation" c101e22fa -- …Domain`: 0 eşleşme) (Q-3, Q-19).
- **Onay (Q-4 = A, karar 2026-11-06):** modül içi `ApproveCountVarianceCommand`, izin `cycle-count.variances.approve`, "Onaylayıcı" rolü
  (AuthService WP). MOD-0023 iş akışı v1'de kullanılmaz. Blueprint "approvals optional" der (satır 182 L).
- **Dört göz (Q-5 = A, karar 2026-11-06):** zorunlu — onaylayan, satırın `CountedBy`'ı ve sayımın `SubmittedBy`'ı olamaz → 403 `COUNT_SELF_APPROVAL_FORBIDDEN`
  (emsal `ExpiryRules.SeparationOfDuties`, `c101e22fa:INV/Domain/Expiry/Rules/ExpiryRules.cs:205`; `RecallRules.cs:211`). Ayarla kapatılamaz;
  e-imza (MOD-0022) v1'de yok. **r9 (AA-7, D-26):** kural ret kararını da kapsar — satırın `CountedBy`'ı ve sayımın `SubmittedBy`'ı satırı
  **reddedemez** (`AwaitingApproval` ve `Approved` + `Refused` durumlarında) → aynı 403 `COUNT_SELF_APPROVAL_FORBIDDEN`, satır, karar, sürüm ve
  olaylar değişmez. Denetim sırası onaydaki gibidir: sayım durumu, `If-Match`, `CanReject`, sonra dört göz (emsal `ApproveCountVarianceHandler.cs:42-47`).
  **Ölçülen sıra (9b, F-1):** işlem dışında gerekçe (400 `COUNT_REASON_REQUIRED`) → satır (404) → anahtar tekrarı (`CountVarianceLineHandler.cs:40`;
  anahtar arayan kullanıcıya bağlı) → sürüm (`RejectCountVarianceHandler.cs:33`, 409 `COUNT_CONFLICT`); işlem içinde sayım durumu (`:38`, 409
  `COUNT_INVALID_STATE`) → sürüm (`:39`) → `CanReject` (`:40`, 409 `COUNT_INVALID_STATE`) → **dört göz** (DL-7; `:40` ile yazımın başladığı `:41`
  arasına) → yazım. Sonuç: dört göz yalnız ret alabilecek satırda ve güncel sürümle sorulur; `Rejected` (ya da ret almayan başka durumdaki) satırda
  sayana 409 `COUNT_INVALID_STATE`, eski `If-Match` ile 409 `COUNT_CONFLICT` döner, 403 değil (AC-56 (iv), (v));
  aynı kural fonksiyonu kullanılır (`CycleCountDecisionRules.IsSelfApproval`; ad değişebilir, ikinci kopya yazılmaz). `recount` ve
  `resolve-integrity` dört göze tabi değildir (AA-7 kapsam dışı).
- **Ret:** gerekçe zorunlu (≤ 500) → `Rejected`, hareket yok. Sayan ve gönderen reddedemez (r9, dört göz yukarıda).
- **Yeniden sayım (Q-11 = A, karar 2026-11-06; sözleşme r5, SB1/F-1):** yalnız elle tetiklenir (otomatik yeniden sayım yok).
  **Uç:** `POST /api/warehouse/cycle-counts/{countId}/recount` (`CountVariancesController`, izin `cycle-count.variances.recount`, `Idempotency-Key`
  zorunlu, `If-Match` = kaynak sayımın `Version`'ı). **Gövde:** `{ lineIds: uuid[1..200], reason: string, assignedTo?: uuid, plannedDate?: date,
  note?: string }`. Tek işlemde: yeni sayım yaratılır, hemen `Release` edilir (yeni anlık görüntü, §8.2), seçili kaynak satırlar `Recounted` olur,
  bin talepleri devredilir (§4.7). **Yeni sayımın alanları:**

  | Alan | Kaynak |
  |---|---|
  | `WarehouseId` | kaynak sayımdan kopya |
  | `CountType` | her zaman `Cycle` (kapsam seçili satırlardır; kaynak `Full` olsa da) |
  | `Blind` | kaynak sayımdan kopya — istekte verilemez (kör sayımın yeniden sayımı da kördür) |
  | `ScopeLocationIds` | türetilir: seçili satırların bin'leri (tekrarsız); `ScopeBinIds` aynısı |
  | `ScopeSkuIds` | türetilir: seçili satırların SKU'ları (tekrarsız) |
  | `PlannedDate` | istekten; yoksa bugün (UTC, 0181 `TimeProvider`) |
  | `AssignedTo` | istekten; yoksa boş. UI önceki sayandan farklı bir kullanıcıyı **önerir**, sunucu reddetmez (Q-11 = A) |
  | `Note` | istekten (≤ 500); kaynağın notu kopyalanmaz |
  | `Number` | yeni `{ŞİRKET}-CNT-…` numarası (RCS-001, §8.12) |
  | `RecountOfId` | kaynak sayımın `Id`'si |

  **Satır kapsamı:** yeni sayımın anlık görüntü satırları **yalnız seçili anahtarlardır** (bin, SKU, seviye, lot, statü) — aynı bin'deki diğer SKU /
  lotlar satır olmaz; seçili anahtarın bakiyesi 0 ya da yoksa da satır açılır (`Origin = Recount`, `ExpectedQuantity` = anlık görüntüdeki bakiye ya
  da 0). Found kökenli seçili satır böylece yeniden sayılabilir. Her yeni satır `RecountOfLineId` ve `RecountDepth = kaynak + 1` taşır. Yeni sayımda
  bulunan satır eklenebilir (§12 kuralları, `ScopeSkuIds` süzgeci dahil); **ama** anlık görüntüde bakiyesi olan ve seçilmemiş bir anahtar
  (`RecountExcludedKeys` — aynı bin + SKU, farklı lot / seviye / statü) için bulunan satır 422 `COUNT_LINE_OUT_OF_SCOPE` ile reddedilir: o
  anahtarın bakiyesi beklenene girmediği için satır kalıcı `SnapshotDrift`'e düşerdi (r6, SB2/F-2). Anlık görüntüden **sonra** doğan bir
  anahtar (hareketle) bulunan satır olabilir; hareketi farka girer, denklem tutar. Yeni sayımın submit koşulu `Recount` satırlarını da kapsar
  (§8.3; r6, SB2/F-1). **Koşullar:** her `lineId` `{countId}` sayımına ait ve durumu
  `AwaitingApproval` ya da (`Approved` + `Adjustment.Refused`) — aksi 409 `COUNT_INVALID_STATE`; herhangi birinin `RecountDepth ≥ MaxRecounts`
  (varsayılan 2) olması isteğin tamamını 409 `COUNT_RECOUNT_LIMIT` ile reddeder (kısmi yeniden sayım yok); `reason` zorunlu.

### 8.6 Defter kaydı ve kurtarma
- Tek kapı: `ICycleCountMovementPoster` → `InternalMovementPostingService.PostAsync` (`WarehouseMovementPoster.cs:14-21` deseni). Çağrı yeri
  tektir: `CycleCountPostingEngine`'de **`_poster` adlı alan** üzerinden tek `_poster.PostAsync(` (bekçi dizgeyle arar —
  `ExpiryQuarantineTypeExemptionTests.cs:117`, `:120`); `ExpiryQuarantineTypeExemptionTests`'e eklemeli ikili olarak yazılır (§5). Ad bağımsız
  ikinci bekçi: 0181 mimari testi `CycleCount*` klasörlerinde `ICycleCountMovementPoster`'ı yalnız `CycleCountPostingEngine`'in kullandığını ve
  o dosyada tek `.PostAsync(` çağrısı olduğunu ölçer (F-7, AC-29).
- İstek: `movementType` = fark > 0 ise `COUNT_GAIN` (to* = satırın bin'i, `toStockStatus` = satır statüsü, lot), < 0 ise `COUNT_LOSS`
  (from* = bin, `fromStockStatus`, lot; seri kontrollü satır v1'de post edilmez — Q-10 = A, §8.9); `quantity` = |fark|, `uomId` = baz birim;
  `sourceModule = "MOD-0181"`, `sourceType = "CYCLE_COUNT"` (öneri ad; sözleşme taslağında sabitlenir), `sourceDocumentId` = sayım `Id`,
  `sourceLineId` = satır `Id`; `movementReason = "CYCLE_COUNT_VARIANCE"` (sabit opak kod, Q-17 = A);
  `idempotencyKey = cycle-count:{lineId:D}` (48 karakter; sınır 128 — `c101e22fa:INV/Application/Common/InventoryContract.cs:28`).
  Yön kuralları MOD-0173'ündür: inbound from* yasak, outbound kaynak satır `BaseQuantity`'yi kapsamalı (`SCE/MOD-0173-inventory-ledger-valuation.md:225-226`;
  kod `c101e22fa:INV/Domain/Rules/MovementDirectionRules.cs:23,25`; tel adları `WireNames.cs:23-24`; enum `MovementType.cs:19-20`).
- `transactionDate` = satırın `CountedAt`'i, `postingDate` = ilk denemenin UTC günü (Q-19 = A); ikisi ilk denemede yazılır ve her denemede
  bayt-bayt aynıdır (aynı parmak izi — MOD-0178 AC-5 deseni).
- **Kurtarma (MOD-0178 §8.3 deseni, `SCE/MOD-0178-putaway-picking-packing.md:712`):** işlem 1 — `Adjustment.Status = Pending` + olay; posting;
  işlem 2 — `Posted` (TransactionId / Number) ya da `Refused` (kod + details). Sonucu bilinmeyen hata (503, 500, 502, 504, iptal, istisna) →
  `Pending` kalır, cevap 503. `retry` ve sweeper önce `IPostingKeyLookup.LookupAsync` sorar: `Committed` → `Posted` (ikinci hareket yok);
  `NotCommitted` → aynı anahtarla posting; `KeyReusedDifferentPayload` ya da tutucu hareketin ters kaydı varsa → `IntegrityError`.
  **İlk posting'te anahtar çakışması (r5, SB1/F-4):** defter aynı anahtar + farklı gövdeye doğrudan 400 `IDEMPOTENCY_KEY_REUSED` döner
  (`c101e22fa:INV/Application/Features/Inventory/Services/InternalMovementPostingService.cs:28`, `:343`). Bu cevap bir defter **reddi değildir**:
  0181 `Refused` yazmaz, `IPostingKeyLookup`'ı sorar ve `KeyReusedDifferentPayload` → `IntegrityError` + 409 `COUNT_ADJUSTMENT_INTEGRITY`
  (emsal `c101e22fa:INV/Application/Features/PutawayTasks/Services/PutawayPostingEngine.cs:139-143` — kodu ayrı `KeyReused` sonucuna alır).
  Sweeper emsali `c101e22fa:INV/Persistence/Warehouse/PendingConfirmationReconcilerHostedService.cs` — sweeper yalnız komutu gönderir (`:62`),
  işlem komutun deposundadır (F-18).

### 8.7 Rezervasyon uzlaştırması
- `COUNT_LOSS` ayrılmış stoğu açıkta bırakacaksa defter 422 `INSUFFICIENT_STOCK` + `details.level` döner ve bir ret satırı yazar
  (`InternalMovementPostingService.cs:198-212`; FU03 `:385-386`). 0181: `Adjustment.Status = Refused`, `RefusalCode = INSUFFICIENT_STOCK`,
  `RefusalDetails` aynen; hareket yok; Variance Trace'te "rezervasyon engeli" (AC-27).
- **Uzlaştırma (FU-03-COUNT, `FU03 :1262` — "sayım akışının rezervasyon uzlaştırması MOD-0181 paketinde") — Q-9 = A, karar 2026-11-06:** 0181
  rezervasyona dokunmaz; rezervasyonun sahibi (ör. MOD-0178 outbound) bıraktıktan sonra onaylayıcı "Yeniden dene" der (`retry`, aynı
  anahtar — reddedilen posting commit olmadığı için anahtar boştur). Kısmi post (yalnız serbest miktar) ve rezervasyonu 0181'in bırakması
  v1'de **yoktur**.

### 8.8 Karantina ve tutulan stok
- **Karar (Q-8 = A, karar 2026-11-06):** v1 anlık görüntüsü yalnız `AVAILABLE`; `QUARANTINE` / `QUALITY_INSPECTION` / `BLOCKED` kovaları sayım formunda salt okunur
  bilgi olarak gösterilir ve **post edilmez**. Gerekçe: MOD-0175 dışı çıkış hayalet hold bırakır (`…FU01…:1120-1124`, FU-0175-FU01-OUTBOUND).
- `COUNT_GAIN` statüsü satırın statüsüdür: v1'de her zaman `AVAILABLE` (Q-8 = A). "Bulunan stok `QUARANTINE`'e" seçeneği (Q-8 C — MOD-0175
  tam bir hold açardı, `QuarantineIntake.cs:45-61`) v1'de **seçilmedi**; tutulan kovaların sayımı FU-0181-HELD'dir.

### 8.9 Lot ve seri
- Lot kontrollü SKU'da satır lot taşır; `Found` satırda lot zorunludur. `COUNT_GAIN` inbound lot seçicisi MOD-0174 kuralıdır (`SCE/MOD-0174-lot-serial-tracking.md:396`);
  **Karar (Q-10 = A, karar 2026-11-06):** lot düzeyi zorunludur; `Found` satırda MOD-0174'te kayıtlı olmayan lot 422 `COUNT_LOT_UNKNOWN` (öneri kod)
  ile reddedilir, satır yazılmaz (kayıtsız lotu kabul etme seçeneği seçilmedi).
- **Seri kontrollü SKU (Q-10 = A):** v1'de miktar sayılır ve fark hesaplanır, ama fark **post edilmez**. Bu satırda `approve` 422
  `COUNT_SERIAL_NOT_POSTABLE` (öneri kod) döner, hareket yok; onaylayıcı yalnız `reject` (gerekçeyle) ya da `recount` yapabilir. Tolerans içi
  seri satır da otomatik `Approved` olmaz, `AwaitingApproval`'da kalır. Gerekçe: `COUNT_LOSS` seri kimliklerini ister
  (`PostMovementCommand.SerialIds`, `c101e22fa:INV/Application/Features/Inventory/Commands/PostMovementCommand.cs:36`) ve seri listesi girişi
  v1'de yok — seri düzeyi sayım FU-0181-SERIAL.
- Lot durumu retleri (`LOT_BLOCKED`, `LOT_EXPIRED`, …) olduğu gibi `Refused` olur (AC-28).

### 8.10 Muafiyetler
- Recall: `COUNT_GAIN` / `COUNT_LOSS` recall çıkış engelinden muaftır (`RecallExitRule.cs:9-10`; MOD-0177 `:547` "count truth"). 0181 kendi
  recall engeli **eklemez** (AC-34).
- FEFO / expiry kancası: muaf (`FefoRules.cs:177-183`). 0181 FEFO sapma gerekçesi istemez.
- Bu muafiyetler tür bazlıdır; `sourceModule` muafiyet vermez (`FefoRules.cs:174-175`).

### 8.11 Merkezi denetim ve yerel iz
- BL-501 InventoryService'te kurulu: `AddCentralAudit<InventoryCentralAuditScope>(…, RequireEnlistment …)` (`c101e22fa:INV/Api/Program.cs:66`);
  her yazma komutu `ICentralAuditDeclaration` taşır; kategori servisin `MasterData`'sı (`c101e22fa:INV/Application/Common/InventoryCentralAudit.cs:22`);
  `SourceModule` = manifest kodu `CYCLE-COUNTING` (Q-16 = A; MOD-0178 emsali `WarehouseCentralAudit.cs:12-18`).
- Operation adları Platform enum adlarıdır (`c101e22fa:services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit/CentralAuditPlatformValues.cs:37-52`).
- Merkezi kayıt ad ve gövde taşımaz; değerlerin tek yeri `wms_count_events`'tir (MOD-0178 §8.8 ölçümü, `:1026-1037`). Merkezi kayıt yalnız
  **başarılı ve yazan** komutta iletilir; tekrar (replay) ve 0-kayıt 0 bırakır; başarısız komut `Abandoned` (iletilmez).
- Posting'in defter enlist'i 0181 komutunun satırına düşer, ayrı merkezi kayıt doğmaz (MOD-0178 §8.8 `:1052-1056` ölçümü).
- **K2 sınıfı (Q-20 = A, karar 2026-11-06):** sayım düzeltmesi GxP stok kaydıdır; `RequireEnlistment` zaten kapalı-başarısızdır.

### 8.12 Kayıt kodu üretimi
`CycleCount.Number` = `{ŞİRKET}-CNT-{000001}` (RCS-001 biçimi, `.antigravity/rules/record-coding-standard.md:22-31`). `CNT` öneki RCS-001 §3
tablosunda yok (ölçüldü, `:45-70`) ve servis kodunda 0 eşleşme (`git grep '"CNT"\|-CNT-' c101e22fa -- services`). **Üretici — Q-7 = B (karar 2026-11-06):**
MOD-0178'in geçici sayacının izinli tür listesine — `c101e22fa:INV/Domain/Warehouse/Rules/WarehouseRecordCodeRules.cs:14-25` `TypePrefixes` (port
`IWarehouseRecordCodeAllocator.cs:10-17` türleri yalnız belge yorumunda sayar) — `CNT` türü eklenir; bilinmeyen önek `:30` / `:36` ve
`WarehouseRecordCodeAllocator.cs:38`'de reddedildiği için ekleme zorunludur (F-3; XMC-001, eklemeli, sahip Beste; MOD-0178 görev koduna dokunmaz —
Q-22'nin kapsamı yalnız görev modelidir, r2 sahip teyidi) ve FU-0178-RCS-01 geçişiyle birlikte ortak servise (MOD-0040-FU02 DL-8'e `CNT`) taşınır (FU-0181-RCS); RCS-001 §6 "kendi sayacını
yazmaz" — 0181 ayrı sayaç **yazmaz**. RCS-001 §3 tablosuna `CNT` satırı korunan yol değişikliğidir, ayrı sahip onayıdır (§6, §22). Şirket
öneki MDM tüzel kişilik `Code`'u (`^[A-Z]{2,5}$`, aksi 422 `COUNT_COMPANY_CODE_INVALID`; MOD-0178 §22 deseni).

### 8.13 Ekranlar ve Blueprint soft pages
| Blueprint soft page | Ekran | Sayfa kodu | Veri |
|---|---|---|---|
| Cycle Count Dashboard | `/Warehouse/CycleCounts` — KPI kartları (açık sayımlar, onay bekleyen fark, reddedilen / rezervasyon engelli düzeltme, dönem doğruluğu %) + sayım listesi (DataTable) | `CYCLECOUNTS` (nav) | KPI'lar okuma anında hesaplanır, saklanmaz |
| (sayım formu) | `/Warehouse/CycleCounts/Sheet/{countId}` — bin bin satırlar, miktar girişi, "bulunan stok ekle", submit; 375 px zorunlu (Q-12 = A) | `COUNTSHEET` (nav değil) | kör sayımda beklenen yok |
| Variance Trace | `/Warehouse/CountVariances` — fark satırları; süzgeç depo / SKU / lot / tarih / durum / **kaynak** (`Sayım` varsayılan \| `Elle` \| hepsi — §2.4); satırdan defter hareketine (`TransactionNumber`) bağlantı; onay / ret / yeniden sayım / yeniden dene (yalnız `Sayım` satırlarında; `Elle` satırlar salt okunur, "kaynak beyanı uyuşmuyor" işaretiyle) | `COUNTVARIANCES` (nav) | elle `COUNT_*` defterden okunur, saklanmaz |
| Evidence Pack | `/Warehouse/CountEvidenceExports` — sayım başına dışa aktarım listesi ve indirme | `COUNTEVIDENCE` (nav) | DL-5, biçim PDF + CSV (Q-18 = A) |
| (şirket sayım ayarları) | ekran **yok** (v1) — yalnız API: `GET` / `PUT /count-settings`; manifest `ApiPermissions` (`cycle-count.settings.read`, `.configure`), emsal `c101e22fa:INVT/Warehouse/WarehouseRegistrationTests.cs:98-100` (F-11) | — | AC-49 |

### 8.14 Hata kodları
Öneri (`COUNT_` öneki; kesin liste sözleşme taslağında):

| Kod | HTTP | Ne zaman |
|---|---|---|
| `COUNT_NOT_FOUND` / `COUNT_LINE_NOT_FOUND` | 404 | yok, silinmiş, başka kiracı / şirket |
| `COUNT_CONFLICT` | 409 | If-Match uyuşmaz |
| `COUNT_INVALID_STATE` | 409 | durumda izinli olmayan komut |
| `COUNT_SCOPE_EMPTY` / `COUNT_SCOPE_TOO_LARGE` | 422 | §8.2 |
| `COUNT_SCOPE_OVERLAP` | 409 | bin başka açık sayımda ya da eşzamanlı release kaybetti (Q-6 = B, F-6) |
| `COUNT_SNAPSHOT_DRIFT` | 409 | `SnapshotDrift` satırda onay (F-5) |
| `COUNT_LINES_UNCOUNTED` | 422 | submit'te sayılmamış satır |
| `COUNT_QUANTITY_INVALID` | 400 | negatif, > 6 ondalık, sayı değil |
| `COUNT_SELF_APPROVAL_FORBIDDEN` | 403 | dört göz (Q-5 = A): onay **ya da ret** kararı (r9, AA-7 / D-26); `recount` ve `resolve-integrity` dışında |
| `COUNT_LOT_UNKNOWN` | 422 | `Found` satırda MOD-0174'te kayıtlı olmayan lot (Q-10 = A) |
| `COUNT_SERIAL_NOT_POSTABLE` | 422 | seri kontrollü satırda onay — v1'de post edilmez (Q-10 = A) |
| `COUNT_REASON_REQUIRED` | 400 | ret / iptal gerekçesiz |
| `COUNT_RECOUNT_LIMIT` | 409 | zincir `MaxRecounts`'u aşar (Q-11 = A) |
| `COUNT_COMPANY_CODE_INVALID` | 422 | §8.12 |
| `COUNT_RECORD_CODE_UNAVAILABLE` | 503 | sayaç / ortak servis yazılamadı |
| `COUNT_INVENTORY_UNAVAILABLE` | 503 | defter okuması / posting sonucu bilinmiyor |
| `COUNT_ADJUSTMENT_INTEGRITY` | 409 | anahtar başka içerikle kullanılmış / tutucu hareket ters kaydedilmiş |
| `IDEMPOTENCY_KEY_REUSED` | 400 | aynı anahtar, farklı gövde |
| Defter kodları (`INSUFFICIENT_STOCK`, `LOT_BLOCKED`, `LOT_EXPIRED`, `SERIAL_COUNT_MISMATCH`, …) | 422 | aynen iletilir (`Refused`) — **istisna:** posting cevabı 400 `IDEMPOTENCY_KEY_REUSED` `Refused` olmaz, lookup + `IntegrityError` / 409 `COUNT_ADJUSTMENT_INTEGRITY` yoludur (§8.6; r5, SB1/F-4) |
| `COUNT_LINE_OUT_OF_SCOPE` | 422 | bulunan satırın bin'i `ScopeBinIds` dışında ya da SKU'su dolu `ScopeSkuIds` dışında (r5, SB1/F-7) ya da yeniden sayım sayımında anahtarı `RecountExcludedKeys`'te (r6, SB2/F-2) |
| `COUNT_LINE_DUPLICATE` | 409 | bulunan satırın anahtarı sayımda zaten var (r5, SB1/F-7) |
| `COUNT_LOT_REQUIRED` | 400 | lot kontrollü SKU'da lotsuz bulunan satır (r5, SB1/F-7) |

### 8.15 AI Assist
Blueprint AI Tier `Assist`, kullanım Summarize / Extract / Recommend / Route, risk Medium, kapı "Prompt Registry; HITL; Model Registry;
Eval/Drift; Logging" (satır 182 Y–AB). **Karar (Q-14 = A, karar 2026-11-06):** MVP-5 v1 kapsamı **dışında**; hiçbir AI ucu ya da çağrısı yok; FU-0181-AI.

## 9. Layout & Shell Contract
- `shell: tenant` → `Views/Warehouse/{CycleCounts,CountVariances,CountEvidenceExports}/` altındaki **her sayfa görünümünde** (`Index.cshtml`,
  sayım formu `CountSheet.cshtml`; DL-5'te `CountEvidenceExports/Index.cshtml`) `Layout = "_LayoutTenantShell";` **AÇIKÇA** yazılır;
  partial'lar (`_*.cshtml`) Layout taşımaz — partial'da Layout ikinci kabuk çizer (r8; DL-4 CT kaydı
  `LINE:docs/records/audits/2026-11/mod-0181-dl4-ct-acceptance-2026-11-11.md:36`, MOD-0178 AC-21 emsali, `.antigravity/rules/views-organization.md:39`
  "her Razor sayfasında"). `_ViewStart.cshtml` varsayılanı değişmez.
- View klasörü `Views/Warehouse/{Module}/` (MOD-0178'in `Views/Warehouse/PutawayTasks/` emsali); rota `/Warehouse/{Module}`.
- Yetkisiz kullanıcıya sayfa iskeleti çizilmez, yönlendirme yapılmaz (UAS-001, `.antigravity/rules/unauthorized-surface-standard.md` §1–§2).

## 10. Backend File Convention
Golden Reference Slim birebir (`services/Diten.DevEnablementService/src/Diten.DevEnablementService.Application/Features/GoldenReferenceSlim/`;
pack `execution/domains/developer-enablement/module-packs/DEV-0000-golden-reference-slim.md`):

```text
Features/CycleCounts/
├── Commands/        CreateCycleCountCommand.cs, UpdateCycleCountCommand.cs, BulkDeleteCycleCountCommand.cs,
│                    ReleaseCycleCountCommand.cs, CancelCycleCountCommand.cs, RecordCountLineCommand.cs, AddCountLineCommand.cs,
│                    SubmitCycleCountCommand.cs
├── Queries/         GetCycleCountListQuery.cs, GetCycleCountByIdQuery.cs, GetCycleCountLineListQuery.cs, GetCycleCountEventListQuery.cs,
│                    GetCycleCountDashboardQuery.cs
├── Handlers/
│   ├── CommandHandlers/   CreateCycleCountHandler.cs … SubmitCycleCountHandler.cs   (sealed class, suffix YOK)
│   └── QueryHandlers/     GetCycleCountListHandler.cs … GetCycleCountDashboardHandler.cs
├── Validators/      CreateCycleCountValidator.cs, UpdateCycleCountValidator.cs, RecordCountLineValidator.cs, AddCountLineValidator.cs
└── CycleCountModels.cs    (tek dosyada bütün DTO'lar)
Features/CountVariances/   aynı yapı: Approve/Reject/RequestCountRecount/RetryCountAdjustment/ResolveCountAdjustmentIntegrity/
                           ReconcilePendingCountAdjustment/UpdateCycleCountSettings komutları; GetCountVarianceList/ById, GetCycleCountSettings
                           sorguları; CountVarianceModels.cs
Features/CountEvidenceExports/  aynı yapı (DL-5)
Features/CycleCount/       ortak: CycleCountContract.cs, CycleCountErrorCodes.cs, CycleCountCentralAudit.cs, Ports/, Services/
```

**Golden Slim sapması G-0181-01 (adıyla, F-1 sahip kararı A, Beste 2026-11-06):** DEV-0000 `Delete{Module}Command` / `Handler` ve
`PUT` / `DELETE` uçları tanımlar (`execution/domains/developer-enablement/module-packs/DEV-0000-golden-reference-slim.md:46-47`, `:54-55`, `:64-69`;
kod `c101e22fa:services/Diten.DevEnablementService/src/Diten.DevEnablementService.Application/Features/GoldenReferenceSlim/Commands/DeleteGoldenReferenceSlimCommand.cs`).
InventoryService'in bekçisi PUT / DELETE'i yalnız ana veride kabul eder (`LedgerImmutabilityArchitectureTests.cs:130-135`), bu yüzden 0181'de
`DeleteCycleCountCommand` yoktur (Draft iptali = soft delete, `CancelCycleCountCommand`), güncelleme ve sayım girişi `POST` komut uçlarıdır;
izin tarafında DEV-0000 standart eylemleri Read / Create / Update / Delete / BulkDelete sayar (`DEV-0000…md:195`); 0181'de **`delete` izin
anahtarı yoktur** — tekli silme `cycle-count.counts.cancel` ile, toplu silme `cycle-count.counts.bulk-delete` ile yapılır (§14; r4, 02/F-6);
DEV-0000'ın izin biçimi `Modules.{ModuleName}.{Action}` (`:194`) PKS-001 tarafından geçersiz kılınmıştır (`.antigravity/rules/permission-key-standard.md:11`),
0181 PKS-001'i izler (bu bir sapma değil, standart uyumudur). DEV-0000 smoke'undaki "delete" (`:218`) 0181'de "iptal"dir (§17). DEV-0000'ın
`data_mode: client` (`:8`) ve kendi Gateway tabanı (`:200`) 0181'de `server` ve `/api/warehouse` (Q-15 = A) olarak modüle özgü seçilmiştir.
Klasör, adlandırma ve partial seti Golden Slim ile aynı kalır. DataTable satır eylemi "Sil" yerine "İptal"dir (AC-36'da
`verify_datatable_page.py` sapma verirse dokunma protokolüyle sahibine sorulur).

Kurallar: Command / Query `sealed record`; Handler / Validator adında `Command` / `Query` soneki yok; bir dosyada tek `public` tip;
`Handlers/CommandHandlers` ve `Handlers/QueryHandlers` ayrımı zorunlu (`module-pack-standard.md` §4). Ortak `Features/CycleCount/` klasörü
MOD-0178'in `Features/Warehouse/` emsalidir (`c101e22fa` ağacı).

## 11. Frontend File Contract
Golden Slim seti (`frontend/Diten.Web/Views/DevEnablement/GoldenReferenceSlim/`):

| Klasör | Dosyalar |
|---|---|
| `Views/Warehouse/CycleCounts/` | `Index.cshtml` (KPI kartları + liste), `_Filter.cshtml`, `_DataTable.cshtml` (`data-dt-standard="v2"`, `data-dt-data-mode="server"`, skeleton), `_IndexL10n.cshtml`, `_CreateEditOffcanvas.cshtml` (8 alanlı form), `_DetailsQuickView.cshtml`, `CycleCountsIndex.cs`; ek sayfa `CountSheet.cshtml` (liste ekranı değil) |
| `Views/Warehouse/CountVariances/` | `Index.cshtml`, `_Filter.cshtml`, `_DataTable.cshtml`, `_IndexL10n.cshtml`, `_CreateEditOffcanvas.cshtml` (**yalnız karar formu**: onay / ret / yeniden sayım + gerekçe; yaratma yok), `_DetailsQuickView.cshtml`, `CountVariancesIndex.cs` |
| `Views/Warehouse/CountEvidenceExports/` | Slim seti (DL-5); `_CreateEditOffcanvas.cshtml` = dışa aktarma isteği |
| `wwwroot/assets/js/Warehouse/{CycleCounts,CountVariances,CountEvidenceExports}/` | `index.js`, `index.l10n.js`; `CycleCounts/countsheet.js` |
| `Resources/Views/Warehouse/{Module}/` | `{Module}Index.{en,tr,fr,es,zh,ar,ru}.resx` (+ `CountSheet`) |
| `frontend/Diten.Web/Controllers/` | `CycleCountsController.cs` (`[Route("Warehouse/CycleCounts")]`, sayım formu eylemi `Sheet/{countId}`, `Base = "/api/warehouse/cycle-counts"`), `CountVariancesController.cs` (`[Route("Warehouse/CountVariances")]`, `Base = "/api/warehouse/count-variances"`), `CountEvidenceExportsController.cs` (`[Route("Warehouse/CountEvidenceExports")]`, `Base = "/api/warehouse/count-evidence-exports"`) — same-origin MVC proxy → Gateway; her yazma `[ValidateAntiForgeryToken]`; her proxy isteğine sayfanın `Accept-Language` başlığını ekler (Evidence dili ve hata metinleri buna dayanır — emsal `c101e22fa:frontend/Diten.Web/Controllers/CRM/CrmGatewayProxy.cs:121-122`; r6, SB2/F-3); emsal `c101e22fa:frontend/Diten.Web/Controllers/PutawayTasksController.cs:20-23` (r5, SB1/F-8) |
| `frontend/Diten.Web/Resources/` (ortak) | `SharedResource.{7}.resx` nav anahtarları, `PageHelpResource.{7}.resx` sayfa yardımı (§25) — yalnız eklemeli; test `frontend/Diten.Web.Tests/Warehouse/CycleCountL10nAndHelpTests.cs` (§5) |

Compact'a özgü `Create/Edit/Details.cshtml` ve `_Form.cshtml` **yok**. Liste ekranına dokunan görev `verify_datatable_page.py --area Warehouse
--module {Module} --format gaps` koşar ve sapmayı sahibine sorar (liste ekranı dokunma protokolü). Sayım formu DataTable değildir; satırlar
sunucu sayfalıdır.

**r9 (AA-7, D-26) — ret seçeneği ve metin (DL-7):**
- Fark İzi karar formunda `selfApproval = true` olan satırda **onay ve ret** seçenekleri gizli ve devre dışıdır
  (`wwwroot/assets/js/Warehouse/CountVariances/index.js` `choicesFor`; bugün `:103` yalnız onayı gizler, `:104` reddi gizlemez). Yeniden sayım
  izinle görünür kalır; hiçbir seçenek kalmazsa karar düğmesi gizlenir (`:156`, mevcut davranış). Ekran kuralı sunucu kuralının yerine geçmez;
  `Controllers/CountVariancesController.cs:15-16` yorumu "Onayla / Reddet" olarak güncellenir.
- `CycleCount.Error.COUNT_SELF_APPROVAL_FORBIDDEN` — dört ailede (`CountVariancesIndex`, `CountEvidenceExportsIndex`, `CountSheet`,
  `CycleCountsIndex`) × 7 dil, her dilde dört ailede aynı metin. en: "You cannot approve or reject a variance you counted or submitted." · tr:
  "Saydığınız ya da gönderdiğiniz bir fark için onay ya da ret kararı veremezsiniz." · fr, es, zh, ar, ru: aşağıdaki tablo (9b, F-3).
- `SelfApprovalNote` — `CountVariancesIndex` × 7. en: "You counted or submitted this line, so another person must approve or reject it." · tr:
  "Bu satırı siz saydınız ya da gönderdiniz; onay ya da ret kararını başka biri vermelidir." · fr, es, zh, ar, ru: aşağıdaki tablo (9b, F-3).
- **Yedi dilin tam metni (9b, F-3; AC-58 sabit dizgesi).** Anlam (CT): kendi saydığınız ya da gönderdiğiniz farkı onaylayamaz ya da
  reddedemezsiniz; karar başka bir yetkiliye aittir. Fiiller ekranın eylem adlarıyla aynıdır (`CycleCount.Action.Approve` / `.Reject`: fr
  Approuver / Rejeter, es Aprobar / Rechazar, zh 审批 / 驳回, ar اعتماد / رفض, ru Утвердить / Отклонить). en ve tr r9 metnidir, değişmedi.

  | Dil | `CycleCount.Error.COUNT_SELF_APPROVAL_FORBIDDEN` (4 aile, aynı metin) | `SelfApprovalNote` (`CountVariancesIndex`) |
  |---|---|---|
  | en | You cannot approve or reject a variance you counted or submitted. | You counted or submitted this line, so another person must approve or reject it. |
  | tr | Saydığınız ya da gönderdiğiniz bir fark için onay ya da ret kararı veremezsiniz. | Bu satırı siz saydınız ya da gönderdiniz; onay ya da ret kararını başka biri vermelidir. |
  | fr | Vous ne pouvez ni approuver ni rejeter un écart que vous avez compté ou soumis. | Vous avez compté ou soumis cette ligne : une autre personne doit l'approuver ou la rejeter. |
  | es | No puede aprobar ni rechazar una diferencia que usted contó o envió. | Usted contó o envió esta línea; otra persona debe aprobarla o rechazarla. |
  | zh | 您不能审批或驳回自己盘点或提交的差异。 | 该行由您盘点或提交，须由他人审批或驳回。 |
  | ar | لا يمكنك اعتماد أو رفض فرق قمت بجرده أو إرساله. | أنت من جرد هذا السطر أو أرسله، لذا يجب أن يعتمده أو يرفضه شخص آخر. |
  | ru | Нельзя утвердить или отклонить расхождение, которое вы подсчитали или отправили. | Вы считали или отправили эту строку, утвердить или отклонить её должен другой сотрудник. |

  **r8 metinleri (eski; AC-58 "eskisinden farklı" bekçisinin sabitleri — 2026-12-02'de bu çalışma ağacında ölçüldü, hata metni her dilde dört
  ailede aynı, 28 dosya; `SelfApprovalNote` 7 dosya):**

  | Dil | hata kodu — eski | `SelfApprovalNote` — eski |
  |---|---|---|
  | en | You cannot approve a variance you counted or submitted. | You counted or submitted this line, so another person must approve it. |
  | tr | Saydığınız ya da gönderdiğiniz bir farkı onaylayamazsınız. | Bu satırı siz saydınız ya da gönderdiniz; onayı başka biri vermelidir. |
  | fr | Vous ne pouvez pas approuver un écart que vous avez compté ou soumis. | Vous avez compté ou soumis cette ligne : une autre personne doit l'approuver. |
  | es | No puede aprobar una diferencia que usted contó o envió. | Usted contó o envió esta línea; otra persona debe aprobarla. |
  | zh | 您不能审批自己盘点或提交的差异。 | 该行由您盘点或提交，须由他人审批。 |
  | ar | لا يمكنك اعتماد فرق قمت بجرده أو إرساله. | أنت من جرد هذا السطر أو أرسله، لذا يجب أن يعتمده شخص آخر. |
  | ru | Нельзя утвердить расхождение, которое вы подсчитали или отправили. | Вы считали или отправили эту строку, утвердить её должен другой сотрудник. |

  **ar (RTL) notu:** ar metni resx'e mantıksal sırayla, olduğu gibi yazılır; yön sayfanın `dir="rtl"`'sinden gelir. Metinde Latin harfli kod,
  sayı ya da yer tutucu yoktur; yön işareti (U+200E / U+200F) eklenmez. Görünüm DL-4'ün ar canlı ölçümüyle (AC-39) aynı kapıda doğrulanır;
  AC-58 testi dizgeyi bayt bayt karşılaştırır (normalleştirme yok).
- Servis iletisi (kullanıcıya gösterilmez; Web kodu yerelleştirir): onay ve ret için tek İngilizce ileti, "The user who counted the line or
  submitted the count may not approve or reject its variance." (bugün `ApproveCountVarianceHandler.cs:47` yalnız "approve" der).

## 12. Validation Rules

| Field | Required | Format/Rule | DB-level | Pre-check |
|---|---|---|---|---|
| WarehouseId | Evet | uuid; LOCATION `Warehouse`, `Active`, şirket kapsamı | — | LOCATION okuması (503 erişilemez) |
| CountType | Evet | `Cycle` \| `Full` (Q-1 = A) | — | — |
| Blind | Evet (varsayılan false) | bool | — | — |
| ScopeLocationIds | `Cycle`'da evet (1..200), `Full`'da boş | uuid; tip `StorageLocation` \| `Zone` \| `Bin`; `WarehouseId` yolunda | — | `getLocationPath` |
| ScopeSkuIds | Hayır (0..200) | uuid; tekrarsız | — | PRODUCT-MASTER (Release'te) |
| PlannedDate | Evet | ISO tarih; ≥ bugün (UTC) | — | — |
| AssignedTo | Hayır | uuid; kullanıcı dizininde, şirkette etkin | — | dizin okuması |
| Note | Hayır | trim, ≤ 500 | — | — |
| CountedQuantity | Evet (giriş) | decimal string ≥ 0, ≤ 6 ondalık; seri kontrollü SKU'da tam sayı (Q-10 = A) | — | satır `Open` \| `Counted`, sayım `Released` \| `Counting` |
| Found satır (Sku/Lot/Bin) | Evet | bin `ScopeBinIds` içinde ve `ScopeSkuIds` doluysa SKU onun içinde (aksi 422 `COUNT_LINE_OUT_OF_SCOPE` — süzgeç dışı SKU'nun bakiyesi beklenene girmediği için kalıcı drift doğardı, SB1/F-7); yeniden sayım sayımında anahtar `RecountExcludedKeys`'te değil (aksi 422 `COUNT_LINE_OUT_OF_SCOPE`, r6, SB2/F-2); anahtar sayımda tekil (aksi 409 `COUNT_LINE_DUPLICATE`); lot kontrollüde lot zorunlu (aksi 400 `COUNT_LOT_REQUIRED`) ve MOD-0174'te kayıtlı (yoksa 422 `COUNT_LOT_UNKNOWN`, Q-10 = A) | tekil satır index'i | PRODUCT-MASTER, MOD-0174 lot okuması |
| Ret / iptal / toplu silme / `resolve-integrity` / yeniden sayım gerekçesi | Evet | trim, 1..500 | — | — |
| Yeniden sayım isteği (`POST …/cycle-counts/{countId}/recount`) | Evet | `lineIds` 1..200, uuid, tekrarsız, hepsi `{countId}`'ye ait ve `AwaitingApproval` \| (`Approved` + `Refused`) (aksi 409 `COUNT_INVALID_STATE`); hiçbirinde `RecountDepth ≥ MaxRecounts` (aksi 409 `COUNT_RECOUNT_LIMIT`); `assignedTo` kullanıcı dizininde, şirkette etkin; `plannedDate` ≥ bugün; `note` ≤ 500; `blind` / `countType` / kapsam alanları gövdede gelirse 400 (türetilir, §8.5) (r5, SB1/F-1) | — | kaynak sayım okuması, `If-Match` |
| `resolve-integrity` kararı | Evet | `AcceptHolder` \| `Reject`; `AcceptHolder` yalnız tutucu hareket satırın düzeltmesiyle aynı (tür, SKU, kalem, miktar, bin, lot, statü, `SourceLineId` — r8, ORTA-2) ve ters kaydedilmemişse (§8.3); aksi 409 `COUNT_ADJUSTMENT_INTEGRITY` | — | `IPostingKeyLookup` + tutucunun defter satırı (`SkuId`, `ItemId`) |
| Tolerans (ayar) | Evet | `ToleranceAbsolute` decimal ≥ 0; `TolerancePercent` 0..100 (Q-3 = A) | tekil şirket kaydı | — |
| MaxRecounts / MaxLinesPerCount (ayar) | Hayır (varsayılan 2 / 2000) | tam sayı ≥ 0 / ≥ 1 (Q-11, Q-24 = A); üst sınır sözleşme taslağında | tekil şirket kaydı | — |
| Idempotency-Key | Evet (her yazma) | 8–100 karakter (`WarehouseContract.cs:15-16` emsali) | tekil kısmi index | anahtar araması |
| If-Match | Evet (`update` / `count` / karar / `cancel` / ayar `PUT`) | `Version` | — | — |
| TenantId / LegalEntityId gövdede | Hayır | gelirse 400 | — | — |
| `source` (Variance Trace sorgusu) | Hayır (varsayılan `count`) | `count` \| `manual` \| `all`; başka değer 400; `manual` / `all`'da `warehouseId` ve tarih aralığı (≤ 31 gün) zorunlu, yoksa 400 (§2.4) | — | — |

## 13. Failure Path to Verify
- **Duplicate sayım (aynı Idempotency-Key, aynı gövde)** — Expected: 200 replay, yeni kayıt / olay / numara yok.
- **Aynı anahtar, farklı gövde** — Expected: 400 `IDEMPOTENCY_KEY_REUSED`, yazım yok.
- **Missing WarehouseId / boş kapsam** — Expected: 400 validator mesajı; `Release`'te bin yoksa 422 `COUNT_SCOPE_EMPTY`.
- **Bin başka açık sayımda (stoksuz bin dahil)** — Expected: 409 `COUNT_SCOPE_OVERLAP`; anlık görüntü, talep ve olay yazılmaz (Q-6 = B, F-6).
- **Aynı bin'i kapsayan iki eşzamanlı release** — Expected: biri 200, diğeri 409 `COUNT_SCOPE_OVERLAP`; kaybedende hiçbir talep / satır yok.
- **Release ile eşzamanlı defter hareketi** — Expected: hareket ya anlık görüntüde (kimliği `SnapshotTransactionIds`'te) ya farkta; ikisinde
  birden ya da hiçbirinde değil; denklem tutmazsa `SnapshotDrift` ve onay 409 `COUNT_SNAPSHOT_DRIFT` (F-5).
- **Fazladan PUT / DELETE ucu** — Expected: `LedgerImmutabilityArchitectureTests` kırmızı (F-1, AC-51).
- **Sayım sürerken kapsamda defter hareketi** — Expected: hareket defterde **kabul edilir** (kilit yok, Q-6); submit'te farka eklenir (§8.4).
- **Concurrency (If-Match uyuşmaz)** — Expected: 409 `COUNT_CONFLICT`; UI "veri değişti, yeniden yükle"; sessiz üzerine yazma yok.
- **Unauthorized actor (izin yok)** — Expected: 403; UI eylem gizli; sayfa izni yoksa iskelet yok (UAS-001).
- **Başka kiracı / şirket kaydı** — Expected: 404 (403 değil).
- **Sayılmamış satırla submit** — Expected: 422 `COUNT_LINES_UNCOUNTED`; durum değişmez.
- **Kendi saydığını onaylama** — Expected: 403 `COUNT_SELF_APPROVAL_FORBIDDEN` (Q-5 = A).
- **Kendi saydığını ya da gönderdiğini reddetme (r9, AA-7)** — Expected: 403 `COUNT_SELF_APPROVAL_FORBIDDEN`; satır, karar, sürüm ve olaylar
  değişmez; başka bir yetkili aynı satırı reddedebilir. Satır ret almayan durumdaysa (ör. zaten `Rejected`) sayana 409 `COUNT_INVALID_STATE`, eski
  `If-Match` ile 409 `COUNT_CONFLICT` döner — dört göz `CanReject`'ten sonradır (§8.5, 9b).
- **Kayıtsız lotla bulunan satır** — Expected: 422 `COUNT_LOT_UNKNOWN`; satır yazılmaz (Q-10 = A).
- **Seri kontrollü satırda onay** — Expected: 422 `COUNT_SERIAL_NOT_POSTABLE`; defterde hareket yok (Q-10 = A).
- **MOD-0173 elle `COUNT_*` hareketi, `sourceModule = "MOD-0181"` beyanıyla** — Expected: 0181 görünümünde "Sayım" değil "Elle" + "kaynak beyanı
  uyuşmuyor"; Variance Trace'te eylem yok (Q-21 = A, §2.4). Elle hareketin kendisi MOD-0173'te bugünkü izinle kabul edilir (0181 engellemez).
- **Eşik üstü fark, onaysız posting girişimi** (ör. `retry` onaysız satırda) — Expected: 409 `COUNT_INVALID_STATE`; defterde hareket yok.
- **COUNT_LOSS rezervasyonu açıkta bırakır** — Expected: `Adjustment.Refused`, kod `INSUFFICIENT_STOCK` + `details.level` aynen; hareket yok.
- **Defter 503 / 500 / 502 / 504 / iptal** — Expected: `Adjustment.Pending` + 503; `retry` ya da sweeper tek hareketle `Posted`.
- **Anahtar başka içerikle defterde / tutucu hareket ters kaydedilmiş** — Expected: `IntegrityError` + 409 `COUNT_ADJUSTMENT_INTEGRITY`; yalnız `resolve` izniyle.
- **Kayıt kodu servisi / sayaç yazılamaz** — Expected: 503 `COUNT_RECORD_CODE_UNAVAILABLE`; sayım yaratılmaz.
- **Defter okuması (anlık görüntü / hareket farkı) erişilemez** — Expected: 503 `COUNT_INVENTORY_UNAVAILABLE`; yazım yok.
- **Kapalı / iptal sayımda yazma** — Expected: 409 `COUNT_INVALID_STATE`.

## 14. Authorization Convention

**Namespace (Q-16 = A, karar 2026-11-06):** `cycle-count.*` — MOD-0178 §14.1 kararı Q-08: 0181 kendi namespace'ini açar, önerilen ad `cycle-count.*`, kesin ad
bu pakette (`SCE/MOD-0178-putaway-picking-packing.md:2062-2064`). Depoda `cycle-count.` anahtarı yok (`git grep c101e22fa -- services frontend`:
0 eşleşme). PKS-001: küçük harf, noktalı, ≥ 3 segment, tek sahip (`.antigravity/rules/permission-key-standard.md` §1, §4). Manifest yalnız
`cycle-count.*` bildirir; `inventory.*`, `warehouse.*` bildirilmez.

| Anahtar | Tier | Dilim | Anlam |
|---|---|---|---|
| `cycle-count.counts.read` | 1 | DL-1 | dashboard, liste, detay, olaylar, satırlar (kör sayımda beklensiz) |
| `cycle-count.counts.create` | 1 | DL-1 | sayım aç |
| `cycle-count.counts.update` | 1 | DL-1 | Draft düzenle (`POST …/update`), ata, `release` (anlık görüntü) |
| `cycle-count.counts.bulk-delete` | 2 | DL-1 | toplu Draft soft delete (`POST …/bulk-delete`) |
| `cycle-count.counts.cancel` | 3 (`cancel`) | DL-1 | `POST …/cancel` — Draft'ta soft delete, sonrasında iptal (r3: ayrı `.delete` anahtarı yok, F-1) |
| `cycle-count.counts.record` | 3 (bu pakette kayıtlı) | DL-2 | miktar gir (`POST …/lines/{lineId}/count`), bulunan satır ekle, submit |
| `cycle-count.variances.read` | 1 | DL-3 | Variance Trace, beklenen / fark görünümü |
| `cycle-count.variances.approve` / `.reject` | 2 | DL-3 | onay / ret — ikisi de dört göze tabi (ret: r9, AA-7, DL-7); izin dört gözü aşmaz |
| `cycle-count.variances.recount` | 3 (bu pakette kayıtlı) | DL-3 | yeniden sayım iste (`POST …/cycle-counts/{countId}/recount`, §8.5) |
| `cycle-count.variances.post` | 3 (bu pakette kayıtlı) | DL-3 | `Pending` / rezervasyon engelli düzeltmeyi yeniden dene |
| `cycle-count.variances.resolve` | 3 (bu pakette kayıtlı) | DL-3 | `IntegrityError` uzlaştır (yalnız sorumlu) |
| `cycle-count.settings.read` / `.configure` | 1 / 3 (`configure`) | DL-3 | tolerans, yeniden sayım ve satır sınırı ayarı (Q-3, Q-11, Q-24); ekran yok, manifest `ApiPermissions` (F-11) |
| `cycle-count.evidence.read` / `.export` | 1 / 2 | DL-5 | Evidence Pack |

**Politika ve aktör:** `[Authorize]` (tenant shell) + her eylemde `[HasPermission(CycleCountPermissions.X)]`; `AuthorizationGuardTests`
(`c101e22fa:INVT/Architecture/AuthorizationGuardTests.cs:19`) yeni controller'ları da ölçer. Aktör `tenant_user`. Rol şablonu önerisi
(yalnız yeni kiracılar; AuthService WP, Ali (Auth), Q-4 = A): Sayan = `counts.read` + `counts.record`; Sayım sorumlusu = `counts.*` +
`variances.read` + `variances.recount`; Onaylayıcı = `variances.*` + `settings.*` + `evidence.*` (rol adları öneri). Viewer'a otomatik
gidecek `read` anahtarlarında kişisel veri yok (çıkarım: sayım kaydı kişi adı değil kullanıcı kimliği taşır).

**0181 dışı anahtar yok (Q-21 = A, r2):** MOD-0173 elle `COUNT_*` girişi bugünkü `inventory.movements.create` ile aynen kalır; PKS-001 §2
gereği yayımlanmış anahtar daraltılmaz, yeni `inventory.*` anahtarı önerilmez. Elle `COUNT_*` hareketlerinin 0181'deki görünümü mevcut
`cycle-count.variances.read` / `cycle-count.counts.read` / `cycle-count.evidence.read` anahtarlarıyla okunur (§2.4).

**Manifest (Q-16 = A, karar 2026-11-06):** ModuleCode `CYCLE-COUNTING` (MOD-0178 `PUTAWAY-PICKING-PACKING` emsali, `PutawayPickingPackingManifestProvider.cs:21`),
SortOrder 181, Pages `CYCLECOUNTS` (nav), `COUNTSHEET` (nav değil), `COUNTVARIANCES` (nav), `COUNTEVIDENCE` (nav, DL-5); `ApiPermissions`
= `cycle-count.settings.read`, `cycle-count.settings.configure` (ekransız API izinleri, F-11); nav anahtarları
`Nav.Module.CYCLECOUNTING`, `Nav.Page.CYCLECOUNTS`, `Nav.Page.COUNTVARIANCES`, `Nav.Page.COUNTEVIDENCE` (`module-pack-standard.md` §7 biçimi).

## 15. Gateway / API Routing Decision
**Karar (Q-15 = A, sahip, 2026-11-06):**
- **Seçilen — A:** uçlar `/api/warehouse/cycle-counts…`, `/api/warehouse/count-variances…`, `/api/warehouse/count-settings`,
  `/api/warehouse/count-evidence-exports…` — mevcut `/api/warehouse/{everything}` → 5067 rotasının altında
  (`c101e22fa:gateway/Diten.ApiGateway/ocelot.json:1153-1161`); **`ocelot.json` değişmez**; `ScopedBasePaths` zaten kapsar
  (`InventoryScopeResolutionMiddleware.cs:61`). Gerekli: integration-agent'ın 0181 uç kapsama testi — ayrı dosya (öneri
  `Mod0181CycleCountRouteTests`; emsal `gateway/Diten.ApiGateway.Tests/Mod0178WarehouseRouteTests.cs`) — ve
  `/api/warehouse` rota ailesinin sahibi MOD-0178'in onayı (XMC-001; aile tek-yazıcı seam'dir — `domain-config.md` K15).
- **r8 — 0178 rota testinin sayısı (r7'deki "onun sabit listesine dokunulmaz" cümlesi olanla çelişiyordu, kaldırıldı):** 0181'in uçları
  `/api/warehouse` altında doğduğu için `Mod0178WarehouseRouteTests`'in yönlendirilen uç sayısı her dilimde yükseldi; her artış sahip onaylıdır ve
  `ocelot.json` değişmedi: DL-1 45 → 54 (Beste «İkisini de ekle», 2026-11-09 — `LINE:docs/records/audits/2026-11/mod-0181-dl1-ct-acceptance-2026-11-09.md:92-94`),
  DL-2 54 → 57 (commit `96e25bf9b`, mesajında "XMC-001, Beste 2026-11-10"; DL-2 kabul kaydında ayrıca yazılı değil),
  DL-3 60 → 69 (Beste «Evet», "69 yap", 2026-11-10 — `LINE:docs/records/audits/2026-11/mod-0181-dl3-ct-acceptance-2026-11-10.md:47`),
  DL-4 69 → 70 (Beste «70 yap», 2026-11-11 — `LINE:docs/records/audits/2026-11/mod-0181-dl4-ct-acceptance-2026-11-11.md:14`). Ara 57 → 60
  MOD-0178 DL-7'nindir (`94d40e853`, üç S3 okuma ucu), 0181 değil. Artış yalnız sayıdır, test gevşemez (her yeni uç "tam bir rota → 5067"
  assert'inden geçer — DL-1 kaydı `:20`). DL-6'nın ayrı kapsama testi (`Mod0181CycleCountRouteTests`, AC-45) hâlâ yapılacaktır.
- **Seçilmeyen — B:** ayrı taban `/api/cycle-counts` (yeni rota + `ScopedBasePaths` eklemesi) — v1'de yok.
- Elle `COUNT_*` görünümü (`GET /api/warehouse/count-variances?source=manual|all`) aynı aile altındadır; 0181 MOD-0173'ün `/api/inventory`
  rotasını çağırmaz (defter okuması süreç içi, §2.4) — Gateway'de MOD-0173 rotası değişmez (Q-21 = A, r2).
- İletilen başlıklar: `Authorization`, `X-Legal-Entity-Id`, `X-Correlation-Id`, `Idempotency-Key`, `If-Match`, `Accept-Language` (Web proxy ekler,
  servis Evidence dilini buradan alır — §4.5; r6, SB2/F-3). Dev dilimi
  `ocelot.json`'a yazmaz.

## 16. Acceptance Criteria

Her guard maddesi **üretim koduna karşı** ölçülür ve sabotaj kanıtı ister: ilgili üretim satırı geçici bozulur, test kırmızıya döner,
bozma geri alınır (kendi kopyasıyla ölçen test guard sayılmaz).

**DL-1 — çekirdek kayıt ve anlık görüntü (arka uç)**

- [ ] AC-1 (zorunlu) — `POST /cycle-counts` geçerli 8 alanla 201; `Status = Draft`; `Number` `{ŞİRKET}-CNT-` + 6 hane biçiminde ve kiracı genelinde tekil (üretici MOD-0178 geçici portu `CNT`, Q-7 = B); `wms_count_events`'te 1 `Created` olayı aynı işlemde. Sabotaj: olay yazımını işlemden çıkar → olay ya da kayıt tek başına kalır, test kırmızı.
- [ ] AC-2 (zorunlu) — `release`: kapsam düğümleri stoklanabilir `Active` bin'lere açılır; her `AVAILABLE`, `OnHand > 0` bakiye satırı için tam bir satır, `ExpectedQuantity` o anki defter bakiyesine eşit (test defterle karşılaştırır); `SnapshotAt` ve `SnapshotTransactionIds` yazılır, okuma `ReadConcern.Snapshot` işlemindedir (F-5; snapshot davranışı AC-52 (a) ile DL-1'de ölçülür — 02/F-3); bin yoksa 422 `COUNT_SCOPE_EMPTY`, sınır aşımında 422 `COUNT_SCOPE_TOO_LARGE`. Sabotaj (ayrı ayrı): `ScopeSkuIds` süzgecini kaldır → fazla satır, kırmızı; release okumasını snapshot işleminden çıkar (ayrı `Find`'ler) → AC-52 (a) kırmızı (02/F-3).
- [ ] AC-3 (zorunlu) — İkinci bakiye yok: mimari test 0181 üretim kodunda (`CycleCount*` klasörleri) `IInventoryLedgerRepository`, `inventory_transactions`, `inventory_balances` metni ve `OnHand` / `Available` / `Reserved` özelliği bulmaz; `SingleSystemOfRecordArchitectureTests` `wms_count_*` koleksiyonlarını açıkça bildirir ve `Only_the_ledger_and_its_projection_carry_quantities` listesi (`:138-141`) değişmez; 0181'in tek stok kapısı `CycleCountMovementPoster`. Sabotaj (ayrı ayrı): satıra `OnHand` özelliği ekle → kırmızı; bir handler'a `IInventoryLedgerRepository` enjekte et → kırmızı; bildirilmemiş `wms_count_x` koleksiyonu aç → kırmızı; `:115-119` önek listesinden `CycleCountCollections.`'ı çıkar → ilk 0181 deposu kırmızı (F-2).
- [ ] AC-4 (zorunlu) — Anlık görüntü değişmez: `release`'ten sonra kapsamda `LOCATION_TRANSFER` / `COUNT_*` / satış hareketi post edilir; satırın `ExpectedQuantity`'si ve `SnapshotAt` değişmez (okuma ve submit sonrası). Sabotaj: satır okumasında beklenen miktarı defterden yeniden doldur → kırmızı.
- [ ] AC-5 (zorunlu) — Kiracı ve şirket izolasyonu: A kiracısının sayımına B kiracısından her uç (GET / update / release / cancel / lines / count / submit / variances / approve / retry / resolve / settings / evidence) 404; aynı kiracıda başka şirketten 404; listeler yalnız kendi şirketini döner. Sabotaj (ayrı ayrı): depodan `TenantId` yüklemini düşür → kırmızı; `LegalEntityId` yüklemini düşür → kırmızı.
- [ ] AC-6 (zorunlu) — Gövde ya da sorguda `tenantId` / `legalEntityId` → 400; kayıt sunucunun çözdüğü kapsamla yazılır. Sabotaj: gövde / sorgu kapsam denetimini kaldır → gövdedeki `legalEntityId` kabul edilir (ya da sessizce yok sayılır), 400 beklenen test kırmızı (SB1/F-9).
- [ ] AC-7 (zorunlu) — Her controller eylemi `[HasPermission(CycleCountPermissions.*)]` taşır ve manifest yalnız controller'ın uyguladığı `cycle-count.*` anahtarlarını bildirir (MOD-0178 `WarehouseRegistrationTests.cs:24-62` deseni). Sabotaj: bir eylemden özniteliği kaldır → `AuthorizationGuardTests` kırmızı.
- [ ] AC-8 (zorunlu) — İdempotent yazma: her yazma komutu için aynı `Idempotency-Key` + aynı gövde (+ ilk isteğin `If-Match`'i) → 200 replay, `Version` ve olay sayısı değişmez; aynı anahtar + farklı gövde → 400 `IDEMPOTENCY_KEY_REUSED`, yazım yok. Ayrı testler: yarat, düzenle (`update`), toplu sil, release, iptal (Draft soft delete ve Released iptali ayrı), giriş (`count`), bulunan satır, submit, onay, ret, yeniden sayım, retry, resolve, ayar. Sabotaj (ayrı ayrı): parmak izi karşılaştırmasını kaldır → farklı gövde 200 replay alır, kırmızı; anahtar aramasını kaldır → aynı istek ikinci kayıt / olay yazar, kırmızı (SB1/F-9).
- [ ] AC-9 (zorunlu) — Eşzamanlılık: eski `If-Match` ile düzenleme / giriş / karar → 409 `COUNT_CONFLICT`, sessiz üzerine yazma yok. Sabotaj: depoda `Version` koşullu filtreyi kaldır → eski `If-Match` yazar, kırmızı (SB1/F-9).
- [ ] AC-10 (zorunlu) — Silme ucu yok, iptal var (F-1): `Draft` sayımda `POST …/cancel` → soft delete (`IsDeleted = true`, `DeletedAt` dolu, durum `Cancelled`, `Cancelled` + `Data.SoftDeleted = true` olayı; toplu silmede de aynı tür, ayrıca `Data.Bulk = true` — `Deleted` türü yok, 02/F-4), listeden düşer, GET 404; `Released` / `Counting`'de `cancel` → `Cancelled`, silinmez, GET 200, bin talepleri `Open = false`; `Submitted` ve sonrası 409 `COUNT_INVALID_STATE`; `bulk-delete` yalnız `Draft` satırları soft delete eder, `Draft` olmayanlar ayrı sonuçla döner (satır sonucu sözleşme taslağında). Sabotaj: Draft iptalinde `IsDeleted` yazımını kaldır → kayıt listede kalır, kırmızı.
- [ ] AC-11 (zorunlu) — Merkezi denetim: her 0181 yazma komutu `ICentralAuditDeclaration` taşır; `CentralAuditDeclarationTests` sayısı = 87 + dilimin 0181 yazma komutları ve sağlayıcı listesinde `CycleCountingManifestProvider`; başarılı yazma → 1 merkezi kayıt, replay → 0, başarısız → iletilen 0; yerel olay aynı işlemde. Sabotaj: bir callback'ten `CentralAuditTransaction.EnlistAsync`'i kaldır → `CentralAuditDeclarationTests` kırmızı.
- [ ] AC-12 (zorunlu) — Kayıt kodu: `Number` API'den değiştirilemez (gövdede gelirse 400 ya da yok sayılır — sözleşme taslağında sabitlenir); eşzamanlı iki yaratma farklı numara alır; sayaç yazılamazsa 503 `COUNT_RECORD_CODE_UNAVAILABLE` ve sayım yok; 0181 kendi sayacını yazmaz (Q-7 = B); numara `CNT` önekiyle MOD-0178 sayacından alınır. Sabotaj: `WarehouseRecordCodeRules.TypePrefixes`'ten `CNT`'yi çıkar → sayaç `ArgumentException` atar, yaratma 503 `COUNT_RECORD_CODE_UNAVAILABLE` döner, AC-1 kırmızı (F-3).
- [ ] AC-13 (zorunlu) — Kapsam çakışması, kilit yok (Q-6 = B, F-6): bir bin aynı anda en çok bir açık sayımda; (a) stoklu bin'de ikinci `release` 409 `COUNT_SCOPE_OVERLAP`; (b) **stoksuz** (satırsız) bin'de ikinci `release` de 409; (c) aynı bin'i kapsayan **iki eşzamanlı** `release` → tam biri başarılı, diğeri 409 ve kaybedende talep / satır / olay yok; (d) ilk sayım `Closed` ya da `Cancelled` olunca bin yeniden talep edilebilir; (e) yeniden sayım kaynağının bin'ini devralır, kaynakla çakışmaz. Açık sayımın kapsamındaki bin'e `release`'ten sonra post edilen `LOCATION_TRANSFER` / satış hareketi defterde **kabul edilir** (0181 hiçbir hareketi engellemez; MOD-0173'e kilit seam'i yok). Sabotaj (ayrı ayrı): `wms_count_bin_claims` tekil kısmi index'ini kaldır → (c)'de ikisi de başarılı, kırmızı; talebi yalnız satırlı bin'ler için yaz → (b) geçer, kırmızı; yeniden sayımda talep devrini kaldır (yeni sayım kendi talebini açmaya çalışsın) → (e)'de yeniden sayım kaynağının açık talebine çarpıp 409 `COUNT_SCOPE_OVERLAP` alır, kırmızı (r5, SB1/F-1). (e) ek ölçüt: kaynakta aynı bin'de seçilmemiş satır onaylanabilir / reddedilebilir, kaynak `Closed` olunca yalnız kendinde kalan talepleri bırakır.
- [ ] AC-51 (zorunlu; DL-1'de kısmi, DL-3'te kapanır — 02/F-3) — PUT / DELETE bekçisi (F-1 sahip kararı A): DL-1'de `CycleCountsController` yalnız GET / POST açar ve bekçi istisnasız yeşildir; DL-3'te `CountVariancesController` ile birlikte ayar istisnası eklenir ve madde orada kapanır. 0181 controller'ları yalnız GET / POST uçları açar; tek istisna `PUT /count-settings` (`CountVariancesController:count-settings` — taban `[Route("api/warehouse")]` + `[HttpPut("count-settings")]`, rota biçimi `LedgerImmutabilityArchitectureTests.cs:143`, 02/F-5), `LedgerImmutabilityArchitectureTests` (`:137-171`) içinde tek eklemeli `Assert.Single` + `RemoveAll` satırıyla (XMC-001, sahip MVP-1 CT Beste; DL-3'te uçla birlikte eklenir); `:160` DELETE yasağı ve `:168-170` donmuş PUT listesi değişmez. Sabotaj (ayrı ayrı): sayım girişini `PUT …/lines/{lineId}` olarak aç → kırmızı; `DELETE /cycle-counts/{countId}` ekle → `:160` kırmızı; ayar istisnasını iki kez tanımla ya da ikinci bir 0181 PUT ekle → kırmızı.

**DL-2 — sayım girişi ve fark hesabı (arka uç)**

- [ ] AC-14 (zorunlu) — Giriş: `POST …/cycle-counts/{countId}/lines/{lineId}/count` (F-1) decimal ≥ 0, ≤ 6 ondalık → satır `Counted`, `CountedBy` / `CountedAt` sunucudan; negatif / 7 ondalık / sayı değil → 400 `COUNT_QUANTITY_INVALID`; ilk giriş sayımı `Counting`'e alır.
- [ ] AC-15 (zorunlu) — Kör sayım: `Blind = true` sayımda `Submit`'ten önce satır listesi, sayım detayı, sayım formu, dashboard **ve olay listesi (`GET …/events`, `Data` dahil — F-13)** cevaplarının JSON'unda `expectedQuantity`, `expectedAtCount`, `varianceQuantity` alanı **yoktur** — en geniş yetkili kullanıcı dahil (Q-1 = A); `Released` olayı hiçbir sayımda satır başına beklenen miktar taşımaz. Sabotaj (ayrı ayrı): DTO eşlemesinde beklenen alanı her zaman yaz → kırmızı; `Released` olay verisine satır özetini (beklenen miktarlarla) yaz → olay listesi testi kırmızı. **r5 (SB1/F-6) submit sonrası vaka:** aynı kör sayımda `Submit`'ten sonra yalnız `cycle-count.counts.read` + `counts.record` taşıyan kullanıcının `GET …/events` ve satır listesi cevabında beklenen / hareket farkı / fark alanı yoktur; `variances.read` sahibi görür. Sabotaj: olay izdüşümünde izin denetimini kaldır → Sayan farkı görür, kırmızı.
- [ ] AC-16 (zorunlu) — Bulunan stok: kapsam bin'inde anlık görüntüde olmayan SKU / lot için `POST …/lines` → `Origin = Found`, `ExpectedQuantity = 0`; kapsam dışı bin 422 `COUNT_LINE_OUT_OF_SCOPE`; `ScopeSkuIds` doluyken süzgeç dışı SKU 422 `COUNT_LINE_OUT_OF_SCOPE` (r5, SB1/F-7); aynı anahtar ikinci kez 409 `COUNT_LINE_DUPLICATE`; lot kontrollü SKU'da lotsuz satır 400 `COUNT_LOT_REQUIRED`, MOD-0174'te kayıtlı olmayan lot 422 `COUNT_LOT_UNKNOWN` ve satır yazılmaz (Q-10 = A). Sabotaj (ayrı ayrı): lot kayıt denetimini kaldır → kayıtsız lotla satır yazılır, kırmızı; `ScopeSkuIds` denetimini kaldır → süzgeç dışı SKU satır olur ve submit'te kalıcı drift doğar, kırmızı.
- [ ] AC-17 (zorunlu) — `Submit` her `Snapshot` satırı sayılmadan 422 `COUNT_LINES_UNCOUNTED`; başarılıysa `Submitted` ve her satırın farkı yazılır. **r6 (SB2/F-1):** koşul `Snapshot` **ve** `Recount` satırlarını kapsar: yeniden sayım sayımında sayılmamış bir `Recount` satırıyla submit 422 `COUNT_LINES_UNCOUNTED`, sayım durumu değişmez; `Found` satırı sayılı doğduğu için koşula takılmaz. Sabotaj: koşulu yalnız `Origin = Snapshot`'a geri çevir → sayılmamış `Recount` satırıyla submit 200 olur, kırmızı.
- [ ] AC-18 (zorunlu) — Fark formülü: release → kapsam bin'ine +3 `LOCATION_TRANSFER` (anlık görüntüden sonra, girişten önce) → sayılan = beklenen + 3 → `MovementsSinceSnapshot = 3`, `VarianceQuantity = 0`; aynı kurguda sayılan = beklenen + 1 → fark −2. `SnapshotTransactionIds`'teki hareket iki kez sayılmaz. Sabotaj (ayrı ayrı): hareket farkını hesaptan çıkar → fark +3 / +1, kırmızı; `SnapshotTransactionIds` dışlamasını kaldır → anlık görüntüdeki hareket iki kez sayılır, kırmızı.
- [ ] AC-19 (zorunlu) — `MovementDuringCount`: anahtara `SnapshotAt`–`CountedAt` arası hareket dokunduysa bayrak `true` ve satır fark 0 olsa da `AwaitingApproval` (tolerans uygulanmaz) (Q-6 = B). Sabotaj: bayrak koşulunu kaldır → fark 0 bayraklı satır `NoVariance` olur, kırmızı.
- [ ] AC-20 (zorunlu) — `Submit` defter okuması erişilemezse 503 `COUNT_INVENTORY_UNAVAILABLE`, sayım `Counting` kalır, satırlar değişmez. Sabotaj: okuma hatasını yakalayıp boş hareket listesiyle devam et → submit yazılır ve fark yanlış hesaplanır, kırmızı (SB1/F-9).
- [ ] AC-52 (zorunlu; (a) DL-1'de, (b) ve (c) DL-2'de kapanır — 02/F-3) — Anlık görüntü tutarlılığı (F-5): (a) release'in snapshot işlemiyle **eşzamanlı** enjekte edilen bir defter hareketi (test kancası `ICycleCountReleaseProbe.AfterBalanceReadAsync` — bakiye okumasından **sonra**, hareket kimliği okumasından **önce**; r5, SB1/F-3 — posting yapar) sonuçta ya `ExpectedQuantity`'de ve `SnapshotTransactionIds`'te ya `MovementsSinceSnapshot`'tadır — iki kez ya da hiç sayılmaz; fark doğru çıkar; (b) `CreatedAt`'i `SnapshotAt − W`'den eski ama snapshot'tan sonra commit olan hareket (kurgu: yalnız **0181'in `TimeProvider`'ı** W'den fazla ileri alınır — defter `CreatedAt`'i `DateTimeOffset.UtcNow`'dur ve kaydırılamaz, `InternalMovementPostingService.cs:408`; release'ten sonra post edilen gerçek hareket böylece pencere dışında kalır; (c) aynı kurguyu kullanır — r5, SB1/F-3) bakiye denklemini bozar → satır `SnapshotDrift = true`, tolerans uygulanmaz, `approve` 409 `COUNT_SNAPSHOT_DRIFT`, defterde hareket yok; `recount` çalışır; (c) **fark-0 drift** (r4, 02/F-1): sayılan = beklenen + anlık görüntü sonrası hareketler (hesaplanan fark 0) ama bakiye denklemi tutmuyor → satır `SnapshotDrift = true` ve **`AwaitingApproval`** (`NoVariance` değil), sayım `Closed` olmaz, `approve` 409 `COUNT_SNAPSHOT_DRIFT`, yalnız `recount` / `reject` satırı son duruma getirir. Sabotaj (ayrı ayrı): release okumasını snapshot işleminden çıkar (ayrı `Find`'ler) → (a) yarışında iki kez ya da hiç sayılır, kırmızı; bakiye denklemi denetimini kaldır → (b)'de yanlış fark onaylanır ve post edilir, kırmızı; drift koşulunu `NoVariance` kararından çıkar → (c)'de satır `NoVariance` olur ve sayım onaysız `Closed`'a gider, kırmızı.

**DL-3 — onay, defter kaydı, kurtarma (arka uç)**

- [ ] AC-21 (zorunlu) — Onaysız posting yok: tolerans ayarı yokken (varsayılan 0) her fark ≠ 0 satır `AwaitingApproval`; onaylanmadan defterde `sourceModule = MOD-0181` hareketi 0; onaysız satırda `retry` 409. Eşik ayarlıyken `|fark| ≤ eşik` ve bayraksız satır `Approved` ("Sistem (tolerans)") ve post edilir, eşik üstü edilmez (mutlak + yüzde, ikisi birlikte; Q-3 = A). Sabotaj: tolerans karşılaştırmasını `true` döndür → eşik üstü fark post edilir, kırmızı.
- [ ] AC-22 (zorunlu) — Dört göz: satırı sayan ya da sayımı submit eden kullanıcının onayı 403 `COUNT_SELF_APPROVAL_FORBIDDEN`, hareket yok (Q-5 = A; ayarla kapatılamaz). Sabotaj: kullanıcı karşılaştırmasını kaldır → kırmızı.
- [ ] AC-23 (zorunlu) — Onay → posting: fark +2 → tek `COUNT_GAIN` (to = satır bin'i, `toStockStatus` = satır statüsü, lot), fark −2 → tek `COUNT_LOSS` (from = bin); miktar 2, baz birim; `sourceModule = MOD-0181`, `sourceType = CYCLE_COUNT`, `sourceDocumentId` = sayım, `sourceLineId` = satır, anahtar `cycle-count:{lineId}`; satır `Adjustment.Posted` + `TransactionNumber`; son satır bitince sayım `Closed`.
- [ ] AC-24 (zorunlu) — İdempotent posting: aynı satırın onayı iki kez, onay + retry, iki eşzamanlı retry → defterde aynı anahtarla tek hareket; ikinci cevap 200 replay. Sabotaj: anahtara deneme sayacı / rastgele değer ekle → iki hareket, kırmızı.
- [ ] AC-25 (zorunlu) — Pending kurtarma: defter 503 / 500 / 502 / 504 / iptal / beklenmeyen istisna (ayrı testler) → `Adjustment.Pending` + 503, `Refused` yazılmaz; commit öncesi hata → retry `NotCommitted` bulur, aynı anahtarla post → `Posted`, tek hareket; commit sonrası hata → sweeper ya da retry `Committed` bulur → `Posted`, ikinci hareket yok; `transactionDate` / `postingDate` her denemede bayt-bayt aynı. Sabotaj (ayrı ayrı): sonucu bilinmeyen 5xx'i `Refused`'a eşle → kırmızı; `postingDate`'i her denemede yeniden hesapla → commit sonrası kurguda parmak izi değişir, retry / sweeper'ın `IPostingKeyLookup`'ı `KeyReusedDifferentPayload` döner (`c101e22fa:INV/Application/Features/Inventory/Ports/IPostingKeyLookup.cs:14-15`) ve satır `IntegrityError` + 409 `COUNT_ADJUSTMENT_INTEGRITY` olur, beklenen `Posted` gelmez, kırmızı (F-8).
- [ ] AC-26 (zorunlu) — Bütünlük: anahtar başka içerikle defterde (`KeyReusedDifferentPayload`) ya da tutucu hareket ters kaydedilmiş → `IntegrityError` + 409 `COUNT_ADJUSTMENT_INTEGRITY`; `resolve-integrity` yalnız `cycle-count.variances.resolve` ile ve gerekçeyle (F-12): `AcceptHolder` tutucu hareket satırın düzeltmesiyle aynı (§8.3: tür, SKU, kalem, miktar, bin, lot, statü, `SourceLineId`) ve ters kaydedilmemişse `Adjustment.Posted` + tutucunun `TransactionNumber`'ı, yeni hareket yok; aynı değilse 409; `Reject` → satır `Rejected`, hareket yok; her iki sonuçtan sonra son satırsa sayım `Closed`. Sabotaj: `AcceptHolder`'da aynılık denetimini kaldır → farklı içerikli tutucu `Posted` sayılır, kırmızı. **r8 (ORTA-2, sahip kararı Beste «Ekle» 2026-11-10) ek vaka — uygulandı (DL-4, `88054ac8a` + `e9946f076`):** aynı anahtar, aynı `sourceLineId`, aynı bin ve miktarla **başka SKU'lu** tutucu (aynı kalem) → `IntegrityError` → `resolve-integrity` `AcceptHolder` → 409 `COUNT_ADJUSTMENT_INTEGRITY`, satır `IntegrityError` kalır, `Adjustment.TransactionId` yazılmaz; ayrı vaka olarak **başka kalemli** tutucu (aynı SKU) için de `AcceptHolder` → 409 `COUNT_ADJUSTMENT_INTEGRITY` ve satır `IntegrityError` kalır; gerçek defter API'siyle başka ürünlü (kalem + SKU) tutucuda ayrıca sayılan SKU'nun bakiyesi tutucuyla düzelmemiş kalır (testler `LINE:INVT/CycleCount/CycleCountRecoveryTests.cs:189` `AC26_ORTA2_a_holder_of_another_SKU_is_not_accepted`, `:232` `…another_item…`, `:211` `…another_product…`). Sabotaj (ayrı ayrı): `IsThisCorrection`'dan SKU karşılaştırmasını kaldır (`LINE:…/ResolveCountAdjustmentIntegrityHandler.cs:112`) → başka SKU'lu tutucu `Posted` olur, SKU testi kırmızı; kalem karşılaştırmasını kaldır (`:113`) → başka kalemli tutucu `Posted` olur, kalem testi kırmızı. Kanıt: kalem sabotajı CT'de kırmızı (`LINE:docs/records/audits/2026-11/mod-0181-dl4-ct-acceptance-2026-11-11.md:26`); SKU sabotajı geliştirici ölçümü (ilk biçimde yeşil kaldığı için test yalnız SKU'yu değiştirecek biçimde düzeltildi — `e9946f076` mesajı; geliştiricinin 19 sabotajı kırmızı, DL-4 kaydı `:21`), CT tekrar etmedi. **r5 (SB1/F-4):** ilk posting'te defter 400 `IDEMPOTENCY_KEY_REUSED` dönerse satır `Refused` olmaz: lookup sorulur, `IntegrityError` + 409 `COUNT_ADJUSTMENT_INTEGRITY`. Sabotaj: bu kodu genel ret eşlemesine bırak → satır `Refused` olur, kırmızı.
- [ ] AC-27 (zorunlu) — Rezervasyon: AVAILABLE 10, ayrılmış 8, sayılan 1 (fark −9) → onay → defter 422 `INSUFFICIENT_STOCK` + `details.level` → `Adjustment.Refused`, `RefusalCode` ve `details` aynen, hareket yok, Variance Trace'te "rezervasyon engeli"; rezervasyon bırakılınca `retry` (`variances.post`) aynı anahtarla `Posted` (Q-9 = A). Sabotaj: 0181'in ret eşlemesinde 422'yi `Posted` ya da kısmi miktarla yeniden deneme yap → kırmızı.
- [ ] AC-28 (zorunlu) — Defter retleri aynen: `LOT_BLOCKED`, `LOT_EXPIRED`, `SERIAL_COUNT_MISMATCH`, kaynak satır yetmez `INSUFFICIENT_STOCK` → `Refused`, kod ve `details` değişmeden; satır miktarları değişmez.
- [ ] AC-29 (zorunlu) — Tek stok kapısı (F-7): `ExpiryQuarantineTypeExemptionTests` 0181'in tek `_poster.PostAsync(` çağrı yerini (`Mod0181StockDoor.PosterCall`, `:124` assert'i) ve tek `InternalMovementPostingService` kullanıcısını (`Mod0181StockDoor.InternalPostingUser`, `:133-134` assert'i) bilir; 0181 mimari testi `ICycleCountMovementPoster`'ın yalnız `CycleCountPostingEngine`'de ve tek `.PostAsync(` çağrısıyla kullanıldığını ölçer (alan adından bağımsız); 0181 yalnız `COUNT_GAIN` / `COUNT_LOSS` yazar. Sabotaj (ayrı ayrı): ikinci bir `_poster.PostAsync(` çağrısı ekle → `ExpiryQuarantineTypeExemptionTests` kırmızı; farklı adlı bir alanla (`_ledgerPoster.PostAsync(`) ikinci çağrı ekle → 0181 mimari testi kırmızı; 0181'den `LOCATION_TRANSFER` iste → 0181 birim testi kırmızı.
- [ ] AC-30 (zorunlu) — Tutulan stok (Q-8 = A): `QUARANTINE` / `QUALITY_INSPECTION` / `BLOCKED` kovalar anlık görüntüde satır olmaz, sayım formunda salt okunur bilgi; bu kovalar için hiçbir `COUNT_*` hareketi doğmaz; her `COUNT_GAIN` `toStockStatus = AVAILABLE` taşır. Sabotaj: anlık görüntü süzgecinden statü koşulunu kaldır → `QUARANTINE` satırı doğar, kırmızı.
- [ ] AC-31 (zorunlu) — Ret gerekçe ister (400 `COUNT_REASON_REQUIRED`); `Rejected` satırda hareket yok; iptal yalnız posting yokken ve gerekçeyle. Sabotaj: gerekçe validator kuralını kaldır → gerekçesiz ret 200 alır, kırmızı (SB1/F-9).
- [ ] AC-32 (zorunlu) — Yeniden sayım: seçili satırlar için `RecountOfId`'li yeni sayım açılır ve yeni anlık görüntü alır; eski satırlar `Recounted`; zincir `MaxRecounts`'u (varsayılan 2) aşınca 409 `COUNT_RECOUNT_LIMIT`; yeniden sayım yalnız elle tetiklenir, önceki sayanın yeniden atanması reddedilmez (Q-11 = A). **r5 (SB1/F-1):** `POST …/cycle-counts/{countId}/recount` ile seçili iki satır (biri `Found` kökenli, bakiyesi 0) → yeni sayım: `WarehouseId` ve `Blind` kaynaktan, `CountType = Cycle`, `ScopeLocationIds` / `ScopeSkuIds` seçili satırlardan türetilmiş, `AssignedTo` / `PlannedDate` / `Note` istekten, yeni `CNT` numarası; satırlar **yalnız** seçili iki anahtar (aynı bin'deki başka SKU satır olmaz), `Found` kökenli olan `ExpectedQuantity = 0` ile `Origin = Recount`; `RecountDepth` = kaynak + 1; gövdede `blind` → 400; `Draft` / `NoVariance` satır → 409 `COUNT_INVALID_STATE`. Sabotaj (ayrı ayrı): `MaxRecounts` karşılaştırmasını kaldır → üçüncü yeniden sayım açılır, kırmızı; `Blind` devrini kaldır (varsayılan `false`) → kör sayımın yeniden sayımı beklenen miktarı gösterir, kırmızı; satır kapsamını seçili anahtar yerine bin'in tüm bakiyelerine aç → fazla satır, kırmızı; bakiyesi 0 olan seçili anahtarı `OnHand > 0` süzgecine bırak → `Found` kökenli satır yeniden sayılamaz, kırmızı (SB1/F-9). **r6 (SB2/F-2) ek vaka:** kaynakta aynı bin + SKU'nun iki lotu var, yalnız lot-1 seçilir → yeni sayımın `RecountExcludedKeys`'i lot-2'yi içerir; yeni sayımda lot-2 için bulunan satır 422 `COUNT_LINE_OUT_OF_SCOPE`, satır yazılmaz; release'ten sonra hareketle doğan lot-3 bulunan satır olabilir ve submit'te drift doğmaz. Sabotaj: `RecountExcludedKeys` denetimini kaldır → lot-2 bulunan satır olur ve submit'te kalıcı `SnapshotDrift` doğar, kırmızı.
- [ ] AC-33 (zorunlu) — Kapanış: her satır son durumunda iken sayım `Closed`; `Closed` sayımda her yazma 409 `COUNT_INVALID_STATE`. Sabotaj: durum makinesinde `Closed` için yazma yasağını kaldır → `Closed` sayımda `count` / `cancel` 200 alır, kırmızı (SB1/F-9).
- [ ] AC-34 (zorunlu) — Muafiyet: recall'daki lotta `COUNT_LOSS` / `COUNT_GAIN` 0181 tarafından engellenmez ve defter tür muafiyetiyle kabul eder; FEFO gerekçesi istenmez. Sabotaj: 0181'e recall okuması ekleyip ret ver → kırmızı.
- [ ] AC-47 (zorunlu) — Elle `COUNT_*` ayrışması (Q-21 = A, F-4): aynı kiracı + şirkette (a) 0181 onayıyla post edilen `COUNT_GAIN` (`Posted`), (b) `POST /api/inventory/movements` ile `sourceModule = MOD-0173`, `sourceType = MANUAL_MOVEMENT` `COUNT_LOSS`, (c) aynı uçtan `sourceModule = MOD-0181` beyanlı, başka anahtarlı `COUNT_GAIN`, (d) 0181 satırı `Pending` iken commit olmuş 0181 `COUNT_LOSS`'u (işlem 2 yazılmadan önce, `Adjustment.TransactionId` boş) kurulur → `GET /count-variances?source=manual` (depo + ≤ 31 gün aralığıyla; eksikse 400) (b) ve (c)'yi "Elle" döndürür, (c) "kaynak beyanı uyuşmuyor" işaretli, (a) ve (d)'yi döndürmez; `source=count` (a) ve (d)'yi "Sayım" döndürür; dashboard elle KPI'ı (AC-40) 2'dir, (d) sayılmaz; Evidence Pack'te (d) elle bölümüne düşmez; `Elle` satırlarda eylem yok; başka kiracının / şirketin elle hareketi görünmez; 0181 tarafından hiçbir defter yazımı yapılmaz ve MOD-0173 dosyalarında fark yoktur (`git diff` boş). Sabotaj (ayrı ayrı): eşleşmeyi `Adjustment.TransactionId`'ye geri çevir → (d) "Elle" görünür, kırmızı; sınıflandırmayı yalnız `SourceModule == "MOD-0181"` beyanına çevir → (c) "Sayım" olur, kırmızı; okumadan `LegalEntityId` yüklemini düşür → başka şirketin elle hareketi görünür, kırmızı. **r4 (02/F-2) ek vaka:** (e) satır posting'inden **önce** `POST /api/inventory/movements` ile `idempotencyKey = cycle-count:{L.Id}`, `sourceModule = MOD-0181`, `sourceLineId = L.Id`, `sourceDocumentId = L.CountId` beyanlı bir `COUNT_GAIN` yazılır → 0181 onayı `KeyReusedDifferentPayload` → `IntegrityError`; görünümde bu hareket "Elle" + "kaynak beyanı uyuşmuyor"dur, `source=count`'ta yoktur; `resolve-integrity` `AcceptHolder` (aynı içerikse) sonrası "Sayım" olur, `Reject` sonrası "Elle" kalır. Sabotaj: satır yönünü (durum / `TransactionId` / `FirstAttemptAt` koşulu) kaldır, yalnız hareket alanlarına bak → (e) "Sayım" görünür, kırmızı. (e)'deki `IntegrityError` ilk posting'in 400 `IDEMPOTENCY_KEY_REUSED`'ından §8.6 kuralıyla doğar (r5, SB1/F-4).
- [ ] AC-48 (zorunlu) — Seri kontrollü satır (Q-10 = A): fark hesaplanır ve Variance Trace'te görünür; `approve` 422 `COUNT_SERIAL_NOT_POSTABLE`, hareket yok; tolerans içi olsa da otomatik `Approved` olmaz; `reject` / `recount` çalışır. Sabotaj: 0181'in seri denetimini kaldır → `approve` 422 `COUNT_SERIAL_NOT_POSTABLE` dönmez, kırmızı.
- [ ] AC-49 (zorunlu) — Şirket sayım ayarları (F-11): `GET /count-settings` `cycle-count.settings.read`, `PUT /count-settings` `cycle-count.settings.configure` ister (403 aksi); `ToleranceAbsolute` < 0, `TolerancePercent` 0..100 dışı, `MaxRecounts` < 0, `MaxLinesPerCount` < 1 → 400 ve kayıt değişmez; eski `If-Match` → 409 `COUNT_CONFLICT`; kayıt yokken varsayılanlar (0 / 0 / 2 / 2000) döner; başka şirketin ayarı görünmez; manifest `ApiPermissions` tam olarak `cycle-count.settings.read` ve `.configure`'dur (emsal `WarehouseRegistrationTests.cs:98-100`). Sabotaj: yüzde aralık denetimini kaldır → 150 kabul edilir, kırmızı.

**DL-4 — ekranlar, 7 dil, 375 px**

- [ ] AC-35 (zorunlu) — `Views/Warehouse/CycleCounts/`, `Views/Warehouse/CountVariances/` (ve DL-5'te `CountEvidenceExports/`) altındaki her sayfa görünümünde (`Index.cshtml`, `CountSheet.cshtml`; partial `_*.cshtml` hariç — §9, r8) `Layout = "_LayoutTenantShell"` açıkça yazılı.
- [ ] AC-36 (zorunlu) — `python3 .antigravity/scripts/verify_datatable_page.py . --area Warehouse --module CycleCounts` ve `--module CountVariances` (DL-5: `CountEvidenceExports`) PASS; `data_mode: server` sayfa beyanıyla aynı; `quality-gate-datatable` PASS.
- [ ] AC-37 (zorunlu) — 7 dil: her resx anahtarı en, tr, fr, es, zh, ar, ru'da var (parite testi); `ar` sağdan sola düzgün; kullanıcıya görünen hardcoded metin yok; hata kodlarının UI metinleri 7 dilde.
- [ ] AC-38 (zorunlu) — UAS-001: `cycle-count.counts.read` olmayan kullanıcı `/Warehouse/CycleCounts`'ta ve sayım formunda (`/Warehouse/CycleCounts/Sheet/{countId}`, `COUNTSHEET` — F-14) başlık, kart, boş tablo, satır ya da eylem düğmesi görmez; tek açıklama + ne yapılacağı; yönlendirme yok; `variances.read` olmayan için Variance Trace aynı. Sabotaj: izin denetimini kaldırıp iskeleti çiz → UAS-001 testi kırmızı.
- [ ] AC-39 (zorunlu) — Sayım formu 375 px genişlikte canlı ölçülür: yatay kaydırma yok, miktar girişi, "bulunan stok ekle" ve submit kullanılabilir (Q-12 = A).
- [ ] AC-40 (zorunlu) — Dashboard KPI'ları okuma anında hesaplanır (saklanan toplam yok): açık sayım, onay bekleyen fark, `Refused` düzeltme, dönem doğruluğu (fark 0 satır / sayılmış satır), seçili depoda son 31 günün **elle `COUNT_*` hareket sayısı** (§2.4 kuralıyla; Q-21 = A); test veriyle karşılaştırır.
- [ ] AC-41 (zorunlu) — Manifest sayfaları (`CYCLECOUNTS`, `COUNTSHEET`, `COUNTVARIANCES`) ve her gerçek düğme için bir eylem; `python3 scripts/check_pack_nav_keys.py` PASS. **r4 (02/F-4):** `CYCLECOUNTS` sayfa eylemleri: yarat (`counts.create`), düzenle (`counts.update`), release (`counts.update`), satır eylemi **"İptal"** (`counts.cancel`; Draft'ta soft delete — "Sil" eylemi ve `counts.delete` anahtarı yok), toplu sil (`counts.bulk-delete`); `COUNTSHEET`: miktar gir / bulunan stok / submit (`counts.record`); `COUNTVARIANCES`: onay, ret, yeniden sayım, yeniden dene, bütünlük çöz (`variances.*`); manifest `ApiPermissions` = `cycle-count.settings.read`, `.configure` (AC-49); `COUNTEVIDENCE` DL-5'te AC-50'dedir. Sabotaj: manifestte `counts.delete` eylemi bildir → manifest / controller uyum testi (AC-7) kırmızı.
- [ ] AC-42 (zorunlu) — Sayfa yardımı: `Help.{KOD}.Purpose`, `.Audience`, `.Step{n}Title` / `.Step{n}` (§25) 7 dilde; metinsiz sayfa yok.

**DL-5 — Evidence Pack**

- [ ] AC-43 (zorunlu) — Dışa aktarım: sayım başlığı, kapsam, `SnapshotAt`, satırlar (beklenen, hareket farkı, sayılan, fark), kararlar (kim / ne zaman / gerekçe), defter `TransactionNumber`'ları, kapsam bin'lerinde `SnapshotAt` → kapanış arası elle `COUNT_*` hareketleri ayrı bölümde (§2.4) ve zaman çizelgesi; dosya `wms_count_evidence_files`'ta saklanır, `Sha256` kayıtta; indirilen dosyanın özeti kayıttakiyle aynı; kayıt insert-only; biçim PDF ve CSV, ikisi de aynı içerik (Q-18 = A). **Dil (r5, SB1/F-2):** `Accept-Language: tr` → PDF ve CSV Türkçe (`Language = tr`), başlık / etiket / durum / karar kaynağı metinleri `CycleCountEvidenceText_tr.resx` anahtarlarından; tolerans onayı "Sistem (tolerans)" etiketi saklanan değer değil, `Decision.Source = Tolerance` kodunun çevirisidir; `Accept-Language: zh` (ve `ar`) → PDF İngilizce + başta İngilizce not ve istenen kod (`Language = en`, `RequestedLanguage = zh`), CSV Çince; desteklenmeyen dil → `en`; 7 dilin resx'inde aynı anahtar seti (parite testi). Sabotaj (ayrı ayrı): çiziciyi sabit `en`'e bağla → `tr` isteği İngilizce çıkar, kırmızı; zh düşüşünde not yazımını kaldır → kırmızı; tolerans etiketini kayda metin olarak yaz → dil değişince etiket değişmez, kırmızı. **r6 (SB2/F-3):** Web proxy dışa aktarma isteğine sayfa dilini `Accept-Language` olarak ekler (Web testi: `tr` sayfasından istek → servise `Accept-Language: tr` gider); `CycleCountEvidenceTextParityTests` paylaşılan anahtarların (`CycleCount.Status.*`, `CycleCount.Decision.*`, `CycleCount.Decision.Source.*`) servis resx'iyle Web `CountVariancesIndex.{lang}.resx` arasında iki yönde, 7 dilde aynı ad ve değerde olduğunu ölçer. Sabotaj (ayrı ayrı): proxy'den `Accept-Language` eklemesini kaldır → `tr` sayfasından istenen dosya `en` çıkar, kırmızı; servis `CycleCountEvidenceText_tr.resx`'te bir paylaşılan değeri değiştir → parite bekçisi kırmızı.
- [ ] AC-44 (zorunlu) — Dışa aktarım ve indirme kiracı / şirket kapsamlı (başka kiracı 404) ve `cycle-count.evidence.export` / `.read` ister. Sabotaj (ayrı ayrı): dosya okumasından `TenantId` / `LegalEntityId` yüklemini düşür → başka kiracının dosyası iner, kırmızı; indirme ucundan `[HasPermission]`'ı kaldır → `AuthorizationGuardTests` kırmızı (SB1/F-9).
- [ ] AC-50 (zorunlu) — `COUNTEVIDENCE` sayfası (F-14): manifest sayfası `COUNTEVIDENCE` (nav) + `Nav.Page.COUNTEVIDENCE` 7 dilde ve her gerçek düğme için bir eylem; `python3 scripts/check_pack_nav_keys.py` PASS; `cycle-count.evidence.read` olmayan kullanıcı `/Warehouse/CountEvidenceExports`'ta iskelet görmez, yönlendirilmez (UAS-001); `Layout = "_LayoutTenantShell"` açık; `verify_datatable_page.py --module CountEvidenceExports` PASS. Sabotaj: izin denetimini kaldırıp iskeleti çiz → UAS-001 testi kırmızı.

**DL-6 — Gateway**

- [ ] AC-45 (zorunlu) — Gateway kapsama testi (`Mod0181CycleCountRouteTests`, ayrı dosya) 0181'in her ucunu mevcut `/api/warehouse/{everything}` rotasıyla 5067'ye yönlendirildiği haliyle doğrular; `ocelot.json` değişmez (Q-15 = A) — integration-agent.

**DL-7 — ret kararına dört göz (r9, AA-7 / D-26; arka uç + ekran)**

- [ ] AC-53 (zorunlu) — Ret dört göz, sayan: satırı sayan kullanıcı (`CountedBy`; `cycle-count.variances.reject` taşısa da) `POST …/count-variances/{lineId}/reject` (geçerli gerekçe, `Idempotency-Key`, doğru `If-Match`) → 403 `COUNT_SELF_APPROVAL_FORBIDDEN`; satırın `Status`, `Decision` ve `Version`'ı değişmez, `wms_count_events`'te yeni `Rejected` olayı yok, merkezi denetim kaydı 0, defter hareketi yok. İki ayrı vaka: (a) `AwaitingApproval`, (b) `Approved` + `Adjustment.Refused` (AC-27 kurgusu). Sabotaj: `RejectCountVarianceHandler`'daki dört göz denetimini kaldır → (a) ve (b) kırmızı.
- [ ] AC-54 (zorunlu) — Ret dört göz, gönderen: sayımı gönderen (`SubmittedBy`) ama satırı saymamış kullanıcı için AC-53'ün (a) ve (b) vakaları aynı sonucu verir. Sabotaj: kural fonksiyonundan `SubmittedBy` karşılaştırmasını kaldır → AC-54 ve AC-22 birlikte kırmızı (tek kural iki komut; ikinci kopya yazılmadığının kanıtı).
- [ ] AC-55 (zorunlu) — Başkası reddeder: sayan da gönderen de olmayan, `variances.reject` sahibi kullanıcı (a) ve (b) durumlarında 200 → `Rejected`, `Decision.Kind = Rejected`, `Decision.By` = o kullanıcı, gerekçe saklı, hareket yok; aynı satıra önce sayanın 403'ü gelmiş olsa da (403 satırı kilitlemez). Kapsam bekçileri (AA-7): **(R)** sayan kullanıcının aynı satır için `recount` isteği 200 alır (dört göz 403'ü yok); **(I) resolve-integrity (9b, F-4):** AC-26 kurgusundaki satırda (`CycleCountRecoveryTests.cs:137-160`: satırın anahtarı başka içerikle tutulmuş, başkasının onayıyla düzeltme `IntegrityError` olmuş) satırı sayan kullanıcı (`CountedBy`; `cycle-count.variances.resolve` taşır) `POST …/count-variances/{lineId}/resolve-integrity` `{ decision: "Reject", reason }` (ekranda "Düzeltmeyi Reddet", `CycleCount.Action.RejectHolder`; geçerli `Idempotency-Key`, güncel `If-Match`) → 200, satır `Rejected`, `IntegrityResolution.Kind = Reject`, `IntegrityResolution.By` = sayan, düzeltme `IntegrityError` kalır, yeni defter hareketi yok (dört göz 403'ü yok). `ResolveCountAdjustmentIntegrityHandler` DL-7'de değişmez. Sabotaj (ayrı ayrı): dört göz denetimini `RequestCountRecount` işleyicisine de ekle → (R) kırmızı; dört göz denetimini `ResolveCountAdjustmentIntegrityHandler`'a da ekle → (I) 403 alır, kırmızı.
- [ ] AC-56 (zorunlu) — Tekrar istek: (i) başkasının başarılı reddi aynı `Idempotency-Key` ve aynı gövdeyle tekrarlanınca 200 replay, ikinci olay ve denetim kaydı yok (§8.11); (ii) sayanın 403 alan isteği aynı anahtarla tekrarlanınca yine 403 (403 replay kaydı bırakmaz); (iii) aynı anahtar, farklı gerekçe → 400 `IDEMPOTENCY_KEY_REUSED` (mevcut kural); (iv) sayan, başkasının başarılı ret isteğindeki anahtar ve gövdeyle ve **güncel** `If-Match`'le (ret sonrası satır sürümü) istek atarsa replay almaz — anahtar istek sahibi kullanıcıya bağlıdır (WMS-COUNT-BUNDLE kural 5; `CountVarianceLineHandler.cs:40`) — ve satır artık `Rejected` olduğundan `CanReject`'te 409 `COUNT_INVALID_STATE` alır (ayrıntıda `lineStatus = Rejected`); 403 değildir, çünkü dört göz `CanReject`'ten sonradır (§8.5). Kurgu sayımda karar bekleyen ikinci bir satır bırakır: sayım `Submitted` kalır, 409 sayım durumundan (`:38`) değil satır durumundan gelir; (v) aynı istek ret **öncesi** `If-Match`'le atılırsa 409 `COUNT_CONFLICT` (`RejectCountVarianceHandler.cs:33`). (iv) ve (v)'de satır, karar, sürüm ve olaylar değişmez, merkezi denetim kaydı 0. Sabotaj (ayrı ayrı): anahtar aramasından kullanıcıyı düşür → (iv) ve (v) 200 replay alır, kırmızı; dört göz denetimini `CanReject`'ten önceye taşı → (iv) 403 alır, kırmızı.
- [ ] AC-57 (zorunlu) — Ekran (vitest; üretim betiği jsdom'da, emsal `frontend/Diten.Web/tests/cycle-count-dashboard-variances-no-guid.test.js`): `selfApproval = true` + `AwaitingApproval` satırında karar formunun `approve` ve `reject` seçenekleri gizli ve devre dışı, `recount` izinle görünür; `recount` izni yoksa karar düğmesi (`oc-btn-decide`) gizli ve `SelfApprovalNote` gösterilir; `selfApproval = false` satırında üç seçenek görünür. Sabotaj: `index.js`'te ret satırındaki `!row.selfApproval` koşulunu kaldır → kırmızı.
- [ ] AC-58 (zorunlu) — Metin ve sözleşme: (a) `CycleCount.Error.COUNT_SELF_APPROVAL_FORBIDDEN` dört resx ailesinde (`CountVariancesIndex`, `CountEvidenceExportsIndex`, `CountSheet`, `CycleCountsIndex`) 7 dilde var ve her dilde dört ailede aynı metin; (b) **yedi dilin** metni §11 r9 tablosundaki dizgeye eşit (test her dil için sabit dizgeyle ölçer, 28 dosya); (c) `SelfApprovalNote` `CountVariancesIndex`'te 7 dilde var ve yedi dilin metni §11 r9 tablosundaki dizgeye eşit; (d) eski metin bekçisi: iki anahtar da her dilde (hata kodu her ailede) §11'deki r8 metninden farklı (test r8 metinlerini sabit olarak tutar); (e) sözleşme: WMS-COUNT-BUNDLE 1.3.0'da `rejectCountVariance` `x-error-codes` `COUNT_SELF_APPROVAL_FORBIDDEN` içerir. "Sözleşme testi" = CT'nin 1.3.0 adımında güncellediği `WmsCountBundleContractTests.cs` (§18 r9 maddesi: sürüm / `x-changelog` / `x-source-pack` sabitleri, 1.2.0 byte-byte fikstür testi, 1.2.0 → 1.3.0 yalnız ekleme testi) ve AC-53 / AC-54'teki 403 yanıtının `CycleCountContract.CodeProblem` ölçümü (`services/Diten.InventoryService/tests/Diten.InventoryService.Tests/CycleCount/CycleCountContract.cs:97-103`: listede olmayan kod ihlaldir); bunlar DL-7 testlerinden önce yeşildir (§24), DL-7 geliştiricisi sözleşme dosyasına ve bu sabitlere yazmaz. Sabotaj (ayrı ayrı): bir ailenin `tr` metnini eski metne geri çevir → (a), (b), (d) kırmızı; `CountVariancesIndex.fr.resx`'te hata metnini r8 metnine geri çevir → (a), (b), (d) kırmızı (beş dilin ölçüldüğünün kanıtı); `CountVariancesIndex.ar.resx`'te `SelfApprovalNote`'u r8 metnine geri çevir → (c), (d) kırmızı; sözleşme listesinden kodu çıkar → 1.2.0 → 1.3.0 ekleme testi ve AC-53'ün `CodeProblem` ölçümü kırmızı.

**İsteğe bağlı**

- [ ] AC-46 (isteğe bağlı) — Sayım formunda opak `scanRef` alanı kabul edilir ve saklanır, doğrulanmaz (MOD-0182 kapısı; Q-12 = A).

## 17. Test Expectations
- **Birim (Domain, saf):** durum makinesi geçişleri (§8.3 tablosu tam), fark formülü (§8.4; ondalık, sıfır beklenen, negatif), tolerans
  (mutlak + yüzde, beklenen 0), dört göz, kapsam açma, kör sayım DTO eşlemesi, idempotency anahtarı biçimi (≤ 128).
- **Entegrasyon (Mongo replica set):** InventoryService test paketi `INVENTORY_TEST_MONGO` yoksa kendi replica set'ini başlatır (çıkarım: MVP-1
  ortam notu; bu oturumda koşulmadı). AC-2, AC-4, AC-5, AC-8…AC-13, AC-17…AC-34 gerçek defter (`InternalMovementPostingService`) ile; sahte
  defter yalnız 5xx / iptal enjeksiyonunda (AC-25).
- **Elle `COUNT_*` ayrışması (AC-47):** 0181 test ağacında, gerçek defterle (elle hareket `POST /api/inventory/movements` ya da
  `InternalMovementPostingService` ile kurgulanır); MOD-0173 test / üretim dosyası değişmez (Q-21 = A).
- **Mimari:** AC-3 (0181'e özel tarama + `SingleSystemOfRecordArchitectureTests` eklemeli bildirimi), AC-7 (`AuthorizationGuardTests`),
  AC-11 (`CentralAuditDeclarationTests`), AC-29 (`ExpiryQuarantineTypeExemptionTests` + 0181 ad bağımsız kapı testi), AC-51
  (`LedgerImmutabilityArchitectureTests`). AC-13 (c) ve AC-52 (a) eşzamanlılık testleri gerçek replica set'te, test kancasıyla. Servise dokunulduğunda **bütün** InventoryService
  test paketi koşar (filtre yok; MVP-1 CT kuralı).
- **Sabotaj kanıtı:** §16'daki her "Sabotaj:" maddesi kabul kaydında komut + kırmızı çıktı + geri alma ile yazılır.
- **Frontend:** `verify_datatable_page.py` (AC-36), RESX parite 7 dil (AC-37), UAS-001 (AC-38), 375 px canlı ölçüm (AC-39), tarayıcı smoke
  (E3) — sayım aç → release → giriş → submit → onay → defter hareketi; ayrıca Draft sayımı satır eylemi "İptal" ile soft delete (DEV-0000 smoke'undaki
  "delete" `:218` karşılığı, 02/F-6).
- **Build:** `Diten.InventoryService`, `Diten.Web` PASS; Gateway test projesi (AC-45) PASS (Q-15 = A — `ocelot.json` değişmez).
- **Sözleşme:** WMS-COUNT-BUNDLE taslağına karşı sözleşme testi (`WmsDraftContract.cs` emsali, `c101e22fa:INVT/Warehouse/WmsDraftContract.cs`).
- **r9 (DL-7):** AC-53…AC-56 InventoryService test ağacında gerçek Mongo ile; emsal `AC22_the_counter_and_the_submitter_may_not_approve_and_nothing_posts`
  (`services/Diten.InventoryService/tests/Diten.InventoryService.Tests/CycleCount/CycleCountDecisionTests.cs:64-86`). AC-57 vitest üretim betiğini
  jsdom'da koşar. AC-58 resx parite (AC-37) + yedi dilin sabit metni (§11 tablosu) + r8 metninden farklılık bekçisi + aile eşitliği; sözleşme
  testi CT'nin 1.3.0 adımında güncellediği `WmsCountBundleContractTests.cs`'tir (§18) ve DL-7 testlerinden önce yeşildir (§24, 9b). Servise dokunulduğu için
  **bütün** InventoryService test paketi koşar (filtre yok). Her "Sabotaj:" maddesi kabul kaydında komut + kırmızı çıktı + geri alma ile yazılır.

## 18. Ready-for-dev Checklist
**r8 (son bakış 04 F-1):** standart bu listeyi ready-for-dev'den önce onaylanacak maddeler sayar (`module-pack-standard.md:279`). Belge maddeleri
son bakış 01–03'te ölçüldü ve tuttu (son bakış 04, `docs/records/reviews/MOD-0181/2026-11-06-acf91c85-son-bakis-04.md:30`); r8'de işaretlendi.
Doğası gereği ready-for-dev **sonrası** olan kapılar ayrı alt başlıktadır.

**Belge maddeleri (ready-for-dev öncesi)**
- [x] Golden Reference Slim (DEV-0000 + gerçek kod) referans olarak okundu — r4: DEV-0000 pack metninin tamamı `:1-242` okundu (r3'te `:1-175`; 02/F-6), Golden Slim kod ağacı `c101e22fa`'da listelendi (F-16); form alan sayısı 8 → slim (§4.1); sapma G-0181-01 adıyla §10'da
- [x] Frontmatter zorunlu alanları dolu (service, shell, golden_reference, data_mode, screens, entity_base) — `target: TBD` nedeni status_note'ta (son bakış 04 F-2)
- [x] Layout & Shell Contract'ta `_LayoutTenantShell` açıkça yazılı (r8: her sayfa görünümünde, partial hariç — §9)
- [x] Backend File Convention Golden Reference ile birebir (sapma G-0181-01 adıyla, §10)
- [x] Frontend File Contract Slim dosya listesi tam (Compact dosyası yok)
- [x] Validation Rules her alan için yazılı
- [x] Failure Path en az 4 senaryo (duplicate, missing, unauthorized, concurrency) — yazılı
- [x] Authorization Convention: namespace (Q-16 = A, karar verildi), anahtarlar, politika, aktör
- [x] Gateway kararı (Q-15 = A) verildi; integration-agent işi tanımlı (AC-45)
- [x] Acceptance criteria test edilebilir; her guard sabotajlı
- [x] Test expectations build / verifier / RESX / smoke kapsıyor
- [x] Audited Events tablosu her yazma komutunu tam bir kez içeriyor (AUD-001)
- [x] Sayfa yardım metni her sayfa için yazılı (UXH-001); tur yok
- [x] Açık kararlar Q-1…Q-24 sahip kararıyla kapandı (r1, 2026-11-06, §19.4); r1'in iki uygulama notu (PKS-001 §2, Q-22 / Q-7 okunuşu) r2'de sahip teyidiyle kapandı
- [x] WMS-COUNT-BUNDLE taslağı yazıldı — `docs/analysis/contracts/drafts/wms-count-bundle-v1-proposal.md` (main'de var; DL-1 `fca238d20`); **dondurma** ayrı CT adımıdır, henüz yapılmadı (§19.5)

**Ready-for-dev sonrası kapılar (dilim / modül PR'ı)**
- [ ] Bağımsız inceleme (CT-APR-02) ve onay satırı (CT-APR-01) — **r8 için ikisi de yok** (r7'ninki EES 2.14 ile geçersiz; onaylayan Ali / `GMG-ERP`, r8 notu)
- [ ] XMC-001 seam'leri (§5) sahiplerinden onay aldı — DL-1…DL-4'te dokunulan seam'lerin ve §5 dışı dokunuşların onayları dilim kabul kayıtlarında (§19.5); DL-5 / DL-6 seam'leri açık
- [ ] `.antigravity/**` kapısı (izlenen, 02/F-7): PKS-001 §4 `cycle-count.*` satırı ve RCS-001 §3 `CNT` satırı — onaylayan Beste (kullanıcı onayı,
  Çekirdek md. 6), yazan ayrı WP, **kapanış: modül PR'ı açılmadan önce**; paket onayını ve dilim başlangıcını engellemez (§6). **r8 durumu:** iki satır
  WP-MOD0181-ANTIGRAVITY-ROWS ile MVP-1 hattında yazıldı (`99ea4c5c1`, sahip onayı Beste 2026-11-10; `LINE:.antigravity/rules/permission-key-standard.md:103`,
  `LINE:.antigravity/rules/record-coding-standard.md:71`); main'de yok — hat PR'ı main'e girince kapanır
- [ ] WMS-COUNT-BUNDLE dondurma (CT adımı, `docs/analysis/contracts/wms-count-bundle.openapi.yaml`)
- [ ] **r9:** bağımsız inceleme (CT-APR-02) ve onay satırı (CT-APR-01, yazan ≠ onaylayan) — ikisi de yok; DL-7 kodu bunlardan sonra (12c98829
  incelemesi KOŞULLU, F-1…F-4 Revizyon 9b'de kapandı; 9b metni son bakış ister)
- [ ] **r9 / 9b (F-2):** WMS-COUNT-BUNDLE 1.3.0 — CT tek yazıcı adımı, yalnız ekleme; r9 onay satırından **sonra**, DL-7 testleri yazılmadan ve
  koşulmadan **önce** (§24). Adımın bütün parçaları CT'nindir; DL-7 geliştiricisi bunlara yazmaz:
  1. `docs/analysis/contracts/wms-count-bundle.openapi.yaml`: `rejectCountVariance` `x-error-codes` listesinin sonuna `COUNT_SELF_APPROVAL_FORBIDDEN`;
     `info.version` 1.3.0; açıklamaya eklenen paragraf (1.2.0 metni önek kalır; ret kararının da dört göze tabi olduğunu, `recount` ve
     `resolve-integrity`'nin dışta kaldığını söyler); `x-changelog`'a tek satır; `x-source-pack`'e ek parça `; MOD-0181 r9 (sha256 <onaylanan
     r9'un LF sha'sı>)`. Başka hiçbir şey değişmez — katalog `meaning` metni, işlem `summary`'si, yanıtlar (403 zaten `AuthError` olarak
     bildirili) ve `x-implemented-by-slice` dahil (1.2.0 deseni `wms-count-bundle.openapi.yaml:89-90`).
  2. 1.2.0 dosyası byte byte fikstür: `services/Diten.InventoryService/tests/Diten.InventoryService.Tests/Contract/Fixtures/wms-count-bundle-v1.2.0.openapi.yaml`
     + LF sha256 sabiti ve byte-byte testi (1.1.0 deseni `WmsCountBundleContractTests.cs:54-58`, `:116-125`).
  3. `services/Diten.InventoryService/tests/Diten.InventoryService.Tests/CycleCount/WmsCountBundleContractTests.cs`: başlık testi (`:93-102`:
     sürüm 1.3.0, `x-source-pack` r9 parçası, `x-changelog` 4 satır ve 4. satırın öneki); 1.1.0 → 1.2.0 testi iki yanı da fikstürden okur
     (`after` = 1.2.0 fikstürü; `:229` eşitliği fikstürler arasında kalır, tarihsel kanıt korunur); yeni 1.2.0 → 1.3.0 yalnız ekleme testi (fark
     yalnız madde 1'deki alanlar). Bunlar AC-58'in "sözleşme testi"dir; adımın kanıtı sözleşme testlerinin yeşili + sabotaj (kod listeden
     çıkarılınca 1.2.0 → 1.3.0 testi kırmızı).
  4. **Pin kuralı:** `x-source-pack`'e girecek sha, `execution/approvals/approvals.tsv`'deki r9 onay satırının sha'sıdır (onaylanan dosya
     durumunun LF sha256'sı); onay satırı yazılmadan 1.3.0 dondurulmaz. Onaydan sonra paketin künyesinde yapılan düzeltme (ör. `approval_status`,
     `status_note`) 1.3.0'daki pin'i değiştirmez; donmuş dosya yeniden yazılmaz. Pin'in başka bir sha'ya taşınması gerekirse (künye ya da gövde
     yeni bir onaylı sürüme geçerse) bu ayrı bir CT sözleşme sürümü adımıdır (yeni sürüm, yalnız ekleme).

## 19. Implementation Notes

### 19.1 Okunan kaynaklar
- Blueprint 8.8 `Blueprint_Data` satır 182 (xlsx, bu oturumda ZIP / XML ile okundu; satır 1 başlık). Kardeş satırlar: 174 MOD-0173, 179 MOD-0178,
  181 MOD-0180, 183 MOD-0182 — hepsi `Buy/Partner`.
- `execution/registries/module-id-registry.md:315`; `execution/portfolio/delivery-capability-packs/DCP-009-supply-chain-inventory.md:16`;
  `execution/domains/supply-chain-execution/domain-config.md` (WMS listesi `:27`, tek SoR, K15 tek-yazıcı seam, contract-first, DEC-INV-18, OD-5).
- `docs/analysis/inventory-capability-scope-and-dependency-report.md:98`, `:102`, `:260`, `:574`;
  `docs/roadmap/plans/integration-phase-and-mvp5-start-plan-2026-10-21.md:78`, `:124`.
- `SCE/MOD-0173-inventory-ledger-valuation.md:43`, `:225-226`, `:714-717`; `SCE/MOD-0173-FU01-inventory-ledger-ui.md:335-336`;
  `SCE/MOD-0173-FU03-inventory-lot-location-reservation.md:385-386`, `:1262`; `SCE/MOD-0174-lot-serial-tracking.md:396`;
  `SCE/MOD-0175-FU01-quarantine-hold-source-reversal.md:791`, `:1120-1124`; `SCE/MOD-0176-expiry-fefo-management.md:347-349`;
  `SCE/MOD-0177-recall-readiness.md:547`.
- `SCE/MOD-0178-putaway-picking-packing.md:96-97` (W-1), `:110-137`, `:139-181`, `:183-247`, `:364-375` (lokasyon rolü), `:550-560` (seam'ler),
  `:585-611` (bağımlılıklar), `:1023-1072` (merkezi denetim), `:1580-1582`, `:2058-2146` (izinler), `:2168-2174` (AC-6), `:2288-2294`
  (sabotaj listesi), `:3038`, `:3041-3050`, `:3105-3127`, `:3129-3140`.
- `execution/domains/platform-shared-services/module-packs/MOD-0040-FU02-record-code-service.md:1-25`, `:160-169`, `:1639`, `:1848`;
  `docs/analysis/contracts/record-code-allocate.md:1-15`.
- Kurallar: `AGENTS.md` §3 (`:81`), §6.1 (`:151-198`); `.antigravity/rules/module-pack-standard.md` (tamamı);
  `permission-key-standard.md` §1, §4, §5; `record-coding-standard.md` §1–§3, §5.5, §6; `audit-trail-standard.md` §4.3–§4.4, §5, §6;
  `multi-tenancy.md:54`; `unauthorized-surface-standard.md` (başlıklar); `cross-module-change-consent.md` (XMC-001, ad düzeyinde);
  `localization-standard.md` (ad düzeyinde — 7 dil kuralı AGENTS Çekirdek madde 4'ten).
- Golden Reference: `DEV-0001-golden-reference-compact.md:1-25`; `frontend/Diten.Web/Views/DevEnablement/GoldenReferenceSlim/` ve
  `GoldenReferenceCompact/` dosya listeleri; `services/Diten.DevEnablementService/…/Features/GoldenReferenceCompact/` ağacı.
  r0–r2'de DEV-0000 pack metni açılmamıştı; **r3:** `execution/domains/developer-enablement/module-packs/DEV-0000-golden-reference-slim.md:1-175`,
  **r4:** kalan `:175-242` (Validation, Failure Path, Authorization `:192-196`, Gateway `:198-201`, AC, Test Expectations `:213-219`, Ready-for-dev,
  Notes, Follow-up) okundu — dosyanın tamamı (02/F-6); (Delete komutları `:46-47`, handler'lar `:54-55`, uçlar `:64-69`) ve Golden Slim ağacı `c101e22fa`'da `git ls-tree` ile listelendi
  (`Features/GoldenReferenceSlim/{Commands,Queries,Handlers/CommandHandlers,Handlers/QueryHandlers,Validators}` + `GoldenReferenceSlimModels.cs`;
  `Views/DevEnablement/GoldenReferenceSlim/` yedi dosya) (F-16).
- r3: bağımsız inceleme 01 `docs/records/reviews/MOD-0181/2026-11-06-108cbf41.md` (tamamı).
- `docs/guides/operations/control-tower-sop.md:1656-1662` (kanıt seviyeleri); `scripts/pack_approval.py:116-124`, `:1337-1385` (dilim tablosu
  okuyucusu); `tests/architecture/audit-ledger/Diten.InventoryService.md:8-16`.

### 19.2 Ölçülen gerçekler
Hepsi `c101e22fa` (salt okuma, `git show` / `git grep`):
- `INV/Domain/Enums/MovementType.cs:19-20` `CountGain`, `CountLoss`; `INV/Domain/Rules/MovementDirectionRules.cs:23` inbound, `:25` outbound;
  `INV/Domain/Rules/WireNames.cs:23-24` `COUNT_GAIN` / `COUNT_LOSS`.
- `INV/Domain/Expiry/Rules/FefoRules.cs:170-183` (`ExpiryHookScope.Exempt` `COUNT_*` içerir); `INV/Domain/Recall/Rules/RecallExitRule.cs:9-10`.
- `INV/Application/Features/Inventory/Services/InternalMovementPostingService.cs:35` sınıf, `:82` `PostAsync`, `:84-87` şirket kapsamı,
  `:96-102` idempotency önce, `:104-124` `reservationId` yalnız GI / LOCATION_TRANSFER, `:198-212` kapsam düzeyi `INSUFFICIENT_STOCK` + `level`,
  `:221-228` kaynak satır `INSUFFICIENT_STOCK`.
- `INV/Persistence/Repositories/InventoryLedgerRepository.cs:306-330` (net AVAILABLE azalışında rezervasyon bekçisi LOT → WAREHOUSE → SKU).
- `INV/Application/Features/Inventory/Ports/IPostingKeyLookup.cs:6-58`; `INV/Application/Common/InventoryContract.cs:28` (anahtar ≤ 128).
- `INV/Application/Features/Warehouse/Services/WarehouseMovementPoster.cs:14-21`; `INV/Application/Features/Warehouse/Ports/IWarehouseStockReader.cs:6-32`;
  `INV/Persistence/Warehouse/WarehouseStockReads.cs:14-44` (`Find`, `Limit(5000)`); `INV/Application/Features/Warehouse/Ports/IWarehouseRecordCodeAllocator.cs:10-21`;
  `INV/Application/Features/Warehouse/WarehouseContract.cs:9-22`; `INV/Application/Features/Warehouse/WarehouseCentralAudit.cs:12-18`;
  `INV/Api/Warehouse/PutawayPickingPackingManifestProvider.cs:21,32`.
- `INV/Domain/Warehouse/Enums/WarehouseEnums.cs:7-11` (`Receiving`, `Staging`); `INV/Domain/Warehouse/Enums/WarehouseTaskEnums.cs:5-9`
  (`Putaway`, `Pick`), `:45-51` (`ConfirmationStatus`); `INV/Domain/Warehouse/Entities/WarehouseTaskEntities.cs:156-165`.
- `INV/Application/Features/Quarantine/Services/QuarantineIntake.cs:45-61`; `INV/Persistence/Quarantine/QuarantineLedgerReads.cs:126-136`;
  `INV/Application/Features/Quarantine/Ports/QuarantinePorts.cs:15-24`; `INV/Application/Features/Quarantine/Services/QuarantineWorkflow.cs:21`;
  `INV/Domain/Expiry/Rules/ExpiryRules.cs:205`; `INV/Domain/Recall/Rules/RecallRules.cs:211`.
- `INV/Domain/Entities/EntityBase.cs:9-27`; `INV/Domain/Entities/InventoryTransaction.cs:14-22`;
  `INV/Application/Features/Inventory/Commands/PostMovementCommand.cs:14-55`.
- `INV/Api/Program.cs:46-59` (manifestler), `:66` (BL-501); `INV/Application/Common/InventoryCentralAudit.cs:22`;
  `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit/CentralAuditPlatformValues.cs:37-52`.
- `INV/Infrastructure/Middleware/InventoryScopeResolutionMiddleware.cs:57-61`; `INV/Persistence/InventoryIndexConfiguration.cs:45,48,74`;
  `INV/Api/Controllers/InventoryController.cs:92-121` (bakiye ve hareket uçları; "as-of" bakiye okuması yok — `asOf` 0 eşleşme).
- Testler: `INVT/Architecture/SingleSystemOfRecordArchitectureTests.cs:68-80`, `:84-121`, `:124-142`; `INVT/CentralAudit/CentralAuditDeclarationTests.cs:41`,
  `:48-56`, `:116`; `INVT/Expiry/ExpiryQuarantineTypeExemptionTests.cs:25-39`, `:118-134`; `INVT/Warehouse/WarehouseRegistrationTests.cs:127-141`;
  `INVT/Architecture/AuthorizationGuardTests.cs:19`.
- `gateway/Diten.ApiGateway/ocelot.json:1134-1161` (`/api/warehouse` + `{everything}`); `gateway/Diten.ApiGateway.Tests/Mod0178WarehouseRouteTests.cs` (var).
- Değerleme alanı: `git grep -i "unitcost|movingaverage|valuation" c101e22fa -- INV/Domain` → 0 eşleşme.
- `CNT` öneki: `git grep '"CNT"\|-CNT-' c101e22fa -- services` → 0 eşleşme. `cycle-count.` anahtarı: 0 eşleşme (services + frontend).
- **Ölçülmedi:** Mongo snapshot okumasının depo deseninde kullanılabilirliği (§8.2 madde 4); `CreatedAt`'in commit sırasını yansıtıp yansıtmadığı
  (§8.4); seri kontrollü SKU'da `COUNT_GAIN`'in seri kaydı davranışı; kayıtlı olmayan lotla `COUNT_GAIN`'in defter cevabı; ABC sınıfı verisinin
  herhangi bir master'da var olup olmadığı; MOD-0023 / MOD-0022 / MOD-0048 sahipleri; DEV-0000 pack metni; SCE paketlerinin HEAD ile
  `c101e22fa` arasında aynılığı (çağıranın bildirimi).

**r3 ölçümleri (`c101e22fa`, `git show` / `git grep`; inceleme 01 bulguları için):**
- `INVT/Architecture/LedgerImmutabilityArchitectureTests.cs:130-171` (PUT / DELETE bekçisi; istisna deseni `:147-167`, DELETE yasağı `:160`,
  donmuş PUT listesi `:168-170`).
- `INVT/Architecture/SingleSystemOfRecordArchitectureTests.cs:68-80`, `:87-99`, `:104`, `:115-119`.
- `INV/Domain/Warehouse/Rules/WarehouseRecordCodeRules.cs:14-25`, `:30`, `:36`; `INV/Persistence/Warehouse/WarehouseRecordCodeAllocator.cs:38`.
- `INV/Domain/Entities/InventoryTransaction.cs:77` (`IdempotencyKey`); `INV/Persistence/InventoryIndexConfiguration.cs:34-35` (tekil anahtar).
- `INV/Domain/Entities/InventoryBalance.cs:33-48` (`OnHand`, `LastMovementId`); `INV/Persistence/Repositories/InventoryLedgerRepository.cs:175-178`
  (posting işlemi), `:612-631` (bakiye güncellemesi: `Version` +1, `LastMovementId`, `UpdatedAt = CreatedAt`);
  `INV/Persistence/Warehouse/WarehouseTaskRepository.cs:127` (`ReadConcern.Snapshot` deseni), `:130` (tekil ihlal eşlemesi).
  Bakiye `Version`'ı rezervasyon ve projeksiyon yeniden anahtarlamasıyla da değişebildiği (`ReservationPositionOperations.cs:159`, `:173`;
  `LedgerProjectionReKey.cs:73`, `:92` — hangi koleksiyona yazdığı satır düzeyinde ayrıca doğrulanmadı) için tutarlılık `Version` sayımına
  değil bakiye denklemine dayandırıldı (§8.4).
- `INVT/Expiry/ExpiryQuarantineTypeExemptionTests.cs:25-39`, `:117`, `:120`, `:124`, `:127-134`.
- `INVT/CentralAudit/CentralAuditDeclarationTests.cs:83-86`, `:116`; `INV/Persistence/Warehouse/PendingConfirmationReconcilerHostedService.cs:62`.
- `INV/Application/Features/Inventory/Ports/IPostingKeyLookup.cs:14-15`; `INVT/Warehouse/WarehouseRegistrationTests.cs:98-100`.
- Atıf yapılan SCE paketleri ve `domain-config.md`: `git diff --stat c101e22fa ecf085a0c` boş.
- **Hâlâ ölçülmedi:** sürücünün `WithTransactionAsync` yeniden deneme süresi (W seçiminin dayanağı, çıkarım); büyük depoda `source=manual`
  sorgusunun süresi; AC'lerin geçmesi ve sabotajların kırmızıya dönmesi (kod yok).

### 19.3 Çıkarımlar
- Plan "yalnız 0173'e bağlı" (`:78`) Blueprint bağımlılık kapısıdır; çalışma zamanı kuralları 0173 ailesinden (FU02 / FU03 / 0174–0177) gelir
  ve bu paket onlara bağımlıdır (çıkarım: kapı ≠ çalışma zamanı bağımlılığı).
- `ExpectedQuantity` bakiyenin anlık kopyasıdır; ikinci bakiye sayılmamasının şartı güncellenmemesi ve stok kararı vermemesidir (AC-3, AC-4).
- Delta posting, onay ile posting arasındaki hareketlere dayanıklıdır; asıl risk **fiziksel sayım anı ile giriş anı** arasındaki harekettir —
  `MovementDuringCount` bayrağı bunu yakalar ama önlemez; kilit bilinçli olarak yoktur (Q-6 = B — depo durmaz).
- Staging'de ayrılmış stoğun sayımı `COUNT_LOSS`'ta sıkça rezervasyon reddi üretir (MOD-0178 S2 bağları); Q-9 kararı bu yüzden DL-3 kapısıdır.
- `form_field_count = 8` sınırdadır; Q-1 = A ve Q-8 = A alan eklemez / çıkarmaz → **slim** kalır (§4.1). Yeni bir yaratma alanı eklemek
  compact'a geçiş ve paket revizyonu demektir.
- `golden_reference` / `form_field_count` yalnız `CycleCounts` yaratma formu içindir; `CountVariances` ve `CountEvidenceExports` yaratma formu taşımaz.

### 19.4 Kararlar (r0'da açık; r1'de sahip kararıyla kapandı)
r0'da hiçbiri uydurulmadı; her biri öneri + seçenek + karar sahibi taşıyordu. **r1 (2026-11-06):** sahip (Beste) 24 kararın hepsini verdi —
Q-6, Q-13, Q-21, Q-22, Q-23 adıyla; geri kalan 19'u (Q-1…Q-5, Q-7…Q-12, Q-14…Q-20, Q-24) "öneri kabul". Öneri metni olduğu gibi korundu;
karar son sütundadır ve etkisi ilgili bölümlere işlendi (revizyon notu). "Q'ya bağlı" AC kalmadı. **r2 (2026-11-06):** sahip Q-21'i A
olarak teyit etti (yeni izin yok) ve Q-22'nin kapsamını daralttı (yalnız görev modeli; Q-7 = B geçerli) — ilgili satırlar güncellendi.

| Kimlik | Soru | Öneri | Seçenekler | Karar sahibi | Karar (r1) |
|---|---|---|---|---|---|
| Q-1 | Sayım türleri ve kör sayım | `Cycle` + `Full`; `Blind` ayrı bayrak; kör sayımda beklenen submit'e kadar hiçbir cevapta yok | A öneri · B `Spot` türü ekle · C kör sayım yok | Beste | Karar (sahip, 2026-11-06): öneri kabul |
| Q-2 | Döngü sıklığı / ABC | v1 elle planlama; otomatik üretim FU-0181-ABC | A öneri · B ABC sınıfına göre otomatik sayım takvimi (ABC verisinin kaynağı ölçülmedi) | Beste; ABC verisinin sahibi TBD | Karar (sahip, 2026-11-06): öneri kabul |
| Q-3 | Onay eşiği (miktar / değer / %) | şirket ayarı mutlak + %; varsayılan 0 (her fark onay); değer eşiği yok (değerleme yok) | A öneri · B yalnız mutlak · C değer eşiği (değerleme gelince) | Beste (+ finans TBD) | Karar (sahip, 2026-11-06): öneri kabul |
| Q-4 | Onaylayan rol ve onay yolu | modül içi onay, `cycle-count.variances.approve`, "Onaylayıcı" rolü (AuthService WP) | A öneri · B MOD-0023 iş akışı (MOD-0175 emsali) | Beste; rol şablonu Ali (Auth) | Karar (sahip, 2026-11-06): öneri kabul |
| Q-5 | Dört göz | zorunlu: sayan / submit eden onaylayamaz; e-imza v1 yok | A öneri · B ayarlanabilir · C MOD-0022 e-imza | Beste | Karar (sahip, 2026-11-06): öneri kabul |
| Q-6 | Lokasyon kilidi mi, anlık görüntü + hareket farkı mı | B: kilit yok; anlık görüntü + `MovementsSinceSnapshot` + `MovementDuringCount` bayrağı + açık sayım çakışma yasağı | A defter posting'inde "sayımdaki bin" kilidi (MOD-0173 seam, XMC) · B öneri · C yalnız UI uyarısı | Beste (A seçilirse MOD-0173 sahibi MVP-1 CT) | **Karar (sahip, Beste, 2026-11-06): B** — lokasyon kilidi yok; anlık görüntü alınır, sonraki hareketler farka eklenir, depo durmaz; açık sayım çakışma yasağı (yalnız sayım–sayım, hareketi engellemez) kalır (§8.2, §8.4, AC-13, AC-19) **r3 (F-5, F-6):** tutarlılık snapshot okuma + bakiye denklemiyle, çakışma bin talebiyle zorlanır (§4.7, §8.2, §8.4, AC-13, AC-52). |
| Q-7 | Görünen kod `{ŞİRKET}-CNT-…` (RCS-001) | OTOMATİK, önek `CNT`; MOD-0178 geçici portuna `CNT` türü (XMC) → MOD-0040-FU02 DL-8'e `CNT` eklenir; RCS-001 §3 satırı ayrı sahip onayı (korunan yol) | A ortak servisi bekle · B öneri | Beste (RCS K2 + 0178 sahibi) | Karar (sahip, 2026-11-06): öneri kabul. **r2 teyidi:** Q-7 = B geçerli — `CNT` türü MOD-0178 kayıt kodu portu `IWarehouseRecordCodeAllocator`'a XMC-001 ile eklemeli eklenir (sahip Beste); Q-22 buna engel değildir **r3 (F-3):** dosya hedefi `WarehouseRecordCodeRules.cs:14-25` `TypePrefixes` (+ port belge yorumu); MOD-0178 Domain dosyası, §6 istisnası. |
| Q-8 | Karantina / tutulan stok sayımı; `COUNT_GAIN` statüsü | v1 yalnız `AVAILABLE` sayılır ve post edilir; tutulan kovalar salt okunur; kazanç `AVAILABLE`'a | A öneri · B tutulan kovaları say, farkı MOD-0175'e istisna olarak yönlendir · C GxP: bulunan stok `QUARANTINE`'e (MOD-0175 hold otomatik) | Beste (+ kalite TBD) | Karar (sahip, 2026-11-06): öneri kabul |
| Q-9 | Rezervasyonlu stok farkı (FU-03-COUNT) | A: reddet, `Refused` + "rezervasyon engeli", sahibi bırakınca `retry` | A öneri · B yalnız serbest miktarı post et, kalanı istisna · C 0181 rezervasyonu bırakır (FU03 seam) | Beste (FU03 sahibi MVP-1 CT) | Karar (sahip, 2026-11-06): öneri kabul |
| Q-10 | Seri / lot sayımı | lot düzeyi zorunlu; kayıtlı olmayan lot `Found`'da reddedilir; seri kontrollü SKU v1'de post edilmez | A öneri · B seri listesi girişi ve seri düzeyi düzeltme · C kayıtsız lotu kabul et | Beste | Karar (sahip, 2026-11-06): öneri kabul |
| Q-11 | Yeniden sayım kuralı | elle tetik; zincirde en çok 2; farklı sayan önerilir, zorunlu değil | A öneri · B fark eşiği üstünde otomatik yeniden sayım · C farklı sayan zorunlu | Beste | Karar (sahip, 2026-11-06): öneri kabul |
| Q-12 | Mobil 375 px ve barkod | sayım formu 375 px zorunlu (AC-39); barkod yok, opak `scanRef` (AC-46) | A öneri · B MOD-0182'yi bekle | Beste; MOD-0182 / MOD-0365 sahibi TBD | Karar (sahip, 2026-11-06): öneri kabul |
| Q-13 | Build vs Blueprint `Buy/Partner` | Build (MOD-0178 W-1 emsali); Blueprint düzeltmesi EA'ya FU | A Build · B Buy / Partner | Beste / EA | **Karar (sahip, Beste, 2026-11-06): A — Build** (içeride yazılır). Gerekçe: stok defteri (MOD-0173) bizde; dış ürün bu defterle konuşamaz. Blueprint `Buy/Partner` sapması W-0181-01 (§0); düzeltme EA'ya (FU-0181-EA) |
| Q-14 | AI Assist kapsamı | MVP-5'te dışarıda; FU-0181-AI | A öneri · B Summarize (fark özeti) HITL ile | Beste | Karar (sahip, 2026-11-06): öneri kabul |
| Q-15 | API taban yolu ve Gateway | A: `/api/warehouse/…` altında, `ocelot.json` değişmez; 0178 rota ailesi onayı | A öneri · B `/api/cycle-counts` yeni rota | Beste (0178 sahibi) + integration-agent | Karar (sahip, 2026-11-06): öneri kabul |
| Q-16 | İzin namespace'i ve manifest kodu | `cycle-count.*`; `CYCLE-COUNTING` | A öneri · B başka ad | Beste | Karar (sahip, 2026-11-06): öneri kabul |
| Q-17 | Hareket gerekçesi (MOD-0048) | sabit opak kod `CYCLE_COUNT_VARIANCE`; MOD-0048 listesi gelince bağlanır | A öneri · B MOD-0048'den seçmeli gerekçe | TBD (MOD-0048 sahibi) | Karar (sahip, 2026-11-06): öneri kabul |
| Q-18 | Evidence Pack biçimi | PDF + CSV (expiry / recall kanıt dışa aktarımı emsali) | A öneri · B yalnız CSV | Beste | Karar (sahip, 2026-11-06): öneri kabul |
| Q-19 | Değerleme etkisi raporu / posting tarihi | v1 dışı; `postingDate` = ilk deneme günü | A öneri · B dönem kapanışına göre tarih kuralı | Beste (+ finans TBD) | Karar (sahip, 2026-11-06): öneri kabul |
| Q-20 | Denetim sınıfı (BL-501 bağlı, ölçüldü) | K2 sınıfı: GxP stok kaydı; `RequireEnlistment` kapalı-başarısız | A öneri · B K1 | Beste | Karar (sahip, 2026-11-06): öneri kabul |
| Q-21 | MOD-0173 elle `COUNT_GAIN` / `COUNT_LOSS` (`MOD-0173 :714-717`) 0181'den sonra kalır mı | v1 kalır, 0181 dokunmaz | A öneri · B elle `COUNT_*`'ı yalnız 0181'e bırak (MOD-0173 değişikliği, XMC) | Beste | **Karar (sahip, Beste, 2026-11-06; r2 teyidi): A** — elle `COUNT_GAIN` / `COUNT_LOSS` MOD-0173'te bugünkü izinle (`inventory.movements.create`) **aynen kalır**; PKS-001 §2 gereği yayımlanmış anahtar daraltılmaz — **yeni izin eklenmez, MOD-0173'e dokunulmaz, XMC yok**. 0181 elle `COUNT_*` hareketlerini yalnız okuma tarafında "Elle" olarak ayrıştırır; sayım ekranı asıl yoldur (§2.4, AC-47). (r1'deki ek izin yaklaşımı geri alındı.) |
| Q-22 | Sayım görevi modeli | 0181'in kendi kaydı (`wms_count_*`); `wms_tasks`'a `Count` türü eklenmez | A öneri · B MOD-0178 `WarehouseTask` + `Kind = Count` (XMC) | Beste | **Karar (sahip, Beste, 2026-11-06): A** — sayım görevi MOD-0181'in kendi kaydı (`wms_count_*`); MOD-0178 görevi kullanılmaz. **r2 teyidi:** "MOD-0178'e dokunulmaz" **yalnız görev modelini** (`WarehouseTask*`, `wms_tasks`) kapsar; Q-7 = B geçerlidir — `CNT` türü MOD-0178 kayıt kodu portuna XMC-001 ile eklenir (sahip Beste, §5) **r3 (F-3):** `CNT` eklemesi `WarehouseRecordCodeRules.TypePrefixes`'e yapılır; görev modeli dosyaları yine değişmez. |
| Q-23 | Kod hattı / dal | sahip kararı: MVP-1 tek çalışma dalı mı, `feature/sce/mod-0181-cycle-counting` mı | A tek çalışma dalı · B ayrı dal | Beste | **Karar (sahip, Beste, 2026-11-06): A** — dal `feature/sce/mod-0173-inventory-ledger-valuation` (tek çalışma dalı; künye `branch`) |
| Q-24 | Bir sayımın satır sınırı | 2000 satır (`MaxLinesPerCount`, ayarlanabilir) | A öneri · B sınır yok (bakiye okuması 5000 sınırı emsali) | Beste | Karar (sahip, 2026-11-06): öneri kabul |

**r3 — inceleme 01 kapanışı:** F-1 sahip kararı A (Beste, 2026-11-06) ile, F-2…F-18 inceleyicinin önerileri doğrultusunda kapatıldı
(eşleme revizyon notu r3'te). Kapanış bir belge kapanışıdır; yeniden bağımsız inceleme (CT-APR-02) gerekir.

**r6 — son bakış 02 kapanışı:** SB2/F-1…SB2/F-3 kapatıldı (eşleme revizyon notu r6'da); yeniden bağımsız inceleme gerekir.

**r5 — son bakış 01 kapanışı:** SB1/F-1…SB1/F-9 kapatıldı (eşleme revizyon notu r5'te); yeniden bağımsız inceleme gerekir.

**r4 — inceleme 02 kapanışı:** 02/F-1…02/F-7 kapatıldı (eşleme revizyon notu r4'te); yeniden bağımsız inceleme gerekir.

**Kalan açık nokta (r3, r4'te güncellendi):**
1. **F-17 → izlenen kapı (02/F-7):** PKS-001 §4 `cycle-count.*` ve RCS-001 §3 `CNT` satırları `.antigravity/**` değişikliğidir; onaylayan Beste
   (kullanıcı onayı, Çekirdek md. 6), yazan ayrı WP, kapanış modül PR'ı açılmadan önce; §18 işaretsiz maddesiyle izlenir (§6).
2. **F-1 / G-0181-01:** Golden Slim'den adlı sapma (Delete komutu yok, PUT / DELETE yerine POST) — sahip kararıyla verildi; DL-4'te
    `verify_datatable_page.py` satır eylemi için sapma verirse dokunma protokolüyle sorulur.
3. **F-5 / W:** W = 10 dk'nın dayanağı çıkarımdır (sürücü yeniden deneme süresi ölçülmedi); yanlışsa bakiye denklemi kapalı-başarısız
    yakalar (yanlış post yok, yalnız gereksiz yeniden sayım).
4. r2'den devreden: elle `COUNT_*` okumasının büyük depoda süresi (aşağıda r2 madde 2) — hâlâ açık.

**r8 durumu (2026-11-11, §19.5):** madde 1 — iki satır WP-MOD0181-ANTIGRAVITY-ROWS ile MVP-1 hattında yazıldı (`99ea4c5c1`, sahip onayı Beste
2026-11-10), main'de yok; hat PR'ı main'e girince kapanır (§18). Madde 2 — DL-4'te `verify_datatable_page.py` iki modülde PASS (geliştirici ölçümü,
`LINE:docs/records/audits/2026-11/mod-0181-dl4-ct-acceptance-2026-11-11.md:20`); sapma sorusu doğmadı. Madde 3 — değişmedi. Madde 4 — DL-3'te
ölçüm testi kuruldu (`LINE:INVT/CycleCount/CycleCountManualMovementTests.cs:141-220`), ölçülen süre bir kayda yazılmadı; açık kalır.

**Kalan açık nokta (r2, tarihçe):**
1. r1'in iki uygulama notu (Q-21 / PKS-001 §2; Q-22 ile Q-7 = B'nin okunuşu) **r2'de sahip teyidiyle kapandı** (Beste, 2026-11-06): Q-21 = A, yeni
   izin yok; Q-22 yalnız görev modeli, Q-7 = B geçerli.
2. **Elle `COUNT_*` okumasının performansı (ölçüm, karar değil):** defter hareketlerinde `MovementType` index'i yok (ölçüldü,
   `InventoryIndexConfiguration.cs:29-58`). Paket bu yüzden `source=manual|all` sorgusunu depo + ≤ 31 günle sınırlar ve bin index'lerini kullanır
   (§2.4). Büyük depoda süre ölçülmedi; DL-3 ilk ölçümüdür. Yetmezse tek yol MOD-0173'e index talebidir — Q-21 = A ("MOD-0173'e dokunulmaz")
   ile çeliştiği için ancak sahip kararıyla (MVP-1 CT, Beste).

**Plan hizalaması (2026-11-01 kuralı):** bu oturuma modülün plan satırı (`1.x.y` yetenek kimliği, plan MVP kimliği) verilmedi; plan dosyası depoda
değildir. Dilim tablosunda `plan kimliği yok` / `plan satırı yok` yazıldı. Depodaki yol haritası belgesi MVP-5'i söyler (`integration-phase-and-mvp5-start-plan-2026-10-21.md:78`).

### 19.5 r8 — dilim durumu, DL-3 / DL-4 kayıt kararları, açık noktalar (2026-11-11)

**Okunan kaynaklar (r8, salt okuma):** `LINE:docs/records/audits/2026-11/mod-0181-dl1-ct-acceptance-2026-11-09.md` (tamamı; main'de de var),
`LINE:…/mod-0181-dl2-ct-acceptance-2026-11-10.md`, `LINE:…/mod-0181-dl3-ct-acceptance-2026-11-10.md`, `LINE:…/mod-0181-dl4-ct-acceptance-2026-11-11.md`
(tamamı); `LINE:INV/Application/Features/CountVariances/Handlers/CommandHandlers/ResolveCountAdjustmentIntegrityHandler.cs:60-122`;
`LINE:INVT/CycleCount/CycleCountRecoveryTests.cs:180-255`; `LINE:INVT/CycleCount/CycleCountSettingsTests.cs:71-73`,
`LINE:INVT/CycleCount/CycleCountArchitectureTests.cs:87-95`, `LINE:INVT/CycleCount/CycleCountDecisionRulesTests.cs:23-24`,
`LINE:INVT/CycleCount/CycleCountRecountTests.cs:123`, `LINE:INVT/CycleCount/CycleCountManualMovementTests.cs:141-220`;
`LINE:INV/Api/CycleCount/CycleCountRequestReader.cs:69-86`; `LINE:frontend/Diten.Web/Views/Warehouse/{CycleCounts,CountVariances}/` (dosya listesi,
`Layout` satırları); commit mesajları `88054ac8a`, `e9946f076`, `96e25bf9b`, `5ab424fc0`, `94d40e853`, `99ea4c5c1`;
`docs/records/reviews/MOD-0181/2026-11-06-acf91c85-son-bakis-04.md`; `docs/analysis/contracts/drafts/wms-count-bundle-v1-proposal.md:1-12`;
`scripts/pack_approval.py check` çıktısı (r8 notu); `execution/approvals/approvals.tsv:67`, `execution/approvals/reviews.tsv` (MOD-0181 satırları).
Ana çizgi ölçümleri `git merge-base --is-ancestor` ile (main = `3b42f0005`).

**Dilim durumu (kaynaklı; "VERIFIED" CT kod doğrulamasıdır, kabul (ACCEPTED) değildir):**

| Dilim | Durum | Kod (commit'ler) | Main'de mi | Kayıt | Açık kalan |
|---|---|---|---|---|---|
| DL-1 | **CT VERIFIED** (önce KOŞULLU; WP-0181-DL1-FIX-01 yeniden doğrulaması 2026-11-09) | `fca238d20` (taslak), `6263d10f7`, `2e37b9b0f`, `446cb58db`; düzeltme `7bd8688a7`, `3480daffd` | **evet** — PR #397 (`7e8aa77d87`) | `docs/records/audits/2026-11/mod-0181-dl1-ct-acceptance-2026-11-09.md:10-11`, `:133-134`, `:218` | — (kaydın "açık kalanlar"ı sonraki dilimlere geçti) |
| DL-2 | **CT VERIFIED (DL-2 kodu)**, 2026-11-10; hat ORTA-1'i (`CNT` katalog testi) sahip kararı (a) ile kapandı | `7e75c22a7`, `967478ad9`, `96e25bf9b` | hayır — yalnız MVP-1 hattında | `LINE:…/mod-0181-dl2-ct-acceptance-2026-11-10.md:7-8`, `:30-35`, `:46` | seri kontrollü satırın tam sayı kuralı ve eşzamanlı giriş testle ölçülmedi (`:43`) |
| DL-3 | **CT VERIFIED**, 2026-11-10 (ENGEL yok; ORTA-1 / ORTA-2 sahip kararıyla DL-4'e) | `2d42a5380`, `d3728e393`, `65b968b64`, `5ab424fc0` | hayır | `LINE:…/mod-0181-dl3-ct-acceptance-2026-11-10.md:4-7`, `:53` | Role Permissions köprüsü ve `wms_count_settings` onayının teyidi (`:49-50`, aşağıda) |
| DL-4 | **CT VERIFIED (kod ve testler)**, 2026-11-11 — **ACCEPTED değil** | `ee2538b6d` (main merge), `a46ec0952`, `88054ac8a`, `e0bf26918`, `e89891108`, `e9946f076` | hayır | `LINE:…/mod-0181-dl4-ct-acceptance-2026-11-11.md:4-8`, `:43` | iki kapı: (1) canlı ölçüm — AC-39 375 px, AC-38 yetkisiz yüzey, `ar` ekranı (filo kapalı, kiracı girişi sahipte); (2) §24 DL-4 kabul kapısı AuthService rol şablonu (Q-4 = A; Ali, MOD-0018-FU31) |
| DL-5 | **başlamadı** | — (`CountEvidenceExport*` hatta 0 dosya) | — | — | AC-43, AC-44, AC-50 |
| DL-6 | **başlamadı** | — (`Mod0181CycleCountRouteTests` hatta yok) | — | — | AC-45 (integration-agent) |
| WMS-COUNT-BUNDLE | **taslak** (`docs/analysis/contracts/drafts/wms-count-bundle-v1-proposal.md`) | `fca238d20`, `2d42a5380`, `a46ec0952` | taslak main'de (DL-1 hali); DL-3 / DL-4 ekleri hatta | DL-4 kaydı `:41` | dondurma ayrı CT adımı; taslağın başlığı kaynak olarak "paket r7"yi anar — r8 onaylanınca taslak güncellenmeli (bu paketin dışında) |

Sıra kuralı (§24, F-10) tutuyor: DL-4 kod doğrulaması DL-3 doğrulamasından sonra. **Dilim tablosu (§23) değişmedi.**

**DL-3 / DL-4 kayıtlarındaki sahip kararları ve bulgular — paket metnine etkisi:**

| Kimlik (kayıt) | Karar / bulgu | Sahip kararı | Uygulama / kanıt | Paket metni |
|---|---|---|---|---|
| DL-3 ORTA-1 | AC-49 "manifest `ApiPermissions` tam olarak `settings.read` / `.configure`": DL-3'te test manifest yerine kendi sabitini ölçüyordu | Beste «Tamam», 2026-11-10 (DL-3 kaydı `:31-33`) | DL-4: eşitlik manifestin kendisinde — `LINE:INVT/CycleCount/CycleCountSettingsTests.cs:71-73`, `CycleCountArchitectureTests.cs:87-90` | doğru — **değişmedi** (AC-49 zaten "tam olarak" der) |
| DL-3 ORTA-2 | `AcceptHolder` aynılığında SKU / kalem yok | Beste «Ekle», 2026-11-10 (`:34-37`) | DL-4: `ResolveCountAdjustmentIntegrityHandler.cs:112-113`; testler `CycleCountRecoveryTests.cs:189`, `:211`, `:232`; CT sabotajı kırmızı (DL-4 kaydı `:26`) | **r8'de değişti** — §8.3, §12, AC-26 |
| DL-3 DÜŞÜK-1 | tolerans sınırı (`≤`) testsizdi (CT-3 `<` sabotajı yeşil kaldı) | — (DL-4 talimatı) | sınır satırları `LINE:INVT/CycleCount/CycleCountDecisionRulesTests.cs:23-24`; DL-4 kaydı `:29-30` "geliştirici sabotajlarıyla kapandı" | doğru — §8.5 "≤" der; **değişmedi** |
| DL-3 DÜŞÜK-2 | `MaxRecounts` "isteğin tamamı" karışık derinlikle test edilmemişti | — | `LINE:INVT/CycleCount/CycleCountRecountTests.cs:123` | doğru — §8.5 "isteğin tamamını … reddeder (kısmi yeniden sayım yok)"; **değişmedi** |
| DL-3 DÜŞÜK-3 | `Perm.Entity.VARIANCES` en / tr Title Case değil | — | DL-4'te kapandı (kayıt `:29-30`) | pakette metin yok |
| DL-3 DÜŞÜK-4 | §19.4 performans testi her koşuda 120 bin belge yazıyor, sınır (< 30 s) gevşek | — | test `LINE:INVT/CycleCount/CycleCountManualMovementTests.cs:141-220` (500 bin, 120 000 hareket, medyan < 30 000 ms); ölçülen süre yalnız test çıktısına yazılır, bir kayıtta yok | §2.4 / §19.4 "büyük depoda süre ölçülmedi" cümleleri **değişmedi**: ölçüm testi var, sayı kayıtlı değil — açık nokta olarak kalır |
| Gateway rota sayısı | `Mod0178WarehouseRouteTests` 45 → 54 (DL-1), 54 → 57 (DL-2), 60 → 69 (DL-3), 69 → 70 (DL-4); 57 → 60 MOD-0178 DL-7 | Beste — DL-1 «İkisini de ekle» 2026-11-09; DL-2 commit mesajı 2026-11-10; DL-3 «Evet» "69 yap" 2026-11-10; DL-4 «70 yap» 2026-11-11 | `ocelot.json` değişmedi | **r8'de değişti** — §15 (eski "sabit listesine dokunulmaz" cümlesi kaldırıldı) |
| DL-4 brief ↔ paket | `Layout` yalnız sayfa görünümlerinde (partial'da çift kabuk; MOD-0178 AC-21 emsali) | CT "paket kazandı, uygun" (DL-4 kaydı `:36`) | `Layout` satırı iki `Index.cshtml` ve `CountSheet.cshtml`'de; `_*.cshtml`'de yok | **r8'de değişti** — AC-35 ve §9 lafzı "her bir dosyada" → "her sayfa görünümünde" (paket lafzı partial'ları da kapsıyordu) |
| DL-4 brief ↔ paket | "Toplu Sil" (`counts.bulk-delete`) | aynı (`:36-37`) | — | doğru — AC-41 zaten "toplu sil (`counts.bulk-delete`)"; **değişmedi** |
| DL-4 brief ↔ paket | `scanRef` UI'da yalnız bulunan stok panelinde | aynı | API iki uçta da kabul eder: `LINE:INV/Api/CycleCount/CycleCountRequestReader.cs:69-70` (`count`), `:86` (`lines`) | doğru — AC-46 ("sayım formunda … kabul edilir ve saklanır") ve §21 (`RecordCountLineCommand` → `ScanRef`) API düzeyinde tutuyor; **değişmedi** |
| DL-4 brief ↔ paket | `Note.ManualCount` paylaşılan yardım paneli `Note.*` çizmediği için `Step1`'e de yazıldı (paneli değiştirmek XMC) | aynı | — | doğru — §25 anahtarı tanımlar; metnin `Step1`'de de bulunması yasak değil; **değişmedi** |
| DL-2 notu | kör sayımda `movementDuringCount` / `snapshotDrift` bayrakları görünür (paketle uyumlu) | — | DL-2 kaydı `:13-15` | doğru — **değişmedi**; sahip isterse ekranda gizleme ayrı karar |

**Açık sahip kararları (DL-4 brief'inden eksik kalanlar — r8 kapsam eklemez; DL-4 kaydı `:39-40`):**

| Kimlik | Soru | Seçenekler | Karar sahibi | Durum |
|---|---|---|---|---|
| Q-25 | Sayım formunda gönderimde "sayılmamış satırlara git" yardımı | A paket revizyonu + DL-4 ek iş · B FU (v1 dışı) | Beste | **açık** |
| Q-26 | Fark İzi'nde "başlangıçta beklenen" (`ExpectedQuantity`) ve "sayıma kadar hareket" (`MovementsSinceSnapshot`) sütunları | A paket revizyonu + DL-4 ek iş (kör sayım izdüşüm kuralıyla, §4.3) · B FU | Beste | **açık** |
| Q-27 | Fark İzi'nde "seri" işareti (`SerialControlled`) | A paket revizyonu + DL-4 ek iş · B FU | Beste | **açık** |

**Kayıtlarda açık kalan onay teyitleri ve paket dışı dokunuşlar (bilgi; r8 §5 tablosunu değiştirmedi):** §5 seam tablosunda olmayan, sahip
onayıyla yapılmış başka-modül dokunuşları: `InventoryLedgerManifestCompletenessTests.cs:223` dışlaması ve `Mod0178WarehouseRouteTests` (DL-1 kaydı
`:19`, `:92-94`), `Mod0173Pm2InternalInventoryRouteTests` 6 → 7 (DL-1 kaydı `:145`, `:224`), `NavManifestL10nGuardTests` `PagelessUntil` (DL-1 kaydı `:141`),
Platform `RecordCodeTypeCatalogTests` `RuleAheadOfCatalogue` `CNT` (DL-2 kaydı `:30-35`; MOD-0040-FU02 DL-8 `CNT`'yi kataloğa alınca silinir),
Governance Role Permissions `RoleAssignmentsIndex.{7}.resx` / `_IndexL10n.cshtml` / `perm-label.js` (DL-3 kaydı `:49-50` — **sahip teyidi
bekleniyor**; `wms_count_settings` bildirimi de teyit bekliyor), `SharedResource.{7}.resx` `Perm.Entity.COUNTS` / `.VARIANCES` (eklemeli).
`CentralAuditDeclarationTests` sayısı AC-11'de `c101e22fa` tabanıyla "87 + …" yazılı; ölçüm dilim anındaki tabana göredir (DL-1 101 → 106, DL-3
109 → 116 — kayıtlar `:18`, `:48`); AC-11 metni değiştirilmedi.

### 19.6 r9 — okunan kaynaklar, ölçümler, açık noktalar (2026-12-02)

**Okunan kaynaklar (salt okuma):** karar kaydı `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-04.md` (tamamı; AA-7). origin/main
`7eb4c8354` (MVP-1 hattı `dcb3685a1` ve bu çalışma ağacında aynı blob): `RejectCountVarianceHandler.cs:1-56`, `ApproveCountVarianceHandler.cs:30-60`,
`CycleCountDecisionRules.cs:40-90`, `CycleCountErrorCodes.cs:23`, `frontend/Diten.Web/wwwroot/assets/js/Warehouse/CountVariances/index.js:90-215`,
`frontend/Diten.Web/Controllers/CountVariancesController.cs:10-20`, `:255-305`, `frontend/Diten.Web/Models/Warehouse/CycleCountProxy.cs:252-262`,
`services/Diten.InventoryService/tests/Diten.InventoryService.Tests/CycleCount/CycleCountDecisionTests.cs:60-95`,
`frontend/Diten.Web/tests/cycle-count-dashboard-variances-no-guid.test.js:1-90`; resx `git grep` (anahtar 28 dosya, `SelfApprovalNote` 7 dosya);
`docs/analysis/contracts/wms-count-bundle.openapi.yaml` (çalışma ağacı `:1-105`, `:418-445`; origin/main `:74`); `execution/approvals/approvals.tsv:83`
(origin/main). Ölçümler Revizyon 9 notundadır.

**Kapsam dışı gözlem (r9 değiştirmez; sahibe soru):** Fark İzi, (`Approved` + `Refused`) satırda her ret kodunda yalnız "Yeniden dene"yi sunar
(`index.js:107`), oysa sunucu `retry`'ı yalnız rezervasyon engelinde (`INSUFFICIENT_STOCK`) kabul eder (`CycleCountDecisionRules.cs:84-87`) ve bu
satırda `reject` / `recount`'a izin verir (§8.3; `CanReject` `:75`, `CanRecount` `:78`). Sonuç (çıkarım, canlı ölçülmedi): rezervasyon dışı bir
ret kodunda kullanıcı ekrandan yalnız 409 alan "Yeniden dene"yi görür, reddi ya da yeniden sayımı ekrandan yapamaz. Bu, DL-4 ekranının konusudur;
r9 kapsamına alınmadı (Ö-R9-1).

**Açık noktalar:**

| Kimlik | Soru | Seçenekler | Karar sahibi | Durum |
|---|---|---|---|---|
| Ö-R9-1 | (`Approved` + `Refused`) satırda ekranın sunduğu seçenekler (yukarıdaki gözlem) | A ayrı paket revizyonu + ekran düzeltmesi · B FU · C olduğu gibi kalır | Beste | **açık** |
| Ö-R9-2 | r9 onay satırının zamanı: r9 main'e girince r8 onayı düşer (bütün dilimler) | A r9 kendi turunda · B açık bir MOD-0181 dilim kabulüyle aynı tur | Beste (CT önerir) | **açık** |

**Revizyon 9b — okunan kaynaklar (salt okuma, 2026-12-02, bu çalışma ağacı):** `docs/records/reviews/MOD-0181/2026-12-02-12c98829.md` (tamamı);
`RejectCountVarianceHandler.cs:1-56`, `CountVarianceLineHandler.cs:1-90`, `ApproveCountVarianceHandler.cs:30-60`,
`ResolveCountAdjustmentIntegrityHandler.cs:1-80`, `CycleCountDecisionRules.cs:55-90`, `Api/Controllers/CycleCount/CountVariancesController.cs:72-101`
(`recount` → `variances.recount`, `resolve-integrity` → `variances.resolve`), `tests/…/CycleCount/WmsCountBundleContractTests.cs:20-125`, `:176-229`,
`tests/…/CycleCount/CycleCountContract.cs:90-110`, `tests/…/CycleCount/CycleCountRecoveryTests.cs:137-160`, `tests/…/CycleCount/CycleCountTestInfrastructure.cs:565-576`,
`docs/analysis/contracts/wms-count-bundle.openapi.yaml:70-105`, `:418-460`, `:1091`, `tests/…/Contract/Fixtures/` (1.0.0 ve 1.1.0 var, 1.2.0 yok);
resx: iki anahtarın 7 dildeki metni (`CountVariancesIndex.{7}.resx`; hata metni dört ailede her dilde aynı — 28 dosyada 7 ayrı değer), eylem adları
(`CycleCount.Action.Approve` / `.Reject` / `.RejectHolder`). Çıkarım: fr, es, zh, ar, ru metinleri CT'nin verdiği anlamdan bu oturumda
yazıldı; anadili konuşan bir gözden geçirme yapılmadı (canlı ölçüm DL-4 ar kapısıyla aynı).

## 20. Follow-up Items
- **FU-0181-ABC** — ABC sınıfına göre otomatik döngü (Q-2).
- **FU-0181-AI** — Blueprint AI Assist (Summarize / Extract / Recommend / Route) ve AI kapıları (Q-14).
- **FU-0181-VAL** — değerleme etkisi raporu ve değer eşiği (Q-3, Q-19); MOD-0173 değerleme motoruna bağlı.
- **FU-0181-HELD** — tutulan kovaların sayımı ve MOD-0175'e yönlendirme (Q-8 B), FU-0175-FU01-OUTBOUND ile birlikte.
- **FU-0181-SERIAL** — seri düzeyi sayım (Q-10 B).
- **FU-0181-BULK** — toplu onay / ret.
- ~~FU-0181-LOCK~~ — düştü: Q-6 = B (kilit yok, karar 2026-11-06).
- **FU-0181-REASON** — hareket gerekçesinin MOD-0048 listesine bağlanması (Q-17 = A; v1 sabit `CYCLE_COUNT_VARIANCE`).
- **FU-0181-RCS** — ortak kayıt kodu servisine geçiş (MOD-0040-FU02 DL-8 + FU-0178-RCS-01 ile; Q-7 = B).
- **FU-0181-EA** — Blueprint Build/Buy düzeltmesi (W-0181-01, Q-13 = Build) — EA'ya açık iş.
- **FU-0181-READAUDIT** — kanıt indirme okumalarının denetimi (AUD-001 §7).
- **FU-0181-BARCODE** — MOD-0182 tarama olaylarının `scanRef` kapısına bağlanması.
- **MOD-0173 sahibine not (0181 işi değil, Q-21 = A):** defter `SourceModule`'ü çağıranın beyanıdır, sunucuda modül bazında doğrulanmıyor
  (§2.4 ölçümü). 0181 bunu okuma tarafında §2.4'teki **iki yönlü** eşleşmeyle aşar (r5, SB1/F-5): hareketten satıra anahtar + `SourceModule` +
  `SourceLineId` + `SourceDocumentId`, satırın kendi kaydından harekete `Posted` → `TransactionId`, `Pending` → `CreatedAt ≥ FirstAttemptAt`,
  `IntegrityError` / `Refused` → eşleşme yok. Yalnız `Adjustment.TransactionId`'ye bakmak yetmez (AC-47 sabotajı); sunucu tarafı doğrulama
  gerekirse MOD-0173'ün kararıdır.

## 21. Audited Events

Servisin denetim altyapısı **bugün var**: `tests/architecture/audit-ledger/Diten.InventoryService.md:12` (`inventory-merkezi-iletim | b | işaret |
ICentralAuditDeclaration`); `RequireEnlistment` açık (`c101e22fa:INV/Api/Program.cs:66`). Kayıt ad ve gövde taşımaz; "olay adı" = `RequestType`
(komut sınıfı) + `Operation` (Platform enum adı, `CentralAuditPlatformValues.cs:37-52`); kategori `MasterData`; `SourceModule` = manifest kodu
(`CYCLE-COUNTING`, Q-16 = A). Önceki / sonraki ya da değişen alanlar yalnız `wms_count_events.Data`'dadır (aynı işlem, silinmez). Başarılı ve yazan komut 1 kayıt;
replay / 0 kayıt 0; başarısız iletilen 0 (§8.11). K2 sınıfı (Q-20 = A, karar 2026-11-06).

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| CreateCycleCountCommand | CreateCycleCountCommand + Create | CycleCount | b | Sonraki: Number, WarehouseId, CountType, Blind, kapsam, PlannedDate, AssignedTo, Note | — |
| UpdateCycleCountCommand | UpdateCycleCountCommand + Update | CycleCount | b | Önceki / sonraki: değişen form alanları | — |
| BulkDeleteCycleCountCommand | BulkDeleteCycleCountCommand + Delete | CycleCount (toplu, EntityId boş) | b | silinen her kaydın `Cancelled` + `SoftDeleted` + `Bulk` olayı (tekli iptalle aynı tür, 02/F-4) | — |
| ReleaseCycleCountCommand | ReleaseCycleCountCommand + LifecycleTransition | CycleCount | b | SnapshotAt, ScopeBinIds sayısı, satır sayısı, talep edilen bin sayısı (satır başına beklenen miktar yok — F-13) | — |
| CancelCycleCountCommand | CancelCycleCountCommand + LifecycleTransition | CycleCount | b | önceki durum, gerekçe, `SoftDeleted` (Draft'ta `true`), bırakılan bin talepleri (r3: ayrı Delete komutu yok, F-1) | — |
| RecordCountLineCommand | RecordCountLineCommand + Update | CycleCountLine | b | önceki / sonraki CountedQuantity, ScanRef | — |
| AddCountLineCommand | AddCountLineCommand + Create | CycleCountLine | b | Bin, SKU, lot, CountedQuantity | — |
| SubmitCycleCountCommand | SubmitCycleCountCommand + LifecycleTransition | CycleCount | b | satır başına fark özeti, bayraklar | — |
| ApproveCountVarianceCommand | ApproveCountVarianceCommand + LifecycleTransition | CycleCountLine | b | fark, karar, posting sonucu (Pending / Posted / Refused) | — |
| RejectCountVarianceCommand | RejectCountVarianceCommand + LifecycleTransition | CycleCountLine | b | gerekçe | — |
| RequestCountRecountCommand | RequestCountRecountCommand + Create | CycleCount (yeni) | b | RecountOfId, seçili kaynak satırlar, türetilen kapsam, istek alanları (AssignedTo, PlannedDate, Note, gerekçe), devredilen bin talepleri (r5, SB1/F-1) | — |
| RetryCountAdjustmentCommand | RetryCountAdjustmentCommand + Execute | CycleCountLine | b | deneme sayısı, sonuç, TransactionNumber | — |
| ResolveCountAdjustmentIntegrityCommand | ResolveCountAdjustmentIntegrityCommand + Execute | CycleCountLine | b | tutucu hareket, karar (`AcceptHolder` \| `Reject`), gerekçe, sonuç durumu (F-12) | — |
| ReconcilePendingCountAdjustmentCommand | ReconcilePendingCountAdjustmentCommand + Execute | CycleCountLine | b | lookup sonucu, Posted / IntegrityError (yalnız yazacak şey varsa gönderilir; MOD-0178 sweeper deseni) | — |
| UpdateCycleCountSettingsCommand | UpdateCycleCountSettingsCommand + Update | CycleCountSettings | b | önceki / sonraki tolerans, MaxRecounts, MaxLinesPerCount | — |
| CreateCountEvidenceExportCommand | CreateCountEvidenceExportCommand + Export | CountEvidenceExport | b | CountId, Format, Sha256 | — |

Kayda yazılmayacak alan: yok (parola / token / özel nitelikli veri taşınmaz).

## 22. Record Codes

| Kayıt türü | Sınıf | TÜR öneki (öneri) | Üretici | Gerekçe |
|---|---|---|---|---|
| Sayım (`CycleCount.Number`) | OTOMATİK | `CNT` | MOD-0178 geçici portu → MOD-0040-FU02 (Q-7 = B, karar 2026-11-06) | yüksek hacimli, kullanıcı değiştirmez |
| Sayım satırı | — | kod yok | — | kullanıcıya görünen kodu yok (bin kodu + SKU gösterilir) |
| Kanıt dışa aktarımı | — | kod yok | — | sayım numarasıyla anılır |

Biçim `{ŞİRKET}-CNT-{000001}`, sayaç (kiracı, şirket öneki, tür) başına, sıfırlanmaz, ASCII; kiracı genelinde tekil (RCS-001 §6). `CNT`'nin
RCS-001 §3 tablosuna yazılması korunan yol değişikliğidir (ayrı sahip onayı; Q-7 = B kararı bu satırı yazmaz).

## 23. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek: sayım kaydı ve plan (yarat / düzenle / iptal — Draft'ta soft delete, F-1) + bin talebi + salt okunur beklenen anlık görüntü (release) + izin + kiracı + denetim + kayıt kodu (arka uç) | Owned Objects, Entity Fields, Indexes, Repo Scope, Protected Paths, Dependencies, Servis ve kapsam, Beklenen miktar anlık görüntüsü, Durum makinesi, Merkezi denetim ve yerel iz, Kayıt kodu üretimi, Backend File Convention, Validation Rules, Failure Path to Verify, Authorization Convention, Audited Events, Record Codes | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | sayım girişi + bulunan stok + submit + fark hesabı + kör sayım (arka uç) | Fark hesabı, Durum makinesi, Lot ve seri, Validation Rules, Failure Path to Verify, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | onay + eşik + dört göz + COUNT_GAIN / COUNT_LOSS posting seam + kurtarma + rezervasyon reddi + yeniden sayım + seri satır kuralı + elle `COUNT_*` ayrışması (salt okuma, Q-21 = A) (arka uç) | Onay ve eşik, Defter kaydı ve kurtarma, Rezervasyon uzlaştırması, Karantina ve tutulan stok, Muafiyetler, Hata kodları, Failure Path to Verify, Audited Events | L3 + E5 | plan kimliği yok | plan satırı yok |
| DL-4 | ekranlar (Cycle Count Dashboard, sayım formu, Variance Trace) + manifest + 7 dil + 375 px + yardım | Layout & Shell Contract, Frontend File Contract, Ekranlar ve Blueprint soft pages, Page Help (UXH-001) | E4 | plan kimliği yok | plan satırı yok |
| DL-5 | Evidence Pack dışa aktarımı (arka uç + ekran) | CountEvidenceExport, Ekranlar ve Blueprint soft pages, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-6 | yalnız Gateway kapsama testi (integration-agent; DL-1'den sonra; `ocelot.json` değişmez — Q-15 = A, F-9) | Gateway / API Routing Decision | E3 | plan kimliği yok | plan satırı yok |
| DL-7 | ret kararına dört göz (r9, AA-7 / D-26): `reject`'te sayan ya da gönderen 403 `COUNT_SELF_APPROVAL_FORBIDDEN`, Fark İzi ret seçeneği `selfApproval` satırında gizli, 7 dil metni (arka uç + ekran) | Onay ve eşik, Hata kodları, Frontend File Contract, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Implementation Notes | E4 | plan kimliği yok | plan satırı yok |

## 24. Dilim kapıları ve bağlı kararlar

Paket onaylanmadan (künye `approved` / `ready-for-dev` + CT-APR-02 inceleme kaydı + CT-APR-01 onay satırı) hiçbir dilim başlamaz.

| Dilim | Başlamadan kapanması gereken kararlar | Seam'ler (XMC-001) | AC |
|---|---|---|---|
| DL-1 | kararlar kapandı (Q-1, Q-6, Q-7, Q-13, Q-15, Q-16, Q-20, Q-22, Q-23, Q-24 — r1); kalan: WMS-COUNT-BUNDLE taslağı (Q-22 / Q-7 okunuşu r2'de teyit edildi) | `SingleSystemOfRecordArchitectureTests`, `CentralAuditDeclarationTests`, `Program.cs`, `WarehouseRecordCodeRules.TypePrefixes` (`CNT`, Q-7 = B, F-3) | AC-1…AC-13, AC-51 (kısmi: GET/POST-only), AC-52 (a) (release snapshot) |
| DL-2 | kararlar kapandı (Q-1, Q-6, Q-10 — r1) | `CentralAuditDeclarationTests` (sayı) | AC-14…AC-20, AC-52 (b), (c) — AC-52 burada kapanır |
| DL-3 | kararlar kapandı (Q-3, Q-4, Q-5, Q-8, Q-9, Q-10, Q-11, Q-17, Q-19, Q-21 — r1); kalan: elle `COUNT_*` okuma performansı ölçümü (§19.4) | `ExpiryQuarantineTypeExemptionTests`, `CentralAuditDeclarationTests`; MOD-0173'e seam yok (Q-21 = A, r2); `LedgerImmutabilityArchitectureTests` ayar istisnası (F-1) | AC-21…AC-34, AC-47, AC-48, AC-49, AC-51 (ayar istisnasıyla kapanır) |
| DL-4 | karar kapandı (Q-12 — r1); AuthService rol şablonu WP'si (Q-4 = A; Ali) kabul kapısı | — | AC-35…AC-42, AC-46 |
| DL-5 | karar kapandı (Q-18 — r1) | `CentralAuditDeclarationTests`, `SingleSystemOfRecordArchitectureTests` (kanıt koleksiyonları) | AC-43, AC-44, AC-50 |
| DL-6 | karar kapandı (Q-15 = A — r1) | gateway test projesi (integration-agent); `ocelot.json` değişmez | AC-45 |
| DL-7 | karar kapandı (AA-7 / D-26 — r9); DL-3 (ret ucu) ve DL-4 (Fark İzi) kodu yerinde; WMS-COUNT-BUNDLE 1.3.0 CT adımı (§18 r9 / 9b maddesi) DL-7 testlerinden önce kapanır (9b, F-2) | — (0181 içi; yeni komut yok, `CentralAuditDeclarationTests` sayısı değişmez) | AC-53…AC-58 |

Sıra: DL-1 → DL-2 → DL-3 → DL-4 → DL-5. DL-4'ün geliştirmesi DL-2'den sonra DL-3 ile paralel yürüyebilir, ama **DL-4 kabulü DL-3 kabulünden
sonradır** (AC-38 `variances.read` sayfası, AC-40 `Refused` ve elle `COUNT_*` KPI'ları, Variance Trace onay / ret / retry eylemleri DL-3 uçlarına
dayanır — F-10); DL-6 DL-1'den sonra her an. Bütün dilimler tek çalışma
dalında yürür: `feature/sce/mod-0173-inventory-ledger-valuation` (Q-23 = A, karar 2026-11-06). MOD-0178 ile paralel
yürür (`SCE/MOD-0178-putaway-picking-packing.md:136`); paylaşılan test dosyalarında (§5) sayı / liste çakışması birleştirmede sırayla çözülür.
**r9:** DL-7, DL-3 ve DL-4 kodundan sonra, aynı çalışma dalında; DL-5 / DL-6'ya bağlı değildir. **Kapı sırası (9b, F-2):** r9 onay satırı
(CT-APR-01) → WMS-COUNT-BUNDLE 1.3.0 CT adımı (pin = onay satırındaki LF sha; §18 maddeleri 1–4; sözleşme testleri yeşil) → DL-7 kodu ve testleri
(AC-53…AC-58). 1.3.0 inmeden yazılan AC-53 / AC-54 testi `CodeProblem` ölçümünde kırmızıdır; bu sıra bu yüzden kapıdır.

## 25. Page Help (UXH-001)
- `CYCLECOUNTS` → `Help.CYCLECOUNTS.Purpose`, `.Audience`, `.Step1Title`/`.Step1` … `.Step4` (1: depo ve kapsamı seç, 2: sayımı başlat — anlık
  görüntü alınır, 3: sayım formunda miktarları gir, 4: gönder ve farkları izle); `.Immediate` ("Başlatılan sayımın kapsamı değişmez; iptal
  gerekçe ister"); ilgili `Help.CYCLECOUNTS.Related.COUNTVARIANCES`.
- `COUNTSHEET` → `Purpose`, `Audience`, `Step1..3` (bin bin say, bulunan stoğu ekle, gönder); kör sayımda beklenen gösterilmez notu.
- `COUNTVARIANCES` → `Purpose`, `Audience`, `Step1..4` (farkı incele, onayla / reddet / yeniden say, rezervasyon engelinde "Yeniden dene",
  defter hareketine git); `.Immediate` ("Onay stoğu hemen düzeltir; geri alma Stok Hareketleri'nde ters kayıttır"); `.Note.ManualCount`
  ("'Elle' satırlar Stok Hareketleri'nden girilmiş sayım düzeltmeleridir; onay ve dört göz dışındadır. Sayım farkı için asıl yol bu ekrandır.");
  `Related.CYCLECOUNTS`.
- `COUNTEVIDENCE` (DL-5) → `Purpose`, `Audience`, `Step1..2` (sayımı seç ve dışa aktar, dosyayı indir).
- Kiracı modülü → 7 dil. **Tur yok** (beş akıştan biri değil).
