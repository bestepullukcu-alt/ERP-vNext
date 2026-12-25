# MOD-0184 DL-3 — CT kabul kaydı (01)

- **Tarih:** 2026-12-07. **Yazan:** bağımsız CT kabul denetçisi (merkez, Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **İş notu:** `execution/domains/supply-chain-execution/work-packs/mvp6/WP-0184-DL3-carrier-no-event-manifest-tests.md` (Ek A = BBB-3).
- **Paket:** `execution/domains/supply-chain-execution/module-packs/MOD-0184-carrier-management.md` r1b, LF sha256
  `a0e1362a74e8ebfdc7b30c1d7003740f55430b463de6ac29b72709199918de77` (CT ölçümü, `1a2eea99d`). Onay `approvals.tsv` satır 150, aynı sha, `approve`, HIGH; yol için tek satır.
- **Dal:** `feature/sce/mod-0184-dl3-carrier-tests`, taban `fa6b5d517`. `git merge-base --is-ancestor 9ecce653c HEAD` → çıkış 0.
- **Commit'ler:**

  | Commit | İçerik |
  |---|---|
  | `de02a01cf` | test: manifest M-01…M-08 (AC-CR02) |
  | `615b123a9` | test: Test A — taşıyıcı olayı yazılmaz (AC-CR01) |
  | `1a2eea99d` | fix(web): Ek A — "Ekle" penceresi sayfa şirketiyle açılır (BBB-3) |

- **Sonuç:** **KABUL.** Koşul yok. Açık sorular §6'da (karar Beste'de; kabulü bekletmez).

## 1. Kapsam

`git diff --stat fa6b5d517..1a2eea99d` — 4 dosya, +350 / −11:

| Dosya | WP izni |
|---|---|
| `services/…/Diten.SupplyChainService.Tests/Carriers/CarrierContractTests.cs` (+70) | T1 — yalnız ekleme, var olan testler değişmedi |
| `services/…/Diten.SupplyChainService.Tests/Carriers/CarrierManagementManifestProviderTests.cs` (+122 / −11) | T2 |
| `frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Carriers/index.js` (+6) | Ek A |
| `frontend/Diten.Web/tests/carriers-create-opens-on-page-company.test.js` (+152, yeni) | Ek A — tek vitest |

- Üretim C# değişmedi. K-4 üretim dosyalarının LF sha256'sı `1a2eea99d`'de tabloyla aynı: `CarrierRepository.cs` `760af676…14d2`, `CarrierManagementManifestProvider.cs` `b34fa074…2089`, `CarrierPermissions.cs` `a4a28863…d5ea2`.
- Yasaklı yollar dokunulmadı: `.antigravity/**`, `ocelot.json`, `execution/approvals/**`, `_Layout.cshtml`, `docs/analysis/contracts/**`, `services/Diten.Building.Blocks/**`, `T/Common/**`, `T/ModuleRegistration/**`.

## 2. CT'nin bağımsız koşuları (HEAD `1a2eea99d`, filtresiz)

**Ortam:**
- Ayrık, detached worktree `C:/Users/Ali/erp-vnext-wt-0184-dl3-ct` (`git -c core.autocrlf=false worktree add --detach`). `git ls-files --eol`: değişen dört dosya ve paket `i/lf w/lf`. Depodaki 5 `w/crlf` dosya (`docs/records/audits/2026-11/pvg-*`, `docs/reference/integrations/gmg-qms/*.csv`) indekste de CRLF (`i/crlf`), checkout kaynaklı değil.
- Kendi mongod 9.0'ımız (`C:/Program Files/MongoDB/Server/9.0/bin/mongod.exe`), tek üyeli replica set `rsct0184`, `127.0.0.1:27031`, `enableTestCommands=1`. Sekiz SupplyChain değişkeni (`MOD0183_TEST_MONGO`, `MOD0184_TEST_MONGO`, `MOD0185_TEST_MONGO`, `MVP6_MOD0190_MONGO_URI`, `MVP6_MOD0192_MONGO_URI`, `RETURNS_MONGO_URI`, `CLAIMS_TEST_MONGO`, `SUPPLYCHAIN_COMPOSITION_GUARD_MONGO_URI`) buna bağlandı. 27017 ve 27022–27030 kullanılmadı. `INVENTORY_TEST_MONGO` boş.
- vitest: `node_modules` junction → `C:/Users/Ali/erp-vnext-wt-ct-lf/frontend/Diten.Web/node_modules`.
- `Diten.AuthService.AccountKindAcceptanceHost.Tests` koşulmadı. Platform takımı koşulmadı. dotnet çıktıları dosyaya yönlendirildi (boru yok).

| Takım | CT sonucu | Geliştiricinin bildirdiği | Değerlendirme |
|---|---|---|---|
| SupplyChain.Tests | 1058 geçti / 0 kırmızı / 1 atlandı (toplam 1059). Atlanan: `ClaimReplayTests.Receipt_TwoIndependentTestProcesses_DurableRecovery` | 1050 | Fark +8 = DL-3'ün net test artışı (M-01…M-08 = 8 test, kaldırılan 1 test, Test A +1). 1050 dilim başı sayısı olmalı; teslim raporunda dilim sonu sayısı teyit edilmeli (S-A). Yeni kırmızı yok. |
| TenantArchitecture.ArchitectureTests | 232 geçti / 0 kırmızı | 232 | aynı |
| Diten.Web.Tests | 5122 geçti / 25 kırmızı (toplam 5147) | 5122 + 25 | aynı. Kırmızıların 24'ü `PvgCaseIntakeTriageWebTests`, 1'i `ReturnDetailsBehaviorTests.DetailsJs_shows_names_not_ids_gates_the_holds_request_and_separates_not_found_from_error` — bilinen taban, birebir |
| vitest | 5769 geçti / 2 kırmızı (toplam 5771; 334 dosya) | 5764 + 2 | Fark +5 = yeni `carriers-create-opens-on-page-company.test.js`'in 5 testi; geliştiricinin sayısı Ek A commit'inden önceki koşu olmalı (S-A). Kırmızılar bilinen taban: `dialog-one-implementation`, `wcn-dialog-one-language`. |

Yeni testlerin tümü filtresiz koşuda yeşil: `M01…M08` (sekiz ayrı `[Fact]`), `No_carrier_lifecycle_event_is_written_for_create_transition_replay_or_refusal` (gerçek replica set), vitest 5/5.

## 3. AC tablosu

| AC | Kanıt | Sonuç |
|---|---|---|
| AC-CR01 | Test A yeşil; üç madde ayrı iddia (`Assert.Multiple`, iletiler "Item 1/2/3"). CT sabotajları X1 (madde 2) ve X2b (madde 3) kırmızı → geri al → yeşil | karşılandı |
| AC-CR02 | M-01…M-08 sekiz ayrı test yeşil; X3…X6 kırmızı → geri al → yeşil | karşılandı |
| AC-CR03 | CT tablosu §4 (komut, kırmızı test, sha256 önce = sonra, geri yeşil) | karşılandı (CT tarafı) |
| AC-CR04 | Diff yalnız T1, T2 + Ek A'nın iki dosyası; K-4 üretim sha'ları aynı; SupplyChain takımı filtresiz koştu | karşılandı |
| Ek A | vitest yeşil; düzeltme kaldırılınca kırmızı (X7) | karşılandı (canlı tur ayrı, §6 S-C) |

## 4. CT sabotajları (bağımsız; geliştiricinin CR-S1…CR-S11 listesinden farklı noktalar)

Ayrık worktree'de; hiçbiri commit'e girmedi. Geri alma özgün baytların yeniden yazılmasıyla; sha256 önce = sonra. Sabotaj koşuları `Carriers` + `EnforcedPermissionDeclarationGuardTests` süzgeciyle (63 test). Son yeşil koşu 63/63; `git status` temiz.

| # | Dosya | Geçici değişiklik | Kırmızı (hedef) | Yan kırmızı | sha256 önce = sonra |
|---|---|---|---|---|---|
| X1 (AC-CR01 md. 2) | `CarrierRepository.cs:86` | Enlist'ten sonra aynı işlemde adında "outbox" geçmeyen `carrier_events` koleksiyonuna kiracılı olay satırı | Test A — "Item 2 … carrier_events: 4" (madde 1 ve 3 yeşil; beklenen) | yok (62/1) | `760af676…14d2` = |
| X2a (CR-S3a) | `CarrierRepository.cs:86` | yalnız geçişte ikinci `CentralAuditTransaction.EnlistAsync` | **kırmızı yok** (63/63) — §5 | — | `760af676…14d2` = |
| X2b (CR-S3b, AC-CR01 md. 3) | `CarrierRepository.cs:86` | yalnız geçişte aynı işlemde `central_audit_outbox`'a yeni `_id`'li kopya belge (`TenantId`, `SourceModule=carrier-management`, `RequestType=ChangeCarrierStatusCommand`) | Test A — "Item 3 … 7" | `A_successful_command_files_one_central_record_in_its_transaction_and_a_replay_a_refusal_or_a_rollback_none` (61/2) | `760af676…14d2` = |
| X3 (AC-CR02) | `CarrierManagementManifestProvider.cs:34` | `CREATE` eyleminin anahtarı `Create` → `Read` (yine bir sabit) | M-03, M-05 | `EnforcedPermissionDeclarationGuardTests.Every_enforced_key_is_declared_by_its_module_provider` (60/3) | `b34fa074…2089` = |
| X4 (AC-CR02) | `…ManifestProvider.cs:34` | `CREATE` için `IsDangerous: true` | M-05 | yok | `b34fa074…2089` = |
| X5 (AC-CR02) | `…ManifestProvider.cs:20` | modül `SortOrder` 400 → 401 | M-01 | yok | `b34fa074…2089` = |
| X6 (AC-CR02) | `…ManifestProvider.cs:26` | rota `/SupplyChain/carriers` (yalnız harf büyüklüğü) | M-04 | yok | `b34fa074…2089` = |
| X7 (Ek A) | `Carriers/index.js:414` | `company.value = legalEntityScope` satırı silindi | vitest 3/5 kırmızı: "opens on the company applied in the filter…", "a company changed in a previous panel does not carry over…", "follows the scope when Apply moves it…" | — | `d782526d…d229` = (geri: 5/5) |

Not: X2a'nın kırmızı vermemesi testin zayıflığı değildir; Building.Blocks'un bilinçli davranışıdır (§5).

## 5. CR-S3 — hangi sabotaj geçerli sayılır (geliştiricinin sorusu)

**Ölçüm ve kod:** İkinci `EnlistAsync` ikinci kayıt üretmez. `CentralAuditRecorder.EnlistAsync` aynı bekleyen kaydın kopyasını (`Snapshot`, aynı `Id`) yazar; `CentralAuditOutboxStore.InsertInTransactionAsync` (`CentralAuditOutboxStore.cs:81-91`) "read-then-insert" yapar ve aynı `Id` zaten varsa döner — arayüz belgesi "a second call for the same id in it is a no-op" der. CT ölçümü X2a: 63/63 yeşil. Yani yineleme bilerek yutuluyor; bu yol Test A madde 3'ü sınayamaz.

**Öneri:** Kabul kaydında **CR-S3b** (aynı işlemde `central_audit_outbox`'a doğrudan, yeni `_id`'li kopya belge) **geçerli sabotaj** sayılsın. Gerekçe:
1. WP §4.1 CR-S3 satırı bu yedeği açıkça öngörür ("Building.Blocks yinelemeyi yutuyorsa … doğrudan bir kopya belge eklenir — hangisi kullanıldıysa rapora").
2. Sabotaj üretim koduna (`CarrierRepository.cs`) yapılır, testin kendi kopyasına değil (Çekirdek 10).
3. Hedefi tam vurur: madde 3 kırmızı (4 → 7), madde 1 ve 2 yeşil kalır; CT X2b ile bağımsız olarak yeniden üretti.
4. CR-S3a (çift Enlist) sabotaj sayılmaz; "ölçülen tasarım davranışı — çift Enlist idempotent" diye ayrı satır olarak kayda geçsin. Building.Blocks'a dokunulmaz (WP §1.1).

## 6. Sapmalar ve açık noktalar

1. **S-A — sayı farkları (bilgi):** SupplyChain 1058 (bildirilen 1050) ve vitest 5769 (bildirilen 5764). Farklar tam olarak DL-3'ün eklediği testler kadar; kırmızı farkı yok. Geliştiricinin teslim raporunda dilim sonu sayıları düzeltilmeli. Kabulü engellemez.
2. **S-B — K-2:** MOD-0186 DL-6 kabulü `ct-kabul-01.md` (KOŞULLU, tek koşul RC-8) ve `ct-canli-tur-01.md` §5 "RC-8 karşılandı … KABUL olur" ile kapandı. Kayıtlar DL-6 dalında (`C:/Users/Ali/erp-vnext-wt-0186-dl6`, `269a5b23a`, `b24a46542`); henüz `main`'de değil.
3. **S-C — Ek A canlı tur:** WP Ek A kabulü "canlı turda süzgeç GMG iken pencere GMG ile açılır" ister. Bu kayıt otomatik testlere dayanır; canlı tur hat birleşmesinden sonra yapılmalı (MOD-0186 CT-T2 deseni).
4. **S-D — X1 notu:** Adında "outbox" geçmeyen koleksiyondaki olay satırını yalnız madde 2 yakalar (kiracı alanı varsa). Kiracısız ve "outbox" adı taşımayan bir olay koleksiyonu Test A'dan kaçar; paket §33.2 tanımı bu kadar. Bilgi; kapsam değişikliği önerilmiyor.
5. Push / PR: WP S-3; Beste'nin açık onayıyla, öncesinde `origin/main` merge'i.
