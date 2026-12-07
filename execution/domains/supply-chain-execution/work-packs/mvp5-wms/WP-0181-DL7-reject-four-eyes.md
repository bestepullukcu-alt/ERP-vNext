# WP-0181-DL7 — MOD-0181 Sayım DL-7: ret kararına dört göz (r9, AA-7 / D-26; arka uç + ekran)

- **Kimlik:** WP-0181-DL7 · **Modül:** MOD-0181 Cycle Counting (supply-chain-execution, `Diten.InventoryService` 5067, kiracı modülü, 7 dil).
  Web 5001 yalnız Gateway 5000 üzerinden.
- **Paket:** `execution/domains/supply-chain-execution/module-packs/MOD-0181-cycle-counting.md` **r9 (9b)**, LF sha256
  `746afb6fa853d9a70bb008ae1eed0ba221e5a5bbb39e16c2c5d43264bfe5ccb1` (CT ölçümü 2026-12-07: `origin/main`, MVP-1 hattı `ee02dfe11` ve CT zinciri aynı).
  Paket dosyası bu dilimde **değişmez** (değişirse onay düşer).
- **Onay satırı:** `origin/main:execution/approvals/approvals.tsv:148` (commit `4afd5e0d5`, main'e birleşti) — yazan `bestepullukcu-alt`, onaylayan Ali
  (GitHub `GMG-ERP`), 2026-12-02. Bağımsız inceleme `reviews.tsv:497` → `docs/records/reviews/MOD-0181/2026-12-02-746afb6f.md` — UYGUN.
  (Not: satırın serbest not alanı hâlâ "onay bekliyor — Ali (GMG-ERP)…" der; onaylayan sütunu doludur — §12 B-3.)
- **Sözleşme:** `docs/analysis/contracts/wms-count-bundle.openapi.yaml` **1.3.0 FROZEN** — CT tek yazıcı adımı, **dondurma commit'i A `b0e7ea18e`**
  (dal `docs/ct/wms-count-contract-freeze-01`, taban MVP-1 hattı `ee02dfe11`). Aynı dalda üstüne **commit B `0b96f7b0c`** (WMS-BUNDLE 1.4.0 +
  WMS-COUNT-BUNDLE 1.4.0, MOD-0182 DL-3 — bu dilimi etkilemez, yalnız sözleşme sürümü 1.4.0 görünür). Bu dilim sözleşme dosyasına, fikstürlere,
  `WmsCountBundleContractTests.cs`'e ve Gateway sürüm sabitine **yazmaz**; uyuşmazlık görürse durur, CT'ye yazar.
- **Dilim:** DL-7 (paket §23 DL-7 satırı `:1637`, §24 DL-7 satırı `:1651`, kapı sırası `:1658-1660`). **Kanıt seviyesi:** E4 (§23).
- **Sahip:** Beste (merkez). **Yürüten:** geliştirici oturumu. **CT doğrulayıcı:** MVP-5 WMS CT.
- **Durum: HAZIR — G-1 KAPALI (CCC-78): A hatta `584b66be2` ile girdi; dal `584b66be2`'den kesilir** (§1.2 G-1). Bu WP kod, commit, push, PR ya da
  `.antigravity/**` değişikliği izni değildir; kod iznini kapı + kuyruk sırası (CCC-70) verir.
- Yetki: paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`. WP ile paket çelişirse **paket geçerlidir**; çelişkiyi CT'ye yaz.

`INV` = `services/Diten.InventoryService/src/Diten.InventoryService.`, `INVT` = `services/Diten.InventoryService/tests/Diten.InventoryService.Tests/`,
`WEB` = `frontend/Diten.Web/`. Kod satırları MVP-1 hattı `ee02dfe11`'de ölçüldü (2026-12-07); çıkarımlar **[Ç]** ile işaretli.

## 1. Kararlar ve kapılar

### 1.1 Bu WP'ye yazılan kararlar

| # | Karar | Kaynak |
|---|---|---|
| D-26 / AA-7 | Dört göz yalnız `reject`'e genişler (`AwaitingApproval` ve `Approved` + `Refused` dahil); `recount`, `resolve-integrity` kapsam dışı; mevcut `COUNT_SELF_APPROVAL_FORBIDDEN` (403) "onay ya da ret kararı" anlamına genişler; 7 dil metni; WMS-COUNT-BUNDLE 1.3.0 yalnız ekleme | Beste; `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-04.md:14`; paket r9 §8.5 (`:760-769`), §11 (`:986-1000`) |
| BB-7 | MOD-0181 r9 onay turu D-26 kodundan hemen önce | `ct-owner-decisions-2026-12-02-05.md:14` (onay satırı `approvals.tsv:148` ile kapandı) |
| CCC-69 | COUNT 1.3.0 = MOD-0181 D-26'nın; MOD-0182 DL-3'ün sayım tarafı 1.4.0 | `ct-owner-decisions-2026-12-07-01.md:79` |
| CCC-70 | Kod kuyruğu: DL1-TG → **0181 DL-7** → P4 → 0190 DL-4 → 0182 DL-3 → … | aynı kayıt `:80` |
| CCC-72 | İş başına kısa dal (bağlı olduğu dalın ucundan); "tek çalışma dalı" yalnız MVP-1 hattı. Paketin "aynı çalışma dalında" (`:1658`, Q-23) cümlesinin yerine geçer (sonraki sahip kararı) | aynı kayıt `:82` |
| F-1…F-4 (9b) | Denetim sırası (dört göz `CanReject`'ten sonra), 1.3.0 DL-7 testlerinden önce, 7 dilin sabit metni, resolve-integrity bekçisi | paket Revizyon 9b notu (`:28-46`) |

### 1.2 Kapılar

**DL-7'yi BAŞLAMADAN bekleten:**
- **G-1 — dondurma commit'i A main/hatta (9b F-2; paket `:1658-1660`):** `b0e7ea18e` çalışma dalının atası olmalı. Bugün (2026-12-07) A yalnız
  `docs/ct/wms-count-contract-freeze-01` dalındadır (yerel, push yok). Hatta ya da `main`'e nasıl gireceği CT / Beste kararıdır (§12 B-1).
  1.3.0 inmeden yazılan AC-53 / AC-54 testi `CycleCountContract.CodeProblem` ölçümünde kırmızıdır — bu yüzden kapıdır.
- **G-2 — kuyruk sırası (CCC-70):** DL1-TG bittiğinde; sıra CT'nindir.

**Kapalı:** r9 onay satırı (`approvals.tsv:148`) · bağımsız inceleme UYGUN (`reviews.tsv:497`) · AA-7 / BB-7 · DL-3 (ret ucu) ve DL-4 (Fark İzi)
kodu yerinde (`CT-QUEUE.tsv:16-17`).

**Bilgi (DL-7'yi etkilemez):** Ö-R9-1 (`Approved` + `Refused` satırda ekranın yalnız "Yeniden dene" sunması — paket `:1549`, `:1555`) **açık,
Beste**; DL-7 kapsamında değildir, bu dilim `index.js:107`'ye dokunmaz.

## 2. Amaç ve kapsam

**Amaç (§23 DL-7):** ret kararına dört göz — `reject`'te sayan ya da gönderen 403 `COUNT_SELF_APPROVAL_FORBIDDEN`; Fark İzi'nde `selfApproval`
satırında ret seçeneği gizli; 7 dil metni (arka uç + ekran). Yeni komut, uç, izin, hata kodu, olay yok; `CentralAuditDeclarationTests` sayısı değişmez.

**Kapsam (paket bölümleri):** §8.5 Onay ve eşik (dört göz r9 maddesi `:760-769`, ret `:770`), §8.14 Hata kodları, §11 Frontend File Contract r9
(`:986-1000+`), §13 Failure Path to Verify, §14 Authorization Convention, §16 DL-7 AC-53…AC-58 (`:1218-1225`), §17 r9 (`:1249-1253`). Her madde
paketteki metinle uygulanır (özet yetmez — aç).

**Özet (bağlayıcı olan paket metnidir):**
- **Arka uç:** `INV/Application/Features/CountVariances/Handlers/CommandHandlers/RejectCountVarianceHandler.cs` — dört göz denetimi `CanReject`
  (`:40`) ile yazımın başladığı satır (`:41`) **arasına**; kural fonksiyonu `CycleCountDecisionRules.IsSelfApproval(count, line, user)`
  (`INV/Domain/CycleCount/Rules/CycleCountDecisionRules.cs:62-64`: `user == line.CountedBy || user == count.SubmittedBy`) — **ikinci kopya
  yazılmaz** (ad değişebilir, paket `:768`). Emsal `ApproveCountVarianceHandler.cs:45-46` (`Refuse(CycleCountSupport.Fail<…>(CycleCountErrorCodes.SelfApprovalForbidden, …))`).
  Ölçülen sıra (paket `:763-767`): işlem dışında gerekçe (`:28`, 400) → satır (`:30`, 404) → anahtar tekrarı (`:32`; `CountVarianceLineHandler.cs:40`,
  kullanıcıya bağlı) → sürüm (`:33`, 409 `COUNT_CONFLICT`); işlem içinde sayım durumu (`:38`) → sürüm (`:39`) → `CanReject` (`:40`) → **dört göz** → yazım (`:41`).
  403'te satır, karar, sürüm, olay, merkezi denetim kaydı, defter hareketi **yok**; 403 replay kaydı bırakmaz.
- **Kapsam dışı kalır (AA-7):** `RequestCountRecountHandler` ve `ResolveCountAdjustmentIntegrityHandler` — DL-7'de **değişmez**; bekçi vakaları (R) / (I) AC-55'te.
- **Ekran:** `WEB/wwwroot/assets/js/Warehouse/CountVariances/index.js` `choicesFor` — bugün `:103` onay `!row.selfApproval` ile gizli, `:104` ret
  **gizli değil** → ret de aynı koşula bağlanır; yeniden sayım izinle görünür kalır; seçenek kalmazsa karar düğmesi gizli (`:156`, mevcut) ve
  `SelfApprovalNote` (`:154`) görünür. `WEB/Controllers/CountVariancesController.cs:15-16` yorumu "Onayla / Reddet" olur (`selfApproval` hesabı `:298` değişmez).
- **Metin (7 dil, 4 resx ailesi):** `CycleCount.Error.COUNT_SELF_APPROVAL_FORBIDDEN` — `WEB/Resources/Views/Warehouse/…` altında `CountVariancesIndex`,
  `CountEvidenceExportsIndex`, `CountSheet`, `CycleCountsIndex` × 7 dil = **28 dosya**, her dilde dört ailede aynı metin; `SelfApprovalNote` —
  `CountVariancesIndex` × 7 = **7 dosya**. Metinler paket §11 r9 tablosundan **birebir** (en: "You cannot approve or reject a variance you counted
  or submitted." · tr: "Saydığınız ya da gönderdiğiniz bir fark için onay ya da ret kararı veremezsiniz." — fr, es, zh, ar, ru tablodan kopyalanır,
  yeniden çevrilmez). Bugünkü en metni (`:68`) "You cannot approve a variance you counted or submitted." (r8).

**Kapsam DIŞI:** `recount` / `resolve-integrity` dört gözü; Ö-R9-1 (`index.js:107` "Yeniden dene"); sözleşme dosyası ve fikstürleri (CT, commit A);
`WmsCountBundleContractTests.cs`; Gateway (`ocelot.json` ve test dosyaları); MOD-0022 e-imza; `.antigravity/**`; başka modül dosyaları.

## 3. Adım 0 — dalı aç

CCC-72: iş başına kısa dal, **dondurma dalının ucundan**. Ana checkout'u `dotnet watch` filosu kilitler — ayrık worktree'de çalış.

```bash
git fetch origin
git rev-parse --verify docs/ct/wms-count-contract-freeze-01   # yerelde yoksa: dur, CT'ye sor (dal push edilmedi)
git merge-base --is-ancestor b0e7ea18e docs/ct/wms-count-contract-freeze-01 && echo "A ata — devam"
git -c core.autocrlf=false worktree add -b feature/sce/mod-0181-dl7-reject-four-eyes ../erp-vnext-wt-0181-dl7 docs/ct/wms-count-contract-freeze-01
cd ../erp-vnext-wt-0181-dl7 && git config core.autocrlf false
```

- G-1 (§1.2) kapanmadıysa (A hatta / main'de değil) **dur**, CT'ye yaz. CT dal ucunu değiştirirse yeni uç CT'den alınır.
- Sonra doğrula (biri tutmazsa **dur**):
  - paket LF sha256: `tr -d '\r' < execution/domains/supply-chain-execution/module-packs/MOD-0181-cycle-counting.md | sha256sum` → `746afb6f…ccb1`;
  - `git show HEAD:docs/analysis/contracts/wms-count-bundle.openapi.yaml | grep '^  version:'` → `1.4.0` (dal ucunda B de var) ve
    `rejectCountVariance` `x-error-codes` `COUNT_SELF_APPROVAL_FORBIDDEN` içerir; fikstür `INVT/Contract/Fixtures/wms-count-bundle-v1.2.0.openapi.yaml` var;
  - `dotnet test services/Diten.InventoryService/tests/Diten.InventoryService.Tests --filter "FullyQualifiedName~WmsCountBundleContractTests|FullyQualifiedName~WmsBundleContractTests"`
    yeşil (CT ölçümü B'de **36 / 36**).
- `<dilim-başı>` = dalın ilk commit'inden önceki uç (bugün `0b96f7b0c`). "Önce" ölçümleri burada, aynı gün:
  - `INVT/CentralAudit/CentralAuditDeclarationTests.cs` `WriteCommands.Length` (`ee02dfe11`'de `:76` **156**) ve `seen` (`:159` **17**) — DL-7'de **değişmez**.
  - Gateway `Mod0181CycleCountRouteTests` uç sayısı ve sürüm sabiti `1.4.0` — DL-7'de değişmez.
  - Inventory (filtresiz), Web.Tests (filtresiz), Gateway (filtresiz), vitest tabanı (kırmızılar adıyla). CT'nin B'deki ölçümü: Gateway 477 / 477,
    `Diten.Web.Tests` filtre `Diten.Web.Tests.Warehouse` 646 / 646; Inventory filtresiz ve vitest **ölçülmedi**.

## 4. İlk adımlar (kod yazmadan önce)

- **Sözleşme önce:** kod donmuş 1.3.0'a (dal ucunda 1.4.0 içinde) karşı yazılır; 403 cevabı `CycleCountContract.CodeProblem`
  (`INVT/CycleCount/CycleCountContract.cs:97-103`) ile ölçülür — listede olmayan kod ihlaldir. Sözleşme dosyasına, fikstürlere ve
  `WmsCountBundleContractTests.cs`'e **dokunulmaz** (AC-58 (e)'nin sözleşme parçası CT'nin A'sında zaten yeşil).
- **XMC-001:** gerekmez — bütün dosyalar MOD-0181'in kendi dosyalarıdır (servis + Web ekranı + resx). Listede olmayan başka modül dosyası gerekirse **dur**, CT'ye sor.
- **Metni pinleyen mevcut testleri bul** (dilim başında `git grep -n "You cannot approve a variance" -- frontend services`, `git grep -n "SelfApprovalNote" -- frontend`):
  `frontend/Diten.Web.Tests/Warehouse/CycleCountL10nAndHelpTests.cs`, `CycleCountEvidenceTextParityTests.cs` adayları [Ç — r8 metnini sabit tutup
  tutmadıkları ölçülmedi]. r8 metnini pinleyen test varsa yeni metne çevrilir ve raporda adıyla yazılır (test kendi dosyası, MOD-0181).

## 5. Dokunulacak dosyalar

**Servis (MOD-0181):**
- `INV/Application/Features/CountVariances/Handlers/CommandHandlers/RejectCountVarianceHandler.cs` — dört göz (`:40` ile `:41` arası).
- `INV/Domain/CycleCount/Rules/CycleCountDecisionRules.cs` — yalnız ad / XML yorum (isteğe bağlı; `IsSelfApproval` gövdesi aynı kalır, kopya yok).
- `INVT/CycleCount/CycleCountRejectFourEyesTests.cs` (yeni; ad öneri) — AC-53…AC-56; emsal `CycleCountDecisionTests.cs:64-86`
  (`AC22_the_counter_and_the_submitter_may_not_approve_and_nothing_posts`), (b) kurgusu AC-27, (I) kurgusu `CycleCountRecoveryTests.cs:137-160`.

**Web (MOD-0181):**
- `WEB/wwwroot/assets/js/Warehouse/CountVariances/index.js` — `:104` ret seçeneği `!row.selfApproval`.
- `WEB/Controllers/CountVariancesController.cs` — `:15-16` yorum.
- `WEB/Resources/Views/Warehouse/…/CountVariancesIndex.{en,tr,fr,es,zh,ar,ru}.resx` — hata metni + `SelfApprovalNote`.
- `WEB/Resources/Views/Warehouse/…/CountEvidenceExportsIndex.{7}.resx`, `…/CountSheet.{7}.resx`, `…/CycleCountsIndex.{7}.resx` — hata metni.
- `frontend/Diten.Web/tests/cycle-count-reject-four-eyes.test.js` (yeni; ad öneri) — AC-57; emsal `cycle-count-dashboard-variances-no-guid.test.js`.
- `frontend/Diten.Web.Tests/Warehouse/…` — AC-58 (a)–(d) (yeni test ya da mevcut parite testine ek; 28 + 7 dosya, sabit dizgeler, r8 bekçisi).

**Dokunulmayacaklar:** paket dosyası; `docs/analysis/contracts/**`; `INVT/Contract/Fixtures/**`; `INVT/CycleCount/WmsCountBundleContractTests.cs`;
`INVT/CycleCount/CycleCountContract.cs`; `RequestCountRecountHandler.cs`, `ResolveCountAdjustmentIntegrityHandler.cs` (AC-55 bekçileri);
`ApproveCountVarianceHandler.cs`; `CycleCountErrorCodes.cs` (yeni kod yok); `INVT/CentralAudit/**` (sayı değişmez); `gateway/**` ve `ocelot.json`;
`index.js:107` (Ö-R9-1); `.antigravity/**`; `_Layout.cshtml`, Archive; başka modül ve domain dosyaları; bu WP dosyası.

## 6. Uygulama sırası (öneri)

- **A.** Adım 0 → taban koşuları ve "önce" ölçümleri.
- **B.** Arka uç: dört göz + AC-53…AC-56 testleri (sabotajlar dahil).
- **C.** Ekran: `index.js` + controller yorumu + AC-57 vitest.
- **D.** Metin: 28 + 7 resx (§11 tablosu birebir) + AC-58 testleri; `resx-check` (yalnız rapor).
- **E.** Tam koşular, sabotajlar, E4 canlı ölçüm, teslim raporu.

## 7. Kabul ölçütleri (AC-53…AC-58) ve sabotajlar

Ayrıntı paket §16 DL-7 bloğundadır (`:1218-1225`); her vaka paketteki metinle ölçülür (özet yetmez — aç).

| AC | Kısa başlık | Sabotaj (üretim koduna) |
|---|---|---|
| AC-53 | Sayan (`CountedBy`, `variances.reject` taşısa da) `reject` → 403 `COUNT_SELF_APPROVAL_FORBIDDEN`; satır `Status` / `Decision` / `Version` aynı, `Rejected` olayı yok, merkezi denetim 0, defter hareketi yok; (a) `AwaitingApproval`, (b) `Approved` + `Adjustment.Refused` | **S-53:** `RejectCountVarianceHandler`'daki dört göz denetimini kaldır → (a), (b) kırmızı |
| AC-54 | Gönderen (`SubmittedBy`, saymamış) için AC-53 (a), (b) aynı | **S-54:** kural fonksiyonundan `SubmittedBy` karşılaştırmasını kaldır → AC-54 **ve AC-22** birlikte kırmızı (tek kural iki komut) |
| AC-55 | Başkası (a), (b)'de 200 → `Rejected`, `Decision.By` = o kullanıcı; önceki 403 satırı kilitlemez. **(R)** sayanın `recount`'u 200; **(I)** sayanın `resolve-integrity` `{ decision: "Reject" }`'i 200, `IntegrityResolution.By` = sayan | **S-55R:** dört gözü `RequestCountRecount` işleyicisine de ekle → (R) kırmızı · **S-55I:** dört gözü `ResolveCountAdjustmentIntegrityHandler`'a da ekle → (I) 403, kırmızı |
| AC-56 | (i) başkasının reddi replay 200, ikinci olay yok; (ii) sayanın 403'ü aynı anahtarla yine 403; (iii) farklı gerekçe → 400 `IDEMPOTENCY_KEY_REUSED`; (iv) sayan, başkasının anahtar + gövdesi + **güncel** `If-Match` → 409 `COUNT_INVALID_STATE` (`lineStatus = Rejected`; sayım `Submitted` kalır — kurguda karar bekleyen ikinci satır); (v) ret öncesi `If-Match` → 409 `COUNT_CONFLICT` | **S-56a:** anahtar aramasından kullanıcıyı düşür → (iv), (v) 200 replay, kırmızı · **S-56b:** dört gözü `CanReject`'ten önceye taşı → (iv) 403, kırmızı |
| AC-57 | vitest (üretim betiği jsdom'da): `selfApproval = true` + `AwaitingApproval` → `approve` ve `reject` gizli + devre dışı, `recount` izinle görünür; `recount` izni yoksa `oc-btn-decide` gizli, `SelfApprovalNote` görünür; `selfApproval = false` → üç seçenek | **S-57:** `index.js`'te ret satırındaki `!row.selfApproval` koşulunu kaldır → kırmızı |
| AC-58 | (a) hata metni 4 aile × 7 dil var, dilde aileler eşit; (b) 7 dil §11 r9 dizgesine eşit (28 dosya); (c) `SelfApprovalNote` 7 dil §11 dizgesine eşit; (d) r8 metninden farklı (r8 sabitleri pakette); (e) 1.3.0 `rejectCountVariance` kodu taşır — CT'nin A'sı + AC-53 / AC-54'teki `CodeProblem` ölçümü | **S-58a:** bir ailenin `tr` metnini r8'e çevir → (a), (b), (d) kırmızı · **S-58b:** `CountVariancesIndex.fr.resx` hata metnini r8'e çevir → (a), (b), (d) · **S-58c:** `CountVariancesIndex.ar.resx` `SelfApprovalNote`'u r8'e çevir → (c), (d) · **S-58d:** sözleşme listesinden kodu çıkar → 1.2.0 → 1.3.0 ekleme testi ve AC-53'ün `CodeProblem` ölçümü kırmızı (geçici bozma; sözleşme dosyası commit'e girmez) |

**Sabotaj sayısı:** paket **11** (S-53, S-54, S-55R, S-55I, S-56a, S-56b, S-57, S-58a, S-58b, S-58c, S-58d). Kurallar: her sabotaj **üretim
koduna / üretim resx'ine** uygulanır (kendi kopyasıyla ölçen test guard değildir — Çekirdek md. 10); tek değişiklik, kırmızı çıktı alınır, bozma
bayt-eşit geri alınır (sha256 önce = sonra), **commit'e girmez**; listede olmayan her kırmızı adıyla raporlanır. Test adları pakette yok
(AC22 ve 1.2.0 → 1.3.0 ekleme testi hariç: `WmsCountBundleContractTests.The_1_3_0_change_is_additive_only_the_r9_four_eyes_on_reject`) —
geliştirici adlandırır ve her `S-n` ile eşler.

## 8. Test koşuları (tam koşu filtresiz)

- **InventoryService, filtre yok** (paket §17 r9 `:1252-1253`): `dotnet test services/Diten.InventoryService/tests/Diten.InventoryService.Tests`
  — taban `<dilim-başı>`'nda aynı gün; sonda yeni kırmızı yok; AC-22 ve mevcut karar / kurtarma testleri değişmeden yeşil.
- **Web.Tests, filtre yok:** `dotnet test frontend/Diten.Web.Tests`; resx eklemesinden sonra yinelenen anahtar taraması.
- **vitest:** yalnız repodaki `node_modules` (`frontend/Diten.Web/node_modules/.bin/vitest.cmd run`); `npx` ile indirme yok. Ayrık worktree'de
  `node_modules` için kayıtlı junction yöntemi.
- **Gateway, filtre yok:** `dotnet test gateway/Diten.ApiGateway.Tests` — değişmeden yeşil (CT B'de 477 / 477).
- **resx-check** (SharedResource dokunulmuyorsa yalnız bilgi) ve sayfa resx paritesi (AC-37 testi).
- **AC sayaçları:** `--filter "FullyQualifiedName~CentralAuditDeclarationTests"` başta ve sonda aynı (156 / 17 `ee02dfe11` ölçümü; dilim başında yeniden).
- **E4 canlı ölçümü:** Gateway (5000) üzerinden; sayan kullanıcıyla `reject` → 403 ve Web'de 7 dilden en az `tr` / `ar` metni; başka kullanıcıyla
  200; Fark İzi'nde sayanın satırında ret seçeneği yok. Portlar yalnız AGENTS.md §3'ten.
- **Bekçi kanıtı:** `git diff --stat <dilim-başı>..<dilim-sonu> -- docs/analysis/contracts services/Diten.InventoryService/tests/Diten.InventoryService.Tests/Contract gateway`
  **boş**; `-- …/RequestCountRecountHandler.cs …/ResolveCountAdjustmentIntegrityHandler.cs …/CycleCountContract.cs …/WmsCountBundleContractTests.cs INVT/CentralAudit` **boş**.
- **Build:** `Diten.InventoryService`, `Diten.Web` PASS, yeni uyarı yok.

**Ortam:** aynı anda tek test takımı; `INVENTORY_TEST_MONGO` boş (takım kendi replika setini açar), Mongo 27017–27021 kullanılmaz,
`DITEN_TEST_MONGOD="C:/Program Files/MongoDB/Server/9.0/bin/mongod.exe"`; `dotnet test` çıktısı boruya değil dosyaya; ana checkout'ta derleme yok.

## 9. Git kuralları (GIT-002, CCC-72)

- Dal **`feature/sce/mod-0181-dl7-reject-four-eyes`** — dondurma dalı `docs/ct/wms-count-contract-freeze-01`'in ucundan; `main`'e ve MVP-1 hattına commit / push yok.
- Stage yalnız **açık dosya yoluyla**; `git add -A` / `git add .` yok. İzlenmeyen `__pycache__/` ve review ham dosyaları stage'e girmez.
- Hook / imza atlama yok; yıkıcı git komutu onaysız yok; amend yok.
- Yerel commit'ler serbest. **Push / PR yok** (modül sonunda ayrı onayla; öncesinde `origin/main` merge'ü). İleti `feat(sce): MOD-0181 DL-7 — …`;
  sonu `Co-Authored-By` satırı oturumun atıf kuralıyla.

## 10. Teslim raporu biçimi

1. Paket sha256; dal tabanı (`b0e7ea18e` ata kanıtı) ve `<dilim-başı>`; commit listesi, `git diff --stat`.
2. Test sayıları önce / sonra: Inventory, Web.Tests, Gateway, vitest (toplam / geçen / kalan / atlanan; kırmızılar adıyla).
3. Sabotaj tablosu (11): üretim dosyası:satır, değişiklik, kırmızı test adı + çıktı özeti, bayt-eşit geri alma, geri yeşil.
4. Sayılar önce → sonra: `WriteCommands.Length`, `seen` (değişmedi).
5. Metin: 28 + 7 dosyanın §11 tablosuyla eşitliği (test adı), r8 metnini pinleyen eski testler ve nasıl değişti.
6. Bekçi diff'leri (§8, boş); E4 canlı ölçüm özeti.
7. Açık kalanlar: sorular, ölçülemeyenler (nedeniyle), Ö-R9-1 ile ilişki.

## 11. Kural haritası (AGENTS.md §6.1)

- **Daima:** `multi-tenancy` (403 satırı başka kiracıya sızdırmaz; kiracılar arası 404 değişmez), `security-jwt`, `git-safety`, `code-style`,
  `docs-organization`, `cross-module-change-consent` (XMC-001 — gerekmez, MOD-0181 içi).
- **Backend:** `handler-design`, `response-envelope`, `api-conventions`, `audit-trail-standard` (başarısız komut 0 kayıt).
- **Yetki / UI:** `permission-key-standard` (yeni anahtar yok), `business-module-enforcement-standard`, `unauthorized-surface-standard` (UAS-001).
- **Metin:** `localization-standard` (kiracı modülü 7 dil; `ar` RTL), `page-help-and-keyboard` (yardım metni değişmez — ölç).
- **Kanıt:** `status-reporting-and-evidence` (REP-001), `dev-runbook`.

Dosyalar `.antigravity/rules/<ad>.md`; okumak serbest, yazmak yasak.

## 12. Belirsizlikler (CT'ye; geliştirici kendi başına çözmez)

- **B-1 (açık — G-1, CT / Beste):** dondurma commit'i A (`b0e7ea18e`) ve B (`0b96f7b0c`) yalnız yerel `docs/ct/wms-count-contract-freeze-01`
  dalında; push / PR / hatta birleştirme kararı verilmedi. A'nın tabanı MVP-1 hattıdır (`ee02dfe11`); `origin/main`'de COUNT hâlâ 1.1.0 olduğundan
  A `main`'e tek başına giremez (1.2.0 hatta) [Ç]. Kapı "A hatta" ile kapanır; `main` hat PR'ıyla gelir.
- **B-2 (bilgi):** paket "DL-7 … aynı çalışma dalında" (`:1658`, Q-23) der; CCC-72 (2026-12-07) iş başına kısa dalı koyar — sonraki sahip kararı uygulanır.
- **B-3 (CT notu):** `approvals.tsv:148` not alanında "onay bekliyor — Ali (GMG-ERP)…" metni kalmış; onaylayan sütunu dolu, `pack_approval` pin kapısı
  karşılandı (CT ölçümü). Not metni ekleme-yalnız dosyada düzeltilmez.
- **B-4 (ölçülmedi):** r8 metnini pinleyen mevcut Web testi var mı (§4) — dilim başında ölçülür.
- **B-5 (açık, Beste):** Ö-R9-1 — `Approved` + `Refused` satırda Fark İzi'nin yalnız "Yeniden dene" sunması; DL-7 dokunmaz.
