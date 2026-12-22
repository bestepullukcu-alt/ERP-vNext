# WP-0143-DL7 — MOD-0143 Invoice Capture & 3-Way Match DL-7: faturayı kaydeden kendi istisnasını çözemez (D-03) + faturalanamaz sipariş 422 (H-5, J-2) + iki komutun denetimi (R-5)

Tarih: 2026-12-04 · Veren: CT (merkez, Beste adına) · Durum: **hazır (ready) — kapılar K-1…K-4 2026-12-04'te `origin/main` @ `fa6b5d517` üzerinde yeniden ölçüldü (§0.1); kod sırası CT kuyruğunda (MOD-0186 DL-6 ve MOD-0191 DL-2'den sonra)**

- Modül: **MOD-0143 — Invoice Capture & 3-Way Match**, servis `Diten.ProcurementService` (5065, AGENTS.md §3), kiracı modülü (7 dil).
  Web `frontend/Diten.Web` (5001) servise yalnız Gateway (5000) üzerinden gider. `ocelot.json` bu WP'nin kapsamında **değildir**: yeni uç
  yoktur, `/api/invoice-match/{everything}` rotası (paket §15 satır 228) mevcut iki ucu taşır.
- Paket: `execution/domains/procurement/module-packs/MOD-0143-invoice-capture-3-way-match.md` **r8 (Revizyon 8)**, LF sha256
  `b16dc0c3537426433eb6f924abb1025340128cc9592dce205cd77f5f60e9ced0` (CT ölçümü 2026-12-04: `origin/main` @ `600d5ec27`; 495 satır).
- Onay: `origin/main`'deki `execution/approvals/approvals.tsv` **satır 131** — sha `b16dc0c3…ced0`, `approve`, risk **HIGH**, yazan
  `bestepullukcu-alt`, onaylayan `GMG-ERP` (Ali), 2026-12-01 (PR'ı `deffafda6`). Bu paket yolu için tek satırdır. Satırın not sütunu
  "onay bekliyor — Ali (GMG-ERP)" der ve paketin künyesi `approval_status: pending` taşır (satır 14). İkisi de onay PR'ı birleşmeden
  önce yazılmış metindir; onayın kaynağı satır 131'dir (§6 Soru 6).
- Sahip kararları: D-03 (`docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md`), H-3 ve H-5
  (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-07.md`), J-2 (`…-08.md`), L-2 (`…-09.md`), R-5
  (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-05.md` §2).
- Dilim: **DL-7** (paket "Teslim dilimleri" satır 481), kanıt seviyesi **E4**. Dilim notu satır 494. Kapsadığı bölümler: Owned Objects,
  Entity Fields, Repo Scope, Runtime Constraints, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization
  Convention, Audited Events, Acceptance Criteria, Test Expectations.
- Bu dilim için ortak iş paketinde satır yoktur. `WP-PROC-COMMON-01` paketin DL-2…DL-5'ini taşır: Bölüm 3 eşlemesine göre paketin
  DL-2'si = WP DL-1, DL-3 = DL-2, DL-4 = DL-3, DL-5 = DL-4. Paket bu dilim için CT'nin iş paketi açacağını yazar (satır 34, 494). Bu
  belge o iş paketidir. MVP-2 sırası: ortak düzeltmeler 3. sıradadır (WP-PROC-COMMON-01 Bölüm 1, Bölüm 3) ve dördü de `main`'dedir
  (#482 `c7c2f3b08`, #484 `600d5ec27`; WP DL-1 ve DL-4 daha önce girdi). DL-6 açık PR'dır (#486).
- Yetki sırası: paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`. WP ile paket çelişirse **paket geçerlidir**. Çelişkiyi
  CT'ye yaz, kendin çözme. Bu WP push, PR, merge, `.antigravity/**` ya da `ocelot.json` değişikliği izni değildir.

## 0. Başlama kapıları (fail-closed — biri tutmazsa kod yok)

### 0.1 CT yeniden ölçümü (2026-12-04, `origin/main` @ `fa6b5d517`)

| Kapı | Ölçüm | Sonuç |
|---|---|---|
| K-1 | paket LF sha256 `b16dc0c3537426433eb6f924abb1025340128cc9592dce205cd77f5f60e9ced0` | tutuyor |
| K-2 | `approvals.tsv` satır 131 tek satır, `b16dc0c3…ced0`, `approve`; `pack_approval.py check --ref origin/main` → "onaylı — HIGH · onaylayan GMG-ERP · 2026-12-01", çıkış 0 | tutuyor |
| K-3 | #486 `MERGED` (merge commit `e00c3f903`); `a7966dc57` `origin/main`'in atası; `IInvoiceMatchRepository.cs`'te `SaveMatchAsync` 1 | tutuyor |
| K-4 | `AuditTrailStandardTests.cs:93` `Debt: 26`; defterin "Bilinen borç" listesi 26 madde; `CaptureInvoiceCommand` satır 48, `ResolveMatchExceptionCommand` satır 60; iki dosyaya açık başka dal yok (MOD-0141 DL-7 / DL-9, MOD-0144 DL-6, MOD-0145 DL-6 uzak dalı yok) | tutuyor; DL-7 sonrası beklenen `Debt: 24` |

K-4 metnindeki satır numaraları (`:91`, defter satır 44 / 56) DL-6 öncesi ölçümdür; geçerli olan bu tablodur. K-5…K-8 dilim başında koşulur.

1. **K-1 — Paket sha'sı.**
   `git show origin/main:execution/domains/procurement/module-packs/MOD-0143-invoice-capture-3-way-match.md | tr -d '\r' | sha256sum`
   → `b16dc0c3537426433eb6f924abb1025340128cc9592dce205cd77f5f60e9ced0`. Sha'yı raporun ilk satırına yaz. Farklıysa **dur**: paket
   değişmiştir ve yeni onay satırı gerekir.
2. **K-2 — Onay satırı.**
   `git show origin/main:execution/approvals/approvals.tsv | grep -n 'MOD-0143-invoice-capture-3-way-match.md'` → bu yol için **son** satır
   2. sütunda `b16dc0c3…ced0`, 3. sütunda `approve` taşımalı (bugün satır 131, tek satır). Ek ölçüm:
   `PYTHONUTF8=1 python3 scripts/pack_approval.py check execution/domains/procurement/module-packs/MOD-0143-invoice-capture-3-way-match.md --ref origin/main`
   → "onaylı", çıkış 0. Tutmazsa **dur**.
3. **K-3 — #486 (DL-6) `main`'de.** DL-7, DL-6'nın dokunduğu dosyaların **yedisine** dokunur (aşağıdaki kesişim). Bu yüzden DL-7
   bağımsız başlayamaz. Paket de aynı kapıyı koyar (dilim notu satır 494; CT önerisi: "DL-7 aynı depo dosyasına DL-6'nın işlem üyesinin
   üstüne yazar"). Ölçüm:
   `gh pr view 486 --json state,mergeCommit` → `"state":"MERGED"`; `git fetch origin && git merge-base --is-ancestor a7966dc57 origin/main && echo OK`
   → `OK` (`a7966dc57` = DL-6'nın ana commit'i; merge commit ile girdiği için `main`'in atası olur);
   `git grep -c 'SaveMatchAsync' origin/main -- services/Diten.ProcurementService/src/Diten.ProcurementService.Domain/Repositories/IInvoiceMatchRepository.cs`
   → ≥ 1. Biri tutmazsa **dur**.
   **Kesişim ölçümü (CT, 2026-12-04):** `git diff origin/main...origin/feature/procurement/mod-0143-dl6-rematch --stat` → 14 dosya
   (+1605 / −22; dal ucu `c49229f34`, taban `9ecce653c`). DL-7'nin dosya listesiyle (§1.2) kesişim:

   | DL-6'nın dosyası | DL-7 ne yazar |
   |---|---|
   | `…Application/Features/InvoiceMatch/Handlers/CommandHandlers/RunThreeWayMatchHandler.cs` | H-5 / J-2 sipariş kapısı (DL-6'nın işlem hâlinin üstüne) |
   | `…Application/Features/InvoiceMatch/InvoiceMatchCentralAudit.cs` (**yeni**, yalnız DL-6 dalında) | iki komutun denetim beyanı bu sabitleri kullanır |
   | `…Domain/Repositories/IInvoiceMatchRepository.cs` | yakalama ve çözüm için işlem üyeleri (`SaveMatchAsync` kalıbı) |
   | `…Persistence/Repositories/InvoiceMatchRepository.cs` | aynı üyelerin Mongo hâli (`_client`, `CentralAuditTransaction.EnlistAsync`) |
   | `tests/…Api.Tests/InvoiceMatch/FakeInvoiceMatchRepository.cs` | yeni üyelerin sahte hâli |
   | `tests/…Api.Tests/InvoiceMatch/InvoiceMatchBackendTests.cs` | yapıcı imzası ve iki `Draft` sipariş tohumu (§1.5) |
   | `tests/architecture/audit-ledger/Diten.ProcurementService.md` + `TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs` | defterden iki satır, `Debt` iki azalır |

   **Sonuç: başlama kapısı "#486 main'de".**
4. **K-4 — Defter ve `Debt` sırası.** Paket §5'teki ortak liste (satır 118) altı dilimin bu iki dosyayı **birer birer** değiştirdiğini
   yazar. Dilim başında ölç:
   `git show origin/main:tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs | grep -n 'Diten.ProcurementService"\] = new(Debt'`
   ve `git show origin/main:tests/architecture/audit-ledger/Diten.ProcurementService.md | sed -n '/^## Bilinen borç/,/^## /p' | grep -c '^- '`.
   Bugün `main`'de iki sayı da **27** (`AuditTrailStandardTests.cs:91`). DL-6 dalında **26**'dır (`:93`); DL-6 birleşince 26 beklenir.
   Defterde `CaptureInvoiceCommand` (bugün satır 44) ve `ResolveMatchExceptionCommand` (satır 56) bulunmalı. Bu iki dosyaya başka bir dal
   açıksa (MOD-0141 DL-7 / DL-9, MOD-0144 DL-6, MOD-0145 DL-6) **dur** ve CT'ye yaz.
5. **K-5 — Kısa dal (P-5).** Dalı CT açar: **`feature/procurement/mod-0143-dl7-sod-po-invoiceable`**, `origin/main`'den (K-3'ten
   sonraki uç). Hat dalında, `main`'de ve başka bir dalda çalışılmaz. Komut (CT):
   `git fetch origin && git branch feature/procurement/mod-0143-dl7-sod-po-invoiceable origin/main`.
6. **K-6 — LF worktree.** Derleme, test ve sabotaj ana checkout'ta **yapılmaz**: Inventory 5067 oradan `dotnet watch` ile koşar. Ayrı
   worktree LF açılır:
   `git -c core.autocrlf=false worktree add <yol>\wt-0143-dl7 feature/procurement/mod-0143-dl7-sod-po-invoiceable`.
   Kanıt: `git -C <yol>\wt-0143-dl7 ls-files --eol docs/analysis/contracts/supplier*.yaml` → `w/lf`. CRLF kopyada supplier yaml ve
   sözleşme testleri yanlış kırmızı verir.
7. **K-7 — Dilim başı taban koşusu** (§4.4). Koşulmadan kod yazılmaz. Taban kırmızıları adıyla rapora yazılır ve aynı gün
   `origin/main`'de ölçülerek ayrılır.
8. **K-8 — Dilim başı sayımları (salt okunur; kod öncesi; dilim raporuna).**
   - **L-2 sayımı** (paket §8 satır 159, §20 satır 432, dilim notu 494; CT önerisi): her ortamda, kiracı + şirket başına, siparişi
     `Closed`, `Cancelled` ya da `Draft` olan `Captured` ve `Exception` fatura sayısı. 3 × 2 = altı sayı. `Closed` / `Cancelled`
     için 0 beklenir. Bugün bu iki durumu yazan kod yoktur:
     `git grep -n 'PoStatus.Closed\|PoStatus.Cancelled' origin/main -- services/Diten.ProcurementService/src` → 0 satır (CT ölçümü).
   - **H-3 sayımı** (paket §4 satır 83, dilim notu 494): `CapturedBy` boş `Open` istisna sayısı. DL-7 öncesinde her fatura boştur,
     bu yüzden sayı ortamdaki bütün `Open` istisnalardır. DL-6'nın bayat istisna `apply`'ından sonra sayılır.
   - **J-2 bilgisi** (§20 satır 430): `Draft` siparişe bağlı `Captured` / `Exception` faturalar. L-2 sayımının `Draft` satırıdır.
   - **Yöntem** (Procurement veritabanı: `diten_procurement_dev` geliştirme, `diten_procurement_v1` varsayılan — `appsettings*.json`;
     koleksiyonlar `invoices`, `match_exceptions`, `purchase_orders` — `InvoiceMatchIndexConfiguration.cs:13-14`,
     `RequisitionPoIndexConfiguration.cs:13`). Önce bir belge okunur (`findOne`); alan adlarının ve enum biçiminin (sayı / metin)
     serileştirmesi böyle doğrulanır. Enum değerleri: `PoStatus` Draft=0, Closed=4, Cancelled=5 (`PurchaseOrder.cs:8-16`);
     `InvoiceStatus` Captured=0, Exception=3 (`Invoice.cs:9-17`). Sonra yalnız okuyan bir sorgu koşulur. Örnek:
     `invoices` üzerinde `{IsDeleted:false, Status:{$in:[Captured,Exception]}}` → aynı `TenantId` + `LegalEntityId` + `PoId` ve
     `IsDeleted:false` ile `purchase_orders`'a `$lookup` → `po.Status ∈ {Draft, Closed, Cancelled}` → `TenantId`, `LegalEntityId`,
     sipariş durumu ve fatura durumuna göre `$group` (sayı + `InvoiceId` listesi). Sorgu `insert`, `update` ve `delete` içermez. Denetim
     kaydı yazılmaz.
   - Ortak geliştirme Mongo'suna geliştirici kendiliğinden bağlanmaz. Sayımı CT koşar ya da Beste'nin açık izniyle koşulur (§6 Soru 2).
     `Closed` / `Cancelled` sayısı 0 değilse kayıtlar adıyla listelenir: `Captured` olan yalnız silinebilir, `Exception` olanın
     istisnası yalnız reddedilebilir. Kendiliğinden işlem yapılmaz; kayıtların akıbeti sahibe sunulur.
9. **Ortam.** `DITEN_TEST_MONGOD="C:/Program Files/MongoDB/Server/9.0/bin/mongod.exe"` (yoksa ~347 yanlış kırmızı). **27017 yasak**.
   `INVENTORY_TEST_MONGO` boş. Aynı anda ikinci Procurement takım koşusu ya da derlemesi olmaz. `Diten.AuthService.AccountKindAcceptanceHost.Tests`
   koşulmaz. `dotnet test` çıktısı dosyaya yönlendirilir, boruya verilmez.
10. **Paketi oku (r8 satır numaralarıyla):** §3 satır 61-62; §4 satır 83; §5 satır 115-116, 118; §6 satır 128-129; §7 satır 136-137;
    §8 satır 156-159; §11 satır 174-175; §12 satır 190, 192-194; §13 satır 210, 213-214; §14 satır 224; §16 AC-X8…AC-X14 satır 272-278;
    §17 satır 293-295, 297; §19 satır 369-405; §20 satır 416, 425, 428, 430, 432; §21 satır 440, 442, 447-448, 453-456; dilim tablosu
    satır 481, dilim notları 486, 488, 494-495.

## 1. Kapsam

### 1.1 Kurallar ve kabul ölçütleri → paket satırı → uygulama yeri

Ölçüm `origin/main` @ `600d5ec27` (MOD-0140 DL-6 #471 ve WP-PROC-COMMON-01 DL-1…DL-4 dahil). DL-6 dalı @ `c49229f34` yalnız orada
belirtildiğinde kullanılır. Önek: `A = services/Diten.ProcurementService/src/Diten.ProcurementService.Application/Features/InvoiceMatch/`.

| Kural / AC | Paket satırı | Bugün (ölçüm) | DL-7'de |
|---|---|---|---|
| **D-03 (1)** başarılı yakalamada `CapturedBy` = çağıranın `ICurrentUserContext.UserId`'si; aynı anahtarla tekrar alanı değiştirmez; alan yükte ve yanıtta yoktur, sözleşmede de yoktur (iç alan) | §4 :83, §8 :156, §3 :61 | `Invoice.cs:82-131`: kullanıcı alanı yok. `CaptureInvoiceHandler.cs:29-39`: yapıcıda `ICurrentUserContext` yok. Tekrar yolu `:44-51`, varlık `:144-157`. `ICurrentUserContext.cs:3-7` = `Guid UserId`, `string UserName` | `Invoice` + `string? CapturedBy` (yalnız ekleme); işleyiciye `ICurrentUserContext`; `InvoiceMatchMapping` DTO'ya alanı **taşımaz** |
| **D-03 (2)** `resolve`: çağıran = faturanın `CapturedBy`'ı ise **403 `INVOICE_SELF_RESOLUTION_FORBIDDEN`**. Kural üç kararın üçüne de uygulanır, ayarla kapanmaz, kiracı yöneticisi için de istisna yoktur. İstisna ve fatura değişmez, denetim kaydı yazılmaz | §8 :156, §12 :190, §13 :210, §14 :224; AC-X8 :272 | `ResolveMatchExceptionHandler.cs:89`: `ResolvedBy = UserName`, kaydedenle karşılaştırma yok | işleyicide, fatura okunduktan sonra (`:39-43`), tekrar adımından (`:46-51`) **önce** |
| **D-03 sıra** 403 izin → 404 istisna (`:33-37`) / fatura (`:39-43`) → **403 SoD** → tekrar (`:46-51`) → 409 kapalı (`:54-57`) → 422 karar (`:59-63`) → (J-2) 422 → yazım; sürüm çakışması 409 | §8 :156, :158 | — | AC-X8 sıra testleri |
| **H-3** `CapturedBy` boşsa kural uygulanmaz, çözüm serbesttir; böyle `Open` istisna sayısı DL-7 başında raporlanır | §4 :83, §8 :156 (3), §12 :190, §13 :210, §20 :425; dilim notu :494 | — | koşul `!string.IsNullOrEmpty(invoice.CapturedBy)`; K-8 sayımı |
| **R-5 (D-03 ile)** `CaptureInvoiceCommand` (`Create` · `Invoice`) ve `ResolveMatchExceptionCommand` (`LifecycleTransition` · `MatchException`) yol `b` ile işaretlenir. Kayıt iş verisiyle aynı Mongo işlemindedir (`RequireEnlistment = true`); çözmede istisna + fatura + kayıt tek işlemdedir. Kategori `MasterData`. Ret ve tekrar kayıt bırakmaz. Defterden 2 satır çıkar, `Debt` 2 azalır | §5 :115, :118; §21 :440, :442, :447-448, :453; AC-X9 :273; §19 :373 | Komut kayıtları `CaptureInvoiceCommand.cs:13-21` ve `ResolveMatchExceptionCommand.cs:13-17` beyan taşımaz. Çözme iki ayrı yazımdır (`:93-97`, `:103-107`). Yakalama `CreateAsync` ile işlemsiz yazar (`CaptureInvoiceHandler.cs:159`). Defter satır 44, 56; `Debt: 27` (`AuditTrailStandardTests.cs:91`) | kalıp DL-6: `RunThreeWayMatchCommand.cs:18-28` (dal) + `InvoiceMatchCentralAudit.cs:12-19` (dal) + `InvoiceMatchRepository.SaveMatchAsync` (dal; `CentralAuditTransaction.EnlistAsync`) |
| **R-5 kayıt içeriği** çözüm notu, tutar, fiyat ve `Idempotency-Key` değeri kayda yazılmaz | §21 :453; AUD-001 §3 | — | AC-X9 içerik testi |
| **H-5** sipariş bulunur ve `Closed` / `Cancelled` ise (ret de `Cancelled`'dır) yakalama → **422 `PO_NOT_INVOICEABLE`**; hiçbir şey yazılmaz | §3 :62, §7 :136, §8 :157, §12 :192, §13 :213; AC-X11 :275 | Yakalama siparişi okur ama durumuna bakmaz: `CaptureInvoiceHandler.cs:100` `GetByPoIdAsync`, yoksa 404 `:101-104`. Okuma kiracı + şirket + silinmemiş süzgeçlidir: `PurchaseOrderRepository.cs:70-76`, `TenantFilter()` `:146-150`. `PoStatus` `PurchaseOrder.cs:8-16`, `Status` `:64` (varsayılan `Draft`) | kapı ürün 404'ünden (`:107-112`) **sonra**, `CURRENCY_MISMATCH`'ten (`:115-118`) **önce** |
| **H-5 eşleştirme** aynı 422; istisna açılmaz, önceki `Open` istisna kapanmaz, fatura (durum, `LastMatchResult`, `MatchIdempotencyKey`) değişmez, kayıt yazılmaz. Sipariş yoksa bugünkü `NoPo` istisnası kalır | §8 :157, §12 :193; AC-X12 :276 | `main` `RunThreeWayMatchHandler.cs:72` okuma, `:81-85` `NoPo`. DL-6 dalı: durum kapısı `:71-77`, tolerans `:80`, sipariş okuması `:82`, `NoPo` `:91-95`, tek işlemli yazım `SaveMatchAsync` | kapı sipariş okumasından hemen sonra, eşleştirme ve her yazımdan önce |
| **J-2 (1)** `Draft` sipariş de yakalama ve eşleştirmede 422 alır. "Faturalanamaz" = {`Draft`, `Closed`, `Cancelled`}; faturalanabilir = {`Approved`, `PartiallyReceived`, `Received`} | §3 :62, §8 :158, §12 :192-193, §13 :213; AC-X11 :275, AC-X12 :276 | — | tek küme, tek yerde (§2 madde 3) |
| **J-2 (2)** `resolve` kararı `approve` ya da `tolerance-override` ve faturanın siparişi faturalanamaz ise → **422 `PO_NOT_INVOICEABLE`**; `reject` serbesttir. Sipariş bulunamazsa kural uygulanmaz. `Draft`'ın bu kurala dahil olması **CT önerisi** | §8 :158, §12 :194, §13 :213; AC-X14 :278 | `ResolveMatchExceptionHandler.cs:33-63` siparişi okumaz | `IPurchaseOrderRepository.GetByPoIdAsync(invoice.PoId)` okuması eklenir; kapı karar doğrulamasından (`:59-63`) sonra, yazımdan önce |
| **Ekran D-03** 403 `INVOICE_SELF_RESOLUTION_FORBIDDEN` 7 dilde açıklayıcı metinle gösterilir, erişim reddi metni olarak değil. Ham kod gösterilmez. "İstisnayı çöz" düğmesi kaydedene de çizilir (CT önerisi). **Kod eşlemesine durum kodundan önce bakılır** | §11 :174; AC-X10 :274 | `details.js:46` ve `index.js:62` 403'te gövdeyi okumadan `AccessDenied` döner. Düğme izne bağlıdır: `Details.cshtml:54`, `:82` | `readErrors` önce gövdedeki kodu eşler; eşlenmeyen 403 bugünkü gibi `AccessDenied` kalır |
| **Ekran H-5 / J-2** `PO_NOT_INVOICEABLE` Create formunda, Details "Eşleştir"de ve çözme formunda 7 dilde gösterilir. Tek anahtar, tek metin (CT önerisi): "sipariş onaylanmamış, kapatılmış ya da iptal edilmiş; bu siparişe fatura kaydedilemez ve eşleştirilemez, istisnası yalnız reddedilebilir". Ham kod yok. Düğme ve seçenekler sipariş durumuna göre gizlenmez | §11 :175; AC-X13 :277 | Web `InvoiceMatchController.cs:50-61` `ErrorCodeKeys`; Create hata yolu `:123` → `ExtractGatewayErrorsAsync` `:399-416`; eşleştirme / çözme vekili `:170-180` → `ProxyStateActionAsync` `:212-237` (ham gövde + durum geçer) | eşleme dört yerde aynı (§1.2 W1-W5) |
| **L-2** bu paketin uçları ve komutları değişmez. Kapatmadaki 409 `PO_HAS_UNMATCHED_INVOICES` MOD-0141 DL-9'dadır. DL-7'nin işi yalnız K-8 sayımıdır | §3 :62, §7 :137, §8 :159, §13 :214, §20 :432, §21 :456; dilim notu :494 | `IInvoiceMatchRepository.cs:16` `GetAllAsync` imzası, `Invoice.cs:9-17` durum adları, `InvoiceMatchRepository.cs:214-` süzgeci MOD-0141 tarafından okunur | bu üç şey **değişmez** (§1.3) |
| **Kiracı** başka şirketin ya da kiracının aynı `poId`'li kapalı siparişi kuralı tetiklemez (yakalamada 404, eşleştirmede `NoPo`, çözmede kural uygulanmaz). Başka şirketin ya da kiracının istisnası bugünkü gibi 404 | §8 :157-158; AC-X8, X11, X12, X14 | ortak süzgeç | gerçek host + gerçek Mongo |

**Bilinen sınır (paket §8 :157-159, §20 :428; CT önerisi):** yakalama, eşleştirme ve çözme siparişi kilitlemez. Sipariş okuması ile
yazım arasında kapatılan siparişte yazım olabilir. Bu dilimde kapatılmaz; testi yazılmaz, raporda adıyla anılır.

### 1.2 İzinli dosyalar (paket §5 satır 96, 100-102, 115-116; DL-6 birleşmiş `main` üzerinde)

Önek: `S = services/Diten.ProcurementService/src/Diten.ProcurementService.`, `T = services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/`,
`W = frontend/Diten.Web/`.

| # | Dosya | DL-7 değişikliği | Dayanak |
|---|---|---|---|
| S1 | `S.Domain/Entities/Invoice.cs` | `string? CapturedBy` (yalnız ekleme) | D-03; §5 :115 |
| S2 | `S.Application/Features/InvoiceMatch/Commands/CaptureInvoiceCommand.cs` | `ICentralAuditDeclaration` — `Create` · `Invoice` | R-5 |
| S3 | `S.Application/Features/InvoiceMatch/Commands/ResolveMatchExceptionCommand.cs` | `ICentralAuditDeclaration` — `LifecycleTransition` · `MatchException` | R-5 |
| S4 | `S.Application/Features/InvoiceMatch/InvoiceMatchCentralAudit.cs` (DL-6) | yalnız ekleme: `MatchException` nesne türü sabiti | R-5 |
| S5 | `S.Application/Features/InvoiceMatch/Handlers/CommandHandlers/CaptureInvoiceHandler.cs` | `ICurrentUserContext`; `CapturedBy`; faturalanamaz sipariş kapısı; işlemli yazım. **`SupplierTransactionGuard` satırları (`:93-97`) değişmez** | D-03, H-5, J-2, R-5 |
| S6 | `S.Application/Features/InvoiceMatch/Handlers/CommandHandlers/ResolveMatchExceptionHandler.cs` | SoD kapısı; sipariş okuması + J-2 kapısı; istisna + fatura + kayıt tek işlemde | D-03, J-2, R-5 |
| S7 | `S.Application/Features/InvoiceMatch/Handlers/CommandHandlers/RunThreeWayMatchHandler.cs` | yalnız sipariş kapısı (DL-6 işlem hâli değişmez) | H-5, J-2 |
| S8 | `S.Application/Features/InvoiceMatch/InvoiceMatchModels.cs` ya da `A` altında yeni bir yardımcı (öneri adı `PurchaseOrderInvoiceability.cs`) | iki kod sabiti + faturalanamaz küme (yalnız ekleme) | §5 :115-116 |
| S9 | `S.Domain/Repositories/IInvoiceMatchRepository.cs` | yalnız ekleme: işlem içinde yakalama (öneri `CreateCapturedAsync`) ve işlem içinde çözüm (öneri `SaveResolutionAsync`) | R-5 |
| S10 | `S.Persistence/Repositories/InvoiceMatchRepository.cs` | aynı iki üye; `InvoiceTenantFilter()` ve `ExceptionTenantFilter()` **değişmez** | R-5 |
| T1 | `T InvoiceMatch/FakeInvoiceMatchRepository.cs` | yeni üyelerin sahtesi (yalnız ekleme) | derleme |
| T2 | `T InvoiceMatch/InvoiceMatchBackendTests.cs` | **değişen mevcut test** — §1.5 | J-2 sonucu |
| T3 | `T InvoiceMatch/*` (yeni dosyalar; öneri adları `InvoiceSelfResolutionHostTests.cs`, `PoNotInvoiceableHostTests.cs`, `InvoiceMatchDl7AuditHostTests.cs`) | AC-X8, X9, X11, X12, X14 | §17 |
| T4 | `T TestInfrastructure/**` | gerekirse yalnız ekleme (mevcut üyeler değişmez) | §5 :102 |
| A1 | `tests/architecture/audit-ledger/Diten.ProcurementService.md` | `## Bilinen borç`'tan `CaptureInvoiceCommand` ve `ResolveMatchExceptionCommand` çıkar; "Ölçüm notları" | §5 :115, :118 |
| A2 | `tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs` | yalnız `["Diten.ProcurementService"]` `Debt` o günkü değerden **iki** azalır (DL-6 sonrası beklenen 26 → 24) | §5 :115 |
| W1 | `W Controllers/InvoiceMatchController.cs` | `ErrorCodeKeys` (`:50-61`) + `INVOICE_SELF_RESOLUTION_FORBIDDEN`, `PO_NOT_INVOICEABLE` | AC-X10, X13 |
| W2 | `W wwwroot/assets/js/Procurement/InvoiceMatch/details.js` | `ERROR_CODE_KEYS` (`:27-36`) + iki kod; `readErrors` (`:45-55`) eşlenmiş kodu 403 kısa devresinden (`:46`) önce okur | AC-X10, X13 |
| W3 | `W wwwroot/assets/js/Procurement/InvoiceMatch/index.js` | `ERROR_CODE_KEYS` (`:47-`) + iki kod; kuyruktaki çözme yolu (`:146`) için `readErrors` (`:61-62`) aynı sıra (§6 Soru 4) | AC-X10 (kuyruk) |
| W4 | `W Views/Procurement/InvoiceMatch/Details.cshtml` (L10n bloğu `:277-`, örnek `:307`) ve `_IndexL10n.cshtml` (örnek `:78`) | iki anahtar `Localizer[...]` | eşleme testleri |
| W5 | `W Resources/Views/Procurement/InvoiceMatch/InvoiceMatchIndex.{en,tr,fr,es,zh,ar,ru}.resx` | iki anahtar (öneri `ErrorSelfResolutionForbidden`, `ErrorPoNotInvoiceable`); bugün her dosyada 89 `<data>` var, `Error*` anahtarları en `:84-91` | AC-X10, X13; 7 dil |
| W6 | `frontend/Diten.Web.Tests/Procurement/InvoiceMatchErrorL10nTests.cs` | yalnız ekleme: `Codes` / `Keys` (`:28-32`) iki öğe uzar; "403 + eşlenmiş kod → sayfa metni" ve "403 + eşlenmemiş kod → AccessDenied" | AC-X10, X13 |
| W7 | `frontend/Diten.Web/tests/` altında **yeni** vitest dosyası (öneri `procurement-invoice-match-dl7-errors.test.js`) | `details.js` ve `index.js` üretim betiğinde 403 + `INVOICE_SELF_RESOLUTION_FORBIDDEN` → sayfa metni; 422 `PO_NOT_INVOICEABLE` → sayfa metni. Mevcut `procurement-invoice-match-error-l10n.test.js` **değişmez** (paket §5 :101) | AC-X10, X13 |

### 1.3 Değişmez (bağlayıcı)

- `docs/analysis/contracts/invoice-match.openapi.yaml`: `CapturedBy` sözleşmeye girmez, `error.code` serbest metindir.
  `InvoiceMatchContract120Tests` değişmeden yeşil kalır.
- MOD-0141 dosyaları: `PurchaseOrderRepository.cs`, `IPurchaseOrderRepository.cs`, `PurchaseOrder.cs`. Okuma mevcut `GetByPoIdAsync` ile
  yapılır, yeni depo üyesi açılmaz (§5 :116, §7 :136).
- L-2'nin okuduğu üç yüzey (§7 :137): `IInvoiceMatchRepository.GetAllAsync` imzası (`:16`), `InvoiceStatus` adları (`Invoice.cs:9-17`) ve
  kiracı + şirket + silinmemiş süzgeci.
- `SupplierTransactionGuard` ve onun kaynak tarama testi (`T Suppliers/Dl6/SupplierTransactionGuardRuleTests.cs:22`, `:78-87`).
  `CaptureInvoiceHandler.cs` içinde `SupplierStatus`, `OnHold`, `Blocked`, `Inactive` ve `SUPPLIER_NOT_TRANSACTABLE` sözcükleri
  **geçmez**; `RejectIfAnyNotTransactable<` tam bir kez geçer. Bu test kırmızıya dönerse kapının adlandırması yanlıştır.
- Silme işleyicileri (`DeleteInvoiceHandler`, `BulkDeleteInvoiceHandler`) ve onların defter satırları (borç kalır, §21 :453).
- DL-6'nın işlem davranışı, bakım işi ve testleri (`InvoiceRematchHostTests`, `StaleMatchExceptionCloserTests`,
  `InvoiceMatchKeyIndexHostTests`).
- `MatchException.ResolvedBy` bugünkü gibi `UserName` yazar. Görev ayrılığı karşılaştırması `UserId` ile `CapturedBy` arasındadır.
- Ortak Web dosyaları: `Views/Shared/**`, `SharedResource.*.resx`, `diten-datatable.js`, `personalization-client.js`, mevcut ortak
  vitest dosyaları. Ayrıca `gateway/**`, `ocelot.json`, `.antigravity/**` ve `services/Diten.Building.Blocks/**` (kullanılır, yazılmaz).

**XMC-001 (dokunmadan önce sor):** MOD-0140, MOD-0141, MOD-0142, MOD-0144, MOD-0145 dosyaları; `ProcurementApiFactory` ve
`ProcurementHostTestsBase`'in mevcut üyeleri. Birinde kırmızı ya da düzeltme gerekirse **dur** ve CT'ye kanıtla yaz.

### 1.4 Kapsam dışı

MOD-0023 onay akışı bağı (§20 :416 — ayrı iş, MOD-0140 DL-4 sonrası). L-2'nin 409'u (MOD-0141 DL-9). Kilitleme ile yarışın kapatılması
(§20 :428). Yarışta kalan faturaların işlenmesi. Silme komutlarının denetimi. Bütün faturalar listesi (V-1). Gateway rotaları. Dev'e
dağıtım. Canlı tur.

### 1.5 Değişen mevcut testler (CT ölçümü — paketle çelişki, §6 Soru 3)

- `T InvoiceMatch/InvoiceMatchBackendTests.cs` `ListInvoices_does_not_leak_across_legal_entities` (`:600`; tohum `:614`) ve
  `Cross_legal_entity_read_returns_404` (`:625`; tohum `:640`) siparişi `Status` vermeden tohumlar. Sonuç `Draft`'tır
  (`PurchaseOrder.cs:64`; `FakePurchaseOrderRepository.CreateAsync` durumu korur). J-2'den sonra yakalama 422 döner: `:618`'deki
  `Assert.Single` ve `:643`'teki `created.Data!` kırmızıya döner. Düzeltme: tohuma `Status = PoStatus.Approved` eklenir. Test
  silinmez, amacı değişmez, sayı rapora yazılır. DL-6 dalında aynı satırlar `:619`, `:645`'tedir; DL-6 birleştikten sonra yeniden ölç.
- `CaptureInvoiceHandler`'ın yapıcısına `ICurrentUserContext` eklenince derleme için üç çağrı değişir: `:57` (`Fixture.Capture()`),
  `:615`, `:642`. Sahte kullanıcı her işleyici için ayrı `UserId` üretir (`FakeCurrentUserContext.cs:11-14`). Bu yüzden mevcut çözme
  testleri görev ayrılığına takılmaz. Yalnız imza değişir, davranış değişmez.
- Öteki sipariş tohumları `Approved`'dır: `InvoiceMatchBackendTests.cs:99`, `InvoiceMatchHostTests.cs:66`,
  `SupplierTransactionGuardApiTests.cs:334` ve DL-6 dalında `InvoiceRematchHostTests.cs:179`, `InvoiceMatchKeyIndexHostTests.cs:157`.
  Host izin matrisinin çözme satırı (`InvoiceMatchHostTests.cs:48-50`) faturayı depoya doğrudan yazar (`CapturedBy` boş, sipariş
  `PO-NOT-HERE` — `:90`). Kural tetiklenmez, satır değişmez. Dilim başında yeniden ölç.

## 2. Kararlar ve CT önerileri

1. **Kod adları, HTTP kodları ve sıralar** paket metnindeki gibidir: 403 `INVOICE_SELF_RESOLUTION_FORBIDDEN`, 422 `PO_NOT_INVOICEABLE`.
   Bunlar paketin "CT önerisi" işaretli maddeleridir ve r8'in onayıyla yürürlüktedir. Geliştirici adları değiştirmez.
2. **`CapturedBy` değeri (CT önerisi; paket §4 :83):** `ICurrentUserContext.UserId.ToString()`. Kimliği `Guid.Empty` olan
   çağıranın yakalamaya ulaşıp ulaşamadığını CT **ölçmedi**. Dilim başında `Infrastructure/UserContext/CurrentUserContext.cs` okunur. Boş
   kimlikle yakalamaya ulaşılabiliyorsa **dur** ve CT'ye yaz. `Guid.Empty` değeri `CapturedBy`'a yazılmaz, çünkü öyle bir değer görev
   ayrılığını sessizce boşa çıkarır.
3. **Faturalanamaz küme tek yerde (CT önerisi):** `{Draft, Closed, Cancelled}` kümesi ve `PO_NOT_INVOICEABLE` sabiti tek bir yardımcıda
   durur (S8). Üç işleyici o yardımcıyı çağırır, `PoStatus` değerlerini kendisi adlandırmaz. Gerekçe: J-2 kapsamı genişletti; küme üç
   yerde yazılırsa biri geride kalır. SX-24 / SX-33 / SX-34 sabotajları yardımcıyı ya da çağrıyı hedefler.
4. **Commit sırası (CT önerisi):** (1) H-5 / J-2 kapısı üç işleyicide + S8 + T2'nin iki tohumu + AC-X11 / X12 / X14 testleri; (2) D-03 +
   R-5: S1-S6, S9-S10, T1, A1-A2 + AC-X8 / X9 testleri; (3) Web: W1-W7. Her commit derlenir ve Procurement takımı yeşil kalır. İleti
   biçimi `feat(invoice-match): MOD-0143 DL-7 — …`.
5. **E4 ve canlı tur:** AC'ler gerçek host + gerçek Mongo ile ölçülür. UAS-001 / görünen metin canlı turu (Details'te kendi istisnası,
   Create'te taslak sipariş) canlı tur maddesidir. Geliştirici filoyu başlatmaz, raporda "canlı turda" yazar.

## 3. Kurallar

- **Kiracı:** her okuma ve yazım kiracı + şirket + silinmemiş süzgecinden geçer. Yeni depo üyeleri ortak süzgeçleri kullanır, onları
  değiştirmez. Başka kiracı ya da şirket bugünkü gibi 404 alır.
- **Yetki:** `[HasPermission]` değişmez, yeni izin anahtarı yoktur. Manifest ve rol ekranı değişmez (§14 :224). Görev ayrılığı izinden
  sonra gelen bir sunucu kuralıdır.
- **Dil:** iki yeni anahtar 7 dilde (en, tr, fr, es, zh, ar, ru) bulunur. İngilizce dışındaki altı dilde değer İngilizceden farklıdır.
  Ham kod ve `403` / `Forbidden` ekranda görünmez. Bir dil eksikse iş bitmemiştir.
- **Sözleşme:** değişmez (§1.3).
- **AUD-001:** yalnız başarılı komut kayıt bırakır. Kayıt iş verisiyle aynı işlemdedir (`RequireEnlistment = true`). Ret (403, 404, 409,
  422) ve tekrar kayıt bırakmaz. Kayıtta not, tutar, fiyat ve `Idempotency-Key` değeri yoktur.
- **Git:** `main`'e commit ya da push yok. Stage yalnız açık dosya yoluyla yapılır (`git add -A` ve `git add .` yok). `--no-verify` ve
  yıkıcı git komutu yok. Yerel commit dalda serbesttir. **Push ve PR yalnız Beste'nin açık onayıyla** yapılır. Push öncesi `origin/main`
  birleştirilir ve K-1, K-2, K-4 ölçümleri yenilenir. PR **merge commit** ile birleşir (squash ya da rebase yok). Merge Ali / Beste'nindir.

## 4. Test, sabotaj ve ölçüm

### 4.1 AC → test eşlemesi (paket §16 satır 272-278)

Gerçek host = `ProcurementApiFactory.ClientFor(tenant, company, user, permissions, superAdmin)` (`TestInfrastructure/ProcurementApiFactory.cs:56`;
kalıp `ProcurementHostTestsBase.cs:85-94`). Gerçek Mongo = `ProcurementMongoReplicaSet` (`DITEN_TEST_MONGOD`, `:46`). Sipariş durumu
`purchase_orders`'a doğrudan tohumlanır (MOD-0141 DL-9 gerekmez). Denetim `central_audit_outbox` sayılarak ölçülür.

| AC | Ölçülecek | Ortam |
|---|---|---|
| AC-X8 | A yakalar, eşleşme `Exception` olur. A'nın `approve`, `reject` ve `tolerance-override` istekleri (üç ayrı test) → 403 `INVOICE_SELF_RESOLUTION_FORBIDDEN`; istisna `Open` kalır, fatura değişmez, kayıt 0. B (aynı izinler) → 200. Bütün izinli kiracı yöneticisi A → 403. `CapturedBy` boş (depoya tohum) → A 200 (H-3). Sıra: izinsiz kullanıcı + olmayan istisna → 403; izinli A + olmayan istisna → 404; A + kendi faturasının `Resolved` istisnası → 403 (409 değil); A aynı anahtarla tekrar → 403. `CapturedBy` belgeden okunur ve yanıtta yoktur. Aynı anahtarla yakalama tekrarı alanı değiştirmez. Başka şirket ya da kiracı → 404 | gerçek host + Mongo, iki kullanıcı |
| AC-X9 | Başarılı yakalama ve çözmede kayıt sayısı 1, olay ve nesne §21'deki gibi. Ret ve tekrar → 0. Çözmede fatura yazımı test kancasıyla düşürülür → istisna `Open`, kayıt 0, yanıt 409 `INVALID_STATE`. Kayıtta not, tutar ve anahtar yok. Defterden iki satır çıkar, `Debt` iki azalır, `AuditTrailStandardTests` yeşil | gerçek Mongo (işlem replika kümesinde) + mimari takım |
| AC-X10 | Details ve kuyrukta kendi istisnası → 7 dilde açıklama, erişim reddi değil, ham kod yok. Anahtar yedi RESX'te. Düğme kaydedene de çizilir. Eşlenmemiş 403 bugünkü gibi `AccessDenied` | Web.Tests (W6) + vitest (W7) |
| AC-X11 | `Closed` / `Cancelled` (iptal ve ret ayrı) / `Draft` siparişe yakalama → 422, fatura yok, kayıt 0. `Approved` / `PartiallyReceived` / `Received` → 201. Sıra: kapalı + bilinmeyen ürün → 404; kapalı + farklı para birimi → 422 `PO_NOT_INVOICEABLE`; kapalı + yinelenen numara → 422 (409 değil); kapanmadan önce yakalanmış faturanın aynı anahtarla tekrarı → 201. `Draft` + bilinmeyen ürün → 404; `Draft` + farklı para birimi → 422 `PO_NOT_INVOICEABLE`. Başka şirket ya da kiracının aynı `poId`'li kapalı siparişi → 404 | gerçek host + Mongo |
| AC-X12 | `Captured` ya da `Exception` fatura + `Closed` / `Cancelled` / `Draft` sipariş → `…/match` 422; istisna açılmaz, önceki `Open` istisna `Open` kalır; durum, `LastMatchResult` ve `MatchIdempotencyKey` değişmez; kayıt 0. Sıra: `Matched` / `ClearedForPayment` → 409; kapanmadan önceki eşleştirmenin tekrarı → mevcut sonuç; olmayan fatura → 404; izinsiz → 403; silinmiş sipariş → `NoPo` (422 değil). DL-7 öncesi `Draft` siparişli `Captured` fatura (tohum) → 422; sipariş `Approved` olunca bugünkü sonuç | gerçek host + Mongo |
| AC-X13 | `PO_NOT_INVOICEABLE` Create formunda (Web denetleyicisi), Details "Eşleştir"de ve çözme formunda 7 dilde; dört eşleme aynı (`Controller_details_view_and_details_js_map_the_same_codes_to_the_same_keys`, `Index_js_maps_the_same_codes…` testleri iki öğeyle yeşil) | Web.Tests + vitest |
| AC-X14 | `Closed` sipariş + `Open` istisna: `approve` → 422 (istisnada `ResolutionDecision`, `ResolvedBy` ve `ResolveIdempotencyKey` boş; fatura değişmez; kayıt 0); `tolerance-override` → 422; `reject` → 200, fatura `Rejected`, tek kayıt. `Cancelled` (iptal, ret) ve `Draft` aynı. `Approved` / `PartiallyReceived` / `Received` → üç karar bugünkü gibi. Sıra: kendi faturası + kapalı + `approve` → 403; `Resolved` + kapalı → 409; geçersiz karar + kapalı → 422 `VALIDATION_FAILED`; kapanmadan önce onaylanmışın tekrarı → 200; silinmiş sipariş → kural yok, `approve` 200. Başka şirket ya da kiracının kapalı siparişi tetiklemez | gerçek host + Mongo |

**Değişmeden yeşil:** `InvoiceMatchHostTests` (izin matrisi, izolasyon, soft delete), `MatchExceptionServerListHostTests`,
`InvoiceMatchContract120Tests`, DL-6 testleri, `SupplierTransactionGuard*` testleri, `ProcurementAccessDeniedTests`,
`procurement-invoice-match-error-l10n.test.js`, mevcut `InvoiceMatchErrorL10nTests` olguları (`403 FORBIDDEN → AccessDenied` dahil).
Değişenler yalnız §1.5'tekilerdir.

### 4.2 Sabotaj tablosu (paket §17 satır 293-295; DL-7'ye düşenler + CT ekleri)

Her sabotaj **üretim kodunda** tek bir geçici değişikliktir, LF worktree'de yapılır. Kayıt: değişiklik + kırmızıya dönen test adı +
çıktı özeti → **bayt-eşit geri alma** (dosya sha256'sı önce = sonra) → yeşil → `git status` temiz. Hiçbiri commit'e girmez.

| S | Geçici değişiklik (hedef dosya) | Kırmızıya dönmesi gereken |
|---|---|---|
| SX-15 | SoD kapısı silinir (S6) | AC-X8 "kaydeden 403" |
| SX-16 | kapı tekrar adımının ya da 409 kapısının arkasına alınır (S6) | AC-X8 sıra ("kapalı istisnada 403"; "tekrar 403") |
| SX-17 | yakalamada `CapturedBy` yazılmaz (S5) | AC-X8 (A'nın çözümü 200 olur) |
| SX-18 | `CapturedBy` boşken kural 403 verir (S6) | AC-X8 "eski fatura 200" |
| SX-19 | `ResolveMatchExceptionCommand`'dan (ayrı koşuda `CaptureInvoiceCommand`'dan) beyan ya da enlist silinir (S2 / S3 / S10) | AC-X9 sayım / `AuditTrailStandardTests` |
| SX-20 | çözmede istisna ve fatura yazımı ayrı işlemlere bölünür (S10) | AC-X9 tek işlem |
| SX-21 | Web eşlemesinden `INVOICE_SELF_RESOLUTION_FORBIDDEN` silinir (W2; ayrı koşuda W1) | AC-X10 (erişim reddine düşer) |
| SX-22 | bir dilin RESX'inden yeni SoD anahtarı silinir (W5) | parite testi (W6) |
| SX-23 | yakalamadan sipariş kapısı silinir (S5) | AC-X11 "kapalı → 422" |
| SX-24 | küme yalnız `Cancelled`'ı reddeder (S8) | AC-X11 `Closed` |
| SX-25 | yakalama kapısı para birimi denetiminin arkasına alınır (S5) | AC-X11 sıra ("farklı para birimi + kapalı → `PO_NOT_INVOICEABLE`") |
| SX-26 | eşleştirmeden kapı silinir (S7) | AC-X12 (istisna açılır) |
| SX-27 | eşleştirme kapısı durum kapısının (409) önüne alınır (S7) | AC-X12 "`Matched` faturada 409" |
| SX-28 | eşleştirme kapısı yazımdan sonra çalışır (S7) | AC-X12 "hiçbir şey yazılmaz" |
| SX-29 | Web eşlemesinden `PO_NOT_INVOICEABLE` silinir (W1; ayrı koşuda W2) | AC-X13 (genel metne düşer); çözme formu dahil |
| SX-30 | bir dilin RESX'inden `PO_NOT_INVOICEABLE` anahtarı silinir (W5) | parite testi |
| SX-33 | yakalama yalnız `Closed` / `Cancelled`'ı reddeder, `Draft` geçer (S8 ya da S5 çağrısı) | AC-X11 `Draft` |
| SX-34 | eşleştirme kapısından `Draft` çıkarılır (S7 çağrısı) | AC-X12 `Draft` |
| SX-35 | çözmeden sipariş kapısı silinir (S6) | AC-X14 "`approve` 422" |
| SX-36 | çözme kapısı `reject`'e de uygulanır (S6) | AC-X14 "`reject` 200" |
| SX-37 | çözme kapısı SoD (403) ya da karar doğrulaması (422) önüne alınır (S6; iki koşu) | AC-X14 sıra |
| SX-38 | çözme kapısı yazımdan sonra çalışır (S6) | AC-X14 "hiçbir şey yazılmaz" |
| S-CT-1 (CT eki) | `details.js` `readErrors` 403 kısa devresi kod eşlemesinin önüne geri konur (W2; ayrı koşuda W3) | AC-X10 vitest (W7) |
| S-CT-2 (CT eki) | `CapturedBy` DTO'ya eşlenir (`InvoiceMatchMapping`) | AC-X8 "yanıtta yok" |
| S-CT-3 (CT eki) | sipariş okumasında kiracı süzgeci atlanır: test kancasıyla başka şirketin aynı `poId`'li kapalı siparişi döndürülür; yalnız test çift kaydında, üretim deposu değişmez | AC-X11 / X14 kiracı olguları — **yapılamazsa** "uygulanmadı — gerekçe" yaz |

SX-1…SX-14 ve SX-31 / SX-32 DL-5 / DL-6'nındır, bu dilimde koşulmaz. L-2'nin sabotajları MOD-0141'dedir (S59…S64).

### 4.3 Kapsam kanıtı

- `git diff --name-only <dilim başı>..<dilim sonu>` → yalnız §1.2 tablosundaki dosyalar.
- `git diff --stat <başı>..<sonu> -- docs/analysis/contracts/ services/Diten.ProcurementService/src/Diten.ProcurementService.Persistence/Repositories/PurchaseOrderRepository.cs`
  → boş.
- `git grep -n '"PO_NOT_INVOICEABLE"\|"INVOICE_SELF_RESOLUTION_FORBIDDEN"' -- services/Diten.ProcurementService/src` → her kod tek
  dosyada (S8).

### 4.4 Ölçüm komutları (süzgeçsiz; proje başına en çok iki tam koşu: dilim başı + dilim sonu; çıktı dosyaya)

- **Procurement:** `dotnet test services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Diten.ProcurementService.Api.Tests.csproj -c Release --logger "trx;LogFileName=mod-0143-dl7.trx" > <kanıt>/procurement-suite.txt 2>&1`
  (`DITEN_TEST_MONGOD` dolu, `INVENTORY_TEST_MONGO` boş, 27017 yok, tek koşu). Atlanan Mongo testi 0 olmalı.
- **Mimari:** `dotnet test tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj -c Release > <kanıt>/architecture.txt 2>&1`.
  `AuditTrailStandardTests` adıyla yazılır.
- **Web:** `dotnet test frontend/Diten.Web.Tests/Diten.Web.Tests.csproj -c Release > <kanıt>/web-tests.txt 2>&1`. Bilinen: PvG Web
  testleri Node 22 ister, makinede Node 24 var → ~24 bilinen kırmızı. Bunlar adıyla ve aynı gün `origin/main` ölçümüyle ayrılır.
- **vitest:** `frontend/Diten.Web` altında `npx vitest run > <kanıt>/vitest.txt 2>&1`. Bilinen 2 kırmızı (`dialog-one-implementation`,
  `wcn-dialog-one-language`). Başka kırmızı yeni sayılır.
- **Doğrulayıcı:** `PYTHONUTF8=1 python3 .antigravity/scripts/verify_datatable_page.py . --area Procurement --module InvoiceMatch --reference compact --format gaps`
  → dilim başına göre yeni satır yok.
- **Onay:** K-1 / K-2 komutları dilim başında ve push öncesi.
- `Diten.AuthService.AccountKindAcceptanceHost.Tests` koşulmaz. Dilim başında kırmızı varsa aynı gün `origin/main`'de ölçülür.

## 5. Teslim raporu (dilim sonu; CT'ye)

1. Paket sha'sı (ilk satır), onay satırı (satır no + `pack_approval.py` çıktısı), K-3 ölçümleri (`gh pr view 486`, `merge-base`), dal adı,
   dilim başı HEAD, worktree yolu ve LF kanıtı.
2. K-8 sayımları: her ortam × kiracı × şirket için L-2'nin altı sayısı ve H-3 sayısı. Kim koştu, hangi izinle, sorgu metni. Sıfır
   olmayanlar adıyla listelenir.
3. Commit listesi (SHA + ileti), §2 madde 4 sırasıyla.
4. Takım sayıları: Procurement, mimari, Web.Tests, vitest (önce / sonra; kırmızılar adıyla; bilinen kırmızılar `main` ölçümüyle). Defter
   satır sayısı ve `Debt` önce / sonra.
5. AC tablosu AC-X8…AC-X14: test adı + sonuç. Canlı tur maddeleri ayrı satırda "canlı turda" diye yazılır.
6. Sabotaj tablosu: değişiklik, kırmızı test + çıktı, geri alma sha256 (önce = sonra), yeşil.
7. Değişen mevcut testler (§1.5): dosya:satır, eski / yeni tohum, sayı.
8. `git diff --stat` ve `--name-only` kanıtları (§4.3).
9. Açık noktalar: XMC-001 bulguları, paketle çelişkiler, bilinen sınır.

## 6. Açık sorular

| # | Soru | Sahip | Öneri | Durum |
|---|---|---|---|---|
| 1 | #486 (DL-6) ne zaman birleşir? DL-7'nin başlama kapısı (K-3) | Ali / Beste (inceleme, merge) | önce #486; DL-7 dalı ondan sonra `origin/main`'den | **kapandı** — #486 `main`'de (`e00c3f903`; §0.1) |
| 2 | K-8 sayımları hangi ortamlarda ve kim koşar? Ortak geliştirme Mongo'suna salt okunur bağlantı izni | Beste | CT koşar; ortam listesi: geliştirme (`diten_procurement_dev`) + varsa öteki ortamlar | **karar UU-3** — ortak geliştirme DB'si, salt okunur (`ct-owner-decisions-2026-12-04-04.md`) |
| 3 | **Paketle çelişki:** paket "değişen mevcut test beklenmez" der (§19 :384; AC-X10 :274). Ölçüm: J-2 iki testi kırar (`InvoiceMatchBackendTests` `:600`, `:625`; `Draft` tohum) ve üç yapıcı çağrısı imza için değişir (`:57`, `:615`, `:642`). DL-6'nın AC-X5 / AC-X7 kalıbıyla düzeltilmesi (tohuma `Approved`; silinmez; sayı rapora) | Beste (CT önerisi) | kabul; paket revizyonu açılmaz, kabul kaydına yazılır | **karar UU-1** — izin (`-04-04.md`) |
| 4 | Kuyruk ekranındaki çözme yolu (`index.js:146`, 403 kısa devresi `:62`) da SoD metnini göstersin mi? Paket AC-X10 yalnız Details'i anar | Beste | evet — aynı kural, aynı metin (W3); dosya paket §5 :96 kapsamında | **karar UU-2** — evet (`-04-04.md`) |
| 5 | J-2'nin `Draft` siparişin istisna çözümüne de uygulanması | Ali (r8 onayıyla CT önerisi) | uygulanır (paket §8 :158) | onaylı metin; teyit gerekmez |
| 6 | Künyedeki `approval_status: pending` ve satır 131'in "onay bekliyor" notu, onaylı satırla çelişir görünüyor | CT | paket metni sha korunsun diye değişmez; not bir sonraki paket revizyonunda düzeltilir | bilgi |
| 7 | Yarış ve L-2 öncesi faturaların akıbeti (K-8'de sıfır dışı sayı çıkarsa) | Beste | kayıt kayıt sahibe sunulur; kendiliğinden işlem yok | TBD (sayıma bağlı) |
| 8 | Kilit ve yarış sınırının kapatılması (MOD-0141 ile ortak karar) | Beste / MOD-0141 sahibi | ayrı iş | TBD |
